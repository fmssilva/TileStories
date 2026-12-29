"""Time domain study: builds the mockup screens (screens.html) and prints each one to prints/*.jpg.

Run from the repo root:  python proj_guides/domains/time/study/mockups/build_mockups.py
Needs Python 3 + playwright (chromium). Data: proj_guides/_6.5_Panorama_Dev_Wall/time_layer/time_layer.json.
Look values follow domains/app-tab/valores.md (Premium/Playful x light/dark) and the decided mockups (dc-12, dc-13, md-01, filtros).
MAQUETA only: nothing here is app code.
"""
import json
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, "..", "..", "..", "..", ".."))
FONTS = "../../../../../TileStories/Assets/Framework/Services/Runtime/Ui/Theme/Fonts/"
TL = json.load(open(os.path.join(ROOT, "proj_guides/_6.5_Panorama_Dev_Wall/time_layer/time_layer.json"), encoding="utf8"))
PLACES = {p["id"]: p for p in TL["places"]}

# ---------------------------------------------------------------- icons (line icons, 24 grid)
IC = {
    "search": '<circle cx="11" cy="11" r="6.5"/><path d="M16 16l4.5 4.5"/>',
    "mic": '<rect x="9" y="3.5" width="6" height="11" rx="3"/><path d="M6 11a6 6 0 0 0 12 0M12 17v3.5"/>',
    "sliders": '<path d="M4 8h9M17 8h3M4 16h3M11 16h9"/><circle cx="15" cy="8" r="2"/><circle cx="9" cy="16" r="2"/>',
    "gear": '<circle cx="12" cy="12" r="3"/><path d="M12 3v3M12 18v3M3 12h3M18 12h3M5.6 5.6l2.1 2.1M16.3 16.3l2.1 2.1M5.6 18.4l2.1-2.1M16.3 7.7l2.1-2.1"/>',
    "scan": '<path d="M4 8V5.5A1.5 1.5 0 0 1 5.5 4H8M16 4h2.5A1.5 1.5 0 0 1 20 5.5V8M20 16v2.5a1.5 1.5 0 0 1-1.5 1.5H16M8 20H5.5A1.5 1.5 0 0 1 4 18.5V16"/><circle cx="12" cy="12" r="3.2"/>',
    "menu": '<path d="M5 7h14M5 12h14M5 17h14"/>',
    "spark": '<path d="M12 3.5l1.9 6.1 6.1 1.9-6.1 1.9L12 19.5l-1.9-6.1L4 11.5l6.1-1.9z"/>',
    "person": '<circle cx="12" cy="8.5" r="3.5"/><path d="M5 20c1.2-3.6 4-5 7-5s5.8 1.4 7 5"/>',
    "close": '<path d="M6.5 6.5l11 11M17.5 6.5l-11 11"/>',
    "down": '<path d="M6.5 9.5l5.5 5.5 5.5-5.5"/>',
    "up": '<path d="M6.5 14.5l5.5-5.5 5.5 5.5"/>',
    "back": '<path d="M14.5 6l-6 6 6 6"/>',
    "chev": '<path d="M9.5 6.5l5.5 5.5-5.5 5.5"/>',
    "home": '<path d="M4.5 11L12 4.5l7.5 6.5M6.5 9.5V19h11V9.5"/>',
    "clock": '<circle cx="12" cy="12" r="8"/><path d="M12 7.5V12l3 2"/>',
    "castle": '<path d="M5 20V9h2.5v2H10V9h4v2h2.5V9H19v11zM10.5 20v-4h3v4"/>',
    "church": '<path d="M12 3v4M10.3 4.7h3.4M7 20v-8l5-4 5 4v8zM10.5 20v-3.5h3V20"/>',
    "crown": '<path d="M5 17l-1-9 4.5 4L12 6l3.5 6L20 8l-1 9z"/>',
    "bridge": '<path d="M3 15h18M5 15V8M19 15V8M5 9c3 3 11 3 14 0M8 15v-3M12 15v-2M16 15v-3"/>',
    "tower": '<path d="M8 20V9h8v11M7 9h10l-1-3H8zM10.5 20v-3h3v3M10 12h1M13 12h1"/>',
    "info": '<circle cx="12" cy="12" r="8"/><path d="M12 11v5M12 8h.01"/>',
    "book": '<path d="M4 6c3-1 5.5-1 8 1 2.5-2 5-2 8-1v12c-3-1-5.5-1-8 1-2.5-2-5-2-8-1zM12 7v12"/>',
    "image": '<rect x="4" y="5" width="16" height="14" rx="2"/><circle cx="9" cy="10" r="1.6"/><path d="M5 17l5-4.5 3.5 3 2.5-2 3 3"/>',
    "star": '<path d="M12 4.5l2.3 4.7 5.2.8-3.8 3.6.9 5.1L12 16.3l-4.6 2.4.9-5.1-3.8-3.6 5.2-.8z"/>',
    "pin": '<path d="M12 20s-6-5.6-6-10a6 6 0 0 1 12 0c0 4.4-6 10-6 10z"/><circle cx="12" cy="10" r="2.2"/>',
    "grid": '<rect x="4.5" y="4.5" width="6" height="6" rx="1"/><rect x="13.5" y="4.5" width="6" height="6" rx="1"/><rect x="4.5" y="13.5" width="6" height="6" rx="1"/><rect x="13.5" y="13.5" width="6" height="6" rx="1"/>',
    "cube": '<path d="M12 3.5l7.5 4.2v8.6L12 20.5l-7.5-4.2V7.7zM12 12l7.5-4.3M12 12L4.5 7.7M12 12v8.5"/>',
    "pano": '<ellipse cx="12" cy="12" rx="8" ry="4.5"/><path d="M12 7.5v9"/>',
    "film": '<rect x="4" y="5" width="16" height="14" rx="2"/><path d="M8 5v14M16 5v14M4 9.5h4M16 9.5h4M4 14.5h4M16 14.5h4"/>',
    "compare": '<rect x="4" y="5" width="7" height="14" rx="1.5"/><rect x="13" y="5" width="7" height="14" rx="1.5"/>',
    "sort": '<path d="M8 5v14M5 8l3-3 3 3M16 19V5M13 16l3 3 3-3"/>',
    "play": '<path d="M9 6.5v11l9-5.5z" fill="currentColor"/>',
    "up_arrow": '<path d="M12 19V6M7 11l5-5 5 5"/>',
    "right_arrow": '<path d="M5 12h13M13 7l5 5-5 5"/>',
    "crack": '<path d="M12 4l-2 5 3 2-3 4 2 5"/>',
    "q": '<path d="M9.5 9.5a2.5 2.5 0 1 1 3.5 2.3c-.6.3-1 .8-1 1.5v.7M12 17h.01"/>',
    "scaffold": '<path d="M6 20V5M18 20V5M6 9h12M6 14h12M6 9l12 5"/>',
}


def ic(name, size=20, sw=1.8, cls=""):
    return (f'<svg class="ic {cls}" width="{size}" height="{size}" viewBox="0 0 24 24" fill="none" stroke="currentColor" '
            f'stroke-width="{sw}" stroke-linecap="round" stroke-linejoin="round">{IC[name]}</svg>')


# category -> kit category colour (valores.md, Cores de categoria)
CAT = {"religious": "var(--cat7)", "military": "var(--cat5)", "royal_government": "var(--cat1)", "economic": "var(--cat6)",
       "residential": "var(--cat4)", "infrastructure": "var(--cat3)", "transport": "var(--cat8)", "culture": "var(--cat3)",
       "commercial": "var(--cat6)", "leisure": "var(--cat2)", "landscape": "var(--cat2)", "squares_landscape": "var(--cat2)",
       "public_space": "var(--cat2)", "monument": "var(--cat5)"}

