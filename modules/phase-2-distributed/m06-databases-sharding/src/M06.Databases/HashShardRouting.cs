using System.IO.Hashing;
using System.Text;

namespace M06.Databases;

// Hash-based sharding: the shard comes from MATH on the key, not from a per-key lookup table.
// Fits many small, similar keys (e.g. 800M chats). Compare with ShardRouting.cs (directory, per tenant).
// Top 3 to know: hash % N (why it fails) → fixed buckets (databases) → consistent hashing (caches, clusters).

// 1) A STABLE hash: same key → same number on every server, after every restart.
//    ❌ Never string.GetHashCode(): randomised per process → same chat lands on different shards.
public static class StableHash
{
    public static uint Of(string key) => XxHash32.HashToUInt32(Encoding.UTF8.GetBytes(key));
}

// 2) NAIVE: shard = hash % N
//
// DESIGN TIME
// 1. Size it:   e.g. 20k writes/s and 8 TB; one shard handles ~5k writes/s and 2 TB comfortably
//               → 4 shards needed → create 8 (room for 2–3 years of growth)
// 2. Create:    8 databases, each with its own primary + replicas
// 3. Store:     the ordered list in app config, connection strings in Key Vault
//
// RUNTIME (every request)
// 4. Request for userId 42
// 5. hash("42") % 8 = 5  →  "s5"
// 6. s5's connection     →  write to s5's primary, or read from s5's replica
//
// ❌ THE PROBLEM: adding a shard later. The hash doesn't change, the % N does,
//    so the same hash points to a different shard and the data must be MOVED there.
//    userId 42 → hash 1,000,003:  % 4 = 3 → s3,  % 5 = 3 → s3   ✅ stays
//    userId 77 → hash 2,000,010:  % 4 = 2 → s2,  % 5 = 0 → s0   ❌ app looks in s0, data is in s2
//    A key stays only if hash % 4 == hash % 5 → about 1 in 5 → ~80% of all rows must be copied,
//    while live, with every app server switching from % 4 to % 5 at the same moment.
//    Fix → 3) fixed buckets: key → hash % 1024 → bucket (never changes) → bucket → shard table
//    (only the table changes; adding a 5th shard moves ~205 of 1,024 buckets, ~20%, the minimum).
public class NaiveHashShardResolver(IReadOnlyList<string> shards)
{
    public string Resolve(string key) => shards[(int)(StableHash.Of(key) % (uint)shards.Count)];
}

// 3) ✅ FIXED BUCKETS: bucket = hash % 1024 (fixed forever), shard = table[bucket]
//
// DESIGN TIME
// 1. Pick a fixed bucket count much bigger than you'll ever need in shards: 1,024 (Redis Cluster: 16,384)
// 2. Create the shards you need today (e.g. 4), each with its own primary + replicas
// 3. Fill the table ONCE: table[b] = shards[b % 4] → 1,024 entries, each shard owns 256
//    (1,024 small rows, 4 distinct values; stored in config / a control DB, cached in memory)
// 4. Store the bucket on every data row: Users(UserId, Bucket, …) → moving a bucket = WHERE Bucket = 138
//
// RUNTIME (every request), no shard count anywhere
// 5. userId 77 → hash 2,000,010 → % 1024 = 138 → table[138] = "s2" → s2's primary / replica
//
// ✅ ADDING A SHARD (4 → 5): the formula stays % 1024, so every key keeps its bucket; only the table changes.
//    s4's fair share = 1024 / 5 = 204 buckets → take 51 from each of s0–s3 (256 → 205 each)
//    userId 77 → bucket 138: table[138] = s2 → s4   moved (bucket 138 was chosen)
//    userId 42 → bucket 579: table[579] = s3 → s3   stays
//    Move one bucket at a time: copy → catch up (CDC) → pause its writes for seconds → flip table[b] → delete old rows.
//    ~20% of data moves (the minimum: the new shard must own 1/5), in an order you choose, and can be undone
//    by flipping the entry back. Naive % N moves ~80%, all at once.
//    ❌ Never route with bucket % shardCount at runtime: that's naive again; only the table knows what moved.
public class BucketShardResolver
{
    public const int BucketCount = 1024;               // fixed forever: pick it much bigger than your max shard count
    private readonly string[] _bucketToShard = new string[BucketCount];
    private readonly Lock _writeLock = new();

    public BucketShardResolver(IReadOnlyList<string> shards)
    {
        for (var b = 0; b < BucketCount; b++)
            _bucketToShard[b] = shards[b % shards.Count];  // spread buckets evenly at the start
    }

    public static int BucketOf(string key) => (int)(StableHash.Of(key) % BucketCount);

    // Hot path: hash + one array read. No database, no cache. (Reading one array slot is atomic.)
    public string Resolve(string key) => _bucketToShard[BucketOf(key)];

