/* Stories everywhere (round 80 % Stories, calls 178, 196; study _4.9 P6, P7, P8, F10 b, §5.4, §5.8; the rules: world/story-shelf-plan.js):
   - The visit's story memory (P.stories, its one writer): a story is heard at its Look up (world/story-show.js emits story.heard) or when
     the album tells a set's story; Heard ✓ everywhere; never offered twice; a new visit keeps what was heard only when Remember across
     visits is On and the visitor's Suggestions remember the visit (storyMemNext).
   - The shelf (P6), finite and honest: Explore › Stories (every story once, grouped by the wall's sections, its kind, its length at this
     visit, Heard ✓, "n of m heard"; App › 1.3 › Explore menu › Stories: On / Off and Where it sits) and the card's Stories section (every
     story of the place, under the hero). A tap tells it the way that fits (on the wall with the camera, else like a film); nothing plays
     the next one by itself.
   - The ambient story offer (P7): one owner of the unprompted offers: route-ambient.js's look (a place held 12 s) asks amb.woke; after the
     one pace (world/suggest-moments.js) a story whose first place it is may be offered (storyOfferDue: unheard, never offered, 4 min
     between two story offers), else the place's own offer.
   - The question after a story may join the rally (F10 b): a heard story's rally question joins the bank (rally.bank, wall.question).
   - The visit card's Your stories (P8): the stories heard this visit (screen/visit-card.js draws them).
   Unity PROPOSED: StoryMemory (the visit's), StoryShelfView (UI Toolkit ListView, grouped), CardStoriesView, StoryOfferRule in
   AmbientPivotRule. */
D.app.explore.stories=true;
["st_shelf","st_shelf_n","st_shelf_here","st_heard","st_len","st_more"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
P.stories=null;

/* ----- the visit's memory ----- */
/* the visit's key: the visitor's visit (Guidance's memory: a new visit, a return after 30 min) and the saved place's visit */
function stMemKey(){var V=P.gdVisitor||{};return(V.visits||1)+"@"+((V.visit||{}).at||0)+"|"+G.svVisit}
/* the memory now: a new visit starts a new one (keeping the heard stories when allowed) */
function stMem(){var k=stMemKey(),M=P.stories;if(!M||M.key!==k){var V=P.gdVisitor||{},n=M?storyMemNext(M,{returning:(V.visits||1)>1,remember:D.guidance.remember!==false,pref:typeof sgPref==="function"?sgPref():"visit"}):storyMemNew();
    n.key=k;P.stories=M=n}return M}
function stMemPut(m){m.key=stMemKey();P.stories=m}
/* a story heard (its end kind for the next story's end rule) */
function storyHeardNow(id,end){stMemPut(storyHeardAdd(stMem(),id,end));emit("story.memory",id)}
function storyHeardIs(id){return storyIsHeard(stMem(),id)}
/* the scenes' and the Editor's demos: a visit with nothing heard */
function storyMemReset(){P.stories=null;stMem()}
on("story.heard",function(o){if(o&&o.id)storyHeardNow(o.id,o.end)});
on("album.story",function(z){if(z)storyHeardNow("set:"+z,"none")});

/* ----- the shelf ----- */
/* a story's shelf facts for the visitor: its first place along the wall, its length at this visit, its places' names */
function stShelfFacts(sto,c){var pl=storyPlaces(sto),p=pl[0]?placeById(pl[0]):null,P0=storyPlan(sto,c);
  return{id:sto.id,name:storyWord(sto.name,c)||(sto.title?L(sto.title):sto.id),kind:sto.kind||"history",x:p?p.pos.x:null,len_s:P0.len_s,places:pl.map(function(id){return rtName(id)})}}
function stShelfNow(){var c=stCtx();return storyShelf(storyShelfList().filter(function(x){return x.beats&&x.beats.length}).map(function(x){return stShelfFacts(x,c)}),wallSections().map(function(s){return{id:s.id,name:L(s.z.name),x0:s.x0,x1:s.x1}}),stMem())}
function stShelfOn(){return D.app.explore.stories!==false&&D.app.explore.stories!=="false"&&LAB.wall==="lisbon"}
/* a story's row: its kind, its length at this visit, Heard ✓ */
function stShelfRow(r){var m=Math.max(1,Math.round(r.len_s/60)),line=TXT("st_kind_"+r.kind)+" · "+fmt(TXT("st_len"),fmtNum(m))+(r.heard?" · "+TXT("st_heard"):"");
  return{lead:{icon:"bookOpen"},title:r.name,line:line,trail:{chev:1},attrs:' data-xpstory="'+esc(r.id)+'" tabindex="0"'+(r.heard?' data-heard="1"':"")}}
/* Explore › Stories: n of m heard, then each section's stories */
function stShelfHtml(){if(!stShelfOn())return"";var SL=stShelfNow();if(!SL.n)return"";
  return'<section class="xp-sec xp-st" data-xpsec="stories"><div class="xp-st__h"><b class="'+compCls("type",["eyebrow"])+'">'+TXH("st_shelf")+'</b><small class="xp-st__n '+compCls("type",["caption"])+'">'+esc(fmt(TXT("st_shelf_n"),fmtNum(SL.heard),fmtNum(SL.n)))+'</small></div>'+
    SL.groups.map(function(g){return'<div class="xp-zone" data-xpzone="'+esc(g.id)+'"><small class="xp-zone__t '+compCls("type",["caption"])+'">'+esc(g.name)+'</small>'+compHtml("list",{rows:g.rows.map(stShelfRow)})+'</div>'}).join("")+'</section>'}
/* the shelf as a section of Explore (round L2c: its place in each audience's order, App › 1.3.6 › Explore › Sections) */
sectionDef("explore","stories",{name:"Stories",line:"the shelf: every story once, n of m heard",on:"D.app.explore.stories",draw:stShelfHtml});
/* a row's tap: the story told the way that fits (storyPlay: on the wall with the camera, else like a film) */
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-xpstory]");if(!t)return;e.preventDefault();e.stopPropagation();feedback("tap");if(typeof findReset==="function")findReset();
  storyPlay(t.dataset.xpstory,{by:t.closest(".st-shelf")?"the card's Stories":"the shelf"})},true);

