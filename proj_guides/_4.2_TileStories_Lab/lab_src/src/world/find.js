/* Search (round P10.7b, call 141 a; study _4.6 S1, S10, §5.2): the one search field of the app, on Main AR (screen/main.js, floating
   over the wall) and in Explore (screen/explore.js, its suggestions in the list's place), suggesting as the visitor types.
   - The rows: the finder's (world/find-plan.js findQuery over the wall's places, sections and, when 1.3.7 says so, details), at most 5 (4 at
     text L), each the one place row (world/places.js placeRow: its picture, the name with the typed letters in bold, its category, the
     distance once the wall's scale is verified, the ♥ of My list; Coming soon's badge and no ♥), then "Ask Azu: …" last (with the camera:
     a question no place answers goes to Ask about the view). Nothing exact: Azu's no-result line, one "Did you mean …" (the typo rule),
     the Ask row.
   - The keys and the screen reader (the WAI-ARIA APG grid combobox): the field is the combobox (aria-expanded, aria-controls,
     aria-activedescendant naming the active cell); Down and Up move between the rows, Right reaches a row's ♥ (or a recent entry's ✕) and
     Left comes back, Enter picks the place (or presses the ♥), Escape closes the rows and keeps the focus in the field (a second Escape
     clears it). The popup is never in the Tab order. A polite live region, present from the start, says "4 places. 1 already in the
     list." 300 ms after the typing pauses.
   - S10: the field focused and empty shows Recent (Expert only, as 1.3.7 says: the last searches and places, each with its ✕; empty: its
     line) and Near you (with the camera: your section first, then the metres; without it: Highlights, the most important places).
     Recent stays on the phone (P.findRecent, at most 6 kept, 3 shown); Settings' Forget clears it.
   - Azu's lines (the no-result line, the Ask row's line, Recent's empty line; My list's empty line is You's): Azu says each one the first
     time it shows in a visit (findSayOnce), never over another line.
   - Hidden ids: a running game answers find.hidden with the ids its answers have (its finds' zones or find tags), and the rows leave them
     out (the games answer it in P10.7e).
   - The filters (round P10.7c, study _4.6 S4, call 141 a; Main AR): chips under the field, the wall's categories each with how many
     places the typed words find in it (several at once: a place shows if it is in any, its main category or an Also, call 147 Q1), All
     clearing them; a section is a filter too (a tap on a chapter of the map, world/wall-strip.js; its chip with ✕). The filter lasts after
     the search closes: a pill in the field names it ("Religious ✕") and the wall's markers, the pointers and the mini-map keep dimming the
     other places (findCatOk, their one reader). A chip with no place for the words greys out in its place; a filter leaving no place says
     Azu's line. 1.3.7 › Search box › Filters: Categories and sections / Categories / Sections / Off.
   - The map (round P10.7c, study _4.6.1 B5): on Main AR the popup ends with the strip (world/wall-strip.js wstFindHtml) and its loupe
     (world/wall-loupe.js); a new letter or the field cleared closes the loupe. 1.3.7 › Search box › The map: On / Off.
   State: ui.find (the field now: its host, the words, open, the active row and cell, the loupe), ui.findFilter (cats, sec: lasting while the
   visit's page lives), P.findRecent; the switches are 1.3.7's (D.app.main.search: suggest, finds, recent, map, filters). Unity (PROPOSED): SearchFieldView (a TextField), SuggestionListView (a ListView of PlaceRowView, rich-text <b>),
   RecentSearches in VisitorProfile, the screen reader through Unity's accessibility hierarchy. */
/* the field's switches (App › 1.3.7 › Search box; Unity: the Main screen's SearchBarView options): shown (at the top, on Main AR and in Explore,
   or off), the microphone, the filter button, the suggestions, what it finds, Recent, the map, the filters */
