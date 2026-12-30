#!/usr/bin/env python3
"""Kit-use lint without Unity: no colour/alpha/look literal in the kit's components, the demo pages and the domain pages.

python tools/kit_lint.py        exit 0 green, 1 red (file:line or file = count); about 2 s

One owner: the Unity guards (KitUseGuardTests, UiKitGuardTests, DemoPageStyleGuardTests). This script reads THEIR rules, owner lists and
allowances from the C# source (regexes from KitUseGuardSpec.cs, the allowance tables from KitUseAllowances.cs and UiKitGuardTests.cs,
the demo allow-list from DemoPageStyleGuardTests.cs), so a rule changed there is changed here. The Unity tests stay the final word.
Checks (each a section in the output):
  1 literal ratchet     UiKitGuardTests: a literal colour/px in any runtime sheet, a literal colour/style value in any UI view; per file <= its allowance
  2 kit-use ratchets    KitUseGuardTests G-L G-C G-P G-K G-T per runtime file <= its allowance (G-T = look numbers and colour literals in kit C#)
  3 face / line         TheLevel1FacePainters..., TheLevel2LinePainters...: the painters hold no face or line literal
  4 elements / parts    TheLevel3Elements..., TheLevel4Components...: no colour, opacity or border of their own
  5 KitPaint.Face       gone from every runtime file
  6 demo pages          DemoPageStyleGuardTests: no inline look in the gallery's C#, no new look property in its sheet
  7 one glass           ONE GLASS (21 Dec): a see-through face in any runtime sheet (background-color, a --*face, --ts-surf-panel, --surface)
                        reads a level-1 face whose valores cell is `glass` (--ts-surf-glass-tint at --ts-surf-glass-a) or `solid`, and its alpha
                        in the generated sheet is that look's --ts-surf-glass-a; no own alpha.
                        Two glass levels (U-CL-CARD-3-D): the one glass for floating parts, and the Sheet glass (--ts-glass-sheet) for
                        paper surfaces, read only in the kit's paper owners (SHEET_GLASS_OWNERS: the sheet paper, the bar over content).
                        Resolved per look from the generated theme sheet; NOT_FACES are shades, lines and veils, not faces
  8 client pages        CLIENT AUDIT (21 Dec): a domain page (Assets/Framework/<domain> past Services, TestKit, DevTools; Assets/Apps) names no
                        look: in its sheets no colour declaration (only --ts-clear), no --ts-surf-* token, no .ts-surf/.ts-surface-- selector;
                        in its C# no --ts-surf-* or colour-token string, no surface class string, no TsSurface.Wear, no Color literal.
                        It imports kit elements; a look it misses is added to the kit first
  9 domain UI classes  U-KIT-CLEAN (21 Dec): a domain's own UI class (C# on a UI or kit base, a USS block, a UXML file) outside the baseline is
                        red when kit.md has a part like it (its name holds a kit part's stem), else unless a round file says
                        «New UI class allowed: <Name>». The baseline is today's domain UI (shrink only)
  10 path by hand      U-KIT-PAGE (22 Dec): a runtime file that calls the router's Visit / Keep / ReturnTo or listens to PageReturned
                        outside PathPage (Ui/Screens/PathPage.cs), the router (Services Navigation, AppShell Router) and the path's own
                        parts (Ui/Path) is red: a page goes on the path through its skeleton's PathPage. Baseline: today's callers (shrink only).
                        Also the Back key read by hand (KeyCode.Escape, escapeKey, OwnsBackKey, .GoBack() outside the same owners)
  11 raw controls      U-KIT-GUARD2 (22 Dec), 11-14 over every runtime C# file, comments and strings blanked, the owner's files exempt by path:
                        new Button/Toggle/Slider/TextField/ScrollView/Clickable, RegisterCallback<ClickEvent>, a lone <PointerUpEvent> (no
                        move tracked = a tap) outside the kit (Services/Runtime/Ui: MotionGateGuardTests owns its taps); a cue by hand
                        (UiCueRule.Decide(, Haptics.Play() outside the kit's cue door UiCueService (U-KIT-HAPTIC)
  12 motion read       ThemeController.Motion / .ReduceCut, UiMotion.MotionNow(, reduce_motion, ReduceMotion / _reduceMotion outside the
                        gate and the kit (Ui), the choice's owner (Profile, Settings), LookKit's pure rules, *Rule.cs, AppProfileHost (the feed)
  13 hand scroll       .ScrollTo(, scrollOffset = outside TsScroll and PathPage
  14 world by hand     AddComponent<UIDocument>, worldSpaceSizeMode; in screen UI code or outside the wall's own 3D engine (Wall/Runtime)
                        also transform.(local)position =, WorldShowFrameRule.Project(, .WorldToScreenPoint( outside the world container
                        (WallPanelView, WorldLayer, WallPanelFrame, UiDocumentContent) and the app's screen document (AppScreensHost)
                        and the offscreen preview stage (MediaPreviewStage, a render texture: §19c.6); U-MD10: a world call (.Lay(,
                        PlacingAids., WorldLayer, WorldPiece, PlaceWorldGroup, WorldItem, WorldStage.) in Media's runtime (WorldOwnerGuardTests)
                        U-CL-WALL-WORLD: a world line (WallPanelView.Make, .Lift/.IdlePt/.IdleDeg =, .Line., Destroy(panel, UiEffects.Leave,
                        LoopsTaken, OnTapDepthRule.Of, .LineKind =, .HoldGuide(, .SetSelected() in On tap's runtime: it asks one panel, Place(id).Open (WorldOwnerGuardTests.OnTapWorldLines)
  21 helper by hand    U-KIT-HELPERS-1 (24 Dec): a helper part (EdgeIndicatorView, TsComet, TsShowFrame; the 3D TsHelperArrow, TsHelperFigure,
                        TsMoveArrows, U-KIT-HELPERS-2) built outside the kit (Services/Runtime/Ui:
                        its owner Helpers and the parts that hold one) by `new X(`/`new X {` or a typed field/property `X name = new(`; a client asks
                        Helpers.Show(kind, target, owner). Demos (Dev/) and tests are not read. Baseline: today's builders, each with its HELPERS round
  22 item by hand      U-KIT-ITEM (25 Dec): an item page's divider, full view or Back inside done outside the kit (Services/Runtime/Ui): a
                        `new SheetMotion(`, a `.Drag.TakeFrom(`, ItemSplitRule. / ItemFullRule. / FullViewRule, or `BackInside =`; a client page
                        composes TsItemPage (kit.md L5) and hands it data. Demos (Dev/) and tests are not read. Mirrored by
                        UiKitGuardTests.NoPageReimplementsTheItemSkeleton. Baseline: the card's own sheet drag (its Card round).
  23 dock head by hand U-KIT-DOCKHEAD (26 Dec): a page's hand on a dock's head outside the kit (Services/Runtime/Ui): a `<x>Dock.FilterRow`,
                        `.HeadRow`, `.ControlRow` or `.Top`, any `.FilterRow` / `.ControlRow`, or any `.Top.Hold(` / `.Top.Filters(`; the dock's head is its Top bar In panel and a
                        page reaches it only by TsSheet.Seat / SetLine / Panel (or its skeleton's SetLine / Panel). Demos (Dev/) and tests
                        are not read. No baseline: born at 0.
  24 card head by hand U-CL-CARD-2 (27 Dec): in the card (Framework/Card), a ✕ / ‹ / ⌄ made outside the kit Top bar (a
                        `new TsIconButton(TsIcons.Close|Back|Down`, `TsTopBar.Slot(TsIcons.Close|Back|Down`, a tappable
                        `new TsChevron(TsChevron.Left|Down, look, tapped)`) or a head row class of its own
                        (`class …MenuHeader` / `…HeadRow`); the card's heads (Peek, Half, Full, menu) are TsTopBar's. No baseline: born at 0.
                        U-WC2-6b: See through's rule (ItemSeeThroughRule) and the full ground (a glass source's Blurry / Covers) are the
                        skeleton's too, and a runtime sheet outside the kit styles no ts-item-page selector (its full, See through, ground)
  15 icon by name     U-ICONS-1 (23 Dec): a drawing name (UiIcons) as a string in an icon position (new TsIcon/TsIconButton/
                        TsAnimatedIcon("x"), Icon/Key/Glyph/Function = "x", Animate/AddTool/ShowTag("x"), ActionDef's icon, ItemRef's icon,
                        CardIconKeys.Glyph("x"), UXML icon="x") outside Ui/Components/Icons/: ask the function (TsIcons.Map). A content symbol
                        (TsIcons.Symbols) is exempt. Runtime files and the demo pages (Dev/); baseline: Card U-CL-CARD-2, demos U-ICONS-DEMO.
                        U-ICONS-2 (24 Dec): an old name kept as an alias (TsIcons.Aliases: "gear", "heart") counts as a drawing, and the
                        wide positions count too: TsTransport.Key("x"), AddOption/AddKind(.., "x"), *Icon/*Icons = "x" or a list of them,
                        the result arms of an *Icon*(..)/MarkOf(..) switch. Mirrored by IconRegistryTests.NoClientPageNamesADrawing.
                        U-ICONS-CARD (28 Dec): the card's word map is the field CardIconKeys.Icons, so it is read as a list of icons
  16 icon outside the list  the same positions holding a name that is no function, alias, symbol or drawing: red, no baseline
  17 separators       U-KIT-SEP-1 (24 Dec): every separator is TsDivider (Ui/Components/Lists/): outside it no C# class named *Divider* or
                        *Separator* on VisualElement, no *Divider*/*Separator* element's height, background or border set by hand, and no
                        runtime sheet rule on a divider/separator selector with a background-color, border width/colour or height. No baseline.
                        Mirrored by TsDividerTests.NoSeparatorIsDrawnOutsideTheKit
  18 world order by hand  U-WORLD-LAYERS-0 (24 Dec), 18-19 over every C# file of Assets/Framework and Assets/Apps but tests, Editor and
                        generated code (runtime, Dev demos, DevTools), comments and strings blanked: a sortingOrder / SortingOrder / HaloOrder /
                        CoreOrder write outside the owners (WorldStackRule, WorldLayers, ScreenStack: red, even of a band); a const alias
                        only when it is exactly a band or one balanced call of WorldStackRule / ScreenStack (a sum: red); any renderQueue or
                        sorting layer write. The only exceptions: this baseline's §18 lines (WorldStackGuardTests reads them)
  19 world depth by hand  an offset along the wall's normal (x.forward *, * x.forward, x.Normal *, normal *, localPosition.z =; a turned
                        Vector3.forward is no normal) outside WorldDepth and the owners and allowed files of WorldDepthGuardTests; screen UI
                        (the kit's Ui/) has no wall and is exempt
  20 order in assets    a .prefab/.unity under Assets/Framework or Assets/Apps saving a non-zero m_SortingOrder / sorting layer (also as a
                        prefab override) or a LineRenderer (the lines' order is code's). No Unity mirror
  27 look argument outside the kit  U-KIT-ONE-LOOK (29 Dec): the look lives only in the kit's default. Over every C# file of
                        Assets/Framework and Assets/Apps (demo pages INCLUDED: Services/Dev/** and every domain's Dev/), except the kit
                        (Services/Runtime/Ui/), LookKit, the gallery's option sheets (Services/Dev/ComponentGallery/Options/) and tests
                        (Tests/, TestKit/), comments and strings blanked: a kit look member set (LOOK_MEMBERS: a TsNavBar.Look built (once a
                        construct, its Fill/Indicator/... lines not again), a two-arg Show(look, ..), WorldLook(), an ItemLook token, OverMedia,
                        Form = FormChecked, a bar's/divider's Paper (its Ink is content), a badge's Glass, a field's Material). One line = one finding, the first
                        member it names. Role and kind args (TsIconButton "glass", Kind, Strong, Cta, Tone, Colour, Words, Icon, Guide) are green.
                        Never baselined but a developer-decided exception (its reason).
                        THE look rule (__AI_worker.md §3): the kit too, demo pages and clients (tests, Editor, Options/ sheets not read): a kit
                        part's call (new TsX(..) {..}, TsX.M(..)) given a literal look (a colour, a theme token's name, an opacity number);
                        a variable is data (a colour from authored data), a kit constant a kind. Each look value once: the glass opacity
                        (--ts-surf-glass-a) is held by no other token of the generated sheet (a derived face), no valores `glass` cell, an
                        opaque inverse tint, and no face colour or C# Color literal equal to a look's glass tint at its opacity.
                        A look KEY (LOOK_KEYS, the same files, the kit too): a kit part given a look key from the kit's own lists (a
                        surface kind, a size step, a form/shape/fill/indicator) as a string, a kit or domain const, or a ?: branch, by
                        constructor/method argument (by position or name), initializer or a typed variable's property; a part's own file
                        and TsSurface.Wear inside the kit are its owner. ROLE_KEYS lists the members kept as roles, each with its reason
  A file's key in 10-15 and 18-20 carries its count (`x2`): more is red, fewer is red until the baseline is shrunk.
Baseline (tools/kit_lint.baseline): one `## <section> · why` block a section; in sections 10-15 and 18-20 every line ends `| why: <finding, round>`.
  --baseline only shrinks: it drops what is fixed and adds a key only as a section's first snapshot (no block yet), a lower count of a
  known key, or a known key whose file moved; any other new key is refused (exit 1). round_check: a round that touches a file of the
  baseline clears its lines, or its round file says `Baseline: kept <file> — <reason>`.
Not mirrored (the Unity guards keep them): G-H head, G-I lone glyphs and icon pictures, type lines in sheets, mark tokens.
"""
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
PROJECT = ROOT / "TileStories"
GUARDS = PROJECT / "Assets/Framework/TestKit/EditMode/Guards"
SPEC = GUARDS / "KitUseGuardSpec.cs"
ALLOW = GUARDS / "KitUseAllowances.cs"
UIKIT = GUARDS / "UiKitGuardTests.cs"
DEMO_TEST = GUARDS / "DemoPageStyleGuardTests.cs"
UI = "Assets/Framework/Services/Runtime/Ui/"
KIT = UI + "Components/"
LOOKKIT = "Assets/Framework/Services/LookKit/"
FIELD_OWNER = KIT + "Fields/TsField.cs"
DEMO_DIR = "Assets/Framework/Services/Dev/ComponentGallery"
TEXT_ROOTS = ("Assets/Framework", "Assets/Apps")


# ---------- reading the C# owners ----------
def verbatim(src):
    """The C# verbatim strings of a concatenation `@"a" + @"b"` joined."""
    return "".join(m.replace('""', '"') for m in re.findall(r'@"((?:[^"]|"")*)"', src))


def regexes(text):
    out = {}
    for m in re.finditer(r"Regex (\w+) = new\(\s*((?:@\"(?:[^\"]|\"\")*\"\s*\+?\s*)+)(?:,\s*RegexOptions\.(\w+))?\s*\)", text):
        out[m.group(1)] = re.compile(verbatim(m.group(2)), re.I if m.group(3) == "IgnoreCase" else 0)
    return out


def prefixed(expr):
    """`Kit + "x"` / `Ui + "x"` / "Assets/x" -> the path."""
    m = re.match(r'\s*(?:(Kit|Ui|LookKit)\s*\+\s*)?"([^"]+)"', expr)
    if not m:
        return None
    return {"Kit": KIT, "Ui": UI, "LookKit": LOOKKIT, None: ""}[m.group(1)] + m.group(2)


def array_paths(spec_text, name):
    m = re.search(r"\b" + name + r"\s*=\s*(?:new\[\]\s*)?\{(.*?)\}(?:\s*\.Concat\([^;]*\))?\s*;", spec_text, re.S)
    if not m:
        raise SystemExit(f"kit_lint: {name} not found in KitUseGuardSpec.cs")
    items = [prefixed(x) for x in re.findall(r'(?:Kit|Ui|LookKit)?\s*\+?\s*"[^"]+"', m.group(1).replace("\n", " "))]
    return [i for i in items if i]


def kept_numbers(allow_text):
    head = allow_text.split("ByGuard", 1)[0]
    out, cur = {}, None
    for line in head.split("\n"):
        m = re.match(r'\s*\["([^"]+\.cs)"\]\s*=\s*new\(\)', line)
        if m:
            cur = out.setdefault(m.group(1), {})
            continue
        m = re.match(r'\s*\["(\w+)"\]\s*=\s*"', line)
        if m and cur is not None:
            cur[m.group(1)] = True
    return out


def by_guard(allow_text):
    tail = allow_text.split("ByGuard", 1)[1]
    out, cur = {}, None
    for line in tail.split("\n"):
        m = re.match(r'\s*\["(G-\w)"\]\s*=\s*new\(\)', line)
        if m:
            cur = out.setdefault(m.group(1), {})
            continue
        m = re.match(r'\s*\["([^"]+)"\]\s*=\s*\((\d+),', line)
        if m and cur is not None:
            cur[m.group(1)] = int(m.group(2))
    return out


def ui_allowance(text):
    body = text.split("Allowance = new()", 1)[1].split("};", 1)[0]
    return {m.group(1): int(m.group(2)) for m in re.finditer(r'\["([^"]+)"\]\s*=\s*(\d+)', body)}


def demo_uss_today(text):
    body = text.split("UssToday = new()", 1)[1].split("};", 1)[0]
    return set(re.findall(r'"((?:[^"\\]|\\.)*)"', body))


# ---------- the guards' tools ----------
_CS_TOKEN = re.compile(r'"(?:[^"\\]|\\.)*"|(?P<c>//[^\n]*|/\*.*?\*/)', re.S)
_CSS_TOKEN = re.compile(r"(?P<c>/\*.*?\*/)", re.S)
_BLANK = re.compile(r"[^\n]")
_stripped = {}


def strip_comments(text, csharp):
    """LiteralGuardSpec.StripComments: comments blanked, their newlines kept (// only in C#; a "//" inside a C# string stays)."""
    key = (text, csharp)
    if key not in _stripped:
        rx = _CS_TOKEN if csharp else _CSS_TOKEN
        _stripped[key] = rx.sub(lambda m: _BLANK.sub(" ", m.group(0)) if m.group("c") else m.group(0), text)
    return _stripped[key]


NAMED = "white|black|red|green|blue|yellow|cyan|magenta|gray|grey|orange|purple|pink|brown|navy|teal|gold|silver|transparent"
USS_RULES = [
    ("a literal colour", re.compile(r"#(?:[0-9a-fA-F]{8}|[0-9a-fA-F]{6}|[0-9a-fA-F]{3,4})\b"), True),
    ("a literal colour", re.compile(r"\b(?:rgba?|hsla?)\s*\("), False),
    ("a named colour", re.compile(r"(?<![-\w])(?:color|background-color|border(?:-(?:top|right|bottom|left))?-color|-unity-background-image-tint-color|-unity-text-outline-color)\s*:\s*(?:" + NAMED + r")\b"), False),
    ("a literal px", re.compile(r"(?<![\w.])(?!(?:0|1)px\b)-?(?:\d+\.?\d*|\.\d+)px\b"), False),
]
CS_RULES = [
    ("a literal colour", re.compile(r"\bnew\s+Color(?:32)?\s*\(")),
    ("a literal colour", re.compile(r"\bColor\.(?:" + NAMED + r"|clear)\b(?!\s*\()")),
    ("a literal colour", re.compile(r"\bColorUtility\.TryParseHtmlString\b")),
    ("a literal style value", re.compile(r"\.style\.\w+\s*=(?!=)\s*(?:-?\d|\"|new\s+(?:StyleColor|StyleLength|StyleFloat|Length|Color|Color32|StyleTranslate|StyleScale|Translate|Scale|Rotate)\b)")),
]


