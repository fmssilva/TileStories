/* The card's chrome: the top band, the sticky action, the close, Screen ‖ Wall and minimise buttons, the page foot. Each is drawn by its component
   (components/): the band and the pair over the hero are the top bar, the sticky action a button, the page foot its own. */
/* the close · toggle · minimise row (the top bar over the hero: its buttons only) and the band after the hero (the top bar, compact, on the
   card's Top band pick: Detail Card › 4.1 › Card layout); the hooks data-act="cardclose" / "cardmin" */
/* round V1b (the developer, 2026-12-04): X on the left (close: the card and the guide stop; apart from the frequent action), ⌄ on the right
   (minimise: the card to the Mini above the bar, the guide talking on: card/mini-player.js), the Screen ‖ Wall toggle between them (the
   card on the wall: world/card-wall.js; a tour to the wall: world/world-tour.js wtFromCard). Settings left the card: the wall's gear and You */
var CARD_TOP_ACT={lead:"cardclose",trail:"cardmin"};
function cardTopAria(){return{lead:TXT("card_close"),trail:TXT("card_min")}}
function cardPinnedPair(){return compHtml("topBar",{lead:"close",trail:"down",surface:"over-media",act:CARD_TOP_ACT,aria:cardTopAria(),mid:cardWhereHtml(ui.stop==="full"?"screen":"",false)})}
/* the Screen ‖ Wall toggle (one control, both ways: the card's header, the Mini, the card on the wall): where the card shows now pressed; shown
   when the card's place is on the wall (Detail Card › 4.6 › Top Bar › Screen and wall toggle). icons: the Mini's, icons only. Unity: a
   SegmentedView of two IconButtonViews on the light glass. Round V1e: its icons onScreen ‖ onWall, each read alone (the Mini shows one) */
function cardWhereHtml(now,icons){if(!D.card.ctl.top.where||typeof cwCan!=="function"||!(now==="wall"||cwCan()||typeof wtInCard==="function"&&wtInCard()))return"";var b=function(k,ic){var on=now===k;
    return'<button type="button" class="cw-tog__b ts-mat-glass__item'+(on?" cw-tog__b--on ts-mat-glass__pick":"")+'" data-cw="'+k+'" aria-pressed="'+on+'" aria-label="'+TXH("cw_"+k)+'">'+uiIcon(ic)+(icons?"":'<span>'+TXH("cw_"+k)+'</span>')+'</button>'};
  /* icons (the Mini, the band): one button, the other place (room is short there; the full pair is on the header); round V1e: the same icon
     button as its neighbours (the Mini's X and ⌃: its disc was a wider pill off its glyph) */
  if(icons){var k=now==="wall"?"screen":"wall";return'<span class="cw-tog cw-tog--icons" role="group" aria-label="'+TXH("cw_group")+'">'+compHtml("iconButton",{icon:k==="screen"?"onScreen":"toWall",size:"s",aria:TXT("cw_"+k),attrs:' data-cw="'+k+'" aria-pressed="false"'})+'</span>'}
  return'<span class="cw-tog ts-mat-glass--outline" role="group" aria-label="'+TXH("cw_group")+'">'+b("screen","onScreen")+b("wall","toWall")+'</span>'}
function topBand(){var b=document.getElementById("topband");if(!b){b=document.createElement("div");b.id="topband";ph.appendChild(b)}
  var show=ui.view==="main"&&ui.stop==="full"&&scr.scrollTop>230;b.style.display=show?"":"none";
  b.innerHTML=compHtml("topBar",{lead:"close",trail:"down",pre:cardWhereHtml("screen",true),form:"compact",title:D.card.ctl.top.title?L(D.poi.hero.title):"",surface:pv("D.card.cardCfg.topBand"),act:CARD_TOP_ACT,aria:cardTopAria()});emit("topBand.after")}
function stickyAction(){var s=ph.querySelector(".card-sticky");if(s)s.remove();var on=D.card.ctl.sticky==="shown"||(D.card.ctl.sticky==="auto"&&!(D.card.ctl.bar.on&&D.card.ctl.bar.pos==="bottom"));
  if(ui.view==="main"&&on&&(ui.stop==="half"||ui.stop==="full")){s=document.createElement("div");s.className="card-sticky";s.innerHTML=compHtml("button",{label:TXT("show_on_wall_button"),size:"l",width:"full",icon:"pin",act:"locate"});ph.appendChild(s)}}
