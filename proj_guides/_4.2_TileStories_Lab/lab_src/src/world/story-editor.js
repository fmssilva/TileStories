/* The stories in the Editor (round B3, _4.9 §5.6: each thing at its lowest owner, edited in place, no per-field override button):
   - Places › the POI › 7 Card › the Story block (a story of one place): its story rows in place (Kind, How sure, Hook, Teller, The end and
     Look up), the passive lines (Plays in … at Quick · … at Normal · … at Deep; Reached from: …; Ready or its problems) and Try (On the
     wall · Like a film); each row of its page (a beat) gains When, Frame, On the wall, Disputed, Find and its length (from Quick, Normal,
     Deep only) beside its Shown.
   - Experiences › 6.4 Stories (a list node, an accordion: the collapsed rows are the list): first "Automatic · from the cards" (every
     card's Story block is a story: each with Edit in its card ›), then the stories across places (S1), each its rows and its beats in place.
   - Guide › 7.2 The tour › Stories: the story words (Aa in place, owner gt:stories).
   Count the clicks: a card's story is a reel with zero clicks (▶ Watch on its card); a kind and a hook are two fields in place.
   Unity: the StoryDefinition inspector (the Story block's foldout on the card, the 6.4 list), StoryBeat's serialised rows. */
["D.poi.card.*.c.story.hook","D.poi.card.*.c.story.end.line","D.poi.card.*.c.story.end.look"].forEach(function(p){scopeDeclare(p,"words")});
COMP["exp:stories"]=["Experiences","Stories"];
ui.storyEd=null;
var STE_KINDS=[["history","History"],["legend","Legend"],["curiosity","Curiosity"],["imagined","Imagined"]],STE_SURE=[["high","High"],["medium","Medium"],["low","Low"]],
  STE_LEN=[["","From Quick"],["classic","From Normal"],["deep","Deep only"]];
/* a beat's editable records present (an empty When, Frame, Find: nothing set, read as none), so a row's control writes into them */
function steFields(B){B.when=B.when||{};if(!B.frame)B.frame={};B.find=B.find||{};return B}
/* the passive lines of a story: its seconds at each length (the scope bar's audience), where it is reached from, whether it is ready */
function steLens(sto){var c=stCtx();return["quick","classic","deep"].map(function(k){var p=storyPlan(sto,Object.assign({},c,{len:k}));return Math.round(p.len_s)+" s at "+(k==="classic"?"Normal":k.charAt(0).toUpperCase()+k.slice(1))+" ("+p.beats.length+" beats)"}).join(" · ")}
function steReach(sto){return storyReach(sto).map(function(r){var p=r.place&&placeById(r.place);return r.kind==="card"?"the card of "+(p?L(p.name):r.point):r.kind==="list"?(r.auto?"Experiences › 6.4 (Automatic)":"Experiences › 6.4"):
  r.kind==="scene"?"the earthquake's acts ("+r.acts.join(", ")+")":r.kind==="finale"?"the finale's Tell me the story (Expert)":r.kind==="moment"?"the show's part "+r.parts.join(", ")+(r.offer?" (its end offer)":""):
  r.kind==="suggest"?"the ✦ menu's A story here":"the guide's offer at "+(p?L(p.name):r.place)}).join(" · ")}
