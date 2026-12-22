# U-KIT-PAGE · plan (option B, go 22 Dec) · base 30ab7b7

Read: `context.md` (L0, rules, kit card, App tab rules), `U-KIT-SCAN/state.md` (contract 1-8), `fixes.md` F1/F2, `motion.md` §2, `_media.md` §6 (22 Dec: two panels continuous, Full = a state of the same page), `_settings.md` §1; code: `PageView.cs`, `IScreenRouter` (`ScreenRegistries.cs:227`), `AppRouter.cs`, `UiEffects.cs:99-136`, Card `CardPath.cs`, `CardFullViewOpener.cs`, `TakeoverView.cs`, AppShell `AppMediaHost.cs` (`MediaPathLink`, `MediaPageMount`), Media `MediaState.cs`, `MediaSet.cs` (`MediaOrigin`); tests `AppPathSceneTests`, `AppRouterTests`, `CardStoryMediaGalleryTests`.
Search: `ctx --find "page on the path"`, `"restore page state"`; grep `\.Visit\(|\.Keep\(|PageReturned|Syncing|_returning` → exists only in the 3 files below. **none found**: a shared page-on-path helper. Owner missing from the pack: none (Guide only calls BeginGuide/EndGuide: stays).

## 1. The API (`Services/Runtime/Ui/Screens/PathPage.cs`, kit L5 helper, listed with the skeletons in kit.md)
```csharp
public sealed class PathPage                       // one page on the app's path; every skeleton composes one
{
    public PathPage(string owner, VisualElement root);           // owner = who restores ("card", "card-full", "media")
    public string Address { get; }                               // "" = off the path
    public VisualElement Origin { get; }                         // the button it opened from (live, never stored)
    public Func<object> Capture;                                 // the owner's own state at rest (null: the skeleton's parts only)
    public Action<PageState> Restore;                            // shown again: called after the parts restored theirs
    public Action Lost;                                          // another owner's page or "" came back (default: close quietly)
    public Func<bool> BackInside;                                // Back used inside the page first (Full, U-KIT-ITEM); false = router Back
    public void Add(IPagePart part);                             // a skeleton part that saves into PageState (a TsScroll, later the item panels)

    public void Open(string address, string kind, VisualElement origin = null, string jump = "", bool start = false);  // THE one call
    public void Show(string address);    // same line, another address (carousel next, a takeover chip) = Keep(old, state, now)
    public void Keep();                  // at rest (content changed); the skeleton calls it itself before a child opens
    public void Back(); public void Close(); public void End();  // ‹ · back to the base · ✕
    public static bool Replaying { get; }                        // the one replay flag (while the router hands a line back)
}
public interface IPagePart { void Save(PageState s); void Load(PageState s); }
```
- **What Open does:** keeps the page now on top (the live PathPage whose Address = `router.Here`: Capture + parts → `Keep`) — so no opener calls Keep by hand; then `Visit(address, kind, jump, start, state)` with a `PageState` envelope; then `UiEffects.OpenFromOriginWhenLaidOut(root, origin)` (no origin or not on a panel → the page role's enter; Reduce → fade/cut, already in the engine).
- **PageReturned:** the envelope says whose line it is (`state.Owner == owner`), replacing «told apart by its state type» (CardPath:139). Mine → parts Load, then Restore, all under `Replaying`; not mine / "" → `Lost`. Nothing visits or keeps while `Replaying` (one static, held by `ScreenRouter` beside `Current`).
- **Close / Back leaving the page:** `CloseToOrigin(root, origin, seen: origin on a panel)`, then shut; origin gone (same view redrawn, a row of the list) → the role's leave. `Back` asks `BackInside` first (Full exits before the page; `_media.md` §6 rec. 2).
- Off the path (no router: dev scenes, Edit Mode fixtures): Open only plays the motion; all else is a no-op — as today.

## 2. PageView by default
- `PageView.Path` = a PathPage made in its constructor (owner = its root name). `Open(hostMedia, address, kind, origin = null, jump = "", baseAddress = "")` replaces `Open(hostMedia, Func<string>, base)`; `Clear(was)` → `Path.Show(now)`; `GoBack/Close/EndPath` → `Path.Back/Close/End`; `Syncing` is deleted. `PageView.Scroll(ScrollView)` adds the page's scroller as a part (scroll kept and restored by default). A page passes only its own extra (`Capture/Restore`), if any.
- Other skeletons: `TsScreen` / `TsScrollPage` get no wiring now (no screen of theirs is on the path); a new page (Find results, Album, Settings) makes `new PathPage(...)` and calls Open — rule written in kit.md and the `page-build` skill.

## 3. Callers moved (2 build rounds, recommended)
| order | caller | after | removed |
|---|---|---|---|
| A1 | `PageView` + `PathPage` + `PageState` + `IPagePart` + tests `PathPageTests` (EditMode, fake router) | — | `PageView.Syncing`, `_base` logic moves into PathPage |
| A2 | Card full view (`CardFullViewOpener`, `TakeoverView`) | `Takeover.Open(..., origin: stack.SlotOfBlock(key))`; FullView.Scroll added as part; Capture = `{Block}` | the 2 hand Keeps, the Visit (`:64-72`), `ReturnToPage`'s scroll, `TakeoverView.Syncing`; open AND close from the block |
| B1 | Media item (`MediaPageMount`, `MediaPathLink`) | item View.Open(line.Address, "item", origin = `MediaOrigin.Element`); Capture = `MediaLineState`, Restore = `media.Return(line)`, Lost = `media.Close()`; carousel = `Show(next)` | `_returning`, the item's Visit/Keep; the link keeps only Media's own: level pop → ReturnTo, MD-677 in-card gallery, gallery line (a PathPage of `MediaGalleryMount`) |
| B2 | CardPath (the sheet) | sheet composes `PathPage("card", sheet.Root)` + Stack.Scroll part; Capture = `{Stop}`; `Opened`/`OpenOther` → `Open(..., start / jump place)` | `KeepCard`, `OnPageReturned` routing (≈120 lines); place-select-then-restore stays Card's Restore |

Split: **A** (A1-A2, Services + Card, smallest proof: back to a block page at its scroll, open/close from the block) and **B** (B1-B2, AppShell + Media + Card sheet). B waits for A's prints. Reason: A changes the skeleton, B moves the two largest copies; each stays M with its own test set.

## 4. Guard
`kit_lint.py` §10 «path by hand»: in `Framework/**/Runtime/**/*.cs`, a match of `\.Visit\(|\.Keep\(|PageReturned\s*[+-]=|\.ReturnTo\(` outside `Ui/Screens/PathPage.cs`, `Services/Runtime/Navigation/`, `AppShell/Runtime/Router/` = red. Shrink-only baseline in `kit_lint.baseline`: after A = `CardPath.cs`, `AppMediaHost.cs`; after B = only `AppMediaHost.cs` lines for Media's level pop / MD-677 (named, with why). Proof case: a fixture file with a bare `router.Visit(` turns it red (tools/tests).

## 5. Prints (design, acceptance 2) — Unity, 4 looks (Premium/Playful × light/dark), 390 px
Capture with the effect driver's pinned time (skill `visual-check`, Phase A), frames at 0 · ½ · 1 of the «page» role. One sheet per row, mockup | Unity where a print exists (motion has no mockup: the sheet shows the frames beside the decided page print).
| file (`TestEvidence/rounds/U-KIT-PAGE-A/`) | shows | checklist |
|---|---|---|
| `open-block_<look>.png` | block on the card → page grows from its slot (3 frames) | 1. frame ½ sits over the block's rect? 2. head legible at 1? |
| `close-block_<look>.png` | ‹ → page shrinks back into the same slot | 3. ends on the slot, card unchanged under it? |
| `return-as-left_<look>.png` | block page scrolled to section 3 → viewer → ‹ (before / after pair) | 4. same section at the same y (±1 row)? |
| B: `open-item_<look>.png`, `close-item_<look>.png`, `return-item_<look>.png` | tile → item page and back; item with a chosen point, panel at Half, gallery filter → ‹ shows them all | 5. point, panel stop, filter, paused time as left? |
Reduce Motion: one print per kind (fade frame ½) in Premium light.

## 6. Data: what a page captures (`PageState`, memory only on its router line, 20 lines, never saved, never settings — `_settings.md` §1)
| field | owner | today |
|---|---|---|
| `Owner` | PathPage | (type test in CardPath:139) |
| `Scroll` | the skeleton's scroller part (PageView `Scroll(...)`, sheet Stack, takeover FullView) | `CardPageState.Scroll`, `CardFullPageState.Scroll` |
| `Own` | the page's owner: Card `{Stop}` (sheet), `{Block}` (full view); Media `MediaLineState` (subject, item, origin, filter, page) | the same classes, minus Scroll |
| — origin | live only (PathPage.Origin) | `MediaOrigin.Element` |
**Room for U-KIT-ITEM** (adds, changes nothing here): one `IPagePart` of the item skeleton + fields on `PageState`: `PanelHeight` (divider position, pt), `PanelHidden`, `PanelLast` (height ⌃ restores), `Full`, `BeforeFull {PanelHeight, Scroll}`. Full is not a line (no Visit); `BackInside` = exit Full. Then `MediaItemState.PanelStop/PanelScroll/FullShownAt` leave Media. Rec.: a page left while in Full (a point's link) comes back in Full with commands shown.

## 7. Build acceptance (A ≤ 4 rows, B ≤ 2)
| # | claim | proof |
|---|---|---|
| A1 | PathPage visits, keeps the top page before a child, restores its own line, ignores others, one replay flag | `test: PathPageTests` (EditMode, fake router) |
| A2 | Card full view opens from and closes to its block; back to it at its scroll; no hand Visit/Keep left in Card full view | `test: AppPathSceneTests` + new `BlockPage_BackFromViewer_ShowsItAtItsScroll`; `run: kit_lint.py` |
| A3 | prints open/close/return × 4 looks + Reduce | `img: open-block_*`, `close-block_*`, `return-as-left_*` |
| A4 | guard red on a hand Visit outside PathPage | `run: python tools/tests/test_kit_lint.py` (new in A: a fixture with a bare `router.Visit(`) |
| B1 | Media item and gallery on PathPage: tile → item → ‹ as left (point, stop, filter, paused); `_returning` gone | `test: AppPathSceneTests`, `CardStoryMediaGalleryTests`, IP `ASwipeOnTheItemBar_…`; `img: *-item_*` |
| B2 | CardPath on PathPage; baseline shrinks to Media's named lines | `test: AppPathSceneTests` (whole), `AppRouterTests`; `run: kit_lint.py` |

Questions (rec. taken): Q1 split A/B — rec. yes. Q2 a page left in Full returns in Full — rec. yes. Q3 `Replaying` as one static on `ScreenRouter` (router is one per app) — rec. yes.