D.app.main.search={at:"top",voice:"field",filter:true,suggest:true,finds:"all",recent:true,map:true,filters:"both"};
ui.find={host:"",q:"",open:false,act:-1,cell:0,items:[],live:"",loupe:null,hold:0};ui.findSaid={};P.findRecent=[];ui.findFilter={cats:[],ints:[],fates:[],today:[],eras:[],sec:""};ui.findSheet=false;
["find_none","find_recent_empty","main_ask_line","you_empty","find_mean","find_none_filter","find_loupe_hint","find_hint","find_mic","find_mic_listen","find_mic_none","find_det_eye","find_det_show","find_det_shown",
 "find_filters","find_more","find_sheet_cats","find_sheet_ints","find_sheet_fates","find_fate_lost","find_fate_damaged","find_fate_survived","find_sheet_today","find_sheet_eras","find_today_standing","find_sheet_show","find_sheet_clear"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
/* ----- what the field finds ----- */
/* the kinds 1.3.7 › Search box › What it finds asks for (without the camera: places only, a section or a detail has no view to turn to) */
function findKinds(){var w=D.app.main.search.finds;if(!cameraOn())return["place"];return w==="places"?["place"]:w==="all"?["place","section","detail"]:["place","section"]}
/* the rows at most (4 at text L) */
function findRowsMax(){return["l","xl"].indexOf(profileNow().text)>=0?FIND_RULES.rowsL:FIND_RULES.rows}
/* Recent is offered: 1.3.7's switch, and never for Fun */
function findRecentOn(){return D.app.main.search.recent!==false&&audienceNow()!=="fun"}
/* the entries the field searches now: the authored wall's places (as the visitor's options show them), its sections and finds, the Terms'
   synonym groups; a Lab wall's points by their names */
function findEntriesNow(){if(LAB.wall!=="lisbon")return(D.wall.wallPois||[]).map(function(p,i){return findEntry({id:p.id,kind:"place",names:findTexts(p.name),order:i,level:1})});
  return findEntriesOf({places:D.wall.pois.filter(function(p){return scopeShown(p,scopeNow())}).map(function(p){return Object.assign({},p,{ints:findInts(p),fate:placeFate(p)})}),cats:D.wall.cats,plane:D.wall.plane,
    sections:wallSections().map(function(s){return{id:s.id,name:s.z.name,x0:s.x0,x1:s.x1}}),finds:(D.wall.zones||[]).filter(function(z){return z.kind==="find"}),terms:termsOf("")})}
/* a place's interests for the facets (world/visit-time.js placeInterests: its blocks' roll-up and its own picks), kept per place while
   the content and the visitor's options stay as they are (the field asks at every letter) */
var FIND_INTS={k:"",v:{}};
function findInts(p){var k=audienceNow()+"|"+langNow().lang;if(FIND_INTS.k!==k)FIND_INTS={k:k,v:{}};var c=p.id||"";if(!(c in FIND_INTS.v))FIND_INTS.v[c]=placeInterests(p);return FIND_INTS.v[c]}
on("configChanged",function(){FIND_INTS={k:"",v:{}}});
/* where the visitor stands (the camera's centre along the wall, its section) and what a game hides */
function findCtx(){var v=LAB.wall==="lisbon"?visitorAlongWall():null,x=v==null?null:v*D.wall.plane.w,s=x==null?null:wallSections().filter(function(z){return x>=z.x0&&x<z.x1})[0],h=firstAnswer("find.hidden");
  return{here:v,sec:s?s.id:"",hidden:Array.isArray(h)?h:[],kinds:findKinds(),n:findRowsMax(),filter:findFilterNow()}}
/* the field is offered (1.3.7 › Search box › Search: one switch for Main AR and Explore, round L-dup) */
function findOn(){return D.app.main.search.at!=="off"}
/* the field of this host holds words */
function findTyping(host){return ui.find.host===host&&ui.find.q.trim()!==""}
/* the field back to rest (a pick, a screen's row) */
function findReset(){var F=ui.find;F.q="";F.open=false;F.act=-1;F.cell=0;F.items=[];F.live="";F.loupe=null;if(typeof ph!=="undefined"&&ph)ph.classList.remove("ph--finding")}
/* ----- the filters (round P10.7c) ----- */
/* the lists 1.3.7 › Search box › Filters offers */
function findFilterLists(){var f=D.app.main.search.filters||"both";return{cats:f==="both"||f==="cats",sec:f==="both"||f==="sections"}}
/* the filter now: only the lists offered count (the sheet's interests and fates with the categories; 1.3.7's Off turns every one off) */
function findFilterNow(){var o=findFilterLists(),f=ui.findFilter,off=(D.app.main.search.filters||"both")==="off";
  return{cats:o.cats?(f.cats||[]).slice():[],ints:off?[]:(f.ints||[]).slice(),fates:off?[]:(f.fates||[]).slice(),today:off?[]:(f.today||[]).slice(),eras:off||!findErasOn()?[]:(f.eras||[]).slice(),sec:o.sec?f.sec||"":""}}
/* round 80 % · Play and extras (L2): the era row, Expert's (Fun hides it: words like "Manueline" mean nothing at 8), 1.3.7 › Filters › Era */
function findErasOn(){var o=D.app.main.search.eras;return(o===undefined||o===true||o==="true")&&audienceNow()!=="fun"}
function findFilterOn(){var f=findFilterNow();return f.cats.length>0||f.ints.length>0||f.fates.length>0||f.today.length>0||f.eras.length>0||!!f.sec}
/* a place's section on the wall (the last one past its end) */
function findSecOf(p){var cs=wallSections(),s=cs.filter(function(z){return p.pos.x>=z.x0&&p.pos.x<z.x1})[0]||cs[cs.length-1];return s?s.id:""}
/* the filter lets a place through (world/find-plan.js facetFilter on its categories, main and Also, its interests, its 1755 fate and its
   section): the reader of the wall's markers, the pointers, the mini-map, the search map and Explore's places. Unity (PROPOSED):
   FacetFilterRule */
function findCatOk(p){if(!p||!findFilterOn())return true;return facetFilter({catKeys:placeCats(p),ints:findInts(p),fate:placeFate(p),today:placeToday(p),eras:typeof placeEras==="function"?placeEras(p,termsOf("era")):[],sec:findSecOf(p)},findFilterNow())}
/* the filter changed: the popup in place (or the chrome, the search closed), the wall's markers dimmed again */
function findFilterChanged(){if(ui.findSheet)findSheetPaint();if(!findRepaint()){if(ui.view==="main"&&mainOn())mainPaint();else if(ui.view==="explore"&&!ui.findSheet)renderPhone(false)}worldKick();emit("find.filter")}
/* a category chip pressed (the key; "" is All: every filter off) */
function findCatToggle(k){findFacetToggle("cats",k)}
/* a facet's chip pressed (Search's chips, Explore's sheet): its value on or off, the others kept; "" every filter off */
function findFacetToggle(facet,k){var f=ui.findFilter;FACETS.forEach(function(x){if(x!=="sec"&&!Array.isArray(f[x]))f[x]=[]});if(!k){findFilterReset()}else{var l=f[facet],i=l.indexOf(k);if(i<0)l.push(k);else l.splice(i,1)}findFilterChanged()}
function findFilterReset(){ui.findFilter={cats:[],ints:[],fates:[],today:[],eras:[],sec:""}}
/* a chapter of the map pressed: its section on, or off when it was on */
function findSecToggle(id){var f=ui.findFilter;f.sec=f.sec===id?"":id;findFilterChanged()}
/* the pill's ✕: every filter off */
function findFilterClear(){findFilterReset();findFilterChanged()}
/* the filter's words: each chosen category's name, the interests', the fates', then the section's */
function findFilterNames(){var f=findFilterNow(),out=f.cats.map(function(k){return L(wallCat({category:k}).name)}).concat(f.ints.map(lensName),f.fates.map(function(k){return TXT("find_"+k)}),f.today.map(function(k){return TXT("find_"+k)}));
  if(f.sec){var z=zoneById(f.sec);if(z)out.push(L(z.name))}return out}
/* the chips under the field (Main AR): All, the section when one is on (its ✕), then each category with its symbol and its count; a chip
   with no place for the typed words greys out, in its place */
function findChipsHtml(host){host=host||"main";var o=findFilterLists(),f=ui.findFilter;if(!o.cats&&!o.sec||LAB.wall!=="lisbon")return"";var cnt=o.cats?findFacetCounts(findEntriesNow(),ui.find.host===host?ui.find.q:"",findCtx(),"cats"):{},
    chips=[compHtml("chip",{label:TXT("main_cat_all"),on:!findFilterOn(),attrs:' data-fdcat=""'})];
  if(o.sec&&f.sec){var z=zoneById(f.sec);if(z)chips.push(compHtml("chip",{label:L(z.name),on:true,attrs:' data-fdsecx="'+esc(f.sec)+'" aria-label="'+esc(nameIn(TXT("find_pill_rm"),"{0}",L(z.name)))+'"',after:uiIcon("close"),hook:"fd-secchip"}))}
  if(o.cats)D.wall.cats.forEach(function(c){var n=cnt[c.key]||0,on=f.cats.indexOf(c.key)>=0;chips.push(compHtml("chip",{label:L(c.name),value:fmtNum(n),icon:c.symbol,on:on,attrs:' data-fdcat="'+esc(c.key)+'"'+(n||on?"":' aria-disabled="true"'),hook:n||on?"":"fd-chip--none"}))});
  /* round L-dup: the row ends in More filters, the sheet (the interests, the fates, Today, the eras) */
  if(o.cats)chips.push(compHtml("chip",{label:TXT("find_more"),icon:"sliders",attrs:' data-fdsheet="open"',hook:"fd-more"}));
  return compHtml("chipRow",{layout:"scroll",hook:"fd-chips",chips:chips})}
/* the lasting pill in the closed field (Main AR and Explore): the filter's first name (and how many more), its ✕ */
function findPillHtml(){if(!findFilterOn())return"";var ns=findFilterNames(),t=ns[0]+(ns.length>1?" +"+fmtNum(ns.length-1):"");
  return'<span class="fd-pill">'+esc(t)+'<button type="button" class="fd-pillx" data-fdpill="1" aria-label="'+esc(nameIn(TXT("find_pill_rm"),"{0}",ns.join(", ")))+'">'+uiIcon("close")+'</button></span>'}
/* Azu says a line of the search the first time it shows in a visit (the guide's voice; never over another line: then it waits for the
   next time it shows) */
function findSayOnce(k){if(ui.findSaid[k]||G.on||G.utter||G.recAudio)return;ui.findSaid[k]=true;say(TXT(k),function(){},function(){},{owner:"world/find"})}
/* ----- the field and its popup ----- */
function findCellId(host,k,c){return"fd-"+host+"-"+k+"-"+c}
/* the field: the combobox, its popup (open while the field has the focus) and its live region. host: "main" | "explore"; ph1: its
   placeholder; tools: the host's buttons in the field (Main AR's voice and filter); label: its name for screen readers */
function findFieldHtml(host,ph1,tools,label){var F=ui.find,mine=F.host===host,open=mine&&F.open,id="fd-pop-"+host,pop=open?findPopAll(host):"";
  return'<div class="fd fd--'+host+(open?" fd--open":"")+'" data-fdhost="'+host+'">'+compHtml("panel",{kind:"glass",bare:true,hook:"fd-box"+(host==="main"?" ts-mat-glass ts-mat-glass--raised ts-mat-glass--lift-s ts-mat-glass--straight":""),html:uiIcon("search")+(!open?findPillHtml():"")+
      compHtml("field",{part:"input",kind:"search",inputHook:"fd-q",placeholder:ph1,value:mine?F.q:"",attrs:' autocomplete="off" spellcheck="false" role="combobox" aria-autocomplete="list" aria-haspopup="grid" aria-controls="'+id+'" aria-expanded="'+open+'"'+
      (open&&F.act>=0?' aria-activedescendant="'+findCellId(host,F.act,F.cell)+'"':"")+' aria-label="'+esc(label||ph1)+'"'})+(tools||"")})+
    '<div class="fd-pop" id="'+id+'" role="grid" aria-label="'+TXH("find_rows")+'"'+(pop?"":" hidden")+'>'+pop+'</div>'+
    '<div class="fd-live" role="status" aria-live="polite">'+esc(mine?F.live:"")+'</div></div>'}
/* the popup's whole content: over the wall (Main AR) the chips and the rows in the app's glass panel, then the map at its foot (the
   strip and its loupe: on the phone just above the keyboard); on Explore's page the rows as they are */
function findPopAll(host){var h=findPopHtml(host);if(host!=="main")return findChipsHtml(host)+h;var body=findChipsHtml()+h,map=D.app.main.search.map!==false&&LAB.wall==="lisbon"?wstFindHtml(lpGeom()):"";
  return(body?compHtml("panel",{kind:"glass",bare:true,hook:"fd-glass",html:body}):"")+(map?pipe("find.map",map):"")}
/* a block of rows in the popup: its words above (for the eye), its name for the screen reader */
function findGroup(title,rows){return(title?'<b class="fd-eye '+compCls("type",["eyebrow"])+'" aria-hidden="true">'+esc(title)+'</b>':"")+compHtml("list",{role:"rowgroup",label:title||"",rows:rows})}
/* one of Azu's lines in the popup: Azu's still (or the guide's spark) and the words */
function findAzu(k,text){return'<div class="fd-azu" data-fdsay="'+k+'">'+(gbAzu()?mascotStill():uiIcon("spark"))+'<p>'+esc(text)+'</p></div>'}
/* the popup's rows for the field's words (or the focus view when it is empty); F.items keeps each row's action, in order, for the keys */
function findPopHtml(host){var F=ui.find,q=F.q.trim(),items=[],k=0,h="",cam=cameraOn(),
    row=function(it,r){var i=k++;it.cells=it.fav||it.rm!=null?2:1;items.push(it);r.cell=findCellId(host,i,0);r.attrs=(r.attrs||"")+' data-fdk="'+i+'"'+(F.act===i?' aria-selected="true"':"");r.hook="fd-row"+(F.act===i?" fd-row--on fd-cell"+F.cell:"");return r},
    place=function(p,o){o=o||{};var it={pick:"place",id:p.id,fav:p.soon?"":p.id};return row(it,placeRow(p,{q:o.q,far:cam?wallFar(p.id):"",heart:!o.noHeart,heartCell:findCellId(host,k,1)}))};
  if(!q){
    /* the focus view (S10): Recent (Expert), then Near you / Highlights */
    if(findRecentOn()){var rec=(P.findRecent||[]).filter(function(x){return x.q||placeById(x.id)}).slice(0,FIND_RULES.recentShown);
      h+=rec.length?findGroup(TXT("find_recent_t"),rec.map(function(x,j){var p=x.id&&placeById(x.id),nm=p?L(p.name):x.q,it={pick:p?"place":"recentq",id:x.id||"",q:x.q||"",rm:j,rec:x};
          return row(it,{lead:{icon:p?"pin":"clock"},title:nm,line:p?L(wallCat(p).name):"",lineIcon:p?wallCat(p).symbol:"",trail:{sw:'<button type="button" class="fd-rm" role="gridcell" tabindex="-1" id="'+findCellId(host,k,1)+'" data-fdrm="'+j+'" aria-label="'+esc(nameIn(TXT("find_recent_rm"),"{0}",nm))+'">'+uiIcon("close")+'</button>'}})})):
        findAzu("find_recent_empty",TXT("find_recent_empty"))}
    // round P10.7g (_4.7 W5): For you first, once the visit has signals (world/suggest-moments.js)
    if(LAB.wall==="lisbon")h+=pipe("find.forYou","",place);
    if(LAB.wall==="lisbon"){var E=findEntriesNow(),cx=findCtx(),near=findNear(E,cx);
      h+=near.length?findGroup(TXT(cx.here!=null?"find_near_t":"find_high_t"),near.map(function(e){return place(placeById(e.id))})):findFilterOn()?findAzu("find_none_filter",TXT("find_none_filter")):""}
    F.items=items;return h}
  if(D.app.main.search.suggest===false){F.items=[];return""}
  var res=findQuery(findEntriesNow(),q,findCtx()),rows=[];F.res=res;
  /* a game's answer typed (S8): its hint row first, never the answer (places still show); a tap climbs the game's hint ladder one rung */
  if(res.hid)rows.push(row({pick:"hint"},{lead:{icon:"spark"},title:TXT("find_hint"),attrs:' data-fdsay="find_hint" data-fdhint="1"'}));
  res.rows.forEach(function(r){var e=r.e,p=placeById(e.id);
    if(e.kind==="place"&&p)rows.push(place(p,{q:q}));
    else if(e.kind==="place"){var w=byId(D.wall.wallPois||[],e.id);if(w)rows.push(row({pick:"point",id:e.id},{lead:{icon:"pin"},title:L(w.name),titleHtml:placeBold(L(w.name),q)}))}
    else if(e.kind==="section"){var z=zoneById(e.id);if(z)rows.push(row({pick:"section",id:e.id},{lead:{icon:"route"},title:L(z.name),titleHtml:placeBold(L(z.name),q),line:fmt(TXT("find_section_line"),fmtNum(e.n))}))}
    else if(e.kind==="detail"){var d=zoneById(e.id),s=wallSections().filter(function(x){return x.id===e.sec})[0];if(d)rows.push(row({pick:"detail",id:e.id},{lead:{icon:"search"},title:L(d.name),titleHtml:placeBold(L(d.name),q),line:fmt(TXT("find_detail_line"),s?L(s.z.name):"")}))}});
  /* nothing through the filter, though the words find places without it: the filter's own line */
  var cx2=findCtx();cx2.filter=null;
  if(!rows.length&&findFilterOn()&&findQuery(findEntriesNow(),q,cx2).all)h+=findAzu("find_none_filter",TXT("find_none_filter"));
  else if(res.hid)h+=findGroup("",rows);
  else if(res.typo)h+=findAzu("find_none",TXT("find_none"))+findGroup(TXT("find_mean"),rows.slice(0,1));
  else if(!rows.length)h+=findAzu("find_none",TXT("find_none"));
  else h+=findGroup("",rows);
  if(res.typo){items.length=Math.min(items.length,1);k=items.length}
  if(cameraOn())h+=findGroup("",[row({pick:"ask",q:q},{lead:{icon:"spark"},title:nameIn(TXT("main_ask_q"),"{0}",q),line:TXT("main_ask_line")})]);
  F.items=items;return h}
/* the live region's words for the popup now: the places found and how many are already in the list; the results; or the no-result line */
function findLiveText(){var F=ui.find,q=F.q.trim();if(!F.open)return"";
  if(!q){var n=F.items.filter(function(it){return it.pick==="place"&&it.rm==null}).length;return fmt(TXT("find_live_near"),fmtNum(n))}
  var r=F.res||{places:0,all:0,rows:[]};if(r.hid&&!r.all)return TXT("find_hint");if(!r.all&&findFilterOn())return TXT("find_none_filter");if(r.typo||!r.all)return TXT("find_none");
  if(!r.places)return fmt(TXT("find_count_any"),fmtNum(r.all));var inl=r.rows.filter(function(x){return x.e.kind==="place"&&favOn(x.e.id)}).length;
  return(r.places===1?TXT("find_count_1"):fmt(TXT("find_count"),fmtNum(r.places)))+"."+(inl?" "+fmt(TXT("find_in_list"),fmtNum(inl)):"")}
/* the popup drawn again in place (the field keeps its focus and its caret): its rows, the combobox's states, Explore's list stepping aside;
   false when no open field is on the phone (the host draws the phone instead) */
function findRepaint(){var F=ui.find,box=F.host&&ph.querySelector('.fd[data-fdhost="'+F.host+'"]');if(!box||!F.open)return false;
  var pop=box.querySelector(".fd-pop"),h=findPopAll(F.host);pop.innerHTML=h;pop.hidden=!h;box.classList.add("fd--open");findMark(box);
  var xp=ph.querySelector(".xp");if(xp)xp.classList.toggle("xp--finding",findTyping("explore"));ph.classList.toggle("ph--finding",F.host==="main");findLiveLater();emit("find.painted");return true}
/* the active row and cell marked, and named by the combobox (no redraw: arrow keys only move the mark) */
function findMark(box){var F=ui.find,inp=box.querySelector(".fd-q");if(!inp)return;inp.setAttribute("aria-expanded",String(F.open));
  var it=F.items[F.act];box.querySelectorAll("[data-fdmpt]").forEach(function(d){d.classList.toggle("is-on",!!it&&it.pick==="place"&&d.dataset.fdmpt===it.id)});
  box.querySelectorAll(".fd-row").forEach(function(r){var on=+r.dataset.fdk===F.act;r.classList.toggle("fd-row--on",on);r.classList.toggle("fd-cell0",on&&F.cell===0);r.classList.toggle("fd-cell1",on&&F.cell===1);if(on)r.setAttribute("aria-selected","true");else r.removeAttribute("aria-selected")});
  if(F.open&&F.act>=0){inp.setAttribute("aria-activedescendant",findCellId(F.host,F.act,F.cell));var c=document.getElementById(findCellId(F.host,F.act,F.cell));if(c&&c.scrollIntoView)c.scrollIntoView({block:"nearest"})}else inp.removeAttribute("aria-activedescendant")}
/* the live region speaks once the typing pauses (FIND_RULES.liveMs); Azu's line of what shows, the first time it shows */
function findLiveLater(){clearTimeout(ui.findLiveT);ui.findLiveT=setTimeout(function(){var F=ui.find,box=F.host&&ph.querySelector('.fd[data-fdhost="'+F.host+'"]');if(!box)return;F.live=findLiveText();var lv=box.querySelector(".fd-live");if(lv)lv.textContent=F.live;
    var say1=[].filter.call(box.querySelectorAll("[data-fdsay]"),function(x){return!ui.findSaid[x.dataset.fdsay]})[0];if(say1)findSayOnce(say1.dataset.fdsay);else if(F.q.trim()&&F.items.some(function(it){return it.pick==="ask"}))findSayOnce("main_ask_line")},FIND_RULES.liveMs)}
/* ----- what the visitor does ----- */
/* remember a pick in Recent (when Recent is offered) */
function findRemember(item){if(findRecentOn())P.findRecent=findRecentAdd(P.findRecent,item)}
/* the camera turned to a point of the wall (its fractions), on Main AR */
function findLook(fx,fy){findReset();if(ui.view!=="main")goScreen("main",{stop:"closed"});mainLookAt(fx,fy);renderPhone(false)}
/* a row's action: its first cell picks (a place opens: the camera turns to it and its On tap opens, or its card without the camera; a
   section or a detail turns the camera to it; a recent search fills the field; the Ask row asks), its second presses its ♥ or its ✕ */
function findAct(k,cell){var F=ui.find,it=F.items[k];if(!it)return;
  if(cell===1&&it.fav){favToggle(it.fav);findRepaint();return}
  if(cell===1&&it.rm!=null){P.findRecent=P.findRecent.filter(function(x){return x!==it.rec});F.act=Math.min(F.act,F.items.length-2);F.cell=0;findRepaint();return}
  var q=F.q.trim(),host=F.host;feedback("tap");
  if(it.pick==="recentq"){F.q=it.q;F.act=-1;F.cell=0;var inp=ph.querySelector('.fd[data-fdhost="'+host+'"] .fd-q');if(inp)inp.value=it.q;findRepaint();return}
  if(it.pick==="ask"){findRemember({q:q});findReset();if(host==="main")mainAsk(q);else{goScreen("main",{stop:"closed"});renderPhone(false);camAsk(q)}return}
  if(it.pick==="place"){findRemember({id:it.id});findReset();if(LAB.wall==="lisbon")youOpenPlace(it.id);else mainGoPlace(it.id);return}
  if(it.pick==="point"){findReset();mainGoPlace(it.id);return}
  /* the game's hint (S8): the field closes, the game climbs its ladder one rung (world/wall-hunt.js answers find.hint); nothing is found */
  if(it.pick==="hint"){findBlur();firstAnswer("find.hint");emit("find.hinted");return}
  var z=zoneById(it.id),pl=D.wall.plane;if(!z)return;
  if(it.pick==="section"){var s=wallSections().filter(function(x){return x.id===it.id})[0];if(s)findLook((s.x0+s.x1)/2/pl.w,0.5);return}
  /* a detail outside a game: its own docked card, with Show me (world/on-tap.js) */
  if(it.pick==="detail"){findBlur();if(ui.view!=="main")goScreen("main",{stop:"closed"});renderPhone(false);tapDetailOpen(it.id)}}
/* the field put back to rest and its focus let go (the keyboard down), the popup closed */
function findBlur(){var f=ph.querySelector('.fd[data-fdhost="'+(ui.find.host||"main")+'"] .fd-q');findReset();if(f){f.value="";if(document.activeElement===f)f.blur()}}
/* a redraw with the field open (round L-dup): the old field leaves the page holding the focus, so its focusout is the redraw's, never the
   visitor's (the field stays open); afterwards the new field takes the focus back, the caret at its end, the active row kept. Every
   redraw of the phone (renderPhone) and of Main AR's chrome (screen/main.js mainPaint) runs inside it. Unity: the TextField keeps its
   focus across a ListView rebuild (no redraw of the field). */
function findHold(fn){var F=ui.find;F.hold++;try{return fn()}finally{F.hold--;if(!F.hold)findRefocus()}}
function findRefocus(){var F=ui.find;if(!F.open||!F.host)return;var box=ph.querySelector('.fd[data-fdhost="'+F.host+'"]'),q=box&&box.querySelector(".fd-q");
  /* the redraw took the field away (another screen, the tap's card): the search closes as a blur closes it */
  if(!q){F.open=false;F.act=-1;F.cell=0;F.loupe=null;ph.classList.remove("ph--finding");return}if(document.activeElement===q)return;
  var a=F.act,c=F.cell;q.focus({preventScroll:true});try{q.setSelectionRange(q.value.length,q.value.length)}catch(e){}if(a>=0&&F.items[a]){F.act=a;F.cell=c;findMark(box)}}
/* a redraw is synchronous: whatever stopped one half-way, the hold never outlives it */
on("renderPhone.before",function(){ui.find.hold++;clearTimeout(ui.findHoldT);ui.findHoldT=setTimeout(function(){ui.find.hold=0},0)});
on("renderPhone.after",function(){var F=ui.find;F.hold=Math.max(0,F.hold-1);if(!F.hold)findRefocus()});
/* the field's own field, from an event inside it */
function findInputOf(t){return t&&t.classList&&t.classList.contains("fd-q")?t:null}
function findHostOf(el){var b=el&&el.closest&&el.closest(".fd");return b?b.dataset.fdhost:""}
ph.addEventListener("focusin",function(e){var t=findInputOf(e.target);if(!t)return;var F=ui.find,host=findHostOf(t);if(F.host!==host){F.host=host;F.q=t.value}F.open=true;F.act=-1;F.cell=0;findRepaint()},true);
ph.addEventListener("focusout",function(e){var t=findInputOf(e.target);if(!t||ui.find.hold)return;var box=t.closest(".fd");if(e.relatedTarget&&box&&box.contains(e.relatedTarget))return;
  var F=ui.find;F.open=false;F.act=-1;var pop=box&&box.querySelector(".fd-pop");if(pop){pop.innerHTML="";pop.hidden=true}if(box){box.classList.remove("fd--open");findMark(box)}
  var xp=ph.querySelector(".xp");if(xp)xp.classList.remove("xp--finding");ph.classList.remove("ph--finding");F.loupe=null;
  /* the closed field on Main AR names a lasting filter (its pill) */
  if(findHostOf(t)==="main"&&findFilterOn())setTimeout(function(){if(!ui.find.open&&ui.view==="main"&&mainOn())mainPaint()},0)},true);
ph.addEventListener("input",function(e){var t=findInputOf(e.target);if(!t)return;var F=ui.find;F.host=findHostOf(t);F.q=t.value;F.open=true;F.act=-1;F.cell=0;F.loupe=null;findRepaint()},true);
ph.addEventListener("keydown",function(e){var t=findInputOf(e.target);if(!t)return;var F=ui.find,n=F.items.length,it=F.items[F.act],box=t.closest(".fd"),k=e.key;
  if(k==="ArrowDown"){e.preventDefault();if(!F.open){F.open=true;findRepaint();return}if(!n)return;F.act=Math.min(n-1,F.act+1);it=F.items[F.act];if(F.cell===1&&it.cells<2)F.cell=0;findMark(box);return}
  if(k==="ArrowUp"){if(!F.open||F.act<0)return;e.preventDefault();F.act=F.act-1;if(F.act<0)F.cell=0;else if(F.cell===1&&F.items[F.act].cells<2)F.cell=0;findMark(box);return}
  if(k==="ArrowRight"){if(!F.open||!it||it.cells<2||F.cell===1)return;e.preventDefault();F.cell=1;findMark(box);return}
  if(k==="ArrowLeft"){if(!F.open||!it||F.cell!==1)return;e.preventDefault();F.cell=0;findMark(box);return}
  if(k==="Escape"){e.preventDefault();if(F.open&&(n||F.q)){F.open=false;F.act=-1;F.cell=0;var pop=box.querySelector(".fd-pop");pop.innerHTML="";pop.hidden=true;box.classList.remove("fd--open");findMark(box);var xp=ph.querySelector(".xp");if(xp)xp.classList.remove("xp--finding");return}
    F.q="";t.value="";F.open=true;F.loupe=null;findRepaint();return}
  if(k==="Tab"){F.open=false;F.act=-1;return}
  if(k!=="Enter")return;e.preventDefault();if(F.act>=0){findAct(F.act,F.cell);return}var q=F.q.trim();if(!q)return;
  /* Enter with no row chosen: the first place found, else the question to Ask */
  var first=F.items.findIndex(function(x){return x.pick==="place"||x.pick==="point"});if(first>=0){findAct(first,0);return}var ask=F.items.findIndex(function(x){return x.pick==="ask"});if(ask>=0)findAct(ask,0)},true);
/* a tap in the popup keeps the field's focus (the rows are never focused: the field names them) */
ph.addEventListener("pointerdown",function(e){if(e.target.closest&&e.target.closest(".fd-pop"))e.preventDefault()},true);
ph.addEventListener("mousedown",function(e){if(e.target.closest&&e.target.closest(".fd-pop"))e.preventDefault()},true);
ph.addEventListener("click",function(e){var t=e.target;if(!t.closest||!t.closest(".fd-pop"))return;if(t.closest("[data-fav]"))return;
  var rm=t.closest("[data-fdrm]");if(rm){e.stopPropagation();var r=t.closest("[data-fdk]");findAct(+r.dataset.fdk,1);return}
  var r2=t.closest("[data-fdk]");if(r2){e.stopPropagation();findAct(+r2.dataset.fdk,0)}},true);
on("favourites.changed",function(){if(ui.find.open)findRepaint()});
/* a filter chip, the section's chip, the pill's ✕ (the focus stays in the field: the popup's pointerdown keeps it) */
ph.addEventListener("click",function(e){var t=e.target;if(!t.closest||!t.closest(".fd"))return;
  var c=t.closest("[data-fdcat]");if(c){e.stopPropagation();if(c.getAttribute("aria-disabled")==="true")return;feedback("tap");findCatToggle(c.dataset.fdcat);return}
  var s=t.closest("[data-fdsecx]");if(s){e.stopPropagation();feedback("tap");findSecToggle(s.dataset.fdsecx);return}
  var x=t.closest("[data-fdpill]");if(x){e.stopPropagation();e.preventDefault();feedback("tap");findFilterClear()}},true);

/* ----- the microphone (round P10.7e, study _4.6 S9): the field's mic fills the field as typed text, and the finder runs on it ----- */
/* what the field's voice does (1.3.7 › Search box › Voice): "field" (it fills the field), "ask" (it opens Ask about the view), "off" */
function findVoice(){var v=D.app.main.search.voice;return v===true?"field":v===false?"off":v||"field"}
/* the host's buttons in the field: its microphone (when it fills the field) and the Filters button (round L-dup: one behaviour on Main AR
   and in Explore: it opens the search on its chips, whose row ends in More filters; pressed while a filter is on; 1.3.7 › Filters button) */
function findFilterBtnOn(){var sw=D.app.main.search;return sw.filter!==false&&(sw.filters||"both")!=="off"&&LAB.wall==="lisbon"}
function findFieldTools(host){var h=findVoice()==="field"?compHtml("iconButton",{icon:"mic",size:"s",aria:TXT("find_mic"),context:"field",attrs:' data-fdmic="'+host+'" aria-pressed="'+(ui.find.mic===host)+'"',hook:"fd-mic"}):"";
  if(findFilterBtnOn())h+=compHtml("iconButton",{icon:"sliders",size:"s",aria:TXT("find_filters"),context:"field",attrs:' data-fdfilter="'+host+'" aria-pressed="'+findFilterOn()+'"'});return h}
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-fdfilter]");if(!b)return;e.stopPropagation();e.preventDefault();feedback("tap");
  var q=ph.querySelector('.fd[data-fdhost="'+b.dataset.fdfilter+'"] .fd-q');if(q)q.focus({preventScroll:true})},true);
