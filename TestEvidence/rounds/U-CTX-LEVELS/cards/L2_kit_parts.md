# L2 design: the round's kit parts (kit.md rows)

- PageView ``Ui/Screens/PageView.cs`` -- A page over its host (the card's TakeoverView, the Media item page): the kit Top bar... options: \ · demo: Wall ...
- TsPanelBar* ``Ui/Components/Surfaces/TsPanelBar.cs`` -- The Panel bar (1.2.6, MD-482): a page's top or bottom bar surface under the row a... options: Surface; Side · demo: Pages, Templates, V12Page
- TsMediaFrame* ``Ui/Components/Media/TsMediaFrame.cs`` -- The Media frame: every block picture's frame. options: Picture; Flush; Bleed; ThumbRadii: m, s, round · demo: Pages, V12Page
- TsCommandRows ``Ui/Components/Page/TsCommandRows.cs`` -- The Command rows: an item's two floors of commands (AT-208, MD-475/476): row 1 this item's (a... options: Form; Fill · demo: Level4, Pages, V12Page
- TsPanel* ``Ui/Components/Surfaces/TsPanel.cs`` -- The Panel: the container that wears a surface kind (TsSurface); lit (CTA), with its head. options: Kind; Size; Cta; Sizes: s, m, l · demo: MediaControls, Pages, Templates, V11Page, V12Page
- TsItemBar* ``Ui/Components/Page/TsItemBar.cs`` -- The Item bar: a bar panel holding the Guide, the list's thumbs (media thumbs, a badge... options: - · demo: Pages, V12Page
- TsMini ``Ui/Components/Mini/TsMini.cs`` -- The Mini: the card's small sheet at the screen's foot, the guide's controls with it. options: - · demo: Levels
