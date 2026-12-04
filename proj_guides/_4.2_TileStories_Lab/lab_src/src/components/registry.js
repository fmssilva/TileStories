/* The component registry (merge P3.2, COMPONENT_MAP.md §2-§5; Unity: Runtime/UI/Components/, one View class per component, its USS
   on the theme's tokens; the rule UiRenderTargetGuardTests: a component never names its host). The UI parts every screen and the card
   share, W's App design (merge plan §5 call 7) with the good B options merged in and the approved options of the component gate (call 17,
   F1-F30). A family module registers each of its components:
     componentDef(id, {name, family, unity, cls, parts, options:[{key, label, values, labels, def, varies, help}], props:[[name, values]],
       html(p), kit()})
   - options: what the author picks once for the app (App › Design system › Components, D.app.components.<id>.<key>; EDITOR_INDEX 1.2):
     each one a class on the part (ts-<cls>--<key>-<value>). An option that declares varies (a kind of core/scope.js: "design", Style ·
     Mode; EDITOR_INDEX §1.4, "may vary by") is a declared field: one cell per style and mode, its def a value per style ({premium, playful}:
     Playful's own values are its Playful cells, call 33 h), read through pv like every scoped value.
     An option with a per-use pick, pick(p, value) (call 28, the pattern of G18's Cue surface), lets a use decide in code what it takes:
     the bubble's Form (the beat card picks Floating), the panel's Dark panels' light (only the guide's panels take it, the rest None).
   - cls: its root USS class (Unity's name); parts: other root classes it owns (the list's ts-row).
   - props: the declared properties a use sets (its kind, size, state, content: §1.4 "declared properties only"); every other value is
     the component's, read from the tokens.
   - html(p): the part for one use (p: its props); kit(): every variant and state, drawn on the kit page.
   The kit page (screen "kit", Lab only: W's Design system pages) shows every component in its states, in the order of the families; each
   option's row demo opens it there. Its runtime state (a chip toggled, the slider's value, the sheet's stop) is ui.kit. */
var COMPONENTS={},COMP_ORDER=[];
D.app.components={};
/* the families, in the kit page's order (W's kit pages) */
var COMP_FAMILIES=[["buttons","Buttons"],["chips","Chips"],["controls","Controls"],["lists","Lists and tiles"],["surfaces","Surfaces"],["messages","Messages, badges, progress"],["talk","Bubbles and choices"],["type","Type and states"],["media","Media"],["nav","Navigation"],["card","Card parts"]];
ui.kit={chips:[true,false,true,false],speed:1,seg:1,sw:[true,false],slide:0.46,fav:false,choice:-1,result:false,sheet:"",dialog:false,toast:false,done:false,count:0};
// Register one component: its spec, and its options' defaults in the author's table (set here only); an option that varies is declared
// to the scope, its default one value per style in its cells and as the style's own value (what an empty cell shows, call 37 b)
function componentDef(id,spec){spec.id=id;COMPONENTS[id]=spec;COMP_ORDER.push(id);var o=D.app.components[id]=D.app.components[id]||{};
  (spec.options||[]).forEach(function(op){var path="D.app.components."+id+"."+op.key;if(op.varies)scopeDeclare(path,op.varies,op.def);
    if(!o.hasOwnProperty(op.key))o[op.key]=op.def!==null&&typeof op.def==="object"?scopeFull(path,function(c){return op.def[c.style]}):op.def})}
