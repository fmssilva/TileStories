/* The postcard as a story (round The developer's notes, calls 225-226; the end's keepsakes: screen/capture.js): the postcard made, the
   visitor decorates it before sharing, as a phone's story editor does: stickers (a $0 set drawn in code: the ship, the ravens, a
   tile, a star, a heart; no mascot), words, and a finger brush (3 brushes, 6 colours from the theme), with Undo; Done puts the
   decorated picture in the sheet, then Share as before. Nothing uploaded; the decorated postcard is the visit's kept photo.
   App › 1.3 › Capture and share › The postcard as a story (On · Off; its stickers, brushes and colours read only).
   Unity PROPOSED: PostcardStoryEditor (a UI Toolkit panel over a RenderTexture: stickers as sprites, the brush strokes as a LineRenderer
   or a texture painted on the GPU, the words a TextElement), its items a list for Undo, flattened by ReadPixels for Share. */
["ps_open","ps_title","ps_undo","ps_done","ps_stickers","ps_words","ps_brush","ps_words_ph","ps_tap_hint","ps_brush_pen","ps_brush_marker","ps_brush_glow"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
D.app.capture.story=true;
/* the sticker set: path art in a 100 x 100 box (drawn, never fetched), each part its art colour */
var PS_ART={hull:[120,72,40],mast:[60,40,24],sail:[250,246,236],flag:[200,40,48],raven:[24,24,30],beak:[240,182,62],tin:[250,246,236],cobalt:[31,63,154],gold:[240,182,62],rose:[233,96,124]};
var PS_STICKERS={ship:[["M8 60 L92 60 L78 82 L22 82 Z","hull"],["M47 14 h5 v46 h-5 Z","mast"],["M53 18 L84 56 L53 56 Z","sail"],["M46 24 L20 56 L46 56 Z","sail"],["M52 10 L66 14 L52 18 Z","flag"]],
  ravens:[["M10 46 Q22 30 36 40 Q44 28 56 36 L50 42 Q42 58 22 54 Z","raven"],["M54 40 L62 38 L56 44 Z","beak"],["M44 74 Q56 58 70 68 Q78 56 90 64 L84 70 Q76 86 56 82 Z","raven"],["M88 68 L96 66 L90 72 Z","beak"]],
  tile:[["M6 6 H94 V94 H6 Z","tin"],["M6 6 H94 V14 H14 V86 H94 V94 H6 Z","cobalt"],["M86 14 V94 H94 V6 H86 Z","cobalt"],["M50 26 Q62 50 50 74 Q38 50 50 26 Z","cobalt"],["M26 50 Q50 38 74 50 Q50 62 26 50 Z","cobalt"]],
  star:[["M50 6 L62 38 L96 38 L68 58 L79 92 L50 72 L21 92 L32 58 L4 38 L38 38 Z","gold"]],
  heart:[["M50 88 L14 52 Q2 36 14 22 Q30 8 50 28 Q70 8 86 22 Q98 36 86 52 Z","rose"]]};
/* the brushes (widths on the 1080 px postcard) and the six colours: theme roles */
var PS_BRUSHES={pen:{w:8,a:1,glow:0},marker:{w:26,a:0.78,glow:0},glow:{w:12,a:1,glow:22}};
var PS_COLOURS=["--ts-accent","--ts-accent-2","--ts-status-0","--ts-status-2","--ts-ink","--ts-surface"];
ui.ps=null;
function psOn(){var v=D.app.capture.story;return v!==false&&v!=="false"}
/* a sticker drawn at (x, y), its size s (the box's side) */
function psSticker(c,id,x,y,s){var P=PS_STICKERS[id];if(!P)return;c.save();c.translate(x-s/2,y-s/2);c.scale(s/100,s/100);P.forEach(function(q){c.fillStyle=c32(PS_ART[q[1]],1);c.fill(new Path2D(q[0]))});c.restore()}
/* not an icon (a sticker, a picture made of shapes): drawn here, Unity a sprite */
function psStickerSvg(id){return'<svg viewBox="0 0 100 100" aria-hidden="true">'+PS_STICKERS[id].map(function(q){return'<path d="'+q[0]+'" fill="'+c32(PS_ART[q[1]],1)+'"/>'}).join("")+'</svg>'}
/* every item onto a canvas at scale k (k = 1: the postcard's own pixels) */
function psItems(c,items,k){items.forEach(function(it){if(it.kind==="sticker")psSticker(c,it.id,it.x*k,it.y*k,it.s*k);
  else if(it.kind==="words"){c.save();c.font="700 "+Math.round(64*k)+"px "+(themeVar("--ts-font-display")||"serif");c.textAlign="center";c.lineWidth=10*k;c.strokeStyle=c32([0,0,0],0.55);c.strokeText(it.text,it.x*k,it.y*k);c.fillStyle=it.col;c.fillText(it.text,it.x*k,it.y*k);c.restore()}
  else if(it.kind==="stroke"&&it.pts.length){var B=PS_BRUSHES[it.brush]||PS_BRUSHES.pen;c.save();c.globalAlpha=B.a;c.strokeStyle=it.col;c.lineWidth=B.w*k;c.lineCap="round";c.lineJoin="round";if(B.glow){c.shadowColor=it.col;c.shadowBlur=B.glow*k}
    c.beginPath();c.moveTo(it.pts[0][0]*k,it.pts[0][1]*k);it.pts.forEach(function(q){c.lineTo(q[0]*k,q[1]*k)});if(it.pts.length===1)c.lineTo(it.pts[0][0]*k+0.1,it.pts[0][1]*k);c.stroke();c.restore()}})}

/* ----- the story editor over the sheet ----- */
function psOpen(){var pic=ui.cap.pics.postcard;if(!pic||!pic.canvas||!psOn())return false;ui.ps={base:pic.canvas,items:[],tool:"sticker",sticker:"ship",brush:"pen",col:themeVar(PS_COLOURS[0]),text:"",drawing:null};psDraw();emit("ps.opened");return true}
function psClose(){ui.ps=null;var e=ph.querySelector(".ps");if(e)e.remove()}
function psTools(){var Q=ui.ps,b=function(k,on,label,inner){return'<button type="button" class="ps-t'+(on?" is-on":"")+'" '+k+' aria-pressed="'+!!on+'" aria-label="'+esc(label)+'">'+inner+'</button>'};
  var tabs=compHtml("segmented",{label:TXT("ps_title"),items:[TXT("ps_stickers"),TXT("ps_words"),TXT("ps_brush")],cur:["sticker","words","brush"].indexOf(Q.tool),attrs:[' data-pstool="sticker"',' data-pstool="words"',' data-pstool="brush"']});
  var cols='<div class="ps-cols">'+PS_COLOURS.map(function(v){var c=themeVar(v);return'<button type="button" class="ps-col'+(Q.col===c?" is-on":"")+'" data-pscol="'+esc(v)+'" aria-pressed="'+(Q.col===c)+'" aria-label="'+esc(v.replace("--ts-",""))+'" style="background:var('+v+')"></button>'}).join("")+'</div>';
  var row=Q.tool==="sticker"?'<div class="ps-row">'+Object.keys(PS_STICKERS).map(function(id){return b('data-psst="'+id+'"',Q.sticker===id,id,psStickerSvg(id))}).join("")+'</div>':
    Q.tool==="brush"?'<div class="ps-row">'+Object.keys(PS_BRUSHES).map(function(id){return b('data-psbr="'+id+'"',Q.brush===id,TXT("ps_brush_"+id),'<i class="ps-br ps-br--'+id+'"></i><small>'+TXH("ps_brush_"+id)+'</small>')}).join("")+'</div>'+cols:
    '<div class="ps-row">'+compHtml("field",{part:"input",inputHook:"ps-words",placeholder:TXT("ps_words_ph"),value:Q.text,attrs:' data-pswords="1" maxlength="40"'})+'</div>'+cols;
  return tabs+row+'<small class="ps-hint '+compCls("type",["caption"])+'">'+TXH("ps_tap_hint")+'</small>'}
function psDraw(){var Q=ui.ps,e=ph.querySelector(".ps");if(!Q){if(e)e.remove();return}var keep=e&&e.querySelector(".ps-stage canvas");if(e)e.remove();var w=document.createElement("div");
  w.innerHTML=compHtml("panel",{kind:"solid",bare:true,hook:"ps",attrs:' role="dialog" aria-label="'+TXH("ps_title")+'"',html:'<div class="cap-head"><b class="'+compCls("type",["title"])+'">'+TXH("ps_title")+'</b><span class="ps-acts">'+
    compHtml("button",{label:TXT("ps_undo"),kind:"soft",size:"s",attrs:' data-ps="undo"'+(Q.items.length?"":" disabled")})+compHtml("button",{label:TXT("ps_done"),kind:"main",size:"s",attrs:' data-ps="done"'})+'</span></div>'+
    '<div class="ps-stage"><canvas data-pscv="1"></canvas></div><div class="ps-tools">'+psTools()+'</div>'});ph.appendChild(w.firstChild);psPaint()}
/* the stage: the postcard and its items, at the stage's size */
function psPaint(){var Q=ui.ps,cv=ph.querySelector("[data-pscv]");if(!Q||!cv)return;var st=cv.parentNode,W=st.clientWidth||300,H=st.clientHeight||375,k=Math.min(W/Q.base.width,H/Q.base.height),dpr=Math.min(2,window.devicePixelRatio||1);
  cv.style.width=Math.round(Q.base.width*k)+"px";cv.style.height=Math.round(Q.base.height*k)+"px";cv.width=Math.round(Q.base.width*k*dpr);cv.height=Math.round(Q.base.height*k*dpr);Q.k=k;var c=cv.getContext("2d");c.setTransform(dpr,0,0,dpr,0,0);
  c.drawImage(Q.base,0,0,Q.base.width*k,Q.base.height*k);psItems(c,Q.items.concat(Q.drawing?[Q.drawing]:[]),k)}
/* a point on the stage in the postcard's own pixels */
function psAt(e){var cv=ph.querySelector("[data-pscv]"),r=cv.getBoundingClientRect(),Q=ui.ps;return[(e.clientX-r.left)/r.width*Q.base.width,(e.clientY-r.top)/r.height*Q.base.height]}
function psAdd(it){ui.ps.items.push(it);psDraw();emit("ps.item",it.kind)}
ph.addEventListener("pointerdown",function(e){var Q=ui.ps;if(!Q||!e.target.closest||!e.target.closest("[data-pscv]"))return;e.preventDefault();var q=psAt(e);
  if(Q.tool==="brush"){Q.drawing={kind:"stroke",brush:Q.brush,col:Q.col,pts:[q]};e.target.setPointerCapture&&e.target.setPointerCapture(e.pointerId);psPaint();return}
  if(Q.tool==="sticker"){psAdd({kind:"sticker",id:Q.sticker,x:q[0],y:q[1],s:200});return}
  if(Q.tool==="words"&&String(Q.text).trim())psAdd({kind:"words",text:String(Q.text).trim(),x:q[0],y:q[1],col:Q.col})},true);
ph.addEventListener("pointermove",function(e){var Q=ui.ps;if(!Q||!Q.drawing)return;Q.drawing.pts.push(psAt(e));psPaint()},true);
ph.addEventListener("pointerup",function(){var Q=ui.ps;if(!Q||!Q.drawing)return;var d=Q.drawing;Q.drawing=null;psAdd(d)},true);
ph.addEventListener("input",function(e){var t=e.target;if(t.dataset&&t.dataset.pswords&&ui.ps)ui.ps.text=t.value},true);
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-ps],[data-pstool],[data-psst],[data-psbr],[data-pscol]");if(!t||!ui.ps&&!t.dataset.ps)return;e.preventDefault();e.stopPropagation();var d=t.dataset,Q=ui.ps;
  if(d.ps==="open"){psOpen();return}if(!Q)return;if(d.ps==="undo"){Q.items.pop();psDraw();emit("ps.undo");return}if(d.ps==="done"){psDone();return}
  if(d.pstool){Q.tool=d.pstool;psDraw();return}if(d.psst){Q.sticker=d.psst;psDraw();return}if(d.psbr){Q.brush=d.psbr;psDraw();return}if(d.pscol){Q.col=themeVar(d.pscol);psDraw()}},true);
