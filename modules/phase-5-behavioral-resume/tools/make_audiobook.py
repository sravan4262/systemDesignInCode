"""Build an .m4b audiobook (one chapter per question) from behavioral-qa.txt with edge-tts.

Usage (from modules/phase-5-behavioral-resume/):
    python3 -m venv .venv && .venv/bin/pip install edge-tts   # once; needs ffmpeg (brew install ffmpeg)
    .venv/bin/python tools/make_audiobook.py behavioral-qa.txt "Behavioral interview QA.m4b"
    .venv/bin/python tools/make_audiobook.py technical-qa.txt "Technical interview QA.m4b"

Questions are read by Ava, answers by Andrew. Clips are cached in the system temp dir, one folder per output file;
delete that folder (printed at start) after editing answers so changed clips are regenerated.
The .m4b is gitignored. Note: the text is sent to Microsoft's speech service.
"""
import asyncio, re, subprocess, sys, os, tempfile
import edge_tts

SRC, OUT = sys.argv[1], sys.argv[2]
NAME = os.path.splitext(os.path.basename(OUT))[0]
WORK = os.path.join(tempfile.gettempdir(), re.sub(r'\W+', '-', NAME).lower() + '-tts-work')
print('clip cache:', WORK)
os.makedirs(WORK, exist_ok=True)
QV, AV = 'en-US-AvaNeural', 'en-US-AndrewNeural'

def speakable(t):
    t = re.sub(r'\$(\d[\d,.]*)K\b', r'\1 thousand dollars', t)
    t = re.sub(r'\$(\d[\d,.]*)', r'\1 dollars', t)
    t = re.sub(r'(\d)K\b', r'\1 thousand', t)
    t = t.replace('~', 'about ').replace('→', ' to ').replace('×', ' times')
    t = t.replace(' vs. ', ' versus ').replace(' vs ', ' versus ')
    t = re.sub(r'\bp(95|99|50)\b', r'p \1', t)
    return t

text = open(SRC).read()
pairs = re.findall(r'Question: (.*?)\n\nAnswer: (.*?)(?=\n\n\nQuestion: |\Z)', text, re.S)
print(len(pairs), 'pairs')

segs = []  # (path, voice, text)
for i, (q, a) in enumerate(pairs):
    segs.append((f'{WORK}/{i:03d}q.mp3', QV, f'Question {i+1}. ' + speakable(q.strip())))
    segs.append((f'{WORK}/{i:03d}a.mp3', AV, speakable(a.strip().replace('\n', '\n\n'))))

async def gen(sem, path, voice, t):
    if os.path.exists(path) and os.path.getsize(path) > 0:
        return
    async with sem:
        for attempt in range(4):
            try:
                await edge_tts.Communicate(t, voice, rate='+0%').save(path + '.tmp')
                os.replace(path + '.tmp', path)
                return
            except Exception as e:
                print('retry', path, e); await asyncio.sleep(3 * (attempt + 1))
        raise RuntimeError('failed ' + path)

async def main():
    sem = asyncio.Semaphore(6)
    await asyncio.gather(*(gen(sem, *s) for s in segs))
asyncio.run(main())

def run(*a): subprocess.run(a, check=True, capture_output=True)
def dur(p):
    return float(subprocess.check_output(['ffprobe', '-v', 'error', '-show_entries', 'format=duration', '-of', 'csv=p=0', p]).decode())

# silences, same format as edge-tts output (24 kHz mono mp3)
for name, sec in [('s1', 1.0), ('s2', 2.5)]:
    run('ffmpeg', '-y', '-f', 'lavfi', '-i', 'anullsrc=r=24000:cl=mono', '-t', str(sec), '-c:a', 'libmp3lame', '-b:a', '48k', f'{WORK}/{name}.mp3')

lst, chapters, t = [], [], 0.0
s1, s2 = dur(f'{WORK}/s1.mp3'), dur(f'{WORK}/s2.mp3')
for i, (q, a) in enumerate(pairs):
    qp, ap = f'{WORK}/{i:03d}q.mp3', f'{WORK}/{i:03d}a.mp3'
    title = f'{i+1}. ' + q.strip()
    title = title if len(title) <= 90 else title[:87] + '...'
    start = t
    for p in (qp, f'{WORK}/s1.mp3', ap, f'{WORK}/s2.mp3'):
        lst.append(f"file '{p}'"); t += dur(p)
    chapters.append((start, t, title))
open(f'{WORK}/list.txt', 'w').write('\n'.join(lst))

meta = [';FFMETADATA1', f'title={NAME}', 'artist=Interview prep', f'album={NAME}', 'genre=Audiobook']
for s, e, ti in chapters:
    ti = ti.replace('=', '\\=').replace(';', '\\;').replace('#', '\\#')
    meta += ['[CHAPTER]', 'TIMEBASE=1/1000', f'START={int(s*1000)}', f'END={int(e*1000)}', f'title={ti}']
open(f'{WORK}/meta.txt', 'w').write('\n'.join(meta) + '\n')

run('ffmpeg', '-y', '-f', 'concat', '-safe', '0', '-i', f'{WORK}/list.txt', '-i', f'{WORK}/meta.txt',
    '-map_metadata', '1', '-map_chapters', '1', '-map', '0:a', '-c:a', 'aac', '-b:a', '64k', '-ac', '1',
    '-f', 'ipod', OUT)
print('done', OUT, f'{t/3600:.2f} h', len(chapters), 'chapters')
