/* Surfaces (merge P3.2; COMPONENT_MAP §2.1 rows 10-13; W's dsPanel / dsPhoto, .ds-sheet, .ds-top, .ds-dialog). The panel's kinds are
   glass (over the camera), solid (cards, sheets, dialogs), photo (words on the fixed shade) and ink (always dark, B's Ink glass: F13); dark
   panels may carry Aurora's light (F14, dark mode only); a panel may point at the part it explains (F15). The sheet has W's stops and
   grabber (36 x 5, call 15 E4), the scrim (--ts-scrim) behind it at Full; the top bar its back, title (large or inline) and close, over a
   fade or the glass band (B's top band); the dialog a title, words and one or two actions over the scrim. The layers' order is the
   theme's D9 scale (Lab only). Unity: Components/PanelView (new), a host-free SheetView (PoiCardSheetView uses it), PageTopBar with the
   band's surface, Components/DialogView (new; CardMenuOverlay's scrim and panel). */
var KIT_SURF={relig:T("Religious · lost in 1755","Religioso · perdido em 1755"),church:T("Twin-tower church","Igreja de duas torres"),
  churchLine:T("A baroque church on the river square, lost in the 1755 earthquake.","Uma igreja barroca na praça do rio, perdida no terramoto de 1755."),
  glassT:T("Glass","Vidro"),glassL:T("Floats over the camera.","Flutua sobre a câmara."),solidT:T("Solid","Sólido"),solidL:T("Cards, sheets and dialogs.","Fichas, painéis e diálogos."),
  azu:T("Azu","Azu"),azuL:T("The palace stood here for 250 years.","O paço esteve aqui 250 anos."),tap:T("Tap to open its story","Toque para abrir a história"),
  para:T("The walls were lined with azulejos from Seville.","As paredes eram forradas de azulejos de Sevilha."),term:T("Azulejo: a painted, glazed tile.","Azulejo: um ladrilho pintado e vidrado."),
  sheetT:T("The Ribeira Palace","O Paço da Ribeira"),sheetL:T("Tap the grabber: Peek, Half, Full","Toque na pega: Espreitar, Metade, Total"),stories:T("Stories","Histórias"),
  palace:T("The Ribeira Palace","O Paço da Ribeira"),crumb:T("Stories","Histórias"),showD:T("Show a dialog","Mostrar um diálogo"),dT:T("Stop the tour?","Parar a visita?"),
  dL:T("You can start again from this stop later.","Pode recomeçar desta paragem mais tarde."),stop:T("Stop","Parar"),dDel:T("Delete this route?","Apagar este percurso?"),dDelL:T("Its stops and notes go too. This cannot be undone.","As paragens e as notas também. Não se pode desfazer."),del:T("Delete","Apagar"),keep:T("Keep going","Continuar"),close:T("Close","Fechar"),back:T("Back","Voltar"),settings:T("Settings","Definições"),close:T("Close","Fechar"),story:T("Story","História"),save:T("Save","Guardar")};

