/* The wall through time (round B1, calls 178, 181; study _4.8 W3, §5.1, §5.3; the rules: world/time-plan.js): the wall's readers of
   its one clock, and the When tags on content, each at its own home:
   - W3, the city grows: while the time control is open or the wall's time is away from home, each place's marker follows placeAt at the
     wall's year: before its first Built year it hides (Marker Config › Markers › Through time: Hide · Ghost · Always shown), at its
     Built year it pops in (Calm and Reduce Motion: a fade), at the scene's year (1755) a damaged or lost place shows its condition, and
     after its Lost year it takes the Lost look (Hollow: an outline, dashed, no fill; or Faded) with "Lost in 1755" by its name. At home
     with the control closed, the markers are as painted (as before). The tour's told place is never hidden (its pointer wins). The
     damage rings and badges stay on at every date, a foreshadowing (round B2, call 184 b); what follows the date is the place's real
     representation: its marker, its 3D model on the wall (media/model.js asks life.timeWait), its region's pictures (world/wall-acts.js)
     and its uses on the wall;
   - the guide: the city growing (once a control's session, as the first place appears) and a lost place (as the first turns Lost);
   - the cue Time and date: a use cued so plays while its When fits the wall's time (world/wall-life.js asks whenFits);
   - Dusk is the Day axis's stop: while the Dusk moment plays, the Day axis is at dusk (by the moment), then home;
   - the When rows: 3.3.1 a place's Lost (beside Built, editor/world-rows.js), a use's When (its cue's row), a block's and a story row's
     When (beside Shown and Topics: the data only, the card reads it later), a record's Depicts (Library › All media).
   Unity: MarkerPresenter's time layer (over the LOD's show and hide) reading PlaceTimeRule; EffectCue Time and date reading TimeTag.Fits. */
