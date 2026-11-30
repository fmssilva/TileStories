/* The wall's places (merge P4.1; Unity: WallConfigData, the wall's config.json): the frozen World Lab's panorama is the authored wall
   (call 14, SCREENS_MAP decision 1), its six places (01_data.js) with the Ribeira Palace placed on it carrying the card. Places define
   nothing of their look: each picks named looks (core/effects.js) by its level, its own pick or a shape's (define, assign, place).
   D.wall.plane: the wall's units, the reference photo's px (w x h) and how many of them make a centimetre. A colour of the art is a
   Color32. */
D.wall.plane={w:640,h:441.5,pxcm:3.8};
/* the panel's azulejo grid (round P9.1): a tile's size (cm) and its first tile's corner (the plane's units), measured on the picture: the
   earthquake's cracks run along it (world/wall-scene.js), the flip card's tile is one of its cells. Unity: WallConfigData's tile grid */
D.wall.tiles={cm:14.1,ox:21.5,oy:10};
/* the wall's standing spot and the tour balloon's leash (round P9.0, call 106 b; Places › 3.1 › The leash): how far the visitor stands
   from the wall at its safe spot (m), and the leash (m on the wall) past which the balloon's string lets go, its default the length of
   about 25 degrees of turn from there (world/balloon-leash.js leashFromAngle: 2.6 m -> 1.2 m) */
D.wall.standM=2.6;D.wall.leashM=1.2;
/* the spot to watch the show from (call 177 c; Places › 3.1 › The leash, among the safe standing spots): along the wall (the plane's units)
   and how far back (m, further than the standing spot, so most of the show's span fits); the tour ends by it when the show follows */
D.wall.showSpot={x:320,backM:5.5};
/* the categories (Marker Config › 2.1, E7: their one home; Unity category_styles): one row each, every other place reads a row by its key
   (a place's category, 3.3.1). A row: its key (generated, hidden), its name (every language: the On-tap tag, Explore, the filter chips,
   Quick Facts and the search say it), its colour (the markers' art takes it: a Color32, the wall's paint, in light and dark alike) and its
   symbol (one glyph of the UI icons, App › 1.2: the marker draws it on the wall, the card and the lists draw the same glyph) */
D.wall.cats=[{key:"category_1",name:T("Royal Government","Governo real"),color:[255,199,134],symbol:"crown"},{key:"category_2",name:T("Religious","Religioso"),color:[203,128,255],symbol:"church"},
  {key:"category_3",name:T("Military","Militar"),color:[180,72,72],symbol:"tower"},{key:"category_4",name:T("Residential","Residencial"),color:[255,159,252],symbol:"home"},
  {key:"category_5",name:T("Economic","Económico"),color:[143,94,72],symbol:"anchor"},{key:"category_6",name:T("Infrastructure","Infraestrutura"),color:[157,222,255],symbol:"bridge"}];
/* a place's category row; a place with none (or a key no row has) reads the fallback: no name, white, the question mark */
var CAT_NONE={key:"",name:T("",""),color:[255,255,255],symbol:"question"};
function wallCat(p){return D.wall.cats.filter(function(c){return c.key===(p&&p.category)})[0]||CAT_NONE}
/* a place's categories as a list (round P10.7c, call 147 Q1; study _4.7 §6.6): its main one (its marker's colour and symbol, wallCat),
   then up to two Also (p.also: the search's filter chips count and find it by them; the suggestions and the medals will read them), each
   a key a row of 2.1 has, once. Unity (PROPOSED): POIData.also_categories */
var CAT_ALSO_MAX=2;
function placeCats(p){if(!p)return[];var out=[];[p.category].concat((p.also||[]).slice(0,CAT_ALSO_MAX)).forEach(function(k){if(k&&out.indexOf(k)<0&&D.wall.cats.some(function(c){return c.key===k}))out.push(k)});return out}
/* the outline's line styles (Unity's outline_levels line_style: a ring sprite each): the five outline levels, in order of what is left of the
   line, each its dash rhythm in pt (drawn by the marker's status ring and by the card's sample of it; never colour alone); the last is
   faint (drawn at --ts-alpha-faint) and broken (pieces of uneven length), so a lost place never reads as a ruin. A fixed catalogue: a step
   picks one */
