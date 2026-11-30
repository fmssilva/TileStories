/* Ask the guide's console scenes for round P10.13 (the whole prototype fits together; calls 115, 137, 178, 205; Lab only): the matrix pass.
   One scene a row (the family mx_*): every route, game and moment, each started through its own control (Explore's Tours, the ✦ menu,
   Explore's Games and the shelf, My list's Go) and played through the matrix's columns:
   - the four looks (Premium and Playful, light and dark); Fun, Classic (the Normal length, the base) and Expert; Quick, Calm and Reduce
     Motion; text L;
   - a detour and its return: a route meets the Butterfly (another route, Switch, its end, Continue: the first route back); a game meets
     Ask about the view (opened from the ✦ menu over it, then closed: the game still on); a moment meets a card (a place tapped, closed);
   - time moved (the years at 1758 and the day at night before it starts);
   - two phones (6.0 › Shared play On: what the row sends on the session's channel; a row the session does not carry at 80 % is n/a).
   Each cell: works (it started, its part on the phone inside the phone, it ran, it ended with nothing left behind), breaks (why), or n/a
   (why). MX.table keeps every cell (the matrix in _4.11 §7 is printed from it). A scene passes when no cell breaks. */
var MX={table:{},errs:[],cur:null,played:""};
/* the scene that really plays (a show asks the way first from the ✦ menu: On the wall is pressed) */
on("scene.play",function(s){if(s&&s.sc)MX.played=s.sc.moment||s.sc.id});
/* ... and On the wall asks for the good spot (P10.9): Start here */
function mxOnWall(){return twUntil(function(){return!!ph.querySelector('[data-ws="wall"]')||MX.played},2500).then(function(){if(!MX.played&&ph.querySelector('[data-ws="wall"]'))gsTap('[data-ws="wall"]');
  return twUntil(function(){return!!ph.querySelector('[data-wch="here"]')||G.scene&&G.scene.t>0},3000)}).then(function(){if(ph.querySelector('[data-wch="here"]'))gsTap('[data-wch="here"]');return true})}
window.addEventListener("error",function(e){if(MX.cur)MX.errs.push(String(e&&e.message||e))});
/* the columns: each sets the visitor's options (or does its part around the run) */
var MX_COLS=[
  {id:"premium_light",name:"Premium · light",set:function(){setProfile("style","premium");setProfile("mode","light")}},
  {id:"premium_dark",name:"Premium · dark",set:function(){setProfile("style","premium");setProfile("mode","dark")}},
  {id:"playful_light",name:"Playful · light",set:function(){setProfile("style","playful");setProfile("mode","light")}},
  {id:"playful_dark",name:"Playful · dark",set:function(){setProfile("style","playful");setProfile("mode","dark")}},
  {id:"fun",name:"Fun",aud:"fun",set:function(){setProfile("audience","fun")}},
  {id:"classic",name:"Classic (Normal)",set:function(){setProfile("length","classic")}},
  {id:"expert",name:"Expert",aud:"expert",set:function(){setProfile("audience","expert")}},
  {id:"quick",name:"Quick",set:function(){setProfile("length","quick")}},
  {id:"calm",name:"Calm",set:function(){twMotion("calm")}},
  {id:"reduced",name:"Reduce Motion",set:function(){twMotion("reduced")}},
  {id:"text_l",name:"Text L",set:function(){setProfile("text","l")}},
  {id:"detour",name:"A detour and back",detour:true},
  {id:"time",name:"Time moved",time:true},
  {id:"two",name:"Two phones",two:true}];
/* the base every cell starts from: nothing playing, the wall home, Expert (or the row's audience) at Classic, Premium light, text as the
   phone's, motion as the phone's, Shared play Off */
