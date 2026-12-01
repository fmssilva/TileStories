/* The Media Library on the phone and in the Editor (merge P5.3, call 18; the records and their rules: core/media.js).
   - The phone: every reconstruction shows its label, the Reconstruction label component (components/messages.js), wherever it is drawn
     (a card block and its page, Compare, the viewer, the 3D frame; the wall's model, media/model.js), found by what each frame shows (an
     img's src, a background's url, a host's data-media): one pass, so a new host needs nothing of its own. A tap on it opens How we
     know (the overlay "howknow"): the evidence in a few words, How sure are we on demand, the source and licence, the AI record.
   - The Editor: Library › 5.1 All media, the records' one home (every record grouped by kind, its audits, Used in N places with a link
     to each use; Review, Pack tier, Made with AI, Evidence, How sure, How we know, the still, edited here), the "Ready for visitors ·
     media" line, and 5.5 Packs (the pack meter: each tier's records summed). Places › 3.3.4 and 3.3.7 link here.
   Unity: ReconstructionLabelView + HowWeKnowSheet (UI Toolkit, on the record's MediaRef), the Media Library window (5.1), PackMeter. */
ui.howKnow=null;ui.howSure=false;   // the record How we know shows while its sheet is open; How sure are we asked
/* the record a drawn element shows: a host's data-media, an img's src, a background's url */
function mediaOfEl(el){if(el.dataset&&el.dataset.media)return mediaRec("media:"+el.dataset.media);
  var f=el.tagName==="IMG"?el.getAttribute("src"):(/url\(["']?([^"')]+)/.exec(el.style.backgroundImage||"")||[])[1];return f?mediaByFile(f):null}
/* the label on each frame that shows a reconstruction, one per frame (its first element's record); a frame under 120 px wide takes the
   compact form (the icon alone, its words for screen readers) */
function mediaLabelPass(){ph.querySelectorAll('img[src],[style*="background-image"],[data-media]').forEach(function(el){
  if(el.tagName==="CANVAS"||el.closest(".ts-recon,.ts-howknow,[data-nolabel]"))return;var r=mediaOfEl(el);if(!mediaIsRecon(r))return;
  /* the frame: the outermost Media frame round it (Compare's two pictures are one frame), else its parent; a background, itself */
  var fr=el.tagName==="IMG"?el.closest(".ts-media")||el.parentElement:el;while(fr&&fr.parentElement&&fr.parentElement.closest(".ts-media")&&ph.contains(fr.parentElement.closest(".ts-media")))fr=fr.parentElement.closest(".ts-media");
  if(!fr||fr.querySelector(":scope > .ts-recon")||!fr.offsetWidth)return;
  if(getComputedStyle(fr).position==="static")fr.classList.add("ts-recon-host");
  fr.insertAdjacentHTML("beforeend",compHtml("recon",{id:r.id,ai:mediaLabel(r)==="reconstruction-ai",compact:fr.offsetWidth<120,inert:!!fr.closest("button,a,[data-tapact]")}))})}
var mediaLabelQ=0;
on("renderPhone.after",function(){mediaLabelPass()});
new MutationObserver(function(){if(mediaLabelQ)return;mediaLabelQ=requestAnimationFrame(function(){mediaLabelQ=0;mediaLabelPass()})}).observe(ph,{childList:true,subtree:true});
/* How we know: the record's evidence, How sure are we on demand (D6), its source, credit and licence, its AI record */
function howKnowHtml(){var r=mediaRec("media:"+ui.howKnow);if(!r)return"";var pv=mediaProv(r),AI=mediaAi(r),ai=AI.used,sure=r.evidence&&r.evidence.sure||"high";
  return'<div class="ts-howknow" data-howknowsheet="'+r.id+'"><div class="ts-howknow__scrim" data-howknow-close="1"></div>'+
    compHtml("panel",{kind:"solid",hook:"ts-howknow__panel",attrs:' role="dialog" aria-modal="true" aria-label="'+TXH("howknow_title")+'"',eyebrow:TXT("recon_label")+(ai?" · "+TXT("recon_ai"):""),title:TXT("howknow_title"),
      html:'<p class="ts-howknow__name">'+esc(r.name)+'</p><p class="ts-howknow__how">'+esc(L(r.evidence.how))+'</p>'+
        (ui.howSure?'<p class="ts-howknow__sure" data-sure="'+sure+'"><b>'+TXH("howknow_sure")+'</b> '+TXH("howknow_sure_"+sure)+'</p>':compHtml("button",{label:TXT("howknow_sure"),kind:"text",attrs:' data-howsure="1"'}))+
        '<p class="ts-howknow__src"><b>'+TXH("howknow_source")+'</b> '+esc([mediaCredit(r)||pv.by,pv.licence].filter(Boolean).join(" · "))+'</p>'+
        (ai?'<p class="ts-howknow__src"><b>'+TXH("howknow_ai")+'</b> '+esc(AI.tool)+'</p>':"")+howKnowWith(r)+
        compHtml("button",{label:TXT("howknow_close"),kind:"tonal",width:"full",attrs:' data-howknow-close="1"'})})+'</div>'}
/* the files a record shows with it now (a scene: the fall's GLB; howknow.with answers [record]), each credit once (call 117 b: the CC BY-SA
   photos' credit wherever a file made from them plays). Unity: HowWeKnowSheet's "Its pictures" lines from the scene's playing clips */
function howKnowWith(r){var own=mediaCredit(r),seen={},out=[];pipe("howknow.with",[],r).forEach(function(q){var c=mediaCredit(q);if(c&&c!==own&&!seen[c]){seen[c]=1;out.push(c)}});
  return out.length?'<p class="ts-howknow__src" data-howwith="'+out.length+'"><b>'+TXH("howknow_with")+'</b> '+esc(out.join(" · "))+'</p>':""}
on("renderPhone.after",function(){var old=ph.querySelector(".ts-howknow:not([data-credits])");if(old)old.remove();if(overlayOn("howknow")&&ui.howKnow)ph.insertAdjacentHTML("beforeend",howKnowHtml())});
/* ----- the credits page (round P9.4, call 117 b; its screen Settings › Help and about › About, 1.3; its contents Library › 5.6): each
   credit the visitor can meet once (mediaCredits: every approved record in a pack with a credit, the CC BY-SA photos' credit among
   them), then the music's (the tracks whose licence asks for one). The How we know sheet's frame. Unity: CreditsView (UI Toolkit),
   its lines from the MediaLibrary asset and the music list ----- */
function creditsHtml(){var C=mediaCredits(),M=typeof musicCredits==="function"?musicCredits():[];
  return'<div class="ts-howknow" data-credits="1"><div class="ts-howknow__scrim" data-credits-close="1"></div>'+
    compHtml("panel",{kind:"solid",hook:"ts-howknow__panel",attrs:' role="dialog" aria-modal="true" aria-label="'+TXH("credits_title")+'"',eyebrow:TXT("settings_about"),title:TXT("credits_title"),
      html:'<p class="ts-howknow__name">'+TXH("credits_media")+'</p>'+C.map(function(c,i){return'<p class="ts-howknow__src" data-credit="'+i+'">'+esc(L(c.credit))+'</p>'}).join("")+
        (M.length?'<p class="ts-howknow__name ts-credits__music">'+TXH("settings_music_credits")+'</p>'+M.map(function(c){return'<p class="ts-howknow__src" data-credit-music="1">'+esc(c)+'</p>'}).join(""):"")+
        compHtml("button",{label:TXT("howknow_close"),kind:"tonal",width:"full",attrs:' data-credits-close="1"'})})+'</div>'}
function creditsOpen(){setOverlay("credits",true);renderPhone(true);emit("credits.opened")}
function creditsClose(){setOverlay("credits",false);renderPhone(true)}
on("renderPhone.after",function(){var old=ph.querySelector(".ts-howknow[data-credits]");if(old)old.remove();if(overlayOn("credits"))ph.insertAdjacentHTML("beforeend",creditsHtml())});
on("settings.help",function(act){if(act==="credits")creditsOpen()});
ph.addEventListener("click",function(e){var t=e.target;if(t.closest&&t.closest("[data-credits-close]")){e.stopPropagation();e.preventDefault();creditsClose()}},true);
function howKnowOpen(id){ui.howKnow=id;ui.howSure=false;setOverlay("howknow",true);renderPhone(true);emit("howknow.opened",id)}
function howKnowClose(){ui.howKnow=null;ui.howSure=false;setOverlay("howknow",false);renderPhone(true)}
ph.addEventListener("click",function(e){var t=e.target;if(!t.closest)return;var l=t.closest("[data-howknow]");
  if(l){e.stopPropagation();e.preventDefault();feedback("tap");howKnowOpen(l.dataset.howknow);return}
  if(t.closest("[data-howknow-close]")){e.stopPropagation();e.preventDefault();howKnowClose();return}
  if(t.closest("[data-howsure]")){e.stopPropagation();e.preventDefault();ui.howSure=true;renderPhone(true)}},true);

/* ----- the Editor: Library › 5.1 All media (every record, its audits; a record's one home: edited here), the Ready for visitors
   line, 5.5 Packs (the pack meter); 3.3.4 and every use link here ----- */
function mediaMB(b){return(b/1048576).toFixed(b<1048576?2:1)+" MB"}
function mediaWord(list,v){return(list.filter(function(x){return x[0]===v})[0]||["",v])[1]}
/* a use's path in words and the node it is edited on (Used in N places) */
function mediaUseWhere(path){var k=path.split(".");
  if(k[1]==="poi"&&k[2]==="card"){var b=D.poi.card[+k[3]];return[(b?b.kind:"A block")+" · "+L(D.poi.hero.title),"3.3.7"]}
  if(k[1]==="poi")return[({story:"The story page",hero:"The hero",galleryImgs:"The Gallery's pictures"}[k[2]]||k[2])+" · "+L(D.poi.hero.title),"3.3.7"];
  if(k[0]==="POINTS"){var p=POINTS[k[1]];return[(p&&p.label||k[1])+" · its card","3.3.7"]}
  if(k[0]==="WALLS")return["The wall's photo (the camera's stand-in) · "+k[1],"3.1"];
  if(k[1]==="wall"&&k[2]==="terms")return["A term's page","8.2"];
  if(k[0]==="LAB")return["A demo sample (Lab only)","4.3"];
  if(k[1]==="media"&&k[3]==="still"){var m=D.media[+k[2]];return["The still of "+(m?m.name:"a record"),"5.1"]}
  return[path,"5.1"]}
/* the Ready for visitors line: what a pack holds that is not approved yet, and what moves with no still */
function mediaReady(){var inPack=D.media.filter(function(r){return r.tier!=="none"}),pr=mediaProblems(),ap=inPack.filter(function(r){return r.review==="approved"}).length;
  return{n:inPack.length,ok:ap,problems:pr,text:"Ready for visitors · media: "+ap+" of "+inPack.length+" approved"+(pr.length?" · "+pr.length+" to do: "+pr.map(function(p){return p.line}).join("; "):" · every one ready")}}
/* a record's audits, in words (its foldout's ⚠ line and count) */
function mediaAudits(r){var a=mediaProblems([r]).map(function(p){return p.what==="approval"?"Not approved: it does not ship until it is":"It moves and has no still"});
  if(r.kind!=="voice"&&r.kind!=="music"&&!mediaUsedBy(r.id).length)a.push("Unused");if(r.tier==="none")a.push("Lab only: never shipped");return a}
var MEDIA_LABEL_WORDS={none:"None",reconstruction:"Reconstruction",ai:"Made with AI","animated-ai":"Animated with AI","reconstruction-ai":"Reconstruction · AI"};
function mediaRecRows(r){var i=D.media.indexOf(r),P="D.media."+i+".",pv=mediaProv(r),us=mediaUsedBy(r.id),au=mediaAudits(r);
  return(au.length?note("⚠ "+au.map(esc).join(" · "),au.some(function(x){return/^Not approved|no still/.test(x)})?"warn":""):"")+
    rowRo("File",r.file+" · "+mediaMB(r.size)+" · "+MEDIA_KINDS[r.kind],"The record's file: the one place its name is written. Every use names the record (media:"+r.id+"), never the file.")+
    (r.tier==="none"?rowRo("Review","Not in a pack: never shipped","A record no pack holds (the Lab's own stand-ins) is never reviewed for visitors; pick a pack tier to review it."):
      row("Review",pseg(P+"review",MEDIA_REVIEW.map(function(x){return x[0]}),MEDIA_REVIEW.map(function(x){return x[1]})),"Draft › In review › Approved. Only approved records ship: a record in a pack that is not approved fails a published build (the Lab warns)."))+
    row("Pack tier",psel(P+"tier",MEDIA_TIERS),"Which download holds it: Essential (before the visit), Full (offered before it, on Wi-Fi), Showcase (streamed near the wall). Not in a pack: the Lab's own stand-ins.")+
    rowRo("Source",[pv.by,pv.from].filter(Boolean).join(" · ")+(pv.url?" · "+pv.url:""),r.track?"From the music's track list (music/tracks.js), its one manifest.":"Where it comes from.")+
    (r.kind==="picture"?row("Caption",kWords(r.caption,function(){return'data-mlcap="'+i+'"'}),"The picture's own words: under it in every Media frame that shows it, in the picture viewer, and in a gallery's Tell me more (the guide says them)."):"")+
    (MEDIA_ALT_KINDS.indexOf(r.kind)>=0?row("Alt text",kWords(r.alt,function(){return'data-mlalt="'+i+'"'}),"What it shows, in one plain sentence, for a visitor who cannot see it: a screen reader reads it on every Media frame that shows the record (never the caption's history: what is there). Languages & Terms › 8.1 counts the ones still empty."):"")+
    (MEDIA_CAP_KINDS.indexOf(r.kind)>=0?row("Caption",kWords(r.caption,function(){return'data-mlcap="'+i+'"'}),"For a visitor who cannot hear it: the words shown while it plays with the visitor's captions on (Settings › The guide › Captions), in brackets for a sound ([the river at the quay]). Languages & Terms › 8.1 counts the ones still empty."):"")+
    rowRo("Licence",pv.licence||"(none)","The licence its use follows.")+
    (r.kind!=="music"?row("Credit",kWords(r.credit,function(){return'data-mlcredit="'+i+'"'},{kind:"optional"}),"The credit the app shows, in every language (Anonymous / Anónimo): under the picture with its caption, in the picture viewer, in How we know and on the credits page (5.6)."):"")+
    row("Made by",pseg(P+"make.how",MEDIA_HOW.map(function(x){return x[0]}),MEDIA_HOW.map(function(x){return x[1]})),"How the file was made: uploaded, generated by AI, made in Blender, drawn by code, captured or stock. Its AI record follows from it (Generate: made with AI, the disclosure of EU AI Act Art. 50), never set on its own.")+
    (mediaAi(r).used?rowRo("AI record",[mediaAi(r).tool,mediaAi(r).prompt,mediaAi(r).when].filter(Boolean).join(" · ")+(r.make.job?" · job "+r.make.job:"")+(r.make.cost&&r.make.cost.usd!=null?" · "+mediaUsd(r.make.cost.usd):""),"Which tool and model, which prompt, when, its job and its cost: from how it was made (Make media's job)."):"")+
    row("Input rights",pseg(P+"inputRights",MEDIA_RIGHTS.map(function(x){return x[0]}),MEDIA_RIGHTS.map(function(x){return x[1]})),"The rights of what it was made from (the picture a generator was given). Unknown: no provider is offered for it, and a generated record made from it does not ship.")+
    (r.role||r.fits||r.format?rowRo("On the wall",[mediaWord(MEDIA_ROLES,r.role||""),r.format?mediaFormatWords(r.format):"",r.fits&&r.fits.box?"box "+r.fits.box.join(", ")+(r.fits.frame0?", frame 0 the wall":""):""].filter(Boolean).join(" · "),"Its role on the wall, its format and how it fits the wall (its box in the wall's units; frame 0 the real tiles, so the clip grows out of them)."):"")+
    (MEDIA_TWIN_KINDS.indexOf(r.kind)>=0?row("Code twin",psel(P+"fallback",[["","(none)"]].concat(effectLooks("wall life").map(function(l){return["look:"+l.id,l.name]}))),"The code look that plays in its place on a weak phone, when it fails to load, under Calm, while another video plays, and while it is a Draft (the ladder: the file, its code twin, its still)."):"")+
    row("Evidence",pseg(P+"evidence.kind",["record","reconstruction"],["A record","A reconstruction"]),"A record: made from the thing itself, or at its time. A reconstruction: how it may have looked; the phone shows its Reconstruction label and How we know.")+
    row("How sure are we?",pseg(P+"evidence.sure",MEDIA_SURE.map(function(x){return x[0]}),MEDIA_SURE.map(function(x){return x[1]})),"Shown on demand, in How we know.")+
    row("How we know",kWords(r.evidence.how,function(){return'data-mlhow="'+i+'"'}),"The evidence in a few words: what How we know says on the phone.")+
    twlDepictsRow(r,i)+
    rowRo("Disclosure label",MEDIA_LABEL_WORDS[mediaLabel(r)],"A fixed rule over its evidence and its AI record (EU AI Act Art. 50): a reconstruction shows its label, with the AI mark when AI took part.")+
    (r.moves?row("Still",psel(P+"still",[["","(none)"]].concat(mediaOpts(["picture"]))),"What a moving record shows when it does not move: under Reduce Motion, in a still capture, while it loads. Every moving record needs one."):"")+
    (r.kind==="model"?rowRo("Levels of detail",(r.lods||[]).map(function(l){return l.level+" "+mediaMB(l.size)}).join(" · ")||"(one)","Its LODs: the device's detail level picks one (Unity: a LODGroup)."):"")+
    (r.kind==="picture"?refRow("Focus point",r.focus[0]+" % · "+r.focus[1]+" %",'data-gonode="3.3.7"',"Set on 3.3.7","The point a crop keeps in view (One at a time); set on the picture, in Places › 3.3.4 Media › Gallery."):"")+
    '<div class="note">Used in '+us.length+(us.length===1?" place":" places")+(us.length?":":".")+'</div>'+us.map(function(u){var w=mediaUseWhere(u.path),n=edNode(w[1]);return refRow(w[0],null,'data-gonode="'+esc(w[1])+'"',"Go to "+(n?n.id+" "+n.title:w[1]),"Opens the Editor where this use names the record.")}).join("")}
/* a record's format in words (a video's seconds, size, loop; layers' depths; a sheet's frames) */
function mediaFormatWords(f){return[f.codec==="h264-stacked-alpha"?"stacked-alpha MP4":f.codec||"",f.w&&f.h?f.w+"×"+f.h:"",f.s?f.s+" s":"",f.loop==="pingpong"?"ping-pong":f.loop||"",
  f.cm?f.cm.length+" layers at "+f.cm.join(", ")+" cm":"",f.frames?f.frames+" frames at "+f.fps+" fps":"",f.clip?"its clip "+f.clip:""].filter(Boolean).join(", ")}
function mediaAllFoldout(){var R=mediaReady();return fo("ml:all",'All media <span class="sub">· '+D.media.length+' records, '+R.ok+' of '+R.n+' approved</span>',null,function(){
  return'<div class="note'+(R.problems.length?" warn":"")+'" data-mlready="1">'+esc(R.text)+'</div>'+note("Every file the wall uses, one record each: where it comes from, its licence, its AI record, its evidence, its review state and its pack. A record is edited here, its one home; every use names it by media:&lt;id&gt;.")+
    Object.keys(MEDIA_KINDS).map(function(k){var rs=D.media.filter(function(r){return r.kind===k});if(!rs.length)return"";
      return'<div class="ml-kind">'+esc(MEDIA_KINDS[k])+' · '+rs.length+'</div>'+rs.map(function(r){var au=mediaAudits(r),us=mediaUsedBy(r.id).length;
        return fo("ml:r:"+r.id,esc(r.name)+' <span class="sub">· '+esc(mediaWord(MEDIA_REVIEW,r.review))+' · used in '+us+(au.length?' · ⚠ '+au.length:'')+'</span>',null,function(){return mediaRecRows(r)},3)}).join("")}).join("")},2)}
function mediaPacksFoldout(){var t=mediaPacks(),tot=0;Object.keys(t).forEach(function(k){tot+=t[k].size});return fo("ml:packs",'Packs <span class="sub">· the pack meter: '+mediaMB(tot)+' in all</span>',null,function(){
  var ov=packOver();return note("Each pack's size: the sum of its records (each record's pack tier, on 5.1). Essential comes with the app, Full is the visit pack, Showcase streams. Their budgets and the Wi-Fi rule: App › 1.5 › Packs and downloads.")+(ov.length?note("Over budget: "+ov.map(function(o){return mediaWord(MEDIA_TIERS,o[0])+" "+mediaMB(o[1])+" of "+mediaMB(o[2])}).join(" · ")+" (a warning, never a block)","warn"):"")+
    Object.keys(t).map(function(k){var pc=tot?Math.round(t[k].size/tot*100):0;return row(mediaWord(MEDIA_TIERS,k),'<span class="ml-meter" data-mlpack="'+k+'" role="meter" aria-valuemin="0" aria-valuemax="100" aria-valuenow="'+pc+'"><i style="width:'+pc+'%"></i></span> <span class="ro">'+mediaMB(t[k].size)+' · '+t[k].n+(t[k].n===1?" record":" records")+'</span>',"Its records' sizes summed: what the visitor downloads for this pack.")}).join("")},2)}
on("edCard.html",function(h,part){return part==="library"?mediaAllFoldout()+mediaPacksFoldout()+h:h});
/* How we know's words: the record's own word box */
ed.addEventListener("input",function(e){var t=e.target.closest&&e.target.closest("[data-mlcap]");if(!t)return;var r=D.media[+t.dataset.mlcap];if(r){kWordSet(r.caption,kWordsLang(),t.value);renderPhone(true)}},true);
ed.addEventListener("input",function(e){var t=e.target.closest&&e.target.closest("[data-mlalt]");if(!t)return;var r=D.media[+t.dataset.mlalt];if(r){kWordSet(r.alt,kWordsLang(),t.value);renderPhone(true)}},true);
ed.addEventListener("input",function(e){var t=e.target.closest&&e.target.closest("[data-mlcredit]");if(!t)return;var r=D.media[+t.dataset.mlcredit];if(r){kWordSet(r.credit,kWordsLang(),t.value);renderPhone(true)}},true);
ed.addEventListener("input",function(e){var t=e.target.closest&&e.target.closest("[data-mlhow]");if(!t)return;var r=D.media[+t.dataset.mlhow];if(r){kWordSet(r.evidence.how,kWordsLang(),t.value);renderPhone(true)}},true);
/* each row's demo: the phone where the record shows (its first use), its label ringed */
function mediaShowUse(r){var u=r&&mediaUsedBy(r.id)[0],m=u&&/^D\.poi\.card\.(\d+)/.exec(u.path),b=m&&D.poi.card[+m[1]];
  if(!b){goScreen("main",{stop:"closed"});renderPhone(false);return}goScreen("main",{stop:"full"});renderPhone(false);var e=scr.querySelector('[data-ref="b:'+b.id+'"]');if(e)e.scrollIntoView({block:"center"})}
rowDemos(function(key){var m=/^D\.media\.(\d+)\./.exec(key);if(!m)return;var r=D.media[+m[1]];if(!r)return;
  return{wait:0,act:function(){mediaShowUse(r)},ring:'.ts-recon[data-howknow="'+r.id+'"]|[data-media="'+r.id+'"]|.scr'}});
/* the self-test's signature: the records' audits, the Ready line, the meter, each record's label, still, words, how sure (How we know) and focus */
on("modelSig.sig",function(h){return sigWant(/D\.media/)?h+"#media:"+JSON.stringify([mediaReady().text,mediaPacks(),D.media.map(function(r){return[r.id,mediaLabel(r),r.still,L(r.evidence.how),r.evidence.sure,r.focus,L(r.caption||{})]})]):h});
/* the self-test's signature: the label in each form and How we know, before and after How sure are we (their words, the component's option) */
on("modelSig.before",function(cx){if(!sigWant(/howknow|recon_|D\.app\.components\.recon|D\.media/))return;var k=[ui.howKnow,ui.howSure];
  try{cx.hk=compHtml("recon",{id:"paco_before_1755"})+compHtml("recon",{id:"azulejo_arch",ai:true,compact:true});ui.howKnow="paco_before_1755";ui.howSure=false;cx.hk+=howKnowHtml();ui.howSure=true;cx.hk+=howKnowHtml();ui.howKnow="voice_azure_sonia_raquel";cx.hk+=howKnowHtml()}
  finally{ui.howKnow=k[0];ui.howSure=k[1]}});
on("modelSig.sig",function(s,cx){return s+(cx.hk||"")});
/* ----- Ready for visitors: alt text and captions (Languages & Terms › 8.1, M2 2026-12-01): every record a visitor sees has its alt text,
   every one a visitor hears its caption, in each language; a passive count per language, ⚠ when short, Go to the first one missing
   (its record in 5.1). Unity: AccessibilityReadyRule (plain C#) over the MediaDocument; the alt text a VisualElement's tooltip / the
   platform's accessibility label ----- */
var MEDIA_ALT_KINDS=["picture","panorama","model"],MEDIA_CAP_KINDS=["video","sound"];
/* each record of these kinds holds its word (empty until written), so its box and the count read one field */
D.media.forEach(function(r){if(MEDIA_ALT_KINDS.indexOf(r.kind)>=0&&!r.alt)r.alt=T("","");if(MEDIA_CAP_KINDS.indexOf(r.kind)>=0&&!r.caption)r.caption=T("","")});
// The records a visitor meets (used somewhere) of these kinds
function mediaA11ySet(kinds){return D.media.filter(function(r){return kinds.indexOf(r.kind)>=0&&mediaUsedBy(r.id).length>0})}
// Per language: how many of the set have the word field filled, and the first one missing
function mediaA11yCount(kinds,field){var set=mediaA11ySet(kinds);return langCodes().map(function(l){var miss=set.filter(function(r){return!(r[field]&&wordFor(r[field],l))});return{lang:l,n:set.length-miss.length,of:set.length,first:miss[0]||null}})}
function mediaA11yLine(kinds,field,what){return mediaA11yCount(kinds,field).map(function(c){return c.lang.toUpperCase()+" "+c.n+" of "+c.of}).join(" · ")+" "+what}
function mediaA11yRow(){var a=mediaA11yCount(MEDIA_ALT_KINDS,"alt"),c=mediaA11yCount(MEDIA_CAP_KINDS,"caption"),lg=kWordsLang(),fa=a.filter(function(x){return x.lang===lg})[0],fc=c.filter(function(x){return x.lang===lg})[0],
    short=a.concat(c).some(function(x){return x.n<x.of}),go=function(x,w){return x&&x.first?' <button class="ubtn sm" type="button" data-a11ygo="'+esc(x.first.id)+'">Go to the first '+w+' missing ›</button>':""};
  return row("Ready for visitors: alt text and captions",'<span class="ro" data-a11y="1">'+(short?"⚠ ":"")+esc(mediaA11yLine(MEDIA_ALT_KINDS,"alt","pictures with alt text")+"; "+mediaA11yLine(MEDIA_CAP_KINDS,"caption","sounds and videos with a caption"))+'</span>'+go(fa,"alt text")+go(fc,"caption"),
    "Passive: every picture, 360 and 3D a visitor meets needs its alt text, every sound and video its caption, in each language (Library › 5.1 › each record). A warning, never a block; the store's review lists them again before publishing.")}
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-a11ygo]");if(!t)return;e.stopPropagation();e.preventDefault();var id=t.dataset.a11ygo;
  ui.op["ml:all"]=true;ui.op["ml:r:"+id]=true;edGoNode("5.1|ml:r:"+id)},true);
