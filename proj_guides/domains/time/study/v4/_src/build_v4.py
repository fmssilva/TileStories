"""Time domain study v4 (29 Dec, 23h comments): period vs year, gallery vs wall time. Prints to ../img/*.jpg.

Run from the repo root:  python proj_guides/domains/time/study/v4/_src/build_v4.py
Reuses the v2 builder (../../v2/_src/build_v2.py: wall crop, marks, dock, ruler, gallery) as is; the marker look is the Markers
domain's (study/v5 reworks the legend): this page only says WHICH state a place shows when a period is chosen.
No blur (dev 29 Dec: blur is expensive in Unity): the v2 backdrop-filter is switched off here. MAQUETA only: nothing here is app code.
"""
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
V4 = os.path.dirname(HERE)
OUT = os.path.join(V4, "img")
sys.path.insert(0, os.path.join(V4, "..", "v2", "_src"))
import build_v2 as V  # noqa: E402

SHOTS = V.SHOTS
ico, shot, wall_screen, dock, note, hand = V.ico, V.shot, V.wall_screen, V.dock, V.note, V.hand

CSS4 = r"""
.tt-dock,.tt-strip,.tt-pill,.g{backdrop-filter:none!important;-webkit-backdrop-filter:none!important}
/* panel over content: the more opaque surface (no blur); the kit decides the value */
.tt-dock{background:color-mix(in srgb,var(--paper) 95%,transparent)!important}
.tt-ruler .era:not(.on):not(.cur){color:transparent}
.tt-rows .r .yr{font:700 12px Atk;color:var(--ink);min-width:40px}
.tt-hint{font:500 12.5px Atk;color:var(--ink2);margin-top:6px}
.tcover{position:absolute;font:700 10.5px Atk;background:#1E3A8A;color:#fff;padding:2px 6px;border-radius:7px;z-index:15;white-space:nowrap}
/* Editor mock (Unity inspector, dark) */
.ed{font:12px Segoe UI,Arial;color:#d2d2d2;background:#383838;height:100%;padding:10px 12px;box-sizing:border-box}
.ed .h{font-weight:700;color:#eee;margin:8px 0 6px;display:flex;gap:6px;align-items:center}
.ed .row{display:flex;align-items:center;height:22px;gap:8px}
.ed .row .k{width:150px;color:#bdbdbd}
.ed .f{background:#2a2a2a;border:1px solid #232323;border-radius:3px;padding:2px 6px;min-width:60px;color:#e8e8e8}
.ed .f.mute{color:#8a8a8a;font-style:italic}
.ed .f.new{outline:1.5px solid #3fb950}
.ed table{border-collapse:collapse;width:100%;margin-top:4px}
.ed td,.ed th{border:1px solid #2b2b2b;padding:3px 6px;text-align:left}
.ed th{background:#454545;color:#eee;font-weight:600}
.ed .tag{display:inline-block;background:#3fb950;color:#06210f;font:700 10px Arial;padding:1px 5px;border-radius:3px}
.ed .help{color:#9a9a9a;font-size:11px;margin-top:6px;line-height:1.4}
.cmp{font:13px Atk;color:var(--paper-ink);padding:16px}
.cmp table{border-collapse:collapse;width:100%}
.cmp td,.cmp th{border:1px solid rgba(0,0,0,.15);padding:6px 7px;vertical-align:top;text-align:left}
.cmp th{background:rgba(0,0,0,.06)}
.cmp .same{color:#1a7f37;font-weight:700}.cmp .diff{color:#b3261e;font-weight:700}
"""

POMB = (1755, 1807)
MED = (1147, 1415)


def period_dock(rng, name, sub, rows=None, head=None, counts_year=None):
    d = dock("phone", counts_year or rng[0] + 1, rng=rng, era_on=name, big=f"{rng[0]} – {rng[1]}", sub=sub,
             legend_row="states" if counts_year else None)
    if rows:
        body = f'<div class="tt-sub">{head}</div><div class="tt-rows">'
        for cls, nm, w_ in rows:
            body += f'<div class="r"><i class="sm {cls}"></i>{nm}<span class="w">{w_}</span>{ico("chev")}</div>'
        d = d[:-6] + body + "</div></div>"
    return d


