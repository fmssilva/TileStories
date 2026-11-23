/* Lenses: the See it as chips, the tags per block, story row and guide step. */
D.card.lensCfg={on:true,story:true,min:2};P.lens="";
COMP.s8lens=["Audiences","Lenses"];FOCUS.s8lens=["main",".lensbar","half"];
/* the point's topics, and which blocks, story rows and guide steps belong to them (none = core, always shown) */
D.wall.lenses=[{id:"politics",name:T("Politics","Política")},{id:"architecture",name:T("Architecture","Arquitetura")},{id:"court",name:T("Court life","Vida na corte")}];
D.wall.tags={"r:r2":["politics"],"r:r4":["architecture","politics"],"r:r5":["court"],"r:r1":["architecture"],"r:r6":["architecture"],"b:b_fun":["court"],"b:b_ba":["architecture"]};
(function(){var t={g5:["court"],g6:["architecture"]};Object.keys(t).forEach(function(id){var s=byId(D.tour.guideSteps,id);if(s)s.topics=t[id]})})();
function lensOn(){return D.card.lensCfg.on&&taggedCount()>=D.card.lensCfg.min}
function taggedCount(){return Object.keys(D.wall.tags).filter(function(k){return(D.wall.tags[k]||[]).length}).length}
function lensName(id){var l=D.wall.lenses.filter(function(x){return x.id===id})[0];return l?L(l.name):id}
function fitsLens(tags){return!P.lens||!tags||!tags.length||tags.indexOf(P.lens)>=0}
/* the chip row: under the hero on the card, and at the top of the story page */
/* the registry's parts: the label the eyebrow role, a scrolling chip row of filter chips (one chosen) */
function lensBar(){return'<div class="lensbar" role="toolbar" aria-label="'+TXH("lens_label")+'"><span class="lbl '+compCls("type",["eyebrow"])+'">'+TXH("lens_label")+'</span>'+
  compHtml("chipRow",{layout:"scroll",chips:[["",TXT("lens_all")]].concat(D.wall.lenses.map(function(l){return[l.id,L(l.name)]})).map(function(c){return compHtml("chip",{label:c[1],on:P.lens===c[0],attrs:' data-lens="'+c[0]+'"'})})})+'</div>'}
on("renderPhone.after",function(keep){lensApply()});
function lensApply(){scr.querySelectorAll(".lensbar").forEach(function(b){b.remove()});scr.querySelectorAll(".lenshidden,.lensmark").forEach(function(e){e.classList.remove("lenshidden","lensmark")});scr.querySelectorAll(".lensbadge").forEach(function(e){e.remove()});
  if(!lensOn()){P.lens="";return}
  if(ui.view==="main"){var h=scr.querySelector(".hero");if(h)h.insertAdjacentHTML("afterend",lensBar())}
  else if(ui.view==="story"&&D.card.lensCfg.story){var f=scr.querySelector('[data-ref^="r:"]');if(f)f.insertAdjacentHTML("beforebegin",lensBar())}
  /* the rows and blocks of another lens step aside; a heading goes with its rows; the lens's own get its badge */
  var els=[].slice.call(scr.querySelectorAll("[data-ref]")).filter(function(e){return/^[rb]:/.test(e.dataset.ref)}),lastHead=null,headShown=false;
  els.forEach(function(e){var r=e.dataset.ref,isHead=r.indexOf("r:")===0&&(byId(D.poi.story,r.slice(2))||{}).kind==="heading";
    if(isHead){if(lastHead&&!headShown)lastHead.classList.add("lenshidden");lastHead=e;headShown=false;return}
    var tg=D.wall.tags[r],show=fitsLens(tg);if(!show)e.classList.add("lenshidden");else{headShown=true;if(P.lens&&tg&&tg.indexOf(P.lens)>=0){var host=e.querySelector(":scope > .mv")||e;host.classList.add("lensmark");host.insertAdjacentHTML("afterbegin",'<span class="lensbadge">'+compHtml("badge",{text:lensName(P.lens)})+'</span>')}}});
  if(lastHead&&!headShown&&P.lens)lastHead.classList.add("lenshidden");
  /* the chosen chip is always in view in its row */
  scr.querySelectorAll(".lensbar .ts-chiprow__in").forEach(function(c){var pr=c.querySelector("[aria-checked=true]");if(pr)c.scrollLeft=Math.max(0,pr.offsetLeft-c.offsetLeft-12)})}
/* a tap on a chip: the lens changes in place; the first core block in view stays where it was on the screen */
ph.addEventListener("click",function(e){var c=e.target.closest("[data-lens]");if(!c)return;e.stopPropagation();
  var top=scr.getBoundingClientRect().top,anchor=null,y=0;[].slice.call(scr.querySelectorAll("[data-ref]")).some(function(el){var r=el.getBoundingClientRect();if(r.bottom>top+60&&!(D.wall.tags[el.dataset.ref]||[]).length&&!el.classList.contains("lenshidden")){anchor=el;y=r.top;return true}});
  P.lens=c.dataset.lens;lensApply();if(anchor&&anchor.isConnected)scr.scrollTop+=(anchor.getBoundingClientRect().top-y)/(ph.getBoundingClientRect().height/ph.offsetHeight);
  var bar=scr.querySelector(".lensbar [aria-checked=true]");if(bar)bar.focus({preventScroll:true})},true);
