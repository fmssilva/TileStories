/* Fun's "under the river" (round The developer's notes, calls 225-226): pointing the phone down below the painting's river line, the
   water opens: fish, a boat's keel from below and a diver with her bubbles, over the river's own part (its box), the painting dimmed
   under a green-blue veil. Fun only (Expert never: a fixed rule, a playful surprise). Calm and Reduce Motion: the same picture, still
   (the "ambient loop" kind: no swimming, no bubbles). A $0 draft drawn in code (no picture, no fetch).
   - When: the phone points down past the river's line (three quarters down its screen, on the wall, lies below the line) (the top of the river part's box) for half a second; it fades in, and out
     when the view comes back up. Places › 3.1 The wall › On the wall › Under the river (Fun): On · Off.
   Unity: an UnderRiverLayer (sprites under a URP mask on the river's region of the wall), revealed when the tracked camera pitches down
   past the river's line (the gaze ray's hit below it), its loops in an Animator, Calm and Reduce Motion its still pose. */
D.wall.underRiver="on";
/* the fixed rules: the share of the river band the veil fills, the fade (s), the wait before it opens (s) */
var UR_RULES={fade_s:0.6,wait_s:0.5,veil:0.55,gaze:0.75,deeper:1.2};
/* the draft's art (drawn, not styling): the water, the fish, the keel, the diver */
var UR_ART={deep:[16,64,84],teal:[40,128,140],fish:[244,164,64],fish2:[236,104,92],fin:[255,214,140],keel:[70,46,30],keel2:[110,74,44],suit:[32,40,58],mask:[150,214,232],tank:[220,196,60],bubble:[220,240,248]};
ui.ur={on:false,since:0,k:0,last:0};
/* the river's part: the first part with the role river on the wall's places */
function urRiver(){var r=null;D.wall.pois.forEach(function(p){((p.world&&p.world.parts)||[]).forEach(function(x){if(!r&&x.role==="river"&&x.box)r=x})});return r}
function urAllowed(){return D.wall.underRiver==="on"&&audienceNow()==="fun"&&LAB.wall==="lisbon"&&ui.view==="main"}
/* is the phone pointed down below the river's line: the point three quarters down the screen lies past the line (the camera looking at
   the wall's foot and tilted down, or close on the river) */
function urBelow(){var R=urRiver();if(!R)return false;var c=worldFromScreen(ph.offsetWidth/2,ph.offsetHeight*UR_RULES.gaze);return c.y>=R.box.y0}
on("world.drawOver",function(e,now){var R=urRiver(),U=ui.ur;if(!R||!urAllowed()){U.on=false;U.k=0;U.since=0;U.last=0;return}var below=urBelow(),dt=U.last?Math.min(0.1,now-U.last):0;U.last=now;
  if(below&&!U.since)U.since=now;if(!below)U.since=0;var want=below&&now-U.since>=UR_RULES.wait_s;if(want&&!U.on)emit("ur.open");U.on=want;
  // the fade toward open or shut (the same fade under Calm and Reduce Motion: it is a reveal, not a loop)
  U.k=Math.max(0,Math.min(1,U.k+(want?1:-1)*dt/UR_RULES.fade_s));if(below||U.k>0&&U.k<1)WORLD.busy=true;if(U.k<=0)return;urDraw(e.ctx,R.box,U.k,motionOf("ambient loop")==="play"?now:0)});
