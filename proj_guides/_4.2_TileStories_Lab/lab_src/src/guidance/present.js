/* Guidance, the look (_3.8 section 4): a tip is one bubble (the dock's paper, 7:1 words, at most 2 lines, a tail to the mascot). Its
   target: the nearest marker (Tap a marker), the point in the middle (A tour of {point}, and Azu's remark on a point, {point} in the
   middle, whose bubble ends with a › to say a tap does more): the mascot goes beside it (a 0.45 s arc hop) and points, Tap a marker's
   ring circles the marker (one soft pulse, then still); the ✦ (Ask about the view, The ✦): Azu stays beside it and lifts its arm to it
   (point-gb; the guide's Azu in a tour, the 3D model, G.pointTo), a ring round the ✦ for Ask about the view; under Reduce Motion the
   arm stays down (the words only). Placed by a small solver: the side with room, never over its target, the words on the wall, the ✦,
   the bar or the block being told; the service asks it first (gdCovers) so a tip that would cover its target never starts. A spoken tip
   (Content, once the guide has been heard this visit) lights the word being said. Reduce Motion: no hop (Azu is there), a still ring.
   Mascot Off (Guide button = ✦ only, or Mascot > Character = Off): a plain bubble at the target, no character. The bubble's controls
   (_3.8 section 3.4): a tap does its action (Ask about the view opens, the tour starts, or it closes: acted); a swipe away dismisses
   it; a long press asks Fewer like this? (Fewer: its group rests for the visit; Keep: the tip again). The ×10 chip of the Editor's
   demos lives here too (gdChip). Unity: the bubble a 9-slice VisualElement (USS transitions on scale and opacity, its tail a rotated
   child), placed by the same solver on worldBound; the mascot's hop a translate tween (DOTween) on its element, the point the 3D
   model's Animator point clip (the Lab's still picture leans and shows a small pointer, or lifts its arm to the ✦); the rings
   VisualElements with a border radius and two borders (USS), the pulse a USS transition on scale; the marker's screen point from
   RuntimePanelUtils.CameraTransformWorldToPanel; the word lit by TextElement.PostProcessTextVertices (the read-along's tint); the
   swipe and the long press a PointerManipulator (PointerDown / Move / Up, a 0.6 s schedule.Execute for the hold), the swipe's exit a
   translate tween.
   Round 7: a Moment (Fun › Moments) is Azu's own look, unchanged: Azu walks to the middle with its prop and asks for one tap
   (mascot/play.js's azMoment, its words the item's Says); no bubble of the guidance. Unity: the prop and Azu's reactions are the Rive
   file's states (drink, eat), the bubble as every tip's. A tap on the treasure hunt's invitation (or its chip, Start the hunt) opens Ask
   about the view and starts its hunt (camAsk's own, no copy). */
var GD_RING=36,GD_GUT=12,GD_SWIPE=40,GD_HOLD=600,GD_TIP=9;
/* the mascot's figure (round 19): the drawn part of what shows, by its alpha: the live 3D canvas where Azu acts (P8.0: its drawing buffer
   is kept; measured at most every 200 ms, it moves) or the still image (measured once a picture), both object-fit: contain, their
   transparent margins left out; else its drawing's box; its head: the figure's top 40 %, its middle 60 % wide. Unity: the mascot
   prefab's head anchor (a child Transform), projected to the panel */
var GD_FIG={},GD_FIG_AT=0;
function gdFigPx(src,w,h){var c=document.createElement("canvas");c.width=w;c.height=h;var x=c.getContext("2d");x.drawImage(src,0,0);var d=x.getImageData(0,0,w,h).data,l=1e9,t=1e9,rr=-1,b=-1;
  for(var y=0;y<h;y++)for(var q=0;q<w;q++)if(d[(y*w+q)*4+3]>40){if(q<l)l=q;if(q>rr)rr=q;if(y<t)t=y;if(y>b)b=y}return rr<0?null:{l:l/w,t:t/h,r:(rr+1)/w,b:(b+1)/h,a:w/h}}
function gdFigure(az){var cv=az&&az.querySelector("canvas.az3d"),i=!cv&&az&&az.querySelector(".azstill"),e=cv||i||az&&az.querySelector("svg,canvas")||az;if(!e)return null;var r=gdPR(e);if(!i&&!cv)return r;
  var k=cv?"az3d":i.currentSrc||i.src,f=GD_FIG[k],now=performance.now();if(cv&&now-GD_FIG_AT>200)f=null;
  if(!f&&(cv||i.naturalWidth)){try{f=GD_FIG[k]=cv?gdFigPx(cv,cv.width,cv.height):gdFigPx(i,i.naturalWidth,i.naturalHeight)}catch(e2){fileOnlyNotice();f=GD_FIG[k]={l:0,t:0,r:1,b:1,a:1}}if(cv)GD_FIG_AT=now}
  if(!f)return r;var W=r.r-r.l,H=r.b-r.t,s=Math.min(W/f.a,H),dw=s*f.a,dh=s,ox=r.l+(W-dw)/2,oy=r.t+(H-dh)/2;return{l:ox+f.l*dw,t:oy+f.t*dh,r:ox+f.r*dw,b:oy+f.b*dh}}
function gdHeadOf(F){var w=F.r-F.l,h=F.b-F.t;return{l:F.l+w*.2,r:F.r-w*.2,t:F.t,b:F.t+h*.4}}
/* the figure's place inside the mascot's box at home (no translate), for the solver's candidate places */
function gdFigRel(az,home){var a=gdPR(az),f=gdFigure(az)||a;return{l:f.l-a.l,t:f.t-a.t,w:f.r-f.l,h:f.b-f.t}}
G.gd.az=null;
function gdPR(el){var pr=ph.getBoundingClientRect(),q=pr.height/ph.offsetHeight,r=el.getBoundingClientRect();return{l:(r.left-pr.left)/q,t:(r.top-pr.top)/q,r:(r.right-pr.left)/q,b:(r.bottom-pr.top)/q}}
function gdBox(l,t,w,h){return{l:l,t:t,r:l+w,b:t+h}}
function gdOver(a,b){var x=Math.min(a.r,b.r)-Math.max(a.l,b.l),y=Math.min(a.b,b.b)-Math.max(a.t,b.t);return x>0&&y>0?x*y:0}
function gdSeen(e){return e&&e.getClientRects().length>0&&getComputedStyle(e).visibility!=="hidden"}
/* the mascot beside the ✦, when there is one to show (Mascot Off: none) */
function gdMascot(){return gbAzu()?ph.querySelector(".azfab"):null}
/* round 15b, the developer (2026-11-11, 2026-11-12): any guide bubble with no Azu beside it is signed by a small ✦ in its top-left corner
   (Mascot Off; Guide button = ✦ only with the mascot on), so a bubble with no voice and no Azu still says who speaks; not a tap target, it
   covers no word (the words start after it). With Azu shown (beside the ✦, or the guide's Azu in a tour), nothing changes. Unity: a child
   VisualElement of the bubble (position absolute, the ✦ sprite, picking-mode Ignore), the label's padding-left past it */
function gdSign(){return gdMascot()||G.on&&ph.querySelector(".mascot")?"":'<i class="gdsign" aria-hidden="true">'+uiIcon("sparkles","fill")+'</i>'}
/* what a tip must keep clear of: the words on the wall (marker and point names, Azu's remark), the markers, the ✦, the bar, the preview
   bar, and during a tour the block being told */
function gdObstacles(){var out=[];
  ph.querySelectorAll("#wall .mk b,.campins .cpin b,.azbub").forEach(function(e){if(gdSeen(e))out.push({b:gdPR(e),w:6,text:1})});
  ph.querySelectorAll("#wall .mk span,.campins .cpin i").forEach(function(e){if(gdSeen(e))out.push({b:gdPR(e),w:4})});
  ["#navbar",".gbtn",".gb-pause"].forEach(function(s){var e=ph.querySelector(s);if(gdSeen(e))out.push({b:gdPR(e),w:4})});
  var gf=scr.querySelector(".gfocus");if(G.on&&gdSeen(gf))out.push({b:gdPR(gf),w:8,told:1});return out}
/* an item's target on the screen: its point, the box the bubble and Azu keep clear of, and whether Azu goes beside it */
/* the ✦'s wrap: outside a tour, or (a pull in a tour) the one above the dock */
/* round 6: Mascot goes Beside it or Walks to it: Azu leaves the ✦ for its place beside the target */
function gdGoes(it){return it.goes==="beside"||it.goes==="walk"}
function gdGbWrap(){return ph.querySelector(".gbtn-wrap:not(.intour)")||(G.on?ph.querySelector(".gbtn-wrap.intour"):null)}
/* a point of the wall on the screen (its item's own point, else the one in the middle) */
function gdPointNow(it){var c=gdCentral();if(c&&(!it.point||c.id===it.point))return c;if(typeof camView!=="function")return c;var p=camView().pois.filter(function(x){return x.id===it.point})[0];
  return p?{id:p.id,name:p.name,x:p.x,y:p.y,middle:p.where==="middle"}:c}
function gdTarget(it){var Pl=it.about==="marker"?gdMarker():it.about==="middle"?gdCentral():it.about==="point"?gdPointNow(it):null;
  if(Pl)return{x:Pl.x,y:Pl.y,name:Pl.name,box:gdBox(Pl.x-GD_RING,Pl.y-GD_RING,2*GD_RING,2*GD_RING),beside:true};
  if(it.about==="gbtn"){var w=gdGbWrap(),g=w&&w.querySelector(".gbtn");if(!gdSeen(g))return null;var B=gdPR(g);return{x:(B.l+B.r)/2,y:(B.t+B.b)/2,name:"the ✦",rect:B,box:{l:B.l-6,t:B.t-6,r:B.r+6,b:B.b+6},beside:false}}
  /* round 9: the guide's Pause in a tour (the dock's ⏸ at Mini or Peek, the ✦'s at Compact) */
  if(it.about==="pause"){var pz=gdPauseEl();if(!pz)return null;var Bp=gdPR(pz);return{x:(Bp.l+Bp.r)/2,y:(Bp.t+Bp.b)/2,name:"the guide's Pause",rect:Bp,box:{l:Bp.l-6,t:Bp.t-6,r:Bp.r+6,b:Bp.b+6},beside:false}}
  return null}
function gdPauseEl(){var l=['.gdock .gd-mini [data-g="pause"]','.gdock .gd-ctl [data-g="pause"]','.gb-pause[data-g="pause"]'];for(var i=0;i<l.length;i++){var e=ph.querySelector(l[i]);if(gdSeen(e)&&e.getBoundingClientRect().height>0)return e}return null}
/* the bubble's words: plain, or one span a word when it is spoken (the word being said is lit) */
function gdWords(t){return String(t).split(/(\s+)/).map(function(w){return/^\s*$/.test(w)?w:'<span class="gdw">'+esc(w)+'</span>'}).join("")}
/* the bubble's chip: How does this work?'s Open a card (cta), or the item's Button (round 6: Show me / Start the tour / Open the card / Ask
   about the view); with Tips stay until I tap them (or On screen for: Until tapped) a dismiss button, so the visitor can close it without acting */
function gdBtnOf(it){var a=it&&it.button&&it.button!=="none"&&ACTION[it.button];return!it?null:it.cta?{word:it.cta,act:"card"}:a?{word:it.btnWord||a.word,act:it.button}:null}
/* the guide's own actions (round L2c, the one registry, scope guide): Show me (the tip's gesture on its target, or How does this work?
   when it has none) and Start the hunt (Ask about the view's treasure hunt); a tip's Button picks them as it picks the card, the tour, Ask */
actionDef("show",{name:"Show me (the tip's gesture on its target)",icon:"try",word:"gd_btn_show",scopes:["guide"],run:function(){var f=G.gd.ctaFrom||{};
  if(f.M)setTimeout(function(){gdShowMe(f.it,f.M)},motionOf("travel")!=="play"?0:180);else gdWalk("Show me");return true}});
actionDef("hunt",{name:"Start the hunt (Ask about the view's treasure hunt)",icon:"search",word:"gd_btn_hunt",scopes:["guide"],run:function(id,why){gdHuntGo(why||"the tip's button");return true}});
function gdStays(c){return!!c&&!c.pull&&!c.cue&&(c.item.onScreen==="tap"||!!gdPrefs().stay)}
function gdBubHtml(c){var bt=gdBtnOf(c.item),cta=bt?'<button type="button" class="gdcta" data-gdcta="'+bt.act+'">'+TXH(bt.word)+'<span aria-hidden="true">&#8250;</span></button>':"";
  /* round 17: the invitation to continue a kept place has its second way: Start again */
  if(c.slots&&c.slots.cont!=null&&c.item.tap==="tour")cta+='<button type="button" class="gdcta" data-gdcta="again">'+TXH("sv_again")+'<span aria-hidden="true">&#8250;</span></button>';
  var x=gdStays(c)?'<button type="button" class="gdx" data-gdx="1" aria-label="'+TXH("gd_dismiss")+'"><span aria-hidden="true">&#10005;</span></button>':"";
  var less=gdLessOn(c)?'<button type="button" class="gdless gdless--'+D.guidance.lessLook+'" data-gdless="1" aria-haspopup="true">'+gdLessBox()+TXH(gdLessWord())+'</button>':"";
  return gdSign()+'<button type="button" data-gdbub="1">'+gdWordsHtml(c)+'</button>'+less+cta+x+'<i class="gdtail"></i>'}
/* the words' button's content: the line (one span a word when spoken) and, on a tip with Show less, the link's place at the end of the
   words' row: a spacer the link's own width (its word, hidden: present.css .gdlessgap), so the row breaks before it only when it is
   full; gdLessAt lays the link on it. The spacer holds no text (the button's words stay the line alone) */
function gdWordsHtml(c){return(c.spoken?gdWords(c.text):esc(c.text))+(gdLessOn(c)?'<span class="gdlessgap gdless--'+D.guidance.lessLook+'" aria-hidden="true" data-w="'+TXH(gdLessWord())+'">'+gdLessBox()+'</span>':"")}
/* Show less's look (Guide › 7.4 › Overall › Show less look, call 49 b): a checkbox "Fewer tips" (box, the default), a small outlined
   button or a link (both "Show less"); its words in Languages & Terms (gd_less_box, gd_less) */
function gdLessWord(){return D.guidance.lessLook==="box"?"gd_less_box":"gd_less"}
function gdLessBox(){return D.guidance.lessLook==="box"?'<i class="gdless__box"></i>':""}
/* ----- Show less (merge P3.5b7, call 33 f; on the words' row, P3.5b7b, call 44 a): an App tip (how to use the app, never Content's or
   Fun's, never a cue) carries its own small control at the end of its words' last line (call 49 b), in its look (gdLessWord); a tap
   opens the Tips levels in the bubble (All · Essentials only · Off, the current one marked), the same value Settings › The guide › Tips
   writes (gdTipsSet); never in the first pages; on a tip the visitor asked for (How does this work?, a tap on Azu) only when "On help
   the visitor asked for" is On (D.guidance.lessOnAsked, Off by default). Its text is smaller and quieter than the words. Its tap area is
   its own (gdLessAt): from the control to the words' right and bottom edges and on past them until it is the touch target, up to
   just under the middle of the line above (no line above: the bubble's top), so it never covers a word's middle, and the bubble is as tall as without it whenever it fits on the words' last line. Unity: a VisualElement
   (a Toggle, a small Button or a <link> run) laid after the words' Label's last line (its rect from the text layout), its picking rect
   the same area; the tap swaps the bubble's content for a SegmentedControl ----- */
function gdLessOn(c){return!!c&&D.guidance.showLess!==false&&!c.cue&&(!c.asked||D.guidance.lessOnAsked)&&c.item.kind==="app"&&(c.item.form==="tip"||c.item.form==="invitation")}
// Lay Show less on its place: over its spacer in the words (offsets in the bubble, unscaled); a spacer that wrapped to a row of its own
// starts that row at the words' left edge (its word space is a margin: no space before a row's first word)
function gdLessAt(b){var l=b.querySelector(".gdless"),s=b.querySelector(".gdlessgap");if(!l||!s)return;var w=s.parentElement,ws=getComputedStyle(w),x0=w.offsetLeft+(parseFloat(ws.paddingLeft)||0),
    ml=parseFloat(getComputedStyle(s).marginLeft)||0,x=s.offsetLeft,lx=x-ml<=x0+1?x0:x,lh=parseFloat(ws.lineHeight)||s.offsetHeight;
  l.style.left=lx+"px";l.style.top=s.offsetTop+"px";
  /* its tap area (present.css's ::before), never over a word's middle: up to 1 px under the middle of the line above (with no line above,
     to the bubble's top edge: its padding holds no word); right and down to the words' edges, and on past them until it is the touch target tall and wide */
  var tt=parseFloat(getComputedStyle(l).getPropertyValue("--ts-touch-target"))||0,top=s.offsetTop-w.offsetTop-(parseFloat(ws.paddingTop)||0),up=top>lh/2?lh/2-1:s.offsetTop,
    rt=Math.max(0,w.offsetLeft+w.offsetWidth-lx-l.offsetWidth,tt-l.offsetWidth),dn=Math.max(0,w.offsetTop+w.offsetHeight-s.offsetTop-l.offsetHeight,tt-up-l.offsetHeight);
  l.style.setProperty("--less-r",rt+"px");l.style.setProperty("--less-d",dn+"px");l.style.setProperty("--less-u",Math.max(0,up)+"px")}
function gdLessOpen(){var c=G.gd.cur,b=ph.querySelector(".gdbub:not(.gd-out)");if(!c||!b)return false;var cur=gdPrefs().tips;
  c.ask=true;c.askUntil=gdNow()+8000;c.askReal=performance.now()+8000;b.classList.add("asking");
  b.innerHTML='<div class="gdfewer gdlessp" role="group" aria-label="'+TXH("settings_tips")+'"><span class="gdfq">'+TXH("settings_tips")+'</span><span class="gdfb">'+
    [["all","settings_tips_all"],["essentials","settings_tips_ess"],["off","settings_tips_off"]].map(function(o){return'<button type="button" data-gdlesspick="'+o[0]+'" aria-pressed="'+(cur===o[0])+'">'+TXH(o[1])+'</button>'}).join("")+'</span></div><i class="gdtail"></i>';
  gdPlace(c,false);if(!c.pull)gdLog("event","Show less on the "+c.item.label+": the Tips levels");return true}
// A level picked in Show less's panel: the visitor's Tips (as Settings), then the tip back (All) or gone (a level that holds it)
function gdLessPick(v){gdTipsSet(v,"Show less");if(G.gd.cur&&G.gd.cur.ask)gdKeep();renderPhone(true)}
/* the visitor's Tips level: one value (P.gdVisitor.prefs.tips), written by Settings › The guide › Tips and by Show less; a level that
   holds the tip showing stops it */
function gdTipsSet(v,from){var Pl=gdPrefs();Pl.tips=v;gdLog("event","the visitor set Tips: "+v+(from?" ("+from+")":""));
  if(v!=="all"&&G.gd.cur&&!G.gd.cur.pull&&!(v==="essentials"&&G.gd.cur.item.essential))gdStop("the visitor changed Tips")}
/* the tip on the phone: its elements made once, then placed (again at each paint of the wall: the marker moves with the picture) */
function gdPresent(c){gdClearEls();var it=c.item,az=gdMascot();
  /* a Moment: Azu's prop and bubble (as before); when it ends, the tour's next step it held goes on */
  if(it.form==="moment"){var pull=c.pull;G.gd.mom=true;azMoment(it.prop==="cookie"?"cookie":"water",function(){gdResume(pull)},c.text);return}
  /* round 12: a beat of the tour: its card in the panel (gdBeatPresent, below) */
  if(it.form==="beat"){gdBeatPresent(c);return}
  var b=document.createElement("div");b.className="gdbub"+(az?"":" plain")+(motionOf("travel")!=="play"?"":" gd-in")+(it.form==="remark"?" gd-more":"")+(gdBtnOf(it)?" gd-cta":"")+(gdStays(c)?" gd-stay":"");b.setAttribute("role","status");b.setAttribute("aria-live","polite");
  b.innerHTML=gdBubHtml(c);ph.appendChild(b);
  if(gdFocusNow(it)==="ring")gdRing(it,motionOf("travel")==="play");
  /* not an icon (the pointer mark on the wall, filled and outlined by CSS): drawn here, Unity a VectorImage */
  if(it.points&&az&&gdGoes(it)){var p=document.createElement("i");p.className="gdpoint";p.setAttribute("aria-hidden","true");p.innerHTML='<svg viewBox="0 0 16 16"><path d="M2.5 2.5 14 8 2.5 13.5Z"/></svg>';ph.appendChild(p)}
  gdPlace(c,true)}
/* round 21 (21.4; the developer: "the balloon is pointing at the mascot's head, but then the mascot moves away and the balloon stays in the
   same place"): while the mascot hops or walks to its place, its bubble goes with it, each frame, its tail on the head (the bubble at its
   place beside the head at the end, as the solver placed it), kept inside the phone. Unity: the bubble's anchor follows the mascot's head
   Transform projected to the panel each frame */
/* (P8.6: the bubble follows the head bone's own point, mascot/azu3d.js's state().headAt projected through the live canvas' place on the
   phone, every frame: the hop's arc, its crouch and lean, the edge lean's turn side on; it keeps the offset it had from that point when
   placed, and goes on following after the hop until the tip is placed again from where Azu landed (gdPlacedWhen). Where the 3D does not
   draw, the still's box carries it and it lands on its solved place) */
function gdHeadPt(az){var cv=Azu3D.canvas(),h=Azu3D.state().headAt;if(!az||!cv||!h||!az.contains(cv))return null;var C=gdPR(cv);return{x:C.l+h.x*(C.r-C.l),y:C.t+h.y*(C.b-C.t)}}
/* round V7h1: where its place beside the head would leave the phone (Azu still at his home, a tip far off), the bubble takes the head's
   other side (its tail flipped, its tip on the head box's far edge) until its own side fits again: never pushed off the head by the phone's edge */
