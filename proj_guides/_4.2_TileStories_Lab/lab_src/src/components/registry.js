/* The component registry (merge P3.2, COMPONENT_MAP.md §2-§5; Unity: Runtime/UI/Components/, one View class per component, its USS
   on the theme's tokens; the rule UiRenderTargetGuardTests: a component never names its host). The UI parts every screen and the card
   share, W's App design (merge plan §5 call 7) with the good B options merged in and the approved options of the component gate (call 17,
   F1-F30). A family module registers each of its components:
     componentDef(id, {name, family, unity, cls, parts, options:[{key, label, values, labels, def, varies, help}], props:[[name, values]],
       html(p), kit()})
   - options: what the author picks once for the app (App › Design system › Components, D.app.components.<id>.<key>; EDITOR_INDEX 1.2):
     each one a class on the part (ts-<cls>--<key>-<value>). An option that declares varies:["theme"] (EDITOR_INDEX §1.4, "may vary by")
     takes the look's own pick from the theme table (D.theme's look option, components: Playful's values), as the look picks its knobs.
   - cls: its root USS class (Unity's name); parts: other root classes it owns (the list's ts-row).
   - props: the declared properties a use sets (its kind, size, state, content: §1.4 "declared properties only"); every other value is
     the component's, read from the tokens.
   - html(p): the part for one use (p: its props); kit(): every variant and state, drawn on the kit page.
   The kit page (screen "kit", Lab only: W's Design system pages) shows every component in its states, in the order of the families; each
   option's row demo opens it there. Its runtime state (a chip toggled, the slider's value, the sheet's stop) is ui.kit. */
var COMPONENTS={},COMP_ORDER=[];
D.app.components={};
/* the families, in the kit page's order (W's kit pages) */
var COMP_FAMILIES=[["buttons","Buttons"],["chips","Chips"],["controls","Controls"],["lists","Lists and tiles"],["surfaces","Surfaces"],["messages","Messages, badges, progress"],["talk","Bubbles and choices"],["type","Type and states"],["media","Media"],["card","Card parts"]];
ui.kit={chips:[true,false,true,false],speed:1,seg:1,sw:[true,false],slide:0.46,fav:false,choice:-1,result:false,sheet:"",dialog:false,toast:false,done:false,count:0};
// Register one component: its spec, and its options' defaults in the author's table (set here only)
function componentDef(id,spec){spec.id=id;COMPONENTS[id]=spec;COMP_ORDER.push(id);var o=D.app.components[id]=D.app.components[id]||{};
  (spec.options||[]).forEach(function(op){if(!o.hasOwnProperty(op.key))o[op.key]=op.def})}
// One option's definition
function compOption(id,key){return(COMPONENTS[id].options||[]).filter(function(o){return o.key===key})[0]}
// The look's own pick of an option that varies by theme (undefined when it has none)
function compLookPick(id,key){var op=compOption(id,key),look=themeOption("look",profileNow().look),c=look&&look.components&&look.components[id];
  return op&&(op.varies||[]).indexOf("theme")>=0&&c&&c.hasOwnProperty(key)?c[key]:undefined}
