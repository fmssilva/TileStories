"""Search + Filters study v2 (30 Dec): plan over 6 dimensions + sync with Time. Prints to ../img/*.jpg (Premium light, phone).

Run from the repo root:  python proj_guides/domains/search-games/study/v2/_src/build_v2.py
Reuses the v1 search builder (../../mockups/build_mockups.py, which reuses the Time study's look CSS) as is.
No blur (dev 30 Dec: blur is expensive in Unity). Panels over the wall use the more opaque «over content» surface;
the top band is a smooth gradient. The kit decides both values (U-KIT-GLASS-SEEN). MAQUETA only: nothing here is app code.
"""
import importlib.util
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
V2 = os.path.dirname(HERE)
OUT = os.path.join(V2, "img")
V1 = os.path.join(V2, "..", "mockups", "build_mockups.py")
spec = importlib.util.spec_from_file_location("search_v1", V1)
S = importlib.util.module_from_spec(spec)
spec.loader.exec_module(S)
T = S.T
ic, shot, navbar, chip, mark_at, CAT = S.ic, S.shot, S.navbar, S.chip, S.mark_at, S.CAT
REC = S.REC
IMG = S.IMG

CSS2 = r"""
.g,.g2{backdrop-filter:none!important;-webkit-backdrop-filter:none!important}
/* over content: the more opaque surface (no blur); value = kit token, here only a stand-in */
.oc{background:color-mix(in srgb,var(--solid) 94%,transparent)!important}
.band{background:linear-gradient(180deg,color-mix(in srgb,var(--solid) 88%,transparent) 0,color-mix(in srgb,var(--solid) 60%,transparent) 55%,transparent 100%)!important}
.tline{position:absolute;left:24px;right:24px;bottom:94px;height:40px;border-radius:20px;display:flex;align-items:center;gap:10px;padding:0 6px 0 14px;z-index:6;font:600 14px Atk;color:var(--ink)}
.tline .yr{font:700 15px Atk}
.tline .er{color:var(--ink2);font-weight:500}
.tline .ax{flex:1;height:2px;background:var(--divider);position:relative;border-radius:1px}
.tline .ax i{position:absolute;top:-4px;height:10px;border-radius:5px;background:#1E3A8A}
.tline .ax b{position:absolute;top:-5px;width:12px;height:12px;border-radius:50%;background:#F2B544;border:2px solid var(--solid)}
.tline .up{width:30px;height:30px;border-radius:50%;display:flex;align-items:center;justify-content:center}
.ty{font:700 11px Atk;color:#fff;background:#1E3A8A;border-radius:8px;padding:2px 7px;white-space:nowrap}
.cnote{position:absolute;z-index:9;font:700 10.5px/1.3 Atk;color:#fff;background:#1a7f37;border-radius:7px;padding:3px 7px;max-width:170px}
.rnote{position:absolute;z-index:9;font:700 10.5px/1.3 Atk;color:#fff;background:#9b1c1c;border-radius:7px;padding:3px 7px;max-width:170px}
.cats{display:flex;gap:6px;flex-wrap:wrap;padding:4px 10px 6px}
.hd2{font:700 11px Atk;letter-spacing:.14em;color:var(--ink2);padding:8px 12px 2px;display:flex;justify-content:space-between}
.hd2 i{font-style:normal;font-weight:500;letter-spacing:0;color:var(--ink3)}
.prow.other{opacity:.85}
.prow .pr .ty{margin-left:4px}
.sortm{position:absolute;right:20px;border-radius:16px;padding:6px;z-index:8;font:500 14px Atk;min-width:170px}
.sortm div{padding:8px 10px;border-radius:10px;display:flex;justify-content:space-between}
.sortm div.on{background:rgba(30,58,138,.10);font-weight:700}
"""

LIT = {"São Vicente", "Cathedral", "Conceição Velha"}


def tline(year="c. 1700", era="Baroque", bar=None, dot=0.55):
    inner = f'<i style="left:{bar[0]*100:.0f}%;width:{(bar[1]-bar[0])*100:.0f}%"></i>' if bar else f'<b style="left:{dot*100:.0f}%"></b>'
    return (f'<div class="tline g">{ic("clock", 17)}<span class="yr">{year}</span><span class="er">{era}</span>'
            f'<span class="ax">{inner}</span><span class="up">{ic("up", 18)}</span></div>')


def top(text="", typing=False, clear=False, filt_n=0, band_h=0):
    return S.top(text, typing, clear, filt_n, band_h)


