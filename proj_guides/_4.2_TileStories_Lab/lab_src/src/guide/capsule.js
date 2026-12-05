/* The guide capsule (round V7f1): Azu's face in a circle, the tour's progress as a ring round it, a voice wave from the voice's level.
   One component, two hosts: the Mini (card/mini-player.js) and the AI button (world/guide-button.js, Mini position Above the bar).
   A tap pauses or resumes (data-g pause / play: guide/tour.js's one handler); paused, the play glyph over the dimmed face says how to go
   on (the glyph changes, never colour alone). -10 s beside it in a tour (guide/dock.js dkSkip, guide/controls.js seekBy). The ring and
   the wave follow the voice each frame. Unity: GuideCapsuleView (a VisualElement: the face a sprite, the ring a Painter2D arc, the
   wave three bars whose scale follows AudioSource's level: Native) */
var GCAP_C=2*Math.PI*20;
/* the guide holds its line: paused in a tour, or a line held outside one */
function gcapPaused(){return G.on?!!G.paused:typeof voiceHeld==="function"&&voiceHeld()}
/* o: {b10: -10 s beside it (only in a tour), hook: the host's class} */
function gcapHtml(o){o=o||{};var p=G.on?gbProgress():0,pz=gcapPaused();
  return'<span class="gcapsule'+(o.hook?" "+o.hook:"")+'"><button type="button" class="gcapsule__face'+(pz?" gcapsule__face--paused":"")+'" data-g="'+(pz?"play":"pause")+'" aria-label="'+TXH(pz?"gcap_resume":"gcap_pause")+'">'+
    '<span class="gcapsule__fc" aria-hidden="true">'+mascotStill()+'</span>'+
    /* not an icon (a progress ring): drawn here, Unity Painter2D */
    '<svg class="gcapsule__ring" viewBox="0 0 44 44" aria-hidden="true"><circle class="tr" cx="22" cy="22" r="20"/><circle class="pg" cx="22" cy="22" r="20" style="stroke-dasharray:'+(GCAP_C*p).toFixed(1)+' '+GCAP_C.toFixed(1)+'"/></svg>'+
    (pz?'<span class="gcapsule__pz" aria-hidden="true">'+uiIcon("play","fill")+'</span>':'<span class="gcapsule__wv" aria-hidden="true"><i></i><i></i><i></i></span>')+'</button>'+
    (o.b10&&G.on?dkSkip("back10","gcapsule__b10"):"")+'</span>'}
/* each frame while a capsule shows: the ring's share, the wave's bars from the voice's level (still when paused) */
var GCAP={raf:0};
function gcapLoop(){GCAP.raf=0;var cs=ph.querySelectorAll(".gcapsule");if(!cs.length)return;var p=G.on?gbProgress():0,lv=voiceLevel(),t=performance.now()/1000;
  cs.forEach(function(c){var pg=c.querySelector(".gcapsule__ring .pg");if(pg)pg.style.strokeDasharray=(GCAP_C*p).toFixed(1)+" "+GCAP_C.toFixed(1);
    c.querySelectorAll(".gcapsule__wv i").forEach(function(b,i){var s=.3+.7*Math.min(1,lv*(.55+.45*Math.abs(Math.sin(t*(6+i*2.3)+i))));b.style.transform="scaleY("+s.toFixed(3)+")"})});
  GCAP.raf=requestAnimationFrame(gcapLoop)}
function gcapStart(){if(!GCAP.raf)GCAP.raf=requestAnimationFrame(gcapLoop)}
/* paused or resumed (a tour redraws its guide; a line outside one says guide.paused): each capsule shown redrawn in its new state */
function gcapSync(){ph.querySelectorAll(".gcapsule").forEach(function(c){var f=c.querySelector(".gcapsule__face");if(!f||f.dataset.g===(gcapPaused()?"play":"pause"))return;
  var hook=String(c.className).replace(/^gcapsule\s*/,""),w=document.createElement("div");w.innerHTML=gcapHtml({b10:!!c.querySelector(".gcapsule__b10"),hook:hook});c.replaceWith(w.firstChild)})}
on("renderGuide.after",gcapSync);on("guide.paused",gcapSync);
on("renderPhone.after",gcapStart);on("miniPaint.after",gcapStart);on("fabLayer.after",gcapStart);