def literal_hits(text, csharp):
    """LiteralGuardSpec.Check: (line, rule, text) of every literal, comments stripped."""
    hits = []
    for i, ln in enumerate(strip_comments(text, csharp).split("\n"), 1):
        if csharp:
            for rule, rx in CS_RULES:
                hits += [(i, rule, m.group(0).strip()) for m in rx.finditer(ln)]
        else:
            for rule, rx, value_only in USS_RULES:
                for m in rx.finditer(ln):
                    if value_only and ":" not in re.search(r"[^;{}]*$", ln[:m.start()]).group(0):
                        continue
                    hits.append((i, rule, m.group(0).strip()))
    return hits


class Problems(list):
    """(key, message); the key has no line numbers, so a known problem keeps its key while the file moves under it."""

    def append(self, message, key=None):
        super().append((key or message, message))


class Lint:
    def __init__(self):
        spec = SPEC.read_text(encoding="utf-8")
        allow = ALLOW.read_text(encoding="utf-8")
        self.rx = regexes(spec)
        for need in ("LookStyle", "RawControl", "KitColour", "RichText", "Painter", "Declaration", "Number", "StringLiteral", "LineWidth", "ColourLiteral",
                     "NamedColour", "ReadFallback", "CssColour", "NumberedColour", "FaceNumber", "StyleFace", "LineNumber", "LineStyle", "ElementClass",
                     "ElementColourLine", "ElementPaint", "ComponentClass", "MeasureToken", "TokenRead", "ComponentLookLine", "ComponentFreeValue",
                     "ComponentPaint", "OwnInk", "FacePaint", "Rule"):
            if need not in self.rx:
                raise SystemExit(f"kit_lint: cannot read regex {need} from KitUseGuardSpec.cs")
        self.kept = kept_numbers(allow)
        self.guard_allow = by_guard(allow)
        self.ui_allow = ui_allowance(UIKIT.read_text(encoding="utf-8"))
        self.face_owners = array_paths(spec, "FaceOwners")
        self.element_owners = array_paths(spec, "ElementOwners")
        self.component_owners = array_paths(spec, "ComponentOwners")
        self.line_painters = re.findall(r'\[Kit \+ "([^"]+)"\]\s*=', spec.split("ComponentLinePainters", 1)[1].split("};", 1)[0])
        self.line_owners = array_paths(spec, "LineOwners") + [KIT + p for p in self.line_painters]
        self.element_kept = re.findall(r'"([^"]+)"', re.search(r"ElementKeptRules =\s*\{(.*?)\}", spec, re.S).group(1))
        self.component_kept = re.findall(r'\["(--ts-[a-z0-9-]+)"\]\s*=', spec.split("ComponentKeptTokens", 1)[1].split("};", 1)[0])
        self.own_measures = {k: re.findall(r'"([^"]+)"', v) for k, v in re.findall(r'\["([\w-]+)"\]\s*=\s*new\[\]\s*\{([^}]*)\}', spec.split("OwnMeasures", 1)[1].split("};", 1)[0])}
        self.disabled_alpha = "--ts-surf-disabled-alpha"
        self.material = "--ts-mat-"
        self.cache = {}

    def read(self, path):
        if path not in self.cache:
            f = PROJECT / path
            self.cache[path] = f.read_text(encoding="utf-8", errors="replace") if f.is_file() else None
        return self.cache[path]

    def project_files(self, suffixes):
        for root in TEXT_ROOTS:
            for f in sorted((PROJECT / root).rglob("*")):
                if f.suffix in suffixes:
                    yield f.relative_to(PROJECT).as_posix()

    # --- 1 literal ratchet (UiKitGuardTests / LiteralGuardSpec.Scanned)
    @staticmethod
    def literal_scanned(p, text):
        if any(x in p for x in ("/Generated/", "/Tests/", "/Editor/", "/TestKit/", "/DevTools/", "/Dev/")):
            return None
        if not (("/Runtime/" in p) or p.startswith("Apps/") or "/Apps/" in p):
            return None
        if p.endswith(".uss"):
            return False
        if not p.endswith(".cs"):
            return None
        return True if ("/Runtime/Ui/" in p or "/Screen/" in p or "UnityEngine.UIElements" in text) else None

    def check_literals(self, out):
        n = 0
        for p in self.project_files((".uss", ".cs")):
            text = self.read(p)
            kind = self.literal_scanned(p, text)
            if kind is None:
                continue
            n += 1
            hits = literal_hits(text, kind)
            allowed = self.ui_allow.get(p, 0)
            if len(hits) > allowed:
                first = hits[0]
                out.append(f"{p}:{first[0]}: {len(hits)} literals, allowed {allowed}: " + "; ".join(f"line {h[0]} {h[1]} ({h[2]})" for h in hits[:6]),
                           key=f"{p}: {len(hits)} literals, allowed {allowed} (literal ratchet)")
            elif len(hits) < allowed:
                out.append(f"{p}: {len(hits)} literals, allowed {allowed}: lower the allowance in UiKitGuardTests.cs")
        for p, a in self.ui_allow.items():
            if self.read(p) is None:
                out.append(f"{p}: in the UiKitGuardTests allowance but the file is gone")
        return n

    # --- 2 kit-use ratchets
    def look_numbers(self, path, code):
        code = self.rx["StringLiteral"].sub('""', code)
        kept = self.kept.get(path)
        n = [0]

        def decl(m):
            if not kept or m.group(1) not in kept:
                value = m.group(0)[m.group(0).index("=") + 1:]
                n[0] += len(self.rx["Number"].findall(value)) + len(self.rx["NamedColour"].findall(value))
            return ""
        code = self.rx["Declaration"].sub(decl, code)
        return n[0] + len(self.rx["LineWidth"].findall(code)) + len(self.rx["ColourLiteral"].findall(code)) + len(self.rx["ReadFallback"].findall(code))

    def count(self, guard, p, text):
        code = strip_comments(text, True)
        ui = p.startswith(UI)
        if p.startswith(LOOKKIT) and guard != "G-T":
            return 0
        if guard == "G-L":
            if "UnityEngine.UIElements" not in code:
                return 0
            return sum(1 for m in self.rx["RawControl"].finditer(code) if p != FIELD_OWNER or "TextField" not in m.group(0))
        if guard == "G-C":
            return 0 if ui else len(self.rx["LookStyle"].findall(code)) + len(self.rx["RichText"].findall(code))
        if guard == "G-P":
            return 0 if ui or p.startswith(LOOKKIT) else len(self.rx["Painter"].findall(code))
        if guard == "G-K":
            return len(self.rx["KitColour"].findall(code)) if ui else 0
        if guard == "G-T":
            return self.look_numbers(p, code) if ui or p.startswith(LOOKKIT) else 0
        raise KeyError(guard)

    @staticmethod
    def runtime_scanned(p):
        if not p.endswith(".cs") or any(x in p for x in ("/Generated/", "/Tests/", "/Editor/", "/TestKit/", "/DevTools/", "/Dev/")):
            return False
        return "/Runtime/" in p or p.startswith("Assets/Apps/") or p.startswith(LOOKKIT)

    def runtime_files(self):
        return [(p, self.read(p)) for p in self.project_files((".cs",)) if self.runtime_scanned(p)]

    def check_kit_use(self, out, files):
        for guard in ("G-L", "G-C", "G-P", "G-K", "G-T"):
            allowed = self.guard_allow.get(guard, {})
            seen = set()
            for p, text in files:
                c = self.count(guard, p, text)
                a = allowed.get(p, 0)
                if c:
                    seen.add(p)
                if c > a:
                    out.append(f"{p}: {guard} = {c}, allowed {a} (use the kit part; KitUseGuardSpec says what each guard means)")
                elif c < a:
                    out.append(f"{p}: {guard} = {c}, allowed {a}: lower the allowance in KitUseAllowances.cs")
            for p, a in allowed.items():
                if p not in seen and self.read(p) is None:
                    out.append(f"{p}: {guard} allowance {a} but the file is gone")

    # --- 3, 4: owners
    def face_literals(self, p, text):
        code = strip_comments(text, True)
        bare = self.rx["StringLiteral"].sub('""', code)
        return [m.group(0).strip() for rx, src in ((self.rx["CssColour"], code), (self.rx["NumberedColour"], bare), (self.rx["FaceNumber"], bare), (self.rx["StyleFace"], bare)) for m in rx.finditer(src)]

    def line_literals(self, p, text):
        kept = self.kept.get(p)
        code = strip_comments(text, True)
        if kept:
            code = self.rx["Declaration"].sub(lambda m: "" if m.group(1) in kept else m.group(0), code)
        bare = self.rx["StringLiteral"].sub('""', code)
        return [m.group(0).strip() for rx, src in ((self.rx["CssColour"], code), (self.rx["NumberedColour"], bare), (self.rx["NamedColour"], bare), (self.rx["LineStyle"], bare), (self.rx["LineNumber"], bare)) for m in rx.finditer(src)]

    def rules(self, text):
        sheet = re.sub(r"/\*.*?\*/", "", text, flags=re.S)
        return [(m.group(1), m.group(2)) for m in self.rx["Rule"].finditer(sheet)]

    def element_looks(self, p, text):
        if p.endswith(".uss"):
            hits = []
            for sel, body in self.rules(text):
                if any(self.rx["ElementClass"].search(s) and not any(k in s for k in self.element_kept) for s in sel.split(",")):
                    hits += [f"{sel.strip()} {{ {m.group(0).strip(' ;{' + chr(10) + chr(13) + chr(9))} }}" for m in self.rx["ElementColourLine"].finditer("{" + body)]
            return hits
        bare = self.rx["StringLiteral"].sub('""', strip_comments(text, True))
        return [m.group(0).strip() for m in self.rx["ElementPaint"].finditer(bare)]

    def own_prefixes(self, selector):
        bases = [m.group(1) for m in self.rx["ComponentClass"].finditer(selector)]
        names = [n for b in bases for n in self.own_measures.get(b, [b])]
        return sorted({"--ts-" + n + "-" for n in names})

    def component_free(self, prop, value, own):
        if self.rx["ComponentFreeValue"].match(value) and (value.startswith("var(") or not prop.endswith("color")):
            return True
        read = self.rx["TokenRead"].match(value)
        if prop.endswith("color"):
            return bool(read) and read.group(1).startswith(self.material)
        if not read:
            return False
        token = read.group(1)
        if any(token.startswith(k) for k in self.component_kept):
            return True
        if prop == "opacity":
            return token == self.disabled_alpha
        return bool(self.rx["MeasureToken"].match(token)) or any(token.startswith(o) for o in own)

    def component_looks(self, p, text):
        if p.endswith(".uss"):
            hits = []
            for sel, body in self.rules(text):
                if not any(self.rx["ComponentClass"].search(s) for s in sel.split(",")):
                    continue
                own = self.own_prefixes(sel)
                for m in self.rx["ComponentLookLine"].finditer("{" + body):
                    if not self.component_free(m.group(1), m.group(2).strip(), own):
                        hits.append(f"{sel.strip()} {{ {m.group(0).strip(' ;{' + chr(10) + chr(13) + chr(9))} }}")
            return hits
        code = strip_comments(text, True)
        bare = self.rx["StringLiteral"].sub('""', code)
        painters = p in [KIT + x for x in self.line_painters]
        paints = [m for m in self.rx["ComponentPaint"].finditer(bare) if not (painters and re.match(r"^\.(?:fillColor|strokeColor)", m.group(0)))]
        hits = paints + list(self.rx["CssColour"].finditer(code)) + list(self.rx["OwnInk"].finditer(code)) + list(self.rx["NumberedColour"].finditer(bare)) \
            + list(self.rx["NamedColour"].finditer(bare)) + list(self.rx["FaceNumber"].finditer(bare))
        return [m.group(0).strip() for m in hits]

    def check_owners(self, out):
        n = 0
        for label, owners, fn in (("level 1 face painter and the demo", self.face_owners, self.face_literals),
                                  ("level 2 line painter", self.line_owners, self.line_literals),
                                  ("level 3 element", self.element_owners, self.element_looks),
                                  ("level 4 component", self.component_owners, self.component_looks)):
            for p in owners:
                text = self.read(p)
                if text is None:
                    out.append(f"{p}: a {label} named by KitUseGuardSpec is not on disk")
                    continue
                n += 1
                for h in fn(p, text):
                    out.append(f"{p}: {label} holds its own look: {h}")
        return n

    def check_kitpaint(self, out, files):
        for p, text in files:
            code = self.rx["StringLiteral"].sub('""', strip_comments(text, True))
            for m in self.rx["FacePaint"].finditer(code):
                out.append(f"{p}:{code.count(chr(10), 0, m.start()) + 1}: KitPaint.Face is gone: wear the face's pick (TsSurface.Wear / ComponentPicks.Wear)")

    # --- 6 demo pages
    def check_demo(self, out):
        test = DEMO_TEST.read_text(encoding="utf-8")
        rx = regexes(test)
        inline, uss_look = rx["InlineLook"], rx["UssLook"]
        today = demo_uss_today(test)
        n = 0
        for f in sorted((PROJECT / DEMO_DIR).rglob("*")):
            if f.suffix not in (".cs", ".uss"):
                continue
            p, text = f.relative_to(PROJECT).as_posix(), f.read_text(encoding="utf-8", errors="replace")
            n += 1
            if f.suffix == ".cs":
                for i, ln in enumerate(text.split("\n"), 1):
                    if inline.search(ln):
                        out.append(f"{p}:{i}: a demo page sets a look inline; fix the kit part it shows (AT-262): {ln.strip()}")
            else:
                for sel, body in self.rules(text):
                    if uss_look.search(body) and sel.strip() not in today:
                        out.append(f"{p}: {sel.strip()} grows a look property (the demo sheet may only shrink; AT-262)")
        return n


# ---------- 7 one glass ----------
GEN_USS = PROJECT / "Assets/Framework/Services/Runtime/Ui/Theme/Generated/Theme.default.uss"
VALORES = ROOT / "proj_guides/domains/app-tab/valores.md"
GLASS_LOOKS = {"premium_light": (".ts-style-glass", "light"), "premium_dark": (".ts-style-glass", "dark"),
               "playful_light": (".ts-style-balloons", "light"), "playful_dark": (".ts-style-balloons", "dark")}
# shades, lines, veils and glows: drawn over or between faces, never a face
NOT_FACES = {"--ts-divider", "--ts-press-shade", "--ts-result-fill", "--ts-scrim", "--ts-veil-glass", "--ts-media-progress-track", "--ts-hero-glow"}
# the two glass levels: the one glass (every floating face, --ts-surf-glass-a) and the Sheet glass (paper surfaces only: the kit's sheet
# paper and the bar over content, in their kit owners; U-CL-CARD-3-D, App tab 1.2 Looks > Sheet glass)
SHEET_GLASS = "--ts-glass-sheet"
SHEET_GLASS_OWNERS = ("Assets/Framework/Services/Runtime/Ui/Components/Surfaces/Surfaces.uss", "Assets/Framework/Services/Runtime/Ui/Components/Nav/Nav.uss")
FACE_DECL = re.compile(r"(?:^|[{;])\s*(background-color|--[\w-]*face|--ts-surf-panel|--surface)\s*:\s*([^;}\n]+)", re.M)


def glass_faces():
    """The level-1 tokens whose every valores cell is `glass` or `solid`."""
    faces = set()
    for line in VALORES.read_text(encoding="utf-8").split("\n"):
        m = re.match(r"^\|\s*`(--ts-[a-z0-9-]+)`\s*\|\s*1\s*\|[^|]*\|(.*)\|\s*$", line.rstrip("\r"))
        if m and all(v.strip().strip("`") in ("glass", "solid", "inverse") for v in m.group(2).split("|")):
            faces.add(m.group(1))
    return faces


# a theme option's root class (ThemeTable's keys but style and motion): a rule under one reads that option's blocks too
OPTION_CLASS = re.compile(r"\.(ts-(?:accent|roundness|density|edges|shadows|focus|depth|voice|motif|buttons|wobble)-[a-z0-9]+)\b")


def look_vars(options=()):
    gen = GEN_USS.read_text(encoding="utf-8")
    blocks = {}
    for m in re.finditer(r"^(\.[^{\n]+)\{(.*?)^\}", gen, re.S | re.M):
        blocks.setdefault(m.group(1).strip(), []).append(m.group(2))
    base = ".ts-app.ts-theme-default"
    looks = {}
    for look, (style, mode) in GLASS_LOOKS.items():
        d = {}
        sels = [base, base + ".ts-mode-" + mode, base + style, base + style + ".ts-mode-" + mode]
        for o in sorted(options):
            sels += [base + "." + o, base + "." + o + ".ts-mode-" + mode]
        for sel in sels:
            for b in blocks.get(sel, []):
                d.update((k, v.strip()) for k, v in re.findall(r"(--[\w-]+)\s*:\s*([^;]+);", b))
        looks[look] = d
    return looks


def glass_alpha(v):
    v = v.strip()
    m = re.fullmatch(r"rgba\(\s*[\d.]+\s*,\s*[\d.]+\s*,\s*[\d.]+\s*,\s*([\d.]+)\s*\)", v)
    if m:
        return float(m.group(1))
    m = re.fullmatch(r"#[0-9a-fA-F]{6}([0-9a-fA-F]{2})?", v)
    if m:
        return int(m.group(1), 16) / 255 if m.group(1) else 1.0
    return None


def check_glass(lint, out):
    faces, looks, n = glass_faces(), look_vars(), 0
    for root in TEXT_ROOTS:
        for f in sorted((PROJECT / root).rglob("*.uss")):
            p = f.relative_to(PROJECT).as_posix()
            if any(x in p for x in ("/Generated/", "/Tests/", "/Editor/", "/Dev/")):
                continue
            n += 1
            text = strip_comments(f.read_text(encoding="utf-8", errors="replace"), False)
            for m in FACE_DECL.finditer(text):
                prop, value = m.group(1), m.group(2).strip()
                head = text[:m.start(1)]
                rule = head[head.rfind("}") + 1:head.rfind("{")] if "{" in head else ""
                alts = [set(OPTION_CLASS.findall(a)) for a in rule.split(",")] or [set()]
                bad = []
                for opts in {frozenset(o) for o in alts}:
                    bad += [b for b in glass_bad(value, faces, looks if not opts else look_vars(opts), p in SHEET_GLASS_OWNERS) if b not in bad]
                if bad:
                    line = text.count("\n", 0, m.start()) + 1
                    out.append(f"{p}:{line}: {prop}: {value} is see-through ({', '.join(bad)}) but not one of the two glass levels: read a face whose valores cell is `glass` or `solid` (the Sheet glass only in the kit's paper owners)",
                               key=f"{p}: {prop}: {value} (one glass)")
    return n


def glass_bad(value, faces, looks, paper=False):
    """The looks where a face value resolves see-through but is not a glass level: the one glass, or (paper) the Sheet glass."""
    bad = []
    for look, d in looks.items():
        v, chain = value, []
        for _ in range(8):
            r = re.fullmatch(r"var\((--[\w-]+)\)", v.strip())
            if not r:
                break
            chain.append(r.group(1))
            v = d.get(r.group(1), "")
        a = glass_alpha(v)
        if a is None or not 0 < a < 1 or set(chain) & NOT_FACES:
            continue
        if paper and SHEET_GLASS in chain:
            continue
        glass = d.get("--ts-surf-glass-a")
        if not (set(chain) & faces) or glass is None or abs(float(glass) - a) > 0.006:
            bad.append(f"{look} {a:g}")
    return bad


