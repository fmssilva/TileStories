/* Card parts (merge P3.3a; COMPONENT_MAP §2.1 row 19 and §2.2, "B kept, redrawn on the tokens"): the parts only a card uses, W having no
   part for their role (the nav bar is W's dsNavBar with B's options merged). Each is a component like the others (its CSS on the tokens,
   its Playful frame, its kit section), but it has no app-wide option: its variants are declared properties its use sets from the card's
   own settings (Detail Card › 4.1 / 4.2 / 4.6, D.card.*: Unity's CardConfigData), so one switch lives in one place (`home`: the 4.6
   foldout that edits them; App › Design system › Components shows a reference row to it). Unity: NavBarView, LocatePin / LocateFabView,
   OpenRowView, SectionOpenerView, BlockFrame, PageFootView, the Next up row (Components/, never naming the card's sheet or host). */
var KIT_CARD={about:T("About","Sobre"),stories:T("Stories","Histórias"),media:T("Media","Média"),listen:T("Listen","Ouvir"),play:T("Play","Jogar"),visit:T("Visit","Visitar"),
  more:T("More","Mais"),find:T("Find it on the wall","Encontrar na parede"),read:T("Read the story ›","Ler a história ›"),open:T("Open the timeline","Abrir a cronologia"),
  expand:T("See more","Ver mais"),prev:T("Previous","Anterior"),next:T("Next","Seguinte"),gallery:T("Gallery","Galeria"),upNext:T("Up next","A seguir"),
  where:T("Visit · Practical Info","Visitar · Informações"),pos:T("8 of 8","8 de 8"),end:T("You have reached the end","Chegou ao fim"),para:T("For about 250 years the kings of Portugal lived by the river.","Durante cerca de 250 anos os reis de Portugal viveram junto ao rio."),
  featured:T("Featured","Em destaque"),quiet:T("Quiet","Discreto"),normal:T("Normal","Normal")};
/* a section's colour key -> its family class (the bar's items, the opener): Unity's ten families, the accent and the ink */
var CARD_FAMS=["about","stories","media","guides","play","visit","ar","community","meta","navigation"];
function cardFam(c){return c==="listen"?"guides":c==="teal"?"ar":c==="accent2"||c==="accent"?"accent":CARD_FAMS.indexOf(c)>=0?c:"ink"}

