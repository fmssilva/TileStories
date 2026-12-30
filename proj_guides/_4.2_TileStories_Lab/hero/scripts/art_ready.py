"""U-WL-ART-1755 · deliver art into the source root with its READY.json entry, and check every entry.
A delivery folder (TileStories/SourceMedia/<Wall>/wall/<act>/ or SourceMedia/AppData/<kind>/) holds the files and one READY.json:
{"files": {<name>: {kind, role, when, make, evidence, inputRights, licence, size, ...}}}. Field names are the media record
contract's (proj_guides/domains/media/record_contract.md); `when` is a TimeTag list ([] = always); no look field.

python art_ready.py check [when_list.txt]   every entry has kind, when, make, evidence, inputRights, licence, size and its file;
                                            optionally writes one line per file: path · when · act. Exit 1 on a problem.
In code: deliver(dest_dir, src_path, name, **fields) copies the file and writes its entry (bytes, px, sha256 measured here).
After a delivery run `python tools/wall_sources.py hash` so the index carries the new hashes.
"""
import hashlib, json, os, shutil, sys

REPO = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", "..", ".."))
ROOTS = [os.path.join(REPO, "TileStories", "SourceMedia", "Panorama", "wall"), os.path.join(REPO, "TileStories", "SourceMedia", "AppData")]
REQUIRED = ("kind", "when", "make", "evidence", "inputRights", "licence", "size")


def _size(path):
    s = {"bytes": os.path.getsize(path)}
    try:
        from PIL import Image
        with Image.open(path) as im:
            s["px"] = list(im.size)
    except Exception:
        pass
    return s


def deliver(dest, src, name, **fields):
    os.makedirs(dest, exist_ok=True)
    out = os.path.join(dest, name)
    if os.path.abspath(src) != os.path.abspath(out):
        shutil.copyfile(src, out)
    rp = os.path.join(dest, "READY.json")
    R = json.load(open(rp, encoding="utf-8")) if os.path.exists(rp) else {"files": {}}
    e = dict(fields)
    e["size"] = _size(out)
    e["sha256"] = hashlib.sha256(open(out, "rb").read()).hexdigest()
    R["files"][name] = e
    json.dump(R, open(rp, "w", encoding="utf-8"), indent=1, ensure_ascii=False)
    return out


def _when_text(w):
    if w == []:
        return "always"
    parts = []
    for t in w:
        if t.get("era"): parts.append("era " + t["era"])
        elif t.get("stops"): parts.append("stops " + ",".join(t["stops"]))
        else: parts.append("%s..%s" % (t.get("from", ""), t.get("to", "")))
    return " + ".join(parts)


def check(listing=None):
    problems, lines = [], []
    for root in ROOTS:
        for d, _, fs in os.walk(root):
            if "READY.json" not in fs: continue
            R = json.load(open(os.path.join(d, "READY.json"), encoding="utf-8"))
            for name, e in R["files"].items():
                rel = os.path.relpath(os.path.join(d, name), REPO).replace("\\", "/")
                miss = [k for k in REQUIRED if k not in e or (k != "when" and not e[k])]
                if miss: problems.append("%s: missing %s" % (rel, ", ".join(miss)))
                if "when" in e and not isinstance(e["when"], list): problems.append(rel + ": when is not a list")
                if not os.path.exists(os.path.join(d, name)): problems.append(rel + ": file missing")
                lines.append("%s · %s · %s" % (rel, _when_text(e.get("when", "?")), e.get("act", "-")))
    if listing:
        os.makedirs(os.path.dirname(listing), exist_ok=True)
        open(listing, "w", encoding="utf-8").write("\n".join(sorted(lines)) + "\n")
    for p in problems: print(p)
    print("art_ready: %d files, %s" % (len(lines), "ok" if not problems else "%d problems" % len(problems)))
    return 1 if problems else 0


if __name__ == "__main__":
    if len(sys.argv) > 1 and sys.argv[1] == "check":
        sys.exit(check(sys.argv[2] if len(sys.argv) > 2 else None))
    print(__doc__); sys.exit(2)