CSS = r"""
@font-face{font-family:Fraunces;src:url(FONTS/Fraunces/Fraunces_72pt-SemiBold.ttf);font-weight:600}
@font-face{font-family:Fraunces;src:url(FONTS/Fraunces/Fraunces_144pt-Light.ttf);font-weight:300}
@font-face{font-family:Fraunces;src:url(FONTS/Fraunces/Fraunces_72pt-SemiBoldItalic.ttf);font-weight:600;font-style:italic}
@font-face{font-family:Atk;src:url(FONTS/AtkinsonHyperlegibleNext/AtkinsonHyperlegibleNext-Regular.ttf);font-weight:400}
@font-face{font-family:Atk;src:url(FONTS/AtkinsonHyperlegibleNext/AtkinsonHyperlegibleNext-Medium.ttf);font-weight:500}
@font-face{font-family:Atk;src:url(FONTS/AtkinsonHyperlegibleNext/AtkinsonHyperlegibleNext-Bold.ttf);font-weight:700}
*{box-sizing:border-box;margin:0;padding:0}
body{background:#e9e5dd;font-family:Atk,system-ui,sans-serif;padding:24px;display:flex;flex-wrap:wrap;gap:28px;align-items:flex-start}
.shot{display:inline-block;background:#f6f3ec;padding:10px 10px 12px;border-radius:14px}
.cap{font:700 12px/1.3 Atk;color:#3d362d;letter-spacing:.02em;margin:0 0 8px 4px;max-width:390px}
.cap b{color:#9b1c1c}
.cap .rec{display:inline-block;background:#1f7a3a;color:#fff;border-radius:4px;padding:1px 6px;margin-left:6px;font-size:10px;letter-spacing:.08em}
.phone{width:390px;height:844px;border-radius:34px;overflow:hidden;position:relative;box-shadow:0 0 0 6px #1d1a16,0 10px 30px rgba(0,0,0,.25)}
.phone.small{height:600px}
/* ---- looks (valores.md + decided mockups) ---- */
.look{--glass:rgba(244,240,232,.72);--solid:#f4f0e8;--ink:#1d1a16;--ink2:#4a4237;--ink3:#7a7064;--accent:#1E3A8A;--accentInk:#fff;
 --gold:#F2B544;--goldInk:#8a5a12;--state:#F0894A;--divider:rgba(61,54,45,.30);--rim:rgba(255,255,255,.9);--rimLow:rgba(20,17,13,.30);
 --shadow:0 0 0 .75px rgba(20,17,13,.14),0 14px 26px -12px rgba(20,17,13,.42);--shadow2:0 0 0 .75px rgba(20,17,13,.12),0 3px 6px -1px rgba(20,17,13,.30);
 --relief:inset 0 1.5px 0 rgba(255,255,255,.85),inset 0 -1.5px 0 rgba(20,17,13,.10);--sunk:inset 0 9px 12px -3px rgba(20,17,13,.30);
 --paper:#f3efe6;--hand:0;--line:1.5px;
 --cat1:#B25143;--cat2:#2F7B5D;--cat3:#3071B5;--cat4:#A85084;--cat5:#8F672E;--cat6:#6A742D;--cat7:#7760B6;--cat8:#347783;
 --about:#063533;--stories:#412A11;--media:#0E2E5C;--play:#5B1611;--visit:#0B351A;color:var(--ink)}
.look.pd{--glass:rgba(16,15,13,.78);--solid:#1b1916;--ink:#f3ede2;--ink2:#e6dfd3;--ink3:#b9b0a2;--accent:#efe3c8;--accentInk:#1d1a16;
 --divider:rgba(217,209,195,.30);--rim:rgba(255,255,255,.35);--rimLow:rgba(0,0,0,.6);--shadow:0 0 0 1px rgba(0,0,0,.45),0 14px 26px -10px rgba(0,0,0,.65);
 --shadow2:0 4px 8px -2px rgba(0,0,0,.75);--relief:inset 0 1.5px 0 rgba(255,255,255,.26),inset 0 -1.5px 0 rgba(0,0,0,.35);--sunk:inset 0 9px 12px -3px rgba(0,0,0,.9);
 --paper:#1f1c18;--about:#B9ECE7;--stories:#F1E1CC;--media:#CEE0F9;--play:#FACECA;--visit:#C3EACC}
.look.pll{--glass:rgba(255,250,240,.86);--solid:#fffaf0;--ink:#1b1446;--ink2:#2e2766;--ink3:#5b5690;--accent:#1b1446;--accentInk:#fff8ec;
 --rim:#1b1446;--hand:1;--line:2.2px;--shadow:0 3px 0 rgba(27,20,70,.18);--shadow2:0 2px 0 rgba(27,20,70,.18);--relief:none;--paper:#fff7ea;--divider:rgba(27,20,70,.35)}
.look.pld{--glass:rgba(38,52,140,.92);--solid:#26348c;--ink:#fff8ec;--ink2:#eeebfb;--ink3:#c9c6ee;--accent:#fff8ec;--accentInk:#1b1446;
 --rim:#fff8ec;--hand:1;--line:2.2px;--shadow:0 3px 0 rgba(0,0,0,.35);--shadow2:0 2px 0 rgba(0,0,0,.35);--relief:none;--paper:#1c2466;--divider:rgba(220,214,245,.35);
 --about:#CCF1EE;--stories:#F7ECDC;--media:#DDE9FB;--play:#FCDDD9;--visit:#D7F1DD}
/* ---- surfaces ---- */
.g{background:var(--glass);box-shadow:var(--relief),var(--shadow);border:1px solid var(--rim);}
.look.pll .g,.look.pld .g{border:var(--line) solid var(--rim);filter:url(#wob)}
.look.pll .g>*,.look.pld .g>*{filter:none}
.g2{background:var(--glass);box-shadow:var(--relief),var(--shadow2);border:1px solid var(--rim)}
.look.pll .g2,.look.pld .g2{border:1.6px solid var(--rim)}
.disc{width:44px;height:44px;border-radius:50%;display:flex;align-items:center;justify-content:center;color:var(--ink)}
/* ---- backgrounds ---- */
.room{position:absolute;inset:0;background:radial-gradient(120% 70% at 50% 45%,#d8d1c4 0%,#b9b0a1 70%,#9d9384 100%)}
.look.pd .room,.look.pld .room{background:radial-gradient(120% 70% at 50% 45%,#77705f 0%,#4d483e 70%,#35312a 100%)}
.wallband{position:absolute;left:0;width:390px;background-size:390px auto;background-repeat:no-repeat}
.band{position:absolute;left:0;width:390px}
.band.sky{background:linear-gradient(180deg,rgba(232,238,246,.0),rgba(232,238,246,.55));border-bottom:1px dashed rgba(29,26,22,.25)}
.band.river{background:linear-gradient(0deg,rgba(214,232,232,.0),rgba(214,232,232,.55));border-top:1px dashed rgba(29,26,22,.25)}
.bandlabel{position:absolute;right:8px;font:500 10px Atk;color:#3d362d;opacity:.75;letter-spacing:.04em}
/* ---- top chrome (dc-12) ---- */
.top{position:absolute;top:44px;left:12px;right:12px;display:flex;gap:8px;align-items:center;z-index:5}
.search{flex:1;height:48px;border-radius:24px;display:flex;align-items:center;gap:8px;padding:0 14px;font:400 16px Atk;color:var(--ink)}
.search .sp{flex:1}
.top .disc{width:46px;height:46px}
.live{position:absolute;top:-2px;right:-2px;width:13px;height:13px;border-radius:50%;background:#36b24a;border:2px solid #fff}
/* ---- nav bar ---- */
.nav{position:absolute;left:40px;right:40px;bottom:18px;height:64px;border-radius:22px;display:flex;align-items:center;justify-content:space-around;z-index:6;font:500 13px Atk}
.nav .it{display:flex;flex-direction:column;align-items:center;gap:2px;color:var(--ink)}
.nav .mid{width:52px;height:52px;border-radius:50%;background:var(--accent);color:var(--accentInk);display:flex;align-items:center;justify-content:center;box-shadow:0 0 0 3px rgba(255,255,255,.6),0 6px 14px rgba(0,0,0,.3)}
.look.pd .nav .mid,.look.pld .nav .mid,.look.pll .nav .mid{background:var(--gold);color:#1d1a16}
/* ---- wall marks (markers study: medallion 44 / chip 32 / dot 20) ---- */
.mk{position:absolute;transform:translate(-50%,-50%);z-index:3}
.chip{height:32px;border-radius:16px;display:inline-flex;align-items:center;gap:7px;padding:0 5px 0 11px;font:500 14px Atk;white-space:nowrap;color:var(--ink)}
.chip .cd{width:10px;height:10px;border-radius:50%;flex:none}
.chip .cv{font:700 11px Atk;padding:2px 6px;border-radius:9px;background:rgba(29,26,22,.08);color:var(--ink2)}
.look.pd .chip .cv,.look.pld .chip .cv{background:rgba(255,255,255,.12)}
.chip .go{width:22px;height:22px;border-radius:50%;background:var(--ink);color:var(--solid);display:flex;align-items:center;justify-content:center}
.medal{display:flex;flex-direction:column;align-items:center;gap:4px}
.medal .disc{background:var(--glass)}
.medal .nm{font:600 15px Fraunces;padding:2px 8px;border-radius:6px;background:var(--glass);white-space:nowrap}
.dot{width:20px;height:20px;border-radius:50%;display:flex;align-items:center;justify-content:center}
.dot i{width:9px;height:9px;border-radius:50%;display:block}
/* states */
.s-building .cd,.s-building .dot i{background:transparent!important;border:2px dashed var(--goldInk);width:12px;height:12px}
.s-damaged{}
.s-damaged .chip,.s-damaged.chip{box-shadow:var(--relief),var(--shadow),0 9px 14px -8px var(--state)}
.s-damaged .badge,.badge{position:absolute;top:-6px;right:-4px;width:16px;height:16px;border-radius:50%;background:var(--state);color:#fff;display:flex;align-items:center;justify-content:center;border:1.5px solid #fff}
.s-lost .chip{background:transparent;border:1.6px dashed var(--ink);box-shadow:none;color:var(--ink)}
.s-lost .chip{background:rgba(244,240,232,.66)}
.look.pd .s-lost .chip,.look.pld .s-lost .chip{background:rgba(0,0,0,.25)}
.s-lost .chip .nmw{font-style:italic;opacity:.85}
.s-ruin .chip{background:rgba(244,240,232,.66);border:1.6px solid var(--ink);border-right-style:dashed;border-bottom-style:dashed;box-shadow:none}
.s-unknown .dot{background:rgba(244,240,232,.45);border:1.6px dotted var(--ink2);color:var(--ink2);opacity:.85}
.s-later .chip .cd{background:transparent!important;border:2.5px solid var(--catc)}
.s-planned .chip{background:rgba(244,240,232,.4);border:1.6px dotted var(--ink);box-shadow:none}
.s-dim{opacity:.38}
.s-hl .chip{box-shadow:var(--relief),var(--shadow),0 0 0 2.5px var(--gold),0 0 12px 2px rgba(242,181,68,.55)}
/* ---- time pill on the wall (collapsed control) ---- */
.tpill{position:absolute;left:50%;transform:translateX(-50%);bottom:96px;height:44px;border-radius:22px;display:flex;align-items:center;gap:8px;padding:0 6px 0 14px;z-index:6;font:500 15px Atk;white-space:nowrap}
.tpill .yr{font:600 18px Fraunces}
.tpill .home{width:32px;height:32px;border-radius:50%;display:flex;align-items:center;justify-content:center;background:rgba(29,26,22,.07)}
.look.pd .tpill .home,.look.pld .tpill .home{background:rgba(255,255,255,.12)}
.counter{position:absolute;left:12px;right:12px;bottom:148px;text-align:center;z-index:6}
.counter span{display:inline-block;font:500 12.5px Atk;padding:5px 11px;border-radius:14px}
/* ---- dock: the time control (TsSheet dock) ---- */
.dock{position:absolute;left:8px;right:8px;bottom:92px;border-radius:26px;padding:8px 14px 12px;z-index:6}
.grab{width:38px;height:5px;border-radius:3px;background:var(--ink3);opacity:.5;margin:0 auto 8px}
.eyebrow{font:700 11.5px Atk;letter-spacing:.16em;color:var(--ink2);display:flex;align-items:center;gap:8px}
.eyebrow:before{content:"";width:22px;height:2px;background:currentColor;display:inline-block}
.dhead{display:flex;align-items:center;gap:8px}
.dhead .sp{flex:1}
.dhead .disc{width:36px;height:36px}
.key{height:30px;padding:0 10px;border-radius:9px;display:inline-flex;align-items:center;font:700 11px Atk;letter-spacing:.06em;white-space:nowrap;color:var(--ink);
 background:var(--glass);box-shadow:var(--relief),var(--shadow2);border:1px solid var(--rim)}
.look.pll .key,.look.pld .key{border:1.6px solid var(--rim)}
.key.on{background:var(--accent);color:var(--accentInk);border-color:var(--accent)}
.key.home{gap:5px}
.keys{display:flex;gap:6px;overflow:hidden;margin:10px -14px 2px;padding:3px 14px;-webkit-mask:linear-gradient(90deg,#000 85%,transparent)}
.now{font:600 23px/1.15 Fraunces;margin-top:6px}
.now small{font:400 14px Atk;color:var(--ink2);display:block;margin-top:2px}
.track{position:relative;height:58px;margin:8px 4px 0}
.track .ln{position:absolute;left:8px;right:8px;top:16px;height:2px;background:var(--divider)}
.track .span{position:absolute;top:13px;height:8px;border-radius:4px;background:var(--accent);opacity:.22}
.track .st{position:absolute;top:17px;transform:translate(-50%,-50%);width:16px;height:16px;border-radius:50%;background:var(--glass);box-shadow:var(--relief),var(--shadow2);border:1px solid var(--rim)}
.track .st.home{box-shadow:0 0 0 2.5px var(--gold),0 0 10px 2px rgba(242,181,68,.55)}
.track .st.wall{width:28px;height:28px;background:var(--gold);border:3px solid #fff;box-shadow:0 0 0 2px var(--goldInk),0 2px 6px rgba(0,0,0,.3)}
.track .st.on{width:28px;height:28px;background:var(--accent);border:3px solid var(--solid);box-shadow:0 0 0 2.5px var(--accent)}
.track .lb{position:absolute;top:34px;transform:translateX(-50%);font:500 12px Atk;color:var(--ink2);white-space:nowrap}
.track .lb.b{font-weight:700;color:var(--ink)}
.seg{display:inline-flex;border-radius:22px;padding:3px;gap:2px;font:600 15px Atk}
.seg span{padding:8px 16px;border-radius:18px;color:var(--ink2)}
.seg span.on{background:var(--solid);color:var(--ink);box-shadow:var(--relief),var(--shadow2);border:1px solid var(--rim)}
/* ---- pages over the wall (card, gallery, search) ---- */
.page{position:absolute;inset:0;background:var(--paper)}
.page .wallfaint{position:absolute;inset:0;background-size:cover;opacity:.18}
.tbar{position:absolute;top:40px;left:12px;right:12px;display:flex;align-items:center;gap:10px;z-index:5}
.tbar .ttl{flex:1;text-align:center;font:600 25px Fraunces;white-space:nowrap;overflow:hidden}
.tbar .disc{width:44px;height:44px}
.tiles{position:absolute;left:0;right:0;height:34px;background:
 radial-gradient(circle at 50% 0,var(--tc) 0 7px,transparent 8px) 0 0/34px 34px,
 radial-gradient(circle at 50% 100%,var(--tc) 0 7px,transparent 8px) 0 0/34px 34px,
 linear-gradient(90deg,transparent 15px,var(--tc) 15px 19px,transparent 19px) 0 0/34px 34px,
 linear-gradient(0deg,transparent 15px,var(--tc) 15px 19px,transparent 19px) 0 0/34px 34px,var(--tb);opacity:.9}
.body{position:absolute;left:20px;right:20px}
.sec{font:700 13px Atk;letter-spacing:.18em;display:flex;align-items:center;gap:12px}
.sec:before{content:"";width:28px;height:2.5px;background:currentColor}
.sub{font:700 12.5px Atk;letter-spacing:.14em;margin:18px 0 6px}
.fact{display:flex;justify-content:space-between;align-items:baseline;padding:10px 0;border-bottom:1.5px solid var(--divider)}
.fact .k{font:400 14.5px Atk;color:var(--ink2)}
.fact .v{font:600 19px Fraunces}
.axis{position:relative;height:74px;margin:6px 4px 0}
.axis .ln{position:absolute;left:0;right:0;top:20px;height:2px;background:var(--ink2);opacity:.75}
.axis .m{position:absolute;top:20px;transform:translate(-50%,-50%);width:12px;height:12px;border-radius:50%;background:var(--ink2);border:2px solid var(--paper)}
.axis .m.big{width:16px;height:16px}
.axis .m.dash{background:var(--paper);border:2px dashed var(--goldInk)}
.axis .m.st{background:var(--state)}
.axis .m.today{background:var(--accent)}
.axis .m.home{box-shadow:0 0 0 2.5px var(--gold),0 0 8px 2px rgba(242,181,68,.6)}
.axis .l{position:absolute;top:34px;transform:translateX(-50%);font:500 13px Atk;white-space:nowrap;color:var(--ink)}
.axis .l.u{top:-2px;font-size:11px;color:var(--ink3)}
.well{border-radius:18px;padding:16px;background:rgba(29,26,22,.04);box-shadow:var(--sunk)}
.look.pd .well{background:rgba(0,0,0,.25)}
.openrow{display:flex;align-items:center;justify-content:space-between;padding:12px 14px;border-radius:16px;font:600 15.5px Atk;margin-top:12px}
.cnav{position:absolute;left:12px;right:12px;bottom:14px;height:72px;border-radius:24px;display:flex;align-items:center;justify-content:space-around;z-index:6;font:500 12.5px Atk;background:var(--solid);box-shadow:var(--shadow);border:1px solid var(--rim)}
.cnav .it{display:flex;flex-direction:column;align-items:center;gap:2px}
.cnav .it.on{background:rgba(6,53,51,.12);padding:6px 10px;border-radius:16px}
.azu{width:50px;height:50px;border-radius:50%;background:radial-gradient(circle at 50% 35%,#fbe3c8 0 30%,#2d4a8a 31% 100%);box-shadow:0 0 0 3px var(--gold);position:relative}
.azu:after{content:"";position:absolute;left:8px;right:8px;top:4px;height:12px;border-radius:12px 12px 2px 2px;background:#1c2b57}
.chip2{height:34px;border-radius:17px;display:inline-flex;align-items:center;gap:6px;padding:0 12px;font:600 13.5px Atk;white-space:nowrap}
.chip2.on{background:var(--accent);color:var(--accentInk);border-color:var(--accent)}
.row{display:flex;gap:12px;align-items:center;padding:11px 0;border-bottom:1.5px solid var(--divider)}
.row .rd{width:12px;height:12px;border-radius:50%;flex:none}
.row .rn{font:600 16px Fraunces}
.row .rs{font:400 13px Atk;color:var(--ink2);margin-top:2px}
.row .ry{margin-left:auto;font:700 12px Atk;color:var(--ink2);text-align:right;white-space:nowrap}
.tag{display:inline-block;font:700 10.5px Atk;letter-spacing:.06em;padding:2px 7px;border-radius:8px;margin-left:6px;vertical-align:2px}
.tag.lost{border:1.4px dashed var(--ink2);color:var(--ink2)}
.tag.dmg{background:var(--state);color:#fff}
.tag.chk{background:rgba(242,181,68,.25);color:var(--goldInk)}
.tile{position:absolute;border-radius:16px;background-size:cover;background-position:center;overflow:hidden;box-shadow:var(--shadow2)}
.tile .lbl{position:absolute;left:10px;top:10px;font:600 13px Atk;background:var(--solid);color:var(--ink);padding:3px 9px;border-radius:9px}
.tile .yr{position:absolute;right:8px;bottom:8px;font:700 12px Atk;background:var(--solid);color:var(--ink);padding:2px 8px;border-radius:9px}
.ev{display:flex;gap:12px;padding:12px 0;border-bottom:1.5px solid var(--divider);align-items:flex-start}
.ev .ek{flex:none;width:62px;text-align:center}
.ev .et{font:600 16.5px Fraunces}
.ev .ed{font:400 13.5px/1.35 Atk;color:var(--ink2);margin-top:2px}
.ev .es{font:400 11.5px Atk;color:var(--ink3);margin-top:4px}
.ev .th{width:64px;height:52px;border-radius:10px;background-size:cover;background-position:center;flex:none;margin-left:auto}
.ev.wallnow{background:linear-gradient(90deg,rgba(242,181,68,.18),transparent);border-radius:12px;padding-left:6px}
.sheet{position:absolute;left:8px;right:8px;bottom:92px;border-radius:26px;padding:10px 18px 16px;z-index:6}
.btnrow{display:flex;gap:8px;margin-top:12px}
.btn{white-space:nowrap;height:42px;border-radius:21px;display:inline-flex;align-items:center;gap:7px;padding:0 14px;font:600 14.5px Atk}
.btn.cta{background:var(--glass);box-shadow:0 0 0 .75px rgba(20,17,13,.18),0 0 14px 1px rgba(242,181,68,.42);border:2px solid #F2B544}
.drawer{position:absolute;right:0;top:300px;width:34px;height:120px;border-radius:14px 0 0 14px;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:4px;z-index:4;font:700 10px Atk}
.legend{position:absolute;left:10px;right:10px;font:500 11px Atk;color:#3d362d}
.note{font:500 11px/1.35 Atk;color:#5a5146;background:rgba(255,255,255,.7);border-radius:8px;padding:6px 8px;position:absolute;z-index:9}
"""


