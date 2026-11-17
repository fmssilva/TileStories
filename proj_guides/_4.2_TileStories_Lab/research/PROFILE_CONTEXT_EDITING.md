# Editing per profile: one context bar, or every value in view? (study, 2026-11-17)

**The question (the developer's proposal, translated).** Every Editor tab should be able to configure its parts for each profile option (Premium or Playful, light or dark, text S / M / L, PT / EN …). A fixed bar at the top of the Editor, above the tabs, picks the profile being configured. Each config shows one field; with Premium picked the value goes to Premium, with Playful ("Fun") picked it goes to Playful. Word fields repeat (one box per language). **Or** should every profile's value always be visible, with the bar only switching what the phone shows?

**Answers** `EDITOR_INDEX.md` D30 ("Per-theme defaults outside Global Scene"), which points here.

**Read for this study** (read only): `lab_src/EDITOR_INDEX.md` v2.1 (§0, §1, §2, §3, §4.0-§4.8, §6); `lab_src/THEME_MAP.md` §2-§5; `lab_src/src/core/profile.js`; `lab_src/src/core/theme.js`; `lab_src/src/editor/kit.js`; `lab_src/src/editor/app-tab.js`; `lab_src/src/audiences/audiences.js`; `lab_src/src/editor/texts.js`; web sources in §9.

**Marks:** **(guess)** = an inference, not read in code, docs or a decision. "The bar" = the profile bar (`kit.js` `profileBar`). "Playful" is the developer's "Fun" (the glossary's word, §2.3 of the index).

---

## 0 · The short answer

