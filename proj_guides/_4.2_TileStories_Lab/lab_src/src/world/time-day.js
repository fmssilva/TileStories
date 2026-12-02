/* The day on the wall (round Time 80 %, calls 178, 184; study _4.8 A3, A4, A5, L1, W4; the rules: world/time-plan.js dayBlend, dayPixel,
   dayGlidePlan, sunPhase, realHourOffer, dateOfferOf):
   - the dial (A3, Brehmer's radial): the Day axis's knob in the time control, beside the years: dawn (left, the sun rising), morning (top:
     as painted, home), dusk (right), night (below). A drag turns it (the wall follows the finger); a tap or the arrow keys glide to a stop
     (dayGlidePlan: at least 0.45 s a stop, Calm twice as slow, Reduce Motion a cut: never 3 light changes a second); its word under it
     (Fun's: Wake the city, Put the city to bed); the guide's line the first turn;
   - the looks (L1; Library › 5.2 › The time of day): each a grade on the wall's copy, never the camera: the wall's picture and what is
     already drawn on it (the Years axis's patches first: 1758 at night is the arcades at night) copied, graded by its tint (multiply or
     screen), then Night's floor (a lighten with the painting's own darkest blue: never below it); then its painted parts: Night's palace
     at night (the draft, feathered into the panel), the windows' glows (every region with the role Window or door), a few stars, Dawn's
     mist on the river. Two looks blend by the axis's position. Drawn under the places: the markers and their labels keep their plates;
   - W4: the lanterns on the ships (a use cued Time and date: before 1755, at dusk and night) and the carriage (before 1755) follow by
     their When (world/wall-life.js);
   - Lit like now (A4) and the year's round (A5): the visitor's real hour (the Lab clock: the preview bar's The hour, else this computer's,
     on Test › Today is's date) at dusk or night offers that look once a visit, at a natural pause and the one pace (the one unprompted manager's offer pace (services/unprompted-plan.js)'s
     ambient); on 1 November, Expert only, the anniversary's sober offer opens the earthquake's morning. Never automatic.
   Places › The wall › Time › The day (its stops' looks, Offer it at the real hour) and Library › 5.2 › Looks by kind › Time of day looks
   (editor/looks.js: the looks in place, one look system with the wall's other looks) are its Editor.
   Unity PROPOSED: TimeDayDial (UI Toolkit: a VisualElement drawn by Painter2D, a RadialSlider), DayLookVolume (a URP Volume profile on
   the wall copy's material: a Shader Graph tint, a max() floor and an emissive mask), SolarRule, TimeOfferRule. */
