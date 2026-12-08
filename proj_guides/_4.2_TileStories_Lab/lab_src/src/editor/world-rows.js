/* The world's Editor rows (merge P4.1, EDITOR_INDEX §4.1-§4.3): the marker looks and the wall's default picks (Marker Config › 2.4
   Markers), each level's picks (2.2 Hierarchy Levels), the wall's Media here on the wall and its budget (Places › 3.1 The wall), the
   places on the wall in Places' POI list with their picks (3.3.3 Marker look) and their own Media here (3.3.5 On the wall), the On-tap
   looks and the default (App › 1.3 Screens › On tap). Every row is the kit's (editor/kit.js), one Undo step an edit; a look is edited at
   its one home (2.4: point, region, marker effect; 1.3: On tap), a place and a level only pick (define, assign, place); each label is the
   knob's word (core/effects.js EFFECT_LABELS). Each row's demo is the wall (the Lisbon 1755 panorama, its places drawn) with the part
   ringed; the self-test reads what the layer resolves. Unity: MarkerVisualSettings presets and the Hierarchy Levels table (Global
   Scene), the Specific Marker's look picks and its EffectUse list, OnTapLayout presets (App) */

/* a numeric knob's range (W's ranges, 21_tab_global.js and 33_markers.js) */
var WR_RANGE={size_pt:[10,60,1],icon_ratio:[0.3,1,0.02],icon_stroke:[1,2.5,0.1],rim_pt:[0,4,0.5],shadow:[0,1,0.05],label_pt:[13,20,0.5],status_gap_pt:[1,8,0.5],badge_ratio:[0.25,0.5,0.01],
  effect_strength:[0.1,1,0.05],"line.width_cm":[0.2,5,0.1],"line.opacity":[0,1,0.05],"line.smooth":[0,1,0.05],"line.offset_cm":[0,10,0.5],"line.glow_width_cm":[0,8,0.5],
  "line.glow_intensity":[0,1,0.05],"fill.opacity":[0,1,0.02],"fill.feather_cm":[0,12,0.5],"fill.dim":[0,0.9,0.05],"motion.intro.duration_s":[0,3,0.1],"motion.idle.period_s":[0.5,12,0.5],
  "motion.idle.intensity":[0,1,0.05],"motion.focus.amount":[0,3,0.05],"motion.focus.duration_s":[0,2,0.02],period:[0.5,6,0.1],strength:[0,1.5,0.05],count:[1,6,1],depth_cm:[0,20,1],gap:[0,20,1],
  reveal_delay_s:[0,3,0.1]};
/* a choice knob's options, with their words */
var WR_OPTS={shape:[["disc","Disc"],["tile","Rounded tile"],["diamond","Diamond"],["dot","Dot"],["none","None (the icon floats)"]],
  fill:[["glass","Glass (the app's)"],["surface","Panel colour"],["category","Category colour"],["accent","Accent"],["ink","Ink"],["tin","Tin-glaze white (both modes)"]],
  cat:[["ring","A thin inner ring"],["fill","The shape's fill"],["dot","A corner dot"],["icon","The icon's colour"]],icon:[["line","Line icon"],["none","None"]],
  rim:[["light","Light"],["accent","Accent"],["category","Category"],["cobalt","Cobalt (both modes)"]],label:[["always","Always"],["focus","Only when tapped"],["off","Off"]],
  label_style:[["plate","Content plate"],["chip","Glass chip"],["halo","Words with a halo"]],label_face:[["body","Body face"],["display","Display face"]],label_pos:[["right","Right"],["below","Below"]],
  status:[["ring","Ring (dash rhythm per level)"],["off","Off"]],effect:[["none","None"],["pulse","Pulse"],["halo","Halo"],["ripple","Ripple rings"],["beacon","Beacon"]],intro:[["pop","Pop in"],["fade","Fade in"]],
  "line.pattern":[["solid","Solid"],["dashed","Dashed"],["dotted","Dotted"],["brackets","Focus brackets"]],"line.color_mode":[["accent","The wall ink"],["category","Category"],["fixed","Fixed"]],
  "fill.mode":[["none","None"],["tint","Tint"],["gradient","Gradient"],["pattern","Pattern"],["media","Media"],["spotlight","Spotlight"]],"fill.color_mode":[["accent","The wall ink"],["category","Category"],["fixed","Fixed"]],
  "vertices.show_at":[["none","None"],["corners","Corners"],["all","Every knot"]],"vertices.mark":[["dot","Dot"],["ring","Ring"],["square","Square"],["diamond","Diamond"],["cross","Cross"],["bracket","Bracket"]],
  "motion.intro.preset":[["draw_on","Draws itself on"],["fade","Fades in"],["segments","Segment by segment"]],"motion.idle.preset":[["none","None"],["breathe","Breathes"],["comet","Comet"],["sweep","Light sweep"]],
  "motion.focus.preset":[["spotlight","Spotlight"],["brighten","Brightens"],["appear","Appears"],["lock_on","Locks on"]],
  focus:[["ring","Ring"],["pulse","Pulse"],["spotlight","Spotlight (dims the rest)"],["none","None"]],place:[["auto","Auto"],["above","Above the place"],["below","Below the place"]],
  sheet:[["none","None"],["peek","Peek"],["half","Half, with its picture"]],ask:[["off","Off"],["capsule","In the capsule"],["sheet","In the screen card"]]};
/* the region knobs the Editor shows (the others stay at the look's value) */
var WR_REGION=["line.width_cm","line.opacity","line.pattern","line.smooth","line.offset_cm","line.glow","line.glow_width_cm","line.glow_intensity","line.color_mode","vertices.show_at","vertices.mark",
  "fill.mode","fill.opacity","fill.feather_cm","fill.color_mode","fill.dim","motion.intro.preset","motion.intro.duration_s","motion.idle.preset","motion.idle.period_s","motion.idle.intensity",
  "motion.focus.preset","motion.focus.amount","motion.focus.duration_s"];
var WR_HELP="A knob of this look: every place, level and use that picks it takes the new value (one Undo step). The phone shows it on the Lisbon 1755 wall.";
function wrGet(o,k){return k.split(".").reduce(function(a,n){return a==null?a:a[n]},o)}
/* one knob's row: a slider, On / Off, a choice, or its value read only */
function wrKnob(base,o,k){var v=wrGet(o,k),p=base+"."+k,r=WR_RANGE[k],lab=effectLabel(k);if(v===undefined)return"";
  if(typeof v==="number"&&r)return row(lab,pslider(p,r[0],r[1],r[2]),WR_HELP);
  if(typeof v==="boolean")return row(lab,pseg(p,["true","false"],["On","Off"]),WR_HELP);
  if(WR_OPTS[k])return row(lab,psel(p,WR_OPTS[k]),WR_HELP);
  if(v&&typeof v==="object")return"";
  return rowRo(lab,Array.isArray(v)?"rgb("+v.join(", ")+")":effectValueWord(k,v),"A knob of this look, fixed in the Lab.")}
/* a look's foldout at its home: its knobs, its declared forms and its uses (Library › 5.2's lines) */
function wrLookFo(l,keys,depth){var i=D.effects.looks.indexOf(l),base="D.effects.looks."+i+".o",us=effectUsesOf(l.id).length;
  return fo("wl:l:"+l.id,esc(l.name)+' <span class="sub">· used by '+us+'</span>',null,function(){return(keys||Object.keys(l.o)).map(function(k){return wrKnob(base,l.o,k)}).join("")+looksDecl(l)+looksUses(l)},depth)}
/* the recipes a level or a place may pick (round L2c: W's On-tap looks merged into the composer) */
function wrRecipeOpts(first){return[["",first]].concat(TAP_RECIPES.map(function(r){return[r.key,r.name]}))}
function wrLookOpts(kind,first){return(first?[["",first]]:[]).concat(effectLooks(kind).map(function(l){return[l.id,l.name]}))}

/* ----- Marker Config › 2.4 Markers: the wall's default picks, the point, region and marker effect looks ----- */
edPart("mk:looks",function(){return fo("mk:looks",'Marker looks <span class="sub">· point, region and marker effect looks, and the wall\'s default picks</span>',null,function(){
  return note("A place shows its level's looks unless it picks its own (Places › the POI › Marker look); a level with no pick takes the wall's default below. An edit to a look reaches every place that uses it.")+
    edRefRow("Its categories: symbol and colour",null,"2.1","cat:table")+edRefRow("Its condition steps: outline and badge",null,"2.4","cond:table")+
    row("Point look (default)",psel("D.effects.picks.point",wrLookOpts("point")),"The point look of every level and place that picks none.")+
    row("Region look (default)",psel("D.effects.picks.region",wrLookOpts("region")),"The region look of every level and shape that picks none.")+
    row("Marker effect (default)",psel("D.effects.picks.marker effect",wrLookOpts("marker effect")),"The pin's ring on the card's wall: the marker effect look it plays.")+
    fo("mk:pt","Point looks",null,function(){return effectLooks("point").map(function(l){return wrLookFo(l,null,4)}).join("")},3)+
    fo("mk:rg","Region looks",null,function(){return effectLooks("region").map(function(l){return wrLookFo(l,WR_REGION,4)}).join("")},3)+
    fo("mk:fx","Marker effects",null,function(){return effectLooks("marker effect").map(function(l){return wrLookFo(l,null,4)}).join("")},3)},2)});

