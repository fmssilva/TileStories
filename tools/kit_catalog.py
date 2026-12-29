#!/usr/bin/env python3
"""Kit catalogue: writes proj_guides/domains/app-tab/kit.md from the App tab's code, the one list an agent reads before building a page.

python tools/kit_catalog.py           write kit.md
python tools/kit_catalog.py --check   exit 1 when kit.md is not what the code gives (round_check runs it)

Per part (a UI class or Ts* class under Services/Runtime/Ui, or a page skeleton): its level, class, block, file, one-line purpose
(its header comment), options (UXML attributes and public string lists such as forms or kinds), the demo pages that build it
(Services/Dev/ComponentGallery). Levels: L5 page skeletons (SKELETONS), then the owner lists of KitUseGuardSpec.cs (L4 ComponentOwners,
L3 ElementOwners, L1 FaceOwners, L2 LineOwners), else a "Level N" in its header, else its folder (marked *), else "-" (a kit helper).
USS blocks no class owns are listed per sheet. The «Labels by opt-in» section is kept by hand: the script copies it from kit.md.
--check also fails when a shipped file opts a button into its words (`Named = true`) and the labels table does not name that file's class
(U-KIT-CLEAN row 9: a button carries no label by default; a label is an essential case listed here).
--check also fails when a level-5 skeleton does not compose PathPage (the app's path, Back, «as you left it») and is not on
SKELETONS_WITHOUT_PATH with the round that gives it one (U-KIT-GUARD2), or is on that list but composes it now (the list only shrinks).
"""
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
sys.path.insert(0, str(ROOT / "tools"))
import kit_lint  # noqa: E402

PROJECT = ROOT / "TileStories"
UI_DIR = PROJECT / "Assets/Framework/Services/Runtime/Ui"
GALLERY = PROJECT / "Assets/Framework/Services/Dev/ComponentGallery"
KIT_MD = ROOT / "proj_guides/domains/app-tab/kit.md"
UI_BASES = {"VisualElement", "Button", "Label", "Toggle", "ScrollView", "TextField", "Image", "BindableElement"}
# L5: the page skeletons a page is built on (a page = a skeleton + kit parts + data)
SKELETONS = {"TsScreen", "PageView", "TsScrollPage", "PathPage", "TsItemPage"}
# the skeletons that do not compose PathPage yet: skeleton -> the round that gives it one (U-KIT-AUDIT2 finding 1); shrink only
SKELETONS_WITHOUT_PATH = {}
COMPOSES_PATH = re.compile(r"\bnew\s+PathPage\b|:\s*PathPage\b|\bPathPage\s+\w+\s*[{;=]")
ROUND_ID = re.compile(r"^U-[A-Z0-9]+(?:-[A-Z0-9]+)*$")
# a part no guard list and no "Level N" header places: its folder's level (marked * in kit.md)
FOLDER_LEVELS = {"Surfaces": 1, "Glass": 1, "Light": 1, "Type": 2, "Buttons": 3, "Chips": 3, "Controls": 3, "Fields": 3, "Icons": 3,
                 "Page": 4, "Nav": 4, "Media": 4, "Mini": 4, "Talk": 4, "Messages": 4, "Lists": 4, "Timeline": 4, "Balloon": 4,
                 "Edge": 4, "Show": 4, "Packs": 4, "Path": 4, "Comet": 4, "Celebrate": 4}