/* Time's patches' own values in the world container (round V9L2): Places › 3.1.4 The wall's time › In the world; empty = the container's */
D.wall.time.patches={world:worldCell("patch")};
["tm_grow","tm_lost","tm_lost_tag","tm_lost_short"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
/* Marker Config › Markers: the wall's one mode before a place was built, and the Lost look (a mode for the wall, never per place) */
/* (80 → 100 % · The wall and Time, B1's To 100 %: several long "· until 1755" names crowded the long wall's labels) tag: the year by a lost
   place's name, Short ("–1755") with the whole words on focus (the default), Full always, or On focus only */
D.wall.timeMarkers={mode:"hide",after:"hollow",tag:"short"};
/* the self-test: the tag's form changes the words by a lost place's name on the wall (a canvas label: its words here) */
on("modelSig.sig",function(h){return sigWant(/D\.wall\.timeMarkers\.tag/)?h+"#tmtag:"+JSON.stringify(twlTag(1755)):h});
/* a lost place's tag: {tag (at rest), tagFocus (the place in focus)}: Short "–1755" then "until 1755" on focus; Full always; On focus only */
function twlTag(y){var full=fmt(TXT("tm_lost_tag"),y),t=D.wall.timeMarkers.tag||"short";return{tag:t==="full"?full:t==="short"?fmt(TXT("tm_lost_short"),y):"",tagFocus:full,short:t==="short"}}
var TWL_RULES={pop_s:0.45,ghost:0.3,faded:0.45};
/* each place's state at the last frame and when it changed (its pop or fade), the lines said this control session */
var TWL={st:{},at:{},from:{},said:{},ptr:""};
/* does the wall read its time now: the control open, or the time away from home */
function timeLive(){return!!ui.tc||timeAway()}
/* the marker's alpha for a state (the mode, the Lost look) */
function twlAlpha(state){var M=D.wall.timeMarkers;return state==="before"?(M.mode==="always"?1:M.mode==="ghost"?TWL_RULES.ghost:0):state==="gone"&&M.after==="faded"?TWL_RULES.faded:1}
/* a place at the wall's time, for the drawing (world.js asks it): {a (alpha), grow (the pop's size), lost (the hollow look), ring (its
   condition shows), tag (words by its name), state}; nothing while the time is not live */
function twlPlace(p,now){if(!timeLive())return;var TS=timeState(),y=timeYear("years",TS.years),pa=placeAt(p,y),st=pa.state,id=p.id,told=WORLD.told&&WORLD.told.id===id;
  if(TWL.st[id]!==st){var was=TWL.st[id];TWL.from[id]=was==null?twlAlpha(st):twlAlpha(was);TWL.at[id]=was==null?-1e9:now;TWL.st[id]=st;
    if(ui.tc&&was==="before"&&st!=="before")twlLine("tm_grow");if(ui.tc&&st==="gone"&&was&&was!=="gone")twlLine("tm_lost")}
  var to=twlAlpha(st),k=Math.max(0,Math.min(1,(now-TWL.at[id])/TWL_RULES.pop_s)),e=1-Math.pow(1-k,3),a=TWL.from[id]+(to-TWL.from[id])*e;if(k<1)WORLD.busy=true;
  var quiet=motionOf("entrance")!=="play"||motionCalm(),pop=!quiet&&TWL.from[id]<0.5&&to>=0.5&&k<1?0.4+0.6*(1+2.2*Math.pow(k-1,3)+1.2*Math.pow(k-1,2)):1;
  var tg=st==="gone"&&pa.lostIn!=null&&audienceNow()!=="fun"?twlTag(pa.lostIn):{tag:"",tagFocus:""};
  if(told)a=1;return{a:a,grow:pop,state:st,gone:st==="gone"&&D.wall.timeMarkers.after==="hollow",ring:true,ghost:st==="before"&&a>0,tag:tg.tag,tagFocus:tg.tagFocus,tagShort:!!tg.short}}
on("world.placeTime",function(p,now){return twlPlace(p,now)});
/* a place's own uses on the wall (its Wall Life) wait while it is not built yet, or once it is gone (world/wall-life.js asks) */
/* (round Time 80 %, A2: the Solemn frame) while a highlight's zoom is open the city holds still: a use plays only at a zoom stop whose
   life is on (the quiet morning) or when its own When names the zoom */
on("life.timeWait",function(o){var zn=zoomNow();if(zn&&zn.stop.life!=="on"&&!(o.u.when&&(o.u.when.zoom||Array.isArray(o.u.when)&&o.u.when.some(function(t){return t.zoom}))))return"the zoom's "+L(zn.stop.name).toLowerCase()+": the city holds still";
  if(!o.p||!timeLive())return;var st=placeAt(o.p,timeYear("years",timeState().years)).state;return st==="before"?"its place is not built yet":st==="gone"?"its place is gone":undefined});
/* a line once a control's session (the guide's, while it is free) */
function twlLine(k){if(TWL.said[k])return;TWL.said[k]=1;if(G.scene&&G.scene.saying)return;say(TXT(k),function(){},function(){})}
on("tc.opened",function(){TWL.said={}});
on("tc.closed",function(){worldKick()});
on("timeChanged",function(){worldKick();twlPointers();if(ph.querySelector("[data-m3dwall]")||timeLive())modelWallPlace()});
/* the main screen's pointers to places off the screen (world/pointing.js) follow the wall's time: a place not built yet has none; they
   are drawn again only when the set of places present changes */
on("pointers.list",function(out){if(!timeLive())return out;var y=timeYear("years",timeState().years);return out.filter(function(o){return o.tg||twlAlpha(placeAt(o.p,y).state)>=0.5})});
function twlPointers(){var y=timeLive()?timeYear("years",timeState().years):null,k=y==null?"":D.wall.pois.filter(function(p){return twlAlpha(placeAt(p,y).state)<0.5}).map(function(p){return p.id}).join();
  if(k===TWL.ptr)return;TWL.ptr=k;if(ui.view==="main"&&typeof mainPaint==="function")mainPaint()}

/* ----- Dusk: the Day axis's stop while the Dusk moment plays ----- */
on("scene.play",function(s){if(s&&s.sc&&s.sc.kind==="dusk"&&stopIndex("day","dusk")>=0)setTime("day",stopIndex("day","dusk"),"moment")});
on("scene.end",function(s){if(s&&s.sc&&s.sc.kind==="dusk")setTime("day",axisHome("day"),"home")});

/* ----- the voice registry: the city growing and a lost place, each audience ----- */
on("voice.lines",function(V){V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";[["tm_grow","the city grows"],["tm_lost","a lost place"]].forEach(function(x){V.add("world/time-wall","Through time · "+x[1]+who,V.tx(x[0]))})})});

/* ----- Editor: Marker Config › Markers › Through time (the mode and the Lost look, in place) ----- */
edPart("mk:time",function(){var none=D.wall.pois.filter(function(p){return!(p.built||[]).length}).map(function(p){return L(p.name)});
  return fo("mk:time",'Through time <span class="sub">· how the markers follow the wall\'s time: before a place was built, and once it is lost</span>',null,function(){
    return row("Before it was built",pseg("D.wall.timeMarkers.mode",["hide","ghost","always"],["Hide","Ghost","Always shown"]),"As the visitor drags back through time (the time control), a place's marker before its first Built year: hidden (the city grows as the years pass), a faint ghost, or shown as at home. One mode for the wall. A place the tour is pointing at always shows.")+
      row("Its year by the name",pseg("D.wall.timeMarkers.tag",["short","full","focus"],["Short","Full","On focus"]),"A lost place's year by its name once it is gone: Short, \"–1755\" (the whole \"until 1755\" when the place is in focus), so several lost names side by side on a long wall stay readable; Full, \"until 1755\" always; On focus, only by the place in focus.")+
      row("Once it is gone",pseg("D.wall.timeMarkers.after",["hollow","faded"],["Hollow","Faded"]),"After its Lost year (Places › the place › What it is): Hollow, an outline with no fill and \"Lost in 1755\" by its name; Faded, the marker at half strength. At the scene's year (1755) a damaged or lost place shows its condition ring.")+
      (none.length?rowRo("No year",none.join(", ")+": shown at every time","A place with no Built year (Places › the place › What it is) stands at every year."):"")})});
rowDemos(function(key){if(/^D\.wall\.timeMarkers\./.test(key))return{wall:true,wait:0,act:function(){if(!ui.tc)tcShow({host:"menu"});setTime("years",0,"editor")},ring:".tc"}});

/* ----- Editor: a place's Lost (3.3.1, beside Built: editor/world-rows.js draws it) and its presence line ----- */
function twlLostRow(p){if(placeToday(p)!=="gone")return"";var L0=placeLost(p);
  return row("Lost in",kField('data-pllost="'+esc(p.id)+'" value="'+esc(p.lostIn!=null?String(p.lostIn):"")+'" placeholder="'+esc(L0?String(L0.y):"")+'" aria-label="Lost: its year"'),"The year it was lost (its Today is Gone). Empty: the wall's scene year, "+(L0?L0.y:"none")+" (proposed). After it the marker takes the Lost look (Marker Config › Markers › Through time).")+
    rowRo("Through time",twlPresence(p),"Its presence as the visitor drags through time (the markers through time).")}
function twlPresence(p){var a=placeAt(p,0),L0=placeLost(p);return(a.built!=null?"On the wall from "+a.built:"No Built year: shown at every time")+(L0?"; lost in "+L0.y+", the Lost look after":"")}
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.pllost)return;e.stopImmediatePropagation();var p=placeById(t.dataset.pllost);if(!p)return;var v=parseInt(t.value,10);
  if(isFinite(v))p.lostIn=v;else delete p.lostIn;clearTimeout(ui.plLostT);ui.plLostT=setTimeout(function(){worldKick()},250)},true);