def look_cls(look):
    return {"PL": "look", "PD": "look pd", "PlL": "look pll", "PlD": "look pld"}[look]


LOOK_NAME = {"PL": "Premium claro", "PD": "Premium escuro", "PlL": "Playful claro", "PlD": "Playful escuro"}


def top_chrome():
    return (f'<div class="top"><div class="search g">{ic("search")}<span class="sp">Search or ask</span>{ic("mic")}{ic("sliders")}</div>'
            f'<div class="disc g">{ic("gear")}</div><div class="disc g" style="position:relative">{ic("scan")}<span class="live"></span></div></div>')


def navbar():
    return (f'<div class="nav g"><div class="it">{ic("menu")}<span>Explore</span></div>'
            f'<div class="mid">{ic("spark", 26)}</div><div class="it">{ic("person")}<span>You</span></div></div>')


def shot(sid, cap, inner, look="PL", small=False):
    return (f'<section class="shot" id="{sid}"><div class="cap">{cap}</div>'
            f'<div class="phone {"small" if small else ""} {look_cls(look)}">{inner}</div></section>')


# ---------------------------------------------------------------- the wall stretches
ALF = dict(img="img/wall_alfama.jpg", x0=1900.0, x1=2035.0)
CITY = dict(img="img/wall_city.jpg", x0=750.0, x1=1000.0)


