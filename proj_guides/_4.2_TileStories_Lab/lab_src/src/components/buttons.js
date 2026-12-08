/* Buttons (merge P3.2; COMPONENT_MAP §2.1 rows 1-2; W's dsBtn / dsIBtn, js/32_design.js:61-63). Unity: Components/ButtonView (new; the
   card's one shared .card-pill folded in) and Components/IconButtonView (new; the card's discs and the blocks' Play). Every value is a
   token (components/buttons.css); Playful draws them on its 9-slice frames (components/frames.css). */
var KIT_BTN={open:T("Open the story","Abrir a história"),save:T("Save","Guardar"),map:T("Map","Mapa"),seeAll:T("See all","Ver tudo"),skip:T("Skip","Saltar"),
  small:T("Small","Pequeno"),regular:T("Regular","Normal"),large:T("Large","Grande"),wall:T("Put it on the wall","Pôr na parede"),add:T("Add to my album","Juntar ao meu álbum"),
  added:T("Added","Juntado"),start:T("Start the guide · 3 min","Começar o guia · 3 min"),card:T("Card","Ficha"),here3d:T("3D here","3D aqui"),then:T("Then & now","Antes e agora"),
  play:T("Play","Ouvir"),close:T("Close","Fechar"),back:T("Back","Voltar"),fav:T("Favourite","Favorito")};

/* the role of each action (round L1b, R2 §2.1: colour = role): what Button colours paints it with (Soft by role: Story sky, Guide sun,
   Save coral, Media mint, Play grape; Accent: every action on the action ground). Unity: ActionDef.Role (the ActionRegistry's record) */
var ACTION_ROLES={card:"story",take:"story",story:"story",tour:"guide",guide:"guide",ask:"guide",save:"save",media:"media",then_now:"media",gallery:"media",model_screen:"media",pano:"media",quiz:"play",game:"play",play:"play"};
function actionRole(key){var a=typeof ACTION!=="undefined"&&ACTION[key];return a&&a.role||ACTION_ROLES[key]||""}
/* the lip (R2 §2.1, Duolingo's): Under, the face over a lip of its own colour's darker shade, straight down; a press sinks the face into it
   (--ts-duration-press) and lets it back up (--ts-duration-release); Down-right, the frame's ink shadow down and to the right (the
   9-slice sprites); None, flat. Its height is the look's (--ts-lip-s / -m / -l: Premium 0). Unity: ButtonView's lip child, a translate on :active */
var COMP_LIP={key:"lip",label:"Lip",values:["under","downright","none"],labels:["Under","Down-right","None"],def:{glass:"none",balloons:"under"},varies:"design",
  help:"What a button stands on. Under: a lip in its colour's darker shade straight under it; a press sinks the face into it in 70 ms and it comes back up in 220 ms (Playful). Down-right: the frame's ink shadow down and to the right. None: flat (Premium). The lip's height is the look's (S 3, M 4, L 6 in Playful; none in Premium)."};

