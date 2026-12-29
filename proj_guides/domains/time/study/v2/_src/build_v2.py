"""Time domain study v2 (29 Dec): builds the mockup screens and prints them to ../img/*.jpg.

Run from the repo root:  python proj_guides/domains/time/study/v2/_src/build_v2.py
Reuses: the Markers study's kit.css (marker shapes and states are the Markers domain's; this page only says WHEN a state
applies), its wall crop (real Panorama tiles), the first Time builder (../../mockups/build_mockups.py: card «Its life»
screens and the Torre media) and the developer's time layer (_6.5_Panorama_Dev_Wall/time_layer/time_layer.json).
MAQUETA only: nothing here is app code.
"""
import json
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
V2 = os.path.dirname(HERE)
OUT = os.path.join(V2, "img")
ROOT = os.path.abspath(os.path.join(V2, "..", "..", "..", "..", ".."))
sys.path.insert(0, os.path.join(V2, "..", "mockups"))
import build_mockups as B  # noqa: E402  (the first Time builder: card screens, old CSS)

TL = json.load(open(os.path.join(ROOT, "proj_guides/_6.5_Panorama_Dev_Wall/time_layer/time_layer.json"), encoding="utf8"))
PL = {p["id"]: p for p in TL["places"]}
COUNTS = {c["year"]: c for c in TL["state_counts"]}
KITCSS = "../../../../markers/study/mockups/_src/kit.css"
WALL = "../../../../markers/study/mockups/assets/wall_hi.jpg"   # panel x 1830-2070 cm, 20 px/cm, 114 cm tall
MED = "../../mockups/img/"

# ------------------------------------------------------------------ icons (24 grid)
I = {
    "chev": 'M9.5 6.5l5.5 5.5-5.5 5.5', "up": 'M6 15l6-6 6 6', "down": 'M6 9l6 6 6-6', "back": 'M15 5l-7 7 7 7',
    "search": 'M10.5 4a6.5 6.5 0 110 13 6.5 6.5 0 010-13zM15.5 15.5L20 20', "mic": 'M12 3a3 3 0 013 3v5a3 3 0 01-6 0V6a3 3 0 013-3zM6 11a6 6 0 0012 0M12 17v4',
    "sliders": 'M4 7h9M17 7h3M15 5v4M4 17h3M11 17h9M9 15v4', "gear": 'M12 9a3 3 0 110 6 3 3 0 010-6zM12 2.5v3M12 18.5v3M2.5 12h3M18.5 12h3M5.3 5.3l2.1 2.1M16.6 16.6l2.1 2.1M5.3 18.7l2.1-2.1M16.6 7.4l2.1-2.1',
    "scan": 'M4 8V5a1 1 0 011-1h3M16 4h3a1 1 0 011 1v3M20 16v3a1 1 0 01-1 1h-3M8 20H5a1 1 0 01-1-1v-3M9 9h6v6H9z',
    "menu": 'M5 7h14M5 12h14M5 17h14', "star": 'M12 3l2.2 6.3L20.5 12l-6.3 2.2L12 20.5l-2.2-6.3L3.5 12l6.3-2.7z', "you": 'M12 4a4 4 0 110 8 4 4 0 010-8zM5 21c0-4 3-6 7-6s7 2 7 6',
    "x": 'M7 7l10 10M17 7L7 17', "check": 'M5 12.5l4.5 4.5L19 7.5', "clock": 'M12 4a8 8 0 110 16 8 8 0 010-16zM12 7.5V12l3 2',
    "home": 'M4.5 11L12 4.5l7.5 6.5M6.5 9.5V19h11V9.5', "info": 'M12 4a8 8 0 110 16 8 8 0 010-16zM12 11v5M12 8h.01',
    "crown": 'M4 17h16M5 17l-1-9 5 4 3-6 3 6 5-4-1 9', "church": 'M12 2.5v4M10 4.5h4M7 21v-9l5-4.5 5 4.5v9M5 21h14M10.5 21v-4a1.5 1.5 0 013 0v4',
    "tower": 'M6 21V9h12v12M6 9V5h2v2h2V5h4v2h2V5h2v4M10 21v-4a2 2 0 014 0v4M4 21h16', "image": 'M4 5h16v14H4zM8 10a1.5 1.5 0 100-.01M5 17l5-4.5 3.5 3 2.5-2 3 3',
    "sort": 'M8 5v14M5 8l3-3 3 3M16 19V5M13 16l3 3 3-3', "hand": 'M9 11V5.5a1.5 1.5 0 013 0V11M12 10V4.5a1.5 1.5 0 013 0V11M15 10.5V6.5a1.5 1.5 0 013 0V14c0 4-2.5 7-6 7s-5-2-7-5l-1.5-3a1.5 1.5 0 012.6-1.5L9 14',
}


def ico(n, size=None, sw=None):
    st = f' style="width:{size}px;height:{size}px{";stroke-width:" + str(sw) if sw else ""}"' if size else ""
    return f'<svg class="ico" viewBox="0 0 24 24"{st}><path d="{I[n]}"/></svg>'


CATS = {  # Markers study engine.js (dot / token colours)
    "royal_government": ("#FFC786", "#8F672E", "crown"), "religious": ("#CB80FF", "#7760B6", "church"),
    "military": ("#E07B7B", "#B25143", "tower"), "residential": ("#FF9FFC", "#A85084", "church"),
    "economic": ("#C08A6A", "#6A742D", "crown"), "infrastructure": ("#9DDEFF", "#3071B5", "tower"),
    "squares_landscape": ("#78C878", "#2F7B5D", "tower"), "culture": ("#9DDEFF", "#3071B5", "church"),
}
LOOKS = {"pl": "Premium claro", "pd": "Premium escuro", "ql": "Playful claro", "qd": "Playful escuro"}
NAMES = {"castelo_de_sao_jorge": "St George's Castle", "se_de_lisboa": "Lisbon Cathedral", "sao_vicente_de_fora": "São Vicente",
         "conceicao_velha": "Conceição Velha", "alfandega_das_sete_casas": "Customs House", "convento_de_santo_eloi": "Santo Elói",
         "limoeiro": "Limoeiro", "convento_de_santa_monica": "Santa Mónica", "casa_das_carnes": "Casa das Carnes",
         "terreiro_do_trigo": "Terreiro do Trigo", "casa_dos_bicos": "Casa dos Bicos", "muralha_fernandina": "Fernandine Wall",
         "mercado_da_ribeira": "Ribeira Market", "palacio_dos_condes_de_atalaia": "Atalaia Palace", "tribunal_da_vedoria": "Vedoria"}
# label nudges so nothing collides (the placement rule's job in the app)
NUDGE = {"convento_de_santo_eloi": (34, 30), "alfandega_das_sete_casas": (-40, 0), "conceicao_velha": (-30, 0)}