CLIENT_SKIP = ("Assets/Framework/Services/", "Assets/Framework/TestKit/", "Assets/Framework/DevTools/")
CLIENT_COLOUR = re.compile(r"(?:^|[{;])\s*(background-color|border(?:-(?:top|right|bottom|left))?-color|color|-unity-background-image-tint-color|-unity-text-outline-color)\s*:\s*([^;}\n]+)", re.M)
CLIENT_SURF = re.compile(r"--ts-surf-[\w-]+|\.ts-surf(?:ace)?(?:--[\w-]+)?\b")
CLIENT_CS = re.compile(r"\"(--ts-surf-[\w-]*|ts-surf(?:ace)?--[\w-]*)\"|TsSurface\.Wear\(|new\s+Color(?:32)?\(|\"(--ts-[\w-]+)\"")


def check_clients(out):
    colours = set()
    for d in look_vars().values():
        colours |= {k for k, v in d.items() if re.match(r"\s*(#|rgb)", v or "")}
    n = 0
    for root in TEXT_ROOTS:
        for f in sorted((PROJECT / root).rglob("*")):
            if f.suffix not in (".uss", ".cs"):
                continue
            p = f.relative_to(PROJECT).as_posix()
            if p.startswith(CLIENT_SKIP) or any(x in p for x in ("/Generated/", "/Tests/", "/Editor/", "/Dev/")):
                continue
            n += 1
            text = strip_comments(f.read_text(encoding="utf-8", errors="replace"), f.suffix == ".cs")
            hits = []
            if f.suffix == ".uss":
                for m in CLIENT_COLOUR.finditer(text):
                    v = m.group(2).strip()
                    if v not in ("var(--ts-clear)", "transparent", "initial"):
                        hits.append((m.start(), f"{m.group(1)}: {v}"))
                for m in CLIENT_SURF.finditer(text):
                    hits.append((m.start(), m.group(0)))
            else:
                for m in CLIENT_CS.finditer(text):
                    tok = m.group(2)
                    if tok and tok not in colours:
                        continue
                    hits.append((m.start(), m.group(0)))
            for at, what in hits:
                line = text.count("\n", 0, at) + 1
                out.append(f"{p}:{line}: a client names a look ({what}): import the kit element that owns it",
                           key=f"{p}: {what} (client look)")
    return n


# ---------- 9 domain UI classes ----------
DOMAIN_CLASS = re.compile(r"\bclass (\w+)\s*:\s*([\w.]+)")
DOMAIN_UI_BASES = {"VisualElement", "Button", "Label", "Toggle", "ScrollView", "TextField", "Image", "BindableElement"}
USS_BLOCK = re.compile(r"\.([a-zA-Z][\w-]*)")
ROUNDS = ROOT / "proj_guides" / "rounds"
ALLOWED_LINE = re.compile(r"New UI class allowed:\s*([^\n]+)")


def domain_words():
    """The domains' own names (Assets/Framework folders, md, app): never a kit stem, taken off a domain name before matching."""
    words = {f.name.lower() for f in (PROJECT / "Assets/Framework").iterdir() if f.is_dir()} | {"md", "app", "apps"}
    return sorted(words, key=len, reverse=True)


def kit_stems():
    """{stem: kit part}: a kit part's name without Ts/View and its block without ts- and dashes, lower case, 4+ letters."""
    import kit_catalog
    stems = {}
    for name, block in kit_catalog.kit_parts().items():
        for s in (re.sub(r"^Ts|View$", "", name).lower(), block.replace("ts-", "", 1).replace("-", "") if block else ""):
            if len(s) >= 4 and s not in domain_words():
                stems.setdefault(s, name)
    return stems


def allowed_new_ui():
    """Names a round file allows: a line «New UI class allowed: A, B»."""
    names = set()
    for f in sorted(ROUNDS.glob("*.md")) if ROUNDS.is_dir() else []:
        for m in ALLOWED_LINE.finditer(f.read_text(encoding="utf-8", errors="replace")):
            names |= {x.strip(" `.") for x in m.group(1).split(",") if x.strip(" `.")}
    return names


def domain_ui(p, text):
    """[(name, key)] of the UI a domain file defines: C# classes on a UI or kit base, USS blocks (a class's name before __ or --), the UXML file."""
    out = []
    if p.endswith(".cs"):
        code = strip_comments(text, True)
        kit = domain_ui.kit
        for m in DOMAIN_CLASS.finditer(code):
            base = m.group(2).split(".")[-1]
            if base in DOMAIN_UI_BASES or base in kit:
                out.append((m.group(1), f"{p}: class {m.group(1)} (domain UI class)"))
    elif p.endswith(".uss"):
        sheet = re.sub(r"@[^;{}]*;", " ", strip_comments(text, False))  # an @import's file name is no selector
        blocks = set()
        for sel in re.findall(r"([^{}]+)\{", sheet):
            blocks |= {re.split(r"__|--", b)[0] for b in USS_BLOCK.findall(sel) if not b.startswith(("ts-", "unity-"))}
        out += [(b, f"{p}: .{b} (domain USS block)") for b in sorted(blocks)]
    elif p.endswith(".uxml"):
        out.append((Path(p).stem, f"{p} (domain UXML)"))
    return out


domain_ui.kit = set()


def copies(name, stems):
    flat = name.lower().replace("-", "").replace("_", "")
    for w in domain_words():
        if flat.startswith(w) and len(flat) > len(w):
            flat = flat[len(w):]
            break
    return next((part for stem, part in sorted(stems.items(), key=lambda x: -len(x[0])) if stem in flat), None)


def check_domain_ui(out, known):
    """U-KIT-CLEAN row 7: a domain UI class not in the baseline is red when kit.md has a part like it, else unless a round file allows it by name."""
    import kit_catalog
    domain_ui.kit = set(kit_catalog.kit_parts())
    stems, allowed, n = kit_stems(), allowed_new_ui(), 0
    for root in TEXT_ROOTS:
        for f in sorted((PROJECT / root).rglob("*")):
            if f.suffix not in (".cs", ".uss", ".uxml"):
                continue
            p = f.relative_to(PROJECT).as_posix()
            if p.startswith(CLIENT_SKIP) or any(x in p for x in ("/Generated/", "/Tests/", "/Editor/", "/Dev/")):
                continue
            n += 1
            for name, key in domain_ui(p, f.read_text(encoding="utf-8", errors="replace")):
                if key in known:
                    out.append(key, key=key)
                    continue
                why = new_ui_problem(name, key, stems, allowed)
                if why:
                    out.append(why, key=key)
    return n


def new_ui_problem(name, key, stems, allowed):
    """A domain UI class not in the baseline: a copy of a kit part is always red; another is red unless a round file allows it by name."""
    part = copies(name, stems)
    if part:
        return f"{key}: a copy of the kit's {part}: use it (proj_guides/domains/app-tab/kit.md)"
    if name not in allowed:
        return f"{key}: a new domain UI class: use a kit part (kit.md), or the round file allows it «New UI class allowed: {name}»"
    return None


# ---------- 10 path by hand ----------
PATH_CALL = re.compile(r"\b\w*[Rr]outer\w*(?:\??\.\w+)*\??\s*\.\s*(?:Visit|Keep|ReturnTo)\s*\(|\bPageReturned\s*[+-]=")
PATH_ANY_CALL = re.compile(r"\b(\w+)\??\s*\.\s*(?:Visit|Keep|ReturnTo)\s*\(")
PATH_ALIAS = re.compile(r"\b(?:I?Screen|App)?Router\??\s+(\w+)\s*[;=,){]|\bvar\s+(\w+)\s*=\s*[^;]*?[Rr]outer\b[^;]*;")
PATH_STRING = re.compile(r'@?"(?:[^"\\\n]|\\.)*"')
PATH_OWNERS = ("Assets/Framework/Services/Runtime/Ui/Screens/PathPage.cs", "Assets/Framework/Services/Runtime/Navigation/",
               "Assets/Framework/AppShell/Runtime/Router/", "Assets/Framework/Services/Runtime/Ui/Path/PathListView.cs")


def path_by_hand(p, text):
    """[(line, call)] of the router's path calls a runtime file makes by hand (none in the path's owners): on a receiver named
    *router*, or on a name the file declares as a router (an IScreenRouter field, parameter or local) or assigns from one (var r = ...Router...)."""
    if p.startswith(PATH_OWNERS):
        return []
    code = PATH_STRING.sub(lambda m: " " * len(m.group(0)), strip_comments(text, True))
    aliases = {a for m in PATH_ALIAS.finditer(code) for a in m.groups() if a}
    hits = {m.start(): m.group(0) for m in PATH_CALL.finditer(code)}
    for m in PATH_ANY_CALL.finditer(code):
        if m.group(1) in aliases and not any(m.start() < k + len(v) and k < m.end() for k, v in hits.items()):
            hits[m.start()] = m.group(0)
    return [(code.count("\n", 0, k) + 1, re.sub(r"\s+", "", hits[k])) for k in sorted(hits)]


def check_path(out):
    n = 0
    for f in sorted((PROJECT / "Assets/Framework").rglob("*.cs")):
        p = f.relative_to(PROJECT).as_posix()
        if "/Runtime/" not in p or any(x in p for x in ("/Tests/", "/Editor/", "/Dev/")):
            continue
        n += 1
        for line, call in path_by_hand(p, f.read_text(encoding="utf-8", errors="replace")):
            out.append(f"{p}:{line}: {call} by hand: open the page through its skeleton's PathPage (kit.md, skill page-build)",
                       key=f"{p}: {call} (path by hand)")
    return n


# ---------- 10 (back key), 11-14: a global owner's job done by hand ----------
KIT_UI = "Assets/Framework/Services/Runtime/Ui/"


_blanked = {}


def blanked(text):
    """The code with comments and strings blanked (newlines kept), once a text."""
    if text not in _blanked:
        _blanked[text] = PATH_STRING.sub(lambda m: " " * len(m.group(0)), strip_comments(text, True))
    return _blanked[text]


class OwnerRule:
    """One global owner's guard: its regexes over a runtime file's code (comments and strings blanked), the files exempt by path (the
    owner's own), a scope (which files it reads) and a hint. A file's key carries its count, so the baseline is a ratchet."""

    def __init__(self, section, tag, rx, owners, hint, needles, scope=None, skip=None, rules_exempt=False):
        self.section, self.tag, self.rx, self.owners, self.hint, self.needles = section, tag, re.compile(rx), owners, hint, needles
        self.scope = scope or (lambda p, code: True)
        self.rules_exempt = rules_exempt
        self.skip = skip or (lambda m, code: False)

    def owns(self, p):
        return any(p.startswith(o) if o.endswith("/") else p == o for o in self.owners) or (self.rules_exempt and p.endswith("Rule.cs"))

    def hits(self, p, text):
        """{match: [lines]} of the owner's job this file does by hand."""
        if self.owns(p):
            return {}
        if not any(n in text for n in self.needles):
            return {}
        code = blanked(text)
        if not self.scope(p, code):
            return {}
        out = {}
        for m in self.rx.finditer(code):
            if not self.skip(m, code):
                out.setdefault(re.sub(r"\s*([.(<>=?])\s*", r"\1", re.sub(r"\s+", " ", m.group(0))), []).append(code.count("\n", 0, m.start()) + 1)
        return out


def _lone_pointer_up(m, code):
    """A PointerUpEvent is a tap only in a file that tracks no move (a drag, a pinch, a scrub tracks PointerMoveEvent)."""
    return "PointerUpEvent" in m.group(0) and re.search(r"RegisterCallback\s*<\s*PointerMoveEvent\s*>", code) is not None


def _world_scope(p, code):
    """Screen UI code anywhere, and any domain outside the wall's own 3D engine (Wall/Runtime: markers, session, zoom)."""
    return "UnityEngine.UIElements" in code or not p.startswith("Assets/Framework/Wall/Runtime/")


GUIDE_WORLD_FILES = ("Assets/Framework/Wall/Runtime/Panel/World/AzuWorldView.cs", "Assets/Framework/Wall/Runtime/Panel/World/ChosenPlaceGuide.cs")

WORLD_ALWAYS = re.compile(r"AddComponent\s*<\s*UIDocument\s*>|\bworldSpaceSizeMode\b")

GESTURES = "Assets/Framework/Services/Runtime/Gestures/"

OWNER_RULES = (
    OwnerRule("10 path by hand", "back key",
              r"\bKeyCode\s*\.\s*Escape\b|\bescapeKey\b|\bOwnsBackKey\b|(?<=\.)GoBack\s*\(",
              PATH_OWNERS,
              "the Back key and the way back are the router's: the page's PathPage answers Back (kit.md, skill page-build)",
              ("Escape", "escapeKey", "OwnsBackKey", "GoBack")),
    OwnerRule("11 raw controls", "raw control",
              r"\bnew\s+(?:Button|Toggle|Slider|SliderInt|TextField|ScrollView|Clickable)\s*[({]|RegisterCallback\s*<\s*(?:ClickEvent|PointerUpEvent)\s*>",
              # the kit makes the raw controls (MotionGateGuardTests.EveryKitTap owns its taps)
              # (+ one named file whose own pointer read is no tap with a cue: Media's veil close, a scrim with no cue by design like
              # PathListView in MotionGateGuardTests.ClickAllowed; U-KIT-AUDIT2 finding 13; On tap's idle timer left with U-CL-WALL-WORLD)
              # (+ the gesture door: Gesture.Watch reads a finger down and lifted for a client, U-CL-CARD-3-D)
              (KIT_UI, GESTURES, "Assets/Framework/Media/Runtime/Page/MediaGalleryPage.cs"),
              "a raw Unity control or own tap: use the kit part (TsButton, TsIconButton, TsChoice, TsTransport, TsScroll, TsTap.Hook)",
              ("Button", "Toggle", "Slider", "TextField", "ScrollView", "Clickable", "ClickEvent", "PointerUpEvent"),
              skip=_lone_pointer_up),
    OwnerRule("11 raw controls", "cue by hand",
              r"\bUiCueRule\s*\.\s*Decide\s*\(|\bHaptics\s*\.\s*Play\s*\(",
              # the cue door decides and plays (UiCueService in the kit; U-KIT-HAPTIC)
              (KIT_UI,),
              "a cue decided or a vibration played by hand: UiCueService.Play(id) or UiCueService.Haptic(id, kind) (vibration alone)",
              ("Decide", "Haptics")),
    OwnerRule("12 motion read", "motion read",
              r"\bThemeController\s*\.\s*(?:Motion|ReduceCut)\b|\bUiMotion\s*\.\s*MotionNow\s*\(|\breduce_motion\b|\b(?:_reduceMotion|ReduceMotion)\b",
              # the gate and the kit (MotionGateGuardTests owns the kit); the visitor choice's owner; LookKit's pure rules take the gate's
              # answer as an input; the composition root hands the phone's Reduce Motion to the theme
              (KIT_UI, "Assets/Framework/Services/Runtime/Profile/", "Assets/Framework/Services/Runtime/Settings/", LOOKKIT,
               "Assets/Framework/AppShell/Runtime/AppProfileHost.cs"),
              "motion is asked of the one gate: UiMotion.Of(element, kind), never a flag of its own",
              ("Motion", "ReduceCut", "reduce_motion", "reduceMotion"), rules_exempt=True),
    OwnerRule("13 hand scroll", "hand scroll",
              r"(?<=\.)ScrollTo\s*\(|\bscrollOffset\s*=(?!=)",
              # the scroller glides, PathPage puts the page back as you left it
              (KIT + "Page/TsScroll.cs", UI + "Screens/PathPage.cs"),
              "scroll by the kit: TsScroll.GlideTo (a glide) or the page's PathPage Capture/Restore (as you left it)",
              ("ScrollTo", "scrollOffset")),
    OwnerRule("14 world by hand", "world by hand",
              r"AddComponent\s*<\s*UIDocument\s*>|\bworldSpaceSizeMode\b|\btransform\s*\.\s*(?:local)?[Pp]osition\s*=(?!=)"
              r"|\bWorldShowFrameRule\s*\.\s*Project\s*\(|(?<=\.)WorldTo(?:Screen|Viewport)Point\s*\(",
              # the world container (its panels, its layer, its frame) and the app's one screen document
              ("Assets/Framework/Wall/Runtime/Panel/World/WallPanelView.cs", "Assets/Framework/Wall/Runtime/Panel/World/WorldLayer.cs",
               "Assets/Framework/Wall/Runtime/Panel/World/WallPanelFrame.cs", "Assets/Framework/Wall/Runtime/Panel/World/UiDocumentContent.cs",
               "Assets/Framework/AppShell/Runtime/Router/AppScreensHost.cs",
               # an offscreen preview stage drawn to a render texture, not the wall (_world-container.md §19c.6, U-MD10)
               "Assets/Framework/Media/Runtime/Preview/MediaPreviewStage.cs"),
              "what goes on the wall or in the world goes through the world container (PlaceWorldGroup, group.Lay, PagePlace.World)",
              ("UIDocument", "worldSpaceSizeMode", "osition", "Project", "WorldTo"),
              scope=lambda p, code: _world_scope(p, code) or WORLD_ALWAYS.search(code) is not None),
    OwnerRule("14 world by hand", "world call in a client",
              r"\.\s*Lay\s*\(|\bPlacingAids\s*\.|\bWorldLayer\b|\bWorldPiece\b|\bPlaceWorldGroup\b|\bWorldItem\b|\bWorldStage\s*\.|\bPrintSlot\b|\bPagePrint\b|\bStopPrint\s*\(\s*\w",
              # Media calls no world: its item page goes on the wall through the skeleton (TsItemPage.OpenIn -> WorldStage.Lay; U-MD10), its gallery prints through its scroll page (TsScrollPage.Print -> WorldStage.Print; U-MD11)
              (),
              "a Media page hands the item skeleton data (TsItemPage.OpenIn); the world container lays it (WorldOwnerGuardTests.WorldCalls)",
              ("Lay", "PlacingAids", "WorldLayer", "WorldPiece", "PlaceWorldGroup", "WorldItem", "WorldStage", "PrintSlot", "PagePrint", "StopPrint"),
              scope=lambda p, code: p.startswith("Assets/Framework/Media/Runtime/")),
    OwnerRule("14 world by hand", "world line in on tap",
              r"\bWallPanelView\s*\.\s*(?:Make|Spawn)\s*\(|\.\s*(?:Lift|IdlePt|IdleDeg)\s*=(?!=)|\.\s*Line\s*\.|\bDestroy\s*\(\s*\w*[Pp]anel"
              r"|\bUiEffects\s*\.\s*Leave\s*\(|\bEffectDirector\s*\.\s*LoopsTaken\b|\bOnTapDepthRule\s*\.\s*Of\s*\(|\.\s*LineKind\s*=(?!=)|\.\s*HoldGuide\s*\(|\.\s*SetSelected\s*\(",
              # On tap asks one panel (WorldLayer.Of(session).Place(id).Open(PanelAsk)); the lift, the wave, the line, the leave are the container's (U-CL-WALL-WORLD)
              (),
              "On tap hands the container a PanelAsk (WorldLayer.Place(id).Open); it moves nothing in the world (WorldOwnerGuardTests.OnTapWorldLines)",
              ("WallPanelView", "Lift", "IdlePt", "IdleDeg", "Line", "Destroy", "Leave", "LoopsTaken", "OnTapDepthRule", "HoldGuide", "SetSelected"),
              scope=lambda p, code: p.startswith("Assets/Framework/Wall/Runtime/OnTap/")),
    OwnerRule("14 world by hand", "projection in the guide",
              r"\bWorldShowFrameRule\s*\.\s*Project\s*\(|(?<=\.)WorldTo(?:Screen|Viewport)Point\s*\(",
              # the Azu, the chosen frame and the wall's show targets read the layer's one projection pass (WorldLayer.Seen; U-CL-GUIDE-WORLD)
              (),
              "the Azu, the chosen frame and the show targets read WorldLayer.Seen (one projection pass), never project themselves (WorldOwnerGuardTests.GuideProjects)",
              ("Project", "WorldTo"),
              scope=lambda p, code: p in GUIDE_WORLD_FILES or p.startswith("Assets/Framework/Wall/Runtime/Show/")),
    OwnerRule("14 world by hand", "screen root by hand",
              r"(?<=\.)ScreenRoot\s*\(",
              # the world's screen rows have one door (WorldLayers.Root: the world's screen layer, or Screen UI for Azu; U-WORLD-LAYERS-1)
              ("Assets/Framework/Wall/Runtime/Panel/World/WorldLayer.cs", "Assets/Framework/Wall/Runtime/Panel/World/WorldLayers.cs"),
              "a world drawer's screen host is WorldLayers.Root(layer, WorldLayerId.WorldScreen) (under the screen UI) or its declared Screen UI row",
              ("ScreenRoot",)),
    OwnerRule("21 helper by hand", "helper by hand",
              r"\bnew\s+(?:EdgeIndicatorView|TsComet|TsShowFrame|TsHelperArrow|TsHelperFigure|TsMoveArrows)\s*[({]"
              r"|\b(?:EdgeIndicatorView|TsComet|TsShowFrame|TsHelperArrow|TsHelperFigure|TsMoveArrows)\s+\w+\s*(?:\{[^{}]*\}\s*)?=\s*new\s*[({]",
              # the kit builds them: Helpers (Ui/Components/Helpers) and the kit parts that hold one (TsPointLayer, TsRoughFrame)
              (KIT_UI,),
              "a helper built by hand: ask the helpers' owner, Helpers.Show(kind, target, owner) (kit.md «Helpers»)",
              ("EdgeIndicatorView", "TsComet", "TsShowFrame", "TsHelperArrow", "TsHelperFigure", "TsMoveArrows")),
    OwnerRule("22 item by hand", "item by hand",
              r"\bnew\s+SheetMotion\s*\(|(?<=\.)Drag\s*\.\s*TakeFrom\s*\(|\b(?:ItemSplitRule|ItemFullRule|FullViewRule|ItemSeeThroughRule)\b|\bBackInside\s*=(?!=)"
              r"|\b(?:Blurry|Covers)\s*=(?!=)",
              # the item skeleton owns its divider, full view and Back inside (TsItemPage, TsItemPanel; U-KIT-ITEM)
              (KIT_UI,),
              "an item page's divider, full view, See through, ground or Back inside by hand: compose TsItemPage and hand it data (kit.md L5)",
              ("SheetMotion", "TakeFrom", "ItemSplitRule", "ItemFullRule", "FullViewRule", "ItemSeeThroughRule", "BackInside", "Blurry", "Covers")),
    OwnerRule("23 dock head by hand", "dock head by hand",
              r"\b\w*[Dd]ock\s*\.\s*(?:FilterRow|HeadRow|ControlRow|Top)\b|(?<!DockHead)\.(?:FilterRow|ControlRow)\b|\.Top\s*\.\s*(?:Hold|Filters)\s*\(",
              # the dock's head is the kit's (TsSheet: its Top bar In panel; a page seats itself by Seat / SetLine / Panel; U-KIT-DOCKHEAD)
              (KIT_UI,),
              "a page's hand on a dock's head: TsSheet.Seat(page, line) / SetLine / Panel, or its skeleton's SetLine / Panel (kit.md TsSheet)",
              ("FilterRow", "HeadRow", "ControlRow", "Top")),
    OwnerRule("24 card head by hand", "card head by hand",
              r"\bnew\s+TsIconButton\s*\(\s*TsIcons\s*\.\s*(?:Close|Back|Down)\b|\bTsTopBar\s*\.\s*Slot\s*\(\s*TsIcons\s*\.\s*(?:Close|Back|Down)\b"
              r"|\bnew\s+TsChevron\s*\(\s*TsChevron\s*\.\s*(?:Left|Down)\s*,[^,;()]*,"
              r"|\bclass\s+\w*(?:MenuHeader|HeadRow)\b",
              # the card's heads are the kit Top bar's: its Close, Back and Down (U-CL-CARD-2)
              (KIT_UI,),
              "a card head by hand: the card's ✕, ‹ and ⌄ and its menu's head are TsTopBar's (Close, Back, Down; Form InPanel for a menu)",
              ("TsIconButton", "Slot", "TsChevron", "MenuHeader", "HeadRow"),
              scope=lambda p, code: p.startswith("Assets/Framework/Card/")),
    OwnerRule("25 gesture by hand", "pointer capture by hand",
              r"\bCapturePointer\s*\(|\bCaptureMouse\s*\(|\bPointerCaptureHelper\s*\.|\bMouseCaptureController\s*\.",
              # the gesture part owns every finger it keeps (Gesture: swipe, press, pinch-pan, hold-carry; TwoFingerPinch; U-KIT-GESTURE)
              (GESTURES,),
              "a pointer captured by hand: ask the gesture part, Gesture.Swipe / Press / Pinch / Carry (kit.md «Gestures»)",
              ("CapturePointer", "CaptureMouse", "PointerCaptureHelper", "MouseCaptureController")),
    OwnerRule("25 gesture by hand", "finger set by hand",
              r"\bDictionary\s*<\s*int\s*,\s*Vector2\s*>",
              # a screen part that tracks its own fingers: the part's pinch-pan or TwoFingerPinch hold them (world touches are the world container's)
              (GESTURES,),
              "fingers tracked by hand on a screen part: Gesture.Pinch (pinch-pan) or TwoFingerPinch (kit.md «Gestures»)",
              ("Dictionary",),
              scope=lambda p, code: re.search(r"RegisterCallback\s*<\s*Pointer", code) is not None),
)


