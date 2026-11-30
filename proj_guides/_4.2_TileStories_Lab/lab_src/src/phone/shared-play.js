/* Several phones on one wall, in the Lab (round 80 % · Play and extras, P10.12; study _4.5 E8, _4.5.1 §4.2; the rules: phone/session-plan.js).
   LAB ONLY and developer-only: Experiences › 6.0 › Shared play (Off by default) adds "Add a phone" to the preview bar; a second phone frame
   (this page again, #phone2: only its phone shows) joins the session over a BroadcastChannel. Only the clock and the events are sent:
   - the wall's time (both phones' walls at the same years and hour), a scene or a show started or ended (they play in sync), a find (it
     ticks on every phone, once per phone), the route's state (its order, its stop, its phase);
   - the late joiner: a phone joining a route in progress plays from the host's stop; its rest view offers the stops it missed ("You
     joined at stop 4: hear the first three on the bench? about 3 min").
   No chat, no names, nothing typed or said leaves a phone (sessionClean drops every other field). Unity PROPOSED: SharedSession over
   Netcode for GameObjects with Relay, or local Multipeer / Nearby Connections, a QR code on the host's phone to join; every phone tracks
   the wall by itself.
   ROLES (round The developer's notes, 6.0 › Shared play › Roles: Off · A guide and followers): the phone that starts the session is the
   Guide (a teacher's tablet): its years, scenes and shows and its route lead. A follower chooses Follow (the Guide's time, scenes and
   stop) or Explore (its own view and time; "Back to the guide" re-joins at the Guide's last state). The museum's big screen is a
   follower with no camera (#display: the wall's picture landscape, what the Guide shows in one band). Roles are a field on the
   messages and the session (sessionApplies, sessionRoster); nothing typed or said leaves a phone. Unity: the role a NetworkVariable of
   SharedSession; the big screen a kiosk build of the app joining as display. */