# ------------------------------------------------------------------ time model
STOPS = [1147, 1500, 1700, 1755, 1758, 1910, 1974, 2026]
STOP_LB = {1147: "1147", 1500: "1500", 1700: "c.1700", 1755: "1755", 1758: "1758", 1910: "1910", 1974: "1974", 2026: "Today"}
ERAS = [("Medieval", 1147, 1415), ("Discoveries", 1415, 1580), ("Iberian", 1580, 1640), ("Baroque", 1640, 1755),
        ("Pombaline", 1755, 1807), ("Liberal", 1807, 1910), ("Rep.", 1910, 1926), ("Estado Novo", 1926, 1974), ("Democracy", 1974, 2026)]
HOME = 1700


def era_of(y):
    for e in ERAS:
        if e[1] <= y < e[2]:
            return e
    return ERAS[-1]


def pos_stops(y):
    if y <= STOPS[0]:
        return 0.0
    for i in range(len(STOPS) - 1):
        a, b = STOPS[i], STOPS[i + 1]
        if y <= b:
            return i + (y - a) / (b - a)
    return float(len(STOPS) - 1)


def pos_linear(y):
    return (max(1147, min(2026, y)) - 1147) / (2026 - 1147) * 7


def pos_eras(y):
    for i, (_, a, b) in enumerate(ERAS):
        if a <= y <= b:
            return (i + (y - a) / (b - a)) * 7 / len(ERAS)
    return 7.0


def state_at(pid, year):
    sa = PL[pid]["state_at"]
    keys = sorted(int(k) for k in sa)
    k = max([x for x in keys if x <= year] or [keys[0]])
    return sa[str(k)]


def year_word(y):
    return "c. 1700" if y == 1700 else ("Today" if y == 2026 else str(y))


# ------------------------------------------------------------------ CSS of this page (time parts; tokens from kit.css)
CSS = r"""
body{background:#2a2b30;margin:0;padding:18px;display:flex;flex-wrap:wrap;gap:22px;align-items:flex-start}
.tshot{display:inline-flex;flex-direction:column}
.tshot .shot-label{max-width:100%}
.tshot .shot-label .rec{background:#1f7a3a;color:#fff;padding:1px 6px;border-radius:4px;margin-left:6px;font-size:11px;letter-spacing:.06em}
.screen{font-family:Atk}
.screen.paper{background:var(--paper)}
/* era of the year, year words */
.tt-year{font:600 20px/1 Fraunces;color:var(--ink)}
.lk-ql .tt-year,.lk-qd .tt-year{font:600 20px/1 Fredoka}
.tt-era{font:500 13px Atk;color:var(--ink2);opacity:.85}
/* ---- TsTimeBar · strip form (kit novo) ---- */
.tt-strip{position:absolute;height:58px;border-radius:29px;-webkit-mask:linear-gradient(90deg,transparent 0,#000 22%,#000 78%,transparent 100%)}
.lk-ql .tt-strip,.lk-qd .tt-strip{border:0;box-shadow:var(--sh2)}
.tt-strip .ln{position:absolute;left:0;right:0;top:41px;height:2px;background:var(--ink);opacity:.35}
.tt-strip .tk{position:absolute;top:42px;width:7px;height:7px;margin:-3.5px 0 0 -3.5px;border-radius:50%;background:var(--ink);opacity:.55}
.tt-strip .tl{position:absolute;top:45px;transform:translateX(-50%);font:500 9.5px Atk;color:var(--ink);opacity:.6;white-space:nowrap}
.tt-strip .cur{position:absolute;top:42px;width:13px;height:13px;margin:-6.5px 0 0 -6.5px;border-radius:50%;background:#F2B544;box-shadow:0 0 0 2px #fff,0 0 8px 2px rgba(242,181,68,.7)}
.tt-strip .hd{position:absolute;left:0;right:0;top:7px;display:flex;justify-content:center;align-items:center;gap:7px}
.tt-chev{width:26px;height:26px;border-radius:50%;display:inline-flex;align-items:center;justify-content:center;background:rgba(127,127,127,.18);color:var(--ink)}
.tt-chev .ico{width:17px;height:17px;stroke-width:2.2}
/* pill / chip / nav forms */
.tt-pill{position:absolute;height:46px;border-radius:23px;display:flex;align-items:center;gap:8px;padding:0 6px 0 12px;color:var(--ink)}
.tt-mini{position:relative;width:46px;height:2px;background:var(--ink);opacity:.5}
.tt-mini i{position:absolute;left:28px;top:-4px;width:9px;height:9px;border-radius:50%;background:#F2B544;opacity:1}
.tt-navline{position:absolute;height:24px}
.tt-navline .ln{position:absolute;left:24px;right:24px;top:12px;height:2px;background:var(--ink);opacity:.4}
/* ---- TsTimeBar · ruler form + the dock (TsSheet dock form) ---- */
.tt-dock,.tt-strip,.tt-pill{backdrop-filter:blur(22px) saturate(1.15);-webkit-backdrop-filter:blur(22px) saturate(1.15)}
.tt-dock{position:absolute;border-radius:26px;padding:8px 16px 14px;color:var(--ink)}
.tt-dock .grab{margin:0 auto 6px}
.tt-head{display:flex;align-items:center;gap:8px}
.tt-eye{font:700 11.5px Atk;letter-spacing:.16em;color:var(--ink2);display:flex;align-items:center;gap:8px;flex:1}
.tt-eye:before{content:"";width:22px;height:2px;background:currentColor}
.tt-key{height:32px;padding:0 11px;border-radius:10px;display:inline-flex;align-items:center;gap:5px;font:700 12px Atk;letter-spacing:.04em;white-space:nowrap;color:var(--ink);background:var(--glass);box-shadow:var(--rim),var(--sh3)}
.lk-ql .tt-key,.lk-qd .tt-key{border:1.6px solid var(--hink)}
.tt-key.on{background:#1E3A8A;color:#fff}
.tt-key.press{box-shadow:0 0 0 3px #F2B544,var(--sh3)}
.tt-x{width:34px;height:34px;border-radius:50%;display:flex;align-items:center;justify-content:center;background:rgba(127,127,127,.15)}
.tt-big{font:600 34px/1.05 Fraunces;margin-top:6px}
.lk-ql .tt-big,.lk-qd .tt-big{font:600 34px/1.05 Fredoka}
.tt-big small{display:block;font:400 14px Atk;color:var(--ink2);margin-top:3px}
.tt-ruler{position:relative;height:84px;margin:8px 6px 0}
.tt-ruler .era{position:absolute;top:0;height:20px;border-radius:6px;font:700 10px/20px Atk;letter-spacing:.03em;text-align:center;color:var(--ink2);background:rgba(127,127,127,.12);overflow:hidden;white-space:nowrap}
.tt-ruler .era.cur{background:rgba(30,58,138,.16);color:var(--ink)}
.lk-pd .tt-ruler .era.cur,.lk-qd .tt-ruler .era.cur{background:rgba(239,227,200,.22)}
.tt-ruler .era.on{background:#1E3A8A;color:#fff}
.tt-ruler .ln{position:absolute;left:0;right:0;top:42px;height:2px;background:var(--ink);opacity:.35}
.tt-ruler .st{position:absolute;top:42px;width:14px;height:14px;margin:-7px 0 0 -7px;border-radius:50%;background:var(--glass);box-shadow:var(--rim),var(--sh3);border:1px solid rgba(127,127,127,.4)}
.tt-ruler .st.home{box-shadow:0 0 0 2px #F2B544}
.tt-ruler .lb{position:absolute;top:56px;transform:translateX(-50%);font:500 11.5px Atk;color:var(--ink2);white-space:nowrap}
.tt-ruler .lb.b{font-weight:700;color:var(--ink)}
.tt-ruler .th{position:absolute;top:42px;width:28px;height:28px;margin:-14px 0 0 -14px;border-radius:50%;background:#F2B544;border:3px solid #fff;box-shadow:0 0 0 2px #8a5a12,0 3px 8px rgba(0,0,0,.35)}
.tt-ruler .th.drag{width:36px;height:36px;margin:-18px 0 0 -18px}
.tt-ruler .bub{position:absolute;top:-34px;transform:translateX(-50%);background:#1d1a16;color:#fff;font:600 20px Fraunces;padding:3px 11px;border-radius:10px;white-space:nowrap}
.tt-ruler .rng{position:absolute;top:37px;height:12px;border-radius:6px;background:#1E3A8A;opacity:.28}
.tt-ruler .hdl{position:absolute;top:42px;width:22px;height:22px;margin:-11px 0 0 -11px;border-radius:6px;background:#1E3A8A;border:2.5px solid #fff;box-shadow:0 2px 6px rgba(0,0,0,.35)}
.tt-states{display:flex;align-items:center;gap:12px;margin-top:10px;padding:9px 10px;border-radius:14px;background:rgba(127,127,127,.10);font:500 13px Atk;flex-wrap:nowrap;white-space:nowrap}
.tt-states .s{display:flex;align-items:center;gap:6px}
.tt-states .lg{margin-left:auto;display:flex;align-items:center;gap:2px;font:700 13px Atk;color:var(--ink)}
.tt-states .lg .ico{width:16px;height:16px}
.sm{position:relative;width:14px;height:14px;border-radius:50%;background:#CB80FF;border:2px solid #fff;box-shadow:var(--sh3);flex:none}
.sm.lost{background:transparent;outline:2px dashed var(--ink);outline-offset:1px;border-color:transparent;box-shadow:none}
.sm.notyet{opacity:.55;outline:2px dotted var(--ink);outline-offset:1px;box-shadow:none}
.sm.dmg:after{content:"";position:absolute;right:-6px;top:-6px;width:8px;height:8px;border-radius:50%;background:#F0894A;border:1.5px solid #fff}
.sm.nodate{opacity:.38;filter:saturate(.3)}
.tt-rows{margin-top:10px}
.tt-rows .r{display:flex;align-items:center;gap:10px;height:48px;border-top:1px solid var(--div);font:500 15px Atk}
.tt-rows .r .w{margin-left:auto;font:500 12.5px Atk;color:var(--ink2)}
.tt-sub{font:700 11.5px Atk;letter-spacing:.12em;color:var(--ink2);margin-top:14px}
.tt-open{display:flex;align-items:center;justify-content:space-between;margin-top:10px;padding:11px 12px;border-radius:14px;font:600 14.5px Atk;background:rgba(127,127,127,.10)}
/* marker state placeholders the Markers domain has not drawn yet (damaged, building, ruin): the existing status dot */
.stdot{position:absolute;right:-5px;top:-5px;width:12px;height:12px;border-radius:50%;background:#F0894A;border:2px solid #fff;box-shadow:0 1px 3px rgba(0,0,0,.4)}
.pm.l1 .stdot{right:2px;top:-2px}
.st-nodate{opacity:.38;filter:saturate(.3)}
.st-hidden{display:none}
.st-change .medal,.st-change .wchip,.st-change .dot{transition:none;opacity:.55}
/* pages on paper */
.pg-top{position:absolute;left:14px;right:14px;display:flex;align-items:center;gap:10px}
.pg-top .disc{position:static}
.pg-title{font:600 24px Fraunces;flex:1;text-align:center}
.lrow2{display:flex;align-items:center;gap:12px;padding:10px 0;border-bottom:1px solid var(--div)}
.lrow2 .cd{width:12px;height:12px;border-radius:50%;flex:none}
.lrow2 .nm{font:600 16px Fraunces}
.lrow2 .ds{font:400 13px Atk;color:var(--ink2)}
.tag2{display:inline-block;font:700 10.5px Atk;padding:2px 7px;border-radius:8px;margin-left:6px;vertical-align:2px;background:#1d1a16;color:#fff}
.tag2.dmg{background:#F0894A}
.tile2{position:absolute;border-radius:14px;background-size:cover;background-position:center;box-shadow:var(--sh3)}
.tile2 b{position:absolute;right:7px;bottom:7px;font:700 12px Atk;background:var(--paper);color:var(--paper-ink);padding:2px 8px;border-radius:9px}
.tile2 b.gold{background:#F2B544;color:#1d1a16}
.toast{position:absolute;left:50%;transform:translateX(-50%);padding:9px 14px;border-radius:14px;font:500 13.5px Atk;color:var(--ink);white-space:nowrap}
.note{position:absolute;font:700 11px/1.3 Atk;color:#fff;background:#B3261E;padding:4px 7px;border-radius:6px;z-index:20;max-width:230px}
.hand{position:absolute;width:34px;height:34px;color:#fff;filter:drop-shadow(0 2px 3px rgba(0,0,0,.7));z-index:21}
.hand .ico{width:34px;height:34px;stroke-width:1.8}
"""