# classes every sheet styles but no part owns: the root, the looks, the formats, the shared children
SHARED_BLOCKS = re.compile(r"^ts-(?:app|frame|icon|ring|live|fmt-.*|opt-.*|(?:style|mode|motion|theme|sun|accent|roundness|density|edges|shadows|focus|depth|voice|motif|buttons|wobble)-.*)$")
HAND_START, HAND_END = "<!-- hand-kept: labels -->", "<!-- /hand-kept -->"
HAND_DEFAULT = "| label | page | why it is essential |\n|---|---|---|\n"
CLASS = re.compile(r"^    public (?:(?:static|sealed|abstract|partial)\s+)*class (\w+)(?:\s*:\s*([\w.<>]+))?", re.M)
BLOCK = re.compile(r'const string (?:Block|RootClass)\s*=\s*"([a-z0-9-]+)"')
SHORT = "Assets/Framework/Services/Runtime/Ui/"
# the world container's entry points (U-WC2-1): what goes on the wall or in the world is one call into these, never placed by hand
WALL = "Assets/Framework/Wall/Runtime/"
WORLD_PARTS = (("IWorldStage", SHORT + "Screens/IWorldStage.cs"), ("WorldLayer", WALL + "Panel/World/WorldLayer.cs"),
               ("WorldLayers", WALL + "Panel/World/WorldLayers.cs"), ("WorldStackRule", WALL + "Rules/World/WorldStackRule.cs"),
               ("PlaceWorldGroup", WALL + "Panel/World/PlaceWorldGroup.cs"), ("PlaceGroupRule", WALL + "Rules/World/PlaceGroupRule.cs"),
               ("WorldBudgetRule", WALL + "Rules/World/WorldBudgetRule.cs"), ("WorldPiece", WALL + "Panel/World/WorldPiece.cs"),
               ("WorldFlyRule", WALL + "Rules/World/WorldFlyRule.cs"), ("WorldPrintRule", WALL + "Rules/World/WorldPrintRule.cs"),
               ("StandingFlow", WALL + "Panel/World/StandingFlow.cs"), ("StandingRule", WALL + "Rules/Session/StandingRule.cs"))
# the gesture part (U-KIT-GESTURE): every drag, pinch and carry is one form asked here, never a pointer capture of a page's own
GESTURE = "Assets/Framework/Services/Runtime/Gestures/"
GESTURE_PARTS = (("Gesture", GESTURE + "Gesture.cs"), ("SwipeGrab", GESTURE + "SwipeGrab.cs"), ("PressDrag", GESTURE + "PressDrag.cs"),
                 ("PinchPan", GESTURE + "PinchPan.cs"), ("HoldCarry", GESTURE + "HoldCarry.cs"), ("TwoFingerPinch", GESTURE + "TwoFingerPinch.cs"),
                 ("LongPress", GESTURE + "LongPress.cs"), ("GestureRule", GESTURE + "GestureRule.cs"))
DOOR = re.compile(r"^\s+public (?:static )?(?!class|enum|struct|interface|const|readonly|event)[\w<>\[\],.?]+ (\w+)\s*\(", re.M)


def header(text, at):
    """The comment that says what the part is: the file's opening // lines, else the // lines right above the class; its first sentence."""
    lines = text.split("\n")
    top = []
    for ln in lines:
        s = ln.strip()
        if s.startswith("//"):
            top.append(s[2:].strip())
        elif s:
            break
    if not top:
        i = text.count("\n", 0, at) - 1
        while i >= 0 and lines[i].strip().startswith(("//", "[")):
            if lines[i].strip().startswith("//"):
                top.insert(0, lines[i].strip()[2:].strip())
            i -= 1
    words = " ".join(top)
    first = re.split(r"(?<=\.)\s", words, maxsplit=1)[0] if words else ""
    return first if len(first) <= 170 else first[:167].rsplit(" ", 1)[0] + " ..."


def options(text):
    out = [m.group(1) for m in re.finditer(r"\[UxmlAttribute[^\]]*\]\s*public\s+[\w.<>\[\]]+\s+(\w+)", text)]
    for m in re.finditer(r"public static readonly string\[\] (\w+)\s*=\s*\{([^}]*)\}", text):
        vals = re.findall(r'"([^"]*)"', m.group(2))
        if vals and all(0 < len(v) < 24 for v in vals):
            out.append(f"{m.group(1)}: " + ", ".join(vals))
    s = "; ".join(dict.fromkeys(out))
    return s if len(s) <= 220 else s[:217].rsplit(" ", 1)[0] + " ..."


