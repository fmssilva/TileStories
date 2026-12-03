/* Detail Card's organisation: the card's and the sections' settings (D.card.cardCfg, D.card.secCfg, D.card.sections, D.card.ctl), the card screen, the Navigation Bar, the section icons. */
/* a section's icon: components/registry.js's UI icon (the one line set), at the use's size (sz); none for a component that sizes its
   icons itself (the Navigation Bar: --ts-icon-size, no inline style); an unknown key draws info */
function sicon(k,sz){return uiIcon(SECTION_ICONS.indexOf(k)>=0?k:"info",null,sz)}
var SCOLOURS=[["about","Terracotta"],["stories","Wine"],["media","Azulejo Blue"],["listen","River Green"],["play","Brick Red"],["visit","Indigo"],["accent2","Accent"]];
D.card.cardCfg={enabled:true,openAt:"half",halfMax:0.40,peekNext:false,tapOutside:true,layout:"scroll",topBand:"fade",keepAudio:true};
D.card.secCfg={look:"open",start:"tiles",divider:"none",colour:"section",intensity:0.12,tint:120,order:"sections"};
D.card.sections=[
 {id:"about",name:T("About","Sobre"),icon:"info",colour:"about",onBar:true,start:"inherit",kinds:["header","quick_facts","status","inline","actions"]},
 {id:"stories",name:T("Stories","Histórias"),icon:"bookOpen",colour:"stories",onBar:true,start:"inherit",kinds:["story","timeline","compare_points","dialogue"]},
 {id:"media",name:T("Media","Multimédia"),icon:"image",colour:"media",onBar:true,start:"inherit",kinds:["gallery","before_after","hotspot_image","video","model_3d","panorama_360"]},
 {id:"listen",name:T("Listen","Ouvir"),icon:"headphones",colour:"listen",onBar:true,start:"inherit",kinds:["audio_guide"]},
 {id:"play",name:T("Play","Jogar"),icon:"playRound",colour:"play",onBar:true,start:"inherit",kinds:["knowledge_check","poll","collect","feedback","place_in_ar"]},
 {id:"visit",name:T("Visit","Visitar"),icon:"pin",colour:"visit",onBar:true,start:"inherit",kinds:["wall_locator","today_map","related","practical_info","learn_more","sources","nav_contents"]}];
D.card.ctl={bar:{on:true,pos:"bottom",indicator:"raised",depth:1,iconColour:"section",labels:"both",hide:false},jump:{motion:"smooth",opens:"full"},
 top:{title:true,settings:true},crumb:"pages",prevnext:true,openrow:"nudge",locate:{on:true,style:"pin_label",colour:"teal",size:1,float:true},sticky:"auto"};
D.poi.poiSec={};D.words.texts=[["Open the story","Read the story","Ler a história"],["Close","Close","Fechar"],["Show on the wall","Find it on the wall","Encontre na parede"],["Minutes","min","min"]];
D.words.glossary=[[T("Torreão","Torreão"),T("The corner tower added to the river front in the 1580s.","A torre de canto acrescentada à frente ribeirinha na década de 1580.")],[T("Pombaline","Pombalino"),T("The rebuilding of Lisbon after 1755, under the Marquis of Pombal.","A reconstrução de Lisboa depois de 1755, com o Marquês de Pombal.")]];
ui.sel.section="about";
function secById(id){return byId(D.card.sections,id)}
function secOfKind(kind){for(var i=0;i<D.card.sections.length;i++)if(D.card.sections[i].kinds.indexOf(kind)>=0)return D.card.sections[i].id;return D.card.sections[0].id}
function grpOf(b){return b.grp&&b.grp!=="inherit"?b.grp:secOfKind(b.kind)}
function eff(b,k){var v=b[k];if(v&&v!=="inherit")return v;var d=(D.card.blockDefs[b.kind]||{})[k];if(k==="orow"&&(!d||d==="inherit"))return D.card.ctl.openrow;return d}
/* a section's colour key -> its token: a family of Unity's ten (listen is the guides, teal the AR family), or the accent */
var SEC_TOKEN={listen:"family-guides",teal:"family-ar",accent2:"accent"};
function colVar(c){return "var("+"--ts-"+SEC_TOKEN_OF(c)+")"}
function SEC_TOKEN_OF(c){return SEC_TOKEN[c]||"family-"+c}
/* the look a Section start names (its four short words name their edges; else it is the look's id) */
function startLook(st){return st==="tiles"?"e_tiles":st==="wave"?"e_wave":st==="arches"?"e_arches":st==="skyline"?"e_skyline":st}
/* the strip a section opens with (Sections › Section start: an edge of Card effects, its own strip, or none), drawn inside its opener */
function sectionStart(sec){var st=startOf(sec);if(D.card.secCfg.look!=="open"||st==="plain"||st==="fade")return "";
  var f=effectResolve({look:startLook(st)});
  if(st==="own")return ownStrip();return f?edgeSvg(Object.assign({},f,{o:Object.assign({},f.o,{colour:"family"})})):""}
