# U-PG worker findings before the scope change (15 Dec 21:40), to verify in the merge
1. Top bar exists twice in the kit: `Services/Runtime/Ui/Components/Page/PageTopBar.cs` (head row) and `Components/Surfaces/TsPanelBar.cs` Top form (own lead/title/trail + large title, ctor ~:46; only ComponentGallery uses it). The card paints its own band (TopShade/ChromeBand/TopFade) in `Card/Runtime/Sheet/Screen/PoiCardSheetView.cs:24-35`, apart from `TsPanelBar.Paint`.
2. Pages build their own heads: `MediaItemPage.cs:103,840` local `md-page-line` subtitle in `PageTopBar.Head` (against NB-81); `GuidePanelView.cs:98-123` hand-built head; `GuideOptionsSheet.cs:43-47` hides the kit sheet head and adds its own ⌄; `EntryPageView.cs:52-55` own top strip (dots pill + language slot); `ExploreView.cs:28-34` own title and line.
3. You/Settings have no view: `AppLaunchHost.cs:91-92` registers only Start and Explore.
4. The demo Gallery page is empty with a grey dot (`TestEvidence/DesignSystem/demogallery_premium_light_phone.png`).
Direction (not verified): one TsTopBar = PageTopBar + the TsPanelBar Top form, with an in-panel form (Guide panel head) and a dots-pill lead (onboarding).
