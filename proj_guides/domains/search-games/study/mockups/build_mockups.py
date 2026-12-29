"""Search + Filters study: builds the mockup screens (screens.html) and prints them to ../img/*.jpg (one 4-look sheet per screen).

Run from the repo root:  python proj_guides/domains/search-games/study/mockups/build_mockups.py
Reuses the Time study's look CSS, icons and wall pieces (domains/time/study/mockups/build_mockups.py), so both studies speak one language.
MAQUETA only: nothing here is app code.
"""
import importlib.util
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
TIME = os.path.abspath(os.path.join(HERE, "..", "..", "..", "time", "study", "mockups"))
spec = importlib.util.spec_from_file_location("time_mock", os.path.join(TIME, "build_mockups.py"))
T = importlib.util.module_from_spec(spec)
spec.loader.exec_module(T)
ic, shot, navbar, chip, mark_at, medal, dot, LOOK_NAME = T.ic, T.shot, T.navbar, T.chip, T.mark_at, T.medal, T.dot, T.LOOK_NAME
CAT = T.CAT
IMG = "../../../time/study/mockups/img/"
LOOKS = ("PL", "PD", "PlL", "PlD")
REC = '<span class="rec">RECOMENDADO</span>'

CSS = r"""
.bg{position:absolute;inset:0;background:url(IMGwall_alfama.jpg) center/cover}
.g,.g2{-webkit-backdrop-filter:blur(14px) saturate(1.1);backdrop-filter:blur(14px) saturate(1.1)}
.dimmed{opacity:.3}
.lit .chip,.lit .disc{box-shadow:var(--relief),var(--shadow),0 0 0 2.5px var(--gold),0 0 14px 3px rgba(242,181,68,.6)}
.band{position:absolute;left:0;right:0;top:0;z-index:4;background:linear-gradient(180deg,var(--glass) 0,var(--glass) 55%,transparent 100%)}
.top{top:44px}
.search.on{box-shadow:var(--relief),var(--shadow),0 0 0 2px var(--accent)}
.search b{font-weight:700}
.caret{display:inline-block;width:2px;height:20px;background:var(--accent);margin-left:1px;vertical-align:-4px}
.lineA{position:absolute;left:24px;right:24px;height:1.5px;z-index:5;background:linear-gradient(90deg,transparent,var(--divider) 25%,rgba(255,255,255,.95) 50%,var(--divider) 75%,transparent)}
.look.pd .lineA,.look.pld .lineA{background:linear-gradient(90deg,transparent,var(--divider) 25%,rgba(255,255,255,.55) 50%,var(--divider) 75%,transparent)}
.frow{position:absolute;left:12px;right:12px;display:flex;gap:8px;align-items:center;z-index:5}
.fld{height:40px;border-radius:20px;display:inline-flex;align-items:center;gap:8px;padding:0 14px;font:600 14.5px Atk;white-space:nowrap;color:var(--ink)}
.fld.chosen{border:2px solid var(--accent)!important}
.fld .n{font:700 12px Atk;color:var(--ink2)}
.fld.mini{height:36px;padding:0 12px;font-size:13.5px}
.x{width:36px;height:36px;border-radius:50%;display:flex;align-items:center;justify-content:center;color:var(--ink)}
.drop{position:absolute;left:12px;right:12px;border-radius:22px;padding:6px 6px 8px;z-index:6}
.srow{display:flex;align-items:center;gap:12px;padding:9px 10px;border-radius:14px}
.srow.act{background:rgba(30,58,138,.10)}
.look.pd .srow.act,.look.pld .srow.act{background:rgba(255,255,255,.10)}
.srow .sd{width:34px;height:34px;border-radius:50%;flex:none;display:flex;align-items:center;justify-content:center;color:#fff}
.srow .st{flex:1;min-width:0}
.srow .sn{font:400 16px Atk;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
.srow .sn b{font-weight:700}
.srow .ss{font:400 12.5px Atk;color:var(--ink2);margin-top:1px;white-space:nowrap}
.srow .sr{font:600 12px Atk;color:var(--ink2);display:flex;align-items:center;gap:2px;white-space:nowrap}
.sep{height:1.5px;margin:4px 12px;background:var(--divider)}
.all{display:flex;align-items:center;justify-content:space-between;padding:10px 12px;font:700 14.5px Atk;color:var(--accent)}
.look.pd .all,.look.pld .all{color:var(--ink)}
.ask{display:flex;align-items:center;gap:10px;padding:8px 12px;font:500 14.5px Atk;color:var(--ink2)}
.ask .az{width:28px;height:28px;border-radius:50%;background:radial-gradient(circle at 50% 35%,#fbe3c8 0 30%,#2d4a8a 31% 100%);box-shadow:0 0 0 2px var(--gold);flex:none}
.kbd{position:absolute;left:0;right:0;bottom:0;height:262px;background:#d1d4da;z-index:7;padding:8px 4px}
.look.pd .kbd,.look.pld .kbd{background:#2b2b2e}
.kbd .kr{display:flex;justify-content:center;gap:6px;margin:9px 0}
.kbd .k{width:32px;height:42px;border-radius:6px;background:#fff;box-shadow:0 1px 0 rgba(0,0,0,.3);font:400 19px system-ui;display:flex;align-items:center;justify-content:center;color:#111}
.look.pd .kbd .k,.look.pld .kbd .k{background:#5a5a5e;color:#fff}
.pill{position:absolute;left:50%;transform:translateX(-50%);bottom:96px;height:46px;border-radius:23px;display:flex;align-items:center;gap:10px;padding:0 8px 0 16px;z-index:6;font:600 15px Atk;white-space:nowrap}
.pill .go{width:32px;height:32px;border-radius:50%;background:var(--accent);color:var(--accentInk);display:flex;align-items:center;justify-content:center}
.edge{position:absolute;z-index:5;display:flex;align-items:center;gap:6px;font:600 12px Atk;padding:5px 9px;border-radius:14px}
.fp{position:absolute;left:12px;right:12px;border-radius:24px;padding:12px;z-index:6}
.fpi{border-radius:18px;padding:12px}
.kinds{display:flex;justify-content:space-between;margin:12px 0 4px}
.kind{display:flex;flex-direction:column;align-items:center;gap:4px;font:600 11.5px Atk;width:58px;text-align:center}
.kind .disc{width:44px;height:44px;color:#fff}
.kind.on{color:var(--accent)}
.look.pd .kind.on,.look.pld .kind.on{color:var(--ink)}
.kind.on .disc{box-shadow:0 0 0 3px var(--accent),var(--shadow2)}
.grp{margin-top:12px}
.grp .gt{font:700 11px Atk;letter-spacing:.14em;color:var(--ink2);margin-bottom:7px;display:flex;justify-content:space-between}
.grp .gt i{font-style:normal;font-weight:500;letter-spacing:0;color:var(--ink3)}
.chips{display:flex;gap:6px;flex-wrap:wrap}
.chip2{border:1px solid var(--rim)}
.chip2 .c{font:700 11px Atk;color:var(--ink3)}
.chip2.on .c{color:inherit;opacity:.8}
.fpfoot{display:flex;justify-content:space-between;align-items:center;margin-top:12px}
.owner{font:700 9.5px Atk;letter-spacing:.08em;color:#9b1c1c;background:rgba(255,255,255,.85);border-radius:6px;padding:2px 6px;margin-left:6px}
.page{z-index:1}
.ptop{position:absolute;left:0;right:0;top:0;z-index:5;padding:40px 12px 10px;background:linear-gradient(180deg,var(--solid) 0,var(--solid) 60%,transparent)}
.ptop .r1{display:flex;align-items:center;gap:10px}
.ptop .tt{flex:1}
.ptop .tt .t{font:600 24px Fraunces;line-height:1.1}
.ptop .tt .p{font:500 12.5px Atk;color:var(--ink2);margin-top:2px}
.prow{display:flex;gap:12px;align-items:center;padding:10px 0;border-bottom:1.5px solid var(--divider)}
.prow .th{width:56px;height:56px;border-radius:12px;background-size:cover;background-position:center;flex:none;position:relative}
.prow .th i{position:absolute;right:-3px;bottom:-3px;width:14px;height:14px;border-radius:50%;border:2px solid var(--paper)}
.prow .pn{font:600 16.5px Fraunces}
.prow .ps{font:400 12.5px Atk;color:var(--ink2);margin-top:2px}
.prow .pr{margin-left:auto;font:600 12px Atk;color:var(--ink2);display:flex;align-items:center;gap:3px;white-space:nowrap}
.mt{display:grid;grid-template-columns:1fr 1fr;gap:8px;margin-top:8px}
.mt .tile{position:relative;height:104px}
.dockr{position:absolute;left:8px;right:8px;bottom:92px;border-radius:26px;padding:8px 16px 8px;z-index:6}
.dockr .hd{display:flex;align-items:center;gap:8px;margin-bottom:2px}
.dockr .hd .sp{flex:1}
.note2{position:absolute;z-index:9;font:700 10.5px/1.3 Atk;color:#fff;background:#9b1c1c;border-radius:7px;padding:3px 7px}
.cmp{display:flex;gap:18px}
"""