["tc_day_aria","tm_dial_line","tm_yawn","tm_offer_dusk","tm_offer_night","tm_offer_1nov","tm_offer_yes","pbar_hour","pbar_hour_here","tm_sunset","tm_open_until","tm_closed_now"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
var TD={said:{},drawn:null,offer:null,freeT0:0,patch:null};
/* a natural pause before an offer (s of an idle main screen), the dial's size (wall-free units of its SVG) */
var TD_RULES={pause_s:8,dial:48,ring:17};
/* ----- the dial ----- */
/* a position of the Day axis as the dial's angle (degrees clockwise from the top): dawn 270, morning 0, dusk 90, night 180 */
function tdAngle(v){return 270+90*v}
function tdXY(deg,r){var a=deg*Math.PI/180,c=TD_RULES.dial/2;return[Math.round((c+r*Math.sin(a))*100)/100,Math.round((c-r*Math.cos(a))*100)/100]}
/* the stop's words: Fun's own, else its name */
function tdWord(s){return L(audTrait("plainTime")&&s.fun||s.name)}
/* (80 → 100 %) Fun's lever: the knob on a handle from the dial's middle (a big switch a child pulls round: up the day, down the night), the
   sun on it by day, the moon at night */
function tdLever(c,k,night){return'<line class="tc-day__lever" x1="'+c+'" y1="'+c+'" x2="'+k[0]+'" y2="'+k[1]+'"></line><circle class="tc-day__hub" cx="'+c+'" cy="'+c+'" r="2.6"></circle>'+
  (night?"":[0,45,90,135,180,225,270,315].map(function(d){var a=d*Math.PI/180;return'<line class="tc-day__ray" x1="'+(k[0]+7.2*Math.sin(a)).toFixed(2)+'" y1="'+(k[1]-7.2*Math.cos(a)).toFixed(2)+'" x2="'+(k[0]+9.4*Math.sin(a)).toFixed(2)+'" y2="'+(k[1]-9.4*Math.cos(a)).toFixed(2)+'"></line>'}).join(""))}
function tdDialHtml(){var A=axisOf("day");if(!A||A.stops.length<2)return"";var v=timeState().day,at=A.stops[timeStop(A,v)],word=tdWord(at),R=TD_RULES.ring,c=TD_RULES.dial/2,k=tdXY(tdAngle(v),R),night=v>2.5||v<0.25,fun=audienceNow()==="fun";
  return'<div class="tc-day'+(night?" is-night":"")+(fun?" tc-day--lever":"")+'" data-tcday role="slider" tabindex="0" aria-label="'+esc(TXT("tc_day_aria"))+'" aria-valuemin="1" aria-valuemax="'+A.stops.length+'" aria-valuenow="'+(timeStop(A,v)+1)+'" aria-valuetext="'+esc(word)+'">'+
    /* not an icon (the day dial, data-driven): drawn here, Unity Painter2D */
    '<svg class="tc-day__dial" viewBox="0 0 '+TD_RULES.dial+' '+TD_RULES.dial+'" aria-hidden="true"><circle class="tc-day__ring" cx="'+c+'" cy="'+c+'" r="'+R+'"></circle>'+
    '<path class="tc-day__horizon" d="M'+(c-R-4)+' '+c+'H'+(c+R+4)+'"></path>'+
    A.stops.map(function(s,i){var p=tdXY(tdAngle(i),R);return'<circle class="tc-day__stop'+(s.id===at.id?" is-at":"")+'" cx="'+p[0]+'" cy="'+p[1]+'" r="2.2"></circle>'}).join("")+
    (fun?tdLever(c,k,night):"")+'<circle class="tc-day__knob" cx="'+k[0]+'" cy="'+k[1]+'" r="'+(fun?6.4:5.6)+'"></circle>'+(night?'<circle class="tc-day__bite" cx="'+(k[0]+2.6)+'" cy="'+(k[1]-1.8)+'" r="4.4"></circle>':"")+'</svg>'+
    '<span class="tc-day__word">'+esc(word)+'</span></div>'}
on("tc.acts",function(h){return h+tdDialHtml()});
/* the Day axis glides to a position (the dial's tap, an offer): dayGlidePlan's seconds, linear (Reduce Motion: a cut); G.dayGlide its run */
/* call 196 (3): on the cyclic day a glide goes forward round the clock (night on to dawn, never back through the day); o.raw: straight to it
   (the arrows' one step back) */
function tdGlide(to,by,then,o){var TS=timeState(),from=TS.day;if(!(o&&o.raw))to=dayForward(from,to,"day");var pl=dayGlidePlan(from,to,{calm:motionCalm(),reduce:motionOf("transition")!=="play"}),t0=performance.now();tdGlideStop();
  if(!pl.dur_s){setTime("day",to,by);if(then)then();return pl}var run=G.dayGlide={plan:pl,to:to,by:by,raf:0},step=function(now){if(G.dayGlide!==run)return;var t=(now-t0)/1000;
    if(t<pl.dur_s){setTime("day",Math.round((from+(to-from)*t/pl.dur_s)*1000)/1000,by);run.raf=requestAnimationFrame(step)}else{G.dayGlide=null;setTime("day",to,by);if(then)then()}};
  run.raf=requestAnimationFrame(step);return pl}
function tdGlideStop(){var g=G.dayGlide;if(g){cancelAnimationFrame(g.raf);G.dayGlide=null}}
/* a point on the dial as the axis's position: its angle from the top, dawn at the left; the night-to-dawn quarter goes to the nearer end */
function tdVOfPoint(el,x,y){var r=el.querySelector(".tc-day__dial").getBoundingClientRect(),dx=x-(r.left+r.width/2),dy=y-(r.top+r.height/2),deg=(Math.atan2(dx,-dy)*180/Math.PI+360)%360,v=((deg-270+360)%360)/90,A=axisOf("day"),n=A.stops.length-1;
  // call 196 (3): the cyclic day keeps the night-to-dawn quarter (a drag past night carries on to dawn); a tap there goes to the nearer stop
  return A.cyclic?v:v>n?(v>(n+4)/2?0:n):v}
/* the dial's first turn: the guide's line (once a control's session) */
function tdTouched(){if(ui.tc)ui.tc.lastTouch=performance.now();if(TD.said.dial)return;TD.said.dial=1;if(!(G.scene&&G.scene.saying))say(TXT("tm_dial_line"),function(){},function(){})}
on("tc.opened",function(){TD.said={}});
/* (80 → 100 %) the guide yawns when Fun puts the city to bed: the Day axis settles at night by the visitor's hand (the dial, the lever), once
   a control's session; the mascot's mouth open wide while it says it (azMood: the open mouth), then back */
var TD_YAWN={s:2.6};
on("timeChanged",function(c){if(!c||c.axis!=="day"||c.by!=="visitor"||!ui.tc||audienceNow()!=="fun"||TD.said.yawn)return;var A=axisOf("day"),ni=stopIndex(A,"night");if(ni<0||Math.abs(c.v-ni)>0.001)return;
  TD.said.yawn=1;ui.yawnT=performance.now()+TD_YAWN.s*1000;if(typeof azApply==="function")azApply();emit("tod.yawned");if(!(G.scene&&G.scene.saying))say(TXT("tm_yawn"),function(){},function(){});
  setTimeout(function(){ui.yawnT=0;if(typeof azApply==="function")azApply()},TD_YAWN.s*1000)});
on("azMood.answer",function(){if(ui.yawnT&&performance.now()<ui.yawnT)return"surprised"});
ph.addEventListener("pointerdown",function(e){var d=e.target.closest&&e.target.closest(".tc [data-tcday]");if(!d||!ui.tc)return;e.preventDefault();e.stopPropagation();tdGlideStop();
  var x0=e.clientX,y0=e.clientY,drag=false,mv=function(ev){if(!drag&&!tapMoved(ev.clientX-x0,ev.clientY-y0))return;drag=true;var el=ph.querySelector(".tc [data-tcday]");if(el)setTime("day",Math.round(tdVOfPoint(el,ev.clientX,ev.clientY)*100)/100,"visitor");tdTouched()},
    up=function(ev){document.removeEventListener("pointermove",mv);document.removeEventListener("pointerup",up);var el=ph.querySelector(".tc [data-tcday]");if(!el)return;feedback("tap");
      // a tap glides to the stop pointed at; a drag let go settles on the nearest stop (Calm, Reduce Motion) or stays
      var v=drag?timeState().day:tdVOfPoint(el,ev.clientX,ev.clientY),m=axisOf("day").stops.length;if(!drag||motionCalm()||motionOf("travel")!=="play")tdGlide(Math.round(v)%m,"visitor");tdTouched()};
  document.addEventListener("pointermove",mv);document.addEventListener("pointerup",up)},true);
ph.addEventListener("keydown",function(e){var d=e.target.closest&&e.target.closest(".tc [data-tcday]");if(!d||!ui.tc)return;var st={ArrowLeft:-1,ArrowDown:-1,ArrowRight:1,ArrowUp:1}[e.key];if(st==null)return;e.preventDefault();e.stopPropagation();
  var A=axisOf("day"),n=A.stops.length-1,v=Math.round(timeState().day)+st,to=A.cyclic?v:Math.max(0,Math.min(n,v));tdGlide(to,"visitor",function(){var k=ph.querySelector(".tc [data-tcday]");if(k)k.focus()},{raw:true});tdTouched()},true);
/* the ✦'s control closed: the day stays where the visitor left it only while the years are away too; Done and ⌂ take every axis home */
on("tc.closed",function(){tdGlideStop()});

/* ----- the looks on the wall ----- */
/* Night's painted part (the draft), feathered at its edges into the panel, made once (a canvas the picture's size) */
function tdPatchCanvas(rec){if(TD.patch&&TD.patch.id===rec.id)return TD.patch.ok?TD.patch.c:null;var I=whImg(rec.file);if(!I.ok)return null;var im=I.im,w=im.naturalWidth,h=im.naturalHeight,c=document.createElement("canvas");if(!w||!h)return null;c.width=w;c.height=h;
  var x=c.getContext("2d"),f=0.08;x.drawImage(im,0,0);x.globalCompositeOperation="destination-in";[[w,0],[0,h]].forEach(function(d){var g=x.createLinearGradient(0,0,d[0],d[1]);g.addColorStop(0,c32(LIFE_ART.dark,0));g.addColorStop(f,c32(LIFE_ART.dark,1));g.addColorStop(1-f,c32(LIFE_ART.dark,1));g.addColorStop(1,c32(LIFE_ART.dark,0));x.fillStyle=g;x.fillRect(0,0,w,h)});
  TD.patch={id:rec.id,c:c,ok:true};return c}
/* one look's grade at strength k on a context holding the wall's copy (the plane's units): the tint, then the floor */
function tdGrade(x,look,k,pl){if(!look||k<=0)return;var g=look.grade;x.globalCompositeOperation=g.blend==="multiply"?"multiply":"screen";x.fillStyle=c32(g.tint,g.k*k);x.fillRect(0,0,pl.w,pl.h);
  if(look.floor){x.globalCompositeOperation="lighten";x.fillStyle=c32(look.floor,k);x.fillRect(0,0,pl.w,pl.h)}x.globalCompositeOperation="source-over"}
/* a look's painted parts at strength k: the night patch, the windows' glows, the stars, the mist */
function tdParts(e,look,k,out){if(!look||k<=0)return;var c=e.ctx,pl=e.pl;
  if(look.patch){var rec=mediaRec(look.patch.media),pc=rec&&rec.fits&&tdPatchCanvas(rec),b=rec&&rec.fits&&rec.fits.box;if(pc&&b){c.save();c.globalAlpha=k;c.drawImage(pc,b[0],b[1],b[2]-b[0],b[3]-b[1]);c.restore();out.patch=rec.id}}
  if(look.stars){c.save();c.globalCompositeOperation="lighter";for(var i=0;i<22;i++){var sd=Math.sin(i*91.7)*43758.5453,r1=sd-Math.floor(sd),r2=(r1*17.31)%1,sx=8+r1*(pl.w-16),sy=6+r2*96,sr=0.5+((r1*5.7)%1)*0.9;
    c.fillStyle=c32(LIFE_ART.lit,(0.45+0.5*((r1*3.3)%1))*k);c.beginPath();c.arc(sx,sy,sr,0,2*Math.PI);c.fill()}c.restore();out.stars=true}
  if(look.mist){var y0=pl.h*0.8,g=c.createLinearGradient(0,y0-18,0,pl.h);g.addColorStop(0,c32(LIFE_ART.mist,0));g.addColorStop(0.5,c32(LIFE_ART.mist,look.mist*k));g.addColorStop(1,c32(LIFE_ART.mist,look.mist*k*0.6));
    c.save();c.fillStyle=g;c.fillRect(0,y0-18,pl.w,pl.h-y0+18);c.restore();out.mist=true}
  if(look.glows>0){var n=0;wmWindows().forEach(function(w){var b=w.box,cx=(b.x0+b.x1)/2,cy=(b.y0+b.y1)/2,r=Math.max(b.x1-b.x0,b.y1-b.y0)*1.1+4,a=look.glows*k;c.save();c.globalCompositeOperation="lighter";
      var gr=c.createRadialGradient(cx,cy,0,cx,cy,r);gr.addColorStop(0,c32(LIFE_ART.glow,0.7*a));gr.addColorStop(1,c32(LIFE_ART.glowEnd,0));c.fillStyle=gr;c.fillRect(cx-r,cy-r,2*r,2*r);
      if(w.pts){c.globalCompositeOperation="screen";c.fillStyle=c32(LIFE_ART.lit,0.6*a);c.fill(wallPath(w.pts,true))}c.restore();n++});out.glows=n}}
on("world.drawUnder",function(e){TD.drawn=null;if(!axisOf("day")||!LIFE.img||!LIFE.img.complete||!LIFE.img.naturalWidth)return;var TS=timeState(),b=dayBlend(TS.day);if(!(b.a&&b.ka>0)&&!(b.b&&b.kb>0))return;
  // the Dusk moment draws its own warm grade and glows while it plays (it holds the Day axis at dusk)
  if(G.scene&&G.scene.sc&&G.scene.sc.kind==="dusk")return;
  var off=worldOff("tod",e),x=off.getContext("2d"),pl=e.pl,out={a:b.a?b.a.id:"",b:b.b?b.b.id:"",ka:b.a?b.ka:0,kb:b.b?b.kb:0};
  // the wall's copy (the picture, then everything already drawn on it: the Years axis's patches), graded inside the plane
  x.setTransform.apply(x,e.base);x.drawImage(LIFE.img,0,0,pl.w,pl.h);x.setTransform(1,0,0,1,0,0);x.drawImage(e.c,0,0);x.setTransform.apply(x,e.base);
  x.save();x.beginPath();x.rect(0,0,pl.w,pl.h);x.clip();tdGrade(x,b.a,out.ka,pl);tdGrade(x,b.b,out.kb,pl);x.restore();
  var c=e.ctx;c.save();c.setTransform(1,0,0,1,0,0);c.globalCompositeOperation="copy";c.drawImage(off,0,0);c.restore();
  tdParts(e,b.a,out.ka,out);tdParts(e,b.b,out.kb,out);out.floor=!!(b.a&&b.a.floor&&out.ka>0||b.b&&b.b.floor&&out.kb>0);TD.drawn=out});
/* every reader of the day follows the clock: the wall, the dial */
on("timeChanged",function(c){if(c&&c.axis==="day")worldKick()});

/* ----- Lit like now (A4) and the year's round (A5): the offers ----- */
/* the Lab clock (the preview bar's The hour: a phase of the sun on Test › Today is's date, else this computer's) */
LAB.clockPick=null;
var TD_CLOCK=[null,"dawn","day","dusk","night"];
/* Lisbon's offset from UTC on a date (summer time from the last Sunday of March to the last Sunday of October) */
function tdLisbonOffset(d){var y=d.getUTCFullYear(),last=function(m){var x=new Date(Date.UTC(y,m+1,0));return x.getUTCDate()-x.getUTCDay()},a=Date.UTC(y,2,last(2),1),b=Date.UTC(y,9,last(9),1);return d.getTime()>=a&&d.getTime()<b?1:0}
/* the moment the phone takes as now: Test › Today is's date (or today) at the Lab clock's hour (the first hour of that phase), else now */
function tdNow(){var iso=LAB.gdToday||gdTodayISO(),pick=LAB.clockPick;if(!pick&&!LAB.gdToday)return new Date();var base=Date.UTC(+iso.slice(0,4),+iso.slice(5,7)-1,+iso.slice(8,10));
  if(!pick){var n=new Date();return new Date(base+(n.getUTCHours()*60+n.getUTCMinutes())*60000)}var L0=SUN_RULES.lisbon,from=pick==="night"?20*60:pick==="dusk"?14*60:pick==="day"?10*60:3*60;
  for(var m=from;m<from+20*60;m+=5){var d=new Date(base+m*60000-tdLisbonOffset(new Date(base))*3600000);if(sunPhase(d,L0[0],L0[1]).phase===pick)return new Date(d.getTime()+10*60000)}return new Date(base)}
/* the hour now in Lisbon, as words (the preview bar) */
function tdHourWords(d){var o=tdLisbonOffset(d),m=(d.getUTCHours()+o)*60+d.getUTCMinutes();m=(m+1440)%1440;return("0"+Math.floor(m/60)).slice(-2)+":"+("0"+m%60).slice(-2)}
function tdPhaseNow(){var L0=SUN_RULES.lisbon;return sunPhase(tdNow(),L0[0],L0[1])}
on("ptool.html",function(h){var d=tdNow(),ph0=tdPhaseNow().phase;return h+'<button type="button" data-pt="hour" aria-pressed="'+!!LAB.clockPick+'" title="The Lab clock: the hour the phone takes as now (Lit like now; the date is Test › Today is)">'+
  esc(fmt(TXT("pbar_hour"),LAB.clockPick?tdHourWords(d)+" · "+ph0:TXT("pbar_hour_here")))+'</button>'});
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-pt="hour"]');if(!b)return;e.stopPropagation();e.preventDefault();
  LAB.clockPick=TD_CLOCK[(TD_CLOCK.indexOf(LAB.clockPick)+1)%TD_CLOCK.length];TD.freeT0=0;renderAll(false)},true);