1. **Keep the developer's fixed bar above the tabs** (it exists) and let it decide where an edit lands. But a field follows the bar **only for the profile options it has been opened to vary by**. Every other field has one value for every profile, and an edit to it changes every profile.
2. **A field opens to a variation on purpose**, with "⑂ Vary by theme" (or "+ Words for Family"). Its definition says which options it *may* vary by (like D17's declared properties); the author turns it on per field. Apple's "Any, Dark" appearances, Contentful's "Enable localization of this field" and Unity's "Override for Android" work this way.
3. **What you see is what you edit.** A field always shows the value the bar's profile uses. When that value is inherited, it is grey and says "from Premium"; when it is the profile's own, it gets the existing override mark (bold, blue bar, "Playful · ↺"). A chip says "Playful differs" when you are on the base. "See all values" opens the field's matrix on demand.
4. **Only three options are edit targets: Theme, Language and Audience.** Mode, Visit length, Text size and Motion are **preview only**. The reasons: authors pick closed choices that look right in both modes; text scales from tokens; each look already declares its Calm and Reduced forms; and a visit length chooses which content shows, not another value of it.
5. **Words keep every language's box** (D16). The bar's language is drawn first and highlighted, "PT missing" shows on the box and on the Aa button, and with four or more languages the row folds to "the bar's language + the fallback + N more ›".
6. **Storage:** each varying field is a base value plus sparse own values keyed by profile option (`{"base": …, "by": {"theme=playful": …}}`). Unity holds it as one serializable `Varying<T>` with one resolver. Premium and Explorer are the bases; light and dark are a pair; languages are peers with a fallback.

This is option **D** in §4: a refinement of the brief's option C (the cascade). It keeps the developer's speed (pick Playful, edit, done) and removes the main risk of option A, edits that silently fork a value the author meant for everyone.

---

## 1 · What exists today

| What | Where | What it already does |
|---|---|---|
| **The profile bar** | `kit.js:96-123` (`profileBar`, `renderProfileBar`); index §4.0 | One line **above the tabs**: Look · Mode · Audience · Time · Text · Motion · Language. Each pick is the visitor's (`P.profile`), previews on the phone at once, and "scopes the design rows". Lab only. |
| **The bar as an edit target** | `app-tab.js:39-52` (`appFreeScope`, `lookMark`) | App › Free colours (developer-only, LAB) save into **the bar's look and mode**. A look keeps only what differs from Premium, marked bold + blue bar + ↺ ("Playful · light ↺"). **This is the developer's option A, already built for one foldout.** |
| **Index wording** | §4.0, "The profile bar" | The bar is "the visitor stand-in **and the editing scope**: it picks which variant the rows of 1.1 and 1.2 edit, marked 'from Premium · ↺' (A2 F22)". Only App's two nodes, today. |
| **The theme's storage** | `theme.js:193-300`; THEME_MAP §2.1, §5.3 | Premium is the base (`Theme.default`); **Playful is a knob option holding only its differences** (`shared` + one set per mode). So theme is already a **cascade**: base + sparse override. Light and dark are **peers**: each mode has its full colour list. |
| **Resolution** | `profile.js:39-55` (`profileResolve`) | One pure resolution in Unity's order: base → look → mode → knobs → text step. A look's own pick wins over the audience's, which wins over the wall's. About 6 ms per 1000 calls (measured in the page, per the code comment). |
| **Audience words** | `audiences.js:15-30` (`D.words.ov`) | Stored **apart from the texts**, one entry per field and audience. **Explorer is the base.** Each entry has a state: inherited, draft (AI, not reviewed), stale (the base text changed since: `basedOn` hash), own. The words service reads the audience's words, then falls back to the base. |
| **Words in place** | `texts.js:31-36` (`txInputs`, `ownbar`) | Every word shows **one box per wall language**. An empty box shows the fallback language's word as a placeholder; the Aa button counts "N missing". |
| **Text size, motion** | `profile.js:19`; `theme.js:284-299`; `services/motion.js` | Text: one multiplier per step (S 0.9 … XL 1.36), sizes precomputed. Motion: the wall's level (follow, calm, reduced) and the visitor's Reduce Motion, resolved by the motion service. No author value per step. |
| **Visit length** | `audiences.js:31-35` (`stepFits`) | A guide step says "not on Quick" or "Deep only". That is **membership** (which content shows), not another value of the content. |
| **Matrices already in the Editor** | `app-tab.js:59-77`; index D24, D26 | App › Profiles shows **one column per audience** and per visit length. D24 gives Global Scene's default picks **one column per theme**. D26 gives a part's Aa **one column per audience** (accepted, not built). |
| **Glossary drift on the bar** | index §2.3 | The bar still says **"Look"** (retired for the theme: use **Theme**) and **"Time"** (retired: use **Visit length**). |

**So the question is not "bar or no bar".** The bar exists, it is already above the tabs, and it already acts as an edit target in one foldout. The question is how far that rule extends, and what stops it forking values by accident.

---

## 2 · How mature tools handle "edit per context"

### 2.1 · The tools

| Tool | Model | How it shows the edit target | How it guards against hidden overrides | Many dimensions |
|---|---|---|---|---|
| **Figma variable modes** [F1] | **Peers.** A collection holds one value per mode, as **columns** in the variables table. A new mode copies the first column. The left-most column is the default mode. | You edit a **cell**: the column is the target (a matrix, option B). The canvas only previews: a frame's mode is Auto (it inherits from its parent) or set. | No overrides exist between modes, so there is nothing hidden. Every mode holds every value. | **A sum, not a product.** Each dimension is its own collection (theme, density, …), and a frame picks one mode per collection. |
| **Figma extended collections** [F2] | **Base + override.** A brand collection extends a parent and "will inherit updates made to any variables that have not been explicitly overridden". | A cell in the extended collection. | Overrides are counted per collection; **Reset change** returns a value to the parent's. A forum report shows overrides lost on a library update [F3]: the base-plus-override model has its own failure mode. | Modes stay columns; brands are extensions. |
| **Figma component variants** [F4] | Variant **properties** on a component set; an instance picks a value of each. | The instance's property controls. | An instance can change only the declared properties (as D17). | Figma advises **separate properties** ("Type", "Size") over one property that combines them: a sum, not a product. |
| **Webflow breakpoints** [W1] | **Base + cascade.** Styles on the base breakpoint cascade down; a breakpoint overrides only what is set on it. | **The breakpoint picked in the canvas bar is the edit target** (the developer's option A). | **Per-property labels:** blue means set on this breakpoint; the other colour means inherited, and a click shows where from. Alt-click resets. | Breakpoints × classes × states, each picked separately. |
| **Framer breakpoints** [FR1] | **Primary + overrides**: other breakpoints override the primary. | The breakpoint being edited (option A). | "Framer highlights properties that don't match the primary values" and resets them in one click; "Reset overrides" on a layer. | One dimension (breakpoints). |
| **CSS cascade, media queries** [C1, C2] | **Base rules + conditional overrides** (`@media`, `prefers-color-scheme`), resolved by relevance, origin, specificity, then order. | The rule you write in. | Browser dev tools strike through overridden declarations (general knowledge). | Conditions combine only where written (`and`): you write a product only when you need one. |
| **Unity per-platform import** [U1] | **Default + opt-in override** per platform. | A **Default tab** and one tab per platform. | "Enable the **Override for &lt;platform&gt;** option" before a platform holds its own values: **opt-in**, so a fork is deliberate. | One axis. |
| **Unity prefab overrides** [U2, U3] | **Asset + per-property instance overrides**; Prefab Variants chain. | The instance in the Inspector. | Overrides are "shown with their name label in **bold**, and with a blue line in the left margin". The **Overrides** drop-down lists, applies or reverts them all. (TileStories already uses this mark: "Overridden · Reset".) | Variants nest; overrides are per property. |
| **Unity Localization: property variants** [U4] | **The project locale is stored in the component; other locales are recorded as variants.** | **Active Locale** (a global edit target, like option A) **plus a Track Changes switch**. A change is recorded as a variant only when Track Changes is on and the active locale is not the project locale. | **A double guard:** a switch, and a base locale that always writes the base. | One axis (locale). |
| **Unity Addressables** [U5] | **No authoring variants.** Variants share one address and are told apart by **labels** (HD, SD); the old Variants sample is legacy. | -- | -- | Labels chosen at run time. Shows that "variants" can be a load-time choice rather than an Editor edit. |
| **Shopify theme editor: market contexts** [S1, S2] | **Default context + per-market overrides** of section content, block visibility and order, section settings. | **A context selector at the top** (option A). | Weak: "After you create an override, any changes … in the Default context aren't automatically updated in the context that you modify", and merchants report "site isn't showing changes" [S2]. Overrides show only as marks in the context drop-down [S2]. **Shopify forbids per-market theme settings** (global colours, typography) [S1]. | One axis (market). Languages are a **separate** translation workflow (Translate & Adapt, CSV) [S3]. |
| **Contentful locales** [CF1, CF2] | **Opt-in per field** ("Enable localization of this field"); **fallback locale** when a value is missing. | The entry editor shows **Single locale** (one at a time) **or Multiple locales** (each field's value in every locale). | A missing value falls back visibly to its fallback locale. | One axis; the author chooses the density. |
| **Sanity** [SA1] | Two models: **field level** (each language inline in one document) or **document level** (one document per language). A language filter hides languages in the editor. | Inline per field, or the document. | -- | One axis. |
| **Apple asset catalogs** [A1, A2] | **Opt-in per asset**: Appearances None → "Any, Dark" (and high contrast). **Any is the base and fallback**. | Slots **side by side** in the asset (a small matrix). | Empty slots fall back to Any; a slot exists only once you opt in. | **Each axis is opt-in on its own** (appearance, device, size class, gamut, language). |
| **Xcode "Vary for Traits"** [A3] | A **mode** in Interface Builder: edits were recorded only for the chosen size classes. | A blue bar while the mode was on. | Too weak: "It was far from perfect and Apple **removed it in Xcode 13**". What remains is a variation per property in the inspector. | -- |
| **Xcode String Catalogs** [A4] | Peer languages, one entry per key. | A table per language. | **A state per entry and language:** New, Translated, Needs review, Stale. | Plurals and devices as variations inside an entry. |
| **Material Theme Builder** [M1, M2] | **Derived:** light and dark schemes (and contrast levels [M2]) are computed from source colours and exported as code (`lightColorScheme` / `darkColorScheme`). | You edit the **source colours**; the schemes show side by side. | No per-mode value to forget: dark is computed. | Modes × contrast are derived, not authored. |

### 2.2 · What they agree on

| # | Lesson | Seen in | For TileStories |
|---|---|---|---|
| L1 | **Base + sparse overrides** is the common model. **Peers** are used only where every value differs anyway (colour modes, languages). | Webflow, Framer, CSS, Unity prefab and import, Apple "Any", Figma extended collections, Contentful fallback, Shopify. Peers: Figma modes, languages. | Premium and Explorer are bases (they already are). Light and dark are a pair. Languages are peers with a fallback. |
| L2 | **A global context as edit target works only with per-property marks and Reset.** | Webflow (labels on every property), Framer (highlight). Shopify's weak marks cause "changes not showing". | Option A needs the field-level states of §6.3, not only a bar. |
| L3 | **Opt-in variation per field** keeps the combinations small and makes every fork deliberate. | Apple Appearances, Contentful "Enable localization", Unity "Override for platform". | "⑂ Vary by theme" per field (§6.4). |
| L4 | **A global recording mode with no field-level guard gets removed or gated.** | Xcode's Vary for Traits (removed); Unity Localization (Track Changes switch + base locale). | Do not make "Playful only" a sticky switch that silently changes where every edit goes (option C's risk). |
| L5 | **Dimensions add up; they do not multiply.** Each axis is separate; combinations exist only where someone wrote one. | Figma collections and variant properties, Apple axes, CSS `and`. | A field varies by at most one or two options; the resolver never asks for the full product. |
| L6 | **Some dimensions are kept out of per-context editing.** | Shopify: no per-market colours or typography. Material: dark is derived. | Text size, motion and mode are preview only for authors (§3). |
| L7 | **Translation is also a bulk task, beside editing in place.** | Shopify (a separate app), Contentful (Multiple locales), Xcode (states). | Keep words in place (D16) **and** the Texts check (V1), with states (missing, stale, draft). |
| L8 | **"Show me everything that differs"** is always one click away. | Unity's Overrides drop-down, Figma's override counts, Webflow's "where from". | A view per option: "What Playful changes", "What Family changes" (V8 exists). |

---

## 3 · The dimensions do not behave alike

### 3.1 · Each option, what it changes, and who sets its values

| Option | Values | What it changes | Who sets the values today | Shape | Author edit target? |
|---|---|---|---|---|---|
| **Theme** | Premium, Playful (Auto = the audience's) | tokens (sizes, outline, shadows, fonts, colours per mode); the knobs a theme picks (Playful → Cobalt, Round, Solid); **default looks of other domains** (D24 markers; D30 cards, media, On tap); a few component options a theme declares (THEME_MAP §2.1: "nav tabs, selected-chip style, button size and markers are component and app options of the look"); the Album, on per theme | the developer (tokens, Unity's ThemeAsset); authors (default picks, declared options) | **cascade**: Premium base, Playful = differences (built) | **Yes**, for fields that declare it |
| **Mode** | light, dark (Phone = follow) | **colours only** (and the picture dim, shadows on panels) | the developer only: the token table; Unity's values are pinned by the token test (THEME_MAP §5.10) | **pair**: every colour has both values | **No** for authors. Their choices (accent, roundness …) are closed lists already measured in both modes (`app-tab.js:30-35` draws each accent's light and dark swatch). Developer colour rows show the pair (§6.3). |
| **Text size** | Phone, S, M, L, XL | every text size, by one multiplier per step | code (`TEXT_STEPS`), precomputed | **derived** | **No.** A part that must reflow at XL declares that in code; the author checks it in the preview. |
| **Motion** | Phone, Reduced; the wall's level follow, calm, reduced | which form of each look plays | each **look declares its Calm and Reduced forms and a still** (index E1, EFFECTS §1); the wall's level is a D23 setting | **declared forms**, resolved by the motion service | **No.** The Calm and Reduced forms are fields of the look, always visible on it; the bar picks which form the phone shows and highlights it. |
| **Language** | the wall's languages (EN, PT …), Auto | every visitor word | authors, at each word's home, every language (D16) | **peers + fallback** | **Yes** (words only): the bar's language is drawn first and highlighted; every box stays (§5). |
| **Audience** | Explorer (base), Family, Expert | named picks (1.1); words a part declares (D26); a place's words and which blocks show (3.3.9) | authors | **cascade**: Explorer is the base (built: `ovState`) | **Yes**, for fields that declare it |
| **Visit length** | Quick, Classic, Deep | **which** content shows (a step "not on Quick", the story length: Quick inside Classic inside Deep) | authors, as a property of a block or step | **membership**, not a value | **No.** "Shown on: Quick · Classic · Deep" is a declared property of a block or step; the bar previews. |

### 3.2 · The explosion

| Count | Profiles |
|---|---|
| Every combination the phone can show (2 themes × 2 modes × 4 text steps × 3 motion results × 2 languages × 3 audiences × 3 visit lengths) | **864**; with 5 languages, **2,160** |
| Without the derived options (text, motion) | 2 × 2 × 2 × 3 × 3 = **72** |
| What one field may vary by under §6 | **Theme only: 2.** Theme × mode (developer colour tokens only): **4**. Language × audience (a word that declares audience words): **2 × 3 = 6** with 2 languages, 15 with 5, but sparse: Explorer is the base, so a Family-only word adds one slot. |
| What one field usually stores | **1 value** (it does not vary), or **base + 1 own value**. |

**So no field may vary by everything.** Following L5, a field declares the one or two options it may vary by. The resolver looks only at those, and the other five options never touch it.

### 3.3 · How a field declares what it varies by

This is the profile counterpart of D17's declared properties. Two levels:

| Level | Who | What | Like |
|---|---|---|---|
| **Allowed** | the definition (code: a kind, a component, a look's option list) | "This option may vary by theme" / "by audience" / "by theme and mode" (developer colour rows). Words always vary by language. | D17's declared properties; Contentful's field schema |
| **On** | the author, per field | "⑂ Vary by theme" turns it on and copies the current value into the new slot, so nothing changes until you edit. "Stop varying" removes the own values (one Undo step). | Apple "Appearances: Any, Dark"; Unity "Override for Android"; D26's "a part may declare audience words" |

A field whose definition does not allow a dimension never shows the ⑂ action for it. A **closed choice** (the accent, the Locate button's Style) may allow theme. A **fact** (a POI's category), a **policy number** or **tracking** allows none.

---

## 4 · The options compared

- **A · The developer's model.** The fixed bar sets the edit target for every field; each field shows one value; every edit writes to the bar's profile.
- **B · Every value in view.** Each field shows every profile's value as columns; the bar only previews.
- **C · The brief's cascade with a scope switch.** A base value applies to every profile; the bar has a switch, "Edits go to: All profiles / Playful only". Field badges, "Editing: Playful · dark", "See all values", "Reset to base".
- **D · Opt-in variation, led by the bar** (recommended; §0, §6). As C, but **no global scope switch.** A field follows the bar only for the options it has been opened to vary by. It always shows, and edits, the slot the bar's profile uses.

### 4.1 · The scores

| Criterion | A · bar sets the target | B · every value in view | C · cascade + scope switch | **D · opt-in, bar-led** |
|---|---|---|---|---|
| **Clarity: always knowing what you edit** | Fair. Clear in the bar, but every field silently obeys it; with Theme on Auto, changing the audience can move the target (Family → Playful). | **Good.** The cell is the target. | Poor in one case: with "All" picked and the bar on Playful, a field with a Playful value **shows Playful's value but edits Premium's**, so your typing changes nothing on screen. | **Good.** What you see is what you edit; a field that does not vary says "changes every theme" when you focus it. |
| **Speed** (a Playful pass over 20 fields) | **Good.** Pick Playful once, edit. | Fair. Find the right column each time. | Good, once the switch is set. | Good. Fields already split: pick Playful once, edit. New splits: one ⑂ click each. |
| **Hidden-override risk** | **Poor.** Any edit made while previewing Playful forks the field for Playful. The Shopify and Xcode stories (§2). | **None.** | Fair. A forgotten "Playful only" forks every edit (L4). | **Low.** A fork needs ⑂ or "+ Words for Family"; every own value is marked; "What Playful changes" lists them all. |
| **The explosion** | Poor, unless fields declare dimensions: otherwise a write goes to all 7 options at once. With declarations it becomes D. | **Poor.** 4 columns per colour, 6-15 boxes per word with audiences, in a narrow Editor column. | Fair (needs declarations). | **Good.** One value shown per field; the matrix only on demand; the profile options never multiply. |
| **Fits the index: one home** | Yes (the value stays in the field) | Yes | Yes | Yes |
| **Fits D17 (declared overrides) and its mark** | Partly: everything overridable | Yes | Yes | **Yes:** a field declares what may vary (allowed) and the author turns it on; same bold + blue bar + ↺ |
| **Fits D23 (app default + wall override)** | Unclear how the two chains meet | Yes, but 2 × 2 grids | Unclear | **Yes**, rule in §6.5: a wall override copies every profile value of the app default |
| **Fits D24 (per-theme columns)** | Replaces them | Generalises them | Replaces them | Generalises them: a marker default "varies by theme"; "See all" shows the columns |
| **Fits D26 (audience columns)** | Replaces them | Keeps them (wide) | Replaces them | Keeps the idea (a part declares audience words); shows the bar's audience, with every audience in "See all" |
| **Fits D16 (words in place, every language)** | Breaks it if one box shows | Keeps it | Keeps it | **Keeps it**, with the bar's language first (§5) |
| **Unity buildability** | Easy: a toolbar context + base/override data | Easy: matrix drawers; wide inspectors | Easy | **Easy:** one `Varying<T>` type, one property drawer, the POI Editor's toolbar holds the context (§6.5) |
| **Lab effort** | Small to start, large to fix forks later | Large: every row becomes a table | Medium | **Medium:** one widget, one resolver, the bar regrouped; most domains adopt it as they are built (§6.9) |

### 4.2 · Why not A as proposed

A is fast and is what Webflow, Framer and Shopify do. They make it safe with **per-property marks** (L2). The difference for TileStories is how much varies. In Webflow nearly every layout property differs per breakpoint, so a breakpoint pass forks on purpose. Here almost nothing should differ per theme: the theme is tokens (D24), words are per language, and behaviour and facts are the same for every visitor. So under A, most forks would be accidents: an author checks Playful, notices a typo in a button word and fixes it, and Explorer keeps the typo. **D keeps A's bar and its speed, and makes the first fork of each field a deliberate click.**

### 4.3 · Why not B as the main view

B never hides anything, and Figma, Apple and Material use it for **pairs** (light | dark) and small sets. TileStories already uses it where **comparing profiles is the job**: App › Profiles (one column per audience) and the visit-length table. As the main view everywhere it fails on width: a word with two languages and three audiences needs six boxes in an Editor column that already shows two (the width is a guess; not measured). **D keeps B for every field on demand ("See all values") and for tables whose job is to compare profiles.**

### 4.4 · Why not C's scope switch

The switch adds a third state to remember (preview, scope, field). In one case it breaks "what you see is what you edit" (§4.1, clarity). D gets the same safety from the field itself.

---

## 5 · Words

### 5.1 · One box (the bar's language) or every box?

| | Only the bar's language | **Every language, the bar's first (recommended)** |
|---|---|---|
| Writing a new word | Fast, but the other languages are out of sight, so they are forgotten | One row; the empty boxes show the fallback as a grey placeholder and a "PT missing" badge |
| Translating | You must flip the bar for every language, and you cannot see the source beside the translation | Source and translation side by side, as Contentful's "Multiple locales" [CF2] and Xcode's catalog [A4] show them |
| D16 ("words in place, every language", accepted) | Reverses it | Keeps it |
| The developer's remark that text fields "repeat" | Removes the repeat | Accepts it: words are the one field that repeats, by language |
| Many languages (5+) | Scales | Folds: **the bar's language + the fallback + "N more ›"**, like Contentful's Single / Multiple switch and Sanity's language filter [SA1]. The Aa panel and the Texts check keep the full table |

### 5.2 · The states a word shows

Built from what exists (`texts.js` missing count; `audiences.js` states) and Xcode's states [A4]:

| State | When | Mark |
|---|---|---|
| **Missing** | a language box is empty | grey placeholder (the fallback's word, "EN"), badge "PT missing" on the box; the Aa button counts them (built) |
| **Inherited** (audience) | the bar shows Family; the word declares audience words; Family has none | Explorer's word in grey, tag "from Explorer" |
| **Own** (audience) | Family has its own word | bold + blue bar + "Family · ↺" (↺ = back to Explorer's) |
| **Draft** | AI wrote it; not reviewed | "Draft" badge; the phone shows the base until approved (built) |
| **Check** (stale) | the base word changed after the own word was written (`basedOn`, built) | amber "Check: Explorer's words changed"; Keep or Update |
| **Check translation** (later) | the source language changed after a translation was written | the same amber mark on that language's box (Xcode's "needs review") |

### 5.3 · Bulk translation

The **Texts check** (8.3, V1) stays the bulk task: filters for "Missing a language" and "Check", and it edits the same value (D16). The bar's language does not filter it. Its own filters do.

---

## 6 · The recommended model in detail

### 6.1 · The bar: its contents and order

One line above the tabs (unchanged place), in three groups by what they affect. **✎ marks the edit targets.**

| # | Group | Control | Values | Edit target? | Note |
|---|---|---|---|---|---|
| 0 | -- | **EDITOR** tag | -- | -- | exists (`pbar_label`) |
| 1 | **Look** | **Theme** ✎ (was "Look", a retired word) | Auto (shows "→ Playful"), **Premium (base)**, Playful | yes: fields that vary by theme | "Auto" resolves through the audience (Family → Playful); the readout always names the resolved theme |
| 2 | Look | **Mode** | Phone (shows "→ light"), Light, Dark | no (preview) | developer colour rows show both modes (§6.3) |
| 3 | **Words and content** | **Language** ✎ | Auto (shows "→ PT"), EN, PT, … | yes: which box is first and highlighted | every box stays (§5) |
| 4 | Words and content | **Audience** ✎ | **Explorer (base)**, Family 7-11, Expert | yes: fields that vary by audience | |
| 5 | Words and content | **Visit length** (was "Time", a retired word) | Quick, Classic, Deep (Expert: Deep, locked) | no (preview) | membership is a block's or step's "Shown on" property |
| 6 | **Reading** | **Text** | Phone, S, M, L, XL | no (preview) | |
| 7 | Reading | **Motion** | Phone, Reduced (+ "now: Calm, by the wall") | no (preview) | highlights the look's form being previewed |
| 8 | -- | **The readout** | "Edits land in: **every profile**" or "Edits land in: **Playful · Family** (fields that vary)" | -- | tinted when not on the bases (like Unity's Prefab Mode header); links "What Playful changes ›" and "What Family changes ›" (§6.6) |

**Why this order:** the developer's own order (theme, mode, size, language), regrouped by what each changes: the look first, then words and content, then reading. The edit targets sit at the start of their groups.

### 6.2 · Edit targets and preview-only options

| Option | Role | Why |
|---|---|---|
| Theme | **edit target** for fields that declare it | default looks per domain (D24, D30), declared component options, the developer's tokens |
| Language | **edit target** (box order and highlight); every box stays | D16; translation needs the source in view |
| Audience | **edit target** for fields that declare it | D26 audience words; 1.1's picks are a table that compares audiences (it stays columns) |
| Mode | preview | authors pick closed choices measured in both modes; colours are the developer's pair |
| Visit length | preview | membership, not a value: a block's or step's "Shown on" |
| Text | preview | derived from tokens |
| Motion | preview | each look's Calm and Reduced forms are its own fields, always visible |

### 6.3 · A field's states (one widget, every tab)

| State | When | What the row shows | What a click does |
|---|---|---|---|
| **One value** | the field does not vary by the bar's edit-target options | its value, no mark; on focus with the bar off the bases: "Changes every theme · ⑂ Vary by theme" | ⑂ (only for options its definition allows) |
| **Base, others differ** | the bar is on the base; the field varies; some profile has its own value | its value + a chip "Playful differs" | the chip opens "See all values" |
| **Inherited** | the bar is off the base; the field varies; this profile has no own value | the base value in grey italic, tag "from Premium" | editing creates this profile's own value |
| **Own value** | this profile has its own value | the D17 mark: bold label, blue bar, "Playful · ↺" | ↺ returns to the base (one Undo step) |
| **Missing / Check / Draft** | words (§5.2) | as §5.2 | as §5.2 |
| **Developer colour pair** | a token colour (LAB, developer-only) | **two swatches, light and dark**, the bar's mode outlined; each with its contrast badge | edit either; Playful's own values marked as today |
| **Previewed form** | a look's Calm or Reduced form while the bar's Motion previews it | the form's fields outlined "previewed" | -- |

**"See all values"** (a small ⊞ on any field that varies): opens the field's matrix in place: the base column first, own values bold, inherited cells grey, every cell editable. For words: languages as columns, audiences as rows.

**Tables that compare profiles stay as columns:** App › Profiles (audiences, visit lengths), and any foldout the author pins open in "See all". This is a view choice, not a second home.

### 6.4 · The actions

| Action | Where | Effect | Undo |
|---|---|---|---|
| **⑂ Vary by theme** (or audience) | the field's menu, only for allowed options | the field gets a slot per value; every slot starts as the base | one step |
| **+ Words for Family** | a word's row (D26's "declare audience words", per word) | the same, for one audience | one step |
| **↺ Reset** | an own value's mark | removes the own value; the profile inherits the base | one step |
| **Stop varying** | the field's menu | removes every own value of that option, after naming how many ("removes Playful's value") | one step |
| **See all values** | ⊞ on the field | opens the matrix in place | -- |

No popups: each action is a row control, as the kit already does (THEME_MAP §4: "the Editor's decisions stay rows").

### 6.5 · Storage

**One shape for every varying field** (Lab JSON, Unity config). A field that does not vary stays a plain value; it is wrapped on its first ⑂:

```json
"edge": "plain",
"edge": { "base": "plain", "by": { "theme=playful": "doodle" } },
"read_more": {
  "base": { "en": "Read more", "pt": "Ler mais" },
  "by": { "audience=family": { "en": "Read on!", "pt": "Lê mais!",
          "_meta": { "source": "human", "reviewed": true, "basedOn": "h:81723" } } }
}
```

| Rule | Detail |
|---|---|
| Keys | `option=value`, joined with `|` for a pair (`theme=playful|mode=dark`, developer colours only) |
| Resolution | among the slots that match the profile, the one naming the **most options** wins; ties go in a fixed order: theme, then mode, then audience (the order `profileResolve` already uses: base → look → mode). Pure, like `profileResolve`. |
| Bases | Premium (theme), Explorer (audience). Light and dark: a pair, no base. Languages: peers + the wall's fallback (`D.wall.langs.fallback`). |
| Words | language stays **inside** each value (`{en, pt}`); the audience slot holds a whole set of languages plus `_meta` (the state of `D.words.ov`, moved onto the field) |
| **With D23 (app default + wall override)** | A wall override of a varying field **copies every profile value** of the app default; Reset returns them all. Why: the wall row then starts identical and differs only where edited, as Unity's "Override for &lt;platform&gt;" starts from the Default tab. |
| Theme tokens | stay in the ThemeAsset's shape (Playful = a knob option with its differences). Same idea (base + sparse own values per theme, a pair per mode), already in Unity's form; the token test pins it. |

**Unity** (nothing is built now; for the record):
- `Varying<T>`: a serializable generic (`T baseValue; List<VariantEntry<T>> variants`). Each entry holds a `ProfileKey` (theme, mode, audience, each optional), a `T value` and, for words, `source`, `reviewed`, `basedOn`. Unity serializes generic fields since 2020.1 (general knowledge, not checked here).
- One `ProfileResolver.Resolve(Varying<T>, ProfileContext)`, next to the existing profile resolution.
- A `VaryingDrawer` (UI Toolkit property drawer) draws §6.3's states. The own-value mark is a USS class copying the prefab-override look (bold + blue bar) [U2].
- The bar is a toolbar on the POI Editor window, its context held in `SessionState` (Editor-only, never in a build: index Q2).
- Words: the language stays Unity Localization's String Table locale (peers, fallback built in). An audience slot is a second table entry referenced by the `VariantEntry` **(guess)**.

### 6.6 · Views ("show me everything that differs", L8)

| View | Task | Lives in (index §1.6 rule 4) | Edits in place |
|---|---|---|---|
| **V8 · What an audience changes** (exists) | every own value of Family (picks, words, blocks shown) | App › Profiles | its picks (as today) |
| **V9 · What a theme changes** (new) | every own value of Playful, across every tab, grouped by home, "Edit in its home ›" | App › Design system (the theme's domain) | nothing |
| **V1 · Texts check** (exists) | missing, check and draft words in every language and audience | Languages & Terms | the words (D16) |

The bar's readout links to V8 and V9 for the profile it shows.

### 6.7 · How it fits the index

| Index rule | Fit |
|---|---|
| §1.1 one home | Own values live **in the field, at its home**; a view lists them (V8, V9). No layer elsewhere holds a copy. (`D.words.ov`, stored apart today, moves onto the field: one home.) |
| §1.4 D17 declared properties | The same pattern on a new axis: a definition declares which options a field **may** vary by; the author turns one on; the same mark. |
| §1.4 "every override is visible" | On the field: the mark; on the base: "Playful differs"; across the Editor: V9 and V8. |
| §1.4 E1 (looks never below the wall) | Unchanged: a look's own values per theme live in the look, at its domain. |
| D23 | One rule (§6.5): a wall override copies every profile value; Reset returns them all. |
| §4.0, 0 · Editor tools | The bar stays there. Its role widens from "the variant of 1.1 and 1.2" to **"the edit target for every field that varies"**. |
| Q2 (Editor tools before the visitor) | The bar is a stand-in and an Editor tool; its state is `ui` / `SessionState`, never `D`. |

### 6.8 · What changes in the index (to apply after the developer decides; not applied here)

| Where | Change |
|---|---|
| §4.0 "The profile bar" | Groups and order (§6.1); "the editing scope **for every field that varies by theme, language or audience**", replacing "the rows of 1.1 and 1.2"; the readout; links to V8, V9. |
| §1.4 overrides table | A new row: **"Profile values"**. A definition declares which options a field may vary by; the author turns it on (⑂); the same mark; "See all values"; Reset; Stop varying. |
| §1.6 views | A new **V9 · What a theme changes** (App › Design system). |
| §2.3 glossary | New: **Varies by** (the declaration), **own value** (a profile's value, "Playful's own"), **base** (Premium, Explorer), **See all values**. On the bar: "Look" → **Theme**, "Time" → **Visit length** (both already retired words). |
| §3 Q6, Q8 | Q6: "a part declares audience words: its Aa shows **the bar's audience** (Explorer the base), every audience in See all" (was "one column per audience"). Q8: "a default that differs by theme **varies by theme** (declared)" (was "one column per theme"). |
| D24 | Amended: Global Scene's default picks **vary by theme** (declared and on by default: Premium → Classic, Playful → Storybook). "See all" shows the two columns. Still true: a theme never picks another domain's look. |
| D26 | Amended: audience words are declared **per word** ("+ Words for Family") and shown for the bar's audience. 3.3.9 keeps which blocks each audience sees and the story length (membership), and becomes the place's **review view** of its audience words (edits the same value, §1.6 rule 3). |
| D30 | **Answered:** every domain's default-look rows (4.1, 4.4, 5.2, 1.3 On tap, 7.1) **may vary by theme** through the same declaration. No ad-hoc columns. |
| D16 | Kept; adds the bar's language first and highlighted, and the fold at 4+ languages (§5.1). |
| §5.8 Unity | Adds `Varying<T>`, `ProfileResolver`, `VaryingDrawer`, the POI Editor toolbar (§6.5). |

### 6.9 · Lab effort (guess)

| Piece | Files (guess) | When |
|---|---|---|
| `core/varying.js`: resolve, write, wrap and unwrap, the key format; a Node test | 2 | one round |
| `kit.js`: `vrow()` (states §6.3, ⑂ menu, ↺, ⊞ See all), reusing `lookMark` | 1-2 + a click test | same round |
| The bar regrouped (§6.1), its readout, the renames | 1 + its test | same round |
| Move `D.words.ov` onto the fields; Aa shows the bar's audience | 3-4 (`audiences.js`, `texts.js`, `words.js`) + tests | same or next round |
| Free colours → the developer pair (§6.3) | 1 | same round |
| V9 "What a theme changes" | 1 | when a second domain has own values |
| Each domain's default-look rows (D30) | the domain's builder uses `vrow()` | as P3-P5 build them |

About **10-14 files** for the first round, then nothing extra per domain beyond using the widget (guess). Tests stay short: the resolver's table test, the bar by real clicks, one row per state.

### 6.10 · Risks and their guards

| Risk | Guard |
|---|---|
| The author forgets the bar is on Playful | readout + tint; every varying field shows "from Premium" or "Playful · ↺"; a non-varying field says "changes every theme" on focus |
| Theme on Auto: changing the audience moves the edit target | the readout names the resolved theme ("Auto → Playful"); the theme group shows the resolved value (built: `pauto`) |
| Own values go stale when the base changes | words: the existing `basedOn` check; looks: the existing "based on vN · base updated: review" (index §2.1) |
| Too many forks over time | V9 and V8 list them; "Used by N · N overrides" (V3) counts profile own values too |
| Unity data churn (plain value ↔ wrapped) | wrap only on the first ⑂; unwrap on "Stop varying"; one migration path, no shims |

---

## 7 · Decisions for the developer

Each one says what the feature does first, then the question, the options, and a recommendation.

#### P1 · Where an edit goes when the bar shows Playful
**The feature:** the bar above the tabs picks the profile the phone shows. When you pick Playful and change a setting, the Editor must decide whether the change is for Playful only or for every theme.
**Question:** when you edit a field while Playful is picked, where does the value go?
- **A · Always to Playful** (your proposal as written). Fastest for a Playful pass. Any edit made while checking Playful splits that field from Premium without being asked, and later Premium edits stop reaching it. Shopify's merchants report exactly this ("my changes aren't showing").
- **B · Recommended: to Playful only for fields you have split ("⑂ Vary by theme")**; any other field changes for every theme, and says so when you click it. A field splits once, on purpose, and from then on follows the bar like A. Apple, Contentful and Unity's per-platform settings work this way.
- **C · A switch in the bar, "Edits go to: every theme / Playful only".** Safe while you remember the switch. With "every theme" picked, a field that already has a Playful value shows Playful's value but your typing changes Premium's, so nothing moves on screen.

#### P2 · Is Premium the base, or are the two themes equals?
**The feature:** Playful is stored today as "Premium plus what differs". So a value set on Premium also reaches Playful wherever Playful has not changed it.
**Question:** keep Premium as the base?
- **A · Recommended: yes, Premium is the base.** You set a value once; Playful changes only what must differ. A third theme starts as "Premium plus its differences". The bar names it "Premium (base)".
- **B · Equals:** every split field holds a Premium value and a Playful value, with no inheritance (Figma's modes). Nothing is ever inherited, but every new split field must be set twice.

#### P3 · Which profile options can be edited per field
**The feature:** the bar has seven options. Some change what the author writes (theme, language, audience). Others change things the app works out by itself: text size scales every text, motion uses each look's own Calm and Reduced forms, light and dark use colours already measured in both, and a visit length only chooses which content shows.
**Question:** which options may a field vary by?
- **A · Recommended: Theme, Language and Audience.** Mode, Visit length, Text size and Motion only change the preview. A block or step says which visit lengths show it; a look keeps its Calm and Reduced forms as its own fields.
- **B · All seven.** Any field could hold a value per text size or per mode. The combinations explode (864 profiles), and Text and Motion would compete with the rules that already resolve them.
- **C · Theme only.** Simplest. Words per audience (D26) would then need their own mechanism, which breaks "one pattern for every domain".

#### P4 · Word boxes: every language, or the bar's language only?
**The feature:** every word the visitor reads has one box per wall language (today EN and PT), edited where the word is used. The bar's Language picks the language the phone shows.
**Question:** should a word show only the bar's language?
- **A · Recommended: keep every box, with the bar's language first and highlighted;** an empty box shows "PT missing" and the fallback word in grey. With four or more languages a row folds to the bar's language + the fallback + "N more ›". You see the source beside the translation, and none is forgotten.
- **B · Only the bar's language.** A shorter row, but you must switch the bar to translate, the source is out of sight, and missing words hide. This reverses D16.

#### P5 · Words that change by audience (amends D26)
**The feature:** some words change with who is visiting. The Start screen says something simpler to children; the Paço's story has a Family version. Explorer is the base; Family and Expert may have their own words.
**Question:** how does a word show its audience versions?
- **A · Recommended: the Aa shows the version of the bar's audience** (grey "from Explorer" until Family has its own; "Family · ↺" once it does). "+ Words for Family" adds a version for one word. "See all" shows every audience × language. The place's "Audiences and times" node keeps which blocks each audience sees and becomes the review list of its audience words.
- **B · Keep D26 as accepted: one column per audience on every Aa.** Everything is in view, but each word grows to six boxes with two languages (fifteen with five).

#### P6 · Per-theme defaults in every domain (answers D30)
**The feature:** markers already start with a different look per theme (Premium → Classic, Playful → Storybook, D24). Playful may also want a doodle edge on cards, a sketchier gallery, another On-tap layout or another mascot look.
**Question:** may every domain's default looks differ per theme?
- **A · Recommended: yes, through the same "Varies by theme" on each domain's default-look rows** (cards, card effects, media looks, On tap, the mascot). The markers' table becomes one of them, and "See all" shows its two columns. A theme still never picks another domain's look; each domain keeps its own per-theme default.
- **B · Markers only;** elsewhere Playful must come from tokens alone (colours, shapes, the doodle icons).
- **C · Decide when Playful's cards and media are designed** (P3-P5).

#### P7 · A wall that changes a value which differs per theme (with D23)
**The feature:** a setting's app default lives in App; a wall may declare its own value ("Overridden · Reset", D23). Some of those settings will also differ per theme.
**Question:** when a wall overrides such a setting, what does it hold?
- **A · Recommended: the wall's override starts as a copy of every theme's app value**, and you change only what this wall needs. Reset returns them all to the app's. Nothing changes until you edit, and Playful keeps its difference.
- **B · The wall's value replaces every theme's value.** Simpler, but overriding the wall in Premium silently drops Playful's difference on that wall.

---

## 8 · Not verified

- **Webflow's colours.** Webflow's help confirms blue labels mean "set on that specific breakpoint" and that labels are blue or orange (also pink when resetting) [W1]. One secondary source says the opposite about orange [W2]. This study relies only on "a per-property label shows where a value comes from".
- **Framer's highlight** comes from Framer's own update video description and community answers [FR1, FR2], not its docs.
- **Shopify's "green diamonds"** come from a theme vendor's article [S2], not Shopify's docs; Shopify's own page confirms the override rule and the excluded settings [S1].
- **Material Theme Builder's contrast levels** come from a third-party comparison [M2]. Google's codelab [M1] confirms only the light and dark schemes and the export.
- **Xcode's Vary for Traits removal** comes from a well-known developer blog [A3], not Apple's docs.
- **Unity**: `Varying<T>` serialization (generic fields since 2020.1), the drawer, `SessionState` for the bar, and audience entries in String Tables are general knowledge or guesses; nothing was checked against the Unity project.
- **The Editor column's width** (B's width problem) was not measured; no browser was used (a builder and a test run are active).
- **Not re-read:** index §5 (the inventory map), §9-§10, and the Lab's Global Scene, Detail Card and Library code. The fit claims rest on §1-§4 and §6.
- **The effort figures** (§6.9) are guesses.

---

## 9 · Sources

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
| U1 | Unity Manual, "Texture Import Settings" (platform-specific overrides): https://docs.unity3d.com/2023.1/Documentation/Manual/class-TextureImporter.html |
| U2 | Unity Manual, "Instance overrides": https://docs.unity3d.com/2022.3/Documentation/Manual/PrefabInstanceOverrides.html |
| U3 | Unity Manual, "Override prefab instances" (Unity 6): https://docs.unity.com/en-us/engine/6000.6/manual/working-with-gameobjects/prefabs/override/prefab-instance-overrides |
| U4 | Unity Localization 1.3, "Localized Property Variants": https://docs.unity3d.com/Packages/com.unity.localization@1.3/manual/LocalizedPropertyVariants.html |
| U5 | Unity Addressables 2.0, "Addressables overview" (variants by label): https://docs.unity3d.com/Packages/com.unity.addressables@2.0/manual/AddressableAssetsOverview.html ; Addressables-Sample (Variants, legacy): https://github.com/Unity-Technologies/Addressables-Sample |
| S1 | Shopify Help, "Customizing online store for markets": https://help.shopify.com/en/manual/markets/customizations/online-store |
| S2 | We Are Underground, "Site isn't showing changes you've saved in the theme editor": https://www.weareunderground.com/blogs/theme-support/site-isnt-showing-changes-youve-saved-in-the-theme-editor |
| S3 | Shopify Help, "Changing the wording in themes": https://help.shopify.com/en/manual/online-store/themes/customizing-themes/language/change-wording ; "Translating themes": https://help.shopify.com/en/manual/online-store/themes/customizing-themes/language/translate-theme |
| CF1 | Contentful, "Enable locales for fields": https://www.contentful.com/help/localization/enable-locales-for-fields/ |
| CF2 | GPI, "Best Practices for Contentful Localization" (Single / Multiple locales, fallback): https://www.globalizationpartners.com/2025/01/20/best-practices-for-contentful-localization/ |
| SA1 | Sanity, "How to Localize Content (Documents & Fields)": https://www.sanity.io/docs/studio/localization |
| A1 | Apple, "Supporting Dark Mode in your interface": https://developer.apple.com/documentation/uikit/supporting-dark-mode-in-your-interface |
| A2 | Apple, "Providing images for different appearances": https://developer.apple.com/documentation/uikit/providing-images-for-different-appearances ; "Specifying your app's color scheme": https://developer.apple.com/documentation/xcode/specifying-your-apps-color-scheme |
| A3 | Use Your Loaf, "Xcode 13 Vary For Traits": https://useyourloaf.com/blog/xcode-13-vary-for-traits/ |
| A4 | Locize, "Xcode String Catalogs (.xcstrings)" (entry states): https://www.locize.com/file-formats/xcstrings ; Belief Driven Design, "Xcode String Catalogs 101": https://belief-driven-design.com/xcode-string-catalogs-101-672f5/ |
| M1 | Android Developers codelab, "Theming in Compose with Material 3" (Material Theme Builder, light and dark export): https://developer.android.com/codelabs/jetpack-compose-theming |
| M2 | UI Color Palette, "UI Color Palette vs Material Theme Builder" (light and dark at three contrast levels): https://ui-color-palette.com/compare/ui-color-palette-vs-material-theme-builder |