PLACES = [  # name, category, icon, x, y (phone px over the full-bleed wall), match for "chur"
    ("Castle Hill", "military", "castle", 150, 300, False, "medal"),
    ("São Vicente", "religious", "church", 285, 405, True, "chip"),
    ("Cathedral", "religious", "church", 110, 470, True, "chip"),
    ("Conceição Velha", "religious", "church", 250, 560, True, "chip"),
    ("Limoeiro", "royal_government", "crown", 80, 640, False, "chip"),
    ("Terreiro do Trigo", "economic", "bridge", 270, 700, False, "chip"),
    ("Roman Theatre", "culture", "tower", 300, 245, False, "dot"),
]


def wall_marks(lit=None, dim=True, hide=False):
    out = []
    for nm, cat, icon, x, y, m, kind in PLACES:
        on = m if lit is None else nm in lit
        if not on and hide:
            continue
        cls = "lit" if on else ("dimmed" if dim else "")
        c = CAT[cat]
        html = medal(nm, icon) if kind == "medal" else (dot(c) if kind == "dot" else chip(nm, c))
        out.append(mark_at(x, y, html, cls))
    return "".join(out)


def search_field(text, typing=False, clear=False, filt_n=0, x=False):
    t = f'{text}<span class="caret"></span>' if typing else text
    tail = ic("close", 18) if clear else ic("mic")
    badge = (f'<span style="position:relative">{ic("sliders")}<span style="position:absolute;top:-7px;right:-8px;min-width:16px;height:16px;'
             f'border-radius:8px;background:var(--accent);color:var(--accentInk);font:700 10px/16px Atk;text-align:center">{filt_n}</span></span>'
             if filt_n else ic("sliders"))
    ph = "" if text else ' style="color:var(--ink2)"'
    return (f'<div class="search g {"on" if typing else ""}">{ic("search")}<span class="sp"{ph}>{t or "Search or ask"}</span>{tail}{badge}</div>')


