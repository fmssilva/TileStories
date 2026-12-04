/* Azu at play: what the visitor starts (a poke, a tickle, a knock over) and the moments the guidance starts (a prop beside Azu: a glass,
   a cookie, a fan, a scarf); its bubble; a tap on Azu. What the visitor starts is never limited; what Azu starts by itself is the
   guidance's (Guide › Guidance › Fun, round 7: the joke after pokes, the Moments), their look stays here (azBubble, azMoment). Unity: the
   props are sprites, Azu's reactions the mascot's animation states. */
/* DATA { the props' art, not styling (Unity: their sprites): their palette, PROP_ART, and the drawings built from it (AZPROPS: a glass, a
   cookie, a fan, a scarf). The theme's ratchet skips this region; the Unity lint reads it */
var PROP_ART={water:{glass:"rgba(170,215,255,.35)",rim:"#5B8FD6",water:"#7FB8F0"},cookie:{dough:"#D9A55B",crust:"#9A6A2A",chip:"#5B3716"},
  fan:{paper:"#F3D9A4",rib:"#A85A2A"},scarf:{wool:"#C8463A",edge:"#7E2A22",stripe:"#F4E3C7"},
  /* round P10.11 (call 190 a): the cameos' props worn on the head (mascot/props.js): the powdered wig, the captain's hat */
  wig:{powder:"#F1ECE2",shade:"#CFC5B4",ribbon:"#2C2A3A"},captain_hat:{felt:"#1E2840",gold:"#D1A64A",plume:"#F6F3EC"}};
/* not an icon (the guide's play props, pictures of shapes): drawn here, Unity sprites */
var AZPROPS={water:'<svg viewBox="0 0 24 32" aria-hidden="true"><path d="M4 3H20L18 29H6Z" fill="'+PROP_ART.water.glass+'" stroke="'+PROP_ART.water.rim+'" stroke-width="2" stroke-linejoin="round"/><path class="az-water" d="M5.6 12H18.4L17.3 28H6.7Z" fill="'+PROP_ART.water.water+'"/></svg>',
  /* not an icon (a prop picture): drawn here, Unity a sprite */
  cookie:'<svg viewBox="0 0 32 32" aria-hidden="true"><circle cx="16" cy="16" r="13" fill="'+PROP_ART.cookie.dough+'" stroke="'+PROP_ART.cookie.crust+'" stroke-width="2"/><circle cx="11" cy="12" r="2" fill="'+PROP_ART.cookie.chip+'"/><circle cx="20" cy="10" r="1.8" fill="'+PROP_ART.cookie.chip+'"/><circle cx="19" cy="20" r="2.2" fill="'+PROP_ART.cookie.chip+'"/><circle cx="11" cy="21" r="1.6" fill="'+PROP_ART.cookie.chip+'"/></svg>',
  /* not an icon (a prop picture): drawn here, Unity a sprite */
  fan:'<svg viewBox="0 0 32 32" aria-hidden="true"><path d="M16 28L3 9A16 16 0 0 1 29 9Z" fill="'+PROP_ART.fan.paper+'" stroke="'+PROP_ART.fan.rib+'" stroke-width="2" stroke-linejoin="round"/><path d="M16 28L9.5 5.5M16 28V4M16 28L22.5 5.5" stroke="'+PROP_ART.fan.rib+'" stroke-width="1.6"/><circle cx="16" cy="27" r="2.2" fill="'+PROP_ART.fan.rib+'"/></svg>',
  /* not an icon (a prop picture): drawn here, Unity a sprite */
  scarf:'<svg viewBox="0 0 32 32" aria-hidden="true"><path d="M5 8C12 4 20 4 27 8L25 13C19 10 13 10 7 13Z" fill="'+PROP_ART.scarf.wool+'" stroke="'+PROP_ART.scarf.edge+'" stroke-width="1.8" stroke-linejoin="round"/><path d="M19 11L23 29H17L15 12Z" fill="'+PROP_ART.scarf.wool+'" stroke="'+PROP_ART.scarf.edge+'" stroke-width="1.8" stroke-linejoin="round"/><path d="M17.6 25H22.4M16.8 21H21.4" stroke="'+PROP_ART.scarf.stripe+'" stroke-width="1.6"/></svg>',
  /* not an icon (a prop picture): drawn here, Unity a sprite */
  wig:'<svg viewBox="0 0 40 30" aria-hidden="true"><path d="M6 21C5 9 12 3 20 3s15 6 14 18c-2-5-7-8-14-8S8 16 6 21Z" fill="'+PROP_ART.wig.powder+'" stroke="'+PROP_ART.wig.shade+'" stroke-width="1.6" stroke-linejoin="round"/><circle cx="6.5" cy="20" r="4" fill="'+PROP_ART.wig.powder+'" stroke="'+PROP_ART.wig.shade+'" stroke-width="1.4"/><circle cx="7" cy="26.5" r="3.2" fill="'+PROP_ART.wig.shade+'"/><circle cx="33.5" cy="20" r="4" fill="'+PROP_ART.wig.powder+'" stroke="'+PROP_ART.wig.shade+'" stroke-width="1.4"/><circle cx="33" cy="26.5" r="3.2" fill="'+PROP_ART.wig.shade+'"/><path d="M33 9l6-3v7z" fill="'+PROP_ART.wig.ribbon+'"/></svg>',
  /* not an icon (a prop picture): drawn here, Unity a sprite */
  captain_hat:'<svg viewBox="0 0 40 24" aria-hidden="true"><path d="M11 13C11 5 29 5 29 13Z" fill="'+PROP_ART.captain_hat.felt+'"/><path d="M2 16C8 6 32 6 38 16C30 12 10 12 2 16Z" fill="'+PROP_ART.captain_hat.felt+'" stroke="'+PROP_ART.captain_hat.gold+'" stroke-width="1.6" stroke-linejoin="round"/><path d="M2 16C10 20.5 30 20.5 38 16" fill="none" stroke="'+PROP_ART.captain_hat.gold+'" stroke-width="1.4"/><circle cx="20" cy="13.5" r="2.2" fill="'+PROP_ART.captain_hat.gold+'"/><path d="M22 12C26 3 33 1 36 2C33 5 29 9 23 13Z" fill="'+PROP_ART.captain_hat.plume+'"/></svg>'};
