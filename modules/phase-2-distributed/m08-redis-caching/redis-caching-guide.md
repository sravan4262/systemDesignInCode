# Redis and distributed caching

One guide for M8. Two running examples:
- **Bank:** product info, branch lists, exchange rates; balances must be current.
- **Social app:** profiles, post bodies, like counts, feeds; a few seconds stale is fine.

## Summary (read this before an interview)

1. **Why a distributed cache.** An in-process cache answers in about 100 ns, but every server has its own copy, so copies disagree after an update and are empty after a deploy. Redis answers in about 1 ms with one shared copy for all servers. The health metric is the **hit ratio**: at 95% one read in 20 reaches the DB; if it drops to 80%, DB load quadruples. For the very hottest keys, put a small in-process cache in front of Redis (two levels, `HybridCache`).

2. **Caching patterns.** Cache-aside is the default: read the cache, on a miss read the DB and fill the cache, and on a write update the DB then delete the key. The DB stays the source of truth and the app still works when Redis is down. Write-through writes the cache and DB together (always fresh, slower writes, caches unread data); write-around writes only the DB; write-behind writes the cache and flushes to the DB later, which is fast but loses unflushed writes, so it's for like counts and never for money.

3. **TTL and eviction.** Every key gets a TTL with jitter (10 min ± 1 min), so keys don't all expire at once. The TTL is the maximum staleness; invalidation does the real work. When memory is full, `allkeys-lru` evicts the least recently used keys (approximately, by sampling); if Redis also holds data you can't lose, such as rate limits or locks, use `noeviction` or a separate instance.

4. **Data structures and atomic operations.** Redis runs commands one at a time on a single thread, so each command is atomic. `INCR` gives counters, hashes store objects field by field, sets give "who liked this", sorted sets give leaderboards and top-N, `SET key value NX EX 30` gives a simple lock, and a Lua script runs several steps as one atomic unit.

5. **Invalidation.** On a write, update the DB first, then delete the key. Deleting beats updating because two writers setting different values can leave the older one in the cache. One race remains: a slow reader that read the old value can put it back after the delete; the TTL caps it, and a delayed second delete or a version check fixes it. Make the delete reliable by driving it from an outbox or CDC, and never cache values that must be current, like balances.

6. **Failure modes.** A hot key expires and thousands of requests hit the DB at once (**stampede**): fix with single-flight (one request reloads, the rest wait), early refresh, or serving stale. Many keys expire together or a cold restart empties the cache (**avalanche**): fix with jittered TTLs, warm-up and DB protection. Requests for ids that don't exist always miss (**penetration**): cache "not found" briefly or use a Bloom filter. One key gets most of the traffic and overloads one node (**hot key**): local cache in front, copies of the key, or split counters.

7. **Distributed rate limiting.** In-process limiters multiply by the number of servers, so the count must be shared. A token bucket per client lives in Redis as a Lua script that refills and takes a token atomically. Return 429 with Retry-After; if Redis is down, fail open with a local fallback limit.

8. **When Redis is down.** Use short timeouts (milliseconds, not the 5 s default), one shared connection, and catch failures to fall back to the DB. Protect the DB from the sudden load with a local cache, single-flight and a circuit breaker. Decide per use: a cache falls back to the DB, a rate limiter fails open, a lock fails closed. For availability, run a replica with automatic failover (async, so the last writes can be lost) or Redis Cluster (16,384 slots across nodes).

**Lines to say out loud**
1. "Cache-aside by default: DB is the source of truth, delete the key on write, jittered TTL on every key, and I watch the hit ratio."
2. "Delete, don't update; the remaining slow-reader race is capped by the TTL and fixed with a delayed double delete or versioning."
3. "Stampede → single-flight and early refresh; avalanche → jitter and warm-up; penetration → cache the miss or a Bloom filter; hot key → local cache or key copies."
4. "Rate limits need shared state: a token bucket per client as a Redis Lua script."
5. "If Redis is down the app must still work: short timeouts, fall back to the DB, and protect the DB with single-flight and a circuit breaker."