# ---------- 17: separators (U-KIT-SEP-1) ----------
SEPARATOR_OWNER = "Assets/Framework/Services/Runtime/Ui/Components/Lists/"
SEPARATOR_CS = re.compile(r"\bclass\s+\w*(?:Divider|Separator)\w*\s*:\s*VisualElement\b"
                          r"|\b\w*(?:Divider|Separator)\w*\s*\.\s*style\s*\.\s*(?:height|backgroundColor|border\w*(?:Width|Color))\s*=(?!=)")
SEPARATOR_SELECTOR = re.compile(r"divider|separator")
SEPARATOR_LOOK = re.compile(r"(?:^|;|\s)(?:background-color|border-[a-z-]*(?:width|color)|height)\s*:")


def check_separators(lint, out):
    """A separator drawn outside TsDivider: a C# class or a hand-set look on a divider element, or a divider rule in a runtime sheet."""
    n = 0
    for p in lint.project_files((".cs", ".uss")):
        if p.startswith(SEPARATOR_OWNER) or "/Runtime/" not in p or any(x in p for x in ("/Tests/", "/Editor/", "/Generated/")):
            continue
        text = lint.read(p)
        n += 1
        if p.endswith(".cs"):
            if "Divider" not in text and "Separator" not in text:
                continue
            code = blanked(text)
            for m in SEPARATOR_CS.finditer(code):
                line = code.count("\n", 0, m.start()) + 1
                out.append(f"{p}:{line}: a separator by hand: use TsDivider (kit.md «Lists»; one of its five forms)",
                           key=f"{p}: {re.sub(r'\s+', ' ', m.group(0))} (separator by hand)")
        else:
            code = re.sub(r"/\*.*?\*/", lambda m: re.sub(r"[^\n]", " ", m.group(0)), text, flags=re.S)
            for m in re.finditer(r"([^{}]+)\{([^}]*)\}", code):
                if SEPARATOR_SELECTOR.search(m.group(1)) and SEPARATOR_LOOK.search(m.group(2)):
                    line = code.count("\n", 0, m.start(1) + len(m.group(1)) - len(m.group(1).lstrip())) + 1
                    sel = m.group(1).strip().split("\n")[-1].strip()
                    out.append(f"{p}:{line}: {sel} draws a separator in the sheet: the line is TsDivider's, keep only its place (margin)",
                               key=f"{p}: {sel} (separator by hand)")
    return n


# ---------- 22 (sheets): the item skeleton's selectors (U-WC2-6b) ----------
ITEM_SELECTOR = re.compile(r"\.ts-item-page\b")


def check_item_selectors(lint, out):
    """A runtime sheet outside the kit that styles the item skeleton (its full view, See through, ground): the look is TsItemPage's."""
    n = 0
    for p in lint.project_files((".uss",)):
        if p.startswith(KIT_UI) or "/Runtime/" not in p or any(x in p for x in ("/Tests/", "/Editor/", "/Generated/")):
            continue
        n += 1
        out_item_selectors(p, lint.read(p), out)
    return n


def out_item_selectors(p, text, out):
    code = re.sub(r"/\*.*?\*/", lambda m: re.sub(r"[^\n]", " ", m.group(0)), text, flags=re.S)
    for m in re.finditer(r"([^{}]+)\{", code):
        if ITEM_SELECTOR.search(m.group(1)):
            line = code.count("\n", 0, m.start(1) + len(m.group(1)) - len(m.group(1).lstrip())) + 1
            sel = m.group(1).strip().split("\n")[-1].strip()
            out.append(f"{p}:{line}: {sel} styles the item skeleton: its full view, See through and ground are TsItemPage's (kit.md L5)",
                       key=f"{p}: {sel} (item by hand)")


# ---------- 15-16: icons by function (U-ICONS-1) ----------
ICONS = PROJECT / "Assets/Framework/Services/Runtime/Ui/Components/Icons/"
ICONS_OWNER = "Assets/Framework/Services/Runtime/Ui/Components/Icons/"
_Q = r'"([\w-]*)"'
ICON_POSITIONS = [
    re.compile(r"\bnew\s+(?:TsIcon|TsIconButton|TsAnimatedIcon)\s*\(\s*" + _Q),
    re.compile(r"\b(?:TsIcon|TsIconButton|TsAnimatedIcon)\s+\w+\s*=\s*new\s*\(\s*" + _Q),
    re.compile(r"(?:\.|\b)(?:Animate|AddTool)\s*\(\s*" + _Q),
    re.compile(r"\bCardIconKeys\s*\.\s*Glyph\s*\(\s*" + _Q),
    re.compile(r"\bShowTag\s*\([^;]*?,\s*" + _Q),
    re.compile(r"\bnew\s+ActionDef\s*\(\s*[^,]+,\s*\"[^\"]*\"\s*,\s*" + _Q),
    re.compile(r"\bnew\s+ItemRef\s*\(\s*[^,]+,\s*" + _Q),
]
ICON_ASSIGN = re.compile(r"(?:\b(?:Icon|Glyph|Function|DefaultIcon|OutIcon|WallGlyph|IconKey)|\b\w*(?:[Ii]con|[Gg]lyph|[Mm]ark)\w*\.Key)\s*=(?!=)([^;{},\n]*)")
ICON_UXML = re.compile(r"\b(?:icon|glyph|key)\s*=\s*" + _Q)
ICON_WIDE = [
    re.compile(r"\bTsTransport\s*\.\s*Key\s*\(\s*" + _Q),
    re.compile(r"\b(?:AddOption|AddKind)\s*\([^;]*?,\s*" + _Q + r"\s*\)"),
]
ICON_FIELD = re.compile(r"\b\w*Icons?\s*=(?!=)\s*(?:new\b[^;]*?\{([^;]*?)\}|([^;{}\n]*))")
ICON_SWITCH = re.compile(r"\b(?:\w*Icon\w*|MarkOf)\s*\([^)]*\)\s*=>\s*[^;]*?\bswitch\b([^;]*);")
STRING = re.compile(_Q)


def icon_names():
    """(drawings, functions and aliases, symbols) read from UiIcons.cs and TsIcons.cs."""
    ui = (ICONS / "UiIcons.cs").read_text(encoding="utf-8")
    drawings = {re.sub(r"_\d+$", "", k) for k in re.findall(r'\["([\w-]+)"\]\s*=\s*"<', ui)}
    reg = (ICONS / "TsIcons.cs").read_text(encoding="utf-8")
    consts = dict(re.findall(r"\b(\w+)\s*=\s*\"(\w*)\"", reg))
    functions = {consts[n] for n in re.findall(r"\bF\(\s*(\w+)\s*,", reg) if n in consts}
    drawings |= set(re.findall(r'\["([\w-]+)"\]\s*=\s*\w+', reg)) - functions
    block = re.search(r"Symbols\s*=\s*new\[\]\s*\{([^}]*)\}", reg)
    symbols = set(re.findall(r'"([\w-]+)"', block.group(1))) if block else set()
    return drawings, functions, symbols


def icon_literals(p, text):
    """The string names in icon positions of one file: [(name, line, wide)]; wide = only §15 reads it (U-ICONS-2)."""
    if p.endswith(".uxml"):
        code, hits = text, [(m.group(1), m.start()) for m in ICON_UXML.finditer(text)]
        return [(n, code.count("\n", 0, at) + 1, False) for n, at in hits if n]
    else:
        code = strip_comments(text, True)
        hits = [(m.group(1), m.start()) for rx in ICON_POSITIONS for m in rx.finditer(code)]
        for m in ICON_ASSIGN.finditer(code):
            expr = m.group(1)
            hits += [(s.group(1), m.start()) for s in STRING.finditer(expr)
                     if not re.search(r"(?:[=!]=|\+)\s*$", expr[:s.start()]) and not re.match(r"\s*(?:[=!]=|\+)", expr[s.end():])]
    wide = [(m.group(1), m.start()) for rx in ICON_WIDE for m in rx.finditer(code)]
    for m in ICON_FIELD.finditer(code):
        body, at = m.group(1) if m.group(1) is not None else m.group(2), m.start(1) if m.group(1) is not None else m.start(2)
        wide += [(s.group(1), at + s.start()) for s in STRING.finditer(body or "")
                 if not re.match(r"\s*\]", body[s.end():]) and not re.search(r"(?:[=!]=|\+)\s*$", body[:s.start()])]
    for m in ICON_SWITCH.finditer(code):
        body = m.group(1)
        wide += [(s.group(1), m.start(1) + s.start()) for s in STRING.finditer(body)
                 if not re.match(r"\s*(?:=>|or\b|and\b|,\s*\w+\s*=>)", body[s.end():])]
    out = [(n, code.count("\n", 0, at) + 1, False) for n, at in hits if n]
    seen = {(n, line) for n, line, _ in out}
    for n, at in wide:
        line = code.count("\n", 0, at) + 1
        if n and (n, line) not in seen:
            seen.add((n, line))
            out.append((n, line, True))
    return out


def icon_files(lint):
    picked = []
    for p in lint.project_files((".cs", ".uxml")):
        if p.startswith(ICONS_OWNER) or any(x in p for x in ("/Generated/", "/Tests/", "/Editor/", "/TestKit/", "/DevTools/")):
            continue
        if "/Runtime/" in p or "/Dev/" in p or p.startswith("Assets/Apps/"):
            picked.append((p, lint.read(p)))
    return picked


def check_icons(out, files, section):
    drawings, functions, symbols = icon_names()
    for p, text in files:
        by_name, unknown = [], []
        for name, line, wide in icon_literals(p, text):
            if name in symbols or name in functions:
                continue
            if name in drawings:
                by_name.append((name, line))
            elif not wide:
                unknown.append((name, line))
        if section == 15 and by_name:
            lines = ", ".join(f"{n}@{l}" for n, l in by_name[:8])
            out.append(f"{p}: {len(by_name)} icon(s) by drawing name ({lines}): ask the function (TsIcons.<Function>), kit.md «Icons»",
                       key=f"{p}: icon by name x{len(by_name)} (icon by name)")
        if section == 16:
            for name, line in unknown:
                out.append(f"{p}:{line}: icon \"{name}\" is no function, alias, symbol or drawing (TsIcons.cs)",
                           key=f"{p}: {name} (icon outside the list)")
    return len(files)


# ---------- 18-20: the world's draw order and depth by hand (U-WORLD-LAYERS-0) ----------
WALL_RT = "Assets/Framework/Wall/Runtime"
DEPTH_GUARD = PROJECT / "Assets/Framework/Wall/Tests/EditMode/WorldDepthGuardTests.cs"
STACK_OWNERS = (WALL_RT + "/Rules/World/WorldStackRule.cs", WALL_RT + "/Panel/World/WorldLayers.cs", "Assets/Framework/Services/Runtime/Ui/Screens/ScreenStack.cs")
# WorldStackGuardTests.Write, its lhs widened by nothing, its rhs never a lambda's arrow
ORDER_WRITE = re.compile(r"(?P<decl>\bconst\s+int\s+)?(?P<lhs>[\w.]*\b(?:sortingOrder|SortingOrder|HaloOrder|CoreOrder))\s*(?P<op>[+\-*/]?=)(?![=>])\s*(?P<rhs>[^;]+);")
LAYER_WRITE = re.compile(r"[\w.]*\b(?:renderQueue|sortingLayerName|sortingLayerID|sortingLayer)\s*[+\-*/]?=(?![=>])")
RULE_HEAD = re.compile(r"^(?:WorldStackRule|ScreenStack)\.\w+")


def through_the_rule(rhs):
    """A band or one balanced call of the rule, nothing after it (WorldStackGuardTests.ThroughTheRule)."""
    m = RULE_HEAD.match(rhs)
    if not m:
        return False
    rest = rhs[m.end():].strip()
    if not rest:
        return True
    if rest[0] != "(":
        return False
    depth = 0
    for i, ch in enumerate(rest):
        depth += ch == "("
        if ch == ")":
            depth -= 1
            if depth == 0:
                return i == len(rest) - 1
    return False
# WorldDepthGuardTests.Normal (a turned axis, Vector3.forward, is no normal) + the other spellings of the wall's normal
DEPTH_WRITE = re.compile(r"(?<![\w.])(?!Vector3\.)[A-Za-z_][\w.]*\.forward\s*\*|\*\s*(?!Vector3\.)[A-Za-z_][\w.]*\.forward\b"
                         r"|(?<![\w.])(?:[A-Za-z_][\w.]*\.)?\w*[Nn]ormal\s*\*|\*\s*(?:[A-Za-z_][\w.]*\.)?\w*[Nn]ormal\b"
                         r"|\blocalPosition\s*\.\s*z\s*=(?![=>])")
# screen UI knows no wall: a normal there is a 2D curve's (DemoHandRule)
DEPTH_EXEMPT = (KIT_UI,)
ASSET_DOC = re.compile(r"^--- !u!(\d+) &(-?\d+)[^\n]*\n", re.M)
LINE_RENDERER = "120"


def world_files(lint):
    """Every C# file of the framework and the apps but tests, Editor code and generated code (runtime, Dev demos, DevTools)."""
    return [(p, lint.read(p)) for p in lint.project_files((".cs",)) if not any(x in p for x in ("/Tests/", "/Editor/", "/TestKit/", "/Generated/"))]


def guard_paths(text, name):
    """{path: [allowed lines] or reason} of a Unity guard's `Name` table, `Root + "/x.cs"` keys resolved."""
    root = re.search(r'const string Root = "([^"]+)"', text).group(1)
    body = text.split(name + " =", 1)[1].split("};", 1)[0]
    out = {}
    for key, value in re.findall(r'\[\s*Root\s*\+\s*"([^"]+)"\s*\]\s*=\s*([^\n]*)', body):
        out[root + key] = re.findall(r'"((?:[^"\\]|\\.)*)"', value)
    return out


