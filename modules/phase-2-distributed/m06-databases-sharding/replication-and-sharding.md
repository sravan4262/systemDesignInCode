# Replication, consistency, and sharding

One guide, built section by section. Two running examples:
- **Bank:** accounts, balances, transfers. Money must never be lost or counted twice → needs **strong** guarantees.
- **Social app:** posts, likes, comments, feeds. A few seconds of staleness is fine → **eventual** is OK.

## One-page summary (read this before an interview)

**The big picture in 4 lines**
- **Replication** = same data on several servers → survive failures + scale reads. Doesn't scale writes, isn't a backup.
- **Sync vs. async** decides **durability** (is a committed write lost on failover?).
- **Where the read goes** decides **consistency** (primary = fresh, replica = maybe stale).
- **Sharding** = different data on each server → scale writes and size. The price: anything across shards.

**Section by section**

1. **Why replicate.** Replication keeps copies of the same data on several servers: one primary takes all the writes and ships every change to the replicas. That buys you survival (a replica takes over when the primary dies), read scale (replicas answer reads), and low latency for users in other regions. It does not scale writes, because every replica still applies every write, and it is not a backup, because a bad `DELETE` is copied everywhere in milliseconds. A bank replicates mainly to stay up and lose nothing; a social app mainly to spread the huge read load of feeds.

2. **Sync vs. async.** This is about when the app gets "OK" for a write. With sync, the primary waits until a replica has saved the change, so a failover loses nothing (RPO 0) but every write is a little slower and a slow replica slows everyone; with async, the app gets OK at once and the last few seconds of writes can be lost if the primary dies; semi-sync waits for any one of several replicas, which gives no loss without one slow replica blocking writes. The usual setup is a sync replica in the same region (about 1 ms extra) plus an async replica in another region for disaster recovery. Banks use sync for money; a social app uses async for likes.

3. **Strong vs. eventual consistency.** This is about reads: does a read see the latest write? Strong means yes, as if there were one copy (read from the primary); eventual means a replica may return old data for a while. It's chosen per feature, not per app: a bank reads balances strongly but statements from replicas, a social app shows feeds eventually but always shows you your own post. The useful middle guarantees are read-your-writes, monotonic reads and consistent prefix. Key point: sync vs. async decides durability, while where you send the read decides consistency, and even a sync replica can briefly return old data because it saves the change before it applies it.

4. **Replication lag.** Replicas fall behind because of async replication, busy replicas, big batch writes, or slow networks, and lag shows up as three bugs. You post a comment and it's missing after a refresh (fix: read from the primary for a few seconds after your own write, or carry an LSN token); data goes back in time between refreshes (fix: pin each user to one replica); a reply shows before its post (fix: keep related data on the same partition). Monitor lag and pull replicas out of rotation when they fall too far behind. For a bank, decision reads like the balance always go to the primary.

5. **Failover and split brain.** When the primary dies, the cluster detects it, picks the most up-to-date replica, promotes it, and redirects the app. Agree two numbers with the business first: RTO (how long you can be down) and RPO (how much data you can lose). The dangerous case is split brain, where a primary that was only cut off keeps taking writes while a new one is promoted; a majority quorum and fencing tokens (term numbers) prevent it, and clients retry with idempotency keys so nothing applies twice. Banks fail over automatically within a region but usually decide region failover manually; a social app can automate both.

6. **Sharding basics.** Sharding splits the rows across several databases so each primary handles only a slice of the writes and data. It's the last resort, after a bigger server, tuning, replicas and caching, archiving, and table partitioning, because everything cross-shard gets harder. The big decision is the shard key: it should be in almost every query, spread writes evenly, and keep together what must change together, so `CustomerId` for a bank and `UserId` for a social app. Hash with virtual buckets gives an even spread and easy growth, range keeps ranges cheap but piles new writes on the last shard, and a directory gives full control (a big tenant on its own shard); hot keys like a celebrity or a payroll customer are split or moved to their own shard.

7. **Cross-shard operations.** A good shard key makes most requests single-shard, but some always cross shards and there is no ACID transaction across two primaries. For writes like a transfer from Alice (shard 1) to Bob (shard 2), use a Saga with an outbox instead of 2PC: debit Alice and write the outbox message in one local transaction, credit Bob idempotently, refund Alice if the credit fails for good, and show the money as "pending" in between. For reads, scatter-gather is fine only for rare queries, reports come from a warehouse fed by change data capture, and the social home feed uses hybrid fan-out (push for normal users, pull for celebrities). Lookups and uniqueness on a non-key column, like email or username, go through a global lookup table.

8. **Global IDs, pagination, rebalancing.** Once data is split, three things a single database did for free break. Each shard's own `IDENTITY` counter creates duplicate IDs, so use IDs that need no central counter and are time-ordered: Snowflake (a 64-bit timestamp + machine + sequence) or UUID v7; random UUID v4 works but fragments indexes and can't be sorted. Offset paging (`OFFSET 1000`) gets slower every page and multiplies across shards, so page with a cursor (`WHERE TxId < @lastSeen`), which costs the same on every page and stays stable while new rows arrive. Plan for adding shards from day one with virtual buckets or a directory, because `hash % N` moves almost every key, and move data online: copy, catch up with change data capture, a few seconds of write freeze, flip the map, verify, then delete the old copy.

9. **Leaderless and multi-region.** Two designs drop the single primary to get lower latency and higher availability, at the cost of conflicts. Leaderless stores (Cassandra, DynamoDB-style) write to N replicas and read from several, and R + W > N makes reads overlap the latest write, with read repair and background anti-entropy fixing stale copies. Multi-region writes let every region accept writes, so the same record can change in two places at once: last-write-wins silently drops writes when clocks differ, CRDTs merge counters and sets correctly, and the safest option is a home region per record. A bank keeps one write region per customer and never uses last-write-wins for balances; a social app geo-shards users by region and keeps likes as CRDT counters in every region.

**How sharding changes all of the above:** each shard has its own primary, replicas, sync setting, lag and failover, so outages are partial and monitoring is per shard; strong consistency is easy inside a shard and hard across shards.