/* ----- Marker Config › 2.1 Categories and 2.4 › Condition (call 72 R1, E7): the wall's two vocabularies, one table each, their one home.
   A table: one line per row (its symbol, its words, its colour or its outline, its order, how many places use it), then each row's own
   foldout: its words (EN, PT), its colour or its line style, its symbol (a UI icon, App › 1.2: the wall, the card and the lists draw the
   same glyph), Move earlier / later (the scale's order), Delete (blocked while a place uses it); + Add. Under it, "Used by": each surface
   that reads the list, a link to it; each of them links back here (its "Its categories" / "Its steps" row). Every edit is one Undo step
   (the Editor's one write point) and redraws the wall at once. Unity: WallConfigData's category_styles and outline_levels tables (Global
   Scene › Marker), drawn as ReorderableLists ----- */
/* the glyphs a category or a step may pick (a curated part of the UI icons: a place's kind; a condition's mark) */
var CAT_SYMBOLS=["crown","church","tower","home","anchor","bridge","landmark","ship","tree","water","key","flag","ticket","route","people","star"];
var COND_BADGES=["check","tilde","crack","ruins","gone","minus","question","info"];
/* a glyph in an Editor table (the phone's icon, on the theme's tokens) */
function vocabSym(k){return'<span class="'+themeClasses()+' ksym" data-sym="'+esc(k)+'">'+uiIcon(k)+'</span>'}
/* a step's outline as a sample line (the marker ring's own dash rhythm) */
function vocabLine(l){return'<svg class="kline" viewBox="0 0 32 4" aria-hidden="true"><line x1="2" y1="2" x2="30" y2="2" stroke-dasharray="'+l.dash.join(" ")+'"/></svg>'}
/* how many of the wall's places use a row (a category key, a condition key) */
/* how many places use a row (a category: as their main one or an Also, call 147 Q1; the delete guard and the row's count read it) */
function vocabUses(field,key){return D.wall.pois.filter(function(p){return p[field]===key||field==="category"&&(p.also||[]).indexOf(key)>=0}).length}
function c32hex(c){return"#"+c.slice(0,3).map(function(v){return(v<16?"0":"")+Math.round(v).toString(16)}).join("")}
/* "Used by": every surface that reads the list, each a link to its home (call 72 R1 item 3) */
var VOCAB_USERS={cats:[["Markers: each point look's icon and category colour","2.4","mk:looks"],["On tap: the tag's category","2.7","tap:looks"],["Explore: each place's line","1.3","ap:explore"],
    ["The filters: the category chips, the search's results, the pointers' dot","1.3","ap:main"],["Quick Facts: its category fact","4.3","bd:quick_facts"],["Related: Same category","4.3","bd:related"],["The places: each POI's category","3.3",""]],
  conditions:[["Markers: the status ring's line and the badge","2.4","mk:looks"],["Status","4.3","bd:status"],["Compare Points","4.3","bd:compare_points"],["The guide: the Status block's words on the tour","7.2",""],["The places: each POI's condition","3.3",""]]};
function vocabUsedBy(list){var us=VOCAB_USERS[list];return'<div class="sub2">Used by '+us.length+' <span class="sub">· an edit here reaches every one</span></div>'+us.map(function(u){var n=edNode(u[1]);
  return refRow(u[0],null,'data-gonode="'+esc(u[1]+(u[2]?"|"+u[2]:""))+'"',"Go to "+(n?edNodeNum(n)+" "+n.title:u[1]),"It reads this list by its keys and keeps no copy of it.")}).join("")}
/* a row's actions: Move earlier / later (the condition's order), Delete (blocked while used) */
function vocabActs(list,i,n,uses,move){return'<div class="btnrow">'+(move?'<button class="ubtn sm" type="button" data-vocab="move|'+list+'|'+i+'|-1"'+(i?"":" disabled")+'>&#8593; Earlier</button><button class="ubtn sm" type="button" data-vocab="move|'+list+'|'+i+'|1"'+(i<n-1?"":" disabled")+'>&#8595; Later</button>':"")+
  '<button class="ubtn sm" type="button" data-vocab="del|'+list+'|'+i+'"'+(uses?' disabled title="'+esc("Used by "+uses+" place"+(uses===1?"":"s")+": give them another one first")+'"':"")+'>Delete</button>'+(uses?'<span class="uses">used by '+uses+' place'+(uses===1?"":"s")+'</span>':"")+'</div>'}
/* a list's line as the Editor draws it collapsed (call 75 d, EDITOR_INDEX §0.1 "Edit in place"): the row's symbol or badge, its words
   (EN · PT), its key value (the colour, the line) and how many places use it; opened, the same foldout edits that row */
function vocabHead(sym,i,name,val,u){return sym+' '+(i!=null?(i+1)+'. ':'')+'<b>'+esc(wordFor(name,"en"))+'</b> <span class="uses">· '+esc(wordFor(name,"pt"))+'</span> '+val+' <span class="sub">· '+u+' place'+(u===1?"":"s")+'</span>'}
/* a step's badge as on the marker: its symbol on a disc in its colour role (the theme's token, drawn on the phone's theme classes) */
function vocabBadge(c){var cs=conditionStep(c.key);return'<span class="'+themeClasses()+' ksym kbadge" data-sym="'+esc(c.badge)+'" style="--cond:var('+(cs?cs.colour:"--ts-ink")+')">'+uiIcon(c.badge)+'</span>'}
edPart("cat:table",function(){var C=D.wall.cats;return fo("cat:table",'The categories <span class="sub">· '+C.length+' rows: words, colour, symbol</span>',null,function(){
  return note("One row per category: its line shows its symbol, its words, its colour and how many places use it; open it to edit it. A POI picks one (Places › the POI › Identity); the markers, On tap, Explore, the filters, Quick Facts and Related read the row by its key, so an edit here reaches every one.")+
    C.map(function(c,i){var b="D.wall.cats."+i,u=vocabUses("category",c.key);return fo("cat:"+c.key,vocabHead(vocabSym(c.symbol),null,c.name,'<span class="kswatch" style="background:'+c32hex(c.color)+'"></span>',u),null,function(){
      return row("Name",kWords(c.name,function(lg){return'data-path="'+b+'.name.'+lg+'"'}),"The category's words in every language: On tap, Explore, the filter chips and Quick Facts say them.")+
        row("Colour",'<div class="tscol">'+kColour('data-catcol="'+i+'"',c32hex(c.color),"Colour")+'</div>',"The colour the markers' art takes for this category (a point look's category ring, fill or icon; a region look's category ink; the pointers' dot): the wall's paint, the same in light and dark.")+
        row("Symbol",psel(b+".symbol",CAT_SYMBOLS.map(function(k){return[k,k]})),"One glyph of the UI icons (App › Design system): the marker draws it on the wall, and On tap, Explore, the chips and Quick Facts draw the same one.")+
        vocabActs("cats",i,C.length,u,false)},3)}).join("")+
    '<div class="btnrow"><button class="ubtn sm" type="button" data-vocab="add|cats">+ Add a category</button></div>'+vocabUsedBy("cats")},2)});
edPart("cond:table",function(){var C=D.wall.conditions;return fo("cond:table",'Condition <span class="sub">· the scale: '+C.length+' steps, each its words, outline, badge and colour</span>',null,function(){
  return note("The condition scale, in order of damage: each step's line shows its badge in its colour, its words, its outline and how many places use it; open it to edit it. A POI picks a step (Places › the POI › Identity); the marker's status ring draws the step's outline, its badge the step's symbol on its colour, and the card's Status and Compare show the same badge, line and words.")+
    C.map(function(c,i){var b="D.wall.conditions."+i,u=vocabUses("status",c.key),cs=conditionStep(c.key);return fo("cond:"+c.key,vocabHead(vocabBadge(c),i,c.name,vocabLine(cs.line)+' <span class="uses">'+cs.level+'</span>',u),null,function(){
      return row("Name",kWords(c.name,function(lg){return'data-path="'+b+'.name.'+lg+'"'}),"The step's words in every language: the card's Status and Compare, and the guide, say them.")+
        row("Outline",psel(b+".line",OUTLINE_LINES.map(function(l,j){return[l.key,(j+1)+" · "+l.name]})),"The step's outline level and its line style, one choice: the five levels in order of what is left of the line (1 · Full line … 5 · Faint and broken). The marker's status ring draws it; Status and Compare show a sample of it. Steps may share one.")+
        row("Badge",psel(b+".badge",COND_BADGES.map(function(k){return[k,k]})),"The step's symbol (one glyph of the UI icons): the marker's badge draws it, and the card's Status and Compare show the same badge. Each step its own: never colour alone.")+
        row("Colour",psel(b+".colour",CONDITION_COLOURS.map(function(r){return[r.key,r.name]}))+' '+vocabBadge(c),"The badge's colour: one of the condition's five colour roles (App › Design system › Theme and mode: a calm scale from green to deep red), so the state reads at a glance. The marker's badge disc and the card's Status badge take it; the symbol on it stays at 4.5:1 or more.")+
        vocabActs("conditions",i,C.length,u,true)},3)}).join("")+
    '<div class="btnrow"><button class="ubtn sm" type="button" data-vocab="add|conditions">+ Add a step</button></div>'+vocabUsedBy("conditions")},2)});
