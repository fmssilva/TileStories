/* Loading & states: every state in every look (D.card.states, stateShow). */
D.card.states={loading:"skeleton",lost:"frame",empty:"mascot",offline:"banner",done:"button",after:"0.3"};
var STATES=[["loading","Loading",["skeleton","spinner","mascot","tiles","scan"],["Skeleton","Spinner","Mascot","Azulejo tiles","AR scan"],"While the card or a page loads: nothing for the first moment (Show after), then the look; after 4 s it adds “Still loading”. Skeleton: the card's own shapes, breathing. Azulejo tiles: a row of tiles filling in. Spinner and tiles are the design system's loaders (App › Design system › Loading and empty), in the card's place. AR scan: a scan line and points over the camera while the wall is read. Reduce Motion: still shapes and a static line."],
 ["lost","Wall not found",["frame","mascot","simple"],["AR frame","Mascot","Simple"],"The camera cannot see the wall, or lost it: what to do, in one line. AR frame: four corners breathe where the tiles should be, and the phone tilts gently. It goes as soon as the wall is found."],
 ["empty","Nothing here",["mascot","simple"],["Mascot","Simple"],"A list with nothing to show (the Contents sheet's filters, a search): why, and one button that undoes it."],
 ["offline","Offline",["banner","mascot"],["Banner","Mascot"],"No connection: a slim banner under the top bar (what was opened still works), or the mascot with Try again where a page cannot load."],
 ["done","Done",["button","toast","mascot"],["On the button","Toast","Mascot bubble"],"After an action that saves (an answer, a vote, a collected item). On the button: the button itself turns into ✓ Saved for 1.6 s, where the eye already is. Toast: a pill over the bar. Mascot bubble: the mascot says it."]];
function stMascot(cls){return'<span class="st-mascot '+(cls||"")+'" aria-hidden="true">'+MASCOT+'</span>'}
function stSheetBox(el){var top=parseFloat(scr.style.top)||0;el.style.top=top+"px";el.style.left=scr.offsetLeft+"px";el.style.width=scr.offsetWidth+"px";el.style.height=(ph.offsetHeight-top)+"px"}
/* one state's parts: the registry's (the states loader and empty, the message, the button's done, the bubble, the panel); the mascot's
   loader and the AR looks are the card's own, on the tokens */
function stateBody(kind,look){var btn=function(w){return compHtml("button",{label:w,kind:"tonal",attrs:' data-stclose="1"'})};
  if(kind==="loading"){var h;
    if(look==="skeleton"||look==="tiles"||look==="spinner")h=compHtml("states",{look:look,shape:"card",label:look==="skeleton"?"":TXT("state_loading")});
    else if(look==="mascot")h='<div class="st-mid">'+stMascot("hop")+'<b>'+TXH("state_loading")+'</b></div>';
    else h='<div class="st-scanline" aria-hidden="true"></div><div class="st-dots" aria-hidden="true">'+[[22,30],[64,22],[40,48],[78,56],[30,70],[58,78]].map(function(p,i){return'<i style="left:'+p[0]+'%;top:'+p[1]+'%;--d:'+i+'"></i>'}).join("")+'</div>'+
      '<div class="st-place st-pill">'+compHtml("message",{form:"toast",text:TXT("state_loading")})+'</div>';
    return h+'<div class="st-place st-slow">'+compHtml("message",{form:"toast",text:TXT("state_slow")})+'</div>'}
  if(kind==="lost"){var art=look==="mascot"?stMascot("look"):look==="simple"?uiIcon("frame"):"",card='<div class="st-card">'+compHtml("panel",{kind:"solid",lead:art,title:TXT("state_lost_title"),body:TXT("state_lost_line")})+'</div>';
    return look==="frame"?'<div class="st-frame" aria-hidden="true"><i></i><i></i><i></i><i></i></div><div class="st-phone" aria-hidden="true"></div>'+card:card}
  if(kind==="empty")return compHtml("states",{form:"empty",art:look==="mascot"?stMascot("tilt"):"",icon:"sliders",title:TXT("state_empty_title"),text:TXT("state_empty_line"),cta:btn(TXT("state_empty_action"))});
  if(kind==="offline")return look==="banner"?compHtml("message",{form:"banner",icon:"cloud",text:TXT("state_offline_title")+" · "+TXT("state_offline_line"),actions:[TXT("state_retry")]}):
    compHtml("states",{form:"empty",art:stMascot("tilt"),title:TXT("state_offline_title"),text:TXT("state_offline_line"),cta:btn(TXT("state_retry"))});
  /* done: on the button (Save answer, then the button's done state), a toast, or the mascot's bubble */
  return look==="button"?'<span class="st-morph">'+compHtml("button",{label:TXT("state_save_answer")})+'</span>':look==="toast"?compHtml("message",{form:"toast",icon:"check",text:TXT("state_done")}):
    '<div class="st-bubble">'+stMascot("hop")+compHtml("bubble",{text:TXT("state_done")+"!",tail:"left"})+'</div>'}
