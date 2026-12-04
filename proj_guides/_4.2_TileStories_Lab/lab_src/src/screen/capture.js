/* The end's keepsakes: the photo moment and the share step (round P10.10, calls 118 Q9, 177; study _4.5 §4 (E) E6, the end and Sharing
   rows of §5; the rules: screen/capture-plan.js; the visit card: screen/visit-card.js). App › 1.3 › Capture and share edits it.
   - Where: at the route's end (after the finale: the show, or Not now) Azu offers it once a visit, at the top of What next? (te.top: his
     line, the keepsakes row, Not now); What next? always keeps the row: A postcard · A selfie with Azu · Your visit card.
   - (a) The postcard (first, Q9 c): the camera's frame frozen (the freeze frame: the wall as the phone sees it, never the screen's UI),
     the place in the spotlight, Azu on the ledge waving, a tile frame and the wall's name. Fun: stickers on the frame and the find count.
     Premium: a clean tile frame; the credit line is on every frame (fixed: the artwork's rights, Library › 5.6). The freeze flashes
     once (Calm and Reduce Motion: no flash, no movement). Unity: ScreenCapture.CaptureScreenshotIntoRenderTexture of the AR camera
     (no UI) composited in a RenderTexture with the mascot's camera and the frame's sprites (a Graphics.Blit chain), ReadPixels to a PNG.
   - (b) The selfie composite: the front camera's picture with Azu beside the visitor and a crop of the panel behind, said honestly (the
     front camera cannot see the wall): the honesty line, and a label on the picture itself. In the Lab the front camera is a stand-in
     picture (the phone has none here). Unity: the front camera through AR Foundation's ARCameraManager (user-facing, no tracking of the
     wall) or WebCamTexture; no face processing.
   - Share: the picture through the phone's share sheet (Web Share with files); a download when it is missing. Unity: the OS share sheet
     through a small native plugin (Android's ACTION_SEND with a FileProvider, iOS's UIActivityViewController; NativeShare-like).
   - Privacy: no upload, no account, no face processing; the visit keeps only the visitor's own photo (CAPTURE_KEEPS, in memory: ui.cap.kept),
     nothing written to the phone's storage.
   State: D.app.capture (the author's), ui.cap (the sheet, the pictures made, the kept photo), ui.capVisit (the route just walked: its walked
   log, its time, its quiz), sgMem().capOffered (the visit's one offer). */