/* ----- Editor: a use's When (its cue Time and date: Places › the place › On the wall, and The wall › On the wall) ----- */
on("wrUseRows.after",function(h,b,u){if(u.cue!=="time")return h;var w=twlWhenPart(u,"years")||{},z=twlWhenPart(u,"zoom"),zv=z?z.zoom+"|"+(z.stops||[])[0]:"",
    zo=[["","Any moment (not tied to a zoom)"]];axisHighlights("years").forEach(function(hl){(hl.zoom&&hl.zoom.stops||[]).forEach(function(s){zo.push([hl.id+"|"+s.id,L(hl.name)+" · "+L(s.at)+" · "+L(s.name)])})});
  return h+row("When",'<span class="tm-when">'+kField('data-uwhen="'+esc(b)+'|from" value="'+esc(w.from||"")+'" placeholder="from" aria-label="When: from"')+" to "+kField('data-uwhen="'+esc(b)+'|to" value="'+esc(w.to||"")+'" placeholder="to" aria-label="When: to"')+'</span>',
    "The years it plays in (the wall's Years axis): it shows while the wall's time is between them and hides outside (empty: no limit that side). "+(w.from||w.to?"Now: "+whenWords({axis:"years",from:w.from,to:w.to})+".":"")+" Try it with the time control (✦ › Through time).")+
    // (Time, part 2) a use tagged to a zoom hour: it plays only while that zoom is open at that moment (a use of the morning)
    row("At a zoom's moment",kSelect('data-uzoom="'+esc(b)+'" aria-label="At a zoom’s moment"',zo,zv),
      "A moment of a highlight's zoom ruler (an hour of the earthquake's morning): the use plays only while the zoom shows that moment, even in the zoom's quiet. "+(z?"Now: "+whenWords(z)+".":"None: it plays at any moment its years allow."))});