// One option's definition
function compOption(id,key){return(COMPONENTS[id].options||[]).filter(function(o){return o.key===key})[0]}
// The value of one option the phone shows: the author's, the cell of the phone's options when the option varies (core/scope.js)
function compOpt(id,key){return pv("D.app.components."+id+"."+key)}
// The value of one option for one use: the option's per-use pick when it declares one (pick(p, value)), else the option's value
function compOptFor(id,key,p){var op=compOption(id,key),v=compOpt(id,key);return op&&op.pick?op.pick(p||{},v):v}
// The part's option classes for one use (one per option: ts-<cls>--<key>-<value>)
function compOptCls(id,p){var sp=COMPONENTS[id];return(sp.options||[]).map(function(op){return sp.cls+"--"+op.key+"-"+compOptFor(id,op.key,p)}).join(" ")}
// A component's root classes: its own, its options', then the use's modifiers (ts-<cls>--<mod>, empty ones skipped), then the host's hook
// (p.hook: the host's names for the part's place in its layout and its tests' handle, never its look; Unity: the element's name in the
// host's UXML)
/* the components a block layout's row may be (call 68; Blocks › Block layouts' row picker) */
var LAYOUT_COMPONENTS=["button","chipRow"];
function compCls(id,mods,p){var c=COMPONENTS[id].cls;return c+" "+compOptCls(id,p)+(mods||[]).filter(Boolean).map(function(m){return" "+c+"--"+m}).join("")+(p&&p.hook?" "+p.hook:"")}
// One part for one use
function compHtml(id,p){return COMPONENTS[id].html(p||{})}

/* ----- the fits: a component whose form depends on its measured size (a chip row that overflows, a segmented group whose words do not
   fit) registers one measure; they run whenever the phone's parts change (a draw, an overlay, the guide's layer: the observer's callback,
   once per batch of changes, before the next paint) and after a profile change, next frame (Unity: the View's GeometryChangedEvent) ----- */
var COMP_FITS=[];
// Register one measure (fn(root))
function compFit(fn){COMP_FITS.push(fn)}
// Run every measure on the phone now (a fit toggles classes only, so it never wakes the observer again)
function compFitAll(){COMP_FITS.forEach(function(fn){fn(ph)})}
new MutationObserver(compFitAll).observe(ph,{childList:true,subtree:true});
on("profileChanged",function(){requestAnimationFrame(compFitAll)});

/* ----- the UI icons (EDITOR_INDEX 1.2's look assets: one line set on the 24 grid, drawn at --ts-icon-stroke; Unity: CardIcons.VectorGlyph
   and sprites) ----- */
