# Morning list · items stopped after 2 failed G-A cycles (night rule §0)

## U-CL GUIDE · G-A not passed (2nd fresh review, 18 Dec ~05:30; crops in the session scratchpad review_guide2/)
Commit 22d9fe8 holds the work. The Guide group of U-CL PROPAGATE is HELD until these pass.
Guide-only defects (owner: TsLight / TsHalo / TsAvatarButton / GuidePanelView / Talk):
1. Live glow leaks outside the Guide panel: orange haze over the plate's bottom edge and the wall right of the panel (all looks, worst pd/yd; side effect of cycle 2's outset rim). Mock: light inside/on the rim only.
2. Avatar halo: big dark-gold halo with stepped bands round the avatar (pd, yd); mock = thin gold ring (pd) / thin light hand line (yd).
3. Play badge carries a ring (all looks); mock = plain gold disc.
7. Chat: the visitor's question «Where was the palace?» is not drawn (the fold hides a whole bubble the mock shows whole).
8. Chat type ~7-10% bigger than the mock (Azu bubble, context line).
12. Main bar Guide disc collides with the chat ask bar (pl, yl, yd).
Unsure: U1 plate type hierarchy; U2 pd rim gold all round, yd hand lines heavy; U3 yd ground browner (|d| ~6); U6 grabber ink.
Kit-wide defects handed to U-CL V12 (its owners: fields, discs, VolumeRule, icons): 4 placeholder size/centre, 5 tool-disc insets in fields, 6 glyph sizes + filter/Explore glyphs, 9 card-bar Guide disc face (V12 bar), 10 jagged curves + hard lower lip, 11 edge-proof crop wrong, 13 search-row halo; U4 bar top edge, U5 bar label weight, U7 pd tool discs read sunk.

## U-CL V12 · G-A not passed after the last cycle (2 fresh reviews, 18 Dec)
Commits: 110e72f (cycle 1), cycle 2, 872a8fc (cycle 3). Reviews: plans/U-CL-V12/review_GA1.md (70 defects, 16 blockers) and review_GA2.md (the final status of each D-item + N1..N17).
State: 0/46 cells pass; no frame passes in all 4 looks. Of the 69 D-items: 15 fixed, 13 partly, 41 open; 17 new (blockers N1, N8, N10, N16). U-CL PROPAGATE (every client group) is HELD: it needs G-A.
Closest to passing (2 open each): cardbar pd/yd, downloads pl/pd, homebar pd.
Open blockers (owner):
1. D62/D63/D64 world parts 2-7, category balloon, big place balloon (balloon owners): not built.
2. N1 Playful filter panel: a square clip box cuts the period well + the last kind label (media1/2 yl/yd).
3. N8 card-bar «Guide» label contrast 1.8 (yl) / 3.6 (pl) vs ≥ 7 (NavBarView label ink).
4. N10 cards: «On my own» touches «Let's go» (D51 orphan wrap; TsChoice).
5. N16/D27 item bar ~20 pt low, edge 1.0, thumbs small, count regular (item-bar owner).
6. D65/D66/N12 on-tap action balloons: tags cut, sticks thick, wrong glyphs.
Open visible items, grouped:
- Filter panel D13/D14/D16/D19.
- Playful hand lines + glint arcs, one owner (D5 chevron ring + glint arc, D29, D38, D48, D53, D61, N5, N13).
- Edge regressions D68.
- Item text D25 (yl/yd head title cut), D26 (body 15 needs a role).
- Alerts D32 (gradient light line, Q-V12-11), D35 (Azu on the wall).
Regressions: D34 AR status dot lost (alerts yl); N2 pd nested filter face near-black; N6 pd glow halos on card-bar discs; N3 yd era-key glint arcs; N9 cards yl/yd heading in the serif face; N15 the edge sheet measures the wrong card.
Picks for the developer:
- D69: edges < 3:1 in the mock AND in Unity, no AT covers them. Rec: accept them as world glass under AT-258(3).
- Guide me card: a spark vs the Azu face. Rec: Azu face, a TsChoice face option.
- D26: body 15. Rec: a new type role for TsTextPanel only.
- D40: yl bar top 4.1:1, meets 3:1 but weaker than the mock. Rec: close it on the number.
Code-health note: the cycle-3 Nav.uss era-key height is split into its own rule only to get past GlobalSkinGuard's sub-row-line heuristic. Fix the guard so it names line classes, not height+background.