def wall(st, top):
    s = 390.0 / (st["x1"] - st["x0"])
    h = 114 * s
    return s, h, f'<div class="wallband" style="top:{top}px;height:{h:.0f}px;background-image:url({st["img"]})"></div>'


def pos(st, s, top, x, y):
    return (x - st["x0"]) * s, top + y * s


def chip(name, cat, value=None, state="", badge=False, go=True, side="c", extra=""):
    v = f'<span class="cv">{value}</span>' if value else ""
    b = f'<span class="badge">{ic("crack", 11, 2.4)}</span>' if badge else ""
    g = f'<span class="go">{ic("chev", 14, 2.6)}</span>' if go else ""
    return (f'<div class="chip g" style="--catc:{cat};position:relative">'
            f'<span class="cd" style="background:{cat}"></span><span class="nmw">{name}</span>{v}{g}{b}</div>')


def mark_at(x, y, html, state="", dx=0, dy=0):
    return f'<div class="mk {state}" style="left:{x+dx:.0f}px;top:{y+dy:.0f}px">{html}</div>'


def medal(name, icon, state="", badge=False):
    b = f'<span class="badge" style="top:-2px;right:-2px">{ic("crack", 11, 2.4)}</span>' if badge else ""
    return (f'<div class="medal"><div class="disc g" style="position:relative">{ic(icon, 22)}{b}</div>'
            f'<div class="nm">{name}</div></div>')


def dot(cat, q=False):
    inner = ic("q", 14, 2.2) if q else f'<i style="background:{cat}"></i>'
    return f'<div class="dot g2">{inner}</div>'


SVGDEF = ('<svg width="0" height="0" style="position:absolute"><filter id="wob"><feTurbulence type="fractalNoise" baseFrequency="0.035" '
          'numOctaves="2" seed="4"/><feDisplacementMap in="SourceGraphic" scale="2.2"/></filter></svg>')

# ---------------------------------------------------------------- S2: the wall at 4 years (Alfama stretch)
NAMES = {"castelo_de_sao_jorge": ("Castle Hill", "military"), "se_de_lisboa": ("Cathedral", "religious"),
         "sao_vicente_de_fora": ("São Vicente", "religious"), "conceicao_velha": ("Conceição Velha", "religious"),
         "limoeiro": ("Limoeiro", "royal_government"),
         "muralha_fernandina": ("Fernandine Wall", "military"), "terreiro_do_trigo": ("Terreiro do Trigo", "economic"),
         "city_teatro_romano": ("Roman Theatre", "culture")}
# where each label sits (dx, dy) so the chips never collide (the placement rule's job in the app)
OFF = {"castelo_de_sao_jorge": (0, 0), "se_de_lisboa": (-40, 0), "sao_vicente_de_fora": (-60, -36), "conceicao_velha": (-50, 0),
       "casa_dos_bicos": (0, 0), "limoeiro": (0, 0), "muralha_fernandina": (0, 0), "terreiro_do_trigo": (-40, 0),
       "city_teatro_romano": (45, 40), "city_cerca_moura": (0, 0)}


