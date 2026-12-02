/* The app: an opinion, and study mode's questionnaires (round The developer's notes, calls 225-226; the Feedback domain).
   - When: at the visit's end (App › 1.7 › Ask for an opinion: at a tour's or a route's end, the default; at a route's end only; never),
     once a visit: What next? gains a quiet row under the keepsakes, "How was your visit?" with five stars. No pop-up over the end: a
     star tapped opens the short sheet (the stars, a comment, Send · Not now). Not now or Send: it is not asked again this visit.
   - Study mode (Off by default): after Send, the SUS (ten statements, 1-5) then the UEQ-S (eight pairs, 7 points), each one screen,
     their words the standard's; their scores go with the events (answer: sus, ueq_p, ueq_h) and the raw answers to the study sheet.
   - Sent: the stars and the comment to the museum's email (Unity: Web3Forms), the scores as events (Unity Analytics; the sheet).
   Unity PROPOSED: OpinionAskRule (when, once a visit), OpinionSheetView, QuestionnaireView (SUS, UEQ-S from the fixed items). */
["fb_op_q","fb_op_comment","fb_op_send","fb_op_later","fb_op_thanks","fb_op_star","fb_sus_title","fb_sus_lo","fb_sus_hi","fb_ueq_title","fb_ueq_line","fb_study_next","fb_study_done"]
  .forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
ui.fbx.op=null;ui.fbx.routeEnd=false;
on("route.ended",function(why){if(why==="end")ui.fbx.routeEnd=true});
/* is the opinion asked at this end: the author's moment, a real end (not a paused tour), not asked yet this visit */
function fbOpDue(){var a=fbCfg().ask;if(a==="never"||P.fb.asked.opinion)return false;if(G.te&&G.te.mode==="paused")return false;return a==="route"?!!ui.fbx.routeEnd:true}
function fbStars(n,attr){var h="";for(var i=1;i<=FB_RULES.stars;i++)h+='<button type="button" class="fb-star'+(i<=n?" is-on":"")+'" '+attr+'="'+i+'" aria-pressed="'+(i<=n)+'" aria-label="'+esc(fmt(TXT("fb_op_star"),fmtNum(i)))+'">'+uiIcon("star",i<=n?"fill":"")+'</button>';return'<div class="fb-stars" role="group" aria-label="'+TXH("fb_op_q")+'">'+h+'</div>'}
/* What next?'s row: the question and the stars, under the keepsakes */
on("te.top",function(h){if(!fbOpDue())return h;return h+'<div class="fb-oprow" data-fboprow="1"><small class="'+compCls("type",["eyebrow"])+'">'+TXH("fb_op_q")+'</small>'+fbStars(0,"data-fbstar")+'</div>'});

/* ----- the sheet: stars and comment, then (study mode) SUS, then UEQ-S ----- */
function fbOpOpen(n){P.fb.asked.opinion=true;ui.fbx.op={step:"stars",stars:n||0,comment:"",sus:[],ueq:[],sent:false};fbOpDraw();emit("fb.opinion","open")}
function fbOpClose(){ui.fbx.op=null;var el=ph.querySelector(".fb-op");if(el)el.remove();if(typeof teDraw==="function")teDraw()}
function fbScale(name,n,cur,lo,hi){var b="";for(var i=1;i<=n;i++)b+='<button type="button" class="fb-pt'+(cur===i?" is-on":"")+'" data-fbscale="'+name+'|'+i+'" aria-pressed="'+(cur===i)+'" aria-label="'+esc(fmtNum(i))+'">'+esc(fmtNum(i))+'</button>';
  return'<div class="fb-scale"><small>'+esc(lo)+'</small><div class="fb-pts">'+b+'</div><small>'+esc(hi)+'</small></div>'}
function fbOpHtml(){var O=ui.fbx.op,b=function(k,w,kind){return compHtml("button",{label:TXT(w),kind:kind,size:"s",attrs:' data-fbop="'+k+'"'})};
  if(O.step==="stars")return fbStars(O.stars,"data-fbopstar")+'<label class="fb-lab"><small class="'+compCls("type",["eyebrow"])+'">'+TXH("fb_op_comment")+'</small><div class="fb-text fb-text--area" contenteditable="true" role="textbox" aria-multiline="true" data-visitor data-fbopc="1">'+esc(O.comment)+'</div></label>'+
    (O.sent?'<p class="fb-status '+compCls("type",["caption"])+'" role="status">'+TXH("fb_op_thanks")+'</p>':'<div class="fb-acts">'+b("send","fb_op_send","main")+b("later","fb_op_later","soft")+'</div>');
  if(O.step==="sus")return'<ol class="fb-q">'+FB_SUS.map(function(q,i){return'<li><p>'+esc(L(q))+'</p>'+fbScale("sus:"+i,5,O.sus[i],TXT("fb_sus_lo"),TXT("fb_sus_hi"))+'</li>'}).join("")+'</ol><div class="fb-acts">'+b("next","fb_study_next","main")+'</div>';
  return'<p class="fb-qline">'+TXH("fb_ueq_line")+'</p><ol class="fb-q">'+FB_UEQS.map(function(q,i){return'<li>'+fbScale("ueq:"+i,7,O.ueq[i],L(q[0]),L(q[1]))+'</li>'}).join("")+'</ol><div class="fb-acts">'+b("done","fb_study_done","main")+'</div>'}