/* } DATA */
D.guide.life="lively";D.guide.azuTap="menu";
/* the Azu on the screen: the guide's (during a tour) or the one beside the guide's button (world/guide-button.js); both play the same */
function azuEl(){return ph.querySelector(".mascot")||ph.querySelector(".azfab")}
function azBubble(txt,ms){var m=azuEl();if(!m)return;var o=ph.querySelector(".azbub");if(o)o.remove();var b=document.createElement("div");b.className="azbub";b.textContent=txt;b.setAttribute("role","status");
  var mid=m.classList.contains("center");b.classList.toggle("mid",mid);ph.appendChild(b);
  if(m.classList.contains("azfab")){b.classList.add("byfab");placeNear(b)}else b.style.top=(mid?ph.offsetHeight*.42-48:m.offsetTop-40)+"px";clearTimeout(G.bubT);G.bubT=setTimeout(function(){b.remove()},ms||1800)}
/* a reaction: its class on Azu (mascot/reactions.css moves the live canvas or the still), the mouth in its shape */
function azReact(cls,ms,mood){var m=azuEl();if(!m)return;m.classList.remove("r-giggle","r-spin","r-jump","r-wink","r-blush","r-fall","r-laugh","r-eat","r-drink");void m.offsetWidth;
  if(motionOf("mascot")==="play"||cls==="r-wink"||cls==="r-blush")m.classList.add(cls);if(mood)azMouth(mood);clearTimeout(G.reactT);G.reactT=setTimeout(function(){m.classList.remove(cls);azApply()},ms||800)}
function haptic(){try{if(navigator.vibrate)navigator.vibrate(12)}catch(e){}}
/* round V1c: the tap-the-mascot "hey?" is gone (a tap on him opens the AI panel, world/guide-button.js) */
var POKES=["r-giggle","r-spin","r-jump","r-wink","r-blush"];
function azPoke(){haptic();var calm=guideLife()!=="lively",pool=calm?["r-wink","r-blush"]:POKES.filter(function(x){return(G.lastPokes||[]).indexOf(x)<0}),r=pool[Math.floor(Math.random()*pool.length)];
  G.lastPokes=((G.lastPokes||[]).concat([r])).slice(calm?-1:-3);G.pokes=(G.pokes||0)+1;
  azReact(r,800,r==="r-wink"||r==="r-blush"?"big":"A");
  emit("mascot.poked",r);return r}