/* the tables' buttons and the colour field: one Undo step each (the Editor's write point), the wall and the phone redrawn */
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-vocab]");if(!t)return;e.preventDefault();e.stopPropagation();if(t.disabled)return;
  var q=t.dataset.vocab.split("|"),A=D.wall[q[1]],i=+q[2];
  if(q[0]==="move"){var j=i+(+q[3]);if(j<0||j>=A.length)return;var x=A[i];A[i]=A[j];A[j]=x}
  else if(q[0]==="del"){if(vocabUses(q[1]==="cats"?"category":"status",A[i].key))return;A.splice(i,1)}
  else if(q[0]==="add"){var pre=q[1]==="cats"?"category_":"step_",n=1;while(A.some(function(r){return r.key===pre+n}))n++;
    A.push(q[1]==="cats"?{key:pre+n,name:T("New category","Nova categoria"),color:[200,200,200],symbol:"star"}:{key:pre+n,name:T("New step","Novo passo"),line:"dotted",badge:"minus",colour:CONDITION_COLOURS[CONDITION_COLOURS.length-1].key})}
  emit("configChanged");renderAll(true);worldKick()},true);
["input","change"].forEach(function(ev){ed.addEventListener(ev,function(e){var t=e.target;if(!t.dataset||t.dataset.catcol==null)return;var m=/^#?([0-9a-f]{6})$/i.exec(t.value.trim());if(!m)return;
  var c=D.wall.cats[+t.dataset.catcol];if(!c)return;c.color=[0,2,4].map(function(k){return parseInt(m[1].substr(k,2),16)});ed.querySelectorAll('[data-catcol="'+t.dataset.catcol+'"]').forEach(function(o){if(o!==t)o.value="#"+m[1]});
  worldKick();if(ev==="change"){emit("configChanged");renderAll(true)}},true)});

/* ----- 2.2 Hierarchy Levels: each level's name and Priority (round P10.7t) and what it is used for (passive), its layers, picks and reveal
   delay; + Add a level and each level's Remove (call 153 e, _2.3: as many levels as wanted, named freely; a removed level's places fall
   back to the last level; one Undo step each, the Editor's write point) ----- */
edPart("lv:looks",function(){return fo("lv:looks",'The wall\'s levels <span class="sub">· what each level shows and the looks it picks</span>',null,function(){var n=D.wall.levels.length;
  return D.wall.levels.map(function(l,i){var b="D.wall.levels."+i,rk=levelRank({level:l.key});return fo("lv:"+l.key,'<span class="tagchip">'+rk+'</span> '+esc(L(l.name))+' <span class="sub">· '+levelUses(l)+(levelUses(l)===1?" place":" places")+'</span>',null,function(){
    return row("Name",kWords(l.name,function(lg){return'aria-label="'+esc("The level's name ("+langNameEn(lg)+")")+'"'}),"Its name in every language (the POI's header chip, the Editor's lists), named freely. Unity: HierarchyLevelEntry.name.")+
      row("Priority",pslider(b+".priority",0,10,1),"Its rank, 1 the most important. Its own number, never the row's place in this table (moving a row changes nothing); two levels may share a rank (a tie falls to each reader's own tie-break); 0 is unset (the row's position stands in). It is also the importance of every place on this level: when time is short the telling keeps the blocks of the places that rank highest first. Unity: HierarchyLevelEntry.priority.")+
      rowRo("Used for","Its places: "+levelUses(l)+" · rank "+rk+" · used for their look, the telling's order when time is short, the search's tie-break, the pointers' rank and the labels' order","Passive: everything that reads this level's Priority (world/places.js levelRank, the one reader).")+
      row("Point",pseg(b+".layers.point",["true","false"],["On","Off"]),"Its places show a point at rest.")+row("Region",pseg(b+".layers.region",["true","false"],["On","Off"]),"Its places show their regions at rest.")+
      row("Label",pseg(b+".layers.label",["true","false"],["On","Off"]),"Its places show their names.")+
      row("Point look",psel(b+".point",wrLookOpts("point","The wall's default")),"The point look its places take (Marker looks, 2.4).")+
      row("Region look",psel(b+".region",wrLookOpts("region","The wall's default")),"The region look its places' shapes take.")+
      row("On tap",psel(b+".tap",wrRecipeOpts("The app's recipe")),"The recipe a tap on one of its places opens (Marker Config › 2.7 On tap › Recipe; the app's by default).")+
      row("Reveal delay (s)",pslider(b+".reveal_delay_s",0,3,0.1),"Its places appear this long after the wall is found (lower levels later).")+
      '<div class="btnrow"><button class="ubtn sm" type="button" data-lvl="del|'+i+'"'+(n>1?'':' disabled title="The wall keeps at least one level"')+'>Remove</button>'+(levelUses(l)&&n>1?'<span class="uses">its '+levelUses(l)+' place'+(levelUses(l)===1?"":"s")+' move to '+esc(L(D.wall.levels[i===n-1?n-2:n-1].name))+'</span>':"")+'</div>'},3)}).join("")+
    '<div class="btnrow"><button class="ubtn sm" type="button" data-lvl="add">+ Add a level</button></div>'},2)});
/* + Add a level: a new level last, its rank the next after the highest; Remove: the level out, its places on the last level left */
function levelAdd(){var A=D.wall.levels,k=1;while(A.some(function(l){return l.key==="level_"+k}))k++;var pr=A.reduce(function(m,l){return Math.max(m,+l.priority||0)},0)+1;
  A.push({key:"level_"+k,priority:pr,name:T("Level "+k,"Nível "+k),layers:{point:true,region:false,label:true},point:"",region:"",tap:"",reveal_delay_s:0});return A[A.length-1]}
function levelRemove(i){var A=D.wall.levels;if(A.length<2||!A[i])return false;var gone=A.splice(i,1)[0],to=A[A.length-1].key;
  D.wall.pois.forEach(function(p){if(p.level===gone.key)p.level=to});return true}
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-lvl]");if(!t)return;e.preventDefault();e.stopPropagation();if(t.disabled)return;
  var q=t.dataset.lvl.split("|");if(q[0]==="add"){var l=levelAdd();ui.op["lv:"+l.key]=true}else if(!levelRemove(+q[1]))return;
  emit("configChanged");renderAll(true);worldKick()},true);

/* ----- Places › 3.1 The wall: its own Media here on the wall and the budget every use counts against ----- */
function wrUseRows(b,u){var kind=(effectLook(u.look)||{}).kind||"wall life",m3=kind==="model on wall";
  return row("Look",psel(b+".look",wrLookOpts(kind)),(m3?"How the place's 3D model shows on the wall (Library › 5.2: Stands, or The lost building rises)":"The Wall Life look this use plays (Library › 5.2)")+"; another look is a new named look, never a value changed here.")+
  (m3?row("Height (cm)",pslider(b+".placement.height_cm",10,60,1),"How tall the model stands on the wall (its placement; the model is its place's card's 3D Model block, Places › Media).")+
    refRow("Model","the card's 3D Model block",'data-gonode="3.3.7"',"Edit in Places › Card › its 3D Model block","Its configuration (the model, the start yaw, Show it on the wall) is the card's 3D Model block, read by its key."):"")+
  row("Intensity",pseg(b+".intensity",["soft","normal","strong"],["Soft","Normal","Strong"]),"How strongly it plays on the wall (its look's strength knobs scaled).")+
  row("Cue",psel(b+".cue",EFFECT_CUES.map(function(c){return[c.id,c.name]})),"When it plays. Tour step / Guide line: only when a tour step's On the wall row plays it (Places › the place › Guide script).")+
  (m3?"":row("Points at the content",pseg(b+".points",["true","false"],["Yes","No"]),"Yes: it shows what the guide is telling (the ships at the quay as the guide says “river”), so every audience sees it at its step. No: decoration, played for Fun only (the look-and-point rule: motion that refers helps, decoration does not)."))+
  /* a template that plays a file: what it plays now and Make media for this use (media/make.js) */
  pipe("wrUseRows.after","",b,u)}
edPart("wall:onwall",function(){var cost=effectCost(effectWallUses());return fo("wall:onwall",'Media here <span class="sub">· what plays on the wall, and the budget</span>',null,function(){
  return rowRo("Budget",cost+" of "+D.wall.budget+" points","Every use on the wall (the wall's own and its places') counts its look's cost class; the build fails a wall over its budget.")+
    (D.wall.onWall||[]).map(function(u,i){return fo("ow:"+u.id,esc(u.name),null,function(){return wrUseRows("D.wall.onWall."+i,u)},3)}).join("")+pipe("wallOnWall.after","")},2)});

/* ----- App › 1.5 Policy: what plays at once (App policy, D.app.effectPolicy) and the visitor gate, read only ----- */
edPart("pol:fx",function(){var g=motionNow();return fo("pol:fx",'What plays at once <span class="sub">· showcase moments, loops in view, the visitor gate</span>',null,function(){
  return row("Showcase moments at once",pslider("D.app.effectPolicy.showcase",1,3,1),"How many showcase moments (a repaint, a window that opens) play at the same time on a wall (the director keeps the rest waiting).")+
    row("Loops in view",pslider("D.app.effectPolicy.loops",1,6,1),"At most this many Wall Life loops play at once; a use past it waits for a slot.")+
    row("During a tour: the rest of the wall",pseg("D.app.effectPolicy.tour",["dim","asis"],["Dimmed","As is"]),"Dimmed (the default): while a tour plays on the wall, the place told is in the spotlight: the other places' markers and names and the wall outside the place dim, the Wall Life loops outside it pause and at most one quiet loop plays inside it. As is: nothing dims or pauses. Either way no Wall Life passes over the place told or its name. Unity: the EffectDirector's tour state.")+
    rowRo("The visitor gate",g.reduce?"Reduced: nothing travels, every look its Reduced form":g.calm?"Calm: no loop the visitor did not start":"Full: every look as it is","What the visitor's Reduce Motion, the phone's setting and the wall's motion level allow now (the gate only ever picks a quieter form; App › Design system's motion level, the scope bar's Reduce motion).")},2)});
