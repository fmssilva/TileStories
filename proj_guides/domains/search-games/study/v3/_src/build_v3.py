"""Search + Filters study v3 (30 Dec, after the completeness audit): only the screens no earlier mockup or Lab print shows.

Run from the repo root:  python proj_guides/domains/search-games/study/v3/_src/build_v3.py
Composes the DECIDED pieces (chip row under the field: calls 137 e / 141 a, _4.6 S4; grouped rows: S1 + 150 b; strip at the panel's
foot: 145 B4, _4.6.1 B5; empty field: S10 + _4.7 W5; pill in the field when closed: S4) with Time's sync, on the glass the developer
chose 30 Dec (c: +0.25 only on bars and panels over content; no blur). Reuses the v2 builder (which reuses v1 + the Time study CSS).
MAQUETA only: nothing here is app code.
"""
import importlib.util
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
V3 = os.path.dirname(HERE)
OUT = os.path.join(V3, "img")
spec = importlib.util.spec_from_file_location("search_v2", os.path.join(V3, "..", "v2", "_src", "build_v2.py"))
B = importlib.util.module_from_spec(spec)
spec.loader.exec_module(B)
S, T = B.S, B.T
ic, shot, navbar, CAT, REC, IMG = B.ic, B.shot, B.navbar, B.CAT, B.REC, B.IMG

CSS3 = r"""
.crow{display:flex;gap:6px;overflow:hidden;padding:2px 2px 8px;-webkit-mask:linear-gradient(90deg,#000 88%,transparent)}
.crow .chip2{height:34px;display:inline-flex;align-items:center;gap:6px;padding:0 11px;border-radius:17px;font:600 13.5px Atk;white-space:nowrap;color:var(--ink)}
.crow .chip2.on{background:var(--accent);color:var(--accentInk);border-color:var(--accent)}
.crow .chip2.zero{opacity:.45}
.crow .chip2 .c{font:700 11.5px Atk}
.gh{font:700 10.5px Atk;letter-spacing:.14em;color:var(--ink2);padding:6px 10px 0}
.strip{position:relative;height:74px;border-radius:14px;margin:6px 4px 2px;overflow:hidden;background:url(IMGwall_alfama.jpg) center 40%/cover}
.strip .ch{position:absolute;top:0;bottom:0;border-left:1px solid rgba(255,255,255,.75)}
.strip .cn{position:absolute;top:4px;width:20px;height:20px;border-radius:50%;background:var(--solid);font:700 11px/20px Atk;text-align:center;color:var(--ink);transform:translateX(-50%)}
.strip .tk{position:absolute;width:11px;height:11px;border-radius:50%;border:2px solid #fff;transform:translate(-50%,-50%)}
.strip .tk.hit{background:#F2B544;box-shadow:0 0 0 2px #1d1a16}
.strip .tk.off{background:rgba(255,255,255,.55)}
.strip .cam{position:absolute;top:6px;bottom:6px;border:2px solid #1E3A8A;border-radius:6px}
.strip .lg{position:absolute;right:6px;bottom:6px;width:26px;height:26px;border-radius:50%;background:var(--solid);display:flex;align-items:center;justify-content:center;color:var(--ink)}
.cancel{height:40px;padding:0 14px;border-radius:20px;background:var(--accent);color:var(--accentInk);font:700 14px Atk;display:flex;align-items:center}
.top2{position:absolute;top:44px;left:12px;right:12px;display:flex;gap:8px;align-items:center;z-index:7}
.fpill{display:inline-flex;align-items:center;gap:5px;height:28px;padding:0 6px 0 10px;border-radius:14px;background:var(--accent);color:var(--accentInk);font:700 12.5px Atk;white-space:nowrap}
.edgem{position:absolute;right:0;z-index:6;height:34px;border-radius:17px 0 0 17px;display:flex;align-items:center;gap:6px;padding:0 8px 0 10px;font:600 12.5px Atk;color:var(--ink);box-shadow:0 0 0 2.5px #F2B544}
.edgem .m{font:600 11px Atk;color:var(--ink2)}
.drow{display:flex;gap:6px;align-items:center;margin:6px 0 4px;overflow:hidden}
.cnt{font:500 13px Atk;color:var(--ink2);margin:2px 0 4px}
.outg{display:flex;justify-content:space-between;align-items:center;padding:10px 0;font:700 11.5px Atk;letter-spacing:.12em;color:var(--ink2);border-top:1.5px solid var(--divider)}
.link{display:flex;justify-content:space-between;align-items:center;margin-top:12px;padding:10px 12px;border-radius:14px;font:600 14px Atk;box-shadow:0 0 0 2px #F2B544}
"""

