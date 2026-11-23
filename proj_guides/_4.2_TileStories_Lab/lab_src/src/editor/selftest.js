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
var BEHAVIOUR=/^@?(inter\.|m\.page|D\.card\.blockDefs\.[^.]+\.chrome|D\.card\.cardCfg\.(tapOutside|keepAudio|audioOverlap|peekNext|enabled)|D\.card\.fb\.|D\.card\.ctl\.jump\.|D\.card\.ctl\.bar\.hide|ui\.|test\.poi|focusOn|previewLang)/;
/* the phone's signature for the self-test: each feature's piece is made before the older ones (latest first) and appended after them */
function modelSig(){var cx={};emitLatestFirst("modelSig.before",cx);var keep=ui.view,out="";["main","demo","story","gallery"].forEach(function(v){viewAs(v);out+=(v==="main"?cardScreen()+navbar():v==="demo"?demoScreen():v==="story"?storyScreen():galleryScreen())+"#"});viewAs(keep);
  return pipe("modelSig.sig",out+JSON.stringify({loc:D.card.ctl.locate,sticky:D.card.ctl.sticky,bar:[D.card.ctl.bar.on,D.card.ctl.bar.pos],openAt:stopTop(D.card.cardCfg.openAt),half:D.card.cardCfg.halfMax,band:pv("D.card.cardCfg.topBand"),top:D.card.ctl.top,dark:P.dark,lang:langNow().lang,peek:D.card.cardCfg.peekNext,on:D.card.cardCfg.enabled}),cx)}
