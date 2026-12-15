# DocumentsController: ingestion (getting documents into the index)

**Code:**
- [DocumentsController.cs](DocumentsController.cs): endpoints.
- [Chunker.cs](../Ingestion/Chunker.cs): split by headings, overlap long sections.
- [EmbeddingVersions.cs](../Ingestion/EmbeddingVersions.cs): which embedding model, dual write during an upgrade.
- [ChunkStore.cs](../Ingestion/ChunkStore.cs): SQL (Postgres + pgvector); replace in one transaction.
- [EmbeddingBackfill.cs](../Ingestion/EmbeddingBackfill.cs): fills v2 vectors for old chunks during an upgrade.

**Endpoints** (header `X-Tenant-Id`; real app: from the admin's / sync job's JWT):
- `POST /documents` `{ documentId, title, url, allowedGroups, text }` → `{ status: "unchanged" | "indexed", chunks }`
- `DELETE /documents/{id}`: the source was deleted, so it stops appearing in answers now.
- `PUT /documents/{id}/permissions` `{ allowedGroups }`: who can see it changed; the text didn't.

**In one line:** keep the index in step with the source documents: chunk, embed, store with permissions, and replace atomically.

## Upload flow

```
1. hash(text) == stored hash?        → "unchanged" (no embedding cost on a re-sync)
2. Chunker.Split(text)               → chunks
3. Embed all chunks, one batched call (v1; + v2 only while DualWrite is on)   ← BEFORE the transaction
4. One transaction:
     upsert document row (title, url, new hash)
     DELETE old chunks of this document
     INSERT new chunks (heading, content, allowed_groups, embedding_v1, embedding_v2)
```

## Chunking

- **By heading first:** one chunk = one topic.
- **Long sections** (> 2,000 chars ≈ 500 tokens) are cut into pieces that **overlap by 200 chars**, so a sentence on the cut is whole in at least one chunk.
- **Every piece starts with its heading,** so "30 days" still says *what* is 30 days.

```
"## Shipping" section, 800 chars   → 1 chunk:  "Shipping\n" + all 800 chars      (no overlap with neighbours)

"## Refunds" section, 4,500 chars  → 3 chunks:
chunk 1: "Refunds\n" + chars    0–2000
chunk 2: "Refunds\n" + chars 1800–3800   ← 1800–2000 repeated from chunk 1
chunk 3: "Refunds\n" + chars 3600–4500   ← 3600–3800 repeated from chunk 2
```

- Overlap happens **only inside one long section**; a new heading is a new topic, so nothing is copied across headings.
- The pieces **don't behave like one chunk**: each is embedded and searched on its own, so a question can match chunk 2 without chunk 1. The heading and the overlap make each piece make sense alone and keep a sentence on the cut whole in at least one piece.

## Permissions

- `allowedGroups` is stored on **every chunk**, so search filters in SQL: `allowed_groups && @userGroups`.
- Changing permissions = a plain `UPDATE`, no re-embedding; the next search uses the new groups.
- Delete = `DELETE` the document; its chunks go with it (`ON DELETE CASCADE`).

## Embedding model upgrade (blue/green)

v1 and v2 vectors come from different models and **can't be compared**, so the question must be embedded with the same model as the column it searches.

1. **Dual write:** `Embeddings:DualWrite = true` → new uploads get both vectors.
2. **Backfill:** `EmbeddingBackfill` fills `embedding_v2` for old chunks, in batches of 100, safe to restart.
3. **Switch:** `Embeddings:QueryVersion = v2` → search uses `embedding_v2`. Instant, and instant to roll back.
4. **Clean up:** stop writing v1, drop the column.

## Key ideas

1. **Hash to skip unchanged documents:** embedding costs money.
2. **Embed before opening the transaction:** never hold DB locks while waiting on a slow API.
3. **Replace in one transaction:** a search sees all old chunks or all new ones, never a mix.
4. **Permissions on the chunks,** filtered inside the search, never after it.
5. **Freshness:** deletes and permission changes apply immediately.

**Interview line:**
> "Ingestion hashes the document to skip unchanged ones, chunks by heading with overlap and the heading repeated, embeds in one batch outside the transaction, then replaces the document's chunks atomically. Allowed groups are stored on every chunk so search filters by permission in SQL. Model upgrades are blue/green: dual write, backfill, switch the query column, clean up."

## Test cases

- Upload the same text twice: the 2nd returns "unchanged", no embedding call.
- Edit one section: all chunks are replaced; a search never returns old and new together.
- Change groups to `["hr"]`: a non-HR user stops seeing it on the next search.
- Delete: its chunks are gone; questions about it get "I don't know".
- A 5,000-char section: 3 overlapping chunks, each starting with the heading.

## Quick check

1. Why overlap chunks, and why repeat the heading?
2. Why store `allowed_groups` on chunks instead of checking after search?
3. Why can't you compare a v1 vector with a v2 vector?