var UI_ICONS={search:'<circle cx="11" cy="11" r="6.5"/><path d="M20 20l-4.2-4.2"/>',minus:'<path d="M6 12h12"/>',compare:'<path d="M12 3v18M8 8l-4 4 4 4M16 8l4 4-4 4"/>',expand:'<path d="M14 4h6v6M10 20H4v-6M20 4l-7 7M4 20l7-7"/>',
 gallery:'<rect x="3" y="6" width="14" height="12" rx="2"/><path d="M7 3h12a2 2 0 0 1 2 2v10M3 15l4-4 4 4 3-3 3 3"/>',
 gear:'<circle cx="12" cy="12" r="3"/><path d="M12 3v2.5M12 18.5V21M3 12h2.5M18.5 12H21M5.6 5.6l1.8 1.8M16.6 16.6l1.8 1.8M5.6 18.4l1.8-1.8M16.6 7.4l1.8-1.8"/>',
 scan:'<path d="M4 9V5.5A1.5 1.5 0 015.5 4H9M15 4h3.5A1.5 1.5 0 0120 5.5V9M20 15v3.5a1.5 1.5 0 01-1.5 1.5H15M9 20H5.5A1.5 1.5 0 014 18.5V15"/><path d="M4 12h16"/>',check:'<path d="M5 12.5l4.5 4.5L19 7.5"/>',close:'<path d="M6 6l12 12M18 6L6 18"/>',back:'<path d="M15 5l-7 7 7 7"/>',chev:'<path d="M9 5l7 7-7 7"/>',
  more:'<circle cx="5" cy="12" r="1.2"/><circle cx="12" cy="12" r="1.2"/><circle cx="19" cy="12" r="1.2"/>',play:'<path d="M8 5l11 7-11 7z"/>',add:'<path d="M12 5v14M5 12h14"/>',
  info:'<circle cx="12" cy="12" r="9"/><path d="M12 11v6M12 7.5v.5"/>',cloud:'<path d="M7 18h10a4 4 0 0 0 .5-8 6 6 0 0 0-11.4 1.6A3.3 3.3 0 0 0 7 18z"/>',
  tour:'<path d="M5 19c4-1 3-7 7-8s4-6 7-6"/><circle cx="5" cy="19" r="1.6"/><circle cx="19" cy="5" r="1.6"/>',sound:'<path d="M4 9h4l5-4v14l-5-4H4zM16.5 8.5a5 5 0 0 1 0 7"/>',
  
  
  mic:'<path d="M12 4a3 3 0 0 1 3 3v5a3 3 0 0 1-6 0V7a3 3 0 0 1 3-3zM6 11a6 6 0 0 0 12 0M12 17v3"/>',sliders:'<path d="M4 7h9M17 7h3M4 17h3M11 17h9"/><circle cx="15" cy="7" r="2"/><circle cx="9" cy="17" r="2"/>',
  up:'<path d="M5 15l7-7 7 7"/>',spark:'<path d="M12 3l1.8 6.2L20 11l-6.2 1.8L12 19l-1.8-6.2L4 11l6.2-1.8z"/>',
  list:'<path d="M4 6h16M4 12h16M4 18h16"/>',frame:'<path d="M4 9V5h4M16 5h4v4M20 15v4h-4M8 19H4v-4"/>',
  
  compass:'<circle cx="12" cy="12" r="9"/><path d="M15.5 8.5l-2 5-5 2 2-5z"/>',expert:'<circle cx="10.5" cy="10.5" r="6"/><path d="M15 15l5 5M10.5 8v5M8 10.5h5"/>',
  /* the guide's glyphs (P3.4a): the dock's transport and fields, the ✦ menu, the tour end */
  down:'<path d="M5 9l7 7 7-7"/>',pause:'<rect x="6.5" y="5" width="3.5" height="14" rx="1.2"/><rect x="14" y="5" width="3.5" height="14" rx="1.2"/>',stop:'<rect x="6" y="6" width="12" height="12" rx="2"/>',prev:'<path d="M6 5v14M19 5l-9 7 9 7z"/>',
  next:'<path d="M18 5v14M5 5l9 7-9 7z"/>',mute:'<path d="M4 9h4l5-4v14l-5-4H4zM17 9l4 6M21 9l-4 6"/>',keyboard:'<rect x="3" y="6" width="18" height="12" rx="2.5"/><path d="M7 10h.01M10 10h.01M13 10h.01M16 10h.01M7 14h10"/>',
  send:'<path d="M5 12h14M13 6l6 6-6 6"/>',all:'<path d="M7 10l5-5 5 5M7 14l5 5 5-5"/>',lines:'<path d="M4 7h16M4 12h16M4 17h10"/>',wave:'<path d="M4 10v4M8 6v12M12 3v18M16 7v10M20 10v4"/>',
  back10:'<path d="M4.9 8.6A9 9 0 1 1 3 12.6M3.6 3.8l1.3 4.8 4.8-1.2M9.4 9.4v6.2M15 9.4c1.3 0 2 1.4 2 3.1s-.7 3.1-2 3.1-2-1.4-2-3.1.7-3.1 2-3.1z"/>',
  fwd10:'<path d="M19.1 8.6A9 9 0 1 0 21 12.6M20.4 3.8l-1.3 4.8-4.8-1.2M8.4 9.4v6.2M14 9.4c1.3 0 2 1.4 2 3.1s-.7 3.1-2 3.1-2-1.4-2-3.1.7-3.1 2-3.1z"/>',
  again:'<path d="M4.5 12a7.5 7.5 0 1 0 2.2-5.3M4.5 4.5v4h4"/>',turn:'<path d="M12 3v18"/><path d="M9 16.6C5.5 16 3 14.2 3 12c0-2.5 4-4.5 9-4.5s9 2 9 4.5c0 1.7-1.8 3.2-4.6 4"/><path d="M14.6 14.2l2.8 2.3-2.5 2.6"/>',eye:'<path d="M3 12s3.5-6 9-6 9 6 9 6-3.5 6-9 6-9-6-9-6z"/><circle cx="12" cy="12" r="2.6"/>',
  help:'<circle cx="12" cy="12" r="8.5"/><path d="M9.6 9.6a2.5 2.5 0 1 1 3.4 2.3c-.7.3-1 .8-1 1.5v.4M12 16.6v.4"/>',try:'<path d="M4 7.5l1.8 1.8L9.2 6M12.5 8h7.5M4 15.5l1.8 1.8 3.4-3.3M12.5 16h7.5"/>',
  sparkles:'<path d="M11 3.2c.65 4.9 3.55 7.8 8.4 8.4-4.85.65-7.75 3.55-8.4 8.4-.65-4.85-3.55-7.75-8.4-8.4 4.85-.6 7.75-3.5 8.4-8.4ZM19 2.2c.25 1.45.95 2.15 2.4 2.4-1.45.25-2.15.95-2.4 2.4-.25-1.45-.95-2.15-2.4-2.4 1.45-.25 2.15-.95 2.4-2.4Z"/>'};