/* the offer due now (the date's first, then the real hour), or null: {kind: "date" | "hour", stop, line} */
function tdOfferDue(){var A=axisOf("day"),Sm=sgMem(),aud=audienceNow(),md=(LAB.gdToday||gdTodayISO()).slice(5,10),dt=dateOfferOf(md,aud);
  if(dt&&!(Sm.offered||{})["tod:date"])return{kind:"date",stop:dt.stop,line:dt.line};
  if(!A||A.realHour==="off")return null;var ph0=tdPhaseNow().phase,st=realHourOffer(ph0,timeState().day,!!(Sm.offered||{})["tod:hour"]);return st?{kind:"hour",stop:st,line:st==="night"?"tm_offer_night":"tm_offer_dusk"}:null}
/* a natural pause: the main screen free (nothing playing, nothing open) for TD_RULES.pause_s, then the one pace's ambient slot */
function tdOfferTick(){var free=typeof askFree==="function"&&askFree()&&!G.scene&&!G.story&&!ui.tc&&!TD.offer&&worldOn();if(!free){TD.freeT0=0;return}var now=performance.now();if(!TD.freeT0){TD.freeT0=now;return}
  if(now-TD.freeT0<TD_RULES.pause_s*1000)return;var o=tdOfferDue();if(!o||!unpromptedMayNow("time.offer").ok)return;tdOfferShow(o)}