/* the guide plays the core steps and the lens's own */
on("stepFits.ok",function(ok,st){return ok&&fitsLens(st.topics)});

/* Editor: 6 · See it as > Lenses (the chips); Places › 5 · Lenses (the point's topics, and what belongs to each) */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;var lk=innerOf(d,"s8");if(!lk)return d.innerHTML;
  lk.insertAdjacentHTML("beforeend",comp("s8lens","“See it as” chips: a topic of the point, chosen during the visit",
    row("Lenses",pseg("D.card.lensCfg.on",["true","false"],["On","Off"]),"Chips under the hero (Everything, then the point's topics). A chip keeps the core blocks and the chosen topic's; the other topics' blocks step aside. Nothing moves: the order stays, the first block in view stays where it was, and the topic's blocks get its badge. Never asked at the first card.")+
    row("On the story page too",pseg("D.card.lensCfg.story",["true","false"],["Yes","No"]),"The same chips at the top of the story; a heading goes with its rows.")+
    row("Shown from",pseg("D.card.lensCfg.min",["2","3","4"],["2 tagged","3 tagged","4 tagged"]),"The chips show only when the point has at least this many blocks tagged with a topic.")));
  var f=innerOf(d,"s8lens");if(f)f.insertAdjacentHTML("beforeend",ownbar("s8lens")+ownPanels("s8lens"));return d.innerHTML});
function tagItems(){var out=[];(D.poi.card||[]).forEach(function(b){out.push({ref:"b:"+b.id,label:"Card · "+(b.kind||"")+" · "+b.id.replace(/^b_/,"")})});
  D.poi.story.forEach(function(r){if(r.kind!=="heading")out.push({ref:"r:"+r.id,label:"Story · "+(r.pattern?((patternById(r.pattern)||{}).name||r.pattern):(KIND[r.kind]?KIND[r.kind].n:r.kind))+" · "+r.id})});return out}
/* the wall's topics (Detail Card › 4.7 See it as: a vocabulary every place and route picks from; call 75 d, edit in place): one foldout
   per topic, its line its name in EN · PT and how many of this place's blocks, rows and steps it tags; opened, its words and Remove.
   Drawn alone: the Detail Card never builds Places' document */
function lensUses(id){var n=0;Object.keys(D.wall.tags).forEach(function(k){if((D.wall.tags[k]||[]).indexOf(id)>=0)n++});(ui.fullSteps||D.tour.guideSteps).forEach(function(s){if((s.topics||[]).indexOf(id)>=0)n++});return n}
edPart("s8topics",function(){return fo("s8topics",'The wall\'s topics <span class="sub">· the “See it as” chips each place tags its blocks with · '+D.wall.lenses.length+' topics</span>',null,function(){
  return D.wall.lenses.map(function(l,i){var n=lensUses(l.id);
    return fo("lens:"+l.id,'<b>'+esc(wordIn(l.name,"en"))+'</b> <span class="uses">· '+esc(wordIn(l.name,"pt"))+'</span> <span class="sub">· '+(n?n+" tagged on this place":"not used on this place")+'</span>',null,function(){
      var box=kWords(l.name,function(c){return'data-lensn="'+i+'|'+c+'" aria-label="'+esc("Topic "+l.id+" ("+langNameEn(c)+")")+'"'});
      return row("Its name",box+kWordMarks(box),"The chip's words, in every language.",true)+'<div class="btnrow"><button class="del" type="button" data-lensdel="'+i+'">Remove</button></div>'},3)}).join("")+
    '<div class="btnrow"><button class="ubtn sm" type="button" data-lensadd="1">+ Add a topic</button></div>'},2)});
/* a block's, story row's or guide step's Topics (call 75 d, edit in place: 3.3.10's matrix folded into each item), beside its Shown: one
   chip per wall topic, pressed when the item is about it (several may be). It writes D.wall.tags[ref] (a block b:, a story row r:) or
   the step's topics (g:). Unity: the block's, row's and step's topic list (keys of the wall's topics) */
function itemTopics(ref){if(ref.indexOf("g:")===0){var st=byId(ui.fullSteps||D.tour.guideSteps,ref.slice(2));return st&&st.topics||[]}return D.wall.tags[ref]||[]}
function kTopicsRow(ref){var tg=itemTopics(ref);return row("Topics",'<div class="filters ktopics">'+D.wall.lenses.map(function(l){return'<button class="chip" type="button" data-topic="'+esc(ref+"|"+l.id)+'" aria-pressed="'+(tg.indexOf(l.id)>=0)+'">'+esc(L(l.name))+'</button>'}).join("")+'</div>',
  "The wall's topics this is about (Detail Card › 4.7 See it as). A visitor who picks one of them on the card keeps it, with the topic's badge; one who picks another sees it step aside. None: core, always shown.")}
