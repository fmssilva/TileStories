/* The App tab (merge P1b; W's App tab, whose other sections come with W's screens in P4): Profiles (the audiences, the times and Who's
   exploring: D.app, core/profile.js), Settings (what the visitor may change: D.app.settings, merge P2.3a), and the wall's picks of the theme
   (D.app.theme over D.theme, core/theme.js; a wall's own override: Places › 3.1, wallThemeRows). Theme and mode: the wall's Default Mode, its accent (swatches: a closed list, each
   measured), its look. Tokens: the knobs a style also picks (roundness, density, glass, motion level). Free colours:
   developer-only rows over the table's own values (LAB ONLY: in the app a wall picks options, never a colour), each with its live
   contrast composed in linear light. Every row is one Undo step; its demo shows the part it changes.
   Unity: the POI Editor's App tab; a knob a list of the ThemeAsset's ThemeKnobOptions, the wall's pick a config.json field. */
var APP_OPT_LABEL={flat:"Flat",layered:"Layered",deep:"Deep",editorial:"Editorial",arch:"Arch",scallop:"Scallop",cartouche:"Cartouche",bold:"Bold",neat:"Clean",sketchy:"Sketchy",doodle:"Doodle",premium:"Premium",playful:"Playful",heritage:"Heritage",azulejo:"Azulejo",terracotta:"Terracotta",garden:"Garden",cobalt:"Cobalt",
  sharp:"Sharp",soft:"Soft",round:"Round",comfortable:"Comfortable",compact:"Compact",blur:"Blurred camera",solid:"Solid tint",follow:"Phone",calm:"Calm",reduced:"Reduced",
  clear:"Clear",quiet:"Quiet",medium:"Medium",large:"Large",off:"Off",standard:"Standard",strong:"Strong",accent:"Accent",halo:"Halo"};
var APP_KNOB_HELP={
  depth:"How far the story's parts stand off the wall (round L1b, R1 §3). Flat: on the wall's plane. Layered: a place's name 1 cm off the wall, On tap's panel 4 cm, each turning half the way back toward the phone (never past 25 degrees) and casting a soft shadow on the wall. Deep: 2 cm and 8 cm. Unity: the world-space panels' z, LeanToCameraRule, a ContactShadow quad.",
  voice:"The display type of the entry pages (R1 §2.2). Editorial: the poster line at Display XL (64 pt Premium, 56 Playful), left-aligned, tight leading and tracking. Quiet: the hero size (40), centred, no negative tracking.",
  motif:"The shape of the story's own parts: On tap's picture, a place's name on the wall, the entry pictures (R1 §2.1; the panels' baroque frames). Arch: an arch rising over the top. Scallop: the arch in small lobes. Cartouche: a plate with its corners cut in. Soft: the Roundness set's corners. App chrome never takes it. Unity: the TsMaskedImage material.",
  buttons:"The colours of the action buttons (R2 §2.1: colour = role). Accent: every action on the action ground, the main one the accent. Soft by role: Story sky, Guide sun, Save coral, Media mint, Play grape, ink 12:1 on each, the main one still the only saturated fill. Bold by role: their mid tones.",
  wobble:"Line style: the drawn frames (R2 §2.2; Clean is the data key neat), drawn in code along the whole edge so a long panel wobbles like a short one, three seeds so neighbours differ. Neat: 0.5 px. Sketchy: 2.5 px, and the entry cards rest tilted 1.6-2.6 degrees. Doodle: 4.5 px. Premium draws no frame. Consent and system notices stay plain in every option.",
  style:"The Theme a new visitor starts on, every screen together, drawn with its style (1.1 › Themes). Premium: the theme as Unity has it. Playful: rounder type (Fredoka titles), text one step larger, a fine outline and hard shadows, its own warm colours. Its own Cobalt accent, Round corners and Solid glass are Playful's values of the rows below: with the scope bar on Playful, those rows edit them like any other value. More styles come as options of the same list.",
  roundness:"The corners of blocks, pictures, buttons and sheets: three radius sets (Sharp 4 / 8 / 12 / 16, Soft 6 / 12 / 20 / 30, Round 8 / 16 / 24 / 32).",
  density:"Inner paddings and gaps, and the card's side gutter. Compact moves each space one step down (4 / 8 / 12 / 16 / 24) and the gutter to 16; the touch targets stay 48 pt.",
  edges:"The edge of a control whose edge is its only outline: an answer, an option, a choice, the segmented control, a chip. Clear: the line colour, 3:1 or more on its ground (the design system's rule for edges). Quiet: the hairline, softer (the tonal fill still shows the shape). Dividers and panel rims keep the hairline either way.",
  shadows:"The depth under a raised part: a block card over the page, a pin, a popup. Off: everything flat. Standard: three recipes (floating, raised, overlay) on the elevation colours. Strong: the same, deeper. Dark panels have none in any set; a picture's text halo and a chosen ring stay.",
  focus:"The ring round a button, a field or a row that the keyboard or a switch control has reached (a tap shows none). Accent: the look's accent colour, 3:1 and more on every ground. Halo: the cue's halo ring, the accent at the cue's tint (60 %), softer. Unity: a 2 pt outline element on the focused control.",
  motion:"The author's level for this style and mode; a visitor never picks it (the developer, 2026-12-01). Follow: the visitor's Reduce motion decides. Calm: no loop the visitor did not start (a picture's slow zoom and pan, the pulses, the floating pins, the mascot's idle, a video's loop, a 3D model's spin); the transitions stay. Reduced: nothing travels for any visitor (no reveals, no parallax, no loops; a transition fades or cuts, the row below). Whatever is picked here, every visitor keeps Reduce motion in Settings › Sound and motion: Phone (the default) follows the phone's own accessibility setting (iOS Reduce Motion, Android Remove animations), On makes everything still for them; it only ever adds stillness to this level, never motion."};
/* the theme's fixed values the Global Styles approvals added (merge plan call 24): read only (a fixed value, not an option: it changes
   in the table, core/theme.js), each with what it is for and its value now in the bar's profile */
var APP_TOKEN_ROWS={"--ts-card-gutter":["Card gutter","The card's side margin: blocks, pages and a full-bleed picture's pull. 20 pt; Compact (the Density row above) takes it to 16. A card metric (CardTokens.uss), not a space step."],
  "--ts-shadow-ring":["Chosen ring","A halo ring around a chosen or found part (a placed model, you on the wall): the chosen border's width (2 pt) in the accent's ring tint, or white over a picture. It stays when Shadows is Off."],
  "--ts-shadow-text":["Text halo","Words on a picture (the hero, a band over a photo): one soft halo in --ts-text-halo, so they read on any photo. It stays when Shadows is Off."],
  "--ts-tint-faint":["Tint: faint","A section colour or the accent at 7 %: a block's ground (a flip card's face, a family callout)."],
  "--ts-tint-wash":["Tint: wash","At 14 %: a chosen option, a result, the dialogue's own bubble."],
  "--ts-tint-ring":["Tint: ring","At 30 %: a halo, a timeline's line, a step's link."],
  "--ts-tint-cue":["Tint: cue","At 60 %: a cue that has to catch the eye (the Navigation Bar's ring); call 25 G16."],
  "--ts-duration-pulse":["Pulse","A pulse, a shine, an Animation element's draw: 1.8 s a cycle. A loop: still under Calm and Reduced."],
  "--ts-duration-drift":["Drift","A picture's slow pan or zoom: 26 s each way. A loop: still under Calm and Reduced."],
  "--ts-duration-long":["Long","A one-shot that leads the eye to a place: the guide's glint on a found point, the mascot's walk to it, the demo finger's tap (its drag one and a half). 1.1 s; under Reduce Motion a 0.2 s fade, with Cuts at once. Call 26."],
  "--ts-ease-in-out":["Ease in and out","A turn that starts and ends at rest (the flip card), a loop's swing: Unity's ease-in-out-cubic."],
  "--ts-balloon-bead":["Tour balloon: Bead","The tour balloon's smallest size in a tour on the wall (call 106): a disc with Azu or the step's icon inside its progress ring, 48 pt on the screen at any distance; a tap goes up one size."],
  "--ts-balloon-caption":["Tour balloon: Caption","The balloon's Caption and Panel width: two lines of words at most and the place's picture, 260 pt."],
  "--ts-balloon-panel":["Tour balloon: Panel","The balloon's Panel (the step's block in its compact form) at most 60 % of the screen's height."],
  "--ts-balloon-string":["Tour balloon: string","The string from the place to the balloon at rest, 2 pt; stretched toward the leash it thins to under half, slack it sags."],
  "--ts-duration-spring":["Tour balloon: spring","The time the balloon's spring settles in as it follows the phone along the wall: 0.35 s, no wobble (Fun one soft overshoot); under Reduce Motion it fades to its new place."],
  "--ts-on-scrim-3":["Muted words on dark","The always-dark viewer's and player's third step (a credit, a counter): #BDB6AA in both modes, 9.8:1 on the player's black."]};
/* the developer-only free colours: the table's own values a developer may try (the mode the phone shows), with the ground each is read on */
/* [token, label, the other colour of its pair, the bar, true when the token is the ground] */
var APP_FREE=[["--ts-ink","Ink (body text)","--ts-sheet-open",7],["--ts-ink-2","Secondary ink","--ts-sheet-open",7],["--ts-sheet-open","The card's ground","--ts-ink",7,true],
  ["--ts-surface","A block's surface","--ts-ink",7,true],["--ts-surface-2","Chips and wells","--ts-ink",7,true]];


// One knob's row: its options as a segmented control, the cell of the scope bar's style and mode (a style's own option is its cells')
function appKnobRow(k,label){var opts=themeOptions(k);
  var ctrl=pseg("D.app.theme."+k,opts.map(function(o){return o.option}),opts.map(function(o){return APP_OPT_LABEL[o.option]||o.option}));
  return(opts.some(function(o){return o.proposed})?prow:row)(label,ctrl,APP_KNOB_HELP[k])}
// The accent's swatches (a closed list): each option's light and dark accent, drawn from the table
function appAccentRow(){
  var sw=function(o,mode){var t=(themeModeSet(o,mode).colours||[]).filter(function(x){return x.name==="--ts-accent"})[0];return '<i style="background:'+themeCss(t.value,"colours")+'"></i>'};
  var h=swatchRow("@D.app.theme.accent",themeOptions("accent").map(function(o){return{v:o.option,label:APP_OPT_LABEL[o.option]||o.option,swatches:sw(o,"light")+sw(o,"dark"),tip:"Light and dark",proposed:o.proposed}}),pvBar("D.app.theme.accent"));
  return row("Accent",h,"The one accent colour of the app: links, the focal action, the Open Row, the active chip. A closed list (the theme's accent knob), each measured in light and dark: text 7:1 on every ground, its own words 7:1 on it.")}
/* ----- the wall's own theme (Places › 3.1 The wall › Theme, EDITOR_INDEX D23): "This wall uses the app's default", and each pick the
   wall declares over it, one slot at a time (Overridden · Reset). A pick the wall has not set follows App › 1.2 as it changes. The
   options are the app's other values: an override equal to the default declares nothing ----- */
var WALL_THEME_ROWS=[["mode","Default mode"],["theme","Theme"],["accent","Accent"],["roundness","Roundness"],["density","Density"],["edges","Control edges"],["shadows","Shadows"],["motion","Motion level"]];
function wallThemeOpts(k){return k==="mode"?["light","follow","dark"]:k==="theme"?Object.keys(D.app.themes):themeOptions(k).map(function(o){return o.option})}
function wallThemeLabel(k,v){return k==="mode"?{light:"Light",follow:"Phone",dark:"Dark"}[v]||v:APP_OPT_LABEL[v]||v}
// One pick's row: As the app (its value now) or one of the app's other values; its reset when the wall has its own; its "varies" when
// the wall's own cells differ by Style · Mode (its control is the module's, not a path's: the row passes kVaries itself)
function wallThemeRow(k,label){var app=pv("D.app.theme."+k),own=D.wall.theme[k]===undefined?undefined:pv("D.wall.theme."+k),vals=[""].concat(wallThemeOpts(k).filter(function(v){return v!==app})),
    labels=["As the app ("+wallThemeLabel(k,app)+")"].concat(vals.slice(1).map(function(v){return wallThemeLabel(k,v)})),
    mark=own!==undefined?' <span class="sct own" data-set="wallTheme.'+k+'" data-v="" role="button" tabindex="0" title="This wall has its own '+esc(label)+': Reset follows the app again">Overridden · Reset</span>':"";
  var ctrl=seg("wallTheme."+k,vals,labels,own===undefined?"":own)+mark;
  return row(label,ctrl,"The wall's own "+label.toLowerCase()+" over the app's default (App › 1.2 Styles). As the app: this wall follows the app's value, and any change of it there.",false,kVaries("D.wall.theme."+k,ctrl))}