def s_row(*a, **k):
    return S.s_row(*a, **k)


# 1 · typing: suggestions on the over-content surface
def typing():
    rows = (s_row("<b>Chur</b>ch of São Vicente", "Religious · keyword", "religious", "church", f'4 m {ic("chev", 14)}', True)
            + s_row("Cathedral", "Religious · same as <b>chur</b>ch", "religious", "church", f'on screen {ic("chev", 14)}')
            + s_row("Memorial <b>Chur</b>ch", "Religious · not in c. 1700", "religious", "church", f'<span class="ty">1890</span>{ic("chev", 14)}')
            + '<div class="sep"></div>'
            + f'<div class="all"><span>See all 4 places · 4 media</span>{ic("chev", 16)}</div>'
            + '<div class="ask"><span class="az"></span>Ask Azu: «chur…»</div>')
    inner = (f'<div class="bg"></div>{S.wall_marks()}{top("chur", typing=True, band_h=120)}'
             f'<div class="drop g oc" style="top:104px">{rows}</div>{S.keyboard()}'
             f'<div class="cnote" style="left:190px;top:444px;max-width:190px">outro tempo: «1890» = tocar leva o relógio a 1890 e abre o lugar</div>')
    return shot("v2_01_typing", "1 · Escrever: ≤ 5 linhas sob o campo, superfície «sobre conteúdo» (sem blur)" + REC, inner)


# 2 · empty focus: Recent › Near you › categories › Ask
def empty_focus():
    rec = (s_row("churches", "Recent", "religious", "clock", "") + s_row("tiles 1755", "Recent", "economic", "clock", ""))
    near = (s_row("Cathedral", "Religious · on screen", "religious", "church", f'here {ic("chev", 14)}')
            + s_row("Castle Hill", "Military · 6 m", "military", "castle", f'6 m {ic("chev", 14)}'))
    cats = "".join(f'<span class="chip2 g2">{w}</span>' for w in ("Religious", "Military", "Royal", "Trade", "Culture"))
    body = (f'<div class="hd2">RECENT<i>Forget clears</i></div>{rec}<div class="sep"></div>'
            f'<div class="hd2">NEAR YOU</div>{near}<div class="sep"></div>'
            f'<div class="hd2">BROWSE</div><div class="cats">{cats}</div>'
            f'<div class="ask"><span class="az"></span>Ask Azu anything</div>')
    inner = (f'<div class="bg"></div>{S.wall_marks(lit=set())}{top("", typing=True, band_h=120)}'
             f'<div class="drop g oc" style="top:104px">{body}</div>{S.keyboard()}')
    return shot("v2_02_empty", "2 · Campo vazio em foco: Recentes › Perto de ti › categorias › Perguntar ao Azu" + REC, inner)


# 3 · results on the wall: the wall is the result; one summary button; time line below
def wall_results():
    inner = (f'<div class="bg"></div>{S.wall_marks(lit=LIT)}'
             f'{top("churches", clear=True, filt_n=1, band_h=160)}{S.filter_row(102, "Religious", "1")}'
             f'<div class="pill g" style="bottom:146px">3 places · 4 media<span class="go">{ic("up", 18)}</span></div>'
             f'{tline()}{navbar()}')
    return shot("v2_03_wall", "3 · Resultados na parede: os 3 com aro dourado, os outros esbatidos; 1 botão-resumo; a linha do Tempo fica" + REC, inner)


