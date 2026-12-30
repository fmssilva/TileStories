# U-ICONS-CHECK (2) — icons still asked locally in client pages

Study, 23 Dec, no Unity. Scan of `TileStories/Assets` (.cs/.uxml, comments stripped, `Ui/Components/Icons/` and tests left out) with kit_lint's own icon positions (`tools/kit_lint.py` §15) **plus** two wider nets: `UiIcons.` used directly, and drawing/alias names as string literals on a line that mentions icon/glyph/key/mark/button/tool/action. Known false hits removed by hand (format names `phone`/`tablet`, token `motion`, setting value `all`, field key `image`, layout `grid`/`list` in ChooseView).

Classes: **drawing** = a UiIcons drawing name that is no function (kit_lint §15 red); **alias** = an old drawing name that resolves through `TsIcons.Aliases` (kit_lint passes it silently); **function literal** = the function id as a string (`"play"`) instead of the constant (`TsIcons.Play`) — resolves, but bypasses the pair/constant.

## Counts per domain

| Domain | drawing | alias | function literal | UiIcons direct | local total (drawing+alias+direct) |
|---|---|---|---|---|---|
| AppShell | 7 | 8 | 6 | 0 | 15 |
| Card | 13 | 6 | 26 | 0 | 19 |
| Find | 1 | 1 | 1 | 0 | 2 |
| Guide | 0 | 1 | 13 | 0 | 1 |
| Media | 6 | 5 | 17 | 0 | 11 |
| Services | 1 | 0 | 0 | 1 | 2 |
| Wall | 6 | 10 | 11 | 0 | 16 |
| PoiEditor (Editor) | 2 | 0 | 0 | 0 | 2 |
| Services (demo) | 39 | 36 | 19 | 3 | 78 |
| Wall (demo) | 1 | 2 | 0 | 0 | 3 |

## Pages that show a different function's drawing (the worst kind — the developer's pick never reaches the screen)

| What the visitor sees | Where (asks) | Should ask |
|---|---|---|
| Guide action/button shows **sparkles**, not the Guide ✦ the developer picked | `Guide/Runtime/Tour/GuideActions.cs:31,33,35`, `Wall/Runtime/Data/OnTapSettings.cs:19`, `AppShell/Runtime/Data/AppShellSettings.cs:109` (`"sparkles"`) | `TsIcons.Guide` |
| Explore shows a **list**, not binoculars | `AppShell/Runtime/AppShellActions.cs:29`, `AppShellSettings.cs:109` (`"list"`) | `TsIcons.Explore` |
| Language shows a **chat bubble**, not A+文 | `AppShellActions.cs:25` (`"chat"`) | `TsIcons.Language` |
| Text size shows **lines** | `AppShellActions.cs:27`, `AppShellSettings.cs:62` (`"lines"`) | `TsIcons.TextSize` |
| 360° on tap shows a **compass** | `OnTapSettings.cs:25` (`"compass"`); demos `ComponentGalleryPages.cs`, `ComponentGalleryV12Page.cs`, `ComponentGalleryMediaControls.cs` | `TsIcons.View360` |
| Then/now shows **compare** (two boxes), not the before/after ref | `OnTapSettings.cs:24` (`"compare"`), `Card/Runtime/Sheet/Screen/CardIconKeys.cs:45` (`[Split] = TsIcons.Compare`) | `TsIcons.BeforeAfter` |
| Guided tour shows **play** | `Media/Runtime/Page/MediaItemPage.cs:553` (`parts ? "grid" : "play"`), `GuideActions.cs:30` (Start the tour) | `TsIcons.GuidedTour` |
| Offline shows a **cloud**, not the wifi-slash | `AppShell/Runtime/Notices/NetworkNoticeView.cs:43,49`, `Wall/Runtime/Rules/Session/ArStatusRule.cs:125` (`"cloud"`, same icon for slow and off) | `TsIcons.Offline` when off (slow may keep `cloud`) |
| Light/dark row shows the content symbol **sun** (not the Mode pair) | `AppShellSettings.cs:62` (`"sun"`, a `Symbols` entry, so no lint sees it) | `TsIcons.Mode` (pair sun/moon) |
| 3D model on tap shows the **AR cube** | `OnTapSettings.cs:25` (`"ar"` for model_screen) | `TsIcons.Model3d` |
| Mic in the search bar / guide ask bar | `Find/Runtime/Screen/Search/SearchOverlayView.cs:51`, `Guide/Runtime/Tour/Screen/GuideOptionsSheet.cs:80` (`"mic"` literal) | `TsIcons.Mic` (drawing still to choose: `new_icon_options.html`) |
| Play/pause swapped by hand (`playing ? "pause" : "play"`) instead of the registry pair | `Card/Runtime/Audio/Screen/CardMiniFace.cs:151,172`, `Card/Runtime/Blocks/Guides/AudioGuideBlockView.cs:173`, `Card/Runtime/Blocks/Media/VideoPanel.cs:209`, `Media/Runtime/Page/MediaItemPage.cs:347`, `Media/Runtime/Page/MediaItemPanel.cs:411`, `Media/Runtime/Page/Pieces/AnimationOverlay.cs:121`, `Media/Runtime/Page/Pieces/FloatingVideo.cs:95`, `Guide/Runtime/Tour/Screen/GuideCardStrip.cs:77`, `GuideOptionsSheet.cs:131` | `TsIcons.Play` + `On` (Action pair) |
| Close shown as **down** | `Guide/Runtime/Ask/Screen/GuidePanelView.cs:101` | `TsIcons.Minimise` if it minimises, else `TsIcons.Close` |