# ------------------------------------------------------------------ frame pieces
def fmt(f):
    return {"phone": (390, 844), "tablet": (1180, 820), "crop": (390, 560)}[f]


WINDOW = {"phone": (1932.0, 2040.0, 170), "crop": (1932.0, 2040.0, 70), "tablet": (1880.0, 2070.0, 40)}


def wall_band(f):
    W, H = fmt(f)
    x0, x1, top = WINDOW[f]
    k = W / (x1 - x0)
    h = 114 * k
    bg = (f'<div class="band" style="left:0;top:{top}px;width:{W}px;height:{h:.0f}px;background-image:url({WALL});'
          f'background-size:{240 * k:.1f}px {h:.1f}px;background-position:{-(x0 - 1830) * k:.1f}px 0"></div>')
    return bg, k, x0, top


def mark(pid, st, k, x0, top, W, year, look):
    p = PL[pid]
    x = (p["position"]["x_cm"] - x0) * k
    y = top + p["position"]["y_cm"] * k
    if x < 10 or x > W - 10:
        return ""
    lvl = p["level"]
    dot, tok, icon = CATS.get(p["category"], CATS["culture"])
    nm = NAMES.get(pid, pid)
    cls, tag, sdot = "", "", ""
    ev = {e["type"]: e["year"] for e in p["lifecycle"]}
    if st == "gone":
        cls = "st-lost"
        tag = f"−{max(e['year'] for e in p['lifecycle'] if e['type'] in ('destroyed', 'demolished', 'gone', 'replaced') and e['year'] <= year)}"
    elif st == "not_yet":
        cls = "st-notyet"
        tag = str(min(e["year"] for e in p["lifecycle"] if e["type"] in ("built", "built_start", "founded", "opened")))
    elif st in ("unknown_before", "fate_unknown"):
        cls = "st-nodate"
    elif st == "damaged":
        sdot = '<i class="stdot"></i>'
    elif st == "under_construction":
        tag = "building"
    elif st == "ruin":
        tag = "ruin"
    elif st in ("hidden",):
        return ""
    elif st == "change":
        cls = "st-change"
    v = f"--cat:{tok};--cattok:{tok};--catdot:{dot};--qface:{'#2E5FA8' if look == 'qd' else '#FFF7E6'};--qink:{'#fff8ec' if look == 'qd' else 'rgb(27,20,70)'}"
    dx, dy = NUDGE.get(pid, (0, 0))
    tg = (f'<span class="yeartag" style="right:-8px;top:-12px">{tag}</span>' if tag else "")
    if lvl == 1:
        body = f'<div class="medal" style="position:relative">{ico(icon)}{sdot}</div><div class="plate">{nm}</div>'
        pw = 8.6 * len(nm) + 20
        x = min(max(x, pw / 2 + 6), W - pw / 2 - 6)
        tg = (f'<span class="yeartag" style="left:50%;margin-left:12px;top:-8px">{tag}</span>' if tag else "")
        y += 22
    elif lvl == 2:
        body = f'<div class="wchip g"><span class="cd"></span>{nm}<span class="chev">{ico("chev")}</span><i class="foot"></i>{sdot}{tg}</div>'
        tg = ""
        x = max(8 + 0, x)
    else:
        body = f'<div class="dot" style="position:relative">{sdot}</div>'
        tg = (f'<span class="yeartag" style="left:12px;top:-14px">{tag}</span>' if tag else "")
    return f'<div class="pm l{lvl} {cls}" style="left:{x + dx:.0f}px;top:{y + dy:.0f}px;{v}">{body}{tg}</div>'


