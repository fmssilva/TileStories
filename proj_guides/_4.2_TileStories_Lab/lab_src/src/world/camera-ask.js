/* Ask about the view: the points in view as text, the middle one, the model's tools to light points and draw routes, a treasure hunt (camLayer, camSay, camAsk). */
D.wall.camCfg={on:true,chips:true};G.cam={answer:"",busy:false,lit:[],route:[],hunt:null};setOverlay("ask",false);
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
  d.innerHTML=v.pois.map(function(p,i){var lit=G.cam.lit.indexOf(p.id)>=0,r=G.cam.route.indexOf(p.id);return'<button type="button" class="cpin'+(i===0?" central":"")+(lit?" lit":"")+(G.cam.lit.length&&!lit?" dim":"")+'" data-cpin="'+p.id+'" style="left:'+p.x.toFixed(0)+'px;top:'+p.y.toFixed(0)+'px"><i>'+(r>=0?r+1:"")+'</i><b>'+esc(p.name)+'</b></button>'}).join("");ph.appendChild(d);
  /* P3.4a2: open, it is the Panel (glass, its parts laid out here: bare); its suggestions Chips in a chip row; Ask the Button, Close and Send
     Icon buttons */
  var op=overlayOn("ask"),cen=v.central,aw=document.createElement("div");
  aw.innerHTML=op?compHtml("panel",{kind:"glass",bare:true,hook:"camask open"}):'<div class="camask"></div>';var a=aw.firstChild;
  a.innerHTML=(overlayOn("ask")?'<div class="ca-ans" aria-live="polite">'+(G.cam.busy?'<span class="ca-dots"><i></i><i></i><i></i></span>':esc(G.cam.answer||TXT("cam_hint")))+'</div>'+
    (D.wall.camCfg.chips?compHtml("chipRow",{layout:"scroll",hook:"ca-chips",chips:["what","story","route","oldest","kids"].map(function(k){return compHtml("chip",{kind:"suggestion",label:TXT("cam_chip_"+k),attrs:' data-cchip="'+k+'"'})})}):"")+
    '<form class="gd-form ca-form"><input data-visitor class="gin" id="caq" type="text" autocomplete="off" placeholder="'+TXH("dock_type")+'">'+compHtml("iconButton",{icon:"send",kind:"main",hook:"gd-send",aria:TXT("dock_send"),attrs:' type="submit"'}).replace('type="button" ','')+'</form>':"")+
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
  if(kind==="route"){var rt=Pl.slice().sort(function(a,b){return a.x-b.x}).map(function(p){return p.id});G.cam.route=rt;camLight(rt);return TXT("cam_route")+" "+rt.map(function(id,i){return(i+1)+". "+Pl.filter(function(p){return p.id===id})[0].name}).join(" · ")}
  if(kind==="oldest"){var o=Pl.filter(function(p){return p.year}).sort(function(a,b){return a.year-b.year})[0];if(!o)return TXT("cam_none");camLight([o.id]);return nameIn(TXT("cam_oldest"),"{0}",o.name).replace("{1}",o.year)}
  if(kind==="kids"){var h=camHuntPick(Pl);G.cam.hunt=h.id;G.cam.lit=[];return nameIn(TXT("cam_hunt"),"{0}",h.name)}
  return""}
/* the point the treasure hunt asks for (the Tagus, else the last in view): also named by the guidance's hunt invitation ({thing}) */
function camHuntPick(Pl){return Pl.filter(function(p){return p.id==="river"})[0]||Pl[Pl.length-1]||null}
function camAsk(q,kind){if(firstAnswer("camAsk.answer",q,kind)!==undefined)return;setOverlay("ask",true);G.cam.busy=true;G.cam.route=[];G.cam.lit=[];G.cam.hunt=null;camLayer();
  if(!sampleFn||kind){setTimeout(function(){camSay(camOffline(kind||"what"))},350);return}
  var ctx=camContext(),prompt="You are "+mascotName()+", the guide of a heritage app, talking to a visitor who points the phone at a tiled wall in Lisbon. You do not see the picture: you get the points of the wall now in view, where each sits on the screen, and the one in the middle. Answer only from these and from what you know for sure about them; never invent dates or facts. Answer in "+aiLanguage()+", in at most 3 short spoken sentences, for a "+ctx.audience+" visitor. Use the tools: highlight_points for the points you name; make_route for a route (an ordered list of ids, each once).\n\nVIEW: "+JSON.stringify(ctx)+"\n\nVISITOR: "+q;
  var ids=ctx.in_view.map(function(p){return p.id});if(!ids.length){camSay(TXT("cam_none"));return}
  sampleFn(prompt,{modelTier:"quick",onText:function(u){G.cam.busy=false;G.cam.answer=u.text;var e=ph.querySelector(".ca-ans");if(e)e.textContent=u.text},
    tools:[{name:"highlight_points",description:"Lights the named points on the wall and dims the rest.",inputSchema:{type:"object",properties:{ids:{type:"array",items:{type:"string",enum:ids}}},required:["ids"]},execute:function(i){camLight(i.ids||[]);return"lit"}},
      {name:"make_route",description:"Shows a numbered route over the points, in this order.",inputSchema:{type:"object",properties:{ids:{type:"array",items:{type:"string",enum:ids}}},required:["ids"]},execute:function(i){G.cam.route=(i.ids||[]).slice();camLight(G.cam.route);return"shown"}}]})
  .then(function(r){camSay(r.text)}).catch(function(){camSay(camOffline("what"))})}