/* ----- Button: one per kind of action; main is the one accent fill of a view (rule D5) ----- */
componentDef("button",{name:"Button",family:"buttons",cls:"ts-btn",unity:"ButtonView (new): a Button + ts-btn--<kind>--<size>; .card-pill folded in",
  options:[{key:"shape",label:"Shape",values:["pill","rounded"],labels:["Pill","Rounded"],def:"pill",
    help:"The corners of every button. Pill: half the height (Unity's --ts-pill-radius 24). Rounded: the theme's medium radius, which follows the wall's Roundness. Playful draws its own frame either way."},COMP_LIP,
    fxPickOption("press","press","Press motion"),fxPickOption("pressSound","tap_sound","Press sound"),fxPickOption("pressHaptic","press_haptic","Press haptic"),fxPickOption("enter","enter_content","Entrance"),
    compMaterialOption(["glass","solid","balloon"],{glass:"glass",balloons:"solid"},"What a Secondary, Quiet, Outline or Text button wears in the app chrome (over the camera): Glass, the light glass of every piece over the camera; Solid, the action buttons' opaque ground. Primary, Success, Warning and Destructive keep their fill there."),
    {key:"type",label:"Label type",source:"type",roles:["label","chip","caption"],def:"label",
     help:"The type role of a medium button's words, from 1.2.3 Type: Label (16 bold, the default), Chip (15) or Caption (14). Small and large buttons keep their size's. + New… opens Type."}],
  /* V7b: the kinds (their names in the Editor; the keys are Unity's classes), the states, the contexts; a filled kind keeps its fill in the chrome */
  variants:{kinds:[["main","Primary","main"],["tonal","Secondary","tonal"],["soft","Quiet","soft"],["outline","Outline","outline"],["text","Text","text"],["positive","Success","positive"],["warning","Warning","warning"],["destructive","Destructive","destructive"]],
    states:["normal","pressed","selected","disabled","focus","loading"],contexts:["content","chrome"]},
  wearKinds:["tonal","soft","outline","text"],
  sample:function(v){return{label:L(KIT_BTN.save),kind:v.kind,state:v.state==="selected"?"open":v.state==="normal"?"":v.state,context:v.context}},
  props:[["kind","main (Primary) / tonal (Secondary) / soft (Quiet) / outline / text / positive (Success: a yes that agrees, round L3g) / warning / destructive"],["context","content (a page, a sheet) / chrome (over the camera: it wears the Material)"],["size","S 40 / M 48 / L 56"],["icon","an icon before the words"],["width","fit its words / full (F1)"],
    ["state","pressed / disabled / focus / loading (a spinner beside its words, no press) / done (F2: the tonal ground, an accent ✓, the done words) / open (round L3b: its group is open or it is the current choice: bolder, a ring)"],["surface","over-media: on a picture (F29), chosen by the host"],["role","story / guide / save / media / play: its action's colour (Button colours)"]],
  // p: {label, kind, size, icon, width, state, over, kit, act (the host's hook: data-act), attrs (the host's data hooks), hook (its class names),
  //    after (the host's live child inside it: a countdown bar)}
  html:function(p){var st=p.state||"",kind=st==="done"?"done":p.kind||"main";
    return'<button type="button" class="'+compCls("button",[kind,p.size&&p.size!=="m"?p.size:"",p.width==="full"?"full":"",st&&st!=="done"?st:"",p.over?"over-media":"",p.role?"role":"",p.role?"role-"+p.role:"",p.context==="chrome"?"chrome":""],Object.assign({},p,{kind:kind}))+" "+fxPressCls("button")+'"'+(st==="disabled"?" disabled":"")+(st==="loading"?' aria-busy="true"':"")+(p.kit?' data-kit="button:'+p.kit+'"':"")+(p.act?' data-act="'+p.act+'"':"")+(p.attrs||"")+'>'+
      (st==="done"?'<span class="ts-btn__mark">'+uiIcon("check")+'</span>':st==="loading"?'<span class="ts-state__spin ts-state__spin--s" aria-hidden="true"></span>':p.icon?uiIcon(p.icon):"")+'<span>'+esc(p.label)+'</span>'+(p.after||"")+'</button>'},
  kit:function(){var b=function(p){return compHtml("button",p)},o=L(KIT_BTN.open);
    return kitRow("Main · one per view",kitState(b({label:o}),"Normal")+kitState(b({label:o,state:"pressed"}),"Pressed")+kitState(b({label:o,state:"disabled"}),"Disabled")+kitState(b({label:o,state:"focus"}),"Focused")+kitState(b({label:L(KIT_BTN.then),kind:"tonal",state:"open"}),"Open"))+
      kitRow("With an icon",kitState(b({label:L(KIT_BTN.save),kind:"tonal",icon:"heart"}),"Secondary")+kitState(b({label:L(KIT_BTN.map),kind:"outline",icon:"map"}),"Outline"))+
      kitRow("Sizes",kitState(b({label:L(KIT_BTN.small),size:"s"}),"S 40")+kitState(b({label:L(KIT_BTN.regular)}),"M 48")+kitState(b({label:L(KIT_BTN.large),size:"l"}),"L 56"))+
      kitRow("Width full (F1)",b({label:L(KIT_BTN.wall),width:"full"}),"col")+
      kitRow("Done (F2): tap it",b({label:L(ui.kit.done?KIT_BTN.added:KIT_BTN.add),kind:"tonal",icon:"add",state:ui.kit.done?"done":"",kit:"done"}))+
      kitRow("Over a picture (F29)",'<div class="ts-kit__pic" style="background-image:url('+mediaSrc("media:paco_hero")+')">'+b({label:L(KIT_BTN.start),size:"l",over:true,icon:"play"})+'</div>')},
  act:function(arg){var a=firstAnswer("kit.button",arg);if(a)return a;if(arg==="done")ui.kit.done=!ui.kit.done;return["button"]}});