def year_view(year, look="PL", sid=None, cap=None):
    top = 200
    st = ALF
    s, h, wb = wall(st, top)
    year_s = str(year)
    marks = []
    for pid, (nm, cat) in NAMES.items():
        p = PLACES[pid]
        state = p["state_at"].get(year_s)
        if state is None:
            state = p["state_at"]["1756"] if year == 1756 else "standing"
        x, y = pos(st, s, top, p["position"]["x_cm"], p["position"]["y_cm"])
        dx, dy = OFF[pid]
        c = CAT[cat]
        if state == "not_yet":
            continue
        if state in ("unknown_before", "fate_unknown"):
            marks.append(mark_at(x, y, dot(c, q=True), "s-unknown"))
            continue
        if pid == "castelo_de_sao_jorge":
            marks.append(mark_at(x, y + 22, medal(nm, "castle", badge=(state == "damaged")), "s-damaged" if state == "damaged" else ""))
            continue
        if pid in ("muralha_fernandina", "limoeiro", "terreiro_do_trigo", "city_cerca_moura"):
            cls = "s-damaged" if state == "damaged" else ("s-building" if state == "under_construction" else "")
            b = f'<span class="badge" style="top:-5px;right:-5px;width:12px;height:12px"></span>' if state == "damaged" else ""
            marks.append(mark_at(x, y, f'<div style="position:relative">{dot(c)}{b}</div>', cls))
            continue
        if state == "standing":
            marks.append(mark_at(x, y, chip(nm, c), "", dx, dy))
        elif state == "under_construction":
            marks.append(mark_at(x, y, chip(nm, c, value="building"), "s-building", dx, dy))
        elif state == "damaged":
            marks.append(mark_at(x, y, chip(nm, c, badge=True), "s-damaged", dx, dy))
        elif state == "gone":
            lost = {"conceicao_velha": "−1755", "city_teatro_romano": "−400"}.get(pid, "lost")
            if pid == "city_teatro_romano":
                continue  # lost before the panel and buried: only in the «Lost places» lens
            marks.append(mark_at(x, y, chip(nm, c, value=lost), "s-lost", dx, dy))
        elif state == "ruin":
            marks.append(mark_at(x, y, chip(nm, c, value="ruin · museum"), "s-ruin", dx, dy))
    counts = {1300: "1300 · 14 standing · 131 with no start date", 1700: "c. 1700 · as painted · 165 places",
              1756: "1756 · 13 lost · 11 damaged", 2026: "Today · 99 standing · 7 lost · 103 to research"}[year]
    words = {1300: "Medieval Lisbon", 1700: "As painted", 1756: "After the earthquake", 2026: "Lisbon now"}[year]
    shown = "c. 1700" if year == 1700 else ("Today" if year == 2026 else str(year))
    home = "" if year == 1700 else f'<span class="home">{ic("home", 18)}</span>'
    inner = (f'<div class="room"></div>{wb}{"".join(marks)}{top_chrome()}'
             f'<div class="counter"><span class="g2">{counts}</span></div>'
             f'<div class="tpill g">{ic("clock", 18)}<span class="yr">{shown}</span><span>{words}</span>{home}<span class="home">{ic("up", 18)}</span></div>'
             f'{navbar()}')
    return shot(sid or f"wall_{year}_{look}", cap or f"MAQUETA · {LOOK_NAME[look]} · parede em {shown}", inner, look)


# ---------------------------------------------------------------- S1: the time control (recommended) in 4 looks
STOPS = [(1147, "1147"), (1500, "1500"), (1700, "c.1700"), (1755, "1755"), (1758, "1758"), (1910, "1910"), (1974, "1974"), (2026, "Today")]


def track(wall_year=1755, chosen_span=None, labels=None, home=1700):
    n = len(STOPS)
    w = 334.0
    out = ['<div class="track"><div class="ln"></div>']
    xs = {}
    for i, (y, lb) in enumerate(STOPS):
        x = 8 + i * (w - 16) / (n - 1)
        xs[y] = x
    if chosen_span:
        a, b = chosen_span
        out.append(f'<div class="span" style="left:{xs[a]-8:.0f}px;width:{xs[b]-xs[a]+16:.0f}px"></div>')
    for y, lb in STOPS:
        x = xs[y]
        cls = "st"
        if y == home:
            cls += " home"
        if y == wall_year:
            cls = "st wall"
        out.append(f'<div class="{cls}" style="left:{x:.0f}px"></div>')
        show = labels is None or y in labels
        if show:
            out.append(f'<div class="lb {"b" if y == wall_year else ""}" style="left:{x:.0f}px">{lb}</div>')
    out.append("</div>")
    return "".join(out)


ERAS_KEYS = ["All time", "Medieval", "Discoveries", "Baroque", "Pombaline", "Liberal", "20th c.", "Today"]


def time_dock(year_word="1756", sub="After the earthquake · 13 places lost", chosen="All time", wall_year=1755, span=None):
    keys = "".join(f'<span class="key {"on" if k == chosen else ""}">{k.upper()}</span>' for k in ERAS_KEYS)
    return (f'<div class="dock g"><div class="grab"></div>'
            f'<div class="dhead"><div class="eyebrow">THROUGH TIME</div><span class="sp"></span>'
            f'<span class="key home">{ic("home", 15)} C.1700</span><div class="disc g2">{ic("close", 18)}</div></div>'
            f'<div class="now">{year_word}<small>{sub}</small></div>'
            f'<div class="keys">{keys}</div>'
            f'{track(wall_year, span, labels={1147, 1700, 1755, 1910, 2026})}</div>')


def control_view(look):
    top = 150
    s, h, wb = wall(ALF, top)
    marks = []
    for pid in ("castelo_de_sao_jorge", "se_de_lisboa", "conceicao_velha", "sao_vicente_de_fora"):
        p = PLACES[pid]
        nm, cat = NAMES[pid]
        x, y = pos(ALF, s, top, p["position"]["x_cm"], p["position"]["y_cm"])
        dx, dy = OFF[pid]
        if pid == "castelo_de_sao_jorge":
            marks.append(mark_at(x, y + 22, medal(nm, "castle", badge=True), "s-damaged"))
        elif pid == "conceicao_velha":
            marks.append(mark_at(x, y, chip(nm, CAT[cat], value="−1755"), "s-lost", dx, dy))
        else:
            marks.append(mark_at(x, y, chip(nm, CAT[cat], badge=True), "s-damaged", dx, dy))
    inner = f'<div class="room"></div>{wb}{"".join(marks)}{top_chrome()}{time_dock()}{navbar()}'
    return shot(f"control_{look}", f"MAQUETA · {LOOK_NAME[look]} · controlo do tempo aberto, 1756" +
                ('<span class="rec">RECOMENDADO</span>' if look == "PL" else ""), inner, look)


def control_options():
    out = []
    top = 214
    s, h, wb = wall(ALF, top)
    base = f'<div class="room"></div>{wb}{top_chrome()}'
    # B: slider only
    b = (f'<div class="dock g"><div class="grab"></div><div class="dhead"><div class="eyebrow">THROUGH TIME</div><span class="sp"></span>'
         f'<div class="disc g2">{ic("close", 18)}</div></div><div class="now">1756</div>{track(1755, None, {1147, 1700, 2026})}</div>')
    out.append(shot("opt_B", "MAQUETA · Premium claro · Opção B · só a régua (sem eras)", base + b + navbar()))
    # C: year wheel in a pill
    c = (f'<div class="dock g" style="left:70px;right:70px;padding:10px"><div style="display:flex;align-items:center;gap:10px;justify-content:center">'
         f'{ic("clock", 22)}<div style="text-align:center;line-height:1.1"><div style="font:400 14px Atk;opacity:.45">1750</div>'
         f'<div style="font:600 30px Fraunces">1756</div><div style="font:400 14px Atk;opacity:.45">1758</div></div>'
         f'<span class="key home">{ic("home", 15)}</span></div></div>')
    out.append(shot("opt_C", "MAQUETA · Premium claro · Opção C · rolo de anos", base + c + navbar()))
    # D: big picture keys (Fun)
    tiles = [("Long ago", "img/tb_then_1694.jpg"), ("As painted", "img/tb_panel.jpg"), ("The big shake", "img/tb_niagara_1865.jpg"), ("Today", "img/tb_hero.jpg")]
    t = "".join(f'<div style="flex:1;text-align:center;font:600 12.5px Atk"><div style="height:62px;border-radius:14px;background:url({u}) center/cover;'
                f'{"box-shadow:0 0 0 3px var(--accent);" if i == 2 else ""}margin-bottom:5px"></div>{n}</div>' for i, (n, u) in enumerate(tiles))
    d = (f'<div class="dock g"><div class="grab"></div><div class="dhead"><div class="eyebrow">THROUGH TIME</div><span class="sp"></span>'
         f'<div class="disc g2">{ic("close", 18)}</div></div><div style="display:flex;gap:8px;margin-top:10px">{t}</div></div>')
    out.append(shot("opt_D", "MAQUETA · Premium claro · Opção D · teclas com imagem (perfil Fun)", base + d + navbar()))
    return out