def top(text="", typing=False, clear=False, filt_n=0, band_h=0):
    band = f'<div class="band" style="height:{band_h}px"></div>' if band_h else ""
    discs = "" if typing or text else (f'<div class="disc g">{ic("gear")}</div><div class="disc g" style="position:relative">{ic("scan")}<span class="live"></span></div>')
    return f'{band}<div class="top">{search_field(text, typing, clear, filt_n)}{discs}</div>'


def filter_row(y, words="Religious · Baroque", n="3", chosen=True, extra=""):
    return (f'<div class="lineA" style="top:{y}px"></div><div class="frow" style="top:{y + 9}px">'
            f'<div class="fld g {"chosen" if chosen else ""}">{words}<span class="n">· {n}</span>{ic("down", 16)}</div>{extra}'
            f'<span style="flex:1"></span><div class="x g2">{ic("close", 16)}</div></div>')


def keyboard():
    rows = ["qwertyuiop", "asdfghjkl", "zxcvbnm"]
    h = "".join('<div class="kr">' + "".join(f'<span class="k">{c}</span>' for c in r) + "</div>" for r in rows)
    return f'<div class="kbd">{h}<div class="kr"><span class="k" style="width:230px"></span><span class="k" style="width:80px;font-size:14px">search</span></div></div>'


# ---------------------------------------------------------------- 1. search over the camera, typing (suggestions)
def s_row(name_html, sub, cat, icon, right="", act=False):
    return (f'<div class="srow {"act" if act else ""}"><span class="sd" style="background:{CAT[cat]}">{ic(icon, 18)}</span>'
            f'<div class="st"><div class="sn">{name_html}</div><div class="ss">{sub}</div></div><span class="sr">{right}</span></div>')