function mxIdle(){return!ui.route&&!G.on&&!G.scene&&!G.story&&!ui.hunt&&!ui.rally&&!ui.puzzle&&!ui.quest&&!ui.sort&&!ui.guess&&!ui.pairs&&!ui.tl&&!G.timeGlide}
function mxStopAll(){try{if(ui.rsAsk){ui.rsAsk=null;rsHide()}if(ui.guess)tgEnd();if(ui.pairs){ui.pairs=null;prDraw()}if(ui.hunt)huntEnd("the scene",true);if(ui.rally)rallyEnd("the scene",true);if(ui.puzzle)puzzleEnd("the scene",true);
  if(ui.quest)questEnd("the scene",true);if(ui.sort)sortEnd("the scene",true);if(ui.tl)tlClose();if(G.story)storyEnd("the scene");if(G.scene)sceneEnd("aborted");if(ui.route)rtEndRoute("the scene");if(G.on)stopTour();
  ui.routeHeld=null;ui.routeStack=[];ph.querySelectorAll(".fam-offer").forEach(function(x){x.remove()});if(typeof rtOfferHide==="function")rtOfferHide();if(typeof wtEnd==="function")wtEnd();tapClose();gbMenu(false);setOverlay("ask",false);setOverlay("settings",false);if(ui.tc)tcHide();if(ui.city&&ui.city.on)mlClose();timeGlideStop();timeHome("home")}catch(e){MX.errs.push("stop: "+e.message)}}
function mxBase(row){mxStopAll();MX.played="";D.app.shared.on=false;P.profile.interests=["architecture"];P.profile.audience=row.aud||"expert";P.profile.length="classic";P.profile.style="premium";P.profile.mode="light";P.profile.text="phone";
  twMotion("");emit("profileChanged","audience");goScreen("main",{stop:"closed"});renderPhone(false)}
/* the ✦ menu's item pressed as a finger does */
/* (80 → 100 %) the menu itself is a part the visitor reads: its rows are checked before the tap (MX.menuWhy, the cell's break) */
function mxMenu(k){gbMenu(true);return gsWait(250).then(function(){var m=ph.querySelector(".gbmenu"),ov=m?mxOverlap(m):"";if(ov)MX.menuWhy="the ✦ menu "+ov;var b=ph.querySelector('[data-gbgo="'+k+'"]');if(!b){gbMenu(false);return false}gsTouch(b);return true})}
/* Explore's row pressed (a route, a game, a story) */
function mxExplore(sel){goScreen("explore",{stop:"closed"});renderPhone(false);return gsWait(200).then(function(){var r=ph.querySelector(sel);if(!r)return false;r.scrollIntoView({block:"center"});gsTouch(r);return true})}
/* the row's part on the phone: shown, inside the phone (2 px), its words not overflowing it */
function mxShown(sel){if(!sel)return"";var el=null;String(sel).split("|").some(function(s){el=ph.querySelector(s);return!!el});if(!el)return"its part ("+sel+") is not on the phone";var r=el.getBoundingClientRect(),p=ph.getBoundingClientRect();
  if(!r.width||!r.height)return"its part ("+sel+") has no size";if(r.left<p.left-2||r.right>p.right+2||r.top<p.top-2||r.bottom>p.bottom+2)return"its part ("+sel+") reaches outside the phone";
  if(el.scrollWidth>el.clientWidth+2)return"its part ("+sel+") overflows its width ("+el.scrollWidth+" > "+el.clientWidth+")";var ov=mxOverlap(el);return ov?"its part ("+sel+") "+ov:""}
/* round 80 → 100 % · The wall and Time (item 207's break): no row inside a part overlaps the next. Every flex container in it (the part
   included) is read along its direction: two visible children in flow (not absolute or fixed, with a size), side by side or one under
   the other, must not reach into each other by more than a pixel, and a row of a column must not be squeezed below its own words (they
   spill into the next row, or are cut). A menu whose rows shrank into each other at text L (a flex column given a max-height) is caught
   here, as test9s [rows] does for the ✦ menu alone. "" when none, else which rows */
