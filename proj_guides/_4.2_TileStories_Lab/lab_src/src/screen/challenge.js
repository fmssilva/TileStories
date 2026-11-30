/* The month's challenge, without a server (round The developer's notes, calls 225-226): the museum writes a challenge in the Editor
   (Experiences › 6.2 Games › The month's challenge: its words, its goal, its dates, its prize line); the visitor sees it on the
   welcome and at the album's top with its progress; completing it shows "Show this at the desk": a screen with a code made from the
   challenge and the day (challengeCode), which the desk checks against today's code in the Editor (or on a printed list). No account,
   no ranking, nothing sent. The goal counts what the album already keeps (P.found): the wall's hidden details found, or its places seen.
   Unity PROPOSED: MonthChallengeDefinition (data on WallConfigData), ChallengeProgressRule and ChallengeCodeRule (pure, EditMode-tested),
   ChallengeDeskView (UI Toolkit). */
["ch_eye","ch_progress","ch_done","ch_show","ch_desk_title","ch_desk_line","ch_desk_code","ch_close"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
D.wall.challenge={on:true,id:"ch_details",name:T("Find 5 hidden details on the panel","Encontra 5 detalhes escondidos no painel"),goal:{kind:"finds",n:5},from:"2026-11-01",to:"2026-12-31",
  prize:T("A tile postcard from the shop, free","Um postal de azulejo da loja, grátis")};
ui.ch={desk:false,shown:false};
/* the day as the desk reads it (the phone's date, local) */
function chToday(d){d=d||new Date();var z=function(n){return(n<10?"0":"")+n};return d.getFullYear()+"-"+z(d.getMonth()+1)+"-"+z(d.getDate())}
function chOn(){var C=D.wall.challenge,t=chToday();return!!C&&(C.on===true||C.on==="true")&&(!C.from||t>=C.from)&&(!C.to||t<=C.to)}
/* the progress: the album's own record (finds: "zone:" stamps of the wall's hidden details; places: the places' stamps) */
function chProgress(){var C=D.wall.challenge,n=+C.goal.n||1,got=(P.found||[]).filter(function(id){return C.goal.kind==="finds"?/^zone:/.test(id):!!placeById(id)}).length;return{got:Math.min(n,got),n:n,done:got>=n}}
/* the desk's code: the challenge and the day, four letters and digits (the same for every visitor that day; the desk checks the day's) */
function challengeCode(ch,day){var s=String(ch&&ch.id||"")+"|"+day,h=0x811c9dc5;for(var i=0;i<s.length;i++){h^=s.charCodeAt(i);h=Math.imul(h,0x01000193)>>>0}var A="ABCDEFGHJKLMNPQRSTUVWXYZ23456789",o="";for(var j=0;j<4;j++){o+=A[h%A.length];h=Math.floor(h/A.length)}return o}
function chLineHtml(cls){if(!chOn())return"";var C=D.wall.challenge,g=chProgress();return'<div class="ch-line '+cls+(g.done?" is-done":"")+'" data-chline="1"><span class="ch-ic" aria-hidden="true">'+uiIcon(g.done?"check":"flag")+'</span><span class="ch-w"><small class="'+compCls("type",["eyebrow"])+'">'+TXH("ch_eye")+'</small><b>'+esc(L(C.name))+'</b>'+
  '<span class="ch-bar" role="progressbar" aria-valuemin="0" aria-valuemax="'+g.n+'" aria-valuenow="'+g.got+'"><i style="width:'+Math.round(g.got/g.n*100)+'%"></i></span><small>'+esc(g.done?TXT("ch_done"):fmt(TXT("ch_progress"),fmtNum(g.got),fmtNum(g.n)))+'</small></span>'+
  (g.done?compHtml("button",{label:TXT("ch_show"),kind:"main",size:"s",attrs:' data-ch="desk"'}):"")+'</div>'}
/* the welcome: the challenge under its doors; the album: at its top */
on("welcome.doors",function(){var d=ph.querySelector(".wl-doors");if(!d||d.querySelector("[data-chline]"))return;var h=chLineHtml("ch-line--welcome");if(!h)return;var w=document.createElement("div");w.innerHTML=h;d.appendChild(w.firstChild);ui.ch.shown=true;emit("ch.shown","welcome")});
on("album.top",function(h){return h+chLineHtml("ch-line--album")});
/* completed: the album's found event (a stamp added) shows the desk's offer once */
on("album.found",function(){if(!chOn()||ui.ch.offered)return;if(chProgress().done){ui.ch.offered=true;emit("ch.done");chDesk(true)}});
/* the desk's screen: the challenge, the day, its code, the prize line */
function chDesk(on){ui.ch.desk=!!on;var e=ph.querySelector(".ch-desk");if(e)e.remove();if(!on)return;var C=D.wall.challenge,day=chToday(),w=document.createElement("div");
  w.innerHTML=compHtml("panel",{kind:"solid",hook:"ch-desk",attrs:' role="dialog" aria-label="'+TXH("ch_desk_title")+'"',html:'<div class="ch-desk__in"><span class="ch-desk__ic" aria-hidden="true">'+uiIcon("ticket")+'</span>'+
    '<small class="'+compCls("type",["eyebrow"])+'">'+TXH("ch_desk_title")+'</small><b class="'+compCls("type",["title"])+'">'+esc(L(C.name))+'</b><p>'+esc(L(C.prize))+'</p>'+
    '<div class="ch-code" aria-label="'+esc(fmt(TXT("ch_desk_code"),challengeCode(C,day)))+'">'+esc(challengeCode(C,day))+'</div><small class="ch-day">'+esc(chDayWords(day))+'</small>'+
    '<p class="ch-desk__line">'+TXH("ch_desk_line")+'</p>'+compHtml("button",{label:TXT("ch_close"),kind:"soft",size:"s",attrs:' data-ch="close"'})+'</div>'});ph.appendChild(w.firstChild);feedback("done");emit("ch.desk",challengeCode(C,day))}
/* the day in the visitor's words (its locale) */
function chDayWords(day){try{return new Intl.DateTimeFormat(langLocale(),{day:"numeric",month:"long",year:"numeric"}).format(new Date(day+"T12:00:00"))}catch(e){return day}}
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-ch]");if(!t)return;e.preventDefault();e.stopPropagation();chDesk(t.dataset.ch==="desk")},true);
on("screenChanged",function(){if(ui.ch.desk&&ui.view!=="main"&&ui.view!=="album")chDesk(false)});