var OUTLINE_LINES=[{key:"full",name:"Full line",dash:[]},{key:"dashed",name:"Dashed",dash:[7,4]},{key:"short",name:"Short dashes",dash:[2.5,3.5]},{key:"dotted",name:"Dotted",dash:[0.1,3.2]},
  {key:"broken",name:"Faint and broken",dash:[5,5,1.5,8],faint:true}];
/* the condition's colour roles (the theme's status roles, App › 1.2 Theme and mode; Unity's ThemeAsset --ts-status-0..4 and the proposed
   deep red --ts-status-5): a calm scale from green to deep red, the grey for a step that should read as neutral. A step names one; the
   marker's badge disc and the card's Status badge take it, its symbol in --ts-on-status. A fixed catalogue of roles, never a literal */
var CONDITION_COLOURS=[{key:"--ts-status-0",name:"Green"},{key:"--ts-status-1",name:"Olive"},{key:"--ts-status-2",name:"Orange"},{key:"--ts-status-3",name:"Red"},{key:"--ts-status-5",name:"Deep red"},{key:"--ts-status-4",name:"Grey"}];
/* the condition scale (Marker Config › 2.4 › Condition, E7: its one home; call 72 R1; Unity outline_levels + StatusBlockView's
   ConditionScale): the steps in order of damage (the table's order is the scale's), each its name (every language), its outline (one of
   the line styles: its outline level is that style's place, 1-4; Ruin and Lost share the last) and its badge symbol (a UI icon). Read by the
   marker's status ring and badge (world/world.js drawWallPoint), the card's Status and Compare (card/blocks.js conditionHtml) and the guide
   (the Status block's words); a place's condition is a step's key (3.3.1). colour: the step's colour role (CONDITION_COLOURS), its badge's
   disc on the wall and on the card (call 75 a: the state reads at a glance, still one definition) */
D.wall.conditions=[{key:"intact",name:T("Intact","Intacto"),line:"full",badge:"check",colour:"--ts-status-0"},{key:"altered",name:T("Altered","Alterado"),line:"dashed",badge:"tilde",colour:"--ts-status-1"},
  {key:"damaged",name:T("Damaged","Danificado"),line:"short",badge:"crack",colour:"--ts-status-2"},{key:"ruin",name:T("Ruin","Ruína"),line:"dotted",badge:"ruins",colour:"--ts-status-3"},
  {key:"lost",name:T("Lost","Perdido"),line:"broken",badge:"gone",colour:"--ts-status-5"}];
/* a step by its key: its row, its place on the scale (0-based), its line style, its outline level (1-5) and its colour role (the role's
   name, read with var() on the card and themeVar() on the wall's canvas); null for a key no row has */
function conditionStep(key){var C=D.wall.conditions,i=C.map(function(c){return c.key}).indexOf(key);if(i<0)return null;
  var li=Math.max(0,OUTLINE_LINES.map(function(l){return l.key}).indexOf(C[i].line)),ci=CONDITION_COLOURS.map(function(c){return c.key}).indexOf(C[i].colour);
  return{row:C[i],i:i,n:C.length,line:OUTLINE_LINES[li],level:li+1,colour:(CONDITION_COLOURS[ci<0?Math.min(i,CONDITION_COLOURS.length-1):ci]).key}}
/* a place's 1755 fate (round P10.7e; study _4.7 §4.1 F5, §6.6: Explore's filter sheet, the suggestions, the medals): read from its
   condition (2.4), never a field of its own: the scale's first step Survived; the steps past its middle Lost (P10.7e's default, call 162:
   a ruin reads as lost, on the Lab's five steps Ruin and Lost); every step between Damaged (Altered, Damaged); a place with no condition
   has no fate (""). Unity (PROPOSED): FacetRules.Fate(ConditionScale, step) */