LIT = {"São Vicente", "Cathedral", "Conceição Velha"}


def chiprow(chips):
    out = ""
    for label, n, state in chips:
        c = f' <span class="c">{n}</span>' if n is not None else ""
        out += f'<span class="chip2 g2 {state}">{label}{c}</span>'
    return f'<div class="crow">{out}</div>'


def strip(hits=(), cam=(0.30, 0.48)):
    chs = "".join(f'<i class="ch" style="left:{x*100:.0f}%"></i><span class="cn" style="left:{(x+0.125)*100:.1f}%">{i+1}</span>'
                  for i, x in enumerate((0, 0.25, 0.5, 0.75)))
    pts = [(0.08, .7), (0.18, .45), (0.33, .62), (0.41, .38), (0.47, .72), (0.58, .5), (0.66, .75), (0.83, .45), (0.92, .66)]
    tks = "".join(f'<i class="tk {"hit" if i in hits else "off"}" style="left:{x*100:.0f}%;top:{y*100:.0f}%"></i>' for i, (x, y) in enumerate(pts))
    return (f'<div class="strip">{chs}{tks}<i class="cam" style="left:{cam[0]*100:.0f}%;width:{(cam[1]-cam[0])*100:.0f}%"></i>'
            f'<span class="lg">{ic("search", 15)}</span></div>')


def field_open(text, typing=True):
    t = f'{text}<span class="caret"></span>' if typing else text
    tail = ic("close", 18) if text else ""
    ph = "" if text else ' style="color:var(--ink2)"'
    return (f'<div class="top2"><div class="search g on">{ic("search")}<span class="sp"{ph}>{t or "Search or ask"}</span>{tail}{ic("mic")}{ic("sliders")}</div>'
            f'<span class="cancel">Cancel</span></div>')


def row(name, sub, cat, icon, right=""):
    return S.s_row(name, sub, cat, icon, right)


# 1 · the recommended whole, typing: chip row · grouped rows · Ask · strip
def whole_typing():
    chips = chiprow([("All", None, ""), ("Religious", 3, ""), ("Royal", 1, ""), ("Military", 0, "zero"), ("By the river", None, ""), ("⚙ More", None, "")])
    body = (chips + '<div class="gh">PLACES</div>'
            + row("<b>Chur</b>ch of São Vicente", "Religious · keyword", "religious", "church", f'4 m {ic("chev", 14)}')
            + row("Cathedral", "Religious · same as <b>chur</b>ch", "religious", "church", f'here {ic("chev", 14)}')
            + '<div class="gh">SECTIONS · MEDIA</div>'
            + row("Up on the hill", "Section · 3 <b>chur</b>ches", "culture", "pin", f'{ic("chev", 14)}')
            + row("The <b>chur</b>ch before 1755", "Painting · São Vicente", "economic", "image", f'{ic("chev", 14)}')
            + '<div class="ask"><span class="az"></span>Ask Azu: «chur…»</div>'
            + strip(hits=(1, 3, 5)))
    inner = (f'<div class="bg"></div>{S.wall_marks()}{B.top("", band_h=0)}'.replace('<div class="top">', '<div class="top" style="display:none">')
             + f'{field_open("chur")}<div class="drop g oc" style="top:100px;padding:8px 6px">{body}</div>{S.keyboard()}')
    return shot("v3_01_typing", "1 · A escrever: linha de chips sob o campo · linhas por tipo · Ask · faixa da parede no pé" + REC, inner)