function gdBubFollow(c,az,B,dx,dy,ms){var t0=performance.now(),W=ph.offsetWidth,H=ph.offsetHeight,p0=null,o0=null,b0=ph.querySelector(".gdbub:not(.gd-out)"),side0=b0?b0.dataset.tail:"";
  (function fol(){var b=ph.querySelector(".gdbub:not(.gd-out)");if(!b||G.gd.cur!==c||c.placedAt)return;var a=gdMascot()||az,tr=String(getComputedStyle(a).translate||"0px 0px").split(" ").map(parseFloat),x=isFinite(tr[0])?tr[0]:0,y=isFinite(tr[1])?tr[1]:0,
      past=performance.now()-t0>=ms+40,p=gdHeadPt(a),l,t;
    /* the bone's point from the first frame the live canvas draws in the host (it moves there as the tip begins) */
    if(p&&!p0){p0=p;o0={l:B.l+x-dx,t:B.t+y-dy}}if(!p0)p=null;
    if(p){l=o0.l+p.x-p0.x;t=o0.t+p.y-p0.y}else if(past){l=B.l;t=B.t}else{l=B.l+x-dx;t=B.t+y-dy}
    var bw=b.offsetWidth,bh=b.offsetHeight,cl=function(v){return Math.max(GD_GUT,Math.min(W-GD_GUT-bw,v))},ct=function(v){return Math.max(44,Math.min(H-GD_GUT-bh,v))},tail=side0;
    var hz=side0==="left"||side0==="right";if(hz&&Math.abs(cl(l)-l)>2||(side0==="up"||side0==="down")&&Math.abs(ct(t)-t)>2)tail={left:"right",right:"left",up:"down",down:"up"}[side0];
    if(side0&&b.dataset.tail!==tail)b.dataset.tail=tail;
    /* flipped: the tail's tip just inside the head box's far edge (its reach past the bubble's edge read from the drawn tail) */
    if(tail!==side0){var hd=gdHeadOf(gdFigure(a)||gdPR(a)),tl=b.querySelector(".gdtail"),T=tl?gdPR(tl):null,Bb=gdPR(b),ext=!T?0:tail==="left"?Bb.l-T.l:tail==="right"?T.r-Bb.r:tail==="up"?Bb.t-T.t:T.b-Bb.b;
      if(tail==="left")l=hd.r-2+ext;else if(tail==="right")l=hd.l+2-ext-bw;else if(tail==="up")t=hd.b-2+ext;else t=hd.t+2-ext-bh}
    l=cl(l);t=ct(t);
    b.style.left=Math.round(l)+"px";b.style.top=Math.round(t)+"px";if(!(past&&!p)&&performance.now()-t0<ms+1700)requestAnimationFrame(fol)})()}
/* the rings: on a marker it sits in the wall's layer under the markers, so the marker and its name are drawn over it (never covered; a
   redrawn wall gets it back); round the ✦ it sits just under the button's own layer */
function gdRing(it,pulse){if(it&&it.about==="gbtn"){var q=ph.querySelector(".gdring.gd-rect");if(!q){q=document.createElement("div");q.className="gdring gd-rect"+(pulse?" gd-pulse":"");q.setAttribute("aria-hidden","true");var w0=ph.querySelector(".gbtn-wrap");ph.insertBefore(q,w0||null)}return q}
  var w=document.getElementById("wall");if(!w)return null;var r=w.querySelector(".gdring");if(!r){r=document.createElement("div");r.className="gdring"+(pulse?" gd-pulse":"");r.setAttribute("aria-hidden","true");w.insertBefore(r,w.firstChild)}return r}
function gdClearEls(){ph.querySelectorAll(".gdbub,.gdring,.gdpoint,.gdglint,.gspot.gdspot,.gdfinger,.gdripple").forEach(function(x){x.remove()})}
/* the solver: Azu's place beside the target (right, left, above, below) and the bubble's (above Azu, below, beside), the one covering least;
   for the ✦ (or no target) the bubble above the ✦ and Azu; cover says when even the best place is over its target or the block being told */
function gdSolve(c,bw,bh){var it=c.item,W=ph.offsetWidth,H=ph.offsetHeight,az=gdMascot(),obs=gdObstacles();
  var bounds=function(x){return Math.max(0,GD_GUT-x.l)*(x.b-x.t)+Math.max(0,x.r-(W-GD_GUT))*(x.b-x.t)+Math.max(0,44-x.t)*(x.r-x.l)+Math.max(0,x.b-(H-GD_GUT))*(x.r-x.l)};
  /* round 7: any overlap with words costs a fixed 500 on top of its area (a sliver of a name was cheaper than the next side: 0 px over words) */
  var cost=function(x,extra){var s=bounds(x)*20;obs.forEach(function(o){var a=gdOver(x,o.b);s+=a*o.w+(a>0&&o.text?500:0)});(extra||[]).forEach(function(e){s+=gdOver(x,e)*8});return s};
  var clampL=function(l){return Math.max(GD_GUT,Math.min(W-GD_GUT-bw,l))};
  var M=gdTarget(it),home=null,best=null,all=[];
  if(az){var cur=az.style.translate;az.style.translate="";home=gdPR(az);az.style.translate=cur}
  if(M&&M.beside&&gdGoes(it)&&az){var aw=home.r-home.l,ah=home.b-home.t,ring=M.box,eo=azEdgeNow(),now0=gdPR(az),
      /* the places are worked out from the figure as it stands at home, facing the visitor (kept from the first placing while Azu stands
         at the edge, side on: its place never shifts with its pose); the place it stands on now is costed on its figure as drawn */
      fr=az.dataset.azPlace&&G.gd.az&&G.gd.az.fr?G.gd.az.fr:gdFigRel(az,home);
    /* round 19 (19.7, print 14: the bubble sat above the mascot, its tail short of the head): the bubble sits beside the mascot's head, its
       tail's tip on the head's edge (GD_TIP: the tail's reach past the bubble), so it plainly comes from the mascot; above or below the head
       only when neither side has room */
    /* P8.1: Azu's own cost is its figure as it shows (the pixels that show, inside the phone: test9e's 3 px² were its box's empty
       corner), at the whole px it will stand on; and the edge lean (mascot/placement.js): a place at each side of the phone, level
       with the target, above or below it, the figure partly past the edge (the part past it costs nothing: the phone hides it), its
       bubble inward beside the head; AZ_EDGE_COST after every place whose bubble sits beside the head, plus its reach past AZ_EDGE_REACH */
    var places=[["right",M.x+GD_RING+6,M.y-ah/2],["left",M.x-GD_RING-6-aw,M.y-ah/2],["above",M.x-aw/2,M.y-GD_RING-6-ah],["below",M.x-aw/2,M.y+GD_RING+30]];
    if(eo)["right","left"].forEach(function(sd){[M.y-ah/2,M.y-GD_RING-6-ah,M.y+GD_RING+30].forEach(function(y){var E=azEdgeBox(sd,W,fr,aw,ah,y,eo.in_view);places.push(["edge-"+sd,E.l,E.t])})});
    places.forEach(function(a,ai){var edge=/^edge-/.test(a[0]);
      var A1=gdBox(Math.round(a[1]),Math.round(a[2]),aw,ah),here=edge&&az.dataset.azPlace===a[0]&&Math.abs(A1.l-now0.l)<1&&Math.abs(A1.t-now0.t)<1,
        F0=here?gdFigure(az):gdBox(A1.l+fr.l,A1.t+fr.t,fr.w,fr.h),F1=edge?azShown(F0,W):F0,H1=gdHeadOf(F1),hy=(H1.t+H1.b)/2,body=gdBox(F1.l,H1.b,F1.r-F1.l,Math.max(1,F1.b-H1.b)),cx=(H1.l+H1.r)/2,by=Math.min(hy-bh/2,H1.b+4-bh);
      /* round 21 (Speech on screen › The bubble outside a tour): Above the mascot puts the bubble above its head first */
      var pen=D.guide.bubbleOut==="above"?[60,60,0,90]:[0,0,60,90],base=edge?AZ_EDGE_COST+Math.max(0,(a[0]==="edge-right"?F1.l-ring.r:ring.l-F1.r)-AZ_EDGE_REACH):ai*30,
        sides=[["left",gdBox(H1.r+GD_TIP,by,bw,bh),pen[0]],["right",gdBox(H1.l-GD_TIP-bw,by,bw,bh),pen[1]],["down",gdBox(clampL(cx-bw/2),H1.t-GD_TIP-bh,bw,bh),pen[2]],["up",gdBox(clampL(cx-bw/2),F1.b+GD_TIP,bw,bh),pen[3]]];
      /* at the edge the bubble opens inward only */
      if(edge)sides=sides.filter(function(q){return q[0]===(a[0]==="edge-right"?"right":"left")});
      sides.forEach(function(q,qi){
        /* at the edge the figure meets the phone's edge on purpose: its gutter there costs nothing */
        var s=cost(edge?{l:Math.max(F1.l,GD_GUT),t:F1.t,r:Math.min(F1.r,W-GD_GUT),b:F1.b}:F1,[ring])+cost(q[1],[ring,body])+base+q[2]+qi*4;all.push({side:a[0],tail:q[0],s:Math.round(s),y:A1.t});if(!best||s<best.s)best={s:s,side:a[0],A:A1,F:F1,B:q[1],tail:q[0],head:H1}})})}
  else if(M&&M.beside){var ring2=M.box;
    [["down",gdBox(clampL(M.x-bw/2),M.y-GD_RING-10-bh,bw,bh)],["left",gdBox(M.x+GD_RING+10,M.y-bh/2,bw,bh)],["right",gdBox(M.x-GD_RING-10-bw,M.y-bh/2,bw,bh)],["up",gdBox(clampL(M.x-bw/2),M.y+GD_RING+34,bw,bh)]].forEach(function(q,qi){
      var s=cost(q[1],[ring2])+qi*20;if(!best||s<best.s)best={s:s,B:q[1],tail:q[0],at:M}})}
  else{var wrap=gdGbWrap(),wt=wrap?gdPR(wrap).t:H-80,right=D.guide.gbSide==="right",ex=M?[M.box]:[];
    for(var up=0;up<=160;up+=8){var l=right?W-GD_GUT-bw:GD_GUT,B=gdBox(l,wt-12-bh-up,bw,bh),s=cost(B,ex)+up*4;if(!best||s<best.s)best={s:s,B:B,tail:"down"}}
    best.A=home;if(!home&&M)best.at=M}
  best.M=M;best.home=home;best.all=all;
  if(M&&(gdOver(best.B,M.box)>0||best.A&&best.A!==home&&gdOver(best.F||best.A,M.box)>0))best.cover="no room beside "+M.name+" without covering it";
  var told=obs.filter(function(o){return o.told})[0];if(told&&gdOver(best.B,told.b)>0)best.cover="it would cover the block being told";
  return best}
function gdPlace(c,first){var b=ph.querySelector(".gdbub:not(.gd-out)");if(!b||!c)return;gdLessAt(b);var it=c.item,az=gdMascot(),bw=b.offsetWidth,best=gdSolve(c,bw,b.offsetHeight),M=best.M,A=best.A;
  b.style.left=Math.round(best.B.l)+"px";b.style.top=Math.round(best.B.t)+"px";b.dataset.tail=best.tail;b.dataset.side=best.side||"";
  /* the tail: towards Azu, or (Mascot Off) towards the target; none for a plain tip with no target */
  var to=best.head?{x:(best.head.l+best.head.r)/2,y:(best.head.t+best.head.b)/2}:A?{x:(A.l+A.r)/2,y:(A.t+A.b)/2}:best.at||null,tl=b.querySelector(".gdtail"),bh=b.offsetHeight;
  if(!to){b.dataset.tail="none"}else if(tl){if(best.tail==="down"||best.tail==="up")tl.style.left=Math.round(Math.max(14,Math.min(bw-28,to.x-best.B.l-7)))+"px";else tl.style.top=Math.round(Math.max(10,Math.min(bh-24,to.y-best.B.t-7)))+"px";
    /* the bubble grows in from its tail's tip (gdin's scale), so the tail stays on the head from the first frame. Unity: the pivot */
    var tx=best.tail==="left"?0:best.tail==="right"?bw:(parseFloat(tl.style.left)||0)+7,ty=best.tail==="up"?0:best.tail==="down"?bh:(parseFloat(tl.style.top)||0)+7;b.style.transformOrigin=Math.round(tx)+"px "+Math.round(ty)+"px"}
  var fc=gdFocusNow(it),rg=fc==="ring"&&M?gdRing(it,false):null;
  if(rg&&M&&M.rect){rg.style.left=Math.round(M.rect.l-5)+"px";rg.style.top=Math.round(M.rect.t-5)+"px";rg.style.width=Math.round(M.rect.r-M.rect.l+10)+"px";rg.style.height=Math.round(M.rect.b-M.rect.t+10)+"px"}
  else if(rg&&M){rg.style.left=Math.round(M.x)+"px";rg.style.top=Math.round(M.y)+"px"}
  /* Azu: hops to its place beside the target (Reduce Motion: it is there), points at it; at the ✦ it stays and lifts its arm to it */
  G.gd.hopMs=0;
  if(az&&best.A&&gdGoes(it)&&M&&M.beside){var dx=Math.round(best.A.l-best.home.l),dy=Math.round(best.A.t-best.home.t),left=M.x<(best.A.l+best.A.r)/2;
    G.gd.az={dx:dx,dy:dy,left:left,walk:it.goes==="walk",side:best.side,home:best.home,fr:az.dataset.azPlace&&G.gd.az&&G.gd.az.fr?G.gd.az.fr:gdFigRel(az,best.home)};gdApplyAz(az,first);if(first&&motionOf("travel")==="play"&&G.gd.hopMs&&!G.gd.hopFade)gdBubFollow(c,az,best.B,dx,dy,G.gd.hopMs);
    var pt=ph.querySelector(".gdpoint");if(pt){var ax=(best.A.l+best.A.r)/2,ay=(best.A.t+best.A.b)/2,ang=Math.atan2(M.y-ay,M.x-ax),px=M.x-Math.cos(ang)*(GD_RING-5),py=M.y-Math.sin(ang)*(GD_RING-5);
      /* in the gap between the marker and Azu; below the marker its name sits there, so Azu's arm points alone */
      pt.style.display=best.side==="below"?"none":"";pt.style.left=Math.round(px)+"px";pt.style.top=Math.round(py)+"px";pt.style.rotate=(ang*180/Math.PI).toFixed(1)+"deg";if(first&&motionOf("travel")==="play"){pt.classList.remove("gd-in");void pt.offsetWidth;pt.classList.add("gd-in")}}}
  else if(it.points&&it.about==="gbtn"&&motionOf("travel")==="play"){if(az){az.classList.add("point-gb");G.gd.ptGb=true}
    /* no Azu beside the ✦ (a pull in a tour): the guide's own Azu turns to it (the 3D model reads G.pointTo) */
    else if(!G.gd.ptTo&&typeof azuEl==="function"&&azuEl()){G.gd.ptTo=true;G.pointTo={till:performance.now()+Math.max(1500,c.until-c.at),at:function(){var w=gdGbWrap(),g=w&&w.querySelector(".gbtn");if(!g)return null;var B=gdPR(g);return{x:(B.l+B.r)/2,y:(B.t+B.b)/2}}}}}
  /* round 6: the Glint and the Spotlight on the target; the ghost finger once, after Azu's hop */
  if(fc==="glint"&&M)gdGlint(it,M,first);var sp=ph.querySelector(".gspot.gdspot");if(fc==="spotlight"&&M)gdSpotTip(it,M);else if(sp)sp.remove();
  if(first&&M&&gdGestureOf(it))gdFinger(it,M,null);
  if(first)gdPlacedWhen(c)}
/* the tip has landed (merge P6.8): its first placing done and, when Azu hops or walks to it, the hop over and the tip placed again from
   where Azu stands; once, gdTip.placed {c}, the time in c.placedAt. What measures a tip's place (the tests) waits for it, never for Azu
   to look still. Unity: the hop tween's OnComplete */
/* P8.1: at the edge the figure turns side on as it lands; the tip is placed again once its pose has settled (the stance, the landing's
   crouch included, at its target, at
   most 1.5 s), so the tail meets the head as it is drawn. Unity: the stance's settle, then the bubble's anchor */
function gdPlacedWhen(c){c.placedAt=0;var a=G.gd.hopMs?G.gd.hopAnim:null,t0=performance.now(),settled=function(){var az=gdMascot();if(!az||!az.dataset.azPlace||!Azu3D.canvas()||!az.contains(Azu3D.canvas()))return true;var s=Azu3D.stance(),t=s.to;return!!t&&t.key===az.dataset.azPlace&&Math.abs(s.yaw-t.yaw)<.5&&Math.abs(s.tilt-t.tilt)<.3&&Math.abs(s.lean-t.lean)<.3&&Math.abs(s.bend-t.bend)<.3&&Math.abs(s.drop-t.drop)<.003},
    done=function(){if(G.gd.cur!==c||c.placedAt)return;if(!settled()&&performance.now()-t0<1500){requestAnimationFrame(done);return}if(a||gdMascot()&&gdMascot().dataset.azPlace){GD_FIG_AT=0;gdPlace(c,false)}c.placedAt=performance.now();emit("gdTip.placed",c)};
  G.gd.hopAnim=null;if(a&&a.finished)a.finished.then(done,done);else done()}
/* Azu away from the ✦ (kept across a redraw of the button: fabLayer.after) */
/* the hop is the hop over (mascot/placement.js, P8.1); Walks to it (on the wall) is a slower walk along the
   bottom, a small step bob, then up to its place. Unity: a translate tween on an arc (DOTween DOJump on the mascot's VisualElement) / along
   a two-leg path (DOPath) with the Animator's walk clip; Reduce Motion: no tween, the mascot is there */
function gdWalkMs(x0,y0,x1,y1){return Math.round(Math.max(motionMs("long"),Math.min(2400,700+(Math.abs(x1-x0)+Math.abs(y1-y0))*3.2)))}
function gdWalkFrames(x0,y0,x1,y1){var a=Math.abs(x1-x0),b=Math.abs(y1-y0),L=a+b||1,out=[{translate:x0+"px "+y0+"px",offset:0}],n=Math.max(2,Math.round(a/26));
  for(var i=1;i<=n;i++){var t=i/n,x=x0+(x1-x0)*t;out.push({translate:x.toFixed(1)+"px "+(y0-(i%2?4:0))+"px",offset:+(a*t/L).toFixed(4)})}
  out[out.length-1].translate=x1+"px "+y0+"px";out.push({translate:x1+"px "+y1+"px",offset:1});return out}
/* P8.1: the hop to its place is the hop over (mascot/placement.js's hopArc): its arc clears the words and markers between (the
   gesture hop: crouch, air, land; Calm lower; Reduce Motion a fade out and in at the new place); Walks to it keeps its walk. At the edge
   the host carries its place (data-az-place), which the 3D figure's stance reads (the edge lean) */
function gdApplyAz(az,hop){var a=G.gd.az;if(!az||!a)return;az.classList.add("gd-away","gd-point");az.classList.toggle("gd-left",a.left);az.dataset.gdlean=a.left?"left":"right";
  if(/^edge-/.test(a.side||"")){if(az.dataset.azPlace!==a.side){az.dataset.azPlace=a.side;gesturePlay("edge",{why:"a tip: no side free beside its target"})}}else delete az.dataset.azPlace;
  var to=a.dx+"px "+a.dy+"px";G.gd.hopFade=false;if(hop&&az.animate){var f=(az.style.translate||"0px 0px").split(" ").map(parseFloat),x0=f[0]||0,y0=f[1]||0;
    if(a.walk){if(motionOf("travel")==="play"){var ms=gdWalkMs(x0,y0,a.dx,a.dy);G.gd.hopMs=ms;G.gd.hopAnim=az.animate(gdWalkFrames(x0,y0,a.dx,a.dy),{duration:ms,easing:motionEase("inout")})}}
    else{var arc=hopArc(x0,y0,a.dx,a.dy,a.fr,a.home,gdObstacles().map(function(o){return o.b}),gestureMay("hop").o.lift_px||0,ph.offsetHeight),hp=hopPlay(az,arc,a.dx>=x0?1:-1,"a tip: to its place beside the target");
      G.gd.lastArc=arc;G.gd.hopMs=hp.ms;G.gd.hopFade=!!hp.fade;G.gd.hopAnim=hp.anim||null}}
  az.style.translate=to}
function gdAzHome(){var az=ph.querySelector(".azfab"),pg=G.gd.ptGb;G.gd.az=null;G.gd.ptGb=false;if(G.gd.ptTo){G.gd.ptTo=false;G.pointTo=null}if(!az)return;if(pg)az.classList.remove("point-gb");var from=az.style.translate;
  if(from&&motionOf("travel")==="play"&&az.animate){var f=from.split(" ").map(parseFloat);az.animate([{translate:from},{translate:(f[0]/2)+"px "+(Math.min(0,f[1]||0)-30)+"px"},{translate:"0px 0px"}],{duration:motionMs("slow"),easing:motionEase("out")})}
  az.style.translate="";az.classList.remove("gd-away","gd-point","gd-left");delete az.dataset.gdlean;delete az.dataset.azPlace}
/* the tour's next step, held by a Moment, goes on (a demo's Moment resumes the tour it paused) */
function gdResume(pull){if(G.gd.hold){G.gd.hold=false;if(G.on&&!G.paused)nextStep()}else if(pull&&G.on&&G.paused)resumeTour()}
function gdUnpresent(){if(G.gd.bt)gdBeatClose();if(G.gd.mom){G.gd.mom=false;if(G.moment)azMomentEnd(false)}gdAzHome();ph.querySelectorAll(".gdbub,.gdring,.gdpoint,.gdglint,.gspot.gdspot,.gdfinger,.gdripple").forEach(function(x){x.classList.add("gd-out");x.removeAttribute("aria-live");setTimeout(function(){x.remove()},motionOf("travel")!=="play"?0:170)})}
/* would the item's bubble, at its best place, cover its target or the block being told? (measured with its words, never shown) */
function gdCovers(it){if(!gdTarget(it))return null;var m=document.createElement("div");m.className="gdbub";m.style.visibility="hidden";
  m.innerHTML=gdBubHtml({item:it,text:gdLine(it,P.gdVisitor.visits>1,gdSlots(it))});ph.appendChild(m);var best=gdSolve({item:it},m.offsetWidth,m.offsetHeight);m.remove();return best.cover||null}
