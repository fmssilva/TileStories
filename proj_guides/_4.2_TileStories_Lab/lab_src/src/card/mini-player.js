/* The card's Mini player: its audio after the card closes, in the guide's Mini slot.
   The card's audio (an Audio Guide block, card/elements.js audioPlayerHtml) keeps playing when the card closes while it plays and
   Detail Card › 4.1 › Mini player › Shown is On (D.card.cardCfg.keepAudio): a small player takes the guide's Mini slot (round L2c, App ›
   1.3.4 › The Mini player's place, D.app.main.miniPlayer): The guide's Mini slot (the default) draws it in the guide panel's Look (Guide ›
   7.2 › Guide panel › Look: Paper glass a pill, Ink glass a capsule with its progress ring, Player sheet a full-width bar, Teleprompter the
   title over a capsule), above the action bar; Under the search draws it as a slim bar at the top, whatever the Look. Its parts: the
   place's picture, the audio's title and time, Play / Pause, Open the card (mini_player_open), Stop (mini_player_stop), the progress.
   One voice at a time: a tour starting takes the slot (the audio stops); the audio ending sends it away. The Lab's audio plays nothing:
   its clock (ui.mini.at) stands in for the clip's time. State: ui.mini {poi, title, pic, len, at, playing} (null: none).
   Unity: MiniPlayerView (Card, MiniPlayerRule, container.keep_audio_on_close) placed in the guide's Mini slot by the AppShell's slot
   rule; its look the guide panel's Look template's Mini (the same USS classes); CardAudioService's clip time. */
D.app.main.miniPlayer="guide";
ui.mini=null;
/* the audio's length from its time line ("0:00 / 3:11"), in seconds */
function miniLen(t){var m=/(\d+):(\d+)\s*$/.exec(t||"");return m?(+m[1])*60+(+m[2]):190}
/* the card closes while its audio plays (and Keep Audio Playing is On): the Mini player takes the slot */
function miniFromCard(){var a=ph.querySelector(".audio.playing");if(!a||D.card.cardCfg.keepAudio===false||G.on)return false;
  var img=a.querySelector(".audio__cover img");ui.mini={poi:ui.m&&ui.m.poi||"",title:(a.querySelector(".audio__title")||{}).textContent||"",pic:img?img.getAttribute("src"):mediaSrc(D.poi.hero.pic||"media:paco_hero"),
    len:miniLen((a.querySelector(".audio__time")||{}).textContent),at:0,playing:true};return true}
on("screenChanged",function(d){if(d.kind==="stop"&&d.stop==="closed"&&d.was&&d.was!=="closed")miniFromCard()});
/* where it shows: a screen with the wall or Explore, no card open, no tour (the guide's slot is the tour's then) */
function miniOn(){return!!ui.mini&&!G.on&&(ui.view==="main"&&ui.stop==="closed"||ui.view==="explore")&&!overlayOn("settings")}
function miniPlace(){return D.app.main.miniPlayer==="top"?"top":"guide"}
function miniTime(){var M=ui.mini;return mmss(M.at)+" / "+mmss(M.len)}
/* the parts every Look shares: the picture, the title, the time, the three buttons, the progress */
function miniPic(){return'<span class="cmini__pic" aria-hidden="true"><img alt="" src="'+esc(ui.mini.pic)+'"></span>'}
function miniPP(o){return dkIB("cmini__pp"+(o?" gd-capsule-in":""),{icon:ui.mini.playing?"pause":"play",fill:true,kind:"main",over:!!o,aria:TXT(ui.mini.playing?"audio_pause":"audio_play"),attrs:' data-cmini="pp"'})}
function miniOpenB(o){return dkIB("cmini__open"+(o?" gd-capsule-in":""),{icon:"up",over:!!o,aria:TXT("mini_player_open"),attrs:' data-cmini="open"'})}
function miniStopB(o){return dkIB("cmini__stop"+(o?" gd-capsule-in":""),{icon:"close",over:!!o,aria:TXT("mini_player_stop"),attrs:' data-cmini="stop"'})}
function miniProg(c){return compHtml("progress",{form:"bar",v:ui.mini.len?ui.mini.at/ui.mini.len:0,hook:"gd-mprog cmini__prog"+(c?" "+c:"")})}
function miniLine(){return'<span class="gd-line cmini__line" data-cmini="open"><b class="gd-mt">'+esc(ui.mini.title)+'</b><small class="gd-stop cmini__time">'+esc(miniTime())+'</small></span>'}
/* the player in a Look (L: paper, ink, player, prompter; "top": the slim bar under the search) */
function miniHtml(L){var f=ui.mini.len?ui.mini.at/ui.mini.len:0;
  if(L==="top"||L==="player")return(L==="player"?miniProg("top"):"")+'<div class="gd-mrow gd-main">'+miniPic()+miniLine()+miniPP()+miniStopB()+'</div>'+(L==="top"?miniProg(""):"");
  if(L==="paper")return'<div class="gd-mrow gd-main">'+miniPic()+miniLine()+miniPP()+miniOpenB()+miniStopB()+'</div>'+miniProg("");
  if(L==="prompter")return'<p class="cmini__say">'+esc(ui.mini.title)+'</p><div class="gd-mrow gd-main gd-capsule">'+miniPP(true)+'<small class="cmini__time">'+esc(miniTime())+'</small>'+miniOpenB(true)+miniStopB(true)+'</div>';
  /* Ink glass: the place's picture inside its progress ring (not an icon: a progress ring, Unity Painter2D), Play / Pause, open, stop */
  return'<div class="gd-mrow gd-main"><span class="gd-ring cmini__ring" aria-hidden="true"><svg viewBox="0 0 52 52"><circle cx="26" cy="26" r="23" class="tr"/><circle cx="26" cy="26" r="23" class="pg" style="stroke-dasharray:'+(2*Math.PI*23*f).toFixed(1)+' 200"/></svg>'+miniPic()+'</span>'+miniPP()+miniOpenB()+miniStopB()+'</div>'}