def owner_levels():
    lint = kit_lint.Lint()
    levels = {}
    # a component that paints its own line (ComponentLinePainters) stays L4; a face painter that also draws lines stays L1
    for level, paths in ((4, lint.component_owners), (3, lint.element_owners), (1, lint.face_owners), (2, lint.line_owners)):
        for p in paths:
            levels.setdefault(p, level)
    return levels


def parts():
    """[(name, base, rel path, text, class offset)] of the kit's parts: UI classes (by base, transitively), Ts* classes, skeletons."""
    found = []
    for f in sorted(UI_DIR.rglob("*.cs")):
        rel = f.relative_to(PROJECT).as_posix()
        if "/Theme/" in rel:
            continue
        text = f.read_text(encoding="utf-8-sig", errors="replace").replace("\r\n", "\n")
        for m in CLASS.finditer(text):
            found.append((m.group(1), (m.group(2) or "").split("<")[0].split(".")[-1], rel, text, m.start()))
    ui = {n for n, b, *_ in found if b in UI_BASES}
    grew = True
    while grew:
        grew = False
        for n, b, *_ in found:
            if n not in ui and b in ui:
                ui.add(n)
                grew = True
    keep = [x for x in found if x[0] in ui or x[0] in SKELETONS or x[0].startswith("Ts")]
    return [x for x in keep if not x[0].endswith(("Rule", "Records"))]


def kit_parts():
    """{name: block or ""}: the parts a domain must not copy (kit_lint section 9 reads it)."""
    out = {}
    for n, _b, _rel, text, _at in parts():
        m = BLOCK.search(text)
        out[n] = m.group(1) if m else ""
    return out


def demos():
    return {(f.stem.replace("ComponentGallery", "") or "Gallery"): f.read_text(encoding="utf-8", errors="replace") for f in sorted(GALLERY.glob("*.cs"))}


def uss_blocks(owned):
    rows = []
    for f in sorted(UI_DIR.rglob("*.uss")):
        rel = f.relative_to(PROJECT).as_posix()
        if "/Generated/" in rel:
            continue
        text = re.sub(r"/\*.*?\*/", "", f.read_text(encoding="utf-8", errors="replace"), flags=re.S)
        blocks = sorted({b for b in re.findall(r"\.(ts-[a-z0-9-]+)(?![a-z0-9_-])", text) if "--" not in b and not SHARED_BLOCKS.match(b)} - owned)
        if blocks:
            rows.append((rel, blocks))
    return rows


def hand_kept():
    if KIT_MD.is_file():
        text = KIT_MD.read_text(encoding="utf-8").replace("\r\n", "\n")
        if HAND_START in text and HAND_END in text:
            return text.split(HAND_START, 1)[1].split(HAND_END, 1)[0].strip("\n") + "\n"
    return HAND_DEFAULT


NAMED = re.compile(r"\bNamed\s*=\s*true\b")


def label_opt_ins():
    """The shipped classes that opt a button into its words: file stem per Runtime .cs holding `Named = true` (Dev and Tests excluded)."""
    found = set()
    for f in (PROJECT / "Assets/Framework").rglob("*.cs"):
        parts = f.parts
        if "Tests" in parts or "Dev" in parts or "Editor" in parts:
            continue
        if NAMED.search(f.read_text(encoding="utf-8", errors="replace")):
            found.add(f.stem)
    return found


def unlisted_labels(table):
    return sorted(c for c in label_opt_ins() if f"`{c}`" not in table)