/* ----- Panel ----- */
componentDef("panel",{name:"Panel",family:"surfaces",cls:"ts-panel",unity:"PanelView (new): glass is the dense tint until the camera-blur shader exists (_4.1.7 §3.2)",
  /* call 28 G36 (V7d3: the light is the Glass material's Aurora option, 1.2.10): only the uses that take it (lit: the guide's panel and
     teleprompter, guide/panel-look.js) show it; every other panel is None */
  options:[fxPickOption("enter","enter_panel","Entrance"),{key:"popup",label:"Popup material",source:"materials",wears:["solid","glass","ink"],def:"solid",
      help:"The popup: a panel anchored to the part it explains (a term's definition, F15), as one of 1.2.10's materials: Solid (the default), Glass or Ink. A use that names its own material keeps it. + New… opens Materials."},
    {key:"inCard",label:"Inside a card",values:["flat","raised"],labels:["Flat","Raised"],def:"flat",
      help:"A solid panel inside a card or a block (a block's facts, a quote box). Flat: the second surface, no rim and no shadow, so a block never stacks card on card (call 24 G10; Playful's own rule: nested panels sit flat). Raised: the rim and the raised shadow, as a panel on its own."}],
  props:[["kind","its material, a key of 1.2.10's (glass / solid / scrim: the photo card / ink, F13); an anchored panel (the popup) without one takes the Popup material"],["lit","a use that takes the dark panels' light (the guide's panel and teleprompter: Materials › Glass › Aurora); every other panel is None (G36)"],["anchor","points at the part it explains (F15)"],["nested","inside a card or a block (the host says so): Inside a card applies"],["content","art (an icon or the mascot, first), eyebrow, title, words, buttons"]],
  // p: {kind, lead (html: an icon or the mascot, first), eyebrow, title, body, pic, anchor, nested, html (more inside), attrs (the host's hooks),
  //    hook (its class names), bare (the host's parts straight inside the panel, no padded column: a panel the host lays out itself)}
  html:function(p){var k=p.kind||(p.anchor?compOpt("panel","popup"):"solid");
    return'<div class="'+compCls("panel",[k,p.anchor?"anchor":"",p.nested?"nested":"","light-"+panelLight(p)],p)+'"'+(k==="scrim"&&p.pic?' style="background-image:url('+p.pic+')"':"")+(p.attrs||"")+'>'+(k==="scrim"?'<span class="ts-panel__shade"></span>':"")+
      (p.bare?(p.html||"")+'</div>':'<div class="ts-panel__in">'+(p.lead?'<span class="ts-panel__lead">'+p.lead+'</span>':"")+(p.eyebrow?'<small class="ts-panel__eyebrow">'+esc(p.eyebrow)+'</small>':"")+(p.title?'<b class="ts-panel__title">'+esc(p.title)+'</b>':"")+(p.body?'<p class="ts-panel__body">'+esc(p.body)+'</p>':"")+(p.html||"")+'</div></div>')},
  kit:function(){var P=function(p){return compHtml("panel",p)};
    return kitRow("Glass and solid",'<div class="ts-kit__pic" style="background-image:url('+mediaSrc("media:paco_gallery_3")+')">'+P({kind:"glass",title:L(KIT_SURF.glassT),body:L(KIT_SURF.glassL)})+'</div>'+P({kind:"solid",title:L(KIT_SURF.solidT),body:L(KIT_SURF.solidL),html:'<div class="ts-panel__btns">'+compHtml("button",{label:L(KIT_BTN.open)})+compHtml("button",{label:L(KIT_BTN.save),kind:"tonal"})+'</div>'}),"col")+
      kitRow("Photo card · words on the fixed shade",P({kind:"scrim",pic:mediaSrc("media:paco_hero"),eyebrow:L(KIT_SURF.relig),title:L(KIT_SURF.church),body:L(KIT_SURF.tap)}),"col")+
      kitRow("Ink, always dark (F13), as the guide's panel: it takes the Dark panels' light (G36)",P({kind:"ink",lit:true,title:L(KIT_SURF.azu),body:L(KIT_SURF.azuL)}),"col")+
      kitRow("Inside a card (call 24 G10)",'<div class="ts-kit__page">'+P({kind:"solid",nested:true,title:L(KIT_SURF.solidT),body:L(KIT_SURF.solidL)})+'</div>',"col")+
      kitRow("Anchored to a part (F15)",'<p class="ts-kit__para">'+esc(L(KIT_SURF.para))+'</p>'+P({anchor:true,body:L(KIT_SURF.term)}),"col")}});


/* ----- Card (round L2, E Q4: the L1c hand-off): one thing summed up, on Panel: its thumb, eyebrow, title, line and its actions (an
   item list's buttons, ActionRegistry). Layouts: tag (the words, its picture over them), summary (the thumb beside the words, its ✕ and
   its actions under them), tile (a pressable row: the Tile, components/lists.js). On tap's tag and its docked summary card take it with
   the On-tap look the developer picks (_6.14 R3); today they draw the same parts with their own hooks (world/on-tap.js) ----- */
componentDef("card",{name:"Card",family:"surfaces",cls:"ts-card",home:{node:"2.7",fo:"tap:looks"},unity:"CardView (Services/Runtime/Ui/Components/Surfaces/, new): on PanelView; its actions an ItemList over ActionRegistry (scope place or app)",
  options:[],
  props:[["layout","tag / summary / tile"],["kind","its panel's: glass / solid (a tile: the Tile's Surface)"],["thumb","its picture"],["eyebrow","a category or a kicker, with its icon"],["title","its name"],["line","one or two lines under it"],
    ["actions","its buttons: an item list's actions"],["close","a summary's ✕"],["thumbHtml, wordsHtml","a use's own picture part and words (On tap's composer: its picture in its shape, the place's words)"]],
  // p: {layout, kind, thumb (url), eyebrow, icon (an eyebrow's glyph), title, line, actions (html: the item list's buttons), close (true: its ✕),
  //    attrs, hook; a use with its own part names: thumbHook, wordsHook, lineTag}
  html:function(p){var lay=p.layout||"tag",th=p.thumbHtml!=null?p.thumbHtml:p.thumb?'<span class="ts-card__thumb'+(p.thumbHook?" "+p.thumbHook:"")+'" style="background-image:url('+p.thumb+')"></span>':"",
      words=p.wordsHtml!=null?p.wordsHtml:'<span class="ts-card__words'+(p.wordsHook?" "+p.wordsHook:"")+'">'+(p.eyebrow?'<small class="ts-card__eyebrow">'+(p.icon?uiIcon(p.icon):"")+esc(p.eyebrow)+'</small>':"")+
        '<b class="ts-card__title">'+esc(p.title)+'</b>'+(p.line?'<'+(p.lineTag||"span")+' class="ts-card__line">'+esc(p.line)+'</'+(p.lineTag||"span")+'>':"")+'</span>',
      close=p.close?compHtml("iconButton",{icon:"close",size:"s",kind:"plain",aria:L(KIT_SURF.close),attrs:p.closeAttrs,hook:"ts-card__close"+(p.closeHook?" "+p.closeHook:"")}):"",acts=p.actions?'<div class="ts-card__actions">'+p.actions+'</div>':"";
    // a tile is a pressable row (its root the Tile's button), never a panel
    if(lay==="tile")return'<button type="button" class="'+compCls("card",["layout-tile"],p)+'"'+(p.attrs||"")+'>'+th+words+'</button>';
    return compHtml("panel",{kind:p.kind||"glass",bare:true,attrs:p.attrs,hook:compCls("card",["layout-"+lay],{hook:p.hook}),
      html:(lay==="summary"?'<div class="ts-card__head">'+th+words+'</div>':th+words)+close+acts})},
  kit:function(){var acts=compHtml("iconButton",{icon:"lines",kind:"main",label:L(KIT_SURF.story),aria:L(KIT_SURF.story)})+compHtml("iconButton",{icon:"heart",label:L(KIT_SURF.save),aria:L(KIT_SURF.save)}),
      C=function(p){return compHtml("card",Object.assign({thumb:mediaSrc("media:paco_gallery_2"),eyebrow:L(KIT_SURF.relig),icon:"church",title:L(KIT_SURF.church),line:L(KIT_SURF.tap),actions:acts},p))};
    return kitRow("Tag: its picture, its words, its actions (On tap)",'<div class="ts-kit__pic" style="background-image:url('+mediaSrc("media:paco_gallery_3")+')">'+C({layout:"tag"})+'</div>',"col")+
      kitRow("Summary: the thumb beside the words, its ✕ (the docked card)",'<div class="ts-kit__pic" style="background-image:url('+mediaSrc("media:paco_gallery_3")+')">'+C({layout:"summary",close:true})+'</div>',"col")+
      kitRow("Tile: a pressable row (the Tile's Surface, drawn by the Tile)",compHtml("tile",{pic:mediaSrc("media:paco_gallery_2"),name:L(KIT_SURF.church),line:L(KIT_SURF.tap)}),"col")}});