/* a spoken tip: its line through the one order of voices (guide/voice.js's say), the word being said lit */
/* (the line voiced last, G.gd.voiced: what the screen-reader scene reads) */
function gdVoice(c){G.gd.voiced={text:c.text,at:c.at};say(c.text,function(k){markWord(k,null)},function(){})}
/* round 21: the bubble's words and the games' cards' lines are lit by the one highlighter (guide/highlight.js), as the reading head goes */
on("hlBoxes.add",function(out){var v=G.gd.voiced;if(v&&hlSaying(v.text))ph.querySelectorAll(".gdbub:not(.gd-out) > [data-gdbub]").forEach(function(b){out.push([b,"bubble"])});
  var B=G.gd.bt,c=B&&B.sayCur;if(c&&!B.frozen&&hlSaying(c.t)){var p=ph.querySelector(".gdbeat "+(c.sel||".bt-line"));if(p)out.push([p,"card",0])}});
on("fabLayer.after",function(){if(G.gd.az)gdApplyAz(ph.querySelector(".azfab"),false);if(G.gd.ptGb&&G.gd.cur){var az=ph.querySelector(".azfab");if(az)az.classList.add("point-gb")}});
on("camPaint.after",function(){if(G.gd.cur)gdPlace(G.gd.cur,false)});
/* and 4 times a second: what it keeps clear of may move (the ✦'s label folds, a remark comes), never during Azu's hop */
setInterval(function(){var c=G.gd.cur,az=ph.querySelector(".azfab");if(!c||noDraw||az&&az.getAnimations&&az.getAnimations().length)return;gdPlace(c,false)},250);
/* the words may change in the Editor while the tip shows */
on("renderPhone.after",function(){var c=G.gd.cur;if(!c)return;
  /* (and the language: the point's name in the visitor's language, its line kept) */
  if(c.slots&&c.slots.id){var pp=(D.wall.wallPois||[]).filter(function(x){return x.id===c.slots.id})[0];if(pp)c.slots.point=L(pp.name)}var t=gdLine(c.item,c.ret,c.slots),b=ph.querySelector(".gdbub:not(.gd-out) button[data-gdbub]");if(b&&t!==c.text){c.text=t;b.innerHTML=gdWordsHtml(c)}
  var bo=gdBtnOf(c.item),ct=bo&&ph.querySelector(".gdbub:not(.gd-out) [data-gdcta]");if(ct)ct.innerHTML=TXH(bo.word)+'<span aria-hidden="true">&#8250;</span>';gdPlace(c,false)});
/* ----- the bubble's controls: a tap does its action; a swipe away dismisses; a long press asks Fewer like this? ----- */
function gdTap(){var c=G.gd.cur;if(!c)return;var it=c.item;if(c.pull&&G.gd.demo){gdStop("tapped (a demo)");return}
  if(it.tap==="view"){gdStop("tapped: Ask about the view opens","acted");setOverlay("menu",false);setOverlay("ask",true);renderPhone(true);emit("view.opened","the tip");return}
  /* Azu's remark: a point with a card opens it and starts its tour; any other opens Ask about the view about it, the point lit */
  if(it.tap==="remark"){var pid=c.slots.id,p=(D.wall.wallPois||[]).filter(function(x){return x.id===pid})[0];gdStop("tapped: "+(p&&p.card?"the tour of "+(c.slots.point||"the point")+" starts":"Ask about the view opens about "+(c.slots.point||"the point")),"acted");
    if(p&&p.card){pointOpen(p.id);goScreen("main",{stop:"half"});renderPhone(false);emit("card.opened","The mascot's remark");startTour();return}
    setOverlay("menu",false);setOverlay("ask",true);renderPhone(true);emit("view.opened","The mascot's remark");camAsk("",p&&p.year?"oldest":"what");camLight([pid]);return}
  if(it.tap==="menu"){gdStop("tapped: the ✦ menu opens","acted");gbMenu(true);return}
  if(it.tap==="hunt"){gdStop("tapped: the treasure hunt starts","acted");gdHuntGo("the hunt invitation");return}
  if(it.tap==="tour"){var cont=c.slots.cont!=null;gdStop("tapped: the tour of "+(c.slots.point||"the point")+(cont?" continues at step "+c.slots.cont:" starts"),"acted");if(c.slots.id)pointOpen(c.slots.id);goScreen("main",{stop:"half"});renderPhone(false);emit("card.opened","the tour invitation");if(cont&&typeof svContinue==="function")svContinue(c.slots.id);else startTour();return}
  gdStop("tapped","acted")}
function gdSwipe(dx){var c=G.gd.cur;if(!c)return;var b=ph.querySelector(".gdbub:not(.gd-out)");if(b){b.style.opacity="";if(motionOf("travel")==="play")b.style.translate=(dx>0?1:-1)*Math.round(ph.offsetWidth*.7)+"px 0px"}
  if(c.pull){gdStop("swiped away (a demo)");return}gdStop("swiped away","dismissed")}
function gdAskFewer(){var c=G.gd.cur,b=ph.querySelector(".gdbub:not(.gd-out)");if(!c||!b||!D.guidance.fewer||c.ask)return false;
  c.ask=true;c.askUntil=gdNow()+8000;c.askReal=performance.now()+8000;b.classList.add("asking");b.style.translate="";b.style.opacity="";
  b.innerHTML='<div class="gdfewer" role="group" aria-label="'+TXH("gd_fewer")+'"><span class="gdfq">'+TXH("gd_fewer")+'</span><span class="gdfb"><button type="button" data-gdfewer="yes">'+TXH("gd_fewer_yes")+'</button><button type="button" data-gdfewer="no">'+TXH("gd_fewer_no")+'</button></span></div><i class="gdtail"></i>';
  gdPlace(c,false);if(!c.pull)gdLog("event","a long press on the "+c.item.label+": Fewer like this?");return true}
function gdFewer(){var c=G.gd.cur;if(!c)return;var g=gdGroupOf(c.item);if(c.pull){gdStop("Fewer like this (a demo)");return}gdStop("Fewer like this: "+(g?g.name:"its group")+" rests for the visit","fewer");gdFewerToast(c.item)}
/* round 9: the toast after Fewer like this; an App group's adds the way back to them (Things to try), never a Content or Fun group's */
function gdFewerToast(it){var app=it.kind==="app"&&gdTryDefs().length>0;return gdToast(TXT("gd_fewer_done"),false,app?TXT("gd_fewer_try"):"")}
function gdKeep(){var c=G.gd.cur,b=ph.querySelector(".gdbub:not(.gd-out)");if(!c||!b)return;c.ask=false;b.classList.remove("asking");b.innerHTML=gdBubHtml(c);c.until=Math.max(c.until,gdNow()+3000);gdPlace(c,false)}
ph.addEventListener("pointerdown",function(e){var b=e.target.closest(".gdbub:not(.gd-out)");if(!b||!G.gd.cur||e.target.closest("[data-gdfewer],[data-gdless],[data-gdlesspick]"))return;
  var p={x:e.clientX,y:e.clientY,id:e.pointerId,moved:false,held:false,dx:0};G.gd.press=p;clearTimeout(G.gd.holdT);try{e.target.setPointerCapture(e.pointerId)}catch(x){}
  G.gd.holdT=setTimeout(function(){if(G.gd.press===p&&!p.moved){p.held=true;gdAskFewer()}},GD_HOLD)},true);
ph.addEventListener("pointermove",function(e){var p=G.gd.press;if(!p||e.pointerId!==p.id||p.held)return;var q=ph.getBoundingClientRect().width/ph.offsetWidth,dx=(e.clientX-p.x)/q,dy=(e.clientY-p.y)/q;
  if(Math.hypot(dx,dy)>10){p.moved=true;clearTimeout(G.gd.holdT)}if(!p.moved)return;p.dx=dx;var b=ph.querySelector(".gdbub:not(.gd-out)");if(!b)return;if(motionOf("travel")==="play")b.style.translate=Math.round(dx)+"px 0px";b.style.opacity=String(Math.max(.4,1-Math.abs(dx)/240))},true);
["pointerup","pointercancel"].forEach(function(t){ph.addEventListener(t,function(e){var p=G.gd.press;if(!p||e.pointerId!==p.id)return;G.gd.press=null;clearTimeout(G.gd.holdT);
  if(p.held||p.moved)G.gd.noClickUntil=performance.now()+400;if(!p.moved)return;
  if(t==="pointerup"&&Math.abs(p.dx)>=GD_SWIPE){gdSwipe(p.dx);return}var b=ph.querySelector(".gdbub:not(.gd-out)");if(b){b.style.translate="";b.style.opacity=""}},true)});
/* an invitation's chip (How does this work? on the wall: Open a card): the card of the marker Azu points at opens, at its stop */
function gdCta(act){var c=G.gd.cur;if(!c)return;var it=c.item,bt=gdBtnOf(it),w=bt?TXT(bt.word):"",M=gdTarget(it);act=act||bt&&bt.act||"main";
  if(act==="tour"){gdStop("tapped its button: "+w,"acted");sheetTo("half");renderPhone(false);emit("card.opened","the tip's button");startTour();return}
  /* round 17: Start again, beside the invitation to continue a kept place: that point's tour from its start */
  if(act==="again"){gdStop("tapped: Start again (the tour of "+(c.slots.point||"the point")+" from its start)","acted");if(c.slots.id)pointOpen(c.slots.id);goScreen("main",{stop:"half"});renderPhone(false);emit("card.opened","the tour invitation");startTour();return}
  /* any other action of the registry (round L2c): the tip ends (acted), the action runs (Show me reads the tip it came from) */
  if(act!=="main"&&ACTION[act]&&act!=="card"){G.gd.ctaFrom={it:it,M:M};gdStop("tapped its button: "+w,"acted");setOverlay("menu",false);doAction(act,null,"the tip's button");return}
  gdStop("tapped: "+w,"acted");goScreen("main",{stop:D.card.cardCfg.openAt});feedback("open");renderPhone(false);emit("card.opened",it.cta?"How does this work?":"the tip's button")}
ph.addEventListener("click",function(e){var f=e.target.closest("[data-gdfewer]");if(f){e.stopPropagation();if(f.dataset.gdfewer==="yes")gdFewer();else gdKeep();return}
  var ls=e.target.closest("[data-gdless],[data-gdlesspick]");if(ls){e.stopPropagation();if(ls.dataset.gdlesspick)gdLessPick(ls.dataset.gdlesspick);else gdLessOpen();return}
  var ct=e.target.closest("[data-gdcta]");if(ct){e.stopPropagation();if(performance.now()<(G.gd.noClickUntil||0))return;gdCta(ct.dataset.gdcta);return}
  if(e.target.closest("[data-gdx]")){e.stopPropagation();gdStop("dismissed (its close button)","dismissed");return}
  var t=e.target.closest("[data-gdbub]");if(!t)return;e.stopPropagation();if(performance.now()<(G.gd.noClickUntil||0))return;gdTap()},true);
/* round 7: the treasure hunt from its invitation: Ask about the view opens and its own hunt starts (the Kids' treasure hunt chip's call) */
function gdHuntGo(how){setOverlay("menu",false);setOverlay("ask",true);renderPhone(true);emit("view.opened",how);camAsk(TXT("cam_chip_kids"),"kids")}
/* the Editor's demos: a chip on the phone with the ×10 clock (Editor only, never in the app; Unity: a Play-mode preview label) */
function gdChip(text){var c=ph.querySelector(".gdchip");if(!text){if(c)c.remove();return}if(!c){c=document.createElement("div");c.className="gdchip";c.setAttribute("aria-hidden","true");ph.appendChild(c)}c.textContent=text}

/* ----- How to use the card, the walkthrough's look: its On steps, in order, run through the tour's steps (each scrolls to its part and
   marks its control; its line is the step's words); the card's own guide steps come back when it ends. It opens from Settings (its
   entry at the panel's foot, In Settings) and from the ✦ menu's How does this work? (In the ✦ menu): guidance/service.js's gdWalk.
   Unity: the same GuideTour runner with the walkthrough's steps (GuidanceCatalog), each step's control marked by the guide's focus ----- */
function gdWalkCard(fromId){if(G.on)stopTour();setOverlay("settings",false);setOverlay("menu",false);var g=gdGroupById("howto"),steps=g.items.map(function(id){return D.guidance.items[id]}).filter(function(x){return x&&x.on});
  if(!steps.length)return false;if(!ui.howSaved)ui.howSaved=D.tour.guideSteps;
  D.tour.guideSteps=steps.map(function(it,i){return{id:"how"+i,gd:it.id,view:"main",ref:it.ref,sel:it.sel,act:"show",text:D.words.tx[it.says],cue:it.focus&&it.focus!=="tour"?it.focus:undefined}});goScreen("main",{stop:"full"});renderPhone(false);
  var j=fromId?steps.map(function(x){return x.id}).indexOf(fromId):-1;startTour();if(j>0){stopSpeech();G.i=j;runStep()}return true}
on("stopTour.after",function(){if(ui.howSaved){D.tour.guideSteps=ui.howSaved;ui.howSaved=null}});
on("runStep.after",function(){var st=D.tour.guideSteps[G.i];if(G.on&&st&&st.sel){var el=ph.querySelector(st.sel);if(el){el.classList.add("gfocus");moveMascot(el)}}});
on("clearGuideMarks.after",function(){ph.querySelectorAll(".gfocus").forEach(function(x){x.classList.remove("gfocus")})});
on("settingsSlot.help",function(h){var g=gdGroupById("howto");return g&&g.on!==false&&g.inSettings?h+settingsLink("vhow","settings_how","","",' data-howto="1"'):h});
ph.addEventListener("click",function(e){if(e.target.closest("[data-howto]")){e.stopPropagation();gdWalk("Settings")}},true);

/* ----- round 6, the look (_3.8 section 4). Focus per item: None / Glint / Ring / Spotlight.
   - Glint: the element shines once, a light band sweeping across it (0.9 s); under Reduce Motion a still highlight. Unity: a sweep texture
     (a ramp PNG) on a VisualElement clipped to the target (overflow hidden, its radius), its translate tweened once; the Lab draws the band
     with a gradient as that texture's stand-in.
   - Spotlight (Essentials and walkthrough steps only): the rest dims at the item's Dim (0.2-0.6), the target cut out, its name inside the
     hole: the guide's own cut-out (guide/focus.js's spotPaint), never a copy. Unity: Painter2D FillRule.OddEven.
   - Ring: today's (one soft pulse, then still).
   The ghost finger (Shows the gesture): a translucent finger beside the target does its gesture once (a tap on a marker, a point or the ✦;
   a drag across a Before / After; a swipe on a strip), after Azu's hop; under Reduce Motion it is shown still at its end. Unity: a sprite
   (an Image in a VisualElement) with a translate tween (and a scale for the press), the tap's ripple a ring VisualElement scaled and faded.
   The Button chip in the bubble (Show me / Start the tour / Open the card / Ask about the view): a second Button, as How does this work?'s
   chip. Accessibility: the bubble is role=status, aria-live polite (announced, never spoken over a screen reader); Tips stay until I tap
   them keeps it until the visitor taps or closes it (WCAG 2.2.1); every tip also lands in the dock's conversation under Tips. ----- */
function gdGlint(it,M,first){var g=ph.querySelector(".gdglint"),still=motionOf("feedback")!=="play";
  if(!g){g=document.createElement("div");g.className="gdglint"+(still?" still":"")+(M.rect?" gd-rect":"");g.setAttribute("aria-hidden","true");g.innerHTML="<i></i>";ph.appendChild(g);
    if(!still&&g.animate){var i=g.querySelector("i"),dl=Math.max(250,(G.gd.hopMs||0)-100);i.animate([{translate:"0 0"},{translate:"300% 0"}],{duration:motionMs("long"),delay:dl,easing:motionEase("inout"),fill:"both"});
      var mk=getComputedStyle(ph).getPropertyValue("--ts-wall-mark").trim();/* unity: a glow sprite tinted --ts-wall-mark, its alpha and scale tweened (no box-shadow); the halo outlasts the sweep by a fifth */
      g.animate([{boxShadow:"0 0 0 0 transparent"},{boxShadow:"0 0 0 3px "+mk+",0 0 22px 8px "+mk,offset:.45},{boxShadow:"0 0 0 0 transparent"}],{duration:Math.round(motionMs("long")*1.2),delay:dl,easing:motionEase("inout"),fill:"both"})}}
  var B=M.rect?{l:M.rect.l-4,t:M.rect.t-4,r:M.rect.r+4,b:M.rect.b+4}:{l:M.x-26,t:M.y-26,r:M.x+26,b:M.y+26};
  g.style.left=Math.round(B.l)+"px";g.style.top=Math.round(B.t)+"px";g.style.width=Math.round(B.r-B.l)+"px";g.style.height=Math.round(B.b-B.t)+"px"}
/* the spotlight's hole: the target (a marker or a point: its circle; the ✦: its pill) and its name beside it, so the words stay readable in it */
function gdSpotBox(M){var B=M.rect?{l:M.rect.l-6,t:M.rect.t-6,r:M.rect.r+6,b:M.rect.b+6}:{l:M.x-30,t:M.y-30,r:M.x+30,b:M.y+30},grow=false;
  if(!M.rect)gdObstacles().forEach(function(o){if(!o.text)return;var cx=(o.b.l+o.b.r)/2,cy=(o.b.t+o.b.b)/2;if(Math.hypot(cx-M.x,cy-M.y)<64){grow=true;B={l:Math.min(B.l,o.b.l-8),t:Math.min(B.t,o.b.t-6),r:Math.max(B.r,o.b.r+8),b:Math.max(B.b,o.b.b+6)}}});
  B.round=!M.rect&&!grow;return B}
function gdSpotTip(it,M){var sp=ph.querySelector(".gspot.gdspot");if(!sp){sp=document.createElement("div");sp.className="gspot gdspot";sp.setAttribute("aria-hidden","true");ph.appendChild(sp)}
  var B=gdSpotBox(M);spotPaint(sp,[Math.round(B.l),Math.round(B.t),Math.round(B.r-B.l),Math.round(B.b-B.t)],"spotlight",Math.max(.2,Math.min(.6,+it.dim||.4)),B.round)}
/* the ghost finger: its tip at (14, 4) of a 40 x 52 sprite */
/* not an icon (the guide's hand, a drawing): drawn here, Unity a sprite */
var GD_FINGER='<svg viewBox="0 0 40 52" aria-hidden="true"><path d="M14 4c2.8 0 4.6 2 4.6 4.8v14.6l1.6-.2c1.4-2.2 4.8-2 5.8.6 1.6-1.6 4.8-.9 5.4 1.6 1.8-1 4.6.2 4.6 3V38c0 7.6-5.8 12.6-13 12.6-5.4 0-8.6-2.6-11.4-7.2L5 33.6c-1.4-2.4.6-5 3.2-4.2l2 1.6V8.8C10.2 6 11.6 4 14 4z"/></svg>',GD_TIP_X=14,GD_TIP_Y=4;
function gdFingerStop(){ph.querySelectorAll(".gdfinger,.gdripple").forEach(function(x){x.remove()})}
/* where the finger rests beside a point target: its tip at the ring's edge, pointing in, from the side that covers no words, no part of the
   target, the bubble or Azu (12 directions tried; the sprite turned about its tip). Returns the tip, the direction out and the angle */
function gdFingerBox(tx,ty,deg){var r=deg*Math.PI/180,c=Math.cos(r),s=Math.sin(r),xs=[],ys=[];[[-14,-4],[26,-4],[26,48],[-14,48]].forEach(function(q){xs.push(tx+q[0]*c-q[1]*s);ys.push(ty+q[0]*s+q[1]*c)});
  return{l:Math.min.apply(null,xs),t:Math.min.apply(null,ys),r:Math.max.apply(null,xs),b:Math.max.apply(null,ys)}}
function gdFingerRest(M){var bub=ph.querySelector(".gdbub:not(.gd-out)"),az=G.gd.az&&ph.querySelector(".azfab"),W=ph.offsetWidth,H=ph.offsetHeight,avoid=gdObstacles().map(function(o){return{b:o.b,w:o.text?50:4}});
  if(bub)avoid.push({b:gdPR(bub),w:30});/* round 9: words a target brings of its own (the dock's line beside the guide's Pause) */if(M.avoid)M.avoid.forEach(function(b){avoid.push({b:b,w:50})});if(az){var A=gdPR(az),a=G.gd.az,cur=az.style.translate.split(" ").map(parseFloat);avoid.push({b:{l:A.l-(cur[0]||0)+a.dx,t:A.t-(cur[1]||0)+a.dy,r:A.r-(cur[0]||0)+a.dx,b:A.b-(cur[1]||0)+a.dy},w:30})}
  var core=M.rect?{l:M.rect.l,t:M.rect.t,r:M.rect.r,b:M.rect.b}:{l:M.x-22,t:M.y-22,r:M.x+22,b:M.y+22};avoid.push({b:core,w:40});
  var best=null;for(var k=0;k<12;k++){var an=(k*30+120)*Math.PI/180,ux=Math.cos(an),uy=Math.sin(an),R=M.rect?Math.max(M.rect.r-M.rect.l,M.rect.b-M.rect.t)/2+4:GD_RING-4,tx=M.x+ux*R,ty=M.y+uy*R,deg=Math.atan2(-uy,-ux)*180/Math.PI+90,box=gdFingerBox(tx,ty,deg);
    var c=avoid.reduce(function(s2,o){return s2+gdOver(box,o.b)*o.w},0)+Math.max(0,8-box.l)*99+Math.max(0,box.r-(W-8))*99+Math.max(0,50-box.t)*99+Math.max(0,box.b-(H-8))*99+Math.abs(deg)*.5;
    if(!best||c<best.c)best={c:c,x:tx,y:ty,d:[ux,uy],deg:deg}}return best}