/* the section icons (Unity's CardIcons.All, the Lab's star and ar; P3.4a2: they were card/sections.js's own set): the card's sections,
   the markers, the blocks' actions. Where both sets named one glyph (book, pin, star, chat, map, people, heart) CardIcons' drawing is
   the one; its play in a circle is playRound (play stays the transport's triangle), its open book bookOpen */
Object.assign(UI_ICONS,{info:'<circle cx="12" cy="12" r="9"/><path d="M12 11v6M12 7.5v.5"/>',bookOpen:'<path d="M4 5h6a2 2 0 0 1 2 2v12a2 2 0 0 0-2-2H4zM20 5h-6a2 2 0 0 0-2 2v12a2 2 0 0 1 2-2h6z"/>',
 image:'<rect x="3.5" y="4.5" width="17" height="15" rx="2"/><path d="M5 17l5-5 4 4 2-2 3 3"/><circle cx="15.5" cy="9" r="1.5"/>',headphones:'<path d="M4 15v-3a8 8 0 0 1 16 0v3"/><rect x="3.5" y="14" width="4" height="6" rx="1.5"/><rect x="16.5" y="14" width="4" height="6" rx="1.5"/>',
 playRound:'<circle cx="12" cy="12" r="9"/><path d="M10 8.5l6 3.5-6 3.5z"/>',pin:'<path d="M12 21s-6.5-6.4-6.5-11.2A6.5 6.5 0 0 1 18.5 9.8C18.5 14.6 12 21 12 21z"/><circle cx="12" cy="10" r="2.3"/>',
 star:'<path d="M12 3.5l2.6 5.4 5.9.8-4.3 4.1 1 5.8-5.2-2.8-5.2 2.8 1-5.8-4.3-4.1 5.9-.8z"/>',chat:'<path d="M4 5h16v10H9l-5 4z"/>',
 /* round V1c (the developer's drawings): AR = a cube in the camera's corner brackets, "AR" on its faces; its states keep the brackets and
    change the inside (never colour alone): looking a scan line, limited "!", lost dashed, off struck through, error a cross; 3D model = a
    cube on three axis arrows, "3D" on its faces. The inner edges and the letters take the fine line (.ts-icon__fine): at 24 px the
    silhouette reads, the letters from 32 px. Unity: CardIcons VectorImage sprites (a path's own stroke width) */
 ar:'<path d="M2 6V2h4M18 2h4v4M22 18v4h-4M6 22H2v-4"/><path d="M12 3.8l7.1 4.1v8.2L12 20.2l-7.1-4.1V7.9z"/><path class="ts-icon__fine" d="M4.9 7.9L12 12l7.1-4.1M12 12v8.2"/><path class="ts-icon__fine" d="M6.6 16.9l1.85-5.5 1.85 5.5M7.3 15h2.3M14.2 16.9v-5.4h1.3c1.2 0 1.9.7 1.9 1.6s-.7 1.6-1.9 1.6h-1.3M15.6 14.7l1.9 2.2"/>',"ar-look":'<path d="M2 6V2h4M18 2h4v4M22 18v4h-4M6 22H2v-4"/><path d="M4.5 12h15"/><path d="M12 6.5v1.5M12 16v1.5"/>',"ar-alert":'<path d="M2 6V2h4M18 2h4v4M22 18v4h-4M6 22H2v-4"/><path d="M12 3.8l7.1 4.1v8.2L12 20.2l-7.1-4.1V7.9z"/><path d="M12 8.6v4.8M12 16.2v.3"/>',"ar-lost":'<path d="M2 6V2h4M18 2h4v4M22 18v4h-4M6 22H2v-4"/><path d="M12 3.8l7.1 4.1v8.2L12 20.2l-7.1-4.1V7.9z" stroke-dasharray="2.6 2.4"/>',"ar-off":'<path d="M2 6V2h4M18 2h4v4M22 18v4h-4M6 22H2v-4"/><path d="M12 3.8l7.1 4.1v8.2L12 20.2l-7.1-4.1V7.9z"/><path d="M4 4l16 16"/>',"ar-error":'<path d="M2 6V2h4M18 2h4v4M22 18v4h-4M6 22H2v-4"/><path d="M12 3.8l7.1 4.1v8.2L12 20.2l-7.1-4.1V7.9z"/><path d="M9.5 9.5l5 5M14.5 9.5l-5 5"/>',model3d:'<path d="M12 6l5.7 3.3v6.6L12 19.2l-5.7-3.3V9.3z"/><path class="ts-icon__fine" d="M6.3 9.3l5.7 3.3 5.7-3.3M12 12.6v6.6"/><path d="M12 6V1.8M10.2 3.6L12 1.8l1.8 1.8M6.3 15.9l-4.1 2.4M4.45 18.7l-2.25-.4.78-2.15M17.7 15.9l4.1 2.4M19.55 18.7l2.25-.4-.78-2.15"/><path class="ts-icon__fine" d="M7.9 12.6c.5-.6 2.4-.7 2.4.6 0 .8-.7 1.2-1.4 1.2.9 0 1.6.5 1.6 1.4 0 1.4-1.9 1.7-2.7.9M13.5 17v-4.8h.6c1.6 0 2.6 1 2.6 2.4s-1 2.4-2.6 2.4z"/>',
 
 home:'<path d="M4 11l8-7 8 7v9H4z"/><path d="M10 20v-5h4v5"/>',clock:'<circle cx="12" cy="12" r="9"/><path d="M12 7v5l3 2"/>',map:'<path d="M3.5 6.5l5.5-2 6 2 5.5-2v13l-5.5 2-6-2-5.5 2z"/><path d="M9 4.5v13M15 6.5v13"/>',
 camera:'<rect x="3.5" y="7" width="17" height="12" rx="2"/><circle cx="12" cy="13" r="3.5"/><path d="M9 7l1.5-2.5h3L15 7"/>',music:'<path d="M9 18V5l11-2v13"/><circle cx="6.5" cy="18" r="2.5"/><circle cx="17.5" cy="16" r="2.5"/>',
 question:'<circle cx="12" cy="12" r="9"/><path d="M9.5 9.5a2.5 2.5 0 1 1 3.5 2.3c-.6.3-1 .9-1 1.6v.6M12 17v.4"/>',people:'<circle cx="9" cy="8" r="3"/><circle cx="17" cy="9" r="2.4"/><path d="M3.5 19c0-3 2.5-5 5.5-5s5.5 2 5.5 5M14.5 14.5c3 0 5.5 1.7 5.5 4.5"/>',
 crown:'<path d="M4 17l-1-9 5 4 4-7 4 7 5-4-1 9z"/><path d="M4 20h16"/>',ship:'<path d="M3 16l2 4h14l2-4z"/><path d="M12 3v13M12 4l6 8h-6M12 6l-5 6h5"/>',church:'<path d="M12 2v4M10 4h4M6 21V11l6-5 6 5v10z"/><path d="M10 21v-4a2 2 0 0 1 4 0v4"/>',
 tower:'<path d="M7 21V8h10v13zM7 8V4h2v2h2V4h2v2h2V4h2v4"/><path d="M11 21v-3h2v3"/>',tree:'<path d="M12 21v-6"/><path d="M12 3l6 8h-3l4 5H5l4-5H6z"/>',ticket:'<path d="M3.5 8.5V6h17v2.5a2.5 2.5 0 0 0 0 5V16h-17v-2.5a2.5 2.5 0 0 0 0-5z"/><path d="M14 6v10" stroke-dasharray="2 2"/>',
 access:'<circle cx="12" cy="4.5" r="1.8"/><path d="M5 8.5l7 1.5 7-1.5M12 10v4l-3 7M12 14l3 7"/>',landmark:'<path d="M3 21h18M5 18h14M6 18V10M10 18V10M14 18V10M18 18V10M4 10h16L12 4z"/>',sparkle:'<path d="M12 3l1.8 5.2L19 10l-5.2 1.8L12 17l-1.8-5.2L5 10l5.2-1.8z"/><path d="M19 15l.8 2.2L22 18l-2.2.8L19 21l-.8-2.2L16 18l2.2-.8z"/>',
 heart:'<path d="M12 20s-7-4.4-7-10a4 4 0 0 1 7-2.6A4 4 0 0 1 19 10c0 5.6-7 10-7 10z"/>',flag:'<path d="M5 21V4M5 4h12l-2 4 2 4H5"/>',sun:'<circle cx="12" cy="12" r="4"/><path d="M12 2v2.5M12 19.5V22M2 12h2.5M19.5 12H22M4.9 4.9l1.8 1.8M17.3 17.3l1.8 1.8M4.9 19.1l1.8-1.8M17.3 6.7l1.8-1.8"/>',
 water:'<path d="M12 3s6 6.5 6 11a6 6 0 0 1-12 0c0-4.5 6-11 6-11z"/>',key:'<circle cx="8" cy="15" r="4"/><path d="M11 12l9-9M17 6l3 3M15 8l2 2"/>',route:'<circle cx="6" cy="18" r="2.5"/><circle cx="18" cy="6" r="2.5"/><path d="M8.5 18H15a3 3 0 0 0 0-6H9a3 3 0 0 1 0-6h6.5"/>'});