/* ----- Sheet and grabber ----- */
var SHEET_STOPS=["peek","half","full"];
componentDef("sheet",{name:"Sheet and grabber",family:"surfaces",cls:"ts-sheet",unity:"SheetView (host-free, in Components/; PoiCardSheetView uses it); SheetStopRule's stops",
  options:[fxPickOption("enter","enter_panel","Entrance"),{key:"grabber",label:"Grabber",values:["on","off"],labels:["On","Off"],def:"off",help:"The handle on the sheet's top (36 x 5 pt in a 48 pt target, call 15 E4); a tap moves it one stop. Off (the default, WP-112): the sheet moves by its own controls and the card's header rises into the handle's strip."},
    {key:"opensAt",label:"Opens at",values:["peek","half","full"],labels:["Peek","Half","Full"],def:"half",help:"The stop a sheet opens at: Peek (its title row), Half, Full (the scrim behind it)."},
    compMaterialOption(["solid","glass","balloon"],"solid","What a sheet wears: Solid, the card's ground (the default), or Glass.")],
  /* V7b: its states: its rows, loading (the skeleton), empty, error (Try again); drawn in a small screen each */
  wearsAlways:true,
  variants:{states:["normal","loading","empty","error"]},
  cellWrap:function(h){return'<div class="ts-kit__screen ts-kit__screen--s">'+h+'</div>'},
  sample:function(v){var st=v.state,body=st==="loading"?compHtml("states",{}):st==="empty"?compHtml("states",{form:"empty",title:L(KIT_TYPE.emptyT)}):st==="error"?compHtml("states",{form:"error",title:L(KIT_MSG.failed),cta:compHtml("button",{label:L(KIT_MSG.retry),kind:"tonal",size:"s"})}):
      compHtml("list",{rows:[{lead:{icon:"bookOpen"},title:L(KIT_SURF.stories),trail:{chev:1}}]});return{stop:"full",title:L(KIT_SURF.sheetT),line:L(KIT_SURF.sheetL),body:body}},
  props:[["stop","peek / half / full"],["placed","sized by its stops (a panel's sheet) or placed by its host's stop rule (the card: SheetStopRule's top)"],["content","its title row (the head: the card's peek row), its rows"],
    ["grabber","over-media: over a picture at the sheet's top"],["foot","the band at its foot that holds what floats over it (a bar, a pin, the guide's button), so nothing floats over its words"]],
  // p: {stop, title, line, body (html), kit} | {part:"head", title, line, peek} | {part:"grab", over} (the grabber's inside: its bar)
  html:function(p){if(p.part==="head")return'<div class="ts-sheet__head'+(p.peek?" ts-sheet__head--peek":"")+'"><div><b>'+esc(p.title)+'</b><small>'+esc(p.line||"")+'</small></div>'+(p.trail||"")+'</div>';
    if(p.part==="grab")return'<i></i>';
    var st=p.stop||compOpt("sheet","opensAt"),grab=compOpt("sheet","grabber")==="on";
    return(st==="full"?'<span class="ts-sheet__dim"></span>':"")+'<div class="'+compCls("sheet",["sized",st],p)+'">'+(grab?'<button type="button" class="ts-sheet__grab" aria-label="'+esc(st)+'"'+(p.kit?' data-kit="sheet:next"':"")+'><i></i></button>':"")+
      compHtml("sheet",{part:"head",title:p.title,line:p.line,trail:compHtml("iconButton",{icon:"close",size:"s",aria:L(KIT_SURF.close),kit:p.kit?"sheetx":""})})+'<div class="ts-sheet__body">'+(p.body||"")+'</div></div>'},
  kit:function(){var st=ui.kit.sheet||compOpt("sheet","opensAt");
    return kitRow("Tap the grabber",'<div class="ts-kit__screen" style="background-image:url('+mediaSrc("media:paco_hero")+')">'+compHtml("sheet",{stop:st,title:L(KIT_SURF.sheetT),line:L(KIT_SURF.sheetL),kit:1,
      body:compHtml("list",{rows:[{lead:{icon:"bookOpen"},title:L(KIT_SURF.stories),trail:{chev:1}},{lead:{icon:"tour"},title:L(KIT_LIST.tours),trail:{chev:1}}]})})+'</div>',"col")},
  act:function(arg){ui.kit.sheet=SHEET_STOPS[(SHEET_STOPS.indexOf(ui.kit.sheet||compOpt("sheet","opensAt"))+1)%3];return["sheet"]}});
