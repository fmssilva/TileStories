/* Ask about the view: the points in view as text, the middle one, the model's tools to light points and fill My list, a treasure hunt
   (camLayer, camSay, camAsk). Round P10.7e (study _4.6 S9, _4.6.1 §9): "Make me a route" fills My list, never a route of its own: the
   places in view (world/ask-plan.js askPlaces; offline askFill, round P10.7f) are offered with one chip, "Add N places to my list?" (the agent's list_add, its policy
   Suggest; offline, the route chip), then Go, where the planner orders them (world/route-mine.js); a time asked ("a 20-minute route",
   "only 30 more minutes", askMinutes) sets the visitor's time to its nearest notch (world/time-panel.js vtTargetNear), before Go for My
   list, during a route for its time left; nothing is cut for it. State: G.cam.offer {ids, min, added} (the chip shown). */
D.wall.camCfg={on:true,chips:true};G.cam={answer:"",busy:false,lit:[],hunt:null,offer:null};setOverlay("ask",false);
["ask_list_offer","ask_list_line","ask_list_time","ask_list_added","ask_time_left","ask_list_offer_one","ask_list_line_one","ask_list_time_one"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
COMP.s7cam=["Guide","Ask about the view"];FOCUS.s7cam=["main",".camask","closed"];
/* the wall's points: where each sits on the wall's picture (u, v: 0-1), its year when known, and whether it has a card (guidance round 16:
   the Torreão, the Terreiro do Paço and the Tagus have theirs, core/content.js's POINTS, each with its tour made from it); round 17c: its
   category (cat: the palace, the square, the river, the city), read by the tour's end's Explore nearby (guide/tour-end.js) */
D.wall.wallPois=[{id:"painting",name:T("The Ribeira Palace","O Paço da Ribeira"),u:.46,v:.52,year:1500,card:true,cat:"palace"},{id:"torreao",name:T("The Torreão","O Torreão"),u:.333,v:.44,year:1580,card:true,cat:"palace"},
  {id:"river",name:T("The Tagus and its ships","O Tejo e os seus navios"),u:.06,v:.55,card:true,cat:"river"},{id:"square",name:T("Terreiro do Paço","O Terreiro do Paço"),u:.40,v:.78,year:1500,card:true,cat:"square"},
  {id:"castle",name:T("The city on the hill","A cidade na colina"),u:.62,v:.45,cat:"city"},{id:"arcade",name:T("The arcades","As arcadas"),u:.80,v:.70,cat:"square"}];
/* a point on the screen, through the camera (camGeom: the wall's picture as the phone sees it); a drag on the wall moves it, as moving the phone does */
function poiScreen(p){var g=camGeom();return camProject(g.ox+p.u*g.dw,g.oy+p.v*g.dh,0)}
/* what the camera sees: the points on screen shown to this visitor (a place's tags: core/scope.js scopeShown, merge P3.5b6), each in a
   3 x 3 grid cell, and the one nearest the middle */
function camView(){var g=camGeom(),rows=["top","middle","bottom"],cols=["left","centre","right"],out=[],ctx=scopeNow();
  var foot=g.H-(overlayOn("ask")?330:140);D.wall.wallPois.forEach(function(p){if(!scopeShown(p,ctx))return;var s=poiScreen(p);if(s.x<8||s.x>g.W-8||s.y<60||s.y>foot)return;var c=Math.min(2,Math.floor(s.x/g.W*3)),r=Math.min(2,Math.floor(s.y/g.H*3));
    out.push({id:p.id,name:L(p.name),x:s.x,y:s.y,where:r===1&&c===1?"middle":rows[r]+" "+cols[c],d:Math.hypot(s.x-g.W/2,s.y-g.H*.45),year:p.year||null,card:!!p.card})});
  out.sort(function(a,b){return a.d-b.d});return{pois:out,central:out[0]||null}}
on("renderPhone.after",function(keep){var c=document.getElementById("camera");if(c)c.style.backgroundPosition=(ui.camX*100).toFixed(1)+"% 50%";camLayer()});
/* the pins and the Ask pill, on the wall when no card is open */
function camLayer(){var o=ph.querySelector(".campins");if(o)o.remove();var b=ph.querySelector(".camask");if(b)b.remove();
  ph.classList.toggle("camopen",!!overlayOn("ask")&&ui.stop==="closed");if(D.wall.camCfg.on&&ui.view==="main"&&ui.stop==="closed"&&!G.on){var v=camView(),d=document.createElement("div");d.className="campins";if(!overlayOn("ask"))d.hidden=true;
  d.innerHTML=v.pois.map(function(p,i){var lit=G.cam.lit.indexOf(p.id)>=0;return'<button type="button" class="cpin'+(i===0?" central":"")+(lit?" lit":"")+(G.cam.lit.length&&!lit?" dim":"")+'" data-cpin="'+p.id+'" style="left:'+p.x.toFixed(0)+'px;top:'+p.y.toFixed(0)+'px"><i></i><b>'+esc(p.name)+'</b></button>'}).join("");ph.appendChild(d);
  /* P3.4a2: open, it is the Panel (glass, its parts laid out here: bare); its suggestions Chips in a chip row; Ask the Button, Close and Send
     Icon buttons */
  var op=overlayOn("ask"),cen=v.central,aw=document.createElement("div");
  aw.innerHTML=op?compHtml("panel",{kind:"glass",bare:true,hook:"camask open"}):'<div class="camask"></div>';var a=aw.firstChild;
  a.innerHTML=(overlayOn("ask")?'<div class="ca-ans" aria-live="polite">'+(G.cam.busy?'<span class="ca-dots"><i></i><i></i><i></i></span>':esc(G.cam.answer||TXT("cam_hint")))+'</div>'+camOfferHtml()+
    (D.wall.camCfg.chips?compHtml("chipRow",{layout:"scroll",hook:"ca-chips",chips:["what","story","route","oldest","kids"].map(function(k){return compHtml("chip",{kind:"suggestion",label:TXT("cam_chip_"+k),attrs:' data-cchip="'+k+'"'})})}):"")+
    '<form class="gd-form ca-form">'+compHtml("field",{part:"input",text:"chip",inputHook:"gin",placeholder:TXT("dock_type"),attrs:' id="caq" autocomplete="off"'})+compHtml("iconButton",{icon:"send",kind:"main",hook:"gd-send",aria:TXT("dock_send"),attrs:' type="submit"'}).replace('type="button" ','')+'</form>':"")+
    '<div class="ca-bar">'+compHtml("button",{label:cen?nameIn(TXT("cam_ask_about"),"{0}",cen.name):TXT("cam_ask"),icon:"mic",kind:"main",size:"l",width:"full",hook:"ca-pill",attrs:' data-camask="1"'})+
    (overlayOn("ask")?compHtml("iconButton",{icon:"close",hook:"ca-x",aria:TXT("close"),attrs:' data-camclose="1"'}):"")+'</div>';
  ph.appendChild(a)}emit("camLayer.after")}
/* ----- the answers: the model gets the points in view (names, grid places, the middle one), the card, the audience; its tools light points and make routes ----- */
function camContext(){var v=camView();return{in_view:v.pois.map(function(p){return{id:p.id,name:p.name,place:p.where,year:p.year,has_card:p.card}}),middle:v.central&&v.central.id,audience:audienceNow(),lens:P.lens||null,language:langLocale()}}
/* the wall's answers through the voice service (services/voice.js): an answer, or the offline words naming the points in view (unbounded),
   take the live voice first, then a recorded line, then the device; "no point in view" is a fixed line, recorded. Speaking now says
   which voice and why; the panel shows the words, so no captions */
function camSay(t){G.cam.busy=false;G.cam.answer=t;camLayer();G.answer=t;say(t,function(){},function(){},{kind:t===TXT("cam_none")?"line":"answer"});emit("camSay.after",t)}
function camLight(ids){G.cam.lit=ids.filter(function(id){return D.wall.wallPois.some(function(p){return p.id===id})});camLayer();emit("camLight.after",ids)}
/* without the model (offline, or a preview): answers built from the same view */
function camOffline(kind){var v=camView(),Pl=v.pois;if(!Pl.length)return TXT("cam_none");var c=v.central;
  if(kind==="what"){camLight(Pl.map(function(p){return p.id}));return nameIn(TXT("cam_what_mid"),"{0}",c.name)+" "+Pl.slice(1).map(function(p){return fmt(nameIn(TXT("cam_what_at"),"{1}",p.name),TXT("cam_place_"+p.where.replace(" ","_")))}).join(" ")}
  if(kind==="story"){camLight([c.id]);var r=c.card?byId(D.poi.story,"r2"):null;return r?L(r.c.text):nameIn(TXT("cam_story_none"),"{0}",c.name)}
  if(kind==="route"){var m=askMinutes(TXT("cam_chip_route"));return camListOffer(m?m.min:null)}
  if(kind==="oldest"){var o=Pl.filter(function(p){return p.year}).sort(function(a,b){return a.year-b.year})[0];if(!o)return TXT("cam_none");camLight([o.id]);return nameIn(TXT("cam_oldest"),"{0}",o.name).replace("{1}",o.year)}
  if(kind==="kids"){var h=camHuntPick(Pl);G.cam.hunt=h.id;G.cam.lit=[];return nameIn(TXT("cam_hunt"),"{0}",h.name)}
  return""}
/* ----- Ask fills My list (round P10.7e) ----- */
/* the offer (offline): the places nearest the view a story can be told at, added until their Normal times reach the minutes asked (round
   P10.7f: askFill, at most ASK_RULES.listMax; no minutes: ASK_RULES.offline of them), lit, and the line before the chip; min: the minutes */
function camPlaceSecs(id){var p=placeById(id);if(!p||!p.card)return 0;try{return vtPlaceTimes(p.card,p).classic||0}catch(e){return 0}}
function camListOffer(min){var ids=askFill(camPlacesNear(),min,camPlaceSecs);if(!ids.length){G.cam.offer=null;return TXT("cam_none")}
  G.cam.offer={ids:ids,min:min||null,added:false};camLight(ids);return camListLine(ids.length,min)}
/* the line before the offer: how many places (one: its own words, never "1 places"), and the minutes asked */
function camListLine(n,min){var one=n===1?"_one":"";return min?fmt(TXT("ask_list_time"+one),fmtNum(n),fmtNum(min)):fmt(TXT("ask_list_line"+one),fmtNum(n))}
/* the authored wall's places nearest the view (the ones on the screen first, behind the Ask panel too, then the nearest along the wall:
   on a real wall a phone's view often holds one place), each with its distance from the view's middle and whether a story can be told
   there (My list takes only those) */
function camPlacesNear(){if(LAB.wall!=="lisbon")return[];var W=ph.offsetWidth,H=ph.offsetHeight;return D.wall.pois.filter(function(p){return scopeShown(p,scopeNow())}).map(function(p){var s=worldToScreen(p.pos.x,p.pos.y);
  return{id:p.id,d:s.behind?Infinity:Math.hypot(s.x-W/2,s.y-H/2),ok:mineWalkable(p.id)}})}
/* the offer's chip under the answer: "Add 3 places to my list?", once added "Go" */
function camOfferHtml(){var o=G.cam.offer;if(!o||G.cam.busy)return"";return compHtml("chipRow",{layout:"wrap",hook:"ca-offer",chips:[o.added?
  compHtml("chip",{kind:"suggestion",icon:"route",label:TXT("mine_go"),attrs:' data-camoffer="go"'}):compHtml("chip",{kind:"suggestion",icon:"heart",label:o.ids.length===1?TXT("ask_list_offer_one"):fmt(TXT("ask_list_offer"),fmtNum(o.ids.length)),attrs:' data-camoffer="add"'})]})}
/* Add: the places join My list (each once; the planner's order, never the order they were named), the time asked set to its nearest notch
   for Your route; then Azu offers Go. The agent's list_add (agent/tools.js) runs the same */
function askListAdd(o){o=o||G.cam.offer;if(!o||!o.ids.length)return false;o.ids.forEach(function(id){if(!favOn(id))favToggle(id)});P.myRoute.order="plan";P.myRoute.ids=[];
  if(o.min)vtTargetNear("mine",o.min*60);o.added=true;G.cam.offer=o;emit("ask.listAdded",o.ids.slice(),o.min);camSay(TXT("ask_list_added"));return true}
/* Go: Your route from My list, in the planner's order (Azu leads) */
function askListGo(){G.cam={answer:"",busy:false,lit:[],hunt:null,offer:null};setOverlay("ask",false);camLayer();stopSpeech();return mineGoList()}
/* a time asked in words: during a route its time left (the nearest notch of the places still to come); else, offline, the places in view
   for that time (the offer); the live agent hears it otherwise (its list_add takes the minutes). true when answered here */
function camTimeAsk(q){var m=q?askMinutes(q):null;if(!m)return false;if(ui.route&&rtRoute(ui.route.id)){askTimeLeft(m);return true}
  if(typeof agLive==="function"&&agLive())return false;setOverlay("ask",true);G.cam.busy=false;camSay(camListOffer(m.min));return true}
/* the time left asked during a route: the notch nearest the minutes (never a cut), Azu says so */
function askTimeLeft(m){var R=ui.route,line=fmt(TXT("ask_time_left"),fmtNum(m.min));vtTargetNear(R.id,m.min*60,line);emit("ask.timeLeft",m.min);return line}
/* the dock's Ask during a route hears a time the same way (guide/ask.js ask.answer): the answer in the dock, said */
on("ask.answer",function(q){var m=q?askMinutes(q):null;if(!m||!ui.route||!rtRoute(ui.route.id))return;var t=askTimeLeft(m);G.askOpen=true;G.answer=t;renderGuide();say(t,function(){},function(){},{kind:"line"});return true});
/* the point the treasure hunt asks for (the Tagus, else the last in view): also named by the guidance's hunt invitation ({thing}) */
function camHuntPick(Pl){return Pl.filter(function(p){return p.id==="river"})[0]||Pl[Pl.length-1]||null}
function camAsk(q,kind){if(!kind&&camTimeAsk(q))return;if(firstAnswer("camAsk.answer",q,kind)!==undefined)return;setOverlay("ask",true);G.cam.busy=true;G.cam.lit=[];G.cam.hunt=null;G.cam.offer=null;camLayer();
  if(!sampleFn||kind||!netLive()){var nt=kind?"":askOfflineNote();setTimeout(function(){camSay(nt+camOffline(kind||"what"))},!kind&&sampleFn&&netNow()==="slow"?netSlowMs():350);return}
  var ctx=camContext(),prompt="You are "+mascotName()+", the guide of a heritage app, talking to a visitor who points the phone at a tiled wall in Lisbon. You do not see the picture: you get the points of the wall now in view, where each sits on the screen, and the one in the middle. Answer only from these and from what you know for sure about them; never invent dates or facts. Answer in "+aiLanguage()+", in at most 3 short spoken sentences, for a "+ctx.audience+" visitor. Use the tools: highlight_points for the points you name; list_add when the visitor wants a route or a walk (the places to add to their list; the app orders them).\n\nVIEW: "+JSON.stringify(ctx)+"\n\nVISITOR: "+q;
  var ids=ctx.in_view.map(function(p){return p.id});if(!ids.length){camSay(TXT("cam_none"));return}
  sampleFn(prompt,{modelTier:"quick",onText:function(u){G.cam.busy=false;G.cam.answer=u.text;var e=ph.querySelector(".ca-ans");if(e)e.textContent=u.text},
    tools:[{name:"highlight_points",description:"Lights the named points on the wall and dims the rest.",inputSchema:{type:"object",properties:{ids:{type:"array",items:{type:"string",enum:ids}}},required:["ids"]},execute:function(i){camLight(i.ids||[]);return"lit"}},
      {name:"list_add",description:"Offers to add these places to the visitor's list (they decide; the app orders the walk).",inputSchema:{type:"object",properties:{ids:{type:"array",items:{type:"string",enum:ids}},minutes:{type:"number"}},required:["ids"]},execute:function(i){var ok=agListPlaces((i.ids||[]).map(function(x){return"poi:"+x}));if(!ok.length)return"none of these has a story yet";G.cam.offer={ids:ok,min:+i.minutes||null,added:false};camLight(ok);return"offered"}}]})
  .then(function(r){camSay(r.text)}).catch(function(){camSay(camOffline("what"))})}
/* the talk button's words go here while the camera ask is open */
on("heard.answer",function(q,err){if(overlayOn("ask")&&q&&q.trim()){G.talk="idle";camAsk(q);return true}});
ph.addEventListener("click",function(e){var t=e.target.closest("[data-camask],[data-camclose],[data-cchip],[data-cpin]");if(!t)return;e.stopPropagation();
  if(t.dataset.camclose){G.cam={answer:"",busy:false,lit:[],hunt:null,offer:null};setOverlay("ask",false);camLayer();stopSpeech();return}
  if(t.dataset.camask){if(!overlayOn("ask")){setOverlay("ask",true);camLayer();emit("view.opened","the pill");return}listen(false);return}
  if(t.dataset.cchip){var k=t.dataset.cchip;camAsk(TXT("cam_chip_"+k),sampleFn&&k!=="kids"?null:k);if(sampleFn&&k!=="kids")G.cam.lastChip=k;return}
  var id=t.dataset.cpin;if(G.cam.hunt){if(id===G.cam.hunt){G.cam.hunt=null;haptic();camLight([id]);camSay(TXT("cam_found"));emit("hunt.found",id)}else{G.cam.answer=TXT("cam_not_it");camLayer()}return}
  var p=D.wall.wallPois.filter(function(x){return x.id===id})[0];if(p&&p.card){setOverlay("ask",false);pointOpen(p.id);sheetTo("half");renderPhone(false);emit("card.opened","pin")}},true);
/* the offer's chip: Add to my list, then Go */
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-camoffer]");if(!t)return;e.stopPropagation();e.preventDefault();feedback("tap");if(t.dataset.camoffer==="add")askListAdd();else askListGo()},true);
ph.addEventListener("submit",function(e){var f=e.target.closest(".ca-form");if(!f)return;e.preventDefault();e.stopPropagation();var i=f.querySelector("#caq");if(i&&i.value.trim()){var q=i.value;i.value="";camAsk(q)}},true);
/* a drag on the wall pans the camera (the Lab's stand-in for moving the phone) */
var camDrag=null;ph.addEventListener("pointerdown",function(e){if(ui.stop!=="closed"||ui.view!=="main"||e.target.closest(".camask,.cpin,.mk,#ptool,button,.ts-model-wall"))return;camDrag={x:e.clientX,cx:ui.camX}},true);
ph.addEventListener("pointermove",function(e){if(!camDrag)return;var g=camGeom(),q=ph.getBoundingClientRect().width/ph.offsetWidth,dx=(e.clientX-camDrag.x)/q,span=g.dw-g.W;if(span<=0)return;ui.camX=Math.max(0,Math.min(1,camDrag.cx-dx/span));var c=document.getElementById("camera");if(c)c.style.backgroundPosition=(ui.camX*100).toFixed(1)+"% 50%";camLayer()},true);
ph.addEventListener("pointerup",function(){camDrag=null},true);