/* ----- the card's Stories section: the place's stories, the 3 nearest first (call 199 (2): its own, then the ones passing through,
   unheard before heard; storyCardPick), then "More stories ›" (Explore › Stories at that place's section), under the hero ----- */
function stCardIds(pt){return(D.wall.pois||[]).filter(function(p){return p.card===pt||p.point===pt}).map(function(p){return p.id})}
function stCardStories(pt){var ids=stCardIds(pt);
  return storyShelfList().filter(function(x){return x.beats&&x.beats.length&&(x.point===pt||storyPlaces(x).some(function(id){return ids.indexOf(id)>=0}))})}
/* each story's facts for the pick: its own (its card's, or it starts here), how far along the wall its nearest place is, heard */
function stCardFacts(pt,list){var ids=stCardIds(pt),me=ids[0]?placeById(ids[0]):null,mem=stMem();
  return list.map(function(x){var pl=storyPlaces(x),dx=me?Math.min.apply(null,[1e9].concat(pl.map(function(id){var q=placeById(id);return q?Math.abs(q.pos.x-me.pos.x):1e9}))):0;
    return{id:x.id,own:x.point===pt||ids.indexOf(pl[0])>=0,dx:dx,heard:storyIsHeard(mem,x.id)}})}
function stCardHtml(pt){if(!stShelfOn())return"";var c=stCtx(),list=stCardStories(pt);if(!list.length)return"";var mem=stMem(),pick=storyCardPick(stCardFacts(pt,list)),by={};list.forEach(function(x){by[x.id]=x});
  var ids=stCardIds(pt),me=ids[0]?placeById(ids[0]):null,sec=me&&typeof findSecOf==="function"?findSecOf(me):"";
  return'<section class="st-shelf" data-stshelf="'+esc(pt)+'"><b class="'+compCls("type",["eyebrow"])+'">'+TXH("st_shelf_here")+'</b>'+
    compHtml("list",{enter:uiEntering("card"),rows:pick.ids.map(function(id){var x=by[id],f=stShelfFacts(x,c);f.heard=storyIsHeard(mem,x.id);return stShelfRow(f)})})+
    (pick.more?compHtml("button",{label:fmt(TXT("st_more"),fmtNum(pick.more)),kind:"text",size:"s",hook:"st-more",attrs:' data-stmore="'+esc(sec)+'"'}):"")+'</section>'}
/* More stories ›: Explore › Stories, scrolled to the place's section of the shelf */
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-stmore]");if(!t)return;e.preventDefault();e.stopPropagation();feedback("tap");
  ui.xpStoryAt=t.dataset.stmore||"";goScreen("explore",{stop:"closed"});renderPhone(false)},true);
on("renderPhone.after",function(){if(ui.view!=="explore"||ui.xpStoryAt==null)return;var z=ph.querySelector('.xp-st [data-xpzone="'+ui.xpStoryAt+'"]')||ph.querySelector(".xp-st");ui.xpStoryAt=null;if(z)z.scrollIntoView({block:"start"})});
on("cardScreen.html",function(h){if(typeof inDemoCard!=="undefined"&&inDemoCard)return h;var pt=ui.m&&ui.m.poi||"painting",c=stCardHtml(pt);if(!c)return h;
  var i=h.indexOf('<div class="hero"');if(i<0)return c+h;var j=h.indexOf("</div></div>",i);return j<0?h:h.slice(0,j+12)+c+h.slice(j+12)});
