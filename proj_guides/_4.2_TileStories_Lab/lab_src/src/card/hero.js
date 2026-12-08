/* The hero: its content (D.poi.hero), its height by the stop, the bar after it. */
D.poi.hero={title:T("The Ribeira Palace","O Paço da Ribeira"),eyebrow:T("Lisbon · c. 1500 to 1755","Lisboa · c. 1500 a 1755"),line:null,fx:50,fy:50,pic:"media:paco_hero",pic2:"media:paco_gallery_2",then:"media:paco_before_1755"};
/* the hero's content (the Header page) */
on("cardScreen.html",function(h){if(typeof inDemoCard!=="undefined"&&inDemoCard)return h;
  /* the eyebrow and the line under the title: the point's own (guidance round 16: the wall's other points have their hero), else the
     place's category line (heroLineHtml) */
  var ey=D.poi.hero.eyebrow?L(D.poi.hero.eyebrow):L(UI.where);
  return h.replace("<small>"+esc(L(UI.where))+"</small><h2>","<small>"+esc(ey)+"</small><h2>").replace("</h2><p>"+esc(L(UI.line))+"</p>","</h2><p class=\"hero__line\">"+heroLineHtml()+"</p>").replace(/<h2>The Ribeira Palace<\/h2>/,"<h2>"+esc(L(D.poi.hero.title))+"</h2>").replace(/(<div class="hero[^"]*" style="background-image:url\()[^)]*\)/,"$1"+mediaSrc(D.poi.hero.pic)+");background-position:"+D.poi.hero.fx+"% "+D.poi.hero.fy+"%")});
/* the Header's line under the title (call 75 b): a point's own line (the wall's other stand-in points), else the place the card stands on
   as the wall's lists say it: its category (Marker Config › 2.1: its symbol, then its name) and its condition's word (2.4 › Condition);
   nothing on a card whose point stands on no place. Unity: HeaderBlockView's category line, the category_styles row's symbol and words */
function heroLineHtml(){var own=D.poi.hero.line;if(own)return esc(L(own));var p=pointPlace(),c=p&&wallCat(p),cs=p&&conditionStep(p.status);if(!c||!c.key)return"";
  return'<span class="hero__cat" data-cat="'+esc(c.key)+'">'+uiIcon(c.symbol)+'</span><span class="hero__catw">'+esc(L(c.name))+(cs?" · "+esc(L(cs.row.name)):"")+'</span>'}
function heroH(){var H=devH();if(devLand())return 300;return Math.max(220,H-stopTop(ui.stop==="peek"||ui.stop==="closed"?"half":ui.stop))}
function barAfterHero(){var nb=document.getElementById("navbar"),c=D.card.ctl.bar;if(!nb||ui.view!=="main"||!c.on||c.showFrom!=="hero"||ui.stop==="peek"||ui.stop==="closed")return;
  var hero=scr.querySelector(".hero"),past=hero?scr.scrollTop>hero.offsetHeight-140:true;if(!past||c.showAt==="full"&&ui.stop!=="full")nb.style.display="none";else if(D.poi.card.length>=c.minBlocks&&D.card.sections.filter(shownOnBar).length>=2&&nb.style.display){nb.style.display="";COMPONENTS.navBar.fit(nb)}}
on("renderPhone.after",function(keep){fitHero();heroPaint();barAfterHero();heroDepth()});
/* ----- guidance round 16b: a point's own picture, a crop of the wall painting around that point (the developer: the Torreão, the Terreiro
   do Paço and the Tagus showed the Ribeira's hero). D.poi.hero.crop = {wall, at (the wall's point), h (the crop's height, a fraction of the
   picture's, at most), w (the crop's width, a fraction of the picture's, at most: 0.4, so a short hero at Half still shows its point and
   not the whole wall), fx, fy (where the point sits in the hero, fractions)}: drawn on the same file by background-size and -position (no new file),
   the point at (fx, fy) of the hero, never past the picture's edges; its motion drifts around the crop (hero.css, .hcrop). It holds while
   the Picture is the wall's (Places › Header › Picture: another picture is drawn whole). Unity: the RawImage's uvRect on the
   same texture (u0 = -x / width, v0 = 1 - (-y + H) / height, its width W / width and height H / height) ----- */