function fbOpDraw(){var O=ui.fbx.op,el=ph.querySelector(".fb-op");if(!O){if(el)el.remove();return}var keep=el&&el.querySelector(".ts-panel__body,.fb-q");var top=keep?keep.scrollTop:0;if(el)el.remove();
  var w=document.createElement("div"),title=O.step==="stars"?"fb_op_q":O.step==="sus"?"fb_sus_title":"fb_ueq_title";
  w.innerHTML=compHtml("panel",{kind:"solid",hook:"fb-op fb-op--"+O.step,attrs:' role="dialog" aria-label="'+TXH(title)+'" data-fbopstep="'+O.step+'"',title:TXT(title),html:fbOpHtml()});ph.appendChild(w.firstChild);
  var q=ph.querySelector(".fb-op .fb-q");if(q)q.scrollTop=top}
/* the steps' sends: the stars and comment (the email), each questionnaire's score (an event) and its raw answers (the study sheet) */
function fbOpSend(){var O=ui.fbx.op;if(!O||!O.stars)return null;var r=fbSend("opinion",fbCfg().endpoint,{subject:"TileStories · the visit's opinion · "+O.stars+"/5",body:"Stars: "+O.stars+"/5\nComment: "+(O.comment||"(none)")+"\nLanguage: "+langNow().lang+" · App: "+FB_RULES.app,stars:O.stars,comment:O.comment});
  fbLog("answer","stars",String(O.stars));if(fbStudyOn()&&(fbIs("sus")||fbIs("ueqs"))){O.step=fbIs("sus")?"sus":"ueqs";fbOpDraw();return r}O.sent=true;fbOpDraw();setTimeout(function(){if(ui.fbx.op&&ui.fbx.op.sent)fbOpClose()},themeMs("--ts-duration-slower")*3||2400);return r}
function fbStudyNext(){var O=ui.fbx.op;if(O.step==="sus"){var s=susScore(O.sus);if(s==null)return false;fbLog("answer","sus",String(s));O.susScore=s;if(fbIs("ueqs")){O.step="ueqs";fbOpDraw();return true}return fbStudyEnd()}
  var u=ueqsScore(O.ueq);if(!u)return false;O.ueqScore=u;fbLog("answer","ueq_p",String(u.pragmatic));fbLog("answer","ueq_h",String(u.hedonic));return fbStudyEnd()}
function fbStudyEnd(){var O=ui.fbx.op;fbSend("study","the study sheet (Apps Script)",{id:P.fb.id||"(no consent: answers only)",sus:O.sus.slice(),ueq:O.ueq.slice(),susScore:O.susScore,ueqScore:O.ueqScore});O.step="stars";O.sent=true;fbOpDraw();
  setTimeout(function(){if(ui.fbx.op&&ui.fbx.op.sent)fbOpClose()},themeMs("--ts-duration-slower")*3||2400);return true}
ph.addEventListener("input",function(e){var t=e.target;if(t.dataset&&t.dataset.fbopc&&ui.fbx.op)ui.fbx.op.comment=t.textContent},true);
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-fbstar],[data-fbopstar],[data-fbop],[data-fbscale]");if(!t)return;e.preventDefault();e.stopPropagation();var d=t.dataset;feedback("tap");
  if(d.fbstar){fbOpOpen(+d.fbstar);return}var O=ui.fbx.op;if(!O)return;
  if(d.fbopstar){O.stars=+d.fbopstar;fbOpDraw();return}
  if(d.fbscale){var q=d.fbscale.split("|"),k=q[0].split(":");(k[0]==="sus"?O.sus:O.ueq)[+k[1]]=+q[1];fbOpDraw();return}
  if(d.fbop==="send"){fbOpSend();return}if(d.fbop==="later"){fbLog("answer","stars","later");fbOpClose();return}if(d.fbop==="next"||d.fbop==="done")fbStudyNext()},true);
on("startTour.before",function(){if(ui.fbx.op)fbOpClose()});

/* the Editor's demos: What next?'s row, the sheet, study mode's two steps */
function fbDemoOpinion(step){fbDemoPhone();P.fb.asked.opinion=false;fbOpOpen(4);if(step&&step!=="stars"){ui.fbx.op.step=step;fbOpDraw()}}
rowDemos(function(key){if(key==="D.app.feedback.ask"||/^tx:fb_op_/.test(key))return{wall:true,wait:300,act:function(){fbDemoOpinion("stars")},ring:".fb-op"};
  if(key==="D.app.feedback.study"||key==="D.app.feedback.sus"||/^tx:fb_(sus|study)/.test(key))return{wall:true,wait:300,act:function(){fbDemoOpinion("sus")},ring:".fb-op"};
  if(key==="D.app.feedback.ueqs"||/^tx:fb_ueq/.test(key))return{wall:true,wait:300,act:function(){fbDemoOpinion("ueqs")},ring:".fb-op"}});
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("opinion",{cls:"ask",priority:10,pace:"once",once:true,name:"How was your visit? (once a visit, a row in What next?)",node:"1.7",unity:"OpinionAskRule"});