function steReady(sto){var pr=storyProblems([sto]);return pr.length?pr.map(function(x){return x.replace(/^Story [^:]*: /,"")}).join(" · "):"Ready: every beat points at the wall, its kind and labels set"}
/* a story's own rows: b the path of its story fields (the card's c.story, or the 6.4 story itself) */
function steStoryRows(sto,b){var E=sto.end||{};return rowRo("Plays in",steLens(sto),"The guide's pace (about 2.5 words a second) and its pauses, for the scope bar's audience: Quick within Normal within Deep (each beat's length tag).")+
    row("Kind",pseg(b+".kind",STE_KINDS.map(function(x){return x[0]}),STE_KINDS.map(function(x){return x[1]})),"Its honesty label (H1), on the caption and the reel: History, Legend, Curiosity or Imagined (a made-up person in real places, the show's people). A legend and an imagined story open with the guide's line saying so. The build fails a story with no kind.")+
    row("How sure",pseg(b+".sure",STE_SURE.map(function(x){return x[0]}),STE_SURE.map(function(x){return x[1]})),"How we know (the label's tap): how sure the sources are; with its sources and the beats marked People say.")+
    row("Hook",kWords(pv(b.replace(/^@/,"")+".hook")||T("",""),function(l){return'data-path="'+b.replace(/^@/,"")+'.hook.'+l+'"'}),"The question first (a dramatic question, 10 s): said before the first beat. Fun's and Expert's words with the scope bar.")+
    rowRo("Teller","The guide"+((sto.beats||[]).some(function(x){return x.teller&&x.teller.who})?" · a cameo beat hands over (its label: as he might have said)":""),"The guide tells every story; one beat may hand over to a cameo (a written line with a prop, never an AI likeness, never a free-form character). The cameo speaks in the cameo voice (Guide › 7.1 › Voice and guide) and the guide wears its prop while it speaks (7.1 › Look › Props).")+
    row("The end",pseg(b+".end.kind",["none","question","myth","offer"],["None","A question (Fun: tell it back)","Myth or fact","An offer"]),"After the last beat: a light question (Expert; Fun tells it back to a grown-up), myth or fact (a legend's claim, the visitor picks Myth or Fact, then the verdict: F10 a), an offer (S4: the show's square part, labelled Added by the app), or none. Quick never ends on an ask; never two stories in a row end on one (6.0 › Stories). Then Look up.")+
    (E.kind&&E.kind!=="none"?row(E.kind==="myth"?"Its claim":"Its words",kWords(E.line||T("",""),function(l){return'data-path="'+b.replace(/^@/,"")+'.end.line.'+l+'"'}),E.kind==="myth"?"The claim the visitor judges (“Myth or fact: …?”), Fun's and Expert's with the scope bar.":"The end's line (Fun's and Expert's with the scope bar).",true):"")+steEndRows(E,b)+
    row("Look up",kWords(E.look||T("",""),function(l){return'data-path="'+b.replace(/^@/,"")+'.end.look.'+l+'"'}),"Said as the story gives the wall back (the reel's last beat sends the visitor to the real wall); empty: the shared Look up (Guide › 7.2 › Stories).")+
    rowRo("Reached from",steReach(sto),"Derived, never typed (_4.9 §5.4): its places' cards, 6.4, the scene or show it uses, the finale, the ✦ menu and the guide's offer at its first place (the one pace).")+
    rowRo("Ready",steReady(sto),"The build's check (world/story-plan.js storyProblems): a kind, How sure, every beat pointing at the wall, at most one choice, cameo and question, a cameo labelled.")+
    row("Try",'<button class="ubtn sm" type="button" data-sttry="wall|'+esc(sto.id)+'">▶ On the wall</button> <button class="ubtn sm" type="button" data-sttry="film|'+esc(sto.id)+'">▶ Like a film</button>',"Plays it now on the preview phone, for the scope bar's visitor.")}
