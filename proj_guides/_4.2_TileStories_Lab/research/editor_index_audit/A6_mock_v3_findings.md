# A6 · Where the Editor index v1 was ambiguous while building the organisation mock v3 (2026-11-17)

**Source:** the builder of `design_review/media_org/media_org_mock.html` v3. It built the mock from `lab_src/EDITOR_INDEX.md` v1 and hit these 15 points. Each is input for the index v2 consolidation.

1. **A route page about a place triggers Move up.** Stop 4's page showing the Paço image tour puts that component outside its home. Every route page that shows a place's media would push it up to `_wall`. Does a route stop whose target is that POI count as the POI's own user?
2. **Do links count as uses?** A "plays" link (stop 4 → the Curtains) would make the curtains "used outside its home". The mock counts "opens" links and excludes "plays" links. The index says neither.
3. **Move up with shared files.** Media components and media files each have a home. When one component that uses a shared file moves up, does the file move too? The mock moves a file only when every component using it has moved, which leaves a wall component pointing at a POI-home file.
4. **App-level media in a one-wall app.** App › On every wall holds App-level Media here, but an App Library exists "only with several walls". The Welcome glint's component then has no lawful home. The mock gave it Framework stock.
5. **A block's media swap: a block override or the Media here's content?** D17 lists "a media swap" as a block's declared property, while a Media here's component is its content. The two lists overlap.
6. **Placement versus surface.** D17 lets a use override "intensity, placement and cue". Since the five surfaces there is no separate placement, and EFFECTS §8.4 limits intensity to the wall. So a card Media here's only declared property is its cue.
7. **The hero's name and summary.** Index 3.3.1 puts them in Identity, but the hero block shows them, and the Hero kind declares no words. Is that intended?
8. **One-use card-part looks.** "Save as a new look…" from one block makes a look used by one block. That is allowed in Detail Card, but one-use looks pile up and there is no "Move down". How does this square with E1, no look below the wall?
9. **Templates live in Detail Card, but Apply happens elsewhere** (Places › POI › Card; Experiences for page templates). Does Detail Card offer Apply, or only "Picked in" links?
10. **Group by "what it does" is per kind, not per presentation.** A 3D viewer explores in a card but changes the wall when on the wall. Portal could be "Change the wall" or "Compare".
11. **Buttons on tap versus the On-tap look.** "Hide a button" is a declared property of the On-tap look, while choosing buttons By hand is a Places setting: two homes for one task. Which look does an Automatic button's media play with?
12. **Moments versus the cue Button.** Both are entries in App › Screens › Explore menu: a Moment opens an Experience, Today's map toggles a Media here. Who owns the menu entry's word: the menu (App) or its target?
13. **The Guide line cue.** A wall-wide line that triggers media ("The river was busier…") has no clear owner between Guide › The mascot speaks up and Places › the zone.
14. **Texts check coverage.** Configuration words inside components (hotspot labels, animation names, link labels, button labels) are named neither in the Texts check's filters nor in §1.2's content words.
15. **Undo grain for text.** The index asks for "one Undo step" per row change but does not define the grain for typing (per keystroke, per focus, per word).