/* ----- Navigation bar: one item per section; W's 64 pt bar, its raised disc 48, its labels 13 (call 9) ----- */
componentDef("navBar",{name:"Navigation bar",family:"card",cls:"ts-navbar",home:{node:"4.6",fo:"s5bar"},unity:"NavBarView (Screen/Cards/Navigation/: one Painter2D path; moves to Components/ when the app's tabs use it, P4)",
  options:[],
  props:[["items","its sections: name, icon, family colour, the chosen one"],["indicator","raised / pill / underline / none"],["chosenIcon","filled (in a disc) / plain"],["chosenColour","section / accent / ink"],
    ["iconColour","section / accent / neutral"],["labels","icon and text / icon / text / text on the chosen"],["shape","floating / full width"],["fill","solid / glass / clear"],["position","bottom / top"],["depth","the raised disc's lift: -1 a cradle, 0 flat, +1 a bell"],["more","the last item opens Contents"]],
  // the bar's classes for one use (the host's element keeps its id); p: {indicator, chosenIcon, chosenColour, iconColour, labels, shape, fill, position, depth}
  barCls:function(p){var d=+p.depth||0;return compCls("navBar",["ind-"+(p.indicator||"raised"),"chosen-"+(p.chosenIcon||"filled"),"cc-"+(p.chosenColour||"section"),"ic-"+(p.iconColour||"section"),
    "labels-"+(p.labels||"both"),"shape-"+(p.shape||"floating"),"fill-"+(p.fill||"solid"),"pos-"+(p.position||"bottom"),"depth-"+(d>0.5?"bell":d<-0.25?"cradle":d>0.05?"lift":"flat")])},
  // the labels never touch (call 91 a): the bar keeps --ts-navbar-gap between two items; when two labels at the visitor's text size come
  // closer than it (measured where the bar shows), they draw at the 13 pt floor (--ts-navbar-label) and the bar's sides narrow to
  // --ts-space-1 (ts-navbar--tight): PT at text L in both styles, PT at M in Playful. Unity: NavBarView
  // measures its labels (TextElement.MeasureTextSize) the same way
  gapOf:function(nb){var L=[].filter.call(nb.querySelectorAll(".ts-navbar__label"),function(e){return e.getClientRects().length}),m=1e9;
    for(var i=1;i<L.length;i++)m=Math.min(m,L[i].getBoundingClientRect().left-L[i-1].getBoundingClientRect().right);return m},
  fit:function(nb){if(!nb||!nb.getClientRects().length)return;nb.classList.remove("ts-navbar--tight");
    if(this.gapOf(nb)<(parseFloat(getComputedStyle(nb).columnGap)||0)-0.5)nb.classList.add("ts-navbar--tight")},
  // p: {part:"items", items:[{id, label, icon (svg html), colour, on}], more:{label, icon}} | the whole bar: {...barCls props, items, more}
  html:function(p){var items=(p.items||[]).map(function(it){return'<span class="ts-navbar__item ts-navbar__item--c-'+cardFam(it.colour)+(it.on?" ts-navbar__item--on":"")+'" data-navsec="'+esc(it.id)+'" role="button" tabindex="0" aria-label="'+esc(it.label)+'"'+(it.on?' aria-current="true"':"")+'>'+
      '<em class="ts-navbar__icon">'+it.icon+'</em><b class="ts-navbar__label">'+esc(it.label)+'</b></span>'}).join("")+
      (p.more?'<span class="ts-navbar__item ts-navbar__item--more" data-navmore="1" role="button" tabindex="0" aria-label="'+esc(p.more.label)+'"><em class="ts-navbar__icon">'+p.more.icon+'</em><b class="ts-navbar__label">'+esc(p.more.label)+'</b></span>':"");
    return p.part==="items"?items:'<nav class="'+COMPONENTS.navBar.barCls(p)+'">'+items+'</nav>'},
  kit:function(){var it=function(on){return[["about","info","about"],["stories","bookOpen","stories"],["media","camera","media"],["listen","music","listen"],["play","question","play"]].map(function(x,i){return{id:x[0],label:L(KIT_CARD[x[0]]),icon:sicon(x[1],18),colour:x[2],on:i===on}})};
    return kitRow("Raised, filled, the section's colour",'<div class="ts-kit__bar">'+compHtml("navBar",{items:it(1),more:{label:L(KIT_CARD.more),icon:DOTS}})+'</div>',"col")+
      kitRow("Pill, the accent, glass",'<div class="ts-kit__bar ts-kit__pic" style="background-image:url('+mediaSrc("media:paco_gallery_2")+')">'+compHtml("navBar",{items:it(0),indicator:"pill",chosenColour:"accent",fill:"glass"})+'</div>',"col")+
      kitRow("Underline, full width, labels on the chosen",'<div class="ts-kit__bar">'+compHtml("navBar",{items:it(2),indicator:"underline",shape:"full",labels:"chosen",chosenIcon:"plain"})+'</div>',"col")}});

/* ----- Locate pin: the pin that lowers the card and shows the point on the wall; its label folds once seen (card/locate.js) ----- */
/* the pin's gradient is named by its colour: the same drawing gives the same markup (the self-test compares the phone's signature) */
componentDef("locatePin",{name:"Locate pin",family:"card",cls:"ts-locate",home:{node:"4.6",fo:"s5loc"},unity:"LocatePin + LocateFabView (its own layer, above the card sheet)",
  options:[],
  props:[["style","floating pin / pin and label / glass disc"],["colour","teal / green / cyan / the accent (its fixed locate colours: a pin on any picture)"],["size","S / M / L: a factor of the pin"],["float","a slow bob (off under Reduce Motion and Calm)"],["label","its words, folded once seen"]],
  // p: {style, colour, size (0.8-1.3), float, label, folded}
  html:function(p){var st=p.style||"pin",c=p.colour||"teal",id="ts-lp-"+c,sz=+p.size>1.1?"l":+p.size<0.95?"s":"m";
    var pin='<svg class="ts-locate__svg" viewBox="0 0 48 64" aria-hidden="true"><defs><linearGradient id="'+id+'" x1="0" y1="0" x2=".35" y2="1"><stop offset="0" class="ts-locate__hi"/><stop offset="1" class="ts-locate__lo"/></linearGradient></defs>'+
      '<path class="ts-locate__body" d="M24 62C24 62 4 38.5 4 23.5C4 12.2 12.9 3 24 3s20 9.2 20 20.5C44 38.5 24 62 24 62Z" fill="url(#'+id+')"/><circle class="ts-locate__disc" cx="24" cy="23" r="11.5"/><circle class="ts-locate__dot" cx="24" cy="23" r="3.6"/></svg>';
    return'<div class="'+compCls("locatePin",["style-"+st,"c-"+c,"size-"+sz,p.float?"float":""])+'" data-locate="1" role="button" tabindex="0" aria-label="'+esc(p.label||"")+'">'+
      (st==="pin_label"?'<span class="ts-locate__label'+(p.folded?" ts-locate__label--fold":"")+'">'+esc(p.label)+'</span>':"")+'<span class="ts-locate__pin">'+pin+'</span></div>'},
  kit:function(){var P=function(p){return'<div class="ts-kit__state">'+compHtml("locatePin",Object.assign({label:L(KIT_CARD.find)},p))+'<small>'+esc(p.name)+'</small></div>'};
    return kitRow("Styles and colours",'<div class="ts-kit__pic" style="background-image:url('+mediaSrc("media:paco_gallery_1")+')">'+P({style:"pin",name:"Pin"})+P({style:"glass",colour:"cyan",name:"Glass"})+P({style:"pin",colour:"accent",name:"Accent"})+'</div>')+
      kitRow("With its label",'<div class="ts-kit__pic" style="background-image:url('+mediaSrc("media:paco_gallery_1")+')">'+P({style:"pin_label",colour:"green",name:"Pin and label"})+'</div>')}});