SHOW = ["castelo_de_sao_jorge", "se_de_lisboa", "sao_vicente_de_fora", "conceicao_velha", "alfandega_das_sete_casas",
        "convento_de_santo_eloi", "limoeiro", "convento_de_santa_monica", "casa_das_carnes", "terreiro_do_trigo"]
SHOW_TAB = SHOW + ["casa_dos_bicos", "muralha_fernandina", "palacio_dos_condes_de_atalaia", "tribunal_da_vedoria", "mercado_da_ribeira"]


def marks(f, year, look, policy=None, override=None):
    """policy: how each WHEN-state is drawn; default = the recommended rules."""
    W, H = fmt(f)
    bg, k, x0, top = wall_band(f)
    pol = {"not_yet": "not_yet", "gone": "gone", "unknown_before": "unknown_before", "fate_unknown": "fate_unknown"}
    pol.update(policy or {})
    out = []
    for pid in (SHOW_TAB if f == "tablet" else SHOW):
        st = state_at(pid, year)
        st = pol.get(st, st)
        if override and pid in override:
            st = override[pid]
        out.append(mark(pid, st, k, x0, top, W, year, look))
    return bg, "".join(out)


def chrome(f, nav=True, search=True, chips=None):
    W, H = fmt(f)
    ph = W < 600
    top, sx = (50, 16) if ph else (22, 24)
    d2 = W - sx - 48
    d1 = d2 - 56
    sw = d1 - 8 - sx if ph else 420
    out = []
    if search:
        out.append(f'<div class="search g" style="left:{sx}px;top:{top}px;width:{sw}px">{ico("search")}<span class="ph">Search or ask</span>{ico("mic")}{ico("sliders")}</div>'
                   f'<div class="disc g" style="left:{d1}px;top:{top}px">{ico("gear")}</div><div class="disc g" style="left:{d2}px;top:{top}px">{ico("scan")}<i class="dotlive"></i></div>')
    if chips:
        out.append(f'<div class="chiprow" style="left:{sx}px;top:{top + 58}px">{chips}</div>')
    if nav:
        nw = W - 40 if ph else 440
        nx = (W - nw) / 2
        ny = H - 22 - 64
        out.append(f'<div class="nav g" style="left:{nx}px;top:{ny}px;width:{nw}px"><div class="it">{ico("menu")}Explore</div>'
                   f'<div class="it"><div class="cta">{ico("star")}</div>Guide</div><div class="it">{ico("you")}You</div></div>')
    return "".join(out)


def nav_y(f):
    return fmt(f)[1] - 22 - 64


def azu(x, y):
    return f'<div class="azu" style="left:{x}px;top:{y}px"></div>'


# ------------------------------------------------------------------ the time strip (closed) · 4 forms
def strip_center(f, year, w=None, scale=pos_stops, step=None, extra=""):
    W, H = fmt(f)
    w = w or (300 if W < 600 else 440)
    step = step or (62 if W < 600 else 80)
    x = (W - w) / 2
    y = nav_y(f) - 92
    c = w / 2
    t = ""
    py = scale(year)
    for s in STOPS:
        dx = c + (scale(s) - py) * step
        if 4 < dx < w - 4 and abs(dx - c) > 8:
            t += f'<i class="tk" style="left:{dx:.0f}px"></i><span class="tl" style="left:{dx:.0f}px">{STOP_LB[s]}</span>'
    era = era_of(year)[0]
    return (f'<div class="tt-strip g" style="left:{x:.0f}px;top:{y}px;width:{w}px"><div class="ln"></div>{t}<i class="cur" style="left:{c}px"></i>'
            f'<div class="hd"><span class="tt-year">{year_word(year)}</span><span class="tt-era">{era}</span>'
            f'<span class="tt-chev">{ico("up")}</span>{extra}</div></div>')


def strip_pill(f, year):
    y = nav_y(f) - 58
    return (f'<div class="tt-pill g" style="left:16px;top:{y}px">{ico("clock", 20)}<span class="tt-year" style="font-size:18px">{year_word(year)}</span>'
            f'<span class="tt-mini"><i></i></span><span class="tt-chev">{ico("up")}</span></div>')


def strip_nav(f, year):
    W, H = fmt(f)
    nw = W - 40
    nx = 20
    ny = nav_y(f)
    return (f'<div class="tt-navline" style="left:{nx}px;top:{ny - 26}px;width:{nw}px"><div class="ln"></div>'
            + "".join(f'<i style="position:absolute;left:{24 + i * (nw - 48) / 7:.0f}px;top:9px;width:7px;height:7px;border-radius:50%;background:var(--ink);opacity:.5"></i>' for i in range(8))
            + f'<i style="position:absolute;left:{24 + pos_stops(year) * (nw - 48) / 7 - 4:.0f}px;top:6px;width:13px;height:13px;border-radius:50%;background:#F2B544;box-shadow:0 0 0 2px #fff"></i>'
            f'</div><div class="kchip g" style="position:absolute;right:24px;top:{ny - 62}px;height:30px">{ico("clock", 16)}{year_word(year)}{ico("up", 16)}</div>')


def strip_chip(year):
    return f'<span class="kchip g">{ico("clock", 17)}{year_word(year)} · {era_of(year)[0]}{ico("up", 17)}</span>'