/* a beat's rows: p the path of its beat fields (a card row's beat, or a 6.4 beat), B those fields, place its place */
function steBeatRows(p,B,place,lenPath){var pl=placeById(place),A=axisOf("years"),parts=pl?((pl.world.parts||[]).map(function(q){return[q.key,L(q.name)]}).concat((pl.world.shapes||[]).map(function(q){return[q.key,q.name]}))):[],
    uses=pl?(pl.world.onWall||[]).map(function(u){return[u.id,u.name]}):[],w=B.when||{},h=w.stop?axisHighlights(A).filter(function(x){var sp=hlSpanV(A,x);var i=stopIndex(A,w.stop);return i>=sp.v0-0.01&&i<=sp.v1+0.01})[0]:null;
  // (P10.13, the seam with the time's zoom: a beat at a stop inside a highlight gets its zoom record {id, stop}, so "Its moment" writes a
  // field that exists; "" is no moment, as story-plan.js reads it)
  if(h&&B.when&&!(B.when.zoom&&B.when.zoom.id===h.id))B.when.zoom={id:h.id,stop:""};
  return row("When",psel(p+".when.stop",[["","As the wall is (its act's stop, if any)"]].concat(A?A.stops.map(function(x){return[x.id,x.date+" · "+L(x.name)]}):[])),"The wall's time while it is told (B1): the years sweep to it (its pictures, markers and model follow); empty: the wall as it is, or its act's stop.",true)+
    (h?row("Its moment",psel(p+".when.zoom.stop",[["","None"]].concat(h.zoom.stops.map(function(x){return[x.id,L(x.at)+" · "+L(x.name)]}))),"A stop of the highlight's zoom ruler (the scene's still it shows).",true):"")+
    (B.frame&&B.frame.box_cm?rowRo("Frame","a frame on the wall, "+B.frame.box_cm.x0+"-"+B.frame.box_cm.x1+" × "+B.frame.box_cm.y0+"-"+B.frame.box_cm.y1+" cm","Where to look (the reel's crop, the wall's aim): a frame in cm drawn on the wall."):
      row("Frame",psel(p+".frame.part",[["","Its place (the marker)"]].concat(parts)),"Where to look (the reel's crop, the wall's aim target): a part or shape of "+(pl?L(pl.name):"its place")+"; every beat points at the wall (the build checks it).",true))+
    row("On the wall",psel(p+".use",[["","Nothing"]].concat(uses)),"A use of its place that plays with the beat (Places › the POI › 3.3.5 On the wall).",true)+
    row("Disputed",pseg(p+".disputed",["true","false"],["People say","No"]),"The sources disagree (H2): the beat carries People say, and the guide says so before the story's first one.",true)+
    row("Find",psel(p+".find.part",[["","None"]].concat(parts)),"Before this beat the visitor finds it: aim and hold 1.2 s (the film: a tap on the picture); the ladder: a hint at 6 s, then the guide shows it at 12 s.",true)+
    row("Length",psel(lenPath,STE_LEN),"Quick within Normal within Deep: the visit lengths that tell this beat.",true)+steMediaRow(p,B,place)}

/* ----- Places › the POI › 7 Card › the Story block: its story, in place ----- */
on("cb.story",function(h,b,i){var c=b.c||{},pt=ui.m&&ui.m.poi||"painting";if(!c.story)return h+row("Its story",'<button class="ubtn sm" type="button" data-stmake="'+i+'">Give it a kind</button>',"Every Story block is a story: its rows are the beats. A kind (and How sure) makes it ready.");
  var sto=storyOf("card:"+pt);return h+(sto?fo("cbs:"+b.id,'Its story <span class="sub">· '+esc(TXT("st_kind_"+(sto.kind||"history")))+' · '+sto.beats.length+' beats</span>',null,function(){var E=c.story.end=c.story.end||{kind:"none"};return steStoryRows(sto,"D.poi.card."+i+".c.story")},3):"")});
/* each row of the page (a beat): its beat rows under its Shown */
on("sr.beat",function(h,r,i){if(r.kind==="heading")return h;r.beat=r.beat||{};var pt=ui.m&&ui.m.poi||"painting",B=steFields(r.beat);
  return h+'<div class="sub2">The beat (its story on the wall and in the reel)</div>'+steBeatRows("D.poi.story."+i+".beat",B,storyPointPlace(pt),"D.poi.story."+i+".beat.len")});
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-stmake],[data-sttry]");if(!t)return;e.preventDefault();e.stopPropagation();
  if(t.dataset.stmake!=null){var b=D.poi.card[+t.dataset.stmake];b.c=b.c||{};b.c.story={kind:"history",sure:"medium",teller:"guide",end:{kind:"none"}};renderAll(true);return}
  var q=t.dataset.sttry.split("|");if(G.on)stopTour();if(LAB.wall!=="lisbon")setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);storyPlay(q[1],{way:q[0],by:"the Editor's Try"})},true);

