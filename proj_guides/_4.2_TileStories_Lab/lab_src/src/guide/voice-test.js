/* The blind Voice test: the voice sets side by side, stars, saved. */
LAB.vt={line:"",order:[],ratings:{},saved:false,results:null,note:""};
COMP.s7vtest=["Guide","Voice test"];FOCUS.s7vtest=["card",".gblock","full"];
/* ----- the lines of this point, for the coverage and the test ----- */
function guideLines(lang){var keepL=P.lang,keepA=P.profile.audience,out=[],seen={};P.lang=lang;
  var add=function(id,label,t){t=String(t||"").trim();if(!t||seen[t])return;seen[t]=1;out.push({id:id,label:label,text:t})};
  PROFILE_AUDIENCES.forEach(function(a){P.profile.audience=a;ovMap();(ui.fullSteps||D.tour.guideSteps).forEach(function(st,j){add(st.id,"Step "+(j+1)+(a!=="explorer"?" · "+AUDN[a]:""),stepText(st));if(st.after)add(st.id+"a","Step "+(j+1)+" · after",L(st.after))})});
  P.profile.audience=keepA;["guide_intro","guide_moving_on","guide_nudge_flip_1","guide_nudge_flip_2","guide_try_moveon","guide_after_flip","guide_after_answer"].forEach(function(k){add(k,k.replace("guide_","").replace(/_/g," "),k==="guide_intro"?introLine(P.lang,pointName()||"The Ribeira Palace"):TXT(k))});
  P.lang=keepL;ovMap();return out}
/* ----- the blind test: a line, the voices in a shuffled order as A, B, C…, a score each, then the names and everyone's means ----- */
var vtDB=null,vtUser=null;(window.claude&&window.claude.use?Promise.all([window.claude.use("db"),window.claude.use("user")]):Promise.resolve([null,null])).then(function(r){vtDB=r[0];vtUser=r[1]}).catch(function(){});
function vtSets(line){return voiceSets().filter(function(s){return!!recFile(line,s)})}
function vtStart(){var line=LAB.vt.line||"",sets=vtSets(line);LAB.vt.order=sets.map(function(s){return s.id}).sort(function(){return Math.random()-.5});LAB.vt.ratings={};LAB.vt.saved=false;LAB.vt.note="";renderEditor()}
function vtPlay(i){var id=LAB.vt.order[i],s=voiceSets().filter(function(x){return x.id===id})[0],r=s&&recFile(LAB.vt.line,s);if(!r)return;if(G.vtA)G.vtA.pause();G.vtA=new Audio(r.url);G.vtA.play().catch(function(){})}
function vtSave(){var lang=P.lang,line=LAB.vt.line,out={};LAB.vt.order.forEach(function(id){var x=LAB.vt.ratings[id];if(x)out[lang+"|"+fnvKey(line)+"|"+id]={nat:x.nat||0,acc:x.acc||0,best:LAB.vt.best===id}});
  LAB.vt.saved=true;var done=function(n){LAB.vt.note=n;vtLoad()};
  if(!vtDB||!vtUser){try{var k="tsVoiceRatings",all=JSON.parse(localStorage.getItem(k)||"{}");Object.assign(all,out);localStorage.setItem(k,JSON.stringify(all))}catch(e){}done("Saved in this browser only (the shared results need the published Lab).");return}
  vtUser.id().then(function(uid){if(!uid){done("Sign in to save to the shared results.");return}var ref=vtDB.doc("voicerate/"+uid);return ref.get().then(function(sn){var cur=sn.exists?(sn.data().ratings||{}):{},m=Object.assign({},cur,out);return ref.set({ratings:m,at:new Date().toISOString()})}).then(function(){done("Saved to the shared results.")})}).catch(function(e){done("Could not save ("+(e&&e.code||"error")+").")})}
function vtLoad(){var sum={},add=function(rs){Object.keys(rs||{}).forEach(function(k){var p=k.split("|"),id=p[2],x=rs[k];var s=sum[id]=sum[id]||{nat:0,acc:0,n:0,na:0,best:0};if(x.nat){s.nat+=x.nat;s.n++}if(x.acc){s.acc+=x.acc;s.na++}if(x.best)s.best++})},fin=function(){LAB.vt.results=sum;renderEditor()};
  if(vtDB){vtDB.collection("voicerate").get().then(function(q){q.docs.forEach(function(d){add(d.data().ratings)});fin()}).catch(function(){fin()})}else{try{add(JSON.parse(localStorage.getItem("tsVoiceRatings")||"{}"))}catch(e){}fin()}}
function stars(id,k,v){var h="";for(var i=1;i<=5;i++)h+='<button type="button" class="vstar'+(i<=v?" on":"")+'" data-vtr="'+id+'|'+k+'|'+i+'" aria-label="'+i+'">★</button>';return'<span class="vstars">'+h+'</span>'}

