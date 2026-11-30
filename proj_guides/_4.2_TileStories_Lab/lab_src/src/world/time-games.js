/* Games and Ask through time (round 80 % · Play and extras, calls 178, 202; study _4.8 G2, G4, G5, G6, C5; the rules: world/time-play-plan.js
   yearScore, yearChoices, pairRounds, parseAskTime, galleryByDate):
   - G2, Guess the year: the guide shows a change and asks when it happened (a question of kind Year in the bank, 3.1 › Questions);
     Expert slides the time control to a guess (the wall follows: the slider is the game controller) and presses That's my guess; Fun
     picks one of three stops on a card (Long ago · The big shake · Built again), words before numbers. The answer says how close, kindly
     ("Only 11 years out!"), never a fail; three a round, then the wall goes home.
   - G4, Which came first? (Fun's quick pair): two places' pictures, a tap on the older; three rounds, each pair from two eras.
   - G5, Ask through time: "show me the palace before the earthquake", "what was here in 1600?": the answer moves the wall's time (the
     live agent's tool set_time, the axis's stops its enum; without the agent, the Lab's offline answer reads the same words).
   - G6, the postcard keeps its time: the postcard is stamped with the wall's time as it is taken ("Lisbon · 1758", "Lisbon at dusk ·
     c. 1700").
   - C5, the Gallery by date: 5.2 › Gallery looks › Order (As listed · By date): the pictures in the order of what they depict, a year
     band under the counter.
   Unity PROPOSED: QuizQuestion.Kind.Year with YearScoreRule and GuessYearView over TimeControlView, SortPlan.PairMode, AskTools.SetTime,
   PostcardComposer reading TimeState, GalleryBlockView's Order. */