function mxOverlap(el){var all=[el].concat([].slice.call(el.querySelectorAll("*"))),bad="";all.some(function(c){var cs=getComputedStyle(c);if(cs.display.indexOf("flex")<0||cs.flexWrap!=="nowrap")return false;var col=cs.flexDirection.indexOf("column")===0,rev=cs.flexDirection.indexOf("reverse")>0,
    k=[].filter.call(c.children,function(x){var s=getComputedStyle(x);if(s.position==="absolute"||s.position==="fixed"||s.display==="none"||s.visibility==="hidden")return false;var r=x.getBoundingClientRect();return r.width>0&&r.height>0});
    for(var i=1;i<k.length;i++){var a=k[i-1].getBoundingClientRect(),b=k[i].getBoundingClientRect(),o=col?(rev?a.top-b.bottom:b.top-a.bottom):(rev!==(cs.direction==="rtl")?a.left-b.right:b.left-a.right);
      if(o<-1){bad="has row "+(i+1)+" over row "+i+" by "+Math.round(-o)+" px ("+mxName(c)+")";return true}}
    // a row squeezed below its words (a flex column that shrank it): the bottom of its words' lines past its own box (they spill into the
    // next row, or are cut); the words, not the box's overflow, so an invisible touch target reaching past a button never counts, nor
    // a row that clamps its own lines on purpose (a two-line clamp: the tour balloon's words)
    if(col)for(var j=0;j<k.length;j++){var sj=getComputedStyle(k[j]);if(/auto|scroll/.test(sj.overflowY)||sj.webkitLineClamp&&sj.webkitLineClamp!=="none")continue;var rb=k[j].getBoundingClientRect().bottom,over=Math.round(mxWordsBottom(k[j])-rb);
      if(over>2){bad="has row "+(j+1)+" squeezed below its words by "+over+" px ("+mxName(c)+")";return true}}return false});return bad}
/* the lowest line of words inside an element that shows (its text's own boxes, each cut at a part inside it that clips on purpose: a
   two-line clamp, an ellipsis), -Infinity with none. The element's own clip is not counted: a row that cuts its own words is squeezed */
function mxWordsBottom(el){var w=document.createTreeWalker(el,NodeFilter.SHOW_TEXT),t,r=document.createRange(),b=-Infinity;while((t=w.nextNode())){if(!/\S/.test(t.textContent))continue;
    var clip=Infinity;for(var a=t.parentElement;a&&a!==el;a=a.parentElement){if(getComputedStyle(a).overflowY!=="visible")clip=Math.min(clip,a.getBoundingClientRect().bottom)}
    r.selectNodeContents(t);[].forEach.call(r.getClientRects(),function(q){if(q.height>0)b=Math.max(b,Math.min(q.bottom,clip))})}return b}
function mxName(c){return typeof c.className==="string"&&c.className?"."+c.className.split(" ")[0]:c.tagName.toLowerCase()}

