"""Merge every animation of a GLB into one clip with the given name (pure Python, no deps).
usage: python -I glb_merge_anims.py in.glb out.glb fall
"""
import json, struct, sys
src, dst, name = sys.argv[1:4]
b = open(src, "rb").read()
magic, ver, total = struct.unpack("<III", b[:12])
jl, jt = struct.unpack("<II", b[12:20])
j = json.loads(b[20:20 + jl])
rest = b[20 + jl:]
anims = j.get("animations", [])
merged = {"name": name, "channels": [], "samplers": []}
for a in anims:
    off = len(merged["samplers"])
    merged["samplers"] += a["samplers"]
    for c in a["channels"]:
        c = dict(c); c["sampler"] += off
        merged["channels"].append(c)
j["animations"] = [merged]
js = json.dumps(j, separators=(",", ":")).encode()
js += b" " * ((4 - len(js) % 4) % 4)
out = struct.pack("<III", magic, ver, 12 + 8 + len(js) + len(rest)) + struct.pack("<II", len(js), jt) + js + rest
open(dst, "wb").write(out)
print("merged", len(anims), "animations ->", name, "channels", len(merged["channels"]), "bytes", len(out))