def typing_view(look):
    rows = (s_row("<b>Chur</b>ch of São Vicente", "Religious · keyword", "religious", "church", f'4 m {ic("chev", 14)}', True)
            + s_row("Cathedral", "Religious · same as <b>chur</b>ch", "religious", "church", f'on screen {ic("chev", 14)}')
            + s_row("Conceição Velha <b>chur</b>ch", "Religious · lost 1755", "religious", "church", f'7 m {ic("chev", 14)}')
            + '<div class="sep"></div>'
            + f'<div class="all"><span>See all 3 places · 4 media</span>{ic("chev", 16)}</div>'
            + '<div class="ask"><span class="az"></span>Ask Azu: «chur…»</div>')
    inner = (f'<div class="bg"></div>{wall_marks()}{top("chur", typing=True, band_h=110)}'
             f'<div class="drop g" style="top:104px">{rows}</div>{keyboard()}')
    return shot(f"typing_{look}", f"MAQUETA · {LOOK_NAME[look]} · pesquisa sobre a câmara: a escrever" + (REC if look == "PL" else ""), inner, look)


# ---------------------------------------------------------------- 2. results on the wall (+ the filter row in the top bar)
def wall_results(look):
    inner = (f'<div class="bg"></div>{wall_marks(lit={"São Vicente", "Cathedral", "Conceição Velha"})}'
             f'{top("churches", clear=True, filt_n=2, band_h=150)}{filter_row(102)}'
             f'<div class="pill g">3 places · 4 media<span class="go">{ic("up", 18)}</span></div>{navbar()}')
    return shot(f"wall_{look}", f"MAQUETA · {LOOK_NAME[look]} · resultados na parede + linha de filtros na barra de topo" + (REC if look == "PL" else ""), inner, look)


# ---------------------------------------------------------------- 3. results list: the «results» page in the dock (half), then full
RES = [("Church of São Vicente", "Religious · rebuilt 1582", "religious", "tb_then_1694.jpg", "4 m"),
       ("Cathedral", "Religious · from 1147", "religious", "tb_hero.jpg", "here"),
       ("Conceição Velha", "Religious · lost 1755", "religious", "tb_then_1850.jpg", "7 m")]
MED = [("tb_then_1892.jpg", "Photo", "1892"), ("tb_gameiro_1917.jpg", "Painting", "1907"), ("tb_niagara_1865.jpg", "Engraving", "1865"),
       ("tb_now_bw.jpg", "3D", "")]


def p_rows(n=3):
    return "".join(f'<div class="prow"><div class="th" style="background-image:url({IMG}{im})"><i style="background:{CAT[c]}"></i></div>'
                   f'<div><div class="pn">{nm}</div><div class="ps">{sub}</div></div><span class="pr">{ic("pin", 14)} {d}</span></div>'
                   for nm, sub, c, im, d in RES[:n])


def tiles(n=4):
    return '<div class="mt">' + "".join(f'<div class="tile" style="background-image:url({IMG}{u})"><span class="lbl">{lb}</span>'
                                        + (f'<span class="yr">{yr}</span>' if yr else "") + '</div>' for u, lb, yr in MED[:n]) + "</div>"


def results_dock(look):
    dock = (f'<div class="dockr g"><div class="grab"></div><div class="hd"><span class="eyebrow">RESULTS</span><span class="sp"></span>'
            f'<div class="fld g2 mini">{ic("sort", 15)} Nearest</div></div>{p_rows(3)}'
            f'<div class="sub" style="margin:12px 0 0">MEDIA · 4</div></div>')
    inner = (f'<div class="bg"></div>{wall_marks(lit={"São Vicente", "Cathedral", "Conceição Velha"})}'
             f'{top("churches", clear=True, filt_n=2, band_h=150)}{filter_row(102)}{dock}{navbar()}')
    return shot(f"dock_{look}", f"MAQUETA · {LOOK_NAME[look]} · página «results» na doca (meia altura), parede à vista" + (REC if look == "PL" else ""), inner, look)