/* ----- Places › 3.1 The wall › Everything on this wall (V4): every use on the wall, its look and where, read only, each with Go to ----- */
edPart("wall:all",function(){var us=effectWallUses();return fo("wall:all",'Everything on this wall <span class="sub">· '+us.length+' uses, '+effectCost(us)+' of '+D.wall.budget+' points</span>',null,function(){
  var own=(D.wall.onWall||[]).map(function(u){return refRow(u.name,(effectLook(u.look)||{name:u.look}).name+" · the wall",'data-gonode="3.1"',"Go to the wall","The wall's own Media here (On the wall, above).")}),
    pl=D.wall.pois.map(function(p){return(p.world.onWall||[]).map(function(u){return refRow(u.name,(effectLook(u.look)||{name:u.look}).name+" · "+L(p.name),'data-gonode="3.3.5"',"Go to "+L(p.name),"This place's own Media here (Places › the POI › On the wall).")}).join("")});
  return own.join("")+pl.join("")},2)});

/* ----- Places › 3.3: the places on the wall in the POI list (after the points with a card), the one being edited holding 3.3.3 and
   3.3.5 (a point with a card edits the place it stands on: its place's point) ----- */
function placeEdited(){var id=ui.m&&ui.m.place,p=id&&placeById(id);if(p&&ui.op["poi:"+id])return p;var cur=ui.m&&ui.m.poi||"painting";return D.wall.pois.filter(function(q){return q.point===cur})[0]||null}
function wrPlaceItems(){var ps=poiList(),n=ps.length;return D.wall.pois.filter(function(p){return!p.point}).map(function(p,i){return{fo:"poi:"+p.id,title:(n+i+1)+". "+L(p.name),sub:"on the wall"+(p.soon?" · coming soon":""),count:p.world.shapes.length+(p.world.shapes.length===1?" shape":" shapes"),cur:(ui.m&&ui.m.place)===p.id}})}
ed.addEventListener("toggle",function(e){var d=e.target,id=d.dataset&&d.dataset.fo;if(!id||id.indexOf("poi:")!==0||!d.open||edQuiet(d))return;var pid=id.slice(4),p=placeById(pid);
  if(!p||p.point){if(ui.m)ui.m.place=null;return}ui.m.place=pid;if(LAB.wall!=="lisbon")setWall("lisbon");else renderAll(false)},true);
/* Places › 3.3.1 Identity › Category (round P10.7c, call 147 Q1, in place): the main category (a select of 2.1's rows: the marker's colour
   and symbol) and Also (a chip per other row, at most two pressed: the search's filters, and later the suggestions and the medals, read
   them; the main one is never offered as an Also) */
edPart("pl:cats",function(){var p=placeEdited();if(!p)return note("This point does not stand on the wall's panorama yet: its category comes with it.");var i=D.wall.pois.indexOf(p),al=placeCats(p).slice(1),full=al.length>=CAT_ALSO_MAX;
  return row("Category",psel("D.wall.pois."+i+".category",D.wall.cats.map(function(c){return[c.key,L(c.name)]})),"What the place is: its marker takes the category's colour and symbol (Marker Config › 2.1), and the search's filter chips list it under it.")+
    row("Also",'<div class="filters kcats">'+D.wall.cats.filter(function(c){return c.key!==p.category}).map(function(c){var on=al.indexOf(c.key)>=0;
      return'<button class="chip" type="button" data-placso="'+esc(p.id+"|"+c.key)+'" aria-pressed="'+on+'"'+(full&&!on?" disabled":"")+'>'+esc(L(c.name))+'</button>'}).join("")+'</div>',
      "Up to two more categories the place also is (the castle is Royal and also Military): the search's filter chips count it under each, and finding a category's name finds it. The marker keeps the main one's look.",true)+
    /* round P10.7f (call 145 g; _4.7 §6.6): Today and Built, in place */
    row("Today",pseg("D.wall.pois."+i+".today.state",["standing","part","gone",""],PLACE_TODAY.map(function(x){return x[1]}).concat(["Not set"])),"Is it still standing in the city? Explore's filters offer Still standing, the medals count it (Still standing) and the suggestions link the places you can still visit.")+geoTodayRows(p,i)+
    row("Built",kField('data-plbuilt="'+esc(p.id)+'" value="'+esc((p.built||[]).join(", "))+'" aria-label="Built: its years"'),"The years it was built or rebuilt, comma-separated (1500, 1580). Its eras follow (Languages & Terms › 8.2, kind Era: "+((p.built||[]).map(termEraOf).filter(Boolean).map(function(t){return L(t.name)}).join(" · ")||"none yet")+"): places of the same years are linked.")+twlLostRow(p)});
/* Built typed: its years (whole numbers), one Undo step for the field's edit */
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!t.dataset.plbuilt)return;e.stopImmediatePropagation();var p=placeById(t.dataset.plbuilt);if(!p)return;
  p.built=String(t.value).split(/[,;\s]+/).map(function(x){return parseInt(x,10)}).filter(function(y){return isFinite(y)});clearTimeout(ui.plBuiltT);ui.plBuiltT=setTimeout(function(){renderPhone(true)},250)},true);
/* Places › 3.3.1 Identity › Its facts (round P10.7f, call 145 g; _4.7 §4.1, §6.6): the place's picks from Languages & Terms › 8.2, chips
   in place (one tap a value): People (each with its role), Style, Function, Motifs (beside the ones its section's finds give), and its own
   Interests (beside the roll-up of its blocks'). The suggestions' graph (Linked places, below) and the medals read them */
edPart("pl:facts",function(){var p=placeEdited();if(!p)return note("This point does not stand on the wall's panorama yet: its facts come with it.");var i=D.wall.pois.indexOf(p),f=p.facts||{},
    chips=function(facet,kind){var have=facet==="people"?(f.people||[]).map(function(x){return x.t}):facet==="ints"?(p.ints||[]):(f[facet]||[]);
      return'<div class="filters">'+termsOf(kind).map(function(t){return'<button class="chip" type="button" data-plfact="'+esc(p.id+"|"+facet+"|"+t.id)+'" aria-pressed="'+(have.indexOf(t.id)>=0)+'">'+esc(L(t.name))+'</button>'}).join("")+'</div>'},
    own=p.ints||[],roll=placeInterests(p).filter(function(x){return own.indexOf(x)<0}),fromFinds=placeMotifs(p).filter(function(m){return(f.motif||[]).indexOf(m)<0});
  return row("People",chips("people","person"),"Who it is linked to (8.2, kind Person): the same architect, patron or king links places (\"by the same architect\"). Each pick has its role, below.")+
    (f.people||[]).map(function(x,j){var t=byId(D.wall.terms,x.t);return row("· "+(t?L(t.name):x.t),pseg("D.wall.pois."+i+".facts.people."+j+".role",PLACE_ROLES.map(function(r){return r[0]}),PLACE_ROLES.map(function(r){return r[1]})),"Their part in this place: Azu says \"by the same architect\" for Built it on both.",true)}).join("")+
    row("Style",chips("style","style"),"Its styles (8.2, kind Style): Manueline, Mannerist, Baroque.")+
    row("Function",chips("fn","function"),"What it was for (8.2, kind Function, each with Azu's short phrase: \"a place to pray\").")+
    row("Motifs",chips("motif","motif"),"What it shows (8.2, kind Motif)"+(fromFinds.length?"; from the finds in its section: "+fromFinds.map(function(m){return sgTermName(m)}).join(", "):"")+".")+
    row("Interests",chips("ints","interest"),"What a visitor who cares about these finds here (8.2, kind Interest). Its blocks say their own (their Interests row): "+(roll.length?roll.map(lensName).join(", ")+" (the roll-up, passive)":"none rolled up")+"; pick one here only for a place with no blocks yet, or a theme no block carries.")});
/* a fact chip pressed: the value joins the place's picks or leaves them (a person joins with the role In its story), one Undo step */
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-plfact]");if(!t)return;e.stopPropagation();var q=t.dataset.plfact.split("|"),p=placeById(q[0]);if(!p)return;
  if(q[1]==="ints"){var a=p.ints=p.ints||[],k=a.indexOf(q[2]);if(k<0)a.push(q[2]);else a.splice(k,1);renderAll(true);return}
  var f=p.facts=p.facts||{};if(q[1]==="people"){var ps=f.people=f.people||[],j=ps.map(function(x){return x.t}).indexOf(q[2]);if(j<0)ps.push({t:q[2],role:"story"});else ps.splice(j,1)}
  else{var l=f[q[1]]=f[q[1]]||[],m=l.indexOf(q[2]);if(m<0)l.push(q[2]);else l.splice(m,1)}renderAll(true)},true);
/* an Also chip pressed: the category joins the place's Also (at most two) or leaves it (one Undo step: the Editor's write point) */
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-placso]");if(!t)return;e.stopPropagation();var q=t.dataset.placso.split("|"),p=placeById(q[0]);if(!p||q[1]===p.category)return;
  var a=(p.also||[]).filter(function(k){return k!==p.category}),i=a.indexOf(q[1]);if(i>=0)a.splice(i,1);else if(a.length<CAT_ALSO_MAX)a.push(q[1]);p.also=a;renderAll(true)},true);