// the glyphs a section may take (Detail Card › 4.6 › a section's Icon); an unknown one draws info
var SECTION_ICONS=["info","bookOpen","image","headphones","playRound","pin","star","chat","ar","model3d","home","clock","map","camera","music","question","people","crown","ship","church","tower","tree","ticket","access","landmark","sparkle","heart","flag","sun","water","key","route"];
// the wall's vocabularies' glyphs (call 72 R1): the categories' anchor and bridge (they were the wall canvas's own drawings) and the
// condition steps' badges (Altered a tilde, Damaged a crack, Ruin broken columns, Lost a house of dots: only its trace is left; Intact the
// check). Lost is never the close mark: on the card it would read as the close button
Object.assign(UI_ICONS,{anchor:'<circle cx="12" cy="5.8" r="2.2"/><path d="M12 8v13M8 11.5h8M4.5 14a7.5 7.5 0 0 0 15 0"/>',bridge:'<path d="M2.5 9h19M3.5 9v12M20.5 9v12M3.5 16a4.25 4.25 0 0 1 8.5 0v5M12 21v-5a4.25 4.25 0 0 1 8.5 0"/>',
 tilde:'<path d="M4 13c2.5-3.2 5-3.2 8 0s5.5 3.2 8 0"/>',crack:'<path d="M13.5 3l-3.5 6.5 4 3-3.5 5.5 1 3"/>',ruins:'<path d="M5 20h14M8 20v-8M12 20v-4.5M16 20v-10"/>',gone:'<circle cx="5" cy="20" r=".8"/><circle cx="9.7" cy="20" r=".8"/><circle cx="14.3" cy="20" r=".8"/><circle cx="19" cy="20" r=".8"/><circle cx="5" cy="15.3" r=".8"/><circle cx="19" cy="15.3" r=".8"/><circle cx="5" cy="10.6" r=".8"/><circle cx="19" cy="10.6" r=".8"/><circle cx="8.5" cy="7.3" r=".8"/><circle cx="15.5" cy="7.3" r=".8"/><circle cx="12" cy="4" r=".8"/>'});