function placeFate(p){var c=p&&p.status?conditionStep(p.status):null;if(!c)return"";return c.i===0?"fate_survived":c.i>(c.n-1)/2?"fate_lost":"fate_damaged"}
/* a place's Today (round P10.7f, call 145 g; _4.7 §4.1 F6; round B2, _4.10 §5.3): is it still standing in the city, and where. A record,
   today = {state, at {lat, lon}, from, wikidata, name, demo}: its state a closed list in code (Standing · In part · Gone, "" not set:
   Explore's filter sheet offers Still standing, the medals and the suggestions read it), its spot today (the building, or the site where
   it stood: the map layers' spots, the distance from the wall's site, later "where is it today?"), where that spot came from (wikidata:Q…,
   osm:way/…, author, painted: the painted spot), its name today (per language, with its own article). One reader each: placeToday(p) the
   state, placeTodaySpot(p) the spot; an older config's string migrates into the record (placeTodayMigrate, on load). The stand-ins' spots
   are demo (call 178 c: a real feature of the section near each painted spot, marked demo); the Ribeira Palace's is the fact (call 220:
   the Praça do Comércio, Wikidata's spot, past the Lab painting's east end: the wall shows it at that edge). Unity: POIData.today
   (PROPOSED TodaySpot) */
var PLACE_TODAY=[["standing","Standing"],["part","In part"],["gone","Gone"]];
function placeToday(p){return p&&p.today&&p.today.state||""}
/* (round The developer's notes) a place's fate in three words for the map's pins: gone (gone or a ruin today), the same today (standing and
   it survived 1755 intact), changed (it survived, standing or altered, changed since). Unity PROPOSED PlaceFateRule */
function placeFateKey(p){var t=placeToday(p);if(t==="gone"||t==="ruin")return"gone";return t==="standing"&&placeFate(p)==="fate_survived"?"same":"changed"}
function placeTodaySpot(p){var a=p&&p.today&&p.today.at;return a&&isFinite(+a.lat)&&isFinite(+a.lon)?{lat:+a.lat,lon:+a.lon}:null}
/* an older config's Today (a string: "gone") becomes the record, its state kept, no spot yet; -> how many it moved */
function placeTodayMigrate(){var n=0;(D.wall.pois||[]).forEach(function(p){if(p.today==null||typeof p.today==="string"){p.today={state:p.today||"",at:null,from:"",wikidata:"",name:T("","")};n++}});return n}
on("scope.migrate",function(n){return n+placeTodayMigrate()});
/* a facet pick's roles for a person (People: Built it · Ordered it · Lived here · In its story; the line Azu says follows the role) */
var PLACE_ROLES=[["built","Built it"],["ordered","Ordered it"],["lived","Lived here"],["story","In its story"]];
/* a region shape's role (round P10.8, _4.5 E4 b: Places › the POI › 3.3.2 › its shapes): what the shape is on the wall, read by the moments
   (Dusk: every region with the role Window or door glows). Unity: RegionShape.role (PROPOSED) */
var REGION_ROLES=[["","None"],["window","Window or door"]];
/* the hierarchy levels (Marker Config › 2.2): what shows at rest (point, region, label) and each level's look picks ("" = the wall's
   default pick, D.effects.picks), the reveal's delay in s, and its Priority (round P10.7t, call 145 d; _2.3 §2-§3; study _4.6.1 V3): an
   explicit 1-based rank, 1 the most important, never the row's position (reordering the table changes nothing); ties are legal; 0 or less
   is unset (the row's position among the keyed rows stands in) */
D.wall.levels=[{key:"level_1",priority:1,name:T("Hub","Centro"),layers:{point:true,region:true,label:true},point:"pt_medallion",region:"rg_soft",tap:"",reveal_delay_s:0},
  {key:"level_2",priority:2,name:T("Landmark","Marco"),layers:{point:false,region:true,label:true},point:"pt_glass",region:"rg_soft",tap:"",reveal_delay_s:0.4},
  {key:"level_3",priority:3,name:T("Detail","Detalhe"),layers:{point:true,region:false,label:true},point:"pt_dot",region:"rg_hairline",tap:"tap_minimal",reveal_delay_s:0.8}];
/* a place's importance: its hierarchy level's rank (round P10.7t, call 145 d; _2.3's EffectivePriority; Unity: MarkerHierarchyResolver.
   GetLevelPriority). The one reader of the level's order: the fill's place order, the search's tie-break, the pointers and the labels.
   levels: D.wall.levels when omitted. A place with no level, or a deleted one, ranks last (99) */