**Seven lines to say out loud**
1. "Replication is for availability and read scale; sharding is for write scale. At scale you use both: each shard is replicated."
2. "Sync vs. async is a trade between RPO and write latency: sync in region for money, async across regions for DR."
3. "Replication mode decides durability; read routing decides consistency. Decision reads go to the primary."
4. "I fix replica lag with read-your-writes, sticky replicas and keeping related data together, and I prevent split brain with quorum and fencing."
5. "The shard key is the big decision; cross-shard writes use a Saga with an outbox, never 2PC, and money in between is shown as pending."
6. "With shards I use Snowflake or UUID v7 IDs, cursor paging, and virtual buckets so I can rebalance online."
7. "Multi-region writes bring conflicts: CRDTs for counters, a home region for anything that matters, never last-write-wins for money."

## Contents (full detail)
1. [Why replicate](#1-why-replicate) ✅
2. [Sync vs. async vs. semi-sync](#2-sync-vs-async-vs-semi-sync) ✅
3. [Strong vs. eventual consistency](#3-strong-vs-eventual-consistency) ✅
4. [Replication lag: problems and fixes](#4-replication-lag-problems-and-fixes) ✅
5. [Failover and split brain](#5-failover-and-split-brain) ✅
6. [Sharding basics](#6-sharding-basics) ✅
7. [Cross-shard operations](#7-cross-shard-operations) ✅
8. [Global IDs, pagination, rebalancing](#8-global-ids-pagination-rebalancing) ✅
9. [Leaderless and multi-region](#9-leaderless-and-multi-region) ✅

---

## 1. Why replicate

### In plain words
Replication = keeping **copies of the same data on more than one server**. One server (the **primary**) takes the writes and sends every change to the others (the **replicas**).

### The problem it solves
One database server = three problems:

| Problem | Bank | Social app |
|---|---|---|
| **It dies** → everything is down, maybe data is lost | Nobody can log in or transfer money | App is down |
| **Too many reads** for one machine | Balance checks on payday | 1M people scrolling feeds; reads are ~100× writes |
| **Users far away** → slow | (usually one region) | User in India reads from a US server: ~250 ms per query |

Copies fix all three: a replica can **take over** when the primary dies, **share the reads**, and **sit close** to users in another region.

### Simple example

**Social app: Alice posts "Hello"**
```
Alice ──write "Hello"──► PRIMARY ──log: INSERT post 42──► REPLICA 1
                            │                           ► REPLICA 2
                            ▼
                    saved, returns OK

Bob   ──read feed──► REPLICA 1  → sees "Hello" (once the copy arrives)
Carol ──read feed──► REPLICA 2  → sees "Hello"
```
- 1 server takes the write, 3 servers can answer reads.
- The copy takes a few milliseconds, sometimes seconds. That gap is **replication lag** (section 4).

**Bank: the primary dies**
```
Before:   App ──► PRIMARY (dies 💥)      REPLICA (has every change up to now)

After:    App ──► REPLICA (promoted to new PRIMARY)
```
- Without a replica: the bank is down until the server is fixed, and if the disk is lost, so is the data.
- With a replica: a few seconds of downtime, and the data is still there.
- The open question is **"does the replica have the very last transfer?"** That depends on sync vs. async (section 2).

### The three reasons, side by side

| Reason | What it means | Bank | Social app |
|---|---|---|---|
| **Availability (failover)** | A replica takes over when the primary dies | **Main reason**: must stay up, must not lose transfers | Nice to have |
| **Read scaling** | Spread reads over many replicas | Some (statements, reports) | **Main reason**: feeds are read-heavy |
| **Latency (regions)** | A replica near the user | Rarely | Yes: replica in each region |

### What replication does NOT fix
- **Write scaling.** Every write still goes to the one primary, and every replica has to apply every write too. More replicas ≠ more write capacity. For that you need **sharding** (section 6).
- **Bad writes.** A bug that deletes rows is copied to every replica within milliseconds. Replicas aren't **backups**: you still need point-in-time restore.
- **Freshness.** A replica can be behind. Reading from it can show old data (sections 3–4).

### With sharding
Sharding splits the data (e.g., users A–M on shard 1, N–Z on shard 2). **Each shard is replicated on its own**: every shard has its own primary and replicas.
```
Shard 1 (users A–M):  PRIMARY ──► replica, replica
Shard 2 (users N–Z):  PRIMARY ──► replica, replica
```
So: sharding = more **write** capacity, replication = **survival + read** capacity. Real systems at scale use both.

### Interview line
> "I replicate for availability and read scale: one primary takes the writes, replicas take reads and stand by for failover. Replication doesn't scale writes and isn't a backup; for write scale I shard, and each shard has its own primary and replicas."

---

## 2. Sync vs. async vs. semi-sync

### In plain words
When the primary saves a write, **when does it tell the app "OK"?**
- **Sync:** only after the replica has also saved it.
- **Async:** right away; the replica gets the copy a moment later.
- **Semi-sync:** after **at least one** of several replicas has saved it.

### The problem it solves
Section 1 ended with: *"does the replica have the very last transfer?"* This choice is the answer. It's a trade between **never losing a write** and **fast, always-available writes**.

### Simple example

**Bank, sync: Alice sends $100 to Bob**
```
App ──transfer──► PRIMARY ──copy──► REPLICA
                     │                 │ saved
                     │◄──── ack ───────┘
                     ▼
              OK to the app (after both have it)

Primary dies right after OK → REPLICA already has the transfer → promote it, nothing lost ✅
```
Failure path:
```
REPLICA is slow or down → PRIMARY waits for its ack → every transfer waits ⏳
(no ack at all → writes stall, or the primary drops to async to keep going)
```

**Social app, async: Alice likes a post**
```
App ──like──► PRIMARY ──► OK to the app immediately
                 │
                 └──copy (a few ms later)──► REPLICA

Primary dies BEFORE the copy is sent → promote REPLICA → that like is gone ❌
```
Losing one like is fine. Losing one transfer is not.

**Semi-sync: 1 primary + 2 replicas, wait for any 1**
```
App ──► PRIMARY ──copy──► REPLICA A  (ack ✓)  → OK to the app
                  └─copy──► REPLICA B  (slow, catches up later)
```
One slow replica doesn't block writes, and at least one replica always has every committed write. When failing over, promote **the one that acked** (A).

### Side by side

| | Sync | Async | Semi-sync |
|---|---|---|---|
| **App gets OK after** | Primary + replica saved it | Primary saved it | Primary + any 1 replica saved it |
| **Write latency** | + 1 network round trip (≈1–2 ms in the same region, 50–150 ms across regions) | Lowest | + 1 round trip to the fastest replica |
| **Data lost if the primary dies** | None (**RPO = 0**) | The writes not yet copied (RPO = seconds) | None, if you promote the replica that acked |
| **If a replica is slow/down** | Writes slow down or stall | No effect | Only an issue if *all* replicas are down |
| **Bank** | ✅ Same-region replica | Only for the cross-region copy (DR) | ✅ Good fit |
| **Social app** | Too slow, not needed | ✅ Default | Optional |

**RPO** (recovery point objective) = how much data you can afford to lose on failover. Sync/semi-sync → 0. Async → "the last few seconds".

### The usual real setup
```
Region A (main)                         Region B (disaster recovery)
PRIMARY ──sync──► REPLICA (same region)
   └──────────────async──────────────► REPLICA (other region)
```
- Sync in the same region: cheap (~1 ms), so no data lost on a server failure.
- Async across regions: sync there would add ~100 ms to every write. Accept losing a few seconds only if a **whole region** goes down.
- SQL Server: Always On availability group, synchronous-commit replica in the same region + async replica or geo-replication across regions.

### With sharding
- The choice is made **per shard**: every shard has its own primary, its own replicas, and its own sync/async setting.
- With sync, the **slowest replica of each shard** decides that shard's write speed. More shards = more replicas that can be slow, so watch the p99 per shard.
- Failover happens **one shard at a time**: if shard 2's primary dies, only the users on shard 2 are affected, and only shard 2's async writes are at risk.
- You can mix them: a bank's `Transfers` shards sync, its `AuditLog` or `Notifications` async.

### Interview line
> "It's a trade between RPO and write latency. For money I use a synchronous (or semi-sync) replica in the same region so a server failure loses nothing, plus an async replica in another region for disaster recovery, where we accept a few seconds of RPO. For likes and feeds, async everywhere. With sharding it's set per shard, and failover affects only that shard's users."

---

## 3. Strong vs. eventual consistency

### In plain words
Section 2 was about **writes** (when is a write safe?). This section is about **reads**: when I read, am I guaranteed to see the latest write?
- **Strong:** every read sees the latest committed write, as if there were only one copy.
- **Eventual:** a read may return old data, but if writes stop, all copies **eventually** agree.
- In between are a few useful **middle guarantees** (below) that fix the most annoying cases without paying for full strong.

### The problem it solves
With replicas there are several copies, and they're not updated at the same instant. So "what does a read return?" has more than one answer. You have to **choose, per feature**, how stale a read is allowed to be.

### Simple example

**Bank, strong: Alice checks her balance right after a transfer**
```
10:00:00.000  Alice transfers $100 → PRIMARY: balance 500 → 400
10:00:00.050  Alice reads balance

Strong:   read goes to PRIMARY (or a sync replica)  → 400 ✅
Eventual: read goes to a lagging async replica      → 500 ❌ (she thinks the transfer failed, tries again → sends $200)
```
For a balance used to decide something (can I withdraw? did it go through?), the read must be strong.

**Social app, eventual: Bob likes Alice's post**
```
10:00:00.000  Bob likes → PRIMARY: likes 41 → 42
10:00:00.050  Carol reads the post from REPLICA 2 (100 ms behind) → 41
10:00:00.200  Carol refreshes                                   → 42
```
Carol saw 41 for a fraction of a second. Nobody is harmed → eventual is fine, and it lets every read go to the nearest replica.

### The middle guarantees (from one user's point of view)

| Guarantee | Promise | Breaks when… (social app) | Bank |
|---|---|---|---|
| **Read-your-writes** | You always see **your own** writes | Alice posts a comment, refreshes, and her comment is missing (read hit a lagging replica) | Alice must see her own transfer |
| **Monotonic reads** | You never go **back in time** | Refresh 1 shows 3 comments, refresh 2 shows 2 (different replicas) | A transaction list must not lose rows on refresh |
| **Consistent prefix (causal)** | You see things **in the order they happened** | You see Bob's reply "Congrats!" before Alice's post "I got the job" | Withdrawal shown before the deposit that paid for it |

These are cheap compared with full strong (section 4 shows how to get each one).

### The spectrum

```
Strong ───── causal / consistent prefix ───── read-your-writes, monotonic ───── eventual
fresh, slower, less available                                          fast, always available, may be stale
```

| | Strong | Eventual |
|---|---|---|
| **Read goes to** | Primary (or a sync replica, or a quorum) | Any replica, usually the nearest |
| **Latency** | Higher (often cross-region) | Lowest |
| **If the primary/region is unreachable** | Reads may fail (can't prove they're fresh) | Reads still work, with old data |
| **Use for** | Balances, stock left, seat booked, uniqueness (username taken?) | Likes, view counts, feeds, recommendations, profile photos |

That last-but-one row is the **CAP** trade-off: during a network partition you choose between **consistent** (refuse or wait) and **available** (answer, maybe stale). **PACELC** adds: even with no partition, you choose between **latency** and **consistency**, every request.

### Real example: Cosmos DB's 5 levels
| Level | Means | Example |
|---|---|---|
| Strong | Always the latest | Bank balance |
| Bounded staleness | At most K versions or T seconds behind | Stock ticker that may lag 5 s |
| Session (default) | Read-your-writes + monotonic **within your session** | Social app: you see your own posts |
| Consistent prefix | Never out of order | Chat messages |
| Eventual | Anything goes, cheapest | Like counts |

### One app, both kinds
It's chosen **per feature, not per app**:
- **Bank:** balance and transfer = strong. Monthly statement, spending charts, marketing offers = eventual (read from a replica).
- **Social app:** feed, likes, follower count = eventual. Your own new post = read-your-writes. Username sign-up ("is it taken?") = strong.

### With sharding
- **Strong within one shard is easy:** the shard's primary has all the data for that key (e.g., one account) → read from it.
- **Strong across shards is the hard part.** Each shard has its own primary and its own clock. A read that touches two shards can see shard 1 *after* a write and shard 2 *before* it.
  - Bank: transfer from account A (shard 1) to B (shard 2). A report that reads both shards mid-transfer sees $100 **missing** (gone from A, not yet in B). Fixes are in section 7 (Saga, or keep related data on one shard).
  - Social app: a post on shard 1, its comments on shard 2 → you may see a comment before its post (consistent prefix broken). Fix: shard comments **by post id** so a post and its comments live together.
- Rule of thumb: pick the shard key so that **anything that must be strongly consistent together lives on the same shard**.

### Interview line
> "I choose consistency per feature. Money, stock and uniqueness checks read from the primary, so they're strong; feeds, counters and analytics read from the nearest replica, eventually consistent; and for user-facing writes I add read-your-writes so people always see their own changes. With sharding, strong is easy within a shard and hard across shards, so I pick the shard key to keep things that must agree on the same shard."

---

## 4. Replication lag: problems and fixes

### In plain words
**Replication lag** = how far a replica is behind the primary (in time, or in log position). A read on a lagging replica returns old data. Section 3 named the guarantees; this section is **what goes wrong and how to fix each one**.

### Why replicas fall behind
| Cause | Example |
|---|---|
| **Async replication** | Normal: a few ms behind |
| **Replica is busy** | A heavy report query on the replica slows down applying changes |
| **Big write on the primary** | A batch job updates 10M rows → the replica takes minutes to apply it |
| **Network** | Cross-region link is slow or congested |
| **Applying lags behind receiving** | Even with **sync** replication, the replica has the change in its log but hasn't applied it to the tables yet (SQL Server redo, PostgreSQL `synchronous_commit = on`). Sync stops **data loss**, not **stale reads**. |

### Problem 1: you don't see your own write (read-your-writes)
```
Alice ──post comment──► PRIMARY (saved)
Alice ──reload page───► REPLICA (200 ms behind) → comment missing ❌ → Alice posts it again → duplicate
```
| Fix | How | Trade-off |
|---|---|---|
| **Read your own data from the primary** | Alice's own profile/posts → primary; other people's → replica | Simple; primary takes more reads |
| **Primary for a short time after a write** | After Alice writes, send *her* reads to the primary for ~5 s (flag in the session or a cookie) | Simple; guess the window |
| **Version / LSN token** | The write returns its log position (e.g., LSN 1050). Alice's next read goes to a replica only if it has applied ≥ 1050, else to the primary | Exact; needs the app to carry the token |
| **Update the UI locally** | Show the comment from the client's own state straight away | Hides lag, doesn't fix it |

**Bank:** Alice transfers $100, opens "recent transactions". Fix: that screen reads from the primary right after her write (or uses the token). Her balance always reads from the primary.

### Problem 2: data goes back in time (monotonic reads)
```
Refresh 1 ──► REPLICA A (fresh)  → 3 comments
Refresh 2 ──► REPLICA B (behind) → 2 comments ❌ (a comment "disappeared")
```
| Fix | How |
|---|---|
| **Sticky replica** | Always send a user to the same replica: `replica = hash(userId) % replicaCount` |
| **Token** | Remember the highest position the user has seen; only read from replicas at least that far |

If that replica dies, the user moves to another one and may see a small step back once. Fine for social; for banking history, fall back to the primary.

### Problem 3: things show up out of order (consistent prefix)
```
Alice posts "I got the job!"       → written first
Bob replies "Congrats!"            → written second
Carol's replica applies Bob's reply first (different partitions, different lag)
Carol sees: "Congrats!" … then later "I got the job!" ❌
```
| Fix | How |
|---|---|
| **Keep related writes together** | Store a post and its comments under the same key / partition (by `postId`), so they're replicated in order |
| **Causal tracking** | Each write carries what it depends on; don't show the reply until its parent is visible (more complex, e.g., Cosmos "consistent prefix", version vectors) |

**Bank:** a withdrawal shown before the deposit that paid for it → customer sees a negative balance briefly. Fix: keep one account's ledger on one partition, read it from one place.

### Watch the lag, act on it
| What | Example |
|---|---|
| **Measure it** | SQL Server: `sys.dm_hadr_database_replica_states` (log send queue, redo queue). PostgreSQL: `pg_stat_replication` (replay lag) |
| **Alert** | Lag > 5 s for > 1 min |
| **Pull a lagging replica out of rotation** | Load balancer / app stops sending reads to a replica that's > N s behind |
| **Max staleness per query** | "This screen can be at most 10 s stale" → else go to the primary |

### Bank vs. social, summary
| Read | Bank | Social app |
|---|---|---|
| Your own just-written data | Primary or token | Primary for ~5 s after a write, or UI update |
| Other people's data | — | Any replica, sticky per user |
| Decision reads (balance, stock, username taken) | **Always primary** | Primary |
| History / reports / feeds | Replica, max staleness | Replica |

### With sharding
- **Every shard has its own lag.** Shard 1's replica can be 10 ms behind while shard 2's is 30 s behind (a batch job). The same user can see one part of the page fresh and another stale.
- **Tokens become per shard.** One LSN number doesn't work across shards; carry `{shard1: 1050, shard2: 877}`, or just the token for the shard the write went to.
- **Sticky replica is per shard:** pin the user to one replica *in each shard* they read from.
- **Monitor lag per shard** and pull out lagging replicas per shard.
- **Consistent prefix across shards isn't guaranteed.** A post on shard 1 and its comments on shard 2 replicate independently → choose the shard key so related data lands together (comments sharded by `postId`, ledger entries by `accountId`).

### Interview line
> "Replica lag shows up as three bugs: not seeing your own write, data going back in time, and replies before posts. I fix them with read-your-writes (primary after a write, or an LSN token), sticky replicas, and keeping related data on the same partition. I monitor lag and pull replicas that fall too far behind. With shards each one lags on its own, so tokens and monitoring are per shard."

---

## 5. Failover and split brain

### In plain words
**Failover** = when the primary dies, a replica becomes the new primary and the app starts writing to it. **Split brain** = the bad case where **two servers both think they're the primary** and both accept writes.

### The problem it solves
Replicas only help if someone actually switches to them, quickly and safely. Switch too slowly → long outage. Switch wrongly → lost or conflicting data.

### Two numbers to agree with the business
| | Means | Bank | Social app |
|---|---|---|---|
| **RTO** (recovery time objective) | How long can we be down? | Seconds to a minute | A few minutes is OK |
| **RPO** (recovery point objective) | How much data can we lose? | **0** → sync replica | A few seconds → async is fine |

### The 4 steps
```
1. DETECT    primary misses heartbeats for ~10–30 s
2. CHOOSE    pick the most up-to-date replica (the sync one, or the one with the highest log position)
3. PROMOTE   it becomes the primary and starts accepting writes
4. REDIRECT  the app connects to the new primary (listener / DNS name / proxy updates)
```
- **Automatic:** a cluster manager does it (SQL Server: Windows Server Failover Cluster + AG listener; Azure SQL failover groups; PostgreSQL: Patroni). Fast, but can make mistakes.
- **Manual:** a person decides. Slow, but safer for a whole-region failover (it's often manual, because losing a few seconds of async data is a business decision).

### Simple example

**Bank, happy path (sync replica in the same region)**
```
10:00:00  PRIMARY dies 💥
10:00:15  no heartbeats → cluster promotes the sync REPLICA (it has every committed transfer)
10:00:20  listener points to the new primary → app reconnects, retries in-flight requests
Down ~20 s, nothing lost ✅
```
**Social app, async replica**
```
10:00:00.000  Bob likes a post → PRIMARY saves it → OK
10:00:00.010  PRIMARY dies before sending the like to the replica 💥
10:00:15      REPLICA promoted → Bob's like is gone ❌ (acceptable: RPO = a few seconds)
```

### What goes wrong
| Problem | What happens | Fix |
|---|---|---|
| **Lost writes** | Async replica promoted without the last writes | Sync/semi-sync for data that can't be lost; agree on RPO for the rest |
| **Split brain** | The old primary was only cut off (network), not dead. It comes back still accepting writes → two primaries, data diverges | Quorum + fencing (below) |
| **False failover** | A short network blip or a long GC pause looks like death → needless failover, maybe split brain | Sensible timeouts; require a majority to agree |
| **App still talks to the old primary** | Cached connections or DNS | Use a listener/proxy; short DNS TTL; connection retry logic |
| **In-flight requests** | Transfer sent, connection dropped, no reply → did it commit? | Retry with an **idempotency key** so a retry can't apply it twice |
| **Failback** | The old primary returns with writes the new one doesn't have | It must rejoin **as a replica** and throw away its divergent writes (they're logged for review) |

### Split brain in detail
```
Network splits the two:
   [PRIMARY A]   ✂   [REPLICA B + cluster manager]
       │                        │
  still taking writes      B gets promoted, takes writes too
       │                        │
   balance = 400            balance = 300     → two "truths" ❌
```
**Fixes:**
- **Quorum (majority vote):** use 3 voters (2 nodes + a witness, or 3 nodes). A node may be primary **only while it can reach a majority**. A, cut off alone, sees it has lost the majority and **stops taking writes**.
- **Fencing token (epoch / term number):** every promotion increases a number (term 7 → term 8). Storage and clients reject anything from an older term, so old primary A's writes (term 7) are refused.
- **STONITH** ("shoot the other node in the head"): cut the old primary's power or network before promoting.
- SQL Server: WSFC quorum + a file share or cloud witness does the first one.

### Bank vs. social
| | Bank | Social app |
|---|---|---|
| Same-region failover | Automatic, sync replica, RPO 0 | Automatic, async OK |
| Region failover | Usually **manual**; decide whether to accept losing seconds of transfers (often reconcile from the ledger/outbox after) | Can be automatic |
| After failover | Retry in-flight transfers with idempotency keys; reconcile | Lost likes are ignored |

### With sharding
- **Failover is per shard.** Shard 2's primary dies → only shard 2 fails over; users on shards 1 and 3 never notice. A **partial outage** is better than a full one.
- **The router must learn the new primary.** The shard map (shard → primary address) lives in a coordinator (ZooKeeper/etcd, or the cluster's listener per shard); it must update quickly or requests keep going to the dead node.
- **More shards = more failovers.** 50 shards × 3 nodes = 150 servers → something fails often. Failover must be automatic and tested (game days).
- **Cross-shard work during a failover:** a bank transfer from shard 1 to shard 2 while shard 2 is failing over → the second step fails. The Saga/outbox (section 7) retries it later with the same idempotency key, so it completes once.
- Each shard needs its **own quorum/fencing**, so there's never a split brain within any shard.

### Interview line
> "Failover is detect, choose the most up-to-date replica, promote, redirect. I agree RTO and RPO first: for money RPO is zero, so a sync replica in the same region; region failover is usually a manual business call. The big risk is split brain, which I prevent with a majority quorum and fencing tokens, and clients retry with idempotency keys. With sharding, failover is per shard, so an outage only hits part of the users."

---

## 6. Sharding basics

### In plain words
**Sharding** = splitting one big table's **rows** across several databases (shards). Each shard holds only part of the data and takes only part of the writes. (Replication = same data, many copies. Sharding = different data on each server.)

### The problem it solves
Section 1: replicas don't add **write** capacity; every write still hits one primary. When one primary can't keep up (CPU, disk, size), you split the data so each primary handles a slice.

```
Before:  1 primary, 100% of writes, 10 TB            → maxed out
After:   4 shards, ~25% of writes each, ~2.5 TB each  → each primary has room
         (and each shard still has its own replicas, section 1)
```

### Try these first (sharding is the last resort)
| Option | Helps with | Bank / social |
|---|---|---|
| **Scale up** (bigger server) | Everything, short term | Usually the first move |
| **Indexes / query tuning** | Slow queries | Often the real problem |
| **Read replicas + cache** | Read load | Social feeds |
| **Archive old data** | Size | Bank: move transactions > 7 years to cold storage |
| **Table partitioning** (in one DB) | Size, maintenance | Partition `Transactions` by month: one server, easy drops |

Shard only when **writes or data size** outgrow the biggest server you can buy, because sharding makes every later change harder (sections 7–8).

### The shard key
Every row is placed by its **shard key**. This is the most important decision; changing it later means moving all the data.

A good shard key:
1. **Is in almost every query** → the router knows which one shard to ask (otherwise ask all shards = scatter-gather).
2. **Spreads writes evenly** → no shard gets most of the traffic.
3. **Keeps together what must change together** → one transaction stays on one shard (sections 3–4).
4. **Has many distinct values** → can be split further later.

| | Bank | Social app |
|---|---|---|
| **Shard key** | `CustomerId` (a customer's accounts, balances, ledger on one shard) | `UserId` (a user's posts, profile, followers on one shard) |
| **Why** | "Show my accounts", "my transactions" hit one shard; a transfer between *my own* accounts is one local transaction | "My profile", "my posts" hit one shard |
| **Bad choice** | `TransactionDate` → all of today's writes hit one shard | `Country` → most users in a few countries; few values |
| **Still crosses shards** | Transfer to **another customer** (section 7) | Home feed (posts from 500 people on many shards), comments by others (section 7) |

### The 3 strategies
**Range:** each shard owns a range of the key.
```
CustomerId 1–1M → shard 1    1M–2M → shard 2    2M–3M → shard 3
```
+ Range queries are cheap (IDs 100–200 on one shard). − New customers get the highest IDs → **all new writes hit the last shard** (hot spot).

**Hash:** `shard = hash(key) % N`.
```
hash(customer 42) % 4 = 2 → shard 2
```
+ Spreads writes evenly. − Range queries hit every shard. − **Changing N moves almost every key** (`% 4` → `% 5`). Fix: **consistent hashing** or many **virtual shards** (e.g., 1,024 buckets mapped onto 4 servers; to grow, move whole buckets).

**Directory (lookup table):** a table says where each key lives.
```
Customer 42  → shard 2
Tenant "acme" → shard 7 (a big tenant on its own shard)
```
+ Full control; move one customer/tenant at a time. − The lookup service is in every request's path → must be cached and highly available.

| | Range | Hash | Directory |
|---|---|---|---|
| Even spread | ❌ hot ends | ✅ | ✅ (you decide) |
| Range queries | ✅ | ❌ | depends |
| Add a shard | Split a range | Consistent hashing / buckets | Update the table |
| Used for | Time series, IDs with known spread | Most user/customer data | Multi-tenant SaaS, big tenants |

Hash strategies in depth (naive `% N`, fixed buckets, consistent hashing, with code and examples): [hash-sharding-guide.md](hash-sharding-guide.md).

### Hot partitions
Even a good key can have one value that's far bigger than the rest.
- **Social:** a celebrity with 50M followers. Their posts get millions of likes/comments → their shard melts.
  - Fixes: **split the hot key** (`postId#0..#9` likes counters, sum on read); cache their posts heavily; handle celebrities with a different path (section 7: fan-out on read).
- **Bank:** one corporate customer (payroll for 100k employees on the 1st) → that customer's shard spikes.
  - Fixes: move them to their **own shard** (directory); queue and smooth the payroll batch.

### Routing: how a request finds its shard
```
App ──CustomerId 42──► Router (hash / range / directory lookup) ──► Shard 2 primary (writes)
                                                                 └─► Shard 2 replica (reads)
```
The router can be a library in the app, a proxy (Vitess, ProxySQL), or built into the database (Cosmos DB partition key, Citus, MongoDB).

### How sharding changes sections 1–5
| Section | With sharding |
|---|---|
| 1 Replication | Each shard has its own primary + replicas |
| 2 Sync/async | Chosen per shard; slowest replica per shard sets write latency |
| 3 Consistency | Strong within a shard is easy; across shards is hard |
| 4 Lag | Lag, tokens, sticky replicas and monitoring are per shard |
| 5 Failover | Per shard → partial outages; the router must learn the new primary |

### Interview line
> "Sharding is for write and size limits that replicas can't fix, and it's my last resort after scaling up, tuning, caching and partitioning. The key decision is the shard key: in nearly every query, evenly spread, and keeping what changes together on one shard: `CustomerId` for a bank, `UserId` for a social app. I use hash with virtual buckets for even spread and easy growth, or a directory for multi-tenant, and handle hot keys by splitting them or giving them their own shard."

---

## 7. Cross-shard operations

### In plain words
Anything that needs data from **more than one shard**: a write that changes rows on two shards, or a read that needs rows from many. Inside one shard you have normal transactions and joins; across shards you don't.

### The problem it solves
A good shard key (section 6) makes *most* requests single-shard. The rest still happen, and the database can't give you one ACID transaction across two independent primaries. You have to design for it.

| Kind | Bank | Social app |
|---|---|---|
| **Write across shards** | Alice (shard 1) sends $100 to Bob (shard 2) | Alice follows Bob (both users' follower lists change) |
| **Read across shards** | "All transactions over $10k today" (compliance) | Home feed: posts from 500 people on many shards |
| **Lookup by a non-key column** | Find customer by email or card number | Find user by username |

### A. Writes across shards: the bank transfer

**Why not one transaction?** Shard 1 and shard 2 are different databases.
```
debit Alice on shard 1  ✅ committed
credit Bob on shard 2   💥 shard 2 is down
→ $100 vanished
```

**Option 1: two-phase commit (2PC)**
```
Coordinator → shard 1: PREPARE (lock Alice's row) → YES
Coordinator → shard 2: PREPARE (lock Bob's row)   → YES
Coordinator → both:    COMMIT
```
+ Atomic. − Locks are held while waiting; if the coordinator dies after PREPARE, both rows stay **locked** until it returns. Slow, fragile, poorly supported across cloud databases. Rarely used for this.

**Option 2: Saga + outbox (the usual answer)**: a chain of local transactions, each one safe on its own, with a compensation if a later step fails.
```
Step 1 (shard 1, one local tx):
   Alice balance 500 → 400
   INSERT Transfer T1 status = 'Debited'
   INSERT Outbox "CreditBob T1 $100"           ← same transaction, so it can't be lost

Outbox relay → broker → credit handler

Step 2 (shard 2, one local tx):
   if T1 already processed → skip              ← idempotency (message may arrive twice)
   Bob balance 200 → 300
   INSERT Processed T1
   INSERT Outbox "Credited T1"

Step 3 (shard 1): Transfer T1 status = 'Completed'
```
Failure path:
```
Step 2 fails for good (Bob's account closed):
   shard 2 → Outbox "CreditFailed T1"
   Step 3' (shard 1, compensation): Alice balance 400 → 500, T1 status = 'Refunded'
Step 2 fails for a while (shard 2 failing over, section 5):
   the message waits in the broker and is retried → applied once (idempotency)
```
What it costs:
- **In between, the money is "in flight":** gone from Alice, not yet at Bob. Make it visible honestly: T1 = `Pending`, Alice sees "$100 pending". Reports must count in-flight transfers, or they'll show money missing (section 3).
- It's **at least once + idempotency**, not exactly once.
- Detail on Sagas and outbox: M11 and M12.

**Option 3: avoid it.** Put things that change together on the same shard. A transfer between Alice's **own** accounts is one local transaction, because they're sharded by `CustomerId`. Banks also often use a **ledger**: write one immutable transfer record, then post entries to each account asynchronously.

**Social: Alice follows Bob**: same shape, but simpler, because no compensation is needed for money:
- Shard of Alice: add "Alice follows Bob" (+ outbox event).
- Event → shard of Bob: add "Bob has follower Alice", increment follower count (idempotent).
- For a second, Bob's follower count is off by one. Fine.

### B. Reads across shards

**Scatter-gather:** send the query to every shard, merge the results.
```
"Transactions > $10k today" ──► shard 1, shard 2, shard 3, shard 4 (in parallel) ──► merge, sort, top N
```
− As slow as the **slowest** shard; load on every shard; paging is hard (section 8). OK for rare admin/report queries, not for hot user paths.

**Better for reports: copy the data out.** Stream changes from every shard (CDC / events) into one **analytics store** (data warehouse, search index). Compliance queries run there, a little stale, with no load on the shards.

**Social: the home feed** (the classic cross-shard read)
| | **Fan-out on write** (push) | **Fan-out on read** (pull) |
|---|---|---|
| How | When Bob posts, write the post id into each follower's feed list (Redis/feed table, on the *follower's* shard) | When Alice opens her feed, query the shards of everyone she follows, merge by time |
| Read | Fast: one list, one shard | Slow: scatter-gather over many shards |
| Write | Expensive for big accounts: a celebrity with 50M followers = 50M writes | Cheap: one write |
| Best for | Normal users | Celebrities |

**Usual answer: hybrid.** Push for normal users; for the few celebrities, pull their recent posts at read time and merge them into the pushed feed.

### C. Lookups by a non-key column
Bank shards by `CustomerId`, but login is by **email**. Which shard has `alice@x.com`?

| Option | How | Trade-off |
|---|---|---|
| **Global index / lookup table** | A separate table `email → CustomerId` (itself sharded by email) | Extra write per sign-up; keep it in sync (same outbox pattern) |
| **Scatter-gather** | Ask every shard | Fine for rare admin search, not for login |
| **Put it in the key** | Usernames that are the key | Only works for one access pattern |

**Uniqueness** ("is this username taken?") is the same problem: you can't enforce a unique constraint across shards. Use the global lookup table, sharded by the unique value, with a unique constraint there → **one shard decides**, so it's strong.

### Bank vs. social, summary
| | Bank | Social app |
|---|---|---|
| Cross-shard write | Transfer → Saga + outbox, idempotency, compensation, `Pending` status | Follow → event + idempotent update, no compensation |
| Cross-shard read | Reports → CDC into a warehouse | Home feed → hybrid fan-out |
| Non-key lookup | Email / card number → global lookup table | Username → global lookup table (also for uniqueness) |

### Interview line
> "Cross-shard work is the real cost of sharding, so first I pick a shard key that makes most requests single-shard. For cross-shard writes like a transfer I avoid 2PC and use a Saga with an outbox: debit locally, publish in the same transaction, credit idempotently, compensate if it fails, and show the money as pending in between. For cross-shard reads I keep scatter-gather for rare queries, stream data into a warehouse for reports, and use hybrid fan-out for feeds. Lookups by a non-key column like email go through a global index."

---

## 8. Global IDs, pagination, rebalancing

### In plain words
Three everyday things that a single database handled for free and that break once data is split across shards: **making unique IDs**, **paging through results**, and **moving data when you add shards**.

### A. Global IDs

**The problem:** each shard has its own `IDENTITY` counter, so shard 1 and shard 2 both create transaction `1001`.
```
Shard 1: Transaction 1001 (Alice)     Shard 2: Transaction 1001 (Bob)    → same ID, two rows ❌
```

| Option | How | + | − |
|---|---|---|---|
| **UUID v4** | 128-bit random | No coordination | Random → inserts land all over the index (page splits, fragmentation); not sortable; 16 bytes |
| **UUID v7 / ULID** | Timestamp first, random after | No coordination, **roughly time-ordered** → inserts append, sortable | 16 bytes |
| **Snowflake** | 64-bit: `timestamp (41) + machine id (10) + sequence (12)` | Small (`bigint`), time-ordered, ~4k IDs per ms per machine | Each node needs a unique machine id; clocks must not go backwards |
| **Ranges per shard / hi-lo** | Shard 1 gets 1–1M, shard 2 gets 1M–2M; or each app grabs a block of 1,000 | Small, simple | Someone hands out ranges; gaps |
| **Central ticket server** | One DB hands out IDs | Simple | Single point of failure and a bottleneck |

- **Bank:** transaction ids → Snowflake or UUID v7 (sortable, unique across shards). The public reference shown to customers can be a separate, friendlier code.
- **Social:** post ids → Snowflake (Twitter's original reason for it): sortable by time, so "newest first" is just "highest id first".
- **Bonus:** you can embed the shard in the ID (or the shard key in it) so routing needs no lookup.

### B. Pagination across shards

**Offset paging breaks.** "Page 50 of all transactions, 20 per page" = `OFFSET 1000 LIMIT 20`:
```
Single DB:  skip 1,000 rows, return 20.          (already slow at high offsets)
4 shards:   each shard must return its top 1,020 → merge 4,080 rows → keep 20.  ❌ gets worse every page
```
Also, rows inserted while you page shift everything → duplicates or missed rows.

**Fix: keyset (cursor) paging**: remember where you stopped, not how many you skipped.
```
Page 1:  WHERE CustomerId = 42 ORDER BY TxId DESC LIMIT 20          → last TxId = 9_850
Page 2:  WHERE CustomerId = 42 AND TxId < 9_850 ORDER BY TxId DESC LIMIT 20
```
- Uses the index, same cost on page 1 or page 500; stable while new rows arrive.
- Across shards: ask each shard for `TxId < cursor LIMIT 20`, merge, take 20, return the new cursor.
- Needs a **unique, sortable** key → that's why time-ordered IDs (A) matter.
- Trade-off: no "jump to page 37", only next/previous (fine for feeds and statements).

| | Bank | Social app |
|---|---|---|
| Typical paging | One customer's transactions → **one shard** (key = `CustomerId`), cursor on `TxId` | Home feed → cursor on post id across many shards |
| Admin "all transactions" | From the warehouse, not the shards | — |

### C. Rebalancing (adding shards, moving data)

**When:** shards get full or hot, you add servers, or one big tenant needs its own shard.

**Why `% N` is a trap** (section 6): going from `hash % 4` to `hash % 5` moves ~80% of all keys.

| Approach | How | Moves |
|---|---|---|
| **Virtual buckets** | Fixed 1,024 buckets → map of bucket → server. Add a server = move some whole buckets | Only the buckets you choose |
| **Consistent hashing** | Keys and servers on a ring; each key goes to the next server clockwise | ~1/N of keys |
| **Directory** | Change one row: customer 42 → shard 5 | Exactly what you choose |

**Moving one customer/tenant online (no downtime):**
```
1. COPY      copy customer 42's rows from shard 2 → shard 5 (in the background)
2. CATCH UP  stream new changes (CDC / change feed) from shard 2 → shard 5 until it's ~0 behind
3. CUT OVER  briefly block writes for customer 42 (seconds) → apply the last changes
4. FLIP      directory: customer 42 → shard 5 (routers/caches refresh)
5. VERIFY    compare row counts / checksums; keep shard 2's copy read-only for a while
6. CLEAN UP  delete customer 42 from shard 2
```
Failure path: something goes wrong in steps 3–5 → flip the directory back; the old shard still has everything.

- **Bank:** move a large corporate customer to its own shard (section 6, hot partitions); cut over at a quiet time; reconcile balances before and after.
- **Social:** split an overloaded shard into two by moving half its buckets.

### Interview line
> "Once data is sharded, I generate IDs without a central counter, using Snowflake or UUID v7, so they're unique and time-ordered. I page with cursors, not offsets, because offsets get slower per page and break across shards. I plan rebalancing from day one with virtual buckets or a directory, and move data online: copy, catch up with CDC, brief cutover, flip the map, verify, then delete."

---

## 9. Leaderless and multi-region

### In plain words
Everything so far assumed **one primary per shard**. Two other designs drop that:
- **Leaderless:** no primary; the client writes to several replicas and reads from several (Cassandra, DynamoDB-style).
- **Multi-region writes (multi-leader):** each region has its own primary and accepts writes locally; regions sync with each other.

### The problem it solves
With one primary: if it's in the US, a user in India waits ~250 ms per write, and if the US region is down, nobody can write. Leaderless and multi-leader let **any node or region accept writes**: lower latency, higher availability. The price is **conflicts**.

### A. Leaderless and quorums
```
N = 3 replicas, W = 2, R = 2

Write "likes = 42" → sent to A, B, C → A ✓, B ✓ (C is slow) → 2 acks = W → OK
Read             → ask A and C       → A says 42, C says 41 → take the newest → 42
```
- **Quorum rule: R + W > N** → the nodes you read from always overlap with the nodes that took the latest write, so at least one has it.
- Common settings: N=3, W=2, R=2 (balanced); W=1 (fast writes, weaker); R=1 (fast reads, weaker).
- **Fixing stale copies:** *read repair* (C gets 42 written back during the read), *anti-entropy* (background comparison with Merkle trees), *hinted handoff* (if C is down, another node holds C's writes and passes them on later).
- Caveat: quorums still have edge cases (concurrent writes, sloppy quorums) → not the same as strong/linearizable.

### B. Multi-region writes and conflicts
```
Region US                               Region EU
Alice edits bio → "Engineer"            Alice (on another device) → "Senior engineer"
        └──────── async replication ─────────┘
Both regions now have two different values → which one wins?
```

| Conflict strategy | How | Good for | Danger |
|---|---|---|---|
| **Last write wins (LWW)** | Highest timestamp wins | Profile fields, settings | Clock skew → a real write is **silently dropped** |
| **Version vectors** | Detect that the writes were concurrent; keep both, let the app/user merge | Shopping carts, docs | App must handle siblings |
| **CRDTs** | Data types that always merge correctly (counters, sets) | Likes, view counts, "who's online" | Only some data fits |
| **Avoid it** | Each record has one **home region** that takes its writes | Most things, especially money | Writes from far away are slower |

### C. Multi-region options, simplest first
| Option | How | Writes | Use |
|---|---|---|---|
| **Single primary region** | All writes to one region; read replicas everywhere | Slow from far away; region outage = no writes until failover | Most systems; banks |
| **Home region per user (geo-sharding)** | Shard key includes region: Indian users' data lives and is written in India | Local for most users; no conflicts | Social apps, SaaS, data residency (GDPR) |
| **Multi-leader** | Every region writes; async sync; resolve conflicts | Local everywhere | Counters, collaborative data |
| **Globally consistent DB** | Consensus across regions (Spanner, CockroachDB, Cosmos strong) | Each write waits for a majority of regions (~100 ms+) | Global money-like data when you can pay the latency |

### Bank vs. social
| | Bank | Social app |
|---|---|---|
| Leaderless / LWW for balances | **Never**: a dropped write = wrong money | — |
| Multi-region | Single primary region (or home region per customer) + async DR replica; region failover is manual (section 5) | Home region per user; likes and view counts as **CRDT counters** in every region; profile fields LWW |
| Why | Correctness over latency | Latency and availability over perfect freshness |

### With sharding
- **Geo-sharding is sharding with region in the key**: `region + UserId` → each region owns its users' shards. Most requests stay local and there are no write conflicts.
- Data residency rules ("EU data stays in the EU") are met by the shard map.
- Cross-region operations (an Indian user follows a US user) become **cross-shard operations** (section 7): event + idempotent update.
- Leaderless stores (Cassandra, DynamoDB) partition by key **and** replicate each partition to N nodes: sharding and replication in one system.

### Interview line
> "Leaderless systems write to N nodes and use R + W > N so reads overlap the latest write, with read repair and anti-entropy fixing stale copies. Multi-region writes buy latency and availability but bring conflicts; LWW silently loses writes, so I use CRDTs for counters and a home region per record for anything that matters. For a bank I keep one write region per customer; for a social app I geo-shard users by region and use CRDT counters for likes."
