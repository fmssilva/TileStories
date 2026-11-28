/* Family play on one phone: the roles (round P10.6, call 118 e's Q10: one phone with roles now; study _4.5 G9, §5.5; EDITOR_INDEX 1.3,
   6.0). Unity (PROPOSED): FamilyMode in the visitor's profile (together: yes / no, from onboarding), FamilyRoles (plain C#,
   world/game-plan.js: the Reader's line, the pass, the stars) and the games' family beats.
   - Onboarding asks "Exploring together?" beside Who's exploring (Yes, together / Just me: P.profile.together); App › 1.3 › Onboarding ›
     Ask Exploring together (On / Off).
   - The offer: at the quest's start (after the sneeze), with Experiences › 6.0 › Games › With a family on Roles and the visitor exploring
     together, Azu names the roles: the Seeker (the child who aims and finds) and the Reader (the grown-up, who gets the secret hints).
     Offered, never enforced: Just play goes on without them. Accepted, they hold for the visit (ui.family).
   - With roles: the Reader's "psst" on each find, once its clue is said: the find's own line for the grown-up (Places › Zones, in place on
     6.2's finds and clues), else the ladder's direction, in the Secret line's psst bubble and voice (a whisper); "Pass the phone!" between
     the quest's finds (a toast with Ready, or it goes on by itself) and as a short toast between the hunt's; the team's stars (one a find
     found together) on the quest's end card.
   State: D.app.onboarding.askTogether, D.wall.gameRules.family, P.profile.together (the visitor's), ui.family (the roles accepted, the
   stars, the psst said). */
D.app.onboarding.askTogether="tour";
D.wall.gameRules={family:"roles"};
ui.family=null;
COMP["exp:family"]=["Experiences","Games › With a family"];
["fam_roles","fam_pass"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
/* the pass goes on by itself after this long (s), the hunt's short toast stays this long */
var FAMILY_PASS={auto_s:6,toast_s:2.6};
/* roles may be offered: the author's rule and the visitor exploring together */
function familyMay(){return D.wall.gameRules.family==="roles"&&P.profile.together===true}
function familyOn(){return familyMay()&&!!(ui.family&&ui.family.on)}

/* ----- onboarding: Exploring together? beside Who's exploring (Choose's who and the first card's screen) ----- */
on("aud.extra",function(h){if(D.app.onboarding.askTogether!=="start")return h;var t=P.profile.together;
  return h+'<div class="fam-ask" role="group" aria-label="'+TXH("fam_ask")+'"><b class="'+compCls("type",["eyebrow"])+'">'+TXH("fam_ask")+'</b>'+compHtml("chipRow",{layout:"wrap",chips:[
    compHtml("chip",{label:TXT("fam_yes"),on:t===true,attrs:' data-fam="yes"'}),compHtml("chip",{label:TXT("fam_no"),on:t===false,attrs:' data-fam="no"'})]})+'</div>'});
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-fam]");if(!b)return;e.stopPropagation();e.preventDefault();feedback("tap");setProfile("together",b.dataset.fam==="yes","settings");
  if(typeof gdLog==="function")gdLog("event","Exploring together? "+b.dataset.fam);var o=b.closest(".fam-ask");if(o)o.outerHTML=pipe("aud.extra","")},true);

/* ----- the offer: the roles named, at the quest's first clue ----- */
on("game.roles",function(go){if(!familyMay()||ui.family&&ui.family.asked)return;ui.family={on:false,asked:true,psst:{},stars:0};familyOfferShow(go);return true});
function familyOfferShow(go){ph.querySelectorAll(".fam-offer").forEach(function(x){x.remove()});var w=document.createElement("div");
  w.innerHTML=compHtml("message",{form:"toast",stack:true,text:TXT("fam_roles"),role:"dialog",hook:"rt-offer fam-offer",attrs:' aria-label="'+TXH("fam_ask")+'"',
    actions:[{label:TXT("fam_play_roles"),kind:"main",size:"s",width:"full",attrs:' data-famo="roles"'},{label:TXT("fam_just_play"),kind:"soft",size:"s",attrs:' data-famo="plain"'}]});
  var d=w.firstChild;ph.appendChild(d);placeStopUi(d);ui.family.go=go;emit("family.offered");stopSpeech();say(TXT("fam_roles"),function(){},function(){})}
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-famo]");if(!b||!ui.family)return;e.stopPropagation();e.preventDefault();feedback("tap");ph.querySelectorAll(".fam-offer").forEach(function(x){x.remove()});
  var F=ui.family,go=F.go;F.go=null;F.on=b.dataset.famo==="roles";emit("family.answered",F.on);if(typeof gdLog==="function")gdLog("event","family roles: "+(F.on?"the Seeker and the Reader":"just play"));
  if(F.on){stopSpeech();say(TXT("fam_named"),function(){},function(){if(go)go()})}else if(go)go()},true);

/* ----- the Reader's psst: once the find's clue (or riddle) is said ----- */
on("hunt.said",function(){var H=ui.hunt;if(!familyOn()||!H||H.state!=="seek")return;var it=huntCur(),F=ui.family,key=(H.host?"q:":"h:")+it.id;if(F.psst[key])return;
  var f=huntFind(it.id),p=familyPsst(true,f&&L(f.home.reader),TXT("hunt_closer_"+huntDir()));if(!p)return;F.psst[key]=p.kind;familyPsstShow(p)});
function familyPsstShow(p){ph.querySelectorAll(".fam-psst").forEach(function(x){x.remove()});var d=document.createElement("div");d.className="fam-psst";d.setAttribute("role","status");
  d.innerHTML=compHtml("bubble",{text:TXT("fam_reader")+" "+p.text,tail:"down",secret:true,who:TXT("guide_psst")});ph.appendChild(d);familyPsstPlace();emit("family.psst",p.kind,p.text);
  if(typeof gesturePlay==="function")gesturePlay("whisper",{arrive:true,why:"the Reader's psst"});stopSpeech();say(p.text,function(){},function(){setTimeout(function(){d.remove()},FAMILY_PASS.toast_s*1000)},{recipe:"secret"})}