var LEVEL_RANK_NONE=99;
function levelRank(p,levels){levels=levels||D.wall.levels;var key=p&&p.level,k=0;for(var i=0;i<levels.length;i++){var l=levels[i];if(!l||!l.key)continue;k++;
    if(l.key===key)return+l.priority>0?Math.round(+l.priority):k}return LEVEL_RANK_NONE}
/* a place's interests (round P10.7t, call 145 g; _4.7 §6.6): its blocks' interests (items [{interests, secs}]), each weighted by the seconds
   of the blocks that carry it, the most first ("mostly architecture" above "a little faith") */
function interestRollup(items){var w={},order=[];(items||[]).forEach(function(it){(it.interests||[]).forEach(function(i){if(!(i in w)){w[i]=0;order.push(i)}w[i]+=+it.secs||0})});
  return order.map(function(i){return{id:i,secs:w[i]}}).sort(function(a,b){return b.secs-a.secs})}
/* what a level's Priority is used for, and how many places are on it (Marker Config › 2.2's passive line) */
function levelUses(l){var n=(D.wall.pois||[]).filter(function(p){return p.level===l.key}).length;return n}
/* the wall's place a card's point stands on (its point key: the Ribeira Palace's "painting"); none: the open point's. null for a point on no
   place of the wall (the card's other stand-in points) */
function pointPlace(id){id=id||ui.m&&ui.m.poi||"painting";return D.wall.pois.filter(function(p){return p.point===id||!p.point&&p.id===id})[0]||null}
/* a place of the wall by its key */
function placeById(id){return D.wall.pois.filter(function(p){return p.id===id})[0]||null}
function wallKnot(x,y,corner,radius){return{x:x,y:y,corner:corner||"",radius:radius==null?6:radius}}
/* a place's keywords (round P10.7b, Places › 3.3.1 Identity › Keywords): other words a visitor may type for it, comma-separated, in each
   language; the search finds it by them (world/find-plan.js). A word with its translations, or one several places share, is a synonym
   group in Languages & Terms › Terms instead. The two Coming soon places' summaries say their story is on its way */
/* round P10.7f (call 145 c, e, g; study _4.7 §4.4: the Lab's demo facets, content serving the features): each place's facts. today
   (PLACE_TODAY), built (its years: its eras, 8.2 kind Era), facts {people [{t: a Person term, role (PLACE_ROLES)}], style, fn, motif (its
   own motifs; the finds in its section add theirs)}, ints (its own interests, beside the roll-up of the blocks it really tells: world/
   visit-time.js placeInterests), links [{place, why (every language and audience), state: "own" | "confirmed" | "hidden", facet}]: the
   author's decisions on its Linked places (world/suggest.js), stored once, on the place where the author made them. The two own links of
   §4.4; the gate takes the Manueline style and the Economic Also, and the twin church Filippo Terzi, to show those facets.
   A name's article is its own, per language and per name (call 170 b), stored with the name as written: EN "The Arched gate" has one,
   "Castle Hill" none; in PT every name has its own ("A Colina do Castelo", "O Paço da Ribeira"). nameIn lower-cases an article the name
   has mid-sentence and joins it to a PT preposition ("da Porta em arco"); a name without one stays as written. Unity: POIData.today, built_years,
   facets (FacetPick {term_key, role}), own_interests, links (PlaceLink) (PROPOSED) */
/* the places: W's six (positions and shapes in the plane's units), each a stand-in card (call 118 d: the four existing cards reused, no
   new card written now: the Arched gate the Tagus's, the Twin-tower church the square's, the Domed church the Torreão's, Castle Hill the
   Ribeira Palace's), and the Ribeira Palace itself at the riverside (the Lab's sample, SCREENS_MAP decision 1; point: the point with a card it is). world.onWall: the place's Media here
   on the wall (Places › the POI › On the wall, 3.3.5), each a use of a Wall Life look; placement.anchor names its shape */