scr.addEventListener("scroll",function(){if(ui.view==="main"){topBand();requestAnimationFrame(cardFoot)}},{passive:true});
/* I6: nothing floats over the card's words. What floats at the card's foot (the Navigation Bar, the Locate pin, the sticky action, the
   guide's ✦ and the mascot beside it) stands on the sheet's foot band (components/surfaces.js, ts-sheet__foot): the card's ground from
   just above the highest of them down to the screen's foot; the words scroll away under it as under the bar, and the card's foot room
   grows by its height so its last words still rise above it. Over the hero there is no band (the picture is no words; the hero's own
   words keep their room: card/locate.js's locRoom). In a tour the guide keeps its own band (world/guide-button.js's gbTourBand). */
var CARD_FLOATS=["#navbar",".ts-locate",".card-sticky:not(.away)",".gbtn-wrap:not(.intour) > *"];
function cardFoot(){var old=ph.querySelector(".ts-sheet__foot"),on=ui.view==="main"&&(ui.stop==="half"||ui.stop==="full")&&!G.on&&!(G.gb&&G.gb.tour),top=Infinity,pr=ph.getBoundingClientRect(),q=pr.height/ph.offsetHeight||1;
  if(on)CARD_FLOATS.forEach(function(s){ph.querySelectorAll(s).forEach(function(e){if(getComputedStyle(e).display==="none"||getComputedStyle(e).visibility==="hidden"||e.closest("[hidden]"))return;var r=e.getBoundingClientRect();
    if(r.height&&r.top>pr.top+pr.height/2)top=Math.min(top,(r.top-pr.top)/q)})});
  var hero=on&&scr.querySelector(".hero"),hb=hero?(hero.getBoundingClientRect().bottom-pr.top)/q:-1,gap=parseFloat(getComputedStyle(ph).getPropertyValue("--ts-space-2"))||0;
  if(!on||!isFinite(top)||hb>top-gap){if(old)old.remove();scr.style.paddingBottom="";return}
  var b=old||document.createElement("div"),t=Math.round(top-gap);b.className="ts-sheet__foot";b.setAttribute("aria-hidden","true");b.style.top=t+"px";if(!old)ph.insertBefore(b,document.getElementById("navbar"));
  var pb=Math.round(ph.offsetHeight-t+gap)+"px";if(scr.style.paddingBottom!==pb)scr.style.paddingBottom=pb}
/* ----- page chrome on pages: breadcrumb, previous / next ----- */
function chromeOf(k){var bd=D.card.blockDefs[k]||{};return bd.chrome==="override"?{crumb:bd.crumb,prevnext:bd.prevnext}:{crumb:D.card.ctl.crumb,prevnext:D.card.ctl.prevnext}}
on("topbar.answer",function(crumb){if((ui._pk?chromeOf(ui._pk).crumb:D.card.ctl.crumb)==="off")return compHtml("topBar",{lead:"back",trail:"none",form:"compact",crumb:"",pre:cardWhereHtml("screen",true),go:{lead:"main"},aria:{lead:TXT("page_back")}})});
/* the page foot: its component (components/card.js), the neighbouring pages */
function pageFoot(prev,next){if(!(ui._pk?chromeOf(ui._pk).prevnext:D.card.ctl.prevnext))return "";return compHtml("pageFoot",{prev:prev,next:next,prevLabel:TXT("page_previous"),nextLabel:TXT("page_next")})}
on("storyScreen.before",function(){ui._pk="story"});on("storyScreen.html",function(h){h=h+pageFoot(["main",L(secById("about").name)],["gallery",TXT("gallery_name")]);ui._pk=null;return h});
on("galleryScreen.before",function(){ui._pk="gallery"});on("galleryScreen.html",function(h){h=h+pageFoot(["story",L(DEMO.title)],["main",L(secById("visit").name)]);ui._pk=null;return h});

/* after a redraw the floating parts settle (the pin rides with the bar in its travel): the band follows them */
on("renderPhone.after",function(){setTimeout(cardFoot,0);setTimeout(cardFoot,motionMs("slow")+60)});