/* the gesture once (M: a point target; el: a cue's element, a Before / After or a strip); hopMs: after Azu's hop */
function gdFinger(it,M,el,force){var g=force||gdGestureOf(it);if(!g)return null;gdFingerStop();var f=document.createElement("div");f.className="gdfinger";f.innerHTML=GD_FINGER;f.dataset.gesture=g;ph.appendChild(f);
  var still=motionOf("hand")!=="play",delay=still?0:(G.gd.hopMs||0)+150,place=function(x,y){f.style.left=Math.round(x-GD_TIP_X)+"px";f.style.top=Math.round(y-GD_TIP_Y)+"px"},at=function(x,y){return{translate:Math.round(x-GD_TIP_X)+"px "+Math.round(y-GD_TIP_Y)+"px"}};
  f.style.left="0px";f.style.top="0px";
  /* the finger reads the long one-shot (call 26): a tap a quarter longer, a drag half again, a swipe the token itself */
  var long=motionMs("long"),tapMs=Math.round(long*1.25);
  if(g==="tap"){var r=gdFingerRest(M),dx=r.d[0]*16,dy=r.d[1]*16;f.style.translate=at(r.x,r.y).translate;f.style.rotate=r.deg.toFixed(1)+"deg";f.dataset.endx=Math.round(r.x);f.dataset.endy=Math.round(r.y);
    if(still){f.classList.add("still");return f}
    f.animate([Object.assign({opacity:0,scale:"1"},at(r.x+dx,r.y+dy)),Object.assign({opacity:.95,scale:"1",offset:.35},at(r.x+dx*.3,r.y+dy*.3)),Object.assign({opacity:.95,scale:".9",offset:.5},at(r.x,r.y)),Object.assign({opacity:.95,scale:"1",offset:.7},at(r.x+dx*.4,r.y+dy*.4)),Object.assign({opacity:0,scale:"1"},at(r.x+dx*.6,r.y+dy*.6))],{duration:tapMs,delay:delay,fill:"both",easing:motionEase("out")});
    var rp=document.createElement("i");rp.className="gdripple";rp.setAttribute("aria-hidden","true");rp.style.left=Math.round(M.x)+"px";rp.style.top=Math.round(M.y)+"px";ph.appendChild(rp);
    rp.animate([{opacity:0,scale:".6"},{opacity:.8,scale:".8",offset:.01},{opacity:0,scale:"1.35"}],{duration:motionMs("slower"),delay:delay+Math.round(tapMs/2),fill:"both",easing:motionEase("out")});return f}
  var B=el?gdPR(el):M?M.box:null;if(!B)return null;var w=B.r-B.l,h=B.b-B.t,y=B.t+h*(g==="drag"?.74:.58),xs=g==="drag"?[.5,.8,.2,.5]:[.84,.3];
  var end=xs[xs.length-1];f.style.translate=at(B.l+w*end,y).translate;f.dataset.endx=Math.round(B.l+w*end);f.dataset.endy=Math.round(y);
  if(still){f.classList.add("still");return f}
  var fr=[Object.assign({opacity:0},at(B.l+w*xs[0],y+10))];xs.forEach(function(x,i){fr.push(Object.assign({opacity:.95,offset:+(.12+.76*i/(xs.length-1)).toFixed(3)},at(B.l+w*x,y)))});fr.push(Object.assign({opacity:0},at(B.l+w*end,y+8)));
  f.animate(fr,{duration:g==="drag"?Math.round(long*1.5):long,delay:el?0:delay,fill:"both",easing:motionEase("inout")});return f}
/* Show me (the Button chip): the gesture on the target, and its ring, as a demonstration (no memory) */
function gdShowMe(it,M){gdFinger(it,M,null,GD_GESTURE[it.about]||"tap");if(!M.rect){var r=gdRing({about:it.about},motionOf("travel")==="play");if(r){r.style.left=Math.round(M.x)+"px";r.style.top=Math.round(M.y)+"px"}}
  setTimeout(function(){if(!G.gd.cur){gdFingerStop();ph.querySelectorAll(".gdring").forEach(function(x){x.remove()})}},motionOf("hand")!=="play"?2600:2000)}
/* a line's height in the bubble (the Editor's warnings): its lines at the bubble's width on this phone, in a hidden bubble */
G.gd.lineCache={};
function gdLineCount(text,form,btn){var key=ph.offsetWidth+"|"+form+"|"+(btn?1:0)+"|"+text;if(G.gd.lineCache[key]!=null)return G.gd.lineCache[key];
  var m=document.createElement("div");m.className="gdbub"+(form==="remark"?" gd-more":"")+(btn?" gd-cta":"");m.style.visibility="hidden";m.innerHTML='<button type="button" data-gdbub="1">'+esc(text)+'</button>';ph.appendChild(m);
  var bt=m.querySelector("button"),cs=getComputedStyle(bt),n=Math.round((bt.offsetHeight-parseFloat(cs.paddingTop)-parseFloat(cs.paddingBottom))/parseFloat(cs.lineHeight));m.remove();return G.gd.lineCache[key]=n}
/* ----- Settings › The guide: Tips (All / Essentials only / Off: "You can always tap ✦ for help"), Tips stay until I tap them (Off by
   default), Show the tips again (the memory reset, an Undo toast, no popup). Unity: the Settings panel's toggles (PlayerPrefs-free: the
   guidance memory JSON), the toast a VisualElement with a scheduled hide ----- */
on("settingsSlot.guide",function(h){var Pl=gdPrefs();
  return h+'<div class="vtips">'+settingsSeg(TXT("settings_tips"),"vtipsel","gdpref","tips",[["all",TXT("settings_tips_all")],["essentials",TXT("settings_tips_ess")],["off",TXT("settings_tips_off")]],Pl.tips)+
    (Pl.tips==="off"?'<p class="vnote">'+TXH("settings_tips_off_note")+'</p>':"")+settingsSwitch(TXT("settings_tips_stay"),"vstay","gdpref","stay",!!Pl.stay)+
    '<button type="button" class="vagain" data-gdagain="1">'+TXH("settings_tips_again")+'</button></div>'});
/* P3.4a2: the toast is the Message (components/messages.js, a toast: its words, a smaller line, Undo its text action) */
function gdToast(text,undo,more){ph.querySelectorAll(".gdtoast").forEach(function(x){x.remove()});clearTimeout(G.gd.toastT);var w=document.createElement("div");
  w.innerHTML=compHtml("message",{form:"toast",text:text,sub:more||"",role:"status",hook:"gtoast gdtoast"+(more?" gdtoast-2":""),actions:undo?[{label:TXT("gd_undo"),attrs:' data-gdundo="1"'}]:null});var d=w.firstChild;ph.appendChild(d);G.gd.toastT=setTimeout(function(){d.remove()},6000);return d}
ph.addEventListener("click",function(e){var t=e.target.closest("[data-gdpref],[data-gdagain],[data-gdundo]");if(!t)return;e.stopPropagation();
  if(t.dataset.gdpref){var q=t.dataset.gdpref.split("|"),Pl=gdPrefs();if(q[0]==="tips")gdTipsSet(q[1]);else{Pl[q[0]]=q[0]==="stay"?q[1]==="true":q[1];gdLog("event","the visitor set "+(q[0]==="stay"?"Tips stay until I tap them "+(Pl.stay?"On":"Off"):q[0]+": "+q[1]))}renderPhone(true);return}
  if(t.dataset.gdagain){forgetPart("guidance","tips");renderPhone(true);gdToast(TXT("gd_tips_again_done"),true);return}
  if(t.dataset.gdundo){gdTipsUndo();t.closest(".gdtoast").remove();renderPhone(true)}},true);
/* ----- the dock's conversation: the tips shown this visit, under Tips (guide/dock.js's dockThread.html) ----- */
on("dockThread.html",function(h){var l=(P.gdVisitor.visit.tips||[]).slice(-8);if(!l.length)return h;
  return'<div class="gm-tips" role="group" aria-label="'+TXH("dock_tips")+'"><small>'+TXH("dock_tips")+'</small>'+l.map(function(x){return'<div class="gm-tip" data-gdtip="'+esc(x.id)+'">'+esc(x.text)+'</div>'}).join("")+'</div>'+h});
/* ----- round 8 (_3.8 section 6), the first pages' look: one screen at a time over the wall, the app's paper (opaque, no blur), one focal
   point: Hello's Azu (it forms from a tile and waves: the tile turns in, dissolves, Azu rises from it and waves; Reduce Motion: Azu is
   there, no tile, no wave; Mascot Off: no Azu), the camera's mark, the refused camera's mark. At the top the pages' progress (a short bar
   a page) and, on Hello, the language as a chip (EN / PT: the app's language). At the foot, in the thumb's reach: the page's buttons
   (the first filled, the second outlined, 54 px) and Skip (the rest of the intro, 44 px). Who's exploring is the audiences' own screen in
   the layer (onbShow, no copy). The camera's request is the phone's own (a stand-in: a dim and the system's alert, Allow / Don't allow);
   refused: Open Settings shows the phone's Settings (a stand-in: the Camera switch, Back to the app) and Try again asks again; the
   refused screen has no Skip; its way on is Explore without the camera (round L2e: every core feature works without it, screen/explore.js). A page comes in with a short rise and fade (0.32 s).
   Unity: each page a UI Toolkit screen (UXML) in the onboarding's UIDocument above the AR view (sort order), the progress and the chip
   VisualElements, the buttons Buttons (USS: 54 px, the accent, a 1.5 px border); the entrance a USS transition on translate and opacity;
   Azu's forming and wave the Rive file's states ("form", "wave"; the 3D model: its Animator's wave clip), Reduce Motion its still state;
   the request the platform's own dialog (no Unity UI); Open Settings a native call (iOS UIApplication.openSettingsURLString, Android the
   app's settings intent) ----- */
var GD_CAM_SVG=uiIcon("camera");
/* the camera page's demo (round L3d): what the app does, shown before the phone asks. A viewfinder over a band of the wall's picture,
   three of the wall's own markers appearing one after another, one opening its name: no new media (the wall's picture, world/markers.js's
   markerPaint). The band: the three neighbouring places that sit closest while staying apart. Still (all shown) under Reduce Motion.
   Unity: an Image with a uv rect, three marker views and a label, a looped sequence of the MotionService (Native) */
var GD_CAMVIEW=16/9;
function gdCamDemoPick(){var wl=WALLS.lisbon,ms=(wl.pois||[]).filter(function(m){return m.u!=null}).sort(function(a,b){return a.u-b.u});if(ms.length<3)return null;
  /* the viewfinder is 16:9 (GD_CAMVIEW); a long wall is a strip, so the band is never taller than the picture */
  var W=wl.w,H=wl.h,A=GD_CAMVIEW,cwMax=Math.min(W,H*A),best=null;
  for(var i=0;i+2<ms.length;i++){var t=ms.slice(i,i+3),xs=t.map(function(m){return m.u*W}),ys=t.map(function(m){return m.v*H}),
      bw=Math.max.apply(null,xs)-Math.min.apply(null,xs),bh=Math.max.apply(null,ys)-Math.min.apply(null,ys),cw=Math.min(cwMax,Math.max(bw/.74,bh*A/.5,cwMax*.6)),d=1e9;
    if(bw>cw*.8||bh>cw/A*.62)continue;
    for(var p=0;p<3;p++)for(var q=p+1;q<3;q++)d=Math.min(d,Math.hypot(xs[p]-xs[q],ys[p]-ys[q]));
    var sc=d/cw;if(!best||(sc>=.2?(best.sc<.2||cw<best.cw):sc>best.sc&&best.sc<.2))best={t:t,cw:cw,sc:sc,cx:(Math.max.apply(null,xs)+Math.min.apply(null,xs))/2,cy:(Math.max.apply(null,ys)+Math.min.apply(null,ys))/2}}
  if(!best)return null;var cw2=best.cw,ch=cw2/A,x0=Math.max(0,Math.min(W-cw2,best.cx-cw2/2)),y0=Math.max(0,Math.min(H-ch,best.cy-ch*.42));
  return{ms:best.t.map(function(m){return{m:m,x:(m.u*W-x0)/cw2*100,y:(m.v*H-y0)/ch*100}}),size:(W/cw2*100).toFixed(1)+"% "+(H/ch*100).toFixed(1)+"%",pos:(W>cw2?x0/(W-cw2)*100:0).toFixed(1)+"% "+(H>ch?y0/(H-ch)*100:0).toFixed(1)+"%"}}
function gdCamDemoHtml(){var d=gdCamDemoPick();if(!d)return'<div class="gdpg-cam">'+GD_CAM_SVG+'</div>';
  /* the marker that opens: the one with the most room under it */
  var o=d.ms.slice().sort(function(a,b){return a.y-b.y})[0];
  return'<div class="gdpg-view" aria-hidden="true"><span class="gdpg-view__pic" style="background-image:url('+startPicUrl()+');background-size:'+d.size+';background-position:'+d.pos+'"></span>'+
    d.ms.map(function(x,i){return'<span class="gdpg-view__mk'+(x===o?" gdpg-view__mk--open":"")+'" data-cdmk="'+esc(x.m.id)+'" style="left:'+x.x.toFixed(1)+'%;top:'+x.y.toFixed(1)+'%;--i:'+i+'"><canvas></canvas></span>'}).join("")+
    '<span class="gdpg-view__tag ts-mat-solid--lip-s'+(o.x<34?" at-l":o.x>66?" at-r":"")+'" style="--x:'+o.x.toFixed(1)+'%;top:'+o.y.toFixed(1)+'%"><b>'+esc(L(o.m.name))+'</b></span>'+
    '<i class="gdpg-view__c gdpg-view__c--a"></i><i class="gdpg-view__c gdpg-view__c--b"></i><i class="gdpg-view__c gdpg-view__c--c"></i><i class="gdpg-view__c gdpg-view__c--d"></i></div>'}
function gdCamDemoPaint(Lr){Lr.querySelectorAll("[data-cdmk]").forEach(function(b){var id=b.dataset.cdmk,pl=D.wall.pois.filter(function(x){return(x.point||x.id)===id})[0];if(pl)markerPaint(b,{id:id},pl)})}
/* the pages' entrances (round L3d): the container is there, its parts follow in reading order, each family on its own axis (the figure
   scales in, the title rises, the line fades, the buttons come from below one after another, the top strip from above): never all from one
   side. tween: MotionService, per part its opacity + translate or scale, a delay per part (USS transition-delay), cut under Reduce Motion */
function gdPgEnter(Lr){if(motionOf("transition")!=="play")return;var D0=motionMs("slow"),E=motionEase("out"),step=60,n=0;
  var go=function(sel,from,gap){Lr.querySelectorAll(sel).forEach(function(el){if(!el.animate)return;var f={opacity:0};if(from.translate)f.translate=from.translate;if(from.scale)f.scale=from.scale;
      el.animate([f,{opacity:1,translate:"0 0",scale:"1"}],{duration:D0,delay:n*step,easing:E,fill:"backwards"});n+=gap==null?1:gap})};
  /* round L3g: the camera's panel rises from the foot over the wall first; Azu's two ways in come from opposite sides */
  go(".gdpg-panel > .gdpg-body",{translate:"0 48px"},0);
  go(".gdpg-top",{translate:"0 -10px"},0);go(".gdpg-art,.gdpg-view,.gdpg-cam",{scale:".88"});go(".gdpg-t",{translate:"0 16px"});go(".gdpg-l",{});
  go(".chs-head",{translate:"0 -12px"});go(".chs-pv",{scale:".94"});go(".chs-q",{translate:"0 18px"});go(".chs-foot",{});
  go(".gdpg-ask",{translate:"0 10px"});go(".gdpg-ways .ts-choice__opt:nth-child(odd)",{translate:"-28px 0"});go(".gdpg-ways .ts-choice__opt:nth-child(even)",{translate:"28px 0"});
  go(".gdpg-foot:not(.gdpg-ways) > *",{translate:"0 22px"})}

var GD_CAMOFF_SVG=uiIcon("cameraOff");
/* the phone's own words (its request, its Settings): not the app's, so not in Languages & Terms; the Lab's stand-in says them */
var GD_SYS={title:T("Allow the camera?","Permitir a câmara?"),allow:T("Allow","Permitir"),deny:T("Don't Allow","Não permitir"),standin:T("The phone's own request · a stand-in in the Lab","O pedido do próprio telemóvel · uma simulação no Lab"),
  back:T("Back to the app","Voltar à app"),settings:T("Settings","Definições"),access:T("Allow access to","Permitir acesso a"),camera:T("Camera","Câmara"),setin:T("The phone's Settings · a stand-in in the Lab","As Definições do telemóvel · uma simulação no Lab")};
function gdAzuOn(){return gbAzu()}
/* the one pages layer: never the fading ghost of a page that left (screen/start.js entryGhost: a run started under it painted into the ghost and vanished with it, round L3h) */
function gdPagesLayer(){ph.querySelectorAll(".gdpages.gd-out:not(.ent-ghost)").forEach(function(x){x.remove()});var L=ph.querySelector(".gdpages:not(.ent-ghost)");
  if(!L){L=document.createElement("div");L.className="gdpages";L.setAttribute("role","dialog");L.setAttribute("aria-modal","true");ph.appendChild(L)}return L}
function gdPagesUnpaint(){var L=ph.querySelector(".gdpages:not(.gd-out):not(.ent-ghost)");if(!L)return;L.classList.add("gd-out");L.removeAttribute("aria-modal");setTimeout(function(){L.remove()},motionOf("transition")!=="play"?0:220)}
/* Azu on a page: the tile it forms from, and Azu (the guide's own still: the 3D model's picture) */
function gdPgAzu(it){if(!gdAzuOn()||it.azu==="none")return"";return'<div class="gdpg-art" data-azu="'+(motionOf("mascot")!=="play"?"still":it.azu)+'"><span class="gdpg-tile">'+TILE+'</span><span class="gdpg-azu">'+mascotStill()+'</span></div>'}
function gdPgSys(it){return'<div class="gdpg-sys"><div class="gdpg-scrim"></div><div class="gdpg-alert" role="alertdialog" aria-label="'+esc(L(GD_SYS.title))+'"><b>'+esc(L(GD_SYS.title))+'</b><p>'+TXH(it.usage||"gd_pg_cam_usage")+'</p>'+
  '<div class="gdpg-abtn"><button type="button" data-gdpg="sys:deny">'+esc(L(GD_SYS.deny))+'</button><button type="button" data-gdpg="sys:allow">'+esc(L(GD_SYS.allow))+'</button></div></div><span class="gdpg-standin">'+esc(L(GD_SYS.standin))+'</span></div>'}
function gdPgSet(){var on=G.gd.camPerm==="allowed";return'<div class="gdpg-set" role="dialog" aria-label="'+esc(L(GD_SYS.settings))+'"><button type="button" class="gdpg-setback" data-gdpg="back"><span aria-hidden="true">&#8249;</span> '+esc(L(GD_SYS.back))+'</button>'+
  '<h3>'+esc(L(GD_SYS.settings))+'</h3><small>'+esc(L(GD_SYS.access))+'</small><div class="gdpg-setrow"><span>'+esc(L(GD_SYS.camera))+'</span><button type="button" class="gdpg-sw" role="switch" aria-checked="'+on+'" aria-label="'+esc(L(GD_SYS.camera))+'" data-gdpg="switch"><i></i></button></div>'+
  '<span class="gdpg-standin">'+esc(L(GD_SYS.setin))+'</span></div>'}