/* the mic pressed: the field opens and the phone listens (its interim words typed in as they come); a browser with no recogniser, or one
   that cannot listen, hands over to the Lab's stand-in (phone/lab-mic.js) and says so under the field. Unity (PROPOSED): SpeechInput */
function findMic(host){var inp=ph.querySelector('.fd[data-fdhost="'+host+'"] .fd-q');if(inp)inp.focus({preventScroll:true});var F=ui.find,Rec=window.SpeechRecognition||window.webkitSpeechRecognition,rec;
  if(LAB.noMic||!Rec){labMicOpen(host);return}try{rec=new Rec()}catch(e){labMicOpen(host);return}
  rec.lang=langLocale();rec.interimResults=true;F.mic=host;F.rec=rec;if(inp)inp.placeholder=TXT("find_mic_listen");
  rec.onresult=function(ev){var got="";for(var i=0;i<ev.results.length;i++)got+=ev.results[i][0].transcript;findHeard(host,got)};
  rec.onerror=function(e){if(F.rec!==rec)return;F.mic="";F.rec=null;if(e.error!=="no-speech"&&e.error!=="aborted"){F.live=TXT("find_mic_none");labMicOpen(host)}};
  rec.onend=function(){if(F.rec!==rec)return;F.mic="";F.rec=null;findRepaint()};try{rec.start();feedback("tap")}catch(e){F.mic="";F.rec=null;labMicOpen(host)}}
