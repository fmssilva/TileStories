"""Search + Filters study v4 (30 Dec, his comments on v3): one results list in three heights + the filter family regrouped.

Run from the repo root:  python proj_guides/domains/search-games/study/v4/_src/build_v4.py
Reuses the v3 builder (which reuses v2, v1 and the Time study CSS) as is; only the screens his comments ask for:
- ONE results list: the open search panel IS the list (typing -> keyboard down -> full page), same chip row, same rows, strip at the foot.
- the filter panel regrouped by question (WHAT · WHEN · WHERE) in the gallery's TsFilterPanel anatomy (footer ⇅ · N shown · ⌃).
Glass c (dev 30 Dec: +0.25 only on bars and panels over content; no blur). MAQUETA only: nothing here is app code.
"""
import importlib.util
import os

HERE = os.path.dirname(os.path.abspath(__file__))
V4 = os.path.dirname(HERE)
OUT = os.path.join(V4, "img")
spec = importlib.util.spec_from_file_location("search_v3", os.path.join(V4, "..", "v3", "_src", "build_v3.py"))
V3 = importlib.util.module_from_spec(spec)
spec.loader.exec_module(V3)
B, S, T = V3.B, V3.S, V3.T
ic, shot, navbar, CAT, REC, IMG = V3.ic, V3.shot, V3.navbar, V3.CAT, V3.REC, V3.IMG
chiprow, strip, field_open, row, LIT = V3.chiprow, V3.strip, V3.field_open, V3.row, V3.LIT

CSS4 = r"""
.seeall{display:flex;justify-content:space-between;align-items:center;padding:8px 10px;font:700 13.5px Atk;color:var(--accent)}
.cnt4{font:500 12.5px Atk;color:var(--ink2);padding:0 10px 2px}
.lst{padding:0 10px}
.lst .prow{padding:7px 0}
.lst .prow .th{width:44px;height:44px;border-radius:10px}
.lst .prow .pn{font-size:15px}
.outg4{display:flex;justify-content:space-between;align-items:center;padding:9px 10px;font:700 11px Atk;letter-spacing:.12em;color:var(--ink2);border-top:1.5px solid var(--divider)}
.mt4{display:grid;grid-template-columns:1fr 1fr 1fr;gap:6px;padding:4px 10px 6px}
.mt4 .mtile{height:64px;border-radius:10px;background-size:cover;background-position:center}
.grab4{width:40px;height:5px;border-radius:3px;background:var(--divider);margin:2px auto 6px}
.gq{font:700 11px Atk;letter-spacing:.14em;color:var(--ink);margin:12px 0 4px;display:flex;justify-content:space-between}
.gq i{font-style:normal;font-weight:500;letter-spacing:0;color:var(--ink2)}
.gs{font:600 10px Atk;letter-spacing:.12em;color:var(--ink2);margin:6px 0 2px}
.foot4{display:flex;align-items:center;gap:10px;margin-top:12px}
.foot4 .n{flex:1;text-align:right;font:500 13px Atk;color:var(--ink2)}
"""

ROWS = [("Church of São Vicente", "Religious · rebuilt 1582", "religious", "tb_now_bw.jpg", "4 m"),
        ("Cathedral", "Religious · from 1147", "religious", "tb_now_bw.jpg", "here"),
        ("Conceição Velha", "Religious · lost 1755", "religious", "tb_now_bw.jpg", "7 m")]


def prows(n=3, other=True):
    out = "".join(f'<div class="prow"><div class="th" style="background-image:url({IMG}{im})"><i style="background:{CAT[c]}"></i></div>'
                  f'<div><div class="pn">{nm}</div><div class="ps">{sub}</div></div><span class="pr">{ic("pin", 14)} {d}</span></div>'
                  for nm, sub, c, im, d in ROWS[:n])
    if other:
        out += (f'<div class="prow other"><div class="th" style="background-image:url({IMG}tb_now_bw.jpg)"><i style="background:{CAT["religious"]}"></i></div>'
                f'<div><div class="pn">Memorial Church</div><div class="ps">Religious · other time</div></div>'
                f'<span class="pr"><span class="ty">1890</span>{ic("chev", 14)}</span></div>')
    return f'<div class="lst">{out}</div>'