/* the page now, drawn (anim: it comes in, and Hello's Azu forms; a redraw for the language or the words keeps it still) */
function gdPagePaint(anim){var Pl=G.gd.pages,n=gdPageNow();if(!Pl||!n||noDraw)return;var it=n.it||D.guidance.items.pg_camera,kind=n.direct?"camera":it.page,Lr=gdPagesLayer();
  Lr.dataset.page=kind;Lr.dataset.cam=Pl.cam||"";Lr.classList.toggle("gd-still",motionOf("transition")!=="play");Lr.setAttribute("aria-label",it.label);
  /* round L3g: the dots count the pages (the camera is a panel on the wall, not a page); the language chip on every page (screen/start.js) */
  var pgs=Pl.run.filter(function(x){return!/^pg_camera/.test(x)}),pi=pgs.indexOf(Pl.run[Pl.i]),panel=kind==="camera";
  var dots='<div class="gdpg-dots" role="img" aria-label="'+esc(fmt(TXT("gd_pg_dots"),pi+1,pgs.length))+'">'+(pgs.length>1&&!panel?compHtml("progress",{form:"dots",n:pi+1,m:pgs.length,label:""}):"")+'</div>';
  /* a page whose Language chip row is Hidden (Azu's welcome: its langChip) draws none (round L3h: the row had stopped reaching the phone) */
  var lang=panel||((kind==="hello"||kind==="custom")&&it.langChip===false)?"":entryLangHtml();
/* round L2f: every first page stands on the entry's backdrop (screen/start.js entryBgHtml): Hello and the camera's page with a clear band, Choose with the picture faint */
  /* round L3g: the camera's panel stands on the wall itself (no backdrop, no top strip); the page before it fades away over it */
  var top=panel?"":entryBgHtml()+'<div class="gdpg-top">'+dots+lang+'</div>';if(anim&&panel&&Lr.innerHTML&&!Lr.classList.contains("gdpg-panel"))entryGhost(Lr);
  Lr.classList.toggle("gdpg-panel",panel);ph.classList.toggle("gd-panel-up",panel);Lr.classList.toggle("ent-figure",kind==="hello");Lr.classList.toggle("ent-words",kind==="choose");
  /* Choose (screen/choose.js): its questions, Let's go and Skip; Who's exploring alone is the audiences' own screen, in the layer */
  if(kind==="choose"){var pgk=n.q&&n.q.charAt(0)==="@"?n.q.slice(1):"",qs=pgk?chsOnPage(Pl.chs,pgk):n.q?[n.q]:Pl.chs;Lr.dataset.q=qs.join(",");Lr.dataset.chpage=pgk;
    if(qs.length===1&&qs[0]==="aud"){var ha=top+"|aud|"+langNow().lang+"|"+P.profile.audience;if(!anim&&Lr._html===ha&&Lr.querySelector(".onb"))return;Lr._html=ha;Lr.innerHTML=top+'<div class="gdpg-stage"></div>';onbShow(Lr.querySelector(".gdpg-stage"));return}
    var hc=top+'<div class="gdpg-body gdpg-chs">'+chooseHtml(qs,pgk)+'<div class="gdpg-foot">'+compHtml("button",{label:TXT("gd_pg_go"),kind:"main",width:"full",attrs:' data-gdpg="next"'})+compHtml("button",{label:TXT("gd_pg_skip"),kind:"text",attrs:' data-gdpg="skip"',hook:"gdpg-skip"})+'</div></div>';
    if(!anim&&Lr._html===hc)return;var sc=Lr.querySelector(".chs"),y=sc?sc.scrollTop:0;Lr._html=hc;Lr.innerHTML=hc;gdCamDemoPaint(Lr);var b2=Lr.querySelector(".gdpg-body");if(!anim){Lr.querySelector(".chs").scrollTop=y;return}
    gdPgEnter(Lr);Lr.setAttribute("tabindex","-1");Lr.focus({preventScroll:true});return}
  var off=kind==="camera"&&(Pl.cam==="refused"||Pl.cam==="settings"),t=off?it.offTitle:n.direct?"":it.title,s=off?it.offSays:n.direct?"":it.says;
  var art=kind==="camera"?(off?'<div class="gdpg-cam off">'+GD_CAMOFF_SVG+'</div>':gdCamDemoHtml()):gdPgAzu(it);
  var bs=off?[{word:it.offGo||"gd_pg_off_go",act:"offgo"},{word:it.offSettings,act:"settings"}]:n.direct?[]:(it.buttons||[]).filter(function(b){return b&&b.word&&gdHasWords(b.word)}).slice(0,2);
  /* round L3g: Azu's welcome ends on his question and its two ways in (choice cards); the camera's panel has no Skip (both its buttons go on) */
  var foot=kind==="hello"&&!n.direct?gdPgWays(it,bs):'<div class="gdpg-foot">'+bs.map(function(b,i){/* round L1c: the kit's button (its lip in Playful), the first the main, the second outlined */return compHtml("button",{label:TXT(b.word),kind:i?"outline":"main",width:"full",attrs:' data-gdpg="'+b.act+'"',hook:"gdpg-b "+(i?"gdpg-sec":"gdpg-pri")})}).join("")+
    (panel||n.direct?"":compHtml("button",{label:TXT("gd_pg_skip"),kind:"text",attrs:' data-gdpg="skip"',hook:"gdpg-skip"}))+'</div>';
  var mid='<div class="gdpg-mid'+(kind==="camera"&&!off?" gdpg-mid--demo":"")+'">'+art+'<div class="gdpg-words">'+(t&&gdHasWords(t)?'<h2 class="gdpg-t">'+TXH(t)+'</h2>':"")+(s&&gdHasWords(s)?'<p class="gdpg-l">'+TXH(s)+'</p>':"")+'</div></div>';
  var sys=kind==="camera"&&Pl.cam==="prompt"?gdPgSys(it):kind==="camera"&&Pl.cam==="settings"?gdPgSet():"";
  /* a redraw that changes nothing keeps the page as it is (an entrance or Azu's forming goes on) */
  var html=top+'<div class="gdpg-body'+(panel?" ts-mat-solid--lip":"")+'">'+mid+foot+'</div>'+sys;if(!anim&&Lr._html===html)return;Lr._html=html;Lr.innerHTML=html;
  var body=Lr.querySelector(".gdpg-body"),al=Lr.querySelector(".gdpg-alert,.gdpg-set");
  gdCamDemoPaint(Lr);if(anim)gdPgEnter(Lr);
  if(al&&motionOf("transition")==="play"&&al.animate)al.animate([{opacity:0,scale:".94"},{opacity:1,scale:"1"}],{duration:motionMs("fade"),easing:motionEase("out")});
  /* the screen reader starts at the page (the dialog, its label), or at the phone's request when it shows */
  gdPgForm(Lr,anim&&!Pl.cam);if(anim&&kind==="hello"&&!Pl.preview)gdPgSay(it);var f=Lr.querySelector(".gdpg-alert,.gdpg-set")||Lr;if(f.tabIndex<0||!f.hasAttribute("tabindex"))f.setAttribute("tabindex","-1");f.focus({preventScroll:true})}
/* Azu's welcome's ways in (round L3g): his question, then two choice cards (Guide me with the tour's honest minutes; On my own). Unity:
   the page's ChoiceView pair, their order from the item's buttons */
function gdPgWays(it,bs){var r=typeof wlRoute==="function"?wlRoute():null,min=r&&typeof rtHonestMin==="function"?Math.max(1,rtHonestMin(r)||1):0;
  return'<div class="gdpg-foot gdpg-ways">'+(it.ask&&gdHasWords(it.ask)?'<p class="gdpg-ask">'+TXH(it.ask)+'</p>':"")+
    compHtml("choice",{layout:"list",items:bs.map(function(b){var l=b.line&&gdHasWords(b.line)?TXT(b.line):"";if(b.act==="guided")l=min&&l?fmt(l,fmtNum(min)):"";return{text:TXT(b.word),line:l,icon:b.icon||"spark",attrs:' data-gdpg="'+esc(b.act)+'"'}}),sel:-1})+'</div>'}
/* Azu speaks his welcome (round L3g): his line, then his question, once he has formed (the voice service: the set's recorded line, else
   the phone's voice); a page change stops him */
function gdPgSay(it){var ks=[it.says,it.ask].filter(function(k){return k&&gdHasWords(k)});if(!ks.length)return;clearTimeout(G.gd.pgSay);
  var here=function(){var n=gdPageNow();return!!(n&&n.it&&n.it.page==="hello")},next=function(i){if(i>=ks.length||!here())return;say(TXT(ks[i]),function(){next(i+1)},function(){},{owner:"guidance/present"})};
  G.gd.pgSay=setTimeout(function(){next(0)},(motionOf("mascot")==="play"?motionMs("long"):0)+200)}
/* Hello: the tile turns in and dissolves, Azu rises from it, then waves (Reduce Motion, Appears, or a redraw: Azu is simply there) */
function gdPgForm(Lr,anim){var art=Lr.querySelector(".gdpg-art");if(!art)return;var t=art.querySelector(".gdpg-tile"),a=art.querySelector(".gdpg-azu");
  if(!anim||motionOf("mascot")!=="play"||art.dataset.azu!=="form"||!a.animate){art.classList.add("gd-formed");return}
  var ms=motionMs("long");
  t.animate([{opacity:0,scale:".45",rotate:"-90deg"},{opacity:1,scale:"1",rotate:"0deg",offset:.42},{opacity:1,scale:"1",rotate:"0deg",offset:.58},{opacity:0,scale:"1.18",rotate:"0deg"}],{duration:ms,easing:motionEase("out"),fill:"forwards"});
  a.animate([{opacity:0,scale:".5",translate:"0 14px"},{opacity:0,scale:".5",translate:"0 14px",offset:.5},{opacity:1,scale:"1.06",translate:"0 -2px",offset:.82},{opacity:1,scale:"1",translate:"0 0"}],{duration:ms,easing:motionEase("out"),fill:"backwards"});
  a.animate([{rotate:"0deg"},{rotate:"-11deg",offset:.18},{rotate:"9deg",offset:.42},{rotate:"-7deg",offset:.66},{rotate:"4deg",offset:.84},{rotate:"0deg"}],{duration:ms,delay:ms,easing:motionEase("inout")});
  setTimeout(function(){art.classList.add("gd-formed")},ms)}
/* the pages' controls: real taps (the language chip, the buttons, Skip, the camera's request, Settings' switch and Back) */
ph.addEventListener("click",function(e){var b=e.target.closest("[data-gdpg]");if(!b||!G.gd.pages)return;e.stopPropagation();var a=b.dataset.gdpg;
  if(a==="next")gdPagesNext();else if(a==="how")gdPagesNext(true);else if(a==="skip")gdPagesSkip();else if(a==="camera")gdCamAsk();
  else if(a==="sys:allow")gdCamAnswer(true);else if(a==="sys:deny")gdCamAnswer(false);else if(a==="settings")gdCamSettings();else if(a==="retry")gdCamRetry();else if(a==="offgo")gdCamOffGo();else if(a==="later")gdCamLater();else if(a==="guided"||a==="own")gdPagesEntry(a);
  else if(a==="switch")gdCamSwitch();else if(a==="back")gdCamBack()},true);
/* the wall under the pages never takes a touch, a drag or the wheel meant for a page */
["pointerdown","pointermove","wheel"].forEach(function(t){window.addEventListener(t,function(e){if(G.gd.pages&&e.target&&e.target.closest&&e.target.closest(".gdpages"))e.stopPropagation()},{capture:true,passive:true})});
/* a redraw (the language, dark, the words in the Editor) draws the page again, still */
on("renderPhone.after",function(){if(G.gd.pages&&!noDraw)gdPagePaint(false)});
/* ----- round 9 (_3.8 section 3.4), the pull's look. Things to try: a short sheet in the card's own look (the paper, the hairlines and the
   radius of Settings and the Contents sheet, no new style), one focal point (the count), then one row a feature in the Editor's order: a
   tick when done, the feature in a few words, and Show me (44 px). The line at the top: "3 of 8 tried" and a thin bar; once every row is
   done, one line says so (the rows stay, ticked; the ✦ menu still opens it). Show me (the sheet's, and Ask Azu's Show me card under a
   "how do I…" answer) plays the item's gesture on its target (round 6's Show me: its ghost finger and ring, gdFinger and gdRing; its own end, so an older Show me never cuts it short), taking the visitor there first:
   the wall for a marker, the card at its element for a cue (cuePlace), a tour at Mini for the guide's Pause; it writes no memory.
   Unity: the sheet a UI Toolkit panel like the card's sheets (a VisualElement with the card's USS: background, border, radius; a ListView
   of rows, each a Label, a tick and a Button; the bar a VisualElement whose width is the share done); Show me the ghost finger's sprite
   and its tween (as round 6); the Show me card a link card of Ask Azu's answer (a Button styled as its other cards) ----- */
function gdTryHtml(){var V=P.gdVisitor,rows=gdTryDefs(),c=gdTryCount(V,rows),all=c.n>0&&c.done===c.n;
  return'<div class="gdtry" role="dialog" aria-label="'+TXH("gd_try")+'"><div class="gdtry-h"><b>'+TXH("gd_try")+'</b><button type="button" class="gdtry-x" data-gdtryx="1" aria-label="'+TXH("close")+'">&#10005;</button></div>'+
    '<p class="gdtry-n'+(all?" all":"")+'" role="status">'+(all?TXH("gd_try_all"):esc(fmt(TXT("gd_try_count"),c.done,c.n)))+'</p>'+
    '<div class="gdtry-bar" aria-hidden="true"><i style="width:'+(c.n?Math.round(c.done/c.n*1000)/10:0)+'%"></i></div>'+
    '<ul class="gdtry-list">'+rows.map(function(it){var d=gdTryDone(it,V);return'<li class="gdtry-row'+(d?" done":"")+'" data-gdtryrow="'+it.id+'"><span class="gdtry-tick" role="img" aria-label="'+(d?TXH("gd_try_done"):TXH("gd_try_todo"))+'">'+(d?"&#10003;":"")+'</span>'+
      '<span class="gdtry-w">'+esc(gdTryWord(it))+'</span><button type="button" class="gdtry-show" data-gdtryshow="'+it.id+'">'+TXH("gd_btn_show")+'<span aria-hidden="true">&#8250;</span></button></li>'}).join("")+'</ul></div>'}
/* drawn with the phone (a redraw keeps it); a newer Editor demo closes the one an older demo opened */
on("renderPhone.after",function(){var o=ph.querySelector(".gdtry");if(o)o.remove();if(overlayOn("try")&&G.gd.tryOwner!=null&&G.gd.tryOwner!==G.demoSeq){setOverlay("try",false);G.gd.tryOwner=null}
  if(!overlayOn("try")||ui.view!=="main"||noDraw)return;ph.insertAdjacentHTML("beforeend",gdTryHtml())});
/* Settings › The guide: Things to try › (the same sheet), after Show the tips again */
on("settingsSlot.guide",function(h){return gdTryDefs().length?h+'<button type="button" class="vtry" data-gdtry="settings"><span>'+TXH("gd_try")+'</span><span aria-hidden="true">&#8250;</span></button>':h});
/* Show me: the visitor taken to the target (a marker: the wall; a cue: the card at its element; the guide's Pause: a tour at Mini; the ✦:
   where it shows, else the wall), then the gesture once; while it plays the scheduler is quiet (context.showing) */
function gdTryShow(id,from){var it=gdTryItem(id);if(!it)return false;var why=gdPullGate();if(why){gdLog("skipped","Show me ("+it.label+"): "+why);return false}
  setOverlay("try",false);G.gd.tryOwner=null;setOverlay("settings",false);setOverlay("contents",false);setOverlay("menu",false);if(G.gd.cur)gdStop("the visitor asked: Show me");gdFingerStop();
  var n=G.gd.tryN=(G.gd.tryN||0)+1,w=gdTryPlace(it);G.gd.tryShow={id:it.id,from:from,n:n,where:w.where,played:false,realUntil:performance.now()+w.ms+3400};
  gdLog("shown","(pulled) Show me: "+gdTryWord(it)+" ("+from+"), on "+w.where);clearTimeout(G.gd.tryT);G.gd.tryT=setTimeout(function(){gdTryPlay(it,n)},w.ms);return true}
function gdTryPlace(it){
  if(it.form==="cue"){cuePlace(it.id);return{where:"the card, at its element",ms:820}}
  if(it.about==="pause"){goScreen("main");if(!G.on){sheetTo("full");renderPhone(false);P.introSeen=true;startTour()}G.askOpen=false;ui.dockH="mini";if(G.paused)resumeTour();renderGuide();return{where:"a tour, at its Pause",ms:900}}
  var wall=/^(marker|middle|point)$/.test(it.about);
  if(!wall&&gdTarget(it)){if(ui.view==="main")renderPhone(true);return{where:"the screen as it is",ms:160}}
  if(G.on)stopTour();setOverlay("ask",false);goScreen("main",{stop:"closed"});renderPhone(false);
  /* no marker in view: the camera turns to the point with a card (the phone moves in the app; the Lab pans the picture) */
  if(wall&&!gdMarker()){var pc=(D.wall.wallPois||[]).filter(function(p){return p.card})[0];if(pc&&typeof agCenter==="function")agCenter(pc.id)}return{where:"the wall",ms:520}}
function gdTryPlay(it,n){var s=G.gd.tryShow;if(!s||s.n!==n)return;G.gd.hopMs=0;var f=null,M=null,el=null;
  if(it.form==="cue"){el=cueEl(it.about);if(!el){gdLog("skipped","Show me ("+it.label+"): "+(GD_CUE_NO[it.about]||"its part is not on the screen"));return}
    var g=GD_GESTURE[it.about];if(g==="drag"||g==="swipe")f=gdFinger(it,null,el,g);
    else{var te=it.about==="navbar"&&el.querySelector("[data-navsec]")||el,B=gdPR(te);M={x:(B.l+B.r)/2,y:(B.t+B.b)/2,rect:B,box:B};f=gdFinger(it,M,null,"tap")}}
  else{M=gdTarget(it);if(!M){gdLog("skipped","Show me ("+it.label+"): its target is not on the screen");return}if(it.about==="pause")M.avoid=gdDockWords();f=gdFinger(it,M,null,GD_GESTURE[it.about]||"tap");if(!M.rect){var rg=gdRing({about:it.about},motionOf("travel")==="play");if(rg){rg.style.left=Math.round(M.x)+"px";rg.style.top=Math.round(M.y)+"px"}}}
  s.played=true;s.gesture=f?f.dataset.gesture:"";s.view=ui.view;s.stop=ui.stop;s.tour=!!G.on;s.box=M?(M.rect||M.box||{l:M.x-GD_RING,t:M.y-GD_RING,r:M.x+GD_RING,b:M.y+GD_RING}):gdPR(el);s.end=f?[+f.dataset.endx,+f.dataset.endy]:null;
  clearTimeout(G.gd.tryEndT);G.gd.tryEndT=setTimeout(function(){if(G.gd.tryN!==n||G.gd.cur)return;gdFingerStop();ph.querySelectorAll(".gdring").forEach(function(x){x.remove()})},motionOf("hand")!=="play"?2600:2500)}
/* the words beside the guide's Pause (the dock's line and hint, Azu's bubble above it): the finger keeps off them */
function gdDockWords(){var o=[],pr=ph.getBoundingClientRect(),q=pr.height/ph.offsetHeight;ph.querySelectorAll(".gdock .gd-stop,.gdock .gd-cap,.gdock .gd-hint,.gbubble").forEach(function(e){if(!gdSeen(e))return;
  /* the words' own extent (a Range over them), not their box: the line's box runs on under the buttons */
  var rg=document.createRange();rg.selectNodeContents(e);var r=rg.getBoundingClientRect();if(r.width>0&&r.height>0)o.push({l:(r.left-pr.left)/q,t:(r.top-pr.top)/q,r:(r.right-pr.left)/q,b:(r.bottom-pr.top)/q})});return o}
/* Ask Azu's Show me card, under a "how do I…" answer (the live agent's show_how, or the offline match): the agent's other cards' look */
on("agTurnHtml.html",function(h,turn){if(!turn||!turn.shows||!turn.shows.length)return h;
  return h+'<div class="gdhows">'+turn.shows.map(function(id){var it=gdTryItem(id);if(!it)return"";return'<button type="button" class="gdhowc" data-gdhow="'+esc(id)+'"><span class="gdhowc-ic" aria-hidden="true">'+GD_FINGER+'</span><b>'+TXH("gd_btn_show")+'</b><small>'+esc(gdTryWord(it))+'</small><i aria-hidden="true">&#8250;</i></button>'}).join("")+'</div>'});
/* the taps: the ✕, a row's Show me, Settings' link, Ask's Show me card */
ph.addEventListener("click",function(e){var t=e.target.closest("[data-gdtry],[data-gdtryx],[data-gdtryshow],[data-gdhow]");if(!t)return;e.stopPropagation();e.preventDefault();
  if(t.dataset.gdtryx){gdTryClose();return}if(t.dataset.gdtry){gdTryOpen(t.dataset.gdtry==="settings"?"Settings › The guide":t.dataset.gdtry);return}
  if(t.dataset.gdtryshow){gdTryShow(t.dataset.gdtryshow,"Things to try");return}if(t.dataset.gdhow){gdTryShow(t.dataset.gdhow,"Ask the mascot")}},true);

/* ----- round 12, Fun › On the tour: the beats' look (research_tour_entertainment.md 5.1, 5.3, 4.5). A beat shows in the panel: the beat card
   (`.gdbeat`), one opaque surface in the Look's own colours, set on the dock (at Mini: the dock's controls, its progress line and the quiz's
   star stay below it) or at the foot of the phone at Compact; Azu stands on its top edge. Its line is spoken (the tour's voice is on), the
   word being said lit; its chips are 44 px or more; it never covers words being told (a beat plays at a seam: nothing is told then).
   - The quiz promise: its line, the star at the end of the progress line (every Look), Deal / No quiz, thanks for 4 s (waiting: Deal);
     Expert: Want three tough questions? Yes, please / No, thanks (waiting: no, an opt-in).
   - The breather: its line, Azu drinks (the prop beside Azu, 0 px over words: mascot/play.js's azMoment; a fan in summer, a scarf in
     winter), then Go on / A question first (8 s: Go on). A question first: the panel opens at Peek, the talk button listens; once
     answered, "Back to our story." and the next step. The cookie, the same before the last step.
   - The quiz (the finale): Time for my questions!, then each question (2-3 choices, Not sure; tap always, or say it), right / wrong with
     its why, Show me (the block it came from), no timer; the score (never mocking) and the best here; Skip the quiz.
   - Guess the year: its line and the step's question, a slider in the author's range (Tell me; Not now for 4 s); the step says the year;
     after it, the two pins (the guess, the answer) and Azu's reaction by distance (3 bands).
   - A game's Not now (its 4 s chip): two this visit end the games for the visit, said once.
   Unity: the beat card a UXML template in the dock's sheet (its Look's USS); the chips UI Toolkit Buttons; the 4 s bar a scale
   transition; the quiz the knowledge-check views of 8A (Choice.Mark, VerdictMark, CardIcons.VectorGlyph); the slider a SliderInt with
   the Before / After handle and two pin elements placed by value; the speech the platform recogniser's text through gdQuizMatch's rules
   (plain C#) ----- */
function gdBeatLook(){return typeof dkLook==="function"?dkLook():"ink"}
/* where the card sits: on the dock's top edge (Mini), at the foot above the ✦ (Compact), else 16 px from the foot */
function gdBeatPlace(){var b=ph.querySelector(".gdbeat");if(!b)return;var lk=gdBeatLook();if(!b.classList.contains("bt-"+lk)){b.classList.remove("bt-ink","bt-paper","bt-player","bt-prompter");b.classList.add("bt-"+lk)}var H=ph.offsetHeight,d=ph.querySelector(".gdock"),w=ph.querySelector(".gbtn-wrap"),bot=16;
  if(d&&d.getClientRects().length){var r=phRect(d);bot=Math.round(H-r.t+10)}else if(w&&w.getClientRects().length){var q=phRect(w);bot=Math.round(H-q.t+10)}
  b.style.bottom=bot+"px";var m=ph.querySelector(".mascot");if(m&&m.getClientRects().length&&!b.classList.contains("bt-away")){var br=phRect(b),mh=m.offsetHeight||64;ph.style.setProperty("--gd-bt-top",Math.max(64,Math.round(br.t-mh+8))+"px");m.classList.add("gd-onbeat")}
}
/* round 19 (19.6, print 17: the quiz promise's dark card covered the hero's line "Royal palace, lost in 1755"): a beat card is part of what
   covers the card's foot (guide/dock.js's freeHeight), so a step told at the hero (the teaser, the end) puts the hero's words 12 px above
   it, as above the panel (guide/person.js's placeStep and keepStepClear); while the card shows, the words only rise (its chips come and go).
   Unity: the same offset on the card's ScrollView */