/* the rows: start (its control), live (playing), sel (its part), stop, and the session's message it sends (two phones) */
/* Fun's rally asks first "Play with roles · Just play" (family roles, G9): Just play */
function mxPlain(){return twUntil(function(){return!!ph.querySelector('.fam-offer [data-famo="plain"]')||(ui.rally&&ui.rally.phase!=="intro")},6000).then(function(){var b=ph.querySelector('.fam-offer [data-famo="plain"]');if(b)gsTouch(b);return true})}
/* a game for Fun first asks "Exploring together?" (an in-tour ask, P10.7g) and, with a family, "Play with roles · Just play": Not now, Just play */
function mxPlainTap(){var b=ph.querySelector('.ta-ask [data-ask="notnow"]')||ph.querySelector('.fam-offer [data-famo="plain"]');if(b)gsTouch(b)}
function mxFirstFav(){return D.wall.pois.filter(function(p){return typeof mineWalkable==="function"&&mineWalkable(p.id)}).slice(0,2).map(function(p){return p.id})}
var MX_ROWS=[
  {id:"mx_tour",fam:"route",name:"A tour of the wall",start:function(){rtPoseAt("arched_gate");return mxExplore('[data-xproute="wall_tour"]')},live:function(){return!!(ui.route&&ui.route.id==="wall_tour")},sel:".wt-ball|.wtour|.gdock",send:"route"},
  {id:"mx_topic",fam:"route",name:"A topic route",start:function(){var r=rthRanked()[0];if(!r)return Promise.resolve(false);MX.topic=r.id;return mxExplore('[data-xproute="'+r.id+'"]').then(function(ok){if(!ok)rtStart(r.id,{why:"the scene"});return true})},
    live:function(){return!!(ui.route&&ui.route.id===MX.topic)},sel:".wt-ball|.wtour|.gdock",send:"route"},
  {id:"mx_story_route",fam:"route",name:"S5 · the story route",start:function(){return mxExplore('[data-xproute="ship_route"]').then(function(ok){if(!ok)rtStart("ship_route",{why:"the scene"});return true})},
    live:function(){var c=rsPlaying();return!!(c&&c.id==="ship_route")},sel:"",send:"route"},
  {id:"mx_mine",fam:"route",name:"Your own route (My list, Go)",start:function(){P.favourites=mxFirstFav();P.myRoute.order="plan";emit("favourites.changed");return Promise.resolve(mineGo({}))},
    live:function(){return!!(ui.route&&ui.route.id==="mine")},sel:".wt-ball|.wtour|.gdock|.rt-lead",send:"route"},
  {id:"mx_hunt",fam:"game",name:"Find it on the wall (the hunt)",start:function(){return mxMenu("hunt")},live:function(){return!!ui.hunt},sel:".hunt-card"},
  {id:"mx_rally",fam:"game",name:"The quiz rally",start:function(){return mxMenu("rally").then(function(ok){return ok&&mxPlain()})},live:function(){mxPlainTap();return!!(ui.rally&&ui.rally.phase!=="intro")},sel:".rl-card"},
  {id:"mx_puzzle",fam:"game",name:"Put the tiles back",start:function(){return mxExplore('[data-xpgame="puzzle"]')},live:function(){return!!ui.puzzle},sel:".pz-card"},
  {id:"mx_quest",fam:"game",name:"Fun's quest (the lost tiles)",aud:"fun",only:"fun",start:function(){return mxMenu("quest")},live:function(){return!!ui.quest},sel:""},
  {id:"mx_sort",fam:"game",name:"The timeline sort",start:function(){return mxMenu("sort")},live:function(){return!!ui.sort},sel:".srt-card"},
  {id:"mx_guess",fam:"game",name:"Guess the year",start:function(){return mxMenu("guess")},live:function(){return!!ui.guess},sel:".tg",send:"clock",twoAct:function(){if(ui.tc)tcTap(0.9)}},
  {id:"mx_pairs",fam:"game",name:"Which came first? (Fun)",aud:"fun",only:"fun",start:function(){return mxMenu("pairs")},live:function(){return!!ui.pairs},sel:".tg"},
  {id:"mx_today",fam:"game",name:"Where is this today? (the rally's question)",start:function(){return rallyStart("the scene",{n:1,at:"today:cais_sodre"})?mxPlain():Promise.resolve(false)},live:function(){mxPlainTap();return!!(ui.rally&&ui.rally.phase!=="intro")},sel:".rl-card"},
  {id:"mx_acts",fam:"moment",name:"The acts (the city through time on the wall)",start:function(){return mxMenu("mo:through_time").then(function(ok){if(!ok)wmStart(momentById("through_time"),{way:"wall",why:"the scene"});return mxOnWall()})},
    live:function(){return!!(G.scene&&G.scene.sc&&G.scene.sc.id==="quake1755"&&MX.played)},sel:".ws-top|.mainc",send:"event"},
  {id:"mx_day",fam:"moment",name:"A day in 1700",start:function(){return mxMenu("mo:day1700").then(function(ok){if(!ok)wmStart(momentById("day1700"),{why:"the scene"});return mxOnWall()})},
    live:function(){return!!(G.scene&&G.scene.sc&&G.scene.sc.moment==="day1700"&&MX.played==="day1700")},
    /* item 204: the show drives the day's looks (Classic: the whole day at 8x; each hour's look drawn on the wall, Night with its floor) */
    check:function(x){if(G.scene)G.scene.speed=8;var seen={},A=axisOf("day");return twUntil(function(){var d=TD.drawn;if(d){var h=A.stops[timeStop(A,timeState().day)].id,k=Math.max(d.ka||0,d.kb||0);if(!seen[h]||k>seen[h].k)seen[h]={k:Math.round(k*100)/100,look:d.ka>=d.kb?d.a:d.b,floor:!!d.floor}}return!!(seen.night&&seen.night.k>0.9)||!G.scene},40000).then(function(){x.looks=seen;
      var miss=["dawn","dusk","night"].filter(function(h){return!seen[h]||!(seen[h].k>0.3)});return miss.length?"the day's looks did not show at "+miss.join(", ")+" ("+JSON.stringify(seen)+")":seen.night.floor?"":"the night showed without its floor"})},sel:".ws-top|.mainc",send:"event"},
  {id:"mx_reel",fam:"moment",name:"A reel (a story like a film)",start:function(){return Promise.resolve(!!storyPlay((D.wall.stories[0]||{}).id,{way:"film",by:"the scene"}))},live:function(){return!!(G.story&&G.story.way==="film")},sel:""},
  {id:"mx_shelf",fam:"moment",name:"A story from the shelf",start:function(){return mxExplore("[data-xpstory]")},live:function(){return!!G.story},sel:""}];