/* a sheet placed by its host (the card: #scr, its top set by the stop rule): the component's classes on the host's element, one per stop */
function sheetPlace(el,on,stop){["ts-sheet","ts-sheet--placed","ts-sheet--closed"].concat(SHEET_STOPS.map(function(s){return"ts-sheet--"+s})).forEach(function(c){el.classList.remove(c)});
  if(on)el.classList.add("ts-sheet","ts-sheet--placed","ts-sheet--"+stop)}

/* ----- Top bar ----- */
componentDef("topBar",{name:"Top bar",family:"surfaces",cls:"ts-topbar",unity:"PageTopBar (ts-page-bar*) with the band's surface (.poi-card__chrome-band, FadePainter)",
  options:[{key:"title",label:"Title",values:["large","inline"],labels:["Large, then compact","Compact, centred"],def:"large",help:"Large: the page's title under the bar in the display face. Compact: the title in the bar, centred."},
    {key:"surface",label:"Surface",values:["fade","glass"],labels:["Fade","Glass band"],def:"fade",help:"What the bar sits on: a fade into the page (Unity's top fade) or the glass band (the card's top band)."}],
  props:[["lead","back / close: the round button at its start (S 36 in the 48 pt target)"],["title","its words"],["crumb","the pages above it (breadcrumb)"],["trail","close / down (minimise) / none: the round button at its end (round V1b: settings left the card)"],["mid","over-media: html in the middle (the card's Screen ‖ Wall toggle)"],["pre","html before the trail button (the band's toggle)"],
    ["form","compact: the title in the bar whatever the option (a band that names the open point); screen: a screen's head (round L-dup: Explore, You, the album, Today's city), the title in the display face with its line under it, an optional back before it and close after it, on the page's ground (no option applies)"],
    ["line","form screen: the caption under the title"],["attrs","{lead, trail}: the host's own attributes on its buttons (its tap hooks)"],["surface","fade / glass (a use that has its own pick, the card's top band) / over-media (only its buttons, over a picture)"]],
  // p: {title, crumb (html), line, lead ("back" | "close" | "none"), trail ("close" | "settings" | "none"), form ("compact" | "screen"), surface, act: {lead, trail} (the host's data-act hooks), go: {lead} (the router's), aria: {lead, trail}, attrs: {lead, trail}, hook}
  html:function(p){var large=p.form!=="compact"&&compOpt("topBar","title")==="large",lead=p.lead||"back",trail=p.trail||"close",sf=p.surface||"",over=sf==="over-media",act=p.act||{},ar=p.aria||{},go=p.go||{},at=p.attrs||{};
    var btn=function(k,a,aria,g){return k==="none"?'<span class="ts-topbar__gap"></span>':compHtml("iconButton",{icon:k,size:"s",over:over,aria:aria||L(KIT_SURF[k]||KIT_SURF.close),act:a,go:g})},
      sbtn=function(k,aria,x){return compHtml("iconButton",{icon:k,aria:aria||L(KIT_SURF[k]||KIT_SURF.close),attrs:x||""})};
    /* a screen's head: one drawing for every screen page (its buttons the regular size, as the screens had them) */
    if(p.form==="screen"){var c=COMPONENTS.topBar.cls;return'<div class="'+c+" "+c+'--screen'+(p.line?"":" "+c+"--screen-one")+(p.hook?" "+p.hook:"")+'">'+(p.lead&&p.lead!=="none"?sbtn(p.lead,ar.lead,at.lead):"")+
      '<div class="ts-topbar__head"><b class="'+compCls("type",["display"])+'">'+esc(p.title||"")+'</b>'+(p.line?'<small class="'+compCls("type",["caption"])+'">'+esc(p.line)+'</small>':"")+'</div>'+
      (p.trail&&p.trail!=="none"?sbtn(p.trail,ar.trail,at.trail):"")+'</div>'}
    return'<div class="'+compCls("topBar",[sf==="glass"?"band-glass":sf==="fade"?"band-fade":sf,p.form==="compact"?"compact":""])+'"><div class="ts-topbar__bar">'+btn(lead,act.lead,ar.lead,go.lead)+
      '<span class="ts-topbar__mid">'+(over?(p.mid||""):large?(p.crumb?'<small>'+p.crumb+'</small>':""):p.crumb?'<small>'+p.crumb+'</small>':'<b>'+esc(p.title||"")+'</b>')+'</span>'+(p.pre||"")+btn(trail,act.trail,ar.trail)+'</div>'+
      (large&&!over?'<b class="ts-topbar__title">'+esc(p.title)+'</b>':"")+'</div>'},
  kit:function(){return kitRow("On a page",'<div class="ts-kit__page">'+compHtml("topBar",{title:L(KIT_SURF.palace),crumb:esc(L(KIT_SURF.palace)+" › "+L(KIT_SURF.crumb))})+'<p class="ts-kit__para">'+esc(L(KIT_SURF.churchLine))+'</p></div>',"col")+
    kitRow("A band naming the open point: compact, close and minimise",'<div class="ts-kit__page">'+compHtml("topBar",{title:L(KIT_SURF.palace),lead:"close",trail:"down",form:"compact",surface:"glass"})+'</div>',"col")+
    kitRow("A screen's head: the title, its line, close",'<div class="ts-kit__page">'+compHtml("topBar",{form:"screen",title:L(KIT_SURF.palace),line:L(KIT_SURF.crumb),trail:"close"})+'</div>',"col")+
    kitRow("Over a picture: its buttons only",'<div class="ts-kit__pic" style="background-image:url('+mediaSrc("media:paco_hero")+')">'+compHtml("topBar",{lead:"close",trail:"down",surface:"over-media"})+'</div>',"col")}});

