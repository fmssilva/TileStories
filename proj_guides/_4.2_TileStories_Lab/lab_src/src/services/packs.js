/* The packs on the phone and the downloads (M2, 2026-12-01: designed to 80 %; the records' pack tier is Library › 5.1's, the pack meter
   5.5's, media/library.js). Three tiers: Essential comes with the app (the wall, the cards' first pictures, the recorded voice of the
   first tours), Full is the visit pack offered before the visit (every picture, 3D and sound of the wall), Showcase streams.
   - The budgets and the Wi-Fi rule (App › 1.5 Policy › Packs and downloads, D.app.packs): Essential's and Full's budgets in MB (5.5's meter
     warns past one, never blocks); the visit pack downloads On Wi-Fi only (the default) or On any network, asking first; Showcase streams
     on Wi-Fi only or on any network.
   - What is offered before the visit (Library › 5.5, D.app.packs.offer): once, after the consent (the first step over Hello), on Wi-Fi, a
     slim banner "Take the visit with you?" with Download and Not now; never a second modal. Never: no offer (Settings › Downloads has it).
   - Settings › Downloads (the visitor's): the visit pack's size and state (Download, Waiting for Wi-Fi, Downloading, On your phone, Remove),
     shown while App › 1.3 › Settings and You › Downloads in Settings is Yes; Sound and motion › Sound of the place (P.vis.ambience: the
     sound walk's beds, world/sound-walk.js, silent when Off).
   - Round L2e: storage full (the phone's free space under the pack's size: Not enough space, with Try again) and resume (a download the
     network cut pauses at its share and goes on from there, never from 0; Unity: Addressables' download with its cached bundles, or a
     UnityWebRequest with a Range header).
   State: D.app.packs (the author's), P.packs (the visitor's: full none / waiting / loading / paused / storage / done, got: the share
     downloaded, offered), LAB.phone.freeMB (the Lab's stand-in for the free space; null: plenty), the network from
   services/network.js. Unity PROPOSED: Addressables' groups by tier (Essential local, Full remote downloaded with
   Addressables.DownloadDependenciesAsync, Showcase remote streamed), PackBudgetRule and WifiRule (plain C#), DownloadsView in Settings. */
COMP["pol:packs"]=["Policy","Packs and downloads"];COMP["ml:offer"]=["Packs","Offered before the visit"];
D.app.packs={essential:60,full:250,wifi:"wifi",stream:"wifi",offer:"wifi"};
P.packs={full:"none",got:0,offered:false};LAB.phone.freeMB=null;
/* the Lab's download: a stand-in that takes a moment on a live network (Unity: Addressables' progress) */
var PACK_LAB_MS=1200;
// The visit pack's size (the Full tier's records) and Essential's
function packSize(t){var p=mediaPacks()[t];return p?p.size:0}
// May the visit pack download now? (the Wi-Fi rule: on Wi-Fi only, or any live network)
function packMayLoad(){return D.app.packs.wifi==="any"?netLive():netWifi()}
// Ask for the visit pack: downloads now, or waits for the network the rule asks for
function packLoad(){if(P.packs.full==="done"||P.packs.full==="loading")return P.packs.full;
  if(LAB.phone.freeMB!=null&&LAB.phone.freeMB*1024*1024<packSize("full")*(1-(+P.packs.got||0))){P.packs.full="storage";packPaint();return"storage"}
  if(!packMayLoad()){P.packs.full=P.packs.got>0?"paused":"waiting";packPaint();return P.packs.full}
  P.packs.full="loading";packPaint();packStep();return"loading"}
/* the Lab's download: a stand-in in ten steps (Unity: Addressables' progress); the network lost pauses it at its share */
function packStep(){clearTimeout(ui.packT);ui.packT=setTimeout(function(){if(P.packs.full!=="loading")return;if(!packMayLoad()){P.packs.full="paused";packPaint();return}
  P.packs.got=Math.min(1,Math.round(((+P.packs.got||0)+0.1)*10)/10);if(P.packs.got>=1){P.packs.full="done";packPaint();emit("pack.done","done");return}packPaint();packStep()},PACK_LAB_MS/10)}
