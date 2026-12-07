/* Guiding to the place (round WC-L2; plan domains/world-container §3 «Guiar na borda», D3/D5/D8; AT-24/27/34..43, the OT5 board's look):
   the one mechanism for a place off the screen, for every client: the open panel (On tap, the tablet), the tour's balloon (its leash
   and the look-away states below) and the pointers to places off the screen (world/pointing.js, drawn with the same chevron).
   - In view: the place on the screen;
   - Edge: off the screen, under Squeezed from (2 m on the wall from its anchor): the panel rests at the edge the line leaves by, a soft
     chevron blinking there (AT-27);
   - Squeeze: from 2 m to Bursts at (4 m): the panel pressed against that edge, squeezed across it 1 -> 0.7 with the distance (AT-34), the
     chevron and the edge glow lit where the line leaves (AT-42, never at the panel's middle): the glow fixed (Premium), blinking with
     the chevron (Playful, AT-39);
   - Burst: 4 m or more, or the look gone (Away, Lost): the panel goes, the small panel at that edge (photo clipped round, the name never
     clipped, a gold ring), the 26 pt chevron blinking (1.2 s) in both looks, the edge glow lit and fixed (AT-41); a tap on it opens the
     place's card at Half (WP-71);
   - Rest: the phone lowered (Lowered): nothing guides.
   The edge: the first crossing of the line from the screen's middle to the place with the screen's rectangle (four edges). The distances:
   1.2.11 › Guiding to the place (worldGuide(), world/world.js). The drawing: the App tab's Edge indicator (components/nav.js, 1.2.4).
   The pure part (the states, the leash, the look-away) runs in Node too (tests/test12o.js, tests/test16m.js).
   Unity: EdgeGuideRule (Wall/Runtime/Rules/World), LookAwayRule, BalloonLeashRule; EdgeIndicatorView (Services/Runtime/Ui/Components/Edge). */

/* ----- Look-away and return (round P9.0, call 106 c; study _4.3 §4 F1). Five states:
   - In view: the place inside the screen's dead zone; the balloon by the place, Azu on the ledge, the tour plays.
   - Edging: the place out of the dead zone, within the leash; the balloon slides on its spring, the string stretching.
   - Away: past the leash, or the place off the screen for the grace (1 s) or more; the string lets go, a Bead docks at the screen's
     edge with an arrow, Azu leans there; a voice-only step goes on, a step that needs the wall waits at its sentence's end and asks.
   - Lowered: the phone tilted below the Lowered tilt (45 degrees under the horizon) for 1.5 s or more, or a tap on Rest; the rest view.
   - Lost: tracking lost while still pointing; as Away, relocalising waits.
   Return: from Away or Lost only once the place is back inside the dead zone (the string ties again, the step resumes from its
   sentence), so a place at the leash's edge never flickers between the two.
   A step needs the wall when its stage is On the wall or more (Out of, Through, Around): derived from the stage, never a switch.
   Unity: LookAwayRule (plain C#, EditMode-tested), fed by a MonoBehaviour: the place's screen point from the AR camera, the tilt from
   the Input System's GravitySensor, the AR session's tracking state. */
var LOOK_STATES=["in_view","edging","away","lowered","lost"];
/* how long the phone stays lowered before the rest view (s): a glance down is not a rest */
var LOWER_HOLD_S=1.5;
/* one frame of the rule. prev {state, off (s the place has been off the screen), low (s the phone has been lowered)}; inp {dt, dead
   (the place in the dead zone), leash (the look within the leash), onScreen, tracking, tilt (degrees under the horizon), rest (the Rest
   button held)}; cfg {grace (s), tilt (degrees)}. Returns the next {state, off, low} */
function lookAwayStep(prev,inp,cfg){prev=prev||{state:"in_view",off:0,low:0};var dt=inp.dt||0,off=inp.onScreen?0:(prev.off||0)+dt,low=inp.tilt>=cfg.tilt?(prev.low||0)+dt:0,st;
  if(inp.rest||low>=LOWER_HOLD_S)st="lowered";
  else if(inp.tracking===false)st="lost";
  else if(!inp.leash||off>=cfg.grace)st="away";
  else if((prev.state==="away"||prev.state==="lost"||prev.state==="lowered")&&!(inp.dead&&inp.onScreen))st=prev.state==="lowered"?"edging":prev.state==="lost"?"lost":"away";
  else st=inp.dead?"in_view":"edging";
  return{state:st,off:off,low:low}}