/* ----- Open Row: the line under a preview that opens its page (or expands it) ----- */
componentDef("openRow",{name:"Open Row",family:"card",cls:"ts-openrow",home:{node:"4.6",fo:"s5openrow"},unity:"OpenRowView (OpenRowMotionRule: plain / nudge / shine; Reduce Motion: plain)",
  options:[],
  props:[["look","plain / nudge (its › moves) / shine (a light passes over the words)"],["kind","page (opens the block's page) / expand (unfolds the preview)"],["words","its words (the block's own, else the framework's)"]],
  // p: {label, look, kind, attrs (the host's data-go hooks)}
  html:function(p){var lk=p.look||"plain",ex=p.kind==="expand";
    return'<div class="'+compCls("openRow",[ex?"expand":"look-"+lk])+'"'+(p.attrs||"")+'><span class="ts-openrow__words">'+esc(p.label)+'</span>'+(ex?uiIcon("chev"):lk==="nudge"?'<i class="ts-openrow__mark">'+uiIcon("chev")+'</i>':uiIcon("chev"))+'</div>'},
  kit:function(){return kitRow("Plain, nudge, shine; expand",'<div class="ts-kit__page ts-kit__pad">'+["plain","nudge","shine"].map(function(l){return compHtml("openRow",{label:L(KIT_CARD.open),look:l})}).join("")+compHtml("openRow",{label:L(KIT_CARD.expand),kind:"expand"})+'</div>',"col")}});

/* ----- Section opener: where a section begins: its start (an edge strip, the card's effects), its eyebrow, its tint ----- */
componentDef("sectionOpener",{name:"Section opener",family:"card",cls:"ts-opener",home:{node:"4.6",fo:"s5opener"},unity:"SectionOpenerView, OpenSectionView; LookKit TileRow / Wave / Fade for the start",
  options:[],
  props:[["colour","its section's family colour / the accent / neutral"],["start","the strip it opens with (an edge of Card effects, its own strip, none)"],["tint","the wash at the section's top: strength and depth (Sections › Section tint)"],["reveal","the strip's tiles turn in (Reduce Motion: whole)"],["name","the eyebrow: its section's name"]],
  // p: {name, colour (a section colour key, "accent" or "neutral"), strip (html), tint (0-0.2), depth (px), reveal}
  html:function(p){var c=p.colour==="neutral"?"neutral":cardFam(p.colour),t=+p.tint||0;
    return'<div class="'+compCls("sectionOpener",["c-"+c,p.reveal?"reveal":"",t?"tinted":""])+'"'+(t?' style="--opener-tint:'+Math.round(t*100)+'%;--opener-depth:'+(+p.depth||120)+'px"':"")+'>'+(t?'<span class="ts-opener__tint" aria-hidden="true"></span>':"")+
      (p.strip?'<div class="ts-opener__strip">'+p.strip+'</div>':"")+'<div class="ts-opener__eyebrow">'+esc(p.name)+'</div></div>'},
  kit:function(){return kitRow("Section colour with its tint; the accent; neutral",'<div class="ts-kit__page">'+compHtml("sectionOpener",{name:L(KIT_CARD.stories),colour:"stories",tint:0.12,depth:90})+
    compHtml("sectionOpener",{name:L(KIT_CARD.media),colour:"accent"})+compHtml("sectionOpener",{name:L(KIT_CARD.visit),colour:"neutral"})+'</div>',"col")}});