# ---------------------------------------------------------------- marker states sheet (kit demo row)
def states_sheet(look):
    rows = [("Standing", chip("Lisbon Cathedral", "var(--cat7)"), ""),
            ("Building", chip("Lisbon Cathedral", "var(--cat7)", value="building"), "s-building"),
            ("Damaged", chip("Lisbon Cathedral", "var(--cat7)", badge=True), "s-damaged"),
            ("Ruin", chip("Carmo Convent", "var(--cat7)", value="ruin"), "s-ruin"),
            ("Lost", chip("Conceição Velha", "var(--cat7)", value="−1755"), "s-lost"),
            ("Later than the panel", chip("Santa Justa Lift", "var(--cat8)", value="1902"), "s-later"),
            ("Planned", chip("New Tagus crossing", "var(--cat8)", value="planned"), "s-planned"),
            ("No date (to research)", dot("var(--cat7)", q=True), "s-unknown"),
            ("Outside the chosen period", chip("São Roque", "var(--cat7)"), "s-dim"),
            ("Changes in this period", chip("Paço da Ribeira", "var(--cat1)"), "s-hl")]
    html = '<div class="room" style="background:url(img/wall_alfama.jpg) center/cover;filter:saturate(.9)"></div>'
    for i, (lb, h, cls) in enumerate(rows):
        y = 40 + i * 54
        html += (f'<div style="position:absolute;left:12px;top:{y}px;width:150px;font:700 12px Atk;color:#fff;text-shadow:0 1px 3px #000">{lb}</div>'
                 f'<div class="mk {cls}" style="left:270px;top:{y+8}px">{h}</div>')
    return shot(f"states_{look}", f"MAQUETA · {LOOK_NAME[look]} · estados do marcador através do tempo (kit)", html, look, small=True)


# ---------------------------------------------------------------- S3: gallery + search by period
def card_top(title, back=False):
    lead = ic("back", 22) if back else ic("close", 22)
    return (f'<div class="tbar"><div class="disc g">{lead}</div><div class="ttl">{title}</div>'
            f'<div class="disc g">{ic("down", 22)}</div></div>')


def card_nav(on="About"):
    items = [("About", "info", "var(--about)"), ("Stories", "book", "var(--stories)"), ("Media", "image", "var(--media)"),
             ("Games", "star", "var(--play)"), ("Visit", "pin", "var(--visit)")]
    h = '<div class="cnav"><div class="it"><div class="azu"></div><span>Guide</span></div>'
    for n, i, c in items:
        h += f'<div class="it {"on" if n == on else ""}" style="color:{c}">{ic(i, 22)}<span>{n}</span></div>'
    return h + "</div>"


def tiles_strip(top, tc="#3b5fa8", tb="#e9eef6"):
    return f'<div class="tiles" style="top:{top}px;--tc:{tc};--tb:{tb}"></div>'


def gallery_view():
    inner = (f'<div class="page"><div class="wallfaint" style="background-image:url(img/wall_belem.jpg)"></div></div>'
             f'{card_top("Belém Tower")}{tiles_strip(98)}'
             f'<div class="body" style="top:150px"><div class="sec" style="color:var(--media)">MEDIA</div>'
             f'<div style="display:flex;justify-content:space-between;align-items:center;margin-top:14px">'
             f'<div class="seg g2"><span class="on">Grid</span><span>Timeline</span></div>'
             f'<div class="chip2 g" style="height:46px;border-radius:23px;font-size:16px">All · 4 · 1807–1910 {ic("up", 18)}</div></div></div>')
    T = [("img/tb_then_1850.jpg", 20, 270, 350, 200, "Photo", "c. 1850"),
         ("img/tb_niagara_1865.jpg", 20, 478, 171, 150, "Engraving", "1865"),
         ("img/tb_then_1892.jpg", 199, 478, 171, 150, "Then & now", "1892"),
         ("img/tb_gameiro_1917.jpg", 20, 636, 350, 100, "Painting", "1907")]
    for u, x, y, w, h, lb, yr in T:
        inner += f'<div class="tile" style="left:{x}px;top:{y}px;width:{w}px;height:{h}px;background-image:url({u})"><span class="lbl">{lb}</span><span class="yr">{yr}</span></div>'
    inner += card_nav("Media")
    return shot("gallery_period", "MAQUETA · Premium claro · galeria da Torre filtrada: Liberal 1807–1910", inner)


def filters_view():
    kinds = [("All", "grid"), ("3D", "cube"), ("360°", "pano"), ("Then & now", "compare"), ("Photos", "image")]
    kh = "".join(f'<div style="display:flex;flex-direction:column;align-items:center;gap:4px;font:600 12px Atk;'
                 f'{"color:var(--accent)" if n == "All" else ""}"><div class="disc g2" style="width:42px;height:42px;'
                 f'{"box-shadow:0 0 0 2.5px var(--accent)" if n == "All" else ""}">{ic(i, 20)}</div>{n}</div>' for n, i in kinds)
    keys = "".join(f'<span class="key {"on" if k == "Liberal" else ""}">{k.upper()}</span>' for k in ERAS_KEYS[1:])
    panel = (f'<div class="g" style="position:absolute;left:12px;right:12px;top:200px;border-radius:24px;padding:14px;z-index:5">'
             f'<div class="eyebrow" style="color:var(--media)">MEDIA</div>'
             f'<div style="display:flex;justify-content:space-between;align-items:center;margin:12px 0">'
             f'<div class="seg g2"><span class="on">Grid</span><span>Timeline</span></div>'
             f'<div class="chip2 g" style="height:44px;border-radius:22px;font-size:15.5px;border:2px solid var(--accent)">All · 4 · 1807–1910 {ic("down", 18)}</div></div>'
             f'<div style="display:flex;justify-content:space-between;padding:0 4px">{kh}</div>'
             f'<div class="well" style="margin-top:12px;padding:10px 12px"><div class="keys" style="margin:0 -12px;padding:3px 12px">{keys}</div>'
             f'{track(1755, (1758, 1910), {1147, 1700, 1755, 1910, 2026})}'
             f'<div style="font:500 12px Atk;color:var(--ink2);margin-top:-6px">{ic("clock", 14)} The wall is in 1755 · gold</div></div>'
             f'<div style="display:flex;justify-content:space-between;align-items:center;margin-top:12px">'
             f'<div class="chip2 g2">{ic("sort", 16)} Oldest first</div><span style="font:500 13px Atk;color:var(--ink2)">4 shown</span></div></div>')
    inner = (f'<div class="page"><div class="wallfaint" style="background-image:url(img/wall_belem.jpg)"></div></div>'
             f'{card_top("Belém Tower")}{tiles_strip(98)}{panel}{card_nav("Media")}')
    return shot("gallery_filters", "MAQUETA · Premium claro · filtros abertos: período escolhido (acento) ≠ ano da parede (dourado)", inner)