/* (Time, part 2) Lit like now's line under the real hour's offer (on the screen, not said): Expert today's sunset to the minute
   (sunsetMin, the SolarRule), and the museum's hours (the Day axis's Opening hours): open until its closing time, or closed now and when
   it opens; Fun none (its offer is the play's) */
function tdOfferSub(o){if(o.kind!=="hour")return"";var aud=audienceNow();if(aud==="fun")return"";var d=tdNow(),A=axisOf("day")||{},H=A.hours,out=[];
  if(aud==="expert"){var L0=SUN_RULES.lisbon,m=sunsetMin(d,L0[0],L0[1],tdLisbonOffset(d));if(m!=null)out.push(fmt(TXT("tm_sunset"),hhmm(m)))}
  if(H&&H.open&&H.close){var now=(tdLisbonMin(d)),op=venueOpen(now,H);out.push(op?fmt(TXT("tm_open_until"),H.close):fmt(TXT("tm_closed_now"),H.open))}
  return out.join(" · ")}
/* the minute of the day in Lisbon (0-1439) */
function tdLisbonMin(d){return((d.getUTCHours()+tdLisbonOffset(d))*60+d.getUTCMinutes()+1440)%1440}
function tdOfferShow(o){var Sm=sgMem();(Sm.offered=Sm.offered||{})["tod:"+o.kind]=Date.now();unpromptedAfter("time.offer","shown");tdOfferHide();var line=TXT(o.line),w=document.createElement("div");TD.offer=o;
  w.innerHTML=compHtml("message",{form:"toast",stack:true,text:line,sub:tdOfferSub(o),role:"dialog",hook:"rt-offer td-offer",attrs:' aria-label="'+esc(line)+'" data-tdkind="'+o.kind+'"',
    actions:[{label:TXT("tm_offer_yes"),kind:"main",size:"s",width:"full",attrs:' data-tdo="yes"'}],quiet:[{label:TXT("ws_not_now"),kind:"soft",size:"s",attrs:' data-tdo="no"'}]});
  var d=w.firstChild;ph.appendChild(d);placeStopUi(d);say(line,function(){},function(){});emit("tod.offered",o.kind,o.stop);
  clearTimeout(TD.offerT);TD.offerT=setTimeout(function(){if(TD.offer===o){tdOfferHide();unpromptedAfter("time.offer","ignored")}},UNPROMPTED_PACE.offer.fold_s*1000)}
