import os, re

ROOT = r"F:\.AI\DSH 工作夹\FL\work\apk2ios\port\maui_public_lib"

pat_ctor_cast = re.compile(r'[ \t]*\(\([A-Za-z0-9_\.]+\)this\)\._002Ector\(\);[ \t]*\r?\n')
pat_ctor_base = re.compile(r'[ \t]*base\._002Ector\(\);[ \t]*\r?\n')
pat_this_cast = re.compile(r'\(\([A-Za-z0-9_\.]+\)this\)\.')
pat_op_impl = re.compile(r'([A-Za-z0-9_\.]+)\.op_Implicit\(')
pat_layout = re.compile(r'(?<![A-Za-z0-9_\.])Layout\.PaddingProperty')
pat_font = re.compile(r'(?<![A-Za-z0-9_\.])Font\.(?!Pixels|OfSize)')

changed = 0
for dp, _, fs in os.walk(ROOT):
    if os.sep + 'obj' in dp or os.sep + 'bin' in dp:
        continue
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(dp, f)
        s = open(p, encoding='utf-8-sig').read()
        o = s
        s = pat_ctor_cast.sub('', s)
        s = pat_ctor_base.sub('', s)
        s = pat_this_cast.sub('', s)
        s = pat_op_impl.sub(r'(\1)(', s)
        s = pat_layout.sub('Microsoft.Maui.Controls.Layout.PaddingProperty', s)
        s = pat_font.sub('Microsoft.Maui.Graphics.Font.', s)
        if s != o:
            open(p, 'w', encoding='utf-8').write(s)
            changed += 1
print('changed files', changed)