function stateShow(kind,ms){stateHide();var look=D.card.states[kind],el=document.createElement("div");el.className="stv st-"+kind+" look-"+look;el.setAttribute("role",kind==="done"?"status":"alert");
  el.innerHTML=stateBody(kind,look);ph.appendChild(el);
  if(kind==="loading"&&look!=="scan"||kind==="empty"||kind==="offline"&&look==="mascot")stSheetBox(el);
  /* the banner under the card's top bar at Full (its band: a touch target and its gap) */
  if(kind==="offline"&&look==="banner")el.style.top=(parseFloat(scr.style.top)||0)+(ui.stop==="full"?parseFloat(themeVar("--ts-touch-target"))+parseFloat(themeVar("--ts-space-4")):0)+"px";
  if(kind==="done"){var nb=document.getElementById("navbar"),p=ph.getBoundingClientRect(),k=p.height/ph.offsetHeight,b=parseFloat(themeVar("--ts-space-5"));if(nb&&getComputedStyle(nb).display!=="none")b=Math.round((p.bottom-nb.getBoundingClientRect().top)/k)+parseFloat(themeVar("--ts-space-3"));el.style.bottom=b+"px";
    if(look==="button")setTimeout(function(){var m=el.querySelector(".st-morph");if(m){m.innerHTML=compHtml("button",{label:TXT("state_done"),state:"done"});m.classList.add("done")}},700)}
  if(kind==="loading")ui.stSlow=setTimeout(function(){el.classList.add("slow")},4000);
  ui.stTimer=setTimeout(stateHide,ms||(kind==="loading"?5600:kind==="done"?2600:4800))}
function stateHide(){clearTimeout(ui.stTimer);clearTimeout(ui.stSlow);ph.querySelectorAll(".stv").forEach(function(x){x.remove()})}
ph.addEventListener("click",function(e){if(e.target.closest(".stv")){e.stopPropagation();if(e.target.closest("[data-stclose]")||!e.target.closest(".st-morph"))stateHide()}},true);
/* Try: the phone where the state belongs (the wall for the camera's states, the card for the rest) */
function stateTry(kind){stateHide();setOverlay("settings",false);goScreen("card",{stop:kind==="lost"||kind==="loading"&&D.card.states.loading==="scan"?"closed":kind==="done"?"full":"half"});renderPhone(false);
  if(kind==="done")scr.scrollTop=scr.querySelector(".hero").offsetHeight+200;setTimeout(function(){stateShow(kind)},kind==="done"?500:400)}
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;var hn=d.querySelector('[data-fo="s5hints"]');if(!hn)return d.innerHTML;
  var body='<table class="tbl"><thead><tr><th style="width:22%">State</th><th>Look</th><th style="width:44px"></th><th style="width:30px"></th></tr></thead><tbody>'+
    STATES.map(function(s){return'<tr><td>'+esc(s[1])+'</td><td>'+pseg("D.card.states."+s[0],s[2],s[3])+'</td><td><button class="del" type="button" data-sttry="'+s[0]+'">Try</button></td><td>'+help(s[4])+'</td></tr>'}).join("")+'</tbody></table>'+
    row("Loader shows after",pseg("D.card.states.after",["0.2","0.3","0.5"],["0.2 s","0.3 s","0.5 s"]),"A loader never flashes: nothing shows for a load quicker than this, and once shown it stays at least 0.5 s.");
  hn.insertAdjacentHTML("afterend",comp("s5states","loading, the wall not found, nothing here, offline, done",body));var f=innerOf(d,"s5states");if(f)f.insertAdjacentHTML("beforeend",ownbar("s5states")+ownPanels("s5states"));
  return d.innerHTML});
ed.addEventListener("click",function(e){var t=e.target.closest("[data-sttry]");if(t){e.stopPropagation();stateTry(t.dataset.sttry)}},true);
FOCUS.s5states=["card",".hero","half"];
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("D\\.card\\.ctl\\.jump\\.","D\\.card\\.ctl\\.jump\\.|D\\.card\\.states\\."));
/* Loader shows after's demo: the card loading, nothing for that long, then the loader (ringed) */
rowDemos({"D.card.states.after":{stop:"half",wait:0,act:function(){stateHide();var my=G.demoSeq;setTimeout(function(){if(G.demoSeq===my)stateShow("loading")},Math.round(parseFloat(D.card.states.after)*1000))},ringAfter:620,ring:".stv"}});