/* the line's words, each its own span (the word being said lit) */
function gdBeatWords(t){return String(t||"").split(/(\s+)/).map(function(w){return/^\s+$/.test(w)?w:'<span class="btw">'+esc(w)+'</span>'}).join("")}
/* a beat's line: spoken through the one order of voices (say), its word lit; with a screen reader on, announced (aria-live) instead.
   then(): when it has been said (or its time by its words, whichever first: a voice that never ends never holds the tour) */
function gdBeatSay(t,then,sel){var B=G.gd.bt;if(!B)return;var my=B.lineSeq=G.gd.lineN=(G.gd.lineN||0)+1,c={t:String(t||""),sel:sel,my:my,k:0,done:false},fin=function(){if(c.done||G.gd.bt!==B||B.lineSeq!==my)return;if(B.frozen){c.pend=true;return}c.done=true;gdBTClr(B,"sayT");ph.querySelectorAll(".gdbeat .btw.on").forEach(function(w){w.classList.remove("on")});if(then)then()};c.fin=fin;B.sayCur=c;
  ph.querySelectorAll(".gdbeat .btw.on").forEach(function(w){w.classList.remove("on")});var p=ph.querySelector(".gdbeat "+(sel||".bt-line"));if(p){p.innerHTML=gdBeatWords(t);p.setAttribute("aria-label",t)}if(!sel)B.said=t;var n=String(t).split(/\s+/).filter(Boolean).length,ms=n*60000/(170*(typeof guideSpeed==="function"?guideSpeed():1))+900;
  if(LAB.gdSR){c.sr=true;gdBT(B,"sayT",fin,Math.min(ms,2600));return}gdBT(B,"sayT",fin,ms+1400);if(B.frozen){c.cut=true;return}gdBeatVoice(B,c,0)}
/* the line said from its word k0 (0: the whole line; after a pause, from the word it stopped at: the voice service seeks the same line's
   clip, so a recorded line stays recorded), its word lit */
function gdBeatVoice(B,c,k0){var n=(c.t.match(/\S+/g)||[]).length;if(k0>=n){c.fin();return}
  c.k0=k0;try{say(c.t,function(k){if(G.gd.bt!==B||B.lineSeq!==c.my||B.frozen)return;c.k=k;markWord(k,null)},c.fin,{from:k0,owner:"guidance/present"})}catch(e){}}
/* ----- round 18 (Ask during a game, guide/game-ask.js): a beat's timers and its clock run on the game's clock. gdBT arms one of the
   beat's named timers (waitT, sayT, notNowT, stepT), gdBTClr clears it; while the game is paused (B.frozen) none runs: gdBeatFreeze(B,true)
   keeps each one's time left, stops the bars' animations and cuts the line being said at its word; gdBeatFreeze(B,false) arms them again
   with the time they had left and says the rest of the line from that word. gdBeatClock: the game's time, the paused time left out.
   Unity: the beat's coroutines wait on a GameClock (unscaled time summed while not paused), the bars' USS transitions paused ----- */
function gdBT(B,k,fn,ms){gdBTClr(B,k);var T=B.tm||(B.tm={}),r=T[k]={fn:fn,left:Math.max(0,+ms||0),at:performance.now(),id:0};if(!B.frozen)gdBTArm(B,k,r);return r}
function gdBTArm(B,k,r){var T=B.tm;r.at=performance.now();r.id=setTimeout(function(){if(T[k]===r){delete T[k];r.fn()}},r.left);B[k]=r.id}
function gdBTClr(B,k){var T=B&&B.tm;if(!T||!T[k])return;clearTimeout(T[k].id);delete T[k]}
function gdBTLeft(B,k){var r=B&&B.tm&&B.tm[k];if(!r)return null;return B.frozen?r.left:Math.max(0,r.left-(performance.now()-r.at))}
function gdBeatClock(B){B=B||G.gd.bt;if(!B||!B.clk)return 0;return B.clk.acc+(B.frozen?0:performance.now()-B.clk.at)}
function gdBeatFreeze(B,on){if(!B||!!B.frozen===!!on)return;var now=performance.now(),T=B.tm||{},c=B.sayCur;
  if(on){B.frozen=true;if(B.clk)B.clk.acc+=now-B.clk.at;Object.keys(T).forEach(function(k){var r=T[k];clearTimeout(r.id);r.left=Math.max(0,r.left-(now-r.at))});
    ph.querySelectorAll(".gdbeat .bt-bar").forEach(function(x){x.dataset.ps=x.style.animationPlayState||"";x.style.animationPlayState="paused"});
    if(c&&!c.done&&!c.sr){c.cut=true;G.utter=null;stopSpeech()}return}
  B.frozen=false;if(B.clk)B.clk.at=now;Object.keys(T).forEach(function(k){gdBTArm(B,k,T[k])});
  ph.querySelectorAll(".gdbeat .bt-bar").forEach(function(x){x.style.animationPlayState=x.dataset.ps||"";delete x.dataset.ps});
  if(c&&!c.done){if(c.pend){c.pend=false;c.fin()}else if(c.cut){c.cut=false;gdBeatVoice(B,c,c.k||0)}}}
/* the card: its eyebrow, its line, its body (chips, the quiz, the slider) and foot */
/* P3.4a2: the card is the Bubble (components/talk.js, solid, no tail): its signature (the Bubble's Signed option: ✦ and the name) is the
   card's eyebrow (bt-eye); the beat keeps its Look's surface and its place over the dock */
function gdBeatHtml(B){var L=gdBeatLook();return compHtml("bubble",{surface:"solid",tail:"none",form:"floating",hook:"gdbeat bt-"+L+(B.kind?" bk-"+B.kind:"")+(motionOf("transition")!=="play"?"":" bt-in"),
  attrs:' role="dialog" aria-label="'+esc(B.label||"")+'" aria-live="polite"',who:B.eye||mascotName().toUpperCase(),signHook:"bt-eye",
  html:'<p class="bt-line">'+gdBeatWords(B.said||"")+'</p><div class="bt-body"></div><div class="bt-foot"></div>'})}
function gdBeatDraw(B){var o=ph.querySelector(".gdbeat");if(o)o.remove();ph.insertAdjacentHTML("beforeend",gdBeatHtml(B));ph.classList.add("gd-beating");gdBeatPlace()}
function gdBeatBody(h,foot){var b=ph.querySelector(".gdbeat .bt-body"),f=ph.querySelector(".gdbeat .bt-foot");if(b)b.innerHTML=h||"";if(f)f.innerHTML=foot||"";gdBeatPlace()}
function gdBeatEye(t){var e=ph.querySelector(".gdbeat .bt-eye");if(e)e.textContent=t}
/* a chip; a timed one carries its bar (it empties over its seconds: the 4 s Not now, the 8 s Go on) */
/* P3.4a2: the card's answers are Buttons (components/buttons.js; 48 pt pills): the main one the accent (pri), the others tonal, Skip the
   soft text one; a timed one carries its bar (the host's live child) */
function gdBtBtn(attrs,word,cls,bar){return compHtml("button",{label:word,kind:/\bpri\b/.test(cls)?"main":/\bbt-skip\b/.test(cls)?"soft":"tonal",hook:"bt-chip"+(cls?" "+cls:""),attrs:attrs,after:bar||""})}
function gdBeatChip(act,word,cls,secs){return gdBtBtn(' data-gdbt="'+act+'"',word,cls,secs?'<i class="bt-bar" style="animation-duration:'+secs+'s"></i>':"")}
/* a timed wait: then() after s seconds (cancelled by any answer: a new wait or the card's end) */
function gdBeatWait(s,then){var B=G.gd.bt;if(!B)return;gdBT(B,"waitT",function(){if(G.gd.bt===B)then()},s*1000)}
/* the card's end: the beat ends (gdStop: its memory, its how), then the tour's next step (the hold released) */
function gdBeatFinish(why,how){var c=G.gd.cur,pull=c&&c.pull;gdStop(why,how);if(!G.on||pull&&G.gd.demo){if(!G.on)gdResume(pull);return}
  if(G.gd.hold&&G.paused){G.gd.hold=false;if(G.i<D.tour.guideSteps.length-1)G.i++;renderGuide();return}gdResume(pull)}
function gdBeatClose(){var B=G.gd.bt;if(B){Object.keys(B.tm||{}).forEach(function(k){gdBTClr(B,k)});B.lineSeq=-1}G.gd.bt=null;ph.classList.remove("gd-beating");
  ph.querySelectorAll(".gdbeat,.gdshowback").forEach(function(x){x.remove()});var m=ph.querySelector(".mascot");if(m)m.classList.remove("gd-onbeat");if(G.moment)azMomentEnd(false)}
/* a beat on the phone (guidance/service.js's gdStart): by its kind */
function gdBeatPresent(c){var it=c.item;gdBeatClose();if(G.on){clearGuideMarks();if(ui.dockH!=="mini"&&ui.dockH!=="compact"){ui.dockH="mini";renderGuide()}}
  var B=G.gd.bt={item:it,c:c,kind:it.beat,label:it.label,eye:mascotName().toUpperCase(),said:"",clk:{acc:0,at:performance.now()}};
  if(c.react){if(it.beat==="word"){B.kind="wordres";gdWordResult(B)}else{B.kind="guess";gdGuessReact(B)}return}
  if(it.beat==="promise")gdPromise(B);else if(it.beat==="finale")gdQuiz(B);else if(it.beat==="guess")gdGuess(B);else if(it.beat==="word")gdWordAnnounce(B);else if(it.beat==="find")gdFind(B);else gdBreather(B)}
/* a game's Not now: counted (two this visit: no more games, said once) */
function gdBeatNotNow(B){var t=gdNotNow(B.item);if(t){gdBeatBody("","");gdBeatSay(t,function(){gdBeatFinish("Not now: no more games this visit","dismissed")});return true}return false}
/* --- the quiz promise --- */
/* round 13 (the developer's answer on round 12): the promise says its line on the card, then the card goes and its two chips stay up for
   4 s above the dock while step 1 starts (the tour no longer waits about 9 s); waiting is a Deal (Expert's opt-in: waiting is no) */
function gdPromise(B){var it=B.item,ex=audienceNow()==="expert"&&it.expert==="optin",Pl=G.gd.plan;B.eye=mascotName().toUpperCase()+" · "+TXT("tour_star").toUpperCase();B.optin=ex;
  B.said=gdLine(it,false,{});if(Pl&&!ex)Pl.quiz="pending";gdBeatDraw(B);if(G.on&&!ex)renderGuide();
  var w=+it.waits||4,chips=ex?[["yes",TXT("tour_yes_please"),"pri",0],["no",TXT("tour_no_thanks"),"",w]]:[["deal",TXT("tour_deal"),"pri",w],["noquiz",TXT("tour_noquiz"),"",0]];
  gdBeatSay(B.said,function(){if(G.gd.bt!==B)return;var pull=B.c&&B.c.pull&&G.gd.demo;gdTailShow({kind:"promise",item:it,optin:ex,chips:chips,secs:w,wait:function(){gdPromiseAns(ex?"no":"deal",true)}});
    if(!pull)gdBeatFinish("the promise said: its chips stay "+w+" s while the tour goes on","");else{gdBeatClose();gdStop("the promise said (a demo)")}})}
function gdPromiseAns(a,waited){var T=G.gd.tail;if(!T||T.kind!=="promise")return;var Pl=G.gd.plan,yes=a==="deal"||a==="yes";
  if(Pl)Pl.quiz=yes?"on":"off";if(yes){gdTailEnd();azReact("r-wink",900,"big");gdLog("event","the quiz promised: "+(waited?"4 s with no answer: a Deal":a==="yes"?"Yes, please (Expert's opt-in)":"Deal"));if(G.on)renderGuide();return}
  var f=gdPlanBeat("quizfinale");if(f)gdBeatDrop(f,T.optin?"No, thanks (Expert's opt-in)":"No quiz, thanks");gdLog("event","no quiz: "+(T.optin?(waited?"no answer to the opt-in":"No, thanks"):"No quiz, thanks"));
  var t=!T.optin&&a==="noquiz"?gdNotNow(T.item):"";if(t){gdTailMsg(t,3200)}else gdTailEnd();if(G.on)renderGuide()}
/* the star at the end of the progress line (guide/dock.js draws it in every Look): from the promise to the quiz, while it is on */
function gdQuizStar(){var Pl=G.gd.plan;if(!G.on||!Pl)return"";var f=gdPlanBeat("quizfinale",Pl);if(!f)return"";if(Pl.quiz==="on"&&(f.state==="planned"||G.gd.bt&&G.gd.bt.kind==="finale"))return"on";if(Pl.quiz==="pending")return"pending";return""}
/* --- the breather (and the cookie) --- */
function gdBreather(B){var it=B.item,v=P.gdVisitor.visit,used=v.props||(v.props=[]),prop=gdPropOf(it,gdTodayMD(),used);B.prop=prop;if(used.indexOf(prop)<0)used.push(prop);
  B.said=gdLine(it,false,{});gdBeatDraw(B);gdBeatBody("","");
  var ask=function(){if(G.gd.bt!==B)return;B.stage="ask";gdBeatBody('<div class="bt-chips">'+gdBeatChip("goon",TXT("tour_goon"),"pri",+it.waits||8)+gdBeatChip("qfirst",TXT("tour_qfirst"),"",0)+'</div>',"");
    if(it.answers==="nothing"){gdBeatBody("","");gdBeatSay(TXT("tour_breather_ask"),function(){gdBeatFinish("the breather: it goes on (no chips)","")});return}
    var bars=ph.querySelectorAll(".gdbeat .bt-bar");bars.forEach(function(x){x.style.animationPlayState="paused"});
    gdBeatSay(TXT("tour_breather_ask"),function(){bars.forEach(function(x){x.style.animationPlayState=""});gdBeatWait(+it.waits||8,function(){gdBreatherAns("goon",true)})})};
  /* the line, then Azu drinks (the prop placed beside it by azMoment: 0 px over words; it waits for room) */
  gdBeatSay(B.said,function(){if(G.gd.bt!==B)return;azMoment(prop,function(){ask()},"",{auto:true,quiet:true})})}
function gdBreatherAns(a,waited){var B=G.gd.bt;if(!B||B.kind!=="breather"||B.stage!=="ask")return;gdBTClr(B,"waitT");B.stage="done";
  if(a==="goon"){gdBeatBody("","");gdBeatSay(TXT("tour_continue"),function(){gdBeatFinish(waited?"8 s with no answer: Go on":"Go on",waited?"ignored":"acted")});return}
  /* A question first: the panel opens (Peek) with the talk button listening; the tour waits for the answer */
  gdBeatClose();G.gd.askFirst={at:performance.now()};gdStop("A question first","acted");ui.dockH="peek";renderGuide();try{listen(false)}catch(e){}}
/* the answer given (guide/ask.js or the agent: ask.after): once it has been said, "Back to our story." and the next step */
on("ask.after",function(t){var q=G.gd.askFirst;if(!q||q.answered)return;q.answered=true;var t0=performance.now(),est=Math.min(20000,String(t||"").split(/\s+/).length*60000/170+1500);
  (function w(){if(!G.gd.askFirst)return;if((G.utter||G.recAudio||G.timer)&&performance.now()-t0<est){setTimeout(w,300);return}G.gd.askFirst=null;if(!G.on)return;
    ui.dockH="mini";G.askOpen=false;G.paused=false;voiceDrop();renderGuide();var B=G.gd.bt={kind:"back",label:TXT("tour_back"),eye:mascotName().toUpperCase(),said:TXT("tour_back"),clk:{acc:0,at:performance.now()}};gdBeatDraw(B);gdBeatSay(B.said,function(){gdBeatClose();gdResume(false)})})()});
/* Play or Next on the dock while it waits for the question: back to the story */
ph.addEventListener("click",function(e){if(!G.gd.askFirst||!G.on)return;var t=e.target.closest('[data-g="next"],[data-g="play"]');if(!t)return;e.stopPropagation();e.preventDefault();G.gd.askFirst=null;G.paused=false;voiceDrop();G.askOpen=false;ui.dockH="mini";gdBeatClose();gdResume(false)},true);
/* --- guess the year --- */
function gdGuessOf(B){var Pl=G.gd.plan,b=B.c&&B.c.beat||gdPlanBeat("guessyear"),j=Pl&&b?Pl.ids.indexOf(b.after)+1:-1,id=j>0?Pl.ids[j]:null;return id?{step:id,g:D.tour.tourGuess[id]}:null}
function gdGuess(B){var x=gdGuessOf(B);if(!x||!x.g){gdBeatFinish("no guess on the next step","");return}B.eye=mascotName().toUpperCase()+" · "+TXT("tour_guess_eye").toUpperCase();B.gs=x;var g=x.g,mid=Math.round((+g.from+ +g.to)/2);B.v=mid;B.touched=false;
  B.said=gdLine(B.item,false,{});gdBeatDraw(B);
  gdBeatBody('<p class="bt-q">'+esc(L(g.q))+'</p><div class="bt-slider"><output class="bt-val">'+mid+'</output><input data-visitor type="range" class="bt-range" min="'+g.from+'" max="'+g.to+'" step="1" value="'+mid+'" aria-label="'+esc(L(g.q))+'"><div class="bt-ends"><span>'+g.from+'</span><span>'+g.to+'</span></div></div>'+
    '<div class="bt-chips">'+gdBeatChip("tell",TXT("tour_tellme"),"pri",0)+gdBeatChip("notnow",TXT("tour_notnow"),"",4)+'</div>',"");
  gdBeatSay(B.said);gdBT(B,"notNowT",function(){var n=ph.querySelector('.gdbeat [data-gdbt="notnow"]');if(n&&G.gd.bt===B){n.classList.add("bt-gone");setTimeout(function(){if(n.isConnected)n.remove()},300)}},4000);
  var vm=P.gdVisitor&&P.gdVisitor.visit;B.first=!(vm&&vm.guessed);if(vm)vm.guessed=true;B.waitS=gdGuessWait(B);gdBeatWait(B.waitS,function(){if(!B.touched)gdGuessIdle()})}
/* round 19 (19.11, the developer: "Before I tell you, a guess: it was too fast"): its time to answer, from the card's showing: Waits (the
   default 14 s, it was 8: the line is about 2 s, reading the question about 4 s, a first drag and a thought about 6 s, a margin of 2 s),
   and the first guess of a visit longer still (First guess of a visit: + 4 s), when the slider is new to the visitor (the visit's memory: P.gdVisitor.visit.guessed). A drag starts it again */
function gdGuessWait(B){var it=B.item||{},w=+it.waits||14;return w+(B.first?+(it.waitsFirst!=null?it.waitsFirst:4):0)}
function gdGuessIdle(){var B=G.gd.bt;if(!B||B.kind!=="guess")return;gdBeatBody("","");gdBeatSay(TXT("tour_keepgoing"),function(){gdBeatFinish((B.waitS||B.item.waits)+" s with no guess: the tour goes on","ignored")})}
function gdGuessTell(){var B=G.gd.bt;if(!B||B.kind!=="guess"||B.told)return;B.told=true;gdBTClr(B,"waitT");gdBTClr(B,"notNowT");var v=+B.v;
  G.gd.guess={step:B.gs.step,v:v,g:B.gs.g,shown:false};gdLog("event","Guess the year: "+v+" (the step "+B.gs.step+" says it)");gdBeatBody(gdGuessTrack(B.gs.g,v,null),"");gdBeatSay(TXT("tour_guess_wait"),function(){gdBeatFinish("Tell me: "+v,"acted")})}
/* the track with its pins (the guess; the answer once the step said it) */
function gdGuessTrack(g,v,ans){var pc=function(x){return Math.max(0,Math.min(100,(x-g.from)/(g.to-g.from)*100)).toFixed(1)};
  return'<div class="bt-track" aria-hidden="true"><i class="bt-rail"></i><b class="bt-pin you" style="left:'+pc(v)+'%"><span>'+esc(TXT("tour_guess_you"))+' · '+v+'</span></b>'+(ans!=null?'<b class="bt-pin ans" style="left:'+pc(ans)+'%"><span>'+esc(TXT("tour_guess_it"))+' · '+ans+'</span></b>':"")+'</div><div class="bt-ends"><span>'+g.from+'</span><span>'+g.to+'</span></div>'}
/* after the step that held the year (guidance/service.js's seam): the two pins and Azu's reaction by distance; then on */
function gdGuessAnswer(gs){var it=gdItems().filter(function(x){return x.id==="guessyear"})[0]||D.guidance.items.guessyear;gdStart(it,"the answer after its step",{pull:true,react:true})}
function gdGuessReact(B){var gs=G.gd.guess;if(!gs){gdBeatFinish("","");return}var g=gs.g,v=gs.v,band=gdGuessBand(g,v),d=Math.abs(v-g.n),ans=String(g.n);B.eye=mascotName().toUpperCase()+" · "+TXT("tour_guess_eye").toUpperCase();B.band=band;
  var t=band===1?fmt(TXT("tour_guess_b1")).replace("{answer}",ans):band===2?fmt(TXT("tour_guess_b2"),d):TXT(g.n<v?"tour_guess_b3_older":"tour_guess_b3_newer").replace("{answer}",ans);B.said=t;
  gdBeatDraw(B);gdBeatBody(gdGuessTrack(g,v,g.n),"");if(band===1)azCelebrate("Guess the year: a close guess");else azReact(band===2?"r-wink":"r-blush",900,"big");gdLog("event","Guess the year: "+v+" against "+g.n+", band "+band);
  gdBeatSay(t,function(){gdBT(B,"stepT",function(){if(G.gd.bt===B)gdBeatFinish("the guess's answer said","")},1400)})}