/* the stages that need the wall in view (the stage ladder's first four, world/tour-stage.js) */
function stageNeedsWall(stage){return stage==="around"||stage==="through"||stage==="out"||stage==="wall"}
/* whether the step waits at its sentence's end: the wall is out of sight and the step needs it */
function lookAwayWaits(state,stage){return(state==="away"||state==="lost")&&stageNeedsWall(stage)}
/* the string holds (the balloon tied to its place) */
function lookAwayTied(state){return state==="in_view"||state==="edging"}

/* ----- The tour balloon's leash and spring (round P9.0, call 106 b; study _4.3 §4 A2): pure, Node-testable, no page. The balloon has its
   position on the wall and its size on the screen. While its place stays inside the screen's dead zone (the middle 60 %) the balloon
   rests beside the place; once the place leaves it, the balloon's anchor slides along the wall's plane toward the wall point under the
   screen's centre, clamped to a circle of the leash's radius around its rest point, on a critically damped spring (no wobble; Fun one
   soft overshoot). Past the leash the string lets go (world/look-away.js decides when). The leash is metres on the wall; its default
   is the length that equals about 25 degrees of turn from the wall's standing spot, and the Editor shows both ("1.2 m ≈ 25°").
   The string from the place to the balloon sags when slack and thins as it stretches.
   Unity: BalloonLeashRule (plain C#, EditMode-tested): the ray-wall hit of the screen's centre, clamped, then the spring's closed form
   (Vector3.SmoothDamp's critically damped case); the string a LineRenderer of 8 points with its width curve. */

/* the leash's default angle of turn from the standing spot (degrees) */
var LEASH_DEG=25;
/* the leash (m) that equals a turn of deg degrees for a visitor standing standM metres from the wall, to a tenth */
function leashFromAngle(standM,deg){return standM>0?Math.round(standM*Math.tan(deg*Math.PI/180)*10)/10:0}
/* the turn (whole degrees) a leash of leashM metres equals from standM metres */
function leashAngle(standM,leashM){return standM>0?Math.round(Math.atan(Math.max(0,leashM)/standM)*180/Math.PI):0}
/* a screen point (px) inside the dead zone: the middle share dead (0..1) of the screen each way */
function inDeadZone(x,y,W,H,dead){var mx=W*(1-dead)/2,my=H*(1-dead)/2;return x>=mx&&x<=W-mx&&y>=my&&y<=H-my}
/* where the balloon's anchor goes on the wall's plane (units of the plane): home its rest point beside the place, place the place's
   point, look the wall point under the screen's centre, leash the radius (plane units), dead whether the place is in the dead zone.
   Returns {x, y, reach: how far the look is from the place as a share of the leash, past: the look past the leash} */
function leashTarget(home,place,look,leash,dead){var dx=look.x-place.x,dy=look.y-place.y,d=Math.hypot(dx,dy),reach=leash>0?d/leash:Infinity;
  if(dead||!look)return{x:home.x,y:home.y,reach:reach,past:reach>1};
  // from the rest point toward the look, never farther than the leash from the rest point
  var tx=look.x-home.x,ty=look.y-home.y,t=Math.hypot(tx,ty),k=t>leash&&t>0?leash/t:1;
  return{x:home.x+tx*k,y:home.y+ty*k,reach:reach,past:reach>1}}
/* the spring's natural frequency for a settle time (s) and a damping ratio: critically damped (zeta 1) is within 2 % at settle; an
   underdamped one (Fun) settles in about 4 / (zeta * omega) */
function springOmega(settle,zeta){return zeta>=1?6/settle:4/(zeta*settle)}
/* one axis of the spring after dt seconds, its closed form (no integration error): x the position, v its speed, to the target.
   zeta 1: critically damped, it never passes its target from rest; zeta < 1: it passes once, softly. Returns {x, v} */