def skeleton_problems(found=None, without=None):
    """[problem]: a level-5 skeleton that composes no PathPage and is not on SKELETONS_WITHOUT_PATH with its round, or is listed but
    composes it now. found = [(name, base, rel, text, at)] (the kit's parts when None)."""
    repo, found = found is None, parts() if found is None else found
    without = SKELETONS_WITHOUT_PATH if without is None else without
    out, seen = [], set()
    for n, _b, rel, text, _at in found:
        if n not in SKELETONS or n in seen:
            continue
        seen.add(n)
        composes = n == "PathPage" or COMPOSES_PATH.search(kit_lint.strip_comments(text, True)) is not None
        if composes and n in without:
            out.append(f"{n} composes PathPage now: take it off kit_catalog.SKELETONS_WITHOUT_PATH (shrink only)")
        elif not composes and n not in without:
            out.append(f"{n} ({rel}) is a level-5 skeleton without PathPage: compose one (the path, Back, as you left it; kit.md PathPage)")
        elif not composes and not ROUND_ID.match(without[n]):
            out.append(f"{n}: its SKELETONS_WITHOUT_PATH line names the round that gives it a PathPage, not «{without[n]}»")
    out += [f"{n}: on SKELETONS_WITHOUT_PATH but not a level-5 skeleton" for n in sorted(set(without) - SKELETONS)]
    out += [f"{n}: a level-5 skeleton kit_catalog.SKELETONS names is not in the kit" for n in sorted(SKELETONS - seen) if repo]
    return out


def world_rows(parts=WORLD_PARTS):
    """[(name, file, what, calls)] of the world container's (or the gesture part's) entry points, from their code."""
    out = []
    for name, rel in parts:
        f = PROJECT / rel
        if not f.is_file():
            continue
        text = f.read_text(encoding="utf-8-sig", errors="replace").replace("\r\n", "\n")
        calls = list(dict.fromkeys(m.group(1) for m in DOOR.finditer(text)))
        out.append((name, rel, header(text, 0), ", ".join(calls) or "-"))
    return out


ICONS_CS = UI_DIR / "Components/Icons/TsIcons.cs"
ICON_ROW = re.compile(r'\bF\(\s*(\w+)\s*,\s*"(\w+)"\s*,\s*(\w+)\s*,\s*"([^"]*)"([^\n]*)\),')


def icon_rows():
    """[(function, const, drawing, family, meaning, extras)] of the icon registry, from TsIcons.cs."""
    if not ICONS_CS.is_file():
        return []
    text = ICONS_CS.read_text(encoding="utf-8")
    consts = dict(re.findall(r"\b(\w+)\s*=\s*\"(\w*)\"", text))
    rows = []
    for const, drawing, family, meaning, rest in ICON_ROW.findall(text):
        extras = []
        pair = re.search(r"IconPair\.(\w+)(?:,\s*\"(\w+)\")?", rest)
        if pair:
            extras.append(f"pair {pair.group(1).lower()}" + (f" → {pair.group(2)}" if pair.group(2) else ""))
        if "frames:" in rest:
            extras.append("animated")
        mood = re.search(r"mood:\s*(\w+)", rest)
        if mood:
            extras.append("mood " + consts.get(mood.group(1), mood.group(1)))
        playful = re.search(r'playful:\s*"(\w+)"', rest)
        if playful:
            extras.append("Playful " + playful.group(1))
        if "proposed: true" in rest:
            extras.append("proposed")
        rows.append((consts.get(const, const), const, drawing, consts.get(family, family), meaning, ", ".join(extras) or "-"))
    return rows


