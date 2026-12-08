/* Navigation components: the Navigation bar and the Pointer to a place off the screen.
   The bar serves the card's sections and the action bar.
   Family "nav" (round L2, the L1c hand-off: the bar shared by its two users, the pointer drawn by the kit). Each use sets its declared
   properties from its own settings; App › 1.2.4 shows each user's settings as a reference row. Unity: Services/Runtime/Ui/Components/
   Navigation/ (NavBarView, PointerView). */
var KIT_NAV={place:T("The Ribeira Palace","O Paço da Ribeira"),chip:T("Chip","Etiqueta"),dot:T("Dot","Ponto"),arrow:T("Arrow","Seta"),target:T("The target","O destino"),
  far:T("120 m","120 m"),turn:T("How far to turn","Quanto rodar")};

/* ----- Navigation bar: one item per destination; W's 64 pt bar, its raised disc 48, its labels 13 (call 9). Two users, each its own
   settings (declared properties): the card's bar of sections (Detail Card › 4.6, D.card.ctl.bar) and the main screen's action bar
   (App › 1.3.4, D.app.main.bar's cells), so App › 1.2.4 lists both as reference rows ----- */
componentDef("navBar",{name:"Navigation bar",family:"nav",cls:"ts-navbar",home:[{node:"4.6",fo:"s5bar",label:"The card's bar of sections"},{node:"1.3.4",fo:"ap:bar",label:"The action bar"}],
  unity:"NavBarView (Services/Runtime/Ui/Components/Navigation/: one Painter2D path; the card's bar and the action bar set its properties)",
  options:[{key:"highlight",label:"Highlight",values:["none","one"],labels:["None","One button"],def:"one",help:"One button can be lit as the more important one: a disc with volume, a little higher than the row (the main bar lights the guide's ✦). It is a look, not a selection: no button is chosen until the visitor taps it or is on its page; a chosen button shows its ring on top of the light. None: every button is the same."},
    {key:"hiLook",label:"Highlight look",values:["raised","lit"],labels:["Lit and raised","Lit only"],def:"raised",help:"Lit and raised (recommended): the lit disc stands a little higher than the row. Lit only: the same disc at the row's height."}],
  props:[["items","its sections: name, icon, family colour, the chosen one (none until one is opened or tapped)"],["highlight","the one button lit as the more important (an item id), or none; chosen shows on top of it"],["indicator","raised / pill / underline / none"],["chosenIcon","filled (in a disc) / plain"],["chosenColour","section / accent / ink"],
    ["iconColour","section / accent / neutral"],["labels","icon and text / icon / text / text on the chosen"],["shape","floating / full width"],["fill","solid / glass / clear"],["position","bottom / top"],["depth","the raised disc's lift: -1 a cradle, 0 flat, +1 a bell"],["more","the last item opens Contents"]],
  // the bar's classes for one use (the host's element keeps its id); p: {indicator, chosenIcon, chosenColour, iconColour, labels, shape, fill, position, depth, hook (the host's classes: the main bar's material)}
  barCls:function(p){var d=+p.depth||0;return compCls("navBar",["ind-"+(p.indicator||"raised"),"chosen-"+(p.chosenIcon||"filled"),"cc-"+(p.chosenColour||"section"),"ic-"+(p.iconColour||"section"),
    "labels-"+(p.labels||"both"),"shape-"+(p.shape||"floating"),"fill-"+(p.fill||"solid"),"pos-"+(p.position||"bottom"),"depth-"+(d>0.5?"bell":d<-0.25?"cradle":d>0.05?"lift":"flat")])+(p.hook?" "+p.hook:"")},
  // the labels never touch (call 91 a): the bar keeps --ts-navbar-gap between two items; when two labels at the visitor's text size come
  // closer than it (measured where the bar shows), they draw at the 13 pt floor (--ts-navbar-label) and the bar's sides narrow to
  // --ts-space-1 (ts-navbar--tight): PT at text L in both styles, PT at M in Playful. Unity: NavBarView
  // measures its labels (TextElement.MeasureTextSize) the same way
  gapOf:function(nb){var L=[].filter.call(nb.querySelectorAll(".ts-navbar__label"),function(e){return e.getClientRects().length}),m=1e9;
    for(var i=1;i<L.length;i++)m=Math.min(m,L[i].getBoundingClientRect().left-L[i-1].getBoundingClientRect().right);return m},
  fit:function(nb){if(!nb||!nb.getClientRects().length)return;nb.classList.remove("ts-navbar--tight");
    if(this.gapOf(nb)<(parseFloat(getComputedStyle(nb).columnGap)||0)-0.5)nb.classList.add("ts-navbar--tight")},
  hiOn:function(){return compOpt("navBar","highlight")==="one"},
  hiCls:function(want){return want&&COMPONENTS.navBar.hiOn()?"ts-hi ts-hi--"+compOpt("navBar","hiLook"):"ts-navplain"},
  // p: {part:"items", items:[{id, label, icon (svg html), colour, on}], highlight: an item id, more:{label, icon}} | the whole bar: {...barCls props, items, more}
  html:function(p){var items=(p.items||[]).map(function(it){var hi=p.highlight&&it.id===p.highlight&&COMPONENTS.navBar.hiOn();return'<span class="ts-navbar__item ts-navbar__item--c-'+cardFam(it.colour)+(it.on?" ts-navbar__item--on":"")+(hi?" ts-navbar__item--hi":"")+(it.state?" ts-navbar__item--"+it.state:"")+'" data-navsec="'+esc(it.id)+'" role="button" tabindex="0" aria-label="'+esc(it.label)+'"'+(it.on?' aria-current="true"':"")+(it.state==="disabled"?' aria-disabled="true"':"")+'>'+
      '<em class="ts-navbar__icon'+(hi?" "+COMPONENTS.navBar.hiCls(true):"")+'">'+it.icon+(it.count?compHtml("badge",{text:String(it.count),dot:true}):"")+'</em><b class="ts-navbar__label">'+esc(it.label)+'</b></span>'}).join("")+
      (p.more?'<span class="ts-navbar__item ts-navbar__item--more" data-navmore="1" role="button" tabindex="0" aria-label="'+esc(p.more.label)+'"><em class="ts-navbar__icon">'+p.more.icon+'</em><b class="ts-navbar__label">'+esc(p.more.label)+'</b></span>':"");
    return p.part==="items"?items:'<nav class="'+COMPONENTS.navBar.barCls(p)+'">'+items+'</nav>'},
  /* V7b: an item's states (pressed sinks, a count on its icon, disabled lower ink): the second item takes the state */
  variants:{states:["normal","pressed","badge","disabled"]},
  cellWrap:function(h){return'<div class="ts-kit__bar">'+h+'</div>'},
  sample:function(v){return{items:[["about","info","about"],["stories","bookOpen","stories"],["media","camera","media"]].map(function(x,i){return{id:x[0],label:L(KIT_CARD[x[0]]),icon:sicon(x[1],18),colour:x[2],on:i===0,
    state:i===1&&v.state!=="normal"&&v.state!=="badge"?v.state:"",count:i===1&&v.state==="badge"?3:0}}),shape:"full"}},
  kit:function(){var it=function(on){return[["about","info","about"],["stories","bookOpen","stories"],["media","camera","media"],["listen","music","listen"],["play","question","play"]].map(function(x,i){return{id:x[0],label:L(KIT_CARD[x[0]]),icon:sicon(x[1],18),colour:x[2],on:i===on}})};
    return kitRow("Neutral: none chosen, one lit as the more important",'<div class="ts-kit__bar">'+compHtml("navBar",{items:it(-1),highlight:"stories",indicator:"pill",chosenIcon:"plain",chosenColour:"ink",iconColour:"neutral"})+'</div>',"col")+
      kitRow("Raised, filled, the section's colour",'<div class="ts-kit__bar">'+compHtml("navBar",{items:it(1),more:{label:L(KIT_CARD.more),icon:DOTS}})+'</div>',"col")+
      kitRow("Pill, the accent, glass",'<div class="ts-kit__bar ts-kit__pic" style="background-image:url('+mediaSrc("media:paco_gallery_2")+')">'+compHtml("navBar",{items:it(0),indicator:"pill",chosenColour:"accent",fill:"glass"})+'</div>',"col")+
      kitRow("Underline, full width, labels on the chosen",'<div class="ts-kit__bar">'+compHtml("navBar",{items:it(2),indicator:"underline",shape:"full",labels:"chosen",chosenIcon:"plain"})+'</div>',"col")}});