def guard_owners(text):
    root = re.search(r'const string Root = "([^"]+)"', text).group(1)
    body = text.split("Owners =", 1)[1].split("};", 1)[0]
    return [root + p for p in re.findall(r'Root\s*\+\s*"([^"]+)"', body)]


def order_hits(p, text):
    """{normalised write: [lines]} of the draw orders a file writes by hand (WorldStackGuardTests.Strays, every root)."""
    if p in STACK_OWNERS or not any(n in text for n in ("ortingOrder", "HaloOrder", "CoreOrder", "renderQueue", "sortingLayer")):
        return {}
    code, out = blanked(text), {}
    for m in ORDER_WRITE.finditer(code):
        rhs = re.sub(r"\s+", " ", m.group("rhs").strip())
        line = re.sub(r"\s+", " ", m.group("lhs") + " = " + rhs)
        if m.group("decl") and m.group("op") == "=" and through_the_rule(rhs):
            continue
        out.setdefault(line, []).append(code.count("\n", 0, m.start()) + 1)
    for m in LAYER_WRITE.finditer(code):
        out.setdefault(re.sub(r"\s+", "", m.group(0)), []).append(code.count("\n", 0, m.start()) + 1)
    return out


def depth_hits(p, text, owners):
    """{offset: [lines]} of the offsets along the wall's normal a file writes by hand (WorldDepthGuardTests.Strays, every root)."""
    if p in owners or p.startswith(DEPTH_EXEMPT) or not any(n in text for n in ("forward", "ormal", "localPosition")):
        return {}
    code, out = blanked(text), {}
    for m in DEPTH_WRITE.finditer(code):
        out.setdefault(re.sub(r"\s+", "", m.group(0)), []).append(code.count("\n", 0, m.start()) + 1)
    return out


def check_world_order(lint, out, files=None):
    """18: a sortingOrder (or Sorting/Halo/Core Order) written outside the owners (a const alias only as one band or balanced call of
    the rule), or any renderQueue / sorting layer write; the baseline's §18 lines are the only exceptions."""
    files = files if files is not None else world_files(lint)
    for p, text in files:
        for line, at in order_hits(p, text).items():
            out.append(f"{p}:{at[0]}: {line} x{len(at)}: a draw order of its own; world: WorldLayers.Seat; screen documents: ScreenStack.Seat (U-WORLD-LAYERS-1); _app-tab 4b",
                       key=owner_key(p, line, len(at), "world order by hand"))
    return len(files)


FRAME_TAKEN = re.compile(r"\b(\w+)\s*=(?![=>])[^;]*\bMarkerSpawnRoot\b")
FRAME_AXIS = r"\s*\.\s*(?:forward|right|up|rotation)\b"
FRAME_SPELLED = re.compile(r"(?<![\w.])transform\s*\.\s*forward\b|\bFaces\s*\.\s*Root" + FRAME_AXIS + r"|\bnew\s+WallPanelFrame\s*\([^;]*\bMarkerSpawnRoot\b")


def frame_rules(text):
    """(scopes, owners and allowed) of WorldDepthGuardTests' FrameScopes, FrameOwners and FrameAllowed, Root/Dev resolved."""
    consts = dict(re.findall(r'const string (Root|Dev) = "([^"]+)"', text))

    def table(name):
        body = text.split(name + " =", 1)[1].split("};", 1)[0]
        return [consts[c] + p for c, p in re.findall(r'(Root|Dev)\s*\+\s*"([^"]+)"', body)]
    return tuple(table("FrameScopes")), set(table("FrameOwners")) | set(table("FrameAllowed"))


def frame_hits(p, text, scopes, exempt):
    """{read: [lines]} of the spawn root's axes a world drawer reads itself (WorldDepthGuardTests.FrameStrays): its wall frame is
    its face (WallFaces, U-WORLD-FACES)."""
    if not p.startswith(scopes) or p in exempt or not any(n in text for n in ("MarkerSpawnRoot", "forward", "Faces")):
        return {}
    code, out = blanked(text), {}
    for m in FRAME_SPELLED.finditer(code):
        out.setdefault(re.sub(r"\s+", "", m.group(0))[:60], []).append(code.count("\n", 0, m.start()) + 1)
    names = {"MarkerSpawnRoot"} | {m.group(1) for m in FRAME_TAKEN.finditer(code)}
    read = re.compile(r"\b(?:" + "|".join(sorted(map(re.escape, names))) + ")" + FRAME_AXIS)
    for m in read.finditer(code):
        out.setdefault(re.sub(r"\s+", "", m.group(0)), []).append(code.count("\n", 0, m.start()) + 1)
    return out


def check_world_depth(lint, out, files=None):
    """19: an offset along the wall's normal (x.forward *, * x.forward, x.Normal *, normal *, localPosition.z =) outside WorldDepth and
    the depth owners WorldDepthGuardTests names (and its allowed files); and a world drawer reading the spawn root's axes for its wall
    frame instead of its face (FrameStrays, U-WORLD-FACES)."""
    files = files if files is not None else world_files(lint)
    text = DEPTH_GUARD.read_text(encoding="utf-8")
    owners = set(guard_owners(text)) | set(guard_paths(text, "Allowed"))
    scopes, exempt = frame_rules(text)
    for p, code in files:
        for hit, at in depth_hits(p, code, owners).items():
            out.append(f"{p}:{at[0]}: {hit} x{len(at)}: a distance from the wall of its own; use WorldDepth (Off, OnWall, Cm, Lifted)",
                       key=owner_key(p, hit, len(at), "world depth by hand"))
        for hit, at in frame_hits(p, code, scopes, exempt).items():
            out.append(f"{p}:{at[0]}: {hit} x{len(at)}: the spawn root's axis as a wall frame; stand on the face (MarkerView.Face, WorldPiece.Wall, WallFaces)",
                       key=owner_key(p, hit, len(at), "world depth by hand"))
    return len(files)


_SEATERS = {}


def seats_its_line(text):
    """True when code (comments and strings blanked) seats a LineRenderer it names through the door: WorldLayers.Seat(<that renderer>."""
    code = blanked(text)
    names = set(re.findall(r"\bLineRenderer\s+(\w+)", code)) | set(re.findall(r"(\w+)\s*=\s*[\w.]*GetComponent(?:InChildren)?<LineRenderer>", code))
    return any(re.search(r"\bWorldLayers\.Seat\(\s*" + re.escape(n) + r"\b", code) for n in names)


def seats(guid):
    """True when the C# script of this guid seats its own LineRenderer through the door (seats_its_line; U-WORLD-LAYERS-1)."""
    if not _SEATERS:
        for meta in (PROJECT / "Assets/Framework").rglob("*.cs.meta"):
            g = re.search(r"^guid: (\w+)", meta.read_text(encoding="utf-8", errors="replace"), re.M)
            if g:
                _SEATERS[g.group(1)] = seats_its_line(meta.with_suffix("").read_text(encoding="utf-8", errors="replace"))
    return _SEATERS.get(guid, False)


def asset_hits(text):
    """{what: count} of the orders a scene or prefab saves: a non-zero sorting order or layer (also as a prefab override), a LineRenderer
    (the lines' order is code's) unless a script on its GameObject seats it (WorldLayers.Seat)."""
    heads = list(ASSET_DOC.finditer(text))
    docs = [(m.group(1), m.group(2), text[m.end():n.start() if n else len(text)]) for m, n in zip(heads, heads[1:] + [None])]
    names = {fid: (re.search(r"^  m_Name: ?(.*)$", body, re.M) or [None, ""])[1].strip() for cls, fid, body in docs if cls == "1"}
    seated = set()
    for cls, fid, body in docs:
        go, script = re.search(r"^  m_GameObject: \{fileID: (-?\d+)", body, re.M), re.search(r"^  m_Script: \{fileID: -?\d+, guid: (\w+)", body, re.M)
        if cls == "114" and go and script and seats(script.group(1)):
            seated.add(go.group(1))
    out = {}

    def add(what):
        out[what] = out.get(what, 0) + 1

    for cls, fid, body in docs:
        go = re.search(r"^  m_GameObject: \{fileID: (-?\d+)", body, re.M)
        name = names.get(go.group(1), "") if go else ""
        name = name or "(unnamed)"
        for prop in ("m_SortingOrder", "m_SortingLayerID", "m_SortingLayer"):
            v = re.search(rf"^  {prop}: (-?\d+)\s*$", body, re.M)
            if v and int(v.group(1)) != 0:
                add(f"{name} {prop} {v.group(1)}")
        for prop, v in re.findall(r"propertyPath: (m_SortingOrder|m_SortingLayerID|m_SortingLayer)\s*\n\s*value: (-?\d+)", body):
            if int(v) != 0:
                add(f"{name} override {prop} {v}")
        if cls == LINE_RENDERER and not (go and go.group(1) in seated):
            add(f"{name} LineRenderer saved")
    return out


def check_order_in_assets(lint, out):
    """20: a scene or prefab under the framework or the apps that saves a draw order (see asset_hits)."""
    n = 0
    for p in lint.project_files((".prefab", ".unity")):
        if "/Tests/" in p:
            continue
        n += 1
        text = (PROJECT / p).read_text(encoding="utf-8", errors="replace")
        if "m_Sorting" not in text and "!u!120 " not in text:
            continue
        for what, count in asset_hits(text).items():
            out.append(f"{p}: {what} x{count}: a draw order saved in an asset; the order is code's (WorldStackRule; screen documents: ScreenStack)",
                       key=owner_key(p, what, count, "order in assets"))
    return n


def owner_key(p, match, n, tag):
    return f"{p}: {match} x{n} ({tag})"


def check_owner_rule(rule, out, files):
    for p, text in files:
        for match, lines in rule.hits(p, text).items():
            out.append(f"{p}:{lines[0]}: {match} x{len(lines)} (lines {', '.join(map(str, lines[:8]))}): {rule.hint}",
                       key=owner_key(p, match, len(lines), rule.tag))
    return len(files)


PRINT_RULE = OwnerRule("26 print path by hand", "print by hand",
                       r"\bScreenCapture\s*\.\s*Capture\w*\s*\(",
                       # the one print path: the Game view at 1x, as the phone shows it (U-KIT-GLASS-SEEN)
                       ("Assets/Framework/TestKit/PlayMode/ScreenPrint.cs",),
                       "a print taken by hand: ScreenPrint.Take() / ScreenPrint.Save(...) (1x, the phone's pixels; 2x hid the glass fault)",
                       ("ScreenCapture",))


def test_files(lint):
    return [(p, lint.read(p)) for p in lint.project_files((".cs",)) if "/Tests/" in p or "/TestKit/" in p]


# ---------- 27 look argument outside the kit (U-KIT-ONE-LOOK) ----------
LOOK_OWNERS = (KIT_UI, "Assets/Framework/Services/LookKit/", "Assets/Framework/Services/Dev/ComponentGallery/Options/")
_NOT_EQ = r"\s*=(?![=>])"
# (member named in the finding, regex over one blanked line); a line counts once, for the first member that matches
LOOK_MEMBERS = (
    ("new TsNavBar.Look", re.compile(r"\bnew\s+TsNavBar\s*\.\s*Look\b"
                                     r"|\bTsNavBar\s*\.\s*Look\s+\w+\s*(?:\([^()]*\))?\s*(?:=>|=)\s*new\s*\(\s*\)")),
    ("WorldLook()", re.compile(r"\bWorldLook\s*\(")),
    ("Show(look, ..)", re.compile(r"\.\s*Show\s*\(\s*(?:look|(?:TsNavBar\s*\.\s*)?\w*Look\s*\([^()]*\))\s*,")),
    ("ItemLook token", re.compile(r"\b(?:IconToken|ChosenToken|ChosenWordsToken|DiscInkToken)" + _NOT_EQ)),
    ("OverMedia =", re.compile(r"\bOverMedia" + _NOT_EQ)),
    ("TsPanelBar.OverMedia arg", re.compile(r"[(,]\s*TsPanelBar\s*\.\s*OverMedia\b\s*[,)]")),
    ("Form = FormChecked", re.compile(r"\bForm\s*=\s*ButtonStateRule\s*\.\s*FormChecked\b")),
    # Ink is the content's colour token (a block family's, from data: the TsText.Ink contract, U-KIT-LAYERS-2 C1/K1), not a look argument
    ("bar/divider Paper =", re.compile(r"\b_?(?:\w*[Bb]ar|\w*[Dd]ivider|[Ll]ine)\s*\.\s*Paper" + _NOT_EQ)),
    ("badge Glass =", re.compile(r"\b_?\w*[Bb]adge\s*\.\s*Glass" + _NOT_EQ)),
    ("field Material =", re.compile(r"\b_?\w*[Ff]ield\s*\.\s*Material" + _NOT_EQ)),
    ("bar Surface =", re.compile(r"\bSurface\s*=\s*TsPanelBar\s*\.")),
)
# a kit part's object initializer: new TsDivider(..) { Ink = .. }, new TsBadge(..) { Glass = .. }, new TsField(..) { Material = .. }
LOOK_INITS = (("TsDivider", "divider Paper =", re.compile(r"\bPaper" + _NOT_EQ)),
              ("TsBadge", "badge Glass =", re.compile(r"\bGlass" + _NOT_EQ)),
              ("TsField", "field Material =", re.compile(r"\bMaterial" + _NOT_EQ)))


def _balanced(code, i, open_, close):
    """The index after the bracket that closes code[i] (an open_), or len(code)."""
    depth = 0
    for j in range(i, len(code)):
        if code[j] == open_:
            depth += 1
        elif code[j] == close:
            depth -= 1
            if depth == 0:
                return j + 1
    return len(code)


def look_scanned(p):
    return p.endswith(".cs") and not p.startswith(LOOK_OWNERS) and not any(x in p for x in ("/Tests/", "/TestKit/", "/Generated/"))


def look_args(p, text):
    """{member: [lines]} of the kit look members a file outside the kit sets (comments and strings blanked); a line counts once."""
    if not look_scanned(p):
        return {}
    code = blanked(text)
    seen = {}
    for i, ln in enumerate(code.split("\n"), 1):
        for member, rx in LOOK_MEMBERS:
            if rx.search(ln):
                seen[i] = member
                break
    for part, member, rx in LOOK_INITS:
        for m in re.finditer(r"\bnew\s+" + part + r"\b\s*", code):
            k = m.end()
            if k < len(code) and code[k] == "(":
                k = _balanced(code, k, "(", ")")
            k += len(code[k:]) - len(code[k:].lstrip())
            if k >= len(code) or code[k] != "{":
                continue
            body_end = _balanced(code, k, "{", "}")
            for a in rx.finditer(code, k, body_end):
                seen.setdefault(code.count("\n", 0, a.start()) + 1, member)
    out = {}
    for line in sorted(seen):
        out.setdefault(seen[line], []).append(line)
    return out


def check_look_args(lint, out):
    """27: a kit look member set outside the kit; demo pages are read (only the gallery's Options/ sheets may)."""
    n = 0
    for p in lint.project_files((".cs",)):
        if not look_scanned(p):
            continue
        n += 1
        for member, lines in look_args(p, lint.read(p)).items():
            out.append(f"{p}:{lines[0]}: {member} x{len(lines)} (lines {', '.join(map(str, lines[:8]))}): a look argument outside the kit; "
                       "the look is the kit default (fix it at its App-tab owner: token, kit component, kind; U-KIT-ONE-LOOK)",
                       key=owner_key(p, member, len(lines), "look argument"))
    return n


# ---------- 27 one look value (U-KIT-ONE-LOOK, THE look rule): a call's literal look argument, the glass opacity copied ----------
# a kit part's call (new TsX(..) {..}, TsX.M(..)) given a look by literal: a colour, a theme token's name, an opacity number; a variable is
# data (a colour read from authored data), a kit constant (TsFade.StartRamp, TsDivider.Track) a kind. The kit is read too (inside the kit too).
LITERAL_LOOK = re.compile(r"new\s+Color(?:32)?\s*\(|\bColor\s*\.\s*(?:white|black|clear|red|green|blue|yellow|grey|gray|cyan|magenta)\b"
                          r"|\"#[0-9A-Fa-f]{3,8}\"|\"rgba?\(|\"--ts-[a-z0-9-]+\""
                          r"|\b(?:opacity|alpha)\s*:\s*-?[0-9.]+f?\b|\b(?:Opacity|Alpha)\s*=(?![=>])\s*-?[0-9.]+f?\b")
KIT_CALL = re.compile(r"\b(new\s+Ts\w+(?=\s*[({])|Ts\w+\s*\.\s*\w+(?=\s*\())\s*")
LITERAL_OWNERS = ("Assets/Framework/Services/Dev/ComponentGallery/Options/",)


def literal_scanned(p):
    return p.endswith(".cs") and not p.startswith(LITERAL_OWNERS) and not any(x in p for x in ("/Tests/", "/TestKit/", "/Editor/", "/Generated/"))


def literal_look_args(p, text):
    """{call: [lines]} of the kit part calls given a literal look (colour, token name, opacity) as an argument or in their initializer."""
    if not literal_scanned(p):
        return {}
    code = strip_comments(text, True)
    seen = {}
    for m in KIT_CALL.finditer(code):
        k = m.end()
        end = _balanced(code, k, "(", ")") if code[k] == "(" else k
        j = end + len(code[end:]) - len(code[end:].lstrip())
        if m.group(1).startswith("new") and j < len(code) and code[j] == "{":
            end = _balanced(code, j, "{", "}")
        a = LITERAL_LOOK.search(code, k, end)
        if a:
            seen.setdefault(code.count("\n", 0, a.start()) + 1, re.sub(r"\s+", " ", m.group(1)) + "(" + a.group(0).strip() + ")")
    out = {}
    for line in sorted(seen):
        out.setdefault(seen[line], []).append(line)
    return out


GLASS_A, GLASS_TINT, INVERSE_TINT = "--ts-surf-glass-a", "--ts-surf-glass-tint", "--ts-surf-tone-inverse"
RGB = re.compile(r"rgba?\(\s*([\d.]+)\s*,\s*([\d.]+)\s*,\s*([\d.]+)\s*(?:,\s*([\d.]+)\s*)?\)")
CS_COLOUR = re.compile(r"new\s+Color\s*\(\s*([\d.]+)f?\s*,\s*([\d.]+)f?\s*,\s*([\d.]+)f?\s*,\s*([\d.]+)f?\s*\)")
HEX8 = re.compile(r"#([0-9A-Fa-f]{6})([0-9A-Fa-f]{2})")


def resolved(d, v):
    for _ in range(8):
        r = re.fullmatch(r"\s*var\((--[\w-]+)\)\s*", v or "")
        if not r:
            break
        v = d.get(r.group(1), "")
    return v or ""


def glass_of_looks(looks=None):
    """{look: ({(r, g, b) 0-255: the glass tint}, the glass opacity)} from the generated theme sheet."""
    out = {}
    for look, d in (looks or look_vars()).items():
        try:
            a = float(resolved(d, d.get(GLASS_A, "")))
        except ValueError:
            continue
        m = RGB.fullmatch(resolved(d, d.get(GLASS_TINT, "")).strip())
        if m:
            out[look] = ({tuple(round(float(x)) for x in m.groups()[:3])}, a)
    return out


def is_glass(rgb, a, glasses):
    """The look whose glass (a tint at the glass opacity) this colour copies, or None."""
    for look, (tints, alpha) in glasses.items():
        if a is not None and abs(a - alpha) < 0.006 and any(all(abs(x - y) <= 1 for x, y in zip(rgb, t)) for t in tints):
            return look
    return None