COMP["ap:capture"]=["Screens","Capture and share"];
D.app.capture={on:true,offer:"end",postcard:true,selfie:true,funStickers:true,card:true,rows:{time:true,strip:true,places:true,stories:true,city:true,stamps:true,score:true,photo:true}};
/* the frame, a design pick per style (Style · Mode cells): Premium's clean tile frame, Playful's sticker frame */
scopeDeclare("D.app.capture.frame","design",function(c){return themeStyleOf(c.theme)==="balloons"?"stickers":"tiles"});
D.app.capture.frame=scopeFull("D.app.capture.frame",function(c){return themeStyleOf(c.theme)==="balloons"?"stickers":"tiles"});
["cap_offer","cap_pose_1","cap_pose_2","cap_pose_3","cap_selfie_honest","cap_card_line","cap_share_line"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
ui.cap={open:null,pics:{},kept:{},said:[],shared:null,offer:false,pose:0,flash:0};ui.capVisit=null;
var CAP_W=1080,CAP_H=1350;
/* the frame's art: the wall's own glaze (tin white, cobalt), the stickers', the stand-in front camera's (art, not styling) */
var CAP_ART={tin:[250,246,236],cobalt:[31,63,154],deep:[17,34,84],gold:[240,182,62],rose:[233,96,124],leaf:[72,160,112],sky:[150,196,232],sand:[236,214,176],
  skin:[214,160,122],hair:[58,40,32],coat:[44,120,128],night:[6,8,12],white:[255,255,255]};

/* ----- the author's picks, read once ----- */
function capCfg(){return D.app.capture}
function capOn(){return capCfg().on!==false&&capCfg().on!=="false"}
function capIs(k){var v=capCfg()[k];return v!==false&&v!=="false"}
function capFrame(){return captureFrameOf({frame:pv("D.app.capture.frame"),funStickers:capIs("funStickers")},{aud:audienceNow()})}
function capDark(){return themeMode()==="dark"}
/* the self-test's signature: the keepsakes offered, the frame each audience gets and the visit card's model (their pictures are
   canvases drawn on their own screen, never on the views the signature draws) */
on("modelSig.sig",function(h){if(!sigWant(/^@D\.app\.capture\./))return h;var c={frame:pv("D.app.capture.frame"),funStickers:capIs("funStickers")};
  return h+"#cap:"+JSON.stringify({on:capOn(),k:["postcard","selfie","card","story","clip"].map(capIs),frames:[captureFrameOf(c,{aud:"expert"}),captureFrameOf(c,{aud:"fun"})],card:vcModelNow(),full:["expert","fun"].map(capFullCard)})});
/* the visit card's model for a visit that holds every kind of row (its stories, the city, the stamps, a quiz, the photo): a row turned off leaves it */
function capFullCard(aud){var v=capVisitNow();return visitCardModel({walked:v.walked,known:capKnown(),aud:aud,stamps:[{entry:"sample"}],quiz:{right:2,n:3},minutes:5,photo:true,rows:capCfg().rows||{},stories:[{id:"sample"}],city:["sample"]})}
function capTextL(){return/^(l|xl|xxl|large|larger|largest)$/.test(String(profileNow().text||""))}

/* ----- the visit just walked (the visit card reads it): the route's walked log, its time, its quiz ----- */
var CAP_QUIZ={right:0,n:0};
on("route.started",function(){CAP_QUIZ={right:0,n:0}});
on("rally.done",function(r,n){if(ui.route||ui.routeHeld){CAP_QUIZ.right+=+r||0;CAP_QUIZ.n+=+n||0}});
on("route.ended",function(why,R){if(why!=="end"||!R||!R.state)return;var st=R.state;
  ui.capVisit={route:R.id,walked:(st.walked||[]).slice(),done:(st.done||[]).slice(),skipped:(st.skipped||[]).slice(),t0:st.t0||rtNow(),t1:rtNow(),quiz:{right:CAP_QUIZ.right,n:CAP_QUIZ.n},abandon:!!R.abandon};
  // the photo's offer at the route's end (after the finale), once a visit (screen/capture-plan.js captureOfferDue)
  var due=captureOfferDue(sgMem(),{at:"end",on:capOn(),offer:capCfg().offer,walked:(st.walked||[]).filter(function(w){return w.how==="stop"}).length});
  ui.cap.offerWhy=due.why;if(!due.ok)return;captureOffered(sgMem());ui.cap.offer=true;
  setTimeout(function(){if(!ui.cap.offer)return;var t=TXT("cap_offer");ui.cap.said.push("cap_offer");if(typeof gdLog==="function")gdLog("event","the photo's offer · the route's end");say(t,function(){},function(){})},450)});
/* the places the card may draw (plane units), the wall's places shown to this visitor */
function capKnown(){var o={};(D.wall.pois||[]).forEach(function(p){if(p.pos)o[p.id]={x:p.pos.x}});return o}
/* the visit: the route's, else the tour just played (its place alone) */
function capVisitNow(){var v=ui.capVisit;if(v&&v.walked.length)return v;var pl=pointPlace(svPoi());return{route:"",walked:pl?[{id:pl.id,how:"stop"}]:[],t0:0,t1:0,quiz:G.te&&G.te.quiz||null,minutes:G.te&&G.te.len||1}}
/* the place in the spotlight: the visit's last stop, else the end's place, else the one in the middle of the view */
function capPlace(){var v=capVisitNow(),st=v.walked.filter(function(w){return w.how!=="detour"}),id=st.length?st[st.length-1].id:sgAnchorNow(svPoi());return placeById(id)||null}
function capMinutes(v){return v.t1&&v.t0?Math.max(1,Math.round((v.t1-v.t0)/60000)):+v.minutes||1}

/* ----- the canvas's helpers ----- */
var CAP_IMG={};
function capImg(src){if(CAP_IMG[src])return CAP_IMG[src];return CAP_IMG[src]=new Promise(function(res){var im=new Image();im.onload=function(){res(im)};im.onerror=function(){res(null)};im.src=src})}
function capFont(w,px,fam){return w+" "+Math.round(px)+"px "+(themeVar(fam)||"serif")}
function capCol(name){return themeVar(name)||"black"}
function capNextFrame(){return new Promise(function(r){requestAnimationFrame(function(){requestAnimationFrame(r)})})}
/* one line of text shrunk to fit a width (never under 70 % of its size) */
function capText(c,t,x,y,maxW,w,px,fam,align){var s=px;c.font=capFont(w,s,fam);while(c.measureText(t).width>maxW&&s>px*0.7){s-=1;c.font=capFont(w,s,fam)}c.textAlign=align||"left";c.fillText(t,x,y);return s}
/* a rounded rectangle's path */
function capRound(c,x,y,w,h,r){c.beginPath();c.roundRect(x,y,w,h,r)}
/* one tile of the frame: the glaze, a quarter circle at each corner (neighbours make whole circles) and a diamond with a dot: the
   wall's cobalt on tin (light), the tin on cobalt (dark); the sticker frame's motif in the theme's accent */
function capTile(c,x,y,s,dark,motif){var g=dark?CAP_ART.deep:CAP_ART.tin,m=motif||(dark?CAP_ART.tin:CAP_ART.cobalt);c.fillStyle=c32(g,1);c.fillRect(x,y,s,s);c.fillStyle=c32(m,1);
  [[0,0],[s,0],[0,s],[s,s]].forEach(function(q){c.beginPath();c.moveTo(x+q[0],y+q[1]);c.arc(x+q[0],y+q[1],s*0.3,0,Math.PI*2);c.fill()});
  c.beginPath();c.moveTo(x+s/2,y+s*0.18);c.lineTo(x+s*0.82,y+s/2);c.lineTo(x+s/2,y+s*0.82);c.lineTo(x+s*0.18,y+s/2);c.closePath();c.fill();
  c.fillStyle=c32(g,1);c.beginPath();c.arc(x+s/2,y+s/2,s*0.12,0,Math.PI*2);c.fill();c.strokeStyle=c32(m,0.35);c.lineWidth=Math.max(1,s*0.03);c.strokeRect(x+0.5,y+0.5,s-1,s-1)}
/* the ring of tiles round the picture (the frame), s a tile's size */
function capRing(c,s,dark,motif){var n=Math.ceil(CAP_W/s),m=Math.ceil(CAP_H/s);for(var i=0;i<n;i++){capTile(c,i*s,0,s,dark,motif);capTile(c,i*s,CAP_H-s,s,dark,motif)}
  for(var j=1;j<m-1;j++){capTile(c,0,j*s,s,dark,motif);capTile(c,CAP_W-s,j*s,s,dark,motif)}}
/* the theme's accent as the sticker frame's motif ([r, g, b]) */
function capAccentRGB(){var v=capCol("--ts-accent"),m=/^#?([0-9a-f]{2})([0-9a-f]{2})([0-9a-f]{2})/i.exec(String(v).trim());return m?[parseInt(m[1],16),parseInt(m[2],16),parseInt(m[3],16)]:CAP_ART.cobalt}
/* the frame's layout: the tile's size, the picture's window and the band under it (the names, the credit) */
function capLayout(fr){var s=fr.kind==="stickers"?66:54,pad=fr.kind==="stickers"?20:18,band=capTextL()?272:236;return{s:s,x0:s+pad,y0:s+pad,w:CAP_W-2*(s+pad),h:CAP_H-2*(s+pad)-band,band:band,r:fr.kind==="stickers"?30:6}}
/* the frame drawn: the ring, the surface behind the window and the band, the window's clip (fn draws the picture inside it), the band's
   names and the credit line (always), then Fun's stickers and find count */
function capFramed(fr,fn,words){var cv=document.createElement("canvas");cv.width=CAP_W;cv.height=CAP_H;var c=cv.getContext("2d"),L0=capLayout(fr),dark=capDark();
  c.fillStyle=capCol("--ts-surface");c.fillRect(0,0,CAP_W,CAP_H);capRing(c,L0.s,dark,fr.kind==="stickers"?capAccentRGB():null);
  if(fr.kind==="stickers"){c.save();c.globalCompositeOperation="destination-in";capRound(c,0,0,CAP_W,CAP_H,64);c.fill();c.restore()}
  c.fillStyle=capCol("--ts-surface");capRound(c,L0.s,L0.s,CAP_W-2*L0.s,CAP_H-2*L0.s,fr.kind==="stickers"?36:0);c.fill();
  return Promise.resolve().then(function(){c.save();capRound(c,L0.x0,L0.y0,L0.w,L0.h,L0.r);c.clip();return fn(c,L0)}).then(function(){c.restore();
    c.strokeStyle=c32(dark?CAP_ART.tin:CAP_ART.cobalt,0.5);c.lineWidth=2;capRound(c,L0.x0,L0.y0,L0.w,L0.h,L0.r);c.stroke();
    var k=capTextL()?1.18:1,y=L0.y0+L0.h+52*k,x=L0.x0+6,maxW=L0.w-(fr.count?250:12);
    c.fillStyle=capCol("--ts-accent-text");if(words.eyebrow)capText(c,words.eyebrow.toUpperCase(),x,y,maxW,"600",26*k,"--ts-font-body");
    c.fillStyle=capCol("--ts-ink");capText(c,words.title,x,y+66*k,maxW,"600",58*k,"--ts-font-display");
    c.fillStyle=capCol("--ts-ink-2");capText(c,words.credit,x,y+118*k,L0.w-12,"400",23*k,"--ts-font-body");
    // round 80 % · Play and extras (G6): the wall's time as a postmark on the window's top right ("Lisbon · 1758")
    if(words.stamp&&typeof capPostmark==="function")capPostmark(c,L0,words.stamp,dark);
    if(fr.stickers)capStickers(c,L0,fr,words);return cv})}
/* Fun's stickers: a tile, a heart and a star round the window's corners (each white-edged, a little turned), and the find count */
function capStickers(c,L0,fr,words){var sh=function(fn,x,y,rot){c.save();c.translate(x,y);c.rotate(rot);c.shadowColor=c32(CAP_ART.night,0.28);c.shadowBlur=14;c.shadowOffsetY=5;fn();c.restore()};
  sh(function(){c.fillStyle=c32(CAP_ART.white,1);capRound(c,-62,-62,124,124,18);c.fill();c.shadowColor="transparent";c.save();c.beginPath();c.rect(-52,-52,104,104);c.clip();capTile(c,-52,-52,104,false,CAP_ART.cobalt);c.restore()},L0.x0+40,L0.y0+36,-0.16);
  sh(function(){var p=new Path2D("M0 30 C-40 4 -46 -26 -22 -36 C-10 -41 0 -32 0 -24 C0 -32 10 -41 22 -36 C46 -26 40 4 0 30Z");c.lineJoin="round";c.lineWidth=16;c.strokeStyle=c32(CAP_ART.white,1);c.stroke(p);c.shadowColor="transparent";c.fillStyle=c32(CAP_ART.rose,1);c.fill(p)},L0.x0+L0.w-40,L0.y0+L0.h-30,0.2);
  if(!fr.count)return;var t=words.finds||"";sh(function(){var r=104,p=new Path2D();for(var i=0;i<20;i++){var a=-Math.PI/2+i*Math.PI/10,q=i%2?r*0.8:r;p.lineTo(Math.cos(a)*q,Math.sin(a)*q)}p.closePath();
    c.lineJoin="round";c.lineWidth=14;c.strokeStyle=c32(CAP_ART.white,1);c.stroke(p);c.shadowColor="transparent";c.fillStyle=c32(CAP_ART.gold,1);c.fill(p);c.fillStyle=c32(CAP_ART.deep,1);capText(c,t,0,12,150,"700",34,"--ts-font-display","center")},
    L0.x0+L0.w-86,L0.y0+L0.h+112,-0.12)}
/* Azu waving, as a picture: the 3D mascot's own canvas held at the wave's raised hand (mascot/azu3d.js freeze), else the model's still */
function capAzu(){if(guideSetting("mascot")===false)return Promise.resolve(null);
  // the wave clip forced, then taken at the raised hand. The model renders only while its
  // canvas is on the page: at the end the panel shows his still, so the canvas is lent to a hidden host for the moment, then given back
  var cv=typeof Azu3D!=="undefined"&&Azu3D.canvas&&Azu3D.canvas();if(cv){var par=cv.parentNode,nx=cv.nextSibling,host=null;
    if(!cv.isConnected){host=document.createElement("div");host.className="cap-azuhost";host.setAttribute("aria-hidden","true");ph.appendChild(host);host.appendChild(cv)}
    // (no freeze: a held time would also hold the cross-fade at its start, the idle pose; the wave's raised hand comes about a second in)
    Azu3D.force("wave",3200);Azu3D.start();return new Promise(function(r){setTimeout(r,themeMs("--ts-duration-long")||1000)}).then(capNextFrame).then(function(){var o=document.createElement("canvas");o.width=cv.width;o.height=cv.height;
    try{o.getContext("2d").drawImage(cv,0,0)}catch(e){}if(host){if(par)par.insertBefore(cv,nx);else cv.remove();host.remove()}ui.cap.azu="the 3D model, waving";return o})}
  ui.cap.azu="the model's still";return capImg(az3dModelOf(pv("D.guide.azuModel")).thumb)}
/* a place's box on the wall (plane units): its region's shapes, else a box round its point */
function capPlaceBox(p){var B=null;((p&&p.world&&p.world.shapes)||[]).forEach(function(sh){var g=wallShape(sh,D.wall.plane.pxcm);if(!g||!g.pts||g.pts.length<2)return;var b=wallBox(g.pts);
    B=B?{x0:Math.min(B.x0,b.x0),y0:Math.min(B.y0,b.y0),x1:Math.max(B.x1,b.x1),y1:Math.max(B.y1,b.y1)}:b});return B||(p?{x0:p.pos.x-36,y0:p.pos.y-36,x1:p.pos.x+36,y1:p.pos.y+36}:null)}
/* the wall's crop for a window (plane units): the camera's view now (the freeze frame), cut to the window's shape round the place */
function capViewCrop(p,ar){var pl=D.wall.plane,W=ph.offsetWidth,H=ph.offsetHeight,a=worldFromScreen(0,0),b=worldFromScreen(W,H),v={x0:Math.max(0,Math.min(a.x,b.x)),y0:Math.max(0,Math.min(a.y,b.y)),x1:Math.min(pl.w,Math.max(a.x,b.x)),y1:Math.min(pl.h,Math.max(a.y,b.y))};
  var vw=v.x1-v.x0,vh=v.y1-v.y0,w=vw,h=w/ar;if(h>vh){h=vh;w=h*ar}var B=capPlaceBox(p),cx=B?(B.x0+B.x1)/2:(v.x0+v.x1)/2,cy=B?(B.y0+B.y1)/2:(v.y0+v.y1)/2,cl=function(q,lo,hi){return Math.max(lo,Math.min(hi,q))};
  var x0=cl(cx-w/2,v.x0,v.x1-w),y0=cl(cy-h/2,v.y0,v.y1-h);return{x0:x0,y0:y0,w:w,h:h,view:v}}
/* the wall's picture drawn into a window from a crop (plane units) */
function capWall(c,im,cr,x,y,w,h){var pl=D.wall.plane,k=im.naturalWidth/pl.w,kh=im.naturalHeight/pl.h;c.drawImage(im,cr.x0*k,cr.y0*kh,cr.w*k,cr.h*kh,x,y,w,h)}

/* ----- (a) the postcard ----- */
function capPostcard(){var fr=capFrame(),p=capPlace(),pl=D.wall.plane;
  return Promise.all([capImg(curWall().img()),capAzu()]).then(function(r){var im=r[0],az=r[1];
    return capFramed(fr,function(c,L0){if(!im)return;var cr=capViewCrop(p,L0.w/L0.h),sx=L0.w/cr.w;capWall(c,im,cr,L0.x0,L0.y0,L0.w,L0.h);
      var B=capPlaceBox(p),to=function(q){return{x:L0.x0+(q.x-cr.x0)*sx,y:L0.y0+(q.y-cr.y0)*sx}};if(!B||!p)return;var a=to({x:B.x0,y:B.y0}),b=to({x:B.x1,y:B.y1}),P0=to(p.pos),cx=P0.x,cy=P0.y,
        rr=Math.max(L0.w*0.2,Math.min(L0.w*0.34,Math.max(b.x-a.x,b.y-a.y)*0.55));
      // the place in the spotlight: the rest dimmed, a soft hole round its point (Unity: the same vignette pass on the composite)
      var o=document.createElement("canvas");o.width=L0.w;o.height=L0.h;var x=o.getContext("2d");x.fillStyle=c32(CAP_ART.night,0.52);x.fillRect(0,0,L0.w,L0.h);x.globalCompositeOperation="destination-out";
      var g=x.createRadialGradient(cx-L0.x0,cy-L0.y0,rr*0.5,cx-L0.x0,cy-L0.y0,rr*1.15);g.addColorStop(0,c32(CAP_ART.night,1));g.addColorStop(1,c32(CAP_ART.night,0));x.fillStyle=g;x.fillRect(0,0,L0.w,L0.h);c.drawImage(o,L0.x0,L0.y0);
      // Azu on the ledge at the place's foot, on the side with room, waving (his feet on the ledge: the picture's own margin under them)
      if(az){var s=Math.min(320,L0.w*0.32),foot=Math.min(L0.y0+L0.h-16,cy+rr*0.62),right=cx+rr*0.3+s<L0.x0+L0.w,ax=right?cx+rr*0.3:cx-rr*0.3-s;ax=Math.max(L0.x0,Math.min(L0.x0+L0.w-s,ax));
        c.fillStyle=c32(CAP_ART.night,0.34);c.beginPath();c.ellipse(ax+s/2,foot,s*0.24,s*0.045,0,0,Math.PI*2);c.fill();c.drawImage(az,ax,foot-s*0.96,s,s);ui.cap.azuBox={x:Math.round(ax),y:Math.round(foot-s*0.96),s:Math.round(s)}}
      ui.cap.spot={place:p?p.id:"",x:Math.round(cx),y:Math.round(cy)}},{eyebrow:p?L(p.name):"",title:TXT("cap_wall"),credit:TXT("cap_credit"),finds:fmt(TXT("cap_finds"),fmtNum(capFindCount())),stamp:typeof capTimeStamp==="function"?capTimeStamp():""})}).then(function(cv){ui.cap.frame=fr;return cv})}
/* Fun's find count: the places and details the visitor found (the album's) */
function capFindCount(){try{var c=albumCount();return c.got}catch(e){return 0}}

/* ----- (b) the selfie composite: the front camera's picture, Azu beside, the panel's crop behind ----- */
/* the Lab's stand-in for the front camera (the Lab has no phone camera): a visitor in daylight, drawn (no real face, nothing processed) */
function capFrontStandIn(w,h){var o=document.createElement("canvas");o.width=w;o.height=h;var c=o.getContext("2d"),g=c.createLinearGradient(0,0,0,h);g.addColorStop(0,c32(CAP_ART.sky,1));g.addColorStop(1,c32(CAP_ART.sand,1));c.fillStyle=g;c.fillRect(0,0,w,h);
  c.fillStyle=c32(CAP_ART.white,0.35);for(var i=0;i<5;i++){c.beginPath();c.roundRect(w*(0.04+i*0.2),h*0.34,w*0.14,h*0.5,[w*0.07,w*0.07,0,0]);c.fill()}
  var cx=w*0.42,top=h*0.2,hr=h*0.17;c.fillStyle=c32(CAP_ART.coat,1);c.beginPath();c.moveTo(cx-hr*2.3,h);c.quadraticCurveTo(cx-hr*2.1,top+hr*2.6,cx,top+hr*2.3);c.quadraticCurveTo(cx+hr*2.1,top+hr*2.6,cx+hr*2.3,h);c.closePath();c.fill();
  c.fillStyle=c32(CAP_ART.skin,1);c.fillRect(cx-hr*0.32,top+hr*1.5,hr*0.64,hr*0.9);c.beginPath();c.ellipse(cx,top+hr,hr*0.82,hr,0,0,Math.PI*2);c.fill();
  c.fillStyle=c32(CAP_ART.hair,1);c.beginPath();c.ellipse(cx,top+hr*0.62,hr*0.9,hr*0.72,0,Math.PI*0.92,Math.PI*2.08);c.fill();return o}
function capSelfie(){var fr=capFrame(),p=capPlace();
  return Promise.all([capImg(curWall().img()),capAzu()]).then(function(r){var im=r[0],az=r[1];
    return capFramed(fr,function(c,L0){var bh=Math.round(L0.h*0.46);
      // the panel behind: a wide crop of the wall round the place (the composite's back plate)
      if(im){var pl=D.wall.plane,B=capPlaceBox(p),cx=B?(B.x0+B.x1)/2:pl.w/2,ar=L0.w/bh,w=Math.min(pl.w,Math.max(200,(B?B.x1-B.x0:120)*3.2)),h=Math.min(pl.h,w/ar);w=h*ar;
        capWall(c,im,{x0:Math.max(0,Math.min(pl.w-w,cx-w/2)),y0:Math.max(0,Math.min(pl.h-h,(B?(B.y0+B.y1)/2:pl.h/2)-h/2)),w:w,h:h},L0.x0,L0.y0,L0.w,bh)}
      // the front camera's picture in front of it (the Lab's stand-in), a photo with a white edge
      var fx=L0.x0+L0.w*0.08,fy=L0.y0+bh*0.62,fw=L0.w*0.84,fh=L0.h-bh*0.62-24;c.save();c.shadowColor=c32(CAP_ART.night,0.35);c.shadowBlur=24;c.shadowOffsetY=8;c.fillStyle=c32(CAP_ART.white,1);capRound(c,fx-12,fy-12,fw+24,fh+24,18);c.fill();c.restore();
      c.save();capRound(c,fx,fy,fw,fh,10);c.clip();c.drawImage(capFrontStandIn(Math.round(fw),Math.round(fh)),fx,fy,fw,fh);c.restore();
      // Azu beside the visitor, waving (on the photo's edge)
      if(az){var s=Math.min(330,fw*0.4);c.drawImage(az,fx+fw-s*0.92,fy+fh-s*0.98,s,s);ui.cap.azuBox={x:Math.round(fx+fw-s*0.92),y:Math.round(fy+fh-s*0.98),s:Math.round(s)}}
      // said honestly, on the picture itself: a composite
      var lab=TXT("cap_composite");c.font=capFont("600",24,"--ts-font-body");var tw=c.measureText(lab).width+36;c.fillStyle=c32(CAP_ART.night,0.62);capRound(c,L0.x0+18,L0.y0+18,tw,46,23);c.fill();
      c.fillStyle=c32(CAP_ART.white,1);c.textAlign="left";c.fillText(lab,L0.x0+36,L0.y0+50);ui.cap.label=lab},{eyebrow:p?L(p.name):"",title:TXT("cap_wall"),credit:TXT("cap_credit"),finds:fmt(TXT("cap_finds"),fmtNum(capFindCount())),stamp:typeof capTimeStamp==="function"?capTimeStamp():""})}).then(function(cv){ui.cap.frame=fr;return cv})}

/* ----- the sheet: the picture, Share, the other keepsakes, Done ----- */
var CAP_MAKE={postcard:capPostcard,selfie:capSelfie,card:function(){return vcRender(vcModelNow())}};
var CAP_TITLE={postcard:"cap_t_postcard",selfie:"cap_t_selfie",card:"cap_t_card"},CAP_ALT={postcard:"cap_alt_postcard",selfie:"cap_alt_selfie",card:"cap_alt_card"};
/* a keepsake made and shown: the freeze's flash first (the postcard and the selfie; none at Calm or Reduce Motion), then the sheet;
   Azu's line (a pose, the honesty line, the card's line) said once it shows */
function capOpen(kind,why,redraw){if(!capOn()||!CAP_MAKE[kind])return Promise.resolve(false);ui.cap.offer=false;ui.cap.open=kind;ui.cap.why=why||"";ui.cap.shared=null;ui.cap.busy=true;feedback("tap");
  if(kind!=="card"&&!redraw)capFlash();capDraw();return CAP_MAKE[kind]().then(function(cv){ui.cap.busy=false;if(ui.cap.open!==kind)return false;var url="";try{url=cv.toDataURL("image/png")}catch(e){url=""}
    ui.cap.pics[kind]={url:url,w:cv.width,h:cv.height,at:Date.now(),canvas:cv};if(kind!=="card")captureKeep(ui.cap.kept,"photo",{kind:kind,url:url});
    capDraw();if(!redraw){var line=kind==="card"?"cap_card_line":kind==="selfie"?"cap_selfie_honest":"cap_pose_"+(1+(ui.cap.pose++)%3);ui.cap.said.push(line);say(TXT(line),function(){},function(){})}
    if(typeof gdLog==="function")gdLog("event","a keepsake · "+kind+" · "+(why||""));emit("capture.made",kind);return true})}
function capClose(){ui.cap.open=null;ui.cap.busy=false;var e=ph.querySelector(".cap-sheet");if(e)e.remove();var f=ph.querySelector(".cap-flash");if(f)f.remove()}
/* the freeze's flash (Unity: a UI Toolkit overlay's opacity tween; none under Calm or Reduce Motion) */
function capFlash(){var m=motionNow();ui.cap.flash=m.reduce||m.calm?0:1;if(!ui.cap.flash)return;var f=document.createElement("div");f.className="cap-flash";f.setAttribute("aria-hidden","true");ph.appendChild(f);
  requestAnimationFrame(function(){f.classList.add("cap-flash--out")});setTimeout(function(){if(f.parentNode)f.remove()},themeMs("--ts-duration-slow")||600)}
function capSheetHtml(){var k=ui.cap.open,pic=ui.cap.pics[k],busy=ui.cap.busy||!pic,tb=function(id,w,kind,ic){return compHtml("button",{label:TXT(w),kind:kind,size:"s",icon:ic,attrs:' data-cap="'+id+'"'})};
  var other=k==="postcard"&&capIs("selfie")?tb("selfie","cap_selfie","soft","user"):k==="selfie"&&capIs("postcard")?tb("postcard","cap_postcard","soft","camera"):"",
    card=k!=="card"&&capIs("card")?tb("card","cap_card","soft","route"):k==="card"&&capIs("postcard")&&!ui.cap.kept.photo?tb("postcard","cap_postcard","soft","camera"):"";
  return'<div class="cap-head"><b class="cap-title '+compCls("type",["title"])+'">'+TXH(CAP_TITLE[k])+'</b>'+compHtml("iconButton",{icon:"close",kind:"plain",hook:"cap-x",aria:TXT("cap_close"),attrs:' data-cap="done"'})+'</div>'+
    '<div class="cap-pic'+(busy?" cap-pic--busy":"")+'">'+(busy?'<i class="cap-wait" aria-hidden="true"></i>':'<img src="'+pic.url+'" alt="'+TXH(CAP_ALT[k])+'" data-cap-pic="'+k+'">')+'</div>'+
    (k==="selfie"?'<p class="cap-honest '+compCls("type",["caption"])+'">'+TXH("cap_selfie_honest")+'</p>':"")+
    '<div class="cap-acts">'+tb("share","cap_share","main","send")+pipe("cap.acts","",k)+other+card+'</div>'+(ui.cap.shared?'<p class="cap-status '+compCls("type",["caption"])+'" role="status">'+TXH(ui.cap.shared.how==="share"?"cap_shared":"cap_saved")+'</p>':"")}
function capDraw(){var e=ph.querySelector(".cap-sheet");if(!ui.cap.open){if(e)e.remove();return}var h=capSheetHtml();if(e&&e._h===h)return;if(e)e.remove();
  var w=document.createElement("div");w.innerHTML=compHtml("panel",{kind:"solid",bare:true,hook:"cap-sheet"+(capTextL()?" cap-sheet--l":""),attrs:' role="dialog" aria-label="'+TXH(CAP_TITLE[ui.cap.open])+'"',html:h});e=w.firstChild;e._h=h;ph.appendChild(e)}

/* ----- share: the phone's share sheet with the picture, else a download (no upload, no account) ----- */
function capFileName(k){return"tilestories-"+(k==="card"?"visit-card":k)+".png"}
function capShare(){var k=ui.cap.open,pic=k&&ui.cap.pics[k];if(!pic||!pic.canvas)return Promise.resolve(null);feedback("tap");
  return new Promise(function(res){pic.canvas.toBlob(function(b){res(b)},"image/png")}).then(function(blob){if(!blob)return null;var f=null;try{f=new File([blob],capFileName(k),{type:"image/png"})}catch(e){f=null}
    var can=!!(f&&navigator.share&&navigator.canShare&&navigator.canShare({files:[f]})),line="cap_share_line";ui.cap.said.push(line);say(TXT(line),function(){},function(){});
    if(can)return navigator.share({files:[f],title:TXT(CAP_TITLE[k]),text:TXT("cap_wall")}).then(function(){return"share"},function(e){return e&&e.name==="AbortError"?"cancelled":"share failed"}).then(function(how){ui.cap.shared={how:"share",kind:k,result:how};capDraw();return ui.cap.shared});
    var u=URL.createObjectURL(blob),a=document.createElement("a");a.href=u;a.download=capFileName(k);a.rel="noopener";document.body.appendChild(a);a.click();a.remove();setTimeout(function(){URL.revokeObjectURL(u)},4000);
    ui.cap.shared={how:"download",kind:k,result:"saved"};capDraw();feedback("done");return ui.cap.shared})}

/* ----- What next?'s keepsakes row (the route's end and a tour's end): the offer's line and Not now while it is offered ----- */
function capRowHtml(){if(!capOn())return"";var ch=function(k,w,ic){return compHtml("chip",{label:TXT(w),icon:ic,attrs:' data-cap="'+k+'"'})},
    chips=pipe("cap.chips",(capIs("postcard")?ch("postcard","cap_postcard","camera"):"")+(capIs("selfie")?ch("selfie","cap_selfie","user"):"")+(capIs("card")?ch("card","cap_card","route"):""));if(!chips)return"";
  return'<div class="cap-row'+(ui.cap.offer?" cap-row--offer":"")+'" data-cap-row="'+(ui.cap.offer?"offer":"row")+'">'+(ui.cap.offer?'<p class="cap-say '+compCls("type",["body"])+'">'+TXH("cap_offer")+'</p>':'<small class="cap-eye '+compCls("type",["eyebrow"])+'">'+TXH("cap_row")+'</small>')+
    '<div class="cap-chips">'+chips+(ui.cap.offer?compHtml("chip",{label:TXT("cap_not_now"),attrs:' data-cap="notnow"'}):"")+'</div></div>'}
on("te.top",function(h){return capRowHtml()+h});
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-cap]");if(!t)return;e.stopPropagation();e.preventDefault();var k=t.dataset.cap;
  if(k==="notnow"){ui.cap.offer=false;stopSpeech();if(typeof wtKick==="function")wtKick();if(typeof teDraw==="function")teDraw();if(typeof gdLog==="function")gdLog("event","the photo's offer · Not now");return}
  if(k==="done"){capClose();return}if(k==="share"){capShare();return}capOpen(k,t.closest(".cap-row")?"What next?":"the sheet")},true);
