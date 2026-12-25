import glob,sys,re
from fontTools.ttLib import TTFont
chars=set()
fs=[f for r in ['.']+glob.glob('.claude/worktrees/*') for f in glob.glob(r+'/unity/Assets/Quest/Core/**/*.cs',recursive=True)]+glob.glob('unity/Assets/Quest/Game/*.cs')
fs=[f for f in fs if not f.endswith('Lexer.cs')]        # it also reads signs that it never shows
for f in fs:
    for l in open(f,encoding='utf8'):
        l=re.sub(r'(^|\s)//.*','',l)
        for m in re.findall(r'\\u([0-9a-fA-F]{4})',l): chars.add(chr(int(m,16)))
        chars|={c for c in l if ord(c)>126}
chars.discard('⫴')        # the lab's own sign for |||, never shown
print(''.join(sorted(chars)))
for n in ('Barlow-Medium','Barlow-Bold','BarlowCondensed-Bold'):
    c=TTFont(f'unity/Assets/Quest/Resources/Quest/Fonts/{n}.ttf').getBestCmap(); print(n,'missing',' '.join(f'{x}({ord(x):04X})' for x in sorted(chars) if ord(x) not in c))