function azTickle(){haptic();azReact("r-laugh",1300,"big");azBubble(TXT("mascot_tickle"))}
function azFall(){haptic();azReact("r-fall",1700,"surprised");azBubble(TXT("mascot_oops"),1400)}
/* a moment: Azu shows a prop and asks for one tap; it never blocks (8 s, then the tour carries on). Its words: the guidance item's
   Says (words), else the prop's own. When it starts is the guidance's (Fun › Moments); its end is moment.ended.
   Round 11: Azu stays where it is (beside the words, never over them) and the prop is placed beside Azu with 0 px over any words (the
   card's, the panel's, a bubble's) and inside the phone; with no room it waits (tried again every 300 ms; 8 s with none: the moment
   ends unseen). Unity: the prop's rect tested against the glyph boxes (TextElement) and the panel's rect, the same candidates */
var PROP=54;
function propObstacles(){var out=typeof wordBoxes==="function"?wordBoxes(null).slice():[];ph.querySelectorAll(".gdock,.gbubble,.azbub,.gbtn-wrap,.gtoast,.gcoach,.gdbeat").forEach(function(e){if(!e.getClientRects().length)return;var r=phRect(e);out.push({l:r.l,t:r.t,r:r.l+r.w,b:r.t+r.h})});return out}
function propFree(x,y,obs){if(x<8||y<64||x+PROP>ph.offsetWidth-8||y+PROP>ph.offsetHeight-8)return false;return!obs.some(function(b){return b.r>x&&b.l<x+PROP&&b.b>y&&b.t<y+PROP})}
/* the nearest free place beside Azu: left or right of it, above or below, then a step further up or down */
function propSpot(){var m=azuEl();if(!m||!m.getClientRects().length)return null;var a=phRect(m),obs=propObstacles(),g=8,c=[];
  [0,-(PROP+g),PROP+g,-2*(PROP+g),2*(PROP+g)].forEach(function(dy){var y=a.t+(a.h-PROP)/2+dy;c.push([a.l-PROP-g,y],[a.l+a.w+g,y])});
  c.push([a.l+(a.w-PROP)/2,a.t-PROP-g],[a.l+(a.w-PROP)/2,a.t+a.h+g]);
  for(var i=0;i<c.length;i++)if(propFree(c[i][0],c[i][1],obs))return{x:Math.round(c[i][0]),y:Math.round(c[i][1])};return null}
/* round 12 (Fun › On the tour's breather): the prop by date (a glass, a fan, a scarf; the cookie), and o: {quiet: no bubble (the words are
   in the beat card), auto: Azu uses it by itself once it is placed (no tap asked)} */
var AZUSE={water:"r-drink",cookie:"r-eat",fan:"r-giggle",scarf:"r-blush"};
function azMoment(kind,then,words,o){o=o||{};G.moment=kind;G.momentQuiet=!!o.quiet;G.talkFrom=performance.now();words=words||TXT(kind==="cookie"?"mascot_hungry":"mascot_water");G.momentThen=then;G.propWaited=0;
  clearTimeout(G.momentT);clearInterval(G.propT);var t0=performance.now();
  var show=function(sp){var m=ph.querySelector(".mascot"),el=document.createElement("div");el.className="azmoment "+kind;el.style.left=sp.x+"px";el.style.top=sp.y+"px";
    el.innerHTML='<button type="button" class="azprop" data-azprop="'+kind+'" aria-label="'+esc(words||GD_PROP_NAMES[kind]||kind)+'">'+(AZPROPS[kind]||AZPROPS.water)+'</button>';
    ph.appendChild(el);G.propAt=sp;if(m)azMouth("surprised");G.momentT=setTimeout(function(){azMomentEnd(false)},8000);if(o.auto)setTimeout(function(){if(G.moment===kind)azMomentDo()},700)};
  /* the words first (they ask for the tap), then the prop placed clear of every word, the bubble's included */
  var tryPlace=function(){if(G.moment!==kind){clearInterval(G.propT);return true}var sp=propSpot();if(sp){clearInterval(G.propT);show(sp);return true}
    G.propWaited=performance.now()-t0;if(G.propWaited>8000){clearInterval(G.propT);azMomentEnd(false);return true}return false};
  if(!o.quiet)azBubble(words,8000);if(!tryPlace())G.propT=setInterval(tryPlace,300)}
function azMomentDo(){var k=G.moment;if(!k)return;clearTimeout(G.momentT);haptic();var p=ph.querySelector(".azmoment");if(p)p.classList.add("using");azReact(AZUSE[k]||"r-drink",1500,k==="cookie"?"chew":"O");
  setTimeout(function(){if(!G.momentQuiet)azBubble(TXT(k==="cookie"?"mascot_thanks":"mascot_ahh"),1500);azMomentEnd(true)},1500)}