def period_strip(rng, name):
    s = V.strip_center("phone", 1756)
    py = V.pos_stops(1756)
    x1, x2 = 150 + (V.pos_stops(rng[0]) - py) * 62, 150 + (V.pos_stops(rng[1]) - py) * 62
    bar = (f'<i style="position:absolute;top:37px;left:{x1:.0f}px;width:{x2 - x1:.0f}px;height:10px;border-radius:5px;background:#1E3A8A;opacity:.85"></i>')
    s = s.replace('<i class="cur" style="left:150.0px"></i>', bar)
    return s.replace('<span class="tt-year">1756</span>', f'<span class="tt-year">{rng[0]}–{rng[1]}</span>').replace(
        '<span class="tt-era">Pombaline</span>', f'<span class="tt-era">{name}</span>')


def cover(x, y, t):
    return f'<div class="tcover" style="left:{x}px;top:{y}px">{t}</div>'


def editor_cover():
    rows = "".join(f'<tr><td>{e}</td><td>{span}</td><td><span class="f {"" if v else "mute"} {"new" if v else ""}">{v or "auto · " + a}</span></td><td>{st}</td></tr>'
                   for e, span, v, a, st in (("Discoveries", "1415–1580", "", "1500", "standing"), ("Iberian", "1580–1640", "", "1580", "standing"),
                                             ("Baroque", "1640–1755", "", "1640", "standing"), ("Pombaline", "1755–1807", "1770", "1755", "standing (rebuilt)"),
                                             ("Liberal", "1807–1910", "", "1807", "standing")))
    return (f'<div class="ed"><div class="h">▾ 3.3.1 Identity · Conceição Velha</div>'
            f'<div class="row"><span class="k">Built</span><span class="f">1500</span></div>'
            f'<div class="row"><span class="k">Lost in</span><span class="f">1755</span></div>'
            f'<div class="row"><span class="k">Today</span><span class="f">Standing</span></div>'
            f'<div class="h">▾ Life <span class="tag">AFTER 20 JAN</span></div>'
            f'<table><tr><th>Year</th><th>Event</th></tr><tr><td>1500</td><td>built</td></tr><tr><td>1755</td><td>destroyed</td></tr><tr><td>1770</td><td>rebuilt</td></tr></table>'
            f'<div class="h">▾ Cover year by era <span class="tag">NEW · OPTION B</span></div>'
            f'<table><tr><th>Era</th><th>Span</th><th>Cover year</th><th>Shows</th></tr>{rows}</table>'
            f'<div class="help">Only the eras this place lives in. Empty = auto: the era\'s first year, or the place\'s first year inside it.'
            f' Medieval is not listed: the place is built in 1500.</div></div>')


def compare_page():
    R = [("What it reads", "the wall's reading (one value)", "the same reading", "same"),
         ("What a thing has", "a lifespan (first fact → loss/today) + events", "a «Depicts» span (one date or from–to)", "diff"),
         ("Who is in", "life span ∩ reading ≠ ∅", "depicts span ∩ reading ≠ ∅", "same"),
         ("Today's code", "PlaceTimeRule: a year only", "era: 1st year in era span · stop: reading in the record's span", "diff"),
         ("What it shows", "a state (7) at the cover year", "in / out, no state", "diff"),
         ("Order", "—", "by first depicted year (GalleryOrderRule)", "diff"),
         ("Period keys", "ruler: stops + era bands (time.json, eras.json)", "same stops + eras (PeriodBarRule)", "same"),
         ("Moves the wall", "is the wall", "Timeline scroll / period key → SetTime", "same")]
    tr = "".join(f'<tr><td><b>{a}</b></td><td>{b}</td><td>{c}</td><td class="{d}">{"same" if d == "same" else "differs"}</td></tr>' for a, b, c, d in R)
    return (f'<div class="pg-top" style="top:30px"><span class="pg-title" style="font-size:20px">Wall time vs gallery filter</span></div>'
            f'<div class="cmp" style="position:absolute;top:70px;left:0;right:0"><table><tr><th></th><th>Wall (places)</th><th>Gallery (media)</th><th></th></tr>{tr}</table>'
            f'<p style="margin-top:12px"><b>One rule for «who is in»:</b> <code>TimeSpanRule.Overlaps(span, reading)</code> in WallTime. '
            f'A year is a span of zero width. The wall then asks Time for the state; the gallery only keeps the item.</p></div>')


