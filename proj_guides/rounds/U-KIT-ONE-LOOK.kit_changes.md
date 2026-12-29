# What changes in the kit (input for U-KIT-ONE-LOOK)

Rule: the default lives in the kit; the demo pages and the app pages create each part with no look arguments. A look change = a kit default (token, theme, kit parameter, App tab Editor row). Items marked (P) are proposals waiting for his ok on the review page; the rest are his decisions of 29 Dec.

| Part | Default | What changes in the kit |
|---|---|---|
| Main bar | app | `TsIcons.Explore` (binoculars) stays the default. Demo pages stop asking for the «list» glyph by name (`ComponentGalleryPages.cs:399`, `ComponentGalleryLevel4.cs:39`); they create TsNavBar with no args. |
| Search bar | app | TsField search default = the app field (mic + filters inside; status dot on the AR button). It exists only on the wall/home screen: remove search from every demo situation that shows it under a top bar (`ComponentGallerySituations` wall_card/wall_dock/content rows, DemoLevel3/4, Helpers, Celebrations walls). |
| Search results | later | Search domain (U-CL-FIND). |
| Card bar | demo | TsNavBar default indicator = raised disc + sinking bar (NB-101). Delete `CardNavBarSettings.indicator` (`NavBarRule.cs:176`, default «pill») with a data migration; `NavBarView.cs:127-138` stops building `TsNavBar.Look` from card data. Pill stays only on the option sheet. |
| Top bar | demo | Clients create TsTopBar with role/data only (title, path, actions, filter row). |
| Top bar over an image (P) | follows the mode | Remove `Flow.Bar.OverMedia = onPicture` (`PoiCardSheetView.cs:315`); `--ts-topbar-over-media` follows the mode (cream in light looks, dark in dark looks); value in U-KIT-TOPBAR-E. Fix the long title passing under ‹ (PD/PlD, item page). |
| Bottom bars over a page (P) | bar paper | TsNavBar picks the sheet glass itself when it sits over a page (not the blurred wall); the disc's cradle is filled with the bar's glass. |
| Dock (P) | kit dock | TsSheet dock paper token near-opaque (tb3) in PD, PlL, PlD. The Guide panel at home (hand-made head G1-G8) uses the kit dock. |
| Card paper (P) | near-opaque, trace of wall | One `--ts-glass-sheet` value for card, sheet and TplFull/TplSheet (dc-13/15); set from the GLASS-SEEN paper sheet. |
| On tap (P) | app recipe | The theme's style recipe (`OnTapHost.cs:160-164`, `OnTapComposeRule.StyleRecipeOf`) is the default: Premium = card with photo + 4 discs, Playful = balloon. DemoV12OnTap reads the same recipe. |
| Item page (P) | app bar + demo panel | TsItemPage default: TsItemBar with thumbs and «n of N» (as the app), TsPanel paper as the demo (opaque, legible). DemoItem fills the item bar. |
| Gallery (P) | demo | No change. |
| Mini (P) | as is | No change; optionally a demo row for the place Mini. |
| Explore page (P) | List skeleton | `ExploreView.cs` (domain UI class, kit_lint §9) is replaced by the List skeleton (TplList). |
| AR status panel (P) | kit panel | AppShell's hand-made panel → TsPanel + TsListRow, opaque paper. |
| Notices and toasts (P) | inverse tone | TsNotice / toast tone token inverse to the look (b4); was right on 21 Dec, check the TsVolume «Seen» change from U-KIT-GLASS-SEEN. Same for the inverse band on surfaces. |
| Dark looks (P) | charcoal / indigo | Theme surface steps: PD charcoal steps, PlD royal-indigo steps, not near-black. «…Dark» (interior wall) variants must show the interior grade. |
| Celebration (P) | stars + medal | Defaults: star panel for a goal, medal for a route; «Next» = full gold pill (h1). Confetti, Seal, Burst leave the demo page (option sheet only). |
| Card marks (P) | demo + fix | Lined grid: label and «Tiles 12 000» overlap «Step 1». |
| Item bar / page bars (P) | demo + fix | Long title drops whole parts, never an ellipsis inside a word. |
| Timeline (P) | demo + fix | «now» lane open: empty boxes instead of the pictures. |
| Separators, buttons, controls, icons, sub-row, commands, media head, helpers, motion, transfers (P) | demo | No change. |
| Demo frame | — | DemoV12Controls and DemoV12OnTap end at ~790 px (demo-only). |
| 37 parts only on old gallery pages (P) | — | Give each a «as the app» row on an App tab demo page; the 19 parts with no demo: only the visible ones (path list, float player, illustration, period head, voice wave, loader, demo ring, comet). |

## Client lines that set a look today (must go, from `U-KIT-REAL-VS-DEMO/local_looks.md` §A)
- `Media/Runtime/Page/TimeRows.cs:87` `pill.Form = ButtonStateRule.FormChecked`
- `Card/Runtime/Elements/CalloutElement.cs:71` `Bar.Ink = …`
- `Card/Runtime/Elements/PullQuoteElement.cs:76` `Bar.Ink = …`
- `Card/Runtime/Sheet/Screen/OpenSectionView.cs:95` `Divider.Form = …`
- `Card/Runtime/Sheet/Screen/PoiCardSheetView.cs:315` `Flow.Bar.OverMedia = onPicture`
- `Card/Runtime/Blocks/Ar/PlaceInArBlockView.cs:82` `Button.Kind = …`
- `AppShell/Runtime/Main/ArPopHost.cs:195` `Button.Strong = …`

Each is classified role/data (stays) or look (leaves); the look ones move to a kit default or a state the part derives itself.