/* ----- Experiences › 6.4 Stories (a list: Automatic first, then each story across places) ----- */
function steCur(){var id=ui.storyEd;return id==="auto"?"auto":(D.wall.stories||[]).filter(function(x){return x.id===id})[0]||(D.wall.stories||[])[0]||"auto"}
edList("exp:stories",function(){var cur=steCur(),cards=storyList().filter(function(x){return x.home==="card"});
  return[{fo:"sty:auto",title:"Automatic · from the cards",sub:"every place's Story block is a story",count:cards.length+(cards.length===1?" story":" stories"),cur:cur==="auto"}].concat((D.wall.stories||[]).map(function(x){var sto=storyOf(x.id);
    return{fo:"sty:"+x.id,title:L(x.name),sub:TXT("st_kind_"+x.kind)+" · "+storyPlaces(sto).length+" places",count:(x.beats||[]).length+" beats",cur:cur!=="auto"&&cur.id===x.id}}))});
ed.addEventListener("toggle",function(e){var d=e.target,id=d.dataset&&d.dataset.fo;if(!id||id.indexOf("sty:")!==0||!d.open||edQuiet(d))return;var sid=id.slice(4);
  Object.keys(ui.op).forEach(function(k){if(k.indexOf("sty:")===0&&k!==id)ui.op[k]=false});ui.op[id]=true;var cur=steCur();if((cur==="auto"&&sid==="auto")||(cur!=="auto"&&cur.id===sid))return;ui.storyEd=sid;renderAll(false)},true);
edPart("exp:story",function(){var cur=steCur();
  if(cur==="auto")return note("Every place's Story block is a story (zero clicks): its rows are the beats, its block holds its kind, hook and end. Edit each in its card.")+
    storyList().filter(function(x){return x.home==="card"}).map(function(x){var p=placeById(x.place);return refRow((p?L(p.name):x.point)+"'s story",(TXT("st_kind_"+(x.kind||"history")))+" · "+x.beats.length+" beats · "+steLens(x).split(" · ")[1],'data-gonode="3.3.7|cb:'+esc(x.block)+'"',"Edit in its card","Its home is Places › "+(p?L(p.name):x.point)+" › 7 Card › its Story block (open that place first).")}).join("");
  var i=D.wall.stories.indexOf(cur),b="D.wall.stories."+i,sto=storyOf(cur.id);cur.end=cur.end||{kind:"none"};
  return row("Its name",kWords(cur.name,function(l){return'data-path="'+b+'.name.'+l+'"'}),"The story's name on the reel, the caption and How we know.")+steStoryRows(sto,b)+
    (cur.beats||[]).map(function(B,j){var bp=b+".beats."+j,w=storyBeatWhere(B,sto);B.tags=B.tags||{};steFields(B);
      return fo("stb:"+cur.id+":"+B.id,fmtNum(j+1)+'. <b>'+esc(B.how?"How we know":B.teller&&B.teller.who?L(B.teller.who):B.branch?"A branch: "+L(B.pick||T("","")):"The guide")+(B.link?" → "+rtName(B.link):"")+'</b> <span class="sub">· '+esc(storyBeatLine(B,stCtx()).slice(0,56))+'…'+(B.act?" · act "+B.act.key:"")+(w?" · "+w.by:"")+'</span>',null,function(){
        return row("Its line",kWords(B.line||T("",""),function(l){return'data-path="'+bp+'.line.'+l+'"'}),"What the guide (or the cameo) says, 15-35 words; Fun's and Expert's with the scope bar.")+steLinkChoice(cur,B,j,bp)+
          (B.act?rowRo("An act","the earthquake's "+B.act.key+" (by reference: the act's own pictures and label, the wall's time at its stop)","A beat points at an act or a show's part by reference (D11): it never copies it."):"")+
          stePlaceRow(cur,B,j,w)+steBeatRows(bp,B,(B.frame&&B.frame.place)||w&&w.place||"",bp+".tags.len")+steOrderRow(cur,B,j)},4)}).join("")+
    row("",'<button class="ubtn sm" type="button" data-stbeat="add|'+esc(cur.id)+'">+ Add a beat</button>',"A new beat at the story's end, at the last beat's place: then its line, its place and its When. One Undo step.")});
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.stories\\.|D\\.poi\\.card\\.\\d+\\.c\\.story\\.|D\\.poi\\.story\\.\\d+\\.beat\\.|"));
/* each row's demo: its story told on the preview phone (the way of its Try: the film) */
rowDemos(function(key){var m=/^D\.wall\.stories\.(\d+)\./.exec(key),id=m?(D.wall.stories[+m[1]]||{}).id:/^D\.poi\.(card\.\d+\.c\.story|story\.\d+\.beat)\./.test(key)?"card:"+(ui.m&&ui.m.poi||"painting"):/^tx:st_/.test(key)?"s1_pombal":"";
  if(id)return{wall:true,wait:0,act:function(){if(G.on)stopTour();if(LAB.wall!=="lisbon")setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);storyPlay(id,{way:"film",by:"the Editor's demo"})},ring:".st-reel|.st-cap"}});