["sp_role_guide","sp_role_follow","sp_role_exploring","sp_role_explore","sp_role_back","sp_role_at","sp_screen_eye","sp_screen_year","sp_add_screen","sp_remove_screen","sp_add","sp_remove","sp_join_line","sp_join_rest","sp_join_yes","sp_join_no","sp_joined"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
/* the author's switch and the join words (6.0 › Shared play) */
D.app.shared={on:false,roles:"off"};
LAB.display=location.hash==="#display";LAB.joiner=location.hash==="#phone2"||LAB.display;
var SP={ch:null,phone:LAB.display?"screen":LAB.joiner?"phone2":"phone1",peers:{},who:{},finds:{},log:[],apply:false,join:null,done:[],mode:"follow",rolesOn:false,guideLast:null};
/* this phone's role: the host is the Guide when the author turned the roles on; a joiner learns the roles from the Guide's messages */
function spRole(){if(LAB.display)return SP.rolesOn?"display":"";if(LAB.joiner)return SP.rolesOn?"follower":"";return D.app.shared.roles==="guide"?"guide":""}
function spOn(){var o=D.app.shared&&D.app.shared.on;return o===true||o==="true"||LAB.joiner}
function spChannel(){if(SP.ch||typeof BroadcastChannel!=="function")return SP.ch;SP.ch=new BroadcastChannel(SESSION_RULES.channel);SP.ch.onmessage=function(e){spReceive(e.data)};return SP.ch}
/* send: cleaned to its kind's fields, never while applying a message received (no echo) */
function spSend(m){if(!spOn()||SP.apply)return;var r=spRole(),c=sessionClean(Object.assign({phone:SP.phone},r?{role:r}:{},m));if(!c||!spChannel())return;SP.ch.postMessage(c);SP.log.push({out:c.kind,what:c.what||"",at:Date.now()})}
/* the host's state for a joiner: its clock and its route */
function spState(){var TS=timeState(),R=ui.route;return{kind:"state",years:TS.years,day:TS.day,zoom:TS.zoom,route:R?{id:R.id,order:(R.state&&R.state.order||R.stops||[]).slice(),at:Math.max(0,R.i),phase:R.phase}:spStoryRoute()}}
/* (P10.13, the seam with the story route: a story route plays as a story, G.story with its route, never ui.route; its state is sent as a
   route's is: its stops' places in order, the stop it is at) */
function spStoryRoute(){var s=G.story,r=s&&s.route?rtRoute(s.route):null;if(!r)return null;return{id:r.id,order:srStops(r,lengthNow()).map(function(x){return x.place}),at:Math.max(0,s.stop||0),phase:"story"}}
/* receive: apply what the other phone did, as that phone's (by "session"), without sending it back */
function spReceive(m){m=sessionClean(m);if(!m||m.phone===SP.phone)return;SP.peers[m.phone]=Date.now();SP.log.push({in:m.kind,what:m.what||"",at:Date.now()});
  // the roles: who sent it; a follower that Explores keeps the Guide's last state for Back to the guide and applies nothing else
  if(m.role){SP.who[m.phone]=Object.assign(SP.who[m.phone]||{},{role:m.role},m.mode?{mode:m.mode}:{});if(m.role==="guide"){var first=!SP.rolesOn;SP.rolesOn=true;spGuideKeep(m);if(first&&LAB.joiner)setTimeout(function(){spSend({kind:"mode",mode:SP.mode})},0)}}
  if(!sessionApplies({role:spRole(),mode:SP.mode},m)){spRoleDraw();return}
  SP.apply=true;try{
    if(m.kind==="hello"&&!LAB.joiner){SP.apply=false;spSend(spState());spRoleDraw();return}
    if(m.kind==="state"||m.kind==="clock"){if(m.years!=null)setTime("years",m.years,"session");if(m.day!=null)setTime("day",m.day,"session");worldKick();if(m.kind==="state"&&m.route&&LAB.joiner)spLateJoin(m.route)}
    if(m.kind==="route"&&LAB.joiner){SP.host={id:m.id,order:m.order,at:m.at,phase:m.phase};if(m.role==="guide")spFollowStop(m)}
    if(m.kind==="event")spEvent(m)}finally{SP.apply=false}spRoleDraw()}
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

/* ----- the roles (round The developer's notes) ----- */
/* the Guide's last state, kept by every follower (applied at once while it Follows; by Back to the guide after Explore) */
function spGuideKeep(m){var g=SP.guideLast||(SP.guideLast={});if(m.years!=null)g.years=m.years;if(m.day!=null)g.day=m.day;
  if(m.kind==="route"||m.kind==="state"&&m.route){var R=m.kind==="route"?m:m.route;g.stop={order:R.order||[],at:R.at}}
  if(m.kind==="event"&&(m.what==="show"||m.what==="scene"))g.scene={what:m.what,id:m.id};if(m.kind==="event"&&/_end$/.test(m.what))g.scene=null}
/* a follower at the Guide's stop: the wall looks at its place */
function spFollowStop(R){var id=(R.order||[])[Math.max(0,R.at||0)],p=id&&placeById(id);if(!p)return;if(ui.view==="main")mainLookAt(p.pos.x/D.wall.plane.w,p.pos.y/D.wall.plane.h);worldKick()}
function spGuideStopName(){var g=SP.guideLast,id=g&&g.stop&&g.stop.order[Math.max(0,g.stop.at||0)],p=id&&placeById(id);return p?{n:(g.stop.at||0)+1,name:L(p.name)}:null}
/* Follow or Explore (a follower's own choice, sent as its mode so the Guide's roster counts it) */
function spMode(mode){SP.mode=mode;spSend({kind:"mode",mode:mode});if(mode==="follow")spBackToGuide();spRoleDraw();emit("sp.mode",mode)}
function spBackToGuide(){var g=SP.guideLast;if(!g)return;SP.apply=true;try{if(!g.scene&&G.scene)sceneEnd("back to the guide");if(g.years!=null)setTime("years",g.years,"session");if(g.day!=null)setTime("day",g.day,"session");
    if(g.scene&&!G.scene){var mo=momentById(g.scene.id),sc=(D.wall.scenes||[]).filter(function(x){return x.id===g.scene.id})[0];if(mo)wmStart(mo,{why:"back to the guide"});else if(sc)sceneShow(sc,wsPlan(sc),{why:"back to the guide"})}
    if(g.stop)spFollowStop(g.stop);worldKick()}finally{SP.apply=false}}
/* the role's line on the phone: the Guide's roster; a follower's Follow or Explore; the big screen's band */
function spRoleHtml(){var r=spRole();if(!r)return"";var st=spGuideStopName();
  if(r==="guide"){var R=sessionRoster(SP.who);return'<div class="sp-role sp-role--guide" role="status">'+uiIcon("people")+'<span>'+esc(fmt(TXT("sp_role_guide"),fmtNum(R.following),fmtNum(R.exploring)))+'</span></div>'}
  if(r==="display"){var y=timeState().years;return'<div class="sp-screen" role="status"><small class="'+compCls("type",["eyebrow"])+'">'+TXH("sp_screen_eye")+'</small><b class="'+compCls("type",["title"])+'">'+esc(G.scene&&G.scene.sc?spSceneName(G.scene.sc):st?st.name:L(D.wall.name))+'</b>'+(y!=null?'<span>'+esc(fmt(TXT("sp_screen_year"),spYearName(y)))+'</span>':"")+'</div>'}
  var exp=SP.mode==="explore";return'<div class="sp-role sp-role--'+(exp?"explore":"follow")+'" role="status">'+uiIcon(exp?"compass":"people")+'<span>'+esc(exp?TXT("sp_role_exploring"):TXT("sp_role_follow")+(st?" · "+fmt(TXT("sp_role_at"),fmtNum(st.n),st.name):""))+'</span>'+
    compHtml("button",{label:TXT(exp?"sp_role_back":"sp_role_explore"),kind:exp?"main":"soft",size:"s",attrs:' data-sprole="'+(exp?"follow":"explore")+'"'})+'</div>'}
/* a years stop's words: its date (Today: its name) */
function spYearName(v){var A=axisOf("years"),st=A&&A.stops&&A.stops[v];return st?(st.date==="today"?L(st.name):String(st.date)):String(v)}
function spSceneName(sc){var mo=sc.moment&&momentById(sc.moment);return mo?L(mo.name):sc.name?L(sc.name):""}
function spRoleDraw(){var h=spRoleHtml(),old=ph.querySelector(".sp-role,.sp-screen");if(old&&old._h===h)return;if(old)old.remove();if(!h)return;var w=document.createElement("div");w.innerHTML=h;var e=w.firstChild;e._h=h;ph.appendChild(e)}
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-sprole]");if(!t)return;e.preventDefault();e.stopPropagation();spMode(t.dataset.sprole)},true);
on("renderPhone.after",function(){if(spRole()||ph.querySelector(".sp-role,.sp-screen"))spRoleDraw()});
on("scene.play",function(){if(spRole()==="display")setTimeout(spRoleDraw,0)});
on("scene.end",function(){if(spRole()==="display")setTimeout(spRoleDraw,0)});
on("timeChanged",function(){if(spRole()==="display")spRoleDraw()});
on("configChanged",function(){spRoleDraw()});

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
  join:ui.spJoin?{line:ui.spJoin.line,missed:ui.spJoin.rest.missed.length}:null,role:spRole(),mode:SP.mode,day:timeState().day,line:(ph.querySelector(".sp-role,.sp-screen")||{}).textContent||"",guide:SP.guideLast}},mode:function(m){spMode(m)},loupe:function(g){return tlOpen({game:g})},close:function(){if(ui.tl)tlClose()}};