/* ----- Block frame: a block's preview as the card lays it, and a section's own sheet (the Cards look) ----- */
componentDef("blockFrame",{name:"Block frame",family:"card",cls:"ts-frame",home:{node:"4.6",fo:"s5frame"},unity:"BlockFrame, SectionSheets, RimLightView (the rim's sweep a shader)",
  options:[],
  props:[["frame","normal / featured (raised) / quiet (a hairline)"],["section","a section's sheet (Sections › Look = Cards), its glass light, the rim on the block nearest the middle"]],
  // p: {frame, section, glass, rim, colour (the section's: its glass light), html (inside)}
  html:function(p){return'<div class="'+compCls("blockFrame",[p.section?"section":"frame-"+(p.frame||"normal"),p.glass?"glass":"",p.rim?"rim":"",p.colour?"c-"+cardFam(p.colour):""])+'">'+(p.html||"")+'</div>'},
  kit:function(){var para='<p class="ts-kit__para">'+esc(L(KIT_CARD.para))+'</p>';
    return kitRow("Normal, featured, quiet",["normal","featured","quiet"].map(function(f){return compHtml("blockFrame",{frame:f,html:'<b class="ts-frame__name">'+esc(L(KIT_CARD[f]))+'</b>'+para})}).join(""),"col")+
      kitRow("A section's sheet, its glass light and the rim",compHtml("blockFrame",{section:true,glass:true,colour:"media",html:compHtml("blockFrame",{rim:true,html:para})}),"col")}});

/* ----- Page foot: the neighbouring pages at a page's end ----- */
componentDef("pageFoot",{name:"Page foot",family:"card",cls:"ts-pagefoot",home:{node:"4.6",fo:"s5prevnext"},unity:"PageFootView",
  options:[],
  props:[["previous","the page before: its eyebrow and name"],["next","the page after"]],
  // p: {prev:[go, name], next:[go, name], prevLabel, nextLabel}
  html:function(p){var a=function(x,lab,end){return'<button type="button" class="ts-pagefoot__link'+(end?" ts-pagefoot__link--next":"")+'" data-go="'+esc(x[0])+'"><small>'+esc(lab)+'</small><span>'+esc(x[1])+'</span></button>'};
    return'<div class="'+compCls("pageFoot")+'">'+a(p.prev,p.prevLabel)+a(p.next,p.nextLabel,true)+'</div>'},
  kit:function(){return kitRow("At a page's end",'<div class="ts-kit__page">'+compHtml("pageFoot",{prev:["",L(KIT_CARD.stories)],next:["",L(KIT_CARD.gallery)],prevLabel:L(KIT_CARD.prev),nextLabel:L(KIT_CARD.next)})+'</div>',"col")}});

/* ----- Next up: at a section's end, the next block and a button to it; at the card's end, the end ----- */
componentDef("nextUp",{name:"Next up",family:"card",cls:"ts-nextup",home:{node:"4.2",fo:"s2next"},unity:"the card's Next up row (a CompactRowView with a Button)",
  options:[],
  props:[["next","the next section and block, its place on the card (left out under Pages)"],["end","at the card's end: the end's words, no button"]],
  // p: {eyebrow, title, line, button:{label, attrs}} | {end}
  html:function(p){return'<div class="'+compCls("nextUp",[p.end?"end":""])+'">'+(p.end?'<b class="ts-nextup__title">'+esc(p.end)+'</b>':
    '<div class="ts-nextup__text"><small>'+esc(p.eyebrow)+'</small><b class="ts-nextup__title">'+esc(p.title)+'</b>'+(p.line?'<span>'+esc(p.line)+'</span>':"")+'</div>'+compHtml("button",{label:p.button.label,kind:"outline",size:"s",act:p.button.act}))+'</div>'},
  kit:function(){return kitRow("At a section's end; at the card's end",compHtml("nextUp",{eyebrow:L(KIT_CARD.upNext),title:L(KIT_CARD.where),line:L(KIT_CARD.pos),button:{label:L(KIT_CARD.next)+" ›"}})+compHtml("nextUp",{end:L(KIT_CARD.end)}),"col")}});