/* Places › the POI › 3.3.2 Position and shape › its shapes (round P10.8, _4.5 E4 b): each region shape's Role (Window or door: Dusk
   glows it, Experiences › 6.3); its type and knots are drawn on the wall (the shapes' handles come with 3.3.2's other parts) */
edPart("pl:shapes",function(){var p=placeEdited();if(!p)return note("This point does not stand on the wall's panorama yet: its shapes come with it.");var i=D.wall.pois.indexOf(p),b="D.wall.pois."+i+".world";
  return fo("pl:shapes",'Its shapes <span class="sub">· '+esc(L(p.name))+': '+p.world.shapes.length+(p.world.shapes.length===1?" shape":" shapes")+'</span>',null,function(){return p.world.shapes.length?p.world.shapes.map(function(sh,j){
    return row("Shape · "+sh.name,psel(b+".shapes."+j+".role",REGION_ROLES),"What this "+(sh.type==="points"?"set of points":sh.type)+" is on the wall. Window or door: Dusk (Experiences › 6.3) lights it, one by one from the left with the others. Unity: RegionShape.role (PROPOSED).")}).join(""):note("No shapes on this place yet.")},2)});
edPart("pl:look",function(){var p=placeEdited();if(!p)return note("This point does not stand on the wall's panorama yet: its marker look comes with it.");var i=D.wall.pois.indexOf(p),b="D.wall.pois."+i+".world";
  return fo("pl:look",'Marker look <span class="sub">· '+esc(L(p.name))+': its picks</span>',null,function(){return row("Shows as",psel(b+".presence",[["","Its level's"],["point","A point"],["region","Its regions"],["both","Both"]]),"Its level's layers, or its own.")+
    row("Point look",psel(b+".point",wrLookOpts("point","Its level's")),"Its point's look (Marker Config › Markers).")+row("Region look",psel(b+".region",wrLookOpts("region","Its level's")),"Its shapes' look, unless a shape picks its own.")+
    row("On tap",psel(b+".tap",wrRecipeOpts("Its level's")),"The recipe a tap on it opens (Marker Config › 2.7 On tap › Recipe; its level's, else the app's).")+
    row("On tap · Marker with a model or region",psel(b+".tapMarker",[["","The wall's (Marker Config › 2.7 › Compose)"]].concat(TAP_PARTS.marker.opts.map(function(o){return[o.key,o.name]}))),"While On tap is open on this place, when it has a model or a region: its marker shows, becomes a small dot in the line's ring, or hides (only the ring). Empty: the wall's pick.")+
    p.world.shapes.map(function(sh,j){return row("Shape · "+sh.name,psel(b+".shapes."+j+".look",wrLookOpts("region","The place's")),"This shape's own region look (a quiet look draws nothing at rest: it still anchors a tap and media).")}).join("")},2)});
edPart("pl:onwall",function(){var p=placeEdited();if(!p)return note("This point does not stand on the wall's panorama yet: its Media here on the wall comes with it.");var i=D.wall.pois.indexOf(p);
  return fo("pl:onwall",'On the wall <span class="sub">· '+esc(L(p.name))+': its Media here</span>',null,function(){return(p.world.onWall||[]).length?p.world.onWall.map(function(u,j){var b="D.wall.pois."+i+".world.onWall."+j;
    return fo("pw:"+u.id,esc(u.name)+' <span class="sub">· on '+esc(((p.world.shapes.filter(function(sh){return sh.key===u.placement.anchor})[0])||{name:"the wall"}).name)+'</span>',null,function(){return wrUseRows(b,u)},3)}).join(""):note("No Media here on the wall for this place.")},2)});

/* ----- Marker Config › 2.7 On tap: the Recipe first (round L2c, addendum 2: one model; W's looks merged into the composer), Compose,
   the line, the buttons ----- */
/* its words' owner by name (Languages & Terms, the scope bar's empty list): Marker Config › On tap; each word sits in its element (round
   L3b, locality): a button's and a sub-button's label in its item, Saved in Save's, the summary card's Close in From the search, Coming
   soon under Compose › Body; no Aa bar on the parent (a ⚠ empty row of the scope bar's list opens this foldout, editor/texts.js goOwner) */
COMP["tap:looks"]=["Marker Config","On tap"];
edPart("tap:looks",function(){return fo("tap:looks",'On tap <span class="sub">· what a tap on a place opens: its recipe, its parts, its buttons</span>',null,function(){
  return tapComposeRows()+edRefRow("Its categories: the tag's symbol and name",null,"2.1","cat:table")+
    edRefRow("Place, size and turn: In the world › Wall panel",null,"1.2.11","ap:world")+
    itemList("D.app.onTap.buttons","place",TAP_ROW_MAX,{id:"tapl:buttons",title:"Buttons",item:"button",help:WR_TAP_ACT,words:"inline",labels:{save:[["Label when saved","tap_saved"]]},
      nest:{action:"media",html:function(){return itemList("D.app.onTap.media","place",0,{id:"tapl:media",title:"Its sub-buttons",item:"medium",help:WR_TAP_ACT,exclude:["media"],words:"inline",depth:4,sub:"what Media offers: a place with one of them shows that medium's own button, with several Media opens them (Compose › Sub-buttons open)"})}},
      sub:"the row a tap on a place shows, left to right: each button's action, icon and label; at most "+TAP_ROW_MAX+" shown, never wrapping; Media holds its sub-buttons"})+
    itemList("D.app.onTap.found","place",TAP_ROW_MAX,{id:"tapl:found",title:"From the search",item:"button",help:WR_TAP_ACT,words:"inline",extra:itemLabelRow("Close (✕)","tap_close","The summary card's ✕ (its name for a screen reader), in every language of the wall."),sub:"the summary card's row when a place picked in the search is off the screen"})},2)});
/* round L2b: the composer (world/on-tap-compose.js) in place: the Recipe (one pick sets every part), then Compose, Body first, one row
   per part (its options, "From the recipe" first; an overridden part shows a dot and Back to the recipe), and the code declarations as
   passive rows. Round L3b: an option that cannot work with the parts above it is greyed with its reason and cannot be picked; a part the
   body does not draw is a read-only line; a Body or Recipe pick puts back the overrides that no longer work, in the same Undo step, and
   names them (TAP_CASCADE_NOTE). Every value a design cell: the scope bar's Style x Mode decides where an edit lands */