# 2 · empty field: chips · Recent (Expert) · For you · Near you · Highlights · strip
def whole_empty():
    chips = chiprow([("All", None, "on"), ("Religious", 4, ""), ("Royal", 2, ""), ("Military", 1, ""), ("⚙ More", None, "")])
    body = (chips + '<div class="gh">RECENT</div>' + row("churches", "Recent search", "culture", "clock", ic("close", 14))
            + '<div class="gh">FOR YOU · NEAR YOU · HIGHLIGHTS</div>'
            + row("Conceição Velha", "For you · also lost in 1755", "religious", "church", f'7 m {ic("chev", 14)}')
            + row("Cathedral", "Near you · here", "religious", "church", f'here {ic("chev", 14)}')
            + row("Castle Hill", "Highlight", "military", "castle", f'6 m {ic("chev", 14)}')
            + '<div class="ask"><span class="az"></span>Ask Azu anything</div>' + strip(hits=()))
    inner = (f'<div class="bg"></div>{S.wall_marks(lit=set(), dim=False)}{field_open("")}'
             f'<div class="drop g oc" style="top:100px;padding:8px 6px">{body}</div>{S.keyboard()}')
    return shot("v3_02_empty", "2 · Campo vazio: chips · Recentes (Expert) · Para ti · Perto de ti · Destaques · faixa" + REC, inner)


# 3 · closed with a filter: the pill in the field, others dimmed, off-screen results at the edge
def closed_pill():
    fld = (f'<div class="top"><div class="search g">{ic("search")}<span class="fpill">Religious {ic("close", 12)}</span>'
           f'<span class="sp"></span>{ic("mic")}{ic("sliders")}</div><div class="disc g">{ic("gear")}</div></div>')
    edge = (f'<div class="edgem g" style="top:232px">{ic("church", 14)}Igreja da Graça<span class="m">5 m ›</span></div>'
            f'<div class="edgem g" style="top:282px">{ic("church", 14)}São Roque<span class="m">9 m ›</span></div>')
    inner = (f'<div class="bg"></div>{S.wall_marks(lit=LIT)}{fld}{edge}'
             f'<div class="pill g" style="bottom:146px">3 here · 2 off screen · list<span class="go">{ic("up", 18)}</span></div>'
             f'{B.tline()}{navbar()}')
    return shot("v3_03_closed", "3 · Pesquisa fechada com filtro: pílula no campo, outros esbatidos, achados fora do ecrã na borda" + REC, inner)


# 4 · the full panel (More / ⚙): every group, WHEN = Time's part, the Map key link
def panel():
    def grp(title, chips, note=""):
        n = f'<i>{note}</i>' if note else ""
        return f'<div class="grp"><div class="gt">{title}{n}</div><div class="chips">{"".join(chips)}</div></div>'
    ch = lambda w, n=None, on=False: f'<span class="chip2 g2 {"on" if on else ""}">{w}{f" <span class=c>{n}</span>" if n is not None else ""}</span>'
    kinds = "".join(f'<div class="kind {"on" if n == "Religious" else ""}"><div class="disc g2" style="background:{CAT[c] if c else "var(--glass)"};'
                    f'{"" if c else "color:var(--ink)"}">{ic(i, 20)}</div>{n}</div>' for n, c, i in S.KINDS)
    keys = "".join(f'<span class="key {"on" if k == "BAROQUE" else ""}">{k}</span>' for k in ("MEDIEVAL", "DISCOVERIES", "BAROQUE", "POMBALINE", "LIBERAL"))
    pnl = (f'<div class="fp g oc" style="top:100px;bottom:96px;overflow:hidden"><div class="fpi" style="padding:6px 8px">'
           f'<div style="display:flex;justify-content:space-between;align-items:center"><b style="font:600 22px Fraunces">Filters</b>'
           f'<div class="fld g2 mini">Clear</div></div>'
           f'<div class="grp"><div class="gt">KIND OF PLACE<i>main + Also</i></div></div><div class="kinds" style="margin-top:4px">{kinds}</div>'
           + grp("SECTION", [ch("Up on the hill", 2), ch("By the river", 1), ch("The palace", 0)])
           + grp("IN THE YEAR SHOWN", [ch("Standing", 2), ch("Damaged", 0), ch("Lost", 1)], "Time · Baroque 1640–1755")
           + f'<div class="grp"><div class="gt">WHEN<i>the wall\'s time</i></div><div class="well" style="padding:8px 10px"><div class="keys" style="margin:0 -10px;padding:3px 10px">{keys}</div></div></div>'
           + grp("INTERESTS", [ch("Architecture", 2), ch("Daily life", 1), ch("Faith", 3)])
           + f'<div class="link">{ic("info", 16)} What the marks mean<span>{ic("chev", 16)}</span></div>'
           + f'<div class="fpfoot"><span class="cancel" style="flex:1;justify-content:center">Show 3 places</span></div></div></div>')
    inner = (f'<div class="bg"></div>{S.wall_marks(lit=LIT)}{B.top("", filt_n=1, band_h=110)}{pnl}{navbar()}')
    return shot("v3_04_panel", "4 · Painel «More»: tipo (+Also) · secção · no ano mostrado · WHEN · interesses · «What the marks mean ›»" + REC, inner)