CS_FACE_STRING = re.compile(r"\"\s*(rgba\([^\"]*\)|#[0-9A-Fa-f]{8})\s*\"")


def copied_glass(p, text, glasses, sheet=False):
    """[(line, what)] of the glass (its tint at its look's opacity) written as a literal colour. In the generated sheet: a token other than the
    glass's own holding it (a derived face copying the number), or the inverse tint with an opacity of its own. In a sheet: a face's value
    (background-color, a --*face, -unity-background-image-tint-color). In C#: a Color, or a string that is one colour (not a shadow's text)."""
    hits = []
    if sheet:
        for i, ln in enumerate(text.split("\n"), 1):
            m = re.match(r"\s*(--[\w-]+)\s*:\s*([^;]+);", ln)
            if not m or m.group(1) in (GLASS_A, GLASS_TINT):
                continue
            c = RGB.fullmatch(m.group(2).strip())
            if not c or c.group(4) is None:
                continue
            if m.group(1) == INVERSE_TINT:
                if float(c.group(4)) < 1:
                    hits.append((i, f"{m.group(1)}: {m.group(2).strip()} (the inverse tint with its own opacity)"))
                continue
            look = is_glass(tuple(float(x) for x in c.groups()[:3]), float(c.group(4)), glasses)
            if look:
                hits.append((i, f"{m.group(1)}: {m.group(2).strip()} ({look}'s glass)"))
        return hits
    code = strip_comments(text, p.endswith(".cs"))
    if p.endswith(".uss"):
        values = [(m.start(2), m.group(2).strip()) for m in re.finditer(r"(?:^|[{;])\s*(background-color|--[\w-]*face|-unity-background-image-tint-color)\s*:\s*([^;}\n]+)", code, re.M)]
    else:
        values = [(m.start(), m.group(0)) for m in CS_COLOUR.finditer(code)] + [(m.start(1), m.group(1)) for m in CS_FACE_STRING.finditer(code)]
    for at, v in values:
        c, h = (RGB.fullmatch(v) or CS_COLOUR.fullmatch(v)), HEX8.fullmatch(v)
        if c and c.group(4) is not None:
            scale = 255.0 if v.startswith("new") else 1.0
            look = is_glass(tuple(float(x) * scale for x in c.groups()[:3]), float(c.group(4)), glasses)
        elif h:
            look = is_glass(tuple(int(h.group(1)[i:i + 2], 16) for i in (0, 2, 4)), int(h.group(2), 16) / 255, glasses)
        else:
            look = None
        if look:
            hits.append((code.count("\n", 0, at) + 1, f"{v} ({look}'s glass)"))
    return sorted(hits)


def glass_cells(text):
    """The valores level-1 rows with a `glass` cell: a token derived as the one glass copies its opacity (only the glass tokens hold it)."""
    rows = []
    for i, line in enumerate(text.split("\n"), 1):
        m = re.match(r"^\|\s*`(--ts-[a-z0-9-]+)`\s*\|\s*1\s*\|[^|]*\|(.*)\|\s*$", line.rstrip("\r"))
        if m and any(v.strip().strip("`") == "glass" for v in m.group(2).split("|")):
            rows.append((i, m.group(1)))
    return rows


def check_one_look_value(lint, out):
    """27: a kit part called with a literal look (the kit too, demo pages and clients), and the glass opacity written anywhere but its token."""
    n = 0
    for p in lint.project_files((".cs",)):
        if not literal_scanned(p):
            continue
        n += 1
        for call, lines in literal_look_args(p, lint.read(p)).items():
            out.append(f"{p}:{lines[0]}: {call} x{len(lines)} (lines {', '.join(map(str, lines[:8]))}): a literal look argument to a kit part; "
                       "use the part as it is (its look is its kit default: token, kind; U-KIT-ONE-LOOK)",
                       key=owner_key(p, call, len(lines), "look argument"))
    glasses = glass_of_looks()
    if not glasses:
        out.append(f"{GEN_USS.relative_to(PROJECT).as_posix()}: no look's {GLASS_A} / {GLASS_TINT} read (precondition)", key="glass precondition (look value copied)")
        return n
    gen = GEN_USS.relative_to(PROJECT).as_posix()
    for line, what in copied_glass(gen, GEN_USS.read_text(encoding="utf-8"), glasses, sheet=True):
        out.append(f"{gen}:{line}: {what}: the glass opacity copied into another token; read {GLASS_TINT} at {GLASS_A} (SurfaceRule.TryGlass)",
                   key=f"{gen}: {what.split(':')[0]} (look value copied)")
    for line, token in glass_cells(VALORES.read_text(encoding="utf-8")):
        out.append(f"proj_guides/domains/app-tab/valores.md:{line}: {token}: a `glass` cell derives a token that copies the glass opacity; "
                   f"the faces read {GLASS_TINT} at {GLASS_A}", key=f"valores.md: {token} (look value copied)")
    for p in lint.project_files((".cs", ".uss")):
        if any(x in p for x in ("/Generated/", "/Tests/", "/TestKit/")):
            continue
        n += 1
        for line, what in copied_glass(p, lint.read(p), glasses):
            out.append(f"{p}:{line}: {what}: the glass opacity written outside its token; read {GLASS_TINT} at {GLASS_A}",
                       key=f"{p}: {what} (look value copied)")
    return n



# ---------- 27 look key (U-KIT-ONE-LOOK, THE look rule): a kit part given a look by key (a look string, a look const or enum) ----------
# A kit part's look is its kit default; a page, a client, a demo page and a kit part built from kit parts pass it content, role, data and
# state only. LOOK_KEYS names, per kit part and member (a constructor/method parameter or a settable property, case blind), the look keys it
# must not be given; the keys come from the kit's own lists (read from the kit source, never copied here). A key given as a string literal
# or as a kit const (TsCommandRows.Floors) is red; a variable is data (authored, or the visitor's choice). ROLE_KEYS: the members read and
# kept allowed, each with why it is a role (what the part is for, where it sits), not a look. Fix: drop the key (the part's default);
# a role the kit lacks is added to the kit first (THE look rule, __AI_worker.md §3).
LOOK_KEYS = (
    # (part[.method], member, the look keys: kit lists or 'key's, `&` keeps the common keys, `-` drops keys; why it is a look)
    ("TsPanel", "kind", "TsSurface.Kinds - 'nested'", "every surface kind draws the one glass (SurfaceRule.OneGlass); a kind only "
     "picks its own edge and shadow (nested = a surface inside a surface: a role)"),
    ("TsPanel", "size", "TsPanel.Sizes", "the panel's padding and radius step"),
    ("TsSurface.Wear", "kind", "TsSurface.Kinds - 'nested'", "as TsPanel kind; outside the kit only (KIT_LOOK_OWN)"),
    ("TsSurface.Wear", "size", "TsSurface.Sizes", "the surface's radius step; outside the kit only (KIT_LOOK_OWN)"),
    ("TsIconButton", "kind", "TsIconButton.Kinds & TsSurface.Kinds", "glass / solid = the disc's surface (main and plain: roles)"),
    ("TsIconButton", "size", "TsIconButton.Sizes", "the disc's size step (where it sits is its Context: a role)"),
    ("TsButton", "size", "TsButton.Sizes", "the button's height step"),
    ("TsAvatarButton", "size", "AvatarBadgeRule.Sizes", "the avatar's size step (where it sits is its slot, AvatarSlots: a role)"),
    ("TsSegmented", "selected", "TsSegmented.Selections", "how the chosen key is drawn (thumb, fill, per look)"),
    ("TsSegmented", "size", "TsSegmented.Sizes", "the control's height step"),
    ("TsField", "size", "TsField.Sizes", "the field's height step"),
    ("TsField", "lift", "TsField.Lifts", "the field's shadow"),
    ("TsVeil", "form", "TsVeil.Forms", "the veil's surface (glass, scrim)"),
    ("TsRingMark", "size", "TsRingMark.Sizes", "the mark's size step"),
    ("TsStatusDot", "size", "TsStatusDot.Sizes", "the dot's size step"),
    ("TsText", "size", "TsText.Sizes", "a size step over the role's own size (the role owns the text's look)"),
    ("TsNotice", "look", "TsNotice.Looks", "how the notice is drawn (disc, edge, tile)"),
    ("TsPanelBar", "surface", "TsPanelBar.Gradient TsPanelBar.Opaque TsPanelBar.Glass", "the bar's surface (over-media: the look member "
     "rule above; page, floating, auto: roles)"),
    ("TsTopBar", "surface", "TsPanelBar.Gradient TsPanelBar.Opaque TsPanelBar.Glass", "as TsPanelBar surface (its band's)"),
    ("TsNavBar", "shape", "TsNavBar.Shapes", "floating or full width"),
    ("TsNavBar", "fill", "TsNavBar.Fills", "the bar's surface"),
    ("TsNavBar", "indicator", "TsNavBar.Indicators", "how the chosen item is drawn (the decided cradle, AT-250)"),
    ("TsCommandRows", "form", "TsCommandRows.Floors TsCommandRows.Banded", "how the rows are drawn (one: a single row, world: on the wall: roles)"),
    ("TsMediaTile", "size", "TsMediaTile.Sizes", "the tile's size step"),
)
# a part's own file sets its own members (its default, its roles): the owner, not a client
# kit parts whose look member the kit itself sets: the surface owner's own mechanism (a kit part wears its kind there, its default)
KIT_LOOK_OWN = ("TsSurface.Wear",)
ROLE_KEYS = (
    # (part, member, why it stays an input: a role, data or state)
    ("TsButton", "kind", "main / tonal / glass / outline / text / positive / cta = the button's role in its dialog (main act, second act, "
     "neutral act, quiet act, yes, call to action); the kit owns each role's look"),
    ("TsIconButton / TsButton / TsAvatarButton", "Minor, Lead", "the part's role, which owns its size: a control of a part's frame, "
     "an act in a row or a notice, Azu in a bar (Minor); the lead act of a player or panel, Azu speaking (Lead)"),
    ("TsIconButton", "kind main / plain, context, face", "the page's main act, a bare icon in a row; where it sits (chrome, field, head); "
     "the On tap balloon"),
    ("TsPanel / TsSurface", "kind nested", "a surface inside a surface: the one glass + its sunk shading (29 Dec)"),
    ("TsChevron", "form", "primary / secondary = the main open act or a row's quiet hint (its role in the hierarchy, like TsButton kind)"),
    ("TsDots", "shape", "steps / round = a flow's steps (with its count) or a pager's pages"),
    ("TsTimeline", "look", "lanes / events / periods = the data's shape (parallel tracks, dated events, spans)"),
    ("TsChip", "kind", "filter / suggestion = what the chip does"),
    ("TsStatusDot", "kind, tone", "what the dot marks (status, wall, family...) and its state"),
    ("TsField", "kind, context", "text / search / button = what the field takes; content / chrome = where it sits"),
    ("TsBadge", "form", "tag / soon / caption / wall / strong / count = what the badge says"),
    ("TsProgress", "shape", "bar / segments / time = what it measures (a part, n of m steps, a media time)"),
    ("TsScreen", "form", "page / paper / sheet / over = which screen it is (the skeleton)"),
    ("TsBackdrop", "kind", "start / figure / words / panel = what stands behind"),
    ("TsFade", "stops", "the named ramp of the place it fades (StartRamp): its stops are the token's"),
    ("TsChoice", "layout", "list / grid = text choices or picture choices (the content)"),
    ("TsSheet", "stop, form", "the sheet's state (peek, half, full) and whether it is a dock"),
    ("TsBubble", "tail, who", "where the speaker is and who speaks (data)"),
    ("TsText / TsMark", "role", "the text's role (title, body, chip, caption...): the role owns its look"),
    ("TsNotice", "kind, status", "system / toast = where it shows; info / warn / ok = its state"),
    ("TsTopBar", "form", "row / large / in-panel / pinned = where the bar sits (a page head, a list head, a panel head, pinned)"),
    ("TsPanelBar / TsTopBar", "surface page / floating / auto, side", "the bar heads a page, floats, follows its place; top / bottom"),
    ("TsMediaTile", "shape", "square / big / wide / tall = the tile's place in the mosaic (data)"),
    ("TsShowFrame", "look", "show / scan / target = what the frame is for"),
    ("TsDivider", "form", "base / light / symbol / tiles / important line = the separator's place in the text (a section, a pause, a chapter)"),
    # not yet a look key: TsText weight (bold / regular): text weight is U-KIT-TYPE-WEIGHT's (this round's Out); it joins LOOK_KEYS there
)
LOOK_KEY_EXEMPT = ("/Tests/", "/TestKit/", "/Generated/", "/Editor/")
LOOK_KEY_OWNERS = ("Assets/Framework/Services/Dev/ComponentGallery/Options/",)
_ARRAY = re.compile(r"\bstatic\s+readonly\s+string\s*\[\]\s+(\w+)\s*=\s*(?:new\s*(?:string)?\s*\[\]\s*)?(\{[^}]*\}|[\w.]+)\s*;")
_CONST = re.compile(r"\bconst\s+string\s+([^;]+);")
_kit_source = {}


def kit_classes():
    """{class: its source text} of the kit (Services/Runtime/Ui), once."""
    if not _kit_source:
        for f in sorted((PROJECT / KIT_UI).rglob("*.cs")):
            text = strip_comments(f.read_text(encoding="utf-8", errors="replace"), True)
            for m in re.finditer(r"\b(?:class|struct)\s+(\w+)", text):
                _kit_source.setdefault(m.group(1), text)
    return _kit_source


def text_consts(text):
    """{(class, name): value} of a C# text's string consts, each under the class that declares it."""
    out = {}
    classes = [(m.start(), m.group(1)) for m in re.finditer(r"\b(?:class|struct)\s+(\w+)", text)]
    for m in _CONST.finditer(text):
        owner = [c for at, c in classes if at < m.start()]
        if not owner:
            continue
        for d in re.finditer(r"(\w+)\s*=\s*(\"(?:[^\"\\]|\\.)*\")", m.group(1)):
            out.setdefault((owner[-1], d.group(1)), d.group(2)[1:-1])
    return out


def kit_consts():
    """{(class, name): value} of the kit's string consts."""
    out = {}
    for text in set(kit_classes().values()):
        for k, v in text_consts(text).items():
            out.setdefault(k, v)
    return out


def kit_list(cls, name, consts, depth=0):
    """A kit list's keys (Class.Name: a static string[] or a const), read from the kit source."""
    if (cls, name) in consts:
        return [consts[(cls, name)]]
    text = kit_classes().get(cls, "")
    for m in _ARRAY.finditer(text):
        if m.group(1) != name:
            continue
        body = m.group(2)
        if not body.startswith("{"):
            c, _, n = body.rpartition(".")
            return kit_list(c or cls, n, consts, depth + 1) if depth < 4 else []
        keys = []
        for v in re.findall(r"\"((?:[^\"\\]|\\.)*)\"|([\w.]+)", body[1:-1]):
            if v[0] or not v[1]:
                keys.append(v[0])
            else:
                c, _, n = v[1].rpartition(".")
                keys += kit_list(c or cls, n, consts, depth + 1) if depth < 4 else []
        return keys
    return None


def look_keys_of(spec, consts):
    """The look keys a LOOK_KEYS spec names: `A.B C.D` (a union), `X & Y` (the common keys), `X - Y` (X without Y). A list the kit no longer
    has raises: the table must follow the kit. 'x' is one key; the empty key (the part's own default) is never a look key."""
    def one(term):
        keys = set()
        for ref in term.split():
            if ref.startswith("'"):
                keys.add(ref.strip("'"))
                continue
            cls, _, name = ref.rpartition(".")
            got = kit_list(cls, name, consts)
            if got is None:
                raise SystemExit(f"kit_lint 27: the kit has no list or const {ref} (LOOK_KEYS follows the kit)")
            keys |= set(got)
        return keys
    parts = re.split(r"\s+([&-])\s+", spec)
    keys = one(parts[0])
    for op, term in zip(parts[1::2], parts[2::2]):
        keys = keys & one(term) if op == "&" else keys - one(term)
    return keys - {""}


def kit_params(cls, method, consts):
    """[[param name, ...] per overload] of a kit part's constructor (method None) or static method, read from the kit source."""
    text = kit_classes().get(cls, "")
    name = cls if method is None else method
    out = []
    for m in re.finditer(r"\bpublic\s+(?:static\s+)?(?:[\w<>\[\],.?]+\s+)?" + name + r"\s*\(", text):
        if method is not None and re.match(r"\bpublic\s+" + name + r"\s*\(", m.group(0)):
            continue
        end = _balanced(text, m.end() - 1, "(", ")")
        params = [a.strip() for a in split_args(text[m.end():end - 1]) if a.strip()]
        decl = [re.sub(r"\s*=.*$", "", a, flags=re.S).split() for a in params]
        names = [d[-1] for d in decl]
        types = [d[-2] if len(d) > 1 else "" for d in decl]
        required = sum(1 for a in params if "=" not in a and not a.startswith("params "))
        out.append((names, required, types))
    return out


def split_args(s):
    """The top-level comma-separated arguments of s (strings, brackets and lambdas kept whole)."""
    args, depth, cur, i = [], 0, [], 0
    while i < len(s):
        c = s[i]
        if c == '"':
            j = i + 1
            while j < len(s) and s[j] != '"':
                j += 2 if s[j] == "\\" else 1
            cur.append(s[i:j + 1])
            i = j + 1
            continue
        if c in "([{<" and not (c == "<" and not re.match(r"<\s*[\w.,\s\[\]]+>", s[i:])):
            depth += 1
        elif c in ")]}>" and depth > 0 and not (c == ">" and (i > 0 and s[i - 1] == "=")):
            depth -= 1
        elif c == "," and depth == 0:
            args.append("".join(cur))
            cur = []
            i += 1
            continue
        cur.append(c)
        i += 1
    if cur or args:
        args.append("".join(cur))
    return args


def ternary(e):
    """The two branches of a top-level `a ? b : c`, or None."""
    depth, q = 0, -1
    i = 0
    while i < len(e):
        c = e[i]
        if c == '"':
            j = i + 1
            while j < len(e) and e[j] != '"':
                j += 2 if e[j] == "\\" else 1
            i = j + 1
            continue
        if c in "([{":
            depth += 1
        elif c in ")]}":
            depth -= 1
        elif depth == 0 and c == "?" and q < 0 and e[i + 1:i + 2] not in ("?", ".", "[") and e[i - 1:i] != "?":
            q = i
        elif depth == 0 and c == ":" and q >= 0:
            return e[q + 1:i].strip(), e[i + 1:].strip()
        i += 1
    return None


