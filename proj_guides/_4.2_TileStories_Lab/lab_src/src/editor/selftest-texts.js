/* The self-test of the texts: each text field must reach the phone (selfTestWords; the page's own #selftest walks it in slices, selfTestWordsAsync). */
var TX_EXPECT={reading_minutes:1,guide_duration:1,term_crumb:1,test_tile_tag:1,test_tile_title:1,test_tile_line:1,test_demo_line:1,democard_title:1,democard_tag:1,pbar_label:1,pbar_focus:1,pbar_dev_phone:1,pbar_dev_tablet:1,pbar_camera:1,pbar_tip_camera:1,explore_open:1,term_eyebrow:1,close:1,visitor_settings:1,page_back:1,gallery_name:1,page_previous:1,page_next:1,locate_label:1,open_row_story:1,fun_fact_label:1,
 before_label:1,after_label:1,model_3d_hint:1,panorama_360_drag_hint:1,audio_play:1,test_demo_title:1,open_row_expand:1,guide_start:1,guide_block_title:1,guide_block_line:1};
var TX_DOM={show_on_wall_button:"shown on the sticky button",audio_pause:"after a tap on Play",term_read_more:"shown in the glossary popup",pbar_nocamera:"the bar without the camera",explore_wall:"Explore with the camera on"};
var STW_TABS=ED_TABS.map(function(t){return t.id});
/* the walk's passes (merge P3.5b4): every tab once per language, the scope bar on that language, since a word is one box in the bar's
   language (editor/kit.js kWords): each pass walks the boxes it draws, in their language; a field with no language (a term's words, a
   picture) and the Texts check's columns (every language side by side) are walked once, on the pass of their own language or the first */
function stwPasses(){var out=[],ls=langCodes();STW_TABS.forEach(function(t){ls.forEach(function(l,i){out.push({tab:t,lang:l,first:i===0})})});return out}
/* the walk's steps: its start, a pass's fields (the tab drawn on its language, the state it starts from), one field worked and judged, its end */
function stwStart(){emitLatestFirst("selfTestWords.before");ui.level=9;ui.op={};ui.single=false;LAB.ownAll=true;ui.txf="content";G.stwLang=P.profile.lang}
function stwEnd(){stHideEd(false);noDraw=false;LAB.ownAll=false;ui.txf="all";P.profile.lang=G.stwLang}
function stwTab(pass){var tab=pass.tab;ui.tab=tab;P.profile.lang=pass.lang;renderEditor();var base=stateJson();noDraw=true;
  var acts=[];function lg(s){return langCodes().indexOf(s)>=0?s:null}
  var add=function(a){if(a.lang?a.lang===pass.lang:pass.first)acts.push(a)};
  ed.querySelectorAll("[data-tx]").forEach(function(x){var p=x.dataset.tx.split("|");add({el:x,key:"tx:"+x.dataset.tx,tx:p[0],lang:p[1],v:"Zz"+p[0],kind:"input"})});
  ed.querySelectorAll("[data-loc]").forEach(function(x){var p=x.dataset.loc.split("|");add({el:x,key:"loc:"+x.dataset.loc,tx:p[0].indexOf("tx:")===0?p[0].slice(3):undefined,lang:lg(p[1]),aud:p[2]||null,v:"Zz",kind:"input"})});
  ed.querySelectorAll('[data-field^="demo:"],[data-field^="termpage:"]').forEach(function(x){var p=x.dataset.field.split("|");add({el:x,key:"demo:"+x.dataset.field,lang:lg(p[2]),v:p[3]==="lines"?"Zz1\nZz2\nZz3":"Zz",kind:"input"})});
  ed.querySelectorAll('[data-asset^="demo:"],[data-asset^="termpage:"]').forEach(function(x){if(x.getAttribute("aria-pressed")!=="true")add({el:x,key:"demo:"+x.dataset.asset,kind:"click"})});
  ed.querySelectorAll('[data-assets^="demo:"],[data-assets^="termpage:"]').forEach(function(x){add({el:x,key:"demo:"+x.dataset.assets,kind:"click"})});
  ed.querySelectorAll("[data-term]").forEach(function(x){add({el:x,key:"term:"+x.dataset.term,lang:lg(x.dataset.term.split("|")[2]),v:"Zz",kind:"input"})});
  stHideEd(true);return{tab:tab,lang:pass.lang,base:base,acts:acts,t0:performance.now()}}
