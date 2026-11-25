/* The Guide tab › 7.1 The mascot › Asking the visitor (P8.3, _3.9 §3.2 and §5.3): the insistence ladder (mascot/attention.js,
   D.guide.ladder), one record per audience, edited once here; a Request step (Places › Guide script) picks only its action and lines.
   One foldout a rung (its collapsed line is the table: its number and name, what the mascot does, its time for each audience or why it
   does not play, a mark for what does not play now), opened: its time (the scope bar's audience's cell), its gesture with its ▶, its
   default line; the ladder's words in its own Aa (the owner gt:ladder). It lives with the mascot, beside the gestures it plays and the
   liveliness that varies by audience, and not in 7.2's A quiz's wait (the quiz is the visitor's own): the ladder is how the mascot insists, the same for every place.
   Unity: the POI Editor's Guide tab draws the AzuLadder assets (one per audience) the same way. */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;var s7=innerOf(d,"s7");if(!s7)return d.innerHTML;
  s7.insertAdjacentHTML("beforeend",fo("gt:ladder",'Asking the visitor <span class="sub">· the insistence ladder of a Request, one per audience: remind, come closer, knock, then “I\'ll show you”</span>',null,lgRows,2));return d.innerHTML});
/* the body: the rule in one note, where it stops, one foldout a rung, Try it, the words */
function lgRows(){var who=AUDN[P.profile.audience]||P.profile.audience;
  return note("One ladder per audience: the scope bar's audience (now "+esc(who)+") edits its own. A Request (Places › Guide script, a step's Kind) asks the visitor to do one thing; its Says is the ask, then the mascot waits. The clock counts the seconds with no touch since the ask was said: a touch elsewhere, or a scroll, pauses it; a touch on the asked thing ends the ladder (the mascot celebrates). Each rung is a gesture of the library played through the director, with its line (the step's own, else the line below).")+
    row("Stops at",pseg("D.guide.ladder.stop",["remind","closer","knock"],["Remind","Come closer","Knock"]),"The last rung before the mascot gives up and shows it (I'll show you). Fun: Knock; Expert: Remind. The knock plays only for a Lively mascot (Fun), whatever this says.")+
    ATTN_RUNGS.map(lgRung).join("")+
    row("Try",'<button class="del" type="button" data-lgtry="1">Play the ladder on the flip card</button>',"Plays the Ribeira Palace's flip card step as a Request (a tap on the flip card) for the scope bar's audience, the ladder at a third of its times, then puts the step back.")+
    ownbar("gt:ladder")+ownPanels("gt:ladder")}
/* a rung's time for an audience, or why it does not play */
function lgAt(id,a){var life=(D.app.audiences[a]||{}).mascotLife||D.guide.life,u=attnPlan(attnLadder(a),{life:life}).filter(function(x){return x.id===id})[0];return u.plays?(id==="ask"?"on the line":u.at+" s"):"not played"}
/* one rung's foldout: its collapsed line (the times of every audience), its marks, its ▶ */
function lgRung(u){var g=gestureOf(u.id),aud=Object.keys(D.app.audiences),
    times=aud.map(function(a){return(AUDN[a]||a)+" "+lgAt(u.id,a)}).join(" · "),marks=lgMarks(u.id);
  var title=u.n+' · <b>'+esc(u.name)+'</b> <span class="sub">· '+esc(u.does)+" · "+esc(times)+'</span>';
  return fo("lg:"+u.id,title,null,function(){return lgBody(u,g,marks)},3,null,marks.map(function(s){return badge("warn",esc(s.k),'data-lgsig="'+u.id+'" title="'+esc(s.t)+'"')}).join("")+(g?gsPlayBtn(g):""))}
function lgBody(u,g,marks){var out=marks.map(function(s){return note(esc(s.t),"warn")}).join("");
  if(u.id!=="ask")out+=row(u.id==="show"?"Gives up at (s)":"At (s)",pslider("D.guide.ladder."+u.id+"_s",2,60,1),"Seconds with no touch since the ask was said, for the scope bar's audience. Each rung comes after the one before it (a rung set earlier is skipped, and says so).");
  out+=g?gsRo(g,"Its gesture",g.name+": "+g.what,"The library's record (Guide › The mascot › Gestures): its Calm and Reduce Motion forms and its Unity key are there; the ▸ plays it."):
    row("What happens",'<div class="gsro"><span class="ro">'+esc(u.id==="ask"?"The step's own Says, while the mascot points at the thing (the tour's point).":"Its line, then the guide's hand does the asked action on the same element through its own events (never while a finger is on the screen; Reduce Motion: no glide; the visitor's hand Off: the action alone), and the tour goes on.")+'</span>'+lgPlayBtn()+'</div>',
      u.id==="ask"?"The ladder's first rung is the Request's own ask: its Says, said as the step starts, the mascot pointing at the asked thing. The ▸ plays the ladder on the flip card.":"The ladder's last rung: the mascot gives up asking and shows it, with the guide's hand, then the tour goes on. The ▸ plays the ladder on the flip card, to this rung.");
  if(u.id!=="ask")out+=row("Its line here",'<div class="gsro"><span class="ro">'+esc(u.id==="remind"?fmt(TXT("guide_req_remind"),TXT("guide_req_tap")):TXT("guide_req_"+u.id))+'</span>'+lgPlayBtn()+'</div>',"The ladder's own line for the scope bar's audience and language, said when the Request has none of its own (its words: the Aa of this part).");
  return out}
/* what a rung does not do now, for the scope bar's audience and motion (passive, no click) */
function lgMarks(id){var out=[],life=guideLife(),who=(AUDN[P.profile.audience]||P.profile.audience)+(life!=="lively"?" (Calm)":""),u=attnPlan(attnLadder(),{life:life}).filter(function(x){return x.id===id})[0],m=motionNow();
  if(!u.plays)out.push({k:"not for "+(AUDN[P.profile.audience]||P.profile.audience),t:"For "+who+": not played ("+u.why+")."});
  else if(m.reduce&&(id==="closer"||id==="knock"||id==="remind"))out.push({k:"Reduce Motion: still",t:"Under Reduce Motion: "+gestureOf(id).still+"."});
  if(id==="show"&&!dhShown())out.push({k:"hand Off",t:"The visitor's hand is Off: the action is done with no hand."});
  return out}
/* a read-only row's own ▸: the ladder played on the flip card (as Try it does), so every row shows what it says */
function lgPlayBtn(){return'<span class="atin"><button class="atplay" type="button" data-lgtry="1" title="Play the ladder on the flip card" aria-label="Play the ladder on the flip card">&#9656;</button></span>'}
ed.addEventListener("click",function(e){var t=e.target.closest("[data-lgtry]");if(!t)return;e.preventDefault();e.stopPropagation();lgTry()},true);
/* Try it: the flip card's step as a Request for the scope bar's audience, at a third of its times; the step put back once done */
function lgTry(){var s=attnScene(P.profile.audience);goScreen("main");s.setup();s.act()}
rowDemos(function(key){if(/^D\.guide\.ladder\./.test(key))return{act:function(){lgTry()},ringAfter:1200,ring:".mascot|.gfocus"}});
