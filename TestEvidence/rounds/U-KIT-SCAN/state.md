# U-KIT-SCAN · page state on the path: what a skeleton must give the router (acceptance 2)

Base c01026e, read only. Paths under `TileStories/Assets/Framework/`.

## What exists
- Port: `Services/Runtime/Navigation/ScreenRegistries.cs:227-264` `IScreenRouter` — `Visit(address, kind, jump, start, state)`, `Keep(address, state, now)`, `ReturnTo`, `ClosePath`, `Here`, `Crumb()`, `List()`, `BeginGuide/EndGuide`, `OwnsBackKey`, events `PageReturned(address, state)` and `PathChanged`. Holder `Services/Runtime/Navigation/ScreenRouter.cs` (`ScreenRouter.Current`, set by AppShell at boot).
- Rule: `AppShell/Runtime/Rules/Router/RouterRule.cs` (pure; NB-60..80, MD-547..551: one line per PAGE, address = ids, kind ∈ card · gallery · item · block · viewer · term · compose · story · game · album · city, jump ∈ "" · link · guide · place, state = the owner's state at rest, memory only, 20 lines, root pinned). Adapter `AppShell/Runtime/Router/AppRouter.cs` raises `PageReturned` for a page shown again (`AppRouter.cs:127`).
- Skeleton `Services/Runtime/Ui/Screens/PageView.cs` wires **only the head**: `Bar.Path.Use(router)` (path line), `OpenList()` (PathListView), `GoBack()` → `router.Back()`, `EndPath()` → `ClosePath()`, `Close()` → `ReturnTo(_base)`, and `Clear(was)` → `Keep(was, null, Address)`. It never calls `Visit`, never captures a state, never listens to `PageReturned`.

## Who wires it by hand today (the copies a skeleton would absorb)
| owner | file | Visit | Keep (state) | PageReturned → restore |
|---|---|---|---|---|
| Card (the card) | `Card/Runtime/Sheet/Screen/CardPath.cs` | on open (`:90`, `:102` with jump place) | `CardPageState {Scroll, Stop}` (`:111`) before a page opens over it | `OnPageReturned` (`:127`): card again at scroll and stop; another owner's page or "" closes |
| Card (block page / viewer in the takeover = a PageView) | `Card/Runtime/Sheet/Screen/CardFullViewOpener.cs` | `:72` kind block/viewer | `CardFullPageState {Block, Scroll}` (`:66`) | `:77-82` `FullView.ReturnTo(state.Scroll)` |
| Media (gallery, item = a PageView) | `AppShell/Runtime/AppMediaHost.cs:60-160` `MediaPathLink` (the bridge lives in AppShell because Media sits below it) | `OnOpened` `:115`, link `:126`, place `:132` | `MediaLineState {Address, Kind, Subject, Item, Origin, Page, Filter}` (`Media/Runtime/Service/MediaState.cs:40`); carousel next item = same line, `Keep(old, line, now)` `:147` | `OnReturned` → `MediaService.Return` (paused, MD-506) |
| Guide | `Guide/Runtime/Show/GuideShowDirector.cs:76, 255`, `Guide/Runtime/Tour/GuideActions.cs:60-72` | — | — | — (only BeginGuide/EndGuide) |
| Find, AppShell screens (Explore, Settings/You when built), Guide panel, On tap, onboarding | — | **none** | none | none |

So 2 owners (3 files: CardPath 181 lines, CardFullViewOpener 112, MediaPathLink 123, comments included; not all of it is path code) repeat one pattern: «visit on open · keep my state before a child opens or at rest · restore it when the router hands the line back · close when another owner's page or "" comes back». Every new page (Find results, Album, Stories, Routes, Settings) would copy it again.

## What a page skeleton must give the router (the contract)
1. **Address** (show path of ids, NB-74) and **kind** (MD-549), plus **jump** and **start** (who opened it: a base control = new path).
2. **Visit** when it becomes the shown page; nothing while the router itself is replaying (`PageView.Syncing`, Media's `_returning`, `TakeoverView` quiet flag — today three different flags).
3. **State at rest**: a capture the router can hold — the page's scroll offset always (the skeleton owns the scroller), plus the owner's own (sheet stop, chosen item, filter, playback position paused).
4. **Keep** before a child page opens over it and when its content changes at rest; `now` when a carousel shows the next item on the same line.
5. **Restore** on `PageReturned(address, state)` for its own address: the page shows as it was, media paused (MD-506); another owner's address or "" → close quietly.
6. **Head**: Back = `router.Back()`, ✕ = `ClosePath()`, the path line and list (already in PageView).
7. **Guide landing** (MD-551): pages opened while `BeginGuide` is on are one line — nothing for the page to do if it only calls Visit.
8. **Open from its origin and close back** (motion.md §2): the origin element at Visit time is the same one the close goes back to; if the skeleton holds it, both the motion and the path use one handle.

## Options
| | A · PageView owns the path (a `PagePath` inside the skeleton) | B · a kit helper `PathPage` any skeleton composes (PageView, TsScreen screens, sheet pages) | C · keep hand wiring, add an interface + one generic AppShell bridge |
|---|---|---|---|
| what | `PageView.Open(address, kind, jump, origin, capture, restore)`; PageView calls Visit, Keep(capture()) on Clear / before a child, listens to PageReturned while open, calls restore(state) or Shut; scroll captured by default | `new PathPage(root, scroller) { Address, Kind, Capture, Restore }` with the same calls; PageView makes one for itself; a TsScreen-based page (Find, Settings) makes one too | `IPathPage {Address, Kind, Capture, Restore}`; owners implement it; AppShell's `PathLink` registers any IPathPage (generalising `MediaPathLink`) |
| copies removed | Card full view + Media item now; Card's card line stays (the sheet is not a PageView) | all three (CardPath too: the sheet composes a PathPage) | none removed at once; the bridge shrinks |
| new owners (Find, Album, Settings) | only if they use PageView | yes, whatever skeleton | each implements 4 members + registers |
| layering | Services only (router port is in Services) | Services only | AppShell stays the one bridge (as today for Media) |
| risk | PageView grows; the card sheet keeps its own copy | one more kit helper (L5 helper, kit.md) | the pattern stays per owner; easy to forget restore |
| size | M (Services + Card + AppShell/Media bridge) | M-L (also CardPath) | S-M |

**Recommendation: B**, used by PageView by default (so A's one-call form is what a page sees): one kit owner of «a page on the path» for every skeleton, the scroll and the origin held where the page is built, the three replay flags merged into one. Media's AppShell bridge keeps only what is Media's (its levels, the in-card gallery MD-677). Order: B with PageView + Card full view first (smallest proof: back to a block page at its scroll), then Media item, then CardPath, then new pages use it from birth. Needs no option sheet (behaviour, no look); needs the developer's go because it changes the kit (L5, size L by `__AI_worker.md` §2).
