/* The suggestions in the page (round P10.7f, call 145 e, g; study _4.7 v1 §4, §6.4): the one owner of a place's facets as the graph and
   the medals read them (placeFacetVals), the wall's graph (world/suggest-graph.js) made once per change of the author's data, each place's
   Linked places, Azu's line for an edge (suggestLine: §4.7's templates, the words sg_*), the Editor's Linked places accordion (Places ›
   3.3.1 Identity, edited in place: Confirm, Edit the why, Hide, Show again, leave a fact out, + Link a place: one Undo step each through
   the Editor's write point), a block's Facts found in its text (accepted in place), and the edges' voice lines. What offers them to the
   visitor (the ranker, the moments, the one pace) is P10.7g's. Unity (PROPOSED): SuggestGraph over WallPlace.Links (PlaceLink), the POI
   Editor's place foldout drawing the same accordion; ShownTags.Facts on a block. */
scopeDeclare("D.wall.pois.*.links.*.why","words");
/* a block's or story row's accepted facts (b:<id> / r:<id> -> [term ids]): the people and styles its words name, accepted by the author;
   they join the place that really tells the card (its card's point stands on it) */
D.wall.facts={};
/* ----- the facets: one reader ----- */
/* the motifs a place shows: its own, then each find's whose zone lies in the place's section */
function placeMotifs(p){var out=((p.facts||{}).motif||[]).slice(),secs=wallSections(),sec=findSecOf(p);
  wallFinds().forEach(function(f){var m=f.home&&f.home.motif;if(!m||out.indexOf(m)>=0)return;if(f.zones.some(function(id){var z=zoneById(id),c=z&&zoneMid(z),s=c&&zoneSectionOf(c.x,secs);return s&&s.id===sec}))out.push(m)});return out}
/* the facts the blocks a place really tells name (accepted in each block's Facts row) */
function placeBlockFacts(p){if(!p||!p.card||pointPlace(p.card)!==p)return[];var out=[];Object.keys(D.wall.facts||{}).forEach(function(r){if(!sgRefShown(r))return;(D.wall.facts[r]||[]).forEach(function(t){if(out.indexOf(t)<0)out.push(t)})});return out}
function sgRefShown(ref){return /^b:/.test(ref)?!!byId(D.poi.card||[],ref.slice(2)):/^r:/.test(ref)?!!byId(D.poi.story||[],ref.slice(2)):false}
/* a place's values on every facet the graph and the medals read (§4.1): {people, style, era, fate, today, fn, category, interest, motif,
   section}. Eras come from its Built years (8.2's spans), the fate from its condition, the categories main and Also, the interests the
   roll-up with its own picks, the motifs its own and its section's finds' */
function placeFacetVals(p){var f=p.facts||{},bf=placeBlockFacts(p),kindOf=function(id){var t=byId(D.wall.terms,id);return t&&t.kind},era=[];
  (p.built||[]).forEach(function(y){var t=termEraOf(y);if(t&&era.indexOf(t.id)<0)era.push(t.id)});
  var people=(f.people||[]).map(function(x){return x.t}),style=(f.style||[]).slice();bf.forEach(function(t){var k=kindOf(t);if(k==="person"&&people.indexOf(t)<0)people.push(t);if(k==="style"&&style.indexOf(t)<0)style.push(t)});
  return{people:people,style:style,era:era,fate:placeFate(p)?[placeFate(p)]:[],today:placeToday(p)==="standing"?["standing"]:[],fn:(f.fn||[]).slice(),category:placeCats(p),
    interest:placeInterests(p),motif:placeMotifs(p),section:[findSecOf(p)]}}