# 5 · results in the dock (Half): direct row · count line · this time · other times · media · Outside your filter
def results_dock():
    drow = (f'<div class="drow"><span class="fpill">Religious {ic("close", 12)}</span><span class="chip2 g2" style="height:28px;display:inline-flex;align-items:center;padding:0 10px;border-radius:14px;font:600 12.5px Atk">'
            f'{ic("sort", 14)} Nearest</span></div><div class="cnt">3 places in c. 1700 · 1 in other times · 4 media</div>')
    other = (f'<div class="prow other"><div class="th" style="background-image:url({IMG}tb_now_bw.jpg)"><i style="background:{CAT["religious"]}"></i></div>'
             f'<div><div class="pn">Memorial Church</div><div class="ps">Religious · built 1890</div></div>'
             f'<span class="pr"><span class="ty">1890</span>{ic("chev", 14)}</span></div>')
    dock = (f'<div class="dockr g oc" style="bottom:140px;top:250px;overflow:hidden"><div class="grab"></div><div class="hd"><span class="eyebrow">RESULTS</span></div>'
            f'{drow}<div class="hd2" style="padding-left:0">IN C. 1700 · 3</div>{S.p_rows(2)}'
            f'<div class="hd2" style="padding-left:0">OTHER TIMES · 1</div>{other}'
            f'<div class="outg"><span>OUTSIDE YOUR FILTER · 9</span>{ic("down", 14)}</div></div>')
    inner = (f'<div class="bg"></div>{S.wall_marks(lit=LIT)}{B.top("churches", clear=True, filt_n=1, band_h=120)}{dock}{B.tline()}{navbar()}')
    return shot("v3_05_dock", "5 · «results» na doca: linha direta · contagem · este tempo · outros tempos · «Outside your filter · N»" + REC, inner)


def main():
    shots = [whole_typing(), whole_empty(), closed_pill(), panel(), results_dock()]
    css = (T.CSS + S.CSS + B.CSS2 + CSS3).replace("FONTS/", T.FONTS).replace("IMG", IMG)
    css = css.replace("../../../../../TileStories", "../../../../../../TileStories").replace("../../../time/", "../../../../time/")
    body = "".join(shots).replace("../../../time/", "../../../../time/")
    src = os.path.join(HERE, "screens.html")
    open(src, "w", encoding="utf8").write(f'<!DOCTYPE html><html lang="pt"><head><meta charset="utf-8"><title>Pesquisa + Filtros v3</title>'
                                          f'<style>{css}</style></head><body>{T.SVGDEF}{body}</body></html>')
    from playwright.sync_api import sync_playwright
    from PIL import Image
    os.makedirs(OUT, exist_ok=True)
    with sync_playwright() as pw:
        br = pw.chromium.launch()
        pg = br.new_page(viewport={"width": 1800, "height": 1200}, device_scale_factor=1)
        pg.goto("file:///" + src.replace("\\", "/"))
        pg.wait_for_timeout(1200)
        for el in pg.query_selector_all("section.shot"):
            p = os.path.join(OUT, el.get_attribute("id") + ".png")
            el.screenshot(path=p)
            Image.open(p).convert("RGB").save(p[:-4] + ".jpg", quality=85)
            os.remove(p)
        br.close()
    print("prints in", OUT)


if __name__ == "__main__":
    main()
