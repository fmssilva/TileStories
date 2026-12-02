/* The network (M2, the developer's answers of 2026-12-01: offline is in M2). One rule for what the app does on each network, read by
   every feature that needs one (netForm over the offline forms registry, services/offline.js): what is on the phone works the same everywhere (the wall, the markers, the cards
   and their pictures in the Essential and Full packs, the tours with their recorded voices, the games, the album, My list, Settings);
   what needs the network changes its form, and the visitor is told once, in a few warm words:
   - Ask: the live answer gives way to the offline reading (the search over the wall's own texts, guide/ask.js; on the wall the points in
     view named, world/camera-ask.js), with Azu's line saying why (net_ask_offline / net_ask_slow);
   - a live voice gives way to the phone's voice (services/voice.js: the live source says "no network");
   - messages and metrics wait on the phone and go when the network is back (feedback/feedback.js's outbox: waiting, then sent);
   - a Learn more link waits (net_link_wait); the visit pack's download waits for Wi-Fi (services/packs.js);
   - a slow network: anything live waits at most App › 1.5 › Without a network › A slow network waits (6 s), then takes its offline form.
   The visitor sees one notice when the network drops: a banner under the search, then a small mark until it is back (Tell the
   visitor: Banner, then a mark · A mark only), each the message component's app-state form in the dock (components/messages.js sysNotice); a card open at the time shows its own offline state instead (Detail Card › 4.6 ›
   Loading and states › Offline). When the network comes back: "Back online" in the mark's place, and what waited is sent.
   State: D.app.offline (the author's), LAB.phone.net (the preview bar's stand-in for the phone's network, phone/preview-bar.js:
   null = this computer's, "mobile", "slow", "offline"), ui.net (what the notice shows now).
   Unity PROPOSED: NetworkService (Application.internetReachability: NotReachable, ReachableViaCarrierDataNetwork,
   ReachableViaLocalAreaNetwork; a slow request is a UnityWebRequest past its timeout), OfflineRule (plain C#: a feature and the
   network -> its form, over OfflineFormRegistry), the notice a UI Toolkit banner on the toast layer, OfflineQueue in FeedbackOutbox. */
COMP["pol:net"]=["Policy","Without a network"];
D.app.offline={notice:"banner",slowWait:6};
ui.net={state:null,shown:"",at:0,sent:0};
/* the network now: the stand-in when the preview bar sets one, else the browser's own (wifi: this computer's network) */
function netNow(){var n=LAB.phone.net;if(n)return n;return navigator.onLine===false?"offline":"wifi"}
// A network that answers in time (Wi-Fi or mobile data)
function netLive(n){n=n||netNow();return n==="wifi"||n==="mobile"}
// On Wi-Fi (the packs' rule reads it)
function netWifi(){return netNow()==="wifi"}
// How long a live request waits on a slow network before it takes its offline form
function netSlowMs(){return Math.max(1,+D.app.offline.slowWait||6)*1000}
/* the rule (Unity's OfflineRule): a feature's form on a network, from its owner's record (services/offline.js); "" = it works as usual */
function netForm(id,n){var f=offlineForm(id);return f&&f.forms[n||netNow()]||""}
/* the screens' names in the Editor (the forms' Shows on) */
var NET_SCREENS={main:"Main AR",explore:"Explore",card:"the card",you:"You",album:"the album",ask:"Ask",settings:"Settings",start:"Start"};
/* Azu's line before an offline answer: why the answer is the offline one (Ask set to the live agent only; the scripted modes never say it) */
function askOfflineNote(){if(D.guide.ask!=="ai")return"";var n=netNow();if(n==="offline")return TXT("net_ask_offline");if(n==="slow")return TXT("net_ask_slow");return sampleFn?"":TXT("guide_ai_offline")}

/* ----- the notice: once when the network drops, a mark while it stays away, "Back online" when it returns ----- */
// Follow the network: a change shows the notice, a return sends what waited (emits net.changed once a change)
function netFollow(){var n=netNow(),was=ui.net.state;if(n===was)return;ui.net.state=n;if(was===null)return;
  clearTimeout(ui.net.t);var live=netLive(n),wasLive=netLive(was);
  if(!live&&wasLive){var card=ui.view==="main"&&ui.stop!=="closed";
    if(card&&typeof stateShow==="function"){stateShow("offline");ui.net.shown="mark"}
    else{ui.net.shown=D.app.offline.notice==="mark"?"mark":"banner";if(ui.net.shown==="banner")ui.net.t=setTimeout(function(){if(ui.net.shown==="banner"){ui.net.shown="mark";netPaint()}},netSlowMs())}}
  else if(!live)ui.net.shown=ui.net.shown||"mark";
  else if(live&&!wasLive){ui.net.sent=emit0("net.back");ui.net.shown="back";ui.net.t=setTimeout(function(){if(ui.net.shown==="back"){ui.net.shown="";netPaint()}},netSlowMs()/2)}
  ui.net.at=Date.now();emit("net.changed",n,was);netPaint()}