/* over the game's card, on the left (Azu's whisper reaches the grown-up holding the phone) */
function familyPsstPlace(){var d=ph.querySelector(".fam-psst"),c=ph.querySelector(".hunt-card");if(!d)return;var m=parseFloat(themeVar("--ts-space-3"))||12;d.style.left=m+"px";d.style.bottom=Math.round(c?ph.offsetHeight-c.offsetTop+m:ph.offsetHeight*0.4)+"px"}
on("hunt.ended",function(){ph.querySelectorAll(".fam-psst").forEach(function(x){x.remove()})});

/* ----- Pass the phone! between the quest's finds (it waits for Ready, or goes on by itself), a short toast between the hunt's ----- */
on("game.between",function(k,n,go){if(!familyOn()||!familyPass(true,k,n))return;var F=ui.family,done=false,next=function(){if(done)return;done=true;clearTimeout(F.passT);ph.querySelectorAll(".fam-pass").forEach(function(x){x.remove()});go()};
  F.pass=(F.pass||0)+1;familyPassShow(true);F.next=next;stopSpeech();say(TXT("fam_pass"),function(){},function(){F.passT=setTimeout(next,FAMILY_PASS.auto_s*1000)});emit("family.pass",k);return true});
on("hunt.find",function(id){var H=ui.hunt,k=H?Object.keys(H.found).length-1:-1;if(!familyOn()||!H||H.host||!familyPass(true,k,H.list.length))return;ui.family.pass=(ui.family.pass||0)+1;familyPassShow(false);emit("family.pass",k);
  setTimeout(function(){ph.querySelectorAll(".fam-pass").forEach(function(x){x.remove()})},FAMILY_PASS.toast_s*1000)});
function familyPassShow(wait){ph.querySelectorAll(".fam-pass").forEach(function(x){x.remove()});var F=ui.family,w=document.createElement("div");
  w.innerHTML=compHtml("message",{form:"toast",stack:!!wait,text:TXT("fam_pass")+" "+fmt(TXT("fam_stars"),fmtNum(F.stars||0)),role:"status",hook:"rt-offer fam-pass",actions:wait?[{label:TXT("fam_ready"),kind:"main",size:"s",attrs:' data-fampass="1"'}]:[]});
  var d=w.firstChild;ph.appendChild(d);placeStopUi(d)}
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-fampass]");if(!b||!ui.family||!ui.family.next)return;e.stopPropagation();e.preventDefault();feedback("tap");var nx=ui.family.next;ui.family.next=null;stopSpeech();nx()},true);
/* the team's stars: one a find found together */
on("hunt.found",function(){if(familyOn())ui.family.stars=(ui.family.stars||0)+1});
on("game.stars",function(found){if(!familyOn())return;var n=familyStars(found);return'<p class="fam-stars">'+Array.apply(null,{length:n}).map(function(){return uiIcon("sparkle","fill")}).join("")+' <b>'+esc(fmt(TXT("fam_stars"),fmtNum(n)))+'</b></p>'});
/* a new visit, a quest ended: the roles' offer may come again on the next quest; Forget clears the visitor's answer with the profile */
on("visit.launch",function(){ui.family=null});

/* ----- the voice registry: the offer, the roles named, Pass the phone!, each find's line for the grown-up (the Secret recipe) ----- */
on("voice.lines",function(V){var O="world/game-family";V.auds(function(a){if(a!=="fun")return;var who=" ("+(AUDN[a]||a)+")";["roles","named","pass"].forEach(function(k){V.add(O,"Family roles · "+k+who,TXT("fam_"+k))});
  wallFinds().forEach(function(f){var r=L(f.home.reader);if(r)V.add(O,"Family roles · for the grown-up: "+wordIn(f.home.name,"en")+who,r,"recorded","secret")})})});

/* ----- the Editor: 6.0 › Games › With a family; App › 1.3 › Onboarding › Ask Exploring together ----- */
on("exp.gamerules",function(h){return h+row("With a family",pseg("D.wall.gameRules.family",["roles","off"],["Roles","Off"]),"G9: when the visitor explores together (onboarding's Exploring together?), the mascot offers roles at the quest's start: the Seeker aims and finds, the Reader (the grown-up) gets each find's line for the grown-up as a whispered psst (else the hint), Pass the phone! between finds, and the team's stars. Offered, never enforced. Off: no roles. Unity: FamilyMode (PROPOSED).")});
on("s8onb.rows",function(h){return h+row("Exploring together · Where to ask",pseg("D.app.onboarding.askTogether",ASK_WHERE.map(function(x){return x[0]}),ASK_WHERE.map(function(x){return x[1]})),"Exploring together? Yes, together / Just me. In the tour (the default, call 145 a): Azu asks at the first game's start (with the visitor's own action, not paced). At the start: beside Who's exploring. Never: not asked (Settings › Your visit has it). Yes lets the games offer family roles (Experiences › 6.0 › Games › With a family).")});
rowDemos(function(key){
  if(key==="D.wall.gameRules.family")return{wall:true,wait:0,act:function(){if(ui.quest)questEnd("demo",true);setProfile("together",true);ui.family=null;goScreen("main",{stop:"closed"});renderPhone(false);questStart("the Editor's demo")},ring:".fam-offer|.hunt-card|#camera"};
  if(key==="D.app.onboarding.askTogether")return{wait:0,act:function(){onbShow()},ring:".fam-ask|.onb"}});