// Feedback's answers (merge P6.4, M13: line icons of the set, never colour emoji): a thumb up and a thumb down
Object.assign(UI_ICONS,{thumbUp:'<path d="M7.5 10.5v9.5M7.5 10.5l3.6-6.3c.4-.7 1.2-1 1.9-.7 1 .4 1.4 1.5 1.1 2.5l-.9 3h4.4c1.3 0 2.2 1.2 1.9 2.4l-1.6 6.6c-.2.9-1 1.5-1.9 1.5H7.5M7.5 10.5H4.5v9.5h3"/>',
  thumbDown:'<path d="M16.5 13.5V4M16.5 13.5l-3.6 6.3c-.4.7-1.2 1-1.9.7-1-.4-1.4-1.5-1.1-2.5l.9-3H6.4c-1.3 0-2.2-1.2-1.9-2.4l1.6-6.6c.2-.9 1-1.5 1.9-1.5h8.5M16.5 13.5h3V4h-3"/>'});
// the app screens' glyphs (merge P4.3: You in the action bar, the album)
Object.assign(UI_ICONS,{user:'<circle cx="12" cy="8.5" r="3.8"/><path d="M4.8 20a7.2 7.2 0 0 1 14.4 0"/>',grid:'<rect x="4" y="4" width="6.5" height="6.5" rx="1.2"/><rect x="13.5" y="4" width="6.5" height="6.5" rx="1.2"/><rect x="4" y="13.5" width="6.5" height="6.5" rx="1.2"/><rect x="13.5" y="13.5" width="6.5" height="6.5" rx="1.2"/>'});
// the glyphs the hand-drawn inline svgs became (the device buttons, the guide's camera and no-voice marks, the way arrow)
Object.assign(UI_ICONS,{phone:'<rect x="7" y="2.5" width="10" height="19" rx="2.2"/><path d="M11 5h2"/>',tablet:'<rect x="4.5" y="2.5" width="15" height="19" rx="2"/><path d="M11 19h2"/>',
  cameraOff:'<path d="M8.8 5.2h6.4l1.5 2.5h3a1.5 1.5 0 0 1 1.5 1.5v8.7a1.5 1.5 0 0 1-1.5 1.5H3.8a1.5 1.5 0 0 1-1.5-1.5V9.2a1.5 1.5 0 0 1 1.5-1.5h3z"/><circle cx="12" cy="13.5" r="3.7"/><path d="M3.5 3.5l17 17"/>',
  chatOff:'<path d="M4 5h16v10H9l-5 4z"/><path d="M5 3.5L19 18.5"/>',navArrow:'<path d="M12 3l6.5 15.5L12 15l-6.5 3.5z"/>'});
