# 20 · Code quality
Shared (worker writes by it, Architect reviews by it).

## 1. Shape
- **Thin MonoBehaviours:** lifecycle only; logic in plain C# testable with `new`. > ~150-200 lines → extract.
- **Config is data:** wall-specific values in data/assets, never scripts.
- **No god class.** Split by responsibility; connect by references or typed events. Watch `*Session`/`*Manager`/`*Controller`: they call deciders, never decide (an `if` choosing *what* → another class).
- **Mechanisms never duplicated;** look-alike code may be. Search first (`10` §0); fix the existing one in place. Extract only logic needed unchanged twice.
- **Same look, different meaning** (editable note vs read-only help, both "(i)"): share the mechanism, not the component (`EntryDetailsPopup` / `HelpInfoPopup`).
- **Use Unity/SDKs:** Addressables, Test Framework, Input System, UI Toolkit, Localization, Immersal. Never hand-roll them. APIs checked (`unity_reflect`/`unity_docs`, package docs), never from memory.
- **No speculative code.** A Lab-decided option isn't speculative.
- **Dev-only never ships:** off by default; one testable allow rule (Editor / dev builds, never release); registered in `DevFeatureBuildGuard` (`AppShell/Editor/Build/`); label says dev-only + how to turn off. Recipe: `_5.1` "Dev-only features and build safety".
- **Measure text only on a panel:** `MeasureTextSize` / layout reads only when `panel != null` (`AttachToPanelEvent`, `GeometryChangedEvent`). Off-panel = a warning per word (once ~136 MB per EditMode run).

## 2. Names
- Purpose readable from the name alone.
- `PascalCase` types/methods/public props; `camelCase` locals/params; `_camelCase` private serialized fields.

## 3. Comments
- **Every code file opens with a header comment, ≤ 3 lines:** line 1 = what it does, ≤ 15 words, no history (ctx.py's project map reads it; `--check` lists longer ones); lines 2-3 optional detail (`--find` reads them). A folder row in `tools/notes/<Domain>.tsv` = what it holds + what does not go there, ≤ 40 words.
- **No other comments**: no per-method, XML-doc or inline comments; names and small functions say what code does.
- One exception: one line starting `// EXTERNAL:` for a non-obvious outside constraint (an engine bug, a platform quirk, a measured limit). Never a comment that explains or excuses a shortcut: a hack is fixed, not commented.
- **Every file a round touches leaves clean (developer, 16 Dec):** every comment but the header and `EXTERNAL:` lines removed; each shortcut or smell those comments excused fixed in the same round (out of scope → one report line, never a comment); the file's structure re-read (one job, short methods, clear order). `python tools/comments_check.py <base>` = 0 lines at finish.

## 4. Text, logs, asserts
- **ASCII only:** code, comments, logs, Editor labels/help, file names (`[ok]`, `->`). No emoji. Exception: a label may show " \u00b7 " (middle dot) written as the escape in source.
- **Visitor text:** real language with accents, UTF-8 data/string tables, never C# literals, never logged verbatim.
- **Logs:** minimal, one line, system prefix (`[Tracking] localized in 2.3s`). Remove traces once verified.
- **Per-item / per-frame detail:** `DevLog.Detail(LogDomain.X, ...)`, off by default; never `Debug.Log` or a `_debug` box. Costly message → `if (DevLog.IsOn(...))`. New `LogDomain` only when needed. Stack Trace for Log = None.
- **Assert claims, don't log them:** `Debug.Assert` / NUnit at real boundaries (non-null data, non-empty lists, non-default pose, unique ids).
