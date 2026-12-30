"""Builds the validation page from _search-games.md (same shape: rounds, prints, decision right under them).

Run from the repo root:  python proj_guides/domains/search-games/study/v4/_src/gen_page.py <stage_dir>
Writes <stage_dir>/index.html + <stage_dir>/img/* (copies of every print the doc names) and a copy of the page to study/v4/index.html.
"""
import html
import os
import re
import shutil
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
DOM = os.path.normpath(os.path.join(HERE, "..", "..", ".."))
DOC = os.path.join(DOM, "_search-games.md")
STAGE = sys.argv[1]
os.makedirs(os.path.join(STAGE, "img"), exist_ok=True)

TAGS = {"🔵": '<span class="t dec">DECIDIDO</span>', "🔴": '<span class="t open">ABERTA</span>', "🟢": '<span class="t rec">RECOMENDADO</span>'}


def inline(s):
    s = html.escape(s, quote=False)
    s = re.sub(r"`([^`]+)`", r"<code>\1</code>", s)
    s = re.sub(r"\*\*([^*]+)\*\*", r"<b>\1</b>", s)
    s = re.sub(r"(https://claude\.ai/artifact/\S+)", r'<a href="\1">\1</a>', s)
    for k, v in TAGS.items():
        s = s.replace(k, v)
    return s


def img_name(path):
    base = os.path.basename(path)
    return ("t_" + base) if "/time/" in path else base


def fig_tag(path, alt):
    b = os.path.basename(path)
    low = alt.lower()
    if "(sai)" in low or "rejeitada" in low:
        t = '<span class="t no">SAI</span>'
    elif b.startswith("v4_"):
        t = '<span class="t new">NOVA v4</span>'
    elif b.startswith("v3_"):
        t = '<span class="t old">v3</span>'
    elif b.startswith("r_lab"):
        t = '<span class="t lab">LAB</span>'
    elif "/time/" in path:
        t = '<span class="t old">ESTUDO DO TEMPO</span>'
    else:
        t = '<span class="t old">ANTERIOR</span>'
    return t


def figures(line):
    out = []
    for alt, path in re.findall(r"!\[([^\]]*)\]\(([^)]+)\)", line):
        src = os.path.normpath(os.path.join(DOM, path))
        name = img_name(path)
        shutil.copyfile(src, os.path.join(STAGE, "img", name))
        out.append(f'<figure><img src="img/{name}" alt="{html.escape(alt)}" loading="lazy"><figcaption>{fig_tag(path, alt)}{html.escape(alt)}</figcaption></figure>')
    return f'<div class="grid">{"".join(out)}</div>'


def flow(line):
    m = re.match(r"\*\*(Fluxo[^:]*):\*\*\s*(.*)", line)
    steps = [s.strip() for s in m.group(2).split("→")]
    li = "".join(f'<li><span class="n">{i + 1}</span>{inline(s)}</li>' for i, s in enumerate(steps))
    return f'<div class="flow"><div class="fl">{inline(m.group(1))}</div><ol>{li}</ol></div>'


def table(rows):
    cells = [[c.strip() for c in r.strip().strip("|").split("|")] for r in rows if not re.match(r"^\|[-| ]+\|$", r.strip())]
    head = "".join(f"<th>{inline(c)}</th>" for c in cells[0])
    body = "".join("<tr>" + "".join(f"<td>{inline(c)}</td>" for c in r) + "</tr>" for r in cells[1:])
    return f'<div class="scroll"><table><thead><tr>{head}</tr></thead><tbody>{body}</tbody></table></div>'


lines = open(DOC, encoding="utf8").read().splitlines()
out, nav, i = [], [], 0
title = ""
while i < len(lines):
    ln = lines[i]
    if ln.startswith("# "):
        title = ln[2:]
        out.append(f"<h1>{inline(title)}</h1>")
    elif ln.startswith("## "):
        t = ln[3:]
        hid = "s%d" % len(nav)
        short = re.sub(r" · .*", "", t) if t.startswith("Ronda") else t.split(" · ")[0]
        nav.append(f'<a href="#{hid}">{html.escape(short)}</a>')
        cls = ' class="round"' if t.startswith("Ronda") else ""
        out.append(f'<h2 id="{hid}"{cls}>{inline(t)}</h2>')
    elif ln.startswith("### "):
        if ln.strip() == "### Notas":
            i += 1
            continue
        out.append(f"<h3>{inline(ln[4:])}</h3>")
    elif ln.startswith("!["):
        out.append(figures(ln))
    elif ln.startswith("**Fluxo"):
        out.append(flow(ln))
    elif ln.startswith("|"):
        rows = []
        while i < len(lines) and lines[i].startswith("|"):
            rows.append(lines[i])
            i += 1
        out.append(table(rows))
        continue
    elif ln.startswith("```"):
        i += 1
        buf = []
        while not lines[i].startswith("```"):
            buf.append(html.escape(lines[i]))
            i += 1
        out.append(f'<pre class="tree">{chr(10).join(buf)}</pre>')
    elif ln.startswith("- "):
        items = []
        while i < len(lines) and lines[i].startswith("- "):
            t = lines[i][2:]
            if t.startswith("🔴"):
                items.append(f'<li class="q">{inline(t)}</li>')
            elif t.startswith("🔵"):
                items.append(f'<li class="d">{inline(t)}</li>')
            else:
                items.append(f"<li>{inline(t)}</li>")
            i += 1
        out.append(f'<ul>{"".join(items)}</ul>')
        continue
    elif re.match(r"^\d+\. ", ln):
        items = []
        while i < len(lines) and re.match(r"^\d+\. ", lines[i]):
            items.append(f"<li>{inline(re.sub(r'^[0-9]+[.] ', '', lines[i]))}</li>")
            i += 1
        out.append(f'<ol>{"".join(items)}</ol>')
        continue
    elif ln.startswith("---"):
        out.append("<hr>")
    elif ln.strip() and not ln.startswith("**Como corrigir"):
        out.append(f"<p>{inline(ln)}</p>")
    i += 1