/* the wall's places as the graph takes them: their metres along the real wall (the Lab's plane taken as the real 22.5 m wall) */
function sgPlaces(){var W=D.wall.plane.w||1;return D.wall.pois.map(function(p){return{id:p.id,m:p.pos.x/W*ROUTE_FLEX.real_m,soon:!!p.soon,vals:placeFacetVals(p)}})}
/* every place's links as the graph takes them ({a: the place it is stored on, b, why, state, facet}) */
function sgLinks(){var out=[];D.wall.pois.forEach(function(p){(p.links||[]).forEach(function(l){if(l&&l.place&&l.place!==p.id)out.push({a:p.id,b:l.place,why:l.why,state:l.state,facet:l.facet||"",by:p.id})})});return out}
/* the graph for an audience, made again only when the author's data it reads changed */
var SG_MEMO={};
function sgSig(){return JSON.stringify([D.wall.pois.map(function(p){return[p.id,p.category,p.also,p.status,p.soon,p.today,p.built,p.facts,p.ints,p.links,p.pos.x,p.card,p.level]}),
  D.wall.terms.map(function(t){return[t.id,t.kind,t.from,t.to]}),(D.wall.zones||[]).map(function(z){return[z.id,z.find,z.motif,z.x1]}),D.wall.tags,D.wall.facts,D.wall.conditions.map(function(c){return c.key}),D.wall.cats.map(function(c){return c.key})])}
function sgGraph(aud){aud=aud==="fun"?"fun":"expert";var k=sgSig();if(!SG_MEMO[aud]||SG_MEMO[aud].k!==k)SG_MEMO[aud]={k:k,g:graphOf(sgPlaces(),sgLinks(),aud)};return SG_MEMO[aud].g}
/* one place's Linked places for an audience ({top, more, hidden}: world/suggest-graph.js topLinks) */
function placeLinks(p,aud){return p?topLinks(p.id,sgGraph(aud||audienceNow()),SUGGEST_RULES.top):{top:[],more:[],hidden:[]}}
/* the places a place links to, strongest first (its own links, then its proposals; never hidden, never Coming soon): the Related block's
   Linked source and the tour's end's picks read them */
function placeLinkedIds(p,aud){var L=placeLinks(p,aud);return L.top.concat(L.more).map(function(e){return linkOther(e,p.id)}).filter(function(id){var q=placeById(id);return q&&!q.soon})}
/* ----- the reason and Azu's line ----- */
var SG_ROLE={built:"Same architect",ordered:"Same patron",lived:"Same resident",story:"Same story"};
function sgTermName(id,lang){var t=byId(D.wall.terms,id);return t?wordIn(t.name,lang||"en"):String(id||"")}
function sgPeopleRole(e,v){var role=function(id){var p=placeById(id),x=p&&((p.facts||{}).people||[]).filter(function(q){return q.t===v})[0];return x?x.role:""},ra=role(e.a),rb=role(e.b);return ra&&ra===rb?ra:ra||rb}
/* the reason chip in the Editor: the facet and its value ("Same architect · Filippo Terzi"); the author's own "Your link" */
function sgReason(e,from){var m=e.ms[0];if(!m)return"";var v=m.v;
  if(m.f==="story")return e.link&&e.link.by&&e.link.by!==from?"Your link · from "+L(placeById(e.link.by).name):"Your link";
  if(m.f==="people"){var r=sgPeopleRole(e,v);return(SG_ROLE[r]||"Same person")+" · "+sgTermName(v)}
  if(m.f==="fate")return v==="fate_lost"?"Also lost in 1755":v==="fate_survived"?"Also came through 1755":"Also damaged in 1755";
  if(m.f==="today")return"Also still standing";if(m.f==="near")return"Right beside it · "+v+" m";
  if(m.f==="category")return"Also · "+L(wallCat({category:v}).name);if(m.f==="section"){var z=zoneById(v);return"Same part of the wall · "+(z?L(z.name):v)}
  return({style:"Same style",era:"Same years",fn:"Same use",interest:"Same interest",motif:"Same motif"}[m.f]||m.f)+" · "+sgTermName(v)}
/* how far the other place is, in Azu's words (§4.7: under 3 m, under 8 m, further) */
function sgWhere(d,lang,aud){return wordIn(D.words.tx[d<3?"sg_where_next":d<8?"sg_where_along":"sg_where_far"],lang,aud)}
/* Azu's line for an edge, said at the place `from` about the other one: the reason's template (Fun and Expert, every language) filled
   with the other place's name, its distance and the facet's value. Unity: SuggestLines (PROPOSED) in the guide's strings */