/* ----- Pointer (round L2, from world/pointing.js): a place off the screen, at the screen's edge in the direction to turn the phone;
   a tap turns the camera to it. Its look is a use's property (Pointing's Pointer, App › 1.3.4, D.app.pointing.look); where it stands
   is the host's (pointing.js places and slides it) ----- */
componentDef("pointer",{name:"Pointer",family:"nav",cls:"ts-pointer",home:{node:"1.3.4",fo:"ap:point",label:"Pointing"},
  unity:"PointerView (Services/Runtime/Ui/Components/Navigation/): a Button with its dot, name, distance and the arrow (its rotate); the pointer layer of the main screen places it",
  options:[],
  props:[["look","chip with the name / dot / arrow"],["angle","the arrow's turn (degrees, toward the place)"],["side","left / right / middle: the arrow on the edge's side"],["colour","its category's dot"],["kind","its place's kind, 0-4: Playful tints the tag with that role colour (no dot)"],["name","the place's name"],["far","how far: a distance (the target) or degrees to turn"],["target","the one target (the route's next, the search's pick): ringed in the accent"]],
  // p: {look, angle, side ("l" | "r" | ""), colour (css), name, far, deg, target, label (its screen-reader words), attrs, hook}
  html:function(p){var lk=p.look||"chip",arrow='<span class="ts-pointer__arrow mn-chev">'+edgeChevron(+p.angle||0)+'</span>',
      dot='<i class="ts-pointer__dot mn-cd" style="background:'+p.colour+'"></i>',r=p.side==="r";
    return'<button type="button" class="'+compCls("pointer",["look-"+lk,p.side?"at-"+p.side:"",p.target?"target":"",p.kind!=null?"kind-"+p.kind:""],p)+'"'+(p.attrs||"")+' aria-label="'+esc(p.label||p.name||"")+'">'+
      (lk==="dot"?dot:lk==="arrow"?arrow:(r?"":arrow)+dot+'<span class="ts-pointer__name mn-pn">'+esc(p.name)+'</span>'+(p.far?'<small class="ts-pointer__far mn-far">'+esc(p.far)+'</small>':p.deg?'<small class="ts-pointer__deg">'+esc(p.deg)+'</small>':"")+(r?arrow:""))+'</button>'},
  kit:function(){var P=function(p,n){return kitState(compHtml("pointer",Object.assign({colour:"var(--ts-family-stories)",name:L(KIT_NAV.place),angle:180},p)),n)};
    return kitRow("Chip, dot, arrow",'<div class="ts-kit__pic" style="background-image:url('+mediaSrc("media:paco_gallery_1")+')">'+P({},L(KIT_NAV.chip))+P({look:"dot"},L(KIT_NAV.dot))+P({look:"arrow"},L(KIT_NAV.arrow))+'</div>')+
      kitRow("The target, with its distance; how far to turn",'<div class="ts-kit__pic" style="background-image:url('+mediaSrc("media:paco_gallery_1")+')">'+P({target:true,far:L(KIT_NAV.far),side:"r",angle:0},L(KIT_NAV.target))+P({deg:"40°",side:"l"},L(KIT_NAV.turn))+'</div>')}});
