/* The voice service's Editor rows (Guide › 1 · The mascot › Voice, and Ask the mascot › Outputs): the device voice per language,
   Speaking now, the answers' voice and its model, the Coverage (each set's lines, the missing ones with their owner, the composed
   lines with how each speaks). The service is services/voice.js; P2.3 gathers the rest of the voice's rows here (the Guide tab ›
   Voice and guide). */
/* the device voice for the language (D.guide.voice.device), in Guide › 1 · The mascot › Voice */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;var vs=voicesFor(P.lang),key="D.guide.voice.device."+P.lang;
  addRows(d,"s7voice",row("Voice in this browser",psel(key,[["","Best available"]].concat(vs.map(function(v){return[v.name,v.name+(v.localService?"":" · online")]}))),
    "The prototype speaks with this browser's voices (in Edge, the Natural voices are online and sound best). The app speaks with recorded files or the phone's voice. "+(vs.length?vs.length+" voice(s) for this language here.":"No voice for this language in this browser: captions only.")));
  return d.innerHTML});
rowDemos({"mp:saynow":{tour:"g1",ring:".gdock|.gcap"},"D.guide.voice.device.en":{tour:"g1",ring:".gbubble|.gdock"},"D.guide.voice.device.pt":{tour:"g1",ring:".gbubble|.gdock"}});
/* Speaking now, under Voice: the source of the line being said and why, as it starts */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  addRows(d,"s7voice",row("Speaking now",'<span class="uses saynow">'+esc(voiceNowText())+'</span>'+mpPlay("saynow"),"The voice of the line being said, as it starts: Recorded (the set's file), Live (the voice's live provider, with its key on this page; never in the published Lab) or the phone's voice, and why when one stands in for another. A line tries them in that order; an answer tries the live voice first; the phone's voice, when it is the voice chosen, speaks everything."),"Speed");
  return d.innerHTML});
function voiceNowShow(){var e=ed.querySelector(".saynow");if(e)e.textContent=voiceNowText()}
on("voiceNow",voiceNowShow);on("sayDevice.started",voiceNowShow);

/* ----- Ask the mascot › Outputs: the answers' live voice (D.guide.voice.live) ----- */
function lvStatusText(){var k=voiceKeys(),l=LV.last,live=voicePlan("answer").order.filter(function(s){return s.src==="live"})[0];
  var s="Keys on this page: Azure "+(k.azure?"✓":"none")+", ElevenLabs "+(k.eleven?"✓":"none")+"."+(live?live.ok?" The live voice now: "+LIVE_NAME[live.provider]+", "+live.voice+".":" No live voice now: "+live.why+"; the answers use the phone's voice, and so do the lines the recorded set lacks.":"");
  if(l){var w=l.answer===false?" Last line: ":" Last answer: ";s+=l.err?w+(LIVE_NAME[l.provider]||"the live voice")+" failed ("+l.err+"); the next voice read it.":w+LIVE_NAME[l.provider]+", "+(l.kept?"said again from the kept audio":l.ms+" ms to the audio")+", "+l.shapes+" mouth shapes from "+l.from+"."}
  return s}