/* round V1e: the status dot (the AR button; its panel's head): one part, its shape and mark say the status with its colour, never colour alone:
   ok filled (a slow pulse: alive), look half-filled (turning: looking), limited half-filled (still), gone filled with ! (a strong blink),
   error filled with ×, off a hollow ring (still). Reduce Motion and the Calm level: still, the shape alone. Unity: IconButtonView's dot
   VisualElement (USS class per status; the half a child under overflow hidden; the marks a 16 px sprite each; pulse, turn and blink
   scheduled scale, rotate and opacity: Native) */
var STATUS_DOTS=["ok","look","limited","gone","error","off"];
var STATUS_MARKS={gone:'<path d="M8 4.2v4.6M8 11.6v.2"/>',error:'<path d="M5.2 5.2l5.6 5.6M10.8 5.2l-5.6 5.6"/>'};
function statusDotHtml(st){return'<i class="ts-ibtn__dot ts-ibtn__dot--'+st+'" aria-hidden="true">'+(st==="look"||st==="limited"?'<i class="ts-ibtn__dot-half"></i>':"")+
  (STATUS_MARKS[st]?'<svg class="ts-ibtn__dot-mark" viewBox="0 0 16 16">'+STATUS_MARKS[st]+'</svg>':"")+'</i>'}
