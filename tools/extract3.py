import struct, os

SRC = r"F:\.AI\DSH 工作夹\FL\work\apk2ios\x\lib\arm64-v8a\libassemblies.arm64-v8a.blob.so"
OUT = r"F:\.AI\DSH 工作夹\FL\work\apk2ios\asm_raw"
os.makedirs(OUT, exist_ok=True)
d = open(SRC, 'rb').read()

def lz4(src, out_size):
    out = bytearray(); i = 0; n = len(src)
    while i < n and len(out) < out_size:
        token = src[i]; i += 1
        lit = token >> 4
        if lit == 15:
            while True:
                b = src[i]; i += 1; lit += b
                if b != 255: break
        out += src[i:i+lit]; i += lit
        if len(out) >= out_size or i + 2 > n:
            break
        off = src[i] | (src[i+1] << 8); i += 2
        mlen = token & 0x0F
        if mlen == 15:
            while True:
                b = src[i]; i += 1; mlen += b
                if b != 255: break
        mlen += 4
        st = len(out) - off
        for k in range(mlen):
            out.append(out[st + k])
    return bytes(out)

ent = []
i = 0
while True:
    p = d.find(b'XALZ', i)
    if p < 0: break
    idx, usize = struct.unpack_from('<II', d, p + 4)
    ent.append((p, idx, usize))
    i = p + 4

man = []
for n, (p, idx, usize) in enumerate(ent):
    end = ent[n+1][0] if n + 1 < len(ent) else p + 12 + usize * 2
    out = lz4(d[p+12:end], usize)
    name = f"{n:03d}_{idx:03d}.dll"
    open(os.path.join(OUT, name), 'wb').write(out)
    lf = struct.unpack_from('<I', out, 0x3c)[0] if len(out) > 0x40 else 0
    okpe = len(out) >= usize and out[:2] == b'MZ' and out[lf:lf+4] == b'PE\0\0'
    man.append((n, idx, usize, len(out), okpe))
bad = [m for m in man if not m[4]]
print("entries", len(man), "bad", len(bad))
for b in bad[:10]: print("BAD", b)
tot = sum(m[2] for m in man)
print("total uncompressed MB", round(tot/1048576, 2))
big = sorted(man, key=lambda x: -x[2])[:6]
print("biggest:", [(f"{m[0]:03d}_{m[1]:03d}", m[2]) for m in big])