/* the sheet goes with the end: a new tour, another screen, the wall changed */
on("startTour.before",function(){if(ui.cap.open)capClose();ui.cap.offer=false});
on("screenChanged",function(){if(ui.cap.open&&ui.view!=="main")capClose()});
/* an Editor change (the frame, a row) draws the keepsake open again, in place (no flash, no line: the same moment, redrawn) */
on("configChanged",function(){var k=ui.cap.open;if(k&&!ui.cap.busy)capOpen(k,ui.cap.why,true)});

/* ----- the voice registry: the offer, the poses, the selfie's honesty line, the card's line, share; each audience ----- */
on("voice.lines",function(V){var O="screen/capture";V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";
  [["cap_offer","the offer"],["cap_pose_1","a pose 1"],["cap_pose_2","a pose 2"],["cap_pose_3","a pose 3"],["cap_selfie_honest","the selfie's honesty line"],["cap_card_line","the visit card"],["cap_share_line","share"]]
    .forEach(function(x){V.add(O,"Capture and share · "+x[1]+who,V.tx(x[0]))})})});

/* ----- the Editor: App › 1.3 › Capture and share (in place: each row inside the part it configures) ----- */
edPart("ap:capture",function(){var C="D.app.capture";return fo("ap:capture",'Capture and share <span class="sub">· the postcard, the selfie with Azu, the visit card, and the share sheet</span>',null,function(){
  return note("At the route's end (after the finale) Azu offers a postcard once a visit; What next? keeps the row: A postcard · A selfie · Your visit card. Each goes out through the phone's share sheet (a download when there is none). No upload, no account, no face processing: the visit keeps only the visitor's own photo.")+
    row("Capture and share",pseg(C+".on",["true","false"],["On","Off"]),"Off: no keepsakes row in What next? and no offer.")+
    row("Where it is offered",pseg(C+".offer",["end","next"],["At the route's end","Only in What next?"]),"At the route's end (the default): after the finale (the show, or Not now) Azu offers it, once a visit, with Not now. Only in What next?: no offer; the row is there. Unity: CaptureOfferRule (PROPOSED).",true)+
    row("The postcard",pseg(C+".postcard",["true","false"],["On","Off"]),"The camera's frame frozen (the wall as the phone sees it, never the screen's buttons), the place in the spotlight, Azu on the ledge waving, the frame and the wall's name. Unity: ScreenCapture into a RenderTexture composite (the AR camera, the mascot's camera, the frame's sprites).",true)+
    row("The selfie composite",pseg(C+".selfie",["true","false"],["On","Off"]),"The front camera's picture with Azu beside the visitor and a crop of the panel behind: a composite, said honestly (the front camera cannot see the wall: Azu's line and a label on the picture). The Lab plays a stand-in picture for the front camera.",true)+
    row("The frame",pseg(C+".frame",["tiles","stickers"],["A clean tile frame","The sticker frame"]),"The frame round the picture, for the scope bar's style (Premium: a clean ring of tiles; Playful: the sticker frame, its tiles in the accent, round corners, stickers). It varies by style and mode.",true)+
    row("Fun's stickers and find count",pseg(C+".funStickers",["true","false"],["On","Off"]),"Fun's postcard on any frame: a tile, a heart and a star with the find count (the album's finds). Expert: none.",true)+
    rowRo("The credit line",TXT("cap_credit"),"On every frame and the visit card, always: a fixed rule (the artwork's rights, Library › 5.6). Its words: Aa below.")+
    row("The visit card",pseg(C+".card",["true","false"],["On","Off"]),"One card the visitor keeps: the wall strip with the path as walked (a skipped stop left out, a detour drawn), the places seen, Fun's stamps or Expert's quiz score, the time and the photo. Unity: a UI Toolkit panel rendered to a texture (VisitCardView, PROPOSED).")+
    [["time","The time","“Tour complete · 28 min”, the visit's real time."],["strip","The wall strip and the path","The wall's picture as a band, each place walked numbered in order; a detour dashed; a skipped stop not drawn."],
     ["places","The places seen","How many of the wall's places, and the first names (fewer at text L)."],["stories","Your stories","The stories heard this visit (P8): “You heard 2 of the wall's 7 stories”, the first names, the first starred to remember (fewer at text L); left out when none was heard."],["city","To see in the city","The places the visitor saved for later from Go see it (M11), each with its pin; left out when none was saved."],["stamps","Fun's stamps","The album's stamps this visit: the route's, the medals, the places."],
     ["score","Expert's quiz score","The visit's quiz answers, when a quiz was played; otherwise the row is left out."],["photo","The photo","The postcard or the selfie, when one was taken."]]
      .map(function(x){return row("The visit card · "+x[1],pseg(C+".rows."+x[0],["true","false"],["On","Off"]),x[2],true)}).join("")+
    row("Try",'<button class="ubtn sm" type="button" data-captry="postcard">The postcard</button> <button class="ubtn sm" type="button" data-captry="selfie">The selfie</button> <button class="ubtn sm" type="button" data-captry="card">The visit card</button>',"Shows it on the preview phone, as the visitor would open it from What next?.")+
    ownbar("ap:capture")+ownPanels("ap:capture")},2)});
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-captry]");if(!t)return;e.preventDefault();e.stopPropagation();capDemo(t.dataset.captry)},true);
/* each row's demo: the keepsake on the preview phone (the postcard for the frame's rows, the card for its rows) */
function capDemo(k){if(G.on)stopTour();if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.view!=="main"){goScreen("main",{stop:"closed"});renderPhone(false)}capOpen(k||"postcard","the Editor's demo")}
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.app\\.capture\\.(on|offer)$|"));
rowDemos(function(key){if(/^D\.app\.capture\./.test(key)||/^tx:cap_/.test(key))return{wall:true,wait:600,act:function(){capDemo(/\.(card|rows)\b/.test(key)?"card":/selfie/.test(key)?"selfie":"postcard")},ring:".cap-sheet"}});