// The value of one option the phone shows: the look's pick, else the author's
function compOpt(id,key){var p=compLookPick(id,key);return p!==undefined?p:D.app.components[id][key]}
// The part's option classes (one per option: ts-<cls>--<key>-<value>)
function compOptCls(id){var sp=COMPONENTS[id];return(sp.options||[]).map(function(op){return sp.cls+"--"+op.key+"-"+compOpt(id,op.key)}).join(" ")}
// A component's root classes: its own, its options', then the use's modifiers (ts-<cls>--<mod>, empty ones skipped)
function compCls(id,mods){var c=COMPONENTS[id].cls;return c+" "+compOptCls(id)+(mods||[]).filter(Boolean).map(function(m){return" "+c+"--"+m}).join("")}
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
var UI_ICONS={check:'<path d="M5 12.5l4.5 4.5L19 7.5"/>',close:'<path d="M6 6l12 12M18 6L6 18"/>',back:'<path d="M15 5l-7 7 7 7"/>',chev:'<path d="M9 5l7 7-7 7"/>',
  more:'<circle cx="5" cy="12" r="1.2"/><circle cx="12" cy="12" r="1.2"/><circle cx="19" cy="12" r="1.2"/>',play:'<path d="M8 5l11 7-11 7z"/>',add:'<path d="M12 5v14M5 12h14"/>',
  info:'<circle cx="12" cy="12" r="9"/><path d="M12 11v6M12 7.5v.5"/>',cloud:'<path d="M7 18h10a4 4 0 0 0 .5-8 6 6 0 0 0-11.4 1.6A3.3 3.3 0 0 0 7 18z"/>',
  tour:'<path d="M5 19c4-1 3-7 7-8s4-6 7-6"/><circle cx="5" cy="19" r="1.6"/><circle cx="19" cy="5" r="1.6"/>',sound:'<path d="M4 9h4l5-4v14l-5-4H4zM16.5 8.5a5 5 0 0 1 0 7"/>',
  star:'<path d="M12 3.5l2.6 5.3 5.8.8-4.2 4.1 1 5.8-5.2-2.7-5.2 2.7 1-5.8-4.2-4.1 5.8-.8z"/>',map:'<path d="M9 4L4 6v14l5-2 6 2 5-2V4l-5 2zM9 4v14M15 6v14"/>',
  heart:'<path d="M12 20 C 12 20 5 15.6 5 10 a4 4 0 0 1 7-2.6A4 4 0 0 1 19 10c0 5.6-7 10-7 10z"/>',book:'<path d="M5 5.5A2.5 2.5 0 0 1 7.5 3H19v15H7.5A2.5 2.5 0 0 0 5 20.5zM5 20.5V5.5"/>',
  mic:'<path d="M12 4a3 3 0 0 1 3 3v5a3 3 0 0 1-6 0V7a3 3 0 0 1 3-3zM6 11a6 6 0 0 0 12 0M12 17v3"/>',sliders:'<path d="M4 7h9M17 7h3M4 17h3M11 17h9"/><circle cx="15" cy="7" r="2"/><circle cx="9" cy="17" r="2"/>',pin:'<path d="M12 21C12 21 5.5 14.8 5.5 10a6.5 6.5 0 0 1 13 0c0 4.8-6.5 11-6.5 11z"/><circle cx="12" cy="10" r="2.4"/>',
  up:'<path d="M5 15l7-7 7 7"/>',spark:'<path d="M12 3l1.8 6.2L20 11l-6.2 1.8L12 19l-1.8-6.2L4 11l6.2-1.8z"/>',
  list:'<path d="M4 6h16M4 12h16M4 18h16"/>',frame:'<path d="M4 9V5h4M16 5h4v4M20 15v4h-4M8 19H4v-4"/>',
  people:'<circle cx="9" cy="8" r="3"/><circle cx="17" cy="9.5" r="2.5"/><path d="M3 20c0-3.6 2.7-6 6-6s6 2.4 6 6M15 20c0-2.8 1.1-4.5 2.8-4.5S21 17.2 21 20"/>',
  compass:'<circle cx="12" cy="12" r="9"/><path d="M15.5 8.5l-2 5-5 2 2-5z"/>',expert:'<circle cx="10.5" cy="10.5" r="6"/><path d="M15 15l5 5M10.5 8v5M8 10.5h5"/>',
  /* the guide's glyphs (P3.4a): the dock's transport and fields, the ✦ menu, the tour end */
  down:'<path d="M5 9l7 7 7-7"/>',pause:'<rect x="6.5" y="5" width="3.5" height="14" rx="1.2"/><rect x="14" y="5" width="3.5" height="14" rx="1.2"/>',stop:'<rect x="6" y="6" width="12" height="12" rx="2"/>',prev:'<path d="M6 5v14M19 5l-9 7 9 7z"/>',
  next:'<path d="M18 5v14M5 5l9 7-9 7z"/>',mute:'<path d="M4 9h4l5-4v14l-5-4H4zM17 9l4 6M21 9l-4 6"/>',keyboard:'<rect x="3" y="6" width="18" height="12" rx="2.5"/><path d="M7 10h.01M10 10h.01M13 10h.01M16 10h.01M7 14h10"/>',
  send:'<path d="M5 12h14M13 6l6 6-6 6"/>',all:'<path d="M7 10l5-5 5 5M7 14l5 5 5-5"/>',lines:'<path d="M4 7h16M4 12h16M4 17h10"/>',wave:'<path d="M4 10v4M8 6v12M12 3v18M16 7v10M20 10v4"/>',
  back10:'<path d="M4.9 8.6A9 9 0 1 1 3 12.6M3.6 3.8l1.3 4.8 4.8-1.2M9.4 9.4v6.2M15 9.4c1.3 0 2 1.4 2 3.1s-.7 3.1-2 3.1-2-1.4-2-3.1.7-3.1 2-3.1z"/>',
  fwd10:'<path d="M19.1 8.6A9 9 0 1 0 21 12.6M20.4 3.8l-1.3 4.8-4.8-1.2M8.4 9.4v6.2M14 9.4c1.3 0 2 1.4 2 3.1s-.7 3.1-2 3.1-2-1.4-2-3.1.7-3.1 2-3.1z"/>',
  again:'<path d="M4.5 12a7.5 7.5 0 1 0 2.2-5.3M4.5 4.5v4h4"/>',chat:'<path d="M5 6h14v9H9l-4 3.5z"/>',eye:'<path d="M3 12s3.5-6 9-6 9 6 9 6-3.5 6-9 6-9-6-9-6z"/><circle cx="12" cy="12" r="2.6"/>',
  help:'<circle cx="12" cy="12" r="8.5"/><path d="M9.6 9.6a2.5 2.5 0 1 1 3.4 2.3c-.7.3-1 .8-1 1.5v.4M12 16.6v.4"/>',try:'<path d="M4 7.5l1.8 1.8L9.2 6M12.5 8h7.5M4 15.5l1.8 1.8 3.4-3.3M12.5 16h7.5"/>',
  sparkles:'<path d="M11 3.2c.65 4.9 3.55 7.8 8.4 8.4-4.85.65-7.75 3.55-8.4 8.4-.65-4.85-3.55-7.75-8.4-8.4 4.85-.6 7.75-3.5 8.4-8.4ZM19 2.2c.25 1.45.95 2.15 2.4 2.4-1.45.25-2.15.95-2.4 2.4-.25-1.45-.95-2.15-2.4-2.4 1.45-.25 2.15-.95 2.4-2.4Z"/>'};
