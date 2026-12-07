/* Type and states (merge P3.2; COMPONENT_MAP §2.1 rows 20-21; W's type roles, ds.css:272-286, and dsEmpty / .ds-skel). The type roles:
   display 28, title 24, heading 20, body 16, label 16 bold, chip 15, caption 14, eyebrow 13 (never under the 13 pt floor), and the three a
   block needs (call 24 G3): label caps (13 bold, tracked capitals: a block's small heading), stat 34 (a big number), ornament 64 (a
   picture's placeholder initial, the quote mark); each a --ts-size-* token (the text step and Playful's sizes reach them); the title face is the look's. The states: loading (a skeleton, the
   tiles filling in, a spinner), empty (an icon disc, a title, words, a button). Unity: LineElement (ts-el-title / -eyebrow / -heading /
   -lede) and Components/StateView (new; the tiles loader on LookKit's TileRow). */
var KIT_TYPE={display:T("Lisbon, 1700","Lisboa, 1700"),title:T("Twin-tower church","Igreja de duas torres"),heading:T("Before the earthquake","Antes do terramoto"),
  body:T("A baroque church on the river square, lost in the 1755 earthquake.","Uma igreja barroca na praça do rio, perdida no terramoto de 1755."),label:T("Open the story","Abrir a história"),
  chip:T("Architecture","Arquitetura"),caption:T("3 walks · 20–40 min","3 passeios · 20–40 min"),eyebrow:T("Religious · lost in 1755","Religioso · perdido em 1755"),labelCaps:T("Condition","Estado"),stat:T("1755","1755"),ornament:T("P","P"),question:T("Which king moved the court to the river?","Que rei mudou a corte para o rio?"),
  emptyT:T("Nothing saved yet","Ainda nada guardado"),emptyL:T("Tap the heart on a place to keep it here.","Toque no coração de um lugar para o guardar aqui."),explore:T("Explore the wall","Explorar a parede")};
var TYPE_ROLES=[["display","Display · 28"],["title","Title · 24"],["heading","Heading · 20"],["body","Body · 16"],["label","Label · 16 bold"],["chip","Chip · 15"],["caption","Caption · 14"],["eyebrow","Eyebrow · 13"],["labelCaps","Label caps · 13 bold, tracked"],["stat","Stat · 34"],["ornament","Ornament · 64"],["question","Question · 19"]];

/* a word joined by a hyphen never breaks at its hyphen ("beira-rio", "Sé-Catedral"): the Type roles' rule for every title; takes escaped
   text, returns it with each such word in a no-break span (Unity: TextCore's <nobr> tag) */
function typeNoBreak(h){return String(h).replace(/[^\s<>&;]+(?:-[^\s<>&;]+)+/g,'<span class="ts-type--nobr">$&</span>')}
/* ----- Type roles ----- */
componentDef("type",{name:"Type roles",family:"type",cls:"ts-type",unity:"LineElement (ts-el-title / -eyebrow / -heading / -lede) and the theme's --ts-size-* tokens",
  options:[{key:"eyebrow",label:"Small labels",values:["caps","sentence"],labels:["Capitals","Sentence case"],def:{glass:"caps",balloons:"sentence"},varies:"design",
    help:"The eyebrow over a title and every group label (Label caps: Settings' groups, See it as, a block's small heading): spaced capitals (Premium), or sentence case (Playful's own pick: its rounded face reads better that way). 13 pt either way (call 25 G23)."},
    {key:"highlight",label:"Highlight",values:["off","brush"],labels:["Off","Brush"],def:{glass:"off",balloons:"brush"},varies:"design",
      help:"The one marked line of a screen (the card's eyebrow; a tag or a quote that asks for it) on a painted brush stroke in the Guide colour (Playful's own pick), or plain. One per screen, never on body text. Unity: the brush as a 9-slice sprite behind the label (Import)."}],
  props:[["role","display / title / heading / body / label / chip / caption / eyebrow / label caps / stat / ornament"],["words","its text"],["mark","the screen's one marked line: it takes the Highlight (ts-type--mark)"]],
  // p: {role, text, tag (the element: div by default; a group's label a small)}
  html:function(p){var t=p.tag||"div";return'<'+t+' class="'+compCls("type",[p.role,p.mark?"mark":""],p)+'">'+esc(p.text)+'</'+t+'>'},
  kit:function(){return'<div class="ts-kit__group">'+TYPE_ROLES.map(function(r){return'<div class="ts-type__sample"><small>'+esc(r[1])+'</small>'+compHtml("type",{role:r[0],text:L(KIT_TYPE[r[0]])})+'</div>'}).join("")+'</div>'+kitRow("Marked line (mark: the Highlight)",compHtml("type",{role:"eyebrow",text:L(KIT_TYPE.eyebrow),mark:true}),"col")}});