function suggestLine(e,from,aud,lang){var m=e.ms[0];if(!m)return"";lang=lang||langNow().lang;aud=aud||audienceNow();var to=placeById(linkOther(e,from)),me=placeById(from);if(!to||!me)return"";
  var W=D.wall.plane.w||1,d=Math.abs(to.pos.x-me.pos.x)/W*ROUTE_FLEX.real_m,key="sg_"+m.f,val="",ph="",yr="";
  if(m.f==="people")key=sgPeopleRole(e,m.v)==="built"?"sg_people_built":"sg_people";
  if(m.f==="fate")key=m.v==="fate_lost"?"sg_fate_lost":m.v==="fate_survived"?"sg_fate_intact":"sg_fate_damaged";
  if(m.f==="category")val=wordIn(wallCat({category:m.v}).name,lang);else if(m.f==="section"){var z=zoneById(m.v);val=z?wordIn(z.name,lang):""}
  else if(m.f==="interest"||m.f==="people"||m.f==="style"||m.f==="motif"||m.f==="era")val=sgTermName(m.v,lang);
  if(m.f==="fn"){var t=byId(D.wall.terms,m.v);ph=t&&t.phrase?wordIn(t.phrase,lang):sgTermName(m.v,lang)}
  if(m.f==="era"){var et=byId(D.wall.terms,m.v);yr=(to.built||[]).filter(function(y){var x=termEraOf(y);return x&&x.id===m.v})[0]||""}
  var why=m.f==="story"&&e.link?String(wordIn(e.link.why,lang,aud)||"").trim():"";if(m.f==="story"&&!why)key="sg_story_plain";
  var s=String(wordIn(D.words.tx[key],lang,aud)||"");s=s.replace(/\{where\}/g,sgWhere(d,lang,aud)).replace(/\{value\}/g,val).replace(/\{phrase\}/g,ph).replace(/\{year\}/g,yr).replace(/\{why\}/g,why);
  return nameIn(s,"{place}",wordIn(to.name,lang),lang).replace(/^\s*(\S)/,function(c){return c.toUpperCase()})}
/* ----- the author's decisions: one record a pair and kind, stored on the place where it was made ----- */
/* the records of a pair (either way round): [{p (the place holding it), i, l}] */
function sgRecs(a,b){var out=[];[a,b].forEach(function(id,k){var p=placeById(id),o=k?a:b;(p&&p.links||[]).forEach(function(l,i){if(l.place===o)out.push({p:p,i:i,l:l})})});return out}
function sgDrop(a,b,test){sgRecs(a,b).reverse().forEach(function(r){if(test(r.l))r.p.links.splice(r.p.links.indexOf(r.l),1)})}
function sgAdd(from,to,rec){var p=placeById(from);if(!p)return;p.links=p.links||[];rec.place=to;p.links.push(rec)}
/* an action on the row of `to` in `from`'s accordion: confirm, hide, show (again), why (Edit the why: the edge becomes an own link),
   unlink (an own link removed), off (a fact left out), on (a fact put back), add (+ Link a place) */
function sgAct(kind,from,to,facet){var own=function(l){return l.state==="own"},hid=function(l){return l.state==="hidden"&&!l.facet},conf=function(l){return l.state==="confirmed"};
  var e=sgGraph(audienceNow()).filter(function(x){return x.a===from&&x.b===to||x.a===to&&x.b===from})[0];
  if(kind==="confirm"){sgDrop(from,to,conf);sgAdd(from,to,{state:"confirmed",facet:e&&e.why||""})}
  else if(kind==="hide"){sgDrop(from,to,function(l){return own(l)||conf(l)||hid(l)});sgAdd(from,to,{state:"hidden"})}
  else if(kind==="show")sgDrop(from,to,hid);
  else if(kind==="why"||kind==="add"){sgDrop(from,to,function(l){return conf(l)||hid(l)});if(!sgRecs(from,to).some(function(r){return own(r.l)}))sgAdd(from,to,{state:"own",why:T("","")})}
  else if(kind==="unlink")sgDrop(from,to,own);
  else if(kind==="off"){sgDrop(from,to,function(l){return l.state==="hidden"&&l.facet===facet});sgAdd(from,to,{state:"hidden",facet:facet})}
  else if(kind==="on")sgDrop(from,to,function(l){return l.state==="hidden"&&l.facet===facet})}
