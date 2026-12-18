"""coverage.py: ontology.json (code + mock) against ontology.md.
A section = a heading line "## <id> · <title>" (or "### " for sub-elements) followed by two image links (mock, unity; a 4-up composite per
side or 4 links each, so >= 2 image links) and a line starting "Verdict:" with one of: ✓ igual | ≠ corrigir | apagar | 🔴 Decisão:
A mock element is covered when its own id has a section or its maps_to id has one.
--dev (ontology_dev.md, type and token-family level): a code element is covered when its id has a section or is listed on a section's
"Inclui (n):" line (parts, consts, USS classes, token families, pages folded into their type/group).  Also checked, from the round-2 hole:
  - mock_map.tsv: every row has a kit_type and an owner (0 mockup parts unmapped; "?" counts as unmapped);
  - a type in onscreen_types.tsv (drawn on a final screen) is never «sem maquete»;
  - ✓ igual only in a section whose "Como:" line says the images were compared (same instances or by value), never by default;
  - every 🔴 section has an options table and no option without a recommendation.
Prints the counts; exit 1 if any is > 0.  Usage: python coverage.py [--md FILE] [--dev] [--list]"""
import os, re, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kitlib import *

HEAD = re.compile(r"^(#{2,3})\s+(\S+)\s+·\s+(.*)$")
IMG = re.compile(r"!\[[^\]]*\]\([^)]+\)|\[[^\]]*\]\([^)]+\.(?:png|jpe?g|webp)\)", re.I)
VERDICT = re.compile(r"^Verdict:\s*(✓ igual|≠ corrigir|apagar|sem maquete|não construído|🔴 [Dd]ecisão:)")

def sections(path):
    secs = {}; cur = None
    for ln in open(path, encoding="utf-8").read().split("\n"):
        m = HEAD.match(ln)
        if m: cur = secs.setdefault(m.group(2), {"images": 0, "verdict": False, "v": "", "how": "", "inc": [], "opts": []}); continue
        if re.match(r"^#{1,3}\s", ln): cur = None; continue          # "# subdomain" or a heading that is not a section
        if cur is None: continue
        cur["images"] += len(IMG.findall(ln))
        vm = VERDICT.match(ln)
        if vm: cur["verdict"] = True; cur["v"] = vm.group(1)
        if ln.startswith("Como:"): cur["how"] = ln
        if ln.startswith("Inclui"): cur["inc"] += [x.strip() for x in ln.split(":", 1)[1].split(",")]
        if ln.startswith("| ") and not ln.startswith("| Opção") and not ln.startswith("|---"): cur["opts"].append([c.strip() for c in ln.strip().strip("|").split("|")])
    return secs

def main():
    a = sys.argv[1:]; md = a[a.index("--md") + 1] if "--md" in a else os.path.join(OUT, "ontology.md")
    d = load()
    if not os.path.exists(md): sys.exit(f"no {md}")
    secs = sections(md)
    code = [e["id"] for e in d.get("code", {}).get("elements", [])]
    mock = d.get("mock", {}).get("elements", [])
    dev = "--dev" in a
    inc = {x for sct in secs.values() for x in sct["inc"]} | {"tok:" + x for sct in secs.values() for x in sct["inc"] if x.startswith("--")}
    if dev:
        tids = {i.split("/")[0] for i in secs}
        no_code = [i for i in code if i not in secs and i not in inc and not ("/" in i and i.split("/")[0] in secs and i.split("/", 1)[1] in secs[i.split("/")[0]]["inc"])]
    else:
        no_code = [i for i in code if i not in secs]
    no_mock = [e["id"] for e in mock if e["id"] not in secs and not (e["maps_to"] and e["maps_to"] in secs)]
    extra = []
    if dev:
        import csv
        mm = list(csv.DictReader(open(os.path.join(OUT, "mock_map.tsv"), encoding="utf-8"), delimiter="\t"))
        unmapped = [r["row"] for r in mm if not r["kit_type"].strip() or r["owner"].strip() in ("", "?")]
        mtypes = {r["owner"] for r in mm} | {r["kit_type"] for r in mm}
        no_sec = sorted(t for t in mtypes if t and not t.startswith("(") and "type:" + t not in secs and t not in ("not built",))
        ons = [l.split("\t")[0] for l in open(os.path.join(OUT, "onscreen_types.tsv"), encoding="utf-8").read().split("\n")[1:] if l.strip()]
        onscreen_sm = [t for t in ons if secs.get("type:" + t, {}).get("v") == "sem maquete"]
        bad_ok = [i for i, sct in secs.items() if sct["v"] == "✓ igual" and "compared" not in sct["how"]]
        red = [i for i, sct in secs.items() if sct["v"].startswith("🔴") and (not sct["opts"] or any(len(o) < 3 or not o[2] for o in sct["opts"]))]
        norm = lambda k: " ".join(re.split(r"[.\s]+", k.strip().lower()))
        via = {}
        for r in mm:
            t = r["owner"] if r["owner"] and not r["owner"].startswith("(") else r["kit_type"]
            via.setdefault((r["phone"].split("/")[0], norm(r["mock_key"])), t)
        no_mock = [i for i in no_mock if not (lambda e: "type:" + via.get((e["frame"], norm(e["key"])), "-") in secs or via.get((e["frame"], norm(e["key"])), "").startswith("("))(next(x for x in mock if x["id"] == i))]
        extra = [("mock_map rows without kit type or owner", unmapped), ("map types without a section", no_sec),
                 ("on-screen types labelled «sem maquete»", onscreen_sm), ("✓ igual without a comparison", bad_ok),
                 ("🔴 sections lacking options or a recommendation", red)]
        print(f"mock_map rows: {len(mm)} | on-screen types: {len(ons)} | verdicts: " + ", ".join(f"{k} {v}" for k, v in __import__("collections").Counter(sct["v"] for sct in secs.values()).most_common()))
    no_img = [i for i, s in secs.items() if s["images"] < 2]
    no_ver = [i for i, s in secs.items() if not s["verdict"]]
    unknown = [i for i in secs if i not in set(code) and i not in {e["id"] for e in mock}]
    print(f"sections: {len(secs)} | code elements: {len(code)} | mock elements: {len(mock)}")
    for name, lst in [("code elements without a section", no_code), ("mock elements without a section", no_mock),
                      ("sections lacking 2 images", no_img), ("sections lacking a verdict", no_ver)] + extra:
        print(f"{name}: {len(lst)}")
        if "--list" in a: [print("   ", i) for i in lst]
    if unknown and not dev: print("note: sections with an id not in ontology.json:", len(unknown), unknown[:5])
    sys.exit(1 if (no_code or no_mock or no_img or no_ver or any(l for _, l in extra)) else 0)
if __name__ == "__main__": main()