["tg_title","tg_menu_line","tg_check","tg_next","tg_right","tg_close","tg_far","tg_end_line","tg_aria","tg_done","pr_title","pr_menu_line","pr_right","pr_wrong","pr_end_line",
 "ask_time_line","ask_time_year","cap_stamp","cap_stamp_day"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
/* the games' records (round P10.13, call 205 (2): a game's home is Experiences › 6.2 Games, one owner): Guess the year (every visitor),
   Which came first? (Fun's only); each is a game of D.wall.games with its Shown, as the hunt, the rally and the sort are */
D.wall.games.push({id:"guess_year",kind:"guess",name:T("Guess the year","Adivinha o ano"),shown:"all"});
D.wall.games.push({id:"pairs",kind:"pairs",name:T("Which came first?","O que veio primeiro?"),shown:"fun"});
function tgGame(k){return D.wall.games.filter(function(g){return g.kind===k})[0]||null}
function tgOnOf(k){var g=tgGame(k==="guess"?"guess":"pairs");return!!g&&huntShownFor(g,audienceNow())}

/* ----- G2: Guess the year ----- */
/* the bank's year questions this visitor is asked (3 a round) */
function tgQuestions(){var a=audienceNow();return(D.wall.questions||[]).filter(function(q){return q.kind==="year"&&(q.shown==="all"||q.shown===a)}).slice(0,YEAR_RULES.rounds)}
/* the rally asks places, never years: the bank's year questions are this game's */
on("rally.bank",function(b){return(b||[]).filter(function(q){return q.kind!=="year"})});
function tgOffered(){return tgOnOf("guess")&&worldOn()&&ui.stop==="closed"&&!G.scene&&!G.story&&!ui.guess&&tgQuestions().length>0}
function tgStart(){var Q=tgQuestions();if(!Q.length)return false;if(ui.tl)tlClose();if(G.on)stopTour();ui.guess={qs:Q,i:-1,res:[],phase:"ask"};tgNext();return true}
function tgNext(){var X=ui.guess;if(!X)return;X.i++;if(X.i>=X.qs.length){tgEnd();return}X.phase="ask";X.verdict=null;var q=X.qs[X.i],fun=audienceNow()==="fun";
  if(!fun){if(!ui.tc)tcShow({host:"game"});else ui.tc.lastTouch=performance.now()}else if(ui.tc)tcHide();
  var p=placeById(q.ok[0]);if(p)tapOpen(p.id);tgDraw();say(L(q.q),function(){},function(){})}
/* the guess: Expert's the year the control shows; Fun's a stop picked */
function tgGuess(g){var X=ui.guess;if(!X||X.phase!=="ask")return;var q=X.qs[X.i],fun=audienceNow()==="fun",guess=fun?g:Math.round(timeYear("years",timeState().years)),v=yearScore(guess,q.ans,fun?"fun":"expert");if(!v)return;
  X.verdict=v;X.phase="said";X.res.push({id:q.id,guess:guess,verdict:v.verdict,off:v.off});feedback(v.verdict==="right"?"right":"tap");
  var w=fmt(TXT("tg_"+(v.verdict==="close"?"close":v.verdict)),fmtNum(v.off),String(v.year)),why=L(q.why);tgDraw();say(w+(why?" "+why:""),function(){},function(){});emit("tg.guessed",v)}
function tgEnd(){var X=ui.guess;if(!X)return;var n=X.res.filter(function(r){return r.verdict==="right"}).length;ui.guessLast=X.res.slice();ui.guess=null;var el=ph.querySelector(".tg");if(el)el.remove();if(ui.tap)tapClose();
  if(ui.tc)tcHide();if(timeAway())timeHome("home");say(fmt(TXT("tg_end_line"),fmtNum(n),fmtNum(X.res.length)),function(){},function(){});emit("tg.ended",X.res)}
/* the card at the phone's top: the question, Fun's three choices or Expert's That's my guess, then the verdict and Next */
function tgDraw(){var X=ui.guess;var el=ph.querySelector(".tg");if(!X){if(el)el.remove();return}if(!el){el=document.createElement("div");el.className="tg";el.setAttribute("role","dialog");ph.appendChild(el)}
  var q=X.qs[X.i],fun=audienceNow()==="fun",v=X.verdict,A=axisOf("years");el.setAttribute("aria-label",TXT("tg_aria"));el.className="tg"+(fun?" tg--fun":"")+(["l","xl"].indexOf(profileNow().text)>=0?" tg--big":"");
  var body=v?'<p class="tg__v tg__v--'+v.verdict+'">'+esc(fmt(TXT("tg_"+v.verdict),fmtNum(v.off),String(v.year)))+'</p>'+compHtml("button",{label:TXT(X.i+1<X.qs.length?"tg_next":"tg_done"),kind:"main",width:"full",attrs:' data-tgnext="1"'}):
    fun?'<div class="tg__choices">'+yearChoices(q.ans).map(function(id){var s=stopOf(A,id);return compHtml("button",{label:s.fun?L(s.fun):L(s.name),kind:"soft",attrs:' data-tgpick="'+esc(id)+'"'})}).join("")+'</div>':
    compHtml("button",{label:TXT("tg_check"),kind:"main",width:"full",attrs:' data-tgcheck="1"'});
  el.innerHTML='<div class="tg__h"><b>'+TXH("tg_title")+'</b><span>'+fmtNum(X.i+1)+' / '+fmtNum(X.qs.length)+'</span></div><p class="tg__q">'+esc(L(q.q))+'</p>'+body}
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-tgpick],[data-tgcheck],[data-tgnext]");if(!t||!ui.guess)return;e.preventDefault();e.stopPropagation();
  if(t.dataset.tgnext){tgNext();return}tgGuess(t.dataset.tgpick||"")},true);
/* the control's Done (or its quiet while) during a guess: the guess stays open, the control comes back on the next question */
on("tc.closed",function(h){if(ui.guess&&h==="game"&&ui.guess.phase==="ask"&&audienceNow()!=="fun")setTimeout(function(){if(ui.guess&&!ui.tc)tcShow({host:"game"})},50)});

/* ----- G4: Which came first? (Fun) ----- */
function prItems(){return D.wall.pois.filter(function(p){return!p.soon&&(p.built||[]).length&&scopeShown(p,scopeNow())}).map(function(p){return{id:p.id,y:Math.min.apply(null,p.built.filter(function(y){return isFinite(+y)}).map(Number))}})}
function prOffered(){return tgOnOf("pairs")&&audienceNow()==="fun"&&worldOn()&&ui.stop==="closed"&&!G.scene&&!G.story&&!ui.pairs&&pairRounds(prItems()).length>0}
function prStart(){var R=pairRounds(prItems());if(!R.length)return false;if(ui.tl)tlClose();ui.pairs={rounds:R,i:0,res:[],picked:""};prDraw();say(TXT("pr_title"),function(){},function(){});return true}
function prPick(id){var X=ui.pairs;if(!X||X.picked)return;var r=X.rounds[X.i],ok=id===r.older;X.picked=id;X.res.push(ok);feedback(ok?"right":"tap");prDraw();say(TXT(ok?"pr_right":"pr_wrong"),function(){},function(){});
  setTimeout(function(){if(ui.pairs!==X)return;X.i++;X.picked="";if(X.i>=X.rounds.length){ui.pairsLast=X.res.slice();ui.pairs=null;var el=ph.querySelector(".tg");if(el)el.remove();say(fmt(TXT("pr_end_line"),fmtNum(X.res.filter(Boolean).length)),function(){},function(){});emit("pr.ended",X.res);return}prDraw()},motionOf("feedback")!=="play"?400:1400)}