ph.addEventListener("input",function(e){var r=e.target.closest(".gdbeat .bt-range");if(!r)return;var B=G.gd.bt;if(!B)return;if(B.frozen){r.value=B.v;return}B.v=+r.value;B.touched=true;var o=ph.querySelector(".gdbeat .bt-val");if(o)o.textContent=r.value;gdBeatWait(B.waitS||gdGuessWait(B),function(){gdGuessIdle()})},true);
/* --- the quiz (the finale) --- */
function gdQuiz(B){var it=B.item,Pl=G.gd.plan,owed=B.c.owed;B.qs=owed?owed.qs:gdQuizQs(Pl);B.k=0;B.right=0;B.eye=mascotName().toUpperCase()+" · "+TXT("tour_star").toUpperCase();B.point=Pl&&Pl.point||"painting";
  if(B.qs.length<2){B.said=TXT("tour_quiz_few");if(Pl)Pl.quiz="off";gdBeatDraw(B);if(G.on)renderGuide();gdLog("event","the quiz: "+B.qs.length+" question(s) from the steps heard: saved for next time");
    gdBeatSay(B.said,function(){gdBT(B,"stepT",function(){gdBeatFinish("too few questions from the steps heard","")},1000)});return}
  B.said=gdLine(it,false,{});gdBeatDraw(B);gdLog("event","the quiz: "+B.qs.length+" questions ("+B.qs.join(", ")+")");gdBeatSay(B.said,function(){gdQuizAsk()})}
function gdQuizQ(B,k){return D.tour.tourQ[B.qs[k]]}
function gdQuizFoot(){return gdBeatChip("skip",TXT("tour_skipquiz"),"bt-skip",0)}
function gdQuizMic(){return!!(window.SpeechRecognition||window.webkitSpeechRecognition)&&D.guidance.items.quizfinale.answers==="tapsay"}
function gdQuizAsk(){var B=G.gd.bt;if(!B||B.kind!=="finale")return;var q=gdQuizQ(B,B.k),n=B.qs.length;B.answered=null;gdBeatEye(fmt(TXT("tour_q_of"),B.k+1,n).toUpperCase());
  var say=D.guidance.items.quizfinale.answers==="tapsay";
  gdBeatBody('<div class="bt-choices" role="group" aria-label="'+esc(L(q.q))+'">'+q.a.map(function(a,i){return'<button type="button" class="bt-choice" data-gdbt="ans" data-i="'+i+'"><span class="bt-mark" aria-hidden="true"></span><span>'+esc(L(a))+'</span></button>'}).join("")+'</div>'+
    '<div class="bt-row"><span class="bt-hint">'+TXH(say?"tour_tapsay":"tour_tap")+'</span>'+(gdQuizMic()?'<button type="button" class="bt-mic" data-talk="1" aria-label="'+TXH("dock_ask")+'">'+uiIcon("mic")+'</button>':"")+gdBeatChip("unsure",TXT("tour_notsure"),"",0)+'</div>',gdQuizFoot());
  gdBeatSay(L(q.q))}
/* an answer: a tap (i), Not sure (-1), or the recogniser's text matched (guidance/scheduler.js's gdQuizMatch) */
function gdQuizAns(i,how){var B=G.gd.bt;if(!B||B.kind!=="finale"||B.answered!=null)return;var q=gdQuizQ(B,B.k),ok=+q.ok,told=how==="told",right=!told&&i===ok;if(told)i=-1;B.answered=i;if(right)B.right++;
  (B.log=B.log||[]).push({id:B.qs[B.k],i:i,ok:right,how:how||"tap",told:told});
  ph.querySelectorAll(".gdbeat .bt-choice").forEach(function(b){var j=+b.dataset.i;b.disabled=true;b.classList.toggle("ok",j===ok);b.classList.toggle("no",j===i&&!right);b.setAttribute("aria-pressed",String(j===i))});
  if(right){azCelebrate("the quiz: a right answer");haptic()}var ans=L(q.a[ok]),why=L(q.why),t=right?TXT("tour_right_"+(1+(B.k+B.right)%4)):(i<0?TXT("tour_unsure"):TXT("tour_wrong")).replace("{answer}",ans).replace("{why}",why);
  var last=B.k>=B.qs.length-1,nx=gdBeatChip("next",TXT(last?"tour_to_score":"tour_next_q"),"pri",0),sm=!right&&q&&D.guidance.items.quizfinale.showMe!==false?gdBeatChip("showme",TXT("tour_showme"),"",0):"";
  var row=ph.querySelector(".gdbeat .bt-row");if(row)row.outerHTML='<p class="bt-verdict '+(right?"ok":"no")+'" aria-live="polite">'+esc(t)+'</p><div class="bt-chips">'+sm+nx+'</div>';gdBeatPlace();
  gdBeatSay(t,function(){gdBeatWait(right?1.2:3.5,function(){if(!B.away)gdQuizNext()})},".bt-verdict")}
function gdQuizNext(){var B=G.gd.bt;if(!B||B.kind!=="finale"||B.answered==null)return;gdBTClr(B,"waitT");B.k++;if(B.k<B.qs.length){gdQuizAsk();return}gdQuizScore()}
function gdQuizScore(){var B=G.gd.bt,n=B.qs.length,r=B.right,demo=B.c&&B.c.pull&&G.gd.demo,best=demo?gdQuizBest(B.point)||{right:r,n:n}:gdQuizKeep(B.point,r,n),Pl=G.gd.plan;if(!demo){if(Pl){Pl.quizDone=true;/* round 17c: the score, for the tour's end */Pl.quizScore={right:r,n:n}}G.gd.owed=null}
  var t=fmt(TXT(gdScoreKey(r,n)),r,n);gdBeatEye(TXT("tour_star").toUpperCase());
  /* round 13: Don't say it!'s score said once more (research 5.4, step 8), its own sentence after the score: both recorded (the counts are
     bounded: services/voice-coverage.js lists each) */
  var ws=Pl&&Pl.wordScore,cb=ws&&ws.n>0&&!demo?nameIn(gdCallbackWords(TXT,ws.caught,ws.n),"{thing}",ws.word):"";
  gdBeatBody('<div class="bt-score"><b>'+r+'<small>/'+n+'</small></b><span class="bt-best">'+esc(fmt(TXT("tour_best"),best.right,best.n))+'</span></div>',"");var p=ph.querySelector(".gdbeat .bt-line");if(p)p.textContent="";
  gdLog("event","the quiz: "+r+" of "+n+" (the best here "+best.right+" of "+best.n+")");azReact(r===n?"r-jump":"r-wink",900,"big");
  var goOn=function(){gdBT(B,"stepT",function(){if(G.gd.bt===B)gdBeatFinish("the quiz: "+r+" of "+n,"acted")},1600)};gdBeatSay(t,function(){if(cb&&G.gd.bt===B)gdBeatSay(cb,goOn);else goOn()})}
/* the score's words by how many were right */
function gdScoreKey(r,n){return r===n?"tour_score_all":r===0?"tour_score_none":r*2>n?"tour_score_most":"tour_score_some"}
/* Show me: the block the question came from, in view and ringed (the card waits below the fold), then back to the quiz */
function gdQuizShow(){var B=G.gd.bt;if(!B||B.kind!=="finale")return;gdBTClr(B,"waitT");var st=byId(ui.fullSteps||D.tour.guideSteps,B.qs[B.k])||byId(D.tour.guideSteps,B.qs[B.k]),el=st&&stepEl(st);B.away=true;
  var c=ph.querySelector(".gdbeat");if(c)c.classList.add("bt-away");var m=ph.querySelector(".mascot");if(m)m.classList.remove("gd-onbeat");
  if(st){if(st.view&&ui.view!==st.view){goScreen(st.view);renderPhone(false)}
    /* the block found once the screen is drawn (a view just changed redraws), scrolled into view and ringed */
    var tries=0;(function ring(){var e=stepEl(st);if(!e&&tries++<8){setTimeout(ring,60);return}if(!e)return;var y=e.getBoundingClientRect().top-scr.getBoundingClientRect().top+scr.scrollTop-90;scr.scrollTo({top:Math.max(0,y),behavior:scrollBehavior()});e.classList.add("gdshowme");setTimeout(function(){e.classList.remove("gdshowme")},4200)})()}
  gdLog("event","Show me: the block of "+B.qs[B.k]);ph.insertAdjacentHTML("beforeend",gdBtBtn(' data-gdbt="back"',TXT("tour_back_quiz"),"gdshowback pri",""));
  gdBT(B,"stepT",function(){gdQuizBack()},4500)}
function gdQuizBack(){var B=G.gd.bt;if(!B||!B.away)return;gdBTClr(B,"stepT");B.away=false;ph.querySelectorAll(".gdshowback").forEach(function(x){x.remove()});var c=ph.querySelector(".gdbeat");if(c)c.classList.remove("bt-away");gdBeatPlace();gdQuizNext()}
function gdQuizSkip(){var B=G.gd.bt;if(!B||B.kind!=="finale")return;var Pl=G.gd.plan;if(Pl)Pl.quizDone=true;G.gd.owed=null;gdLog("event","Skip the quiz");gdBeatFinish("Skip the quiz","dismissed")}
/* the speech path: what the recogniser heard, while a question waits, is matched to a choice (none: the hint says so; a tap still works) */
on("heard.answer",function(q,err){var B=G.gd.bt;if(!B||B.kind!=="finale"||B.answered!=null||!B.qs||B.k>=B.qs.length||B.frozen)return;var h=ph.querySelector(".gdbeat .bt-hint");
  if(!q){if(h)h.textContent=TXT("tour_tap");return true}var qq=gdQuizQ(B,B.k),i=gdQuizMatch(q,qq.a.map(function(a){return L(a)}),langNow().lang);
  if(i<0){if(h)h.textContent="“"+q+"”: "+TXT("tour_tap");return true}gdQuizAns(i,"said: “"+q+"”");return true});
/* the ✦ menu's Your 3 questions (the tour stopped for good before its quiz): the quiz on the card, a pull */
function gdQuizPull(){var o=G.gd.owed;if(!o)return false;var it=gdItems().filter(function(x){return x.id==="quizfinale"})[0]||D.guidance.items.quizfinale;gdStart(it,"asked from the ✦ menu (the tour stopped before its quiz)",{pull:true,asked:true,owed:o});return true}
/* the card's taps */
ph.addEventListener("click",function(e){var t=e.target.closest("[data-gdbt]");if(!t)return;e.stopPropagation();var a=t.dataset.gdbt,B=G.gd.bt;if(B&&B.frozen)return;if(a==="back"){gdQuizBack();return}if(!B)return;
  if(B.kind==="promise"){gdPromiseAns(a,false);return}
  if(B.kind==="breather"){gdBreatherAns(a,false);return}
  if(B.kind==="guess"){if(a==="tell")gdGuessTell();else if(a==="notnow"){gdBTClr(B,"waitT");gdBTClr(B,"notNowT");if(!gdBeatNotNow(B))gdBeatFinish("Not now","dismissed")}return}
  if(B.kind==="finale"){if(a==="ans")gdQuizAns(+t.dataset.i,"tap");else if(a==="unsure")gdQuizAns(-1,"Not sure");else if(a==="next")gdQuizNext();else if(a==="showme")gdQuizShow();else if(a==="skip")gdQuizSkip()}},true);
/* the card follows the dock (a height change, a new step drawn) */
on("renderGuide.after",function(){if(ph.querySelector(".gdbeat"))gdBeatPlace()});
/* Settings › The guide › Games on the tour (On / Off: the quiz and Guess the year; the breather is not a game) */
on("settingsSlot.guide",function(h){var on=(gdPrefs().games||"on")==="on";return h+'<div class="vgames">'+settingsSwitch(TXT("settings_games"),"vgamesel","gdpref","games",on,on?"off":"on")+'</div>'});

/* ----- round 13, the tail (`.gdstrip`): a beat's chips that stay up while the tour goes on (the quiz promise's Deal / No quiz, thanks;
   Don't say it!'s Let's play / Not now), and Don't say it!'s word card with its pip and, at Compact or with Mascot Off, its Heard it!
   button. It sits above the dock like the Mini's controls (at Compact by the ✦), its own pieces opaque in the Look's colours, and moves
   above the block being told whenever it would cover one of its words (0 px over the words being told, measured). Unity: a row of the
   dock's sheet (UXML) above the Mini, the chips UI Toolkit Buttons with the 4 s bar a scale transition ----- */
function gdTailShow(o){gdTailEnd();var T=G.gd.tail={kind:o.kind,item:o.item,optin:!!o.optin,chips:o.chips||[],secs:+o.secs||0,at:performance.now(),wait:o.wait};
  if(T.secs)T.t=setTimeout(function(){if(G.gd.tail===T){T.waited=true;T.wait()}},T.secs*1000);gdTailDraw();return T}
function gdTailEnd(){var T=G.gd.tail;if(T){clearTimeout(T.t);clearTimeout(T.msgT)}G.gd.tail=null;gdTailDraw()}
/* a line on the tail (shown, never spoken: the tour's voice goes on): two Not nows, Let's play another time, Nope! with no Azu */
function gdTailMsg(t,ms){var T=G.gd.tail;if(T){clearTimeout(T.t);T.chips=[]}else T=G.gd.tail={kind:"msg",chips:[],secs:0,at:performance.now()};T.msg=t;gdTailDraw();clearTimeout(T.msgT);T.msgT=setTimeout(function(){if(G.gd.tail===T){T.msg="";if(T.kind==="msg"||T.kind==="promise")gdTailEnd();else gdTailDraw()}},ms||2600)}
/* the ✦ and its pause at Compact, as drawn (the wrap's own box may be empty: its parts are placed) */
function gdStarBox(gb){var o=null;[gb].concat([].slice.call(gb.querySelectorAll("*"))).forEach(function(e){if(!e.getClientRects().length)return;var b=gdPR(e);if(b.r-b.l<8||b.b-b.t<8)return;o=o?{l:Math.min(o.l,b.l),t:Math.min(o.t,b.t),r:Math.max(o.r,b.r),b:Math.max(o.b,b.b)}:b});return o||{l:0,t:0,r:0,b:0}}
function gdHeardOn(){var d=G.gd.ds;return!!(d&&d.on&&G.on&&(ui.dockH==="compact"||guideSetting("mascot")===false))}
function gdTailDraw(){var T=G.gd.tail,d=G.gd.ds,el=ph.querySelector(".gdstrip"),word=d&&d.on&&G.on;
  if(!T&&!word){if(el)el.remove();var hb0=ph.querySelector(".gdheard");if(hb0)hb0.remove();return}if(!el){el=document.createElement("div");el.setAttribute("role","group");ph.appendChild(el)}
  el.className="gdstrip bt-"+gdBeatLook()+(ui.dockH==="compact"?" tl-compact":"");el.setAttribute("aria-label",T&&T.item?T.item.label:TXT("tour_word_card"));
  var now=performance.now(),h="";
  if(word)h+='<div class="tl-word" aria-label="'+esc(TXT("tour_word_card")+": "+d.word)+'"><span class="tl-ic" aria-hidden="true">'+GD_NOSAY+'</span><span class="tl-w"><small>'+esc(TXT("tour_word_card"))+'</small><b>'+esc(d.word)+'</b></span>'+
    (d.caught?'<span class="tl-pip'+(G.gd.pipNew?" tl-new":"")+'" role="status">'+esc(fmt(TXT("tour_word_caught"),d.caught))+'</span>':"")+'</div>';
  if(T&&T.msg)h+='<div class="tl-msg" role="status">'+esc(T.msg)+'</div>';
  else if(T&&T.chips.length)h+='<div class="tl-chips">'+T.chips.map(function(c){var left=c[3]?Math.max(.1,c[3]-(now-T.at)/1000):0;return gdBtBtn(' data-gdtl="'+c[0]+'"',c[1],c[2]||"",c[3]?'<i class="bt-bar" style="animation-duration:'+c[3]+'s;animation-delay:-'+(c[3]-left).toFixed(2)+'s"></i>':"")}).join("")+'</div>';
  /* Heard it!: by the ✦ at Compact (its own place, beside it), else at the strip's end (Mascot Off at Mini) */
  var gb=ph.querySelector(".gbtn-wrap.intour"),byStar=gdHeardOn()&&ui.dockH==="compact"&&gb&&gb.getClientRects().length,hb=ph.querySelector(".gdheard");
  if(gdHeardOn()&&!byStar)h+='<button type="button" class="tl-heard" data-gdtl="heard">'+esc(TXT("tour_word_heard"))+'</button>';
  if(byStar){if(!hb){hb=document.createElement("button");hb.type="button";hb.className="tl-heard gdheard";hb.dataset.gdtl="heard";hb.textContent=TXT("tour_word_heard");ph.appendChild(hb)}var g=gdStarBox(gb);hb.style.left=Math.round(g.r+10)+"px";hb.style.top=Math.round((g.t+g.b)/2-24)+"px"}else if(hb)hb.remove();
  if(el.dataset.h!==h){el.innerHTML=h;el.dataset.h=h}G.gd.pipNew=false;gdTailPlace()}
/* the words being told: the block in focus and the panel's own line (its words' boxes, in the phone's pixels) */
function gdToldBoxes(){var out=[],f=scr.querySelector(".gfocus"),pr=ph.getBoundingClientRect(),q=pr.height/ph.offsetHeight;
  if(f&&f.getClientRects().length){var w=document.createTreeWalker(f,NodeFilter.SHOW_TEXT),n,rg=document.createRange();while((n=w.nextNode())){if(!/\S/.test(n.nodeValue))continue;rg.selectNodeContents(n);
    Array.prototype.forEach.call(rg.getClientRects(),function(r){if(r.width&&r.height)out.push({l:(r.left-pr.left)/q,t:(r.top-pr.top)/q,r:(r.right-pr.left)/q,b:(r.bottom-pr.top)/q})})}}
  return out.concat(gdDockWords())}
function gdTailOver(el){var r=gdPR(el);return gdToldBoxes().reduce(function(s,b){return s+gdOver(r,b)},0)}
function gdTailPlace(){var el=ph.querySelector(".gdstrip");if(!el)return;var H=ph.offsetHeight,top=H-16;
  /* above the stack at the foot: the panel (or the ✦ at Compact), its captions' bubble, a beat's card */
  ph.querySelectorAll(".gdock,.gbtn-wrap.intour,.gbubble,.gdbeat:not(.bt-away)").forEach(function(e){if(!e.getClientRects().length||getComputedStyle(e).visibility==="hidden")return;var r=gdPR(e);if(r.t>H*.35)top=Math.min(top,r.t)});
  var bot=Math.round(H-top+10);
  /* above that stack (like the Mini's controls); over a word being told, under the top bar instead */
  el.style.top="";el.style.bottom=bot+"px";var c1=gdTailOver(el);if(c1>0){el.style.bottom="";el.style.top="68px";if(gdTailOver(el)>=c1){el.style.top="";el.style.bottom=bot+"px"}}}
on("renderGuide.after",function(){if(G.gd.tail||G.gd.ds)gdTailDraw()});
on("stopTour.after",function(){gdTailEnd();ph.querySelectorAll(".gdstrip,.gdheard").forEach(function(e){e.remove()})});
setInterval(function(){if(ph.querySelector(".gdstrip"))gdTailPlace()},400);
/* the tail's taps */
ph.addEventListener("click",function(e){var t=e.target.closest("[data-gdtl]");if(!t)return;e.stopPropagation();e.preventDefault();var a=t.dataset.gdtl,T=G.gd.tail;
  if(a==="heard"){gdWordTap("Heard it!");return}if(!T)return;
  if(T.kind==="promise"){gdPromiseAns(a,false);return}
  if(T.kind==="word"){if(a==="play"){var d=G.gd.ds;if(d)d.play="yes";gdLog("event","Don't say it!: Let's play");gdTailEnd()}else if(a==="notnow"){gdWordNotNow()}}},true);
/* ----- round 13, Don't say it! (research_tour_entertainment.md 4.4, 5.4): the announce at the seam before the span (its line and the word on
   a small card, a crossed speech bubble), then the tour goes on into the span with Let's play / Not now up 4 s (waiting is Let's play) and
   the word card pinned beside Azu above the dock; a catch: Azu flinches and blushes (Reduce Motion: the pip only), the "Caught 1" pip, a
   light haptic, the voice never stopped, "Caught me!" at the sentence's end; a false alarm: Azu shakes its head and a "Nope!" for 1 s, no
   voice; the result at the next seam with the first missed slip played back (the recorded clip from 1.2 s before the word to 0.3 s after;
   with another voice, the phrase said again), the word lit. Unity: the word card a UXML template on the dock's sheet, the pip a Label
   with a USS scale transition, the clip AudioSource.PlayScheduled from the window's start with a stop after its end, the flinch an
   Animator trigger, the blush a morph or a Rive input ----- */
var GD_NOSAY=uiIcon("chatOff");
function gdWordAnnounce(B){var it=B.item,w=gdWordOf(langNow().lang);if(!w){gdBeatFinish("no word in this language","");return}var Pl=G.gd.plan,b=B.c&&B.c.beat||gdPlanBeat("dontsay",Pl)||{span:w.span,endAfter:w.span[w.span.length-1]};
  B.eye=mascotName().toUpperCase()+" · "+TXT("tour_word_eye").toUpperCase();B.said=gdLine(it,false,{thing:w.w});gdBeatDraw(B);
  gdBeatBody('<div class="bt-word"><span class="tl-ic" aria-hidden="true">'+GD_NOSAY+'</span><b>'+esc(w.w)+'</b></div>',"");
  gdBeatSay(B.said,function(){if(G.gd.bt!==B)return;var pull=B.c&&B.c.pull&&G.gd.demo;gdWordStart(b);var wt=+it.waits||4;
    gdTailShow({kind:"word",item:it,chips:[["play",TXT("tour_letsplay"),"pri",wt],["notnow",TXT("tour_notnow"),"",0]],secs:wt,wait:function(){var d=G.gd.ds;if(d)d.play="yes";gdLog("event","Don't say it!: 4 s with no answer: Let's play");gdTailEnd()}});
    if(!pull)gdBeatFinish("announced, its span plays","acted");else{gdBeatClose();gdStop("Don't say it! announced (a demo)");var j=D.tour.guideSteps.findIndex(function(s){return s.id===G.gd.ds.span[0]});if(j>=0&&G.on){G.paused=false;G.i=j;runStep()}}})}
