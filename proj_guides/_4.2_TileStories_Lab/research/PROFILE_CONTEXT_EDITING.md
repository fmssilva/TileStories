# Editing per profile: the scope bar (study, version 2, 2026-11-17)

**The question.** Every Editor tab should be able to configure its parts for each profile option. A fixed bar above the tabs picks the profile being configured; with Playful ("Fun") picked, a value goes to Playful.

**Version 2** re-analyses the question after the developer's answers to version 1 (translated):
- **P1:** "Everything follows the bar." The per-field "⑂ Vary by theme" opt-in of version 1 is **rejected**.
- **P2 / P3:** **Theme, Mode, Language, Audience and Visit length** are tabs in the bar that you select to edit specific configs. **Text size and Motion are preview only.**
- **P4-P7:** "How do we get something **simple to use, robust against mistakes and quick**, without clicking an 'override' button on each config?"

Version 2 keeps the research (§2-§3), lists the mistakes to prevent (§4), judges the mechanisms that can prevent them (§5), then recommends one model (§6-§7), a demo for the organisation mock (§8) and the decisions still open (§9). Version 1's recommendation (option D, the opt-in) is withdrawn.

**Answers** `EDITOR_INDEX.md` D30, which points here.

**Read** (read only): `lab_src/EDITOR_INDEX.md` v2.1 (§0-§4, §6); `lab_src/THEME_MAP.md` §2-§5; `lab_src/src/core/profile.js`; `core/theme.js`; `editor/kit.js`; `editor/app-tab.js`; `audiences/audiences.js`; `editor/texts.js`; `design_review/media_org/media_org_mock.html` (its structure, for §8); web sources in §11.

**Marks:** **(guess)** = an inference, not read in code, docs or a decision. **(general knowledge)** = a fact about a tool not re-checked for this study. "Playful" is the developer's "Fun" (the glossary's word).

---

## 0 · The short answer

**The scope bar.** Each of the five edit options in the bar has an **All** tab, followed by its values:

> Theme **All** · Premium · Playful | Mode **All** · Light · Dark | Language **All** · EN · PT | Audience **All** · Explorer · Family · Expert | Visit length **All** · Quick · Classic · Deep

1. **All is the normal state, and it edits the base:** the value every profile uses unless it has its own. Picking a value (Playful) is a **visible mode**. The Editor's frame takes that value's tint, a line reads "Editing: Playful", and every edit lands in Playful's **own value**. No field has an override button.
2. **The phone shows exactly what you edit.** With Theme on All the phone shows the base; with Playful it shows Playful. This removes version 1's trap of seeing one value while editing another.
3. **The framework declares, in code, what each field may vary by.** A field that cannot differ per theme ignores the theme tab and says **"Same for every theme"**. The author never opts in.
4. **Two kinds of option:**
   - **Peers** (Language, and Mode for colours): every value needs its own box, so **All shows every box side by side** and a value shows only its box, with the source as a grey line.
   - **Layers** (Theme, Audience, Visit length): a base plus a few own values, so **All edits the base** and shows "Playful: Doodle ↺" where a value differs.
5. **Four guards, none of which costs a click when you are right:**
   - per-field marks (set here, from All, differs in Playful, same for every theme);
   - a non-blocking toast **only when an edit creates a new own value** ("Saved for Playful only · Undo · Use for all themes");
   - a **count on each bar tab** ("Playful 12");
   - **"Check"** marks when the base changed after an own value was written.
6. **Storage, the same shape everywhere: "peers inside, layers outside".** A value holds its languages or modes (`{en, pt}`, `{light, dark}`). The layers are keys beside it: `{"all": …, "by": {"theme:playful": …}}`. The resolver picks the own value that names the most options, ties going theme → audience → visit length. A wall's own value overrides the app's **slot by slot**.

**Clicks for the common tasks** (bar on All, the field in view):

| Task | Clicks |
|---|---|
| Change a value for everyone | **1** (2 if a theme had its own value you also want gone: its ↺ chip) |
| Change it for Playful only | **2** (Playful, the value), + 1 to go back to All |
| Translate a block into PT | **1** per box (All shows the PT box); a translation pass: PT + n + All |
| Write Family words | **3** (Family, type, All); a Family pass: 2 + n |
| Find what Playful changes | **1** (the "12" on the Playful tab) |
| Undo a mistaken Playful edit | **1** (the toast's Undo, Ctrl+Z, or the field's ↺; "Use for all themes" if it was meant for everyone) |

---

## 1 · The developer's answers, as constraints

| # | Constraint | Consequence for the design |
|---|---|---|
| C1 | Every edit follows the bar. | The bar is the only place that decides where an edit lands. No per-field opt-in, no per-field "override" button. |
| C2 | Theme, Mode, Language, Audience and Visit length are edit targets. | Five scoped options; each needs a meaning for "not picked", the base. |
| C3 | Text size and Motion are preview only. | They stay in the bar, visibly apart from the five. |
| C4 | Simple, robust against mistakes, quick. | Robustness must come from **defaults, marks and after-the-fact fixes**, not from confirmation steps (no popups: the kit has none, THEME_MAP §4). |
| C5 | Unity later; the index's rules hold (one home, declared overrides, D23, words in place). | One storage shape, one resolver, one widget. |

---

## 2 · What exists today

| What | Where | What it already does |
|---|---|---|
| **The profile bar** | `kit.js:96-123`; index §4.0 | One line above the tabs: Look · Mode · Audience · Time · Text · Motion · Language. It previews on the phone and "scopes the design rows". |
| **The bar as an edit target** | `app-tab.js:39-52` | App › Free colours (developer-only, LAB) save into **the bar's look and mode**, marked bold + blue bar + ↺. This is "everything follows the bar", built for one foldout. |
| **Theme storage** | `theme.js:193-300` | The base is `Theme.default`. **Premium and Playful are both knob options**: Premium's sets are empty today, Playful's hold its differences. So "All / Premium / Playful" maps onto the existing data with no new shape for tokens. |
| **Mode** | `theme.js` | Light and dark are **peers**: each mode has its full colour list. |
| **Audience words** | `audiences.js:15-30` (`D.words.ov`) | Stored **apart** from the texts, per field and audience. Explorer reads the base. Each entry has a state: inherited, draft, stale (the base changed after: `basedOn` hash), own. |
| **Words in place** | `texts.js:31-36` | One box per wall language. An empty box shows the fallback's word as a placeholder; the Aa button counts what is missing. |
| **Visit length** | `audiences.js:31-35` | A step is "not on Quick" or "Deep only": membership, not a second value. |
| **Resolution** | `profile.js:39-55` | Base → look → mode → knobs → text step. A **look's own pick beats the audience's**, which beats the wall's. |
| **Undo with a label** | the mock, `renderLeft` | "Undo: &lt;label&gt;" in the Editor's top line; a flash line exists. |
| **Glossary drift** | index §2.3 | The bar says "Look" (retired: **Theme**) and "Time" (retired: **Visit length**). |