/* ----- Dialog ----- */
componentDef("dialog",{name:"Dialog",family:"surfaces",cls:"ts-dialog",unity:"DialogView (new) on the overlay layer (CardMenuOverlay's scrim and panel)",
  options:[fxPickOption("enter","enter_panel","Entrance"),{key:"actions",label:"Actions",values:["side","stacked"],labels:["Side by side","Stacked"],def:"side",help:"Its one or two buttons: side by side at the end, or stacked full width (long words, text L)."},
    /* V7b, the chain: a panel picks configured components and a material */
    {key:"main",label:"Main button",source:"configured:button",def:"main",help:"The button its main action is drawn with (the last one: Keep going): one of 1.2.4's configured buttons (Primary by default). A Warning or Destructive dialog draws it in its own kind. + New… makes a named copy of the one picked and opens it in 1.2.4."},
    {key:"other",label:"Other button",source:"configured:button",def:"text",help:"The button its other action is drawn with (Stop, Cancel): one of 1.2.4's configured buttons (Text by default). + New… makes a named copy and opens it."},
    compMaterialOption(["solid","glass","balloon"],"solid","What a dialog wears: Solid (the default) or Glass.")],
  /* V7b: a dialog's kinds (Warning: a step that needs care; Destructive: it cannot be undone, its main button the danger fill) and its loading state (the main button's spinner) */
  wearsAlways:true,
  variants:{kinds:[["normal","Dialog","tonal"],["warning","Warning dialog","warning"],["destructive","Destructive dialog","destructive"]],states:["normal","loading"]},
  sample:function(v){return{inline:true,kind:v.kind,state:v.state,title:L(v.kind==="destructive"?KIT_SURF.dDel:KIT_SURF.dT),body:L(v.kind==="destructive"?KIT_SURF.dDelL:KIT_SURF.dL),actions:[{label:L(KIT_SURF.stop)},{label:L(v.kind==="destructive"?KIT_SURF.del:KIT_SURF.keep)}]}},
  props:[["title","its question"],["words","one or two lines"],["actions","one or two buttons; the last is the main one, the safe one"],["kind","normal / warning / destructive"],["state","loading: the main button's spinner"],["inline","Lab: drawn in place (a specimen), no scrim"]],
  // p: {title, body, actions:[{label, kind (a host's own kind), kit}], kind, state, inline}
  html:function(p){var n=p.actions.length,dk=p.kind==="warning"||p.kind==="destructive"?p.kind:"";
    return(p.inline?"":'<span class="ts-dialog__scrim"></span>')+'<div class="'+compCls("dialog",[p.inline?"inline":"",dk],{})+'" role="dialog" aria-modal="true"><b class="ts-dialog__title">'+(dk?'<span class="ts-dialog__mark">'+uiIcon("alert")+'</span>':"")+esc(p.title)+'</b><p class="ts-dialog__body">'+esc(p.body)+'</p>'+
    '<div class="ts-dialog__actions">'+p.actions.map(function(a,i){var main=i===n-1,c=compPickProps("dialog",main?"main":"other");
      return compHtml("button",{label:a.label,kind:a.kind||(main&&dk?dk:c.kind),context:c.context,state:main&&p.state==="loading"?"loading":"",kit:a.kit,width:compOpt("dialog","actions")==="stacked"?"full":""})}).join("")+'</div></div>'},
  kit:function(){return kitRow("Tap to show it",'<div class="ts-kit__screen">'+compHtml("button",{label:L(KIT_SURF.showD),kind:"tonal",kit:"dialog"})+
    (ui.kit.dialog?compHtml("dialog",{title:L(KIT_SURF.dT),body:L(KIT_SURF.dL),actions:[{label:L(KIT_SURF.stop),kit:"dialog"},{label:L(KIT_SURF.keep),kit:"dialog"}]}):"")+'</div>',"col")}});