def media(n=3):
    ims = ("tb_now_bw.jpg", "wall_alfama.jpg", "tb_now_bw.jpg", "wall_alfama.jpg")
    return '<div class="mt4">' + "".join(f'<div class="mtile" style="background-image:url({IMG}{u})"></div>' for u in ims[:n]) + "</div>"


def chips_results():
    return chiprow([("Religious ✕", None, "on"), ("Royal", 1, ""), ("⇅ Nearest", None, ""), ("⚙ More", None, "")])


def list_body(full=False):
    return (chips_results() + '<div class="cnt4">4 places · 1 section · 4 media · c. 1700</div>'
            + '<div class="gh">PLACES · 4</div>' + prows(3 if full else 2)
            + '<div class="gh">SECTIONS · 1</div>'
            + row("Up on the hill", "Section · 3 churches", "culture", "pin", f'{ic("chev", 14)}')
            + '<div class="gh">MEDIA · 4</div>' + media(3)
            + f'<div class="outg4"><span>OUTSIDE YOUR FILTER · 9</span>{ic("down", 14)}</div>')


# 1 · typing: v3's typing state + «See all 7 ›» (the way into the same list)
def list_typing():
    chips = chiprow([("All", None, ""), ("Religious", 3, ""), ("Royal", 1, ""), ("Military", 0, "zero"), ("By the river", None, ""), ("⚙ More", None, "")])
    body = (chips + '<div class="gh">PLACES</div>'
            + row("<b>Chur</b>ch of São Vicente", "Religious · keyword", "religious", "church", f'4 m {ic("chev", 14)}')
            + row("Cathedral", "Religious · same as <b>chur</b>ch", "religious", "church", f'here {ic("chev", 14)}')
            + '<div class="gh">SECTIONS · MEDIA</div>'
            + row("Up on the hill", "Section · 3 <b>chur</b>ches", "culture", "pin", f'{ic("chev", 14)}')
            + f'<div class="seeall">See all 9 {ic("chev", 14)}</div>'
            + '<div class="ask"><span class="az"></span>Ask Azu: «chur…»</div>'
            + strip(hits=(1, 3, 5)))
    inner = (f'<div class="bg"></div>{S.wall_marks()}{field_open("chur")}'
             f'<div class="drop g oc" style="top:100px;padding:8px 6px">{body}</div>{S.keyboard()}')
    return shot("v4_01_list_typing", "1 · A lista, a escrever: chips · ≤ 5 linhas por tipo · «See all 9» · Ask · faixa" + REC, inner)


# 2 · Enter / See all / keyboard down: the SAME panel grows to the Time line; same chips (+ ⇅), same rows, strip stays at the foot
def list_half():
    body = f'<div class="grab4"></div>{list_body()}'
    inner = (f'<div class="bg"></div>{S.wall_marks(lit=LIT)}{field_open("churches", typing=False).replace('search g on', 'search g')}'
             f'<div class="drop g oc" style="top:100px;bottom:140px;padding:6px 6px;overflow:hidden;display:flex;flex-direction:column">'
             f'<div style="flex:1;overflow:hidden">{body}</div>'
             f'{strip(hits=(1, 3, 5))}</div>{B.tline()}{navbar()}')
    return shot("v4_02_list_half", "2 · A mesma lista, teclado em baixo: a mesma folha cresce até à linha do Tempo; ⇅ entra nos chips; a faixa fica no pé" + REC, inner)


