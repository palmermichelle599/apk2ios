import struct, sys, os

P = r"F:\.AI\DSH 工作夹\FL\work\apk2ios\x\AndroidManifest.xml"
d = open(P, 'rb').read()

def parse_string_pool(buf, off):
    typ, hsz, sz = struct.unpack_from('<HHI', buf, off)
    count, style_count, flags, str_start, style_start = struct.unpack_from('<IIIII', buf, off + 8)
    utf8 = bool(flags & (1 << 8))
    offs = struct.unpack_from('<%dI' % count, buf, off + 28)
    base = off + str_start
    out = []
    for o in offs:
        p = base + o
        if utf8:
            # u16len then utf8len
            n = buf[p]; p += 1
            if n & 0x80:
                p += 1
            n2 = buf[p]; p += 1
            if n2 & 0x80:
                n2 = ((n2 & 0x7f) << 8) | buf[p]; p += 1
            out.append(buf[p:p+n2].decode('utf8', 'replace'))
        else:
            n = struct.unpack_from('<H', buf, p)[0]; p += 2
            if n & 0x8000:
                n2 = struct.unpack_from('<H', buf, p)[0]; p += 2
                n = ((n & 0x7fff) << 16) | n2
            out.append(buf[p:p+n*2].decode('utf-16-le', 'replace'))
    return out, hsz, sz

def parse_axml(buf):
    typ, hsz, sz = struct.unpack_from('<HHI', buf, 0)
    assert typ == 0x0003, hex(typ)
    strings, _, pool_sz = parse_string_pool(buf, hsz)
    off = hsz + pool_sz
    resmap = []
    events = []
    depth = 0
    stack = []
    while off < len(buf):
        ctype, chsz, csz = struct.unpack_from('<HHI', buf, off)
        if csz == 0:
            break
        if ctype == 0x0180:  # resource map
            n = (csz - chsz) // 4
            resmap = list(struct.unpack_from('<%dI' % n, buf, off + chsz))
        elif ctype == 0x0102:  # start element
            body = off + chsz
            ns, name, astart, asize, acount = struct.unpack_from('<IIHHH', buf, body)
            attrs = []
            for i in range(acount):
                a = body + astart + i * asize
                ans, aname, rawv = struct.unpack_from('<III', buf, a)
                _sz, _r0, vtype, vdata = struct.unpack_from('<HBBI', buf, a + 12)
                nm = strings[aname]
                if vtype == 0x03:
                    val = strings[vdata]
                elif vtype == 0x01:
                    val = '0x%08x' % vdata
                elif vtype == 0x12:
                    val = bool(vdata)
                else:
                    val = str(vdata)
                attrs.append((nm, val))
            events.append(('start', depth, strings[name], attrs))
            depth += 1
        elif ctype == 0x0103:
            depth -= 1
        off += csz
    return strings, events

strings, events = parse_axml(d)
for kind, depth, name, attrs in events:
    pad = '  ' * depth
    a = ' '.join(f'{k}="{v}"' for k, v in attrs)
    print(f"{pad}<{name} {a}>")