/* ----- the Editor: Places › 3.3.1 Identity › Linked places (study §4.3, E4, E5: an accordion edited in place, passive by default) ----- */
var SG_FACET_NAME={story:"Your link",people:"People",style:"Style",era:"Years",fate:"1755",today:"Today",fn:"Function",category:"Category",interest:"Interest",motif:"Motif",section:"Section",near:"Near"};
function sgDotsHtml(s){var n=linkDots(s);return'<span class="uses" aria-label="'+n+' of 3">'+"\u25CF".repeat(n)+"\u25CB".repeat(3-n)+'</span>'}
var SG_STATE_WORD={glance:"to glance at",confirmed:"\u2713 confirmed",own:"your link",hidden:"hidden",proposed:""};
/* one row: its line (the other place, the reason chip, the dots, the state), opened: Azu's line, the facts it rests on, the actions */
function sgRowHtml(p,e){var to=placeById(linkOther(e,p.id)),st=linkState(e),q=esc(p.id+"|"+to.id),nm=esc(L(to.name))+(to.soon?' <span class="sub">· coming soon</span>':"");
  var line=(st==="hidden"?"<s>"+nm+"</s>":"<b>"+nm+"</b>")+' <span class="tagchip">'+esc(sgReason(e,p.id))+'</span> '+sgDotsHtml(e.s)+(SG_STATE_WORD[st]?' <span class="sub">· '+SG_STATE_WORD[st]+'</span>':"");
  return fo("sg:"+p.id+":"+to.id,line,null,function(){var at=scopeBarAt(),h="",offs=sgRecs(p.id,to.id).filter(function(r){return r.l.state==="hidden"&&r.l.facet}).map(function(r){return r.l.facet});
    if(st!=="hidden")h+=rowRo("Azu's line",suggestLine(e,p.id,at.audience,at.lang)||"(none)","What Azu says here about "+L(to.name)+" (the scope bar's language and audience), from the reason's template (its words: Aa, below the list). The engine that offers it at the right moment comes later.");
    if(e.own){var rec=sgRecs(p.id,to.id).filter(function(r){return r.l.state==="own"})[0];
      if(rec){var by=rec.p,j=by.links.indexOf(rec.l);h+=row("The why",kWords(rec.l.why,function(c){return'data-sgwhy="'+esc(by.id+"|"+j+"|"+c)+'" aria-label="'+esc("The why ("+c+")")+'"'},{rows:2,kind:"optional"}),"Your own line for this link (every language; Fun and Expert each their own with the scope bar). Empty: Azu says the link's plain line."+(by!==p?" Stored on "+L(by.name)+".":""))}}
    h+='<div class="note">'+e.ms.map(function(m){var fv=m.f==="story"?"the link you wrote":m.f==="near"?m.v+" m apart":m.f==="category"?L(wallCat({category:m.v}).name):m.f==="section"?(zoneById(m.v)?L(zoneById(m.v).name):m.v):m.f==="fate"?TXT("find_"+m.v):m.f==="today"?"standing":sgTermName(m.v);
        return'<span class="tagchip">'+esc(SG_FACET_NAME[m.f]||m.f)+'</span> '+esc(fv)+' <span class="sub">· on both · '+m.e.toFixed(2)+'</span>'+(m.f==="story"?"":' <button class="del" type="button" data-sgdo="'+esc("off|"+p.id+"|"+to.id+"|"+m.f)+'">Leave out</button>')}).join("<br>")+
      (offs.length?'<br><span class="sub">Left out: </span>'+offs.map(function(f){return'<button class="del" type="button" data-sgdo="'+esc("on|"+p.id+"|"+to.id+"|"+f)+'">'+esc(SG_FACET_NAME[f]||f)+' · Put back</button>'}).join(" "):"")+'</div>';
    var b=function(k,label){return'<button class="ubtn sm" type="button" data-sgdo="'+esc(k+"|"+p.id+"|"+to.id)+'">'+label+'</button>'};
    h+='<div class="btnrow">'+(st==="hidden"?b("show","Show again"):(st==="glance"||st==="proposed"?b("confirm","Confirm"):"")+(e.own?b("unlink","Remove the link"):b("why","Edit the why"))+b("hide","Hide"))+'</div>';return h},3)}
