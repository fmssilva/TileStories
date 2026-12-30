# Per-look glass: reading contrast per word (letter = ink vs the median ground under it; word = median of its letters, any letter < 3.0 fails)

Glass-dependent items only (the worst value moves by ≥ 0.3 across the 4 levels). Targets: text 5.0, icon 3.0.

## PL

| level | .60 | .70 | .80 | .88 |
|---|---|---|---|---|
| below target | 2 | 2 | 1 | 1 |

Recommended: **.70**

| page · item | target | .60 | .70 | .80 | .88 |
|---|---|---|---|---|---|
| s07_video · caption > words | 5 | 1.66 **↓** | 1.48 **↓** | 1.34 **↓** | 1.24 **↓** |
| s07_video · names > TsText | 5 | 4.44 **↓** | 4.80 **↓** | 5.12 | 5.36 |

## PlL

| level | .60 | .70 | .80 | .88 |
|---|---|---|---|---|
| below target | 1 | 1 | 1 | 1 |

Recommended: **.60**

| page · item | target | .60 | .70 | .80 | .88 |
|---|---|---|---|---|---|
| s07_video · caption > words | 5 | 1.67 **↓** | 1.49 **↓** | 1.35 **↓** | 1.25 **↓** |

## PD

| level | .70 | .80 | .88 | .94 |
|---|---|---|---|---|
| below target | 11 | 9 | 2 | 2 |

Recommended: **.88**

| page · item | target | .70 | .80 | .88 | .94 |
|---|---|---|---|---|---|
| s07_video · scroll > chapter | 5 | 2.38 **↓** | 3.67 **↓** | 5.25 | 7.83 |
| s25_entries · poi-card-nav-bottom > TsText | 5 | 2.39 **↓** | 3.01 **↓** | 5.42 | 5.42 |
| s07_video · scroll > first-line | 5 | 2.46 **↓** | 3.74 **↓** | 5.33 | 7.79 |
| s06_item · ring > disc | 5 | 10.33 | 2.62 **↓** | 2.74 **↓** | 2.88 **↓** |
| s07_video · invite-make_it_yours > TsText | 5 | 2.66 **↓** | 2.86 **↓** | 2.89 **↓** | 3.00 **↓** |
| s07_video · scroll > caption | 5 | 2.75 **↓** | 4.12 **↓** | 5.98 | 9.02 |
| s07_video · names > TsText | 5 | 2.80 **↓** | 3.95 **↓** | 5.52 | 8.18 |
| s06_item · scroll > points-title | 5 | 3.15 **↓** | 4.38 **↓** | 6.03 | 8.91 |
| s01_gallery · chip > words | 5 | 3.53 **↓** | 4.82 **↓** | 6.82 | 10.06 |
| s06_item · scroll > caption | 5 | 4.16 **↓** | 5.67 | 7.62 | 10.81 |
| s07_video · mark > words | 5 | 4.72 **↓** | 6.20 | 8.46 | 15.07 |
| s25_entries · chip > words | 5 | 4.87 **↓** | 6.41 | 8.67 | 11.97 |

## PlD

| level | .70 | .80 | .88 | .94 |
|---|---|---|---|---|
| below target | 13 | 4 | 0 | 0 |

Recommended: **.88**

| page · item | target | .70 | .80 | .88 | .94 |
|---|---|---|---|---|---|
| s25_entries · nav-bar-item-3 > TsText | 5 | 2.36 **↓** | 5.93 | 7.86 | 10.46 |
| s07_video · plate > TsText | 5 | 2.38 **↓** | 6.08 | 7.48 | 9.12 |
| s07_video · scroll > chapter | 5 | 2.80 **↓** | 4.04 **↓** | 5.80 | 8.62 |
| s07_video · scroll > first-line | 5 | 2.80 **↓** | 4.13 **↓** | 5.66 | 8.40 |
| s07_video · scroll > caption | 5 | 3.18 **↓** | 4.43 **↓** | 6.36 | 9.53 |
| s07_video · names > TsText | 5 | 3.51 **↓** | 4.80 **↓** | 6.60 | 9.66 |
| s06_item · scroll > points-title | 5 | 3.69 **↓** | 5.05 | 6.97 | 10.11 |
| s01_gallery · chip > words | 5 | 3.71 **↓** | 5.06 | 7.15 | 10.54 |
| s07_video · invite-make_it_yours > TsText | 5 | 4.10 **↓** | 5.57 | 7.66 | 9.70 |
| s06_item · scroll > caption | 5 | 4.25 **↓** | 5.80 | 7.83 | 11.05 |
| s06_item · scroll > TsText | 5 | 4.45 **↓** | 6.01 | 8.22 | 11.64 |
| s07_video · mark > words | 5 | 4.52 **↓** | 6.07 | 8.28 | 11.79 |
| s25_entries · chip > words | 5 | 4.94 **↓** | 6.52 | 8.77 | 12.24 |

## Current inks: candidate vs the next level up (prints look_C, look_W, new values look_N)

Not the glass (fail at every level, listed per item in the report): the point discs and link arrows over the photo, text clipped by a scroll (print), the Playful item bar count (bar had no face: fixed in the kit), the video caption (white on the light photo plate: fixed in the kit).

| look | candidate | glass-dependent items below | next level up | result |
|---|---|---|---|---|
| PL | .70 | 0 | .80 | **.70** |
| PD | .88 | 0 | .94 | **.88** |
| PlL | .60 | 0 | .70 | **.60** (lowest tried) |
| PlD | .80 | 3 (video page scroll text: chapter 4.04, first line 4.13, caption 4.43) | .88 (5.66-6.36) | **.88** |
