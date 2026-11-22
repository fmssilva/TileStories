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
  label_style:[["chip","Glass chip"],["halo","Words with a halo"]],label_face:[["body","Body face"],["display","Display face"]],label_pos:[["right","Right"],["below","Below"]],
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
function wrLookOpts(kind,first){return(first?[["",first]]:[]).concat(effectLooks(kind).map(function(l){return[l.id,l.name]}))}

/* ----- Marker Config › 2.4 Markers: the wall's default picks, the point, region and marker effect looks ----- */
edPart("mk:looks",function(){return fo("mk:looks",'Marker looks <span class="sub">· point, region and marker effect looks, and the wall\'s default picks</span>',null,function(){
  return note("A place shows its level's looks unless it picks its own (Places › the POI › Marker look); a level with no pick takes the wall's default below. An edit to a look reaches every place that uses it.")+
    row("Point look (default)",psel("D.effects.picks.point",wrLookOpts("point")),"The point look of every level and place that picks none.")+
    row("Region look (default)",psel("D.effects.picks.region",wrLookOpts("region")),"The region look of every level and shape that picks none.")+
    row("Marker effect (default)",psel("D.effects.picks.marker effect",wrLookOpts("marker effect")),"The pin's ring on the card's wall: the marker effect look it plays.")+
    fo("mk:pt","Point looks",null,function(){return effectLooks("point").map(function(l){return wrLookFo(l,null,4)}).join("")},3)+
    fo("mk:rg","Region looks",null,function(){return effectLooks("region").map(function(l){return wrLookFo(l,WR_REGION,4)}).join("")},3)+
    fo("mk:fx","Marker effects",null,function(){return effectLooks("marker effect").map(function(l){return wrLookFo(l,null,4)}).join("")},3)},2)});

/* ----- 2.2 Hierarchy Levels: each level's layers, picks and reveal delay ----- */
edPart("lv:looks",function(){return fo("lv:looks",'The wall\'s levels <span class="sub">· what each level shows and the looks it picks</span>',null,function(){
  return D.wall.levels.map(function(l,i){var b="D.wall.levels."+i;return fo("lv:"+l.key,esc(L(l.name)),null,function(){
    return row("Point",pseg(b+".layers.point",["true","false"],["On","Off"]),"Its places show a point at rest.")+row("Region",pseg(b+".layers.region",["true","false"],["On","Off"]),"Its places show their regions at rest.")+
      row("Label",pseg(b+".layers.label",["true","false"],["On","Off"]),"Its places show their names.")+
      row("Point look",psel(b+".point",wrLookOpts("point","The wall's default")),"The point look its places take (Marker looks, 2.4).")+
      row("Region look",psel(b+".region",wrLookOpts("region","The wall's default")),"The region look its places' shapes take.")+
      row("On-tap look",psel(b+".tap",wrLookOpts("on tap","The app's default")),"What a tap on one of its places shows (App › Screens › On tap).")+
      row("Reveal delay (s)",pslider(b+".reveal_delay_s",0,3,0.1),"Its places appear this long after the wall is found (lower levels later).")},3)}).join("")},2)});

/* ----- Places › 3.1 The wall: its own Media here on the wall and the budget every use counts against ----- */
function wrUseRows(b,u){var kind=(effectLook(u.look)||{}).kind||"wall life",m3=kind==="model on wall";
  return row("Look",psel(b+".look",wrLookOpts(kind)),(m3?"How the place's 3D model shows on the wall (Library › 5.2: Stands, or The lost building rises)":"The Wall Life look this use plays (Library › 5.2)")+"; another look is a new named look, never a value changed here.")+
  (m3?row("Height (cm)",pslider(b+".placement.height_cm",10,60,1),"How tall the model stands on the wall (its placement; the model is its place's card's 3D Model block, Places › Media).")+
    refRow("Model","the card's 3D Model block",'data-gonode="3.3.4"',"Edit in Places › Media","Its configuration (the model, the start yaw, Show it on the wall) is the card's 3D Model block, read by its key."):"")+
  row("Intensity",pseg(b+".intensity",["soft","normal","strong"],["Soft","Normal","Strong"]),"How strongly it plays on the wall (its look's strength knobs scaled).")+
  row("Cue",psel(b+".cue",EFFECT_CUES.map(function(c){return[c.id,c.name]})),"When it plays.")}
edPart("wall:onwall",function(){var cost=effectCost(effectWallUses());return fo("wall:onwall",'On the wall <span class="sub">· its Media here, and the budget</span>',null,function(){
  return rowRo("Budget",cost+" of "+D.wall.budget+" points","Every use on the wall (the wall's own and its places') counts its look's cost class; the build fails a wall over its budget.")+
    (D.wall.onWall||[]).map(function(u,i){return fo("ow:"+u.id,esc(u.name),null,function(){return wrUseRows("D.wall.onWall."+i,u)},3)}).join("")},2)});