function prDraw(){var X=ui.pairs,el=ph.querySelector(".tg");if(!X){if(el)el.remove();return}if(!el){el=document.createElement("div");el.setAttribute("role","dialog");ph.appendChild(el)}el.className="tg tg--fun tg--pairs";el.setAttribute("aria-label",TXT("pr_title"));
  var r=X.rounds[X.i],tile=function(id){var p=placeById(id),y=prItems().filter(function(x){return x.id===id})[0],on=X.picked===id,res=X.picked?(id===r.older?" is-right":on?" is-wrong":""):"";
    return'<button type="button" class="tg__pic'+res+'" data-prpick="'+esc(id)+'" style="'+esc(tapPicture(p))+'"><span>'+esc(L(p.name))+(X.picked?" · "+esc(String(y.y)):"")+'</span></button>'};
  el.innerHTML='<div class="tg__h"><b>'+TXH("pr_title")+'</b><span>'+fmtNum(X.i+1)+' / '+fmtNum(X.rounds.length)+'</span></div><div class="tg__pair">'+tile(r.a)+tile(r.b)+'</div>'}
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-prpick]");if(!t||!ui.pairs)return;e.preventDefault();e.stopPropagation();prPick(t.dataset.prpick)},true);

/* the ✦ menu: Guess the year; Fun's Which came first? */
on("gb.items",function(out){var o=out.slice(),i=o.indexOf("time");if(tgOffered())o.splice(i>=0?i+1:o.length,0,"guess");if(prOffered())o.splice(i>=0?i+1:o.length,0,"pairs");return o});
on("gb.item",function(k){if(k==="guess")return{title:TXT("tg_title"),line:TXT("tg_menu_line"),icon:"clock"};if(k==="pairs")return{title:TXT("pr_title"),line:TXT("pr_menu_line"),icon:"star"}});
on("gb.go",function(k){if(k==="guess"){gbMenu(false);tgStart();return true}if(k==="pairs"){gbMenu(false);prStart();return true}});
on("renderPhone.after",function(){if(ui.guess)tgDraw();else if(ui.pairs)prDraw()});

/* ----- G5: Ask through time ----- */
/* the answer: the wall glides to the stop (or the year between), the control opens on it, the guide says where we are */
function askTimeGo(t){if(!t)return"";var A=axisOf("years"),st=A.stops[timeStop(A,t.v)];if(ui.view!=="main"||ui.stop!=="closed")goScreen("main",{stop:"closed"});if(!ui.tc)tcShow({host:"menu"});tcGlide(t.v,"ask");
  return t.why==="a year"?fmt(TXT("ask_time_year"),String(t.year),L(st.name)):fmt(TXT("ask_time_line"),(st.date&&st.date!=="today"?st.date+", ":"")+L(st.name).toLowerCase())}
/* the live agent's tool (agent/tools.js asks): set_time with the axis's stops as its enum, or a year */
function askTimeTool(add){var A=axisOf("years");if(!A)return;var ids=A.stops.map(function(s){return s.id});
  add("set_time","Moves the wall's time to a stop of its Years axis ("+A.stops.map(function(s){return s.id+": "+(s.date||"")+" "+L(s.name)}).join("; ")+"), or to a year between them. Use it when the visitor asks to see a time (\"show me the palace before the earthquake\", \"what was here in 1600?\").",
    {type:"object",properties:{stop:{type:"string",enum:ids},year:{type:"number"}}},function(a){return a.stop==null&&a.year==null?"a stop or a year":a.stop!=null&&ids.indexOf(a.stop)<0?"unknown stop "+a.stop:""},
    function(a){var t=parseAskTime(a.stop!=null?a.stop:String(a.year));return askTimeGo(t)||"no such time"},function(a){return TXT("tc_title")})}