/* a joiner says hello once its page is up; the host answers with its state */
/* the big screen (a fixed rule): watched, never handled: landscape, no tips (Guidance off), no guide button, the band large */
if(LAB.joiner)setTimeout(function(){document.body.classList.add("lab-joiner");if(LAB.display){document.body.classList.add("lab-display");D.guidance.on=false;deviceTo("tablet_l")}spChannel();spSend({kind:"hello"})},0);

/* ----- the preview bar's Add a phone (LAB ONLY): the second phone frame beside this one ----- */
on("ptool.html",function(h){if(LAB.joiner||!(D.app.shared.on===true||D.app.shared.on==="true"))return h;var on2=!!document.querySelector(".lab-phone2");
  var on3=!!document.querySelector(".lab-screen3");
  return h+'<button type="button" data-pt="addPhone" aria-pressed="'+on2+'" title="Lab only: a second phone frame joins this visit (Experiences › 6.0 › Shared play)">'+TXH(on2?"sp_remove":"sp_add")+'</button>'+
    (D.app.shared.roles==="guide"?'<button type="button" data-pt="addScreen" aria-pressed="'+on3+'" title="Lab only: the big screen joins as a follower with no camera (6.0 › Shared play › Roles)">'+TXH(on3?"sp_remove_screen":"sp_add_screen")+'</button>':"")});