// the glyphs this set added for the card's states and panels (P3.3b2), listed in the ThemeAsset's additions for Unity's CardIcons
var UI_ICON_NEW=["list","frame","people","compass","expert","down","pause","stop","prev","next","mute","keyboard","send","all","lines","wave","back10","fwd10","again","chat","eye","help","try","sparkles"];
// One icon (currentColor, the theme's icon line); mod "fill": the glyph filled as well (the dock's transport, the ✦ mark, the quiz star)
function uiIcon(k,mod){return'<svg class="ts-icon'+(mod?" ts-icon--"+mod:"")+'" viewBox="0 0 24 24" aria-hidden="true">'+(UI_ICONS[k]||"")+'</svg>'}

/* ----- the kit page (Lab only: App › Design system's demo; W's kit pages) ----- */
// One variant with its name under it
function kitState(html,label){return'<div class="ts-kit__state">'+html+'<small>'+esc(label)+'</small></div>'}
// A row of variants, under a small heading
function kitRow(title,html,cls){return'<div class="ts-kit__group">'+(title?'<p class="ts-kit__label">'+esc(title)+'</p>':"")+'<div class="ts-kit__row'+(cls?" "+cls:"")+'">'+html+'</div></div>'}
// What a component's options are now (its kit section's line)
function kitOptLine(id){var sp=COMPONENTS[id];return(sp.options||[]).map(function(op){var v=compOpt(id,op.key),i=op.values.indexOf(v);return op.label+": "+(op.labels[i]||v)+(compLookPick(id,op.key)!==undefined?" (the look's)":"")}).join(" · ")}
// One component's section of the kit page
function kitSection(id){var sp=COMPONENTS[id];return'<section class="ts-kit__comp" data-comp="'+id+'"><div class="ts-kit__name"><b>'+esc(sp.name)+'</b><small>'+esc(kitOptLine(id))+'</small></div>'+sp.kit()+'</section>'}
// The kit page: every component in its states, family by family
function kitScreen(){var r=profileNow();
  return'<div class="ts-kit"><div class="ts-kit__head"><small>Design system · Lab</small><b>Components</b><span>'+esc(r.look.charAt(0).toUpperCase()+r.look.slice(1)+" · "+r.mode)+'</span></div>'+
    COMP_FAMILIES.map(function(f){var ids=COMP_ORDER.filter(function(id){return COMPONENTS[id].family===f[0]});return ids.length?'<h2 class="ts-kit__fam">'+esc(f[1])+'</h2>'+ids.map(kitSection).join(""):""}).join("")+'</div>'}
screenDef("kit",{name:"The design system's components (Lab only)",draw:kitScreen});
// Redraw one component's section in place (a tap on the kit changes only its part)
function kitRedraw(id){var s=scr.querySelector('.ts-kit__comp[data-comp="'+id+'"]');if(s)s.outerHTML=kitSection(id)}
/* a tap on a part of the kit: its component's act(el) changes ui.kit and says which sections to redraw */
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-kit]");if(!t||!scr.contains(t))return;var q=t.dataset.kit.split(":"),sp=COMPONENTS[q[0]];if(!sp||!sp.act)return;
  e.preventDefault();var again=sp.act(q[1],t,e)||[q[0]];again.forEach(kitRedraw)});
/* the self-test's signature: the kit page reaches the phone */
on("modelSig.before",function(cx){var un=viewAs("kit");cx.kit=kitScreen();un()});on("modelSig.sig",function(s,cx){return s+cx.kit});