on("story.memory",function(){if(ui.view==="explore"||ph.querySelector(".st-shelf"))renderPhone(false)});

/* ----- the ambient story offer (P7): one owner, amb.woke, after the one pace ----- */
/* the stories the guide may offer at a look: the 6.4 stories and the cards', never a story route's own story (offered as a route: Explore ›
   Tours, the welcome) */
function stOfferStories(){return storyList().filter(function(x){return(x.home==="list"||x.home==="card")&&!(D.wall.routes||[]).some(function(r){return r.story===x.id})}).map(function(x){return{id:x.id,first:storyPlaces(x)[0]||""}})}
on("amb.woke",function(id){if(!worldOn()||G.on||G.scene||G.story||ui.tc)return;var due=storyOfferDue(stOfferStories(),id,stMem(),rtNow());if(!due.id)return;
  var sto=storyOf(due.id);if(!sto)return;stMemPut(storyOffered(stMem(),due.id,rtNow()));if(typeof gdLog==="function")gdLog("route","ambient offer · a story: "+storyWord(sto.name,stCtx()));stOfferAsk({sto:sto,place:id});return true});

/* ----- the question after a story may join the rally (F10 b): a heard story's rally question, the rally's own shape ----- */
function stRallyQs(){var mem=stMem();return(D.wall.stories||[]).filter(function(x){return x.end&&x.end.rally&&storyIsHeard(mem,x.id)}).map(function(x){var R=x.end.rally;return{id:"st:"+x.id,shown:"all",ok:R.ok.slice(),choices:R.choices.slice(),q:R.q,why:R.why,story:x.id}})}
on("rally.bank",function(bank){return bank.concat(stRallyQs())});
on("wall.question",function(id){var m=/^st:(.+)$/.exec(id||"");if(!m)return;return stRallyQs().filter(function(q){return q.id===id})[0]||undefined});

/* ----- the visit card's Your stories (P8): the stories heard this visit, by name ----- */
function stVisitStories(){var c=stCtx();return stMem().heard.map(function(id){var x=storyOf(id);return x?{id:id,name:storyWord(x.name,c)||(x.title?L(x.title):id)}:null}).filter(Boolean)}
function stShelfCount(){return storyShelfList().filter(function(x){return x.beats&&x.beats.length}).length}

/* ----- the Editor: App › 1.3 › Explore menu's passive line; Places › the POI › 7 Card › its Stories section (a view: every story that
   touches this place, read only, each with Edit in its home ›; a view stores nothing) ----- */
function stShelfLine(){var L0=storyShelfList().filter(function(x){return x.beats&&x.beats.length}),k={};L0.forEach(function(x){k[x.kind||"history"]=1});var h=stMem().heard.length+stMem().kept.length;
  return L0.length+" stories · "+Object.keys(k).length+" kinds · "+h+" heard by this visitor"}
function stHomeOf(x){var p=x.place&&placeById(x.place);return x.home==="list"?{to:"6.4",at:"sty:"+x.id,label:"Experiences › 6.4 Stories"}:x.home==="card"?{to:"3.3.7",at:"cb:"+x.block,label:"its card's Story block"}:x.home==="set"?{to:"3.2",at:"zone:"+x.zone,label:"Places › Zones › the section"}:{to:"6.4",at:"",label:"Experiences › 6.4"}}
COMP["pl:stories"]=["Places","the POI › 7 Card › Stories"];
edPart("pl:stories",function(){var pt=ui.m&&ui.m.poi||"painting",list=stCardStories(pt),c=stCtx();return fo("pl:stories",'Its Stories section <span class="sub">· '+list.length+(list.length===1?" story":" stories")+' of this place, a view</span>',null,function(){
  return note("The card's Stories section lists every story that touches this place, under its picture (App › 1.3 › Explore menu › Stories switches it with the shelf). A view: each story is edited in its home.")+
    (list.length?list.map(function(x){var h=stHomeOf(x),f=stShelfFacts(x,c);return refRow(f.name,TXT("st_kind_"+f.kind)+" · "+fmt(TXT("st_len"),fmtNum(Math.max(1,Math.round(f.len_s/60))))+" · "+f.places.join(", "),'data-stedit="'+esc(x.id)+'" data-gonode="'+esc(h.to+(h.at?"|"+h.at:""))+'"',"Edit in its home","Its home: "+h.label+". Read only here.")}).join(""):note("No story touches this place yet."))},3)});
/* Edit in its home: a 6.4 story opens as the current one */
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-stedit]");if(!t)return;var id=t.dataset.stedit;if((D.wall.stories||[]).some(function(x){return x.id===id})){ui.storyEd=id;Object.keys(ui.op).forEach(function(k){if(k.indexOf("sty:")===0)ui.op[k]=false})}},true);