## Lint gap

kit_lint §15 counts only names that are a drawing and **not** a function or alias (`icon_names()` puts the alias keys in the same set as the functions). So `"gear"`, `"heart"`, `"user"`, `"sliders"`, `"expand"`, `"image"`, `"headphones"`, `"onWall"`… pass green, though they name a drawing. Also it does not see a function asked by the wrong id (table above), nor names passed through helper calls (`Options(…, StyleIcons)`, `MarkOf()`, `AddOption(…, "tour")`). Recommendation for U-ICONS-2: §15 flags aliases too (the loader keeps resolving them in saved JSON; code must use `TsIcons.<Function>`), and a test that each `ActionDef`/`ItemRef` icon is a function id.

## Every hit, by domain and file

`line:name [class]` — d drawing, a alias, f function literal, U UiIcons direct; `*` = found by the wide net, not by kit_lint positions.


### AppShell

- `AppShell/Runtime/AppShellActions.cs` (7): 25:chat [d], 27:lines [d], 29:list [d], 30:user [a], 31:gear [a], 32:heart [a], 34:ar [f]
- `AppShell/Runtime/Data/AppShellSettings.cs` (6): 62:lines [d], 109:list [d], 109:sparkles [f], 109:user [a], 111:gear [a], 111:ar [f]
- `AppShell/Runtime/Notices/NetworkNoticeView.cs` (3): 43:cloud [f], 49:cloud [f], 53:check [f]
- `AppShell/Runtime/Notices/StandingPillView.cs` (1): 12:user [a]
- `AppShell/Runtime/Onboarding/Screen/ChooseView.cs` (3): 56:sparkle [d*], 56:expert [d*], 56:people [a*]
- `AppShell/Runtime/Onboarding/Screen/HelloView.cs` (1): 116:tour [a*]

### Card

