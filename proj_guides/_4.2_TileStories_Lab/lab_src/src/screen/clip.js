/* A short clip to share (round The developer's notes, calls 225-226; the end's keepsakes: screen/capture.js), in the Lab a mock of its
   flow: What next?'s keepsakes gain A short clip; Record starts ten seconds of the wall as the phone sees it (a red dot and the seconds
   left; the visitor may point the phone around), then the preview (its first frame, its length) and Share, or Again. The Lab records
   nothing: its preview is the view's frame at the start, and Share hands only words to the share sheet's stand-in.
   Unity: the native screen recorder of the AR view without the UI (Android MediaProjection / iOS ReplayKit through a small plugin, or
   a RenderTexture to a video encoder), 10 s, the OS share sheet with the MP4. App › 1.3 › Capture and share › A short clip. */
["clip_chip","clip_title","clip_rec","clip_left","clip_stop","clip_again","clip_share","clip_mock","clip_shared"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
D.app.capture.clip=true;
/* the fixed rule: a clip is ten seconds (short enough to share, long enough for a sweep along the wall) */
var CLIP_RULES={seconds:10};
ui.clip=null;
function clipOn(){var v=D.app.capture.clip;return capOn()&&v!==false&&v!=="false"}
on("cap.chips",function(h){return clipOn()?h+compHtml("chip",{label:TXT("clip_chip"),icon:"play",attrs:' data-clip="open"'}):h});
/* the steps: ready, rec (the seconds counting down), preview, shared */
function clipOpen(){if(!clipOn())return false;ui.clip={step:"ready",left:CLIP_RULES.seconds,t:0,frame:"",shared:false};clipDraw();emit("clip.opened");return true}
function clipClose(){if(ui.clip)clearInterval(ui.clip.t);ui.clip=null;var e=ph.querySelector(".clip");if(e)e.remove()}
function clipRec(){var C=ui.clip;C.step="rec";C.left=CLIP_RULES.seconds;C.frame="";clipFrame().then(function(u){if(ui.clip===C){C.frame=u;if(C.step!=="rec")clipDraw()}});clipDraw();feedback("tap");emit("clip.rec");
  C.t=setInterval(function(){if(!ui.clip){return}C.left--;if(C.left<=0){clearInterval(C.t);C.step="preview";emit("clip.done")}clipDraw()},1000)}
/* the preview's frame: the wall as the phone sees it (the camera's picture and the world's layer), the Lab's stand-in for the recorded
   video's first frame; async (the picture is read from its file) */
// opts.camera: the camera's picture alone (no world layer: the glass's readability floor, components/ds-scenes.js)
function clipFrame(opts){var cam=document.getElementById("camera"),w=opts&&opts.camera?null:document.getElementById("world"),m=cam&&/url\(["']?([^"')]+)["']?\)/.exec(cam.style.backgroundImage||"");
  var bp=cam?cam.style.backgroundPosition.split(" ").map(parseFloat):[0,0],bs=cam?cam.style.backgroundSize.split(" ").map(parseFloat):[0,0];
  return(m?capImg(m[1]):Promise.resolve(null)).then(function(im){try{var cv=document.createElement("canvas");cv.width=ph.offsetWidth;cv.height=ph.offsetHeight;var c=cv.getContext("2d");
    var gm=opts&&opts.camera&&typeof camGeom==="function"?camGeom():null;if(im&&gm)c.drawImage(im,gm.ox,gm.oy,gm.dw,gm.dh);else if(im&&bs[0])c.drawImage(im,bp[0]||0,bp[1]||0,bs[0],bs[1]||bs[0]*im.naturalHeight/im.naturalWidth);if(w&&w.width)c.drawImage(w,0,0,cv.width,cv.height);return cv.toDataURL("image/png")}catch(e){return""}})}
function clipHtml(){var C=ui.clip,b=function(k,w,kind,ic){return compHtml("button",{label:TXT(w),kind:kind,size:"s",icon:ic,attrs:' data-clip="'+k+'"'})};
  if(C.step==="ready")return'<p class="clip-line '+compCls("type",["body"])+'">'+esc(fmt(TXT("clip_mock"),fmtNum(CLIP_RULES.seconds)))+'</p><div class="cap-acts">'+b("rec","clip_rec","main","play")+b("close","cap_not_now","soft")+'</div>';
  if(C.step==="rec")return'<div class="clip-rec" role="timer"><i class="clip-dot" aria-hidden="true"></i><b>'+esc(fmt(TXT("clip_left"),fmtNum(C.left)))+'</b></div><div class="cap-acts">'+b("stop","clip_stop","soft","stop")+'</div>';
  return'<div class="clip-prev">'+(C.frame?'<img alt="" src="'+C.frame+'">':"")+'<span class="clip-len">'+uiIcon("play")+' 0:'+(CLIP_RULES.seconds<10?"0":"")+esc(fmtNum(CLIP_RULES.seconds))+'</span></div>'+
    '<div class="cap-acts">'+b("share","clip_share","main","send")+b("again","clip_again","soft","again")+'</div>'+(C.shared?'<p class="cap-status '+compCls("type",["caption"])+'" role="status">'+TXH("clip_shared")+'</p>':"")}
function clipDraw(){var C=ui.clip,e=ph.querySelector(".clip");if(!C){if(e)e.remove();return}if(e)e.remove();var w=document.createElement("div");
  w.innerHTML=compHtml("panel",{kind:C.step==="rec"?"glass":"solid",hook:"clip clip--"+C.step,attrs:' role="dialog" aria-label="'+TXH("clip_title")+'" data-clipstep="'+C.step+'"',title:C.step==="rec"?"":TXT("clip_title"),html:clipHtml()});ph.appendChild(w.firstChild)}
/* Share: the phone's share sheet (the Lab hands words only: no video is made) */
function clipShare(){var C=ui.clip;if(!C)return Promise.resolve(null);var done=function(how){C.shared=how;clipDraw();emit("clip.shared",how);return how};
  if(navigator.share)return navigator.share({title:TXT("clip_title"),text:TXT("cap_wall")}).then(function(){return done("share")},function(){return done("cancelled")});return Promise.resolve(done("none"))}
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-clip]");if(!t)return;e.preventDefault();e.stopPropagation();var k=t.dataset.clip;
  if(k==="open"){clipOpen();return}if(!ui.clip)return;if(k==="rec"||k==="again"){if(ui.clip.t)clearInterval(ui.clip.t);clipRec();return}
  if(k==="stop"){clearInterval(ui.clip.t);ui.clip.step="preview";clipDraw();emit("clip.done");return}if(k==="share"){clipShare();return}if(k==="close")clipClose()},true);
on("startTour.before",function(){if(ui.clip)clipClose()});
on("screenChanged",function(){if(ui.clip&&ui.view!=="main")clipClose()});

/* ----- the Editor: App › 1.3 › Capture and share › A short clip ----- */
edPart("ap:clip",function(){return row("A short clip",pseg("D.app.capture.clip",["true","false"],["On","Off"]),"What next?'s keepsakes gain A short clip: Record (ten seconds of the wall as the phone sees it, never the buttons), the preview, Share or Again. The Lab plays the flow without a video. Unity: the native recorder (ReplayKit, MediaProjection) of the AR view, an MP4 to the share sheet.")});
function clipDemo(){if(G.on)stopTour();if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.view!=="main"){goScreen("main",{stop:"closed"});renderPhone(false)}clipOpen()}
rowDemos(function(key){if(key==="D.app.capture.clip"||/^tx:clip_/.test(key))return{wall:true,wait:300,act:function(){clipDemo()},ring:".clip"}});