# ------------------------------------------------------------------ the time panel (TsSheet dock + TsTimeBar ruler)
def ruler(year, scale=pos_stops, w=330, eras=True, thumb="gold", rng=None, era_on=None, drag=False, labels=(1147, 1700, 1755, 1910, 2026)):
    n = 7.0
    X = lambda y: scale(y) / n * w
    out = []
    if eras:
        for name, a, b in ERAS:
            x1, x2 = X(a), X(b)
            cls = "on" if era_on == name else ("cur" if era_of(year)[0] == name and not rng else "")
            lab = name if x2 - x1 > 44 else ""
            out.append(f'<div class="era {cls}" style="left:{x1 + 1:.0f}px;width:{x2 - x1 - 2:.0f}px">{lab}</div>')
    out.append('<div class="ln"></div>')
    if rng:
        out.append(f'<div class="rng" style="left:{X(rng[0]):.0f}px;width:{X(rng[1]) - X(rng[0]):.0f}px"></div>')
    for s in STOPS:
        out.append(f'<i class="st {"home" if s == HOME else ""}" style="left:{X(s):.0f}px"></i>')
        if s in labels:
            out.append(f'<span class="lb {"b" if s == year else ""}" style="left:{X(s):.0f}px">{STOP_LB[s]}</span>')
    if rng:
        out.append(f'<i class="hdl" style="left:{X(rng[0]):.0f}px"></i><i class="hdl" style="left:{X(rng[1]):.0f}px"></i>')
    if thumb:
        out.append(f'<i class="th {"drag" if drag else ""}" style="left:{X(year):.0f}px"></i>')
        if drag:
            out.append(f'<span class="bub" style="left:{X(year):.0f}px;top:4px">{year}</span>')
    return f'<div class="tt-ruler" style="width:{w}px">{"".join(out)}</div>'


def states_row(year, legend=True):
    c = COUNTS.get(year) or COUNTS[max(k for k in COUNTS if k <= year)]
    items = []
    if c["gone"]:
        items.append(f'<span class="s"><i class="sm lost"></i>{c["gone"]} lost</span>')
    if c["damaged"]:
        items.append(f'<span class="s"><i class="sm dmg"></i>{c["damaged"]} damaged</span>')
    if c["not_yet"]:
        items.append(f'<span class="s"><i class="sm notyet"></i>{c["not_yet"]} not yet</span>')
    if c["unknown_before"] + c["fate_unknown"] and len(items) < 3:
        items.append(f'<span class="s"><i class="sm nodate"></i>{c["unknown_before"] + c["fate_unknown"]} no date</span>')
    lg = f'<span class="lg">Legend{ico("chev")}</span>' if legend else ""
    return f'<div class="tt-states">{"".join(items[:3])}{lg}</div>'


SUB = {1147: "The Christian conquest", 1300: "Medieval Lisbon", 1500: "Lisbon of the world", 1700: "As the panel paints it",
       1743: "", 1755: "1 November: earthquake, tsunami, fire", 1756: "After the earthquake", 1758: "The new Baixa", 1865: "Liberal Lisbon",
       1900: "", 1910: "The Republic", 1974: "April", 2026: "Lisbon now"}


def dock(f, year, *, full=False, drag=False, era_on=None, rng=None, legend_row="states", home_press=False, scale=pos_stops,
         big=None, sub=None, both=False, h=None):
    W, H = fmt(f)
    ph = W < 600
    w = W - 16 if ph else 680
    x = (W - w) / 2
    bottom = H - nav_y(f) + 10
    rw = w - 44
    keys = ""
    if both:
        keys = ('<div style="display:flex;gap:6px;margin-top:8px">' + "".join(
            f'<span class="tt-key {"on" if k == "Baroque" else ""}">{k.upper()}</span>' for k in ["All time", "Medieval", "Baroque", "Pombaline", "Liberal"]) + "</div>")
    era = era_of(year)
    bigtxt = big or year_word(year)
    subtxt = sub if sub is not None else f'{era[0]} {era[1]}–{era[2] if era[2] < 2026 else "today"} · {SUB.get(year, "")}'.rstrip(" ·")
    body = (f'<div class="grab"></div><div class="tt-head"><span class="tt-eye">TIME</span>'
            f'<span class="tt-key {"press" if home_press else ""}">{ico("home", 16)} C.1700</span><span class="tt-x">{ico("x")}</span></div>'
            f'<div class="tt-big">{bigtxt}<small>{subtxt}</small></div>{keys}'
            f'{ruler(year, scale=scale, w=rw, era_on=era_on, rng=rng, drag=drag, thumb=None if rng and not both else "gold")}')
    if legend_row == "states":
        body += states_row(year)
    elif legend_row == "states_nolegend":
        body += states_row(year, legend=False)
    if full:
        rows = [("conceicao_velha", "Conceição Velha", "lost · rebuilt 1770"), ("paco_da_ribeira", "Ribeira Palace", "lost"),
                ("convento_de_sao_francisco_da_cidade", "São Francisco", "lost"), ("se_de_lisboa", "Lisbon Cathedral", "damaged")]
        body += '<div class="tt-sub">WHAT CHANGED IN 1755 · 24 PLACES</div><div class="tt-rows">'
        for pid, nm, w_ in rows:
            dmg = "damaged" in w_
            body += f'<div class="r"><i class="sm {"dmg" if dmg else "lost"}"></i>{nm}<span class="w">{w_}</span>{ico("chev")}</div>'
        body += "</div>"
    return f'<div class="tt-dock g" style="left:{x:.0f}px;width:{w}px;bottom:{bottom}px">{body}</div>'


# ------------------------------------------------------------------ shots
SHOTS = []


def label(lbl, look, f, rec=False):
    fn = {"phone": "telemóvel 390×844", "tablet": "tablet 1180×820", "crop": "telemóvel (recorte)"}[f]
    return (f'<div class="shot-label"><b>MAQUETA</b>{lbl} · {LOOKS[look]} · {fn}'
            f'{"<span class=rec>RECOMENDADO</span>" if rec else ""}</div>')


def shot(sid, lbl, inner, look="pl", f="phone", rec=False, paper=False, h=None):
    W, H = fmt(f)
    H = h or H
    SHOTS.append(f'<section class="tshot" id="{sid}" style="width:{W}px">{label(lbl, look, f, rec)}'
                 f'<div class="screen lk-{look} {"paper" if paper else ""}" style="width:{W}px;height:{H}px">'
                 f'{"" if paper else "<div class=plaster></div>"}{inner}</div></section>')


def wall_screen(f, year, look, over="", policy=None, override=None, nav=True, search=True, chips=None, azu_at=None):
    bg, mk = marks(f, year, look, policy, override)
    W, H = fmt(f)
    a = azu(*azu_at) if azu_at else ""
    return f'{bg}<div class="world">{mk}</div>{a}<div class="chrome">{chrome(f, nav, search, chips)}{over}</div>'


def hand(x, y):
    return f'<div class="hand" style="left:{x}px;top:{y}px">{ico("hand")}</div>'


def note(x, y, t):
    return f'<div class="note" style="left:{x}px;top:{y}px">{t}</div>'