/* its words' owner by name (Languages & Terms, the scope bar's empty list) */
COMP["pl:links"]=["Places","the POI › Identity › Linked places"];
edPart("pl:links",function(){var p=placeEdited();if(!p)return"";var Ls=placeLinks(p),glance=Ls.top.concat(Ls.more).filter(function(e){return linkState(e)==="glance"}).length,n=Ls.top.length+Ls.more.length;
  return fo("pl:links",'Linked places <span class="sub">· Linked: '+n+(glance?' · to glance at: '+glance:"")+'</span>',null,function(){
    var h=note("The places this one links to: the code proposes them from the facts the two share (Its facts, What it is), each with its reason and its strength (the dots); your own links first. Nothing needs a click: a proposal works as it is. <b>Confirm</b> takes away \"to glance at\", <b>Edit the why</b> makes it your own link with your words, <b>Hide</b> keeps the pair from ever being suggested. Read by the Related block (Linked), the tour's end and, later, Azu's suggestions.")+
      Ls.top.map(function(e){return sgRowHtml(p,e)}).join("");
    if(Ls.more.length)h+=fo("sgmore:"+p.id,Ls.more.length+" more, weaker",null,function(){return Ls.more.map(function(e){return sgRowHtml(p,e)}).join("")},3);
    h+=Ls.hidden.map(function(e){return sgRowHtml(p,e)}).join("");
    if(n<=1&&!p.soon)h+=note("Only "+(n?"one link":"no link")+": add a fact in Its facts (a person, a style, a function) and the code may find more.","warn");
    var linked=Ls.top.concat(Ls.more,Ls.hidden).map(function(e){return linkOther(e,p.id)}),free=D.wall.pois.filter(function(q){return q!==p&&linked.indexOf(q.id)<0});
    if(free.length)h+=row("+ Link a place",'<div class="filters">'+free.map(function(q){return'<button class="chip" type="button" data-sgdo="'+esc("add|"+p.id+"|"+q.id)+'">'+esc(L(q.name))+'</button>'}).join("")+'</div>',"Your own link to a place the code did not propose, with your own why (opened in its row).");
    h+=rowRo("The rules","proposed at "+SUGGEST_RULES.propose.toFixed(2)+" or more, the "+SUGGEST_RULES.top+" strongest open, nearness over "+SUGGEST_RULES.near_m+" m; confidences "+Object.keys(SUGGEST_C).map(function(f){return(SG_FACET_NAME[f]||f)+" "+SUGGEST_C[f][audienceNow()==="fun"?1:0]}).join(" · "),"Code declarations (SuggestRules, PROPOSED): each facet's confidence for the scope bar's audience, the threshold and the top. Fun reads nearness and motifs higher.");
    return h+ownbar("pl:links")+ownPanels("pl:links")},2)});