/* each pass's cost in the walk's JSON (texts: tab/language -> its fields, seconds, the JS heap after it in MB) */
function stwStat(T){var m=performance.memory;(G.stwStats=G.stwStats||{})[T.tab+"/"+T.lang]={fields:T.acts.length,s:Math.round((performance.now()-T.t0)/100)/10,heapMB:m?Math.round(m.usedJSHeapSize/1048576):null}}
/* the phone before a field is worked: every field of a tab starts from the same state (its base, in the field's language), so its signature
   ({s, v}: the whole and its views, editor/selftest.js sigBoth) is drawn once per language and kept, after two fields in a row drew it the
   same (a tab whose signature ever differs draws it every time); after the field, sigChanged compares the views first */
function stwBefore(T){var l=langNow().lang,c=T.sig||(T.sig={}),x=c[l];if(T.noCache)return sigBoth();if(x&&x.n>=2)return x.b;var b=sigBoth(),s=b.s;
  if(!x)c[l]={s:s,b:b,n:1};else if(x.s===s)x.n++;else{T.noCache=true;G.stwNoCache=(G.stwNoCache||0)+1}return b}
/* a field of one language is worked with the phone in that language for the moment (withLang: nothing emitted, put back after); a
   content word's cell of one audience (the Texts check's row), with the phone on that audience too */
function stwAct(T,a,res){stateRestore(T.base);var ka=P.profile.audience;if(a.aud)P.profile.audience=a.aud;try{withLang(a.lang||null,function(){stwActIn(T,a,res)})}finally{P.profile.audience=ka}}
function stwActIn(T,a,res){var tab=T.tab,before=stwBefore(T),state=stateJson(),lab=a.key;
  try{if(a.kind==="click")a.el.click();else{a.el.value=a.v;a.el.dispatchEvent(new Event("input",{bubbles:true}))}}catch(err){res.push({tab:tab,key:a.key,v:a.v,label:lab,result:"ERROR "+err.message});return}
  var k=a.tx,soft=stwSoft(a,k),stateChanged=stateJson()!==state,changed=soft?sigViews()!==before.v:sigChanged(before),r;
  if(changed)r="changes the phone";else if(!stateChanged)r="NOT WIRED (state unchanged)";else r=soft||"NO EFFECT (state changes, phone does not)";
  res.push({tab:tab,key:a.key,v:a.v||"",label:lab,result:r})}
/* what a field that leaves the phone's views as they were is, when that is never a fault: a guide line (heard during the tour), a word
   shown only by a behaviour, a part the Lab does not draw, a term no card text links. Such a field is judged on the signature's four
   views alone (sigViews: "changes the phone" when they differ, else this): its whole signature (every extra screen, each one restyling
   the page) could only move it between two results that are both fine. Every other field (a word the card must show) keeps the whole
   signature, so a NO EFFECT is still found. This halves the texts' walk (the guide's and the Texts check's lines are mostly tour lines). The Phone preview's
   words (s0bar) in another language than English are Editor chrome: the preview speaks English only (round E1) */
function stwSoft(a,k){if(k&&TXOWN[k]==="s0bar"&&a.lang&&a.lang!==PV_LANG)return"Editor chrome (the Phone preview is English only)";
  if(k&&/^s7/.test(TXOWN[k])&&!TX_EXPECT[k])return"behaviour (shown during the tour)";if(k&&TX_DOM[k])return"behaviour ("+TX_DOM[k]+")";
  if(k&&!TX_EXPECT[k])return"elsewhere (its part is not drawn on the Lab's card)";if(/^loc:(gstep|gmore|gafter|gask|teq|quiz|guess|find):/.test(a.key))return"behaviour (shown during the tour)";
  if(/^(term:|loc:term:)/.test(a.key)&&!termUses(byId(D.wall.terms,a.key.replace(/^loc:/,"").split(":")[1].split("|")[0])||{words:""}).n)return"elsewhere (no card text links this term)";return""}