/* the drawing, in the wall's units, clipped to the river's box and the water under it (deeper: its height again, past the painting's foot) (t: the clock; 0 = the still pose) */
function urDraw(x,B0,a,t){var B={x0:B0.x0,x1:B0.x1,y0:B0.y0,y1:B0.y1+(B0.y1-B0.y0)*UR_RULES.deeper},w=B.x1-B.x0,h=B.y1-B.y0,top=B.y0+h*0.12,C=c32;if(t)WORLD.busy=true;x.save();x.globalAlpha=a;x.beginPath();x.rect(B.x0,top,w,B.y1-top);x.clip();
  var g=x.createLinearGradient(0,top,0,B.y1);g.addColorStop(0,C(UR_ART.teal,UR_RULES.veil*0.6));g.addColorStop(1,C(UR_ART.deep,UR_RULES.veil+0.25));x.fillStyle=g;x.fillRect(B.x0,top,w,B.y1-top);
  // light rays from the surface
  for(var i=0;i<5;i++){var rx=B.x0+w*(0.12+i*0.2)+(t?Math.sin(t*0.4+i)*6:0);x.fillStyle=C(UR_ART.bubble,0.08);x.beginPath();x.moveTo(rx-6,top);x.lineTo(rx+6,top);x.lineTo(rx+22,B.y1);x.lineTo(rx-2,B.y1);x.closePath();x.fill()}
  // the keel: a boat seen from below, near the quay
  var kx=B.x0+w*0.56,ky=top+2;x.fillStyle=C(UR_ART.keel,0.95);x.beginPath();x.moveTo(kx-34,ky);x.quadraticCurveTo(kx,ky+18,kx+34,ky);x.closePath();x.fill();x.strokeStyle=C(UR_ART.keel2,1);x.lineWidth=1.2;x.beginPath();x.moveTo(kx-30,ky+3);x.quadraticCurveTo(kx,ky+14,kx+30,ky+3);x.stroke();
  // three fish
  [[0.18,0.55,1,UR_ART.fish],[0.36,0.78,-1,UR_ART.fish2],[0.8,0.62,1,UR_ART.fish]].forEach(function(f,i){var sp=t?((t*0.04*(1+i*0.3)+i*0.3)%1):0,fx=B.x0+w*((f[0]+f[2]*sp*0.5+1)%1),fy=top+(B.y1-top)*f[1]+(t?Math.sin(t*1.5+i)*2:0);urFish(x,fx,fy,f[2],f[3],t?Math.sin(t*8+i):0)});
  // the diver, her bubbles rising
  var dx=B.x0+w*0.27+(t?Math.sin(t*0.3)*10:0),dy=top+(B.y1-top)*0.6;urDiver(x,dx,dy,t);
  for(var b=0;b<4;b++){var q=t?((t*0.35+b*0.25)%1):b*0.22,by=dy-6-q*(dy-top-6);x.strokeStyle=C(UR_ART.bubble,0.8*(1-q*0.6));x.lineWidth=0.8;x.beginPath();x.arc(dx+4+Math.sin(q*9)*2,by,1.2+b*0.4,0,7);x.stroke()}
  x.restore()}
function urFish(x,fx,fy,dir,col,wig){x.save();x.translate(fx,fy);x.scale(dir,1);x.fillStyle=c32(col,1);x.beginPath();x.ellipse(0,0,7,3.6,0,0,7);x.fill();x.beginPath();x.moveTo(-6,0);x.lineTo(-11,-3.5+wig);x.lineTo(-11,3.5+wig);x.closePath();x.fill();
  x.fillStyle=c32(UR_ART.fin,1);x.beginPath();x.arc(4,-0.8,0.9,0,7);x.fill();x.restore()}
function urDiver(x,dx,dy,t){var kick=t?Math.sin(t*3)*3:0;x.save();x.translate(dx,dy);x.rotate(-0.25);x.fillStyle=c32(UR_ART.suit,1);x.beginPath();x.ellipse(-10,0,11,3.6,0,0,7);x.fill();
  x.fillStyle=c32(UR_ART.tank,1);x.fillRect(-14,-6,10,3);x.fillStyle=c32(UR_ART.suit,1);x.beginPath();x.arc(3,-0.5,3.4,0,7);x.fill();x.fillStyle=c32(UR_ART.mask,1);x.fillRect(3,-2,3,2.4);
  x.strokeStyle=c32(UR_ART.suit,1);x.lineWidth=1.6;x.beginPath();x.moveTo(-20,0);x.lineTo(-27,-2+kick);x.moveTo(-20,1);x.lineTo(-27,3-kick);x.stroke();x.restore()}

/* ----- the Editor: Places › 3.1 The wall › On the wall › Under the river (Fun) ----- */
edPart("wall:underriver",function(){return row("Under the river (Fun)",pseg("D.wall.underRiver",["on","off"],["On","Off"]),"Fun only: pointing the phone down past the painting's river line opens the water (fish, a boat's keel from below, a diver), a code-drawn draft over the river's part. Calm and Reduce Motion: the same picture, still. Unity: an UnderRiverLayer under the river's region, shown by the camera's pitch.")});
function urDemo(){if(G.on)stopTour();if(LAB.wall!=="lisbon")setWall("lisbon");P.profile.audience="fun";emit("profileChanged","audience");if(ui.view!=="main"){goScreen("main",{stop:"closed"});renderPhone(false)}
  var R=urRiver();if(R){mainLookAt((R.box.x0+R.box.x1)/2/D.wall.plane.w,1);camTurn(0,-40,0)}worldKick()}
rowDemos(function(key){if(key==="D.wall.underRiver")return{wall:true,wait:1600,act:function(){urDemo()},ring:"#world"}});