// Every joiner of a point returns a count: their sum (what waited and was sent)
function emit0(n){var l=extPoint(n),s=0;for(var i=0;i<l.length;i++)s+=+l[i]()||0;return s}
// Draw the notice over the phone (the wall's chrome; any screen but the first pages)
function netPaint(){var s=ui.net.shown,n=netNow(),slow=n==="slow",h="";
  if(s==="banner")h=compHtml("message",{form:"system",tone:"warn",icon:"cloud",text:TXT(slow?"net_slow_title":"state_offline_title"),sub:TXT(slow?"net_slow_line":"net_off_line"),actions:[{label:TXT("net_ok"),attrs:' data-netok="1"'}]});
  else if(s==="mark")h=compHtml("message",{form:"system",tone:"warn",icon:"cloud",compact:true,button:true,text:TXT(slow?"net_mark_slow":"net_mark"),hook:"net-mark",attrs:' data-netmark="1" aria-label="'+TXH(slow?"net_slow_title":"state_offline_title")+'"'});
  else if(s)h=compHtml("message",{form:"system",tone:"ok",icon:"check",text:TXT("net_back"),sub:ui.net.sent?TXT("net_back_sent"):""});
  /* the system notices' docks (components/messages.js sysNotice): the banner, the mark and Back online under the search: the mark turns into Back online in its place */
  sysNotice("net.notice","top",h,"net-note net-note--"+s+(s==="banner"?" ts-sysdock__item--wide":""))}
// A short line over the phone for a moment (a Learn more link that waits): the toast on its layer
function netSay(text){sysNotice("net.say","top",compHtml("message",{form:"system",tone:"warn",icon:"cloud",text:text}),"net-say");clearTimeout(ui.net.sayT);ui.net.sayT=setTimeout(function(){sysNotice("net.say","top","")},netSlowMs()/2)}
/* OK folds the banner to the mark; the mark opens the banner again */
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-netok],[data-netmark]");if(!t)return;e.stopPropagation();e.preventDefault();
  ui.net.shown=t.dataset.netok?"mark":"banner";netPaint()},true);
on("renderPhone.after",function(){netFollow();if(ui.net.shown&&!ph.querySelector(".net-note"))netPaint()});
window.addEventListener("online",netFollow);window.addEventListener("offline",netFollow);

/* ----- the Editor: App › 1.5 Policy › Without a network (in place); each feature's own form is edited where the feature is ----- */
edPart("pol:net",function(){var O="D.app.offline";return fo("pol:net",'Without a network <span class="sub">· what still works, what waits, what the visitor is told</span>',null,function(){
  return note("Everything on the phone works the same without a network. What needs one changes its form, and the visitor is told once. Try it: the preview bar's Network button (this computer's, Mobile data, Slow, Offline).")+
    row("Tell the visitor",pseg(O+".notice",["banner","mark"],["Banner, then a mark","A mark only"]),"When the network drops: a slim banner over the wall (“You're offline”, what still works, OK), folded after the slow network's seconds to a small Offline mark under the search; the mark opens it again. A mark only: just the mark. A card open at the time shows its own offline state (Detail Card › 4.6). When the network is back: “Back online”, and what waited is sent.")+
    row("A slow network waits",pslider(O+".slowWait",3,15,1),"Seconds a live request (an answer, a live voice) waits on a slow network before it takes its offline form, with Azu's line saying why.",true)+
    '<div class="sub2 gth">Each feature without a network <span class="sub">· one row per form, registered by its owner (services/offline.js)</span></div>'+
    OFFLINE_FORMS.map(function(f){var fs=["mobile","slow","offline"].filter(function(k){return f.forms[k]}).map(function(k){return{mobile:"Mobile data",slow:"Slow",offline:"Offline"}[k]+": "+f.forms[k]});
      return rowRo(f.name,(fs.length?fs.join(" · "):"Works the same, on the phone")+" · shows on "+(f.screens||[]).map(function(s){return NET_SCREENS[s]||s}).join(", "),"Read only: its owner's record ("+f.owner+"), the rule OfflineRule reads. A new feature that needs the network registers its form there. The console's net_forms walks each screen offline.",true)}).join("")+
    edRefRow("Ask's offline reading: its answers and Azu's line",null,"7.5","gt3")+
    edRefRow("The card's offline look: Banner or Mascot",null,"4.6","s5states")+
    edRefRow("What waits to be sent: messages, the opinion, metrics",null,"1.7","ap:feedback")+
    ownbar("pol:net")+ownPanels("pol:net")},2)});
/* each row's demo: the network dropped on the wall (the notice), then back */
function netDemo(){if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.tap)tapClose();goScreen("main",{stop:"closed"});LAB.phone.net=null;ui.net.state=null;ui.net.shown="";renderPhone(false);
  LAB.phone.net="offline";netFollow()}
rowDemos(function(key){if(/^D\.app\.offline\./.test(key)||/^tx:net_/.test(key))return{wall:true,wait:200,act:netDemo,ring:".net-note"}});
/* the services' rows that change what happens, not a drawing (behaviour for the self-test): the notice's form and the slow wait (when the
   network drops), the UI sounds' levels, the mix, a cue's haptic and sound and the card's picks (what plays: phone/feedback.js) */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.app\\.offline\\.(notice|slowWait)$|D\\.app\\.sound\\.|D\\.card\\.sound\\.|"));
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("net.notice",{cls:"notice",priority:30,pace:"state",name:"Network: the banner, then a mark; Back online and what was sent",node:"1.5",unity:"NetworkNoticeView"});
unpromptedDef("net.say",{cls:"notice",priority:25,pace:"own",name:"The guide's line when a feature goes offline or slow (once per feature)",node:"1.5",unity:"NetworkNoticeView"});