function gdWordNotNow(){var T=G.gd.tail,d=G.gd.ds;gdLog("event","Don't say it!: Not now");var Pl=G.gd.plan,b=Pl&&gdPlanBeat("dontsay",Pl);if(b){b.why="Not now"}gdWordOff();
  var t=gdNotNow(D.guidance.items.dontsay);if(t)gdTailMsg(t,3200);else gdTailEnd()}
/* the game's look at each moment: a catch, a false alarm, the aside, the quiet end */
function gdWordLook(kind){var d=G.gd.ds,m=ph.querySelector(".mascot"),az=m&&m.getClientRects().length&&guideSetting("mascot")!==false;
  if(kind==="caught"){G.gd.pipNew=true;gdTailDraw();haptic();if(az&&motionOf("mascot")==="play"){azReact("r-flinch",520,"surprised");setTimeout(function(){if(G.gd.ds===d)azReact("r-blush",900,"big")},520)}return}
  if(kind==="nope"){var it=D.guidance.items.dontsay;if(it.falseTaps!=="nope")return;if(az){if(motionOf("mascot")==="play")azReact("r-shake",600,"serious");azBubble(TXT("tour_word_nope"),1000)}else gdTailMsg(TXT("tour_word_nope"),1000);return}
  if(kind==="aside"){if(az)azBubble(TXT("tour_word_caughtme"),1300);return}
  if(kind==="quiet"){gdTailMsg(TXT("tour_word_later"),2600)}}
/* the result, at the seam after the span: the lines by the score, and the first missed slip played back with its word lit */
/* the quiz's callback to Don't say it!: caught of said; said once, its own words (caught or missed) */
function gdCallbackWords(tx,c,n){return n===1?tx(c?"tour_word_callback1":"tour_word_callback0"):fmt(tx("tour_word_callback"),c,n)}
function gdWordResult(B){var Pl=G.gd.plan,ws=Pl&&Pl.wordScore||{word:"",caught:0,n:0,falses:0},d=G.gd.ds,it=B.item,n=ws.n,c=ws.caught;gdTailEnd();
  B.eye=mascotName().toUpperCase()+" · "+TXT("tour_word_eye").toUpperCase();var miss=d?d.order.map(function(k){return d.slips[k]}).filter(function(s){return!s.caught})[0]:null;
  var lines=[],t1=n===0?TXT("tour_word_zero"):c===n?(n===1?TXT("tour_word_all1"):fmt(TXT("tour_word_all"),n)):c===0?(n===1?TXT("tour_word_none1"):fmt(TXT("tour_word_none"),n)):fmt(TXT("tour_word_some"),n,c);lines.push(t1);
  if(ws.falses>=3)lines.push(fmt(TXT("tour_word_false"),ws.falses));B.said=lines[0];B.kind="wordres";gdBeatDraw(B);
  gdBeatBody('<div class="bt-wscore"><b>'+c+'<small>/'+n+'</small></b><span>“'+esc(ws.word)+'”'+(ws.falses?" · "+esc(ws.falses===1?TXT("tour_word_nopes1"):fmt(TXT("tour_word_nopes"),ws.falses)):"")+'</span></div>',"");
  azReact(c===n&&n?"r-jump":"r-wink",900,"big");gdLog("event","Don't say it!: the result: “"+B.said+"”"+(miss?" · the slip played back: "+miss.key:""));
  var end=function(){gdBT(B,"stepT",function(){if(G.gd.bt===B){gdWordOff();gdBeatFinish("Don't say it!: "+c+" of "+n+" caught","acted")}},1400)};
  /* the result's sentences said in turn (each recorded: the counts are bounded), then the first missed slip played back */
  var back=function(){if(G.gd.bt!==B)return;if(!miss||it.slipBack===false){end();return}
    gdBeatSay(TXT("tour_word_missed"),function(){if(G.gd.bt!==B)return;gdWordPlayBack(B,miss,function(){if(G.gd.bt!==B)return;gdBeatSay(TXT(c===0?"tour_word_dream":"tour_word_gotcha"),end)})})};
  gdBeatSay(lines[0],function(){if(G.gd.bt!==B)return;if(lines[1])gdBeatSay(lines[1],back);else back()})}
/* Don't say it!'s false taps: each count up to this one is recorded; past it the count is said live */
var GD_FALSE_MAX=12;
/* the slip played back: the phrase on the card with its word lit; the recorded line's own clip (1.2 s before the word, 0.3 s after) when
   it was recorded, else the phrase said again by the voice the tour uses */
function gdWordPlayBack(B,sl,then){var ph0=sl.phrase,wds=ph0.words;B.slip=sl;
  var b=ph.querySelector(".gdbeat .bt-body");if(b)b.insertAdjacentHTML("beforeend",'<p class="bt-slip" aria-label="'+esc(wds.join(" "))+'">…'+wds.map(function(w,i){return'<span class="btw'+(i===ph0.at?" slipw":"")+'">'+esc(w)+'</span>'}).join(" ")+'…</p>');gdBeatPlace();
  var mark=function(){var sp=ph.querySelectorAll(".gdbeat .bt-slip .btw");if(sp[ph0.at])sp[ph0.at].classList.add("slipw")};
  var r=ph0.rec,rf=typeof recFile==="function"?recFile(sl.text):null;
  if(r&&rf&&rf.file&&rf.file.words&&rf.file.words[sl.k]){var w=rf.file.words[sl.k],a=new Audio(rf.url),from=Math.max(0,w[0]-1.2),to=w[1]+.3,done=false,fin=function(){if(done)return;done=true;try{a.pause()}catch(e){}G.gd.clip=null;then()};
    G.gd.clip={from:from,to:to,src:rf.url,k:sl.k};a.muted=!!P.guide.mute;a.currentTime=from;a.addEventListener("timeupdate",function(){if(a.currentTime>=to)fin()});a.addEventListener("error",fin);
    var p=a.play();if(p&&p.catch)p.catch(function(){setTimeout(fin,(to-from)*1000)});setTimeout(fin,(to-from)*1000+1500);gdLog("event","the slip played back: the recorded clip "+from.toFixed(2)+"-"+to.toFixed(2)+" s");return}
  G.gd.clip={phrase:wds.join(" ")};gdLog("event","the slip played back: the phrase said again (“"+wds.join(" ")+"”)");gdBeatSay(wds.join(" "),function(){G.gd.clip=null;then()},".bt-slip");mark()}
/* the word card stays in the panel's view: a height change redraws it */
/* ----- round 13, Find it on the wall (research_tour_entertainment.md 4.7): "Lower the card and find the square on the real wall. Point me at
   it." The card lowers (the sheet closes: the wall's view comes back, the panel stays at Mini), a soft seek ring in the middle of the
   screen; when the point settles in the ring (the phone still 1.2 s: today's settle) "That's it!", the point lights with a short glint;
   Hint after (10 s): "A little to the left…" from the point's direction on the screen; I give up (and after Give up after, 20 s): Azu
   walks to it and shows it; then back to the card and the tour goes on. Never while the wall is lost (a system state wins: it ends
   quietly). In the Lab a drag on the wall stands in for the phone. Unity: the point's anchor through the AR camera's WorldToScreenPoint,
   its distance to the screen's centre under the ring's radius for 1.2 s; the sheet to Mini; the ring a Painter2D arc; the walk the mascot's
   screen position tweened ----- */
function gdFindPoint(){var fd=D.tour.tourFind;if(!fd)return null;var W=(typeof curWall==="function"?curWall().pois:D.wall.wallPois)||[];return W.filter(function(p){return p.id===fd.point})[0]||null}
function gdFindR(){return Math.round(ph.offsetWidth/6)}
function gdFindC(){return{x:ph.offsetWidth/2,y:ph.offsetHeight/2}}
function gdFind(B){var it=B.item,fd=D.tour.tourFind,p=gdFindPoint();if(!fd||!p){gdBeatFinish("no point to find on this wall","");return}
  var thing=L(fd.thing)||L(p.name);B.eye=mascotName().toUpperCase()+" · "+TXT("tour_find_eye").toUpperCase();B.said=gdLine(it,false,{thing:thing});B.thing=thing;gdBeatDraw(B);
  gdBeatBody('<div class="bt-chips">'+gdBeatChip("giveup",TXT("tour_find_giveup"),"",0)+gdBeatChip("notnow",TXT("tour_notnow"),"",4)+'</div>',"");
  gdBT(B,"notNowT",function(){var n=ph.querySelector('.gdbeat [data-gdbt="notnow"]');if(n&&G.gd.bt===B){n.classList.add("bt-gone");setTimeout(function(){if(n.isConnected)n.remove();gdBeatPlace()},300)}},4000);
  /* the card lowers: the wall's view comes back, the panel stays at Mini */
  goScreen("main",{stop:"closed"});renderPhone(false);if(ui.dockH!=="mini"&&ui.dockH!=="compact"){ui.dockH="mini";renderGuide()}
  var F=G.gd.find={B:B,p:p,clock:0,tick:performance.now(),movedAt:performance.now(),hinted:false,state:"seek"};gdFindRing();gdLog("event","Find it on the wall: "+L(p.name));
  gdBeatSay(B.said);F.iv=setInterval(function(){gdFindLoop(F)},120)}
function gdFindRing(){var r=ph.querySelector(".gdseek");if(!r){r=document.createElement("div");r.className="gdseek"+(motionOf("cue")!=="play"?" still":"");r.setAttribute("aria-hidden","true");r.innerHTML="<i></i>";ph.appendChild(r)}
  var c=gdFindC(),R=gdFindR();r.style.left=(c.x-R)+"px";r.style.top=(c.y-R)+"px";r.style.width=r.style.height=2*R+"px"}
function gdFindXY(p){var s=poiScreen(p);return{x:s.x,y:s.y}}
function gdFindIn(p){var s=gdFindXY(p),c=gdFindC();return Math.hypot(s.x-c.x,s.y-c.y)<=gdFindR()}
function gdFindLoop(F){if(G.gd.find!==F){clearInterval(F.iv);return}var now=performance.now();if(!G.paused&&F.state==="seek")F.clock+=now-F.tick;F.tick=now;
  if(!G.on){gdFindEnd(F);return}if(F.state!=="seek")return;
  if(ph.querySelector(".stv.st-lost")){gdFindLost(F);return}
  var inR=gdFindIn(F.p),ring=ph.querySelector(".gdseek");if(ring)ring.classList.toggle("near",inR);
  if(inR&&now-F.movedAt>=1200&&!G.paused){gdFindFound(F);return}
  var it=F.B.item;if(!F.hinted&&F.clock>=(+it.hintAfter||10)*1000){F.hinted=true;gdFindHint(F)}
  if(F.clock>=(+it.giveUp||20)*1000){gdFindGiveUp(F,"after "+(+it.giveUp||20)+" s")}}
/* the hint: where the point is from the middle of the screen (the larger way first) */
function gdFindDir(p){var s=gdFindXY(p),c=gdFindC(),dx=s.x-c.x,dy=s.y-c.y;return Math.abs(dx)>=Math.abs(dy)?(dx<0?"left":"right"):(dy<0?"up":"down")}
function gdFindHint(F){var dir=gdFindDir(F.p);F.dir=dir;var B=F.B;gdLog("event","Find it on the wall: the hint (“"+TXT("tour_find_"+dir)+"”)");if(G.gd.bt===B)gdBeatSay(TXT("tour_find_"+dir))}
/* the point's glint; a point off the screen: at the screen's edge on its side, an arrow towards it (the phone is not moved for the visitor) */
function gdFindSpot(p){var s=gdFindXY(p),W=ph.offsetWidth,H=ph.offsetHeight,c={x:Math.min(Math.max(s.x,40),W-40),y:Math.min(Math.max(s.y,110),H-300)};c.edge=Math.hypot(c.x-s.x,c.y-s.y)>4?gdFindDir(p):"";return c}
function gdFindGlint(p){var g=ph.querySelector(".gdfound");if(!g){g=document.createElement("div");g.setAttribute("aria-hidden","true");ph.appendChild(g)}var s=gdFindSpot(p);g.className="gdfound"+(motionOf("feedback")!=="play"?" still":"")+(s.edge?" edge e-"+s.edge:"");g.style.left=(s.x-34)+"px";g.style.top=(s.y-34)+"px";return s}
function gdFindFound(F){F.state="found";var B=F.B;feedback("found");gdFindGlint(F.p);var r=ph.querySelector(".gdseek");if(r)r.classList.add("got");azCelebrate("Find it on the wall: found");gdLog("event","Find it on the wall: found (settled in the ring 1.2 s, after "+(F.clock/1000).toFixed(1)+" s)");
  gdBeatBody("","");gdBeatSay(TXT("tour_find_found"),function(){gdBT(B,"stepT",function(){gdFindBack(F,"found","acted")},900)})}
function gdFindGiveUp(F,why){if(F.state!=="seek")return;F.state="shown";var B=F.B,m=ph.querySelector(".mascot");gdBTClr(B,"notNowT");gdBeatBody("","");var s=gdFindGlint(F.p);
  if(m&&guideSetting("mascot")!==false){m.classList.remove("gd-onbeat");m.classList.add("gd-findto");var mw=m.offsetWidth||56,mh=m.offsetHeight||64,W=ph.offsetWidth,cx=s.x-30;if(cx-mw/2<8)cx=s.x+30;var lx=Math.min(Math.max(cx-mw/2,8),W-8-mw);m.style.right=Math.round(W-lx-mw)+"px";m.style.top=Math.round(s.y-mh-14)+"px"}
  /* round 15 (inside the phone): at the left edge Azu stood 18 px past it (its centre 30 px left of a spot held 40 px in); it takes the spot's other side there, and is kept 8 px inside. Unity: the same clamp on the walk's end */
  gdLog("event","Find it on the wall: I give up ("+why+"): the mascot shows it");var t=nameIn(TXT(s.edge?"tour_find_edge_"+s.edge:"tour_find_show"),"{thing}",B.thing||"");
  setTimeout(function(){if(G.gd.find!==F)return;gdBeatSay(t,function(){gdBT(B,"stepT",function(){gdFindBack(F,"shown ("+why+")",why==="I give up"?"dismissed":"ignored")},1100)})},motionOf("feedback")!=="play"?0:900)}
function gdFindLost(F){F.state="lost";var B=F.B;gdLog("event","Find it on the wall: the wall is lost (a system state wins): it ends");gdBeatBody("","");gdBeatSay(TXT("tour_find_lost"),function(){gdFindBack(F,"the wall was lost","")})}
function gdFindEnd(F){clearInterval(F.iv);if(G.gd.find===F)G.gd.find=null;ph.querySelectorAll(".gdseek,.gdfound").forEach(function(x){x.remove()});var m=ph.querySelector(".mascot");if(m){m.classList.remove("gd-findto");m.style.right=""}}
/* back to the card: the sheet up, the tour goes on */
function gdFindBack(F,why,how){gdFindEnd(F);goScreen("main",{stop:"full"});renderPhone(false);gdBeatFinish("Find it on the wall: "+why,how)}
ph.addEventListener("click",function(e){var t=e.target.closest(".gdbeat [data-gdbt]");if(!t)return;var B=G.gd.bt,F=G.gd.find;if(!B||B.kind!=="find"||!F)return;e.stopPropagation();e.preventDefault();var a=t.dataset.gdbt;
  if(a==="giveup")gdFindGiveUp(F,"I give up");else if(a==="notnow"&&F.state==="seek"){gdBTClr(B,"notNowT");F.state="no";gdFindEnd(F);var tx=gdNotNow(B.item);sheetTo("full");renderPhone(false);if(tx){gdBeatBody("","");gdBeatSay(tx,function(){gdBeatFinish("Not now: no more games this visit","dismissed")})}else gdBeatFinish("Not now","dismissed")}},true);
on("stopTour.before",function(){var F=G.gd.find;if(F)gdFindEnd(F)});
on("renderPhone.after",function(){if(G.gd.find){gdFindRing();var F=G.gd.find;if(F.state==="found"||F.state==="shown")gdFindGlint(F.p)}});
on("camPaint.after",function(){var F=G.gd.find;if(F&&(F.state==="found"||F.state==="shown"))gdFindGlint(F.p)});
/* the voice registry (services/voice-coverage.js): the games on the tour. Each beat's own lines (its item's words), the reactions and
   verdicts, the quiz's questions and answers; the counts are bounded, so each variant is listed (the quiz's score for every number of
   questions, Don't say it!'s result for every slip count its span can have, and its callback said after the score); only a year's
   distance stays live (merge plan §5 call 12) */
on("voice.lines",function(R){var l=R.lang,O="guidance/present",tx=R.tx,game=function(k){return"Games on the tour · "+(TXP[k]||k)+" ("+ownerName(TXOWN[k]).replace(/^.*› /,"")+")"};
  /* round L3g: Azu's welcome on the first pages, said aloud: his line and his question */
  R.auds(function(){[["gd_pg_hello","his line"],["gd_pg_ask","his question"]].forEach(function(x){if(D.words.tx[x[0]])R.add(O,"Azu's welcome · "+x[1],tx(x[0]))})});
  /* each audience's own words (a guidance item's words are content words: merge P3.5b7) */
  R.auds(function(){["tour_promise","tour_quiz_start","tour_quiz_few","tour_quiz_saved","tour_right_1","tour_right_2","tour_right_3","tour_right_4","tour_guess","tour_guess_wait","tour_keepgoing","tour_breather","tour_breather_ask","tour_continue","tour_back","tour_cookie",
    "tour_find_found","tour_find_left","tour_find_right","tour_find_up","tour_find_down","tour_find_lost","tour_word_zero","tour_word_all1","tour_word_missed","tour_word_gotcha","tour_word_dream","tour_word_later"].forEach(function(k){if(D.words.tx[k])R.add(O,game(k),tx(k))})});
  /* the beats' own lines (the water break, the cookie, the breather…): their items' words */
  R.auds(function(){Object.keys(D.guidance.items).forEach(function(id){var it=D.guidance.items[id];if(!it||it.form!=="beat"||/^(dontsay|findwall)$/.test(it.id))return;gdLineKeys(it).forEach(function(k){R.add(O,"Games on the tour · "+it.label,gdLine(Object.assign({},it,{says:k,saysBack:null,pick:null}),false,{}))})})});
  Object.keys(D.tour.tourQ||{}).forEach(function(id){var q=D.tour.tourQ[id];if(!q)return;var st=id.replace(/^g/,"");R.add(O,"The quiz · its question at step "+st,wordIn(q.q,l));var why=wordIn(q.why,l),an=wordIn((q.a||[])[+q.ok],l);
    if(an){R.add(O,"The quiz · a wrong answer at step "+st,tx("tour_wrong").replace("{answer}",an).replace("{why}",why));R.add(O,"The quiz · Not sure at step "+st,tx("tour_unsure").replace("{answer}",an).replace("{why}",why))}});
  var qn=Math.max(3,+(D.guidance.items.quizfinale&&D.guidance.items.quizfinale.qn)||3);for(var n=2;n<=qn;n++)for(var r=0;r<=n;r++)R.add(O,"The quiz · the score "+r+" of "+n,fmt(tx(gdScoreKey(r,n)),r,n));
  Object.keys(D.tour.tourGuess||{}).forEach(function(id){var a=String(D.tour.tourGuess[id].n);R.add(O,"Guess the year · spot on",tx("tour_guess_b1").replace("{answer}",a));R.add(O,"Guess the year · older than they thought",tx("tour_guess_b3_older").replace("{answer}",a));R.add(O,"Guess the year · later than they thought",tx("tour_guess_b3_newer").replace("{answer}",a))});
  R.add(O,"Guess the year · how far the guess was (“Close! Only {0} years off.”, made from the guess)",wordFor(T("(the guess's distance)","(a distância do palpite)"),l),"live");
  /* Don't say it!: its announce, then its result for every count its span can have (the word's slips in the span, the most any audience
     hears), the false taps, and the quiz's callback, each its own sentence */
  var ww=gdWordOf(l);if(ww){R.auds(function(){R.add(O,"Don't say it! · its announce",gdLine(D.guidance.items.dontsay,false,{thing:ww.w}))});var N=0;
    R.tours(function(T){if(T.point.id!=="painting"||!T.aud)return;var c=0;T.steps.forEach(function(st){if(ww.span.indexOf(st.id)<0)return;(String(stepText(st)||"").match(/\S+/g)||[]).forEach(function(w){if(gdWordHit(w,ww.w,l))c++})});N=Math.max(N,c)});
    for(var s=1;s<=N;s++){R.add(O,"Don't say it! · the result: none caught of "+s,(s===1?tx("tour_word_none1"):fmt(tx("tour_word_none"),s)));if(s>1)R.add(O,"Don't say it! · the result: all "+s+" caught",fmt(tx("tour_word_all"),s));
      for(var c=1;c<s;c++)R.add(O,"Don't say it! · the result: "+c+" of "+s+" caught",fmt(tx("tour_word_some"),s,c));
      for(c=0;c<=s;c++)R.add(O,"Don't say it! · the quiz's callback: "+c+" of "+s,nameIn(gdCallbackWords(tx,c,s),"{thing}",ww.w,l))}
    for(var f=3;f<=GD_FALSE_MAX;f++)R.add(O,"Don't say it! · "+f+" false taps",fmt(tx("tour_word_false"),f));
    R.add(O,"Don't say it! · more than "+GD_FALSE_MAX+" false taps (counted as the visitor taps)",wordFor(T("(the extra taps)","(os toques a mais)"),l),"live")}
  var fd=D.tour.tourFind;if(fd&&fd.thing){var th=wordIn(fd.thing,l);R.add(O,"Find it on the wall · its ask",nameIn(tx("tour_find"),"{thing}",th,l));["tour_find_show","tour_find_edge_left","tour_find_edge_right","tour_find_edge_up","tour_find_edge_down"].forEach(function(k){R.add(O,"Find it on the wall · "+(TXP[k]||k),nameIn(tx(k),"{thing}",th,l))})}});