var TAP_CASCADE_NOTE=null;
function tapOverAt(at){var over={};TAP_PART_ORDER.forEach(function(k){var v=pv("D.app.onTap.compose."+k,at);if(v&&v!=="recipe")over[k]=v});return over}
function tapComposeRows(){var at=scopeBarAt(),rc=pv("D.app.onTap.recipe",at),R=tapRecipe(rc)||TAP_RECIPES[0],over=tapOverAt(at);
  var env=tapEnv(),res=tapComposeResolve(rc,over,env),n=Object.keys(over).length,body=tapDef("body",res.plan.body);
  return row("Recipe",psel("D.app.onTap.recipe",TAP_RECIPES.map(function(r){return[r.key,r.name]})),"One pick sets every part of the panel a tap opens (Compose, below, overrides a part). Premium's default is Fan-out (one piece: the picture bleeding to its edges, the words on a soft ramp of the picture's own tone, the buttons on the same surface), Playful's the Balloon bunch (the buttons as small balloons held under the main balloon, their strings meeting the string to the marker at one point). Plaque, W's Minimal, Sheet with tiles and Card only are recipes too; Radial is Panel + ring. A level or a place may pick its own (Marker Config › 2.2, Places). A design cell: the scope bar's Style and Mode decide where it lands.")+
    (TAP_CASCADE_NOTE?note(esc(TAP_CASCADE_NOTE)):"")+
    (res.warns.length?note("On this phone ("+ph.offsetWidth+" pt wide): "+res.warns.map(function(w){return esc(w.text)}).join(" · "),"warn"):"")+
    fo("tapc:compose",'Compose <span class="sub">· '+esc(R.name)+(n?": "+n+" part"+(n>1?"s":"")+" overridden":": every part from the recipe")+'</span>',null,function(){
      return TAP_PART_ORDER.map(function(k){var P=TAP_PARTS[k],path="D.app.onTap.compose."+k,v=pvBar(path),own=v&&v!=="recipe",mark=own?'<span class="tcpdot" title="Overridden: not the recipe\'s"></span>':"";
        if(res.unused.indexOf(k)>=0&&k!=="body"){var why=body&&body.unused&&!tapUses(res.plan,k)?body.name+": "+body.unused:"no option works with the parts above";
          return rowRo(P.name,"Not used ("+why+")",P.help+" "+(body&&!tapUses(res.plan,k)?"The body "+body.name+" does not draw this part.":"Every option needs a part above that is not picked.")+" Each option's Unity path: "+P.opts.map(function(o){return o.name+": "+o.unity}).join("; ")+".")}
        /* one option alone can be picked here (the rest greyed) and none is overridden: a read-only line naming it and why */
        var live=k==="body"?P.opts:P.opts.filter(function(o){return!tapOptionWhy(k,o.key,res.plan,env)});
        if(live.length===1&&!own){var why1=P.opts.filter(function(o){return o!==live[0]}).map(function(o){return tapOptionWhy(k,o.key,res.plan,env)})[0]||"";
          return rowRo(P.name,live[0].name+" (the only one here: the others "+why1.replace(/^needs /,"need ")+")",P.help+" Each option's Unity path: "+P.opts.map(function(o){return o.name+": "+o.unity}).join("; ")+".")}
        var rk=R.parts[k],rWhy=k==="body"?"":tapOptionWhy(k,rk,res.plan,env),
          opts=[["recipe","From the recipe: "+tapDef(k,rk).name+(rWhy?" · "+rWhy:""),!!rWhy&&!own]].concat(P.opts.map(function(o){var w=k==="body"?"":tapOptionWhy(k,o.key,res.plan,env);return[o.key,o.name+(w?" · "+w:""),!!w]}));
        return row(P.name,psel(path,opts)+(own?segOf([{attrs:'data-set="@'+path+'" data-v="recipe"',label:"Back to the recipe"}],"sm"):""),
          P.help+(k==="body"?" Picking another body may put back the parts that cannot go with it; the Editor names them.":" An option that cannot go with the parts above shows why and cannot be picked.")+" Each option's Unity path: "+P.opts.map(function(o){return o.name+": "+o.unity}).join("; ")+".",false,mark)+
          (k==="body"?itemLabelRow("Coming soon badge","tap_soon","On a place whose story is not written yet: the badge on the body, in every language of the wall.")+itemLabelRow("Coming soon line","tap_soon_line","The line under a Coming soon place's name, in every language of the wall."):"")}).join("")+
        rowRo("Line widths",TAP_DECL.line_pt.straight+" pt core + "+TAP_DECL.halo_pt+" pt halo · from the marker's centre to the body's, behind both","The line's core and halo (one of the two tones always holds on the wall), the anchor ring at the marker, the dot where it meets the panel (R3 §2.1). Declared in code (TAP_DECL; Unity OnTapLine), not an option.")+
        rowRo("Bunch","the button balloons in a column at the main balloon's right ("+TAP_DECL.bunch.slots.length+" places) · their lines split "+TAP_DECL.bunch.knot_pt+" pt under its foot · a ribbon "+TAP_DECL.bunch.rib_pt+" pt under each balloon · turned to its line, at most "+TAP_DECL.bunch.turn_deg+"°","On strings under a balloon (OT-70/74/79, AT-23): each button is a full balloon (pear, line, ribbon with its word) in a near-vertical arc at the main balloon's right, the picture balloon at its upper left; their lines leave one knot under the main balloon's foot and rise into each balloon in a slight S. Media open: its Sub-row. Under a panel they hang in a row ("+TAP_DECL.bunch.gap_pt+" pt off it). Declared in code (TAP_DECL.bunch; Unity OnTapBunchRule), not an option.")+
        rowRo("Picture ramp","light Mode: "+TAP_DECL.ramp.light+" · dark Mode: "+TAP_DECL.ramp.dark+" · from "+Math.round(TAP_DECL.ramp.start*100)+" % of the clear picture · 4.5:1 on the worst pixel","Picture › Bleed: the words stand on a ramp that grows out of the picture, in the picture's own tone: its light paper tone under dark words in the light Mode, its deep tone under light words in the dark Mode. Its strength is the least that keeps every word at 4.5:1 on the picture's worst pixel; it rises smoothly (no band). Declared in code (TAP_DECL.ramp, TAP_DECL.scrim; Unity OnTapScrimRule), not an option.")+
        rowRo("Lift",TAP_DECL.lift_cm+" cm (at most "+TAP_DECL.lift_max_cm+") · layered: picture "+TAP_DECL.layer_k.pic+", words "+TAP_DECL.layer_k.words+", buttons "+TAP_DECL.layer_k.btns,"Lift › Lifted stands the panel this far off the wall; Layered puts each piece at its share of it. Lowered when it would leave the screen. Declared in code (TAP_DECL; Unity OnTapDecl), not an option.")},3)}
/* a Body or Recipe pick: its cell, then the overrides of the same cell that no longer work put back (the same Undo step: the select's
   change opens one), each named in the note under the Recipe; any other part's pick writes only its own cell */
on("setOpt.answer",function(key,v){var m=/^@D\.app\.onTap\.(recipe|compose\.body)$/.exec(key);if(!m)return;var at=scopeBarAt(),path=key.slice(1);scopeSet(path,v,{at:at});
  var res=tapCascade(pv("D.app.onTap.recipe",at),tapOverAt(at),{roles:tapEnv().roles});res.changes.forEach(function(c){scopeSet("D.app.onTap.compose."+c.part,res.over[c.part]||"recipe",{at:at})});
  TAP_CASCADE_NOTE=res.changes.length?(m[1]==="recipe"?"Recipe ":"Body ")+(m[1]==="recipe"?(tapRecipe(v)||{}).name:(tapDef("body",v)||{name:"from the recipe"}).name)+": "+res.changes.map(function(c){return TAP_PARTS[c.part].name+" became "+tapDef(c.part,c.to).name+" (was "+tapDef(c.part,c.from).name+")"}).join(", "):null;
  emit("configChanged");if(ui.tap)tapPaint();renderAll(true);show("main");return true});
/* On tap's button lists (D.app.onTap.buttons, .media, .found): the kit's item list (editor/kit.js itemList) over the action registry,
   scope place; an edit redraws the open tag */
var WR_TAP_ACT="What the button does: one of the app's actions (the card, the guide on this place, Save, the media slot, Take me there, a medium; a new one a feature registers shows here). A place that does not offer it shows no button there.";
on("itemList.changed",function(path){if(/^D\.app\.onTap\./.test(path)&&ui.tap)tapPaint()});

/* ----- each row's demo: the Lisbon 1755 wall, the layer ringed; an On-tap row opens On tap on a place that shows it; a place's row on
   that place ----- */
function wrDemoWall(){if(LAB.wall!=="lisbon")setWall("lisbon")}
rowDemos(function(key){if(/^D\.app\.onTap\./.test(key))return{wall:true,wait:0,act:function(){wrDemoWall();var p=D.wall.pois.filter(function(q){return q.card&&tapMedia(q).length>1})[0]||D.wall.pois.filter(function(q){return q.card==="painting"})[0];if(p){tapOpen(p.id);if(/\.sub$/.test(key)&&ui.tap){ui.tap.media=true;tapPaint()}}},ring:function(){var a=(/^D\.app\.onTap\.(\w+)$/.exec(key)||[])[1];return(a&&a!=="order"?'.tapc [data-tapact="'+a+'"]|':"")+".tapc"}};
  var lk=/^D\.effects\.looks\.(\d+)\.o\./.exec(key);if(lk&&effectKindOf(D.effects.looks[+lk[1]])==="wall life")return;
  var pl=/^D\.wall\.pois\.(\d+)\./.exec(key);
  if(/^D\.app\.effectPolicy\./.test(key))return{wall:true,wait:0,act:function(){wrDemoWall();worldReveal()},ring:"#world"};
  if(lk||/^D\.effects\.picks\.(point|region|marker effect)$/.test(key)||/^D\.wall\.(levels|onWall|cats|conditions)\./.test(key)||pl)return{wall:true,wait:0,act:function(){wrDemoWall();if(pl){var p=D.wall.pois[+pl[1]];if(p&&p.card)tapOpen(p.id)}},ring:"#world"}});
/* the self-test: a world row changes what the layer resolves and draws: each place's picks, presence and resolved looks, the wall's uses,
   and every marker and On-tap look as resolved (the drawing's inputs: an edit to a look no place picks yet shows as soon as one does) */
function worldSig(){return JSON.stringify(["point","region","marker effect"].map(function(k){return effectLooks(k).map(function(l){var r=effectResolve({look:l.id});return[r.o,r.fx.form]})}).concat([D.effects.picks]))+JSON.stringify(D.wall.pois.map(function(p){return p.world}))+JSON.stringify(D.wall.pois.map(function(p){return[placePresence(p),placeLook(p,"point").o,p.world.shapes.map(function(sh){return placeLook(p,"region",sh).o}),(placeLook(p,"on tap")||{}).o,(p.world.onWall||[]).map(function(u){var r=effectResolve(u);return r&&[r.id,r.o,r.fx.cue,r.fx.intensity]})]}).concat([(D.wall.onWall||[]).map(function(u){var r=effectResolve(u);return r&&[r.id,r.o,r.fx.cue,r.fx.intensity]}),D.wall.levels]))}
on("modelSig.sig",function(h){return sigWant(/^@D\.(wall\.(pois|levels|onWall)|effects\.(picks|looks))/)?h+"#world:"+worldSig():h});
/* the vocabularies (2.1, 2.4 › Condition): what each place's marker draws from them, read through the lookups (its category's colour,
   symbol and words; its step's line style, badge and words), and every row as its users draw it, used by a place or not (the filter chips
   draw every category: its symbol and words; the card's condition part draws a step: its badge, line and words) */
on("modelSig.sig",function(h){return sigWant(/^@D\.wall\.(cats|conditions)/)?h+"#vocab:"+JSON.stringify(D.wall.pois.map(function(p){var c=wallCat(p),s=conditionStep(p.status);return[c.color,c.symbol,c.name,s&&[s.line.key,s.row.badge,s.row.name,s.i]]}))+
  D.wall.cats.map(function(c){var r=wallCat({category:c.key});return compHtml("chip",{label:L(r.name),icon:r.symbol})+c32(r.color,1)}).join("")+D.wall.conditions.map(function(c){return conditionHtml(c.key,"marker")}).join(""):h});