/* ----- App › 1.5 Policy: what plays at once (App policy, D.app.effectPolicy) and the visitor gate, read only ----- */
edPart("pol:fx",function(){var g=motionNow();return fo("pol:fx",'What plays at once <span class="sub">· showcase moments, loops in view, the visitor gate</span>',null,function(){
  return row("Showcase moments at once",pslider("D.app.effectPolicy.showcase",1,3,1),"How many showcase moments (a repaint, a window that opens) play at the same time on a wall (the director keeps the rest waiting).")+
    row("Loops in view",pslider("D.app.effectPolicy.loops",1,6,1),"At most this many Wall Life loops play at once; a use past it waits for a slot.")+
    rowRo("The visitor gate",g.reduce?"Reduced: nothing travels, every look its Reduced form":g.calm?"Calm: no loop the visitor did not start":"Full: every look as it is","What the visitor's Reduce Motion, the phone's setting and the wall's motion level allow now (the gate only ever picks a quieter form; App › Design system's motion level, the scope bar's Reduce motion).")},2)});
/* ----- Places › 3.1 The wall › Everything on this wall (V4): every use on the wall, its look and where, read only, each with Go to ----- */
edPart("wall:all",function(){var us=effectWallUses();return fo("wall:all",'Everything on this wall <span class="sub">· '+us.length+' uses, '+effectCost(us)+' of '+D.wall.budget+' points</span>',null,function(){
  var own=(D.wall.onWall||[]).map(function(u){return refRow(u.name,(effectLook(u.look)||{name:u.look}).name+" · the wall",'data-gonode="3.1"',"Go to the wall","The wall's own Media here (On the wall, above).")}),
    pl=D.wall.pois.map(function(p){return(p.world.onWall||[]).map(function(u){return refRow(u.name,(effectLook(u.look)||{name:u.look}).name+" · "+L(p.name),'data-gonode="3.3.5"',"Go to "+L(p.name),"This place's own Media here (Places › the POI › On the wall).")}).join("")});
  return own.join("")+pl.join("")},2)});

/* ----- Places › 3.3: the places on the wall in the POI list (after the points with a card), the one being edited holding 3.3.3 and
   3.3.5 (a point with a card edits the place it stands on: its place's point) ----- */
function placeById(id){return D.wall.pois.filter(function(p){return p.id===id})[0]||null}
function placeEdited(){var id=ui.m&&ui.m.place,p=id&&placeById(id);if(p&&ui.op["poi:"+id])return p;var cur=ui.m&&ui.m.poi||"painting";return D.wall.pois.filter(function(q){return q.point===cur})[0]||null}
function wrPlaceItems(){var ps=poiList(),n=ps.length;return D.wall.pois.filter(function(p){return!p.point}).map(function(p,i){return{fo:"poi:"+p.id,title:(n+i+1)+". "+L(p.name),sub:"on the wall"+(p.soon?" · coming soon":""),count:p.world.shapes.length+(p.world.shapes.length===1?" shape":" shapes"),cur:(ui.m&&ui.m.place)===p.id}})}
ed.addEventListener("toggle",function(e){var d=e.target,id=d.dataset&&d.dataset.fo;if(!id||id.indexOf("poi:")!==0||!d.open||edQuiet(d))return;var pid=id.slice(4),p=placeById(pid);
  if(!p||p.point){if(ui.m)ui.m.place=null;return}ui.m.place=pid;if(LAB.wall!=="lisbon")setWall("lisbon");else renderAll(false)},true);
edPart("pl:look",function(){var p=placeEdited();if(!p)return note("This point does not stand on the wall's panorama yet: its marker look comes with it.");var i=D.wall.pois.indexOf(p),b="D.wall.pois."+i+".world";
  return fo("pl:look",'Marker look <span class="sub">· '+esc(L(p.name))+': its picks</span>',null,function(){return row("Shows as",psel(b+".presence",[["","Its level's"],["point","A point"],["region","Its regions"],["both","Both"]]),"Its level's layers, or its own.")+
    row("Point look",psel(b+".point",wrLookOpts("point","Its level's")),"Its point's look (Marker Config › Markers).")+row("Region look",psel(b+".region",wrLookOpts("region","Its level's")),"Its shapes' look, unless a shape picks its own.")+
    row("On-tap look",psel(b+".tap",wrLookOpts("on tap","Its level's")),"What a tap on it shows (App › Screens › On tap).")+
    p.world.shapes.map(function(sh,j){return row("Shape · "+sh.name,psel(b+".shapes."+j+".look",wrLookOpts("region","The place's")),"This shape's own region look (a quiet look draws nothing at rest: it still anchors a tap and media).")}).join("")},2)});
