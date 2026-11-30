"""Pure-Python reader for the Pillow-written PDFs: each page holds one DCTDecode (JPEG) image.
pages(path) -> list of JPEG byte strings in page order (follows /Pages /Kids -> /Resources XObject)."""
import re, io
from PIL import Image


def _objects(b):
    objs = {}
    for m in re.finditer(rb'(\d+) 0 obj', b):
        objs[int(m.group(1))] = m.end()
    return objs


def _dict_at(b, pos):
    end = b.find(b'>>', pos)
    # dictionaries in these files are flat except the page /Resources; read generously
    return b[pos:b.find(b'endobj', pos)]


def pages(path):
    b = open(path, 'rb').read()
    objs = _objects(b)
    cat = re.search(rb'/Type /Pages\s*/Count (\d+)\s*/Kids \[([^\]]*)\]', b)
    kids = [int(x) for x in re.findall(rb'(\d+) 0 R', cat.group(2))]
    out = []
    for k in kids:
        pd = _dict_at(b, objs[k])
        res = re.search(rb'/XObject\s*<<\s*/\w+\s+(\d+) 0 R', pd)
        if not res:
            # resources may be indirect
            r = re.search(rb'/Resources (\d+) 0 R', pd)
            rd = _dict_at(b, objs[int(r.group(1))])
            res = re.search(rb'/XObject\s*<<\s*/\w+\s+(\d+) 0 R', rd)
        io_ = int(res.group(1))
        od = b[objs[io_]:]
        L = int(re.search(rb'/Length (\d+)', od[:600]).group(1))
        s = od.find(b'stream', 0, 800)
        s += len(b'stream')
        if od[s:s + 2] == b'\r\n':
            s += 2
        elif od[s:s + 1] == b'\n':
            s += 1
        jpg = od[s:s + L]
        assert jpg[:2] == b'\xff\xd8', (k, jpg[:4])
        out.append(jpg)
    return out


def page_image(jpg):
    return Image.open(io.BytesIO(jpg)).convert('RGB')