def results_full(look="PL"):
    body = (f'<div class="body" style="top:212px;left:16px;right:16px;z-index:2"><div class="sec" style="color:var(--ink2)">PLACES · 3</div>{p_rows(3)}'
            f'<div class="sec" style="color:var(--ink2);margin-top:18px">MEDIA · 4</div>{tiles(4)}</div>')
    head = (f'<div class="ptop"><div class="r1"><div class="disc g">{ic("back", 22)}</div><div class="tt"><div class="t">Results</div>'
            f'<div class="p">Home ›</div></div><div class="disc g">{ic("sort", 20)}</div></div>'
            f'<div style="margin-top:10px">{search_field("churches", clear=True, filt_n=2)}</div></div>')
    inner = (f'<div class="page"><div class="wallfaint" style="background-image:url({IMG}wall_alfama.jpg)"></div></div>{body}{head}'
             f'{filter_row(160)}{navbar()}')
    return shot(f"full_{look}", f"MAQUETA · {LOOK_NAME[look]} · página «results» a ecrã inteiro (caminho Home ›)", inner, look)


# ---------------------------------------------------------------- 4. the filter panel (TsFilterPanel), on the wall
KINDS = [("All", None, "grid"), ("Religious", "religious", "church"), ("Military", "military", "castle"), ("Royal", "royal_government", "crown"),
         ("Trade", "economic", "bridge"), ("Culture", "culture", "tower")]
ERAS = ["MEDIEVAL", "DISCOVERIES", "BAROQUE", "POMBALINE", "TODAY"]


def filter_panel(look, top_y=102):
    kinds = "".join(f'<div class="kind {"on" if n == "Religious" else ""}"><div class="disc g2" style="background:{CAT[c] if c else "var(--glass)"};'
                    f'{"" if c else "color:var(--ink)"}">{ic(i, 20)}</div>{n}</div>' for n, c, i in KINDS)
    keys = "".join(f'<span class="key {"on" if k == "BAROQUE" else ""}">{k}</span>' for k in ERAS)
    today = "".join(f'<span class="chip2 g2 {"on" if on else ""}">{w} <span class="c">{n}</span></span>'
                    for w, n, on in (("Standing", 2, False), ("Altered", 0, False), ("Lost", 1, False)))
    field = "".join(f'<span class="chip2 g2">{w} <span class="c">{n}</span></span>' for w, n in (("Limestone", 3), ("Marble", 1)))
    panel = (f'<div class="fp g" style="top:{top_y + 6}px"><div class="fpi">'
             f'<div style="display:flex;justify-content:space-between;align-items:center">'
             f'<div class="fld g2 chosen">Religious · Baroque<span class="n">· 3</span>{ic("up", 16)}</div>'
             f'<div class="fld g2 mini">Clear</div></div>'
             f'<div class="kinds">{kinds}</div>'
             f'<div class="grp"><div class="gt">WHEN<i>Time domain\'s part</i></div><div class="well" style="padding:8px 10px">'
             f'<div class="keys" style="margin:0 -10px;padding:3px 10px">{keys}</div></div></div>'
             f'<div class="grp"><div class="gt">TODAY</div><div class="chips">{today}</div></div>'
             f'<div class="grp"><div class="gt">MATERIAL<i>a keyword field marked Filter</i></div><div class="chips">{field}</div></div>'
             f'<div class="fpfoot"><span style="font:500 13px Atk;color:var(--ink2)">3 places · 4 media</span>'
             f'<div class="x g2">{ic("up", 18)}</div></div></div></div>')
    inner = (f'<div class="bg"></div>{wall_marks(lit={"São Vicente", "Cathedral", "Conceição Velha"})}'
             f'{top("", filt_n=2, band_h=110)}{panel}{navbar()}')
    return shot(f"panel_{look}", f"MAQUETA · {LOOK_NAME[look]} · painel de filtros (TsFilterPanel) aberto sobre a parede" + (REC if look == "PL" else ""), inner, look)


# ---------------------------------------------------------------- options (Premium light)
def opt_a():
    inner = (f'<div class="bg"></div>{wall_marks(lit={"São Vicente", "Cathedral", "Conceição Velha"})}'
             f'{top("churches", clear=True, filt_n=2, band_h=150)}{filter_row(102)}'
             f'<div class="pill g">3 places · 4 media<span class="go">{ic("up", 18)}</span></div>{navbar()}')
    return shot("optA", "Opção A (recomendada) · a parede é o resultado: os outros esbatem; resumo dos filtros num só botão; lista a 1 toque" + REC, inner)