function wallThemeRows(){var n=Object.keys(D.wall.theme).length;
  return note(n?"This wall overrides "+n+" of the app's theme picks; every other pick follows App › 1.2 Styles.":"This wall uses the app's default theme ("+esc(wallThemeLabel("theme",D.app.theme.theme))+", "+esc(wallThemeLabel("mode",D.app.theme.mode))+"): App › 1.2 Styles. A pick set here is this wall's own.")+
    WALL_THEME_ROWS.map(function(r){return wallThemeRow(r[0],r[1])}).join("")}
edPart("wall:theme",function(){return fo("wall:theme",'Theme <span class="sub">· the app\'s default, or this wall\'s own pick, one at a time</span>',null,wallThemeRows,2)});
on("setOpt.answer",function(key,v){var m=/^wallTheme\.(\w+)$/.exec(key);if(!m)return;var was=profileDefaults();if(v==="")delete D.wall.theme[m[1]];else scopeSet("D.wall.theme."+m[1],v,{at:scopeBarAt()});
  /* the wall's own style or mode is where its visitors start: a preview on the old start moves onto the new one */
  var now=profileDefaults(),ch=SCOPE_DIMS.filter(function(k){return was[k]!==now[k]&&P.profile[k]===was[k]});if(ch.length){ch.forEach(function(k){P.profile[k]=now[k]});emit("profileChanged","defaults")}
  renderAll(true);show("main");return true});
/* each wall row's demo: the same part its app row shows */
rowDemos(function(key){var m=/^wallTheme\.(\w+)$/.exec(key);if(m)return rowDemoOf("D.app.theme."+m[1])});
/* the free colours save into the look and the mode of the profile bar (W's scope): Premium's are the theme's own; another look keeps
   only what differs from Premium (a knob option's mode set), marked bold with a blue bar and ↺ */
function appFreeScope(){var r=profileNow(),o=r.style==="glass"?null:themeStyle(r.style);return{look:r.style,mode:r.mode,opt:o,set:o?themeModeSet(o,r.mode):themeModeSet(D.theme,r.mode)}}
function appFreeOwn(sc,name){return!!sc.opt&&(sc.set.colours||[]).some(function(x){return x.name===name})}
// A free colour's contrast badge: its ratio on its ground, both read in the bar's look and mode, composed in linear light
function appBadge(f,v){var t=themeResolve(themeMode(),themePicks()),me=themeRgba(v||t[f[0]]),other=themeRgba(t[f[2]]),r=f[4]?themeContrast(other,me):themeContrast(me,other);
  return contrastBadge('data-tsbadge="'+f[0]+'"',r,f[3])}
// The free colours' rows (developer-only)
function appFreeRows(){var sc=appFreeScope(),t=themeResolve(sc.mode,themePicks()),where=(APP_OPT_LABEL[sc.look]||sc.look)+" · "+sc.mode;
  return note("The self-test (Lab only): every value of every Editor control on every tab, every text, demo field and term, each must change the phone or be classed behaviour; its results open over the page.")+
    '<div class="edtools"><button class="ubtn" type="button" data-runtest="1">Run the self-test</button></div>'+note("Developer-only: the table's own values in "+esc(where)+" (the profile bar's look and mode), to try a colour. The app never offers a free colour (a wall picks the accent from its list), and the token test fails on any value that is not Unity's (or the developer's approved deviations).")+
    APP_FREE.map(function(f){var c=themeRgba(t[f[0]]),hex="#"+c.slice(0,3).map(function(n){return("0"+n.toString(16)).slice(-2)}).join("").toUpperCase();
      return row(f[1],'<div class="tscol">'+kColour('data-tscol="'+f[0]+'"',hex,f[1])+' '+appBadge(f)+'</div>',
        (f[4]?"Under "+f[2].replace("--ts-",""):"On "+f[2].replace("--ts-",""))+", in "+sc.mode+" mode: "+f[3]+":1 or more, measured in linear light as Unity renders.",false,
        lookMark(where,appFreeOwn(sc,f[0]),'data-tsreset="'+f[0]+'"'))}).join("")}
/* ----- Profiles (THEME_MAP.md §3): the audiences and the times, defined once; a visitor picks one of each (core/profile.js) ----- */
/* an audience changes only content (call 37 a): its row here is the mascot's liveliness, never a design value (how much Azu speaks is
   Guide › 7.4 › Overall › Talkativeness, by Audience × Visit length with the scope bar) */
function appAudienceTable(){var cell=function(a,f,opts){return psel("D.app.audiences."+a+"."+f,opts)};
  var rows=[["Age band",function(a){return '<span class="ro">'+(a==="fun"?"7-11":"12+")+'</span>'},"Derived, never set: Fun is 7-11, Expert 12+."],
    ["The mascot",function(a){return cell(a,"mascotLife",[["","The guide's"],["lively","Lively"],["calm","Calm"]])},"The mascot's liveliness for this audience; the guide's own (Guide › the mascot › Liveliness) when empty."],
    /* its traits (round L2c): what behaviour reads instead of the audience's name, content only */
    ["Play first",function(a){return pseg("D.app.audiences."+a+".traits.playFirst",["true","false"],["Yes","No"])},"Trait: the games and play offers before the tours (Explore's order starts so for it; the wall's play: Under the river, the pairs). Content, never a look."],
    ["Time in plain words",function(a){return pseg("D.app.audiences."+a+".traits.plainTime",["true","false"],["Yes","No"])},"Trait: the city through time told plainly: no eras on the band, a stop's own plain name (its Fun name), the day's hours by name."],
    ["Distances",function(a){return pseg("D.app.audiences."+a+".traits.distance",["metres","steps"],["Metres","Steps"])},"Trait: how far a place is, in metres or in steps."],
    ["Rewards",function(a){return pseg("D.app.audiences."+a+".traits.rewards",["score","stamps"],["A score","Stamps"])},"Trait: the end of a visit counts a score (Places seen n of m) or stamps."]];
  rows=pipe("appAudienceRows",rows);
  /* one foldout per audience (call 75 d, edit in place): its line names it, its age band and whether it is the default; opened, its rows */
  return PROFILE_AUDIENCES.map(function(a){return fo("aud:"+a,'<b>'+esc(AUDN[a])+'</b> <span class="uses">· '+(a==="fun"?"7-11":"12+")+'</span>'+(a===D.app.defaultAudience?' <span class="sub">· the default</span>':""),null,function(){
    return rows.map(function(r){return row(r[0],r[1](a),r[2])}).join("")},3)}).join("")}
/* the Depth levels, in order (round P10.7t, calls 143, 147 a; study _4.6.1 §6.2, §6.9): references, never targets. What each tells is the
   items' importance (Quick 1-3, Normal 1-6, Deep all: DEPTH_LEVELS, code tokens shown passively), its time the real sum (6.1 shows them);
   the visitor sets the time. The start's Depth also sets the experience: each level's places (up to a hierarchy rank, Marker Config ›
   2.2's Priority) and, for every level, what is prepared beyond it (D.app.depth: the next hierarchy level(s) of places shown, the next
   importances one tap away on the card). One foldout each, its line its name and its real time */
var LENGTH_NAMES={quick:"Quick",classic:"Normal",deep:"Deep"};
/* the traits (round L2c) change what behaviour reads (the order, the words, the play), not a drawing: behaviour for the self-test */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.app\\.(audiences|times)\\.\\w+\\.traits\\.(asides|scenes|distance|plainTime|playFirst|rewards)$|D\\.app\\.times\\.\\w+\\.places$|"));
function appTimeTable(){var mins=vtLevelMins();return PROFILE_LENGTHS.map(function(k){var d=depthOf(k);return fo("len:"+k,'<b>'+LENGTH_NAMES[k]+'</b> <span class="uses">· importance 1-'+DEPTH_LEVELS[k]+' · the wall tour about '+mins[k]+' min</span>'+(k===D.app.defaultLength?' <span class="sub">· the default</span>':""),null,function(){
    return rowRo("Tells","importance 1-"+DEPTH_LEVELS[k]+(k==="deep"?" (everything)":"")+" · its cards keep 1-"+d.imp+" (the next one tap away)","Code tokens (round P10.7t): "+PROFILE_LENGTHS.map(function(x){return LENGTH_NAMES[x]+": importance 1-"+DEPTH_LEVELS[x]}).join(" · ")+". The visitor sets the time; nothing is cut for them. Each block's importance is its dropdown (Places › the POI › Card, Guide script).")+
      row("Asides",pseg("D.app.times."+k+".traits.asides",["true","false"],["Told","None"]),"Trait: a story's callback at a link and its end's question, told at this Depth or not (Quick: none). Content, never a look.")+
      row("A wall scene plays on",pseg("D.app.times."+k+".traits.scenes",["wall","region"],["The whole wall","Its place's region"]),"Trait: where a scene of the wall plays at this Depth: the whole wall, or its place's region only (Quick's, as on a low-tier phone).")+
      row("Places",pslider("D.app.times."+k+".places",0,10,1),"The highest hierarchy rank its places go to (Marker Config › 2.2's Priority: 1 the hubs); 0 = every level. With what is prepared beyond (below), the places shown at this Depth: on the wall, in the search, the pointers and the lists. Now: "+(d.rankPrep>=LEVEL_RANK_NONE?"every level":"ranks 1-"+d.rankPrep)+".")},3)}).join("")+
    row("Prepared beyond · levels",pslider("D.app.depth.extraLevels",0,3,1),"How many more hierarchy levels of places than a Depth asks for are shown, so the visitor can still explore beyond it (call 147 a); they show as quieter markers with no name, the Depth's own places leading (call 153 d). Default +1.")+
    row("Prepared beyond · importance",pslider("D.app.depth.extraImp",0,4,1),"How many more importance numbers than a Depth tells a card keeps one tap away (More about this place, in place, in the author's order); each further tap opens as many more, to the place's end (call 153 d). Default +2: a Quick card shows 1-3, its first More opens 4-5, the next 6-7.")}
/* ----- The visitor's defaults (merge P3.5b2a, call 33 e; EDITOR_INDEX 1.1): each dimension's option the phone starts on, one row each,
   marked on the scope bar. A default stores nothing special (a plain value, no base): the style and the mode are the app's theme picks
   (D.app.theme.theme / .mode; a wall may start on its own, Places › 3.1), the language the wall's Opens in (D.wall.langs.opensIn), the
   audience and the visit length D.app.defaultAudience / .defaultLength. A change moves the preview onto the new default (the bar with
   it), so the phone shows what a new visitor sees ----- */
var APP_DEFAULT_ROWS=[["theme","D.app.theme.theme"],["mode","D.app.theme.mode"],["lang","D.wall.langs.opensIn"],["audience","D.app.defaultAudience"],["length","D.app.defaultLength"]];
function appDefaultRows(){var L=D.wall.langs||{},fb=(L.list||[]).filter(function(l){return l.code===L.fallback})[0];
  return note("What a new visitor's phone starts on, one option per dimension, each on its own; the scope bar marks each (its dot). The Theme and the mode a visitor starts on are its first two rows. The Editor edits on any option: an edit lands in the cell of the bar's options.")+
    row("Theme a visitor starts on",pseg("D.app.theme.theme",Object.keys(D.app.themes),Object.keys(D.app.themes).map(function(k){return APP_OPT_LABEL[k]||k})),APP_KNOB_HELP.style+" The visitor's own pick wins over it (Settings, the scope bar). Every audience starts on it. A wall may start on its own (Places › 3.1 Theme).")+
    row("Mode a visitor starts on",pseg("D.app.theme.mode",["follow","light","dark"],["Phone","Light","Dark"]),"Light or dark until the visitor picks one in Settings (their pick wins on their phone). Phone by default: the phone's own light or dark appearance, as the visitor set it. Light or Dark: always that mode. A wall may start on its own (Places › 3.1 Theme).")+
    row("Language",pseg("D.wall.langs.opensIn",["phone","fallback"],["Phone",fb?fb.name||fb.code:"The fallback"]),"The language of a first open, before the visitor picks one in Settings (their pick wins after that). Phone: the phone's language when the wall has it (its exact locale or its code; Languages & Terms › Same language, another region), else the wall's fallback. The fallback: always the wall's fallback language (Languages & Terms). The Lab's phone: the preview bar's Phone language (This computer's by default).")+
    row("Audience",pseg("D.app.defaultAudience",PROFILE_AUDIENCES,PROFILE_AUDIENCES.map(function(a){return AUDN[a]})),"Who a new visitor is until they answer Who's exploring? (or skip it). The audience changes neither the style nor the Depth: each starts on its own default.")+
    row("Depth",pseg("D.app.defaultLength",PROFILE_LENGTHS,["Quick","Normal","Deep"]),"How long a new visitor's visit is until they pick one (Settings › How long do you have?), whatever their audience.")}