function azMomentEnd(done){var k=G.moment;if(!k)return;G.moment=null;clearTimeout(G.momentT);clearInterval(G.propT);var p=ph.querySelector(".azmoment");if(p)p.remove();var m=ph.querySelector(".mascot");if(m)m.classList.remove("center");
  var t=G.momentThen;G.momentThen=null;emit("moment.ended",k,!!done);setTimeout(function(){if(t&&G.on)t()},done?900:0)}
on("startTour.before",function(){G.moment=null;G.talkFrom=performance.now()});
on("stopTour.before",function(){if(G.moment){G.momentThen=null;azMomentEnd(false)}var b=ph.querySelector(".azbub");if(b)b.remove()});
/* the gestures on Azu (the guide's, or the one beside the guide's button): a tap does what Tap on Azu says (it plays: a poke), three
   quick taps tickle, a long press (0.5 s) knocks Azu over; they never pause the tour. A tap on Azu never opens the ✦'s menu unless asked */
var azDown=null;
function azTarget(e){var m=e.target.closest(".mascot,.azfab");return m&&(G.on||m.classList.contains("azfab"))?m:null}
ph.addEventListener("pointerdown",function(e){if(!azTarget(e))return;e.stopPropagation();azDown={t:performance.now()}},true);
ph.addEventListener("pointerup",function(e){if(!azTarget(e)||!azDown){azDown=null;return}e.stopPropagation();var held=performance.now()-azDown.t,now=performance.now();azDown=null;
  if(held>=500){azFall();return}G.taps=(G.taps||[]).filter(function(t){return now-t<1200}).concat([now]);if(G.taps.length>=3){G.taps=[];emit("azu.tickled");azTickle();return}if(firstAnswer("azu.tap",azTarget(e))!==undefined)return;azuTapDo(azuTapAct())},true);
ph.addEventListener("click",function(e){var p=e.target.closest("[data-azprop]");if(p){e.stopPropagation();azMomentDo();return}if(e.target.closest(".mascot,.azfab"))e.stopPropagation()},true);

/* Moments and Water break after (link rows to Fun › On the tour) are gone (guidance round 14): 3 · Games on the tour holds the breather,
   the cookie and their On; Azu's section keeps only its own rows */
/* Editor: Guide tab > Mascot gets what a tap does, its liveliness and a Try per play */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  addRows(d,"s7mascot",row("Tap on the mascot",pseg("D.guide.azuTap",["play","menu","point"],["Play","Opens the AI panel","Points to the ✦ button"]),"Opens the AI panel (the default, round V1c): a tap on the mascot on the wall opens the same AI guide panel as the AI button, growing out of the mascot (during a tour it shows or hides the dock). Play: a tap pokes him; it never opens the panel. Points to the ✦ button: the mascot points at the ✦ and says “Need anything? Tap ✦”. Three quick taps and a long press always play. With Guide button = the mascot only, the mascot is the button and a tap opens the menu.")+
    row("Liveliness",pseg("D.guide.life",["lively","calm"],["Lively","Calm"]),"Lively: the mascot hops, reacts to every poke (6 reactions, never one of the last 3), sometimes tells a joke, and may stop once for a sip of water or a cookie. Calm: blinks, talks and points; a poke gets a wink; nothing unprompted.")+
    row("Try",'<div class="btnrow"><button class="del" type="button" data-aztry="poke">Poke</button><button class="del" type="button" data-aztry="tickle">Tickle</button><button class="del" type="button" data-aztry="fall">Knock over</button><button class="del" type="button" data-aztry="water">Water break</button><button class="del" type="button" data-aztry="cookie">Cookie</button></div>',
      "On the phone: a tap pokes, three quick taps tickle, a long press knocks the mascot over. They never pause the tour."));
  return d.innerHTML});
ed.addEventListener("click",function(e){var t=e.target.closest("[data-aztry]");if(!t)return;e.stopPropagation();var k=t.dataset.aztry;if(!G.on){startTour()}
  setTimeout(function(){if(k==="poke")azPoke();else if(k==="tickle")azTickle();else if(k==="fall")azFall();else{pauseTour();azMoment(k,function(){resumeTour()})}},G.on?50:900)},true);
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("D\\.guide\\.(","D\\.guide\\.(life|moments|waterAfter|"));
/* each row's demo: Azu tapped once (beside the ✦); a poke in the tour */
rowDemos({"D.guide.azuTap":{past:true,act:function(){var a=ph.querySelector(".azfab");if(a)gsTouch(a)},ring:".gbmenu|.azfab"},"D.guide.life":{tour:"g1",act:function(){azPoke()},ring:".mascot"}});