on("lvStatus",function(){var e=ed.querySelector(".lvstat");if(e)e.textContent=lvStatusText()});
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  var lab=Array.from(d.querySelectorAll('[data-fo="s7agent"] .row > label')).filter(function(l){return l.firstChild&&l.firstChild.textContent==="Spoken answer"})[0],live=voicePlan("answer").order.filter(function(s){return s.src==="live"})[0]||{};
  if(lab)lab.parentNode.insertAdjacentHTML("afterend",row("Voice of the answers",pseg("D.guide.voice.live.provider",["set","azure","eleven","device"],["The voice's own","Azure (live)","ElevenLabs (live)","Device voice"])+'<div class="uses lvstat">'+esc(lvStatusText())+'</div>',
      "The voice's own (the default): the live voice of The voice's set, in its voices (an Azure set: Azure with its voices; Edge: Azure, the same voices; ElevenLabs: its voice ids; Gemini: Azure's Ryan and Duarte). Azure or ElevenLabs (live): that provider whatever the set. Device voice: no live voice. The live voice speaks the answers first and the lines the set lacks (A line with no recording = The voice); it needs a key on this page (this computer's .secrets/keys.env through keys_local.py). The published Lab and the phone builds hold no key: there the phone's voice speaks, labelled, until the token Worker (after the merge). Speaking now says which voice speaks and why.",true)+
    (live.provider==="eleven"?row("ElevenLabs model",pseg("D.guide.voice.live.model",["eleven_flash_v2_5","eleven_multilingual_v2"],["Flash v2.5 (fastest)","Multilingual v2 (richest)"]),"Flash: about 75 ms to the first audio and half the credits; Multilingual v2: the richest voice, slower. Both speak European Portuguese with a pt-PT voice.",true):""));
  return d.innerHTML});
/* each row's demo: a question answered aloud in the conversation (Speaking now says by which voice) */
rowDemos({"D.guide.voice.live.provider":{tour:true,dock:"full",act:function(){ask(L(D.tour.guideAsks[1]))},ringAfter:1400,ring:".gd-thread"},"D.guide.voice.live.model":{tour:true,dock:"full",act:function(){ask(L(D.tour.guideAsks[1]))},ringAfter:1400,ring:".gd-thread"}});

/* ----- Coverage, under The voice: "513 of 513 lines recorded in Ryan · Duarte (Azure)", the missing lines (where, owner, language,
   words) and the composed lines that are live by nature, with how each speaks ----- */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;if(!innerOf(d,"s7voice"))return d.innerHTML;var c=voiceCoverage(""),nr=D.guide.voice.noRec==="silent"?"would be silent (words only)":"would use the live voice, else the phone's";
  var list=c.miss.length?kFold("vsmiss",c.miss.length+' line'+(c.miss.length===1?"":"s")+' '+nr,'<ul>'+c.miss.map(function(x){return'<li><b>'+esc(x.where)+'</b> · '+x.lang.toUpperCase()+' · '+esc(x.owner)+' · “'+esc(x.text)+'”</li>'}).join("")+'</ul>'):'<div class="uses">Every line has its recording.</div>';
  var live='<div class="uses vslive">Live, never recorded (made as the visitor plays or asks; the live voice, else the phone\'s, labelled): '+esc(c.composed.map(function(x){return x.where+" ("+x.owner+")"}).join("; "))+'.</div>';
  addRows(d,"s7voice",row("Coverage",'<span class="uses vscov">'+(c.set?c.have+" of "+c.all+" lines recorded in "+esc(voiceSetName(c.set)):"No recorded voice: every line "+nr)+'</span>'+list+live+
    '<span class="atin"><button class="atplay" type="button" data-vsdemo="1" title="Say a line with no recording" aria-label="Say a line with no recording on the phone">&#9656;</button></span>',
    "Every line the guide can say for this wall's points, both languages, every audience, each added by the part that says it (services/voice-coverage.js): the tours, their after-words, Tell me more, the recaps, the first introduction, the nudges, the games and their counts, the spoken tips, the tour's end, asking during a game. A line not recorded (a new or edited one) follows A line with no recording; render it with voicebench (node export_script.js, then render.py: only what is missing). A set is offered to visitors only at 100 % in every language. Live lines (the answers, a year's distance, the points in view) can never be recorded."),"Speaking now");
  return d.innerHTML});
ed.addEventListener("click",function(e){var t=e.target.closest("[data-vsdemo]");if(!t)return;e.stopPropagation();showRowDemo("D.guide.voice.noRec")},true);
/* the App's Settings (what the visitor may change) and the voice's keys are behaviour for the self-test: their rows change the phone
   through Settings › The guide, its own demo */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.app\\.settings\\.|"));