def search_view():
    rows = [("Igreja de Santa Catarina", "var(--cat7)", "built 1557", '<span class="tag lost">LOST 1755</span>'),
            ("Convento de São Francisco", "var(--cat7)", "founded 1217", '<span class="tag lost">LOST 1755</span>'),
            ("Convento da Trindade", "var(--cat7)", "founded 1218", '<span class="tag lost">LOST 1755</span>'),
            ("São Roque", "var(--cat7)", "built 1555–1573", ""),
            ("São Vicente de Fora", "var(--cat7)", "rebuilt 1582", '<span class="tag dmg">1755</span>'),
            ("Lisbon Cathedral", "var(--cat7)", "from 1147", '<span class="tag dmg">1755</span>'),
            ("Ermida das Necessidades", "var(--cat7)", "built 1604", '<span class="tag lost">LOST 1745</span>')]
    rh = "".join(f'<div class="row"><span class="rd" style="background:{c}"></span><div><div class="rn">{n}{t}</div>'
                 f'<div class="rs">{s}</div></div><span class="ry">{ic("chev", 16)}</span></div>' for n, c, s, t in rows)
    inner = (f'<div class="page"><div class="wallfaint" style="background-image:url(img/wall_alfama.jpg)"></div></div>'
             f'<div class="tbar" style="top:44px"><div class="disc g">{ic("back", 22)}</div>'
             f'<div class="search g" style="height:48px">{ic("search")}<span class="sp">churches</span>{ic("close", 18)}</div></div>'
             f'<div class="body" style="top:108px;left:12px;right:0;display:flex;gap:6px;overflow:hidden">'
             f'<span class="chip2 g on">{ic("clock", 15)} Baroque 1640–1755 {ic("close", 14)}</span>'
             f'<span class="chip2 g">Religious</span><span class="chip2 g">{ic("sort", 15)} Oldest</span><span class="chip2 g">Lost</span></div>'
             f'<div class="body" style="top:160px"><div style="font:500 13px Atk;color:var(--ink2)">7 places stood in 1640–1755 · oldest first</div>{rh}</div>'
             f'{navbar()}')
    return shot("search_period", "MAQUETA · Premium claro · Pesquisa: faceta de período + ordem por data", inner)


# ---------------------------------------------------------------- S4: the card «Its life» (Torre de Belém)
def card_about():
    marks = [(0, "m dash", "1514", "building"), (6, "m big", "", ""), (14, "m", "", ""), (40, "m home", "", "panel"),
             (52, "m st big", "1755", ""), (74, "m", "", ""), (90, "m", "", ""), (100, "m today big", "today", "")]
    ax = '<div class="axis"><div class="ln"></div>'
    for p, cls, lb, up in marks:
        ax += f'<div class="{cls}" style="left:{p}%"></div>'
        if lb:
            ax += f'<div class="l" style="left:{p}%">{lb}</div>'
        if up:
            ax += f'<div class="l u" style="left:{p}%">{up}</div>'
    ax += "</div>"
    inner = (f'<div class="page"><div class="wallfaint" style="background-image:url(img/wall_belem.jpg)"></div></div>'
             f'{card_top("Belém Tower")}'
             f'<div style="position:absolute;top:96px;left:0;right:0;text-align:center;z-index:5">'
             f'<span class="chip2 g" style="height:32px">{ic("clock", 15)} In 1755 {ic("close", 14)}</span></div>'
             f'{tiles_strip(138, "#a8772f", "#f3e6cf")}'
             f'<div class="body" style="top:190px"><div class="sec" style="color:var(--stories)">ABOUT</div>'
             f'<div class="sub" style="color:var(--goldInk)">QUICK FACTS</div>'
             f'<div class="fact"><span class="k">Built</span><span class="v">1514–1520</span></div>'
             f'<div class="fact"><span class="k">Height</span><span class="v">About 30 m</span></div>'
             f'<div class="fact"><span class="k">World Heritage</span><span class="v">1983</span></div>'
             f'<div class="sub">ITS LIFE</div>{ax}'
             f'<div class="openrow g2">Its life · 13 moments {ic("chev", 18)}</div>'
             f'<div class="well" style="margin-top:14px"><div class="sub" style="margin:0 0 6px;color:var(--goldInk)">DID YOU KNOW?</div>'
             f'<div style="font:600 18px/1.3 Fraunces">A stone rhinoceros hides on the tower: the one the king got from India in 1515.</div></div>'
             f'</div>{card_nav("About")}')
    return shot("card_about", "MAQUETA · Premium claro · cartão da Torre, About › «Its life» (relógio em 1755)", inner)


TL_EVENTS = [(1514, "Building starts", "Francisco de Arruda draws it; Boitaca runs the works.", "Wikipédia (pt)", "img/tb_gameiro_1917.jpg", ""),
             (1520, "The tower is ready", "A first governor is named the next year.", "Wikipédia (pt)", "", "check"),
             (1580, "A prison", "Under the Philips its stores become cells.", "Wikipédia (pt)", "img/tb_casemate.jpg", ""),
             (1694, "In the middle of the river", "A Dutch print shows it alone on the water.", "Rijksmuseum · CC0", "img/tb_then_1694.jpg", ""),
             (1700, "On this wall", "The Grande Panorama paints it, c. 1700.", "MNAz", "img/tb_panel.jpg", ""),
             (1755, "It stands", "The barracks fall; the tower stays up.", "project kit · to check", "", "check"),
             (1865, "Firing on the Niagara", "Its guns fire on American ships.", "print 1865 · to check", "img/tb_niagara_1865.jpg", "check"),
             (1892, "A lighthouse on top", "A lantern on the bastion.", "photo 1892", "img/tb_then_1892.jpg", "")]


def card_life():
    ev = ""
    for y, t, d, src, th, chk in TL_EVENTS:
        tag = '<span class="tag chk">TO CHECK</span>' if chk else ""
        thumb = f'<div class="th" style="background-image:url({th})"></div>' if th else ""
        key_cls = "key on" if y == 1755 else "key"
        key_style = "background:var(--gold);color:#1d1a16;border-color:var(--goldInk)" if y == 1755 else ""
        ev += (f'<div class="ev {"wallnow" if y == 1755 else ""}"><div class="ek"><span class="{key_cls}" style="{key_style}">{y}</span>'
               f'{"<div style=&quot;font:700 9.5px Atk;margin-top:4px;color:var(--goldInk)&quot;>ON THE WALL</div>" if y == 1755 else ""}</div>'
               f'<div style="flex:1"><div class="et">{t}{tag}</div><div class="ed">{d}</div><div class="es">{src}</div></div>{thumb}</div>')
    ev = ev.replace("&quot;", '"')
    inner = (f'<div class="page"></div>{card_top("Its life", back=True)}'
             f'<div class="body" style="top:100px;left:16px;right:16px"><div style="font:500 13px Atk;color:var(--ink2);margin-bottom:4px">'
             f'Belém Tower · 1514 – today · tap a year to move the wall</div>{ev}</div>{card_nav("About")}')
    return shot("card_life", "MAQUETA · Premium claro · «Its life» aberto (TsTimeline, eventos datados)", inner)


# ---------------------------------------------------------------- S5: a place today that is not on the panel
SKYS = [("city_aqueduto_das_aguas_livres", "Águas Livres Aqueduct", "1748", (-30, 0)),
        ("city_amoreiras", "Amoreiras", "1985", (40, 22)),
        ("city_universidade_de_lisboa", "University", "1911", (30, -26))]
RIVER = [("city_ponte_25_de_abril", "25 de Abril Bridge", "1966", (95, -6)), ("city_cristo_rei", "Cristo Rei", "1959", (10, 26))]
WALLC = [("city_basilica_da_estrela", "Estrela Basilica", "1790", (30, -30)), ("city_mnaa", "Ancient Art Museum", "1884", (10, 0))]