/* the words heard so far, in the field as if typed: the finder runs on them (a place's name picks nothing by itself: the visitor sees the
   rows first) */
function findHeard(host,text){var F=ui.find,inp=ph.querySelector('.fd[data-fdhost="'+host+'"] .fd-q');F.host=host;F.q=String(text||"");F.open=true;F.act=-1;F.cell=0;F.loupe=null;
  if(inp){inp.value=F.q;if(document.activeElement!==inp)inp.focus({preventScroll:true})}findRepaint();emit("find.heard",F.q)}
ph.addEventListener("click",function(e){var m=e.target.closest&&e.target.closest("[data-fdmic]");if(!m)return;e.stopPropagation();e.preventDefault();findMic(m.dataset.fdmic)},true);

/* ----- the filter sheet (round P10.7e, study _4.7 §6.6, §9; round L-dup: the chips' More filters, on Main AR and in Explore): What it is (the categories, main and Also), What you
   love (the interests the wall's places carry), In the 1755 earthquake (Lost · Damaged · Survived), Today (Still standing, round P10.7f); several at once, each chip with how
   many places it would show; Show N places, Clear all. The same filter as Search's chips (ui.findFilter, its one reader facetFilter), so
   the wall, the maps and the pointers keep it after the sheet closes. Unity (PROPOSED): FilterSheetView over FacetFilterRule ----- */