// the glyphs this set added for the card's states and panels (P3.3b2), listed in the ThemeAsset's additions for Unity's CardIcons
var UI_ICON_NEW=["anchor","bridge","tilde","crack","ruins","gone","list","frame","people","compass","expert","down","pause","stop","prev","next","mute","keyboard","send","all","lines","wave","back10","fwd10","again","chat","eye","help","try","sparkles","user","grid","thumbUp","thumbDown","phone","tablet","cameraOff","chatOff","navArrow","ar-off","ar-alert","ar-lost","ar-look","ar-error","model3d"];
// One icon (currentColor, the theme's icon line); mod "fill": the glyph filled as well (the dock's transport, the ✦ mark, the quiz star);
// px: a use's own size (the section icons' 14-48, as their sicon() had it; Unity: the VectorImage element's size)
function uiIcon(k,mod,px){return'<svg class="ts-icon'+(mod?" ts-icon--"+mod:"")+'" viewBox="0 0 24 24"'+(px?' style="width:'+px+'px;height:'+px+'px"':"")+' aria-hidden="true">'+(UI_ICONS[k]||"")+'</svg>'}

/* One icon as a canvas path (the wall's markers: the same glyph as uiIcon, read from its markup: its paths, circles and rounded rects on
   the 24 grid; stroked by the caller). Unity: the same SVG imported as a VectorImage sprite */