def build_all():
    AZU = (12, 556)
    # ---- T2 the closed control: 4 forms (PL) + the recommended in 4 looks + tablet
    shot("t2_A_pl", "T2 · Opção A · linha ao centro, esvai nas pontas", wall_screen("phone", 1756, "pl", strip_center("phone", 1756), azu_at=AZU), rec=True)
    shot("t2_B_pl", "T2 · Opção B · pílula à esquerda", wall_screen("phone", 1756, "pl", strip_pill("phone", 1756), azu_at=(12, 560)))
    shot("t2_C_pl", "T2 · Opção C · na barra de navegação", wall_screen("phone", 1756, "pl", strip_nav("phone", 1756), azu_at=(12, 600)))
    shot("t2_D_pl", "T2 · Opção D · chip debaixo da pesquisa", wall_screen("phone", 1756, "pl", "", chips=strip_chip(1756), azu_at=(12, 660)))
    for lk in ("pd", "ql", "qd"):
        shot(f"t2_A_{lk}", "T2 · Opção A · linha ao centro", wall_screen("phone", 1756, lk, strip_center("phone", 1756), azu_at=AZU), look=lk, rec=True)
    shot("t2_A_tab", "T2 · Opção A · linha ao centro", wall_screen("tablet", 1756, "pl", strip_center("tablet", 1756), azu_at=(20, 600)), f="tablet", rec=True)
    shot("t2_A_home", "T2 · Opção A · em casa (c. 1700, como pintado)", wall_screen("phone", 1700, "pl", strip_center("phone", 1700), azu_at=AZU), rec=True)

    # ---- T3 the open panel: states (PL) + 4 looks + tablet + forms
    shot("t3_half_pl", "T3 · Painel aberto (meia altura) · 1756", wall_screen("phone", 1756, "pl", dock("phone", 1756)), rec=True)
    shot("t3_drag_pl", "T3 · A arrastar: 1743 (entre c.1700 e 1755)", wall_screen("phone", 1743, "pl", dock("phone", 1743, drag=True, sub="Baroque 1640–1755") + hand(0, 0).replace("left:0px;top:0px", "left:178px;top:712px")), rec=True)
    shot("t3_era_pl", "T3 · Época escolhida: tocar em «Baroque» → c.1700", wall_screen("phone", 1700, "pl", dock("phone", 1700, era_on="Baroque")), rec=True)
    shot("t3_full_pl", "T3 · Painel alto: o que mudou em 1755", wall_screen("phone", 1756, "pl", dock("phone", 1756, full=True)), rec=True)
    for lk in ("pd", "ql", "qd"):
        shot(f"t3_half_{lk}", "T3 · Painel aberto · 1756", wall_screen("phone", 1756, lk, dock("phone", 1756)), look=lk, rec=True)
    shot("t3_half_tab", "T3 · Painel aberto · 1756", wall_screen("tablet", 1756, "pl", dock("tablet", 1756)), f="tablet", rec=True)
    # panel forms: B full page, C the strip grows in place
    pageB = (f'<div class="pg-top" style="top:46px"><span class="disc g">{ico("back")}</span><span class="pg-title">Time</span><span style="width:48px"></span></div>'
             f'<div style="position:absolute;left:18px;right:18px;top:120px"><div class="tt-big" style="font-size:44px">1756<small>Pombaline 1755–1807 · After the earthquake</small></div>'
             f'{ruler(1756, w=340)}{states_row(1756)}<div class="tt-sub">WHAT CHANGED IN 1755 · 24 PLACES</div></div>')
    shot("t3_B_page", "T3 · Opção B · página inteira (a parede some)", pageB, paper=True)
    growC = f'<div class="tt-strip g" style="left:20px;top:560px;width:350px;height:150px;-webkit-mask:none;border-radius:26px;padding:10px 12px">' \
            f'<div style="display:flex;justify-content:center;gap:8px;align-items:center"><span class="tt-year">1756</span><span class="tt-era">Pombaline</span><span class="tt-chev">{ico("down")}</span></div>{ruler(1756, w=326)}</div>'
    shot("t3_C_grow", "T3 · Opção C · a linha cresce no sítio (sem folha)", wall_screen("phone", 1756, "pl", growC))

    # ---- T4 ruler scale (crops of the panel)
    for sid, nm, sc_, rec in (("t4_stops", "T4 · Opção A · escala por paragens (8 passos iguais)", pos_stops, True),
                              ("t4_eras", "T4 · Opção B · escala por épocas (9 épocas iguais)", pos_eras, False),
                              ("t4_linear", "T4 · Opção C · escala linear (1 ano = 1 ano)", pos_linear, False)):
        shot(sid, nm, wall_screen("phone", 1756, "pl", dock("phone", 1756, scale=sc_, legend_row=None, sub="Pombaline 1755–1807")), rec=rec)

    # ---- T1 model: always a year / a period / both
    shot("t1_A_year", "T1 · Opção A · sempre um ano (um só valor)", wall_screen("phone", 1756, "pl", dock("phone", 1756)), rec=True)
    shot("t1_B_period", "T1 · Opção B · só um período (duas pegas)",
         wall_screen("phone", 1700, "pl", dock("phone", 1700, rng=(1640, 1755), big="1640 – 1755", sub="Baroque · which state does a place lost in 1755 show?", legend_row=None)
                     + note(150, 240, "Conceição Velha: de pé em 1640, perdida em 1755. Qual?")))
    shot("t1_C_both", "T1 · Opção C · um ano + um período (dois estados)",
         wall_screen("phone", 1700, "pl", dock("phone", 1700, rng=(1640, 1755), both=True, sub="Wall in c.1700 (gold) · lists: Baroque (blue)", legend_row=None)))

    # ---- D1 storyboard (Opção A) + why not C
    search_pg = search_page()
    shot("sb1", "História A1 · abre em c. 1700: a linha diz o ano", wall_screen("phone", 1700, "pl", strip_center("phone", 1700), azu_at=AZU), rec=True)
    shot("sb2", "História A2 · arrasta a linha para 1756: a parede muda", wall_screen("phone", 1756, "pl", strip_center("phone", 1756) + hand(205, 738), azu_at=AZU), rec=True)
    shot("sb3", "História A3 · a Pesquisa pode seguir a época do ano", search_pg, paper=True, rec=True)
    shot("sb4", "História A4 · ⌂ C.1700: tudo volta ao painel", wall_screen("phone", 1700, "pl", dock("phone", 1700, home_press=True)), rec=True)
    shot("sbC1", "História C1 · na galeria escolhe «Baroque» (azul); a parede vai a c.1700 (dourado)",
         wall_screen("phone", 1700, "pl", dock("phone", 1700, rng=(1640, 1755), both=True, sub="Wall: c.1700 · lists: Baroque", legend_row=None)))
    shot("sbC2", "História C2 · arrasta a parede para 1900: a escolha azul tem de se apagar sozinha",
         wall_screen("phone", 1900, "pl", dock("phone", 1900, both=False, sub="Liberal 1807–1910", legend_row=None)
                     + '<div class="toast g" style="top:120px">Lists: Baroque cleared · All time</div>'))

    # ---- T5/T6/T7 places that do not exist / are gone / have no date (crops)
    def crop(sid, lbl, year, policy, rec=False):
        shot(sid, lbl, wall_screen("crop", year, "pl", strip_center("crop", year).replace(f"top:{nav_y('crop') - 92}px", "top:470px"), policy=policy, nav=False, search=False), f="crop", rec=rec)
    crop("t5_ghost", "T5 · Opção A · ainda não construído = fantasma + ano (1300)", 1300, {}, True)
    crop("t5_hide", "T5 · Opção B · ainda não construído = escondido (1300)", 1300, {"not_yet": "hidden"})
    crop("t6_hollow", "T6 · Opção A · perdido = oco + «−1755» (1756)", 1756, {}, True)
    crop("t6_hide", "T6 · Opção B · perdido = escondido (1756)", 1756, {"gone": "hidden"})
    crop("t6_fade", "T6 · Opção C · perdido = esbatido (1756)", 1756, {"gone": "unknown_before"})
    crop("t7_mute", "T7 · Opção A · sem data = esbatido (2026)", 2026, {}, True)
    crop("t7_hide", "T7 · Opção B · sem data = escondido (2026)", 2026, {"fate_unknown": "hidden"})
    crop("t7_normal", "T7 · Opção C · sem data = normal (2026)", 2026, {"fate_unknown": "standing"})

    # ---- T8 Legend entry
    shot("t8_A_panel", "T8 · Opção A · no painel do Tempo: «neste ano» + Legend ›", wall_screen("phone", 1756, "pl", dock("phone", 1756)), rec=True)
    shot("t8_B_info", "T8 · Opção B · botão (i) ao lado da linha", wall_screen("phone", 1756, "pl", strip_center("phone", 1756, extra=f'<span class="tt-chev">{ico("info")}</span>'), azu_at=AZU))
    shot("t8_C_filters", "T8 · Opção C · só no painel dos filtros (Pesquisa)", filters_page(), paper=True)
    shot("t8_legend", "T8 · O painel Legenda que abre (pré-visualização: é dos Marcadores)", legend_page(), paper=True)

    # ---- other screens that read the year
    shot("o_gallery", "Galeria da Torre: «Esta época» segue o ano (1865 → Liberal)", gallery_page(), paper=True, rec=True)

    # ---- motion: open the panel (3 frames, crop)
    for i, (t, op) in enumerate(((0, 0), (90, .6), (0, 1))):
        if i == 0:
            inner = wall_screen("phone", 1756, "pl", strip_center("phone", 1756) + hand(205, 735), azu_at=AZU)
        else:
            d = dock("phone", 1756).replace('class="tt-dock g" style="', f'class="tt-dock g" style="transform:translateY({t}px);opacity:{op};')
            inner = wall_screen("phone", 1756, "pl", d)
        shot(f"mo_{i + 1}", f"Movimento {i + 1}/3 · tocar na linha → o painel sobe", inner, rec=True)

    # ---- kit part demo page (App tab)
    shot("kit_demo", "Kit · TsTimeBar, página de demo da tab App", kit_page(), paper=True, rec=True)

    # ---- final integrated
    shot("final_phone", "Final · parede em 1756, linha fechada", wall_screen("phone", 1756, "pl", strip_center("phone", 1756), azu_at=AZU), rec=True)
    shot("final_tab", "Final · parede em 1756, painel aberto", wall_screen("tablet", 1756, "pl", dock("tablet", 1756, full=False), azu_at=(20, 420)), f="tablet", rec=True)