/* a default's row writes its value, then the preview moves onto the new default (the bar with it); one Undo step (the Editor's write point) */
on("setOpt.answer",function(key,v){var r=APP_DEFAULT_ROWS.filter(function(x){return key==="@"+x[1]})[0];if(!r)return;scopeSet(r[1],pval(v));
  P.profile[r[0]]=profileDefaults()[r[0]];emit("profileChanged","defaults");renderAll(true);show("main");return true});
/* Undo or Redo of a default: a preview still on the old default moves onto the one put back */
on("undo.applied",function(kind,was){var o=profileDefaults(JSON.parse(was)),n=profileDefaults(),ch=SCOPE_DIMS.filter(function(k){return o[k]!==n[k]&&P.profile[k]===o[k]});
  if(!ch.length)return;ch.forEach(function(k){P.profile[k]=n[k]});emit("profileChanged","defaults");renderAll(true)});
/* the default audience shows what an audience changes, content (call 37 a): a story paragraph with each audience's own words */
/* the Depth's Prepared beyond (round P10.7t): the quieter markers beyond a Depth on the Lisbon wall; a card's More about this place */
rowDemos({"D.app.depth.extraLevels":{wall:true,wait:0,act:function(){if(LAB.wall!=="lisbon")setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false)},ring:"#world"},"D.app.depth.extraImp":{stop:"full",wait:0,ring:".hero"}});
rowDemos({"D.app.defaultAudience":{view:"story",stop:"full",wait:0,scroll:'[data-ref="r:r2"]',ring:'[data-ref="r:r2"]'},"D.app.defaultLength":{stop:"half",wait:0,act:function(){setOverlay("settings",true);renderPhone(true)},ring:".vset .vlength|.vset"}});
function appProfiles(){var r=profileNow();
  return note("Who is visiting and for how long: the visitor picks one audience and one Depth (Who's exploring?, Settings, the scope bar above); each is defined once here. An audience changes only the content (the words, what shows, the mascot, the guidance), never the design. Now: "+esc(AUDN[r.audience])+" ("+r.ageBand+"), "+esc(scopeOptName("length",r.length))+", "+esc(scopeOptName("theme",r.theme))+".")+
    fo("ap:themes",'Themes <span class="sub">· '+Object.keys(D.app.themes).map(function(k){return esc(scopeOptName("theme",k))+" → "+esc((themeStyle(D.app.themes[k])||{}).name||D.app.themes[k])}).join(", ")+'</span>',null,appThemesRows,2)+
    fo("ap:defaults",'The visitor\'s defaults <span class="sub">· the option of each dimension the phone starts on</span>',null,appDefaultRows,2)+
    fo("s8look",'Audience <span class="sub">· Expert, Fun: what each changes in the content (never the design)</span>',null,appAudienceTable(),2)+
    fo("ap:time",'Depth <span class="sub">· Quick, Normal, Deep: how much of each place is told</span>',null,appTimeTable(),2)+
    pipe("appProfiles.html","")}
// The tab (V7a: 1.1 Profiles with the Themes; 1.2 Styles: the style's Tokens, Elements, Components, Panels, Effect defaults; Materials;
// Effects; Lab tools). Each section's foldouts are placed on their node by editor/tree.js's ED_PLAN
function edApp(){var h="",grp=function(t,s){return'<div class="sub2 gth">'+t+(s?' <span class="sub">· '+s+'</span>':"")+'</div>'};
  h+=fo("ap:prof","Profiles",["new","NEW"],appProfiles,1);
  h+=fo("ap:look",'Tokens <span class="sub">· the style\'s values, light and dark: palette, shape, space, lines, depth, type, glass, accessibility</span>',["new","NEW"],function(){
    return grp("Style essentials","the style\'s main choices together: each row edits the cell it always had (the knobs, the glass, Materials › Balloon)")+appEssentials()+
      grp("Shape")+appKnobRow("motif","Shape motif")+
      grp("Space")+appKnobRow("density","Density")+
      grp("Lines")+appKnobRow("edges","Control edges")+
      grp("Depth and shadow")+appKnobRow("shadows","Shadows")+appKnobRow("depth","World depth")+
      grp("Type")+appKnobRow("voice","Type voice")+
      /* round L1c (the developer: the wall may be outdoors): Bright light, world/bright-light.js; V7f moves it to 1.4 AR screen and camera */
      grp("Bright light","in sun the glass and the chips turn near solid")+
      row("Bright light",pseg("D.app.brightLight.mode",["auto","off"],["Auto","Off"]),"Outdoors in sun the camera's picture washes the glass out. Auto (the default): past the threshold below (the camera frame's mean brightness: Unity's AR Foundation light estimation) the glass and the chips turn near solid and the wall labels' shadow stronger, in every style. Off: the style's own glass always.")+
      row("Bright light from",pslider("D.app.brightLight.threshold",0.5,1,0.05),"The camera frame's mean brightness (0-1) at which Bright light turns on: 0.8 by default, a sunlit wall of pale tiles. Try it with Ask Azu's console › Camera light.",true)},1);
  h+=fo("ap:fxdef",'Effect defaults <span class="sub">· the effect each role plays in this style unless a part picks its own: 9 motions, 3 sounds, 2 haptics</span>',["new","NEW"],fxDefaultRows,1);
  h+=fo("ap:motion",'Effects <span class="sub">· the shared library: motion, sound and haptic presets, each style\'s defaults from it</span>',["new","NEW"],fxLibraryRows,1);
  h+=fo("ap:tpl",'Page templates <span class="sub">· six skeletons: their zones and effects; a page picks one</span>',["new","NEW"],tplRows,1);
  h+=fo("ap:fonts",'Fonts <span class="sub">· the faces of the UI and the marker labels: one library (Unity\'s FontKeyLibrary)</span>',["new","NEW"],appFonts,1);
  h+=fo("ap:type",'Type <span class="sub">· the text steps and the type roles</span>',null,appTypeRows,1);
  h+=fo("ap:frames",'Shapes and frames <span class="sub">· the content motif, the drawn frame and its tail</span>',null,appShapeRows,1);
  h+=fo("ap:mat",'Materials <span class="sub">· '+MATERIALS.map(function(m){return m.name}).join(", ")+'</span>',["new","NEW"],appMaterials,1);
  h+=fo("ap:icons",'UI icons <span class="sub">· the one line set on the 24 grid, drawn by uiIcon()</span>',["new","NEW"],appIcons,1);
  h+=fo("ap:comp",'Components <span class="sub">· the UI parts every screen and the card share (the panels: 1.2.7)</span>',["new","NEW"],function(){return appComponents(false)},1);
  h+=fo("ap:panels",'Panels <span class="sub">· '+APP_PANELS.map(function(id){return COMPONENTS[id].name}).join(", ")+'</span>',["new","NEW"],function(){return appComponents(true)},1);
  h+=fo("ap:set",'Settings shows <span class="sub">· its areas in order, and what the visitor may change, each switched in its own element</span>',["new","NEW"],appSettingsRows,1);
  h+=fo("ap:tok",'Token table <span class="sub">· developer rows: every token by family (the palettes first), its value in the four looks</span>',null,appTokens,1);
  h+=fo("ap:adds",'Additions for the ThemeAsset <span class="sub">· every value Unity does not hold yet, and its approval</span>',["new","NEW"],appAdditions,1);
  h+=fo("ap:free",'Free colours <span class="sub">· the table\'s values in the bar\'s style and mode, with their contrast</span>',LAB_ONLY,appFreeRows,1);
  return h}
/* ----- 1.2 Styles' tabs (V7a, editor/plan.js edTabsHtml): a tab per style (the scope bar's Theme using it: a pick moves the bar), + New
   style (V7b), then Materials and Effects; inside a style, Light ‖ Dark is the scope bar's Mode. A style no Theme uses opens read only ----- */
ui.stylesPane="style";ui.stylesTab="";
// The Theme that uses a style, "" when none
function appThemeUsing(style){return Object.keys(D.app.themes).filter(function(k){return D.app.themes[k]===style})[0]||""}
// The style the Styles node shows: a tab picked for a style no Theme uses, else the bar's Theme's style
function appStyleShown(){return ui.stylesTab&&!appThemeUsing(ui.stylesTab)&&themeStyle(ui.stylesTab)?ui.stylesTab:profileDims(scopeBarProfile()).theme&&themeStyleOf(profileDims(scopeBarProfile()).theme)}
edList("app:styles",function(){var cur=appStyleShown(),pane=ui.stylesPane,s=themeStyle(cur),used=appThemeUsing(cur),mode=profileDims(scopeBarProfile()).mode;
  return{pane:pane,
    tabs:[themeStyles().map(function(o){var th=appThemeUsing(o.key);return{id:"style:"+o.key,label:o.name,on:pane==="style"&&o.key===cur,tip:th?"Used by the "+scopeOptName("theme",th)+" Theme: its tab moves the scope bar to it":"No Theme uses it: read only"}}).concat([{id:"style:new",label:"+ New style",tip:"A new style, a copy of one you pick: its name, its palette, its own options"}]),
      [{id:"pane:materials",label:"Materials",on:pane==="materials"},{id:"pane:effects",label:"Effects",on:pane==="effects"},{id:"pane:templates",label:"Templates",on:pane==="templates"}]],
    ro:pane==="style"&&!used,roHtml:pane==="style"&&!used&&s?appStyleOwnRows(s):"",
    head:'<div class="edtabs__mode"><span class="ap-seeing" data-seeing="1">Showing: '+esc((themeStyle(profileNow().style)||{}).name||profileNow().style)+" · "+(profileNow().mode==="dark"?"Dark":"Light")+'</span>'+segOf(["light","dark"].map(function(m){return{attrs:'data-edmode="'+m+'"',label:m==="light"?"Light":"Dark",on:mode===m}}),"pseg")+
      (pane!=="style"?"":'<span class="sub">'+(used?esc(s.name)+" as the "+esc(scopeOptName("theme",used))+" Theme draws it: each row edits the cell of that Theme and this mode":"No Theme uses "+esc(s?s.name:cur)+": pick it in 1.1 Profiles › Themes to edit and preview it")+'</span>')+'</div>'}});
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("#ed [data-edtab],#ed [data-edmode]");if(!b||b.disabled)return;
  if(b.dataset.edmode){scopeHoldBack();setProfile("mode",b.dataset.edmode,"bar");modeInPlace();renderEditorLater();return}
  var q=b.dataset.edtab.split(":");if(q[0]==="pane"){ui.stylesPane=q[1];renderEditor();return}
  if(q[1]==="new"){appNewStyleOpen();return}
  ui.stylesPane="style";ui.stylesTab=q[1];var th=appThemeUsing(q[1]);if(th&&th!==profileDims(scopeBarProfile()).theme){scopeHoldBack();setProfile("theme",th,"bar");renderAll(true)}else renderEditor()});
/* a style's palette as a grid of swatches: each named colour a tile (its swatch, its name without --ts-pal-<style>-, its value) */
function appPalGrid(s){var pre="--ts-pal-"+s.key+"-";return'<div class="appal">'+(s.palette||[]).map(function(x){var v=String(x.value),c=themeRgba(v),n=x.name.indexOf(pre)===0?x.name.slice(pre.length):x.name;
  return'<span class="appal__c" title="'+esc(x.name)+'"><i style="background:'+(c?themeCss(v,"colours"):"transparent")+'"></i><small>'+esc(n)+'</small><code>'+esc(v)+'</code></span>'}).join("")+'</div>'}