function springAxis(x,v,to,dt,settle,zeta){var w=springOmega(settle,zeta),c1=x-to;
  if(zeta>=1){var c2=v+w*c1,e=Math.exp(-w*dt);return{x:to+(c1+c2*dt)*e,v:(c2-w*(c1+c2*dt))*e}}
  var wd=w*Math.sqrt(1-zeta*zeta),a=zeta*w,c3=(v+a*c1)/wd,e2=Math.exp(-a*dt),co=Math.cos(wd*dt),si=Math.sin(wd*dt);
  return{x:to+e2*(c1*co+c3*si),v:e2*((c3*wd-a*c1)*co-(c1*wd+a*c3)*si)}}
/* the balloon's anchor one frame on: s {x, y, vx, vy}, the target {x, y} */
function springStep(s,to,dt,settle,zeta){var ax=springAxis(s.x,s.vx||0,to.x,dt,settle,zeta),ay=springAxis(s.y,s.vy||0,to.y,dt,settle,zeta);return{x:ax.x,y:ay.x,vx:ax.v,vy:ay.v}}
/* the string from the place (a) to the balloon (b), screen px: 8 points on a sag curve and its width. stretch 0..1 (the balloon's
   distance from its rest point as a share of the leash): slack it sags, stretched it runs straight and thins to under half its width */
function stringShape(a,b,stretch,width){var k=Math.max(0,Math.min(1,stretch||0)),dx=b.x-a.x,dy=b.y-a.y,d=Math.hypot(dx,dy),sag=(0.16*d+4)*(1-k),pts=[];
  for(var i=0;i<8;i++){var t=i/7,s=4*t*(1-t);pts.push({x:a.x+dx*t,y:a.y+dy*t+sag*s})}
  return{pts:pts,width:width*(1-0.55*k),sag:sag}}

/* ----- The edge rule (EdgeGuideRule): the stage, the edge, the lights ----- */
var EDGE_STAGES=["in_view","edge","squeeze","burst","rest"];
/* the panel's share across its edge at the full squeeze, the chevron (pt), the blink's period (s), its lowest light (a soft fade, never
   off) and the Edge stage's chevron (half the light) */
var EDGE_RULE={squeeze_min:0.7,chevron_pt:26,blink_s:1.2,blink_low:0.25,edge_chevron:0.5};
/* how far a screen point is off the screen's rectangle (pt; 0 on it) */
function edgeOffPt(p,W,H){var dx=p.x<0?-p.x:p.x>W?p.x-W:0,dy=p.y<0?-p.y:p.y>H?p.y-H:0;return Math.sqrt(dx*dx+dy*dy)}
/* the same on the wall (m), the wall's pt per cm there; a point behind the phone is past every distance */
function edgeOffM(p,W,H,ptPerCm){return p.behind?Infinity:ptPerCm>0?edgeOffPt(p,W,H)/ptPerCm/100:0}
/* the stage at offM metres off the screen between Squeezed from and Bursts at, the look-away state (null: no look rule runs), and how
   far into it (0..1) */
function edgeStage(offM,sq,bu,look){if(look==="lowered")return{stage:"rest",t:0};if(offM<=0)return{stage:"in_view",t:0};
  if(look==="away"||look==="lost")return{stage:"burst",t:1};if(offM<sq)return{stage:"edge",t:sq>0?offM/sq:1};
  if(offM<bu)return{stage:"squeeze",t:(offM-sq)/Math.max(1e-9,bu-sq)};return{stage:"burst",t:1}}
/* where the line from `from` (on the screen) to `to` first leaves the screen's rectangle: the side (l, r, t, b) and the point; side ""
   when `to` is on the screen */