/* the kit's dialog opens and closes from its buttons (the button component's act names the dialog) */
on("kit.button",function(arg){if(arg==="dialog"){ui.kit.dialog=!ui.kit.dialog;return["dialog"]}});
on("kit.iconButton",function(arg){if(arg==="sheetx"){ui.kit.sheet="peek";return["sheet"]}});

/* ----- Materials (V7a, the design system's chain: Tokens -> Elements -> Components; V7 block 6): the named surfaces a style, a component
   and a domain pick by name, each defined once: its tokens (the theme's, per style x mode: core/theme.js), its class where it is one, who
   uses it, its Unity path. A new look of a ground is a new material here, never a property of the domain. App › 1.2 Styles › Materials
   lists them. Unity: ThemeAsset.surfaces (PROPOSED: a SurfaceStyle list; the USS generator writes .ts-mat-<key>) ----- */
var MATERIALS=[
  {key:"glass",name:"Glass",cls:"ts-mat-glass",glass:true,tokens:["--ts-glass-tint","--ts-glass-opacity","--ts-glass-over","--ts-glass-over-ink","--ts-glass-over-edge","--ts-glass-volume","--ts-glass-drop","--ts-glass-over-shadow","--ts-app-glass-blur"],
    parts:"--raised (the rim and the fitted lift: --lift-s, --lift-m, the large by default), --edge (a bordered piece's edge); --read is the one density (V7c). Its options (D.app.materials.glass, declared in opts): Volume, Cloud (its density between two values, still), Aurora (the guide's dark panels), Cloud drift",
    uses:"the action bar, the search, the pointers, the Mini, the AR panel, the card on the wall (one class: ts-mat-glass)",
    opts:[{key:"volume",label:"Volume",values:["on","off"],labels:["On","Off"],def:"on",help:"A line with shine on top, a soft shade at the foot and an edge shadow fitted to the piece (a faint hairline, a contact and an ambient shadow), on every glass piece and on the style's solid panels over the picture, so a piece stands off the wall without a denser glass (V7j). Unity: the line and the hairline = border colours, the shade = one gradient sprite, the shadow = one blurred 9-slice sprite (Import)."},
      {key:"cloud",label:"Cloud",values:["off","on"],labels:["Off","On"],def:"off",help:"The glass's density varies in soft, still patches between the two values below, so the camera reads as patches, not a picture behind a pane. Off by default. Unity: a UI Shader Graph material (Build, a spike)."},
      {key:"cloudLo",label:"Cloud from",slider:[0.5,1,0.01],def:0.88,when:["cloud","on"],help:"The cloud's thinnest density (linear). The words' contrast stands on it: keep it at the readability floor or above."},
      {key:"cloudHi",label:"Cloud to",slider:[0.5,1,0.01],def:0.98,when:["cloud","on"],help:"The cloud's densest patches (linear)."},
      {key:"drift",label:"Cloud drift",values:["off","on"],labels:["Off","On"],def:"off",when:["cloud","on"],help:"The cloud slides slowly (about 10 px a second); still under Reduce Motion. Off by default."},
      {key:"aurora",label:"Aurora",values:["on","off"],labels:["On","Off"],def:"on",help:"In dark mode the guide's panels (its open panel, the Mini, the teleprompter) carry a slow coloured light drifting behind the words, its two lights capped so the words keep 7:1 (call 15 B27 / B28). Off: the panel alone. Never in light mode, where it would only tint; every other panel never takes it. Unity: a gradient sprite under the words (Import)."}],unity:"colour with alpha (Native, linear blend) + the rim; the lift a 9-slice sprite (Import); no blur behind a panel (V6)"},
  {key:"solid",name:"Solid",cls:"ts-panel--solid",tokens:["--ts-panel","--ts-hair","--ts-elevation-2"],uses:"sheets, the card, dialogs (the Panel's solid kind)",unity:"Native + a 9-slice shadow sprite"},
  {key:"ink",name:"Ink",cls:"ts-panel--ink",tokens:["--ts-system-bg","--ts-system-ink","--ts-system-ink-2"],uses:"app-state notices, tips (the Panel's ink kind)",unity:"Native"},
  {key:"balloon",name:"Balloon",cls:"ts-mat-balloon",tokens:["--ts-mat-balloon","--ts-mat-balloon-2","--ts-outline","--ts-outline-width","--ts-shadow-hard","--ts-lip-m","--ts-shine","--ts-wobble"],
    uses:"the Balloons style's pieces (their drawn frames, solid and opaque), On tap's balloon body and its bunch (2.7); a component's Material pick (ts-mat-balloon: the balloon's face, the line, the hard lip)",
    /* round V7d: its options (D.app.materials.balloon). Outline: the frames drawn from the tokens (components/frames.js) or W's hand-drawn
       pieces (frames.css); the fun touches, each on its own element where it fits (the card's tape: card/chrome.css; the place's sign post:
       world/wall-labels.css), their colours Paper's and Wood's */
    opts:[{key:"outline",label:"Outline",values:["hand","brush","gen","w"],labels:["Hand-drawn","Brush","Generated","Hand-drawn W"],def:"hand",help:"The pieces' drawn frames, drawn from this style's tokens in both modes. Hand-drawn (the default): a wavy line, thin to thick, with a few short breaks. Brush: bigger thin-thick swings, no breaks (heavier on small buttons). Generated: an even line over the wobbling edge. Hand-drawn W: W's 17 pieces as they were. Unity: 9-slice sprites either way (Import)."},
      {key:"lineLo",label:"Line thin",slider:[0.3,1,0.02],def:0.62,when:["outline","hand"],help:"Hand-drawn's thinnest point along the line, a share of the line's width (Brush and Generated keep their own). Unity: TsRoughFrame widthLo."},
      {key:"lineHi",label:"Line thick",slider:[1,2,0.02],def:1.32,when:["outline","hand"],help:"Hand-drawn's thickest point along the line, a share of the line's width. Unity: TsRoughFrame widthHi."},
      {key:"lineBreaks",label:"Line breaks",slider:[0,3,0.25],def:1,when:["outline","hand"],help:"How often the Hand-drawn line breaks: short gaps per 300 px of edge (0: never). Unity: TsRoughFrame breakRate."},
      {key:"volume",label:"Volume",values:["on","off"],labels:["On","Off"],def:"on",help:"Every Balloon piece gets its volume: a painted shine (one per piece, its size and angle its own) and, on the Balloon material, a soft shade along its foot. Off: flat faces. Unity: TsRoughFrame shine + shade."},
      {key:"tape",label:"Tape on the card",values:["on","off"],labels:["On","Off"],def:"on",help:"A strip of paper tape holds the card's top corner, as on a scrapbook page (Paper's tape colour). Unity: a VectorImage, rotated (Import)."},
      {key:"catdot",label:"Category dot on names",values:["on","off"],labels:["On","Off"],def:"on",help:"The places' names on the wall and the pointers to places off the screen carry their category's colour dot, ringed in the tag's ink (a category, never a status). Unity: WallLabelView and PointerView's dot, a VectorImage (Native)."},
      {key:"post",label:"Sign post on a place",values:["selected","off"],labels:["The chosen place","Off"],def:"selected",help:"The chosen place's name on the wall hangs on a little wooden sign post (Wood's colours); the other names stay plain, so the wall is never crowded. Unity: a 9-slice board + a post VectorImage (Import)."}],unity:"a drawn 9-slice + a VectorImage shine + Painter2D strings"},
  {key:"paper",name:"Paper",cls:"",tokens:["--ts-mat-paper","--ts-mat-paper-ink","--ts-mat-paper-ink-2","--ts-mat-paper-eye","--ts-mat-paper-frame","--ts-mat-paper-tape"],uses:"On tap's pinned note (2.7)",unity:"9-slice + a tape VectorImage + rotate"},
  {key:"wood",name:"Wood",cls:"",tokens:["--ts-mat-wood","--ts-mat-wood-2","--ts-mat-wood-edge","--ts-mat-wood-ink","--ts-mat-wood-ink-2","--ts-mat-wood-eye"],uses:"On tap's signpost (2.7)",unity:"9-slice with the grain + nail VectorImages"},
  {key:"brass",name:"Brass plaque",cls:"",tokens:["--ts-mat-brass","--ts-mat-brass-2","--ts-mat-brass-gold"],uses:"On tap's plaque and lectern (2.7)",unity:"9-slice"},
  {key:"scrim",name:"Photo scrim",cls:"ts-panel--scrim",tokens:["--ts-scrim-start","--ts-scrim-alpha","--ts-scrim-hero","--ts-hero-glow"],uses:"the photo card, On tap's Fan-out, the card's hero",unity:"TsMaskedImage + a 1x64 ramp"}];