/* ----- V7b: a style no Theme uses, read only: its own values (its own option of each knob, its palette, its tokens per mode), never the
   bar's Theme's ----- */
function appStyleOwnRows(s){var sw=function(L){return'<div class="apmat">'+(L||[]).map(function(x){return'<span><code>'+esc(x.name)+'</code> '+appAddVal(String(x.value))+'</span>'}).join("")+'</div>'},
    lab={};WALL_THEME_ROWS.forEach(function(r){lab[r[0]]=r[1]});
  return'<div class="edstyle-own" data-style-own="'+esc(s.key)+'">'+row("Its own options",'<div class="apmat">'+Object.keys(s.own||{}).map(function(k){return'<span>'+esc(lab[k]||(k.charAt(0).toUpperCase()+k.slice(1)))+': <b>'+esc(APP_OPT_LABEL[s.own[k]]||s.own[k])+'</b></span>'}).join("")+'</div>',"What an empty cell of a Theme using it shows: its own option of each knob.")+
    row("Its palette",appPalGrid(s),"Its named colours (--ts-pal-"+s.key+"-*): what its roles point to.")+
    ["colours","lengths","numbers","easings"].filter(function(f){return s.shared&&s.shared[f]&&s.shared[f].length}).map(function(f){return row("Shared · "+f,sw(s.shared[f]),"Its values in both modes.")}).join("")+
    (s.modes||[]).map(function(m){var L=[].concat.apply([],Object.keys(m.tokens||{}).map(function(f){return m.tokens[f]}));return row((m.key==="dark"?"Dark":"Light")+" · its roles",L.length?sw(L):'<span class="ro">the base\'s (none of its own)</span>',"Its role tokens in this mode; none: the base theme's.")}).join("")+
    (s.base?rowRo("Copied from",themeStyle(s.base)?themeStyle(s.base).name:s.base,"A copy draws with its base's style rules until V7d moves them into tokens."):"")+'</div>'}
/* + New style (V7b): a copy of a style you pick, its name yours; its palette copied under its own names (--ts-pal-<key>-*, its roles
   pointing to them), its own options and tokens copied, its base the style it came from. Read only until a Theme picks it (1.1 Themes) */
function appNewStyleOpen(){ui.ns={name:"",from:appStyleShown()||"glass",err:""};
  kPopup({id:"newstyle",title:"A new style",message:"A copy of the style you pick; nothing else changes until a Theme picks it in 1.1 Profiles › Themes.",fields:appNewStyleFields,
    buttons:[{label:"Create style",act:"create",kind:"main",def:true,ok:appNewStyleValid},{label:"Cancel",act:"cancel"}],on:appNewStyleAct})}
function appNewStyleFields(){var N=ui.ns;return row("Name",kField('data-ns="name" value="'+esc(N.name)+'" aria-label="The new style\'s name" placeholder="Tiles"'),"Its name in the catalogue and in 1.1's Theme picks.")+
  row("Copy of",kSelect('data-ns="from" aria-label="The style it copies"',themeStyles().map(function(s){return[s.key,s.name]}),N.from),"The style whose palette, own options and tokens it starts from.")+(N.err?note(esc(N.err),"warn"):"")}
function appStyleKey(name){var k=String(name).toLowerCase().replace(/[^a-z0-9]+/g,"")||"style",n=1,b=k;while(themeStyle(k))k=b+(++n);return k}
function appNewStyleValid(){var n=String(ui.ns.name||"").trim().toLowerCase();return!!n&&!themeStyles().some(function(s){return s.name.toLowerCase()===n})}
function appNewStyleAct(act){if(act!=="create"){ui.ns=null;return true}if(!appNewStyleValid()){ui.ns.err="Give it a name no style has.";return false}
  var u=edUndoOpen(false),s=appStyleCopy(ui.ns.from,String(ui.ns.name).trim());edUndoClose(u);ui.ns=null;ui.stylesPane="style";ui.stylesTab=s.key;applyTokens();renderAll(true);return true}
function appStyleCopy(from,name){var src=themeStyle(from),key=appStyleKey(name),pre="--ts-pal-"+from+"-",npre="--ts-pal-"+key+"-",o=JSON.parse(JSON.stringify(src));
  o.key=key;o.name=name;o.base=themeStyleRoot(from);delete o.note;o.proposed=true;o.palette=(o.palette||[]).map(function(p){return{name:p.name.split(pre).join(npre),value:p.value}});
  var r=JSON.parse(JSON.stringify({shared:o.shared||{},modes:o.modes||[]}).split('"'+pre).join('"'+npre));o.shared=r.shared;o.modes=r.modes;D.theme.styles.push(o);return o}
ed.addEventListener("input",function(e){var t=e.target;if(!ui.ns||!t.dataset||t.dataset.ns!=="name")return;ui.ns.name=t.value;ui.ns.err="";kPopupSync()},true);
ed.addEventListener("change",function(e){var t=e.target;if(!ui.ns||!t.dataset||t.dataset.ns!=="from")return;ui.ns.from=t.value},true);
/* ----- 1.1 › Themes (V7a): each Theme option picks one style (a dropdown of 1.2's styles); the phone redraws in it at once ----- */
function appThemesRows(){return note("The visitor picks a Theme (Premium or Playful: Settings, the first pages, the scope bar); each Theme draws with one style of 1.2 Styles, picked here. A design cell is the Theme's; an empty one shows its style's own value.")+
  Object.keys(D.app.themes).map(function(k){return row(scopeOptName("theme",k),psel("D.app.themes."+k,themeStyles().map(function(s){return[s.key,s.name]})),"The style the "+scopeOptName("theme",k)+" Theme draws with ("+(k==="premium"?"Glass":"Balloons")+" by default). Unity: the app config's Theme picks over ThemeAsset.styles (PROPOSED).")}).join("")}
/* another Theme's style changes only that Theme's phone: behaviour for the self-test's Premium phone (its demo shows it), exact key */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.app\\.themes\\.playful$|"));
rowDemos(function(key){var m=/^D\.app\.themes\.(\w+)$/.exec(key);if(m)return{stop:"half",wait:0,act:function(){P.profile.theme=m[1];emit("profileChanged","theme")},ring:".hero|.gsec"}});
/* ----- round V7c: 1.2.1 Tokens › Glass: the material the style wears over the camera and its opacity, a design cell per Theme and Mode (the
   Light ‖ Dark above picks the mode; the other mode's value beside it), with the readability floor's warning (a warning, never a block).
   A style that wears no glass (Balloons' sticker) shows the rows greyed with the reason ----- */
function appGlassPct(v){return Math.round(+v*100)+" %"}
function appGlassRows(){var st=appStyleShown(),s=themeStyle(st),mode=profileDims(scopeBarProfile()).mode,other=mode==="dark"?"light":"dark",g=themeGlassAt(st,mode),i=themeStyles().indexOf(s);
  if(!g)return rowRo("Glass material","none: its own ground","Greyed: "+(s?s.name:st)+" draws its own ground over the camera (its sticker), not a glass material; a style that wears Glass offers it.")+
    rowRo("Glass opacity","not offered","Greyed: no glass in "+(s?s.name:st)+" (its sticker's density is its own token).")+
    APP_GLASS_ROLES.map(function(r){return rowRo(r[1],"not offered","Greyed: no glass in "+(s?s.name:st)+" (its sticker is opaque).")}).join("");
  var go=themeGlassAt(st,other),fl=(ui.glassFloor||{})[st+"|"+mode],low=fl&&g.op<fl.floor-1e-9;
  return row("Glass material",psel("D.theme.styles."+i+".material",materialGlassKeys().map(function(k){return[k,materialOf(k).name]})),"The material its glass pieces wear over the camera (the bar, the top buttons, the labels, the chips, the Mini, the panels): Glass or a copy of it (1.2 Styles › Materials). Its volume, cloud and drift are the material's.")+
    row("Glass opacity · "+(mode==="dark"?"Dark":"Light"),pslider("D.app.theme.glassOpacity",0.5,1,0.01,true)+' <span class="sub" data-glass-other="'+other+'">'+(other==="dark"?"Dark":"Light")+": "+appGlassPct(go.op)+'</span>',
      "How much of the camera the glass hides, in linear light (Unity's alpha as is): one density for every glass piece. Light ‖ Dark above picks the mode it edits; "+appGlassPct(g.own)+" is the style's own. "+
      (fl?"Readability floor: "+appGlassPct(fl.floor)+", measured on the "+fl.wall+" wall (each letter: 95 % of its strokes at 4.5:1, none under 3:1).":"Its readability floor is measured when its ▸ opens the AR screen."))+
    (low?note('<span data-glass-warn="'+mode+'">Under the readability floor: on the '+esc(fl.wall)+" wall the words on the glass need "+appGlassPct(fl.floor)+" at least. A warning: the value is kept.</span>","warn"):"")+
    APP_GLASS_ROLES.map(function(r){var key="D.app.theme.glass"+r[0],go2=themeGlassRoleAt(st,other,r[0]);
      return row(r[1]+" · "+(mode==="dark"?"Dark":"Light"),pslider(key,0.5,1,0.01,true)+' <span class="sub">'+(other==="dark"?"Dark":"Light")+": "+appGlassPct(go2)+"</span>",r[2]+" Light ‖ Dark above picks the mode it edits; "+appGlassPct(themeGlassRoleOwn(st,mode,r[0]))+" is the style's own. One cell per Theme and Mode: editing it redraws every screen. Bright light turns it near solid.")}).join("")}
// round L-AT1 (ST-84/88/89): the glass roles beside Glass opacity: [key, row, what it covers]
var APP_GLASS_ROLES=[["Panel","Panel glass","The glass of the panels over the camera: the guide panel, the AR panel, dialogs, notices, the wall's panels."],["Sheet","Sheet glass","The glass of the sheets: the card at Half and Full, search, settings."],["Stack","Stacked sheet glass","The glass of a sheet over another sheet or panel (the guide options over the card, the stop sheet): near solid, so what lies behind never shows through its words."]];
/* + New material (V7c): a copy of a glass material, its options yours; read only until a style wears it (Tokens › Glass › Glass material) */
function appNewMatOpen(){ui.nm={name:"",from:"glass",err:""};
  kPopup({id:"newmat",title:"A new material",message:"A copy of the material you pick; no part wears it until a style picks it in Tokens › Glass.",fields:appNewMatFields,
    buttons:[{label:"Create material",act:"create",kind:"main",def:true,ok:appNewMatValid},{label:"Cancel",act:"cancel"}],on:appNewMatAct})}
function appNewMatFields(){var N=ui.nm;return row("Name",kField('data-nm="name" value="'+esc(N.name)+'" aria-label="The new material\'s name" placeholder="Frosted"'),"Its name in Materials and in a style's Glass material pick.")+
  row("Copy of",kSelect('data-nm="from" aria-label="The material it copies"',materialGlassKeys().map(function(k){return[k,materialOf(k).name]}),N.from),"The material whose options it starts from.")+(N.err?note(esc(N.err),"warn"):"")}
function appNewMatValid(){var n=String(ui.nm.name||"").trim().toLowerCase();return!!n&&!materialAll().some(function(m){return m.name.toLowerCase()===n})}
function appNewMatAct(act){if(act!=="create"){ui.nm=null;return true}if(!appNewMatValid()){ui.nm.err="Give it a name no material has.";return false}
  var u=edUndoOpen(false),k=materialCopy(ui.nm.from,String(ui.nm.name).trim());edUndoClose(u);ui.nm=null;ui.op["ap:mat:"+k]=true;renderAll(true);return true}
ed.addEventListener("input",function(e){var t=e.target;if(!ui.nm||!t.dataset||t.dataset.nm!=="name")return;ui.nm.name=t.value;ui.nm.err="";kPopupSync()},true);
ed.addEventListener("change",function(e){var t=e.target;if(!ui.nm||!t.dataset||t.dataset.nm!=="from")return;ui.nm.from=t.value},true);
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("#ed [data-matnew]");if(b){e.preventDefault();appNewMatOpen()}});
// A glass material's options (Volume, Cloud and its density, Cloud drift); read only while no style wears it
/* a material's options (V7d: drawn from its declaration, components/surfaces.js MATERIALS opts): a segment or a slider each, greyed with
   the reason while the option it hangs on is off; read only until a style wears the material */
