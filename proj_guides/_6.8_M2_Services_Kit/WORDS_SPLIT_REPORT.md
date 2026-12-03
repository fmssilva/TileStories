# The words importer's first split (K2 part 3)

The committed Lab's `ui_words.csv` (HEAD 80130bf, 2026-12-02: 2101 rows) split by `WordOwners.Lab()` with `WordImportRule.Plan` into one word file per domain (`Assets/Framework/<Domain>/Runtime/Words/<Domain>.words.json`), no existing files. Run by `_compile_check/split_words.sh`; the files went to a scratch folder, nothing into `Assets/`.

**Compared with the Lab:** 7160 reads (every key x en, pt x expert, fun, through `WordCellRule.For`) against the Lab's own `D.words.tx`: 0 differ, 0 Lab keys not written.

| Domain | Words | Cells | Audience words | Added | Updated | Moved in | Moved out | Orphans | No en | No pt |
|---|---|---|---|---|---|---|---|---|---|---|
| Album | 102 | 222 | 9 | 102 | 0 | 0 | 0 | 0 | 0 | 0 |
| AppShell | 111 | 238 | 8 | 111 | 0 | 0 | 0 | 0 | 0 | 0 |
| Card | 288 | 576 | 0 | 288 | 0 | 0 | 0 | 0 | 0 | 0 |
| DevTools | 82 | 166 | 1 | 82 | 0 | 0 | 0 | 0 | 0 | 0 |
| Feedback | 58 | 116 | 0 | 58 | 0 | 0 | 0 | 0 | 0 | 0 |
| Find | 52 | 136 | 16 | 52 | 0 | 0 | 0 | 0 | 0 | 0 |
| Games | 106 | 294 | 41 | 106 | 0 | 0 | 0 | 0 | 0 | 0 |
| Geo | 70 | 178 | 19 | 70 | 0 | 0 | 0 | 0 | 0 | 0 |
| Guide | 510 | 1072 | 26 | 510 | 0 | 0 | 0 | 0 | 0 | 0 |
| Routes | 121 | 370 | 64 | 121 | 0 | 0 | 0 | 0 | 0 | 0 |
| Services | 28 | 56 | 0 | 28 | 0 | 0 | 0 | 0 | 0 | 0 |
| SharedPlay | 17 | 38 | 2 | 17 | 0 | 0 | 0 | 0 | 0 | 0 |
| Stories | 94 | 286 | 50 | 94 | 0 | 0 | 0 | 0 | 0 | 0 |
| Wall | 36 | 112 | 20 | 36 | 0 | 0 | 0 | 0 | 0 | 0 |
| WallTime | 115 | 340 | 55 | 115 | 0 | 0 | 0 | 0 | 0 | 0 |
| **All** | **1790** | 4200 | 311 | 1790 | 0 | 0 | 0 | 0 | 0 | 0 |

- CSV rows: 2101; words written: 1790
- Rows no domain owns (owner: words): none
- Moved (key: from -> to): none
- Orphans (domain: key), kept: none
- Conflicts (kept the author's): none
- CSV problems: none