var uiIconPaths={};
function uiIconPath(k){if(uiIconPaths[k])return uiIconPaths[k];var P=new Path2D(),src=UI_ICONS[k]||UI_ICONS.question,el=/<(path|circle|rect)\s([^>]*)>/g,m;
  while((m=el.exec(src))){var a={},at=/([\w-]+)="([^"]*)"/g,q;while((q=at.exec(m[2])))a[q[1]]=q[2];var n=function(x){return parseFloat(a[x])||0};
    if(m[1]==="path")P.addPath(new Path2D(a.d));else if(m[1]==="circle"){P.moveTo(n("cx")+n("r"),n("cy"));P.arc(n("cx"),n("cy"),n("r"),0,Math.PI*2)}else P.roundRect(n("x"),n("y"),n("width"),n("height"),n("rx"))}
  return(uiIconPaths[k]=P)}

/* ----- the kit page (Lab only: App › Design system's demo; W's kit pages) ----- */
// One variant with its name under it
function kitState(html,label){return'<div class="ts-kit__state">'+html+'<small>'+esc(label)+'</small></div>'}
// A row of variants, under a small heading
function kitRow(title,html,cls){return'<div class="ts-kit__group">'+(title?'<p class="ts-kit__label">'+esc(title)+'</p>':"")+'<div class="ts-kit__row'+(cls?" "+cls:"")+'">'+html+'</div></div>'}
// What a component's options are now (its kit section's line)
function kitOptLine(id){var sp=COMPONENTS[id];return(sp.options||[]).map(function(op){var v=compOpt(id,op.key),i=op.values.indexOf(v);return op.label+": "+(op.labels[i]||v)}).join(" · ")}
// One component's section of the kit page
function kitSection(id){var sp=COMPONENTS[id];return'<section class="ts-kit__comp" data-comp="'+id+'"><div class="ts-kit__name"><b>'+esc(sp.name)+'</b><small>'+esc(kitOptLine(id))+'</small></div>'+sp.kit()+'</section>'}
// The kit page: every component in its states, family by family
function kitScreen(){var r=profileNow();
  return'<div class="ts-kit"><div class="ts-kit__head"><small>Design system · Lab</small><b>Components</b><span>'+esc(r.style.charAt(0).toUpperCase()+r.style.slice(1)+" · "+r.mode)+'</span></div>'+
    COMP_FAMILIES.map(function(f){var ids=COMP_ORDER.filter(function(id){return COMPONENTS[id].family===f[0]});return ids.length?'<h2 class="ts-kit__fam">'+esc(f[1])+'</h2>'+ids.map(kitSection).join(""):""}).join("")+'</div>'}
screenDef("kit",{name:"The design system's components (Lab only)",draw:kitScreen});
// Redraw one component's section in place (a tap on the kit changes only its part)
function kitRedraw(id){var s=scr.querySelector('.ts-kit__comp[data-comp="'+id+'"]');if(s)s.outerHTML=kitSection(id)}
/* a tap on a part of the kit: its component's act(el) changes ui.kit and says which sections to redraw */
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-kit]");if(!t||!scr.contains(t))return;var q=t.dataset.kit.split(":"),sp=COMPONENTS[q[0]];if(!sp||!sp.act)return;
  e.preventDefault();var again=sp.act(q[1],t,e)||[q[0]];again.forEach(kitRedraw)});
/* the self-test's signature: the kit page reaches the phone */
on("modelSig.before",function(cx){var un=viewAs("kit");cx.kit=kitScreen();un()});on("modelSig.sig",function(s,cx){return s+cx.kit});