/* ----- Edge indicator (round WC-L2; AT-41/42/43, D3: one piece for the open panel's guide, the tour's Bead and the pointers): where a
   place's line leaves the screen, a 26 pt chevron, gold with a dark outline on a dark plate (3:1 and more whatever the wall behind),
   pointing out, and the edge's gold glow there (its peak at the point, a mid light along the edge: --ts-glow-edge-peak / -mid per look x
   mode). Its stages (world/edge-guide.js): Edge the chevron soft (half light), blinking; Squeeze the chevron blinking and the glow lit
   (Premium fixed, Playful blinking with it); Burst the small panel at that edge (photo clipped round, the name never clipped: the pill
   grows, a gold ring --ts-glow-ring-*), the chevron blinking (1.2 s) between the screen's edge and the photo, the glow fixed. The
   chevron alone is the pointers' and the tour Bead's arrow (edgeChevron). Unity: EdgeIndicatorView (Services/Runtime/Ui/Components/
   Edge/): the glow painted bands (generateVisualContent), the chevron a vector, the blink a UiMotion loop on its opacity ----- */
var EDGE_CHEV='<path d="M9 5l7 7-7 7"/>';
/* the chevron (pointing right at 0 degrees, turned by deg), on its plate */
function edgeChevron(deg,hook){return'<span class="ts-edge__chev'+(hook?" "+hook:"")+'" aria-hidden="true"><svg viewBox="0 0 24 24" style="transform:rotate('+(+deg||0).toFixed(0)+'deg)"><circle class="ts-edge__plate" cx="12" cy="12" r="11"/><circle class="ts-edge__plate ts-edge__plate--2" cx="12" cy="12" r="10.4"/><g class="ts-edge__out">'+EDGE_CHEV+'</g><g class="ts-edge__in">'+EDGE_CHEV+'</g></svg></span>'}
var KIT_EDGE={edge:T("Edge: under 2 m","Borda: menos de 2 m"),squeeze:T("Squeeze: 2 to 4 m","Espremer: 2 a 4 m"),burst:T("Burst: 4 m, the small panel","Rebentar: 4 m, o painel pequeno")};
componentDef("edge",{name:"Edge indicator",family:"nav",cls:"ts-edge",home:{node:"1.2.11",fo:"ap:world",label:"Guiding to the place"},
  unity:"EdgeIndicatorView (Services/Runtime/Ui/Components/Edge/): the chevron, the edge glow and the small panel; its owner sets the stage, side and point each frame (EdgeGuideRule)",
  options:[],
  props:[["stage","edge / squeeze / burst (world/edge-guide.js)"],["side","l / r / t / b: the edge the line leaves by"],["cx, cy","the chevron's middle (px)"],["name","the place's name (burst)"],["photo","its picture's style (burst)"],["label","the small panel's screen-reader words"]],
  // p: {stage, side, cx, cy, name, photo, label, attrs, hook}
  html:function(p){var s=p.side||"l",st=p.stage||"edge",hz=s==="l"||s==="r",cx=+p.cx||0,cy=+p.cy||0,
      glow='<span class="ts-edge__glow ts-edge__glow--'+s+'" style="'+(hz?"top:"+(cy-170).toFixed(0):"left:"+(cx-170).toFixed(0))+'px"></span>',
      chev='<span class="ts-edge__at" style="left:'+cx.toFixed(0)+'px;top:'+cy.toFixed(0)+'px">'+edgeChevron(edgeChevronDeg(s))+'</span>',small="";
    if(st==="burst"&&p.name){var gap=EDGE_RULE.chevron_pt+14,pos=s==="l"?"left:"+gap+"px;top:"+cy.toFixed(0)+"px":s==="r"?"right:"+gap+"px;top:"+cy.toFixed(0)+"px":"left:"+cx.toFixed(0)+"px;top:"+(s==="t"?cy+EDGE_RULE.chevron_pt/2+6:cy-EDGE_RULE.chevron_pt/2-6).toFixed(0)+"px";
      small='<button type="button" class="ts-edge__small ts-mat-glass ts-mat-glass--edge ts-edge__small--'+s+'" style="'+pos+'"'+(p.attrs||"")+' aria-label="'+esc(p.label||p.name)+'"><span class="ts-edge__photo" style="'+(p.photo||"")+'"></span><b class="ts-edge__name">'+esc(p.name)+'</b></button>'}
    return'<div class="'+compCls("edge",["stage-"+st,"at-"+s],p)+'">'+(st==="edge"?"":glow)+small+chev+'</div>'},
  kit:function(){var pic=function(st){return'<div class="ts-kit__pic ts-edge-kit" style="background-image:url('+mediaSrc("media:paco_gallery_1")+')">'+compHtml("edge",{stage:st,side:"l",cx:16,cy:90,name:st==="burst"?L(KIT_NAV.place):"",photo:"background:var(--ts-wall-mark)"})+'</div>'};
    return kitRow(L(KIT_EDGE.edge),pic("edge"))+kitRow(L(KIT_EDGE.squeeze),pic("squeeze"))+kitRow(L(KIT_EDGE.burst),pic("burst"))}});