function tdOfferHide(){ph.querySelectorAll(".td-offer").forEach(function(x){x.remove()});TD.offer=null}
/* Show me: the control opens and the wall goes there (the hour: the Day axis glides to its stop; 1 November: the years to 1755 and the
   earthquake's morning opens); Not now: the pace counts it */
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-tdo]");if(!b)return;e.preventDefault();e.stopPropagation();feedback("tap");var o=TD.offer;clearTimeout(TD.offerT);tdOfferHide();stopSpeech();if(!o)return;
  if(b.dataset.tdo!=="yes"){unpromptedAfter("time.offer","notnow");return}unpromptedAfter("time.offer","taken");if(!ui.tc)tcShow({host:"menu"});
  if(o.kind==="date"){var h=axisHighlights("years").filter(function(x){return x.span&&parseDate(x.span.from).y===stopYear(stopOf("years",o.stop))})[0];if(h)tcHlOpen(h.id);else tcGlide(stopIndex("years",o.stop),"offer");return}
  tdGlide(stopIndex("day",o.stop),"offer")},true);
on("screenChanged",function(){if(TD.offer){tdOfferHide()}TD.freeT0=0});
TD.iv=setInterval(tdOfferTick,1000);

/* ----- the voice registry: the dial and the offers, each audience ----- */
on("voice.lines",function(V){V.auds(function(a){if(a==="fun")V.add("world/time-day","Through time · the yawn at night (Fun)",V.tx("tm_yawn"));var who=" ("+(AUDN[a]||a)+")";[["tm_dial_line","the dial"],["tm_offer_dusk","the offer at dusk"],["tm_offer_night","the offer at night"],["tm_offer_1nov","the offer on 1 November"]].forEach(function(x){
  if(x[0]==="tm_offer_1nov"&&a==="fun")return;V.add("world/time-day","Through time · "+x[1]+who,V.tx(x[0]))})})});