/* without the live agent (the Lab offline, the tests): the same words read by parseAskTime, the same move */
function askTimeOffline(q){if(typeof agLive==="function"&&agLive())return;var t=parseAskTime(q);if(!t||!/\b(show|see|was|what|mostr|ver|era|como)\b/i.test(String(q)))return;ui.askTimeLast={q:q,t:t};return askTimeGo(t)}
on("camAsk.answer",function(q){var w=askTimeOffline(q);if(!w)return;G.cam.answer=w;G.cam.busy=false;setOverlay("ask",true);camLayer();say(w,function(){},function(){},{kind:"line"});emit("ask.time",ui.askTimeLast);return true});
on("ask.answer",function(q){var w=askTimeOffline(q);if(!w)return;G.askOpen=true;G.answer=w;renderGuide();say(w,function(){},function(){},{kind:"line"});emit("ask.time",ui.askTimeLast);return true});

/* ----- G6: the postcard's stamp, and its postmark drawn on the window's corner ----- */
function capTimeStamp(){var TS=timeState(),A=axisOf("years"),st=A?A.stops[timeStop(A,TS.years)]:null,D0=axisOf("day"),ds=D0?D0.stops[timeStop(D0,TS.day)]:null,yr=st?(st.date==="today"?L(st.name):st.date):"";
  return ds&&ds.id!==D0.home?fmt(TXT("cap_stamp_day"),yr,L(ds.name).toLowerCase()):fmt(TXT("cap_stamp"),yr)}
function capPostmark(c,L0,text,dark){var r=96,cx=L0.x0+L0.w-r-28,cy=L0.y0+r+28;c.save();c.translate(cx,cy);c.rotate(-0.18);c.strokeStyle=c32(dark?CAP_ART.tin:CAP_ART.cobalt,0.85);c.fillStyle=c32(CAP_ART.white,0.72);
  c.lineWidth=5;c.beginPath();c.arc(0,0,r,0,Math.PI*2);c.fill();c.stroke();c.setLineDash([10,8]);c.lineWidth=3;c.beginPath();c.arc(0,0,r-14,0,Math.PI*2);c.stroke();c.setLineDash([]);
  c.fillStyle=c32(CAP_ART.cobalt,1);var parts=String(text).split(" · ");capText(c,parts[0],0,-4,r*1.6,"700",parts[0].length>12?24:30,"--ts-font-body","center");if(parts[1])capText(c,parts[1],0,38,r*1.6,"700",36,"--ts-font-display","center");c.restore();ui.cap.stamp=text}

/* ----- C5: the Gallery by date (5.2 › Gallery looks › Order) ----- */
/* the order (As listed, the default; By date): D.app.galleryOrder (5.2 › Gallery looks › Order: the row is the index's, To 100 %) */
D.app.galleryOrder="listed";
on("gallery.items",function(items){return D.app.galleryOrder==="date"?galleryByDate(items):items});

/* ----- the voice registry ----- */
on("voice.lines",function(V){V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";[["tg_right","Guess the year · right"],["tg_close","Guess the year · close"],["tg_far","Guess the year · far"],["tg_end_line","Guess the year · the end"],
  ["pr_title","Which came first? · the start"],["pr_right","Which came first? · right"],["pr_wrong","Which came first? · not this time"],["pr_end_line","Which came first? · the end"],["ask_time_line","Ask through time · the wall moves"],["ask_time_year","Ask through time · a year"]].forEach(function(x){V.add("world/time-games",x[1]+who,fmt(V.tx(x[0]),"3","1758"))});
  (D.wall.questions||[]).filter(function(q){return q.kind==="year"&&(q.shown==="all"||q.shown===a)}).forEach(function(q){V.add("world/time-games","Guess the year · "+q.id+": the question"+who,L(q.q));V.add("world/time-games","Guess the year · "+q.id+": the explanation"+who,L(q.why))})})});

