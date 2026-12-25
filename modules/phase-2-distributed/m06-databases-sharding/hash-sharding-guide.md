# Hash sharding: naive, buckets, consistent hashing

How a request finds its shard, three ways. Code: [src/M06.Databases/HashShardRouting.cs](src/M06.Databases/HashShardRouting.cs). Bigger picture: [replication-and-sharding.md](replication-and-sharding.md), section 6.

## Summary
- **Naive:** `shard = hash(userId) % N`. Simple, but the shard count is **in the formula**, so changing N moves about 80% of keys.
- **Buckets:** once, fill a table of 1,024 entries (`table[b] = shards[b % N]` at the start). Per request: `bucket = hash(userId) % 1024`, then `shard = table[bucket]`. Adding a shard means editing about 20% of the entries, and **you choose which**.
- **Consistent hashing:** once, keep a **sorted array of the shards' hashes** (hash the shard names, 150 per shard as virtual nodes) with the shard each one belongs to; the hash value *is* the position (the "ring" just means wrap to the start past the end). Per request: hash the user id with the **same** hash function, binary-search for the **first shard hash ≥ the user's hash** (none → wrap to the first entry), and that entry's shard is the answer. Adding a shard inserts its hashes; only the keys just before them move (about 1/N), **decided by the math**.

All three pick the shard **at runtime, on every request**. What differs is what's prepared once:

| | Prepared once | Every request |
|---|---|---|
| **Naive** | The shard list `["s0","s1","s2","s3"]` | `hash(userId) % 4` → `shards[i]` |
| **Buckets** | Table of 1,024 bucket → shard entries (stored in config / a control DB) | `hash(userId) % 1024` → `table[bucket]` |
| **Consistent** | The ring: 600 sorted points + owners (**computed** from the shard list) | `hash(userId)` → binary search for the next point up → `owners[i]` |