/* ----- Editor: Places › The wall › Time › The day (world/time-control.js draws the axis: each stop's look here, and Offer it at the real
   hour). The looks themselves are Library › 5.2 › Looks by kind › Time of day looks (editor/looks.js, in place) ----- */
var TD_HOURS=[];for(var tdh=6;tdh<=23;tdh++)TD_HOURS.push([("0"+tdh).slice(-2)+":00",("0"+tdh).slice(-2)+":00"]);
function tdAxisRows(a,b){var H=a.hours||{};return row("Opens",psel(b+".hours.open",[["","Not set"]].concat(TD_HOURS)),"The venue's opening hour (Lit like now: the offer's line says when it opens while it is closed). Now: "+(H.open||"not set")+".")+
  row("Closes",psel(b+".hours.close",[["","Not set"]].concat(TD_HOURS)),"The venue's closing hour (the offer's line: open until then). Not set: the line leaves the hours out. Now: "+(H.close||"not set")+".")+
  (D.wall.dateSounds||[]).map(function(x,i){return row(L(x.name)+" ("+x.md.split("-").reverse().join("/")+") · its sound",psel("D.wall.dateSounds."+i+".clip",[["","None"]].concat(D.media.filter(function(r){return r.kind==="sound"}).map(function(r){return["media:"+r.id,r.name]}))),
    "The year's sounds: on this date (Test › Today is in the Lab) a bed over the whole wall under the sections' beds, its loudness the day's, quiet at Calm and under the guide's voice (Library sounds only: CC0 or public domain). Now: "+(mediaRec(x.clip)?mediaRec(x.clip).name:"none")+".")+
    row(L(x.name)+" · its volume",pslider("D.wall.dateSounds."+i+".vol",0,100,5),"Its loudness (%).",true)}).join("")+
  // (80 → 100 % · The map, part 2, S1) the day's beds: at a stop of the dial, a bed over the whole wall (dawn birds; the night watchman)
  (D.wall.daySounds||[]).map(function(x,i){var st=(axisOf("day")||{stops:[]}).stops.filter(function(s){return s.id===x.stop})[0];return row(L(x.name)+" (at "+(st?L(st.name):x.stop)+") · its sound",psel("D.wall.daySounds."+i+".clip",[["","None"]].concat(D.media.filter(function(r){return r.kind==="sound"&&r.role==="bed"}).map(function(r){return["media:"+r.id,r.name]}))),
    "The day's beds: while the dial stands at this stop, a bed over the whole wall under the sections' beds (blended as the looks blend between two stops), its loudness the day's, quiet at Calm and under the guide's voice (Library sounds only: CC0 or public domain)."+((x.now||[]).length?" Now and then, over it: "+x.now.map(function(c){var r=mediaRec(c);return r?r.name.replace(/^Sound · /,""):c}).join(", then ")+" (every 40 to 75 s, a fixed rule).":"")+" Now: "+(mediaRec(x.clip)?mediaRec(x.clip).name:"none")+".")+
    row(L(x.name)+" · its volume",pslider("D.wall.daySounds."+i+".vol",0,100,5),"Its loudness (%).",true)}).join("")+
  row("Offer it at the real hour",pseg(b+".realHour",["offer","off"],["Offer","Off"]),"Lit like now: when the visitor's own hour is dusk or night in Lisbon, the guide offers that look once a visit, at a natural pause (never automatic; the Lab clock in the preview bar, The hour, tries any hour). On 1 November (Test › Today is) Expert is offered the earthquake's morning instead, soberly.")}