D.wall.pois=(function(K){return[
  {id:"twin_tower_church",name:T("The Twin-tower church","A Igreja das duas torres"),summary:T("A baroque church on the river square, lost in 1755.","Uma igreja barroca na praça do rio, perdida em 1755."),keywords:T("baroque, towers, bells, square, 1755, lost","barroca, torres, sinos, praça, 1755, perdida"),
    category:"category_2",level:"level_1",status:"lost",pos:{x:536,y:300},card:"square",
    today:{state:"gone",at:{lat:38.70796,lon:-9.14547},from:"osm:way/95417232",wikidata:"Q30939114",name:T("the Igreja de São Paulo","a Igreja de São Paulo"),demo:true},built:[1590],facts:{people:[{t:"pe_terzi",role:"built"}],style:["st_mannerist"],fn:["fn_worship"],motif:[]},ints:["faith","quake","architecture"],links:[],
    world:{presence:"",point:"",region:"",tap:"",shapes:[
      {key:"shape_1",name:"Outline",type:"polygon",look:"",default_corner:"sharp",knots:[K(507,372),K(507,279),K(510,277),K(517.5,256),K(525,277),K(528,279),K(528,300),K(538,295),K(556,302),K(560,300),K(560,287),K(566,268),K(573,287),K(574,304),K(614,304),K(632,316),K(632,372)]},
      {key:"shape_2",name:"Door",type:"polygon",look:"rg_media",default_corner:"sharp",role:"window",knots:[K(525,362),K(525,342),K(534,334,"smooth"),K(543,342),K(543,362)]},
      {key:"shape_3",name:"Windows",type:"points",look:"rg_quiet",default_corner:"sharp",role:"window",knots:[K(533,321),K(517,322),K(566,322),K(590,332),K(605,332)]},
      {key:"shape_4",name:"Cornice",type:"path",look:"rg_hairline",default_corner:"sharp",knots:[K(575,304),K(620,299)]},
      {key:"shape_5",name:"Tower window",type:"polygon",look:"rg_quiet",default_corner:"sharp",role:"window",knots:[K(511,300),K(524,300),K(524,318),K(511,318)]},
      {key:"shape_6",name:"The square",type:"path",look:"rg_quiet",default_corner:"smooth",knots:[K(506,371),K(632,371)]}],
     onWall:[{id:"tw1",name:"Night facade",look:"wl_night",intensity:"normal",placement:{anchor:"shape_1"},cue:"view"},
       {id:"tw2",name:"Curtain",look:"wl_curtain",intensity:"normal",placement:{anchor:"shape_5"},cue:"view"},
       /* round P10.8 (_4.5 E2): the show's uses here, cued In a moment: its bells (a sound on its tower window) and people crossing its square */
       {id:"tw3",name:"The bells",look:"wl_sound",intensity:"normal",points:true,media:"media:sfx_bell_distant",placement:{anchor:"shape_5"},cue:"moment"},
       {id:"sq1",name:"People cross the square",look:"wl_walkers",intensity:"normal",placement:{anchor:"shape_6"},cue:"moment"},
       /* round P10.9 (call 174 d): the door opens over its cover patch (H6's draft take 3, a grain pass in code), played In a moment */
       {id:"tw4",name:"The door opens",look:"wl_window",intensity:"normal",media:"media:h6_door_cover",placement:{anchor:"shape_2"},cue:"moment"}]}},
  {id:"domed_church",name:T("The Domed church","A Igreja da cúpula"),summary:T("Its dome watched over the upper town.","A sua cúpula vigiava a cidade alta."),keywords:T("dome, cupola, upper town, hill","cúpula, zimbório, cidade alta, colina"),
    category:"category_2",level:"level_2",status:"damaged",pos:{x:579,y:124},card:"torreao",
    today:{state:"standing",at:{lat:38.71501,lon:-9.14537},from:"osm:relation/19385651",wikidata:"Q62884696",name:T("the São Pedro de Alcântara convent","o Convento de São Pedro de Alcântara"),demo:true},built:[1700],facts:{people:[],style:["st_baroque"],fn:["fn_worship"],motif:[]},ints:["faith","architecture"],links:[],
    world:{presence:"",point:"",region:"rg_wash",tap:"",shapes:[
      {key:"shape_1",name:"Outline",type:"polygon",look:"",default_corner:"sharp",knots:[K(568,156),K(568,123),K(571,118,"smooth"),K(579,115.5,"smooth"),K(587,118,"smooth"),K(591.5,123),K(591.5,140),K(611,140),K(611,156)]},
      {key:"shape_2",name:"Window",type:"polygon",look:"rg_quiet",default_corner:"sharp",role:"window",knots:[K(573,123),K(586,123),K(586,140),K(573,140)]}],
     onWall:[{id:"dc1",name:"Shutters",look:"wl_window",intensity:"normal",placement:{anchor:"shape_2"},cue:"focus"},
       {id:"dc2",name:"The bells",look:"wl_sound",intensity:"normal",points:true,media:"media:sfx_bell_distant",placement:{anchor:"shape_2"},cue:"moment"}]}},
  {id:"arched_gate",name:T("The Arched gate","A Porta em arco"),summary:T("Where goods came up from the river.","Por onde as mercadorias subiam do rio."),keywords:T("arch, river, goods, trade, road, tram","arco, rio, mercadorias, comércio, estrada, elétrico"),
    category:"category_6",also:["category_5"],level:"level_3",status:"intact",pos:{x:267,y:356},card:"river",
    today:{state:"gone",at:{lat:38.7088,lon:-9.14922},from:"osm:way/146283137",wikidata:"",name:T("the Rua da Boavista","a Rua da Boavista"),demo:true},built:[1520],facts:{people:[],style:["st_manueline"],fn:["fn_trade","fn_wayin"],motif:["mo_ships"]},ints:["sea","daily"],
    links:[{place:"ribeira_palace",why:T("The goods came up from the river, where the crown lived.","As mercadorias subiam do rio, onde vivia a coroa."),state:"own"}],
    world:{presence:"both",point:"",region:"",tap:"",shapes:[
      {key:"shape_1",name:"Riverside road",type:"path",look:"rg_route",default_corner:"smooth",knots:[K(120,399),K(230,395),K(330,393),K(440,398)]}],
     onWall:[{id:"ag1",name:"Tram",look:"wl_tram",intensity:"normal",placement:{anchor:"shape_1"},cue:"view"}]}},
  {id:"castle_hill",name:T("Castle Hill","A Colina do Castelo"),summary:T("The castle's hill over the town.","A colina do castelo sobre a cidade."),keywords:T("walls, fortress, São Jorge, Moors, view","muralhas, fortaleza, São Jorge, mouros, vista"),
    category:"category_1",also:["category_3"],level:"level_2",status:"damaged",pos:{x:252,y:178},card:"painting",
    today:{state:"standing",at:{lat:38.71279,lon:-9.15042},from:"osm:relation/3280489",wikidata:"Q61929567",name:T("the Jesus convent","o Convento de Jesus"),demo:true},built:[1147],facts:{people:[{t:"pe_manuel",role:"lived"}],style:["st_medieval"],fn:["fn_royal","fn_defence"],motif:[]},ints:["politics","architecture"],
    links:[{place:"ribeira_palace",why:T("The court moved down from the castle to the river, around 1500.","A corte desceu do castelo para junto do rio, por volta de 1500."),state:"own"}],
    world:{presence:"",point:"",region:"",tap:"",shapes:[
      {key:"shape_1",name:"Outline",type:"polygon",look:"",default_corner:"sharp",knots:[K(220,204),K(220,156),K(228,148),K(236,154),K(236,163),K(254.5,153.5),K(269.5,163),K(270,161.5),K(282,161.5),K(282,204)]}],onWall:[]}},
  {id:"hilltop_convent",name:T("The Hilltop convent","O Convento no alto"),summary:T("A convent high on the hill. Its story is on its way.","Um convento no alto da colina. A sua história vem a caminho."),keywords:T("nuns, monastery, bell tower, hill","freiras, mosteiro, torre sineira, colina"),category:"category_2",level:"level_3",status:"",soon:true,pos:{x:149,y:139},card:"",
    today:{state:"",at:null,from:"",wikidata:"",name:T("","")},built:[1300],facts:{people:[],style:["st_gothic"],fn:["fn_worship","fn_home"],motif:[]},ints:["faith","daily"],links:[],
    world:{presence:"",point:"",region:"",tap:"",shapes:[],onWall:[]}},
  {id:"arcaded_house",name:T("The Arcaded house","A Casa com arcadas"),summary:T("A house with arches by the road. Its story is on its way.","Uma casa com arcadas junto à estrada. A sua história vem a caminho."),keywords:T("arches, arcade, home, road","arcos, arcadas, casa, estrada"),category:"category_4",level:"level_3",status:"",soon:true,pos:{x:160,y:361},card:"",
    today:{state:"",at:null,from:"",wikidata:"",name:T("","")},built:[],facts:{people:[],style:[],fn:["fn_home"],motif:[]},ints:["daily"],links:[],
    world:{presence:"",point:"",region:"",tap:"",shapes:[],onWall:[]}},
  {id:"ribeira_palace",name:T("The Ribeira Palace","O Paço da Ribeira"),
    /* Learn more (round The developer's notes: one row family, the author's; feedback/feedback-content.js draws it at the card's foot): drafts, the links checked in Unity */
    learnMore:[{kind:"arts",title:T("The Ribeira Palace on Google Arts & Culture","O Paço da Ribeira no Google Arts & Culture"),url:"https://artsandculture.google.com/search?q=Pa%C3%A7o%20da%20Ribeira"},
      {kind:"museum",title:T("Museu de Lisboa: the city before 1755","Museu de Lisboa: a cidade antes de 1755"),url:"https://museudelisboa.pt"},
      {kind:"book",title:T("The Last Day, by Nicholas Shrady (2008)","The Last Day, de Nicholas Shrady (2008)"),url:"https://openlibrary.org/search?q=the+last+day+shrady"}],
    summary:T("The king's palace on the river, before 1755.","O palácio do rei junto ao rio, antes de 1755."),keywords:T("king, royal, river, Terreiro do Paço, library, 1755","rei, real, rio, Terreiro do Paço, biblioteca, 1755"),
    category:"category_1",also:["category_5"],level:"level_1",status:"lost",pos:{x:395,y:357},card:"painting",point:"painting",
    today:{state:"gone",at:{lat:38.7075,lon:-9.13639},from:"wikidata:Q999002",wikidata:"Q999002",name:T("the Praça do Comércio","a Praça do Comércio")},built:[1500,1580],facts:{people:[{t:"pe_manuel",role:"ordered"},{t:"pe_philip",role:"ordered"},{t:"pe_terzi",role:"built"}],style:["st_manueline","st_mannerist"],fn:["fn_royal","fn_trade"],motif:["mo_ships"]},
    ints:["politics","architecture","sea","quake","art"],links:[],
    /* the lost building rises (merge P5.1): its card's 3D Model block (by its key) stands on the wall here, 24 cm tall, its look the
       showcase's "The lost building rises" (Library › 5.2) */
    /* its named parts on the wall (round P9.0, call 106 d): the points Quick facts pin to in a tour on the wall, each carrying one fact of
       the card's Quick Facts by its place in the list (world/world-stage.js); a fact no part carries stays in the balloon */
    /* round P9.2 (call 113): its roofline (a box on the wall, its role Roofline: the earthquake's fall drops it behind its cover patch) and
       the river below the quay (its role River: the water draws back and rises over the quay), world/wall-scene.js */
    /* round P9.1: a tile by the palace (one cell of the panel's grid, its role a Tile: the flip card's step turns it over, world/world-stage.js), the river front (a quiet
       path right of its name: where the ship rocks) and its Ships at the quay (played at a tour step's moment: the step's On the wall row, world/step-onwall.js;
       its placement's block plays it at that block's step's start when the step picks nothing; it points at the content, so every
       audience sees it) */
    world:{presence:"point",point:"",region:"",tap:"",shapes:[{key:"shape_r",name:"The river front",type:"path",look:"rg_quiet",default_corner:"smooth",knots:[K(468,396),K(482,397)]}],
     parts:[{key:"palace",name:T("The palace","O paço"),at:{x:384,y:318},fact:0},{key:"quay",name:T("The quay","O cais"),at:{x:424,y:364},fact:1},{key:"tile",name:T("A tile by the palace","Um azulejo junto ao paço"),role:"tile",at:{x:316.2,y:358.3}},
       {key:"roofline",name:T("The palace's roofline","O telhado do paço"),role:"roofline",at:{x:386,y:306},box:{x0:356,y0:294,x1:416,y1:318}},
       {key:"river",name:T("The river","O rio"),role:"river",at:{x:420,y:412},box:{x0:150,y0:382,x1:640,y1:441.5}},
       {key:"palace_front",name:T("The palace front","A frente do paço"),at:{x:390,y:335},box:{x0:280,y0:280,x1:500,y1:390}}],
     /* round P9.3 (study §6, §9.5): the river's Living panel (round P10.9: H4's draft take, the quay living, plays in the prototype;
        its code twin H1's flow on the River part) and the palace in depth layers (H3's layers, a Draft until approved) */
     onWall:[{id:"rp1",name:"The palace rises",look:"m3_rise",intensity:"normal",placement:{block:"b_3d",height_cm:24},cue:"view"},
       {id:"rp2",name:"Ships at the quay",look:"wl_ships",intensity:"normal",points:true,placement:{anchor:"shape_r",block:"b_facts"},cue:"step"},
       {id:"rp3",name:"The river, living",look:"wl_living",intensity:"normal",media:"media:h4_quay_living",placement:{part:"river"},cue:"view"},
       /* round B1 (study _4.8 W4): the palace in depth is cued Time and date: its layers show while the palace stands (until 1755) */
       {id:"rp4",name:"The palace in depth",look:"wl_layers",intensity:"normal",media:"media:h3_palace_layers",placement:{part:"palace_front"},cue:"time",when:{axis:"years",to:"1755"}},
       /* round P10.8 (_4.5 E2): the show ends on the palace in light (cue In a moment) */
       {id:"rp5",name:"The palace in light",look:"wl_golden",intensity:"normal",points:true,placement:{part:"palace_front"},cue:"moment"},
       /* round P10.9 (call 174 d): the palace in colour, H6's most striking draft (take 2) revealed along the tile grid, In a moment */
       {id:"rp6",name:"The palace in colour",look:"wl_colour",intensity:"normal",media:"media:h6_palace_colour",placement:{part:"palace_front"},cue:"moment"}]}}]})(wallKnot);
