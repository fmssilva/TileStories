/* The self-test: every Editor control is worked and the phone's signature compared (selfTest, modelSig, BEHAVIOUR, showSelfTest); the #probe handle for the headless checks. */
/* the part a control edits = the foldout it sits in (fixes editing a second open motion / effect / interaction) */
function setCtx(el){var d=el.closest("details[data-fo]");while(d){var f=d.dataset.fo,k=f.split(":");
  if(k[0]==="mo"){ui.sel.motion=k[1];return}if(k[0]==="fx"){ui.sel.effect=k[1];return}if(k[0]==="in"){ui.sel.inter=k[1];return}if(k[0]==="bd"){ui.sel.blockDef=k[1];return}
  if(k[0]==="cb"){ui.sel.cblock=k[1];return}if(k[0]==="sr"){ui.sel.row=k[1];return}
  d=d.parentElement&&d.parentElement.closest("details[data-fo]")}}
["click","input","change"].forEach(function(t){ed.addEventListener(t,function(e){if(e.target.closest("[data-set],[data-num],[data-sel],[data-text]"))setCtx(e.target)},true)});
function curOf(key){var p=key.split("."),st=styleById(ui.sel.style),own=firstAnswer("curOf.answer",key);if(own!==undefined)return own;
  if(key[0]==="@")return pv(key.slice(1));
  if(p[0]==="motion")return(motionById(ui.sel.motion)||{})[p[1]];if(p[0]==="o")return st&&st.o[p[1]];if(p[0]==="fx")return(effectById(ui.sel.effect)||{o:{}}).o[p[1]];
  if(p[0]==="inter")return(interById(ui.sel.inter)||{o:{}}).o[p[1]];if(p[0]==="cb")return(byId(D.poi.card,ui.sel.cblock)||{})[p[1]];
  if(key==="style.uses")return st&&st.o.uses;if(p[0]==="style")return st&&st[p[1]];if(p[0]==="prow"){var lr=(patternById(p[1])||{rows:[]}).rows[+p[2]];return lr&&(lr.row?lr.kind:lr.style)}
  return{family:D.blocks.family,replay:D.blocks.replay,focusOn:LAB.focusOn,"test.poi":LAB.test.poi,"m.poi":ui.m&&ui.m.poi||"painting"}[key]}
/* ----- self-test: every Editor control must change what the phone shows ----- */
/* behaviour with no still picture: a tour's comfort (the phone's motion: dead zone, grace, tilt, phone-up) and the rest of the wall
   during a tour (both proved by world/tour-scenes.js), Roles (seen only with several phones, phone/shared-play.js) */
var BEHAVIOUR=/^@?(D\.app\.comfort\.|D\.app\.effectPolicy\.tour|D\.app\.shared\.roles|inter\.|m\.page|D\.card\.blockDefs\.[^.]+\.chrome|D\.app\.audio\.|D\.card\.cardCfg\.(tapOutside|keepAudio|peekNext|enabled)|D\.app\.cues\.|D\.card\.ctl\.jump\.|D\.card\.ctl\.bar\.hide|ui\.|test\.poi|focusOn|previewLang)/;
/* the phone's signature for the self-test: each feature's piece is made before the older ones (latest first) and appended after them */
function modelSig(){var cx={};emitLatestFirst("modelSig.before",cx);var out=sigViews();
  return pipe("modelSig.sig",out+JSON.stringify({loc:D.card.ctl.locate,sticky:D.card.ctl.sticky,bar:[D.card.ctl.bar.on,D.card.ctl.bar.pos],openAt:stopTop(D.card.cardCfg.openAt),half:D.card.cardCfg.halfMax,band:pv("D.card.cardCfg.topBand"),top:D.card.ctl.top,dark:themeMode(),lang:langNow().lang,peek:D.card.cardCfg.peekNext,on:D.card.cardCfg.enabled}),cx)}
/* the signature's four views (the card, the demo card, the story, the gallery): its cheap first part, drawn before the extras. A walk
   compares it first: when it differs the phone changed, and the extras (each a whole screen drawn after a change, every read of the
   computed style restyling the page) are not drawn (sigChanged) */