/* ----- States: loading and empty ----- */
componentDef("states",{name:"Loading and empty",family:"type",cls:"ts-state",unity:"StateView (new): card-preview__loading, card-image--unavailable, results-empty folded in; the tiles loader on LookKit's TileRow",
  options:[{key:"loading",label:"Loading",values:["skeleton","tiles","spinner"],labels:["Skeleton","Tiles","Spinner"],def:"skeleton",
    help:"What shows while a part loads. Skeleton: the layout to come, breathing (the default). Tiles: a row of azulejos filling in. Spinner: for a part with no layout to sketch (a 3D model, a panorama). Under Reduce Motion each stands still."},
    {key:"tiles",label:"Tiles",values:["azulejo","plain"],labels:["Azulejo","Plain"],def:"azulejo",help:"The tiles loader's tiles (call 25 G20): Azulejo, each tile the accent's azulejo on its wash (the default), or Plain, W's plain accent squares. Unity: five tinted sprites with a staggered scale; Plain the same with a square sprite."}],
  props:[["form","loading / empty / error (V7b: it failed, its mark, Try again)"],["look","a use's own loader (the card's state row): skeleton / tiles / spinner; else the option"],["shape","the skeleton's shapes: a list (default) / a card (a picture, then its lines and blocks)"],
    ["label","the words under a centred loader"],["empty","an icon, or art in its place (the mascot), a title, words, a button"]],
  // p: {form, icon, art (html in place of the icon disc), title, text, cta, look, shape, label}
  html:function(p){if(p.form==="empty"||p.form==="error")return'<div class="'+compCls("states",["empty",p.form==="error"?"error":""])+'"'+(p.form==="error"?' role="alert"':"")+'>'+(p.art?'<span class="ts-state__art">'+p.art+'</span>':'<span class="ts-state__disc">'+uiIcon(p.icon||(p.form==="error"?"alert":"heart"))+'</span>')+
      '<b>'+esc(p.title)+'</b>'+(p.text?'<p>'+esc(p.text)+'</p>':"")+(p.cta||"")+'</div>';
    var k=p.look||compOpt("states","loading"),card=k==="skeleton"&&p.shape==="card";
    var body=k==="tiles"?'<span class="ts-state__tiles"><i></i><i></i><i></i><i></i><i></i></span>':k==="spinner"?'<span class="ts-state__spin"></span>':
      card?'<i class="ts-state__hero"></i><span class="ts-state__page"><i class="ts-state__ey"></i><i class="ts-state__h"></i><i></i><i class="ts-state__short"></i><i class="ts-state__block"></i><i class="ts-state__block"></i></span>':
      [0,1].map(function(){return'<span class="ts-state__skel"><i class="ts-state__pic"></i><span><i></i><i></i></span></span>'}).join("");
    return'<div class="'+compCls("states",["loading",card?"card":"",p.label?"labelled":""])+'" role="status" aria-busy="true">'+body+(p.label?'<b class="ts-state__label">'+esc(p.label)+'</b>':"")+'</div>'},
  kit:function(){return kitRow("Loading",compHtml("states",{}),"col")+kitRow("Tiles (G20: the Tiles option)",compHtml("states",{look:"tiles"}),"col")+
    kitRow("Empty",compHtml("states",{form:"empty",title:L(KIT_TYPE.emptyT),text:L(KIT_TYPE.emptyL),cta:compHtml("button",{label:L(KIT_TYPE.explore),kind:"tonal"})}),"col")}});