edPart("pl:onwall",function(){var p=placeEdited();if(!p)return note("This point does not stand on the wall's panorama yet: its Media here on the wall comes with it.");var i=D.wall.pois.indexOf(p);
  return fo("pl:onwall",'On the wall <span class="sub">· '+esc(L(p.name))+': its Media here</span>',null,function(){return(p.world.onWall||[]).length?p.world.onWall.map(function(u,j){var b="D.wall.pois."+i+".world.onWall."+j;
    return fo("pw:"+u.id,esc(u.name)+' <span class="sub">· on '+esc(((p.world.shapes.filter(function(sh){return sh.key===u.placement.anchor})[0])||{name:"the wall"}).name)+'</span>',null,function(){return wrUseRows(b,u)},3)}).join(""):note("No Media here on the wall for this place.")},2)});

/* ----- App › 1.3 Screens › On tap: the default look and each On-tap look ----- */
edPart("tap:looks",function(){return fo("tap:looks",'On tap <span class="sub">· what a tap on a place shows: its look, and the app\'s default</span>',null,function(){
  var tags=Object.keys(TAP_TAGS).map(function(k){return[k,TAP_TAGS[k].name]}).concat([["none","None"]]),acts=Object.keys(TAP_ACTS).map(function(k){return[k,TAP_ACTS[k].name]}).concat([["none","None"]]);
  return row("On-tap look (default)",psel("D.effects.picks.on tap",wrLookOpts("on tap")),"Every level and place that picks none shows this.")+
    effectLooks("on tap").map(function(l){var i=D.effects.looks.indexOf(l),b="D.effects.looks."+i+".o";return fo("wl:l:"+l.id,esc(l.name)+' <span class="sub">· used by '+effectUsesOf(l.id).length+'</span>',null,function(){
      return row(effectLabel("focus"),psel(b+".focus",WR_OPTS.focus),WR_HELP)+row(effectLabel("tag"),psel(b+".tag",tags),WR_HELP)+row(effectLabel("place"),psel(b+".place",WR_OPTS.place),WR_HELP)+
        row(effectLabel("actions"),psel(b+".actions",acts),WR_HELP)+row(effectLabel("sheet"),psel(b+".sheet",WR_OPTS.sheet),WR_HELP)+row(effectLabel("gap"),pslider(b+".gap",0,20,1),WR_HELP)+looksDecl(l)+looksUses(l)},3)}).join("")+
    '<div class="sub2 gth">Media buttons <span class="sub">· round buttons in the look\'s one row, each shown when the place\'s card has its medium</span></div>'+
    row("Then & now",pseg("D.app.onTap.then_now",["auto","off"],["When the place has one","Off"]),"Opens the place's Compare full screen: its Before and After block (Places › its POI › Media). A place with none shows no button.")+
    row("Gallery",pseg("D.app.onTap.gallery",["auto","off"],["When the place has one","Off"]),"Opens the place's pictures in the viewer, full screen (swipe, zoom). A place with no Gallery shows no button.")+
    row("3D",pseg("D.app.onTap.model_screen",["auto","off"],["When the place has one","Off"]),"Opens the place's 3D model full screen (a drag turns it): its card's 3D Model block (Places › its POI › Media). A place with none shows no button.")+
    row("360",pseg("D.app.onTap.pano",["auto","off"],["When the place has one","Off"]),"Opens the place's 360 panorama full screen (a drag looks around): its card's 360 Panorama block (Places › its POI › Media). A place with none shows no button.")+
    row("Button order",wrTapOrder(),"The order of the one row of buttons a tap on a place shows (Story, Tour, Ask, Save and the media buttons), at most 8; ‹ › moves a button. A button the place does not offer leaves no gap.")},2)});
/* the order's control: each button by its name, ‹ › moving it (one Undo step each) */
var WR_TAP_NAMES={card:"Story",tour:"Tour",ask:"Ask",save:"Save",then_now:"Then & now",gallery:"Gallery",model_screen:"3D",pano:"360"};
function wrTapOrder(){var o=D.app.onTap.order;return'<div class="btnrow taporder">'+o.map(function(a,i){return'<span class="ro">'+(i+1)+". "+esc(WR_TAP_NAMES[a]||a)+'</span>'+
  '<button class="ubtn sm" type="button" data-taporder="'+i+'|-1" aria-label="'+esc("Move "+(WR_TAP_NAMES[a]||a)+" earlier")+'"'+(i?"":" disabled")+'>&#8249;</button>'+
  '<button class="ubtn sm" type="button" data-taporder="'+i+'|1" aria-label="'+esc("Move "+(WR_TAP_NAMES[a]||a)+" later")+'"'+(i<o.length-1?"":" disabled")+'>&#8250;</button>'}).join("")+'</div>'}
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-taporder]");if(!t)return;e.stopPropagation();var q=t.dataset.taporder.split("|"),i=+q[0],j=i+(+q[1]),o=D.app.onTap.order;
  if(j<0||j>=o.length)return;var x=o[i];o[i]=o[j];o[j]=x;emit("configChanged");renderEditor();if(ui.tap)tapPaint()},true);

