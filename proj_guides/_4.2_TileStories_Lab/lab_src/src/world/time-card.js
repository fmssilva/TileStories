/* Time in the card (round Time 80 %, calls 178, 184; study _4.8 C1, C3, C4; C2 is Compare's own source, media/compare.js; the rules:
   world/time-plan.js timeStopOfDate, timeLitIndex, placeLifeLine): the card reads the wall's one clock, and can move it.
   - C3, the card follows the wall's time: a card opened while the wall is away from home (the ✦'s time control at 1758) keeps that time
     (the control steps aside and comes back when the card closes); under its hero a chip says In 1758 ×, the × takes the wall home;
     the guide says it once a visit;
   - C1, the Timeline joins the wall: the lit event is the one at the wall's year (blocks.js, timeLitIndex) and the strip opens on it; each
     event whose date matches a stop of the Years axis has See it on the wall: the card lowers, the time control opens and the years sweep
     there (by the card). Fun: the link is a big button; an event with no stop (1875) has none;
   - C4, the place's life line in Quick Facts (4.3 › Quick Facts › Its life line, On by default): built · lost · today on a thin rail,
     each dot a tap to that year on the wall. Fun: icons; text L: a list.
   Unity PROPOSED: CardTimeChip (a UI Toolkit chip under the HeroView, TimeState's listener), TimelineEventYearField + the event's
   SeeItOnWall button (TimeState.Glide by Card), QuickFactsBlockView's LifeLine row. */