function findSheetHtml(){var E=findEntriesNow(),cx=findCtx(),f=findFilterNow(),q=ui.find.host==="explore"?ui.find.q:"",ok=E.filter(function(e){return e.kind==="place"&&facetFilter(e,f)}).length,
    group=function(word,facet,vals){var cnt=findFacetCounts(E,q,cx,facet),chips=vals.map(function(v){var n=cnt[v.k]||0,on=f[facet].indexOf(v.k)>=0;
        return compHtml("chip",{label:v.name,value:fmtNum(n),icon:v.icon||"",on:on,attrs:' data-fdfacet="'+facet+'|'+esc(v.k)+'"'+(n||on?"":' aria-disabled="true"'),hook:n||on?"":"fd-chip--none"})});
      return'<div class="fd-sheetg" data-fdgroup="'+facet+'"><b class="'+compCls("type",["eyebrow"])+'">'+TXH(word)+'</b>'+compHtml("chipRow",{layout:"wrap",chips:chips})+'</div>'};
  return compHtml("panel",{kind:"solid",bare:true,hook:"fd-sheet",attrs:' role="dialog" aria-label="'+TXH("find_filters")+'"',html:'<div class="fd-sheeth"><b class="'+compCls("type",["title"])+'">'+TXH("find_filters")+'</b>'+
      compHtml("iconButton",{icon:"close",size:"s",kind:"plain",aria:TXT("close"),attrs:' data-fdsheet="close"'})+'</div>'+
    group("find_sheet_cats","cats",D.wall.cats.map(function(c){return{k:c.key,name:L(c.name),icon:c.symbol}}))+
    group("find_sheet_ints","ints",wallInterests().map(function(t){return{k:t.id,name:L(t.name)}}))+
    group("find_sheet_fates","fates",FATES.map(function(k){return{k:k,name:TXT("find_"+k)}}))+
    group("find_sheet_today","today",TODAYS.map(function(k){return{k:k,name:TXT("find_"+k)}}))+(findErasOn()?group("find_sheet_eras","eras",termsOf("era").map(function(t){return{k:t.id,name:L(t.name)}})):"")+
    '<div class="fd-sheeta">'+compHtml("button",{label:fmt(TXT("find_sheet_show"),fmtNum(ok)),kind:"main",width:"full",attrs:' data-fdsheet="show"'})+
      compHtml("button",{label:TXT("find_sheet_clear"),kind:"soft",width:"full",attrs:' data-fdsheet="clear"'+(findFilterOn()?"":' aria-disabled="true"')})+'</div>'})}
