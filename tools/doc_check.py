#!/usr/bin/env python3
"""Doc check: a domain decision doc shows only what is true now, with one current image per screen.

python tools/doc_check.py <doc.md> [...]      exit 0 = clean
python tools/doc_check.py                     the code-synced tables: _app-tab.md rule 4b = WorldStackRule.Layers (U-WORLD-LAYERS-0)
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


ROOT = Path(__file__).resolve().parent.parent
APP_TAB = ROOT / "proj_guides/domains/app-tab/_app-tab.md"
STACK_RULE = ROOT / "TileStories/Assets/Framework/Wall/Runtime/Rules/World/WorldStackRule.cs"
BY = {"ecrã": "Screen", "faixa": "Band", "profundidade": "Depth", "superfície": "Surface", "opaco": "Opaque"}


def code_layers(cs):
    """[(name, by)] of WorldStackRule.Layers, front to back."""
    body = cs.split("Layers = new[]", 1)[1].split("};", 1)[0]
    return re.findall(r'new WorldLayerRow\(WorldLayerId\.\w+,\s*"([^"]+)",\s*LayerBy\.(\w+)', body)


def doc_layers(md):
    """[(name, by)] of the table under rule 4b: the first `code` name of the first cell, the «Por» cell's first word."""
    part = md.split("4b. **Camadas do mundo**", 1)[1]
    rows = []
    for line in part.split("\n")[1:]:
        cells = [c.strip() for c in line.strip().strip("|").split("|")]
        if not line.strip().startswith("|"):
            if rows:
                break
            continue
        if len(cells) < 2 or cells[1] == "Por" or set(cells[0]) <= set("-"):
            continue
        name = re.search(r"`([^`]+?)(?::[^`]*)?`", cells[0])
        word = re.match(r"[^\s(*]+", cells[1])
        rows.append((name.group(1) if name else cells[0], BY.get(word.group(0) if word else "", cells[1])))
    return rows


def check_world_layers(md=None, cs=None):
    """The 4b table equals the code's rows: the same names, in the same order, each with the same «Por»."""
    md = md if md is not None else APP_TAB.read_text(encoding="utf-8-sig")
    cs = cs if cs is not None else STACK_RULE.read_text(encoding="utf-8-sig")
    code, doc = code_layers(cs), doc_layers(md)
    out = []
    if not code:
        out.append("WorldStackRule.Layers: nenhuma linha lida")
    for i in range(max(len(code), len(doc))):
        c = code[i] if i < len(code) else None
        d = doc[i] if i < len(doc) else None
        if c != d:
            out.append(f"4b linha {i + 1}: doc {d or '(falta)'} ≠ código {c or '(falta)'}")
    return out, len(code)


def main():
    try:
        sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    except AttributeError:
        pass
    if len(sys.argv) > 1 and sys.argv[1] in ("-h", "--help"):
        print(__doc__)
        return 2
    if len(sys.argv) < 2:
        hits, n = check_world_layers()
        for h in hits:
            print(f"_app-tab.md: {h}")
        print(f"doc_check: tabela 4b = WorldStackRule.Layers ({n} linhas): " + ("ok" if not hits else f"{len(hits)} problema(s)"))
        return 1 if hits else 0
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
