"""Export technical-answers.md to the plain-text Q&A format make_audiobook.py reads.

Usage (from modules/phase-5-behavioral-resume/):
    python3 tools/qa_extract_technical.py technical-answers.md technical-qa.txt
    python3 tools/qa_extract_technical.py technical-answers.md technical-qa-part1.txt 1-9   # sections 1 to 9 only
"""
import re, sys

src, out = sys.argv[1], sys.argv[2]
lo, hi = (map(int, sys.argv[3].split('-')) if len(sys.argv) > 3 else (1, 999))

def clean(t):
    t = re.sub(r'\[([^\]]+)\]\([^)]*\)', r'\1', t)
    t = t.replace('**', '').replace('`', '')
    t = re.sub(r'\(ST\d+\)|\((?:01[34]|[A-Z]\d)\)', '', t)  # story ids are for reading, not listening
    t = re.sub(r'[ \t]+', ' ', t).replace(' ,', ',')
    return re.sub(r' \.(?=\s|$)', '.', t).strip()

pairs, q, a, sec = [], None, [], 0
for line in open(src).read().split('\n') + ['## end']:
    if line.startswith('## ') or line.startswith('### '):
        if q and a and lo <= sec <= hi:
            pairs.append((q, a))
        q, a = None, []
        m = re.match(r'^## (\d+)\.', line)
        if m:
            sec = int(m.group(1))
        m = re.match(r'^### [\d.]+ (.*)', line)
        if m:
            q = clean(m.group(1))
    elif q and line.strip():
        a.append(clean(line))

with open(out, 'w') as f:
    f.write('Technical interview: questions and answers\n\n')
    for q, a in pairs:
        f.write(f'Question: {q}\n\nAnswer: ' + '\n'.join(a) + '\n\n\n')
print(len(pairs), 'pairs')