/* Editor: Guide tab > Ask about the view */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;var at=d.querySelector('[data-fo="s7ask"]');if(!at)return d.innerHTML;
  at.insertAdjacentHTML("afterend",comp("s7cam","on the wall, with no card open: questions about the points in view",
    row("Ask about the view",pseg("D.wall.camCfg.on",["true","false"],["Shown","Hidden"]),"A pill at the foot of the camera view: “Ask about the Ribeira Palace”, the point nearest the middle (it has a ring and its name). No photo is sent: the model gets the points in view, each one’s place on the screen (top right, middle…), the middle one, the audience and the lens. Its tools light the points it names (the rest dimmed) and offer to add places to My list (Add 3 places to my list?, then Go: the app orders the walk). A time asked (“a 20-minute route”, “only 30 more minutes”) sets the visitor’s time to its nearest step, never a cut. A tap on a point with a card opens it. In the Lab, a drag on the wall stands in for moving the phone.")+
    row("Suggestions",pseg("D.wall.camCfg.chips",["true","false"],["Shown","Hidden"]),"What am I looking at? · Tell me a story about this wall · Make me a 20-min route · What’s the oldest here? · Kids’ treasure hunt (find the point the mascot names, then tap it).")+
    row("Try",'<button class="del" type="button" data-camtry="1">Try</button>',"Closes the card and opens Ask about the view.")+
    '<table class="tbl"><thead><tr><th>The wall’s points</th><th>u</th><th>v</th><th>Year</th></tr></thead><tbody>'+D.wall.wallPois.map(function(p){return'<tr><td>'+esc(L(p.name))+'</td><td>'+p.u+'</td><td>'+p.v+'</td><td>'+(p.year||"")+'</td></tr>'}).join("")+'</tbody></table>'));
  var f=innerOf(d,"s7cam");if(f)f.insertAdjacentHTML("beforeend",ownbar("s7cam")+ownPanels("s7cam"));return d.innerHTML});