function packRemove(){P.packs.full="none";P.packs.got=0;packPaint()}
/* a waiting download starts when the network allows it */
on("net.changed",function(){if((P.packs.full==="waiting"||P.packs.full==="paused")&&packMayLoad())packLoad();else if(P.packs.full==="loading"&&!packMayLoad()){P.packs.full="paused";packPaint()}});
// Over budget: [tier, size, budget] for each tier past its budget (5.5's meter warns)
function packOver(){var out=[];[["essential",D.app.packs.essential],["full",D.app.packs.full]].forEach(function(x){var s=packSize(x[0]),b=+x[1]*1024*1024;if(b&&s>b)out.push([x[0],s,b])});return out}
// The visit pack's state in the visitor's words
function packState(){var st=P.packs.full,pc=fmtNum(Math.round((+P.packs.got||0)*100));if(st==="paused")return fmt(TXT("pack_paused"),pc);
  if(st==="storage")return fmt(TXT("pack_storage"),mediaMB(packSize("full")*(1-(+P.packs.got||0))),fmtNum(LAB.phone.freeMB||0)+" MB");return TXT({none:"pack_get",waiting:"pack_waiting",loading:"pack_loading",done:"pack_done"}[st]||"pack_get")}

/* ----- the offer: once, after the consent, on the network the rule allows; a banner, never a second modal ----- */
function packOfferDue(){return D.app.packs.offer!=="never"&&!P.packs.offered&&P.packs.full==="none"&&netWifi()&&!ui.fbx.consent}
function packOfferShow(){if(!packOfferDue()||!unpromptedMayNow("pack.offer").ok)return false;P.packs.offered=true;ui.packOffer=true;packOfferPaint();return true}
/* the offer is the wall's (round L3d): over Explore, You or an open card it steps away, and comes back with the wall; round L3e: also
   while On tap is open (the visitor's own tap is the one focal point) and while the phone has no live network (Download could not start) */
function packOfferOnWall(){return!!ui.packOffer&&ui.view==="main"&&ui.stop==="closed"&&!ui.tap&&netLive()}
function packOfferPaint(){sysNotice("pack.offer","top",packOfferOnWall()?compHtml("message",{form:"toast",stack:true,role:"dialog",text:TXT("pack_offer_title"),sub:fmt(TXT("pack_offer_line"),mediaMB(packSize("full"))),
    actions:[{label:TXT("pack_offer_yes"),kind:"main",size:"s",attrs:' data-pk="load"'},{label:TXT("pack_offer_no"),kind:"text",size:"s",attrs:' data-pk="later"'}]}):"","pk-offer ts-sysdock__item--wide")}
on("fb.consent",function(){setTimeout(packOfferShow,0)});
function packOfferSync(){if(!!ph.querySelector(".pk-offer")!==packOfferOnWall())packOfferPaint()}
on("renderPhone.after",packOfferSync);on("tap.opened",packOfferSync);on("tap.closed",packOfferSync);on("net.changed",packOfferSync);
on("start.done",function(){if(!fbMetricsOn())setTimeout(packOfferShow,0)});
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-pk]");if(!t)return;e.preventDefault();e.stopPropagation();var k=t.dataset.pk;
  /* round L3e (kit finding): the answer goes to the one manager (taken / not now: the study's "features found unprompted") */
  if(k==="load"){ui.packOffer=false;unpromptedAfter("pack.offer","taken");packOfferPaint();packLoad()}else if(k==="later"){ui.packOffer=false;unpromptedAfter("pack.offer","notnow");packOfferPaint()}else if(k==="remove")packRemove();else if(k==="get")packLoad()},true);
// Repaint what shows the pack (Settings' Downloads row, the offer)
function packPaint(){var r=ph.querySelector(".vdown");if(r)r.outerHTML=packRowHtml();packOfferPaint()}

/* ----- Settings › Downloads (its own area, before Help and about) and Sound and motion › Sound of the place ----- */
function packRowHtml(){var st=P.packs.full,act=st==="done"?{label:TXT("pack_remove"),kind:"soft",attrs:' data-pk="remove"'}:st==="none"?{label:TXT("pack_get_btn"),kind:"tonal",attrs:' data-pk="get"'}:null;
  if(st==="storage")act={label:TXT("pack_retry"),kind:"tonal",attrs:' data-pk="get"'};
  return'<div class="vgrp vdown" data-pkstate="'+st+'"><span><b>'+TXH("pack_visit")+' · '+esc(mediaMB(packSize("full")))+'</b><small>'+esc(packState())+'</small></span>'+(act?compHtml("button",Object.assign({size:"s"},act)):"")+'</div>'}
sectionDef("settings","downloads",{name:"Downloads",line:"the visit pack's size and state",on:"D.app.settings.downloads",at:["Downloads in Settings","D.app.settings.downloads","1.3.3","n:setyou"],
  draw:function(){return'<section class="vsec" data-varea="downloads">'+settingsArea("cloud","settings_a_downloads","vdownloads")+packRowHtml()+'<small class="vsub">'+TXH("pack_line")+'</small></section>'}});