function spAddPhone(){var f=document.querySelector(".lab-phone2:not(.lab-screen3)");if(f){spFrameGone(f);return null}spChannel();f=document.createElement("iframe");f.className="lab-phone2 "+themeClasses();f.title="The second phone (Lab only)";
  f.src=location.pathname+location.search+"#phone2";var row=spDevices();row.insertBefore(f,row.querySelector(".lab-screen3"));spRepaintBar();return f}
function spAddScreen(){var f=document.querySelector(".lab-screen3");if(f){spFrameGone(f);return null}spChannel();f=document.createElement("iframe");f.className="lab-phone2 lab-screen3 "+themeClasses();f.title="The big screen (Lab only)";
  f.src=location.pathname+location.search+"#display";spDevices().appendChild(f);spRepaintBar();return f}
/* the other devices' row (LAB ONLY): right under the Lab's grid, the width of the page, so the second phone stands at its full height and
   the big screen reads landscape at a museum screen's proportions (the stage's column is one phone wide: a frame there was squeezed) */
function spDevices(){var row=document.querySelector(".lab-devices");if(row)return row;row=document.createElement("div");row.className="lab-devices";var g=document.querySelector("body > .grid");
  if(g&&g.parentNode)g.parentNode.insertBefore(row,g.nextSibling);else document.body.appendChild(row);return row}
function spFrameGone(f){var row=f.parentNode;f.remove();if(row&&row.classList.contains("lab-devices")&&!row.children.length)row.remove();spRepaintBar()}
function spRepaintBar(){var b=document.getElementById("ptool");if(b&&typeof ptool==="function")b.innerHTML=ptool()}
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-pt="addPhone"],[data-pt="addScreen"]');if(!b)return;e.stopPropagation();e.preventDefault();if(b.dataset.pt==="addScreen")spAddScreen();else spAddPhone()},true);

/* ----- the Editor: Experiences › 6.0 › Shared play ----- */
edPart("exp:sharedplay",function(){var b="D.app.shared";return fo("exp:sharedplay",'Shared play <span class="sub">· several phones on one wall · '+((D.app.shared.on===true||D.app.shared.on==="true")?"On":"Off")+' · LAB ONLY in the Lab</span>',null,function(){
  return row("Shared play",pseg(b+".on",["false","true"],["Off","On"]),"Developer-only in the Lab (Off by default): the preview bar's Add a phone opens a second phone frame that joins this visit. Scenes and shows play in sync, a find on one phone ticks for all, the route's stop is shared; only the clock and the events are sent, never a name or a chat. Unity: Netcode with Relay or local Multipeer / Nearby, a QR code to join.")+
    row("Roles",pseg(b+".roles",["off","guide"],["Off","A guide and followers"]),"A guide and followers: the phone that starts the session is the Guide (a teacher's tablet) and leads the years, the scenes and shows and the route; each follower chooses Follow or Explore (its own view and time; Back to the guide re-joins); the big screen is a follower with no camera (the preview bar's Add the big screen). Off: every phone shares everything. Unity: the role a field of SharedSession, the big screen a kiosk build.")+
    row("Its join words",mpTx("sp_join_line",true),"What the host's phone shows beside the QR code (the Lab: the second frame's first line).")+
    rowRo("The late joiner","A phone joining a route in progress plays from the host's stop; at the end its rest view offers the stops it missed, about "+SESSION_RULES.min_a_stop+" min a stop","A fixed rule (_4.5.1 §4.2): its own heard list holds only what it heard.")},2)});
rowDemos(function(key){if(/^D\.app\.shared\./.test(key))return{wall:true,wait:0,act:function(){spRepaintBar()},ring:"#ptool|.mainc"}});