/* the detour each family meets, and its return */
function mxDetour(row){var d={};
  if(row.fam==="route"){var other=row.id==="mx_tour"?(rthRanked()[0]||{}).id:"wall_tour",me=rsPlaying();d.me=me&&me.id;if(!other||!me)return Promise.resolve("no other route to switch to");
    rtStart(other,{why:"the scene"});return twUntil(function(){return!!ph.querySelector('[data-rsw="yes"]')},3000).then(function(ok){if(!ok)return"the Butterfly did not ask before switching";gsTap('[data-rsw="yes"]');
      return twUntil(function(){return ui.route&&ui.route.id===other},4000)}).then(function(ok){if(typeof ok==="string")return ok;if(!ok)return"Switch did not start the other route";d.stack=(ui.routeStack||[]).map(function(x){return x.id});
      if(d.stack.indexOf(d.me)<0&&!(ui.routeHeld&&ui.routeHeld.id===d.me))return"the first route was not kept (stack "+d.stack+")";rtEndRoute("the scene");if(G.on)stopTour();
      return gsWait(400).then(function(){rtContinue(d.me);return twUntil(function(){var c=rsPlaying();return!!(c&&c.id===d.me&&c.kind!=="held")},5000)}).then(function(ok2){return ok2?"":"Continue did not bring the first route back"})})}
  if(row.fam==="game")return mxMenu("view").then(function(ok){if(!ok)return"the ✦ menu has no Ask about the view over the game";return twUntil(function(){return overlayOn("ask")},2000)}).then(function(r){if(typeof r==="string")return r;if(!r)return"Ask about the view did not open";
    setOverlay("ask",false);renderPhone(false);return gsWait(400).then(function(){return row.live()?"":"the game ended when Ask closed"})});
  var p=D.wall.pois.filter(function(x){return x.id==="twin_tower_church"})[0]||D.wall.pois[0];tapOpen(p.id);return gsWait(500).then(function(){tapClose();return gsWait(400)}).then(function(){return row.live()?"":"the moment ended when a place was tapped"})}
