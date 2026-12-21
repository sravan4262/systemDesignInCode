# Vulnerability triage: how an untagged resource gets its team. One example (nsadm-prod-01) runs through it.
CODE, AI, DONE, HUMAN, INPUT = SVC, ASYNC, DATA, EDGE, GREY


def Line(id, frm, to, x1, y1, x2, y2, label='', color=None, dashed=False):
    """A straight arrow at exact points, so every line is horizontal or vertical."""
    ar = _base(id, 'arrow', x1, y1, abs(x2 - x1), abs(y2 - y1))
    if color:
        ar['strokeColor'] = color
    if dashed:
        ar['strokeStyle'] = 'dashed'
    ar.update(points=[[0, 0], [x2 - x1, y2 - y1]], lastCommittedPoint=None, startBinding=None, endBinding=None,
              startArrowhead=None, endArrowhead='arrow', elbowed=False)
    els.append(ar)
    if label:
        if y1 == y2:   # horizontal: label sits above the line
            Note(f'{id}-n', min(x1, x2) + 12, y1 - 24, label, 14, color)
        else:          # vertical: label sits to the right
            Note(f'{id}-n', x1 + 10, (y1 + y2) / 2 - 10, label, 14, color)


Note('title', 40, 20, 'Which team owns this resource?', 28)
Note('sub', 40, 62, 'Example: nsadm-prod-01 has no owner tag', 18, NOTE)

# colour key
for i, (t, c) in enumerate([('Code', CODE), ('AI', AI), ('Person', HUMAN), ('Result', DONE)]):
    Box(f'k{i}', 780 + 115 * i, 30, 100, 36, t, c)

# main column
X, WID, C = 500, 380, 690
Box('start', X, 120, WID, 60, 'Overdue vulnerabilities,\ngrouped by resource', CODE)
Box('tag', X, 230, WID, 60, '1. Does it have an owner tag?', CODE)
Box('cache', X, 340, WID, 60, '2. Did we decide this one before?', CODE)
Box('ai', X, 460, WID, 230,
    '3. AI matches the name to a product\n\nThe mapping says:\n"nsadm" = NetScaler = networking\n\n'
    'Second clue: type is load balancer\n\nAnswer: NetScaler, networking, 0.9', AI)
Box('check', X, 750, WID, 100, '4. Real team? Confidence 0.8+?\nDoes a mapping row or a\nlookalike back it up?', CODE)
Box('human', X, 930, WID, 100, '5. Ticket in OUR triage queue\nWe reassign it to the right team\n(we see the AI\'s guess and reason)', HUMAN)

Line('m1', 'start', 'tag', C, 180, C, 228)
Line('m2', 'tag', 'cache', C, 290, C, 338, 'no')
Line('m3', 'cache', 'ai', C, 400, C, 458, 'no')
Line('m4', 'ai', 'check', C, 690, C, 748)
Line('m5', 'check', 'human', C, 850, C, 928, 'no, unsure', RED)

# result
Box('ticket', 1080, 230, 200, 800, 'One Jira ticket\nper resource\n\nNET-3\n\nCode looks up\nthe owner in the\nteams table:\nuser-302', DONE)
Line('t1', 'tag', 'ticket', 880, 260, 1078, 260, 'yes, no AI', R)
Line('t2', 'cache', 'ticket', 880, 370, 1078, 370, 'yes, no AI', R)
Line('t4', 'check', 'ticket', 880, 800, 1078, 800, 'yes', R)
Line('t5', 'human', 'ticket', 880, 980, 1078, 980, 'reassigned', R)
Note('save', 1000, 1050, 'The team is saved. Next time this\nresource stops at step 2.', 16, NOTE)

# AI down
Box('down', 920, 545, 130, 60, 'Try again\nnext run', INPUT)
Line('d1', 'ai', 'down', 880, 575, 918, 575)
Note('downn', 905, 515, 'if the AI is down', 14, NOTE)

# inputs to the AI
Box('clues', 40, 430, 370, 120, 'Clues from the resource\nname: nsadm-prod-01\ntype: load balancer\ngroup: rg-edge\nsubscription: sub-daas', INPUT)
Box('map', 40, 570, 370, 120, 'Mapping rows for sub-daas\nNetScaler (ns, nsadm, adc) = networking\nVDA (vda, mcs, pvs) = cvad\nLogin (auth, sso) = core', INPUT)
Line('i1', 'clues', 'ai', 410, 490, 498, 490)
Line('i2', 'map', 'ai', 410, 640, 498, 640)

# the one tool, used only when no mapping row fits
Box('tool', 40, 310, 370, 90, 'Tool, only if no mapping row fits:\nfind_similar_resources("gwx")\n= gwx-util-01, owned by networking', AI)
Line('o1', 'ai', 'tool', 540, 458, 412, 380, '', NOTE, True)

# where the mapping comes from, and how it improves
Box('built', 40, 760, 170, 100, 'Built from:\ntagged resources,\nthen checked by\nteam leads', INPUT)
Line('b1', 'built', 'map', 125, 760, 125, 692)
Box('fix', 240, 940, 170, 80, 'Add the new name\nto the mapping', HUMAN)
Line('f1', 'human', 'fix', 498, 980, 412, 980, '', RED, True)
Line('f2', 'fix', 'map', 325, 940, 325, 692, '', RED, True)
Note('fixn', 40, 1050, 'Red dashed = after we reassign, so the next\nsimilar name is easier to match.', 16, NOTE)