/* Done: the items flattened onto the postcard; the sheet shows it and shares it */
function psDone(){var Q=ui.ps;if(!Q)return null;var cv=document.createElement("canvas");cv.width=Q.base.width;cv.height=Q.base.height;var c=cv.getContext("2d");c.drawImage(Q.base,0,0);psItems(c,Q.items,1);
  var url="";try{url=cv.toDataURL("image/png")}catch(e){url=""}ui.cap.pics.postcard={url:url,w:cv.width,h:cv.height,at:Date.now(),canvas:cv,story:Q.items.length};captureKeep(ui.cap.kept,"photo",{kind:"postcard",url:url});
  var n=Q.items.length;psClose();capDraw();emit("ps.done",n);return n}
/* the sheet's Make it your story (the postcard only) */
on("cap.acts",function(h,k){return k==="postcard"&&psOn()?h+compHtml("button",{label:TXT("ps_open"),kind:"soft",size:"s",icon:"sparkles",attrs:' data-ps="open"'}):h});
on("screenChanged",function(){if(ui.ps&&ui.view!=="main")psClose()});

/* ----- the Editor: App › 1.3 › Capture and share › The postcard as a story ----- */
edPart("ap:capstory",function(){return fo("ap:capstory",'The postcard as a story <span class="sub">· stickers, words and a finger brush before Share</span>',null,function(){
  return row("The postcard as a story",pseg("D.app.capture.story",["true","false"],["On","Off"]),"On: the postcard's sheet gains Make it your story: stickers, words and a finger brush, Undo, then Done and Share. Off: the postcard is shared as made.")+
    rowRo("Its stickers",Object.keys(PS_STICKERS).join(" · "),"A $0 set drawn in code: the ship and the ravens (Lisbon's arms), a tile, a star, a heart. Never the mascot (a fixed rule: the visitor's story is theirs).")+
    rowRo("Its brushes and colours",Object.keys(PS_BRUSHES).join(" · ")+" · 6 colours: "+PS_COLOURS.map(function(v){return v.replace("--ts-","")}).join(", "),"The theme's roles, so every style and mode has its own six.")+
    row("Try",'<button class="ubtn sm" type="button" data-pstry="1">Make it a story</button>',"Makes the postcard on the preview phone and opens its story editor.")},3)});
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-pstry]");if(!t)return;e.preventDefault();e.stopPropagation();psDemo()},true);
function psDemo(){capDemo("postcard");return twUntil(function(){return ui.cap.pics.postcard&&!ui.cap.busy},20000).then(function(){psOpen()})}
rowDemos(function(key){if(key==="D.app.capture.story"||/^tx:ps_/.test(key))return{wall:true,wait:2500,act:function(){psDemo()},ring:".ps|.cap-sheet"}});
