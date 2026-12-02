/* The camera (merge P4.2, call 53 c; from the frozen World Lab's 12_device.js camMatrix, camProject, unproject, wireNav): the phone's
   pose in front of the wall. B's pan and zoom (world/wall.js camGeom: ui.camX, ui.camY, ui.camZoom, the picture as a frontal phone sees
   it) stay the flat frame; W's three angles turn that frame in 3D about the screen's centre, as the phone turns: yaw (walking to the
   side), pitch (looking from above or below), roll (tilting the phone), in degrees. One projection, the CSS transform's own (a
   perspective of 0.85 of the screen's long side, W's dev.P), so the picture, the world canvas and every part placed on the wall agree:
   camProject(x, y, z) a flat screen point (px) lifted z px off the wall onto the screen, camUnproject its inverse on the wall's plane
   (a tap from the side hits its place). A part lifted off the wall (an On-tap look's depth) moves apart from the wall as the phone turns
   (camLift: the parallax, zero from the front), joined to its marker by the needle. Unity: the AR camera's projection (Tracking/),
   nothing to write; the Lab's Alt+drag, Shift+wheel and the preview bar's Side view stand in for walking round the wall. */
ui.camYaw=0;ui.camPitch=0;ui.camRoll=0;
/* the pose is frontal (no angle): the flat frame is the screen */
function camFlat(){return Math.abs(ui.camYaw)<0.01&&Math.abs(ui.camPitch)<0.01&&Math.abs(ui.camRoll)<0.01}
/* the perspective's distance (px): 0.85 of the screen's long side */
function camFocal(){return Math.max(ph.offsetWidth,ph.offsetHeight)*0.85}
/* the rotation, as the CSS transform composes it (rotateZ(-roll) rotateX(pitch) rotateY(yaw)) */
function camMatrix(){return new DOMMatrix().rotate(0,0,-ui.camRoll).rotate(ui.camPitch,0,0).rotate(0,ui.camYaw,0)}
/* a flat screen point (px), z px off the wall towards the phone, on the screen (px); behind: the point is behind the phone */
function camProject(x,y,z){var W=ph.offsetWidth,H=ph.offsetHeight,F=camFocal(),v=camMatrix().transformPoint(new DOMPoint(x-W/2,y-H/2,z||0)),d=F-v.z;
  if(d<1)return{x:-1e4,y:-1e4,behind:true};var f=F/d;return{x:W/2+v.x*f,y:H/2+v.y*f}}
/* a screen point (px) back on the wall's plane: the flat screen point under it */
function camUnproject(px,py){var W=ph.offsetWidth,H=ph.offsetHeight,F=camFocal(),M=camMatrix(),a=M.transformPoint(new DOMPoint(1,0,0)),b=M.transformPoint(new DOMPoint(0,1,0)),u=px-W/2,v=py-H/2;
  var a11=F*a.x+u*a.z,a12=F*b.x+u*b.z,a21=F*a.y+v*a.z,a22=F*b.y+v*b.z,det=a11*a22-a12*a21||1e-9,X=(F*u*a22-a12*F*v)/det,Y=(a11*F*v-F*u*a21)/det;return{x:X+W/2,y:Y+H/2}}
/* a part lifted z px off the wall at the flat point (x, y): how far it moves from where it was laid out from the front (zero then) */
function camLift(x,y,z){var W=ph.offsetWidth,H=ph.offsetHeight,F=camFocal(),k=F/(F-z),s0=camProject(x,y,0),s1=camProject(x,y,z),f0={x:W/2+(x-W/2)*k-x,y:H/2+(y-H/2)*k-y};
  return{x:s1.x-s0.x-f0.x,y:s1.y-s0.y-f0.y,wall:s0}}
/* the CSS transform that turns a layer laid out flat (its box at left, top in the phone) about the screen's centre */
function camCss(){return camFlat()?"":"perspective("+camFocal().toFixed(1)+"px) rotateZ("+(-ui.camRoll).toFixed(2)+"deg) rotateX("+ui.camPitch.toFixed(2)+"deg) rotateY("+ui.camYaw.toFixed(2)+"deg)"}
/* place a layer that covers the flat frame: from the front the phone's box; turned, a box twice the phone's each way (the wall beyond
   the screen's edges comes into view), its origin the screen's centre. Returns the box's offset from the phone's corner */