/* Sound of the place: the visitor's switch, shown while the wall has sounds of the place and App › 1.3 offers it */
P.vis.ambience=true;
on("settings.soundRows",function(h){return h+(D.app.settings.ambience!==false&&typeof swSections==="function"&&swSections().some(function(s){return!!s.snd.clip})?settingsSwitch(TXT("settings_ambience"),"vambience","vis","ambience",P.vis.ambience!==false):"")});

/* ----- the Editor: App › 1.5 › Packs and downloads; Library › 5.5 › Offered before the visit ----- */
edPart("pol:packs",function(){var K="D.app.packs";return fo("pol:packs",'Packs and downloads <span class="sub">· each tier\'s budget, the Wi-Fi rule</span>',null,function(){var ov=packOver();
  return note("Essential comes with the app, Full is the visit pack (offered before the visit, Library › 5.5), Showcase streams. Each record's tier is its own (Library › 5.1); the sizes are 5.5's meter.")+
    row("Essential's budget (MB)",pslider(K+".essential",20,200,10),"What the app installs with. Now "+mediaMB(packSize("essential"))+". Past it: a warning on 5.5's meter, never a block.")+
    row("The visit pack's budget (MB)",pslider(K+".full",50,800,25),"The Full pack a visitor downloads. Now "+mediaMB(packSize("full"))+".")+
    (ov.length?note("Over budget: "+ov.map(function(o){return mediaWord(MEDIA_TIERS,o[0])+" "+mediaMB(o[1])+" of "+mediaMB(o[2])}).join(" · "),"warn"):"")+
    row("The visit pack downloads",pseg(K+".wifi",["wifi","any"],["On Wi-Fi only","On any network"]),"On Wi-Fi only (the default): on mobile data it waits for Wi-Fi (Settings › Downloads says so). On any network: it downloads on mobile data too, after the visitor's own tap.")+
    row("Showcase streams",pseg(K+".stream",["wifi","any"],["On Wi-Fi only","On any network"]),"A Showcase record (a large 3D or video) plays from the network. On Wi-Fi only: on mobile data or offline it shows its still.",true)},2)});
edPart("ml:offer",function(){var K="D.app.packs";return fo("ml:offer",'Offered before the visit <span class="sub">· the visit pack, once, on Wi-Fi</span>',null,function(){
  return row("Offer the visit pack",pseg(K+".offer",["wifi","never"],["On Wi-Fi, once","Never"]),"Once, after the consent (the first step over Hello), when the phone is on Wi-Fi and the pack is not on it: a slim banner, Take the visit with you?, with its size, Download and Not now. Never a second modal. Never: no offer; Settings › Downloads still has it.")+
    rowRo("What it holds",mediaMB(packSize("full"))+" · the Full tier's records","Every picture, 3D and sound the visit uses beyond Essential (each record's tier: Library › 5.1).")+
    edRefRow("The budgets and the Wi-Fi rule",null,"1.5","pol:packs")+ownbar("ml:offer")+ownPanels("ml:offer")},2)});
/* each row's demo: the offer on the first pages; Settings › Downloads */
rowDemos(function(key){
  if(key==="D.app.packs.offer"||/^tx:pack_offer/.test(key))return{wait:200,act:function(){P.packs={full:"none",offered:false};ui.fbx.consent=false;LAB.phone.net=null;goScreen("main",{stop:"closed"});renderPhone(false);packOfferShow()},ring:".pk-offer"};
  if(/^D\.app\.packs\./.test(key)||/^tx:pack_/.test(key))return{wait:0,act:function(){setOverlay("settings",true);renderPhone(true);var v=ph.querySelector(".vset"),g=v&&v.querySelector(".vdown");if(v&&g)v.scrollTop=Math.max(0,g.offsetTop-80)},ring:".vdown|.vset"}});
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.app\\.packs\\.(essential|full|wifi|stream|offer)$|"));
/* without a network (services/offline.js, round L2c): the visit pack's download follows the Wi-Fi rule */
offlineFormDef("pack",{name:"The visit pack's download (Full)",owner:"services/packs.js",screens:["settings","start"],forms:{offline:"Waits for Wi-Fi",slow:"Waits for Wi-Fi",mobile:"Follows the Wi-Fi rule (1.5 › Packs and downloads)"}});
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("pack.offer",{cls:"offer",priority:30,pace:"once",once:true,el:".pk-offer",name:"Take the visit with you? (once, after the consent, on Wi-Fi)",node:"5.5",unity:"PackOfferView"});