function findSheetOpen(){var f=document.activeElement;if(findInputOf(f))f.blur();ui.findSheet=true;findSheetPaint();emit("find.sheet",true)}
function findSheetHost(){return ui.view==="explore"||ui.view==="main"}
function findSheetClose(){var was=ui.findSheet;ui.findSheet=false;var e=ph.querySelector(".fd-sheet");if(e)e.remove();if(was){emit("find.sheet",false);if(findSheetHost())renderPhone(false)}}
function findSheetPaint(){var old=ph.querySelector(".fd-sheet"),sc=old?old.scrollTop:0;if(old)old.remove();if(!ui.findSheet)return;var d=document.createElement("div");d.innerHTML=findSheetHtml();var el=d.firstChild;ph.appendChild(el);el.scrollTop=sc}
on("renderPhone.after",function(){if(ui.findSheet){if(!findSheetHost())findSheetClose();else findSheetPaint()}});
ph.addEventListener("click",function(e){var t=e.target;if(!t.closest)return;var b=t.closest("[data-fdsheet]");
  if(b){e.stopPropagation();e.preventDefault();if(b.getAttribute("aria-disabled")==="true")return;feedback("tap");var k=b.dataset.fdsheet;if(k==="open")findSheetOpen();else if(k==="clear")findFilterClear();else findSheetClose();return}
  var c=t.closest("[data-fdfacet]");if(c){e.stopPropagation();e.preventDefault();if(c.getAttribute("aria-disabled")==="true")return;feedback("tap");var q=c.dataset.fdfacet.split("|");findFacetToggle(q[0],q[1])}},true);