/* a section's opener (components/card.js): its strip, its eyebrow and its tint, from the section and Sections' settings (4.2) */
function sectionOpener(sec){var c=D.card.secCfg,st=startOf(sec),open=c.look==="open";
  return compHtml("sectionOpener",{name:L(sec.name),colour:c.colour==="section"?sec.colour:c.colour,strip:sectionStart(sec),tint:open&&st!=="plain"?c.intensity:0,depth:c.tint,
    reveal:pv("D.card.secCfg.motion")==="reveal"&&effectResolve({look:"x_reveal"}).fx.form!=="still"})}
function cardRuns(){var vis=function(id){return shownOnCard(secById(id))};
  if(D.card.secCfg.order!=="sections"){var runs=[],list=D.poi.card.slice();if(D.card.secCfg.order==="placed_sources")list=list.filter(function(b){return b.kind!=="sources"}).concat(list.filter(function(b){return b.kind==="sources"}));
    list.forEach(function(b){var g=grpOf(b);if(!vis(g))return;if(runs.length&&runs[runs.length-1].sec.id===g)runs[runs.length-1].blocks.push(b);else runs.push({sec:secById(g),blocks:[b]})});return pipe("cardRuns.runs",runs)}
  return pipe("cardRuns.runs",D.card.sections.filter(function(s){return vis(s.id)}).map(function(s){return{sec:s,blocks:D.poi.card.filter(function(b){return grpOf(b)===s.id})}}))}
/* a part placed under the hero (the Stories here list, the time chip): after the hero's own closing tag, counted by depth (round V1: the
   hero's look classes (class="hero hl-parallax") hid it from the old match, so the part went first, over the hero, and pushed the title out of Half) */
function cardAfterHero(h,c){var i=h.search(/<div class="hero[ "]/);if(i<0)return c+h;var re=/<div\b|<\/div>/g,d=0,m;re.lastIndex=i;
  while((m=re.exec(h))){d+=m[0]==="</div>"?-1:1;if(!d)return h.slice(0,re.lastIndex)+c+h.slice(re.lastIndex)}return h}
function cardScreen(){emitLatestFirst("cardScreen.before");var t=testTileShown(),h=cardPinnedPair()+'<div class="hero" style="background-image:url('+mediaSrc("media:paco_hero")+')"><div class="w"><small>'+esc(L(UI.where))+'</small><h2>The Ribeira Palace</h2><p>'+esc(L(UI.line))+'</p></div></div>';
  cardRuns().forEach(function(run,si){var sec=run.sec,bl=run.blocks;if(!bl.length&&!(si===0&&t))return;
    /* the section: its opener; under Sections › Look = Cards, its own sheet (the block frame's section form, its glass light) */
    var col=colVar(sec.colour),cards=D.card.secCfg.look==="cards";
    h+='<div class="gsec item'+(cards?" "+compCls("blockFrame",["section",D.card.secCfg.glass?"glass":"","c-"+cardFam(sec.colour)]):"")+'" data-ref="sec:'+sec.id+'" style="--fam:'+col+';--famtint:color-mix(in srgb,'+col+' 8%,transparent)">'+sectionOpener(sec);
    if(si===0&&t)h+=testTile();
    var divider=pv("D.card.secCfg.divider");bl.forEach(function(b,i){if(i>0&&divider!=="none"){var dv=effectResolve({look:divider});if(dv)h+=lineSvg(dv)}h+=blockPreview(b,i)});h+='</div>'});
  return pipe("cardScreen.html",h+'<div style="height:60px"></div>');}
