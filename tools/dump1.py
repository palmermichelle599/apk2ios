import struct, re

p = r"F:\.AI\DSH 工作夹\FL\work\apk2ios\x\lib\arm64-v8a\libassemblies.arm64-v8a.blob.so"
d = open(p, 'rb').read()
base = 16384

def hx(off, n=64, tag=""):
    s = d[off:off+n]
    print(f"--- {tag} @{off} ---")
    print(' '.join(f"{b:02x}" for b in s))
    print(''.join(chr(b) if 32 <= b < 127 else '.' for b in s))

hx(base, 128, "store header")
hx(33196, 48, "first XALZ")
hx(164696, 48, "2nd XALZ")

# dll name strings
names = set(m.group(0).decode() for m in re.finditer(rb'[A-Za-z0-9_.\-]{2,60}\.dll', d))
print("dll names found:", len(names))
print(sorted(names)[:20])
print("HeCai in names:", [n for n in names if 'eCai' in n or 'HeCai' in n])
print("HeCai raw:", d.find(b'HeCai'))
hx(d.find(b'HeCai')-40, 120, "around HeCai")