ed.addEventListener("click",function(e){var t=e.target.closest("[data-camtry]");if(!t)return;e.stopPropagation();if(G.on)stopTour();goScreen("main",{stop:"closed"});setOverlay("ask",true);renderPhone(false)},true);
on("modelSig.sig",function(h){return h+"#cam:"+D.wall.camCfg.on+D.wall.camCfg.chips});
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("D\\.card\\.ctl\\.jump\\.","D\\.card\\.ctl\\.jump\\.|D\\.wall\\.camCfg\\.|LAB\\.wall"));
/* each row's demo: the wall, the ✦'s menu with Ask about the view; the panel open with its suggestions */
rowDemos({"D.wall.camCfg.on":{wall:true,act:function(){gbMenu(true)},ring:'[data-gbgo="view"]|.gbtn'},"D.wall.camCfg.chips":{wall:"open",ring:".ca-chips|.camask"}});
/* the voice registry (services/voice-coverage.js): the offline words naming the points in view vary with the camera: live, labelled */
on("voice.lines",function(R){R.add("world/camera-ask","Ask about the view, offline (the points in view, named)",wordFor(T("(the points in view)","(os pontos à vista)"),R.lang),"live")});
/* round P10.7e: Ask filling My list, each audience: the places found (1 to ASK_RULES.listMax), the same for the route chip's minutes, added;
   the time left asked during a route says any minutes (live) */
on("voice.lines",function(V){var O="world/camera-ask",m=askMinutes(TXT("cam_chip_route"));V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";
  for(var n=1;n<=ASK_RULES.listMax;n++){V.add(O,"Ask · "+n+(n===1?" place":" places")+" found"+who,camListLine(n,null));if(m)V.add(O,"Ask · "+n+(n===1?" place":" places")+" for "+m.min+" minutes"+who,camListLine(n,m.min))}
  V.add(O,"Ask · added to My list"+who,TXT("ask_list_added"));V.add(O,"Ask · the time left asked"+who,fmt(TXT("ask_time_left"),wordFor(T("(the minutes asked)","(os minutos pedidos)"),V.lang)),"live")})});