/* ----- (decision pass, step 1) a 6.4 beat in place: its place (a picker), Move earlier / Move later, Remove; + Add a beat. The story's
   dilemma moves as one (its beat and its two branches); a branch moves and goes with its beat. Each one Undo step (the Editor's one write
   point). Unity: StoryDefinition's beats list (ReorderableList: add, remove, drag), the place an ObjectField of the wall's places ----- */
/* the story's beats in units: a beat, or a dilemma's beat with its two branches */
function steUnits(sto){var bs=sto.beats||[],br={};bs.forEach(function(b){if(b.choice){br[b.choice.a]=1;br[b.choice.b]=1}});var u=[];
  bs.forEach(function(b){if(br[b.id])return;var g=[b];if(b.choice)bs.forEach(function(x){if(x.id===b.choice.a||x.id===b.choice.b)g.push(x)});u.push(g)});return u}
function steBranch(sto,B){return(sto.beats||[]).some(function(b){return b.choice&&(b.choice.a===B.id||b.choice.b===B.id)})}
/* the beat's place: a picker of the wall's places (its marker frames it; Frame then picks one of its parts); a beat placed by an act, a
   show's part, a use, a spot or a frame in cm says where its place comes from */
function stePlaceRow(sto,B,j,w){var by=w&&w.by||"";if(by==="act"||by==="moment"||by==="use"||by==="spot"||by==="box")return rowRo("Its place",(w.place?L((placeById(w.place)||{}).name||w.place):"none")+" · from its "+({act:"act",moment:"show's part",use:"use",spot:"today's spot",box:"frame on the wall"})[by],"This beat's place comes from what it points at; pick a place to frame its marker instead.");
  var cur=B.frame&&B.frame.place||"",opts=[["","None yet (pick one: every beat points at the wall)"]].concat(D.wall.pois.filter(function(p){return!p.soon}).map(function(p){return[p.id,L(p.name)]}));
  return row("Its place",kSelect('data-stplace="'+esc(sto.id)+'|'+j+'" aria-label="Its place"',opts,cur),"Where on the wall the beat is told: the guide points there, the wall's aim and the reel's crop frame it (Frame picks one of its parts). A new place clears a part of the old one.",true)}
function steOrderRow(sto,B,j){if(steBranch(sto,B))return rowRo("Order","moves with its dilemma's beat","A branch of the dilemma moves and goes with the beat that asks it.");
  var us=steUnits(sto),k=us.findIndex(function(g){return g[0]===B}),btn=function(act,lab,dis){return'<button class="ubtn sm" type="button" data-stbeat="'+act+'|'+esc(sto.id)+'|'+esc(B.id)+'"'+(dis?" disabled":"")+'>'+lab+'</button>'};
  return row("Order",btn("up","&#8593; Move earlier",k<=0)+" "+btn("down","&#8595; Move later",k<0||k>=us.length-1)+" "+btn("del","Remove this beat",false),"Its place in the telling (a dilemma moves as one). Remove takes the beat away"+(B.choice?", with its dilemma's two branches":"")+". One Undo step each.",true)}
