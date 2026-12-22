# U-LAB-CATCHUP: what is still different (the other half)
1. Nodes 1.2.2 Level 1, 1.2.3 Level 2, 1.2.4 Level 3, 1.2.9 Media kit are empty stubs (key `stub-<number>`): no pages, no rows drawn.
2. Playful glass is only tinted and alpha'd (PlL .60, PlD .88, blur 0); its stickers (hard outline, shine, solid faces) still come from the old Balloons look, not Unity's Playful (same glass and relief as Premium, thin brush line).
3. Premium glass: roles panel/sheet/stack now share one alpha; the Lab still has its own relief/edge shadows (08 Dec kit), not the Unity ONE GLASS rim values.
4. Top bar: untouched (still the 08 Dec look: no 48 pt row, no fade tail `--ts-topbar-fade-tail`, no `--ts-surf-top-fade`).
5. Premium dark accent is now ivory #E2D8C6 and Playful accent is cobalt (light) / sky #93B5EE (dark); the tints that follow it (`--ts-result-fill`, `--ts-accent-shine`, `--ts-topbar-line`, `--ts-live-light-*`) were not touched.
6. Gold only in 3 places (AT-217): the Lab still uses gold in more places (chosen states, chips).
7. Category colours (`--ts-surf-category-1..8`, palette B) and the point disc with white ring: not added.
8. Level 2/3/4 pick tokens (`--ts-cmp-*`, `--ts-el-*`) are not mirrored; Lab components keep their own picks.
9. Unity item page (PathPage, head with path line, buttons without labels) has no Lab counterpart: the sheet compares the Lab card peek with Unity md-06, not the same page.
10. Sheet shows Base looks only; no text/size variants.