/* the Navigation Bar's items: the nav bar component (components/card.js), one per section shown on the bar, the chosen one the active
   section; with more sections than Items before More, the last is More (it opens Contents). Its look: the bar's classes, navBarDraw */
function navbar(){var c=D.card.ctl.bar,vis=D.card.sections.filter(shownOnBar),n=+c.more,act=vis.some(function(s){return s.id===ui.activeSec})?ui.activeSec:vis[0]&&vis[0].id,items=vis,more=false;
  if(vis.length>n){items=vis.slice(0,n-1);more=true}
  return compHtml("navBar",{part:"items",items:items.map(function(s){return{id:s.id,label:L(s.name),icon:sicon(s.icon),colour:s.colour,on:s.id===act}}),more:more?{label:TXT("nav_more"),icon:DOTS}:null})}
/* the bar's classes from the card's settings (Detail Card › 4.6 › Navigation Bar: D.card.ctl.bar); the host's own marks (a cue's ring) stay */
function navBarCls(){var c=D.card.ctl.bar;return COMPONENTS.navBar.barCls({indicator:c.indicator,chosenIcon:c.chosenIcon,chosenColour:c.chosenColour,iconColour:c.iconColour==="neutral"?"neutral":c.iconColour,
  labels:c.labels,shape:c.shape,fill:c.fill,position:c.pos,depth:c.depth})}
on("renderPhone.after",function(keep){var nb=document.getElementById("navbar"),c=D.card.ctl.bar;
  nb.style.display=ui.view==="main"&&c.on?"":"none";
  var old=ph.querySelector(".ts-locate");if(old)old.remove();
  /* the Locate pin: its component (components/card.js) with the card's Locate Button settings (4.6); its place is card/locate.js's pinLift */
  if(ui.view==="main"&&D.card.ctl.locate.on){var L2=D.card.ctl.locate;
    ph.insertAdjacentHTML("beforeend",compHtml("locatePin",{style:L2.style,colour:L2.colour,size:L2.size,float:L2.float&&motionOf("ambient loop")==="play",label:TXT("locate_label")}))}});

/* ----- the sections' events ----- */
ed.addEventListener("click",function(e){var t=e.target;
  if(t.closest("[data-secicon],[data-seccol],[data-secmove],[data-secdel],[data-secadd],[data-blockdef],[data-poisec]"))e.stopPropagation();

  var si=t.closest("[data-secicon]");if(si){var q2=si.dataset.secicon.split("|");secById(q2[0]).icon=q2[1];renderAll(true);show("main");return}
  var sc=t.closest("[data-seccol]");if(sc){var q3=sc.dataset.seccol.split("|");secById(q3[0]).colour=q3[1];renderAll(true);show("main","sec:"+q3[0]);return}
  var sm=t.closest("[data-secmove]");if(sm){var i=+sm.dataset.secmove,j=i+(+sm.dataset.dir);if(j<0||j>=D.card.sections.length)return;swap(D.card.sections,i,j);renderAll(true);show("main");return}
  var sd=t.closest("[data-secdel]");if(sd&&!sd.disabled){D.card.sections.splice(+sd.dataset.secdel,1);renderAll(true);return}
  var sa=t.closest("[data-secadd]");if(sa){var ns={id:nid("sec"),name:T("New section","Nova secção"),icon:"star",colour:"accent2",onBar:true,start:"inherit",kinds:[]};D.card.sections.push(ns);scopeExpandAll();ui.op["sec:"+ns.id]=true;renderAll(true);return}
  var bd=t.closest("[data-blockdef]");if(bd){ui.sel.blockDef=bd.dataset.blockdef;ui.op["bd:"+ui.sel.blockDef]=true;renderEditor();var b=D.poi.card.filter(function(x){return x.kind===ui.sel.blockDef})[0];show("main",b?"b:"+b.id:null);return}
  var ps=t.closest("[data-poisec]");if(ps){var id=ps.dataset.poisec;D.poi.poiSec[id]=D.poi.poiSec[id]==="hide"?"show":"hide";renderAll(true);show("main");return}},true);