function appMatOptRows(m){var o=materialOpts(m.key),decl=m.opts;if(!o||!decl)return"";var by=materialWornBy(m.key),p="D.app.materials."+m.key+".",
    lab=function(x){var v=o[x.key];return x.slider?appGlassPct(v):x.labels[x.values.indexOf(v)]||String(v)},of=function(k){return decl.filter(function(x){return x.key===k})[0]};
  if(!by.length)return rowRo("Worn by","no style yet","Read only until a style wears it"+(m.glass?" (1.2.1 Tokens › Glass › Glass material).":"."))+decl.map(function(x){return rowRo(x.label,lab(x),"")}).join("");
  return rowRo("Worn by",by.map(function(s){return s.name}).join(", "),"The styles whose pieces wear it.")+decl.map(function(x){var w=x.when&&of(x.when[0]);
    if(w&&o[w.key]!==x.when[1])return rowRo(x.label,lab(x),"Greyed: only with "+w.label+" "+w.labels[w.values.indexOf(x.when[1])]+".");
    return row(x.label,x.slider?pslider(p+x.key,x.slider[0],x.slider[1],x.slider[2],true):pseg(p+x.key,x.values,x.labels),x.help,!!x.when)+appMatWarn(m,x,o)}).join("")}
/* the cloud's thinnest density under the readability floor (V7c): a warning under its row, the value kept */
function appMatWarn(m,x,o){if(!m.glass||x.key!=="cloudLo"||o.cloud!=="on")return"";var fl=Object.keys(ui.glassFloor||{}).map(function(k){return ui.glassFloor[k].floor}).reduce(function(a,b){return Math.max(a,b)},0);
  return fl&&Math.min(+o.cloudLo,+o.cloudHi)<fl-1e-9?note('<span data-cloud-warn="1">The cloud\'s thinnest density is under the readability floor ('+appGlassPct(fl)+"). A warning: the value is kept.</span>","warn"):""}
/* the glass's opacity changes a colour token only (--ts-glass-over): the self-test's phone signature reads no computed colour, so it is classed
   behaviour for the self-test (exact key); test16b [floor] and [onetoken] prove its effect on the phone */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.app\\.theme\\.glass(Opacity|Panel|Sheet|Stack)$|"));
/* the Balloon material's options change the Balloons phone only (its frames' variables, its touches' classes): the self-test's phone is Premium,
   so they are classed behaviour (exact keys); test16d [touches] proves each one on the Playful phone by real clicks (Category dot: test16g [catdot]) */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.app\\.materials\\.balloon\\.(outline|tape|catdot|post|lineLo|lineHi|lineBreaks|volume)$|"));
rowDemos(function(key){if(key==="D.app.materials.balloon.outline")return{wait:0,act:function(){kitSpecOpen("a")},ring:".ts-btn"};
  if(key==="D.app.materials.balloon.tape")return{wall:true,wait:0,act:function(){cwDemo()},ring:".cw-b--front"};
  if(key==="D.app.materials.balloon.post")return{wall:true,wait:0,act:function(){kitSpecOpen("e")},ring:"#world"};
  if(key==="D.app.materials.balloon.catdot")return{wall:true,wait:0,act:function(){goScreen("main",{stop:"closed"});renderPhone(false)},ring:".mn-ptr|#world"}});
rowDemos(function(key){if(/^D\.app\.theme\.glass(Opacity|Panel|Sheet|Stack)$/.test(key)||/^D\.theme\.styles\.\d+\.material$/.test(key)||/^D\.app\.materials\./.test(key))return{wall:true,wait:0,act:function(){kitSpecOpen("e")},ring:".ar-panel|.cmini"}});
/* ----- round V7d: 1.2.1 Tokens › Balloon: the style's drawn pieces, its own values in the bar's mode (the line, the wobble, the lips, the
   hard shadow, the shine, the big corners: core/theme.js, Balloons) and the material's options (Materials › Balloon). A style that wears
   no Balloon (Glass) shows the rows greyed with the reason (the V7c pattern, mirrored) ----- */
function appBalloonRows(){var st=appStyleShown(),s=themeStyle(st),nm=s?s.name:st;
  if(themeStyleMaterial(st)!=="balloon")return rowRo("Drawn pieces","not worn","Greyed: "+nm+" draws its pieces in glass, not the Balloon material; a style that wears Balloon offers them.")+
    rowRo("Fun touches","not offered","Greyed: the tape and the sign post belong to the Balloon material.");
  var T=themeResolve(profileDims(scopeBarProfile()).mode,{style:st}),o=materialOpts("balloon")||{},v=function(n){return T[n]===undefined?"-":String(T[n])},
    lab=function(k){var d=materialOf("balloon").opts.filter(function(x){return x.key===k})[0];return d.labels[d.values.indexOf(o[k])]||o[k]};
  return rowRo("Line",v("--ts-outline-width")+" · "+v("--ts-outline")+" · wobble "+v("--ts-wobble")+" px","The drawn line round every piece: its width, its colour, its wobble (Line style above). Unity: baked in the 9-slice sprites.")+
    rowRo("Lip",v("--ts-lip-s")+" · "+v("--ts-lip-m")+" · "+v("--ts-lip-l")+" · "+v("--ts-shadow-hard"),"The lip straight under a piece (S, M, L) and the hard shadow's colour; a press sinks the face into it.")+
    rowRo("Shine",v("--ts-shine"),"The glossy bubble: a soft oval of this colour inside every piece's top-left corner (buttons, chips, tags, panels), in both modes.")+
    rowRo("Corners",v("--ts-radius-l")+" · "+v("--ts-radius-xl"),"The big round corners (Roundness above: Round).")+
    rowRo("Fill",v("--ts-app-glass")+" · "+v("--ts-panel"),"Solid and opaque: the pieces over the camera and the panels.")}
/* ----- V7d2: Style essentials, the top group of a style's Tokens (1.2.1): its main choices together, each drawn once here and editing the
   cell it always had: the opacity per mode (the Glass opacity, or Balloon's opaque), the line (Materials › Balloon › Outline, the same
   D.app.materials cell as 1.2.10), the corners (Roundness), the tilt (Line style), the accent, the seven role colours (Button colours),
   the volume and shine, the fun touches. Unity: the POI Editor's 1.2 Styles, the same ThemeAsset cells ----- */
var APP_ROLES=[["main","Main","--ts-accent","--ts-on-accent"],["story","Story","--ts-role-story","--ts-role-story-ink"],["save","Save","--ts-role-save","--ts-role-save-ink"],["media","Media","--ts-role-media","--ts-role-media-ink"],
  ["play","Play","--ts-role-play","--ts-role-play-ink"],["guide","Guide","--ts-role-guide","--ts-role-guide-ink"],["destructive","Destructive","--ts-role-destructive","--ts-role-destructive-ink"]];
// The seven role colours of a resolved style x mode as swatches, each with its ink's contrast
function appRoleSwatches(T){return'<span class="appal" data-roles="1">'+APP_ROLES.map(function(r){var f=T[r[2]]||(r[0]==="destructive"?T["--ts-danger"]:""),k=T[r[3]]||(r[0]==="destructive"?T["--ts-on-danger"]:""),a=themeRgba(f||""),b=themeRgba(k||"");
  return'<span class="appal__c" data-role="'+r[0]+'"><i style="background:'+(a?themeCss(f,"colours"):"transparent")+'"></i><small>'+r[1]+'</small><code>'+(a&&b?themeContrast(b,a).toFixed(1)+":1":"-")+'</code></span>'}).join("")+'</span>'}
function appEssentials(){var st=appStyleShown(),s=themeStyle(st),mode=profileDims(scopeBarProfile()).mode,T=themeResolve(mode,{style:st}),bal=themeStyleMaterial(st)==="balloon",m=materialOf("balloon"),o=materialOpts("balloon")||{},
    opt=function(k){return m.opts.filter(function(x){return x.key===k})[0]};
  return'<div class="ap-ess" data-essentials="'+esc(st)+'">'+
    (bal?rowRo("Opacity","opaque · Light and Dark","Balloon is solid: no piece shows the camera through it, in either mode (the camera is never read through a Balloons piece).")+
      row("Line",pseg("D.app.materials.balloon.outline",opt("outline").values,opt("outline").labels),opt("outline").help):appGlassRows())+
    appKnobRow("roundness","Corners")+appKnobRow("wobble","Line style")+
    rowRo("Tilt",(parseFloat(T["--ts-tilt"])||0)+"° on loose pieces","The Mini, the tags, the tablet on the wall and a dialog\'s panel rest tilted by about this much (Line style sets it); sheets and rows of buttons never tilt.")+
    appAccentRow()+appKnobRow("buttons","Role colours")+row("The seven roles",appRoleSwatches(T),"Main, Story, Save, Media, Play, Guide and Destructive in "+esc(s?s.name:st)+" · "+(mode==="dark"?"Dark":"Light")+", each with its words\' contrast (4.5:1 at least).")+
    (bal?appBalloonRows()+row(opt("tape").label,pseg("D.app.materials.balloon.tape",opt("tape").values,opt("tape").labels),opt("tape").help)+row(opt("catdot").label,pseg("D.app.materials.balloon.catdot",opt("catdot").values,opt("catdot").labels),opt("catdot").help)+row(opt("post").label,pseg("D.app.materials.balloon.post",opt("post").values,opt("post").labels),opt("post").help):"")+'</div>'}
/* ----- 1.2.10 Materials (components/surfaces.js MATERIALS): each one's tokens in the bar's style and mode, its class, its users, its Unity path ----- */
function appMaterials(){var t=themeResolve(themeMode(),themePicks());
  return note("Each material is defined once; a style, a component and a domain pick it by name and never redefine it. A new look of a ground is a new material here.")+
    '<p><button type="button" class="ubtn sm" data-matnew="1">+ New material</button></p>'+
    materialAll().map(function(m){return fo("ap:mat:"+m.key,esc(m.name)+' <span class="sub">· '+esc(m.uses)+'</span>',null,function(){
      return appMatOptRows(m)+rowRo("Class",m.cls||"(drawn by its users: On tap's bodies)","The class a part takes to wear it"+(m.parts?"; its parts: "+m.parts:"")+".")+
        row("Tokens",'<div class="apmat">'+m.tokens.map(function(n){var v=t[n];return'<span><code>'+esc(n)+'</code> '+(v!==undefined?appAddVal(String(v)):"-")+'</span>'}).join("")+'</div>',"Its tokens in the scope bar's Theme and mode (core/theme.js: per style and mode).")+
        appMatLooks(m)+rowRo("Unity",m.unity,"Its Unity path (V7 block 13).")},2)}).join("")}
/* ----- round L1c: App › 1.2.3 Elements: the text steps (core/profile.js TEXT_STEPS), the shapes (components/shapes.js: each motif and
   RoughFrame drawn here at a sample size), the surfaces (the Panel's grounds in the four looks), read only ----- */
function appTypeRows(){return rowRo("Text steps",Object.keys(TEXT_STEPS).map(function(k){return k.toUpperCase()+" "+TEXT_STEPS[k]}).join(" · ")+" · a "+THEME_TEXT_FLOOR+" pt floor","Every size on a token times the visitor's text step (Settings), never under the floor. Unity: the .ts-text-<step> classes.")+
  edRefRow("Type roles (title, eyebrow, body…): font, size step, weight",null,"1.2.4","ap:c:type")}
function appShapeRows(){var w=120,h=84,r=parseFloat(themeVar("--ts-radius-l"))||20,rise=parseFloat(themeVar("--ts-arch-rise"))||0.32,svg=function(d){return'<svg class="apshape" viewBox="-6 -6 '+(w+12)+' '+(h+12)+'" aria-hidden="true"><path d="'+d+'"/></svg>'};
  return row("Content motif",'<div class="apshapes">'+["arch","scallop","cartouche","soft"].map(function(m){return'<figure>'+svg(shapePath(w,h,m,rise,r))+'<figcaption>'+esc(APP_OPT_LABEL[m]||m)+'</figcaption></figure>'}).join("")+'</div>',"The shape of the story's own parts (1.2.1 Tokens › Shape motif): Arch, Scallop, Cartouche, Soft. Unity: TsMaskedImage (_Motif, _ArchRise).")+
    row("Drawn frame",'<div class="apshapes">'+[0,1,2].map(function(k){return'<figure>'+svg(shapeRough(0,0,w,h,24,k,2.5,k===2?{side:"b",pos:w*0.4,depth:12,half:10}:null))+'<figcaption>seed '+(k+1)+(k===2?" · its tail":"")+'</figcaption></figure>'}).join("")+'</div>',"Playful's hand-drawn frame (1.2.1 Tokens › Line style), drawn in code along the whole edge from three seeds; a bubble's tail in the same outline. Unity: RoughFrame (Painter2D).")}