// One material by its key, or undefined (a copy: its own record, the base's class, tokens and Unity path)
function materialOf(key){var m=MATERIALS.filter(function(x){return x.key===key})[0];if(m)return m;var c=D.app.materials[key],b=c&&c.base&&materialOf(c.base);return b?Object.assign({},b,{key:key,name:c.name,base:c.base,uses:"a copy of "+b.name+": worn by no part until a style picks it"}):undefined}
/* ----- round V7c: the materials' options, data (App › 1.2 Styles › Materials; Unity: ThemeAsset.surfaces' options, PROPOSED). Glass: Volume
   (the rim, the inner shadow, the drop: --ts-glass-volume, --ts-glass-drop; Unity 9-slice sprites, Import), Cloud (its density varies
   between cloudLo and cloudHi in soft patches, still; Unity: a UI Shader Graph material, Build, a spike only), Cloud drift (slow; still under
   Reduce Motion). + New material copies one: {base, name, its options}, read only until a style wears it (1.2.1 Tokens › Glass) ----- */
D.app.materials={};MATERIALS.forEach(function(m){if(m.opts){var o=D.app.materials[m.key]={};m.opts.forEach(function(x){o[x.key]=x.def})}});
// A material's options (a copy's own), or null for a material without options
// The dark panels' light of one panel use: Aurora when the use takes it (p.lit) and Glass's Aurora is on, else none (its class ts-panel--light-*)
/* Aurora is Glass's option only (DECISIONS V7g0): Balloons dark stays opaque, never lit */
function panelLight(p){return p&&p.lit&&profileNow().styleKey==="glass"&&(materialOpts("glass")||{}).aurora!=="off"?"aurora":"none"}
function materialOpts(key){return D.app.materials[key]||null}
// Every material: the registry's, then the copies
function materialAll(){return MATERIALS.concat(Object.keys(D.app.materials).filter(function(k){return D.app.materials[k].base}).map(materialOf).filter(Boolean))}
// The glass family: Glass and its copies (what a style may wear over the camera)
function materialGlassKeys(){return materialAll().filter(function(m){return m.glass}).map(function(m){return m.key})}
// The styles that wear a material (a glass one only where the style draws glass)
function materialWornBy(key){var m=materialOf(key);return themeStyles().filter(function(s){return themeStyleMaterial(s.key)===key&&(!m||!m.glass||themeGlassOwn(s.key,"light")!=null)})}
// Whether the style the phone shows wears a material (V7d3: a domain asks the material, never the style: the Balloon's drawn plates and strings)
function materialWornNow(key){return themeStyleMaterial(profileNow().style)===key}
function materialHandNow(){return materialWornNow("balloon")&&parseFloat(themeVar("--ts-wobble"))>0}
// A material option's value for the style the phone shows ("" when that style wears another material): the fun touches and the outline read it
function materialOptNow(key,opt){var o=materialWornNow(key)&&materialOpts(key);return o?o[opt]:""}
// A copy of a material (+ New material): its options copied, its own key from its name
function materialCopy(from,name){var k=String(name).toLowerCase().replace(/[^a-z0-9]+/g,"")||"material",b=k,n=1;while(materialOf(k))k=b+(++n);
  D.app.materials[k]=Object.assign(JSON.parse(JSON.stringify(D.app.materials[from]||{})),{base:materialOf(from)&&materialOf(from).base||from,name:name});return k}