function tdStopRows(a,s,sb){var looks=effectNamesOf("time of day"),cur=s.look?dayLookOf(s.look):null;
  return row("Its look",psel(sb+".look",[["","As painted"]].concat(looks)),"The look the wall takes at this stop (Library › 5.2 › Looks by kind › Time of day looks): a grade on the wall's copy and its painted parts, never a darkened camera. Between two stops the looks blend. "+(cur?"Now: "+cur.name+".":"Now: as painted."))+
    // (round Time, part 3, J2) the hour its bells rang: Expert reads it in a show along the day ("Vespers · Dusk")
    row("Its bell",kWords(s.bell,function(l){return'data-path="'+sb+'.bell.'+l+'" aria-label="'+esc("The bell's hour of "+L(s.name)+" ("+langNameEn(l)+")")+'"'},{kind:"optional"}),"The hour as the churches rang it (Prime, Terce, Vespers, Compline): Expert reads it in the top bar while a show along the day passes this stop (A day in 1700). Empty: the stop's name alone.")}
/* (80 → 100 %) a time of day look's knob (Library › 5.2 › Looks by kind) shows on the wall at the stop that picks it, the time control open
   on its dial (tdShowLook, editor/looks.js's demo); the look's frame (tdFrame: the painting's reference colours as that look draws them,
   dayPixel) is part of the phone's signature, so the self-test sees each grade's value change the wall (the canvas is not in the DOM) */
