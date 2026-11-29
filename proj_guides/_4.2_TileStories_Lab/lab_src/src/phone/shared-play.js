/* Several phones on one wall, in the Lab (round 80 % · Play and extras, P10.12; study _4.5 E8, _4.5.1 §4.2; the rules: phone/session-plan.js).
   LAB ONLY and developer-only: Experiences › 6.0 › Shared play (Off by default) adds "Add a phone" to the preview bar; a second phone frame
   (this page again, #phone2: only its phone shows) joins the session over a BroadcastChannel. Only the clock and the events are sent:
   - the wall's time (both phones' walls at the same years and hour), a scene or a show started or ended (they play in sync), a find (it
     ticks on every phone, once per phone), the route's state (its order, its stop, its phase);
   - the late joiner: a phone joining a route in progress plays from the host's stop; its rest view offers the stops it missed ("You
     joined at stop 4: hear the first three on the bench? about 3 min").
   No chat, no names, nothing typed or said leaves a phone (sessionClean drops every other field). Unity PROPOSED: SharedSession over
   Netcode for GameObjects with Relay, or local Multipeer / Nearby Connections, a QR code on the host's phone to join; every phone tracks
   the wall by itself. */
["sp_add","sp_remove","sp_join_line","sp_join_rest","sp_join_yes","sp_join_no","sp_joined"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
/* the author's switch and the join words (6.0 › Shared play) */
D.app.shared={on:false};
LAB.joiner=location.hash==="#phone2";
var SP={ch:null,phone:LAB.joiner?"phone2":"phone1",peers:{},finds:{},log:[],apply:false,join:null,done:[]};
function spOn(){var o=D.app.shared&&D.app.shared.on;return o===true||o==="true"||LAB.joiner}
function spChannel(){if(SP.ch||typeof BroadcastChannel!=="function")return SP.ch;SP.ch=new BroadcastChannel(SESSION_RULES.channel);SP.ch.onmessage=function(e){spReceive(e.data)};return SP.ch}
/* send: cleaned to its kind's fields, never while applying a message received (no echo) */
function spSend(m){if(!spOn()||SP.apply)return;var c=sessionClean(Object.assign({phone:SP.phone},m));if(!c||!spChannel())return;SP.ch.postMessage(c);SP.log.push({out:c.kind,what:c.what||"",at:Date.now()})}
/* the host's state for a joiner: its clock and its route */
function spState(){var TS=timeState(),R=ui.route;return{kind:"state",years:TS.years,day:TS.day,zoom:TS.zoom,route:R?{id:R.id,order:(R.state&&R.state.order||R.stops||[]).slice(),at:Math.max(0,R.i),phase:R.phase}:spStoryRoute()}}
/* (P10.13, the seam with the story route: a story route plays as a story, G.story with its route, never ui.route; its state is sent as a
   route's is: its stops' places in order, the stop it is at) */
function spStoryRoute(){var s=G.story,r=s&&s.route?rtRoute(s.route):null;if(!r)return null;return{id:r.id,order:srStops(r,lengthNow()).map(function(x){return x.place}),at:Math.max(0,s.stop||0),phase:"story"}}
/* receive: apply what the other phone did, as that phone's (by "session"), without sending it back */
function spReceive(m){m=sessionClean(m);if(!m||m.phone===SP.phone)return;SP.peers[m.phone]=Date.now();SP.log.push({in:m.kind,what:m.what||"",at:Date.now()});SP.apply=true;try{
    if(m.kind==="hello"&&!LAB.joiner){SP.apply=false;spSend(spState());return}
    if(m.kind==="state"||m.kind==="clock"){if(m.years!=null)setTime("years",m.years,"session");if(m.day!=null)setTime("day",m.day,"session");worldKick();if(m.kind==="state"&&m.route&&LAB.joiner)spLateJoin(m.route)}
    if(m.kind==="route"&&LAB.joiner)SP.host={id:m.id,order:m.order,at:m.at,phase:m.phase};
    if(m.kind==="event")spEvent(m)}finally{SP.apply=false}}
function spEvent(m){if(m.what==="find"){var r=sessionFind(SP.finds,m.id,m.phone);SP.finds=r.finds;spTickFind(m.id);return}
  if(m.what==="show"||m.what==="scene"){var mo=momentById(m.id),sc=(D.wall.scenes||[]).filter(function(x){return x.id===m.id})[0];if(ui.view!=="main"||ui.stop!=="closed")goScreen("main",{stop:"closed"});
    if(mo)wmStart(mo,{why:"the shared session"});else if(sc)sceneShow(sc,wsPlan(sc),{why:"the shared session"});return}
  if((m.what==="show_end"||m.what==="scene_end")&&G.scene)sceneEnd("the shared session")}
/* a find ticked by another phone: the glass's game here counts it too (the one hunt for the family) */
function spTickFind(id){var g=ui.tl&&ui.tl.game;if(g&&g.found.indexOf(id)<0&&g.finds.some(function(f){return f.id===id})){g.found.push(id);if(g.found.length>=Math.min(TLOUPE_RULES.finds,g.finds.length))g.done=true;tlDraw()}emit("sp.find",id)}
/* the late joiner: play from the host's stop; the rest view offers what it missed */
function spLateJoin(R){SP.host=R;var rest=sessionJoinRest(R,SP.done);SP.join=rest;if(!rest.offer)return;var names=rest.missed.map(function(id){var p=placeById(id);return p?L(p.name):id});
  ui.spJoin={rest:rest,names:names,line:fmt(TXT("sp_join_rest"),fmtNum(rest.at),fmtNum(rest.missed.length),fmtNum(rest.min))};spJoinDraw();say(ui.spJoin.line,function(){},function(){})}
function spJoinDraw(){var J=ui.spJoin,el=ph.querySelector(".sp-join");if(!J){if(el)el.remove();return}if(!el){el=document.createElement("div");el.className="sp-join";el.setAttribute("role","status");ph.appendChild(el)}
  el.innerHTML='<p>'+esc(J.line)+'</p><p class="sp-join__n">'+esc(J.names.join(" · "))+'</p><div class="sp-join__a">'+compHtml("button",{label:TXT("sp_join_yes"),kind:"main",attrs:' data-spjoin="yes"'})+compHtml("button",{label:TXT("sp_join_no"),kind:"soft",attrs:' data-spjoin="no"'})+'</div>'}
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-spjoin]");if(!t)return;e.preventDefault();e.stopPropagation();var J=ui.spJoin;ui.spJoin=null;spJoinDraw();
  // On the bench: the rest view plays the missed stops as a film (the reel), one after another
  if(t.dataset.spjoin==="yes"&&J&&J.rest.missed.length){SP.benched=J.rest.missed.slice();emit("sp.bench",SP.benched)}},true);