/* ----- the Editor: Places › The wall › Time › Games through time (passive since P10.13: the games are edited in 6.2 Games) ----- */
var TG_SHOWN={all:"every visitor",fun:"Fun",expert:"Expert",never:"never shown"};
on("tm.rows",function(h){var gy=tgGame("guess"),gp=tgGame("pairs");return h+fo("tm:games",'Games through time <span class="sub">· in 6.2 Games</span>',null,function(){
  return refRow("Games through time",L(gy.name)+" ("+TG_SHOWN[gy.shown]+") · "+L(gp.name)+" ("+TG_SHOWN[gp.shown]+")",'data-wqgo="guess_year"',"Edit in 6.2 Games","The games played on the wall's time live with the other games (Experiences › 6.2 Games): their Shown and Try are there.")+
    rowRo("Ask through time","set_time · the stops "+axisOf("years").stops.map(function(s){return s.id}).join(", "),"The live agent's tool (7.5 › Ask's tools, Auto): \"show me the palace before the earthquake\" moves the wall; a year between the stops moves the markers and the guide says what stood then.")+
    rowRo("The postcard's stamp",capTimeStamp(),"The postcard is stamped with the wall's time as it is taken (App › 1.3 › Capture and share): the Years stop, and the time of day when it is not the morning.")},4)});
/* ----- the Editor: Experiences › 6.2 Games › Guess the year, Which came first? (call 205 (2): edited in place there) ----- */
function tgTry(k){if(LAB.wall!=="lisbon")setWall("lisbon");if(G.scene)sceneEnd("aborted");if(ui.guess)tgEnd();if(ui.pairs){ui.pairs=null;prDraw()}goScreen("main",{stop:"closed"});renderPhone(false);return k==="pairs"?prStart():tgStart()}
GAME_EDIT.guess={line:function(g){var n=tgQuestions().length;return{sub:"On the wall's time · "+n+" year questions · "+TG_SHOWN[g.shown],count:n+(n===1?" question":" questions")}},rows:function(g){var G0="D.wall.games."+D.wall.games.indexOf(g);
  return rowRo("Kind","Guess the year (G2)","The guide shows a change and asks when it happened. Expert slides the time control to a guess (the wall follows: the slider is the game controller); Fun picks one of three stops, words before numbers. Never a fail. Unity: QuizQuestion.Kind.Year with YearScoreRule and GuessYearView over TimeControlView (PROPOSED).")+
    refRow("Made from","the bank's questions of kind Year · "+tgQuestions().length+" a round",'data-wqgo="guess_year" data-wqbank="1"',"Edit in 3.1 › Questions","Three a round, from the wall's question bank (Places › 3.1 The wall › Questions, the kind Year): the question, the change it shows, the explanation.")+
    rowRo("Scoring","within "+YEAR_RULES.right_y+" years right, within "+YEAR_RULES.close_y+" close, else how far: never a fail","Said kindly (“Only 11 years out!”), then the explanation. A code declaration (YearScoreRule, PROPOSED).")+
    row("Shown",pseg(G0+".shown",["all","fun","expert","never"],["Every visitor","Fun only","Expert only","Never"]),"Who is offered it (the ✦ menu on the wall). Expert plays it on the time control, Fun on three stops.")+
    row("Try",'<button class="del" type="button" data-tgtry="guess">Play Guess the year</button>',"The game on the phone now, for the scope bar's visitor.")}};
GAME_EDIT.pairs={line:function(g){return{sub:"On the wall's time · "+PAIR_RULES.rounds+" pairs · "+TG_SHOWN[g.shown],count:PAIR_RULES.rounds+" pairs"}},rows:function(g){var G0="D.wall.games."+D.wall.games.indexOf(g);
  return rowRo("Kind","Which came first? (G4, Fun's quick pair)","Two places' pictures, a tap on the older; each pair from two eras. Unity: SortPlan.PairMode (PROPOSED).")+
    rowRo("Made from","the places' Built years · "+prItems().length+" places · "+PAIR_RULES.rounds+" rounds, "+PAIR_RULES.gap_y+"+ years apart","Automatic: a place with a Built year (Places › the POI › When) joins by itself.")+
    row("Shown",pseg(G0+".shown",["fun","never"],["Fun only","Never"]),"Fun's only (in Fun's ✦ menu on the wall): Classic and Expert play Guess the year.")+
    row("Try",'<button class="del" type="button" data-tgtry="pairs">Play Which came first?</button>',"The game on the phone now (it plays for Fun).")}};
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-tgtry]");if(!b)return;e.stopPropagation();e.preventDefault();tgTry(b.dataset.tgtry)},true);
rowDemos(function(key){var g=gameOfKey(key);if(g&&(g.kind==="guess"||g.kind==="pairs"))return{wall:true,wait:0,act:function(){tgTry(g.kind)},ring:".tg"};
  if(/^tx:(tg|pr)_/.test(key))return{wall:true,wait:0,act:function(){if(!ui.guess)tgStart()},ring:".tg"}});