/* one cell */
function mxCell(row,col){MX.cur=row.id+"|"+col.id;var e0=MX.errs.length,res=function(v,why,x){MX.cur=null;var errs=MX.errs.slice(e0);if(v==="works"&&errs.length){v="breaks";why="a page error: "+errs[0]}var c={v:v,why:why||"",x:x||null};(MX.table[row.id]=MX.table[row.id]||{})[col.id]=c;return c};
  mxBase(row);if(row.only&&col.aud&&col.aud!==row.only)return Promise.resolve(res("n/a",AUDN[row.only]+"'s only"));
  if(col.two&&!row.send)return Promise.resolve(res("n/a","the session does not carry it at 80 % (P10.12 shares the time, scenes and shows, the loupe's finds and the route's state)"));
  if(col.set)col.set();if(col.time){setTime("years",stopIndex("years","rebuild"),"visitor");var DA=axisOf("day");if(DA)setTime("day",Math.max(0,stopIndex("day","night")),"visitor")}
  if(col.two){D.app.shared.on=true;SP.log=[]}
  var x={};MX.menuWhy="";return Promise.resolve(row.start()).then(function(ok){if(MX.menuWhy)return MX.menuWhy;if(ok===false)return"its control was not there";return twUntil(row.live,12000).then(function(l){return l?"":"it did not start"})}).then(function(why){if(why)return why;
      return gsWait(900).then(function(){var s=mxShown(row.sel);if(s)return s;x.len=lengthNow();x.aud=audienceNow();
        if(col.detour)return mxDetour(row);if(col.two){if(row.twoAct)row.twoAct();return gsWait(row.twoAct?1500:0).then(function(){x.sent=SP.log.map(function(m){return m.out}).join(",");return SP.log.some(function(m){return m.out===row.send})?"":"nothing of kind "+row.send+" went to the other phone ("+x.sent+")"})}
        if(col.time){x.years=timeYear("years",timeState().years);return row.live()?"":"it stopped at a moved time"}if(col.id==="classic"&&row.check)return row.check(x);return row.live()?"":"it stopped on its own within a second"})}).then(function(why){
      mxStopAll();return gsWait(300).then(function(){if(why)return res("breaks",why,x);var left=!mxIdle()?"something still playing after its end":ui.tc?"the time control left open":ph.querySelector(".rs-ask,.tg,.hunt-card,.pz-card,.srt-card,.rl-card")?"its card left on the phone":"";
        D.app.shared.on=false;return left?res("breaks",left,x):res("works","",x)})})}
/* the row's scene: every column in turn; ok when no cell breaks */
function mxRow(row){var out=[],i=0;return new Promise(function(done){(function nx(){if(i>=MX_COLS.length){mxBase(row);P.profile.audience="expert";emit("profileChanged","audience");done(out);return}var col=MX_COLS[i++];
  mxCell(row,col).then(function(c){out.push(col.id+":"+c.v+(c.why?" ("+c.why+")":""));nx()},function(e){(MX.table[row.id]=MX.table[row.id]||{})[col.id]={v:"breaks",why:"threw: "+e.message};out.push(col.id+":breaks (threw "+e.message+")");nx()})})()})}
MX_ROWS.forEach(function(row){AGSCENES.push({id:row.id,where:"wall",label:"The matrix (P10.13) · "+row.name+": every column (the four looks, Fun, Classic, Expert, Quick, Calm, Reduce Motion, text L, a detour and back, time moved, two phones)",
  q:T("nothing: starts "+row.name+" from its control once for each column of the matrix","nada: começa "+row.name+" pelo seu controlo uma vez por cada coluna da matriz"),
  expect:T("Each cell works (it starts, its part sits inside the phone, it runs and ends leaving nothing behind) or is n/a with its reason.","Cada célula funciona (começa, a sua parte cabe no telemóvel, corre e acaba sem deixar nada para trás) ou é n/a com a razão."),
  setup:function(){ctsSetup();MX.k={aud:P.profile.audience,len:P.profile.length,style:P.profile.style,mode:P.profile.mode,text:P.profile.text,fav:P.favourites.slice(),ints:(P.profile.interests||[]).slice(),sh:D.app.shared.on}},
  act:function(){return mxRow(row).then(function(out){var k=MX.k||{};P.profile.style=k.style;P.profile.mode=k.mode;P.profile.text=k.text;P.profile.length=k.len||"classic";P.favourites=k.fav||[];P.profile.interests=k.ints||[];D.app.shared.on=k.sh;P.profile.audience=k.aud||"expert";emit("profileChanged","audience");
    var br=out.filter(function(s){return/:breaks/.test(s)});return ctsPut([br.length===0,(br.length?br.length+" breaks: "+br.join("; ")+" · ":"")+out.length+" cells: "+out.map(function(s){return s.split(" (")[0]}).join(", "),{cells:MX.table[row.id]}])})}})});