def render():
    levels, pages = owner_levels(), demos()
    rows, owned = [], set()
    for n, _base, rel, text, at in parts():
        name = n
        if n in SKELETONS:
            lv = 5
        elif rel in levels:
            lv = levels[rel]
        else:
            m = re.search(r"\bLevel (\d)\b", text[:900])
            lv = int(m.group(1)) if m else FOLDER_LEVELS.get(rel.split("/")[-2], 0)
            if not m and lv:
                name += "*"
        block = BLOCK.search(text)
        if block:
            owned.add(block.group(1))
        shown = [p for p, src in pages.items() if re.search(r"\b" + re.escape(n) + r"\b", src)]
        rows.append((lv, name, rel, header(text, at), options(text), ", ".join(shown[:5]) or "-", block.group(1) if block else ""))
    rows.sort(key=lambda r: (-r[0] if r[0] else 9, r[1]))
    out = ["# App tab · kit catalogue (generated: python tools/kit_catalog.py; edit by hand only «Labels by opt-in»)", "",
           "Read this before building any UI. A page = a skeleton (L5) + the largest kit parts that fit + data; never rebuild a part's insides,",
           "never copy a part, element or skeleton into a domain page (kit_lint section 9 turns a new domain UI class red). A missing part is",
           "added to the kit first, then this file is regenerated. Levels: L5 skeleton, L4 component, L3 element, L2 line/type, L1 surface, - helper;",
           "the level comes from the guard lists (KitUseGuardSpec) or a «Level N» header; * = read from its folder only.",
           "Files are under `TileStories/Assets/Framework/Services/Runtime/`. Demo pages: `Services/Dev/ComponentGallery/ComponentGallery<page>.cs`.",
           "Glass: two levels (kit_lint section 7). The one glass (--ts-surf-glass-a) for every floating part; the Sheet glass (--ts-glass-sheet,",
           "App tab Looks > Sheet glass) for paper surfaces only: the `TsSheet` paper / `TsSurface` sheet and the solid `TsNavBar` over content.", "",
           "## Labels by opt-in", "",
           "Buttons carry no label by default. A page shows a label only for an essential case listed here (the page opts in by name).", "",
           HAND_START, hand_kept().rstrip("\n"), HAND_END, ""]
    titles = {5: "L5 page skeletons", 4: "L4 components", 3: "L3 elements", 2: "L2 lines and type", 1: "L1 surfaces", 0: "Kit utilities (no level)"}

    def cell(s):
        return (s or "-").replace("|", "\\|")

    for lv in (5, 4, 3, 2, 1, 0):
        sel = [r for r in rows if r[0] == lv]
        if not sel:
            continue
        out += [f"## {titles[lv]} ({len(sel)})", "", "| part | block | file | what | options | demo pages |", "|---|---|---|---|---|---|"]
        for _lv, n, rel, what, opts, shown, block in sel:
            out.append(f"| {n} | {cell(block and '.' + block)} | `{rel.replace(SHORT, 'Ui/')}` | {cell(what)} | {cell(opts)} | {shown} |")
        out.append("")
    world = world_rows()
    if world:
        out += ["## World container", "",
                "What goes on the wall or in the world is one call into the world container: a place's group (`WorldLayer.Place(id)`:",
                "`Open` a panel beside it, `Enter` a state), the inert wall (`Hold`), the pieces at once (`Admit`); the kit's skeletons reach it",
                "through `IWorldStage` (`WorldStage.Current`). Never a world-space panel, a projection or a position of a page's own",
                "(kit_lint section 14, WorldOwnerGuardTests). A piece is laid by `group.Lay(item, PlacingAids, origin)` (its flight, aids,",
                "snap and bar: `WorldPiece`, fill `piece.Commands`), pictures a dock's text scrolls past by `group.Print(slots, dockTop, aids)`;",
                "Back (`ReturnLaid`) and a page left (`PathPage.Shut` → `Return(owner)`) fly them back to their dock. Where the visitor stands comes",
                "with every laid piece (`WorldLayer.Standing`: the person chevron and the pill); a gallery laid together passes one `WorldItem.Entry`.", "",
                "| entry | file | what | calls |", "|---|---|---|---|"]
        out += [f"| {n} | `{rel.replace(SHORT, 'Ui/').replace('Assets/Framework/', '')}` | {cell(what)} | {cell(calls)} |" for n, rel, what, calls in world]
        out.append("")
    gestures = world_rows(GESTURE_PARTS)
    if gestures:
        out += ["## Gestures", "",
                "Every drag, pinch and carry is one form of the gesture part (`Services/Runtime/Gestures`, door `Gesture`): `Gesture.Swipe` (claims",
                "past the slop, hands the rest to the scroll), `Gesture.Press` (the finger at once: a sheet, a size key), `Gesture.Pinch` (one finger",
                "drags or pans, two pinch, taps, Ctrl + wheel), `Gesture.Carry` (hold to lift, a drag before the hold scrolls), `Gesture.Watch`",
                "(a finger down and lifted, never claimed: a pressed look); a gallery's spread",
                "is `TwoFingerPinch`, a button's hold `LongPress.On`. The client keeps what the gesture does; it never captures a pointer or",
                "tracks fingers itself (kit_lint section 25). Thresholds: `GestureRule`. Demo page Gestures (App tab 1.2.7).", "",
                "| entry | file | what | calls |", "|---|---|---|---|"]
        out += [f"| {n} | `{rel.replace(SHORT, 'Ui/').replace('Assets/Framework/', '')}` | {cell(what)} | {cell(calls)} |" for n, rel, what, calls in gestures]
        out.append("")
    icons = icon_rows()
    if icons:
        out += [f"## Icons by function ({len(icons)})", "",
                "A page asks for a function, never a drawing: `new TsIconButton(TsIcons.Map)`, `Icon = TsIcons.Close` (kit_lint sections 15-16).",
                "Chosen or on draws the same drawing bold (`TsIcon.Bold`, `--ts-icon-stroke-bold`); a pair shows its second drawing when on",
                "(`TsIcon.On`, a `checked` button); an animated function loops (`TsAnimatedIcon`). A missing function enters `TsIcons.cs` first;",
                "a wall never changes a function's icon. A category's line symbol is a content symbol (`TsIcons.Symbols`). All on the demo page Icons.",
                "Pairs: an action pair shows the NEXT action (playing → pause, on the wall → to the screen); a state pair shows the CURRENT state",
                "(checked = the state is on: muted → mute); a toggle keeps its drawing and goes bold.", "",
                "| function | `TsIcons.` | drawing | family | meaning | more |", "|---|---|---|---|---|---|"]
        out += [f"| {fid} | {c} | {d} | {fam} | {m} | {x} |" for fid, c, d, fam, m, x in icons]
        out.append("")
    extra = uss_blocks(owned)
    if extra:
        out += ["## USS blocks no class owns", "", "| sheet | blocks |", "|---|---|"]
        out += [f"| `{rel.replace(SHORT, 'Ui/')}` | {', '.join('.' + b for b in blocks)} |" for rel, blocks in extra]
        out.append("")
    return "\n".join(out), len(rows)


def main(argv=None):
    argv = sys.argv[1:] if argv is None else argv
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    text, n = render()
    shown = KIT_MD.relative_to(ROOT).as_posix() if ROOT in KIT_MD.parents else KIT_MD.as_posix()
    if "--check" in argv:
        now = KIT_MD.read_text(encoding="utf-8").replace("\r\n", "\n") if KIT_MD.is_file() else ""
        if now != text:
            print(f"kit_catalog: {shown} is out of date: run python tools/kit_catalog.py")
            return 1
        missing = unlisted_labels(hand_kept())
        if missing:
            print("kit_catalog: a button shows its words (Named = true) where kit.md's «Labels by opt-in» does not list it: " + ", ".join(missing)
                  + " (a label is an essential case: add its row, or drop Named)")
            return 1
        bare = skeleton_problems()
        if bare:
            print("kit_catalog: " + "; ".join(bare))
            return 1
        print(f"kit_catalog: up to date, {n} parts")
        return 0
    KIT_MD.write_bytes(text.encode("utf-8"))
    print(f"kit_catalog: wrote {shown}, {n} parts")
    return 0


if __name__ == "__main__":
    sys.exit(main())
