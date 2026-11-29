/* The visit card (round P10.10, study _4.5 §4 (E) E7; the rules: screen/capture-plan.js visitCardModel; shown and shared by
   screen/capture.js). One card the visitor keeps, every profile:
   - the time ("Tour complete · 28 min", What next?'s header words) and the wall's name;
   - the wall strip with the path AS WALKED (the route state's walked log, never the plan): each place numbered in the order walked, the
     legs between them; a detour dashed; a stop walked to again keeps its new number; a skipped stop is not drawn;
   - the places seen (n of the wall's, the first names; fewer at text L);
   - Fun: the album's stamps this visit (the route's, the medals, the places); Expert: the visit's quiz score (only when one was played);
   - the photo (the postcard or the selfie) when one was taken; the credit line (always).
   It follows the four looks (the theme's surface, ink and accent; the tiles' glaze inverted in Dark) and text L (larger words, fewer
   names). Unity: VisitCardView (PROPOSED), a UI Toolkit panel rendered to a RenderTexture (PanelSettings.targetTexture), ReadPixels to
   a PNG. */
/* the card's model for this visit (the route just walked, else the tour just played) */
function vcModelNow(){var v=capVisitNow(),R=capCfg().rows||{},aud=audienceNow(),q=v.quiz&&+v.quiz.n>0?v.quiz:G.te&&G.te.quiz||null;
  return visitCardModel({walked:v.walked,known:capKnown(),of:youPlaces().length||(D.wall.pois||[]).length,aud:aud,stamps:aud==="fun"?vcStamps(v):[],quiz:q,minutes:capMinutes(v),
    photo:!!ui.cap.kept.photo,rows:R,textL:capTextL(),stories:typeof stVisitStories==="function"?stVisitStories():[],storiesOf:typeof stShelfCount==="function"?stShelfCount():0,city:typeof gwLaterNames==="function"?gwLaterNames():[]})}
/* Fun's stamps this visit: the album's marks held (the route's, the medals, the sets'), then the places walked that are found */
function vcStamps(v){var out=[],seen={};try{albumStamps().forEach(function(it){if(albumItemGot(it))out.push({entry:it.entry,glyph:albumMarkGlyph(it)})})}catch(e){}
  (v.walked||[]).forEach(function(w){var p=placeById(w.id);if(!p||seen[w.id]||!albumFound(w.id))return;seen[w.id]=1;var sym=p&&wallCat(p).symbol;out.push({entry:w.id,glyph:UI_ICONS[sym]?sym:"pin"})});return out}
