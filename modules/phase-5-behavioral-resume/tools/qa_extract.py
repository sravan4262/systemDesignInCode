"""Export every question and answer in behavioral.md to a plain-text file (for listening/Quizlet).

Usage (from modules/phase-5-behavioral-resume/):
    python3 tools/qa_extract.py behavioral.md behavioral-qa.txt
"""
import re, sys

src, out = sys.argv[1], sys.argv[2]
lines = open(src).read().split('\n')

def clean(t):
    t = re.sub(r'\[([^\]]+)\]\([^)]*\)', r'\1', t)
    t = t.replace('**', '').replace('`', '').replace('⭐', '').replace('_', ' ')
    t = re.sub(r'\s+', ' ', t).strip()
    return t

# split into sections by "## NNN"
sections, cur = {}, None
for l in lines:
    m = re.match(r'^## (\d{3}) · (.*)', l)
    if m:
        cur = m.group(1); sections[cur] = []
    elif cur:
        sections[cur].append(l)

# question map from table rows: | ID [⭐] | Question | ...
qmap = {}
for l in lines:
    m = re.match(r'^\| ([A-Z]{1,2}\d+)\s*⭐?\s*\| ([^|]+)\|', l)
    if m and m.group(1) not in qmap:
        qmap[m.group(1)] = clean(m.group(2))

pairs = []

seen = set()
def add(q, a, hint=None, prefix=''):
    q, a = clean(q), [clean(x) for x in a if clean(x)]
    if not (q and a): return
    q = re.sub(r'\s*\([^()]*\)\s*$', '', q) if q.endswith(')') and '(' in q[1:] else q
    q = q.rstrip(' ?.') + '?' if not q.endswith('.') else q
    if q in seen and hint:
        q = q[:-1] + f' (another example: {clean(hint)})?'
    seen.add(q)
    pairs.append((prefix + q, a))

ANS_LABEL = re.compile(r'^- \*\*(My answer|Draft answer|Draft of the missing part|Follow-up answers|Answers \(draft)')

def stories(sec):
    body = sections[sec]
    blocks, b = [], None
    for l in body:
        if l.startswith('#### '):
            b = [l]; blocks.append(b)
        elif l.startswith('### ') or l.startswith('---'):
            b = None
        elif b is not None:
            b.append(l)
    for b in blocks:
        head = b[0][5:]
        hid = head.split(' ')[0]
        title = head.split(' · ', 1)[1] if ' · ' in head else head
        prim = None
        for l in b:
            m = re.match(r'^- \*\*Answers:\*\* ([A-Z]{1,2}\d+)', l)
            if m: prim = m.group(1); break
        if prim is None and hid in qmap: prim = hid
        # collect answer groups: (question id, [paragraphs])
        groups, g, para = [], None, []
        def flush():
            nonlocal para
            if g is not None and para: g[1].append(' '.join(para))
            para = []
        for l in b[1:] + ['']:
            lab = ANS_LABEL.match(l)
            if lab:
                flush()
                m = re.search(r'for ([A-Z]{1,2}\d+)', l)
                qid = m.group(1) if m else prim
                if groups and groups[-1][0] == qid:
                    g = groups[-1]
                else:
                    g = [qid, []]; groups.append(g)
                continue
            s = l.strip()
            if s.startswith('>'):
                if g is None:  # blockquote straight after heading (e.g. "I1 answer")
                    g = [prim, []]; groups.append(g)
                txt = s.lstrip('>').strip()
                if txt: para.append(txt)
                else: flush()
            elif s.startswith('- **') or s.startswith('#'):
                flush(); g = None
            elif not s:
                flush()
        for qid, paras in groups:
            q = qmap.get(qid) if qid else None
            t = title.split(' (')[0]
            add(q or f'Tell me about: {t}', paras, hint=t)

for sec in ['002','003','004','005','006','007','008','009','010','011']:
    stories(sec)

# 012: "- **Question**" then "  > answer"
q, a = None, []
for l in sections['012']:
    m = re.match(r'^- \*\*(.+?)\*\*\s*$', l)
    if m:
        if q: add(q, a, prefix='Resume question: ')
        q, a = m.group(1), []
    elif l.strip().startswith('>') and q:
        a.append(l.strip().lstrip('>').strip())
    elif l.startswith('#') and q:
        add(q, a, prefix='Resume question: '); q, a = None, []
if q: add(q, a, prefix='Resume question: ')

# 013 / 014 deep dives
for sec, name in [('013', 'Azure AI Search deep dive'), ('014', 'Byte AI deep dive')]:
    part, walk, later = None, [], []
    for l in sections[sec]:
        if l.startswith('### '):
            part = l
            continue
        if part and 'My walkthrough' in part:
            m = re.match(r'^\d+\. (.*)', l)
            if m: walk.append(m.group(1))
        elif part and ('Answers to the' in part):
            m = re.match(r'^- \*\*(.+?)\*\*:?\s*(.*)', l)
            if m:
                qq = m.group(1).rstrip(':')
                kind = 'follow-up' if 'follow-ups' in part else 'why'
                later.append((f'{name}, {kind}: {qq}', [m.group(2)]))
    add(f'{name}: walk me through your {name.replace(" deep dive", "")} project end to end', walk)
    for qq, aa in later: add(qq, aa)

with open(out, 'w') as f:
    f.write('Behavioral interview: questions and answers\n\n')
    for q, a in pairs:
        f.write(f'Question: {q}\n\nAnswer: ' + '\n'.join(a) + '\n\n\n')
print(len(pairs), 'pairs')