def city_view(open_place=False):
    top = 230 if open_place else 300
    st = CITY
    s, h, wb = wall(st, top)
    sky_h = 150
    river_h = 96
    html = (f'<div class="room"></div><div class="band sky" style="top:{top-sky_h}px;height:{sky_h}px"><span class="bandlabel" style="top:6px">'
            f'BEYOND THE PANEL · NORTH</span></div>{wb}<div class="band river" style="top:{top+h:.0f}px;height:{river_h}px">'
            f'<span class="bandlabel" style="bottom:6px">RIVER · SOUTH BANK</span></div>')
    for pid, nm, yr, (dx, dy) in SKYS + RIVER + WALLC:
        p = PLACES[pid]
        x, y = pos(st, s, top, p["position"]["x_cm"], p["position"]["y_cm"])
        if p["position"]["band"] == "sky":
            y = top - sky_h * min(1, (-p["position"]["y_cm"]) / 28.0) + 4
        if p["position"]["band"] == "river":
            y = top + h + (p["position"]["y_cm"] - 114) * 3.2
        cls = "s-later"
        if open_place and pid != "city_ponte_25_de_abril":
            cls += " s-dim"
        if open_place and pid == "city_ponte_25_de_abril":
            cls += " s-hl"
        html += mark_at(x, y, chip(nm, CAT[p["category"]], value=yr), cls, dx, dy)
    # dots: wall places that still stand
    for pid in ("convento_de_sao_joao_de_deus", "convento_das_trinas_do_mocambo", "convento_das_bernardas"):
        p = PLACES[pid]
        x, y = pos(st, s, top, p["position"]["x_cm"], p["position"]["y_cm"])
        html += mark_at(x, y, dot(CAT[p["category"]]), "s-dim" if open_place else "")
    p = PLACES["ermida_de_nossa_senhora_das_necessidades"]
    x, y = pos(st, s, top, p["position"]["x_cm"], p["position"]["y_cm"])
    html += mark_at(x, y, chip("Necessidades", CAT["religious"], value="−1745", go=False), "s-lost" + (" s-dim" if open_place else ""), 0, -22)
    html += (f'<div class="drawer g2" style="top:{top+20}px">{ic("right_arrow", 16)}<span>5</span></div>')
    html += top_chrome()
    if open_place:
        html += (f'<div class="sheet g"><div class="grab"></div><div class="eyebrow" style="color:var(--visit)">NOT ON THE PANEL</div>'
                 f'<div style="font:600 25px Fraunces;margin-top:6px">25 de Abril Bridge</div>'
                 f'<div style="font:400 14.5px/1.4 Atk;color:var(--ink2);margin-top:4px">Opened in 1966, 266 years after the panel. '
                 f'In c. 1700 this was open river, just west of the painted Alcântara bridge.</div>'
                 f'<div class="axis" style="height:56px"><div class="ln"></div><div class="m home" style="left:0%"></div>'
                 f'<div class="l" style="left:6%">c. 1700</div><div class="m dash" style="left:60%"></div>'
                 f'<div class="m big" style="left:68%"></div><div class="l" style="left:68%">1966</div><div class="m" style="left:76%"></div>'
                 f'<div class="m today big" style="left:100%"></div><div class="l" style="left:94%">today</div></div>'
                 f'<div class="btnrow"><span class="btn cta">{ic("clock", 18)} 1966</span><span class="btn g2">{ic("info", 18)} About</span>'
                 f'<span class="btn g2">{ic("image", 18)} Media</span></div></div>')
        html += navbar()
        return shot("city_open", "MAQUETA · Premium claro · hoje: tocar num lugar que não está no painel", html)
    html += (f'<div class="tpill g">{ic("clock", 18)}<span class="yr">Today</span><span>The city beyond the panel</span>'
             f'<span class="home">{ic("home", 18)}</span><span class="home">{ic("up", 18)}</span></div>')
    html += navbar()
    return shot("city_today", "MAQUETA · Premium claro · hoje: o que não está no painel (faixas céu e rio)", html)


def planned_view():
    top = 300
    st = CITY
    s, h, wb = wall(st, top)
    html = (f'<div class="room"></div>{wb}<div class="band river" style="top:{top+h:.0f}px;height:96px"></div>')
    p = PLACES["city_ponte_25_de_abril"]
    x, _ = pos(st, s, top, p["position"]["x_cm"], 0)
    html += mark_at(x, top + h + 26, chip("25 de Abril Bridge", CAT["transport"], value="1966"), "s-later", 95, 0)
    html += mark_at(250, top + h + 70, chip("New Tagus crossing", CAT["transport"], value="2030s"), "s-planned", 0, 0)
    html += top_chrome()
    html += (f'<div class="dock g"><div class="grab"></div><div class="dhead"><div class="eyebrow">THROUGH TIME</div><span class="sp"></span>'
             f'<span class="key home">{ic("home", 15)} C.1700</span><div class="disc g2">{ic("close", 18)}</div></div>'
             f'<div class="now">Soon<small>Planned · dates may change</small></div>'
             f'<div class="track"><div class="ln"></div>'
             f'<div class="st home" style="left:8px"></div><div class="lb" style="left:8px">c.1700</div>'
             f'<div class="st" style="left:180px"></div><div class="lb" style="left:180px">1966</div>'
             f'<div class="st" style="left:262px"></div><div class="lb" style="left:262px">Today</div>'
             f'<div class="st wall" style="left:326px;border-style:dashed"></div><div class="lb b" style="left:320px">Soon</div></div></div>')
    html += navbar()
    return shot("planned", "MAQUETA · Premium claro · «Soon»: um lugar planeado (exemplo, data a verificar)", html)


# ---------------------------------------------------------------- display options: places that do not exist in the chosen year
def absent_option(sid, cap, year, mode):
    top = 110
    s, h, wb = wall(ALF, top)
    html = f'<div class="room"></div>{wb}'
    for pid in ("castelo_de_sao_jorge", "se_de_lisboa", "sao_vicente_de_fora", "conceicao_velha", "terreiro_do_trigo"):
        p = PLACES[pid]
        nm, cat = NAMES[pid]
        c = CAT[cat]
        x, y = pos(ALF, s, top, p["position"]["x_cm"], p["position"]["y_cm"])
        dx, dy = OFF[pid]
        if pid == "castelo_de_sao_jorge":
            html += mark_at(x, y + 22, medal(nm, "castle"))
            continue
        if year == 1300 and pid == "conceicao_velha":
            if mode == "hide":
                continue
            html += mark_at(x, y, chip(nm, c, value="1500", go=False), "s-planned s-dim", dx, dy)
            continue
        if year == 1756 and pid == "conceicao_velha":
            if mode == "fade":
                html += mark_at(x, y, chip(nm, c), "s-dim", dx, dy)
            elif mode == "outline":
                html += mark_at(x, y, chip(nm, c, value="−1755"), "s-lost", dx, dy)
            elif mode == "ruin":
                html += mark_at(x, y, chip(nm, c, value="ruin"), "s-ruin", dx, dy)
            elif mode == "hide":
                pass
            continue
        html += mark_at(x, y, chip(nm, c), "", dx, dy)
    yr = {1300: "1300", 1756: "1756"}[year]
    html += f'<div class="tpill g" style="bottom:20px">{ic("clock", 18)}<span class="yr">{yr}</span><span class="home">{ic("home", 18)}</span></div>'
    return f'<section class="shot" id="{sid}"><div class="cap">{cap}</div><div class="phone {look_cls("PL")}" style="height:440px">{html}</div></section>'


def absent_options():
    return [absent_option("absent_N1", 'MAQUETA · Premium claro · ainda não construído (1300, Conceição Velha 1500) · N1 escondido<span class="rec">RECOMENDADO</span>', 1300, "hide"),
            absent_option("absent_N2", "MAQUETA · Premium claro · ainda não construído · N2 fantasma «futuro» (pontilhado + ano)", 1300, "ghost"),
            absent_option("absent_G1", "MAQUETA · Premium claro · já perdido (1756, Conceição Velha) · G1 meio transparente", 1756, "fade"),
            absent_option("absent_G2", 'MAQUETA · Premium claro · já perdido · G2 contorno de destruído + «−1755»<span class="rec">RECOMENDADO</span>', 1756, "outline"),
            absent_option("absent_G3", "MAQUETA · Premium claro · já perdido · G3 ruína para todos (só serve aos que são ruína)", 1756, "ruin"),
            absent_option("absent_G4", "MAQUETA · Premium claro · já perdido · G4 escondido", 1756, "hide")]


def main():
    shots = []
    for lk in ("PL", "PD", "PlL", "PlD"):
        shots.append(control_view(lk))
    shots += control_options()
    shots += absent_options()
    for lk in ("PL", "PD", "PlL", "PlD"):
        shots.append(states_sheet(lk))
    for y in (1300, 1700, 1756, 2026):
        shots.append(year_view(y))
    shots += [gallery_view(), filters_view(), search_view(), card_about(), card_life(), city_view(), city_view(True), planned_view()]
    html = (f'<!DOCTYPE html><html lang="pt"><head><meta charset="utf-8"><title>Tempo · ecrãs das maquetas</title>'
            f'<style>{CSS.replace("FONTS/", FONTS)}</style></head><body>{SVGDEF}{"".join(shots)}</body></html>')
    out = os.path.join(HERE, "screens.html")
    open(out, "w", encoding="utf8").write(html)
    print("wrote", out)
    if "--no-print" in sys.argv:
        return
    from playwright.sync_api import sync_playwright
    with sync_playwright() as pw:
        br = pw.chromium.launch()
        pg = br.new_page(viewport={"width": 1800, "height": 1200}, device_scale_factor=2)
        pg.goto("file:///" + out.replace("\\", "/"))
        pg.wait_for_timeout(800)
        for el in pg.query_selector_all("section.shot"):
            sid = el.get_attribute("id")
            el.screenshot(path=os.path.join(HERE, "prints", sid + ".jpg"), type="jpeg", quality=82)
        br.close()
    print("prints:", len(os.listdir(os.path.join(HERE, "prints"))))


if __name__ == "__main__":
    main()