- `Card/Runtime/Audio/Screen/CardMiniFace.cs` (7): 99:play [f], 151:pause [f], 151:play [f], 169:headphones [a], 169:play [f], 172:pause [f], 172:play [f]
- `Card/Runtime/Blocks/About/FunFactBlockView.cs` (1): 117:turn [d]
- `Card/Runtime/Blocks/Community/FeedbackBlockView.cs` (2): 139:thumbUp [d], 139:thumbDown [d]
- `Card/Runtime/Blocks/Guides/AudioGuideBlockView.cs` (3): 55:play [f], 173:pause [f], 173:play [f]
- `Card/Runtime/Blocks/Media/GalleryMediaLook.cs` (1): 70:animate [f]
- `Card/Runtime/Blocks/Media/PreviewBlockView.cs` (1): 90:expand [a]
- `Card/Runtime/Blocks/Media/VideoBlockView.cs` (1): 61:play [f]
- `Card/Runtime/Blocks/Media/VideoPanel.cs` (5): 68:play [f], 82:play [f], 102:expand [a], 209:pause [f], 209:play [f]
- `Card/Runtime/Blocks/Navigation/NavContentsBlockView.cs` (1): 273:check [f]
- `Card/Runtime/Blocks/Play/CollectBlockView.cs` (1): 77:check [f]
- `Card/Runtime/Blocks/Play/KnowledgeCheckBlockView.cs` (4): 95:check [f], 229:check [f], 229:close [f], 256:check [f]
- `Card/Runtime/Blocks/Play/PollBlockView.cs` (1): 165:check [f]
- `Card/Runtime/Elements/PullQuoteElement.cs` (1): 26:quote [d]
- `Card/Runtime/Elements/VideoElement.cs` (1): 54:play [f]
- `Card/Runtime/Sheet/CardActions.cs` (2): 33:lines [d], 34:tablet [d]
- `Card/Runtime/Sheet/CardShowActions.cs` (2): 23:lines [d], 25:gallery [f]
- `Card/Runtime/Sheet/Screen/CardIconKeys.cs` (6): 43:jumpTo [d*], 44:lines [d*], 44:grid [d*], 46:timeline [d*], 46:chat [d*], 46:chart [d*]
- `Card/Runtime/Sheet/Screen/CompactRowView.cs` (1): 63:expand [a]
- `Card/Runtime/Sheet/Screen/PoiCardSheetView.cs` (4): 95:toScreen [a], 95:onWall [a], 95:map [f], 213:close [f]

### Find

- `Find/Runtime/FindActions.cs` (1): 12:compass [d]
- `Find/Runtime/Screen/Search/SearchOverlayView.cs` (2): 51:mic [f], 53:sliders [a]

### Guide

- `Guide/Runtime/Ask/Screen/GuidePanelView.cs` (3): 98:gear [a], 101:down [f], 104:up [f]
- `Guide/Runtime/Tour/GuideActions.cs` (4): 30:play [f], 31:sparkles [f], 33:sparkles [f], 35:sparkles [f]
- `Guide/Runtime/Tour/Screen/GuideCardStrip.cs` (3): 38:up [f], 77:play [f], 77:pause [f]
- `Guide/Runtime/Tour/Screen/GuideOptionsSheet.cs` (4): 42:down [f], 80:mic [f], 131:play [f], 131:pause [f]

### Media

- `Media/Runtime/Page/GalleryFilterBar.cs` (2): 43:order [f], 186:image [a*]
- `Media/Runtime/Page/MediaGalleryPage.cs` (1): 119:sliders [a]
- `Media/Runtime/Page/MediaItemPage.cs` (7): 347:pause [f], 347:play [f], 490:grid [d], 491:back [f], 553:grid [d], 553:play [f], 560:turnPhone [a]
- `Media/Runtime/Page/MediaItemPanel.cs` (5): 170:info [f], 229:turn3d [d], 405:animate [f], 411:pause [f], 411:animate [f]
- `Media/Runtime/Page/MediaTileView.cs` (1): 103:headphones [a*]
- `Media/Runtime/Page/Pieces/AnimationOverlay.cs` (5): 38:again [d], 99:pause [f], 110:sparkle [d], 121:pause [f], 121:play [f]
- `Media/Runtime/Page/Pieces/FloatingVideo.cs` (4): 44:pause [f], 54:close [f], 95:pause [f], 95:play [f]
- `Media/Runtime/Page/Pieces/ModelPiece.cs` (1): 88:turn3d [d]
- `Media/Runtime/Page/Pieces/SeeThroughRuler.cs` (2): 30:eye [a], 39:check [f]

### Services

- `Services/Runtime/Ui/Components/Show/TsDemoHand.cs` (2): 12:Of("hand") [U*], 12:hand [d*]

### Wall