def search_page():
    rows = []
    for pid, nm, d, tag in (("conceicao_velha", "Conceição Velha", "built 1500 · rebuilt 1770", '<span class="tag2">−1755</span>'),
                            ("convento_de_sao_francisco_da_cidade", "São Francisco", "founded 1217", '<span class="tag2">−1755</span>'),
                            ("convento_da_santissima_trindade", "Trindade Convent", "founded 1218", '<span class="tag2">−1755</span>'),
                            ("se_de_lisboa", "Lisbon Cathedral", "from 1147", '<span class="tag2 dmg">1755</span>'),
                            ("sao_vicente_de_fora", "São Vicente", "rebuilt 1582", '<span class="tag2 dmg">1755</span>'),
                            ("igreja_de_santa_catarina_do_monte_sinai", "Santa Catarina", "built 1557", '<span class="tag2">−1755</span>')):
        rows.append(f'<div class="lrow2"><i class="cd" style="background:#CB80FF"></i><div><div class="nm">{nm}{tag}</div><div class="ds">{d}</div></div>'
                    f'<span style="margin-left:auto">{ico("chev")}</span></div>')
    return (f'<div class="pg-top" style="top:46px"><span class="disc g">{ico("back")}</span><div class="search g" style="position:static;flex:1">{ico("search")}<span class="typed">churches</span>{ico("x")}</div></div>'
            f'<div class="chiprow" style="left:14px;top:108px"><span class="kchip g on">{ico("check")}This era · Pombaline</span><span class="kchip g">Religious</span><span class="kchip g">{ico("sort")}Oldest</span></div>'
            f'<div style="position:absolute;left:18px;right:18px;top:160px"><div class="ds" style="font:500 13px Atk;opacity:.75;margin-bottom:4px">The wall is in 1756 · 6 churches stood or fell in 1755–1807</div>{"".join(rows)}</div>')


def filters_page():
    cats = "".join(f'<span class="kchip g" style="position:static"><i style="width:10px;height:10px;border-radius:50%;background:{c[0]}"></i>{n}</span>'
                   for n, c in (("Religious", CATS["religious"]), ("Military", CATS["military"]), ("Royal", CATS["royal_government"]), ("Squares", CATS["squares_landscape"])))
    return (f'<div class="pg-top" style="top:46px"><span class="disc g">{ico("x")}</span><span class="pg-title">Filters</span><span style="width:48px"></span></div>'
            f'<div style="position:absolute;left:18px;right:18px;top:120px"><div class="tt-sub">WHAT</div><div style="display:flex;flex-wrap:wrap;gap:8px;margin-top:8px">{cats}</div>'
            f'<div class="tt-sub">WHEN</div><div style="display:flex;gap:8px;margin-top:8px"><span class="kchip g on" style="position:static">{ico("check")}This era · Pombaline</span><span class="kchip g" style="position:static">All time</span></div>'
            f'<div class="tt-open" style="margin-top:22px">{ico("info")} Legend · symbols and states {ico("chev")}</div></div>')