function edgeExit(from,to,W,H){if(to.x>=0&&to.x<=W&&to.y>=0&&to.y<=H)return{side:"",x:to.x,y:to.y};var dx=to.x-from.x,dy=to.y-from.y,t=Infinity,side="";
  function hit(tt,s){if(tt>=0&&tt<t){t=tt;side=s}}
  if(dx<0)hit(-from.x/dx,"l");if(dx>0)hit((W-from.x)/dx,"r");if(dy<0)hit(-from.y/dy,"t");if(dy>0)hit((H-from.y)/dy,"b");
  if(!side)return{side:"",x:to.x,y:to.y};return{side:side,x:Math.max(0,Math.min(W,from.x+dx*t)),y:Math.max(0,Math.min(H,from.y+dy*t))}}
/* one frame: the place seen at `place` on a W x H screen, the wall's pt per cm there, the levels' pair {squeeze_m, burst_m}, the look.
   Returns {stage, t, offM, side, x, y} */
function edgeGuideOf(place,W,H,ptPerCm,guide,look){var off=edgeOffM(place,W,H,ptPerCm),s=edgeStage(off,guide.squeeze_m,guide.burst_m,look),
    e=s.stage==="in_view"||s.stage==="rest"?{side:"",x:place.x,y:place.y}:edgeExit({x:W/2,y:H/2},place,W,H);
  return{stage:s.stage,t:s.t,offM:off,side:e.side,x:e.x,y:e.y}}
/* the panel's share across the edge it is pressed against (1 until the squeeze, squeeze_min at Bursts at) */
function edgeSquash(g){return!g||g.stage!=="squeeze"?1:1-(1-EDGE_RULE.squeeze_min)*Math.max(0,Math.min(1,g.t))}
/* the blink's light at timeS (blink_low..1, one period blink_s; lit at 0) */
function edgeBlink(ts){var R=EDGE_RULE;return R.blink_low+(1-R.blink_low)*(0.5+0.5*Math.cos(2*Math.PI*ts/R.blink_s))}
/* the chevron's light: soft and blinking at the Edge, blinking from the squeeze on; none in view or at rest */
function edgeChevronAlpha(stage,ts){return stage==="edge"?EDGE_RULE.edge_chevron*edgeBlink(ts):stage==="squeeze"||stage==="burst"?edgeBlink(ts):0}
/* the edge glow's light (a share of the look's --ts-glow-edge-peak / -mid): from the squeeze, fixed on glass (Premium), blinking with
   the chevron without (Playful); at the burst fixed in both */
function edgeGlowAlpha(stage,glass,ts){return stage==="burst"?1:stage==="squeeze"?(glass?1:edgeBlink(ts)):0}
/* the chevron's direction (degrees, 0 = pointing right, clockwise on the screen: 90 down) */
function edgeChevronDeg(side){return side==="l"?180:side==="t"?270:side==="b"?90:0}

/* ----- The page: each client's frame (world/on-tap.js, world/card-wall.js call edgeGuideApply after placing their panel) ----- */
/* the guide of a client's place now: its anchor seen on the screen, the wall's px per cm (the camera's scale), 1.2.11's pair */
function edgeGuideNow(id,look){var p=placeById(id);if(!p)return null;var A=worldToScreen(p.pos.x,p.pos.y),g=camGeom();
  return edgeGuideOf(A,ph.offsetWidth,ph.offsetHeight,modelWallCm()*g.dw/D.wall.plane.w,worldGuide(),look||null)}
/* a client's indicator layer (one per client: "tap" On tap, "cw" the tablet) over the screen */
function edgeLayer(key){var el=ph.querySelector('.eg-layer[data-eg="'+key+'"]');if(!el){el=document.createElement("div");el.className="eg-layer";el.dataset.eg=key;ph.appendChild(el)}return el}
function edgeGuideClear(key){var el=ph.querySelector('.eg-layer[data-eg="'+key+'"]');if(el)el.remove();if(ui.edge)delete ui.edge[key]}
/* the panel pressed against its edge: squeezed across it by k about that edge and slid toward that edge, its near side landing the
   chevron's room from the screen's edge (the room it leaves free: the chevron and its gap); pull 0..1 how far it has slid from where
   its client put it (the tablet's own spot is inside the band, On tap's is on the wall: both end pressed, D5) */