# 3 · drag up: the same list as the page «Results» (Home › Results), still the same chips, rows and strip
def list_full():
    head = (f'<div class="ptop"><div class="r1"><div class="disc g">{ic("back", 22)}</div><div class="tt"><div class="t">Results</div>'
            f'<div class="p">Home › Results</div></div></div>'
            f'<div style="margin-top:10px">{S.search_field("churches", clear=True)}</div></div>')
    body = (f'<div class="body" style="top:168px;left:10px;right:10px;bottom:178px;z-index:2;overflow:hidden">{list_body(full=True)}</div>'
            f'<div style="position:absolute;left:10px;right:10px;bottom:92px;z-index:3">{strip(hits=(1, 3, 5))}</div>')
    inner = (f'<div class="page"><div class="wallfaint" style="background-image:url({IMG}wall_alfama.jpg)"></div></div>{body}{head}{navbar()}')
    return shot("v4_03_list_full", "3 · A mesma lista a ecrã inteiro: página «Results» no caminho; ‹ volta à parede com tudo ligado" + REC, inner)


# 4 · the filter panel regrouped by question, in the gallery's anatomy
def panel():
    ch = lambda w, n=None, on=False: f'<span class="chip2 g2 {"on" if on else ""}">{w}{f" <span class=c>{n}</span>" if n is not None else ""}</span>'
    kinds = "".join(f'<div class="kind {"on" if n == "Religious" else ""}"><div class="disc g2" style="background:{CAT[c] if c else "var(--glass)"};'
                    f'{"" if c else "color:var(--ink)"}">{ic(i, 20)}</div>{n}</div>' for n, c, i in S.KINDS)
    keys = "".join(f'<span class="key {"on" if k == "BAROQUE" else ""}">{k}</span>' for k in ("MEDIEVAL", "DISCOVERIES", "BAROQUE", "POMBALINE", "LIBERAL"))
    pnl = (f'<div class="fp g oc" style="top:100px;bottom:96px;overflow:hidden"><div class="fpi" style="padding:6px 8px">'
           f'<div style="display:flex;justify-content:space-between;align-items:center">'
           f'<div class="fld g2 chosen">Religious · Baroque<span class="n">· 3</span>{ic("up", 16)}</div><div class="fld g2 mini">Clear</div></div>'
           f'<div class="gq">WHAT<i>kind (+Also) · interests</i></div><div class="kinds" style="margin-top:2px">{kinds}</div>'
           f'<div class="chips" style="margin-top:6px">{ch("Architecture", 2)}{ch("Daily life", 1)}{ch("Faith", 3)}</div>'
           f'<div class="gq">WHEN<i>the wall\'s time</i></div><div class="well" style="padding:8px 10px"><div class="keys" style="margin:0 -10px;padding:3px 10px">{keys}</div></div>'
           f'<div class="gs">IN THE YEAR SHOWN</div><div class="chips">{ch("Standing", 2)}{ch("Damaged", 0)}{ch("Lost", 1)}</div>'
           f'<div class="gq">WHERE<i>sections of the wall</i></div><div class="chips">{ch("Up on the hill", 2)}{ch("By the river", 1)}{ch("The palace", 0)}</div>'
           f'<div class="link">{ic("info", 16)} What the marks mean<span>{ic("chev", 16)}</span></div>'
           f'<div class="foot4"><div class="fld g2 mini">{ic("sort", 15)} Nearest</div><span class="n">3 shown</span><div class="x g2">{ic("up", 18)}</div></div>'
           f'</div></div>')
    inner = f'<div class="bg"></div>{S.wall_marks(lit=LIT)}{B.top("", filt_n=2, band_h=110)}{pnl}{navbar()}'
    return shot("v4_04_panel", "4 · Painel de filtros por pergunta: WHAT · WHEN (+ estado no ano) · WHERE; pé da galeria ⇅ · N shown · ⌃" + REC, inner)


def main():
    shots = [list_typing(), list_half(), list_full(), panel()]
    css = (T.CSS + S.CSS + B.CSS2 + V3.CSS3 + CSS4).replace("FONTS/", T.FONTS).replace("IMG", IMG)
    css = css.replace("../../../../../TileStories", "../../../../../../TileStories").replace("../../../time/", "../../../../time/")
    body = "".join(shots).replace("../../../time/", "../../../../time/")
    src = os.path.join(HERE, "screens.html")
    open(src, "w", encoding="utf8").write(f'<!DOCTYPE html><html lang="pt"><head><meta charset="utf-8"><title>Pesquisa + Filtros v4</title>'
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
