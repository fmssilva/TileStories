/* The ambient pivot (round P10.3, call 126 c; study _4.5.1 §3 (Serrell: 10 s or more is engagement), §4.2 rule 9, §4.3's dwell token;
   Unity, PROPOSED: AmbientPivotRule over the tracked wall's central place, the offer a UI Toolkit toast by the mascot).
   - With no route playing (none led by Azu nor by the visitor) and no tour, a place with a card held in the middle of the view for
     12 s (ROUTE_FLEX.pivot_s) makes Azu offer it, gently: "You've been looking at the palace for a while! Shall I tell you its story?",
     with Hear its story (its minutes beside it; the place's tour on the wall, as On tap's Tour starts it) and Not now, in the Stop
     toast's Message by Azu; it folds away after the offer's 8 s.
   - One offer per place, never twice for the same place in a visit; never over a card, a panel, On tap, a tip that is showing, the
     guide speaking or another offer. Fixed rules (no Editor knob: the dwell is a route token, 6.0 › Routes shows it passively). */
scopeDeclare("D.words.tx.rt_ambient","words");
ui.amb={w:null,visit:null,seen:{}};
/* the moment allows an offer: nothing playing, nothing over the wall, nothing being said */
function ambFree(){return!ui.route&&!G.on&&rtFree()&&!(G.gd&&G.gd.cur)&&!G.utter&&!ph.querySelector(".rt-offer")}
/* every quarter second: the place in the middle (a place with a card, not offered this visit) held for 12 s */
function ambTick(){var A=ui.amb;if(A.visit!==G.svVisit){A.visit=G.svVisit;A.seen={}}if(LAB.wall!=="lisbon"||!ambFree()){A.w=null;return}
  var c=typeof gdCentral==="function"?gdCentral():null,id=c&&c.middle?rtPlaceOfPoint(c.id):null,p=id?placeById(id):null;if(!p||!p.card||p.soon||A.seen[id])id=null;
  A.w=routeWake(A.w,id,performance.now(),ROUTE_FLEX.pivot_s);if(A.w.woke)ambOffer(A.w.woke)}
setInterval(ambTick,250);
/* the offer: Azu's line said and shown, Hear its story and Not now */
function ambOffer(id){var A=ui.amb,p=placeById(id);A.seen[id]=true;A.w=null;var line=rtFill(TXT("rt_ambient"),[rtName(id)]),min=Math.max(1,Math.round(+tourMinutes(p.card)||1));
  ambHide();var w=document.createElement("div");w.innerHTML=compHtml("message",{form:"toast",stack:true,text:line,role:"status",hook:"rt-offer rt-amb",attrs:' data-ambid="'+esc(id)+'"',
    actions:[{label:TXT("rt_amb_go")+" · "+fmt(TXT("guide_duration"),fmtNum(min)),kind:"main",size:"s",width:"full",attrs:' data-amb="go"'}],quiet:[{label:TXT("rt_not_now"),kind:"soft",size:"s",attrs:' data-amb="no"'}]});
  var d=w.firstChild;ph.appendChild(d);placeStopUi(d);stopSpeech();say(line,function(){},function(){});clearTimeout(A.t);A.t=setTimeout(ambHide,ROUTE_FLEX.offer_s*1000);
  if(typeof gdLog==="function")gdLog("route","ambient offer · "+rtName(id));emit("route.ambient",id)}
function ambHide(){clearTimeout(ui.amb.t);ph.querySelectorAll(".rt-amb").forEach(function(x){x.remove()})}
on("route.started",ambHide);on("screenChanged",ambHide);
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-amb]");if(!b)return;e.stopPropagation();e.preventDefault();feedback("tap");
  var t=b.closest("[data-ambid]"),id=t&&t.dataset.ambid,p=id&&placeById(id);ambHide();stopSpeech();if(b.dataset.amb!=="go"||!p)return;
  // its tour on the wall, as On tap's Tour starts it
  doAction("tour",p.card,"ambient",p.id)},true);
/* ----- the voice registry: the ambient offer for each place with a card, each audience ----- */
on("voice.lines",function(V){var O="world/route-ambient";V.auds(function(a){var who=AUDN[a]||a;D.wall.pois.filter(function(p){return p.card&&!p.soon}).forEach(function(p){V.add(O,"Routes · the ambient offer: "+rtName(p.id)+" ("+who+")",rtFill(TXT("rt_ambient"),[rtName(p.id)]))})})});