/* ----- the voice registry: Azu's search lines, each audience where it shows (Recent: Expert only) ----- */
on("voice.lines",function(V){var O="world/find";V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";
  V.add(O,"Search · no result"+who,TXT("find_none"));V.add(O,"Search · the Ask row's line"+who,TXT("main_ask_line"));V.add(O,"My list · empty"+who,TXT("you_empty"));
  if(a!=="fun")V.add(O,"Search · Recent, empty"+who,TXT("find_recent_empty"));
  /* round P10.7c: the filters leaving no place, the map's first-time hint */
  V.add(O,"Search filters · no place"+who,TXT("find_none_filter"));V.add(O,"Search map · the loupe's hint"+who,TXT("find_loupe_hint"));
  /* round P10.7e: a game's hint row, a detail's Show me */
  V.add(O,"Search · a game's hint row"+who,TXT("find_hint"));V.add("world/on-tap","Search · a detail's Show me"+who,TXT("find_det_shown"))})});

/* ----- the Editor: App › 1.3.7 › Search box (its switches beside the field's own, editor/global-tab.js FIND_ROWS) and Places ›
   3.3.1 Identity › Keywords (the place's own, in every language, in place) ----- */
function findEditRows(){var M="D.app.main",E=LAB.wall==="lisbon"?findEntriesNow():[],ps=E.filter(function(e){return e.kind==="place"}),
    miss=D.wall.pois.filter(function(p){return!L(p.summary)}),lost=D.wall.pois.filter(function(p){return!ps.some(function(e){return e.id===p.id})&&scopeShown(p,scopeNow())});
  return row("Suggestions",pseg(M+".search.suggest",["true","false"],["On","Off"]),"Rows under the field as the visitor types: each place's picture, its name with the typed letters in bold, its category, how far it is and its ♥ (My list), then Ask last. Off: Enter alone finds the first place, or asks.")+
    row("What it finds",psel(M+".search.finds",[["places","Places"],["sections","Places and sections"],["all","Everything (with the hunt's details)"]]),"Places by their names, keywords, synonyms (Languages & Terms › Terms) and category; the wall's sections by their names (Places › Zones); the hunt's details by theirs. A running game hides its own answers. Without the camera: places only.")+
    row("Recent searches",pseg(M+".search.recent",["true","false"],["On","Off"]),"The field focused and empty shows the last searches and places picked (kept on the phone only; Settings › Forget clears them), never for Fun. A museum's loan phones turn it off.",true)+
    rowRo("The rows",FIND_RULES.rows+" at most ("+FIND_RULES.rowsL+" at text L), then Ask; one typo from "+FIND_RULES.typoFrom+" letters (only when nothing matches exactly: Did you mean …); near you first (your section, then the metres), then the level, then the wall's order; Recent "+FIND_RULES.recentShown+" shown of "+FIND_RULES.recentKept+" kept; the live region "+FIND_RULES.liveMs+" ms after the typing pauses","Code declarations (FIND_RULES, PlaceFinder PROPOSED): the study's tokens, the same on every wall.")+
    rowRo("Every place can be found",(lost.length?lost.length+" place"+(lost.length>1?"s":"")+" cannot be found: "+lost.map(function(p){return L(p.name)}).join(", "):"yes: "+ps.length+" places by their names")+"; "+(miss.length?miss.length+" without a summary ("+miss.map(function(p){return L(p.name)}).join(", ")+": the card shows one line)":"every place has its summary"),"A passive check: every place a visitor may see is found by its name, and its summary is written (3.3.1).")+
    /* round P10.7c: the filters and the map, each the finding part's switch; the map's declarations and its check, passive */
    row("Filters",psel(M+".search.filters",[["both","Categories and sections"],["cats","Categories"],["sections","Sections"],["off","Off"]]),"Chips under the field: the wall's categories (Marker Config › 2.1), each with how many places the typed words find in it; several at once (a place shows if it is in any, its main category or an Also: Places › the POI › Identity), All clears them. Sections: a tap on a chapter of the map filters to that section (Places › Zones names them). The filter lasts after the search closes, as a pill in the field with its ✕, and the wall's markers, the pointers and the mini-map dim the other places.")+
    row("The map",pseg(M+".search.map",["true","false"],["On","Off"]),"While the visitor searches, the whole wall at the panel's foot (on the phone, just above the keyboard): the places found lit, the ♥ of My list, where the visitor stands. It never picks a place: a touch opens the loupe, a square that shows that part of the wall enlarged and follows the finger; on release it stays, its places open their summary card.")+
    findMapRows()}