/* the moves themselves (pure on the story's beats) */
function steMove(sto,id,dir){var us=steUnits(sto),k=us.findIndex(function(g){return g[0].id===id}),t=k+dir;if(k<0||t<0||t>=us.length)return false;var x=us[k];us[k]=us[t];us[t]=x;sto.beats=[].concat.apply([],us);return true}
function steRemove(sto,id){var B=storyBeatById(sto,id);if(!B||steBranch(sto,B))return false;var gone=[id].concat(B.choice?[B.choice.a,B.choice.b]:[]);sto.beats=sto.beats.filter(function(x){return gone.indexOf(x.id)<0});return true}
/* a new beat at the end: at the place of the last beat that has one (else the wall's first place), its id the story's own pattern */
function steLastPlace(sto){var s=storyOf(sto.id),bs=sto.beats||[];for(var i=bs.length-1;i>=0;i--){var w=storyBeatWhere(bs[i],s);if(w&&w.place)return w.place}return(D.wall.pois[0]||{}).id||""}
function steAdd(sto){var bs=sto.beats||(sto.beats=[]),last=bs[bs.length-1],pre=(/^([a-z]+)\d+$/i.exec(last&&last.id||"")||[0,"b"])[1],n=bs.length+1,place=steLastPlace(sto);
  while(bs.some(function(x){return x.id===pre+n}))n++;var B={id:pre+n,line:T("",""),frame:{place:place},tags:{}};bs.push(B);return B}
ed.addEventListener("change",function(e){var t=e.target;if(!t.dataset||t.dataset.stplace==null)return;e.stopPropagation();var q=t.dataset.stplace.split("|"),sto=(D.wall.stories||[]).filter(function(x){return x.id===q[0]})[0],B=sto&&sto.beats[+q[1]];if(!B)return;
  B.frame=B.frame||{};var was=B.frame.place||"";B.frame.place=t.value;if(t.value!==was)delete B.frame.part;if(!t.value)delete B.frame.place;renderAll(true)},true);
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-stbeat]");if(!t)return;e.preventDefault();e.stopPropagation();var q=t.dataset.stbeat.split("|"),sto=(D.wall.stories||[]).filter(function(x){return x.id===q[1]})[0];if(!sto)return;
  if(q[0]==="add"){var B=steAdd(sto);Object.keys(ui.op).forEach(function(k){if(k.indexOf("stb:"+sto.id+":")===0)ui.op[k]=false});ui.op["stb:"+sto.id+":"+B.id]=true;renderAll(true);return}
  if(q[0]==="up"||q[0]==="down"){if(steMove(sto,q[2],q[0]==="up"?-1:1))renderAll(true);return}
  if(q[0]==="del"&&steRemove(sto,q[2]))renderAll(true)},true);
/* round P10.11 (_4.9 §5.1, P3, F9): a 6.4 beat's Link (before a stop: the line said while the guide walks there; a story route's stops are
   its links) and the story's one Choice (a dilemma: two branch beats, each its pick's words, then they rejoin with the join line). Edited in
   place; the passive lines (Plays in, 6.1's Its stops) follow. At most one choice a story: Make it the dilemma moves it here */
function steLinkChoice(sto,B,j,bp){var places=D.wall.pois.filter(function(p){return p.card&&!p.soon}).map(function(p){return[p.id,L(p.name)]}),C=(sto.beats||[]).filter(function(x){return x.choice})[0];
  var h=B.branch?row("Its pick",kWords(B.pick||T("",""),function(l){return'data-path="'+bp+'.pick.'+l+'"'}),"A branch of the story's dilemma: its chip's words (the visitor picks it); it plays only when picked, then the paths rejoin.")
    :row("Link",psel(bp+".link",[["","None (a beat at its stop)"]].concat(places)),"Before a stop (T4): this beat is the link line said while the guide walks the ledge to that place, its marker pulsing. A story route's stops are its story's links, in order (6.1 › the route › Its story): the beat's length decides whether its stop is walked.",true);
  if(B.choice){var a=storyBeatById(sto,B.choice.a),b=storyBeatById(sto,B.choice.b),c=stCtx();h+=rowRo("Choice","the dilemma: “"+(a?storyWord(a.pick,c):"?")+"” or “"+(b?storyWord(b.pick,c):"?")+"”, each its own beat at once, then they rejoin","F9: one dilemma a story (the build checks it). With no pick the first branch plays after "+ST_RULES.choice_s+" s.")+
    row("Its join",kWords(B.choice.join||T("",""),function(l){return'data-path="'+bp+'.choice.join.'+l+'"'}),"Said after the branch the visitor picked: what was really there (Fun's and Expert's with the scope bar).")}
  else if(!B.branch)h+=row("Choice",'<button class="ubtn sm" type="button" data-stchoice="'+esc(sto.id)+'|'+j+'">'+(C?"Make it the dilemma":"Add the dilemma here")+'</button>',"F9: the story's one dilemma"+(C?" is at beat "+C.id+"; this moves it (and its two branches) here":": two branch beats are added after it, to write")+".",true);
  return h}
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-stchoice]");if(!t)return;e.preventDefault();e.stopPropagation();var q=t.dataset.stchoice.split("|"),sto=(D.wall.stories||[]).filter(function(x){return x.id===q[0]})[0];if(!sto)return;
  var B=sto.beats[+q[1]],C=sto.beats.filter(function(x){return x.choice})[0];if(!B||B===C)return;
  if(C){B.choice=C.choice;delete C.choice}else{var a={id:B.id+"a",branch:true,pick:T("",""),line:T("",""),frame:Object.assign({},B.frame||{}),tags:Object.assign({},B.tags||{})},b=Object.assign({},a,{id:B.id+"b",frame:Object.assign({},B.frame||{})});
    sto.beats.splice(+q[1]+1,0,a,b);B.choice={a:a.id,b:b.id,join:T("","")}}renderAll(true)},true);