/* the one row of a place (round P10.7b, study _4.6 §5.2: four builders became this one): every list that shows a place draws it (search's
   rows, Explore's Places, You's My list, the Mini's Stops). Its picture (the place's crop of the wall, world/on-tap.js tapPicture), its name
   (numbered by a list in order; the typed letters in bold in search), its category's symbol and name or the host's own line (a stop's
   minutes), Coming soon's badge, the distance along the wall, the ♥ of My list (screen/you.js favHeart; none on a Coming soon place: no
   tour to play yet), the chevron. o {num, q (the typed words), line, badge (html), far, heart, chev, attrs (the host's data hooks), cell
   (the grid cell's id, search's combobox)}. Unity: PlaceRowView (PROPOSED), one ListView row template */
function placeRow(p,o){o=o||{};var nm=L(p.name),c=wallCat(p),num=o.num?fmtNum(o.num)+". ":"";
  return{lead:{crop:tapPicture(p)},title:num+nm,titleHtml:o.q?esc(num)+placeBold(nm,o.q):null,line:o.line!=null?o.line:L(c.name),lineIcon:o.line!=null?"":c.symbol,
    trail:{badge:(p.soon?compHtml("badge",{text:TXT("tap_soon")}):"")+(o.badge||""),meta:o.far||"",sw:o.heart&&!p.soon?favHeart(p,o.heartCell):"",chev:o.chev?1:0},attrs:o.attrs||"",cell:o.cell||""}}
/* a name with the typed letters in bold (the finder's marks, world/find-plan.js findMarks) */
function placeBold(text,q){var out="",i=0;findMarks(text,q).forEach(function(m){out+=esc(text.slice(i,m[0]))+'<strong class="ts-row__hit">'+esc(text.slice(m[0],m[0]+m[1]))+'</strong>';i=m[0]+m[1]});return out+esc(text.slice(i))}