/* a material a panel wears (Glass, Solid, Ink, Photo scrim): a panel of it in the four looks (V7b: the Grounds foldout folded into Materials) */
function appMatLooks(m){return["glass","solid","ink"].indexOf(m.key)<0?"":row("In the four looks",'<div class="apface">'+APP_LOOKS4.map(function(l){return'<span class="ts-app ts-theme-'+D.theme.key+' ts-mode-'+l[1]+' ts-style-'+l[0]+' apsurf">'+compHtml("panel",{kind:m.key,html:'<small>'+esc(themeStyle(l[0]).name+" · "+l[1])+'</small>'})+'</span>'}).join("")+'</div>',
    "The Panel's grounds in Premium and Playful, light and dark: glass (the app's, denser under Bright light), solid, ink (system notices). A picture lies under the immersive card's scrim (2.7). Unity: PanelView's USS classes.")}
/* ----- The look assets (EDITOR_INDEX 1.2): Fonts and UI icons ----- */
/* the faces: one library for the UI and the marker labels (core/theme.js's THEME_FONTS; Unity: FontKeyLibrary, _2.0); each face's role and its
   Unity key; the display face is the look's closed choice (Premium: the theme's own type, Playful: its look option's), the body face the
   same in every look; each Aa sample is drawn in that look and mode, in its role's font token (--ts-font-display, --ts-font-body) */
var APP_FACE_NAME={fraunces_semibold:"Fraunces SemiBold",atkinson_next_regular:"Atkinson Hyperlegible Next Regular",atkinson_next_medium:"Atkinson Hyperlegible Next Medium",
  atkinson_next_bold:"Atkinson Hyperlegible Next Bold",fredoka_semibold:"Fredoka SemiBold"};
var APP_FACE_DISPLAY=["fraunces_semibold","atkinson_next_bold","fredoka_semibold"];
var APP_LOOKS4=[["glass","light"],["glass","dark"],["balloons","light"],["balloons","dark"]];   /* [style, mode] */
// The path of a look's display face (Premium: the theme's base type; another look: its look option's own type)
function appFacePath(look){if(look==="glass")return"D.theme.type.displayFont";var i=-1;D.theme.styles.forEach(function(o,k){if(o.key===look)i=k});
  var o=D.theme.styles[i];if(o&&!o.type)o.type={};return"D.theme.styles."+i+".type.displayFont"}
// The display face a look draws (its own pick, else the theme's)
function appFaceOf(look){var o=themeStyle(look);return o&&o.type&&o.type.displayFont||D.theme.type.displayFont}
// One Aa sample: the look and mode's own root, the role's font token
function appAa(look,mode,role){return'<span class="ts-app ts-theme-'+D.theme.key+' ts-mode-'+mode+' ts-style-'+look+' apaa apaa--'+role+'" data-aa="'+look+'|'+mode+'|'+role+'">Aa</span>'}
/* Fonts (call 75 d, edit in place): each face row holds what it draws, next to its pick: the display face of each look (its closed
   choice, its Aa in light and dark, its Unity key and file), then the body face (the same in every look: its three weights, their keys,
   its Aa in the four looks). No separate role or face table: every face of the library is a choice of a row or the body's */
function appFaceKey(k){return'<code data-face="'+k+'">'+esc(k)+'</code> · '+esc(THEME_FONTS[k].file)+(THEME_FONTS[k].proposed?" (an addition)":"")}
function appFonts(){var disp=function(look,label,h){return row(label,pseg(appFacePath(look),APP_FACE_DISPLAY,APP_FACE_DISPLAY.map(function(k){return APP_FACE_NAME[k]}))+
      '<div class="apface">'+appAa(look,"light","display")+appAa(look,"dark","display")+'<small>'+appFaceKey(appFaceOf(look))+'</small></div>',h)},
    body=Object.keys(THEME_FONTS).filter(function(k){return/^atkinson_next_/.test(k)});
  return note("One library for every word the app draws: the card, the screens, the guide and the marker labels on the wall. A look picks its display face from it; the body face is the same in every look (Atkinson Hyperlegible Next, for reading outdoors).")+
    disp("glass","Display face · Glass","The titles' face of the Glass style: a closed choice of the theme (the library's display faces), edited for the look like the theme's other values. Its Aa in light and dark, and the Unity font key it maps to.")+
    disp("balloons","Display face · Balloons","The titles' face of the Balloons style: its rounded face by default (Fredoka), a closed choice of the theme. Its Aa in light and dark, and its Unity font key.")+
    row("Body face",'<div class="apface">'+APP_LOOKS4.map(function(l){return appAa(l[0],l[1],"body")}).join("")+'<small>'+esc(APP_FACE_NAME.atkinson_next_regular.replace(/ Regular$/,""))+': '+body.map(function(k){return esc(APP_FACE_NAME[k].replace(/^Atkinson Hyperlegible Next /,""))+" "+appFaceKey(k)}).join(" · ")+'</small></div>',"The words' face, the same in every look and mode (its Aa in the four): Regular for reading, Medium and Bold for emphasis. Fixed: chosen for reading outdoors.")+
    edRefRow("Marker labels' font",null,"2.4","g:1")}
/* the UI icons: components/registry.js's UI_ICONS, each drawn by uiIcon() in the phone's look (the icon line its stroke) with its name */
function appIcons(){var line=function(look){var o=themeStyle(look),t=o&&o.tokens&&JSON.stringify(o.tokens).match(/"--ts-icon-stroke","value":"([^"]+)"/);
    var base=(D.theme.card.lengths.filter(function(x){return x.name==="--ts-icon-stroke"})[0]||{}).value;return t?t[1]:base};
  return note("Every icon of the visitor's UI comes from this one set: lines on the 24 grid, drawn at the theme's icon line (Unity: CardIcons.VectorGlyph, and sprites where a glyph has no vector). Playful's doodles are not in this Lab yet: they live in W's prototype (_4.1.2, js/35_kids_kit.js) and come with W's screens.")+
    rowRo("Icon line","Glass "+line("glass")+" · Balloons "+line("balloons"),"--ts-icon-stroke: a card metric of the theme (CardTokens.uss); the look sets its own (Playful's thicker line). It changes with the look only.")+
    '<div class="'+themeClasses()+' apicons" role="list">'+Object.keys(UI_ICONS).map(function(k){return'<span class="apicon" role="listitem" data-icon="'+k+'">'+uiIcon(k)+'<small>'+esc(k)+'</small></span>'}).join("")+'</div>'}
/* the self-test's signature: a display face reaches the phone through the theme's font rule (applyTokens), not its markup */
on("modelSig.sig",function(h){return sigWant(/displayFont/)?h+"#faces:"+JSON.stringify({glass:appFaceOf("glass"),balloons:appFaceOf("balloons")}):h});
rowDemos(function(key){if(key==="D.theme.type.displayFont"||/^D\.theme\.styles\.\d+\.type\.displayFont$/.test(key)){var pl=key!=="D.theme.type.displayFont";
  return{stop:"half",wait:0,act:function(){setProfile("theme",pl?"playful":"premium");renderAll(true)},ring:".hero"}}});

/* ----- Additions for the ThemeAsset (App › Design system, EDITOR_INDEX 1.2; core/theme.js's themeAdditions): what Unity's
   Theme.default.asset and CardTokens.uss must take when the Lab's decisions are carried into Unity, each with its values and its state:
   Approved (merge plan call 15 / 17, an addition), a value the developer approved over Unity's (calls 10, 15, 17), or awaiting the
   developer's approval (a role the guide's port found missing). Read-only: a value changes in the table (core/theme.js), never here ----- */
var APP_ADD_STATE={approved:["Approved","the developer's gate (merge plan calls 15 and 17): an addition for Unity"],deviation:["Approved value","a value the developer approved over Unity's own"],awaiting:["Awaiting approval","a missing role found by the port: the developer approves or changes it"]};
// A value's swatch (a colour) or its text
function appAddVal(v){var c=themeRgba(v);return c?'<i class="tsw" style="background:'+themeCss(v,"colours")+'"></i> '+esc(v):esc(v)}
function appAdditions(){var L=themeAdditions(),n=function(s){return L.filter(function(x){return x.state===s}).length};
  return note(L.length+" additions: "+n("approved")+" approved, "+n("deviation")+" approved values over Unity's, "+n("awaiting")+" awaiting your approval. Each goes to Unity's Theme.default.asset (CardTokens.uss for the card-level sizes) when the Lab's decisions are carried into it; the token test pins every value here.",n("awaiting")?"warn":"")+
    '<table class="tbl tsadds"><thead><tr><th>Name</th><th>Light</th><th>Dark</th><th>State</th></tr></thead><tbody>'+
    L.map(function(x){var s=APP_ADD_STATE[x.state];return'<tr data-tsadd="'+esc(x.name)+'" data-tsstate="'+x.state+'"><td><code>'+esc(x.name)+'</code>'+(x.note?'<br><small>'+esc(x.note)+'</small>':"")+(x.unity?'<br><small>Unity: '+esc(x.unity)+'</small>':"")+'</td><td>'+appAddVal(x.light)+'</td><td>'+(x.dark&&x.dark!==x.light?appAddVal(x.dark):x.kind==="token"?"same":"")+'</td><td>'+
      (x.state==="awaiting"?badge("new",s[0]):badge("",s[0]))+help(s[1])+'</td></tr>'}).join("")+'</tbody></table>'}

/* ----- Components (App › Design system, EDITOR_INDEX 1.2; components/registry.js): every shared UI part, one foldout each, in the kit
   page's order: a row per option the author picks once for the app (one Undo step; an option that varies is a declared field, the row
   editing the cell of the profile bar's style and mode), then what each use may set (its declared properties, EDITOR_INDEX §1.4) and its Unity home. Each row's demo opens the kit
   page at its part ----- */
// One component's rows
/* the shared presets each component's surfaces take (services/motion.css; 1.2.5) */
var COMP_MOTION={message:"Drop in (a notice), exit Fade",dialog:"Pop, exit Fade",bubble:"Pop from its tail's side, exit Fade",panel:"Rise, exit Fade",sheet:"Slide from its edge (its stops)",
  iconButton:"Pop, staggered in a row (On tap)",button:"Pop (a page's main), the press: down 70 ms, up 220 ms",badge:"Pop",recon:"Fade",media:"Reveal (the picture through its frame)",navBar:"none: it stays; its chosen disc moves",
  stamp:"Pop to 1.15 and back (a reward, under 1.5 s)",progress:"its value eases",chip:"Fade (a filter's change)"};