var KIT_SUB={guide:T("Guide","Guia"),about:T("About","Sobre"),media:T("Media","Média"),save:T("Save","Guardar"),then:T("Then & now","Antes e agora"),gallery:T("Gallery","Galeria"),m3d:T("3D","3D"),pano:T("360","360")};
componentDef("subRow",{name:"Sub-row",family:"nav",cls:"ts-subrow",unity:"SubRowView (new): a row of buttons whose open one shows its second row under it, the short and long lines drawn by TsRoughFrame",
  options:[{key:"layout",label:"Layout",values:["row","radial"],labels:["Row","Radial"],def:"row",help:"Where the second row stands: under the row on one line, scrolling sideways with a mist at its far edge when it does not fit (the default), or Radial: on an arc beside the open button (a bunch of round buttons)."},{key:"lines",label:"Lines",values:["both","long"],labels:["Short + long","Long only"],def:"both",help:"How the open button joins its second row (V2b2 B): a short line under the open button and a long line across the row (the default), or the long line alone. The open button and its row are raised above the rest; the other buttons stay tappable."}],
  props:[["items","the row's buttons: {label, icon, role} or a host's own button {html}; none: the second row alone, under buttons that stand elsewhere (On tap's balloon bunch)"],["open","the index of the open button"],["subs","the second row's buttons: {label, icon, attrs} or {html}"]],
  html:function(p){var o=p.open==null?-1:p.open,it=p.items||[],rad=p.layout==="radial",b=function(x,st){return x.html||compHtml("button",{label:x.label,icon:x.icon,kind:"tonal",size:"s",hook:x.role?"ts-btn--role ts-btn--role-"+x.role:"",state:st,attrs:x.attrs})};
    return'<div class="'+compCls("subRow",[o>=0?"open":"",it.length?"":"alone"],p)+'"'+(p.attrs||"")+'>'+(it.length?'<div class="ts-subrow__main">'+it.map(function(x,i){
        return'<span class="ts-subrow__cell'+(i===o?" ts-subrow__cell--open":"")+'">'+b(x,i===o?"open":"")+(i===o?COMPONENTS.subRow.tab()+(rad?COMPONENTS.subRow.fan((p.subs||[]).map(function(s){return{html:b(s,"")}})):""):"")+'</span>'}).join("")+'</div>':"")+
      (o>=0&&!rad?'<div class="ts-subrow__row"><i class="ts-subrow__rule"></i><div class="ts-subrow__subs">'+(p.subs||[]).map(function(s){return s.html||COMPONENTS.subRow.compact(s)}).join("")+'</div></div>':"")+'</div>'},
  /* OT-57/64 (round OT-L): the second row's buttons are compact: the icon over its word on one line (32 pt seen, 44 pt to the touch) */
  compact:function(s){return compHtml("iconButton",{icon:s.icon,label:s.label,size:"s",context:"content",attrs:s.attrs,hook:"ts-subrow__sub"})},
  /* the short line under the open button (a host drawing its own buttons puts it in the open one's cell) */
  tab:function(){return'<i class="ts-subrow__tab" aria-hidden="true"></i>'},
  cell:function(h,fan){return'<span class="ts-subrow__cell ts-subrow__cell--open">'+h+COMPONENTS.subRow.tab()+(fan||"")+'</span>'},
  /* Radial: the second row on an arc beside the open button (subs: {html}, each its place on the arc) */
  fan:function(subs){return'<span class="ts-subrow__fan">'+subs.map(function(s,j){return'<span class="ts-subrow__ray" style="--i:'+j+';--n:'+subs.length+'">'+s.html+'</span>'}).join("")+'</span>'},
  kit:function(){var it=[{label:L(KIT_SUB.guide),icon:"spark",role:"guide"},{label:L(KIT_SUB.about),icon:"info",role:"story"},{label:L(KIT_SUB.media),icon:"image",role:"media"},{label:L(KIT_SUB.save),icon:"heart",role:"save"}],
      sb=[{label:L(KIT_SUB.then)},{label:L(KIT_SUB.gallery)},{label:L(KIT_SUB.m3d)},{label:L(KIT_SUB.pano)}];
    return kitRow("Media open: its second row (V2b2 B)",compHtml("subRow",{items:it,open:2,subs:sb}),"col")+kitRow("Radial: on an arc beside the open button",compHtml("subRow",{items:it,open:2,subs:sb,layout:"radial"}),"col")+kitRow("Closed",compHtml("subRow",{items:it}),"col")}});