on("modelSig.sig",function(h){return sigWant(/^@D\.app\.onTap/)?h+"#tapbtns:"+JSON.stringify(D.wall.pois.map(function(p){return[tapButtons(p),tapMedia(p),tapItems(D.app.onTap.found,p)]}))+"#tapworld:"+JSON.stringify([D.wall.pois.map(function(p){return tapPlanFor(p)}),Math.round(wpReachPx())]):h});
/* App policy: the director's slots on the wall (how many showcases and loops it lets play at once) */
on("modelSig.sig",function(h){return sigWant(/^@D\.app\.effectPolicy/)?h+"#policy:"+D.app.effectPolicy.showcase+"/"+D.app.effectPolicy.loops+"/"+JSON.stringify(D.app.effectPolicy.guard):h});
/* the self-test's texts walk (Lab only) runs on timers under the headless page's virtual time, which a frame loop that never sleeps keeps
   from running out: a row's demo left on the Lisbon 1755 wall (its Wall Life loops forever) goes back to the card's wall first */
on("selfTestWords.before",function(){if(LAB.wall==="lisbon")setWall("ribeira")});

/* ----- the world container in the Editor (round V9L2: each client in its own node; round WC-L1, WP-67: defined on the App tab).
   App › 1.2.11 In the world (ap:world) defines it: the general rules (the screen band's margin, the default turn cap, what a piece does
   under an open control; who gives way and how far it reads, read only), the classes (a row each: its cell), Guiding to the place (2 m /
   4 m) and the read-only list of who uses it and what each changed, each a link to its node. Marker Config › 2.5 In the world (g:world)
   holds only what this wall changes: the same fields, empty = the App tab's. Each client edits its own cell in an "In the world" part on
   its own node (wcPart): On tap (2.7), the card on the wall and its line (4.9), Azu (7.1), the markers (2.4), the labels (2.3), Time's
   patches (3.1.4). An empty field inherits client › wall › App tab › code (world/world.js worldClassOf, worldRule) and shows the
   inherited value greyed with "inherits" (its tooltip names the level); a set value carries "Own · Reset". Numbers are typed fields with
   their step, never sliders (WP-65). Unity: AppWorldDocument (app/world.json), WorldDocument (the wall's world.json, the override), each
   owner's file for its cell; WorldClassResolver ----- */
COMP["ap:world"]=["App","In the world"];
COMP["g:world"]=["Marker Config","In the world: this wall changes"];
var WR_TURN_MODES=[["cap","Toward the camera, up to a cap"],["face","Faces the camera"],["up","Faces the camera, up = the world's"],["plane","Lies on the wall"],["inherit","As its marker"]];
var WR_HIDE=[["hide","Hides"],["fade","Fades"],["stay","Stays"]];
var WR_SIZE_RANGE={panel:{cm:[20,120,5],min:[10,60,5],max:[30,90,5]},azu:{cm:[5,40,1],min:[44,120,4],max:[64,160,4]},marker:{min:[44,96,2]},line:{cm:[0.1,2,0.1],min:[1,6,0.5]},
  object3d:{cm:[5,300,5],min:[10,60,5],max:[30,90,5]}};
/* the levels an empty field names as where it inherits from */
var WR_LEVEL={wall:"this wall (Marker Config › 2.5)",app:"the App tab (1.2.11)",code:"the framework's default"};
function wcSet(v){return v!=null&&v!==""}
function wcName(list,k){var m=list.filter(function(x){return x[0]===k})[0];return m?m[1]:String(k)}
function wcGet(o,p){return p.split(".").reduce(function(a,k){return a==null?a:a[k]},o)}
/* a number row on a path whose empty value inherits: a typed field with its step (WP-65), empty showing the inherited value greyed and
   "inherits" after the label (its tooltip says from where); set, "Own · Reset" (empties it). inh: a number, or words ("the model's") */
function wcNum(label,path,r,inh,from,h,unit){var v=getPath(path),own=wcSet(v),is=wcSet(inh)?inh+(typeof inh==="number"?unit||"":""):"none",
    mark=own?'<span class="sct own" data-set="wc.reset" data-v="'+esc(path)+'" role="button" tabindex="0" title="Set here: Reset empties it, so it inherits '+esc(is)+' from '+esc(from)+' again">Own · Reset</span>':
      '<span class="sct inh" title="Empty: it inherits '+esc(is)+' from '+esc(from)+'">inherits</span>';
  return row(label,numBox("@"+path,r[0],r[1],r[2],own?v:"",wcSet(inh)?inh:""),h,false,mark)}
/* a choice row on a path whose empty value inherits: "As … (the inherited choice)" first, pressed while empty */
function wcSeg(label,path,list,inhKey,from,h,first){var v=getPath(path),cur=wcSet(v)?String(v):"";
  return row(label,seg("@"+path,[""].concat(list.map(function(x){return x[0]})),[first||"As "+from+" ("+wcName(list,inhKey)+")"].concat(list.map(function(x){return x[1]})),cur),h)}
/* where an empty field inherits from, below the level that holds it (lv: "client", "wall" or "app"): the first level below that sets the
   class's cell field f, then (turn.cap, hide) the first that sets the general rule, else the framework (worldClassOf's order) */
function wcFrom(cls,f,lv,rule){var L=[["wall",D.wall.world],["app",D.app.world]].slice(lv==="client"?0:lv==="wall"?1:2),i;
  for(i=0;i<L.length;i++)if(wcSet(wcGet(((L[i][1]||{}).classes||{})[cls],f)))return WR_LEVEL[L[i][0]];
  if(rule)for(i=0;i<L.length;i++)if(wcSet(wcGet(L[i][1]||{},rule)))return WR_LEVEL[L[i][0]];return WR_LEVEL.code}
/* where an empty general rule inherits from (lv: "wall" or "app") */
function wcRuleFrom(path,lv){return lv==="wall"&&wcSet(wcGet(D.app.world,path))?WR_LEVEL.app:WR_LEVEL.code}
/* ----- a class's cell rows (b: the cell's path; key: a client's key or a class's; cls its class; lv the level holding the cell) ----- */
function wcCellRows(b,key,cls,lv){var k=cls,inh=worldClassOf(key,lv==="client"?"wall":lv==="wall"?"app":"code"),now=worldClassOf(key,lv==="client"?"client":lv),R=WR_SIZE_RANGE[k]||{},z=inh.size,
    u=function(x){return x==="%"?" %":" px"},F=function(f,rule){return wcFrom(k,f,lv,rule)},h="";
  if(k==="label")h+=rowRo("Turn","As its marker","A name turns with its marker (2.4 › In the world).");
  else if(k==="line"||k==="patch")h+=rowRo("Turn","Lies on the wall","Declared by the piece: it lies on the wall's plane.");
  else{h+=wcSeg("Turn",b+".turn.mode",WR_TURN_MODES.filter(function(m){return m[0]!=="inherit"}),inh.turn.mode,F("turn.mode"),"How it turns as the visitor walks round: toward the camera up to a cap, always facing it (up = the world's: a marker stays upright), or lying on the wall's plane.");
    if(now.turn.mode==="cap")h+=wcNum("Turn, at most",b+".turn.cap",[0,90,5],inh.turn.cap,F("turn.cap","turn.cap"),"0: it lies on the wall; 90: it always faces the phone; between: it turns toward the phone up to this angle and the rest of the angle is seen. Empty: the level named by inherits.","°")}
  if(k==="marker")h+=edRefRow("Size on the wall: cm per level",null,"2.2","g:6");
  else if(R.cm)h+=wcNum("Size on the wall (cm)",b+".size.cm",R.cm,k==="object3d"&&!wcSet(z.cm)?"the model's":z.cm,F("size.cm"),k==="panel"?"Its width on the real wall: 60 cm by default; its content is drawn at its own width (the card: 390 px) and scaled as a whole.":k==="azu"?"Azu's height on the real wall (15 cm by default).":k==="object3d"?"Its width on the real wall: empty, the model's own; it turns on its axis only.":"Its width on the real wall."," cm");
  else h+=rowRo("Size",k==="label"?"the marker's ratio":"exact cm on the tiles","Declared by the piece: "+(k==="label"?"a name follows its marker's size.":"a patch covers its tiles exactly."));
  if(R.min)h+=wcNum("At least on the screen ("+z.min_u+")",b+".size.min",R.min,z.min,F("size.min"),k==="panel"||k==="object3d"?"Its floor as a share of the screen's width (20 % by default: far away it is small; the visitor walks closer or pinches).":k==="marker"?"A tap target never under 44 px.":"Never smaller than this on the screen.",u(z.min_u));
  if(R.max)h+=wcNum("At most on the screen ("+z.max_u+")",b+".size.max",R.max,z.max,F("size.max"),"Never larger than this on the screen.",u(z.max_u));
  h+=wcSeg("Under an open control",b+".hide",WR_HIDE,inh.hide,F("hide","hide"),"What it does under an open control (the Mini, a sheet, the guide's panel, the pop-out). Empty: the level named in the first choice.");
  if(k==="panel"||k==="object3d")h+=wcNum("Line, at most (cm)",b+".line_cm",[20,150,5],inh.line_cm,F("line_cm"),"How far from its place it may stand, in cm on the real wall (60 by default): the side with the most free wall within it, clear of the place, the other markers, the search and the bar."," cm");
  return h+rowRo("Gives way to",worldGivesWayTo(k),"The one ladder, in code (App › 1.2.11 In the world): an open panel › Azu › the markers › the labels; lines, patches and a 3D object never move.")}