function tdShowLook(id){var A=axisOf("day"),i=A?A.stops.map(function(s){return s.look}).indexOf(id):-1;if(!ui.tc)tcShow({host:"menu"});if(i>=0)tdGlide(i,"editor")}
/* the frame of each look: five of the painting's own colours (the tin white, the cobalt, the ochre, the sky, the river) as the look draws them
   at full strength, with its parts (glows, mist, stars, patch) */
var TD_REF=[[244,240,228],[30,55,130],[190,150,80],[150,180,220],[70,100,150]];
function tdFrame(){return effectNamesOf("time of day").map(function(n){var d=dayLookOf(n[0]);return n[0]+":"+TD_REF.map(function(p){return dayPixel(p,d,1).join(",")}).join("/")+"|"+[d.glows||0,d.mist||0,d.stars?1:0,d.patch?d.patch.media:""].join(",")}).join(";")}
/* (Time, part 2) the venue's hours' rows: their demo the real hour's offer with its line (Lit like now) */
rowDemos(function(key){if(/^D\.wall\.time\.axes\.\d+\.hours\./.test(key))return{wall:true,wait:0,act:function(){if(ui.tc)tcHide();tdOfferShow({kind:"hour",stop:"dusk",line:"tm_offer_dusk"})},ring:".td-offer"}});
/* (round Time, part 3) the year's sounds' rows (13 June, Christmas: its sound, its volume): their demo the phone on the wall on that date
   (Test › Today is), the date's bed playing over the wall (its caption with the captions on); the date's loudness (its volume and its
   record's own gain, world/sound-walk.js) is part of the phone's signature, so the self-test hears a change of sound or volume */
rowDemos(function(key){var m=/^D\.wall\.dateSounds\.(\d+)\./.exec(key);if(m)return{wall:true,wait:0,act:function(){var x=(D.wall.dateSounds||[])[+m[1]];if(!x)return;if(ui.tc)tcHide();
  LAB.gdToday=gdTodayISO().slice(0,5)+x.md;goScreen("main",{stop:"closed"});renderPhone(false);if(typeof swTick==="function")swTick()},ring:".sw-cap|.mainc"}});
/* (S1) the day's beds' rows (its sound, its volume): their demo the wall at that stop of the dial (the time control open on it), the bed
   playing with its caption; its loudness (volume and record gain) in the phone's signature, so the self-test hears a change */
rowDemos(function(key){var m=/^D\.wall\.daySounds\.(\d+)\./.exec(key);if(m)return{wall:true,wait:0,act:function(){var x=(D.wall.daySounds||[])[+m[1]];if(!x)return;goScreen("main",{stop:"closed"});renderPhone(false);if(!ui.tc)tcShow({host:"menu"});
  tdGlide(stopIndex("day",x.stop),"editor");if(typeof swTick==="function")swTick()},ring:".sw-cap|.mainc"}});
on("modelSig.sig",function(h){return sigWant(/D\.wall\.daySounds\./)?h+"#daybeds:"+JSON.stringify((D.wall.daySounds||[]).map(function(x){return[x.stop,x.clip&&typeof swRecGain==="function"?Math.round(Math.max(0,Math.min(100,+x.vol||0))*swRecGain(x.clip)):0]})):h});
on("modelSig.sig",function(h){return sigWant(/D\.wall\.dateSounds\./)?h+"#dates:"+JSON.stringify((D.wall.dateSounds||[]).map(function(x){return[x.md,x.clip&&typeof swRecGain==="function"?Math.round(Math.max(0,Math.min(100,+x.vol||0))*swRecGain(x.clip)):0]})):h});
on("modelSig.sig",function(h){return sigWant(/D\.effects\.looks|D\.wall\.time\.axes\.\d+\.stops\.\d+\.look/)?h+"#tod:"+tdFrame():h});
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("time.offer",{cls:"offer",kind:"ambient",priority:20,pace:"offer",el:".td-offer",name:"A time of day or date offer (dusk, 1 November)",node:"6.4",unity:"TimeOfferRule"});