/* Editor: Narration gets the recorded voice and its coverage; Guide tab gets Voice test */
/* The voice (Guide › 1 · The mascot › Voice): each set named by its voices with its coverage and whether visitors are offered it
   (services/voice-coverage.js), Ryan · Duarte (Azure) the default by its id (VOICE_DEFAULT), and the phone's voice for everything */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;var sets=voiceSets(),lines=guideLines(P.lang);
  addRows(d,"s7voice",row("The voice",sets.length?psel("D.guide.voice.set",sets.map(function(s){return[s.id,voiceSetName(s)+(s.id===VOICE_DEFAULT?" · the default":"")+" · "+voiceOfferWords(s.id)+(s.timings==="estimated"?", word times estimated":"")]}).concat([["device","The phone's voice (every line and answer)"]])):'<span class="uses">None rendered yet</span>',
    "The mascot's recorded voice: a set rendered at authoring time by voicebench (one provider's voice for each language, each word timed, the mouth's curves), as the app plays it. Ryan · Duarte (Azure) by default, by its name: the voice the Ribeira Palace's tour is told in. Coverage (below) says how many of the guide's lines it has; a line it lacks follows A line with no recording. A set is offered to visitors (Settings › The guide) only when it covers every line in every language; ElevenLabs and Gemini stay developer-only. The phone's voice: no recordings, the phone speaks every line and every answer. Unity: GuideConfig.voice.set, the VoiceSet asset of clips and word times."));
  var vt=d.querySelector('[data-fo="s7voice"]');if(!vt)return d.innerHTML;
  var line=LAB.vt.line||"",opts=lines.filter(function(l){return vtSets(l.text).length>=2}),body;
  if(sets.length<2)body='<div class="note">Render at least two voice sets (two providers or two voices) to compare them here.</div>';
  else{body=row("Line",kSelectTag('data-vtline="1"')+'<option value="">(pick a line)</option>'+opts.map(function(l){return'<option'+(l.text===line?" selected":"")+' value="'+esc(l.text)+'">'+esc(l.label+" · "+l.text.slice(0,48))+'</option>'}).join("")+'</select>',"A line rendered by two or more voices, in the language on the phone.")+
      (line?'<div class="btnrow"><button class="ubtn sm" type="button" data-vtstart="1">'+(LAB.vt.order.length?"New round":"Start")+'</button></div>':"");
    if(line&&LAB.vt.order.length){body+='<table class="tbl vtt"><thead><tr><th>Voice</th><th></th><th>Natural</th>'+(P.lang==="pt"?'<th>pt-PT accent</th>':"")+'<th>Best</th></tr></thead><tbody>'+LAB.vt.order.map(function(id,i){var x=LAB.vt.ratings[id]||{},s=voiceSets().filter(function(z){return z.id===id})[0];
        return'<tr><td><b>'+String.fromCharCode(65+i)+'</b>'+(LAB.vt.saved&&s?' <span class="uses">'+esc(s.label)+'</span>':"")+'</td><td><button class="ubtn sm" type="button" data-vtplay="'+i+'">▶ Play</button></td><td>'+stars(id,"nat",x.nat||0)+'</td>'+(P.lang==="pt"?'<td>'+stars(id,"acc",x.acc||0)+'</td>':"")+'<td>'+kFieldBare('type="radio" name="vtbest" data-vtbest="'+id+'"'+(LAB.vt.best===id?" checked":""))+'</td></tr>'}).join("")+'</tbody></table>'+
        '<div class="btnrow"><button class="ubtn sm" type="button" data-vtsave="1">Save my scores and show the names</button></div>'+(LAB.vt.note?'<div class="note">'+esc(LAB.vt.note)+'</div>':"")}
    if(LAB.vt.results){var r=LAB.vt.results;body+='<table class="tbl"><thead><tr><th>Results (everyone)</th><th>Natural</th><th>Accent</th><th>Best</th><th>Scores</th></tr></thead><tbody>'+Object.keys(r).map(function(id){var s=voiceSets().filter(function(z){return z.id===id})[0],x=r[id];
        return'<tr><td>'+esc(s?s.label:id)+'</td><td>'+(x.n?(x.nat/x.n).toFixed(2):"-")+'</td><td>'+(x.na?(x.acc/x.na).toFixed(2):"-")+'</td><td>'+x.best+'</td><td>'+x.n+'</td></tr>'}).join("")+'</tbody></table>'}}
  vt.insertAdjacentHTML("afterend",comp("s7vtest","a blind test: the same line in each voice, unnamed, scored, then the names and everyone's means",body+'<div class="note">Share the Lab with native listeners (as Contributors) and they score here too; each listener’s scores are their own, everyone sees the means. Level the voices (−16 LUFS) when rendering.</div>'));
  return d.innerHTML});
ed.addEventListener("change",function(e){var t=e.target;if(!t.dataset)return;if(t.dataset.vtline){e.stopImmediatePropagation();LAB.vt.line=t.value;LAB.vt.order=[];LAB.vt.saved=false;renderEditor();return}
  if(t.dataset.vtbest){e.stopImmediatePropagation();LAB.vt.best=t.dataset.vtbest}},true);
ed.addEventListener("click",function(e){var t=e.target.closest("[data-vtstart],[data-vtplay],[data-vtr],[data-vtsave]");if(!t)return;e.stopPropagation();
  if(t.dataset.vtstart){vtStart();return}if(t.dataset.vtplay!=null){vtPlay(+t.dataset.vtplay);return}if(t.dataset.vtsave){vtSave();return}
  var q=t.dataset.vtr.split("|"),x=LAB.vt.ratings[q[0]]=LAB.vt.ratings[q[0]]||{};x[q[1]]=+q[2];renderEditor()},true);
/* the row's demo: a line in the chosen recorded set (Speaking now names it) */
rowDemos({"D.guide.voice.set":{tour:"g1",ring:".gbubble|.gdock"}});