var EDGE_ROOM=EDGE_RULE.chevron_pt+12;
/* the metres off the screen over which the panel slides to its edge (then pressed, Edge stage) */
var EDGE_PULL_M=0.5;
function edgePress(el,side,k,bd,pull){var hz=side==="l"||side==="r",r0=phRect(el);el.style.scale=k<1?(hz?k.toFixed(3)+" 1":"1 "+k.toFixed(3)):"";var r1=phRect(el),W=ph.offsetWidth,
    // the side against the edge stays where it was, then off the chevron's room
    dx=side==="l"?r0.l+(EDGE_ROOM-r0.l)*pull-r1.l:side==="r"?r0.l+r0.w+(W-EDGE_ROOM-r0.l-r0.w)*pull-(r1.l+r1.w):0,
    dy=side==="t"?r0.t+(bd.y0+EDGE_ROOM-r0.t)*pull-r1.t:side==="b"?r0.t+r0.h+(bd.y1-EDGE_ROOM-r0.t-r0.h)*pull-(r1.t+r1.h):0;
  if(!dx&&!dy)return;el.style.translate=dx.toFixed(1)+"px "+dy.toFixed(1)+"px";
  // a panel on the wall's turned plane: its px are not the screen's; one correction by what was seen
  var r2=phRect(el),ex=side==="l"?r1.l+dx-r2.l:side==="r"?r1.l+r1.w+dx-(r2.l+r2.w):0,ey=side==="t"?r1.t+dy-r2.t:side==="b"?r1.t+r1.h+dy-(r2.t+r2.h):0;
  if(Math.abs(ex)>0.5||Math.abs(ey)>0.5)el.style.translate=(dx+ex).toFixed(1)+"px "+(dy+ey).toFixed(1)+"px"}
/* one frame of the guide for a client: key its layer (and its line layer's), id its place, el its panel, look the look-away state.
   The panel squeezed (Squeeze), gone with its line (Burst: the small panel instead); the Edge indicator drawn where the line leaves */
function edgeGuideApply(key,id,el,look){var g=edgeGuideNow(id,look),lay=edgeLayer(key),W=ph.offsetWidth,bd=worldBand(),burst=!!g&&g.stage==="burst";
  if(el){el.style.scale="";el.style.translate="";el.classList.toggle("eg-gone",burst)}
  var ln=ph.querySelector('.wp-lines[data-wl="'+key+'"]');if(ln)ln.classList.toggle("eg-gone",burst);
  ui.edge=ui.edge||{};ui.edge[key]=g&&{stage:g.stage,t:g.t,off_m:g.offM,side:g.side,id:id};
  if(!g||!g.side||g.stage==="in_view"||g.stage==="rest"){lay.innerHTML="";return g}
  if(el&&g.stage!=="burst")edgePress(el,g.side,edgeSquash(g),bd,g.stage==="squeeze"?1:Math.min(1,g.offM/EDGE_PULL_M));
  // the chevron at the line's exit, inside the band's height (clear of the search and the bar), a chevron's room from the corners
  var m=EDGE_ROOM+EDGE_RULE.chevron_pt,hz=g.side==="l"||g.side==="r",c=EDGE_RULE.chevron_pt/2+3,
    cx=g.side==="l"?c:g.side==="r"?W-c:Math.max(m,Math.min(W-m,g.x)),cy=g.side==="t"?bd.y0+c:g.side==="b"?bd.y1-c:Math.max(bd.y0+m,Math.min(bd.y1-m,g.y)),
    p=placeById(id);
  lay.innerHTML=compHtml("edge",{stage:g.stage,side:g.side,cx:cx,cy:cy,name:burst?L(p.name):"",photo:burst&&typeof tapPictureCover==="function"?tapPictureCover(p,52,52):"",
    label:burst?nameIn(L(T("Open the card of {0}","Abrir o cartão de {0}")),"{0}",L(p.name)):"",attrs:burst?' data-egopen="'+key+'"':""});
  return g}
/* WP-71: a tap on the small panel opens its place's card at Half (the panel stays closed: the card is the place's whole story) */
function edgeOpenCard(key){if(key==="tap"&&ui.tap)tapAct("card");else if(key==="cw"&&ui.cw){var pt=ui.cw.point;cwOff();doAction("card",pt||null,"the small panel")}
  edgeGuideClear(key);if(ui.view==="main"&&(ui.stop==="closed"||ui.stop==="peek"))sheetTo("half");renderPhone(false)}
