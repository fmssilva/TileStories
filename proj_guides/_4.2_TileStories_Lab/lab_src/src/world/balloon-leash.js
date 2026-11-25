/* The tour balloon's leash and spring (round P9.0, call 106 b; study _4.3 §4 A2): pure, Node-testable, no page. The balloon has its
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