/* ----- the general rules on a level (b: "D.app.world" or "D.wall.world"; lv: "app" or "wall") ----- */
function wcRuleRows(b,lv){var tok=parseFloat(themeVar("--ts-space-4"))||16,m=lv==="wall"?worldRule("band.margin","app"):null,inh=function(p){return worldRule(p,lv==="wall"?"app":"code")};
  return wcNum("Screen band margin (px)",b+".band.margin",[0,40,2],wcSet(m)?+m:tok,wcSet(m)?WR_LEVEL.app:"the theme (space-4)","The free band every piece keeps inside: the screen less this margin, the top row (the search, a route's strip, a notice under the search), the bar and every open control that reaches below "+Math.round(WORLD_LOW_SHARE*100)+" % of the screen's height (the Mini, a sheet, the guide's panel, the pop-out; that share is a rule in code)."," px")+
    wcNum("Turn, at most (default)",b+".turn.cap",[0,90,5],+inh("turn.cap"),wcRuleFrom("turn.cap",lv),"Every piece that turns toward the camera up to a cap (the wall panel, a 3D object) takes this cap unless its class or its own In the world sets one: 0 lies on the wall, 90 always faces the phone, between it turns up to this angle and the rest of the angle is seen (30 by default).","°")+
    wcSeg("Under an open control (default)",b+".hide",WR_HIDE,inh("hide")||"",wcRuleFrom("hide",lv),"What a piece does under an open control (the Mini, a sheet, the guide's panel, the pop-out) unless its class or its own In the world says: empty, each class's default (panels, Azu, markers and names hide; lines fade; patches stay).",wcSet(inh("hide"))?null:"Each class's own")}
/* ----- Guiding to the place on a level: the distances (metres on the wall from the anchor); burst always past squeeze ----- */
function wcGuideRows(b,lv){var from=function(p){return wcRuleFrom(p,lv)},inh=function(p){return +worldRule(p,lv==="wall"?"app":"code")},s=+worldRule("guide.squeeze_m",lv),u=+worldRule("guide.burst_m",lv);
  return wcNum("Squeezed from (m)",b+".guide.squeeze_m",[1,6,0.5],inh("guide.squeeze_m"),from("guide.squeeze_m"),"Its place off the screen this far on the wall from its anchor: the panel slides to the edge the line leaves by and is squeezed against it, the edge's chevron and glow lit there (2 m by default)."," m")+
    wcNum("Bursts at (m)",b+".guide.burst_m",[2,10,0.5],inh("guide.burst_m"),from("guide.burst_m"),"This far it bursts into the small panel at that edge: its photo and name, a gold rim and the chevron blinking (4 m by default)."," m")+
    (u>s?"":note("Bursts at must be farther than Squeezed from: the framework's "+WORLD_RULES_DEF.guide.squeeze_m+" m and "+WORLD_RULES_DEF.guide.burst_m+" m are used until it is.","warn"))+
    (lv==="app"?edRefRow("The edge's glow: each style's glow tokens",null,"1.2.1","ap:look"):"")}
/* ----- the classes table on a level: a row each (collapsed: the class, who declares it, what this level changes) ----- */
function wcClassRows(b,lv){return WORLD_CLASSES.map(function(c){var ch=worldCellChanged(((getPath(b)||{}).classes||{})[c.key],c.key);
  return fo((lv==="app"?"apw:":"gw:")+c.key,esc(c.name)+' <span class="sub">· '+esc(c.who)+(ch.length?" · changes: "+esc(ch.join(", ")):"")+'</span>',null,function(){return wcCellRows(b+".classes."+c.key,c.key,c.key,lv)},3)}).join("")}
/* ----- App › 1.2.11 In the world ----- */
edPart("ap:world",function(){return fo("ap:world",'In the world <span class="sub">· every piece placed on the wall: its rules, its classes, guiding to its place; a wall changes them in its 2.5, a piece in its own node</span>',null,function(){
  return '<div class="sub2 gth">General rules</div>'+wcRuleRows("D.app.world","app")+
    rowRo("Who gives way","an open panel › Azu › the markers › the labels; lines and patches never move","The one ladder, in code (never a cell): a piece lower on it moves or hides for one higher. Among markers the level decides; a tie: the lower priority gives way.")+
    rowRo("Readable","up to about 1.1 m","Passive: text M on a 60 cm panel at 20 % of the screen reads down to ~11 px at about 1.1 m; farther, the visitor walks closer or pinches.")+
    '<div class="sub2 gth">Classes <span class="sub">· a row each; empty = the framework\'s; each piece changes its own in its node</span></div>'+wcClassRows("D.app.world","app")+
    '<div class="sub2 gth">Guiding to the place <span class="sub">· its place off the screen: squeezed against the edge, then the small panel</span></div>'+wcGuideRows("D.app.world","app")+
    '<div class="sub2 gth">Who uses it and what it changes <span class="sub">· read only; each one\'s values in its own node</span></div>'+
    WORLD_CLIENTS.map(function(c){var ch=worldChanged(c.key),cl=WORLD_CLASSES.filter(function(x){return x.key===c.cls})[0].name;
      return edRefRow(c.name===cl?c.name:c.name+" · "+cl,null,c.node,"wc:"+c.key).replace('<div><button','<div><span class="uses">'+esc(ch.length?ch.join(", "):"inherits everything")+'</span> <button')}).join("")+
    rowRo("3D object (planned)","planned: a model placed on the wall (Library › 5.2 Media looks, with the 3D media)","Its cell comes with the 3D media's own In the world; until then the class above holds its values.")+
    WORLD_LINES.map(function(l){return edRefRow(l.name+" · Line ("+l.at+")",null,l.node)}).join("")},1)});
/* ----- Marker Config › 2.5 In the world: only what this wall changes ----- */
edPart("g:world",function(){return fo("g:world",'This wall changes <span class="sub">· the App tab\'s In the world for this wall only; empty = the App\'s (1.2.11)</span>',null,function(){
  return wcRuleRows("D.wall.world","wall")+'<div class="sub2 gth">Classes <span class="sub">· a row each; empty = the App\'s</span></div>'+wcClassRows("D.wall.world","wall")+
    '<div class="sub2 gth">Guiding to the place</div>'+wcGuideRows("D.wall.world","wall")+
    edRefRow("Every wall's rules, the ladder and who uses them: App › 1.2.11 In the world",null,"1.2.11","ap:world")},2)});
/* ----- each client's In the world part, on its own node ----- */
function wcPart(key){var c=worldClient(key);return wcCellRows(c.path,key,c.cls,"client")+edRefRow("The rules for every piece: App › 1.2.11 In the world",null,"1.2.11","ap:world")}
WORLD_CLIENTS.forEach(function(c){COMP["wc:"+c.key]=[c.name,"In the world"];
  edPart("wc:"+c.key,function(){return fo("wc:"+c.key,(c.key==="cardline"?'Its line <span class="sub">· from the tablet to its place':'In the world <span class="sub">· its turn, size and place among the pieces on the wall')+'; empty = this wall\'s (2.5), else the App\'s (1.2.11)</span>',null,function(){return wcPart(c.key)},2)})});
/* Own · Reset: the field empties and inherits again (one Undo step) */
on("setOpt.answer",function(key,v){if(key!=="wc.reset")return;setPath(v,null);renderAll(true);show("main");return true});
/* the demos: a panel's on the wall (the card on the wall, or On tap's float: world-rows' own D.app.onTap demo), Azu's a tour on the wall,
   the rules, the classes, the guide's distances, the markers', the labels' and the patches' the card on the wall over the places (its line too) */
rowDemos(function(key){if(/^D\.guide\.azu\.world\./.test(key))return{wall:true,wait:0,act:function(){wtDemoTour("g3")},ring:".azfab|.wt-ball"};
  if(/^D\.(app\.world|wall\.(world|markers\.world|labels\.world|time\.patches\.world)|card\.onWall\.world)\./.test(key))return{wall:true,wait:0,act:function(){cwDemo()},ring:".cwall .wpanel"}});
/* the self-test's signature: what each client's readers make of its class (the panels' scale, reach and turn at 30°, the tablet as placed
   and under a control, its line, Azu's size, what hides under the open panel), every class as resolved, the guide's distances, and the band */
on("modelSig.sig",function(h){if(!sigWant(/^@D\.(app\.world|wall\.(world|markers|labels|time\.patches)|app\.onTap\.world|card\.onWall\.world|guide\.azu)\./))return h;var t=ph.querySelector(".cwall .wpanel"),B=worldBand();
  return h+"#world:"+(t?t.style.cssText+(t.classList.contains("wp--under")?"under":""):"")+":"+(WORLD.placed||[]).filter(function(q){return q.hidden}).length+":"+
    JSON.stringify([["ontap","cardwall"].map(function(c){return[wpScale(c).toFixed(3),Math.round(wpReachPx(c)),worldTurn(30,c)]}),wpLineWidth().toFixed(2),Math.round(wtAzuSize()),
      worldClassOf("markers").hide,worldClassOf("labels").hide,worldClassOf("cardwall").hide,[B.x0,B.y0,B.x1,B.y1].map(Math.round),
      WORLD_CLASSES.map(function(c){return worldClassOf(c.key)}),worldGuide()])});