/* ----- the Editor: Experiences › 6.2 Games › The month's challenge (in place) ----- */
edPart("exp:challenge",function(){var C=D.wall.challenge,B="D.wall.challenge",day=chToday();return fo("exp:challenge",'The month\'s challenge <span class="sub">· '+esc(L(C.name))+' · '+esc(C.from+" to "+C.to)+' · '+((C.on===true||C.on==="true")?"On":"Off")+'</span>',null,function(){
  return note("A goal for the month, written by the museum: the visitor sees it on the welcome and at the album's top; once done, a screen to show at the desk with today's code. No server, no account, no ranking.")+
    row("The challenge",pseg(B+".on",["true","false"],["On","Off"]),"Shown only between its dates.")+
    row("Its words",kWords(C.name,function(l){return'data-chw="name|'+l+'" aria-label="'+esc("The challenge's words ("+langNameEn(l)+")")+'"'}),"What the visitor reads (the goal in words).")+
    row("Its goal",pseg(B+".goal.kind",["finds","places"],["Hidden details found","Places seen"]),"What counts: the album's hidden details found on the wall, or its places seen (a card opened).")+
    row("How many",pseg(B+".goal.n",["3","5","8"],["3","5","8"]),"The number to reach.")+
    row("From",kField('data-path="'+B+'.from" value="'+esc(C.from)+'" aria-label="From"'),"The first day (YYYY-MM-DD).")+row("To",kField('data-path="'+B+'.to" value="'+esc(C.to)+'" aria-label="To"'),"The last day.")+
    row("Its prize",kWords(C.prize,function(l){return'data-chw="prize|'+l+'" aria-label="'+esc("The prize ("+langNameEn(l)+")")+'"'}),"What the desk gives, in one line.")+
    rowRo("Today's code at the desk",challengeCode(C,day)+" · "+day,"The desk compares the visitor's screen with this code (it changes every day; Unity: also a printed list for the month).")+
    row("Try",'<button class="ubtn sm" type="button" data-chtry="welcome">The welcome</button> <button class="ubtn sm" type="button" data-chtry="desk">The desk screen</button>',"Shows it on the preview phone.")},3)});
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.chw)return;e.stopImmediatePropagation();var q=t.dataset.chw.split("|");kWordSet(D.wall.challenge[q[0]],q[1],t.value);renderPhone(true)},true);
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-chtry]");if(!t)return;e.preventDefault();e.stopPropagation();chDemo(t.dataset.chtry)},true);
function chDemo(k){if(G.on)stopTour();if(LAB.wall!=="lisbon")setWall("lisbon");if(k==="desk"){if(ui.view!=="main"){goScreen("main",{stop:"closed"});renderPhone(false)}chDesk(true);return}goScreen("album",{stop:"closed"});renderPhone(false)}
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\\\.wall\\\\.challenge\\\\.(from|to)$|"));
rowDemos(function(key){if(/^D\.wall\.challenge\./.test(key)||/^tx:ch_/.test(key))return{wall:true,wait:300,act:function(){chDemo(/desk|prize|code/.test(key)?"desk":"album")},ring:".ch-line|.ch-desk"}});