- `Wall/Runtime/Data/OnTapSettings.cs` (10): 19:sparkles [f], 19:info [f], 20:image [a], 20:heart [a], 24:compare [f], 24:gallery [f], 25:ar [f], 25:compass [d], 29:info [f], 29:heart [a]
- `Wall/Runtime/Panel/World/PlacingAidsView.cs` (2): 13:phone [d*], 13:user [a*]
- `Wall/Runtime/Panel/World/WallPanelView.cs` (1): 183:expand [a]
- `Wall/Runtime/Rules/OnTap/OnTapRule.cs` (1): 147:image [a]
- `Wall/Runtime/Rules/Session/ArStatusRule.cs` (9): 101:image [a], 101:grid [d], 102:scan [a], 123:frame [d], 125:cloud [f], 126:ar [f], 127:image [a], 128:again [d], 129:gear [a]
- `Wall/Runtime/Session/Screen/ArStatusPanelView.cs` (4): 38:phone [d], 39:ar [f], 54:ar [f], 103:close [f]

### PoiEditor (Editor)

- `PoiEditor/Editor/Shell/EditorIndex.cs` (2): 115:help [d*], 163:help [d*]

### Services (demo)

- `Services/Dev/ComponentGallery/ComponentGalleryLevel4.cs` (7): 23:spark [f], 36:list [d*], 36:user [a*], 100:cc [f], 101:film [d*], 101:wand [d*], 101:expand [a*]
- `Services/Dev/ComponentGallery/ComponentGalleryLevels.cs` (13): 81:close [f], 83:map [f], 84:down [f], 87:gear [a], 88:scan [a], 147:order [f], 152:order [f], 162:offline [f], 209:image [a], 210:model3d [a], 213:film [d*], 213:film [d*], 225:image [a]
- `Services/Dev/ComponentGallery/ComponentGalleryMediaControls.cs` (9): 67:grid [d*], 67:model3d [a*], 67:compass [d*], 67:image [a*], 68:Of("icon") [U*], 108:onWall [a*], 115:onWall [a*], 117:toScreen [a], 117:onWall [a]
- `Services/Dev/ComponentGallery/ComponentGalleryPages.cs` (15): 158:chat [d*], 166:chat [d*], 395:list [d*], 395:user [a*], 442:grid [d*], 444:compass [d*], 511:chat [d*], 512:tour [a*], 567:compass [d*], 645:image [a*], 749:list [d*], 749:user [a*], 954:image [a*], 954:model3d [a*], 954:compass [d*]
- `Services/Dev/ComponentGallery/ComponentGallerySheet.cs` (5): 57:chev [a], 58:chev [a], 95:pause [f], 95:stop [f], 104:play [f]
- `Services/Dev/ComponentGallery/ComponentGalleryTemplates.cs` (1): 117:sparkles [f]
- `Services/Dev/ComponentGallery/ComponentGalleryV11Page.cs` (4): 78:gear [a*], 95:eye [a*], 125:spark [f], 143:spark [f]
- `Services/Dev/ComponentGallery/ComponentGalleryV12Page.cs` (43): 75:cc [f], 76:film [d*], 76:wand [d*], 76:expand [a*], 138:pin [a], 219:image [a*], 219:model3d [a*], 219:compass [d*], 220:Of("icon") [U*], 246:grid [d*], 246:model3d [a*], 246:compass [d*], 247:Of("icon") [U*], 262:sort [a], 290:image [a*], 290:heart [a*], 315:phone [d], 316:user [a], 329:phone [d], 339:animate [f], 377:gear [a*], 414:spark [f], 432:list [d*], 432:user [a*], 469:film [d], 469:film [d], 469:play [f], 470:film [d], 470:film [d], 470:film [d], 471:film [d], 471:film [d], 472:film [d], 472:film [d], 473:film [d], 473:film [d], 474:film [d], 474:film [d], 475:film [d], 475:film [d], 476:tour [a], 476:ar [f], 493:heart [a]

### Wall (demo)

- `Wall/Dev/WorldStatesDemo.cs` (3): 74:eye [a*], 74:sparkle [d*], 74:expand [a*]

Notes: `Card/Runtime/Sheet/Screen/CardIconKeys.cs` is the card's own alias table (U-CL-CARD-2 owns it); its drawing names (`lines`, `grid`, `jumpTo`, `timeline`, `chat`, `chart`) have no function yet. `Services/Runtime/Ui/Components/Show/TsDemoHand.cs` reads `UiIcons.Of("hand")` for the demo finger — a kit part, acceptable. Editor: `PoiEditor/Editor/Shell/EditorIndex.cs:115,163` (`help`) — the Editor has its own icons, outside the app registry.