/* ----- Icon button: a disc in a 48 pt target; S 36 (the card's --ts-chrome-disc), M 44, L 52 (call 15 D1-D3) ----- */
componentDef("iconButton",{name:"Icon button",family:"buttons",cls:"ts-ibtn",unity:"IconButtonView (new): the card's discs (close, settings, menu), the page bar's back, the blocks' Play",
  options:[{key:"shape",label:"Shape",values:["circle","rounded"],labels:["Circle","Rounded square"],def:"circle",help:"The disc of every icon button. Rounded square: the theme's medium radius."},
    compMaterialOption(["glass","solid","balloon"],{glass:"glass",balloons:"solid"},"The disc of a Secondary icon button in the app chrome (its uses over the camera: the default). Glass: the app glass (blurred, or a dense tint with Glass Solid). Solid: the action button's opaque ground. A style may pick its own (Balloons: Solid)."),COMP_LIP],
  /* V7b: an icon button has no words, so no Text kind (Quiet is its words-free form); its uses sit in the chrome unless they say content */
  variants:{kinds:[["main","Primary","main"],["glass","Secondary","tonal"],["plain","Quiet","soft"],["outline","Outline","outline"],["text","Text","text"],["positive","Success","positive"],["warning","Warning","warning"],["destructive","Destructive","destructive"]],
    states:["normal","pressed","selected","disabled","focus","loading"],contexts:["chrome","content"],
    na:function(v){return v.kind==="text"?"An icon button has no words: Quiet is its words-free form":(v.kind==="plain"||v.kind==="outline")&&v.context==="chrome"?"Quiet and Outline sit on a panel (a player's transport), never straight over the camera":""}},
  sample:function(v){return{icon:"heart",aria:L(KIT_BTN.fav),kind:v.kind,state:v.state==="normal"?"":v.state,context:v.context==="content"?"content":""}},
  props:[["size","S 36 / M 44 / L 52, always in a 48 pt target"],["kind","glass (Secondary: the disc) / plain (Quiet: the glyph on its panel, no disc: a player's transport) / outline (a hairline ring) / main (Primary, F4: the one Play in view, the accent) / cta (AT-25: its normal face lit by the wall gold, raised) / positive / warning / destructive"],["context","chrome (the default: the disc wears the Material) / content (on a page: the tonal disc) / field (a field's own tool, the search's mic and Filters: Playful draws no ring, lip or ground round it, round V9L2)"],["state","pressed / selected (✓) / disabled / focus / loading (a spinner in place of its glyph) / more (+N) / open (round L3b: its sub-buttons are open or it is the current choice: a ring, its words bolder; kept while the group is open)"],
    ["label","words under it"],["status","round V1e: a status dot on the disc, its shape and mark and motion never colour alone: ok green filled with a slow pulse, look orange half-filled turning, limited orange half-filled still, gone red with ! blinking, error dark red with ×, off a hollow grey ring; the glyph stays the host's"],["surface","over-media: on a picture (F3), chosen by the host"]],
  // p: {icon, label (under it), aria, size, kind, state, more (words in the disc: +2, Aa), over, kit, act (the host's hook: data-act), go (the router's: data-go),
  //    attrs (the host's data hooks), hook (its class names), fill (the glyph filled: a transport mark)}
  html:function(p){var st=p.state||"";
    return'<button type="button" class="'+compCls("iconButton",[p.size&&p.size!=="m"?p.size:"",p.kind&&p.kind!=="glass"?p.kind:"",st,p.over?"over-media":"",p.role?"role":"",p.role?"role-"+p.role:"",p.context==="content"?"content":p.context==="field"?"in-field":""],p)+'" aria-label="'+esc(p.aria||p.label||p.icon)+'"'+(st==="selected"?' aria-pressed="true"':"")+(st==="disabled"?" disabled":"")+(st==="loading"?' aria-busy="true"':"")+(p.kit?' data-kit="iconButton:'+p.kit+'"':"")+(p.act?' data-act="'+p.act+'"':"")+(p.go?' data-go="'+p.go+'"':"")+(p.attrs||"")+'>'+
      '<span class="ts-ibtn__disc">'+(st==="loading"?'<span class="ts-state__spin ts-state__spin--s" aria-hidden="true"></span>':p.more?'<b>'+esc(p.more)+'</b>':uiIcon(p.icon,p.fill?"fill":""))+(st==="selected"?'<i class="ts-ibtn__mark">'+uiIcon("check")+'</i>':"")+(p.status?statusDotHtml(p.status):"")+'</span>'+(p.label?'<span class="ts-ibtn__label">'+esc(p.label)+'</span>':"")+'</button>'},
  kit:function(){var b=function(p){return compHtml("iconButton",p)};
    return kitRow("Actions · with their words",b({icon:"bookOpen",label:L(KIT_BTN.card)})+b({icon:"spark",label:L(KIT_BTN.here3d)})+b({icon:"tour",label:L(KIT_BTN.then)})+b({more:"+2",label:"+2"}))+
      kitRow("States",kitState(b({icon:"bookOpen"}),"Normal")+kitState(b({icon:"bookOpen",state:"pressed"}),"Pressed")+kitState(b({icon:"heart",state:ui.kit.fav?"selected":"",kit:"fav",aria:L(KIT_BTN.fav)}),"Selected: tap")+kitState(b({icon:"image",state:"open",label:L(KIT_BTN.then)}),"Open")+kitState(b({icon:"play",state:"disabled"}),"Disabled"))+
      kitRow("Sizes and the main kind (F4)",kitState(b({icon:"close",size:"s",aria:L(KIT_BTN.close)}),"S 36")+kitState(b({icon:"back",aria:L(KIT_BTN.back)}),"M 44")+kitState(b({icon:"sound",size:"l"}),"L 52")+kitState(b({icon:"play",size:"l",kind:"main",aria:L(KIT_BTN.play)}),"Main"))+
      kitRow("Plain and outline: on a panel (a player's transport)",kitState(b({icon:"prev",kind:"plain",fill:true}),"Plain")+kitState(b({icon:"keyboard",kind:"outline"}),"Outline")+kitState(b({more:"Aa",kind:"plain"}),"Words"))+
      kitRow("Status dot (V1e: the AR button; the glyph stays)",STATUS_DOTS.map(function(s){return kitState(b({icon:"ar",status:s,over:true,aria:s}),s)}).join(""))+
      kitRow("Over a picture (F3)",'<div class="ts-kit__pic" style="background-image:url('+mediaSrc("media:paco_gallery_2")+')">'+b({icon:"close",size:"s",over:true,aria:L(KIT_BTN.close)})+b({icon:"more",size:"s",over:true})+'</div>')},
  act:function(arg){var a=firstAnswer("kit.iconButton",arg);if(a)return a;if(arg==="fav")ui.kit.fav=!ui.kit.fav;return["iconButton"]}});