/* the page opened as the self-test (#selftest, #selftest=<tab>,<tab>), and the tabs it walks (null: all) */
function isSelfTest(){return location.hash==="#selftest"||location.hash.indexOf("#selftest=")===0}
function selfTestTabs(){var m=location.hash.match(/^#selftest=(.+)$/);return m?decodeURIComponent(m[1]).split(","):null}
var ST_TABS=ED_TABS.map(function(t){return t.id}),stWalk=null;
/* a tab the self-test walks this run (every tab when none was named) */
function stWalks(tab){return!stWalk||stWalk.indexOf(tab)>=0}
/* the walk, tab by tab: each tab drawn at level 9 once, its controls listed (every button, every select's options, each slider's ends),
   then each control worked from the tab's own starting state and the phone's signature compared (stControl). It runs in slices, like the
   texts' walk (editor/selftest-texts.js): ST_SLICE controls a task, then a MessageChannel message, so what each control leaves behind (the
   joiners' parsed documents, the signatures' strings) is freed between tasks; in one long task it was never freed, and a walk swelled one
   Edge renderer past 8 GB until the PC froze. done(res) gets every result */
var ST_SLICE=10;
function stTabStart(tab){ui.tab=tab;renderEditor();var base=stateJson();noDraw=true;
  var ctrls=[];ed.querySelectorAll("[data-set]").forEach(function(b){ctrls.push({el:b,kind:"set",key:b.dataset.set,v:b.dataset.v})});
  ed.querySelectorAll("select[data-sel]").forEach(function(x){Array.prototype.forEach.call(x.options,function(o){ctrls.push({el:x,kind:"sel",key:x.dataset.sel,v:o.value})})});
  ed.querySelectorAll('input[type=range][data-num]').forEach(function(r){ctrls.push({el:r,kind:"num",key:r.dataset.num,v:r.min});ctrls.push({el:r,kind:"num",key:r.dataset.num,v:r.max})});
  return{tab:tab,base:base,ctrls:ctrls}}
/* one control of a tab: worked from the tab's starting state, its result by what changed (the phone's signature, the state) */
function stControl(T,c,res,seen){var tab=T.tab,id=tab+"|"+c.key+"|"+c.v;if(seen[id])return;seen[id]=1;if(/^(ui\.|test\.on|@LAB\.test\.on)/.test(c.key))return;
  stateRestore(T.base);setCtx(c.el);if(c.kind!=="num"&&String(curOf(c.key))===String(c.v))return;var lab=labelOf(c.el),before=modelSig(),state=stateJson();
  try{if(c.kind==="set")c.el.click();else if(c.kind==="sel"){c.el.value=c.v;c.el.dispatchEvent(new Event("change",{bubbles:true}))}else{c.el.value=c.v;c.el.dispatchEvent(new Event("input",{bubbles:true}));c.el.dispatchEvent(new Event("change",{bubbles:true}))}}
  catch(err){res.push({tab:tab,key:c.key,v:c.v,label:lab,result:"ERROR "+err.message});return}
  var stateChanged=stateJson()!==state,after=modelSig();
  var offCard=/^@D\.card\.blockDefs\./.test(c.key)&&!D.poi.card.some(function(b){return b.kind===c.key.split(".")[3]});res.push({tab:tab,key:c.key,v:c.v,label:lab,result:after!==before?"changes the phone":!stateChanged?"NOT WIRED (state unchanged)":BEHAVIOUR.test(c.key)?"behaviour (no picture)":offCard?"behaviour (block not on this card)":"NO EFFECT (state changes, phone does not)"})}
function selfTest(tabs,done){var res=[],seen={},tl,ti=-1,T=null,i=0,mc=new MessageChannel();stWalk=tabs||null;tl=ST_TABS.filter(stWalks);
  ui.level=9;ui.op={};ui.single=false;
  /* each tab leaves the state as it found it: the next tab, and the texts' walk after the last, start from the same state */
  var go=function(){var n=0;while(true){while(!T||i>=T.ctrls.length){if(T){stateRestore(T.base);noDraw=false}ti++;if(ti>=tl.length){mc.port1.onmessage=null;done(pipe("selfTest.res",res));return}T=stTabStart(tl[ti]);i=0}
      noDraw=true;stControl(T,T.ctrls[i++],res,seen);if(++n>=ST_SLICE){mc.port2.postMessage(0);return}}};
  mc.port1.onmessage=go;go()}
function cssq(s){return String(s).replace(/"/g,'\\"')}
function labelOf(el){emit("labelOf.before",el);var r=el.closest(".row");return r?(r.querySelector("label")||{}).textContent||"":""}
function showSelfTest(res){var works={};res.forEach(function(r){if(r.result==="changes the phone")works[r.tab+"|"+r.key]=1});res.forEach(function(r){if(/NO EFFECT/.test(r.result)&&works[r.tab+"|"+r.key])r.result="same look as now (other values of this row change the phone)"});var bad=res.filter(function(r){return /NO EFFECT|NOT WIRED|ERROR|NO DEMO/.test(r.result)}),ok=res.filter(function(r){return r.result==="changes the phone"}).length,beh=res.filter(function(r){return/behaviour/.test(r.result)}).length;
  var box=document.getElementById("selftest");box.innerHTML='<h2>Self-test</h2><p><b>'+ok+'</b> option values change the phone · <b>'+beh+'</b> are behaviour (sound, taps, timing) · <b style="color:#C0392B">'+bad.length+'</b> do nothing or were not found.</p>'+
   (bad.length?'<table><tr><th>Tab</th><th>Row</th><th>Key</th><th>Value</th><th>Result</th></tr>'+bad.map(function(r){return'<tr><td>'+r.tab+'</td><td>'+esc(r.label)+'</td><td><code>'+esc(r.key)+'</code></td><td>'+esc(r.v)+'</td><td>'+r.result+'</td></tr>'}).join("")+'</table>':"<p>Every option shows on the phone.</p>");
  box.dataset.json=JSON.stringify({ok:ok,behaviour:beh,bad:bad});emit("showSelfTest.after",res)}
document.getElementById("runtest").addEventListener("click",function(){var b=this;b.disabled=true;b.textContent="Running…";setTimeout(function(){var snap=stateJson();selfTest(null,function(r){showSelfTest(r);b.disabled=false;b.textContent="Run the self-test again";
  stateRestore(snap);ui.tab="card";goScreen("main");renderAll(false)})},30)});
on("modelSig.before",function(cx){var keep=ui.view;viewAs("term");var x=termScreen()+"#"+demoCardScreen()+"#"+(LAB.previewBar?ptool():"");viewAs(keep);cx.term=x});on("modelSig.sig",function(s,cx){return s+cx.term});
/* ----- the self-test: what draws outside the card's HTML, and what is behaviour ----- */
/* the option the self-test is trying: extra views are drawn only for the options that can change them */
LAB._stKey=null;function sigWant(re){return LAB._stKey==null||re.test(LAB._stKey)}
on("labelOf.before",function(el){LAB._stKey=el&&el.dataset?(el.dataset.set||el.dataset.sel||el.dataset.num||null):null});
on("selfTestWords.before",function(){LAB._stKey=null});
/* the probe (#probe): the headless checks' handle on the page, the Lab's own root (window.LAB) with run, code run in the page's scope */
if(location.hash.indexOf("#probe")===0){LAB.run=function(src){return eval(src)};window.LAB=LAB}
