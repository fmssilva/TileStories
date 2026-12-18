"""coverage.py: ontology.json (code + mock) against ontology.md.
A section = a heading line "## <id> · <title>" (or "### " for sub-elements) followed by two image links (mock, unity; a 4-up composite per
side or 4 links each, so >= 2 image links) and a line starting "Verdict:" with one of: ✓ igual | ≠ corrigir | apagar | 🔴 Decisão:
A mock element is covered when its own id has a section or its maps_to id has one.
Prints the four counts; exit 1 if any is > 0.  Usage: python coverage.py [--md FILE] [--list]"""
import os, re, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kitlib import *

HEAD = re.compile(r"^(#{2,3})\s+(\S+)\s+·\s+(.*)$")
IMG = re.compile(r"!\[[^\]]*\]\([^)]+\)|\[[^\]]*\]\([^)]+\.(?:png|jpe?g|webp)\)", re.I)
VERDICT = re.compile(r"^Verdict:\s*(✓ igual|≠ corrigir|apagar|🔴 Decisão:)")

def sections(path):
    secs = {}; cur = None
    for ln in open(path, encoding="utf-8").read().split("\n"):
        m = HEAD.match(ln)
        if m: cur = secs.setdefault(m.group(2), {"images": 0, "verdict": False}); continue
        if re.match(r"^#{1,3}\s", ln): cur = None; continue          # "# subdomain" or a heading that is not a section
        if cur is None: continue
        cur["images"] += len(IMG.findall(ln))
        if VERDICT.match(ln): cur["verdict"] = True
    return secs

def main():
    a = sys.argv[1:]; md = a[a.index("--md") + 1] if "--md" in a else os.path.join(OUT, "ontology.md")
    d = load()
    if not os.path.exists(md): sys.exit(f"no {md}")
    secs = sections(md)
    code = [e["id"] for e in d.get("code", {}).get("elements", [])]
    mock = d.get("mock", {}).get("elements", [])
    no_code = [i for i in code if i not in secs]
    no_mock = [e["id"] for e in mock if e["id"] not in secs and not (e["maps_to"] and e["maps_to"] in secs)]
    no_img = [i for i, s in secs.items() if s["images"] < 2]
    no_ver = [i for i, s in secs.items() if not s["verdict"]]
    unknown = [i for i in secs if i not in set(code) and i not in {e["id"] for e in mock}]
    print(f"sections: {len(secs)} | code elements: {len(code)} | mock elements: {len(mock)}")
    for name, lst in (("code elements without a section", no_code), ("mock elements without a section", no_mock),
                      ("sections lacking 2 images", no_img), ("sections lacking a verdict", no_ver)):
        print(f"{name}: {len(lst)}")
        if "--list" in a: [print("   ", i) for i in lst]
    if unknown: print("note: sections with an id not in ontology.json:", len(unknown), unknown[:5])
    sys.exit(1 if (no_code or no_mock or no_img or no_ver) else 0)
if __name__ == "__main__": main()