/* a use's When as its parts (a years span, a zoom's moment): one tag, or a list of them every one of which must fit (whenFits) */
function twlWhenParts(u){var w=u&&u.when;return!w?[]:Array.isArray(w)?w.slice():[w]}
function twlWhenPart(u,kind){return twlWhenParts(u).filter(function(t){return kind==="zoom"?!!t.zoom:t.axis===kind})[0]||null}
function twlWhenPut(u,kind,tag){var ps=twlWhenParts(u).filter(function(t){return kind==="zoom"?!t.zoom:t.axis!==kind});if(tag)ps.push(tag);if(!ps.length)delete u.when;else u.when=ps.length===1?ps[0]:ps}
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.uwhen)return;e.stopImmediatePropagation();var q=t.dataset.uwhen.split("|"),u=twlUseAt(q[0]);if(!u)return;
  var y=Object.assign({axis:"years"},twlWhenPart(u,"years")||{}),v=String(t.value).trim();if(v)y[q[1]]=v;else delete y[q[1]];twlWhenPut(u,"years",y.from||y.to?y:null);clearTimeout(ui.uWhenT);ui.uWhenT=setTimeout(function(){worldKick()},250)},true);
ed.addEventListener("change",function(e){var t=e.target;if(!t.dataset||!t.dataset.uzoom)return;e.stopImmediatePropagation();var u=twlUseAt(t.dataset.uzoom);if(!u)return;var q=String(t.value).split("|");
  twlWhenPut(u,"zoom",q[0]&&q[1]?{zoom:q[0],stops:[q[1]]}:null);worldKick();renderAll(true)},true);
/* a use by its Editor path (D.wall.pois.<i>.world.onWall.<j> or D.wall.onWall.<j>) */
function twlUseAt(b){var m=/^D\.wall\.pois\.(\d+)\.world\.onWall\.(\d+)$/.exec(b),w=/^D\.wall\.onWall\.(\d+)$/.exec(b);return m?(D.wall.pois[+m[1]].world.onWall||[])[+m[2]]:w?(D.wall.onWall||[])[+w[1]]:null}

/* ----- Editor: a block's or a story row's When (3.3.7, beside Shown and Topics): the data only; proposed from the years in its words ----- */
function twlWhenRow(item,key){if(!item)return"";var w=item.when,pr=whenFromWords(twlItemWords(item));
  return row("When",kField('data-iwhen="'+esc(key)+'" value="'+esc(w&&w.from||"")+'" placeholder="'+esc(pr||"")+'" aria-label="When: its years"'),
    "The years it tells about (a year, a decade, c. 1500, a span): "+(w&&w.from?"its own, "+twlSpan(w.from):pr?"proposed from the years in its words, "+pr:"no year in its words")+". The card and the tour will read it beside Shown and Topics.")}
function twlSpan(d){var p=parseDate(d);return!p?"no year":p.lo===p.hi?String(p.lo):p.lo+" to "+p.hi}
/* the English words of a block or a row (its content's words, else its kind's demo words) */
function twlItemWords(item){var out=[],walk=function(o){if(!o||typeof o!=="object")return;if(typeof o.en==="string"){out.push(o.en);return}Object.keys(o).forEach(function(k){walk(o[k])})};
  walk(item.c||item.slots||null);if(!out.length&&item.kind&&typeof kindWords==="function")walk(kindWords(item,item.kind));return out.join(" ")}
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.iwhen)return;e.stopImmediatePropagation();var it=tagItem(t.dataset.iwhen)||twlRowOf(t.dataset.iwhen);if(!it)return;var v=String(t.value).trim();
  if(v)it.when={axis:"years",from:v,to:v};else delete it.when},true);
function twlRowOf(ref){var m=/^r:(.+)$/.exec(ref);return m?(D.poi.story||[]).filter(function(r){return r.id===m[1]})[0]||null:null}

/* ----- Editor: a record's Depicts (Library › All media: media/library.js draws it after How we know) ----- */
function twlDepictsRow(r,i){if(r.kind!=="picture"&&r.kind!=="video")return"";var d=depictsOf(r),pr=!r.depicts&&d;
  return row("Depicts",kField('data-mldepicts="'+i+'" value="'+esc(r.depicts||"")+'" placeholder="'+esc(pr?d.date:"")+'" aria-label="Depicts: the year it shows"'),
    "The year or the span the picture shows (not when it was made: an engraving of 1757 may show 1755). "+(pr?"Proposed from "+d.from+": "+d.date+".":d?"":"None yet.")+" The build checks the labels: a picture of a year before "+TIME_RULES.today_from+" is never labelled Today.")}
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.mldepicts)return;e.stopImmediatePropagation();var r=D.media[+t.dataset.mldepicts];if(!r)return;var v=String(t.value).trim();if(v)r.depicts=v;else delete r.depicts},true);
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("time.grows",{cls:"remark",priority:10,pace:"once",name:"The city grows; the first lost place (once)",node:"6.4",unity:"TimeWallRule"});