## Contents
1. [Why a distributed cache](#1-why-a-distributed-cache)
2. [Caching patterns](#2-caching-patterns)
3. [TTL and eviction](#3-ttl-and-eviction)
4. [Data structures and atomic operations](#4-data-structures-and-atomic-operations)
5. [Invalidation](#5-invalidation)
6. [Failure modes](#6-failure-modes)
7. [Distributed rate limiting](#7-distributed-rate-limiting)
8. [When Redis is down](#8-when-redis-is-down)

---

## 1. Why a distributed cache

### In plain words
A cache keeps a copy of data that's slow or expensive to get (a DB query, an API call) somewhere fast, so most reads never reach the DB.

### In-process vs. Redis
```
In-process (MemoryCache):              Redis (shared):
Server 1 [cache] ─┐                    Server 1 ─┐
Server 2 [cache] ─┼─► DB               Server 2 ─┼─► [Redis] ─► DB
Server 3 [cache] ─┘                    Server 3 ─┘
```

| | In-process | Redis | Two levels (`HybridCache`) |
|---|---|---|---|
| Speed | ~100 ns | ~1 ms (network) | Local first, then Redis |
| Copies | One per server → disagree after an update | One shared copy | Local copies cleared via pub/sub |
| After a deploy | Empty (cold) | Still warm | Redis still warm |
| Use for | Small, rarely changing data (country list) | Most shared data | The very hottest keys |

### Hit ratio
```
hit ratio = hits / (hits + misses)
95% → 1 in 20 reads hits the DB        80% → 1 in 5 → 4× the DB load
```
Watch it on a dashboard. A sudden drop (deploy, eviction, bad key design) is an early warning that the DB is about to get hammered.

### Interview line
> "I use Redis as a shared cache so every server sees the same data and it survives deploys, with a small local cache in front for the hottest keys. The hit ratio is the metric I watch."

---

## 2. Caching patterns

### Cache-aside (the default)
```
READ:   app → cache? ── hit ──► return
                     └─ miss ─► DB → SET cache (with TTL) → return
WRITE:  app → UPDATE DB → DELETE cache key
```
```csharp
public async Task<Product> GetProduct(int id)
{
    var key = $"product:{id}";
    var cached = await _redis.StringGetAsync(key);
    if (cached.HasValue) return JsonSerializer.Deserialize<Product>(cached!)!;

    var product = await _db.Products.FindAsync(id);                       // miss → DB
    await _redis.StringSetAsync(key, JsonSerializer.Serialize(product),
        TimeSpan.FromMinutes(10 + Random.Shared.Next(0, 2)));              // TTL with jitter
    return product!;
}

public async Task UpdatePrice(int id, decimal price)
{
    await _db.Products.Where(p => p.Id == id)
        .ExecuteUpdateAsync(s => s.SetProperty(p => p.Price, price));     // 1. DB first
    await _redis.KeyDeleteAsync($"product:{id}");                          // 2. then delete
}
```

### All five patterns
| Pattern | How it works | + | − | Use for |
|---|---|---|---|---|
| **Cache-aside** | App reads cache, loads DB on a miss; write = update DB, delete key | DB is the source of truth; works when Redis is down; caches only what's read | First read after a miss is slow; delete race (section 5) | Most things |
| **Read-through** | The cache library loads from the DB on a miss (`HybridCache.GetOrCreateAsync`) | Same, less code | Same | Same |
| **Write-through** | Write cache **and** DB together | Always warm and fresh | Every write slower; caches unread data | Data read right after it's written (profile, settings) |
| **Write-around** | Write DB only; cache fills on the next read | No cache churn | First read is a miss | Write-once, rarely read (logs, audit) |
| **Write-behind** | Write cache; flush to DB later in batches | Very fast writes, absorbs bursts | **Loses unflushed writes** if Redis dies | Like/view counts. **Never money.** |

**Cache-aside vs. write-through:** cache-aside caches only what's actually read and keeps working if Redis is down, but the first read is a miss. Write-through keeps the cache always fresh, but every write pays twice and you cache things nobody reads.

| | Bank | Social app |
|---|---|---|
| Cache-aside | Product info, branch list, exchange rates | Profiles, post bodies |
| Write-through | User settings | Your own profile right after editing |
| Write-behind | ❌ never | Like and view counts |
| Don't cache | **Balances**, available credit | Arbitrary search results (low hit ratio) |

### Interview line
> "Cache-aside by default, because the DB stays the source of truth and Redis being down only makes things slower. Write-through when data is read right after it's written; write-behind only for counters where losing a few is fine."

---

## 3. TTL and eviction

### TTL (time to live)
- **Every key gets a TTL.** It's the safety net: even if an invalidation is missed, the wrong value lives at most one TTL.
- **Add jitter:** `10 min + random(0–2 min)`. Without it, keys loaded together (after a deploy or warm-up) expire together → avalanche (section 6).
- **Pick it by how stale the data can be:** exchange rate 1 min, product description 1 hour, country list 1 day.

### Eviction (when memory is full)
| Policy | Evicts | Use when |
|---|---|---|
| `allkeys-lru` | Least recently used key, any key | **Pure cache** (the usual choice) |
| `allkeys-lfu` | Least frequently used | A few keys are always hot |
| `volatile-lru` | LRU among keys **with** a TTL | Mixed: keys without a TTL are kept |
| `noeviction` | Nothing; writes fail when full | Redis holds data you can't lose (rate limits, locks, sessions) |

- Redis's LRU is **approximate**: it samples a few keys (5 by default) and evicts the oldest of those. Cheap, good enough.
- Don't mix a throwaway cache and must-keep data in one instance: an eviction could drop a lock. Use **two instances**.

### Interview line
> "Every key has a jittered TTL as the staleness cap. A pure cache uses `allkeys-lru`; anything I can't lose, like rate-limit state or locks, goes in a separate instance with `noeviction`."

---

## 4. Data structures and atomic operations

### Why commands are atomic
Redis executes commands **one at a time** on a single thread. `INCR likes:42` from 1,000 servers at once gives exactly +1,000: no lost updates, no locks needed.

| Structure | Commands | Bank | Social app |
|---|---|---|---|
| **String** | `GET`, `SET`, `INCR`, `SET … NX EX` | Cached JSON of a product | Like counter `INCR likes:post:42` |
| **Hash** | `HSET`, `HGET`, `HINCRBY` | Exchange rates: `HGET rates USD` | Profile fields: `HSET user:42 name "Alice"` |
| **Set** | `SADD`, `SISMEMBER`, `SCARD` | Devices seen for a customer | Who liked a post: `SADD likes:42 user:7` (no double likes) |
| **Sorted set** | `ZADD`, `ZINCRBY`, `ZREVRANGE` | Top merchants by volume | Leaderboard / trending posts: `ZREVRANGE trending 0 9` |
| **List** | `LPUSH`, `LRANGE`, `LTRIM` | Recent transactions preview | A user's feed: push post ids, trim to 500 |

### Simple lock
```
SET lock:order:42 <ownerId> NX EX 30     → OK = you hold it; nil = someone else does
... do the work ...
release with a Lua script: delete only if the value is still <ownerId>
```
- `NX` = only if not exists, `EX 30` = auto-expire so a crashed holder doesn't block forever.
- Release with check-and-delete, or you may delete a lock that expired and was taken by someone else.
- For correctness-critical locks, add a **fencing token** (section 5 of the replication guide): a Redis lock alone isn't safe across failover.

### Lua scripts
Several steps as **one atomic unit** (nothing else runs in between): "check the count, then increment if under the limit", "release the lock only if I own it". Used for the rate limiter in section 7.

### Interview line
> "Redis commands are atomic because it runs them one at a time, so `INCR` makes a safe counter and sorted sets make leaderboards. For multi-step logic I use a Lua script, and locks use `SET NX EX` with an owner check on release."

---

## 5. Invalidation

### Delete, don't update
Two writers update the DB, then each **sets** the cache:
```
Writer A: DB price = 10 ───────────────────────────────► SET cache = 10   (A is slow)
Writer B:            DB price = 12 ─► SET cache = 12
Result:   DB = 12, cache = 10 ❌ (wrong until the TTL)
```
Deleting has no "which value wins": the next reader loads whatever is in the DB.

### DB first, then delete
```
Delete first:  DELETE cache → a reader misses, reads the OLD DB value, caches it → writer updates DB
Result:        cache = old ❌
```

### The race that's still left: the slow reader
```
Reader:  miss → reads DB (price = 10) ................................ SET cache = 10 ❌
Writer:                           DB price = 12 → DELETE cache
Result:  the reader's SET lands after the delete → the old value is back
```
Needs a miss, a slow reader and a write in the same window: rare, but real.

| Fix | How |
|---|---|
| **TTL caps it** | The wrong value lives at most one TTL (the baseline) |
| **Delayed double delete** | Delete, then delete again ~1 s later, after any slow reader has finished |
| **Version check** | Store a version with the value; a SET only succeeds if its version ≥ the cached one (Lua) |
| **Short TTL on hot, change-prone keys** | Less staleness, more DB reads |

### Making the delete reliable
The app crashes after updating the DB but **before** the delete → stale until the TTL.
- **Outbox / CDC:** the DB change emits an event; a worker deletes the key. At least once, and deleting twice is harmless.
- **Local caches on many servers:** publish "product:42 changed" on Redis pub/sub so every server clears its own copy.

### What not to cache
| Don't cache | Why |
|---|---|
| Balances, stock at checkout | Must be **current**; a cache is eventually consistent |
| Arbitrary search queries | Every query differs → low hit ratio, wasted memory |

### Interview line
> "Update the DB, then delete the key. Deleting avoids two writers racing to set different values. One race remains, a slow reader re-caching the old value after the delete, so the TTL caps it and for hot keys I add a delayed second delete or a version check. I drive the delete from the outbox or CDC so a crash can't skip it, and I never cache values that must be current."

---

## 6. Failure modes

### Stampede (dogpile)
A **hot key expires** and thousands of requests miss at the same instant → all of them query the DB.
```
10:00:00  key "trending" expires
10:00:00  5,000 requests miss → 5,000 identical DB queries → DB CPU 100% 💥
```
| Fix | How |
|---|---|
| **Single-flight (lock)** | First request takes `SET lock:trending NX EX 5` and reloads; the others wait briefly or get the stale value |
| **Early refresh** | Refresh in the background before the TTL ends (e.g., at 80% of the TTL), so it never expires under load |
| **Serve stale** | Keep the old value a bit longer and return it while one request reloads |

`HybridCache` does single-flight for you within one server.

### Avalanche
**Many keys expire at once**, or Redis restarts empty → the whole cache misses together.
| Fix | How |
|---|---|
| **Jittered TTLs** | Spread expiry times |
| **Warm-up** | Preload the hot keys before sending traffic after a restart or deploy |
| **Protect the DB** | Rate-limit DB calls, single-flight, circuit breaker |
| **Replica / persistence** | Redis comes back warm instead of empty |

### Penetration
Requests for **ids that don't exist** (bugs or attackers): never in the cache, never in the DB → every request hits the DB.
| Fix | How |
|---|---|
| **Cache "not found"** | Store a short-lived (e.g. 1 min) null marker for the missing id |
| **Bloom filter** | A compact "definitely not present / maybe present" check before the DB |
| **Validate input** | Reject impossible ids early |

### Hot key
One key gets most of the traffic (a celebrity's post) → the one Redis node holding it maxes out.
| Fix | How |
|---|---|
| **Local cache in front** | Each app server keeps the hot value for a few seconds |
| **Key copies** | `post:42#0` … `post:42#9` on different nodes; read a random one |
| **Split counters** | `likes:42#0..#9`, `INCR` a random one, sum on read |

### Bank vs. social
| | Bank | Social app |
|---|---|---|
| Stampede | Exchange-rate key at market open → single-flight + early refresh | Trending list → early refresh |
| Avalanche | Morning warm-up of product/branch data | Jitter on profile TTLs |
| Penetration | Account-lookup probes → validate + cache "not found" | Bots hitting deleted post ids → cache "not found" |
| Hot key | Rare | Celebrity posts → local cache + split counters |

### Interview line
> "Stampede is a hot key expiring under load: single-flight and early refresh. Avalanche is mass expiry or a cold restart: jittered TTLs and warm-up. Penetration is lookups for things that don't exist: cache the miss or use a Bloom filter. A hot key overloads one node: local cache in front, key copies, or split counters."

---

## 7. Distributed rate limiting

### The problem
"100 requests per minute per client" with an in-process limiter on 10 servers = up to **1,000** per minute, because each server counts alone. The count must be **shared**.

### Token bucket in Redis
Each client has a bucket of N tokens that refills at a steady rate; each request takes one; empty → 429.
```lua
-- KEYS[1] = bucket key   ARGV = capacity, refill per second, now (seconds)
local b = redis.call('HMGET', KEYS[1], 'tokens', 'ts')
local tokens = tonumber(b[1]) or tonumber(ARGV[1])
local ts     = tonumber(b[2]) or tonumber(ARGV[3])
tokens = math.min(tonumber(ARGV[1]), tokens + (tonumber(ARGV[3]) - ts) * tonumber(ARGV[2]))  -- refill
local allowed = tokens >= 1
if allowed then tokens = tokens - 1 end                                                      -- take
redis.call('HSET', KEYS[1], 'tokens', tokens, 'ts', ARGV[3])
redis.call('EXPIRE', KEYS[1], 120)
return allowed and 1 or 0
```
- **Lua** makes refill + check + take atomic; without it, two servers could both take the last token.
- Several rules (per second **and** per day)? Check all, then take all, in **one** script. In Redis Cluster, put a client's keys on one slot with a hash tag: `{client42}:sec`, `{client42}:day`.
- Return **429 + `Retry-After`**.

### Where to enforce
| Layer | Good for |
|---|---|
| **API gateway** (Azure APIM, etc.) | Per IP / subscription / JWT claim, quotas: request-level limits with no business data |
| **App + Redis** | Limits that need business data ("5 transfers per hour per account") |

**Redis down → fail open** with a local per-server fallback limit (better to allow slightly too much than to block every customer).

### Interview line
> "In-process limits multiply by the number of servers, so I keep a token bucket per client in Redis and update it with a Lua script, so refill and take are atomic. Request-level limits go in the gateway; business limits in the app. If Redis is down I fail open with a local fallback."

---

## 8. When Redis is down

### What goes wrong
- **Default timeouts (seconds)** → every request waits on Redis → threads pile up → the app is down even though the DB is fine.
- **All reads fall through to the DB at once** → the DB falls over (an avalanche caused by the outage).

### What to do
| Step | How |
|---|---|
| **Short timeouts** | Connect/sync timeouts in milliseconds (e.g. 100–250 ms), not the 5 s default |
| **One shared connection** | A single `ConnectionMultiplexer` (singleton), never one per request |
| **Catch and fall back** | Redis error → read from the DB, don't fail the request |
| **Circuit breaker** | After N failures, stop calling Redis for 30 s, then test with one call ("stop calling, test periodically") |
| **Protect the DB** | Local in-process cache, single-flight, bulkhead (cap concurrent DB calls) |

### Decide per use
| Use of Redis | If Redis is down | Why |
|---|---|---|
| Cache | Fall back to the DB (slower) | DB is the source of truth |
| Rate limiter | **Fail open** (local fallback limit) | Don't block every customer |
| Lock | **Fail closed** (don't do the work) | Doing it twice could be wrong |
| Session store | Users may need to log in again | Or keep sessions in a durable store |

### High availability
| Setup | How | Watch out for |
|---|---|---|
| **Replica + Sentinel / managed failover** (Azure Cache for Redis Standard/Premium) | Primary + replica; promoted automatically | Replication is **async** → the last writes can be lost |
| **Redis Cluster** | Data split over **16,384 slots** across several primaries, each with replicas | Multi-key commands need the keys in one slot (hash tags) |
| **Persistence** (RDB snapshots / AOF log) | Restart warm instead of empty | AOF every second → up to 1 s lost |

Plan for a **cold cache** anyway: warm-up, jitter, DB protection.

### Bank vs. social
| | Bank | Social app |
|---|---|---|
| Cache down | Slower, balances unaffected (never cached) | Slower feeds; serve from DB + local cache |
| Rate limiter down | Fail open, but keep fraud limits in the DB/app | Fail open |
| Locks | Fail closed | Fail closed |

### Interview line
> "Redis going down must make the app slower, not broken: millisecond timeouts, one shared connection, fall back to the DB, and a circuit breaker. Then protect the DB with a local cache, single-flight and a bulkhead. Caches fall back, rate limiters fail open, locks fail closed. For availability I use a replica with automatic failover or Redis Cluster, knowing replication is async."