/* the part's own mark, first in every branch of its drawing (the editor tree's once check finds the part by it) */
(function(f){ED_PARTS["exp:story"]=function(){return'<i hidden data-part-mark="exp:story"></i>'+f.apply(this,arguments)}})(ED_PARTS["exp:story"]);

/* round 80 % Stories (F10, F5, F8): the end's own rows in place (myth or fact's verdict and its words, Fun's tell it back and the Reader's
   line, the question's rally) and a beat's Media (the tile comic's panel, a library engraving, a sound bed) with Make media in place */
function steEndRows(E,b){var B=b.replace(/^@/,""),w=function(lab,k,h){return row(lab,kWords(E[k]||T("",""),function(l){return'data-path="'+B+'.end.'+k+'.'+l+'"'}),h,true)};
  if(E.kind==="myth")return row("Its verdict",pseg(b+".end.verdict",["myth","fact"],["Myth","Fact"]),"Which the claim is: the visitor's pick is right or not quite, then the verdict is said (Fun: stars for a right one).",true)+
    w("The verdict's words","answer","Said after the pick (and when none comes in 12 s): what is history and what is the legend.")+w("Tell it back (Fun)","tell","Fun only, after the verdict: the child tells a grown-up (tell it back).")+w("For the grown-up","reader","The Reader's line under Fun's tell it back.");
  if(E.kind==="question")return rowRo("The rally",E.rally?"its question joins the quiz rally once the story is heard (a point-at-it question)":"not in the rally","F10 b: the question after may join the rally's bank (Places › The wall › Questions' shape).");return""}
var STE_MEDIA_ROLES=["panel","keyframe","bed"];
function steMediaRow(p,B,place){var cur=B.media||"",recs=D.media.filter(function(r){return STE_MEDIA_ROLES.indexOf(r.role)>=0}),where=p.replace(/^@/,"");
  return row("Media",psel(p+".media",[["","None (the painting itself)"]].concat(recs.map(function(r){return["media:"+r.id,r.name]}))),"The painting first: most beats need none. A tile comic panel (the story drawn in tiles, labelled as the app's drawing), a library engraving, or a sound bed (close your eyes: the wall dims, the bed plays under the line).",true)+
    row("Make media",'<button class="ubtn sm" type="button" data-stmk="'+esc(place||"")+'|'+esc(where)+'">Make a panel ›</button>',"Make media in place, for this beat: a Story panel (the tile comic), library first (Stock), then Generate (two cheap drafts), Upload.",true)+
    (typeof mkFlow==="function"?mkFlow(where):"")}
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-stmk]");if(!t)return;e.preventDefault();e.stopPropagation();var q=t.dataset.stmk.split("|");mkOpen({home:q[0]||"ribeira_palace",kind:"panel",use:q[1]});renderAll(false)},true);