function heroCropOf(){var c=D.poi.hero.crop;if(!c||typeof WALLS==="undefined")return null;var wl=WALLS[c.wall];if(!wl||mediaSrc(D.poi.hero.pic)!==wl.img())return null;
  var p=(wl.pois||[]).filter(function(x){return x.id===c.at})[0];return p?{iw:wl.w,ih:wl.h,u:p.u,v:p.v,h:c.h||1,w:c.w||.4,fx:c.fx!=null?c.fx:.5,fy:c.fy!=null?c.fy:.4}:null}
/* the crop at a hero H high: the picture's drawn size (covering the hero), and its offset as CSS: the point at fx of the hero's width
   whatever that width (a background-position percentage is of the hero less the picture: fx·100% + (fx − u)·width px = fx·W − u·width),
   clamped to the picture's edges (100% is the hero less the picture, 0 its left edge); the drift's two ends 12 px each way */
function heroCropBox(c,W,H){var z=kopt("header","look")==="spotlight"?Math.max(1,+kopt("header","zoom")||1):1,s=Math.max(H/(c.ih*Math.min(1,c.h/z)),W/(c.iw*Math.min(1,c.w/z)));var bw=c.iw*s,bh=c.ih*s;
  var y=Math.min(0,Math.max(H-bh,H*c.fy-c.v*bh)),cx=function(d){return"clamp(100%, calc("+(c.fx*100).toFixed(1)+"% + "+((c.fx-c.u)*bw+d).toFixed(1)+"px), 0px)"};
  return{bw:bw,bh:bh,y:y,x:cx(0),x0:cx(12),x1:cx(-12)}}
/* the hero's own picture, drawn again (after a redraw, and after the teaser's pictures); its width and height the screen's target ones
   (heroH: the phone may still be growing to its new size as it is drawn) */
function heroPaint(h){h=h||scr.querySelector(".hero");if(!h||ui.view!=="main"&&ui.view!=="democard")return;var c=heroCropOf();h.classList.toggle("hcrop",!!c);
  if(h.style.backgroundImage!=="none")h.style.backgroundImage="url("+mediaSrc(D.poi.hero.pic)+")";if(!c)return;
  var W=devLand()?h.offsetWidth:devW(),H=ui.heroH||h.offsetHeight,b=heroCropBox(c,W,H),px=function(v){return v.toFixed(1)+"px"};
  h.style.backgroundSize=px(b.bw)+" "+px(b.bh);h.style.backgroundPosition=b.x+" "+px(b.y);h.style.setProperty("--hx0",b.x0);h.style.setProperty("--hx1",b.x1);h.style.setProperty("--hy",px(b.y))}
/* the pictures the teaser shows one after another: the palace's four; a point drawn as a crop keeps its own */
function heroPics(){return heroCropOf()||ui.m&&ui.m.poi&&ui.m.poi!=="painting"?[mediaSrc(D.poi.hero.pic)]:[mediaSrc(D.poi.hero.pic),mediaSrc("media:paco_gallery_1"),mediaSrc("media:paco_gallery_3"),mediaSrc("media:paco_gallery_2")]}
scr.addEventListener("scroll",barAfterHero,{passive:true});
/* ----- P6.2: the Header's depth (4.3 › Header › Scroll depth: Words lift away): as the card scrolls, the hero's words rise faster than the
   picture, by the shared Parallax look's factor, and fade out over the hero's first 60 %; still under Reduce Motion (the look's Reduced
   form), so nothing moves but the scroll. Unity: the words' VisualElement translate and opacity from the ScrollView's value ----- */
function heroDepth(){var h=scr.querySelector(".hero"),w=h&&h.querySelector(".w");if(!w)return;
  var f=h.classList.contains("hd-lift")?effectResolve({look:"parallax"}):null,s=f&&f.fx.form!=="still"?Math.max(0,scr.scrollTop):0;
  if(!s){w.style.transform="";w.style.opacity="";return}var k=Math.min(1,s/Math.max(1,h.offsetHeight*.6));
  w.style.transform="translateY("+(-s*f.factor).toFixed(1)+"px)";w.style.opacity=(1-k).toFixed(3)}
scr.addEventListener("scroll",heroDepth,{passive:true});
/* ----- a change redraws in place: the hero keeps its height, what was on screen stays shown, the scroll stays ----- */
function fitHero(){var hero=scr.querySelector(".hero");if(!hero||(ui.view!=="main"&&ui.view!=="democard"))return;
  if(ui.heroH){hero.style.transition="none";hero.style.height=ui.heroH+"px";void hero.offsetHeight;hero.style.transition=""}
  ui.heroH=heroH();hero.style.height=ui.heroH+"px"}