/* in one go (the Editor's Run the self-test, the checks' probes) */
function selfTestWords(){var res=[];stwStart();stwPasses().forEach(function(pass){var T=stwTab(pass);T.acts.forEach(function(a){stwAct(T,a,res)});noDraw=false});stwEnd();return res}
/* round 21 (21.8; the words walk ran past 40 min, 14 at round 17b, and slowed as it went). What builds up: each field drew the phone's
   signature twice, and each signature parses about 1.7 MB of HTML into detached elements (the card's screen made again by its
   cardScreen.html handlers for the card, the demo card and the other views: about 60 parses, some 95 % of a field's time); that DOM
   garbage piles up within one long task (the walk ran as one task of about 1,770 fields). Measured (every field walked, bad=0): one task
   with two signatures a field passed 10 min; one task with the signature before a field drawn once per tab and language (stwBefore):
   1.9 min; slices of 20 fields with two signatures: 3.5 min. Both are kept: stwBefore (every field of a tab starts from the same
   state; checked equal on two fields first) and, for the page's own self-test, slices of STW_SLICE fields, each its own task (a
   MessageChannel message: no timer, so the headless run's virtual time does not move and its DOM dump waits for the end), the same
   fields and the same judgement; its JSON says pending until the last slice; a tab with no field (Experiences) is passed over */
var STW_SLICE=20;
function selfTestWordsAsync(done){var res=[],ti=-1,T=null,i=0,mc=new MessageChannel(),passes;stwStart();passes=stwPasses();
  var go=function(){var n=0;while(true){while(!T||i>=T.acts.length){noDraw=false;if(T){stwStat(T);stHideEd(false)}ti++;if(ti>=passes.length){stwEnd();mc.port1.onmessage=null;done(res);return}T=stwTab(passes[ti]);i=0}
      var a=T.acts[i++];try{stwAct(T,a,res)}catch(err){res.push({tab:T.tab,key:a.key,v:a.v||"",label:a.key,result:stErr(err)})}if(++n>=STW_SLICE){stGc();mc.port2.postMessage(0);return}}};
  mc.port1.onmessage=function(){noDraw=true;go()};go()}
/* the page's own #selftest (core/boot.js) walks the texts after the controls, in slices; the Editor's button keeps the one go */
on("selfTest.res",function(a){return stWalks("words")&&!G.stwAsync?a.concat(selfTestWords()):a});
on("showSelfTest.after",function(res){var box=document.getElementById("selftest"),els=res.filter(function(r){return/^elsewhere/.test(r.result)}).length,
  cnt=function(re){var x=res.filter(function(r){return re.test(r.key)});return[x.length,x.filter(function(r){return r.result==="changes the phone"}).length]},tx=cnt(/^tx:/),lc=cnt(/^loc:/),dm=cnt(/^demo:/);
  box.insertAdjacentHTML("beforeend",'<p>Texts on their parts: <b>'+tx[1]+'</b> of '+tx[0]+' fields change the phone; the rest belong to parts the Lab does not draw (<b>'+els+'</b> elsewhere) or show during the tour. Content in the Texts check: <b>'+lc[1]+'</b> of '+lc[0]+'. Demo content and term pages: <b>'+dm[1]+'</b> of '+dm[0]+'.</p>');
  var j=JSON.parse(box.dataset.json||"{}");j.elsewhere=els;j.texts={fields:tx[0],ok:tx[1]};j.content={fields:lc[0],ok:lc[1]};j.demo={fields:dm[0],ok:dm[1]};j.textsBy=G.stwStats||{};if(G.stwPending)j.pending="the walk";box.dataset.json=JSON.stringify(j)});