function miniPaint(){var o=ph.querySelector(".cmini");if(o)o.remove();if(!miniOn())return;var L=miniPlace()==="top"?"top":dkLook(),d=document.createElement("div");
  d.className="cmini lk-"+L+" cmini--"+miniPlace();d.dataset.look=L;d.setAttribute("role","region");d.setAttribute("aria-label",TXT("mini_player_open"));d.innerHTML=miniHtml(L);ph.appendChild(d)}
on("renderPhone.after",miniPaint);on("configChanged",miniPaint);on("profileChanged",miniPaint);
/* its clock: the time and the progress move while it plays; the end sends it away */
setInterval(function(){var M=ui.mini;if(!M)return;if(G.on){ui.mini=null;miniPaint();return}if(!M.playing)return;M.at=Math.min(M.len,M.at+0.25);
  if(M.at>=M.len){ui.mini=null;miniPaint();return}var el=ph.querySelector(".cmini");if(!el)return;var f=M.at/M.len;
  el.querySelectorAll(".cmini__time").forEach(function(t){t.textContent=miniTime()});el.querySelectorAll(".cmini__prog .ts-progress__fill").forEach(function(b){b.style.width=(f*100).toFixed(1)+"%"});
  var pg=el.querySelector(".cmini__ring .pg");if(pg)pg.style.strokeDasharray=(2*Math.PI*23*f).toFixed(1)+" 200"},250);
/* a tap: Play / Pause; Open the card (at its opening stop, the Mini player gone: the card's own player has it); Stop */
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-cmini]");if(!t||!ui.mini)return;e.stopPropagation();var k=t.dataset.cmini;
  if(k==="pp"){ui.mini.playing=!ui.mini.playing;feedback("tap");miniPaint();return}
  if(k==="stop"){ui.mini=null;feedback("tap");miniPaint();return}
  var id=ui.mini.poi;ui.mini=null;doAction("card",id,"the mini player")},true);
/* ----- the Editor: App › 1.3.4 › Main AR screen › The Mini player's place (in place, beside the screen's other parts) ----- */
on("apMain.parts",function(h){return h+row("The Mini player's place",pseg("D.app.main.miniPlayer",["guide","top"],["The guide's Mini slot","Under the search"]),
  "Where the card's audio plays on after the card closes (Detail Card › 4.1 › Mini player › Shown). The guide's Mini slot (the default): in the guide panel's Look (Guide › 7.2 › Guide panel › Look), above the action bar; a tour takes the slot. Under the search: a slim bar at the top, whatever the Look. Try it: play a card's audio guide, then close the card.")});
/* its demo: a card's audio playing, the card closed: the Mini player in its place */
function miniDemo(){if(LAB.wall!=="lisbon")setWall("lisbon");if(G.on)stopTour();if(ui.tap)tapClose();goScreen("main",{stop:"closed"});
  ui.mini={poi:ui.m&&ui.m.poi||"",title:L(T("Guided tour","Visita guiada")),pic:mediaSrc(D.poi.hero.pic||"media:paco_hero"),len:191,at:62,playing:true};renderPhone(false)}
rowDemos(function(key){if(key==="D.app.main.miniPlayer"||key==="D.card.cardCfg.keepAudio")return{wall:true,wait:0,act:miniDemo,ring:".cmini"}});
/* the self-test's signature: the player as drawn in its place */
on("modelSig.sig",function(h){if(!sigWant(/^@D\.app\.main\.miniPlayer/))return h;var keep=ui.mini;ui.mini=keep||{poi:"",title:"t",pic:"",len:100,at:10,playing:true};var x="#mini:"+miniPlace()+":"+miniHtml(miniPlace()==="top"?"top":dkLook());ui.mini=keep;return h+x});