// One facet of a component's declaration: its declared properties whose name matches, with what each offers
function compFacet(sp,re){return sp.props.filter(function(p){return re.test(p[0])}).map(function(p){return p[0]+": "+p[1]}).join(" · ")}
function appCompRows(id,users){var sp=COMPONENTS[id];
  return(sp.options||[]).map(function(op){var path="D.app.components."+id+"."+op.key,
      /* a pick (V7b, the chain): a dropdown of the items configured one level down, the ones that cannot be picked greyed with why, then + New… */
      ctrl=op.source?psel(path,compOptChoices(id,op).map(function(c){return[c[0],c[1]+(c[2]?" · "+c[2]:""),!!c[2]]}).concat([["__new","+ New…"]])):
        op.values.length>4?psel(path,op.values.map(function(v,i){return[v,op.labels[i]]})):pseg(path,op.values,op.labels);
    /* an effect pick set on the part (V7e): "set here ↺" puts it back to the style's */
    if(/^effect:/.test(op.source||"")&&pvBar(path)!=="style")ctrl+=' <button type="button" class="ubtn sm" data-set="@'+path+'" data-v="style" title="Back to the style\'s">set here ↺</button>';
    return row(op.label,ctrl,op.help+(op.varies?" Varies by style and mode (EDITOR_INDEX §1.4): each keeps its own value; this row edits the profile bar's.":""))}).join("")+compUsedRows(id,users||{})+
    /* a part with no app-wide option: its uses' settings are edited where they are used (the card's on Detail Card, the action bar's on
       1.3.4); here, a reference row to each (round L2: home may list several users) */
    (sp.home?[].concat(sp.home).map(function(h){return edRefRow(h.label||"Its settings",null,h.node,h.fo)}).join(""):"")+
    /* round L1c (E §1 L3): Variants · Parts · States · Enter and exit, read from its declaration (the kit page shows each) */
    (sp.variants?appKindsRows(id)+appConfiguredRows(id):
      rowRo("Variants",compFacet(sp,/^(kind|size|layout|form|variant|width|shape|indicator|surface|tone)$/)||"one form","Its kinds and sizes: what a use picks among (read only; its specimen draws each).")+
      rowRo("States",compFacet(sp,/^(state|chosen|selected|disabled|on|result|value|stop|stops)$/)||"none (one state)","Its states: pressed, chosen, disabled, done… (read only; Reduce Motion keeps a press's sunk state)."))+
    rowRo("Parts",(sp.parts||[sp.cls]).join(" · "),"Its named parts (Unity: the child elements of its View).")+
    rowRo("Enter and exit",COMP_MOTION[sp.id]||(compOption(sp.id,"enter")?"its Entrance option above (Rise · Alternate sides · Fade · None), staggered":"none: it shows with its surface"),"The shared preset it takes (1.2.5 Motion): Calm without overshoot, Reduced a 0.2 s fade, Still at once.")+
    rowRo("Each use sets",sp.props.map(function(p){return p[0]+": "+p[1]}).join(" · "),"The declared properties: what a screen, a block or the guide sets on its own use of the part (EDITOR_INDEX §1.4: declared properties only). Every other value is the component's, read from the theme.")+
    rowRo("Unity",sp.unity,"Its home in Unity: Runtime/UI/Components/ (the rule UiRenderTargetGuardTests: a component never names its host).")}
/* call 65 b: the blocks that draw each component (Used by N blocks), so the developer sees what an edit reaches: every kind's preview on
   the demo card (one block of every kind), read for the component's class once per change (configChanged, profileChanged drop it) and
   only when a component's foldout is open (its body is lazy); each block a link to its own foldout on Detail Card › 4.3. Unity: the POI
   Editor reads the Block Library's views for the component they use */
var COMP_USERS=null;on("configChanged",function(){COMP_USERS=null});on("profileChanged",function(){COMP_USERS=null});
function compBlockUsersNow(){return COMP_USERS||(COMP_USERS=compBlockUsers())}
function compBlockUsers(){var out={};LAB.demoCard.forEach(function(b,i){var h="";try{h=blockPreview(b,i)}catch(e){h=""}
  COMP_ORDER.forEach(function(id){var c=COMPONENTS[id].cls;if(c&&new RegExp('class="(?:[^"]*\\s)?'+c+'(?=[\\s"])').test(h)&&(out[id]=out[id]||[]).indexOf(b.kind)<0)out[id].push(b.kind)})});return out}
function compUsedRows(id,users){var ks=users[id]||[];return'<div class="note" data-usedby="'+id+'">Used by '+ks.length+' block'+(ks.length===1?"":"s")+(ks.length?" on the card: an edit here reaches every one.":".")+'</div>'+
  ks.map(function(k){return refRow(blockKindName(k),null,'data-gonode="4.3|bd:'+esc(k)+'"',"Go to 4.3 Blocks › "+blockKindName(k),"Opens the block on Detail Card › 4.3, where its own options are.")}).join("")}
/* ----- V7b: a component's kinds (one foldout each: its role tokens in the bar's Theme and mode with their contrast, its states with their
   cue, its contexts, its Unity classes) and its configured copies (named, each a kind and a context: what a panel's pick lists) ----- */
function appKindsRows(id){var sp=COMPONENTS[id],v=compVariants(id),t=themeResolve(themeMode(),themePicks());
  return fo("ap:k:"+id,'Kinds <span class="sub">· '+esc(v.kinds.map(function(k){return k[1]}).join(", "))+'</span>',null,function(){
    return note("Each kind × state × context is drawn on its specimen (the ▸ of any row above). Its colours are the style's roles (1.2.1 Tokens): a style restyles every kind at once.")+
      v.kinds.map(function(k){var R=COMP_ROLES[k[2]]||{},no=v.states.every(function(st){return v.contexts.every(function(cx){return v.na({kind:k[0],state:st,context:cx})})});
        return fo("ap:k:"+id+":"+k[0],esc(k[1])+' <span class="sub">· '+(no?"not offered":esc(v.states.length+" states"+(v.contexts.length>1?", "+v.contexts.length+" contexts":"")))+'</span>',null,function(){
          var g=R.ground?t[R.ground]:t["--ts-sheet-open"],ink=R.ink?t[R.ink]:"",cr=g&&ink?themeContrast(themeRgba(String(ink)),themeRgba(String(g))):0,
            why=v.states.map(function(st){return v.na({kind:k[0],state:st,context:v.contexts[0]})}).filter(Boolean)[0];
          return(no?note(esc(why||"Not offered")):"")+
            row("Its roles",'<div class="apmat">'+[["ground",R.ground||"--ts-sheet-open"],["ink",R.ink],["edge",R.edge]].filter(function(x){return x[1]}).map(function(x){return'<span>'+x[0]+' <code>'+esc(x[1])+'</code> '+appAddVal(String(t[x[1]]||"-"))+'</span>'}).join("")+'</div>'+
              (cr?'<span class="sub">ink on its ground '+(Math.round(cr*10)/10)+':1'+(cr<4.5?" (under 4.5)":"")+'</span>':""),"Its ground, ink and edge: the style's roles in the scope bar's Theme and mode (a kind with no ground sits on the page's). Contrast in linear light, the words' 4.5:1; the specimen measures every state on the real pixels.")+
            rowRo("States",v.states.map(function(st){return COMP_STATES[st].name+" ("+COMP_STATES[st].cue+")"}).join(" · "),"What each state shows besides its colour (never colour alone). The specimen draws each.")+
            rowRo("Contexts",v.contexts.map(function(cx){return COMP_CONTEXTS[cx].name+": "+COMP_CONTEXTS[cx].line}).join(" · "),"Where a use sits: on a page (content) or over the camera (app chrome, where it wears the Material above).")+
            rowRo("Unity","."+sp.cls+"--"+k[0]+(v.states.length>1?" + ."+sp.cls+"--<state> (:active, :disabled, :focus where Unity has them)":"")+(v.contexts.indexOf("chrome")>=0?" + ."+sp.cls+"--chrome and its material's class":""),"Its USS classes on the ThemeAsset's roles.")},3)}).join("")},3)}
function appConfiguredRows(id){var sp=COMPONENTS[id],v=compVariants(id),own=compConfigured(id).filter(function(c){return c.own});
  return fo("ap:cfg:"+id,'Configured <span class="sub">· its kinds'+(own.length?" and "+own.length+" named cop"+(own.length===1?"y":"ies"):"")+': what a panel picks</span>',null,function(){
    return note("A panel's pick (1.2.7: a dialog's Main button, a notice's Action button) lists these: every kind, then the named copies made here or by + New… on a pick.")+
      own.map(function(c){var k=v.kinds.filter(function(x){return x[0]===c.kind})[0];
        return fo("ap:cfg:"+id+":"+c.key,esc(c.name)+' <span class="sub">· '+esc((k?k[1]:c.kind)+(v.contexts.length>1?" · "+COMP_CONTEXTS[c.context].name:""))+'</span>',null,function(){
          return row("Name",kField('data-cfgname="'+id+"|"+c.key+'" value="'+esc(c.name)+'" aria-label="The configured '+esc(sp.name.toLowerCase())+'\'s name"'),"Its name in every pick that lists it.")+
            row("Kind",kSelect('data-cfgset="'+id+"|"+c.key+'|kind" aria-label="Its kind"',v.kinds.map(function(x){return[x[0],x[1]]}),c.kind),"The kind it draws with (its roles and states).")+
            (v.contexts.length>1?row("Context",kSelect('data-cfgset="'+id+"|"+c.key+'|context" aria-label="Its context"',v.contexts.map(function(x){return[x,COMP_CONTEXTS[x].name]}),c.context),"Content, or app chrome (it wears the component's Material)."):"")},3,false,
          '<button type="button" class="ubtn sm del" data-cfgdel="'+id+"|"+c.key+'" title="Delete '+esc(c.name)+' (a pick of it falls back to '+esc(v.kinds[0][1])+')">Delete</button>')}).join("")+
      '<button type="button" class="ubtn sm" data-cfgadd="'+id+'">+ New configured '+esc(sp.name.toLowerCase())+'</button>'},3)}
// A new configured copy of one item (its kind, its context), named "<name> copy"; returns its key
function appCfgAdd(id,from){var o=D.app.components[id],L=o.configured=o.configured||[],c=compConfig(id,from),n=1;while(L.some(function(x){return x.key==="c"+n}))n++;
  L.push({key:"c"+n,name:c.name+" copy",kind:c.kind,context:c.context});return"c"+n}
// Open a level of 1.2 (Styles' pane "style" or "materials") at a foldout
function appOpenLevel(pane,node,ids){ui.stylesPane=pane;ids.forEach(function(x){ui.op[x]=true});edGoNode(node+"|"+ids[ids.length-1])}
/* + New… on a pick: a configured pick makes a named copy of the item picked, picks it (one Undo step: the select's) and opens it in 1.2.4;
   a Material pick opens Materials, a Label type pick Type (they make no new item before V7c) */
on("setOpt.answer",function(key,v){if(v!=="__new")return;var m=/^@D\.app\.components\.(\w+)\.(\w+)$/.exec(key);if(!m)return;var op=compOption(m[1],m[2]);if(!op||!op.source)return true;
  var c=/^configured:(\w+)$/.exec(op.source),path=key.slice(1);
  if(c){var nk=appCfgAdd(c[1],pvBar(path));scopeSet(path,nk,{at:scopeBarAt()});renderPhone(true);appOpenLevel("style","1.2.4",["ap:comp","ap:c:"+c[1],"ap:cfg:"+c[1],"ap:cfg:"+c[1]+":"+nk]);return true}
  if(op.source==="materials"){appOpenLevel("materials","1.2.10",["ap:mat"]);return true}
  var fx=/^effect:(\w+)$/.exec(op.source);if(fx){var ch=fxRole(fx[1])[2],u=edUndoOpen(false),nk=fxNew(ch,fxResolve(fx[1],pvBar(path)));scopeSet(path,nk,{at:scopeBarAt()});edUndoClose(u);renderPhone(true);appOpenLevel("effects","1.2.5",["ap:motion","fx:"+ch]);return true}
  appOpenLevel("style","1.2.3",["ap:type"]);return true});
ed.addEventListener("click",function(e){var a=e.target.closest&&e.target.closest("[data-cfgadd],[data-cfgdel]");if(!a)return;e.preventDefault();e.stopPropagation();var u=edUndoOpen(false,a);
  if(a.dataset.cfgadd){var id=a.dataset.cfgadd,nk=appCfgAdd(id,compConfigured(id)[0].key);ui.op["ap:cfg:"+id]=true;ui.op["ap:cfg:"+id+":"+nk]=true}
  else{var q=a.dataset.cfgdel.split("|"),o=D.app.components[q[0]];o.configured=(o.configured||[]).filter(function(x){return x.key!==q[1]})}
  edUndoClose(u);renderAll(true)},true);
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.cfgname)return;var q=t.dataset.cfgname.split("|"),c=((D.app.components[q[0]]||{}).configured||[]).filter(function(x){return x.key===q[1]})[0];if(!c)return;
  edUndoOpen(true,t);c.name=t.value;renderPhone(true)},true);
ed.addEventListener("change",function(e){var t=e.target;if(!t.dataset||!t.dataset.cfgset)return;var q=t.dataset.cfgset.split("|"),c=((D.app.components[q[0]]||{}).configured||[]).filter(function(x){return x.key===q[1]})[0];if(!c)return;
  var u=edUndoOpen(false,t);c[q[2]]=t.value;edUndoClose(u);renderAll(true)},true);