/* 1.3.7 › Search box › The map: the strip's and the loupe's code declarations (WallGeometry PROPOSED), read on this wall, and the check that
   every place in the loupe is a whole fingertip from the next */
function findMapRows(){var G=lpGeom(),R=LOUPE_RULES,v=loupeView(G.size,G.ppm0,G.wall,G.map),n1=function(x){return fmtNum(Math.round(x*10)/10)},pts=G.places,best=null;
  for(var i=0;i<pts.length;i++)for(var j=i+1;j<pts.length;j++){var d=Math.hypot(pts[i].x-pts[j].x,pts[i].y-pts[j].y);if(!best||d<best.d)best={d:d,a:pts[i].p,b:pts[j].p}}
  return rowRo("The strip and the loupe","The strip: the wall at the panel's width, or "+R.thumbMax+" pt tall for a wall nearer a square (this wall: "+Math.round(G.strip.w)+" × "+Math.round(G.strip.h)+" pt, "+n1(G.map)+" pt a metre). The loupe: a "+R.size+" pt square ("+R.sizeL+" at text L), "+R.gap+" pt above the strip, "+R.ppm+" pt a metre or the scale that keeps every pair "+R.pair+" pt apart, at most "+R.maxX+"× the strip (this wall: "+Math.round(G.ppm0)+", "+n1(v.shown)+" m shown); − / + at "+R.steps[0]+"× and "+R.steps[2]+"× against "+R.steps[1]+"×; places closer than "+R.pair+" pt are one cluster. Fun: one zoom, a round glass. Reduce Motion: a fade.","Code declarations (LOUPE_RULES, WallGeometry PROPOSED): the study's tokens, the same on every wall.")+
    rowRo("Every place can be tapped in the loupe",best?"The closest places ("+L(best.a.name)+", "+L(best.b.name)+") are "+fmtNum(Math.round(best.d*100))+" cm apart: the loupe needs "+Math.round(G.need)+" pt a metre to keep them "+R.pair+" pt apart; its default is "+Math.round(G.ppm0)+(G.ppm0*best.d>=R.pair-0.01?" (they are "+Math.round(G.ppm0*best.d)+" pt apart).":": at its default they cluster."):"Fewer than two places.","A passive check of this wall: at the loupe's default scale every two places are a whole fingertip apart.")}
/* its parts' rows (Marker Config's registry FIND_ROWS, editor/global-tab.js, drawn on App › 1.3.7 by the tree): the Search box, the Filters button */
FIND_ROWS["g:10s"]=function(){var M="D.app.main";
    return row("Search",pseg(M+".search.at",["top","off"],["At the top","Off"]),"One field on Main AR and in Explore: it suggests places as the visitor types (its On tap opens), then hands any other question to Ask about the view. Off: neither screen shows it.")+
      row("Voice",pseg(M+".search.voice",["field","ask","off"],["Fills the field","Opens Ask","Off"]),"A microphone in the field (on Main AR and in Explore). Fills the field: what the visitor says is written in the field as if typed, and the rows appear as they would for typing; a place's name picks nothing by itself. Opens Ask: it opens Ask about the view to talk. Without a microphone the visitor types.",true)+
      row("“Near …”",pseg(M+".near",["search","off"],["In the search field","Off"]),"The place nearest the screen's centre names the search field: “Near Twin-tower church”.")+findEditRows()};
FIND_ROWS["g:10f"]=function(){var M="D.app.main";
    return row("Filter button",pseg(M+".search.filter",["true","false"],["On","Off"]),"A button in the search field that opens the search on its filter chips (Search box › Filters); pressed while a filter is on. Hidden when the Filters are Off.")};
edPart("pl:keywords",function(){var p=placeEdited();if(!p)return note("This point does not stand on the wall's panorama yet: its keywords come with it.");p.keywords=p.keywords||T("","");
  var box=kWords(p.keywords,function(l){return'data-fdkw="'+esc(p.id)+'|'+l+'" aria-label="'+esc("Keywords of "+wordIn(p.name,"en")+" ("+langNameEn(l)+")")+'"'},{kind:"optional"});
  return row("Keywords",box+kWordMarks(box),"Other words a visitor may type for this place, comma-separated, in each language (the search finds it by them: App › 1.3.7). A word several places share, or one with its translations, belongs in Languages & Terms › Terms (a synonym group).")});
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.fdkw)return;e.stopImmediatePropagation();var q=t.dataset.fdkw.split("|"),p=placeById(q[0]);if(!p)return;p.keywords=p.keywords||T("","");kWordSet(p.keywords,q[1],t.value);
  clearTimeout(ui.fdkwT);ui.fdkwT=setTimeout(function(){if(ui.find.open)findRepaint()},250)},true);
/* the self-test's signature for the Search box's switches (1.3.7): the popup as Main AR draws it open, the field empty and with one letter
   (its chips, rows and map); the field's own state put back */
on("modelSig.before",function(cx){if(!sigWant(/^@D\.app\.main\.search/)||LAB.wall!=="lisbon")return;var F=ui.find,keep={host:F.host,q:F.q,open:F.open,act:F.act,cell:F.cell,items:F.items,live:F.live,loupe:F.loupe,res:F.res};
  try{F.host="main";F.open=true;F.act=-1;F.loupe=null;F.q="";var a=findPopAll("main");F.q="r";cx.find="#find:"+a+"#r:"+findPopAll("main")}finally{Object.keys(keep).forEach(function(k){F[k]=keep[k]})}});
on("modelSig.sig",function(s,cx){return s+(cx.find||"")});

/* the part's own mark, first in every branch of its drawing (the editor tree's once check finds the part by it) */
(function(f){ED_PARTS["pl:keywords"]=function(){return'<i hidden data-part-mark="pl:keywords"></i>'+f.apply(this,arguments)}})(ED_PARTS["pl:keywords"]);