function camPlace(el){var W=ph.offsetWidth,H=ph.offsetHeight,m=camFlat()?{x:0,y:0}:{x:W/2,y:H/2};
  el.style.left=(-m.x)+"px";el.style.top=(-m.y)+"px";el.style.width=(W+2*m.x)+"px";el.style.height=(H+2*m.y)+"px";el.style.right=el.style.bottom="auto";
  el.style.transformOrigin=(W/2+m.x)+"px "+(H/2+m.y)+"px";el.style.transform=camCss();return m}
/* the phone points away from the wall: turned past what the wall can fill, or the screen's centre off the picture */
function camAway(){if(Math.abs(ui.camYaw)>=55||Math.abs(ui.camPitch)>=45)return true;var g=camGeom(),c=camUnproject(g.W/2,g.H/2);return c.x<g.ox-g.dw*0.05||c.x>g.ox+g.dw*1.05||c.y<g.oy-g.dh*0.05||c.y>g.oy+g.dh*1.05}
/* turn the phone to a pose (the Lab's stand-ins and the tests): each change is the phone moving */
function camTurn(yaw,pitch,roll){ui.camYaw=Math.max(-80,Math.min(80,yaw));ui.camPitch=Math.max(-60,Math.min(60,pitch));ui.camRoll=Math.max(-45,Math.min(45,roll));emit("phone.moved");camPaint();camLayer()}
/* the Lab's ways to walk round the wall (Lab only): Alt+drag turns (yaw, pitch), Shift+wheel tilts (roll); the preview bar's Side view */
var camOrbit=null;
ph.addEventListener("pointerdown",function(e){if(!e.altKey||ui.view!=="main"||ui.stop!=="closed")return;camOrbit={x:e.clientX,y:e.clientY,yaw:ui.camYaw,pitch:ui.camPitch};e.stopPropagation();e.preventDefault()},true);
ph.addEventListener("pointermove",function(e){if(!camOrbit)return;camTurn(camOrbit.yaw+(e.clientX-camOrbit.x)*0.3,camOrbit.pitch-(e.clientY-camOrbit.y)*0.3,ui.camRoll);e.stopPropagation()},true);
["pointerup","pointercancel"].forEach(function(t){ph.addEventListener(t,function(){camOrbit=null},true)});
ph.addEventListener("wheel",function(e){if(!e.shiftKey||ui.view!=="main"||ui.stop!=="closed")return;e.preventDefault();e.stopImmediatePropagation();camTurn(ui.camYaw,ui.camPitch,ui.camRoll+(e.deltaY||e.deltaX)*0.04)},{capture:true,passive:false});
on("ptool.html",function(h){return h+'<button type="button" data-pt="side" aria-pressed="'+(!camFlat())+'" title="'+TXH("pbar_tip_side")+'">'+TXH(camFlat()?"pbar_front":"pbar_side")+'</button>'+
  '<button type="button" data-pt="offwall" aria-pressed="'+!!LAB.offWall+'" title="'+TXH("pbar_tip_offwall")+'">'+TXH("pbar_offwall")+'</button><span class="pv-note pv-camhint">'+TXH("pbar_camhint")+'</span>'});
/* round L3b, Lab only: Aim off the wall (the Preview strip, off by default, remembered on this computer: services/slices.js LAB_STORES'
   tilestories.lab.): a drag may move the view past the picture's edges anywhere in the Lab, so the edge cases can be tried (On tap open
   always may: world/on-tap.js). Unity: none (the phone simply points away) */
var CAM_OFFWALL_KEY="tilestories.lab.offwall",CAM_OFFWALL_PAN=[-0.6,1.6];LAB.offWall=labStore(CAM_OFFWALL_KEY)==="on";
on("cam.panRange",function(){if(LAB.offWall)return CAM_OFFWALL_PAN});
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-pt="offwall"]');if(!b)return;e.stopPropagation();e.preventDefault();LAB.offWall=!LAB.offWall;labStore(CAM_OFFWALL_KEY,LAB.offWall?"on":null);
  if(!LAB.offWall){ui.camX=camPanClamp(ui.camX);ui.camY=camPanClamp(ui.camY);camPaint()}renderAll(false)},true);
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-pt="side"]');if(!b)return;e.stopPropagation();e.preventDefault();if(camFlat())camTurn(35,0,0);else camTurn(0,0,0);renderPhone(false)},true);