/* the talk button's words go here while the camera ask is open */
on("heard.answer",function(q,err){if(overlayOn("ask")&&q&&q.trim()){G.talk="idle";camAsk(q);return true}});
ph.addEventListener("click",function(e){var t=e.target.closest("[data-camask],[data-camclose],[data-cchip],[data-cpin]");if(!t)return;e.stopPropagation();
  if(t.dataset.camclose){G.cam={answer:"",busy:false,lit:[],route:[],hunt:null};setOverlay("ask",false);camLayer();stopSpeech();return}
  if(t.dataset.camask){if(!overlayOn("ask")){setOverlay("ask",true);camLayer();emit("view.opened","the pill");return}listen(false);return}
  if(t.dataset.cchip){var k=t.dataset.cchip;camAsk(TXT("cam_chip_"+k),sampleFn&&k!=="kids"?null:k);if(sampleFn&&k!=="kids")G.cam.lastChip=k;return}
  var id=t.dataset.cpin;if(G.cam.hunt){if(id===G.cam.hunt){G.cam.hunt=null;haptic();camLight([id]);camSay(TXT("cam_found"));emit("hunt.found",id)}else{G.cam.answer=TXT("cam_not_it");camLayer()}return}
  var p=D.wall.wallPois.filter(function(x){return x.id===id})[0];if(p&&p.card){setOverlay("ask",false);pointOpen(p.id);sheetTo("half");renderPhone(false);emit("card.opened","pin")}},true);
ph.addEventListener("submit",function(e){var f=e.target.closest(".ca-form");if(!f)return;e.preventDefault();e.stopPropagation();var i=f.querySelector("#caq");if(i&&i.value.trim()){var q=i.value;i.value="";camAsk(q)}},true);
/* a drag on the wall pans the camera (the Lab's stand-in for moving the phone) */
var camDrag=null;ph.addEventListener("pointerdown",function(e){if(ui.stop!=="closed"||ui.view!=="main"||e.target.closest(".camask,.cpin,.mk,#ptool,button,.ts-model-wall"))return;camDrag={x:e.clientX,cx:ui.camX}},true);
ph.addEventListener("pointermove",function(e){if(!camDrag)return;var g=camGeom(),q=ph.getBoundingClientRect().width/ph.offsetWidth,dx=(e.clientX-camDrag.x)/q,span=g.dw-g.W;if(span<=0)return;ui.camX=Math.max(0,Math.min(1,camDrag.cx-dx/span));var c=document.getElementById("camera");if(c)c.style.backgroundPosition=(ui.camX*100).toFixed(1)+"% 50%";camLayer()},true);
ph.addEventListener("pointerup",function(){camDrag=null},true);

/* Editor: Guide tab > Ask about the view */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;var at=d.querySelector('[data-fo="s7ask"]');if(!at)return d.innerHTML;
  at.insertAdjacentHTML("afterend",comp("s7cam","on the wall, with no card open: questions about the points in view",
    row("Ask about the view",pseg("D.wall.camCfg.on",["true","false"],["Shown","Hidden"]),"A pill at the foot of the camera view: “Ask about the Ribeira Palace”, the point nearest the middle (it has a ring and its name). No photo is sent: the model gets the points in view, each one’s place on the screen (top right, middle…), the middle one, the audience and the lens. Its tools light the points it names (the rest dimmed) and draw a numbered route. A tap on a point with a card opens it. In the Lab, a drag on the wall stands in for moving the phone.")+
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