["tm_chip","tm_chip_aria","tm_chip_line","tm_cond","tm_cond_before","tm_cond_standing","tm_cond_struck","tm_cond_ruins","tm_cond_gone","tm_seeit","tm_life","tm_life_built","tm_life_fall","tm_life_today","tm_life_line"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
var TCD={said:{}};
/* the year the wall shows as words for the chip: the stop's date (its name for today), between two stops the year */
function tcdYearWords(){var TS=timeState(),A=axisOf("years"),t=timeAt(A,TS.years);if(t.k===0||t.k===1){var s=stopOf(A,t.k===1?t.b:t.a),d=parseDate(s.date);return d&&d.now?L(s.name):s.date}return String(Math.round(timeYear(A,TS.years)))}
/* (80 → 100 %, C3) the condition line: the place in that year (PlaceTimeRule: before, standing, struck, then in ruins for the first years
   after its Lost year, gone after), "In 1758: in ruins"; "" without a place or a year */
var TCD_RULES={ruins_y:10};
function tcdCondState(p,y){var a=placeAt(p,y);return a.state==="gone"?(y-a.lostIn<=TCD_RULES.ruins_y?"ruins":"gone"):a.state}
function tcdCondHtml(){var p=tcdPlace(),A=axisOf("years");if(!p||!A)return"";var y=timeYear(A,timeState().years);if(y==null)return"";
  return'<small class="tm-cond" data-cond="'+tcdCondState(p,y)+'">'+esc(fmt(TXT("tm_cond"),tcdYearWords(),TXT("tm_cond_"+tcdCondState(p,y))))+'</small>'}
/* the chip: only while the years are away from home; the condition line under it */
function tcdChipHtml(){if(!axisOf("years")||timeState().years===axisHome("years"))return"";var w=tcdYearWords();
  return'<div class="tm-chip">'+compHtml("chip",{label:fmt(TXT("tm_chip"),w),icon:"clock",kind:"filter",attrs:' data-tmchip="1" aria-label="'+esc(fmt(TXT("tm_chip"),w)+", "+TXT("tm_chip_aria"))+'"'})+tcdCondHtml()+'</div>'}
/* (80 → 100 %, C3) the card in that year: in each section, the blocks whose When (their own, 3.3.7 › When) fits the wall's year come first,
   the others after in their order; the Story's rows the same. At home: the author's order */
function tcdFirst(list){if(!timeAway())return list;var A=axisOf("years");if(!A)return list;var fit=function(x){return!!(x&&x.when&&x.when.axis==="years"&&whenFits(x.when))};
  return list.filter(fit).concat(list.filter(function(x){return!fit(x)}))}
on("cardRuns.runs",function(runs){return timeAway()?runs.map(function(r){return{sec:r.sec,blocks:tcdFirst(r.blocks)}}):runs});
on("story.rows",function(rows){return tcdFirst(rows)});
on("cardScreen.html",function(h){var c=tcdChipHtml();if(!c)return h;var i=h.indexOf('<div class="hero"');if(i<0)return c+h;var j=h.indexOf("</div></div>",i);return j<0?h:h.slice(0,j+12)+c+h.slice(j+12)});
/* the strip opens on the lit event (the wall's year): scrolled to it once a card drawing */
on("renderPhone.after",function(){if(!timeAway())return;[].forEach.call(ph.querySelectorAll(".tlr[data-follow]"),function(st){var at=st.querySelector(".tlr__ev.is-at");if(!at)return;var pad=parseFloat(getComputedStyle(st).scrollPaddingInlineStart)||0;st.scrollLeft=Math.max(0,at.offsetLeft-st.offsetLeft-pad)});
  if(ph.querySelector("[data-tmchip]")&&!TCD.said.chip){TCD.said.chip=1;say(TXT("tm_chip_line"),function(){},function(){})}});
/* × on the chip: the wall goes home, the card redrawn */
ph.addEventListener("click",function(e){var c=e.target.closest&&e.target.closest("[data-tmchip]");if(!c)return;e.preventDefault();e.stopPropagation();feedback("tap");ui.tcBack=false;timeHome("card");renderPhone(false)},true);
/* C1: See it on the wall, on an event whose date matches a stop */
on("timeline.event",function(h,e){var id=timeStopOfDate(e[0]);if(!id)return h;var fun=audienceNow()==="fun";
  return h+compHtml(fun?"button":"chip",fun?{label:TXT("tm_seeit"),icon:"eye",kind:"tonal",size:"s",attrs:' data-tmsee="'+esc(id)+'"'}:{label:TXT("tm_seeit"),icon:"eye",kind:"suggestion",attrs:' data-tmsee="'+esc(id)+'"'})});
/* the card lowers, the control opens on the wall, the years sweep to the stop (by the card) */
function tcdSeeIt(id,v){ui.tcBack=false;goScreen("main",{stop:"closed"});renderPhone(false);if(!ui.tc)tcShow({host:"menu"});ui.tc.by="card";tcGlide(v!=null?v:stopIndex("years",id),"card");emit("tm.seeit",id)}
/* (on the document, before the Timeline block's own tap that opens its page) */
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-tmsee]");if(!b)return;e.preventDefault();e.stopPropagation();feedback("tap");tcdSeeIt(b.dataset.tmsee)},true);
/* C4: the life line (Quick Facts' option Its life line) */
function tcdPlace(){var p=typeof pointPlace==="function"?pointPlace():null;return p||(typeof comparePlace==="function"?comparePlace(ui.m&&ui.m.poi||"painting"):null)}
on("quickFacts.after",function(h){if(kopt("quick_facts","life")==="false")return h;var p=tcdPlace();if(!p)return h;var ln=placeLifeLine(p),fun=audienceNow()==="fun",big=["l","xl"].indexOf(profileNow().text)>=0,
    ic={built:"landmark",fall:"ruins",today:"pin"},w=function(d){return d.k==="today"?TXT("tm_life_today"):fmt(TXT("tm_life_"+d.k),d.y)};
  return h+'<div class="tm-life'+(big?" tm-life--list":"")+(fun?" tm-life--fun":"")+'" role="group" aria-label="'+esc(TXT("tm_life"))+'"><small class="tm-life__label">'+esc(TXT("tm_life"))+'</small><div class="tm-life__rail">'+
    ln.map(function(d){return'<button type="button" class="tm-life__dot tm-life__dot--'+d.k+'" data-tmlife="'+d.y+'">'+(fun?uiIcon(ic[d.k]):'<i aria-hidden="true"></i>')+'<span>'+esc(w(d))+'</span></button>'}).join("")+'</div></div>'});
/* a dot tapped: the wall at that year (today: the Today stop) */
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-tmlife]");if(!b)return;e.preventDefault();e.stopPropagation();feedback("tap");var y=+b.dataset.tmlife,A=axisOf("years");
  if(!TCD.said.life){TCD.said.life=1;say(TXT("tm_life_line"),function(){},function(){})}tcdSeeIt("",Math.round(timeVOf(A,y)*1000)/1000)},true);
/* the voice registry: the chip's and the life line's lines */
on("voice.lines",function(V){V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";[["tm_chip_line","the card in another year"],["tm_life_line","the life line"]].forEach(function(x){V.add("world/time-card","Time in the card · "+x[1]+who,V.tx(x[0]))})})});
/* the Editor: 4.3 › Quick Facts › Its life line's demo (the card at Full, its Quick Facts in view); 3.3.7's Timeline See it is passive */
rowDemos(function(key){if(key!=="D.card.blockDefs.quick_facts.o.life")return;return{block:"quick_facts",ring:".tm-life|.qf"}});