/* a second row that does not fit its line scrolls: ts-subrow--over (the mist at its far edge), ts-subrow--end at its end (the mist goes);
   measured after each draw and on its own scroll (Unity: the ScrollView content width against its viewport, RectMask2D softness) */
function subRowFit(r){var s=r&&r.querySelector(".ts-subrow__subs");if(!s)return;var over=s.scrollWidth>s.clientWidth+1;
  r.classList.toggle("ts-subrow--over",over);r.classList.toggle("ts-subrow--end",over&&s.scrollLeft+s.clientWidth>=s.scrollWidth-1)}
/* a Radial arc that would leave the phone opens to the other side (ts-subrow__fan--flip) */
function subRowFanFit(f){f.classList.remove("ts-subrow__fan--flip");var P=ph.getBoundingClientRect();if([].some.call(f.children,function(r){return r.getBoundingClientRect().right>P.right}))f.classList.add("ts-subrow__fan--flip")}
compFit(function(root){root.querySelectorAll(".ts-subrow").forEach(subRowFit);root.querySelectorAll(".ts-subrow__fan").forEach(subRowFanFit)});
ph.addEventListener("scroll",function(e){var t=e.target;if(t&&t.classList&&t.classList.contains("ts-subrow__subs"))subRowFit(t.closest(".ts-subrow"))},true);