class LookKeys:
    """The LOOK_KEYS table resolved against the kit: {part: {member: keys}}, the constructor/method overloads, the kit consts."""

    def __init__(self):
        self.consts = kit_consts()
        self.keys = {}
        for part, member, spec, _ in LOOK_KEYS:
            self.keys.setdefault(part, {})[member] = look_keys_of(spec, self.consts)
        self.params = {}
        for part in self.keys:
            cls, _, method = part.partition(".")
            self.params[part] = kit_params(cls, method or None, self.consts)
        self.local = {}

    def read_consts(self, files):
        """Every scanned file's string consts too (a domain const that names a look key is that key: Size = "s")."""
        for text in files:
            for k, v in text_consts(strip_comments(text, True)).items():
                self.consts.setdefault(k, v)

    def key(self, expr, keys=None):
        """The look key an argument gives: a string literal's text, a kit const's value (a branch of a ?: that gives one); None for data."""
        e = expr.strip()
        e = re.sub(r"^\w+\s*:\s*(?!:)", "", e) if re.match(r"^\w+\s*:(?!:)", e) else e
        branches = ternary(e)
        if branches:
            got = [self.key(b, keys) for b in branches]
            hit = [g for g in got if g is not None and (keys is None or g in keys)]
            return hit[0] if hit else None
        m = re.fullmatch(r"@?\"((?:[^\"\\]|\\.)*)\"", e)
        if m:
            return m.group(1)
        m = re.fullmatch(r"(?:[\w.]+\.)?([A-Z]\w*)\s*\.\s*([A-Z]\w*)", e)
        if m and (m.group(1), m.group(2)) in self.consts:
            return self.consts[(m.group(1), m.group(2))]
        if re.fullmatch(r"[A-Z]\w*", e) and e in self.local:
            return self.local[e]
        return None

    def bad(self, part, member, expr):
        keys = self.keys.get(part, {}).get(member.lower())
        if keys is None:
            return None
        k = self.key(expr, keys)
        return k if k is not None and k in keys else None

    def call(self, part, args):
        """[(member, key)] of the look keys a call to part gives by position or by name."""
        hits, positional = [], []
        for a in args:
            n = re.match(r"^\s*(\w+)\s*:(?!:)", a)
            if n:
                k = self.bad(part, n.group(1), a)
                if k is not None:
                    hits.append((n.group(1), k))
            else:
                positional.append(a)
        fits = [names for names, req, types in self.params.get(part, []) if req <= len(positional) <= len(names)
                and all(t == "string" for t, a in zip(types, positional) if self.key(a) is not None)]
        if fits:
            for name, a in zip(fits[0], positional):
                k = self.bad(part, name, a)
                if k is not None:
                    hits.append((name, k))
        return hits


_LOOK_CALL = re.compile(r"\bnew\s+(Ts\w+)\s*(?=[({])|\b(Ts\w+\s*\.\s*\w+)\s*(?=\()|:\s*(base)\s*(?=\()")
_DECL = re.compile(r"\b(Ts\w+)\s+(_?\w+)\s*(?=[=;,)])|\b(?:var|Ts\w+)\s+(_?\w+)\s*=\s*new\s+(Ts\w+)\b|\b(_?\w+)\s*=\s*new\s+(Ts\w+)\b")
_SET = re.compile(r"(?<![\w.])(?:this\s*\.\s*)?(_?\w+)\s*\.\s*(\w+)\s*=(?![=>])\s*([^;,\n]+?)\s*(?=[;,\n)}])")


def look_keys_given(p, text, lk):
    """{`Part.member = key`: [lines]} of the look keys a file gives kit parts (calls, initializers, a typed variable's property set)."""
    code = strip_comments(text, True)
    lk.local = {n: v for (_, n), v in text_consts(code).items()}
    seen = {}
    own_file = set(re.findall(r"\b(?:class|struct)\s+(Ts\w+)", code)) if p.startswith(KIT_UI) else set()

    def hit(at, part, member, key):
        if part.split(".")[0] in own_file:
            return
        seen.setdefault(code.count("\n", 0, at) + 1, f"{part}.{member} = \"{key}\"")

    base_of = {}
    for m in re.finditer(r"\bclass\s+(\w+)\s*:\s*(Ts\w+)\b", code):
        base_of[m.start()] = m.group(2)
    for m in _LOOK_CALL.finditer(code):
        part = m.group(1) or (re.sub(r"\s+", "", m.group(2)) if m.group(2) else None)
        if m.group(3):
            before = [b for at, b in base_of.items() if at < m.start()]
            part = before[-1] if before else None
        if not part:
            continue
        k = m.end()
        args = []
        if k < len(code) and code[k] == "(":
            end = _balanced(code, k, "(", ")")
            args = split_args(code[k + 1:end - 1])
            k = end
        if part in lk.keys and not (p.startswith(KIT_UI) and part in KIT_LOOK_OWN):
            for member, key in lk.call(part, args):
                hit(m.start(), part, member, key)
        j = k + len(code[k:]) - len(code[k:].lstrip())
        if m.group(1) and j < len(code) and code[j] == "{" and part in lk.keys:
            body_end = _balanced(code, j, "{", "}")
            for a in split_args(code[j + 1:body_end - 1]):
                s = re.match(r"\s*(\w+)\s*=(?![=>])\s*(.+?)\s*$", a, re.S)
                if s:
                    key = lk.bad(part, s.group(1), s.group(2))
                    if key is not None:
                        hit(j + code[j:body_end].find(a.strip()), part, s.group(1), key)
    typed = {}
    for m in _DECL.finditer(code):
        if m.group(1) and m.group(1) in lk.keys:
            typed[m.group(2)] = m.group(1)
        elif m.group(3) and m.group(4) in lk.keys:
            typed[m.group(3)] = m.group(4)
        elif m.group(5) and m.group(6) in lk.keys:
            typed.setdefault(m.group(5), m.group(6))
    for m in _SET.finditer(code):
        part = typed.get(m.group(1))
        if part:
            key = lk.bad(part, m.group(2), m.group(3))
            if key is not None:
                hit(m.start(), part, m.group(2), key)
    # a kit part setting its own look member (Kind = "glass" in a TsPanel subclass's body)
    own = [b for b in base_of.values() if b in lk.keys]
    if own:
        for m in re.finditer(r"(?<![\w.])(?:this\s*\.\s*)?([A-Z]\w*)\s*=(?![=>])\s*([^;,\n]+?)\s*;", code):
            for part in own:
                key = lk.bad(part, m.group(1), m.group(2))
                if key is not None:
                    hit(m.start(), part, m.group(1), key)
    out = {}
    for line in sorted(seen):
        out.setdefault(seen[line], []).append(line)
    return out


def look_key_scanned(p):
    return p.endswith(".cs") and not p.startswith(LOOK_KEY_OWNERS) and not any(x in p for x in LOOK_KEY_EXEMPT)


def check_look_keys(lint, out):
    """27: a kit part given a look key (a look string, a look const or enum) by a page, a client, a demo page or a kit part (THE look rule)."""
    lk = LookKeys()
    lk.read_consts(lint.read(p) for p in lint.project_files((".cs",)) if look_key_scanned(p))
    n = 0
    for p in lint.project_files((".cs",)):
        if not look_key_scanned(p):
            continue
        n += 1
        for what, lines in look_keys_given(p, lint.read(p), lk).items():
            out.append(f"{p}:{lines[0]}: {what} x{len(lines)} (lines {', '.join(map(str, lines[:8]))}): a look key given to a kit part; "
                       "use the part as it is (its default), or its role (THE look rule, __AI_worker.md §3; U-KIT-ONE-LOOK)",
                       key=owner_key(p, what, len(lines), "look argument"))
    return n


# ---------- 28 audited looks (U-KIT-LAYERS-2): the categories the no-argument audits found that 1-27 did not see ----------
# THE look rule (__AI_worker.md §3), read over the kit too, the demo pages and the clients (tests, Editor, the gallery's option sheets
# and look study not read). One rule a category of U-KIT-LAYERS.audit-kit.md / audit-clients.md; never baselined but a decision waiting
# for the developer (AUDIT_WAITING, its reason).
#   a button look by caller   a TsButton / TsIconButton `kind` given by anyone but the part (a constructor argument by position or name,
#                             `Kind =`, a `: base(..)` kind, a passed-through `kind` variable, TsNotice.AddAction's kind; the part's own
#                             map TsButton.KindOf(act) is the act): the caller says its Act (main / secondary / quiet), Minor, Cta; and a look switch set on a kit
#                             part by anyone but the part (LOOK_SWITCHES: Light, Line, Pill, Thin, Tight, Look, Selected, WellLook...),
#                             a look call (SetLook, SetDiscs, a Slot / Thumb size, TsTap's look) and a client putting a kit class on
#   b type look per instance  a TsText / TsMark given Weight / Caps / Gold / LeadRule in its initializer (anywhere but its owner and the
#                             AT-146/147 type-options row), or by a page on a typed variable: the role owns the type (TsText.MarkedRoles)
#   c opaque under a picture  a sheet rule on a picture part (media, picture, thumb, tile, compare, illustration, stage, fx...) with a
#                             background of --ts-surface / -2, --ts-media-stage or --ts-surf-glass-solid (rgb in dark and Playful)
#   d demo page, no glass     a demo sheet giving a page an opaque ground (--ts-bg, --ts-surface*), or a demo method that builds a scroll
#                             page with no glass source (Wall(, TsGlassSource, Page(, OnPage(, a backdrop handed on)
#   e look by code branch     a ?: on the look (Dark, Playful, IsDark(..), IsPlayful(..), == "dark", a ts-style class), a part's Dark /
#                             Playful fed from ThemeController, a const named for a style: one token per look instead
AUDIT_TAG, AUDIT_SECTION = "audited look", "28 audited looks"
AUDIT_SKIP = ("/Tests/", "/TestKit/", "/Editor/", "/Generated/", "/DevTools/")
AUDIT_OPTIONS = (DEMO_DIR + "/Options/", DEMO_DIR + "/ComponentGalleryTapLooks.cs", DEMO_DIR + "/ComponentGalleryStudy.cs")
# decisions waiting for the developer (the round's «For the developer»): red once he decides, until then listed with their reason
AUDIT_WAITING = {
    ("Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss", ".ts-media-stage--solid"):
        "his open decision: the solid model stage (U-KIT-LAYERS-2 «For the developer», prints)",
    ("Assets/Framework/Media/Runtime/Page/Pieces/ModelPiece.cs", "TsMediaFrame.StageSolid"):
        "his open decision: the solid model stage (its one client today)",
    ("Assets/Framework/Services/Runtime/Ui/Components/Media/Media.uss", ".ts-media-tile.ts-media-tile--stage"):
        "MD-679: the stage tile's ground under a model (MediaEntriesSceneTests:267), waits with the solid stage decision",
    ("Assets/Framework/Card/Runtime/Elements/ListElement.cs", "TsListPoint.Size ="):
        "his open decision: the Card element look options (ElementStyle, ListPoint size, BlockFrame) are authored Editor rows with saved data "
        "and no decision id (U-KIT-LAYERS-2 Architect notes, close tails from C1)",
}


def audit_scanned(p):
    return p.startswith(TEXT_ROOTS) and not any(x in p for x in AUDIT_SKIP) and not p.startswith(AUDIT_OPTIONS)


def _line(code, at):
    return code.count("\n", 0, at) + 1


def _own_classes(code):
    return set(re.findall(r"\b(?:class|struct)\s+(\w+)", code))


BUTTON_PARTS = ("TsButton", "TsIconButton")
# (part, member, files that own the switch besides the part's own, why it is a look); setting it at all is the look
LOOK_SWITCHES = (
    ("TsButton", "Kind", (), "the button's kind: callers say its Act"),
    ("TsIconButton", "Kind", (), "the disc's kind: callers say its Act"),
    ("TsIconButton", "Light", (), "the light disc"),
    ("TsButton", "Tone", (KIT + "Messages/TsNotice.cs",), "the button's tone (the notice owns its buttons' tone)"),
    ("TsChevron", "Line", (), "the chevron's line colour"),
    ("TsDots", "Pill", (), "the dots' pill ground"),
    ("TsDots", "OnScrim", (), "the dots over a scrim"),
    ("TsHalo", "Thin", (), "the halo's thin ring"),
    ("TsProgress", "Thin", (), "the thin bar"),
    ("TsBadge", "Tight", (), "the tight pill"),
    ("TsListPoint", "Size", (), "the point's size step"),
    ("TsDivider", "Strong", (), "the strong line"),
    ("TsNotice", "Look", (), "how the notice is drawn"),
    ("TsSegmented", "Selected", (), "how the chosen key is drawn (the kit default is per look)"),
    ("SubRowView", "WellLook", (), "the sub-row well's look"),
    ("SubRowView", "PeriodLook", (), "the period keys' look"),
    ("TsField", "Context", (KIT + "Page/TsTopBar.cs",), "where the field sits: its kit host says it (the top bar's search row)"),
    ("TsNavBar", "Halo", (), "the bar's halo"),
)
TYPE_PARTS = ("TsText", "TsMark")
TYPE_SWITCHES = ("Weight", "Caps", "Gold", "LeadRule")
TYPE_OWNERS = (KIT + "Type/",)
# the developer-decided type options row (AT-146, AT-147): its section on the Type page
TYPE_OPTION_ROWS = ((DEMO_DIR + "/ComponentGalleryPages.cs", '"Type options (AT-146, AT-147)"'),)
LOOK_CALLS = (
    ("SetLook(", re.compile(r"\.\s*SetLook\s*\("), (KIT + "Page/TsTopBar.cs",)),
    ("SetDiscs(", re.compile(r"\.\s*SetDiscs\s*\("), (KIT + "Page/TsTopBar.cs",)),
    ("TsTopBar.Slot size", re.compile(r"\bTsTopBar\s*\.\s*Slot\s*\([^;()]*,\s*(?:size\s*:\s*)?\"[a-z]+\"\s*[,)]"), (KIT + "Page/TsTopBar.cs",)),
    ("TsMediaFrame.Thumb look", re.compile(r"\bTsMediaFrame\s*\.\s*Thumb\s*\([^;()]*,\s*(?:radius\s*:\s*)?\"[a-z]+\"\s*[,)]"), (KIT + "Media/TsMediaFrame.cs",)),
    ("TsTap look", re.compile(r"\blook\s*:\s*TsTap\s*\.\s*Looks\s*\.\s*\w+"), (KIT + "Buttons/TsTap.cs",)),
)
# a client putting a kit part's class on its own element: the part (or its host role) owns where it sits
CLIENT_KIT_CLASS = re.compile(r"\b(?:AddToClassList|EnableInClassList)\s*\(\s*(Ts[A-Z]\w*\s*\.\s*\w+)")


def _init_sets(code, part):
    """[(at, member)] of `new Part(..) { Member = .. }` initializers."""
    out = []
    for m in re.finditer(r"\bnew\s+" + part + r"\b\s*", code):
        k = m.end()
        if k < len(code) and code[k] == "(":
            k = _balanced(code, k, "(", ")")
        k += len(code[k:]) - len(code[k:].lstrip())
        if k >= len(code) or code[k] != "{":
            continue
        end = _balanced(code, k, "{", "}")
        depth = 0
        for a in re.finditer(r"[{}()]|(?<![\w.])(\w+)\s*=(?![=>])", code[k + 1:end - 1]):
            t = a.group(0)
            if t in "{(":
                depth += 1
            elif t in "})":
                depth -= 1
            elif depth == 0:
                out.append((k + 1 + a.start(), a.group(1)))
    return out


def _typed(code, parts):
    """{variable: part} of the variables a file types as one of parts."""
    typed = {}
    for m in _DECL.finditer(code):
        if m.group(1) in parts:
            typed[m.group(2)] = m.group(1)
        elif m.group(4) in parts:
            typed[m.group(3)] = m.group(4)
        elif m.group(6) in parts:
            typed.setdefault(m.group(5), m.group(6))
    names = "|".join(sorted(p for p in parts if not p.startswith("Ts")))
    if names:
        for m in re.finditer(r"\b(" + names + r")\s+(_?\w+)\s*(?=[=;,)])|\b(?:var|" + names + r")\s+(_?\w+)\s*=\s*new\s+(" + names + r")\b", code):
            typed.setdefault(m.group(2) or m.group(3), m.group(1) or m.group(4))
    return typed


def _in_ranges(at, ranges):
    return any(a <= at < b for a, b in ranges)


def _option_rows(p, code):
    out = []
    for f, needle in TYPE_OPTION_ROWS:
        if p != f:
            continue
        i = code.find(needle)
        if i < 0:
            continue
        o = code.rfind("(", 0, i)
        out.append((o, _balanced(code, o, "(", ")")))
    return out


def _button_kinds(p, code, own):
    """[(at, what)] of the button kinds a caller gives (by position, by name, a base call, AddAction's kind)."""
    hits = []
    for m in re.finditer(r"\bnew\s+(TsButton|TsIconButton)\s*\(|:\s*base\s*\(|\.\s*AddAction\s*\(", code):
        part = m.group(1)
        if part is None and "base" in m.group(0):
            bases = [b.group(1) for b in re.finditer(r"\bclass\s+\w+\s*:\s*(Ts\w+)", code[:m.start()])]
            part = bases[-1] if bases and bases[-1] in BUTTON_PARTS else None
            if part is None:
                continue
        method = None
        if part is None:
            part, method = "TsNotice", "AddAction"
        if part in own:
            continue
        k = m.end() - 1
        end = _balanced(code, k, "(", ")")
        args = [a.strip() for a in split_args(code[k + 1:end - 1])]
        positional = [a for a in args if a and not re.match(r"^\w+\s*:(?!:)", a)]
        named = {re.match(r"^(\w+)", a).group(1): a.split(":", 1)[1].strip() for a in args if re.match(r"^\w+\s*:(?!:)", a)}
        overloads = kit_params(part, method, {})
        fits = [names for names, req, _ in overloads if req <= len(positional) <= len(names)]
        given = dict(zip(fits[0], positional)) if fits else {}
        given.update(named)
        e = given.get("kind")
        # an act mapped by the part's own map (TsButton.KindOf(act)) is the act, not a kind
        if e and e != "null" and not re.match(r"^(?:TsButton|TsIconButton)\s*\.\s*KindOf\s*\(", e):
            hits.append((m.start(), f"{part}{'.' + method if method else ''} kind {re.sub(chr(10) + r'\s*', ' ', e)[:40]}"))
    return hits


def button_looks(p, text):
    """{what: [lines]} of rule 28a: button kinds, look switches and look calls given by anyone but the part."""
    if not (audit_scanned(p) and p.endswith(".cs")):
        return {}
    code = strip_comments(text, True)
    own = _own_classes(code)
    seen = {}
    for at, what in _button_kinds(p, code, own):
        seen.setdefault(_line(code, at), what)
    parts = {s[0] for s in LOOK_SWITCHES}
    typed = _typed(code, parts)
    for part, member, owners, _ in LOOK_SWITCHES:
        if part in own or p in owners:
            continue
        for at, name in _init_sets(code, part):
            if name == member:
                seen.setdefault(_line(code, at), f"{part}.{member} =")
        for m in _SET.finditer(code):
            if typed.get(m.group(1)) == part and m.group(2) == member:
                seen.setdefault(_line(code, m.start()), f"{part}.{member} =")
    for what, rx, owners in LOOK_CALLS:
        if p in owners:
            continue
        for m in rx.finditer(code):
            seen.setdefault(_line(code, m.start()), what)
    if not p.startswith("Assets/Framework/Services/"):
        for m in CLIENT_KIT_CLASS.finditer(code):
            if (p, re.sub(r"\s+", "", m.group(1))) in AUDIT_WAITING:
                continue
            seen.setdefault(_line(code, m.start()), "kit class " + re.sub(r"\s+", "", m.group(1)))
    out = {}
    for line in sorted(seen):
        out.setdefault(seen[line], []).append(line)
    return out


def type_looks(p, text):
    """{what: [lines]} of rule 28b: a TsText / TsMark given Weight / Caps / Gold / LeadRule per instance."""
    if not (audit_scanned(p) and p.endswith(".cs")) or p.startswith(TYPE_OWNERS):
        return {}
    code = strip_comments(text, True)
    rows = _option_rows(p, code)
    seen = {}
    for part in TYPE_PARTS:
        for at, name in _init_sets(code, part):
            if name in TYPE_SWITCHES and not _in_ranges(at, rows):
                seen.setdefault(_line(code, at), f"{part} {{ {name} = }}")
    if not p.startswith(KIT_UI):
        typed = _typed(code, set(TYPE_PARTS))
        for m in _SET.finditer(code):
            if typed.get(m.group(1)) and m.group(2) in TYPE_SWITCHES and not _in_ranges(m.start(), rows):
                seen.setdefault(_line(code, m.start()), f"{typed[m.group(1)]}.{m.group(2)} =")
    out = {}
    for line in sorted(seen):
        out.setdefault(seen[line], []).append(line)
    return out


