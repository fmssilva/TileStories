# shared helpers for the ontology scripts (paths, safe ids, looks, subdomain heuristics)
import hashlib, json, os, re

OUT = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.normpath(os.path.join(OUT, "..", "..", "..", ".."))          # repo root (TileStories/)
ASSETS = os.path.join(ROOT, "TileStories", "Assets")
COMPONENTS = os.path.join(ASSETS, "Framework", "Services", "Runtime", "Ui", "Components")
THEME_USS = os.path.join(ASSETS, "Framework", "Services", "Runtime", "Ui", "Theme", "Generated", "Theme.default.uss")
GALLERY = os.path.join(ASSETS, "Framework", "Services", "Dev", "ComponentGallery")
MOCKS = os.path.join(ROOT, "proj_guides", "_4.2_TileStories_Lab", "design_review", "at1")
JSON_PATH = os.path.join(OUT, "ontology.json")
LOOKS = ["pl", "pd", "yl", "yd"]
LOOK_NAMES = {"pl": "Premium light", "pd": "Premium dark", "yl": "Playful light", "yd": "Playful dark"}
LOOK_CLASSES = {"pl": ".ts-style-glass.ts-mode-light", "pd": ".ts-style-glass.ts-mode-dark",
                "yl": ".ts-style-balloons.ts-mode-light", "yd": ".ts-style-balloons.ts-mode-dark"}

SUBDOMAINS = ["surfaces+tokens", "buttons/discs/chips/CTA", "bars", "controls/fields/choice/progress",
              "notices/badges/media/timeline", "guide/talk/recorder/balloons/ontap"]
S_SURF, S_BTN, S_BARS, S_CTRL, S_NOTE, S_GUIDE = SUBDOMAINS

# Subdomain heuristics (documented in ontology_code.py's header): the lower-cased name (no Ts/ts- prefix) is tested against the
# keyword rules in this order, first hit wins; then the folder default; then surfaces+tokens.
NAME_RULES = [
    (S_BARS,  r"navbar|topbar|itembar|subrow|period|commandrow|cmdrow|command|timeline|chevron|panelbar|pointer"),
    (S_NOTE,  r"statusrow|statusdot|status|badge|notice|recon|countdown|emptystate|empty|illustration|media|compare|picture|masked|stamp|tile|mini|transport|toast|banner|skeleton"),
    (S_BTN,   r"button|btn|ibtn|chip|avatar|cta|halo|pressable|disc|icon"),
    (S_CTRL,  r"segmented|seg|switch|slider|field|choice|progress|dots|list|divider|openrow|open-row|input|toggle|track|knob|well|row"),
    (S_GUIDE, r"balloon|bubble|voice|recorder|readalong|read-along|talk|edge|pointmarker|marker|demo|show|ontap|guide|ask|comet"),
    (S_SURF,  r"glass|mat|frame|surface|panel|sheet|volume|light|glint|text|type|screen|scroll|backdrop|dialog|fade|grabber|hills|veil|material|loader|spinner|mark|tiles"),
]
FOLDER_DEFAULT = {"Balloon": S_GUIDE, "Buttons": S_BTN, "Chips": S_BTN, "Controls": S_CTRL, "Edge": S_GUIDE, "Fields": S_CTRL,
                  "Icons": S_BTN, "Lists": S_CTRL, "Media": S_NOTE, "Messages": S_NOTE, "Mini": S_NOTE, "Nav": S_BARS,
                  "Page": S_BARS, "Show": S_GUIDE, "Surfaces": S_SURF, "Talk": S_GUIDE, "Timeline": S_BARS, "Type": S_SURF}
# token family (first word after --ts-) -> subdomain; everything else = surfaces+tokens
TOKEN_RULES = [
    (S_BARS,  r"navbar|topbar|itembar|subrow|period|cmd|chevron|command"),
    (S_BTN,   r"btn|button|ibtn|chip|cta|avatar|control|halo|disc"),
    (S_CTRL,  r"track|knob|well|chosen|seg|switch|slider|field|progress|toggle|list|row"),
    (S_NOTE,  r"notice|badge|status|media|tile|stamp|toast|compare|recon|empty"),
    (S_GUIDE, r"balloon|edge|demo|comet|live|ask|voice|wave|talk|guide|read|mic|mini|show|ontap|bubble"),
]

def subdomain(name, folder=None):
    n = re.sub(r"^(ts-?|--ts-)", "", name.lower())
    for sd, rx in NAME_RULES:
        if re.search(rx, n): return sd
    return FOLDER_DEFAULT.get(folder, S_SURF)

def token_subdomain(word):
    for sd, rx in TOKEN_RULES:
        if re.search(rx, word): return sd
    return S_SURF

def safe_id(i):
    return re.sub(r"[^A-Za-z0-9._-]+", "_", i).strip("_")

def load():
    return json.load(open(JSON_PATH, encoding="utf-8")) if os.path.exists(JSON_PATH) else {}

def save_part(part, data):
    d = load(); d[part] = data
    json.dump(d, open(JSON_PATH, "w", encoding="utf-8"), indent=1, ensure_ascii=False, sort_keys=False)

def rel(p):
    return os.path.relpath(p, ROOT).replace("\\", "/")