CSS = """
:root{color-scheme:light;--ink:#1d2433;--mut:#5b6475;--line:#e3e6ec;--red:#b3261e;--grn:#1a7f37;--blue:#1E3A8A;--bg:#fafbfc}
*{box-sizing:border-box;min-width:0}body{margin:0;font:15px/1.5 system-ui,Segoe UI,sans-serif;color:var(--ink);background:var(--bg);overflow-x:clip}
main{max-width:1180px;margin:0 auto;padding:24px 20px 60px}
h1{font-size:28px;margin:0 0 6px;line-height:1.1}h2{font-size:21px;margin:38px 0 10px;padding-top:12px;border-top:2px solid var(--ink)}
h2.round{background:#eef1f7;border-top-color:var(--blue);padding:10px 12px;border-radius:0 0 8px 8px}
h3{font-size:16px;margin:22px 0 8px}p{margin:6px 0}
ul,ol{margin:6px 0 10px 20px;padding:0}li{margin:4px 0}
li.d{list-style:none;margin-left:-20px;padding:6px 10px;border-left:4px solid var(--blue);background:#f1f4fb;border-radius:0 8px 8px 0}
li.q{list-style:none;margin-left:-20px;padding:10px 12px;border:2px solid var(--red);background:#fff;border-radius:10px}
li.q .rec+b,li.q .rec~b{color:var(--grn)}
.scroll{overflow-x:auto}
table{border-collapse:collapse;width:100%;font-size:13.5px;margin:8px 0}th,td{border:1px solid var(--line);padding:6px 8px;text-align:left;vertical-align:top}th{background:#f0f2f6}
code{font:12.5px Consolas,monospace;background:#eef0f4;padding:1px 4px;border-radius:4px;overflow-wrap:anywhere}
pre.tree{font:12.5px/1.5 Consolas,monospace;background:#fff;border:1px solid var(--line);border-radius:10px;padding:12px;overflow-x:auto}
.grid{display:grid;grid-template-columns:repeat(auto-fill,minmax(210px,1fr));gap:12px;margin:10px 0}
figure{margin:0;background:#fff;border:1px solid var(--line);border-radius:10px;overflow:hidden}
figure img{width:100%;display:block;background:#ddd}
figcaption{padding:7px 9px;font-size:13px}
.t{display:inline-block;font:700 10.5px system-ui;padding:2px 6px;border-radius:4px;color:#fff;margin-right:5px;vertical-align:1px}
.dec{background:var(--blue)}.open{background:var(--red)}.rec{background:var(--grn)}.new{background:#0b6e4f}.old{background:#8a5a00}.lab{background:#6b3fa0}.no{background:#777}
.flow{background:#fff;border:1px solid var(--line);border-radius:10px;padding:10px 12px;margin:10px 0}
.flow .fl{font-weight:700;margin-bottom:6px}
.flow ol{display:flex;flex-wrap:wrap;gap:8px;list-style:none;margin:0;padding:0}
.flow li{flex:1 1 150px;margin:0;background:#f4f6fa;border-radius:8px;padding:8px 10px;font-size:13.5px;position:relative}
.flow .n{display:inline-block;width:20px;height:20px;border-radius:50%;background:var(--blue);color:#fff;font:700 11px/20px system-ui;text-align:center;margin-right:6px}
.nav{display:flex;gap:14px;overflow-x:auto;white-space:nowrap;font-size:14px;margin:12px 0 0;padding-bottom:4px}.nav a{color:var(--ink);flex:none}
hr{border:0;border-top:1px dashed var(--line);margin:36px 0}
"""
ttl = "Pesquisa + Filtros · plano por rondas (v4)"
page = (f'<!DOCTYPE html><html lang="pt"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">'
        f'<title>{ttl}</title>'
        '<meta name="claude:search" content="Página de decisão do domínio Pesquisa e Filtros de uma app de realidade aumentada sobre um painel de azulejos, organizada por rondas de construção. Cada funcionalidade mostra as maquetas e, logo por baixo, a decisão: azul decidido, vermelho aberto, verde recomendado. Compara os filtros da pesquisa, do tempo e da galeria e mostra uma só lista de resultados. Parecido com um documento de revisão de design.">'
        f'<style>{CSS}</style></head><body><main>{out[0]}<div class="nav">{"".join(nav)}</div>{"".join(out[1:])}</main></body></html>')
open(os.path.join(STAGE, "index.html"), "w", encoding="utf8").write(page)
open(os.path.join(DOM, "study", "v4", "index.html"), "w", encoding="utf8").write(page)
print("ok", len(os.listdir(os.path.join(STAGE, "img"))), "images")
