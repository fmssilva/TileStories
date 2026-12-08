/* The sheet: its stops (ui.stop, stopTop), the camera behind it, the markers that open it, a tap outside that closes it. */
/* ----- the wall, the marker and the sheet ----- */
/* a landscape's side sheet has no vertical stops: open or closed, full height; closed it leaves sideways (screen/formats.css, round V1) */
function stopTop(st){var ans=firstAnswer("stopTop.answer",st);if(ans!==undefined)return ans;var H=devH();if(st==="closed"||st==="peek")return H+10;if(devLand())return 0;if(st==="half")return Math.round(H*(1-D.card.cardCfg.halfMax));if(st==="full")return 0;return H+10}
on("renderPhone.after",function(keep){var inWall=ui.view==="main";
  document.getElementById("camera").style.backgroundImage=inWall&&wallPictureOn()?"url("+mediaSrc("media:paco_gallery_1")+")":"none";
  var w=wallLayer();w.style.display=inWall&&wallPictureOn()?"":"none";
  /* the card is the sheet component placed by its stop rule (components/surfaces.js): its corners, ground, elevation and the travel
     between stops are the component's; under Reduce Motion (the motion service) it cuts */
  var top=inWall?stopTop(ui.stop):0;scr.style.top=top+"px";scr.style.transition="";sheetPlace(scr,inWall,ui.stop);scr.classList.toggle("ts-sheet--still",inWall&&motionOf("travel")!=="play");
  scr.style.overflowY=inWall&&ui.stop==="peek"?"hidden":"auto";
  var gb=document.getElementById("grab");if(!gb){gb=document.createElement("div");gb.id="grab";gb.innerHTML=compHtml("sheet",{part:"grab"});ph.appendChild(gb);initGrab(gb)}
  gb.style.display=inWall&&ui.stop!=="closed"&&ui.stop!=="peek"&&!devLand()&&compOpt("sheet","grabber")==="on"?"":"none";gb.style.top=top+"px";grabOver();
  ph.classList.toggle("no-grab",compOpt("sheet","grabber")!=="on");
  var nb=document.getElementById("navbar");if(inWall&&(ui.stop==="closed"||ui.stop==="peek"))nb.style.display="none";
  var lp=ph.querySelector(".ts-locate");if(lp&&inWall&&(ui.stop==="closed"||ui.stop==="peek"))lp.remove();
  topBand();stickyAction()});
/* the grabber is the sheet's: over the hero's picture its bar is the light one of words on a photo, else the line's */
function grabOver(){var gb=document.getElementById("grab");if(!gb)return;var h=ui.view==="main"&&scr.querySelector(".hero"),over=!!h&&scr.scrollTop<h.offsetHeight-gb.offsetHeight;
  gb.classList.add("ts-sheet__grab","ts-sheet__grab--placed");gb.classList.toggle("ts-sheet__grab--over-media",over)}
scr.addEventListener("scroll",grabOver,{passive:true});
/* ----- phone events ----- */
ph.addEventListener("click",function(e){var t=e.target;
  var mk=t.closest("[data-marker]");if(mk){doAction("card",mk.dataset.marker,"marker");return}
  if(ui.view==="main"&&t===ph.querySelector("#camera")||t.closest("#wall")&&!t.closest(".mk")){if(D.card.cardCfg.tapOutside&&ui.stop!=="closed"&&ui.stop!=="peek"){sheetTo("closed");renderPhone(false)}return}
  var lt=t.closest("[data-tabsec],[data-pagesec]");if(lt){ui.activeSec=ui.navChosen=lt.dataset.tabsec||lt.dataset.pagesec;feedback("jump");renderPhone(true);return}
  var ac=t.closest("[data-accsec]");if(ac){var id=ac.dataset.accsec;ui.openSecs[id]=!ui.openSecs[id];feedback("tap");renderPhone(true);return}
  /* a tap on the bar: card/contents.js (the jump rule and More) */
  if(t.closest("[data-locate]")||t.closest('[data-act="locate"]')){feedback("locate");sheetTo("peek");renderPhone(false);var m=ph.querySelector('[data-marker="painting"]');if(m)markerFound(m);return}
  var kq=t.closest(".kq [data-kqa]");if(kq&&!kq.closest(".kq").querySelector(".ts-choice__opt--correct"))feedback(kq.dataset.ok?"right":"wrong");
  if(t.closest(".bprev"))feedback("page")},true);
/* captures: #pshot=<stop>|<scroll px> */
if(location.hash.indexOf("#pshot=")===0)setTimeout(function(){var p=decodeURIComponent(location.hash.slice(7)).split("|");P.profile.motion="reduced";goScreen("main",{stop:p[0]||"half"});renderAll(false);setTimeout(function(){scr.scrollTop=+(p[1]||0);barAfterHero();topBand()},250)},50);