# 4 · filter panel: WHEN = Time's part, writes the wall's reading
def panel(gallery=False):
    if gallery:
        kinds = "".join(f'<span class="chip2 g2 {"on" if w == "Photos" else ""}">{w}</span>' for w in ("All", "3D", "360°", "Photos", "Videos", "Audio"))
        kinds = f'<div class="chips" style="margin:12px 0 4px">{kinds}</div>'
        head = "Photos · Pombaline"
        foot = f'<span style="font:500 13px Atk;color:var(--ink2)">6 media</span><div class="fld g2 mini">{ic("sort", 15)} Oldest</div>'
    else:
        kinds = "".join(f'<div class="kind {"on" if n == "Religious" else ""}"><div class="disc g2" style="background:{CAT[c] if c else "var(--glass)"};'
                        f'{"" if c else "color:var(--ink)"}">{ic(i, 20)}</div>{n}</div>' for n, c, i in S.KINDS)
        kinds = f'<div class="kinds">{kinds}</div>'
        head = "Religious · Pombaline"
        foot = f'<span style="font:500 13px Atk;color:var(--ink2)">3 places · 4 media</span><div class="x g2">{ic("up", 18)}</div>'
    keys = "".join(f'<span class="key {"on" if k == "POMBALINE" else ""}">{k}</span>' for k in ("BAROQUE", "POMBALINE", "LIBERAL", "20TH C.", "TODAY"))
    today = "".join(f'<span class="chip2 g2">{w} <span class="c">{n}</span></span>' for w, n in (("Standing", 2), ("Altered", 0), ("Lost", 1)))
    grp_today = "" if gallery else f'<div class="grp"><div class="gt">TODAY</div><div class="chips">{today}</div></div>'
    pnl = (f'<div class="fp g oc" style="top:108px"><div class="fpi">'
           f'<div style="display:flex;justify-content:space-between;align-items:center">'
           f'<div class="fld g2 chosen">{head}<span class="n">· 2</span>{ic("up", 16)}</div><div class="fld g2 mini">Clear</div></div>'
           f'{kinds}'
           f'<div class="grp"><div class="gt">WHEN<i>1755–1807 · the wall\'s time</i></div><div class="well" style="padding:8px 10px">'
           f'<div class="keys" style="margin:0 -10px;padding:3px 10px">{keys}</div></div></div>'
           f'{grp_today}<div class="fpfoot">{foot}</div></div></div>')
    bg = f'<div class="bg"></div>{S.wall_marks(lit=LIT)}' if not gallery else (
        f'<div class="page"><div class="wallfaint" style="background-image:url({IMG}wall_alfama.jpg)"></div></div>'
        f'<div class="body" style="top:520px;left:16px;right:16px;z-index:2">{S.tiles(4)}</div>')
    if gallery:
        head = (f'<div class="ptop"><div class="r1"><div class="disc g">{ic("back", 22)}</div><div class="tt"><div class="t">Media</div>'
                f'<div class="p">Home › Cathedral ›</div></div></div></div>')
        note = '<div class="cnote" style="left:150px;top:470px;max-width:220px">a mesma peça WHEN: escreve o tempo da parede (MD-51)</div>'
        inner = f'{bg}{head}{pnl.replace("top:108px", "top:112px")}{navbar()}{note}'
    else:
        note = ('<div class="cnote" style="left:30px;top:540px;max-width:240px">a mesma peça do Tempo: escreve o tempo da parede</div>'
                '<div class="cnote" style="left:30px;top:648px">a linha do Tempo mostra o mesmo período</div>')
        inner = (f'{bg}{top("", filt_n=2, band_h=110)}{pnl}{tline("1755–1807", "Pombaline", bar=(0.62, 0.74))}{navbar()}{note}')
    if gallery:
        return shot("v2_08_gallery", "8 · Galeria da Média: o mesmo painel, os seus tipos; WHEN é o mesmo tempo da parede", inner)
    return shot("v2_04_panel", "4 · Painel de filtros (TsFilterPanel): Categoria · WHEN (peça do Tempo) · Today; contagens por chip" + REC, inner)


# 5 · results in the dock (Half): in this time vs other times
def results_dock():
    rows = S.p_rows(3)
    other = (f'<div class="prow other"><div class="th" style="background-image:url({IMG}tb_now_bw.jpg)"><i style="background:{CAT["religious"]}"></i></div>'
             f'<div><div class="pn">Memorial Church</div><div class="ps">Religious · built 1890</div></div>'
             f'<span class="pr"><span class="ty">1890</span>{ic("chev", 14)}</span></div>')
    dock = (f'<div class="dockr g oc" style="bottom:140px"><div class="grab"></div><div class="hd"><span class="eyebrow">RESULTS</span><span class="sp"></span>'
            f'<div class="fld g2 mini">{ic("sort", 15)} Nearest</div></div>'
            f'<div class="hd2" style="padding-left:0">IN C. 1700 · 3</div>{rows}'
            f'<div class="hd2" style="padding-left:0">OTHER TIMES · 1</div>{other}</div>')
    inner = (f'<div class="bg"></div>{S.wall_marks(lit=LIT)}'
             f'{top("churches", clear=True, filt_n=1, band_h=160)}{S.filter_row(102, "Religious", "1")}{dock}{tline()}{navbar()}'
             f'<div class="cnote" style="left:150px;top:648px">TimeSpanRule.Overlaps (Tempo) decide o grupo</div>')
    return shot("v2_05_dock", "5 · Página «results» na doca (Half): lugares deste tempo · de outros tempos (tocar move o relógio)" + REC, inner)