function sigViews(){var keep=ui.view,out="";["main","demo","story","gallery"].forEach(function(v){viewAs(v);out+=(v==="main"?cardScreen()+navbar():v==="demo"?demoScreen():v==="story"?storyScreen():galleryScreen())+"#"});viewAs(keep);return out}
// the phone changed since before ({s: its signature, v: its views}): the views first, the whole signature only when they are the same
function sigChanged(before){return sigViews()!==before.v||modelSig()!==before.s}
function sigBoth(){var s=modelSig();return{s:s,v:sigViews()}}
/* the page opened as the self-test (#selftest, #selftest=<tab>,<tab>), and the tabs it walks (null: all) */
function isSelfTest(){return location.hash==="#selftest"||location.hash.indexOf("#selftest=")===0}
function selfTestTabs(){var m=location.hash.match(/^#selftest=(.+)$/);return m?decodeURIComponent(m[1]).split(","):null}
var ST_TABS=ED_TABS.map(function(t){return t.id}),stWalk=null;
/* a tab the self-test walks this run (every tab when none was named) */
function stWalks(tab){return!stWalk||stWalk.indexOf(tab)>=0}
/* the walk, tab by tab: each tab drawn at level 9 once, its controls listed (every button, every select's options but a greyed one, each slider's ends),
   then each control worked from the tab's own starting state and the phone's signature compared (stControl). It runs in slices, like the
   texts' walk (editor/selftest-texts.js): ST_SLICE controls a task, then a MessageChannel message, so what each control leaves behind (the
   joiners' parsed documents, the signatures' strings) is freed between tasks; in one long task it was never freed, and a walk swelled one
   Edge renderer past 8 GB until the PC froze. done(res) gets every result */
var ST_SLICE=10;
function stTabStart(tab){ui.tab=tab;renderEditor();var base=stateJson();noDraw=true;
  var ctrls=[];ed.querySelectorAll("[data-set]").forEach(function(b){ctrls.push({el:b,kind:"set",key:b.dataset.set,v:b.dataset.v})});
  ed.querySelectorAll("select[data-sel]").forEach(function(x){Array.prototype.forEach.call(x.options,function(o){if(!o.disabled)ctrls.push({el:x,kind:"sel",key:x.dataset.sel,v:o.value})})});
  ed.querySelectorAll('input[type=range][data-num]').forEach(function(r){ctrls.push({el:r,kind:"num",key:r.dataset.num,v:r.min});ctrls.push({el:r,kind:"num",key:r.dataset.num,v:r.max})});
  var dom=ed.getElementsByTagName("*").length;stHideEd(true);return{tab:tab,base:base,ctrls:ctrls,t0:performance.now(),dom:dom}}
/* while a tab's controls (or texts) are worked, the Editor is out of the page's layout (display none): its thousands of rows at level 9
   no longer restyle at every read of the phone's computed style, nor hold their layout's memory; the controls stay in the page, worked
   as before. Back before the next tab is drawn, and at the end */
function stHideEd(on){ed.style.display=on?"none":""}
/* each tab's cost in the walk's JSON (tabs: its controls, the Editor's elements drawn at level 9, seconds, the JS heap after it in MB): what
   a walk spends where, read from one run */
function stTabStat(T){var m=performance.memory;(G.stStats=G.stStats||{})[T.tab]={controls:T.ctrls.length,dom:T.dom,s:Math.round((performance.now()-T.t0)/100)/10,heapMB:m?Math.round(m.usedJSHeapSize/1048576):null}}
/* the phone before a control is worked: every control of a tab starts from the tab's state, so the signature depends only on the part
   the control edits (ui.sel, set by setCtx), the language, and which extra views the option tried asks for (sigWant's answers for it:
   the regexes every signature asked so far, G.stWants, each tested on the option's key). It is drawn once per such context and kept after
   two controls drew it the same; a tab where it ever differs draws it every time. Most options ask for no extra view, so most controls
   reuse one signature: the walk draws about half as many (the texts' walk does the same, stwBefore) */
function stBefore(T){if(T.noCache)return sigBoth();var W=Object.keys(G.stWants||{}),bits=W.map(function(src){return G.stWants[src].test(LAB._stKey||"")?1:0}).join("");
  var k=JSON.stringify(ui.sel)+"|"+langNow().lang+"|"+(LAB._stKey==null?"all":W.length+":"+bits),c=T.sig||(T.sig={}),x=c[k];if(x&&x.n>=2)return x.b;var b=sigBoth();
  if(!x)c[k]={b:b,n:1};else if(x.b.s===b.s)x.n++;else{T.noCache=true;G.stNoCache=(G.stNoCache||0)+1}return b}
/* one control of a tab: worked from the tab's starting state, its result by what changed (the phone's signature, the state) */
function stControl(T,c,res,seen){var tab=T.tab,id=tab+"|"+c.key+"|"+c.v;if(seen[id])return;seen[id]=1;if(/^(ui\.|test\.on|@LAB\.test\.on)/.test(c.key))return;
  stateRestore(T.base);setCtx(c.el);if(c.kind!=="num"&&String(curOf(c.key))===String(c.v))return;var lab=labelOf(c.el),before=stBefore(T),state=stateJson();
  try{if(c.kind==="set")c.el.click();else if(c.kind==="sel"){c.el.value=c.v;c.el.dispatchEvent(new Event("change",{bubbles:true}))}else{c.el.value=c.v;c.el.dispatchEvent(new Event("input",{bubbles:true}));c.el.dispatchEvent(new Event("change",{bubbles:true}))}}
  catch(err){res.push({tab:tab,key:c.key,v:c.v,label:lab,result:"ERROR "+err.message});return}
  var stateChanged=stateJson()!==state,changed=sigChanged(before);
  var offCard=/^@D\.card\.blockDefs\./.test(c.key)&&!D.poi.card.some(function(b){return b.kind===c.key.split(".")[3]});res.push({tab:tab,key:c.key,v:c.v,label:lab,result:changed?"changes the phone":!stateChanged?"NOT WIRED (state unchanged)":BEHAVIOUR.test(c.key)?"behaviour (no picture)":offCard?"behaviour (block not on this card)":"NO EFFECT (state changes, phone does not)"})}
function selfTest(tabs,done){var res=[],seen={},tl,ti=-1,T=null,i=0,mc=new MessageChannel();stWalk=tabs||null;tl=ST_TABS.filter(stWalks);
  ui.level=9;ui.op={};ui.single=false;
  /* each tab leaves the state as it found it: the next tab, and the texts' walk after the last, start from the same state */
  var go=function(){var n=0;while(true){while(!T||i>=T.ctrls.length){if(T){stateRestore(T.base);noDraw=false;stTabStat(T);stHideEd(false)}ti++;if(ti>=tl.length){mc.port1.onmessage=null;done(pipe("selfTest.res",res));return}T=stTabStart(tl[ti]);i=0}
      noDraw=true;var c=T.ctrls[i++];try{stControl(T,c,res,seen)}catch(err){res.push({tab:T.tab,key:c.key,v:c.v,label:labelOf(c.el),result:stErr(err)})}if(++n>=ST_SLICE){stGc();mc.port2.postMessage(0);return}}};
  mc.port1.onmessage=go;go()}
/* between two slices, a full collection when the runner exposes gc() (tests/selftest_walk.js: --expose-gc): every signature parses whole
   screens into elements no one keeps, and the browser left them, and the memory they held, for later: the walk's one Edge renderer grew
   past its 1.5 GB budget while its JavaScript heap stayed near 100 MB. A page opened by hand has no gc(): nothing changes there */
function stGc(){if(typeof window.gc==="function")window.gc()}
/* a control that throws (in its click, its drawing or the signature) is one ERROR result with where it threw: the walk goes on, so a
   thrown control never leaves the walk pending until its runner's TIMEOUT */
function stErr(err){var at=String(err&&err.stack||"").split("\n").filter(function(l){return/^\s*at /.test(l)}).slice(0,3).map(function(l){return l.trim().replace(/^at /,"")}).join(" < ");return"ERROR "+(err&&err.message||err)+(at?" ("+at.slice(0,300)+")":"")}
function cssq(s){return String(s).replace(/"/g,'\\"')}
function labelOf(el){emit("labelOf.before",el);var r=el.closest(".row");return r?(r.querySelector("label")||{}).textContent||"":""}
/* a row the index marks effect: "unproven in the Lab" (its block builds the behaviour): a NO EFFECT on its exact key (or its * pattern) is
   listed apart, never a failure; the index's mark is the one list (round L2d) */
function stUnproven(key){var k=String(key||"").replace(/^@/,"");return(ED_INDEX.unproven||[]).some(function(p){return p===k||(p.indexOf("*")>=0&&new RegExp("^"+p.replace(/[.]/g,"\.").replace(/\*/g,"[^.]+")+"$").test(k))})}
function showSelfTest(res){var works={};res.forEach(function(r){if(/NO EFFECT/.test(r.result)&&stUnproven(r.key))r.result="unproven in the Lab (the index's effect mark: its block builds it)"});res.forEach(function(r){if(r.result==="changes the phone")works[r.tab+"|"+r.key]=1});res.forEach(function(r){if(/NO EFFECT/.test(r.result)&&works[r.tab+"|"+r.key])r.result="same look as now (other values of this row change the phone)"});var bad=res.filter(function(r){return /NO EFFECT|NOT WIRED|ERROR|NO DEMO/.test(r.result)}),ok=res.filter(function(r){return r.result==="changes the phone"}).length,beh=res.filter(function(r){return/behaviour/.test(r.result)}).length;
  var box=document.getElementById("selftest");box.innerHTML='<button type="button" class="lab-selftest__x" data-stclose="1" aria-label="Close the results">&#10005;</button><h2>Self-test</h2><p><b>'+ok+'</b> option values change the phone · <b>'+beh+'</b> are behaviour (sound, taps, timing) · <b style="color:#C0392B">'+bad.length+'</b> do nothing or were not found.</p>'+
   (bad.length?'<table><tr><th>Tab</th><th>Row</th><th>Key</th><th>Value</th><th>Result</th></tr>'+bad.map(function(r){return'<tr><td>'+r.tab+'</td><td>'+esc(r.label)+'</td><td><code>'+esc(r.key)+'</code></td><td>'+esc(r.v)+'</td><td>'+r.result+'</td></tr>'}).join("")+'</table>':"<p>Every option shows on the phone.</p>");
  box.dataset.json=JSON.stringify({ok:ok,behaviour:beh,bad:bad,tabs:G.stStats||{}});emit("showSelfTest.after",res)}
/* Run the self-test (App › 1.2.6 Lab tools, round L2) */
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-runtest]");if(!b)return;e.stopPropagation();b.disabled=true;b.textContent="Running…";setTimeout(function(){var snap=stateJson();selfTest(null,function(r){showSelfTest(r);b.disabled=false;b.textContent="Run the self-test again";
  stateRestore(snap);ui.tab="card";goScreen("main");renderAll(false)})},30)},true);
on("modelSig.before",function(cx){var keep=ui.view;viewAs("term");var x=termScreen()+"#"+demoCardScreen()+"#"+(LAB.previewBar?ptool():"");viewAs(keep);cx.term=x});on("modelSig.sig",function(s,cx){return s+cx.term});
/* ----- the self-test: what draws outside the card's HTML, and what is behaviour ----- */
/* the option the self-test is trying: extra views are drawn only for the options that can change them */
LAB._stKey=null;function sigWant(re){var w=G.stWants||(G.stWants={});if(!w[re.source])w[re.source]=re;return LAB._stKey==null||re.test(LAB._stKey)}
on("labelOf.before",function(el){LAB._stKey=el&&el.dataset?(el.dataset.set||el.dataset.sel||el.dataset.num||null):null});
on("selfTestWords.before",function(){LAB._stKey=null});
/* the probe (#probe): the headless checks' handle on the page, the Lab's own root (window.LAB) with run, code run in the page's scope */
if(location.hash.indexOf("#probe")===0){LAB.run=function(src){return eval(src)};window.LAB=LAB}

/* the results' close (the overlay; its JSON stays for the walk) */
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-stclose]");if(!b)return;var box=document.getElementById("selftest");if(box)box.innerHTML=""},true);
