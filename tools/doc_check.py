#!/usr/bin/env python3
"""Doc check: a domain decision doc shows only what is true now, with one current image per screen.

python tools/doc_check.py <doc.md> [...]      exit 0 = clean
Doc: `Estado: maqueta | pronto | unity`; each screen is `## <n>. <name>` with one `![agora](...)`.
Any state: images exist, one `agora` per screen, no history words, no unused file in screens/, size cap.
pronto/unity: also no `### Notas` / `### Proposta` left, and the lines Fica, Editor, Dados, Prova + Código are filled.
"""
import re
import sys
from pathlib import Path
from urllib.parse import unquote

CAP = 40000
IMG = re.compile(r"!\[([^\]]*)\]\(<?([^)>]+)>?\)")
HISTORY = re.compile(r"substitu[ií]|superseded|supersedes|antes era|\bronda \w*\d|\bround \d|opç(?:ão|ões) (?:antiga|analisad)|\bvencid", re.I)
NEEDED = ("Fica", "Código", "Editor", "Dados", "Prova")
OPEN = re.compile(r"^### (Notas|Proposta)\b", re.M)


def check(path):
    text = path.read_text(encoding="utf-8-sig").replace("\r\n", "\n")
    out = []
    m = re.search(r"^Estado:\s*(maqueta|pronto|unity)\b", text, re.M)
    if not m:
        out.append("falta `Estado: maqueta | pronto | unity`")
    ready = bool(m) and m.group(1) != "maqueta"
    if len(text) > CAP:
        out.append(f"{len(text)} caracteres, limite {CAP}: partir por grupo de ecrãs")
    used = set()
    for _, src in IMG.findall(text):
        if re.match(r"https?:", src):
            continue
        f = (path.parent / unquote(src.strip())).resolve()
        used.add(f)
        if not f.is_file():
            out.append(f"imagem em falta: {src}")
    screens = path.parent / "screens"
    if screens.is_dir():
        siblings = "".join(p.read_text(encoding="utf-8-sig", errors="replace") for p in path.parent.glob("*.md") if p != path)
        for f in sorted(screens.iterdir()):
            if f.suffix.lower() in (".jpg", ".jpeg", ".png", ".webp") and f.resolve() not in used and f.name not in siblings:
                out.append(f"imagem sem uso: screens/{f.name}")
    parts = re.split(r"(?m)^(?=## )", text)
    shown = [p for p in parts if re.match(r"## \d+\.", p)]
    if not shown:
        out.append("nenhum ecrã (`## 1. <nome>`)")
    for p in shown:
        name = p.split("\n", 1)[0][3:].strip()
        n = sum(alt.strip().lower() == "agora" for alt, _ in IMG.findall(p))
        if n != 1:
            out.append(f"{name}: {n} imagens `agora`, tem de ser 1")
        if ready:
            out += [f"{name}: falta «{k}»" for k in NEEDED if not re.search(rf"^- \*\*{k}:\*\*[ \t]*\S", p, re.M)]
    if ready and OPEN.search(text):
        out.append("há Notas ou Proposta por resolver: o estado tem de ser maqueta")
    body = re.sub(r"(?m)^>.*$", "", text)
    for i, line in enumerate(body.split("\n"), 1):
        h = HISTORY.search(line)
        if h:
            out.append(f"linha {i}: história no doc («{h.group(0)}»)")
    return out


def main():
    try:
        sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    except AttributeError:
        pass
    if len(sys.argv) < 2:
        print(__doc__)
        return 2
    bad = 0
    for a in sys.argv[1:]:
        p = Path(a)
        if not p.is_file():
            print(f"doc_check: não existe {a}")
            return 2
        hits = check(p)
        bad += len(hits)
        for h in hits:
            print(f"{p.name}: {h}")
    print(f"doc_check: {bad} problema(s)")
    return 1 if bad else 0


if __name__ == "__main__":
    sys.exit(main())