def legend_page():
    def mk(html, cls="", tag=""):
        return f'<div class="pm {cls}" style="position:relative;transform:none;--catdot:#CB80FF;--cat:#7760B6;--cattok:#7760B6">{html}{tag}</div>'
    cats = "".join(f'<div style="display:flex;align-items:center;gap:8px;font:500 14px Atk;width:50%;padding:5px 0"><i style="width:12px;height:12px;border-radius:50%;background:{c[0]}"></i>{n}</div>'
                   for n, c in (("Religious", CATS["religious"]), ("Military", CATS["military"]), ("Royal", CATS["royal_government"]), ("Economic", CATS["economic"]),
                                ("Homes", CATS["residential"]), ("Water, roads", CATS["infrastructure"]), ("Squares", CATS["squares_landscape"])))
    chip = f'<div class="wchip g"><span class="cd"></span>São Vicente<span class="chev">{ico("chev")}</span></div>'
    rows = [("As it stands", mk(chip, "l2")), ("Lost by this year", mk(chip, "l2 st-lost", '<span class="yeartag" style="right:-8px;top:-12px">−1755</span>')),
            ("Not built yet", mk(chip, "l2 st-notyet", '<span class="yeartag" style="right:-8px;top:-12px">1629</span>')),
            ("Damaged", mk(chip.replace("</div>", '<i class="stdot"></i></div>', 1), "l2")), ("No date known", mk(chip, "l2 st-nodate"))]
    rh = "".join(f'<div style="display:flex;align-items:center;justify-content:space-between;height:54px;border-top:1px solid var(--div);font:500 15px Atk">{a}{b}</div>' for a, b in rows)
    return (f'<div class="pg-top" style="top:46px"><span class="disc g">{ico("x")}</span><span class="pg-title">Legend</span><span style="width:48px"></span></div>'
            f'<div style="position:absolute;left:18px;right:18px;top:118px"><div class="tt-sub">COLOURS · WHAT A PLACE IS</div><div style="display:flex;flex-wrap:wrap;margin-top:6px">{cats}</div>'
            f'<div class="tt-sub">THROUGH TIME · IN THE YEAR ON THE WALL</div><div style="margin-top:6px">{rh}</div></div>')


def gallery_page():
    T = [(MED + "tb_then_1850.jpg", 18, 200, 354, 190, "c. 1850", False), (MED + "tb_niagara_1865.jpg", 18, 400, 172, 150, "1865", True),
         (MED + "tb_then_1892.jpg", 200, 400, 172, 150, "1892", False), (MED + "tb_gameiro_1917.jpg", 18, 560, 354, 120, "1907", False)]
    t = "".join(f'<div class="tile2" style="left:{x}px;top:{y}px;width:{w}px;height:{h}px;background-image:url({u})"><b class="{"gold" if g else ""}">{yr}</b></div>' for u, x, y, w, h, yr, g in T)
    return (f'<div class="pg-top" style="top:46px"><span class="disc g">{ico("x")}</span><span class="pg-title">Belém Tower</span><span class="disc g">{ico("down")}</span></div>'
            f'<div class="chiprow" style="left:14px;top:110px"><span class="kchip g on">{ico("check")}This era · Liberal 1807–1910</span><span class="kchip g">All kinds</span></div>'
            f'<div style="position:absolute;left:18px;top:160px;font:500 13px Atk;opacity:.8">The wall is in 1865 (gold) · 4 of 15 shown</div>{t}')


def kit_page():
    def row(k, v, d=False):
        return f'<div class="opt-row"><span class="k">{k}</span>{v}{"<span class=def>default</span>" if d else ""}</div>'
    seg = lambda xs, on: '<div class="seg">' + "".join(f'<span class="{"on" if x == on else ""}">{x}</span>' for x in xs) + "</div>"
    prev = (f'<div style="position:relative;height:78px;margin:8px 16px;border-radius:16px;background:#cbc3b6">'
            + strip_center("phone", 1756).replace(f"top:{nav_y('phone') - 92}px", "top:10px").replace("left:45px", "left:29px") + "</div>")
    return (f'<div class="pg-top" style="top:46px"><span class="disc g">{ico("back")}</span><span class="pg-title">Time bar</span><span style="width:48px"></span></div>'
            f'<div style="position:absolute;left:0;right:0;top:104px"><div class="sec-h">PREVIEW · STRIP</div>{prev}'
            f'<div style="margin:0 16px">{ruler(1756, w=340)}</div><div class="sec-h">OPTIONS (one value for the whole app)</div>'
            + row("Strip place", seg(["Centre", "Left", "Bar", "Chip"], "Centre"), True)
            + row("Scale", seg(["Stops", "Eras", "Linear"], "Stops"), True)
            + row("Era bands", '<span class="tog on"></span>', True)
            + row("Stop labels", seg(["5 main", "All"], "5 main"), True)
            + row("Snap to stops", '<span class="tog on"></span>', True)
            + row("States line (in this year)", '<span class="tog on"></span>', True)
            + f'<div class="sec-h">STATES</div><div style="display:flex;gap:8px;padding:0 16px;flex-wrap:wrap"><span class="play">Closed</span><span class="play">Open</span><span class="play">Dragging</span><span class="play">Era chosen</span><span class="play">Reduce motion</span></div></div>')


def old_card_shots():
    """The card «Its life» screens of the first builder, kept as they are (no time-model change)."""
    a = B.card_about().replace("MAQUETA · Premium claro · cartão da Torre, About › «Its life» (relógio em 1755)",
                               "MAQUETA · Cartão · About › «Its life» (eixo; a parede em 1755) · Premium claro · telemóvel")
    b = B.card_life().replace("MAQUETA · Premium claro · «Its life» aberto (TsTimeline, eventos datados)",
                              "MAQUETA · Cartão · página «Its life» (TsTimeline, eventos) · Premium claro · telemóvel")
    css = B.CSS.replace("FONTS/", "../" + B.FONTS)
    return (f'<!DOCTYPE html><html lang="pt"><head><meta charset="utf-8"><base href="../../mockups/"><style>{B.CSS.replace("FONTS/", B.FONTS)}</style></head>'
            f'<body>{B.SVGDEF}{a}{b}</body></html>')


def main():
    build_all()
    html = (f'<!DOCTYPE html><html lang="pt"><head><meta charset="utf-8"><title>Tempo v2 · ecrãs</title>'
            f'<link rel="stylesheet" href="{KITCSS}"><style>{CSS}</style></head><body>{"".join(SHOTS)}</body></html>')
    out = os.path.join(HERE, "screens.html")
    open(out, "w", encoding="utf8").write(html)
    out2 = os.path.join(HERE, "screens_card.html")
    open(out2, "w", encoding="utf8").write(old_card_shots())
    print("wrote", out, len(SHOTS), "shots")
    if "--no-print" in sys.argv:
        return
    os.makedirs(OUT, exist_ok=True)
    only = [a for a in sys.argv[1:] if not a.startswith("--")]
    from playwright.sync_api import sync_playwright
    with sync_playwright() as pw:
        br = pw.chromium.launch()
        pg = br.new_page(viewport={"width": 1800, "height": 1200}, device_scale_factor=2)
        pg.goto("file:///" + out.replace("\\", "/"))
        pg.wait_for_timeout(1200)
        for el in pg.query_selector_all("section.tshot"):
            sid = el.get_attribute("id")
            if only and sid not in only:
                continue
            el.screenshot(path=os.path.join(OUT, sid + ".jpg"), type="jpeg", quality=80)
        pg.goto("file:///" + out2.replace("\\", "/"))
        pg.wait_for_timeout(800)
        for el in pg.query_selector_all("section.shot"):
            sid = {"card_about": "o_card_about", "card_life": "o_card_life"}[el.get_attribute("id")]
            if only and sid not in only:
                continue
            el.screenshot(path=os.path.join(OUT, sid + ".jpg"), type="jpeg", quality=80)
        br.close()
    print("prints:", len(os.listdir(OUT)))


if __name__ == "__main__":
    main()