---

## 3 · How mature tools handle "edit per context" (the research, kept from version 1)

### 3.1 · The tools

| Tool | Model | How it shows the edit target | How it guards against hidden overrides | Many dimensions |
|---|---|---|---|---|
| **Figma variable modes** [F1] | **Peers.** One value per mode, as **columns** in the variables table; a new mode copies the first column; the left-most is the default. | You edit a cell. The canvas previews: a frame's mode is Auto (it inherits) or set. | None needed: every mode holds every value. | **A sum:** one collection per dimension; a frame picks one mode per collection. |
| **Figma extended collections** [F2, F3] | **Base + override.** An extension "will inherit updates made to any variables that have not been explicitly overridden". | A cell in the extension. | Override counts; **Reset change**. A forum report shows overrides lost on a library update [F3]. | Modes stay columns. |
| **Figma component variants** [F4] | Variant **properties**; an instance picks a value of each. | The instance's controls. | Only declared properties change. | Figma advises **separate properties** over one combined one. |
| **Webflow breakpoints** [W1] | **Base + cascade.** The base breakpoint's styles flow down; a breakpoint overrides only what is set on it. | **The breakpoint picked in the canvas bar is the edit target**, and the canvas shows that breakpoint. | **Per-property labels:** blue = set on this breakpoint; another colour = inherited, with a click to see where from; Alt-click resets. | Breakpoints × classes × states. |
| **Webflow classes and combo classes** (general knowledge) | A combo class inherits from its base class and overrides only what it sets. | The class chips in the selector field. | The style panel colours inherited values differently from values set here. | Classes stack. |
| **Framer breakpoints and variants** [FR1, FR2] | **Primary + overrides** (breakpoints); component variants override the primary variant (general knowledge). | The breakpoint or variant being edited. | "Framer highlights properties that don't match the primary values", with a one-click reset. | One axis at a time. |
| **CSS cascade, media queries** [C1, C2] | **Base rules + conditional overrides**, resolved by relevance, origin, specificity, then order. | The rule you write in. | Dev tools strike through overridden declarations (general knowledge). | Conditions combine only where written (`and`). |
| **Unity per-platform import** [U1] | **Default + per-platform override.** | A Default tab and one tab per platform. | "Override for &lt;platform&gt;" must be ticked first (opt-in). | One axis. |
| **Unity prefab overrides** [U2, U3] | Asset + per-property instance overrides. | The instance. | **Bold label + blue line in the margin**; the Overrides drop-down applies or reverts one or all. | Variants nest. |
| **Unity Prefab Mode and Play-mode tint** (general knowledge) | -- | Prefab Mode shows a coloured header with a breadcrumb; Play mode tints the whole Editor (a Preferences colour). | **A whole-Editor signal** that you are in a special editing state. | -- |
| **Unity Localization: property variants** [U4] | The project locale is stored in the component; other locales are recorded as variants. | **Active Locale** (a global edit target) **+ a Track Changes switch**. | A double guard: a switch, and a base locale that always writes the base. | One axis. |
| **Unity Addressables** [U5] | No authoring variants; variants share an address and are told apart by labels. | -- | -- | Chosen at load time. |
| **Shopify theme editor: market contexts** [S1, S2] | Default context + per-market overrides. | **A context selector at the top** (the developer's model). | Weak. "After you create an override, any changes … in the Default context aren't automatically updated", and merchants report "site isn't showing changes" [S2]. Overrides show only as marks inside the drop-down. **Global colours and typography cannot vary per market** [S1]. | One axis; languages are a separate translation workflow [S3]. |
| **Contentful locales** [CF1, CF2] | Localisation per field; a **fallback locale**. | **Single locale** or **Multiple locales** (every locale's value side by side). | A visible fallback. | One axis; the author picks the density. |
| **Sanity** [SA1] | Field-level (languages inline) or document-level; a language filter hides languages. | Inline or per document. | -- | One axis. |
| **Apple asset catalogs** [A1, A2] | **Any = base**, plus Dark (and high contrast) slots. | Slots side by side. | Empty slots fall back to Any. | Each axis on its own. |
| **Xcode "Vary for Traits"** [A3] | A mode recording edits only for chosen size classes. | A blue bar while the mode was on. | Too weak: "far from perfect", **removed in Xcode 13**. | -- |
| **Xcode String Catalogs** [A4] | Peer languages per key. | A table per language. | **A state per entry and language:** New, Translated, Needs review, Stale. | Variations inside an entry. |
| **Material Theme Builder** [M1, M2] | **Derived:** light and dark (and contrast levels [M2]) are computed from source colours. | You edit the source colours. | Nothing per mode to forget. | Derived, not authored. |

### 3.2 · Lessons that shape version 2

| # | Lesson | Use |
|---|---|---|
| L1 | Base + sparse overrides is the common model; peers only where every value differs (languages, colour modes). | Layers vs peers (§6.2). |
| L2 | A global edit target works when **the canvas shows that target** and **every property is marked** (Webflow, Framer). Shopify's weak marks cause hidden overrides. | Preview follows the scope; field marks (§5: K3, K5). |
| L3 | **The base is selected by default** (Webflow's base breakpoint, Shopify's Default context, Unity's project locale). | All is the default and the reset state (K1). |
| L4 | A recording mode with **no whole-Editor signal** gets removed (Xcode). Unity tints the Editor in special states. | Tint + "Editing:" line (K4). |
| L5 | Some properties must not vary per context (Shopify's global colours; Material's derived dark). | Framework declarations: "Same for every theme" (K8). |
| L6 | "Show me what differs" is one click away (Unity's Overrides drop-down; Figma's counts). | Tab counts and review views (K9, K10). |
| L7 | Translation states (missing, stale) matter as much as the values (Xcode). | Peer boxes with states; "Check" marks on own values (K11). |

---

## 4 · The mistakes to prevent

| # | Mistake | Example |
|---|---|---|
| M1 | **Accidental fork:** an edit meant for everyone lands in one profile | The author picked Playful to look at it, fixed a button word, and Premium keeps the typo. |
| M2 | **Accidental base edit:** an edit meant for one profile lands on everyone | The author meant "Playful only" but the bar was on All. |
| M3 | **Invisible edit:** you change a value and the phone does not move | Editing the base while the phone shows Playful, which has its own value (version 1's option C trap). |
| M4 | **Lost sync:** the base changes later, an own value keeps the old one, and nobody notices | Shopify's "changes not showing". |
| M5 | **Stale words:** Family's words were written against an older base text | The base story gained a date; Family's version lacks it. |
| M6 | **Combination confusion:** several options picked; which slot was written? | Bar on Playful · Family · Quick. |
| M7 | **False belief:** the author thinks an edit was for Playful, but the field cannot differ per theme | A policy number edited in Playful scope changes every theme. |
| M8 | **Hidden missing translation** | Only EN shown; PT never written. |
| M9 | **A moving target:** an Auto value changes the scope behind your back | Theme Auto follows the audience; picking Family turns the theme to Playful. |
| M10 | **Forgotten own values:** months later nobody knows what Playful changes | -- |

---

## 5 · The mechanisms, judged

Each line says what the mechanism is, the mistakes it prevents, its cost in clicks, a precedent, and whether it is in the recommended model.

| # | Mechanism | Prevents | Cost | Precedent | In? |
|---|---|---|---|---|---|
| K1 | **An All tab per option, the default.** It edits the base; the Editor opens on All; the scope is never saved with the wall (it is `ui`). | M1 (the normal state edits everyone), M2 (picking a value is a deliberate act) | +1 to enter a value, +1 to return (or the "Back to All" button) | Webflow's base breakpoint, Shopify's Default context, Unity's project locale [U4] | **Yes** |
| K2 | **Two kinds of option.** **Peers** (Language; Mode for colours): All shows every value's box. **Layers** (Theme, Audience, Visit length): All edits the base. | M8 (every box in view on All), M3 for peers | 0 | Figma modes and Contentful's Multiple locales (peers); Webflow and Apple's Any (layers) | **Yes** |
| K3 | **The phone follows the scope.** All shows the base; a value shows that profile. | M3 (what you see is what you edit) | 0. It costs "preview Playful without editing it": see K12. | Webflow and Framer show the breakpoint you edit | **Yes** |
| K4 | **A whole-Editor signal.** Off All, the Editor's frame takes the tint of the picked value (Playful violet, Family green …), and a line reads "Editing: Playful · Family" with **Back to All**. | M1, M6, M9 | 0 (+1 for Back to All) | Unity's Play-mode tint and Prefab Mode header (general knowledge); Webflow's highlighted breakpoint | **Yes** |
| K5 | **Field marks** (Webflow-style): **set here** (bold + blue bar + "Playful ↺"); **from All** (grey value, "from All"); **differs elsewhere** (in All: chips "Playful: Doodle ↺"); **same for every theme** (a neutral tag when the bar is on a value the field cannot vary by). | M1, M3, M7, M10 | 0; ↺ = 1 | Webflow labels [W1], Framer highlights [FR1], Unity bold + blue [U2] | **Yes** |
| K6 | **Reset (↺) on the field, and on each "differs" chip.** In All you can clear Playful's own value without switching the bar. | fixes M1, M4 | 1 | Unity revert, Webflow Alt-click, Figma Reset change | **Yes** |
| K7 | **A non-blocking toast, only when an edit creates a new own value**, or writes everyone while the bar is off All: "Saved for Playful only · Every other theme keeps 'Plain' · **Undo** · **Use for all themes**" / "Saved for every theme: this setting is the same for all themes · **Undo**". It does not appear when editing an existing own value, so a Playful pass shows it once per field. | M1, M7 caught at once; M2 (the base write while off All says so) | 0; fixing = 1 | Undo-style toasts; nothing Shopify had | **Yes** |
| K8 | **The framework declares, per field definition, what it may vary by** (in code). A field ignores the options it does not declare. | M6 (bounded combinations), M7 (with K5's tag), the explosion | 0 | Contentful's field schema, Shopify's excluded settings, Figma collections | **Yes** |
| K9 | **A count on each bar tab** ("Playful 12", "PT 3 missing"). A click opens that value's review list. | M10, M8 | 1 to review | Unity's Overrides drop-down, Figma's override counts | **Yes** |
| K10 | **Review views:** What Playful changes (V9), What Family changes (V8), and **Profile differences** for the whole wall, each with ↺ and "Use for all", in bulk. | M10, M4 | 1 to open | Unity's Overrides window (Apply all, Revert all) | **Yes** |
| K11 | **"Check" marks:** an own value remembers the base it was written against; when the base changes, the own value shows "All changed since: was Plain, now Gold · Keep · Use All's". | M4, M5 | 0; 1 to settle | Xcode's Needs review and Stale; the Lab's `basedOn` | **Yes** |
| K12 | **View only.** A switch in the bar that makes every field read-only, to browse profiles safely. | M1 when "just looking" | 1 on, 1 off | Unity Localization's Track Changes (inverted) | **Yes, recommended (D-S1)** |
| K13 | **No Auto in the bar.** The theme does not follow the audience while editing; Theme All shows the base theme. "Try as a visitor" (App › Profiles, built: Try) plays the visitor's own resolution. | M9 | 0 | -- | **Yes** (D-S6) |
| K14 | **Combined slots, visible.** When two layer options are off All and a field declares both, the write lands in the combined slot ("Family + Quick ↺"). A **conflict mark** shows where two single own values compete ("Family's words win over Quick's here"). | M6 | 0 | CSS (`and` only where written) | **Yes** |
| -- | A per-field "override" button | M1 | 1 per field | Unity's per-platform tick | **No** (rejected, C1) |
| -- | A confirmation dialog before each off-All edit | M1 | 1 per edit | -- | **No:** slow, and dialogs train people to click through |
| -- | A separate edit-scope switch beside the preview values (version 1's C) | M2 | +1 | Unity Localization | **No:** it brings M3 back |

---

## 6 · The options

### 6.1 · Which options are edit targets (decided) and which fields declare them (the framework's job)

| Field family | Theme | Mode | Language | Audience | Visit length |
|---|---|---|---|---|---|
| Theme tokens (developer rows) | layer | **peer** (light, dark) | -- | -- | -- |
| A wall's closed theme choices (accent, roundness, density, glass, motion level) | layer | -- | -- | layer (1.1's named picks today) | -- |
| **Each domain's default-look picks** (markers 2.4, card effects 4.4, card 4.1, media looks 5.2, On tap 1.3, the mascot 7.1) | layer | -- | -- | layer (1.1: "an audience picks a look by name") | -- |
| Component options a component declares (nav tabs, selected-chip style, button size, the Album on) | layer | -- | -- | layer | -- |
| UI words (a part's Aa) | -- (§9 D-S4) | -- | **peer** | layer | layer |
| Content words (blocks, steps, a component's words) | -- | -- | **peer** | layer | layer |
| **"Shown"** of a block, row or tour step (replaces "hidden per audience" and "not on Quick") | -- | -- | -- | layer | layer |
| Media records (captions, alt text; a picture's dark version, later) | -- | peer (optional, falls back to light) | **peer** | -- | -- |
| A look's own values (a marker look's outline width) | -- (§9 D-S5) | -- | -- | -- | -- |
| Facts, positions, tracking, rights, policy numbers, the order of places | -- | -- | -- | -- | -- |
| **The definitions of an option itself** (1.1's audiences and visit lengths, 8.1's languages) | -- | -- | -- | -- | -- |

The last row matters. A table that **defines** the audiences or visit lengths (minutes, POIs at rest) is not scoped by the bar: it shows "Defines every visit length" and keeps its columns (E7 vocabularies).

### 6.2 · Peers and layers

| | **Peers** (Language; Mode where declared) | **Layers** (Theme, Audience, Visit length) |
|---|---|---|
| What a value is | one box per language (or per mode) | a base, plus own values for some profiles |
| On **All** | **every box side by side**; empty boxes flagged ("PT missing") | **the base**; chips name the profiles that differ ("Playful: Doodle ↺") |
| On a value (PT, Playful) | **only that box**, with the source (EN, or light) as a grey line above | **that profile's value**: own (bold, ↺) or from All (grey) |
| Missing | flagged; the phone falls back (the wall's fallback language; dark → light for an optional media version) | cannot be missing: it inherits the base |
| Storage | **inside** the value: `{en, pt}`, `{light, dark}` | **outside**: keys of `by` |

**What the phone previews on All:** the base for layers (base theme, base words, every block whose base "Shown" is on); for peers, the wall's Opens in language (Language) and the wall's Default Mode (Mode). The bar shows it beside All ("All · phone: EN").

### 6.3 · The explosion, bounded

The phone can show 864 profiles with 2 languages (2 themes × 2 modes × 4 text steps × 3 motion results × 2 languages × 3 audiences × 3 visit lengths). A field stores **only what it declares and what was written**: usually one value, or a base + 1 own value. Combined slots exist only when the author picked two layer options **and** the field declares both (words: audience + visit length).

### 6.4 · Precedence (when a visitor matches several own values)

1. **The own value that names more options wins** (Family + Quick beats Family).
2. **Ties:** Theme, then Audience, then Visit length. Theme first keeps today's rule (`profileResolve`: a look's own pick beats the audience's). Audience before visit length means a child gets the children's words even on a Quick visit. Words do not vary by theme (D-S4), so the two halves never meet on one field.
3. **Levels, slot by slot:** for each slot, a POI's or wall's own value beats the app's, which beats the framework's (D23, §7.7).
4. **Peers last:** the language's fallback chain; Mode dark → light where the dark version is optional.

The Editor shows a **conflict mark** where step 2 decided (K14), so no tie is silent.

---

## 7 · The recommended model: the scope bar

### 7.1 · The bar: contents and order

| # | Group | Tab | Values | Count shown (K9) |
|---|---|---|---|---|
| 0 | -- | EDITOR tag | -- | -- |
| 1 | **Edit** | **Theme** (was "Look") | **All** · Premium · Playful | own values per theme ("Playful 12") |
| 2 | Edit | **Mode** | **All** · Light · Dark | own dark media versions, later |
| 3 | Edit | **Language** | **All** · EN · PT · … | missing words ("PT 3 missing") |
| 4 | Edit | **Audience** | **All** · Explorer · Family · Expert | own values ("Family 9") |
| 5 | Edit | **Visit length** (was "Time") | **All** · Quick · Classic · Deep (Expert: Deep, locked) | own values |
| 6 | **Preview** (apart, lighter) | **Text** | Phone · S · M · L · XL | -- |
| 7 | Preview | **Motion** | Phone · Reduced (+ "now: Calm, by the wall") | -- |
| 8 | -- | **View only** | On / Off (K12) | -- |
| 9 | -- | **The line** | "Editing: **All** (every profile)" or "Editing: **Playful · Family**" · **Back to All** · **Differences 21** | the whole wall's own values |

Off All, the Editor's frame and the line take the tint of the **first** off-All tab. A second off-All tab adds its name to the line.

### 7.2 · The rule in one sentence

> **An edit lands in the slot named by the bar's tabs, for the options the field declares; for every other option it lands in All.**

Then:
- On All everywhere: the base, for everyone.
- Theme Playful, on a field that declares theme: Playful's own value.
- Theme Playful, on a field that does not declare theme: the base. The field showed "Same for every theme", and the toast says so (K7).
- Playful and Family, on a field that declares audience only: Family's own value (theme ignored).
- Language PT on a word: the PT box (a peer).

### 7.3 · A field's states (one widget, every tab)

| State | When | What the row shows | Action |
|---|---|---|---|
| **Base** | the bar is on All for every option the field declares | its value; chips for profiles that differ: "Playful: Doodle ↺" | edit = base; ↺ on a chip clears that profile's own value |
| **From All** | the bar picks a value; the field has no own value for it | the base's value, grey italic, "from All" | edit = creates an own value + toast (K7) |
| **Own** | the bar picks a value; the field has one | bold label, blue bar, "Playful ↺" | edit = changes it (no toast); ↺ = back to All's |
| **Same for every …** | the bar picks a value the field does not declare | its value, a neutral tag "Same for every theme" | edit = base + toast "Saved for every theme" |
| **Check** | an own value's base changed after it was written | amber "All changed since: was Plain, now Gold" | Keep · Use All's |
| **Conflict** | two single own values match the previewed profile | "Family's words win over Quick's here" | opens both |
| **Peer boxes (on All)** | a word, or a colour pair | every box; empty ones "PT missing" with the fallback in grey | edit any box |
| **One peer box** | Language PT | the PT box, the EN source as a grey line above | edit the PT box |
| **Defines an option** | 1.1, 8.1 tables | "Defines every audience": columns, not scoped | edit cells |
| **View only** | the bar's View only is on | every field disabled, with the bar's tint | -- |

### 7.4 · The toast (K7): exact behaviour

- **When:** an edit **creates** an own value (the first Playful edit of a field), or writes the base **while the bar is off All** (a "same for every theme" field). Never on All, and never when editing an existing own value.
- **Where:** under the bar, over the Editor's top edge; one at a time (a new one replaces the old); it stays about 6 s, and longer while hovered (guess on timing).
- **Words** (Editor words, one language):
  - "Saved for **Playful** only. Every other theme keeps **Plain**. [Undo] [Use for all themes]"
  - "Saved for **Family + Quick** only. [Undo] [Use for all]"
  - "Saved for **every theme**: this setting is the same for all themes. [Undo]"
- **"Use for all themes"** = the value becomes All's, and Playful's own value is removed. If another theme still has its own value, the toast changes to "Premium keeps its own: Classic ↺".
- **Undo** = the same as Ctrl+Z. The Undo line names the scope: "Undo: Card edge → Doodle (Playful only)".
- Each button is tested by hand in the prototype (§8).

### 7.5 · Words

| Question | Answer under the scope bar | Why |
|---|---|---|
| Does a word show only the bar's language, or every box? | **The bar decides.** On **All** (the default): every box, side by side. On **PT**: only the PT box, with the EN source as a grey line above it. | Writing new content happens on All, where nothing hides (M8). A translation pass uses PT: one box per field, the source above, fast. Both follow the bar (C1); D16 holds on All. |
| Bulk translation | The **Texts check** (8.3) with "PT missing", plus the bar's "PT 3 missing" count opening it | L7 |
| Family words | Audience **Family**: each word that declares audience shows Family's version (grey "from All" until typed); the boxes follow the Language tab | layer + peer, same rules |
| Visit-length words | Visit length **Quick**: a shorter Quick text, the same way | as Family |
| Family + Quick | the combined slot "Family + Quick" (K14) | only when both are picked |
| Which blocks show | **"Shown"** is a field of each block and step that varies by audience and visit length: Family on, then Shown Off = hidden for Family | replaces `hidden` and "not on Quick" with one rule |
| Stale words | "Check" (K11), from the existing `basedOn` | M5 |
| AI drafts | "Draft" (built): the phone shows the base until reviewed | -- |

### 7.6 · Review views

| View | What | Lives in | Opened from |
|---|---|---|---|
| **V9 · What a theme changes** (new) | every own value of Playful (or Premium), grouped by home; ↺ and "Use for all", one by one or in bulk | App › Design system | the bar's "Playful 12" |
| **V8 · What an audience changes** (exists) | own values of Family: picks, words, Shown | App › Profiles | "Family 9" |
| **V11 · What a visit length changes** (new) | the same for Quick, Classic, Deep | App › Profiles | "Quick 4" |
| **V1 · Texts check** (exists) | missing, Check and Draft words, every language | Languages & Terms | "PT 3 missing" |
| **V10 · Profile differences** (new) | the whole wall: every field with an own value, by option, filters, bulk ↺ / Use for all | **0 · Editor tools** (it crosses every option and every tab, like Find) | the bar's "Differences 21" |

### 7.7 · App default and wall override with profile values (D23, P7 again)

**Rule: a wall's own value overrides the app's slot by slot.** The app holds `{all: Plain, playful: Doodle}`. The wall edits All and sets Gold. A Playful visitor on that wall still sees Doodle: an own value beats a base at every level, and the wall only replaced the base slot.
- The wall's field on All shows **"Playful differs: Doodle (from App) ↺"**, so the author sees it and can clear it for this wall in one click.
- **Why not copy everything when the wall first differs** (version 1)? A copy stops following the app. If the app later changes Playful's value, the wall would silently keep the old one (M4, the Shopify problem). Slot by slot, every slot the wall has not touched keeps following the app.
- Each wall slot carries the D23 mark: "Overridden · Reset" (Reset returns that slot to the app's).

### 7.8 · Per-theme values in every domain (P6, D30)

- **Every domain's default-look picks declare theme** (and audience where 1.1 already picks looks). This includes markers (D24's two columns become the All view of a theme field), the card, card effects, media looks, On tap and the mascot.
- **Component options declare theme** where the component says so.
- **A look's own values do not** (D-S5). Playful wanting a different marker outline **picks another look** (D24's spirit: "a theme never picks another domain's look", and looks keep one value set, E1). Token-based values still change with the theme, because the tokens do.

### 7.9 · Storage: peers inside, layers outside

```json
"edge": "plain",

"edge": { "all": "plain",
          "by": { "theme:playful": { "v": "doodle", "basedOn": "plain" } } },

"open_card": { "all": { "en": "Open the card", "pt": "Abrir o cartão" },
               "by": { "audience:family": { "v": { "en": "Let's look!", "pt": "Vamos ver!" },
                                            "basedOn": "h:81723", "source": "human", "reviewed": true },
                       "audience:family|length:quick": { "v": { "en": "Look!", "pt": "Olha!" }, "basedOn": "h:81723" } } },

"shown": { "all": true, "by": { "length:quick": { "v": false } } },

"--ts-tag": { "all": { "light": "#FFFFFF@0.94", "dark": "#26231F" },
              "by": { "theme:playful": { "v": { "light": "#FFFFFF@0.96", "dark": "#263070" } } } }
```

| Rule | Detail |
|---|---|
| A field with no own value | stays a plain value (wrapped on its first own value, unwrapped when the last is reset): no migration of untouched data |
| Keys | `option:value`, joined with `|` in a fixed order (theme, audience, length) |
| `basedOn` | the base value (or a hash for long text) at the time the own value was written: drives "Check" (K11) |
| Words | `D.words.ov` moves onto the field: one home (§1.1 of the index) |
| Theme tokens | already this shape in spirit: Premium's and Playful's knob options are the theme's own values, and each holds per-mode peers. They stay in the ThemeAsset's form; the token test pins them. |
| Levels | the same record at app, wall and POI; resolution slot by slot (§6.4) |

### 7.10 · Click counts, with what keeps each task safe

| Task | Clicks | What keeps it safe |
|---|---|---|
| Change a value (the card edge) for everyone | **1**: bar on All, pick. If Playful had its own value: the field shows "Playful: Doodle ↺"; **+1** to clear it. | All is the default (K1); the chip shows Playful will not follow (K5) |
| A developer colour for everyone | **2**: both boxes on Mode All (light, dark) | peers side by side (K2) |
| Change it for Playful only | **2**: Playful, pick; **+1** Back to All when done | tint and line (K4); toast "Saved for Playful only" (K7); "Playful ↺" mark |
| Translate a block into PT | **1** per box on All; a pass: **PT + n + All** | "PT missing" on each box and on the tab (K9) |
| Write Family words for one word | **3**: Family, type, All | "from All" before, "Family ↺" after; the toast on the first one |
| Find what Playful changes | **1**: "Playful 12" | V9 |
| Undo a mistaken Playful edit | **1**: the toast's Undo / Ctrl+Z / the field's ↺. Meant for everyone: **1**, "Use for all themes". Found later: **2** ("Playful 12", then ↺ or Use for all). | K6, K7, K10 |
| Look at Playful without editing | **2**: View only, Playful (**+2** back) | K12 |

### 7.11 · How it compares

| Criterion | Developer's literal model (bar always on a value, no All) | **Scope bar (recommended)** | Version 1's opt-in (withdrawn) |
|---|---|---|---|
| Change for everyone | Once per theme: **2 × (switch + edit)**, or a value forgotten in one theme | **1** | 1 |
| Change for Playful only | 1-2 | **2** | 3 (a ⑂ click per new field) |
| Accidental fork (M1) | likely: every edit is profile-specific | guarded: All is the default, plus tint, marks and toast | guarded |
| Invisible edit (M3) | none | **none** (the phone follows the scope) | none |
| Per-field override button | none | **none** | yes (rejected) |
| Lost sync (M4) | high (values are copies) | low (slots inherit; "Check") | low |

### 7.12 · Unity notes (nothing is built now)

- **Storage:** a serializable `Profiled<T>` (`T all; List<OwnValue<T>> own`). `OwnValue` holds `string key`, `T value`, `string basedOn`, and for words `source` and `reviewed`. Peers are inside `T`: a `LocalizedString` (String Table locales and their fallback), a `ModePair<T>`. Unity serializes generic fields since 2020.1 (general knowledge).
- **Declaration:** `[VariesBy(Option.Theme | Option.Audience)]` on the serialized field, read by the drawer and the resolver. A field without it is never scoped (K8).
- **Resolver:** one `ProfileResolver.Resolve(Profiled<T>, ProfileContext, levels)`, once per profile change, beside today's profile resolution.
- **The bar:** a toolbar on the POI Editor window. The scope is held in `SessionState` (Editor-only, reset to All when the window opens). The tint is a USS class on the window's root.
- **The toast:** a UI Toolkit element under the toolbar with Undo and Use-for-all buttons. `EditorWindow.ShowNotification` has no buttons, so it does not fit (general knowledge).
- **Marks:** a `ProfiledDrawer` draws §7.3's states; the own mark copies the prefab-override look (bold + blue bar) [U2].
- **Undo:** `Undo.RecordObject` with the scope in its name ("Card edge → Doodle (Playful only)").

### 7.13 · What changes in the index (to apply after the decisions; not applied here)

| Where | Change |
|---|---|
| §4.0 "The profile bar" | Becomes **the scope bar**: five edit tabs, each with **All** (the default, the base); Text and Motion preview only; the counts, the tint, the "Editing:" line, Back to All, View only, the toast; Auto removed (K13). "The editing scope for every tab", replacing "the rows of 1.1 and 1.2". |
| §1.4 overrides | A new rule, **"Profile values"**: the framework declares what a field varies by (in code); the bar decides where an edit lands; no per-field opt-in; the marks (§7.3); ↺; Use for all; Check. The same bold + blue bar + ↺ as D17. |
| §1.1, D23 | Adds: "a wall's own value overrides the app's **slot by slot**". |
| §1.6 views | New **V9** (What a theme changes, 1.2), **V10** (Profile differences, 0 · Editor tools), **V11** (What a visit length changes, 1.1). |
| §2.3 glossary | New: **scope bar**, **All** (the base), **own value**, **peer** and **layer** options, **Same for every …**, **Use for all**, **Check**, **Shown** (per audience and visit length). On screen: "Look" → **Theme**, "Time" → **Visit length**. |
| §3 Q6 | Words that change by audience or visit length: the word **varies by audience / visit length** (declared by its part or block kind); edited with the bar (D26 amended). |
| §3 Q8 | "A default that differs by theme" → **a default-look pick that varies by theme** (declared). A look's own values never vary by profile (D-S5). |
| D16 | On All: every language's box (unchanged). On a language: that box and the source line. |
| D24 | The marker defaults' "one column per theme" is **the All view** of a field that varies by theme. |
| D26 | Audience words: per word, by the bar; 3.3.9 "Audiences and times" becomes the place's **review view** (what each audience and visit length reads and sees here, bulk Check and Draft), while the values live on the blocks and steps (one home). |
| D30 | **Answered:** every domain's default-look picks and declared component options vary by theme. |
| §5.8 Unity | `Profiled<T>`, `[VariesBy]`, the resolver, the drawer, the toolbar, the toast (§7.12). |
| §6.0 | Records the developer's answers to P1-P3 (2026-11-17). |

### 7.14 · Lab effort (guess)

| Piece | Files (guess) |
|---|---|
| `core/scope.js`: the resolver, write, wrap and unwrap, `basedOn`, precedence; a Node table test | 2 |
| `core/profile.js`: the bar's scope beside `P.profile`; Auto out of the bar | 1 |
| `kit.js`: the profiled field widget (§7.3 states, chips, ↺), the toast (a new kit widget), the bar regrouped with counts, tint and line | 1-2 + click tests (one per toast button) |
| `D.words.ov` → onto the fields; `hidden` and `len` → "Shown" | 4-5 (`audiences.js`, `texts.js`, `words.js`, `guide/tour.js`, `autotour.js`) + tests |
| Free colours → peers on All, scoped by the bar | 1 |
| V9, V10, V11 | 2-3 |

About **15-20 files** in the first round. Each domain then declares its fields as P3-P5 build them.

### 7.15 · Risks left

| Risk | Guard |
|---|---|
| The author stays in Playful for an hour and forgets | the tint stays; every "from All" field reminds; the toast on each new fork |
| Too many toasts in a Playful pass | one per field, only on a new own value |
| A forgotten own value in a profile nobody previews (Expert + Deep) | the counts on the tabs; V10 |
| Two layers picked by habit | the line names both; combined slots are marked "Family + Quick" |

---

## 8 · How the organisation mock should demonstrate it (a proposal; the mock is not edited)

The mock (`design_review/media_org/media_org_mock.html`) has the phone in the left column, the Editor in the right column with its eight tabs (`renderLeft`), one state object `S`, an Undo line with a label, a flash line, language boxes (`wordsBox`, every language), look pickers (`lookPicker`), and `S.lang` driving the phone's words.

| # | What to add | Where in the mock | What it shows |
|---|---|---|---|
| 1 | **The scope bar**, under the page header across both columns (it drives the phone and the Editor) | a new `renderScopeBar()`; state `S.scope = {theme, mode, lang, aud, len}`, all `"all"`, plus `S.viewOnly` | five edit tabs with All, Text and Motion apart, counts, the "Editing:" line, Back to All |
| 2 | **The tint** | a class on `#ed` and `#lp` from the first off-All tab | the whole-Editor signal (K4) |
| 3 | **Five profiled fields**, one per behaviour | App › Screens › On tap › **Default look** (theme); Global Scene › Markers › **the wall's default point look** (theme, D24 as the All view); Detail Card › a new **Default card edge** row (theme, D30); App › the **"Open the card" word** (audience, language peer); Places › the Paço › Card › **The Story paragraph** (audience + visit length, language peer) and its block's **Shown** (audience + visit length) | every state of §7.3, incl. "from All", own, chips, combined, conflict |
| 4 | **One field that cannot vary** | App › Policy › Most loops in view | "Same for every theme" + its toast |
| 5 | **The phone follows the scope** | Playful: a class on the phone (rounder titles, a doodle card edge); `S.lang` from the Language tab (All → the wall's Opens in); the Story's text and Shown from audience and visit length | M3 removed, visibly |
| 6 | **The toast** | under the bar, using `S.flash`'s slot | Undo and "Use for all" |
| 7 | **The counts and V10** | the bar's counts open a drawer listing own values with ↺ and Use for all | review in one click |
| 8 | **A "Check" case** | seed one Family word whose `basedOn` differs from the current base | K11 |
| 9 | **View only** | `S.viewOnly` disables the Editor's inputs | K12 |

**Hand tests, run by the developer in the mock** (one control each, short; the expected click counts are §7.10's):
1. Bar on All: change the default card edge. The phone changes; the Playful chip still shows Doodle.
2. Playful: change the edge. The tint, "Editing: Playful", the toast "Saved for Playful only". **Undo** reverts.
3. Again; press **Use for all themes**. Back on All the base is the new edge and the chip has gone.
4. Playful: change Most loops in view. Toast "Saved for every theme".
5. Language PT: the Story shows one PT box with the EN source line; Language All shows both.
6. Family + Quick: write the Story. The mark reads "Family + Quick ↺"; Family alone shows the conflict mark.
7. Change the base Story text on All: Family's version shows "Check".
8. Click "Playful 1": the list opens; ↺ there clears it.
9. View only + Playful: nothing is editable; the phone shows Playful.

---

## 9 · Decisions still open

The developer's answers settled the edit targets and "everything follows the bar". These are what remains. Each one says what the feature does, then the question, the options and a recommendation.

#### D-S1 · Looking at a profile without editing it
**The feature:** picking Playful in the bar both shows Playful on the phone and makes your edits go to Playful. Sometimes you only want to look.
**Question:** how do you look safely?
- **A · Recommended:** a **View only** switch in the bar. While it is on, nothing can be edited. 2 clicks to turn it on and off.
- **B:** no switch; rely on the toast, Undo and ↺ after a mistaken edit.
- **C:** a separate "preview" pick beside each tab. More controls, and it brings back "you see one thing and edit another".

#### D-S2 · When the toast appears
**The feature:** a short message under the bar after an edit, with Undo and "Use for all themes".
**Question:** after which edits?
- **A · Recommended:** only when an edit **creates** a profile's own value, or changes everyone while the bar is on a profile. A Playful pass shows it once per field.
- **B:** after every edit made off All. Safest, but noisy.
- **C:** never; the field marks and the tab counts only.

#### D-S3 · Which own value wins when two match
**The feature:** a word may have a Family version and a Quick version. A Family visitor on a Quick visit matches both.
**Question:** which wins?
- **A · Recommended:** a version written for both (Family + Quick) wins. Otherwise **Theme, then Audience, then Visit length**: the theme keeps today's rule (Playful stays round even for Expert), and a child gets the children's words on a Quick visit. The Editor marks every place where this decided.
- **B:** forbid single versions on a field that varies by two options; every version names both. More boxes to fill.

#### D-S4 · Do words change per theme?
**The feature:** Playful could use a livelier wording ("Let's look!") than Premium ("Open the card").
**Question:** may words vary by theme?
- **A · Recommended: no.** Tone follows the **audience** (Family opens Playful by default), so a word varies by language, audience and visit length only. That keeps a word to one row of boxes.
- **B:** yes, for UI words a part declares. A word could then hold language × theme × audience versions.

#### D-S5 · May a look's own values differ per theme? (P6, D30)
**The feature:** a theme can change which look a domain starts with (Premium → Classic markers, Playful → Storybook). It could also change a value inside one look (Classic's outline width in Playful).
**Question:** which?
- **A · Recommended:** themes change **default-look picks and component options in every domain**, never values inside a look. A different value is another named look. One look stays one set of values (E1), and D24's rule holds everywhere.
- **B:** both picks and look values may differ per theme. Faster for small tweaks, but two ways to do one thing.
- **C:** default picks for markers only (D24 as it is).

#### D-S6 · Theme "Auto" (the audience picks the theme)
**The feature:** a visitor whose theme is Auto gets the audience's theme (Family → Playful). In an editing bar this makes the target move when you change the audience.
**Question:** keep Auto in the bar?
- **A · Recommended:** no. The bar's Theme is All, Premium or Playful. "Try as a visitor" (App › Profiles) plays the visitor's real choice, Auto included.
- **B:** keep Auto, with the line naming the resolved theme ("Auto → Playful").

(The wall override, P7, is answered by §7.7's slot-by-slot rule, which follows from "everything follows the bar". It is listed in §7.13 for the index, not asked again.)

---

## 10 · Not verified

- **Webflow:** blue labels mean "set on that specific breakpoint" [W1]; a secondary source disagrees about orange [W2]. The model relies only on "a label on each property".
- **Webflow classes, Framer variants, Unity's Play-mode tint and Prefab Mode header, `EditorWindow.ShowNotification`, generic serialization since 2020.1:** general knowledge, not re-checked.
- **Framer's highlight:** its update video and community answers [FR1, FR2], not its docs.
- **Shopify's override marks:** a theme vendor's article [S2]; Shopify's page confirms the rule and the excluded settings [S1].
- **Material's contrast levels:** a third-party comparison [M2].
- **Xcode's Vary for Traits removal:** a developer blog [A3].
- **The mock's line numbers and functions** were read once for §8; the mock may change under the active builder.
- **The toast's timing**, **the effort figures** and **Unity's audience entries in String Tables** are guesses.
- **Not re-read:** index §5 and §9-§10; the Lab's Global Scene, Detail Card and Library code. **No browser** (a builder and a test run are active).

---

## 11 · Sources

| Key | Source |
|---|---|
| F1 | Figma, "Modes for variables": https://help.figma.com/hc/en-us/articles/15343816063383-Modes-for-variables |
| F2 | Figma, "Extend a variable collection": https://help.figma.com/hc/en-us/articles/36346281624471-Extend-a-variable-collection |
| F3 | Figma forum, "Variable library updates can reset theme overrides in consuming files": https://forum.figma.com/report-a-problem-6/variable-library-updates-can-reset-theme-overrides-in-consuming-files-53177 |
| F4 | Figma, "Create and use variants": https://help.figma.com/hc/en-us/articles/360056440594-Create-and-use-variants ; "Variants and component set fundamentals": https://help.figma.com/hc/en-us/articles/39636737843735-Components-collection-Variants-and-component-set-fundamentals |
| W1 | Webflow, "Breakpoints overview": https://help.webflow.com/hc/en-us/articles/33961300305811-Breakpoints-overview |
| W2 | Rapid Developers, "Webflow Responsive Design: Breakpoints and Mobile Layouts": https://www.rapidevelopers.com/webflow-tutorials/webflow-responsive-breakpoints |
| FR1 | Framer, "Framer Update: February 2024 with Visual Overrides": https://www.youtube.com/watch?v=Ev3ucJldpzM ; Framer Academy, "Breakpoints": https://www.framer.com/academy/lessons/framer-fundamentals-breakpoints |
| FR2 | r/framer, "Breakpoint" (Reset overrides): https://www.reddit.com/r/framer/comments/1d87ur4/breakpoint/ |
| C1 | MDN, "Introduction to the CSS cascade": https://developer.mozilla.org/en-US/docs/Web/CSS/Guides/Cascade/Introduction |
| C2 | MDN, "prefers-color-scheme": https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/At-rules/@media/prefers-color-scheme |
| U1 | Unity Manual, "Texture Import Settings": https://docs.unity3d.com/2023.1/Documentation/Manual/class-TextureImporter.html |
| U2 | Unity Manual, "Instance overrides": https://docs.unity3d.com/2022.3/Documentation/Manual/PrefabInstanceOverrides.html |
| U3 | Unity Manual, "Override prefab instances" (Unity 6): https://docs.unity.com/en-us/engine/6000.6/manual/working-with-gameobjects/prefabs/override/prefab-instance-overrides |
| U4 | Unity Localization 1.3, "Localized Property Variants": https://docs.unity3d.com/Packages/com.unity.localization@1.3/manual/LocalizedPropertyVariants.html |
| U5 | Unity Addressables 2.0, "Addressables overview": https://docs.unity3d.com/Packages/com.unity.addressables@2.0/manual/AddressableAssetsOverview.html ; Addressables-Sample: https://github.com/Unity-Technologies/Addressables-Sample |
| S1 | Shopify Help, "Customizing online store for markets": https://help.shopify.com/en/manual/markets/customizations/online-store |
| S2 | We Are Underground, "Site isn't showing changes you've saved in the theme editor": https://www.weareunderground.com/blogs/theme-support/site-isnt-showing-changes-youve-saved-in-the-theme-editor |
| S3 | Shopify Help, "Changing the wording in themes": https://help.shopify.com/en/manual/online-store/themes/customizing-themes/language/change-wording ; "Translating themes": https://help.shopify.com/en/manual/online-store/themes/customizing-themes/language/translate-theme |
| CF1 | Contentful, "Enable locales for fields": https://www.contentful.com/help/localization/enable-locales-for-fields/ |
| CF2 | GPI, "Best Practices for Contentful Localization": https://www.globalizationpartners.com/2025/01/20/best-practices-for-contentful-localization/ |
| SA1 | Sanity, "How to Localize Content (Documents & Fields)": https://www.sanity.io/docs/studio/localization |
| A1 | Apple, "Supporting Dark Mode in your interface": https://developer.apple.com/documentation/uikit/supporting-dark-mode-in-your-interface |
| A2 | Apple, "Providing images for different appearances": https://developer.apple.com/documentation/uikit/providing-images-for-different-appearances ; "Specifying your app's color scheme": https://developer.apple.com/documentation/xcode/specifying-your-apps-color-scheme |
| A3 | Use Your Loaf, "Xcode 13 Vary For Traits": https://useyourloaf.com/blog/xcode-13-vary-for-traits/ |
| A4 | Locize, "Xcode String Catalogs (.xcstrings)": https://www.locize.com/file-formats/xcstrings ; Belief Driven Design, "Xcode String Catalogs 101": https://belief-driven-design.com/xcode-string-catalogs-101-672f5/ |
| M1 | Android Developers codelab, "Theming in Compose with Material 3": https://developer.android.com/codelabs/jetpack-compose-theming |
| M2 | UI Color Palette, "UI Color Palette vs Material Theme Builder": https://ui-color-palette.com/compare/ui-color-palette-vs-material-theme-builder |