# 6 · results full page: path Home › Results, sort menu
def results_full():
    body = (f'<div class="body" style="top:214px;left:16px;right:16px;z-index:2"><div class="sec" style="color:var(--ink2)">PLACES · 4</div>{S.p_rows(3)}'
            f'<div class="sec" style="color:var(--ink2);margin-top:18px">MEDIA · 4</div>{S.tiles(4)}</div>')
    head = (f'<div class="ptop"><div class="r1"><div class="disc g">{ic("back", 22)}</div><div class="tt"><div class="t">Results</div>'
            f'<div class="p">Home › Results</div></div><div class="disc g">{ic("sort", 20)}</div></div>'
            f'<div style="margin-top:10px">{S.search_field("churches", clear=True, filt_n=1)}</div></div>')
    sortm = ('<div class="sortm g oc" style="top:96px">' + "".join(f'<div class="{"on" if o == "Nearest" else ""}">{o}</div>'
             for o in ("Nearest", "Story order", "Oldest", "Newest")) + "</div>")
    inner = (f'<div class="page"><div class="wallfaint" style="background-image:url({IMG}wall_alfama.jpg)"></div></div>{body}{head}'
             f'{S.filter_row(160, "Religious", "1")}{sortm}{navbar()}')
    return shot("v2_06_full", "6 · «results» a ecrã inteiro: caminho Home › Results; ordem só nas listas (Nearest por omissão)" + REC, inner)


# 7 · options also looked at
def opt_own_time():
    extra = '<div class="fld g mini">1750s ✕</div>'
    inner = (f'<div class="bg"></div>{S.wall_marks(lit=LIT)}{top("churches", clear=True, filt_n=2, band_h=160)}'
             f'{S.filter_row(102, "Religious", "1", extra=extra)}{tline()}{navbar()}'
             '<div class="rnote" style="left:150px;top:160px">2 tempos: a pesquisa diz 1750s, a parede c. 1700</div>')
    return shot("v2_07b_owntime", "Opção B · a Pesquisa guarda o seu próprio tempo — dois valores de tempo no ecrã; contra a D1/D2 do Tempo", inner)


def opt_hide():
    inner = (f'<div class="bg"></div>{S.wall_marks(lit=LIT, hide=True)}{top("churches", clear=True, filt_n=1, band_h=160)}'
             f'{S.filter_row(102, "Religious", "1")}{tline()}{navbar()}')
    return shot("v2_07c_hide", "Opção C · os outros desaparecem — perde-se a parede à volta (Marcadores D9 decidiu: esbatidos)", inner)


def opt_chips():
    row = (f'<div class="lineA" style="top:102px"></div><div class="frow" style="top:111px;overflow:hidden">'
           f'<span class="chip2 g on">Religious {ic("close", 13)}</span><span class="chip2 g on">Pombaline {ic("close", 13)}</span>'
           f'<span class="chip2 g">Military</span><span class="chip2 g">Royal</span></div>')
    inner = f'<div class="bg"></div>{S.wall_marks(lit=LIT)}{top("churches", clear=True, filt_n=2, band_h=160)}{row}{tline()}{navbar()}'
    return shot("v2_07d_chips", "Opção D · linha de chips soltos — outra peça que a galeria não tem; cresce sem fim", inner)


def main():
    shots = [typing(), empty_focus(), wall_results(), panel(), results_dock(), results_full(), opt_own_time(), opt_hide(), opt_chips(), panel(gallery=True)]
    css = (T.CSS + S.CSS + CSS2).replace("FONTS/", T.FONTS).replace("IMG", IMG)
    src = os.path.join(HERE, "screens.html")
    # the page sits two folders deeper than v1's mockups/: fix relative paths
    css = css.replace("../../../../../TileStories", "../../../../../../TileStories").replace("../../../time/", "../../../../time/")
    body = "".join(shots).replace("../../../time/", "../../../../time/")
    html = (f'<!DOCTYPE html><html lang="pt"><head><meta charset="utf-8"><title>Pesquisa + Filtros v2</title>'
            f'<style>{css}</style></head><body>{T.SVGDEF}{body}</body></html>')
    open(src, "w", encoding="utf8").write(html)
    print("wrote", src)
    if "--no-print" in sys.argv:
        return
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