def gallery_period():
    g = V.gallery_page().replace('<b class="gold">', '<b class="">')
    return (g.replace("This era · Liberal 1807–1910", "Liberal 1807–1910 · as on the wall").replace(
        "The wall is in 1865 (gold) · 4 of 15 shown", "The wall shows the Liberal era · 4 of 15 overlap it"))


def build():
    # P · a period is chosen: the closed line, the wall, the list of what happened inside
    shot("p_strip", "P · Linha fechada com um período (Pombaline 1755–1807)",
         wall_screen("phone", 1756, "pl", period_strip(POMB, "Pombaline"), azu_at=(12, 556)), rec=True)
    shot("p_A_pomb", "P · Opção A · cada lugar no 1.º ano dentro do período (1755)",
         wall_screen("phone", 1756, "pl", period_dock(POMB, "Pombaline", "Pombaline · each place in its first year inside", counts_year=1756)), rec=True)
    rows = [("lost", "Conceição Velha", "lost 1755 · rebuilt 1770"), ("dmg", "St George's Castle", "damaged 1755"),
            ("dmg", "Lisbon Cathedral", "damaged 1755"), ("dmg", "São Vicente", "damaged 1755"), ("sm", "Terreiro do Trigo", "rebuilt 1765")]
    shot("p_A_list", "P · Opção A · painel alto: tudo o que aconteceu dentro do período",
         wall_screen("phone", 1756, "pl", period_dock(POMB, "Pombaline", "Pombaline · 24 places changed", rows=rows,
                                                      head="IN THIS PERIOD · 1755–1807")), rec=True)
    shot("p_B_cover", "P · Opção B · ano capa escolhido por ti (Conceição Velha = 1770)",
         wall_screen("phone", 1756, "pl", period_dock(POMB, "Pombaline", "Pombaline · cover years from the Editor", counts_year=1756)
                     + note(60, 390, "Ano capa 1770 (Editor): reconstruída, não perdida"), override={"conceicao_velha": "standing"}))
    med_A = {"limoeiro": "standing", "se_de_lisboa": "under_construction", "conceicao_velha": "hidden"}
    med_C = {"limoeiro": "hidden", "se_de_lisboa": "under_construction", "conceicao_velha": "hidden"}
    shot("p_A_med", "P · Opção A · Medieval 1147–1415: o Limoeiro (1367) aparece",
         wall_screen("phone", 1300, "pl", period_dock(MED, "Medieval", "Medieval · each place in its first year inside") + cover(238, 230, "Limoeiro · shown as in 1367"), override=med_A), rec=True)
    shot("p_C_med", "P · Opção C · um só ano por período (1147): o Limoeiro some",
         wall_screen("phone", 1300, "pl", period_dock(MED, "Medieval", "Medieval · the wall in 1147")
                     + note(150, 180, "Limoeiro (1367) vive no período mas está escondido"), override=med_C))
    shot("p_B_editor", "P · Opção B · no Editor: «Cover year by era» (3.3.1, depois de 20 Jan)", editor_cover(), paper=True, h=470)
    # G · the gallery and the wall share one «who is in» rule
    shot("g_gallery", "G · Galeria da Torre com o período da parede (Liberal)", gallery_period(), paper=True, rec=True)


def main():
    build()
    html = (f'<!DOCTYPE html><html lang="pt"><head><meta charset="utf-8"><title>Tempo v4 · ecrãs</title>'
            f'<link rel="stylesheet" href="{V.KITCSS}"><style>{V.CSS}{CSS4}</style></head><body>{"".join(SHOTS)}</body></html>')
    out = os.path.join(HERE, "screens.html")
    open(out, "w", encoding="utf8").write(html)
    print("wrote", out, len(SHOTS), "shots")
    if "--no-print" in sys.argv:
        return
    os.makedirs(OUT, exist_ok=True)
    from playwright.sync_api import sync_playwright
    with sync_playwright() as pw:
        br = pw.chromium.launch()
        pg = br.new_page(viewport={"width": 1800, "height": 1200}, device_scale_factor=2)
        pg.goto("file:///" + out.replace("\\", "/"))
        pg.wait_for_timeout(1200)
        for el in pg.query_selector_all("section.tshot"):
            el.screenshot(path=os.path.join(OUT, el.get_attribute("id") + ".jpg"), type="jpeg", quality=80)
        br.close()
    print("prints:", sorted(os.listdir(OUT)))


if __name__ == "__main__":
    main()