ui.activeSec="about";ui.openSecs={about:true};
/* ----- card layouts: one scroll, tabs, pages, accordion ----- */
on("cardScreen.html",function(h){var lay=D.card.cardCfg.layout;if(lay==="scroll")return h;
  var d=document.createElement("div");d.innerHTML=h;var secs=d.querySelectorAll(".gsec");if(!secs.length)return h;
  var ids=Array.prototype.map.call(secs,function(x){return x.dataset.ref.slice(4)});if(ids.indexOf(ui.activeSec)<0)ui.activeSec=ids[0];
  /* Tabs: the chip row of the sections, the open one selected; Pages: the pager, two icon buttons around the dots (components/) */
  if(lay==="tabs"||lay==="pages"){var strip=lay==="tabs"?'<div class="card-tabs">'+compHtml("chipRow",{layout:"scroll",chips:ids.map(function(id){var s=secById(id);return compHtml("chip",{label:L(s.name),on:ui.activeSec===id,dot:"--ts-"+SEC_TOKEN_OF(s.colour),attrs:' data-tabsec="'+id+'"'})})})+'</div>':"";
    secs.forEach(function(x){if(x.dataset.ref!=="sec:"+ui.activeSec)x.remove()});
    var keep=d.querySelector(".gsec");if(keep){keep.insertAdjacentHTML("beforebegin",strip);
      if(lay==="pages"){var i=ids.indexOf(ui.activeSec);keep.insertAdjacentHTML("afterend",cardPager(ids[(i-1+ids.length)%ids.length],ids[(i+1)%ids.length],compHtml("progress",{form:"dots",n:i+1,m:ids.length,label:""})))}}}
  if(lay==="accordion")secs.forEach(function(x){var id=x.dataset.ref.slice(4),open=!!ui.openSecs[id],ey=x.querySelector(".ts-opener__eyebrow");
    var head=document.createElement("button");head.type="button";head.className="card-acc";head.dataset.accsec=id;head.setAttribute("aria-expanded",String(open));head.innerHTML=ey?ey.outerHTML+'<em>'+(open?"&#8722;":"+")+'</em>':id;if(ey)ey.remove();
    x.insertBefore(head,x.firstChild);if(!open)Array.prototype.slice.call(x.children,1).forEach(function(c){c.style.display="none"})});
  return d.innerHTML});

/* the section pager (Card Controls › Section pager): previous and next as icon buttons S in the 48 pt target, what is between them its own */
function cardPager(prev,next,mid){return'<div class="card-pager">'+compHtml("iconButton",{icon:"back",size:"s",aria:TXT("nav_pager_previous"),attrs:' data-pagesec="'+prev+'"'})+'<span class="card-pager__mid">'+mid+'</span>'+
  compHtml("iconButton",{icon:"chev",size:"s",aria:TXT("nav_pager_next"),attrs:' data-pagesec="'+next+'"'})+'</div>'}
screenDef("main",{name:"Main AR: the wall and its chrome, with the card sheet over it",draw:cardScreen});
/* a block kind's Section (Detail Card › 4.3 › the block, call 75 d): it leaves its old section's kinds and joins the one picked; one Undo
   step (renderAll(true)), the card shown at that section */
on("setOpt.answer",function(key,v){var m=/^blocksec\.(.+)$/.exec(key);if(!m)return;var k=m[1],sec=secById(v);if(!sec)return true;if(sec.kinds.indexOf(k)<0){
    D.card.sections.forEach(function(s){s.kinds=s.kinds.filter(function(x){return x!==k})});sec.kinds.push(k)}
  ui.sel.blockDef=k;ui.op["bd:"+k]=true;ui.op["bs:"+sec.id]=true;renderAll(true);show("main","sec:"+sec.id);return true});
on("curOf.answer",function(key){var m=/^blocksec\.(.+)$/.exec(key);if(m)return secOfKind(m[1])});
ed.addEventListener("change",function(e){var k=e.target.dataset&&e.target.dataset.sel;if(!k||k.indexOf("blocksec.")!==0)return;e.stopImmediatePropagation();setOpt(k,e.target.value)},true);
/* its demo: the block on the card, at its new section */
rowDemos(function(key){var m=/^blocksec\.(.+)$/.exec(key);if(m)return{block:m[1],wait:0}});
