import struct, sys, collections

p = r"F:\.AI\DSH 工作夹\FL\work\apk2ios\x\lib\arm64-v8a\libassemblies.arm64-v8a.blob.so"
d = open(p, 'rb').read()
print("size", len(d))

def find_all(pat):
    out, i = [], 0
    while True:
        i = d.find(pat, i)
        if i < 0:
            return out
        out.append(i)
        i += 1

for tag in (b'XALZ', b'XABA', b'MZ', b'BSJB', b'dotnet', b'AssemblyStore'):
    hits = find_all(tag)
    print(tag, len(hits), hits[:12])

# ELF sections
shoff = struct.unpack_from('<Q', d, 0x28)[0]
shentsize = struct.unpack_from('<H', d, 0x3A)[0]
shnum = struct.unpack_from('<H', d, 0x3C)[0]
shstrndx = struct.unpack_from('<H', d, 0x3E)[0]
print("shoff", shoff, "entsize", shentsize, "num", shnum, "strndx", shstrndx)
secs = []
for i in range(shnum):
    off = shoff + i * shentsize
    name, typ, flags, addr, offset, size = struct.unpack_from('<IIQQQQ', d, off)
    secs.append((name, typ, flags, addr, offset, size))
strtab_off = secs[shstrndx][4]
def sname(n):
    e = d.index(b'\0', strtab_off + n)
    return d[strtab_off + n:e].decode('utf8', 'replace')
for s in secs:
    print("SEC", sname(s[0]), "type", s[1], "off", s[4], "size", s[5])
