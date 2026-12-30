# U-KIT-LAYERS W4b — print walk, slice «demo2» (critic, read-only)

Prints: `TestEvidence/rounds/U-KIT-LAYERS/walk/demo_<screen>_<look>.jpg`, 26 screens x 4 looks, each one looked at (4-look sheets, then full-res crops where doubtful). Spot demo-vs-app pairs: hello/app_entry_hello, guardian/app_entry_consent, v11chat/app_guide_panel, v12ontap/app_world_ontap.
Looks: PL = premium_light, PD = premium_dark, YL = playful_light, YD = playful_dark.
Nothing here is a value. Each row is a proposal that goes to the developer with its print.

## Worst 5

| # | Print | Crit. | What is wrong | Owner | Recommendation |
|---|---|---|---|---|---|
| 1 | demo_demov11card PD/YD (PL/YL too), demo_demov11chat all 4 | 2, 3, 1 | The guide card body and the chat panel are almost clear glass over the busy wall. In the dark looks the white text over the light tiles cannot be read: "Tap and I'll show you…", the TRY ASKING chips, "Ask me anything", Azu's reply bubble. The PD mic button shows an empty circle. The card's header face is tinted but its body is not, so one card shows two glasses. app_guide_panel PD has a readable dark face, so demo ≠ app. | token (glass tint/alpha of the panel role over content) + kit guide card/chat part | Propose one "panel over busy content" glass strength (more tint/frost) for the whole card, header and body alike, and decide it with prints. Don't add a page exception. |
| 2 | demo_demov12alerts PD ("Take the visit with you?"), YL ("Lost the wall", "Wall lost") | 3, 6 | The inverted alert (a light face in a dark look, a dark face in a light look) keeps the look's own button text colour. You get white "Not now / Download" on light glass, and dark "Use the wall photo / Try again / Continue as you are / Continue on screen" on dark glass. None of them can be read. | kit alert/toast part (its inverted scheme does not reach its buttons) | Buttons inside an inverted alert take the alert's text role. |
| 3 | demo_guardian all 4, demo_hello all 4 (same in app_entry_hello, app_entry_consent) | 5, 7 | The EN/PT language switch at the top right is squeezed to about 20 px wide. Its letters interleave ("EP / NT"), and in playful the check covers them. | kit language segmented control (min width / layout) | Give it its kit minimum width. In app_* it is the same bug, so fix it once in the kit. |
| 4 | demo_guardian PD/YD, demo_hello PD (and PL text over photo), demo_demotopbarspage PD/YD | 2, 3 | Text sits right on the wall photo with no face: "Under 13, you decide", the collect lists, "I know every story…", list subtitles. White text on light tiles reads poorly. The progress dots and "1 of 3" in hello PD are nearly invisible. Playful hello has a solid arch sheet and premium has none. | kit page skeleton (onboarding / list-on-wall surface) | Put the onboarding and list content on the kit sheet face in every look, as playful already does, or add a scrim token under text over the photo. |
| 5 | demo_demotopbarspage all 4 | 5, 3 | The list rows have no side inset: the icons sit about 4 px from the left edge and the chevrons are clipped at the right edge. Scrolled text ("1 November 1755") shows through under the breadcrumbs of the top bar, which puts text under text. | kit list/row part (page inset token) + top-bar glass strength | Use the page-margin token for the rows. Make the top bar strong enough to hide scrolled text, or fade the content under it. |

## Other findings