/* the cloud (Lab: a tile of soft noise over the glass's lower density, each pixel's alpha the CSS alpha of its linear opacity between Lo and
   Hi; Unity: the UI Shader Graph material samples a 256² noise texture): written per glass style and mode with the theme's rules */
var MAT_CLOUD={};
function matCloudImg(tint,lo,hi){var key=tint+"|"+lo+"|"+hi;if(MAT_CLOUD[key])return MAT_CLOUD[key];var N=128,cv=document.createElement("canvas");cv.width=cv.height=N;var x=cv.getContext("2d");if(!x)return"none";
  var im=x.createImageData(N,N),c=themeRgba(tint)||[0,0,0,1],a0=themeRgba(themeGlassCss(tint,lo))[3],seed=7,rnd=function(){seed=(seed*16807)%2147483647;return seed/2147483647},v=new Float32Array(N*N),mn=9,mx=-9;
  [[4,1],[8,0.5],[16,0.25]].forEach(function(o){var n=o[0],g=[];for(var i=0;i<n*n;i++)g.push(rnd());for(var y=0;y<N;y++)for(var xx=0;xx<N;xx++){var fx=xx/N*n,fy=y/N*n,ix=Math.floor(fx),iy=Math.floor(fy),tx=fx-ix,ty=fy-iy,
      sx=tx*tx*(3-2*tx),sy=ty*ty*(3-2*ty),a=g[iy%n*n+ix%n],b=g[iy%n*n+(ix+1)%n],cc=g[(iy+1)%n*n+ix%n],d=g[(iy+1)%n*n+(ix+1)%n];v[y*N+xx]+=o[1]*((a*(1-sx)+b*sx)*(1-sy)+(cc*(1-sx)+d*sx)*sy)}});
  for(var i=0;i<N*N;i++){mn=Math.min(mn,v[i]);mx=Math.max(mx,v[i])}
  for(i=0;i<N*N;i++){var t=themeRgba(themeGlassCss(tint,lo+(hi-lo)*(v[i]-mn)/(mx-mn||1)))[3],e=a0>=1?0:Math.max(0,Math.min(1,(t-a0)/(1-a0)));im.data[i*4]=c[0];im.data[i*4+1]=c[1];im.data[i*4+2]=c[2];im.data[i*4+3]=Math.round(e*255)}
  x.putImageData(im,0,0);return MAT_CLOUD[key]="url("+cv.toDataURL("image/png")+")"}
on("theme.rules",function(css,root){themeStyles().forEach(function(s){var m=materialOpts(themeStyleMaterial(s.key));if(!m||m.cloud!=="on")return;D.theme.modes.forEach(function(md){var g=themeGlassAt(s.key,md.key);if(!g)return;
    var lo=Math.min(+m.cloudLo,+m.cloudHi),hi=Math.max(+m.cloudLo,+m.cloudHi),sel=root+".ts-style-"+s.key+".ts-mode-"+md.key+".ts-glass-cloud";
    css+=sel+"{--ts-glass-cloud-lo:"+themeCss(themeGlassCss(g.tint,lo),"colours")+";--ts-glass-cloud-img:"+matCloudImg(g.tint,lo,hi)+"}\n"+sel+".ts-sun-bright{--ts-glass-cloud-lo:var(--ts-glass-over);--ts-glass-cloud-img:none}\n"})});return css});