/* an icon of the visitor's UI drawn on the canvas (its 24-unit path stroked), at x, y, s px */
function vcIcon(c,k,x,y,s,col){c.save();c.translate(x,y);c.scale(s/24,s/24);c.strokeStyle=col;c.lineWidth=2;c.lineCap="round";c.lineJoin="round";c.stroke(uiIconPath(k));c.restore()}
/* the card drawn: a canvas CAP_W x CAP_H */
/* (drawn on a tall sheet, then cut to its content: at least 4:5, longer when text L needs the room; the credit line at its foot) */
function vcRender(M){var cv=document.createElement("canvas");cv.width=CAP_W;cv.height=CAP_H*2;var c=cv.getContext("2d"),dark=capDark(),k=capTextL()?1.2:1,X=72,W=CAP_W-2*X,ink=capCol("--ts-ink"),ink2=capCol("--ts-ink-2"),acc=capCol("--ts-accent"),accT=capCol("--ts-accent-text");
  c.fillStyle=capCol("--ts-surface");c.fillRect(0,0,CAP_W,cv.height);for(var i=0;i*48<CAP_W;i++)capTile(c,i*48,0,48,dark);
  var photo=M.rows.indexOf("photo")>=0&&ui.cap.kept.photo?ui.cap.kept.photo.url:"";
  return Promise.all([capImg(curWall().img()),photo?capImg(photo):Promise.resolve(null)]).then(function(r){var im=r[0],ph0=r[1],y=128;
    c.fillStyle=accT;capText(c,TXT("cap_wall").toUpperCase(),X,y,W,"600",26*k,"--ts-font-body");y+=70*k;
    if(M.rows.indexOf("time")>=0){c.fillStyle=ink;capText(c,fmt(TXT("te_done"),fmt(TXT("guide_duration"),fmtNum(M.minutes))),X,y,W,"600",60*k,"--ts-font-display");y+=44*k}
    // the wall strip and the path as walked
    if(M.rows.indexOf("strip")>=0&&im){var pl=D.wall.plane,bh=Math.round(Math.min(170,W*im.naturalHeight/im.naturalWidth*2.2)),sy=y+86,srcH=Math.min(im.naturalHeight,im.naturalWidth*bh/W);
      c.save();capRound(c,X,sy,W,bh,14);c.clip();c.drawImage(im,0,(im.naturalHeight-srcH)*0.62,im.naturalWidth,srcH,X,sy,W,bh);c.fillStyle=c32(CAP_ART.night,0.18);c.fillRect(X,sy,W,bh);c.restore();
      var px=function(p){return X+Math.max(0,Math.min(1,p.x/pl.w))*W},ly0=sy-10,dots=M.path.map(function(p){return{p:p,x:px(p),y:ly0}});
      // two places close along the wall: the later dot stands above the earlier (both numbers read)
      dots.forEach(function(d,j){dots.slice(0,j).forEach(function(e){if(Math.abs(e.x-d.x)<44*k&&Math.abs(e.y-d.y)<8)d.y=e.y-46*k})});
      // the legs: an arc over the strip from each place to the next (a detour's dashed)
      c.lineWidth=5;c.lineCap="round";dots.forEach(function(d,j){if(!j)return;var a=dots[j-1],mx=(a.x+d.x)/2,hgt=Math.min(70,18+Math.abs(d.x-a.x)*0.25);c.setLineDash(d.p.how==="detour"||a.p.how==="detour"?[12,12]:[]);
        c.strokeStyle=d.p.how==="detour"?ink2:acc;c.beginPath();c.moveTo(a.x,a.y);c.quadraticCurveTo(mx,Math.min(a.y,d.y)-hgt*2,d.x,d.y);c.stroke()});c.setLineDash([]);
      dots.forEach(function(d){var r=22*k;c.fillStyle=d.p.how==="detour"?capCol("--ts-surface"):acc;c.strokeStyle=d.p.how==="detour"?ink2:capCol("--ts-surface");c.lineWidth=4;c.beginPath();c.arc(d.x,d.y,r,0,Math.PI*2);c.fill();c.stroke();
        c.fillStyle=d.p.how==="detour"?ink2:capCol("--ts-on-accent");capText(c,fmtNum(d.p.n),d.x,d.y+9*k,r*1.8,"700",24*k,"--ts-font-body","center")});
      // its legend
      var gy=sy+bh+44*k;c.fillStyle=ink2;c.strokeStyle=acc;c.lineWidth=5;c.beginPath();c.moveTo(X,gy-9);c.lineTo(X+44,gy-9);c.stroke();capText(c,TXT("cap_path"),X+58,gy,W/2-70,"400",24*k,"--ts-font-body");
      if(M.path.some(function(p){return p.how==="detour"})){c.strokeStyle=ink2;c.setLineDash([10,10]);c.beginPath();c.moveTo(X+W/2,gy-9);c.lineTo(X+W/2+44,gy-9);c.stroke();c.setLineDash([]);capText(c,TXT("cap_detour"),X+W/2+58,gy,W/2-70,"400",24*k,"--ts-font-body")}
      y=gy+34*k;vcLast.strip={dots:dots.map(function(d){return{id:d.p.id,n:d.p.n,how:d.p.how,x:Math.round(d.x)}})}}
    // the places seen (left), the photo (right)
    var colW=photo&&ph0?W*0.54:W,ty=y+64*k;
    if(M.rows.indexOf("places")>=0){c.fillStyle=ink;capText(c,fmt(TXT("cap_places"),fmtNum(M.seen.length),fmtNum(M.of)),X,ty,colW,"600",44*k,"--ts-font-display");ty+=58*k;c.fillStyle=ink2;
      M.names.forEach(function(id){var p=placeById(id);capText(c,"· "+(p?L(p.name):id),X,ty,colW,"400",28*k,"--ts-font-body");ty+=42*k});if(M.more){capText(c,fmt(TXT("cap_more"),fmtNum(M.more)),X,ty,colW,"400",28*k,"--ts-font-body");ty+=42*k}}
    if(photo&&ph0){var fw=W*0.4,fh=fw*ph0.naturalHeight/ph0.naturalWidth,fx=X+W-fw,fy=y+30;c.save();c.translate(fx+fw/2,fy+fh/2);c.rotate(0.05);c.shadowColor=c32(CAP_ART.night,0.3);c.shadowBlur=22;c.shadowOffsetY=8;
      c.fillStyle=c32(CAP_ART.white,1);c.fillRect(-fw/2-10,-fh/2-10,fw+20,fh+20);c.shadowColor="transparent";c.drawImage(ph0,-fw/2,-fh/2,fw,fh);c.restore();ty=Math.max(ty,fy+fh+20)}
    // round 80 % Stories (P8): Your stories: how many of the wall's stories were heard, the first names (the first one starred: the one to remember)
    if(M.rows.indexOf("stories")>=0){ty=Math.max(ty,y+64*k)+30*k;c.fillStyle=accT;capText(c,TXT("cap_stories").toUpperCase(),X,ty,W,"600",26*k,"--ts-font-body");ty+=50*k;c.fillStyle=ink;
      capText(c,fmt(TXT("cap_stories_n"),fmtNum(M.storiesN),fmtNum(M.storiesOf)),X,ty,W,"600",40*k,"--ts-font-display");ty+=50*k;c.fillStyle=ink2;
      M.stories.forEach(function(st,i){capText(c,(i?"· ":"★ ")+st.name,X,ty,W,i?"400":"600",28*k,"--ts-font-body");ty+=42*k});vcLast.stories={n:M.storiesN,of:M.storiesOf,names:M.stories.map(function(x){return x.name})}}
    // round 80 % · The map (M11): To see in the city: the places saved for later, each with its pin
    if(M.rows.indexOf("city")>=0){ty=Math.max(ty,y+64*k)+30*k;c.fillStyle=accT;capText(c,TXT("cap_city").toUpperCase(),X,ty,W,"600",26*k,"--ts-font-body");ty+=50*k;c.fillStyle=ink;
      M.city.forEach(function(q){vcIcon(c,"pin",X,ty-26*k,30*k,ink);capText(c,q.name,X+42*k,ty,W-42*k,"600",30*k,"--ts-font-body");ty+=44*k});vcLast.city={n:M.cityN,names:M.city.map(function(x){return x.name})}}
    // Fun's stamps, or Expert's quiz score
    ty+=30*k;
    if(M.rows.indexOf("stamps")>=0){c.fillStyle=accT;capText(c,TXT("cap_stamps").toUpperCase(),X,ty,W,"600",26*k,"--ts-font-body");ty+=30*k;var sr=44*k,gap=16;
      M.stamps.forEach(function(s,j){var cx=X+sr+j*(2*sr+gap);if(cx+sr>X+W)return;c.fillStyle=capCol("--ts-surface");c.strokeStyle=acc;c.lineWidth=5;c.beginPath();c.arc(cx,ty+sr,sr,0,Math.PI*2);c.fill();c.stroke();
        c.setLineDash([4,6]);c.lineWidth=2;c.beginPath();c.arc(cx,ty+sr,sr-9,0,Math.PI*2);c.stroke();c.setLineDash([]);vcIcon(c,s.glyph,cx-sr*0.5,ty+sr*0.5,sr,acc)});ty+=2*sr+20}
    if(M.rows.indexOf("score")>=0&&M.quiz){c.fillStyle=accT;capText(c,TXT("cap_quiz").toUpperCase(),X,ty,W,"600",26*k,"--ts-font-body");ty+=96*k;c.fillStyle=ink;
      var sw=capText(c,fmtNum(M.quiz.right)+" / "+fmtNum(M.quiz.n),X,ty,W,"600",96*k,"--ts-font-display");c.font=capFont("600",sw,"--ts-font-display");var tx=X+c.measureText(fmtNum(M.quiz.right)+" / "+fmtNum(M.quiz.n)).width+20;
      c.fillStyle=ink2;capText(c,TXT("cap_quiz_of"),tx,ty,X+W-tx,"400",30*k,"--ts-font-body");ty+=30}
    // the credit line, always, at the foot of the card cut to its content
    var Hh=Math.max(CAP_H,Math.round(ty+70+40*k)),out=document.createElement("canvas");out.width=CAP_W;out.height=Hh;var o=out.getContext("2d");o.drawImage(cv,0,0);
    o.fillStyle=ink2;capText(o,TXT("cap_credit"),X,Hh-56,W,"400",23*k,"--ts-font-body");vcLast.rows=M.rows.slice();vcLast.h=Math.round(ty);vcLast.H=Hh;return out})}
/* what the last card drew (the tests and the print read it) */
var vcLast={};