/* ----- what this phone sends: the clock, the scenes and shows, the finds, the route ----- */
on("timeChanged",function(e){if(!e||e.by==="session"||(e.axis!=="years"&&e.axis!=="day"))return;var TS=timeState();spSend({kind:"clock",years:TS.years,day:TS.day,zoom:TS.zoom})});
on("scene.play",function(s){if(s&&s.sc)spSend({kind:"event",what:s.sc.kind?"show":"scene",id:s.sc.kind?s.sc.moment:s.sc.id,t:0})});
on("scene.end",function(s){if(s&&s.sc)spSend({kind:"event",what:s.sc.kind?"show_end":"scene_end",id:s.sc.kind?s.sc.moment:s.sc.id})});
on("tl.found",function(id){if(!id||!spOn())return;var r=sessionFind(SP.finds,id,SP.phone);SP.finds=r.finds;if(r.ticked)spSend({kind:"event",what:"find",id:id})});
on("route.stop",function(){var R=ui.route;if(R)spSend({kind:"route",id:R.id,order:(R.state&&R.state.order||R.stops||[]).slice(),at:Math.max(0,R.i),phase:R.phase})});
["story.started","story.stop"].forEach(function(n){on(n,function(){var x=spStoryRoute();if(x)spSend(Object.assign({kind:"route"},x))})});
/* Lab only: the joining frame's handle for the host page's scene (mp_two): its state, read across the frame (the modules' names are not
   the frame's window's) */
if(LAB.joiner)window.labPhone2={state:function(){return{years:timeState().years,scene:G.scene?(G.scene.sc.moment||G.scene.sc.id):"",found:ui.tl&&ui.tl.game?ui.tl.game.found.slice():[],finds:JSON.parse(JSON.stringify(SP.finds)),
  join:ui.spJoin?{line:ui.spJoin.line,missed:ui.spJoin.rest.missed.length}:null}},loupe:function(g){return tlOpen({game:g})},close:function(){if(ui.tl)tlClose()}};
/* a joiner says hello once its page is up; the host answers with its state */
if(LAB.joiner)setTimeout(function(){document.body.classList.add("lab-joiner");spChannel();spSend({kind:"hello"})},0);

/* ----- the preview bar's Add a phone (LAB ONLY): the second phone frame beside this one ----- */
on("ptool.html",function(h){if(LAB.joiner||!(D.app.shared.on===true||D.app.shared.on==="true"))return h;var on2=!!document.querySelector(".lab-phone2");
  return h+'<button type="button" data-pt="addPhone" aria-pressed="'+on2+'" title="Lab only: a second phone frame joins this visit (Experiences › 6.0 › Shared play)">'+TXH(on2?"sp_remove":"sp_add")+'</button>'});
function spAddPhone(){var f=document.querySelector(".lab-phone2");if(f){f.remove();spRepaintBar();return null}spChannel();f=document.createElement("iframe");f.className="lab-phone2";f.title="The second phone (Lab only)";
  f.src=location.pathname+location.search+"#phone2";var st=document.querySelector(".stagebg")||document.body;st.appendChild(f);spRepaintBar();return f}
function spRepaintBar(){var b=document.getElementById("ptool");if(b&&typeof ptool==="function")b.innerHTML=ptool()}
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-pt="addPhone"]');if(!b)return;e.stopPropagation();e.preventDefault();spAddPhone()},true);

/* ----- the Editor: Experiences › 6.0 › Shared play ----- */
edPart("exp:sharedplay",function(){var b="D.app.shared";return fo("exp:sharedplay",'Shared play <span class="sub">· several phones on one wall · '+((D.app.shared.on===true||D.app.shared.on==="true")?"On":"Off")+' · LAB ONLY in the Lab</span>',null,function(){
  return row("Shared play",pseg(b+".on",["false","true"],["Off","On"]),"Developer-only in the Lab (Off by default): the preview bar's Add a phone opens a second phone frame that joins this visit. Scenes and shows play in sync, a find on one phone ticks for all, the route's stop is shared; only the clock and the events are sent, never a name or a chat. Unity: Netcode with Relay or local Multipeer / Nearby, a QR code to join.")+
    row("Its join words",mpTx("sp_join_line",true),"What the host's phone shows beside the QR code (the Lab: the second frame's first line).")+
    rowRo("The late joiner","A phone joining a route in progress plays from the host's stop; at the end its rest view offers the stops it missed, about "+SESSION_RULES.min_a_stop+" min a stop","A fixed rule (_4.5.1 §4.2): its own heard list holds only what it heard.")},2)});
rowDemos(function(key){if(/^D\.app\.shared\./.test(key))return{wall:true,wait:0,act:function(){spRepaintBar()},ring:"#ptool|.mainc"}});