/* Places › 3.3.10 Lenses: the lenses' state for this place, read from 4.7, and what is tagged here, each a link to its own foldout (its
   Topics row); the topics themselves are tagged in place */
function lensTaggedHere(){var out=[];tagItems().forEach(function(it){var tg=D.wall.tags[it.ref]||[];if(tg.length)out.push({go:it.ref.indexOf("b:")===0?"cb:"+it.ref.slice(2):"story:"+it.ref.slice(2),label:it.label,tg:tg})});
  (ui.fullSteps||D.tour.guideSteps).forEach(function(st,j){if((st.topics||[]).length)out.push({go:"gstep:"+st.id,label:"Guide · step "+(j+1),tg:st.topics})});return out}
on("edMarker.html",function(h){var here=lensTaggedHere();
  var t=note("Each block, story row and guide step says its topics in its own foldout: its Topics row, beside Shown (3.3.7 Card, 3.3.8 Guide script). Untagged ones are core and always shown.")+
    edRefRow("Lenses","D.card.lensCfg.on","4.7","s8lens")+edRefRow("Shown from (tagged blocks and rows)","D.card.lensCfg.min","4.7","s8lens")+
    '<div class="note'+(taggedCount()<D.card.lensCfg.min?" warn":"")+'">'+taggedCount()+' tagged on the card and the story'+(taggedCount()<D.card.lensCfg.min?": the chips need "+D.card.lensCfg.min+".":".")+'</div>'+
    (here.length?'<div class="lenshere">'+here.map(function(x){return'<button class="del" type="button" data-goloc="'+esc(x.go)+'">'+esc(x.label)+' · '+esc(x.tg.map(lensName).join(", "))+' ›</button>'}).join("")+'</div>':"");
  var sec=fo("m5",'Lenses <span class="sub">· '+here.length+' tagged here</span>',["new","NEW"],t,1);var i=h.lastIndexOf('<div class="json">');return i<0?h+sec:h.slice(0,i)+sec+h.slice(i)});
/* a topic chip of an item's Topics row: pressed or let go, one Undo step */
ed.addEventListener("click",function(e){var t=e.target.closest("[data-topic]");if(!t)return;e.stopPropagation();var q=t.dataset.topic.split("|"),list;
  if(q[0].indexOf("g:")===0){var st=byId(ui.fullSteps||D.tour.guideSteps,q[0].slice(2));if(!st)return;list=st.topics=st.topics||[]}else list=D.wall.tags[q[0]]=D.wall.tags[q[0]]||[];
  var i=list.indexOf(q[1]);if(i<0)list.push(q[1]);else list.splice(i,1);renderAll(true)},true);
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.lensn)return;e.stopImmediatePropagation();var q=t.dataset.lensn.split("|");kWordSet(D.wall.lenses[+q[0]].name,q[1],t.value);clearTimeout(ui.lensT);ui.lensT=setTimeout(function(){renderPhone(true)},250)},true);
ed.addEventListener("click",function(e){var t=e.target.closest("[data-lensadd],[data-lensdel]");if(!t)return;e.stopPropagation();
  if(t.dataset.lensadd){var n=D.wall.lenses.length+1;D.wall.lenses.push({id:"topic"+n,name:T("Topic "+n,"Tema "+n)})}
  else{var l=D.wall.lenses.splice(+t.dataset.lensdel,1)[0];Object.keys(D.wall.tags).forEach(function(k){D.wall.tags[k]=D.wall.tags[k].filter(function(x){return x!==l.id})});(ui.fullSteps||D.tour.guideSteps).forEach(function(s){if(s.topics)s.topics=s.topics.filter(function(x){return x!==l.id})});if(P.lens===l.id)P.lens=""}
  renderAll(true)},true);
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("D\\.card\\.ctl\\.jump\\.","D\\.card\\.ctl\\.jump\\.|D\\.card\\.lensCfg\\.story|D\\.card\\.lensCfg\\.min"));
/* the self-test's view of the phone includes the chips and what a lens hides */
on("modelSig.sig",function(h){return h+"#lens:"+(lensOn()?(D.card.lensCfg.story?"s":"")+P.lens+"|"+D.wall.lenses.map(function(l){return l.id+":"+L(l.name)}).join(",")+"|"+JSON.stringify(D.wall.tags):"off")});
/* each row's demo: the See it as chips under the hero; on the story page */
rowDemos({"D.card.lensCfg.on":{stop:"full",ring:".lensbar|.hero"},"D.card.lensCfg.min":{stop:"full",ring:".lensbar|.hero"},"D.card.lensCfg.story":{view:"story",ring:".lensbar|.scr > .ts-topbar"}});