def opt_views_today():
    seg = (f'<div class="seg g" style="position:absolute;top:102px;left:12px;right:12px;display:flex;justify-content:space-around;z-index:5">'
           f'<span class="on">List</span><span>Map</span><span>Highlight</span></div>')
    lst = f'<div class="g" style="position:absolute;top:160px;left:12px;right:12px;border-radius:20px;padding:4px 14px;z-index:5">{p_rows(2)}</div>'
    inner = f'<div class="bg"></div>{wall_marks()}{top("churches", clear=True, band_h=110)}{seg}{lst}{navbar()}'
    return shot("optB_views", "Opção B · hoje no Unity: List / Map / Highlight sobre a câmara — tapa a parede, 3 modos para 1 resultado", inner)


def opt_hide():
    inner = (f'<div class="bg"></div>{wall_marks(lit={"São Vicente", "Cathedral", "Conceição Velha"}, hide=True)}'
             f'{top("churches", clear=True, filt_n=2, band_h=150)}{filter_row(102)}{navbar()}')
    return shot("optB_hide", "Opção B · os que não cabem desaparecem — perde-se o contexto da parede", inner)


def opt_chiprow():
    extra = ""
    row = (f'<div class="lineA" style="top:102px"></div><div class="frow" style="top:111px;overflow:hidden">'
           f'<span class="chip2 g on">Religious {ic("close", 13)}</span><span class="chip2 g on">Baroque {ic("close", 13)}</span>'
           f'<span class="chip2 g">Military</span><span class="chip2 g">Royal</span></div>')
    inner = f'<div class="bg"></div>{wall_marks(lit={"São Vicente", "Cathedral", "Conceição Velha"})}{top("churches", clear=True, filt_n=2, band_h=150)}{row}{navbar()}'
    return shot("optB_chiprow", "Opção B · linha de chips soltos — outra peça que a galeria não tem; cresce sem fim", inner)


def main():
    shots = []
    for f in (typing_view, wall_results, results_dock, filter_panel):
        for lk in LOOKS:
            shots.append(f(lk))
    shots += [results_full("PL"), opt_a(), opt_views_today(), opt_hide(), opt_chiprow()]
    css = (T.CSS + CSS).replace("FONTS/", T.FONTS.replace("../../../../../", "../../../../../")).replace("IMG", IMG)
    html = (f'<!DOCTYPE html><html lang="pt"><head><meta charset="utf-8"><title>Pesquisa + Filtros · ecrãs das maquetas</title>'
            f'<style>{css}</style></head><body>{T.SVGDEF}{"".join(shots)}</body></html>')
    out = os.path.join(HERE, "screens.html")
    open(out, "w", encoding="utf8").write(html)
    print("wrote", out)
    if "--no-print" in sys.argv:
        return
    from playwright.sync_api import sync_playwright
    raw = os.path.join(HERE, "raw")
    os.makedirs(raw, exist_ok=True)
    with sync_playwright() as pw:
        br = pw.chromium.launch()
        pg = br.new_page(viewport={"width": 1800, "height": 1200}, device_scale_factor=1)
        pg.goto("file:///" + out.replace("\\", "/"))
        pg.wait_for_timeout(1000)
        for el in pg.query_selector_all("section.shot"):
            el.screenshot(path=os.path.join(raw, el.get_attribute("id") + ".png"))
        br.close()
    sheets()


def sheets():
    """One JPEG per screen: the 4 looks side by side; the options in one sheet."""
    from PIL import Image
    raw = os.path.join(HERE, "raw")
    dst = os.path.join(HERE, "..", "img")

    def join(names, out):
        ims = [Image.open(os.path.join(raw, n + ".png")).convert("RGB") for n in names]
        w = sum(i.width for i in ims) + 12 * (len(ims) - 1)
        h = max(i.height for i in ims)
        sheet = Image.new("RGB", (w, h), (233, 229, 221))
        x = 0
        for i in ims:
            sheet.paste(i, (x, 0))
            x += i.width + 12
        sheet.save(os.path.join(dst, out), quality=82)

    for key, out in (("typing", "01_search_typing.jpg"), ("wall", "02_results_on_wall.jpg"), ("dock", "03_results_dock.jpg"),
                     ("panel", "04_filter_panel.jpg")):
        join([f"{key}_{lk}" for lk in LOOKS], out)
    join(["dock_PL", "full_PL"], "05_results_page.jpg")
    join(["optA", "optB_views", "optB_hide", "optB_chiprow"], "06_options.jpg")
    print("sheets in", os.path.abspath(dst))


if __name__ == "__main__":
    main()