if(typeof ph!=="undefined"){
  /* D3: a place the edge guide already shows (an open panel's, off the screen) has no second pointer (world/pointing.js) */
  on("pointers.list",function(v){var E=ui.edge||{},ids=Object.keys(E).filter(function(k){return E[k]&&E[k].side}).map(function(k){return E[k].id});return ids.length?v.filter(function(o){return ids.indexOf(o.p.id)<0}):v});
  ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-egopen]");if(!b)return;e.stopPropagation();e.preventDefault();feedback("tap");edgeOpenCard(b.dataset.egopen)},true);
  /* Ask Azu's scenes (the prints and the developer's own presses): On tap and the tablet with the Ribeira Palace off the screen to the
     left at 2 m, 3 m and 4 m on the wall, the camera turned (panned) until the rule reads that distance */
  [["ontap","On tap",function(){cwOff();appTapDemo(0);ui.tap.enter=false;tapPaint()}],["cw","the tablet",function(){if(ui.tap)tapClose(true);cwDemo();cwShow()}]].forEach(function(c){
    [2,3,4.5].forEach(function(m){AGSCENES.push({id:"wcl2_"+c[0]+"_"+String(m).replace(".","_"),where:"wall",label:"WC-L2 · Guiding to the place: "+c[1]+", its place "+m+" m off the screen",
      q:T("nothing: opens "+c[1]+" on the Ribeira Palace, then turns the phone until its place is "+m+" m off the screen","nada: abre "+(c[0]==="cw"?"o tablet":"o On tap")+" no Paço da Ribeira e roda o telemóvel até o sítio ficar "+m+" m fora do ecrã"),
      expect:T(m<4?"The panel pressed against the left edge"+(m>2?", squeezed":"")+"; the gold chevron and the glow where its line leaves the screen.":"The panel goes: the small panel at the left edge (photo, name, a gold ring), the chevron blinking; a tap opens the card at Half.",
        m<4?"O painel encostado à borda esquerda"+(m>2?", espremido":"")+"; o chevron dourado e o brilho onde a linha sai do ecrã.":"O painel sai: o painel pequeno na borda esquerda (foto, nome, aro dourado), o chevron a piscar; um toque abre o cartão a meio."),
      setup:function(){if(G.on)stopTour();if(typeof wtEnd==="function")wtEnd();if(LAB.wall!=="lisbon")setWall("lisbon");ui.camZoom=1;ui.camX=0.5;ui.camY=0.5;camTurn(0,0,0);goScreen("main",{stop:"closed"});renderAll(false);c[2]()},
      act:function(){var key=c[0]==="cw"?"cw":"tap",id=key==="cw"?ui.cw&&ui.cw.place:ui.tap&&ui.tap.id;if(!id)return Promise.resolve([false,"nothing open",{}]);var y=edgeTurnFor(id,m);
        return gsWait(400).then(function(){var g=ui.edge&&ui.edge[key],want=m>=4?"burst":m>2?"squeeze":"edge";
          return[!!g&&g.stage===want&&g.side==="l","stage "+(g&&g.stage)+" at "+(g&&g.off_m.toFixed(2))+" m by the "+(g&&g.side)+" edge (pan "+y.toFixed(2)+")",g]})}})})});
}
/* the camera's pan (the phone turned right: the Lab's turn, as a pointer's tap turns it, world/pointing.js) that puts a place offM metres
   off the screen to the left (bisection on the rule's own reading); past the wall's picture the camera shows what lies beside the wall.
   Repaints; returns the pan */
function edgeTurnFor(id,offM){var lo=ui.camX,hi=lo+40,at=function(x){ui.camX=x;var g=edgeGuideNow(id);return g?g.offM:0};
  for(var i=0;i<40;i++){var mid=(lo+hi)/2;if(at(mid)<offM)lo=mid;else hi=mid}ui.camX=hi;emit("phone.moved");camPaint();renderPhone(false);return hi}