// The foldout: one sub-foldout per component
/* a part's use rows (Detail Card's foldouts): the component that draws it, a reference to its own rows in 1.2, what this use sets */
function compUseRows(id){var sp=COMPONENTS[id];return edRefRow("Drawn by: "+sp.name,null,APP_PANELS.indexOf(id)>=0?"1.2.7":"1.2.4","ap:c:"+id)+rowRo("This use sets",sp.props.map(function(p){return p[0]}).join(" · "),"Its declared properties (EDITOR_INDEX §1.4): what the card sets on its own use of the part; every other value is the component's, read from the theme.")}
var APP_PANELS=["panel","card","sheet","topBar","dialog","message","navBar"];
function appComponents(panels){return note("The app's UI kit: W's App design on the theme's tokens, with B's good options merged in and the approved options of the component gate (merge plan call 17). Each option is picked once for the app; each use sets only its declared properties. A row's ▸ opens the kit page (Lab only) at the part.")+
  COMP_ORDER.filter(function(id){return(APP_PANELS.indexOf(id)>=0)===!!panels}).map(function(id){return fo("ap:c:"+id,esc(COMPONENTS[id].name)+' <span class="sub">· '+esc(kitOptLine(id))+'</span>',null,function(){return appCompRows(id,compBlockUsersNow())},2)}).join("")}
/* opening a component's foldout shows its part on the kit page (editor/focus.js) */
COMP_ORDER.forEach(function(id){FOCUS["ap:c:"+id]=[compSpecView(id),'.ts-kit__comp[data-comp="'+id+'"]',"full"]});
rowDemos(function(key){var m=/^D\.app\.components\.(\w+)\./.exec(key);if(m&&COMPONENTS[m[1]]){var s='.ts-kit__comp[data-comp="'+m[1]+'"]';return{view:compSpecView(m[1]),wait:0,scroll:s,ring:s}}});

/* ----- Settings (W's App › Settings and You; merge plan §5 calls 4 and 12; call 75 d, edit in place): which choices the visitor's Settings
   offers. Each switch sits inside the element it offers (its home: [key, its label there, its help, the Settings group's ring, the node,
   the foldout]): the guide's voice, speed, captions, music and mascot in Guide › 7.1 ("Visitor may change it"), Haptics and sounds in
   1.4, Help and about with the first pages (1.3 Onboarding), On the wall on 1.3 Main AR, the language in 8.1. Settings keeps a read-only
   view of them, each a link to its home. The visitor's own picks are P (P.profile.lang, P.guide), never D; a choice not offered keeps the
   author's. Unity: AppSettingsConfig's visitor flags, edited where each element is */
var APP_SET_ROWS=[["wall","Visitor may change On the wall","Settings › On the wall: the visitor's wall mini-map (Auto / Always / Off), Names on the wall, Arrows to places off the screen, Life on the tiles. No: the area is not offered (these rows stand).",".vwall","1.3","ap:main"],
  ["sound","Visitor may change it","Settings › Sound and motion: the visitor's Sounds and Vibration switches (Sounds mutes the cues, the scenes and the place's sound, never the guide or the vibration; Vibration mutes the haptics). No: these stand; Reduce motion stays (accessibility is never hidden).",".vsound","1.4","s4h"],
  ["downloads","Downloads in Settings","Settings › Downloads: the visit pack's size and state, with Download or Remove (services/packs.js). No: the area is not offered (the offer before the visit, Library › 5.5, still shows).",".vdownloads","1.3","n:setyou"],
  ["ambience","Sound of the place in Settings","Settings › Sound and motion › Sound of the place: the visitor may silence the wall's period sounds (Places › 3.2 › a section › Its sound). Shown while the wall has one. No: they play as the author set them.",".vambience","1.3","n:setyou"],
  ["help","Help and about in Settings","Settings › Help and about: See the welcome again (these first pages), Privacy, About, How to use the card. No: the area is not offered.",".vhelp","1.3","gd:g:pages"],
  ["language","Visitor may change it","Settings › Language: one button per language of the wall (shown with 2 or more). No: the language the wall opens in (Opens in) stays.",".vlang","8.1","w1"],
  ["guide.voice","Visitor may change it","Settings › The guide: the voices offered to visitors (each covering every line in every language: Offered to visitors) and the phone's voice. No: this voice.",".vvoice","7.1","gt:voice"],
  ["guide.speed","Visitor may change it","Settings › The guide: the speeds of this list, the panel's chip the same list. No: this speed; the chip stays (7.2 The tour › Guide panel › Speed button).",".vspeed","7.1","gt:voice"],
  ["guide.captions","Visitor may change it","Settings › The guide: captions on or off (the panel's CC button writes the same choice). No: Captions as set here.",".vcc","7.1","s7cap"],
  ["guide.music","Visitor may change it","Settings › The guide › Music: Off and each track's feeling, and a volume; this track is the default. No: this music only.",".vmusic","7.1","gt:voice"],
  ["guide.mascot","Visitor may change it","Settings › The guide: the mascot on screen or not (the ✦ alone, the bubbles signed with it). No by default: Character as set here.",".vmascot","7.1","gt:look"]];
var APP_SET_AREA={wall:"On the wall",sound:"Haptics and sounds",downloads:"Downloads",ambience:"Sound of the place",help:"Help and about",language:"Language","guide.voice":"The guide · voice","guide.speed":"The guide · speed","guide.captions":"The guide · captions","guide.music":"The guide · music","guide.mascot":"The guide · the mascot"};
// one switch, drawn in its home (an edPart the tree places there, or its home's own drawing: appSetRow)
function appSetRow(k){var r=APP_SET_ROWS.filter(function(x){return x[0]===k})[0];return r?row(r[1],pseg("D.app.settings."+r[0],["true","false"],["Yes","No"]),r[2])+pipe("appSetRow."+k,""):""}
APP_SET_ROWS.forEach(function(r){edPart("set:"+r[0],function(){return appSetRow(r[0])})});
// Settings shows: each area, offered or not, read only, a link to the element that offers it
/* the self-test: Settings' switches are behaviour (what the visitor may change shows in Settings, each row's own demo) */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.app\\.settings\\.(ambience|downloads|help|wall|areas\\.\\d+\\.on)$|"));
function appSettingsRows(){return itemList("D.app.settings.areas","settings",0,{id:"il:setareas",registry:"section",title:"Areas",item:"area",words:"inline",sub:"Settings' areas, in order; Look and reading and Sound and motion always shown (accessibility)"})+note("What the visitor's Settings offers. Each choice is switched inside the element it offers (Visitor may change it); here they are read only. Reduce Motion and the text size are always offered (accessibility is never hidden).")+
  APP_SET_ROWS.map(function(r){return edRefRow(APP_SET_AREA[r[0]],"D.app.settings."+r[0],r[4],r[5])}).join("")}
// a row's demo: the visitor's Settings opened at its group (an area of the list: Settings at its top)
rowDemos(function(key){if(/^D\.app\.settings\.areas/.test(key))return{wait:0,act:function(){setOverlay("settings",true);renderPhone(true)},ring:".vset"};var r=APP_SET_ROWS.filter(function(x){return key==="D.app.settings."+x[0]})[0];if(!r)return;
  return{wait:0,act:function(){setOverlay("settings",true);renderPhone(true);var v=ph.querySelector(".vset"),g=v&&v.querySelector(r[3]);if(v&&g)v.scrollTop=Math.max(0,g.offsetTop-60)},ring:r[3]+"|.vguide|.vset"}});

/* the developer-only colours: typing or picking writes the table in the bar's look and mode (one Undo step per edit), the badge follows */
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.tscol)return;var f=APP_FREE.filter(function(x){return x[0]===t.dataset.tscol})[0],c=themeRgba(t.value.trim());if(!f||!c)return;
  var b=ed.querySelector('[data-tsbadge="'+f[0]+'"]');if(b)b.outerHTML=appBadge(f,t.value.trim())});
ed.addEventListener("change",function(e){var t=e.target;if(!t.dataset||!t.dataset.tscol)return;var v=t.value.trim().toUpperCase();if(!themeRgba(v))return;
  var sc=appFreeScope(),list=sc.set.colours=sc.set.colours||[],tk=list.filter(function(x){return x.name===t.dataset.tscol})[0];
  if(tk){if(tk.value===v)return;tk.value=v}else list.push({name:t.dataset.tscol,value:v,proposed:true});applyTokens();renderAll(true)});
/* ↺: the look's own value goes, Premium's shows again */
ed.addEventListener("click",function(e){var t=e.target.closest("[data-tsreset]");if(!t)return;e.stopPropagation();e.preventDefault();var sc=appFreeScope();if(!sc.opt)return;
  sc.set.colours=(sc.set.colours||[]).filter(function(x){return x.name!==t.dataset.tsreset});applyTokens();renderAll(true)});

/* a pick: the table's classes swap at once (configChanged, core/theme.js); the motion level Calm stops the loops, Reduced makes every
   visitor's motion still (services/motion.js: resolved, never stored) */

/* On tap on the Ribeira Palace (the flow's place), the camera turned by yaw degrees: the content parts the design knobs reach */
function appTapDemo(yaw){if(LAB.wall!=="lisbon")setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);var p=placeById("ribeira_palace"),g=camGeom(),pl=D.wall.plane;
  if(p&&g.dw>g.W)ui.camX=Math.max(0,Math.min(1,(p.pos.x/pl.w*g.dw-g.W/2)/(g.dw-g.W)));camTurn(yaw||0,0,0);renderPhone(false);tapOpen("ribeira_palace")}
/* each row's demo: the part it changes */
rowDemos({
  "D.app.theme.mode":{stop:"full",wait:0,scroll:".gsec",ring:".gsec"},
  "D.app.theme.accent":{block:"story",wait:0,scroll:function(){return blockAt("story").sel.split("|")[0]+" .ts-openrow"},ring:function(){return blockAt("story").sel.split("|")[0]+" .ts-openrow"}},
  "D.app.theme.theme":{stop:"half",wait:0,ring:".hero|.gsec"},
  "D.app.theme.roundness":{block:"story",wait:0},
  "D.app.theme.edges":{block:"knowledge_check",wait:0,ring:function(){return blockAt("knowledge_check").sel.split("|")[0]+" .kq"}},
  "D.app.theme.shadows":{block:"hotspot_image",wait:0},
  "D.app.theme.focus":{stop:"half",wait:0,act:function(){var b=ph.querySelector(".ts-navbar button");if(b)b.focus({focusVisible:true})},ring:".ts-navbar"},
  "D.app.theme.density":{view:"explore",stop:"closed",wait:0,ring:".xp-list .ts-list"},
  "D.app.theme.depth":{wait:0,act:function(){appTapDemo(25)},ring:".tapc .tap-float"},
  "D.app.theme.voice":{wait:0,act:function(){startShow(null,true)},ring:".st-t"},
  "D.app.theme.motif":{wait:0,act:function(){appTapDemo(0)},ring:".tapc .tap-float"},
  "D.app.theme.buttons":{wait:0,act:function(){appTapDemo(0)},ring:".tapc .tap-row"},
  "D.app.theme.wobble":{wait:0,act:function(){appTapDemo(0)},ring:".tapc .tap-float"},
  "D.app.theme.motion":{stop:"full",wait:0,scroll:secSel("stories"),ring:secSel("stories")+" .ts-opener__strip|"+secSel("stories")},
  "D.app.motion.reduced":{stop:"half",wait:0,act:function(){setProfile("motion","reduced");renderAll(true);var g=scr.querySelector('[data-go="story"]');if(g)g.click()},ring:".hero|.gsec"}});
/* an audience's row: the phone previews that audience (P.profile, the profile bar shows it); a time's row: Settings, at that time. The
   self-test's phone is an Expert (the default), so another audience's options are behaviour there: their demo shows them */
rowDemos(function(key){var m=/^D\.app\.audiences\.(\w+)\./.exec(key);if(m)return{stop:"half",wait:0,act:function(){P.profile.audience=m[1];emit("profileChanged","audience")},ring:".hero|.gsec"};
  m=/^D\.app\.times\.(\w+)\./.exec(key);if(m)return{stop:"half",wait:0,act:function(){P.profile.length=m[1];emit("profileChanged","length");setOverlay("settings",true);renderPhone(true)},ring:".vset"}});
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.app\\.defaultLength$|"));