| Print | Crit. | What is wrong | Owner | Recommendation |
|---|---|---|---|---|
| demo_guardian PL/YL | 3, 6 | White text on the light mint CTA "I agree, as their guardian" (about 2:1). | token (success/CTA-green on-colour) | Use dark text on the light green, or a deeper green. |
| demo_fields YL/YD | 6, 7 | The error state uses an olive "i" info icon and the field has no error ring. Premium dark shows a red ring. Error doesn't read as error in playful. | kit field (error role) + icon registry | Error icon by function plus the error colour token in every look. |
| demo_fields PL | 6 | The focus field is barely different from the empty one. The disabled field is almost invisible. | token (focus ring, disabled alpha) | Make focus show (ring, as playful's orange line does). Disabled at ≥ 3:1. |
| demo_demov12cards PD, demo_demov12controls PL/PD, demo_demov12media1/2 PD | 6 | Premium chosen segment (Light/Dark, M, Premium, Grid) is only a faint raised pill. Chosen vs not barely reads, while playful fills it with the accent. | kit segmented control (premium chosen role) | Give premium chosen a quiet fill or light edge. Decide with prints. |
| demo_downloads PL/PD, demo_explore PL/PD | 2, 8 | Premium light card has no face (text on page bg). Premium dark card and fields are pure black (#000), which looks opaque. Playful shows cards. | token (premium surface over plain page) | One premium glass face on plain bg, not black and not invisible. |
| demo_downloads all | 6 | The "Downloading… 40 %" state shows no progress bar. "Remove" in PD is plain white (doesn't read as an action). Download/Try again are white raised pills while the offer's Download is the blue CTA. | kit downloads part | Show a progress bar. Use one action style for the primary action. |
| demo_demov12ontap YL/YD, demo_demov12parts all | 5, 3 | Balloon labels (Guide/About/Media/Save) overlap the balloon shapes. "The Domed church" label is covered by the yellow pin badge ("churc|h"). The "<" at the left edge is clipped. In ontap playful, "1755" wraps alone. | kit on-tap/marker parts | Keep the label clear of the badge. Keep the edge arrows inside the safe area. |
| demo_demov12media1/2 all | 5 | Kind filter row: the 5th item "Then…" is cut mid-word at the panel edge. | kit filter row | Fade the scroll edge, or cut a whole item, never a word. |
| demo_demov12media1/2 PL/PD | 2 | Premium arched picture sits on black corners (opaque black face). Playful fills them. | kit media part | Clip to the arch with no black fill. |
| demo_demov12controls, demo_demov12item, demo_demov12media1/2, demo_demov12ontap | 2 | Glass on glass: inner group cards (Text size/Language, period card, player control pill and its round buttons, ontap round buttons) are glass faces inside a glass panel. | kit panel/group part | Decide if an inner group is a hairline/inset, not a second glass. |
| demo_demov12controls PD/YD | 6 | Off toggle (Sound): dark knob on dark track, nearly invisible. | kit toggle (off state token) | Make the off knob/track lighter. |
| demo_demov12controls all | 5 | The Language row icon/text inset differs from the Reduce motion/Sound rows (inner card). | kit settings row | Use one row inset. |
| demo_demotopbarsshapes all, demo_explore all | 5 | The big title starts at x≈8 pt, while the × and the other titles sit at ≈32 pt. The left margin is under the safe margin. | kit big-title top bar / page header (margin token) | Use the page-margin token. |
| demo_demotopbarsmore all | 5 | The second bar (map + chevron) has no title, leaving an empty band. Probably a demo state. Confirm that's intended. | demo page content | Give it stand-in content. |
| demo_demov12subrow all | 5 | The collapse chevron button is half cut by the top edge of the panel. | kit sub-row panel | Put it inside the panel padding. |
| demo_demosurface YD, demo_demov11cta/12cardbar YD | 3 | White "Yes" on the light-blue CTA in playful dark (low contrast). Check the CTA on-colour in that look. | token (playful dark CTA on-colour) | Use dark text on the light-blue CTA, as the chosen chips already do. |
| demo_effects PL/PD | 4, 9 | "Attention: Shine" and "Press: Dim and shrink" frames look the same in the prints. The effect doesn't show in a still. | kit effects demo | Show a frame at peak shine. Make the press shrink visible. |
| demo_gestures PL | 2 | The strips put a light glass face over the whole picture, so the picture reads washed. | kit gesture demo strip | Clear face, with only the edge. |

## Passed without remarks
demo_demotopbars (text reads, bars even), demo_demov11cta, demo_demov12cardbar, demo_demov12homebar, demo_demov12item (except glass on glass), demo_demov12subrow (except the chevron). Playful hand line is on every element in all 26 screens. Premium is calm.

## Wow (criterion 9, proposals for the developer, with a mockup)
- Guide card/chat (row 1): a frosted, tinted body with a soft inner light edge on top, so it reads as one lit slab over the wall.
- Premium chosen segment: a thin gold light edge plus a faint fill, matching the gold ring of the Guide/mascot buttons.
- Downloads: a progress bar in a gold-to-accent gradient, with a gentle glint while it runs.