    // Plan for adding a shard: take an equal share of buckets from every existing shard.
    // Returns the moves; the DATA copy happens before you apply them (Session 9: rebalancing).
    public List<(int Bucket, string From, string To)> PlanAddShard(string newShard)
    {
        var shardCountAfter = _bucketToShard.Distinct().Count() + 1;
        var target = BucketCount / shardCountAfter;        // buckets the new shard should own

        return _bucketToShard
            .Select((shard, bucket) => (Bucket: bucket, From: shard))
            .GroupBy(x => x.From)
            .SelectMany(g => g.Take(target / (shardCountAfter - 1)))   // a fair slice from each shard
            .Select(x => (x.Bucket, x.From, newShard))
            .ToList();
    }

    // Apply ONE move after its data has been copied (and writes to it paused or double-written).
    public void MoveBucket(int bucket, string toShard)
    {
        lock (_writeLock) _bucketToShard[bucket] = toShard;
    }
}

// 4) ✅ CONSISTENT HASHING (ring + virtual nodes): no table at all. Servers and keys are hashed onto
//    the same 0..2^32 ring; a key belongs to the first server point clockwise from it.
//    Adding a server only takes the keys just before its points (~1/N). Virtual nodes (150 points per
//    server) keep the spread even. (Cassandra, DynamoDB, cache clusters.)
public class ConsistentHashRing
{
    private const int VirtualNodes = 150;
    private (uint[] Points, string[] Owners) _ring = ([], []);   // sorted points + owner of each; swapped whole
    private readonly Lock _writeLock = new();

    public ConsistentHashRing(IEnumerable<string> shards)
    {
        foreach (var shard in shards) Add(shard);
    }

    // Hot path: hash the key, binary-search the first point >= it, wrap past the end to point 0.
    public string Resolve(string key)
    {
        var (points, owners) = _ring;                              // one snapshot, safe while Add runs
        var i = Array.BinarySearch(points, StableHash.Of(key));
        if (i < 0) i = ~i;                                         // not exact → index of the next bigger point
        return owners[i == points.Length ? 0 : i];
    }

    public void Add(string shard) => Rebuild(shard, add: true);
    public void Remove(string shard) => Rebuild(shard, add: false);  // its keys go to the next servers clockwise

    // Writes build a new sorted ring and swap it in, so readers never see a half-built one.
    private void Rebuild(string shard, bool add)
    {
        lock (_writeLock)
        {
            var entries = _ring.Points.Zip(_ring.Owners).Where(e => e.Second != shard).ToList();
            if (add)
                entries.AddRange(Enumerable.Range(0, VirtualNodes)
                    .Select(v => (StableHash.Of($"{shard}#{v}"), shard)));
            entries.Sort((a, b) => a.First.CompareTo(b.First));
            _ring = (entries.Select(e => e.First).ToArray(), entries.Select(e => e.Second).ToArray());
        }
    }
}

// 5) MEASURE: what fraction of keys change shard when going from 4 to 5 shards?
//    Measured (100,000 keys): naive hash % N moved 79.8%; fixed buckets moved 19.8% (the minimum: 1/5);
//    consistent hashing moved 20.5% (about 1/5; virtual nodes keep each shard within ~10% of even).
public static class HashShardingExperiment
{
    public static (double NaiveMoved, double BucketsMoved, double RingMoved) FourToFive(int keyCount = 100_000)
    {
        var keys = Enumerable.Range(0, keyCount).Select(i => $"chat-{i}").ToList();
        string[] four = ["s0", "s1", "s2", "s3"];
        string[] five = ["s0", "s1", "s2", "s3", "s4"];

        // Naive: just change N.
        var naive4 = new NaiveHashShardResolver(four);
        var naive5 = new NaiveHashShardResolver(five);
        var naiveMoved = keys.Count(k => naive4.Resolve(k) != naive5.Resolve(k));

        // Buckets: same 4-shard start, then move only the planned buckets to s4.
        var buckets = new BucketShardResolver(four);
        var before = keys.ToDictionary(k => k, buckets.Resolve);
        foreach (var (bucket, _, to) in buckets.PlanAddShard("s4"))
            buckets.MoveBucket(bucket, to);
        var bucketsMoved = keys.Count(k => before[k] != buckets.Resolve(k));

        // Ring: same 4-shard ring, then add s4; only keys just before s4's points move.
        var ring = new ConsistentHashRing(four);
        var ringBefore = keys.ToDictionary(k => k, ring.Resolve);
        ring.Add("s4");
        var ringMoved = keys.Count(k => ringBefore[k] != ring.Resolve(k));

        return ((double)naiveMoved / keyCount, (double)bucketsMoved / keyCount, (double)ringMoved / keyCount);
    }
}