/* a row's action: one Undo step (the Editor's write point closes it after the click's task) */
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-sgdo]");if(!b)return;e.stopPropagation();e.preventDefault();var q=b.dataset.sgdo.split("|");
  sgAct(q[0],q[1],q[2],q[3]);if(q[0]==="why"||q[0]==="add")ui.op["sg:"+q[1]+":"+q[2]]=true;renderAll(true)},true);
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.sgwhy)return;e.stopImmediatePropagation();var q=t.dataset.sgwhy.split("|"),p=placeById(q[0]),l=p&&p.links[+q[1]];if(!l)return;kWordSet(l.why,q[2],t.value)},true);
/* ----- a block's Facts (study §6.4: the people and styles its words name, found as the glossary finds its terms; accepted in place) ----- */
function sgRefText(ref){var it=/^b:/.test(ref)?byId(D.poi.card||[],ref.slice(2)):/^r:/.test(ref)?byId(D.poi.story||[],ref.slice(2)):null;return it?JSON.stringify([it.c||{},it.slots||[]]):""}
/* the facts a block's text names: [term ids] (a Person or Style term's words found as whole words) */
function sgFactDrafts(ref){var tx=sgRefText(ref);if(!tx)return[];return D.wall.terms.filter(function(t){return(t.kind==="person"||t.kind==="style")&&termWords(t).some(function(w){return w.length>3&&new RegExp("(^|[^\\w])"+w.replace(/[.*+?^${}()|[\]\\]/g,"\\$&")+"([^\\w]|$)","i").test(tx)})}).map(function(t){return t.id})}
function kFactsRow(ref){var on=D.wall.facts[ref]||[],dr=sgFactDrafts(ref).filter(function(id){return on.indexOf(id)<0}),ids=on.concat(dr);if(!ids.length)return"";
  return row("Facts",'<div class="filters">'+ids.map(function(id){var acc=on.indexOf(id)>=0;return'<button class="chip'+(acc?"":" draft")+'" type="button" data-sgfact="'+esc(ref+"|"+id)+'" aria-pressed="'+acc+'">'+esc(sgTermName(id))+(acc?"":" ?")+'</button>'}).join("")+'</div>',
    "The people and styles its words name (Languages & Terms › 8.2), found in its text: a dashed chip is a draft, a tap accepts it (Azu says it as a fact, so a draft counts only once accepted); a tap on an accepted one takes it away. The place that tells this card gains them in its facts.")}
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-sgfact]");if(!b)return;e.stopPropagation();var q=b.dataset.sgfact.split("|"),l=D.wall.facts[q[0]]=D.wall.facts[q[0]]||[],i=l.indexOf(q[1]);if(i<0)l.push(q[1]);else l.splice(i,1);renderAll(true)},true);
/* ----- the voice registry: each edge's line between two places with a card (their Linked places), both ways, Fun and Expert ----- */
on("voice.lines",function(V){V.auds(function(a){var G=sgGraph(a),seen={};D.wall.pois.forEach(function(p){if(p.soon)return;var L0=placeLinks(p,a);L0.top.forEach(function(e){var o=placeById(linkOther(e,p.id));if(!o||o.soon)return;var t=suggestLine(e,p.id,a,V.lang);
    if(t&&!seen[t]){seen[t]=1;V.add("world/suggest","Suggestions · "+wordIn(p.name,"en")+" to "+wordIn(o.name,"en")+" ("+(AUDN[a]||a)+")",t)}})})})});
/* each row's demo: a place's facts and links feed the graph the Related block, the tour's end and Explore's filters read: the place's
   card; Today: Explore's filter sheet (Still standing); a facet term's Kind: the card too */
rowDemos(function(key){if(/^D\.wall\.pois\.\d+\.today\.state$/.test(key))return{view:"explore",act:function(){findSheetOpen()},ring:".fd-sheet|.xp"};
  if(/^D\.wall\.pois\.\d+\.(links|facts)\./.test(key)||/^D\.wall\.terms\.\d+\.kind$/.test(key))return{stop:"full",ring:'[data-ref^="b:"]|.hero'}});
/* the facts, the links, a term's kind and a find's motif change what the graph links and the medals count, not a drawing: behaviour for
   the self-test (their demos show where they are read) */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.pois\\.\\d+\\.(today|facts|links)|D\\.wall\\.terms\\.\\d+\\.kind$|D\\.wall\\.zones\\.\\d+\\.motif$|D\\.wall\\.medals\\.|"));