### Adding a shard: buckets vs. consistent hashing
| | Buckets | Consistent hashing |
|---|---|---|
| **The array** | **Edit** existing entries: about 204 values go from s0–s3 to `"s4"` (still 1,024 entries) | **Insert** s4's 150 new hashes and re-sort (600 → 750 entries). Existing entries stay as they are. |
| **Who decides which keys move** | You (which buckets to reassign) | The math (keys just before s4's new hashes) |
| **Copy the data?** | **Yes** | **Yes** for a database. **No** for a cache (moved keys just miss and reload). |
| **Finding the rows to copy** | `WHERE Bucket = 138` | Work out the ranges s4 took over, e.g. hashes 41–55, then `WHERE Hash BETWEEN 41 AND 55` on the shard that owned them (needs a stored hash column) |
| **Switch over** | Flip one entry at a time, after each bucket's copy | Copy **all** of s4's ranges first, then swap in the new array (all at once) |

```
Consistent, adding s4 (one of its 150 points lands at 55):
before: Hashes [15, 40, 72, 90]          Shards [s0, s1, s0, s1]
after:  Hashes [15, 40, 55, 72, 90]      Shards [s0, s1, s4, s0, s1]
                       ^^ inserted, nothing else changed
→ keys with hash 41–55 used to go to s0 (72), now go to s4 (55) → copy them from s0 to s4 first
```

- **Buckets:** edit about 20% of the table; copy those buckets' data; one bucket at a time.
- **Consistent hashing:** insert the new shard's hashes; copy the data for the ranges it took (about 20%); the whole switch happens at once.
- **Either way, a database copies about 1/N of the data.** Only a cache can skip the copy.

All three need a **stable hash** (xxHash, Murmur): the same key gives the same number on every server, after every restart. Never `string.GetHashCode()`, which is randomised per process.

---

## The code, side by side

```csharp
// The same stable hash for all three.
static uint Hash(string s) => XxHash32.HashToUInt32(Encoding.UTF8.GetBytes(s));

string[] shards = ["s0", "s1", "s2", "s3"];

// ── 1) NAIVE ─────────────────────────────────────────────
// Built once: nothing (just the shard list).
// Per request: hash, then % number of shards.
string Naive(string userId) => shards[Hash(userId) % (uint)shards.Length];


// ── 2) BUCKETS ───────────────────────────────────────────
// Built once: a table of 1,024 entries, spread evenly over the shards.
const int BucketCount = 1024;
string[] table = new string[BucketCount];
for (int b = 0; b < BucketCount; b++)
    table[b] = shards[b % shards.Length];      // only used to FILL the table; never at runtime

// Per request: hash → bucket (fixed % 1024) → look up the table.
string Bucketed(string userId) => table[Hash(userId) % BucketCount];

// Adding s4 later = edit some entries (after copying that bucket's rows):
// table[138] = "s4";


// ── 3) CONSISTENT HASHING ────────────────────────────────
// Built once: the ring = every shard hashed at 150 positions, sorted.
var ring = shards
    .SelectMany(s => Enumerable.Range(0, 150).Select(v => (Point: Hash($"{s}#{v}"), Owner: s)))
    .OrderBy(e => e.Point)
    .ToArray();
uint[]   points = ring.Select(e => e.Point).ToArray();   // positions (sorted)
string[] owners = ring.Select(e => e.Owner).ToArray();   // who owns each position

// Per request: hash → first point >= hash (wrap to 0 past the end) → its owner.
string Consistent(string userId)
{
    int i = Array.BinarySearch(points, Hash(userId));
    if (i < 0) i = ~i;                  // not an exact match → index of the next bigger point
    if (i == points.Length) i = 0;      // past the last point → wrap around the ring
    return owners[i];
}
```

---

## 1. Naive: `hash % N`

### Design time and runtime
```
DESIGN TIME
1. Size it:   e.g. 20k writes/s and 8 TB; one shard handles ~5k writes/s and 2 TB comfortably
              → 4 shards needed → create 8 (room for 2–3 years of growth)
2. Create:    8 databases, each with its own primary + replicas
3. Store:     the ordered list in app config, connection strings in Key Vault

RUNTIME (every request)
4. Request for userId 42
5. hash("42") % 8 = 5  →  "s5"
6. s5's connection     →  write to s5's primary, or read from s5's replica
```

### What the shard list looks like
| Index | ShardId | Connection | Status |
|---|---|---|---|
| 0 | `s0` | `sql-shard-0.db.internal` | Active |
| 1 | `s1` | `sql-shard-1.db.internal` | Active |
| 2 | `s2` | `sql-shard-2.db.internal` | Active |
| 3 | `s3` | `sql-shard-3.db.internal` | Active |

- **Stored in:** app config (simplest), a small table in a control DB, or a coordinator (etcd, ZooKeeper, Consul). It's configuration, read once at startup or on change, not on every request.
- **The order is the mapping:** `shards[2]` must be the same server on every app instance. Store the index explicitly.
- **The count is the mapping:** changing it changes where keys live (below).

### ❌ The problem: adding a shard
The **hash doesn't change**; the **`% N` does**, so the same hash points to a different shard and the data must be **moved** there.
```
userId 42 → hash 1,000,003:  % 4 = 3 → s3   becomes   % 5 = 3 → s3   ✅ stays (lucky)
userId 77 → hash 2,000,010:  % 4 = 2 → s2   becomes   % 5 = 0 → s0   ❌ app looks in s0, data is in s2
```
- A key stays only if `hash % 4 == hash % 5`, which is about **1 in 5**. So **~80% of rows must be copied**, while the system is live.
- Every app server must switch from `% 4` to `% 5` at the same moment.
- Which keys move is **luck**; you can't choose.

---

## 2. Fixed buckets

### The idea
Put a fixed layer in between that never changes:
```
key → hash % 1024 → bucket (never changes) → table: bucket → shard (only this changes)
```
- **Key → bucket:** `hash(key) % 1024`. The 1,024 is fixed forever, so a key is in the same bucket forever.
- **Bucket → shard:** a small table with 1,024 entries. Many buckets sit on one shard (256 each with 4 shards).
- A **bucket** is a logical group of keys; a **shard** is a real database. 1,024 is the **maximum** number of shards you could ever grow to, so pick it much bigger than you'll need (Redis Cluster uses 16,384).

### Design time and runtime
```
DESIGN TIME
1. Pick a fixed bucket count much bigger than you'll ever need in shards: 1,024
2. Create the shards you need today (e.g. 4), each with its own primary + replicas
3. Fill the table ONCE: table[b] = shards[b % 4] → 1,024 entries, each shard owns 256
4. Store the bucket on every data row: Users(UserId, Bucket, …) → moving a bucket = WHERE Bucket = 138

RUNTIME (every request), no shard count anywhere
5. userId 77 → hash 2,000,010 → % 1024 = 138 → table[138] = "s2" → s2's primary / replica
```

### What the table looks like
1,024 small entries, only 4 distinct values. In code, `string[1024]`: index = bucket number, value = shard ID.
```
bucket | shard
-------|------
   0   |  s0
   1   |  s1
   2   |  s2
   3   |  s3
   4   |  s0
  ...  |  ...
  138  |  s2
  579  |  s3
 1023  |  s3
```

| Thing | Where | Size |
|---|---|---|
| Bucket → shard table | Config / control DB, cached in the app | 1,024 entries |
| Shard list + connections | Config + Key Vault | 4 entries |
| User data | In the shards | Millions of rows |

### ❌ Never route with `bucket % shardCount` at runtime
`b % N` is only used to **fill** the table the first time. At runtime that would be naive again: after bucket 138 moves to s4, `138 % 5 = 3` says s3, but the data is on s4. **Only the table knows what moved.**

### Example: 4 → 5 shards (scaled down to 20 buckets)
Same users: userId 42 → hash 1,000,003 → bucket 3 (of 20); userId 77 → hash 2,000,010 → bucket 10.

**4 shards, table filled with `bucket % 4`**
```
bucket : 0  1  2  3  4  5  6  7  8  9  10 11 12 13 14 15 16 17 18 19
shard  : s0 s1 s2 s3 s0 s1 s2 s3 s0 s1 s2 s3 s0 s1 s2 s3 s0 s1 s2 s3

userId 42 → bucket 3  → table[3]  = s3
userId 77 → bucket 10 → table[10] = s2
```
**Add s4:** 20 / 5 = 4 buckets each → s4 takes 1 from each shard (buckets 0, 1, 2, 3)
```
bucket : 0  1  2  3  4  5  6  7  8  9  10 11 12 13 14 15 16 17 18 19
shard  : s4 s4 s4 s4 s0 s1 s2 s3 s0 s1 s2 s3 s0 s1 s2 s3 s0 s1 s2 s3
         ^^ ^^ ^^ ^^  (only these 4 changed)

userId 42 → bucket 3  → table[3]  = s4    moved (bucket 3 was chosen)
userId 77 → bucket 10 → table[10] = s2    stays
```
- Bucket numbers never changed; only 4 of 20 entries changed (20%).
- **You chose** what moved. Picking buckets 16–19 instead would have left 42 on s3.

**With 1,024 buckets:** s4's share = 1024 / 5 = 204 → take 51 from each shard (256 → 205 each). Same users at full size:
```
userId 42 → hash % 1024 = 579 → table[579] = s3   stays
userId 77 → hash % 1024 = 138 → table[138] = s2   becomes s4 (if 138 is one of the chosen buckets)
```

### Moving one bucket (done ~204 times, a few at a time)
```
1. COPY      SELECT * FROM Users WHERE Bucket = 138 on s2 → insert into s4
2. CATCH UP  stream new writes for bucket 138 (CDC) s2 → s4
3. CUT OVER  pause writes to bucket 138 for a few seconds, apply the last changes
4. FLIP      table[138] = "s4"  (apps reload the table)
5. CLEAN UP  delete bucket 138's rows from s2, after verifying
```
Undo = flip the entry back; s2 still has the rows until step 5.

---

## 3. Consistent hashing

### The idea
Put the **servers** and the **keys** on the same circle of numbers by hashing both. Each key belongs to the **first server point you reach going clockwise** (the first point ≥ the key's hash, wrapping around). No table, no `% N`.

- **Shards** are hashed **once, at startup** (150 times each, as virtual nodes).
- **User ids** are hashed **on every request**.
- Same hash function for both, so they land on the same number line.

### What the ring is
An idea, not a real circle. In code: **two sorted arrays used as a pair**.
- `Points` = **where** each spot is on the ring (a hash value), sorted.
- `Owners` = **which shard** owns that spot.
- "Ring" only means: past the last point, wrap to the first.

```
2 shards × 2 virtual nodes (ring 0–99):
hash("s0#0") = 72   hash("s0#1") = 15   hash("s1#0") = 40   hash("s1#1") = 90

index :  0     1     2     3
Points: [15,   40,   72,   90]   ← where (sorted)
Owners: [s0,   s1,   s0,   s1]   ← who
```
- Usually **not stored**: every app builds the same ring from the server list (same names, same stable hash).
- Alternatives: `SortedDictionary<uint, string>`. Two arrays are just the fastest to binary-search.

### Lookup
```
userId 10 → hash 47 → first point ≥ 47 is Points[2] = 72  → Owners[2] = s0
userId 25 → hash 20 → Points[1] = 40                      → Owners[1] = s1
userId 99 → hash 95 → nothing ≥ 95, wrap → Points[0] = 15 → Owners[0] = s0
```
**Next point up, not the closest:** userId 10 → hash 45 → closest is 40 (s1), but the rule picks 72 (s0). With "next up", each shard owns one clear arc (from the previous point to its own), so a new shard takes only the keys just below its points.

### Adding a shard: some keys move, most don't
```
Before:  Points [15, 40, 72, 90]       Owners [s0, s1, s0, s1]
Add s2 at 55:
After:   Points [15, 40, 55, 72, 90]   Owners [s0, s1, s2, s0, s1]

userId 10 → hash 45 → next up is now 55 → s2   ← MOVED (45 is between 40 and 55)
userId 25 → hash 20 → 40                → s1   stays
userId 31 → hash 60 → 72                → s0   stays
userId 99 → hash 95 → wrap → 15         → s0   stays
```
s2 took only the arc 41–55, only from s0. With 150 virtual nodes, it takes thin slices from **every** shard: about 1/N in total.

| System | What happens to moved keys |
|---|---|
| **Cache** | Nothing: they miss once on the new node and reload from the DB. Why caches love it. |
| **Database** | Copy those rows to the new shard **before** switching to the new ring |

Removing a shard: its arcs go to the next points clockwise; nobody else moves.

### Virtual nodes
One **extra spot on the ring for the same real shard**: `"s0#0"`, `"s0#1"`, … `"s0#149"`. Not an extra server, just more entries in `Points` with the same owner.

**Why:** with 1 point per shard, arcs are random sizes.
```
hash("s0")=10, hash("s1")=20, hash("s2")=30, hash("s3")=90
s0 owns 91–10 → 20%   s1 owns 11–20 → 10%   s2 owns 21–30 → 10%   s3 owns 31–90 → 60% ❌
```
| Event | 1 point per shard | 150 virtual nodes per shard |
|---|---|---|
| Normal load | Uneven | Even (measured: 18.1k–21.0k per 20k average) |
| Adding s4 | Takes one big arc from **one** neighbour | Takes thin slices from **every** shard |
| s2 dies | All its keys go to **one** neighbour | Its keys spread over all shards |
| Bigger server | Can't express it | Give it 300 points → about twice the keys |

### How many virtual nodes
Unevenness shrinks roughly with **1 / √(virtual nodes)**:

| Per server | Typical imbalance |
|---|---|
| 1 | Huge (one shard can get 60%) |
| 10 | ±30% |
| 100–150 | ±10% |
| 1,000 | ±3% |

Costs of more: memory (servers × vnodes entries), slower rebuilds, and for databases many small ranges to stream (Cassandra lowered its default from 256 to 16).

**Rule:** start at **100–200** per server, scale by capacity, measure with ~100k sample keys (max/min per server), lower it with hundreds of nodes, and never change it casually on a live cluster (new count = new points = keys move).

---

## Adding a 5th shard: all three compared

Measured with 100,000 keys, 4 → 5 shards ([HashShardRouting.cs](src/M06.Databases/HashShardRouting.cs), `HashShardingExperiment`):

| | What you change | Keys moved | Who decides |
|---|---|---|---|
| **Naive** | The list → `% 4` becomes `% 5` | **79.8%** | The math, by luck |
| **Buckets** | Reassign ~204 table entries, one at a time | **19.8%** | **You** |
| **Consistent** | Rebuild the ring with s4's 150 points | **20.5%** | The math (keys before s4's points) |

Adding a shard always moves at least its fair share, **1/N** (20% for 5 shards): the new shard starts empty. Buckets and consistent hashing both hit that minimum; naive moves 4× more.

## Buckets vs. consistent hashing: which one?

| Consistent hashing gives you | Buckets give you |
|---|---|
| **No mapping table** to store or sync: every client computes the ring from the server list | **Control:** move bucket 138 now, 139 tonight, pause if load spikes |
| **Automatic:** a node joins or dies, the ring recomputes; nobody plans moves | **Easy to find rows:** `WHERE Bucket = 138` |
| **Failure spreads** across many nodes (virtual nodes) | **Easy undo:** flip one entry back |
| **No fixed upper limit** (no "1,024" chosen up front) | **Visible:** the table *is* the map |
| **Weighted servers** (more vnodes for bigger ones) | **Isolate a hot key:** put a celebrity's bucket on its own shard |
| **Caches copy nothing:** moved keys just miss | |

| Situation | Pick |
|---|---|
| Cache cluster (moved keys can just miss) | **Consistent hashing** |
| Database (data must be copied safely) | **Fixed buckets** |
| Peer-to-peer store, no central coordinator (Cassandra, Dynamo) | Consistent hashing (token ring) |

They're closer than they look: Cassandra's vnode tokens and Redis Cluster's 16,384 slots are both "many small fixed pieces mapped to nodes". The difference is whether **a table you control** or **a computed ring** decides the owner.

## Interview lines
- "`hash % N` spreads evenly but reshuffles about 80% of keys when N changes."
- "Fixed buckets: `hash % 1024` picks a bucket that never changes, and a small table maps buckets to shards, so adding a shard means moving a few buckets, about 1/N, one at a time, in an order I choose."
- "Consistent hashing puts servers and keys on a hash ring; each key goes to the next server clockwise, so adding or removing a server only moves its arcs, about 1/N. Virtual nodes keep the load even and spread a failed node's keys across all the others."
- "Both move only 1/N. I use consistent hashing for caches, where there's no table to manage and moved keys just miss, and fixed buckets for databases, where I want controlled, reversible moves."