/* ----- each row's demo: the Lisbon 1755 wall, the layer ringed; an On-tap row opens On tap on a place that shows it; a place's row on
   that place ----- */
function wrDemoWall(){if(LAB.wall!=="lisbon")setWall("lisbon")}
function wrTapLook(key){var m=/^D\.effects\.(?:looks\.(\d+)|picks\.on tap)/.exec(key),id=m&&m[1]?D.effects.looks[+m[1]].id:D.effects.picks["on tap"];var p=D.wall.pois.filter(function(q){return placeLookId(q,"on tap")===id&&q.card})[0]||D.wall.pois[0];return p}
rowDemos(function(key){if(/^D\.app\.onTap\./.test(key))return{wall:true,wait:0,act:function(){wrDemoWall();var p=D.wall.pois.filter(function(q){return q.card&&tapMedia(q).length})[0]||D.wall.pois.filter(function(q){return q.card==="painting"})[0];if(p)tapOpen(p.id)},ring:function(){var a=(/^D\.app\.onTap\.(\w+)$/.exec(key)||[])[1];return(a&&a!=="order"?'.tapc [data-tapact="'+a+'"]|':"")+".tapc"}};
  var tapK=/^D\.effects\.(looks\.(\d+)\.o\.|picks\.on tap)/.exec(key),isTap=tapK&&(!tapK[2]||effectKindOf(D.effects.looks[+tapK[2]])==="on tap");
  if(isTap)return{wall:true,wait:0,act:function(){wrDemoWall();var p=wrTapLook(key);if(p)tapOpen(p.id)},ring:".tapc .tap-tag|.tapc"};
  var lk=/^D\.effects\.looks\.(\d+)\.o\./.exec(key);if(lk&&effectKindOf(D.effects.looks[+lk[1]])==="wall life")return;
  var pl=/^D\.wall\.pois\.(\d+)\./.exec(key);
  if(/^D\.app\.effectPolicy\./.test(key))return{wall:true,wait:0,act:function(){wrDemoWall();worldReveal()},ring:"#world"};
  if(lk||/^D\.effects\.picks\.(point|region|marker effect)$/.test(key)||/^D\.wall\.(levels|onWall)\./.test(key)||pl)return{wall:true,wait:0,act:function(){wrDemoWall();if(pl){var p=D.wall.pois[+pl[1]];if(p&&p.card)tapOpen(p.id)}},ring:"#world"}});
/* the self-test: a world row changes what the layer resolves and draws: each place's picks, presence and resolved looks, the wall's uses,
   and every marker and On-tap look as resolved (the drawing's inputs: an edit to a look no place picks yet shows as soon as one does) */
function worldSig(){return JSON.stringify(["point","region","marker effect","on tap"].map(function(k){return effectLooks(k).map(function(l){var r=effectResolve({look:l.id});return[r.o,r.fx.form]})}).concat([D.effects.picks]))+JSON.stringify(D.wall.pois.map(function(p){return p.world}))+JSON.stringify(D.wall.pois.map(function(p){return[placePresence(p),placeLook(p,"point").o,p.world.shapes.map(function(sh){return placeLook(p,"region",sh).o}),placeLook(p,"on tap").o,(p.world.onWall||[]).map(function(u){var r=effectResolve(u);return r&&[r.id,r.o,r.fx.cue,r.fx.intensity]})]}).concat([(D.wall.onWall||[]).map(function(u){var r=effectResolve(u);return r&&[r.id,r.o,r.fx.cue,r.fx.intensity]}),D.wall.levels]))}
on("modelSig.sig",function(h){return sigWant(/^@D\.(wall\.(pois|levels|onWall)|effects\.(picks|looks))/)?h+"#world:"+worldSig():h});
on("modelSig.sig",function(h){return sigWant(/^@D\.app\.onTap/)?h+"#tapbtns:"+JSON.stringify(D.wall.pois.map(function(p){return tapButtons(p).map(function(m){return m.a})})):h});
/* App policy: the director's slots on the wall (how many showcases and loops it lets play at once) */
on("modelSig.sig",function(h){return sigWant(/^@D\.app\.effectPolicy/)?h+"#policy:"+D.app.effectPolicy.showcase+"/"+D.app.effectPolicy.loops:h});
/* the self-test's texts walk (Lab only) runs on timers under the headless page's virtual time, which a frame loop that never sleeps keeps
   from running out: a row's demo left on the Lisbon 1755 wall (its Wall Life loops forever) goes back to the card's wall first */
on("selfTestWords.before",function(){if(LAB.wall==="lisbon")setWall("ribeira")});