USS_BLOCK_RX = re.compile(r"([^{}]+)\{([^{}]*)\}")
PICTURE_SELECTOR = re.compile(r"media|picture|\bpic\b|__pic|thumb|plink|compare|illustration|tile|photo|image|poster|stage|-fx-")
OPAQUE_GROUND = re.compile(r"background-color\s*:\s*var\(\s*(--ts-surface(?:-2)?|--ts-media-stage|--ts-surf-glass-solid)\s*\)")
PAGE_GROUND = re.compile(r"background-color\s*:\s*var\(\s*(--ts-bg|--ts-surface(?:-2)?|--ts-page-ground)\s*\)")


def sheet_looks(p, text):
    """{what: [lines]} of rules 28c (an opaque ground under a picture) and 28d (a demo sheet's opaque page ground)."""
    if not (audit_scanned(p) and p.endswith(".uss")):
        return {}
    code = strip_comments(text, False)
    seen = {}
    for m in USS_BLOCK_RX.finditer(code):
        selector, body = m.group(1).strip(), m.group(2)
        at = m.start() + len(m.group(1)) - len(m.group(1).lstrip())
        g = OPAQUE_GROUND.search(body)
        if g and PICTURE_SELECTOR.search(selector) and not any((p, s.strip()) in AUDIT_WAITING for s in selector.split(",")):
            seen.setdefault(_line(code, at), f"opaque {g.group(1)} under a picture ({selector.split(',')[0].strip()[:40]})")
        g = PAGE_GROUND.search(body)
        if g and p.startswith(DEMO_DIR + "/"):
            seen.setdefault(_line(code, at), f"demo page ground {g.group(1)} ({selector.split(',')[0].strip()[:40]})")
    out = {}
    for line in sorted(seen):
        out.setdefault(seen[line], []).append(line)
    return out


METHOD_HEAD = re.compile(r"\b(?:private|public|internal|protected)\s+(?:static\s+)?(?:[\w<>\[\],.?]+\s+)+(\w+)\s*\([^;{}]*\)\s*(\{|=>)")
DEMO_SCROLL = re.compile(r"\bnew\s+(?:TsScroll|ScrollView)\s*\(")
GLASS_SOURCE = re.compile(r"\bbackdrop\b|\bWall\s*\(|\bTsGlassSource\b|\bPage\s*\(|\bOnPage\s*\(|\bTsScrollPage\b|\bPageView\b")


def demo_pages(p, text):
    """{what: [lines]} of rule 28d: a demo method that builds a scroll page with no glass source behind it."""
    if not (p.startswith(DEMO_DIR + "/") and p.endswith(".cs") and audit_scanned(p)):
        return {}
    code = strip_comments(text, True)
    seen = {}
    for m in METHOD_HEAD.finditer(code):
        start = m.end() - 1
        end = _balanced(code, start, "{", "}") if m.group(2) == "{" else code.find(";", start) + 1
        body = code[start:end]
        if DEMO_SCROLL.search(body) and not GLASS_SOURCE.search(body):
            seen.setdefault(_line(code, m.start()), f"demo page {m.group(1)}() with no glass source")
    out = {}
    for line in sorted(seen):
        out.setdefault(seen[line], []).append(line)
    return out


LOOK_QUERY = r"(?:(?:\w+\s*\.\s*)*Is(?:Dark|Playful|Premium)\s*\([^()]*\)|(?<![\w])(?:\w+\s*\.\s*)?(?:Dark|Playful|Premium|dark|playful)(?![\w(])|\w+(?:\(\))?\s*==\s*\"(?:dark|light)\"|ClassListContains\(\s*\"ts-style-[\w-]+\"\s*\))"
LOOK_BRANCH = re.compile(LOOK_QUERY + r"\s*\?(?![?.\[])")
LOOK_FEED = re.compile(r"(?<![\w.])(?:Dark|Playful)\s*=(?![=>])\s*ThemeController\s*\.\s*Is(?:Dark|Playful)\s*\(")
STYLE_CONST = re.compile(r"\bconst\s+string\s+(?:[^;]*?,\s*)?(\w*(?:Premium|Playful)\w*)\s*=\s*\"([^\"]*)\"")
# the look's own owners (the theme, LookKit's pure rules) and the visitor's mode choice (its words and its picker's index: data, not a look)
BRANCH_OWNERS = (KIT_UI + "Theme/", LOOKKIT, "Assets/Framework/AppShell/Runtime/AppShellActions.cs",
                 "Assets/Framework/AppShell/Runtime/Onboarding/Screen/ChooseView.cs")
# a contrast rule, not a look: the ramp's tone is computed from the picture under the words and the mode (C3, K1 agree)
BRANCH_ALLOWED = {
    "Assets/Framework/Wall/Runtime/OnTap/World/OnTapView.cs": "OnTap scrim: the mode feeds the contrast rule (OnTapScrimRule)",
    "Assets/Framework/Wall/Runtime/Rules/OnTap/OnTapScrimRule.cs": "OnTap scrim contrast rule: tone and alpha from the samples, per mode",
    "Assets/Framework/Services/Runtime/Rules/Effects/CelebrateRule.cs": "the decided particle budget per style (U-KIT-HELPERS-3; ParticleBudget, its test): a count, not a look value",
}


def look_branches(p, text):
    """{what: [lines]} of rule 28e: the look chosen by a code branch."""
    if not (audit_scanned(p) and p.endswith(".cs")) or p.startswith(BRANCH_OWNERS) or p in BRANCH_ALLOWED:
        return {}
    code = strip_comments(text, True)
    seen = {}
    for rx, what in ((LOOK_BRANCH, "look by branch"), (LOOK_FEED, "look fed from ThemeController"), (STYLE_CONST, "const per style")):
        for m in rx.finditer(code):
            # a style's own name as a key (IconColourDefault.Premium = "premium") is data, not a look
            if rx is STYLE_CONST and m.group(2).lower() in m.group(1).lower():
                continue
            seen.setdefault(_line(code, m.start()), what)
    out = {}
    for line in sorted(seen):
        out.setdefault(seen[line], []).append(line)
    return out


AUDIT_RULES = (("28a button look by caller", button_looks, "the caller says the part's Act / role; the look is the kit default"),
               ("28b type look per instance", type_looks, "the role owns the type (TsText.MarkedRoles: overline, gold-eyebrow, key-caps, *-label)"),
               ("28c opaque under a picture", sheet_looks, "a picture's ground is the kit's (the one glass or the media's own)"),
               ("28d demo page, no glass", demo_pages, "a demo page sits over the wall's glass source, as the app's pages do"),
               ("28e look by code branch", look_branches, "one token per look (the theme resolves it), never a branch on the look"))


def audited(p, text):
    """{(rule, what): [lines]} of section 28 over one file."""
    out = {}
    for rule, fn, _ in AUDIT_RULES:
        if rule.startswith("28c") and not p.endswith(".uss"):
            continue
        for what, lines in fn(p, text).items():
            out[("28d demo page, no glass" if what.startswith("demo page ground") else rule, what)] = lines
    return out


def check_audited(lint, out):
    """28: the audited categories (U-KIT-LAYERS-2), the kit too; no baseline but AUDIT_WAITING."""
    n = 0
    hint = {r: h for r, _, h in AUDIT_RULES}
    for p in lint.project_files((".cs", ".uss")):
        if not audit_scanned(p):
            continue
        n += 1
        for (rule, what), lines in audited(p, lint.read(p)).items():
            if (p, what) in AUDIT_WAITING:
                continue
            out.append(f"{p}:{lines[0]}: {rule[:3]} {what} x{len(lines)} (lines {', '.join(map(str, lines[:8]))}): {hint[rule]} "
                       "(THE look rule, __AI_worker.md §3; U-KIT-LAYERS-2)", key=owner_key(p, f"{rule[:3]} {what}", len(lines), AUDIT_TAG))
    return n


# ---------- the baseline: one block a section, a reason a line, shrink only ----------
BASELINE = ROOT / "tools" / "kit_lint.baseline"
BASELINE_HEAD = "# kit_lint's known problems at the base commit, one block a section; shrink only (python tools/kit_lint.py --baseline)"
WHY = " | why: "
SECTION_OF_TAG = {"literal ratchet": "1 literal ratchet", "one glass": "7 one glass", "client look": "8 client pages",
                  "domain UI class": "9 domain UI classes", "domain USS block": "9 domain UI classes", "domain UXML": "9 domain UI classes",
                  "path by hand": "10 path by hand", "icon by name": "15 icon by name", "icon outside the list": "16 icon outside the list",
                  "world order by hand": "18 world order by hand", "world depth by hand": "19 world depth by hand",
                  "order in assets": "20 order in assets", "print by hand": "26 print path by hand", "look argument": "27 look argument outside the kit", "look value copied": "27 look argument outside the kit", "audited look": "28 audited looks", **{r.tag: r.section for r in OWNER_RULES}}
SECTION_ORDER = ["1 literal ratchet", "7 one glass", "8 client pages", "9 domain UI classes", "10 path by hand", "11 raw controls",
                 "12 motion read", "13 hand scroll", "14 world by hand", "15 icon by name", "16 icon outside the list", "18 world order by hand",
                 "19 world depth by hand", "20 order in assets", "21 helper by hand", "22 item by hand", "23 dock head by hand", "24 card head by hand", "25 gesture by hand", "26 print path by hand", "27 look argument outside the kit", "28 audited looks", "other"]
# sections born with U-KIT-GUARD2: every baseline line says why it stays (its finding, its round)
REASONED = {"10 path by hand", "11 raw controls", "12 motion read", "13 hand scroll", "14 world by hand", "15 icon by name",
            "18 world order by hand", "19 world depth by hand", "20 order in assets", "21 helper by hand", "22 item by hand", "23 dock head by hand", "24 card head by hand", "25 gesture by hand", "26 print path by hand",
            "27 look argument outside the kit", "28 audited looks"}
NAMES_OWNER = re.compile(r"\bfinding \d+|\bU-[A-Z0-9]+")
COUNTED = re.compile(r"^(.*) x(\d+) \(([^()]+)\)$")


def section_of(key):
    m = re.search(r"\(([^()]+)\)$", key)
    return SECTION_OF_TAG.get(m.group(1), "other") if m else "other"


def read_baseline(path=None):
    """({key: reason or ""}, {section: block line}) of the baseline file."""
    path = path or BASELINE
    known, blocks, section = {}, {}, "other"
    if not path.is_file():
        return known, blocks
    for line in path.read_text(encoding="utf-8").split("\n"):
        line = line.rstrip("\r")
        if line.startswith("## "):
            section = line[3:].split(" · ", 1)[0].strip()
            blocks[section] = line
        elif line and not line.startswith("#"):
            key, _, why = line.partition(WHY)
            known[key.rstrip()] = why.strip()
    return known, blocks


def baseline_files(path=None):
    """{file under TileStories/: [keys]}: the files the baseline still holds (round_check: a round that touches one clears it)."""
    out = {}
    for key in read_baseline(path)[0]:
        m = re.match(r"(Assets/[^:]+?\.(?:cs|uss|uxml))(?::| \()", key)
        if m:
            out.setdefault(m.group(1), []).append(key)
    return out


def unreasoned(known):
    return sorted(k for k, why in known.items() if section_of(k) in REASONED and not NAMES_OWNER.search(why))


def shrink(known, blocks, found):
    """(new baseline {key: reason}, [keys refused]): the known problems still found; a new key only as a section's first snapshot (no
    block yet; reason `?` until written), a lower count of a known one, or a known one whose file moved (same name, same problem)."""
    new, refused = {}, []
    gone = {k: w for k, w in known.items() if k not in found}

    def stem(k):
        m = COUNTED.match(k)
        return (m.group(1), m.group(3), int(m.group(2))) if m else (k, None, None)

    for k in sorted(found):
        if k in known:
            new[k] = known[k]
            continue
        s = section_of(k)
        head, tag, n = stem(k)
        lower = next((w for g, w in gone.items() if stem(g)[:2] == (head, tag) and n is not None and stem(g)[2] > n), None)
        tail = k.split("/")[-1]
        moved = next((w for g, w in gone.items() if g.split("/")[-1] == tail and g != k), None)
        if lower is not None:
            new[k] = lower
        elif moved is not None:
            new[k] = moved
        elif s not in blocks and s in REASONED:
            new[k] = "?" if s in REASONED else ""
        else:
            refused.append(k)
    return new, refused


BLOCK_WHY = {
    "1 literal ratchet": "allowances live in UiKitGuardTests.cs",
    "7 one glass": "domain sheets with their own see-through face; each domain's U-CL round clears its own (_app-tab «Plano por rondas»)",
    "8 client pages": "domain pages naming a look (U-KIT-CLEAN snapshot); each domain's U-CL round clears its own (_app-tab «Plano por rondas»)",
    "9 domain UI classes": "today's domain UI (U-KIT-CLEAN); a line leaves when its domain uses the kit part",
    "10 path by hand": "the path and Back outside the router (U-KIT-PAGE, U-KIT-GUARD2); a reason a line",
    "11 raw controls": "raw Unity controls and own taps outside the kit (U-KIT-GUARD2 snapshot, U-KIT-AUDIT2 findings); a reason a line",
    "12 motion read": "motion read outside the gate UiMotion.Of (U-KIT-GUARD2 snapshot); a reason a line",
    "13 hand scroll": "scroll by hand outside TsScroll / PathPage (U-KIT-GUARD2 snapshot); a reason a line",
    "14 world by hand": "world placement outside the world container (U-KIT-GUARD2 snapshot); a reason a line",
    "15 icon by name": "icons asked by drawing name outside the kit (U-ICONS-1 snapshot); a reason a line",
    "16 icon outside the list": "never baselined: a name the registry does not know",
    "18 world order by hand": "draw orders written outside WorldStackRule (U-WORLD-LAYERS-0 snapshot); a line leaves with its round",
    "19 world depth by hand": "offsets along the wall's normal outside WorldDepth (U-WORLD-LAYERS-0 snapshot); a line leaves with its round",
    "20 order in assets": "draw orders saved in scenes and prefabs (U-WORLD-LAYERS-0 snapshot); a line leaves with its round",
    "21 helper by hand": "helper parts built outside Helpers (U-KIT-HELPERS-1 snapshot); a line leaves with its HELPERS round",
    "22 item by hand": "an item page's divider, full view or Back inside outside TsItemPage (U-KIT-ITEM snapshot); a reason a line",
    "23 dock head by hand": "never baselined: a page reaches the dock's head by TsSheet.Seat / SetLine / Panel (U-KIT-DOCKHEAD)",
    "24 card head by hand": "never baselined: the card's heads are TsTopBar's (U-CL-CARD-2)",
    "25 gesture by hand": "pointer captures and finger sets outside the gesture part (U-KIT-GESTURE snapshot); a reason a line",
    "26 print path by hand": "test prints taken by hand, not through ScreenPrint (U-KIT-GLASS-SEEN snapshot); a line leaves when its file is touched",
    "27 look argument outside the kit": "never baselined: the look is the kit default; only a developer-decided exception, with its reason (U-KIT-ONE-LOOK)",
    "28 audited looks": "never baselined: the audited categories (U-KIT-LAYERS-2); only a decision waiting for the developer, in AUDIT_WAITING",
    "other": "problems with no section tag",
}


def write_baseline(new, blocks, path=None):
    path = path or BASELINE
    lines = [BASELINE_HEAD]
    for s in SECTION_ORDER:
        keys = sorted(k for k in new if section_of(k) == s)
        if not keys and s not in blocks:
            continue
        lines += ["", blocks.get(s) or f"## {s} · {BLOCK_WHY[s]}"]
        lines += [k + (WHY + new[k] if new[k] else "") for k in keys]
    path.write_text("\n".join(lines) + "\n", encoding="utf-8")


def main():
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    lint = Lint()
    out = Problems()
    sections = []

    def run(name, fn):
        before = len(out)
        scanned = fn()
        sections.append(f"  {name}: {len(out) - before} problems" + (f" ({scanned} files)" if isinstance(scanned, int) else ""))

    files = lint.runtime_files()
    if len(files) < 300:
        print(f"kit_lint: only {len(files)} runtime C# files read (precondition)")
        return 1
    run("1 literal ratchet", lambda: lint.check_literals(out))
    run("2 kit-use ratchets", lambda: lint.check_kit_use(out, files) or len(files))
    run("3-4 face, line, element, component owners", lambda: lint.check_owners(out))
    run("5 KitPaint.Face", lambda: lint.check_kitpaint(out, files) or len(files))
    run("6 demo pages", lambda: lint.check_demo(out))
    run("7 one glass", lambda: check_glass(lint, out))
    run("8 client pages", lambda: check_clients(out))
    reasons, blocks = read_baseline()
    known = set(reasons)
    run("9 domain UI classes", lambda: check_domain_ui(out, known))
    run("10 path by hand", lambda: check_owner_rule(OWNER_RULES[0], out, files) and check_path(out))
    for rule in OWNER_RULES[1:]:
        run(rule.section, lambda rule=rule: check_owner_rule(rule, out, files))
    iconed = icon_files(lint)
    run("15 icon by name", lambda: check_icons(out, iconed, 15))
    run("16 icon outside the list", lambda: check_icons(out, iconed, 16))
    run("17 separators", lambda: check_separators(lint, out))
    worlds = world_files(lint)
    run("18 world order by hand", lambda: check_world_order(lint, out, worlds))
    run("19 world depth by hand", lambda: check_world_depth(lint, out, worlds))
    run("20 order in assets", lambda: check_order_in_assets(lint, out))
    run("22 item by hand (sheets)", lambda: check_item_selectors(lint, out))
    run("26 print path by hand", lambda: check_owner_rule(PRINT_RULE, out, test_files(lint)))
    run("27 look argument outside the kit", lambda: check_look_args(lint, out) + check_one_look_value(lint, out) + check_look_keys(lint, out))
    run("28 audited looks", lambda: check_audited(lint, out))
    found = {}
    for key, msg in out:
        found.setdefault(key, msg)
    if "--baseline" in sys.argv:
        new, refused = shrink(reasons, blocks, found)
        write_baseline(new, blocks)
        for k in refused:
            print(f"kit_lint: not added, the baseline only shrinks (fix it, or it is a section's first snapshot): {k}")
        print(f"kit_lint: baseline written, {len(new)} known problems ({len(set(reasons) - set(new))} off, {len(refused)} refused)")
        return 1 if refused else 0
    fresh = {k: m for k, m in found.items() if k not in known}
    fixed = sorted(known - set(found))
    for msg in sorted(fresh.values()):
        print(msg)
    for k in fixed:
        print(f"tools/kit_lint.baseline: fixed, take it off the baseline (python tools/kit_lint.py --baseline): {k}")
    bare = unreasoned(reasons)
    for k in bare:
        print(f"tools/kit_lint.baseline: a line of section «{section_of(k)}» needs its reason (`{WHY.strip()} <finding, round>`): {k}")
    print("kit_lint:")
    print("\n".join(sections))
    for k in sorted(known & set(found)):
        print(f"  known (baseline): {k}")
    print(f"kit_lint: {len(fresh) + len(fixed) + len(bare)} problems, {len(known & set(found))} known")
    return 1 if fresh or fixed or bare else 0


if __name__ == "__main__":
    sys.exit(main())
