/* Every block kind: its options (KOPT), its preview on the card (KPREV, blockPreviewHtml), its defaults (D.card.blockDefs) and its Editor rows. */
/* ---------- block previews on the card ---------- */
/* a block on the card, from its effective settings: an own answer or the plain one, its frame, then the last touches */
function blockPreviewHtml(b,i){emitLatestFirst("blockPreviewHtml.before",b,i);var out;
  try{out=firstAnswer("blockPreviewHtml.answer",b,i);if(out===undefined){var m=effectResolve({look:b.enter==="family"?D.blocks.family:b.enter}),h="",tap=b.tap==="page"?" tap":"";
  var or=b.tap==="page"?compHtml("openRow",{label:openWords(b),look:b.orow}):"";
  if(b.kind==="quick_facts")h='<div class="qf">'+(kindWords(b).facts||[]).map(function(x){return'<div><small>'+esc(L(x[0]))+'</small><b>'+esc(L(x[1]))+'</b></div>'}).join("")+'</div>';
  if(b.kind==="inline"&&b.c&&b.c.text&&!b.pattern){var iw=kindWords(b);h=(iw.title?'<div class="bt">'+esc(L(iw.title))+'</div>':"")+renderEl("paragraph",defStyle("paragraph"),{text:iw.text},0,true)}
  else if(b.kind==="inline"){var p=patternById(b.pattern),fw=kindWords(b);h=p?p.rows.map(function(r,j){return renderEl(r.kind,styleById(r.style)||defStyle(r.kind),{},j,true).replace('class="el-callout','class="el-callout')}).join(""):"";
    if(p&&p.rows[0].kind==="callout"&&(styleById(p.rows[0].style)||{o:{}}).o.calltap==="flip")h=renderEl("callout",styleById(p.rows[0].style),{text:fw.text,back:fw.back},0,false).replace(/^<div class="mv[^>]*>|<\/div>$/g,"")}
  if(b.kind==="story")h=storyPic(b)+'<div class="bt bt--stories">'+esc(L(UI.where))+'</div><h3>'+esc(L(DEMO.title))+'</h3><p>'+esc(L(DEMO.lede))+'</p>';
  if(b.kind==="before_after")h=renderEl("before_after",kstyle("before_after","before_after"),b.c||{},0,true);
  if(b.kind==="gallery")h=galleryHtml(kstyle("gallery","carousel"),{imgs:kindWords(b,"gallery").imgs||galleryPics(null)},true);
  if(b.kind==="audio_guide")h=renderEl("audio",defStyle("audio"),{},0,true);
  if(b.kind==="knowledge_check")h=kqHtml(kindWords(b),b.id);
  if(b.kind==="practical_info")h=practicalInfoHtml(b);
  h=blockLabelHtml(b)+h;
  var inner='<div class="bprev'+tap+(b.tap==="expand"?" expand"+((ui.opened||{})[b.id]?" opened":""):"")+'" '+(b.tap==="page"?'data-go="'+(b.kind==="story"?"story":"gallery")+'"':b.tap==="expand"?"data-expand":"")+'>'+h+or+'</div>';
  out='<div class="item" data-ref="b:'+b.id+'">'+wrapMv(inner,m,0)+'</div>'}out=pipe("blockPreviewHtml.frame",out,b)}finally{emit("blockPreviewHtml.done",b,i)}
  return pipe("blockPreviewHtml.html",out,b)}
D.card.blockDefs={};BLOCK_KINDS.forEach(function(r){D.card.blockDefs[r.key]={enter:"family",tap:"nothing",orow:"plain",page:false,chrome:"inherit"}});
["story","gallery","timeline","dialogue","compare_points","video"].forEach(function(k){D.card.blockDefs[k].tap="page";D.card.blockDefs[k].page=true});
Object.keys(D.card.blockDefs).forEach(function(k){D.card.blockDefs[k].orow="inherit";D.card.blockDefs[k].crumb="pages";D.card.blockDefs[k].prevnext=true});D.card.blockDefs["practical_info"].tap="expand";D.card.blockDefs.inline.enter="pop";D.card.blockDefs["before_after"].enter="fade";D.card.blockDefs.gallery.enter="slide";D.card.blockDefs["knowledge_check"].enter="tilt";
ui.sel.blockDef="story";
/* the label row (M7, call 16; Unity: BlockFrame.label): the Block Library's Label for this kind, Auto (the registry's labelKey: its heading,
   else its visitor name), Own words (the Block Library's own words for it) or None; the Type roles' eyebrow, the section's colour */
function blockLabelHtml(b){var d=BLOCK_KIND[b.kind]||{},bd=D.card.blockDefs[b.kind]||{},m=bd.label||"none",t=m==="own"?L(bd.labelText||""):m==="auto"&&d.labelKey?TXT(d.labelKey):"";
  return t?compHtml("type",{role:"eyebrow",text:t,hook:"bt blabel"}):""}
/* the Open Row's words (M8): the kind's own (registry openKey: "Read the story", "See all {0} pictures"), else the card's Open */
function openWords(b){var d=BLOCK_KIND[b.kind]||{};if(!d.openKey)return L(UI.open);var w=b.kind==="gallery"?kindWords(b,"gallery"):{};return fmt(TXT(d.openKey),fmtNum((w.imgs||[]).length||w.n||0))}
/* a strip that snaps (M1) marks the item at its inset (is-at): the Timeline's lit dot, Related's card; read as the strip scrolls, never by
   a timer. Unity: NavStrip's snap callback */
function stripFollow(c){if(!c.matches||!c.matches(".hstrip[data-follow]"))return;var x0=c.getBoundingClientRect().left+(parseFloat(getComputedStyle(c).scrollPaddingInlineStart)||0),best=0,bd=Infinity;
  [].forEach.call(c.children,function(f,i){var d=Math.abs(f.getBoundingClientRect().left-x0);if(d<bd){bd=d;best=i}});[].forEach.call(c.children,function(f,i){f.classList.toggle("is-at",i===best)})}
document.addEventListener("scroll",function(e){if(e.target&&e.target.nodeType===1)stripFollow(e.target)},true);
/* Contents' rows jump as the bar does (P6.3): a tap on a row goes to its section (card/contents.js cardJumpTo) */
ph.addEventListener("click",function(e){var j=e.target.closest&&e.target.closest("[data-jumpsec]");if(!j||nestKeeps(e.target,j))return;e.stopPropagation();cardJumpTo(j.dataset.jumpsec)},true);
/* a chosen state after a tap (M2): the visitor's pick on a Poll, a Feedback, a Collect, this visit (ui.chosen[block id]); the block is drawn
   again with it (Choice's selected, the icon button's selected, the Button's done state) and its line (Thank you) */
function chosenOf(id){var v=(ui.chosen||{})[id];return v==null?-1:v}
// the line a pick leaves (M2): a ✓ of the icon set and its words (Poll's thanks and votes, Feedback's thanks)
function chosenLine(t){return'<small class="chosen__line">'+uiIcon("check")+'<span>'+esc(t)+'</span></small>'}
ph.addEventListener("click",function(e){var t=e.target,box=t.closest&&t.closest("[data-chosen]"),pk=box&&t.closest("[data-pick]");if(!pk||!box.contains(pk))return;
  var id=box.dataset.chosen,b=D.poi.card.concat(LAB.demoCard).filter(function(x){return x.id===id})[0];if(!b||chosenOf(id)>=0&&b.kind!=="feedback"&&b.kind!=="sources")return;
  (ui.chosen=ui.chosen||{})[id]=+pk.dataset.pick;if(b.kind==="collect"){var pl=pointPlace(b.point);if(pl)albumFind(pl.id)}box.outerHTML=KPREV[b.kind](b)});
/* nested rows (call 68): a placed block's layout (b.pattern, a block layout of Blocks › Block layouts) drawn after its preview, each row an
   element, a component or another block (one level: BLOCK_NEST_MAX, the build's [nest]); an embedded block is drawn whole, its own look and
   its own gestures, inside data-nest so no tap in it reaches its host (phone/shell.js). Unity: a BlockView holding child VisualElements */
/* a tap inside an embedded block stays in it: host (the element that would act: a page's data-go, an expand) holds the tap's nest */
function nestKeeps(t,host){var n=t.closest&&t.closest("[data-nest]");return!!n&&host.contains(n)}
function nestHasBlock(b){var p=b.pattern&&b.kind!=="inline"?patternById(b.pattern):null;return!!p&&p.rows.some(function(r){return r.row==="block"})}
function nestedRowsHtml(b){var p=b.pattern&&b.kind!=="inline"?patternById(b.pattern):null;if(!p)return"";
  return'<div class="bnest-rows">'+p.rows.map(function(r,j){return layoutRowHtml(r,j,b)}).join("")+'</div>'}
/* one row of a block layout, by its kind: an element (its named style), a component (its declared properties), or an embedded block (its
   kind's own preview and label, inside data-nest; host: the placed block holding it, for its id) */
function layoutRowHtml(r,j,host){if(r.row==="component")return compHtml(r.kind,Object.assign({label:L(r.words||"")},r.props||{}));
  if(r.row==="block"){var nb={id:(host?host.id:"lay")+"_n"+j,kind:r.kind,enter:"none",tap:"nothing",orow:"plain",c:host&&host.nest&&host.nest[j]||r.c,point:host&&host.point};return'<div class="bnest" data-nest="'+esc(r.kind)+'">'+(KPREV[r.kind]?blockLabelHtml(nb)+KPREV[r.kind](nb):"")+'</div>'}
  return renderEl(r.kind,styleById(r.style)||defStyle(r.kind),{},j,true)}
/* Practical Info (P6.3, "the visit at a glance"): one grid for every row, so the values line up in one column (the rows past the first
   fold in it); Rows with icons leads each row with its symbol; See more / See less leaves a trace (M2): the opened state stays with the
   block this visit (ui.opened), the Open Row says See less, its chevron turned. Its own function (P6.6), so the blocks' check reads its
   drawing as every other kind's (src/blocks/registry.js). Unity: PracticalInfoBlockView, one grid of ListRow cells */
function practicalInfoHtml(b){var pr=kindWords(b).rows||[],ic=kopt("practical_info","look")!=="pairs",op=!!(ui.opened||{})[b.id];
  return'<dl class="info'+(ic?" info--icons":"")+'">'+pr.map(function(x,j){return'<div class="info__row'+(j?" more":"")+'">'+(ic?'<span class="info__ic">'+uiIcon(x[2]||"info")+'</span>':"")+'<dt>'+esc(L(x[0]))+'</dt><dd>'+esc(L(x[1]))+'</dd></div>'}).join("")+'</dl>'+
    (pr.length>1?compHtml("openRow",{label:TXT(op?"open_row_collapse":"open_row_expand"),kind:"expand"}):"")}
/* ----- the phone: sections drive the card, the bar and the colours ----- */
function blockPreview(b,i){return blockPreviewHtml(Object.assign({},b,{enter:eff(b,"enter"),tap:eff(b,"tap"),orow:eff(b,"orow")}),i)}
/* ----- the options of each kind: [key, label, values, labels, help, default, proposed] ; "el:<kind>" = the look is that element's named style ----- */
var KOPT={
 "header":[["look","Hero look",["compact","text","parallax","split","spotlight","video","model"],["Compact","Text only","Image parallax","Split then and now","Spotlight crop","Video loop","Model turntable"],"The hero's look. A look without its media (no picture, clip or model) falls back to the plain plate.","parallax"],
   ["motion","Hero motion",["panzoom","pan","zoom","none"],["Pan and zoom","Pan","Zoom","None"],"A wide picture drifts at most 12 pt/s over at least 26 s, and zooms to 1.06. Reduce Motion: centred and still.","panzoom"],
   ["words","Words on the picture",["halo","scrim","halo_only"],["Tone + Halo","Edge scrim","Halo only"],"How the hero's words stay at 4.5:1 over any picture. Tone + Halo: a shade only as dark as each word needs, and a soft halo. The shade's reach is Card effects › Tone.","halo"],
   ["zoom","Spotlight zoom",["1.5","2","3"],["1.5x","2x","3x"],"Spotlight crop only: how close the crop is; the marker sets the focus point.","2"],
   ["title","Title",["large","regular"],["Large","Regular"],"Large: the place's name on the hero size, the card's first impression. Regular: the display size, for a long name.","large"],
   ["depth","Scroll depth",["lift","none"],["Words lift away","Off"],"Words lift away: as the card scrolls, the hero's words rise faster than the picture and fade (the shared Parallax look: still under Reduce Motion). Off: the words scroll with the picture.","lift"],
   ["listen","Listen button",["true","false"],["Shown","Hidden"],"The compact Listen pill in the hero's actions row: it plays the card's first audio guide (Unity's Audio Guide › Hero Chip).","true"]],
 "status":[["look","Look",["marker","scale","ring"],["As on the markers","Scale","Ring"],"As on the markers (the default): the step's badge, a sample of its outline line and its word, as the wall's marker draws them (Marker Config › 2.4 › Condition). Scale: the scale's steps in order of damage, filled up to this place's, its word under it. Ring: one arc per step after the first, counting what survives (Lost: an empty ring), its word beside it. All three read the one scale. Never a percentage, never colour alone.","marker"]],
 "quick_facts":[["look","Look",["rows","grid","chips","big"],["Rows","Grid","Chips","Big numbers"],"Rows: one fact a row on hairlines, its label at the start and its value (the display face) at the end, a long value under its label, never broken. Grid: label / value pairs in two columns. Chips: one pill per fact. Big numbers: the numbers large (they count up once).","rows"],
   ["cat","Show category",["no","cat","catlevel"],["No","Category","Category and level"],"Adds the point's category (and its level on the wall) as the first fact.","no"],
   ["life","Its life line",["true","false"],["Shown","Hidden"],"Round Time 80 % (_4.8 C4): one passive row under the facts from the place's Built, Lost and Today (Places › the place › What it is): built · lost · today on a thin rail, each dot a tap to that year on the wall. Fun: three dots with icons; text L: a list.","true"]],
 "actions":[["look","Look",["pills","circles","sticky"],["Main and quiet","Circles","Sticky"],"Main and quiet: the first action the one main button across the block, the others quiet (tonal) two by two. Circles: icon buttons with their words, the first the main one. Sticky: the first button is pinned at the card's foot (Card Controls › Sticky Action decides where it shows).","pills"]],
 "story":[["preview","Preview",["auto","custom"],["Automatic","Custom"],"Automatic: the page's first picture, an eyebrow right above the title, the title and the first text, cut at half the card with a fade (the title is never cut). Custom: the rows the marker picks.","auto"],
   ["layout","Page layout",["scroll","chapters"],["One scroll","Chapters"],"Chapters: one chapter at a time, a chapter starting at each Heading in the Chapter style, with Previous / Next and \"Chapter 1 of 3\". Nothing turns by itself.","scroll"],
   ["starts","Starts with",["magazine","short","empty"],["Story -- magazine","Story -- short","Empty"],"A template: its rows are COPIED into a new story, which then owns them. Patterns, unlike templates, stay linked.","magazine"],
   ["resume","Continue reading",["true","false"],["On","Off"],"A story the visitor left half read shows Continue reading, kept on the device.","true",1]],
 "timeline":[["look","Preview look",["rail","strip","vertical"],["Rail of pictures","Cards","Vertical"],"Rail of pictures (the default): each event a tall picture with its date set large over its top, a rail of time across the top whose lit dot follows the strip. Cards: smaller cards, the date under the picture. Vertical: a list down the card. The page is always vertical.","rail"],
   ["now","Now point",["false","true"],["Off","On"],"A last point, Now, at today.","false"],
   ["pics","A picture per event",["true","false"],["On","Off"],"Each event card shows its own thumbnail.","true",1]],
 "compare_points":[["look","Look",["marker","scale","ring"],["As on the markers","Scale","Ring"],"How each point's condition shows (the same part as Status, over Marker Config › 2.4 › Condition): As on the markers (the default), one row per point, its badge, its name, a sample of its outline line and the step's word; the scale under its name; or its ring with the step's word and what the ring measures under it.","marker",1]],
 "gallery":[["look","Look","el:carousel"],["from","Pictures from",["own","all"],["Its own","Every picture on the card"],"Every picture on the card: every visual medium the card holds, in block order; its page filters All / Pictures / Video / 360 / 3D.","own"]],
 "before_after":[["look","Look","el:before_after"]],
 "hotspot_image":[["look","Look","el:hotspot"]],
 "video":[["look","Look","el:video"],["rest","At rest",["moving","still"],["Moving picture","Still picture"],"What the video shows before the tap, under its tag (Video · its length) and its Play. Moving picture: the picture drifts slowly (the Slow Zoom look), so it reads as a video at a glance; still under Calm and Reduce Motion. Still picture: the picture at rest.","moving"],["captions","Captions",["inherit","true","false"],["As the Video player","On at start","Off at start"],"Overrides Card Controls › Video player for this block.","inherit"]],
 "model_3d":[["look","Look","el:model_3d"],["room","See it in the room",["true","false"],["Shown","Hidden"],"On the 3D Model's page: a button to Place In AR with the same model.","true",1]],
 "panorama_360":[["look","Look","el:panorama"],["rest","At rest",["sweep","still"],["Sweeping","Still"],"What the 360 shows before the tap. Sweeping: its view turns slowly round (6° a second, while it is in view and untouched for 2 s), so it reads as a place around you at a glance; never under Calm or Reduce Motion. Still: the view at its start heading. Either way its frame runs to the card's edges, with its tag and the drag hint.","sweep"]],
 "audio_guide":[["look","Look","el:audio"],["cover","Cover",["picture","none"],["The place's picture","None"],"The place's picture beside the title, the Play over it (the one media frame: the same Play as a video's). None: the Play on the player's panel.","picture"],["chapters","Chapters",["rows","chips","off"],["List rows","Chips","Hidden"],"A time-coded list to jump inside a long narration, under the player. List rows: one 48 pt row per chapter, its time at the end. Chips: one chip each on a row that scrolls. A tap starts the audio there.","rows",1]],
 "knowledge_check":[["qtype","Question type",["multi","tf","pic"],["Multiple choice","True or false (swipe)","Picture choice"],"How every question of the block asks.","multi"],
   ["appears","Appears",["card","read"],["With the card","After the card is read"],"After the card is read: it shows once the visitor has seen most of the card.","card"],
   ["score","Score",["none","end"],["None","At the end"],"At the end: \"3 of 4 right\" after the last question. Never a penalty.","none"],
   ["retry","Retry",["false","true"],["Off","On"],"Try again after the last question; children and groups want a second go.","false",1],
   ["progress","Progress",["bar","words"],["Segments","Words"],"Segments (the default): one segment per question over the question, the answered ones filled, and its count (Progress, App › 1.2). Words: “Question 1 of 3” as a small line.","bar"]],
 "poll":[["results","Results",["bars","none"],["Bars after a vote","Thank you only"],"Bars after a vote (the default): once the visitor has voted, every answer shows its share as a bar with its percent (Choice's result), theirs keeping its ✓, and how many voted. Thank you only: their answer stays chosen with a thank-you, no shares.","bars"]],
 "collect":[["look","Look",["stamp","row"],["Stamp","Row"],"Stamp (the default): this place's stamp large (its tile of the wall once in the album), the album's count as a bar and the button. Row: a small stamp beside the count, the button under them.","stamp"]],
 "feedback":[["answer","Answer with",["thumbs","stars"],["Thumbs","Stars"],"Thumbs: Helpful / Not helpful. Stars: 1 to 5. One answer, kept on the device.","thumbs"]],
 "place_in_ar":[["look","Look",["picture","button"],["Picture and button","Button only"],"Picture and button: the model's still in the media frame (its tag), then the block's one main Button. Button only: the Button and its note. The Button is the app's main Button (Actions draws the same one): one emphasis rule, never a glow of its own.","picture"],
   ["dist","Distance from the wall (cm)",[0,200,1],null,"How far in front of the wall the model stands.",10],
   ["size","Size",["real","height","times"],["Real size","A set height","Times the marker"],"How large the model stands in the room.","real"],
   ["height","Height (cm)",[1,500,1],null,"With A set height.",30],["times","Times the marker",[0.5,20,0.5],null,"With Times the marker.",3],
   ["keep","When the visitor picks another point",["take","keep"],["Take it away","Keep it standing"],"Keep it standing: the model stays while the visitor reads another card; the placed model chip takes it away.","take"]],
 "wall_locator":[["look","Look",["strip","neighbours"],["Strip","Neighbours"],"Strip: the wall as a strip, with this point and You are here. Neighbours: the points beside it, with arrows.","strip"]],
 "today_map":[["look","Look",["map","thennow"],["Map","Then and now"],"Then and now: the wall's place and today's place side by side. Directions are built from the coordinates when the marker gives no link.","map"],
   ["wall","Show it on the wall",["on","off"],["On","Off"],"On: a button under the map flies the wall to the place and lights its spot today with its leader (round 80 % · The map, M14). With the camera only.","on"]],
 "related":[["look","Look",["strip","next","list"],["Picture cards","Next along the wall","List"],"Picture cards (the default): each place a picture with its category's symbol (Marker Config › 2.1), its name and its category, on a strip that snaps. Next along the wall: one large card for the next place. List: one row a place, its symbol, name and category.","strip"],
   ["from","Points from",["linked","category","nearest"],["Linked places","Same category","Nearest"],"Up to 6 points. Linked places (the default): the card's place's Linked places (Places › 3.3.1: your own links first, then the code's proposals by strength).","linked"]],
 "learn_more":[["look","Look",["rows","chips"],["Rows","Chips"],"Rows (the default): each link a row, its kind's icon (Arts & Culture, the museum, a book, a documentary), its words and its site, as at the card's foot. Chips: one chip a link, on a row that wraps (a short card). The links are the place's own (Places › the place › 3.3.7 Card › Learn more); a card with this block leaves them out of its foot, and a place with no link leaves the block out.","rows"]],
 "sources":[["look","Look",["notes","list","confidence"],["Footnotes","List","With confidence"],"Footnotes (the default): numbered like a book's notes, the author in small capitals, the title in italics, the year; a tap on one marks it and says what the card took from it. List: a plain list. With confidence: each row says Verified or Draft.","notes"]],
 "dialogue":[["look","Look",["chat","script"],["Chat","Script"],"Chat (the default): the speaker's line in a bubble under their name, the visitor's (You) on the other side, hugging its words, then the replies to pick. Script: a play's page, each name in small capitals before its line.","chat"]],
 "practical_info":[["look","Look",["rows","pairs"],["Rows with icons","Label and value"],"Rows with icons (the default): each fact a row, its symbol, its label and its value, the values lined up in one column. Label and value: the label beside its value, no symbol.","rows"]],
 "nav_contents":[["rows","Rows",["sections","every"],["Sections first","Every block"],"The same choice as the Contents sheet, for this block.","sections"],["ticks","Read ticks",["true","false"],["Shown","Hidden"],"","true"]]};
var PAGE_KINDS=["story","gallery","timeline","dialogue","video","model_3d","panorama_360","knowledge_check","hotspot_image","today_map"];
Object.keys(D.card.blockDefs).forEach(function(k){var bd=D.card.blockDefs[k];bd.offered=true;bd.frame=k==="sources"?"quiet":"normal";bd.o={};bd.label=BLOCK_KIND[k].label;bd.labelText=T("Worth knowing","A saber");
  (KOPT[k]||[]).forEach(function(o){bd.o[o[0]]=typeof o[2]==="string"?(defStyle(o[2].slice(3))||{}).id:o[5]});
  bd.page=PAGE_KINDS.indexOf(k)>=0;if(bd.page&&bd.tap==="nothing")bd.tap="page";if(!bd.page&&bd.tap==="page")bd.tap="nothing"});
D.card.blockDefs.sources.tap="expand";D.card.blockDefs["compare_points"].tap="nothing";
/* the gesture kinds (a drag turns, a pin opens its note) open their page from their Open Row only, so the rest of the preview keeps its own
   gestures (call 16, BLOCKS_MAP decision 2; a tap is a move under the tap slop, core/theme.js tapMoved). Unity: BlockKindDefinition.defaultTap */
["hotspot_image","model_3d","panorama_360"].forEach(function(k){D.card.blockDefs[k].tap="orow"});
function kopt(kind,key){var ans=firstAnswer("kopt.answer",kind,key);if(ans!==undefined)return ans;var bd=D.card.blockDefs[kind],v=bd&&bd.o?bd.o[key]:undefined;return typeof v==="boolean"?String(v):v}
function kstyle(kind,el){var id=kopt(kind,"look");return styleById(id)||defStyle(el)}

/* ----- the Editor: Blocks ----- */
function koptRows(k){var q="D.card.blockDefs."+k+".",bd=D.card.blockDefs[k],h="";
  if(k!=="header")h+=row("Offered on this wall",pseg(q+"offered",["true","false"],["On","Off"]),"Off: no marker of this wall can place it; blocks already placed are not shown.");
  (KOPT[k]||[]).forEach(function(o){var p=q+"o."+o[0],r;
    if(typeof o[2]==="string"){var el=o[2].slice(3);r=row(o[1],psel(p,(D.blocks.styles[el]||[]).map(function(st){return[st.id,(st.def?"★ ":"")+st.name]})),"A named style of the "+KIND[el].n+" element (Blocks › Elements): its options live there.")}
    else if(o[3]===null)r=row(o[1],pslider(p,o[2][0],o[2][1],o[2][2]),o[4],o[0]==="height"||o[0]==="times");
    else r=(o[6]?prow:row)(o[1],pseg(p,o[2],o[3]),o[4]);h+=r});
  if(k!=="header"){h+=row("Label",pseg(q+"label",["auto","own","none"],["Auto","Own words","None"]),"The small label over the block. Auto: "+(BLOCK_KIND[k].labelKey?"“"+TXT(BLOCK_KIND[k].labelKey)+"” (its heading, else its name)":"its name")+". Own words: the words below. None: no label.");
    if(bd.label==="own")h+=row("Label words",kWords(bd.labelText,function(lg){return'data-path="'+q+'labelText.'+lg+'"'}),"In the scope bar's language, the other language under it.",true)}
  /* the wall's lists it reads (call 72 R1): a link back to each one's home */
  if(k==="status"||k==="compare_points")h+=edRefRow("Its steps: Marker Config › 2.4 › Condition",null,"2.4","cond:table");
  if(k==="quick_facts")h+=edRefRow("Its categories: Marker Config › 2.1",null,"2.1","cat:table")+edRefRow("Its levels: Marker Config › 2.2",null,"2.2","lv:looks");
  if(k==="related")h+=edRefRow("Its places' categories: Marker Config › 2.1",null,"2.1","cat:table");
  if(k!=="header")h+=row("Frame",pseg(q+"frame",["normal","featured","quiet"],["Normal","Featured","Quiet"]),"Cards style only. Featured: a deeper shadow and a larger title, for the one or two blocks to push. Quiet: a hairline edge, for credits. Every choice keeps the 3:1 edge (D2).");
  return h}
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  Object.keys(D.card.blockDefs).forEach(function(k){var f=innerOf(d,"bd:"+k);if(!f)return;var bd=D.card.blockDefs[k],q="D.card.blockDefs."+k+".";
    var first=f.querySelector(":scope > .sub2");if(first)first.insertAdjacentHTML("beforebegin",'<div class="sub2">Its own options</div>'+koptRows(k));
    if(k==="header"){var tr=rowEl(d,"bd:"+k,"Tap");if(tr)tr.remove()}
    else setRow(d,"bd:"+k,"Tap",row("Tap",pseg(q+"tap",bd.page?["page","orow","expand","nothing"]:["expand","nothing"],bd.page?["Open its page","Only the Open Row","Expand here","Nothing"]:["Expand here","Nothing"]),bd.page?"Open its page: the whole preview opens it. Only the Open Row: the rest of the preview keeps its own gestures. Nothing: no page at all.":"This kind has no page: everything shows on the card."));
    if(bd.tap==="orow"){var orw=rowEl(d,"bd:"+k,"Tap");if(orw&&!rowEl(d,"bd:"+k,"Open Row"))orw.insertAdjacentHTML("afterend",row("Open Row",pseg(q+"orow",["inherit","plain","nudge","shine"],["As in Card Controls ("+D.card.ctl.openrow+")","Plain","Nudge","Shine"]),"The words inviting the tap, and their motion."))}
    var sw=rowEl(d,"bd:"+k,"Starts with");if(sw)sw.remove()});
  var nt=innerOf(d,"s3b");if(nt){var n0=nt.querySelector(":scope > .note");if(n0)n0.innerHTML="A block = a part with behaviour, data or an owner. Each one opens to its own options (its look and settings, Unity's Block Library), then its Preview on the card and its Full Page. A place puts it on its card, picks its look \"As the block\" or its own, and may override the rest. Kinds that became block layouts or merged: "+esc(GONE)}
  return d.innerHTML});
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.card\\.blockDefs\\.place_in_ar\\.o\\.|D\\.card\\.blockDefs\\.knowledge_check\\.o\\.appears|"));
/* ----- previews: one per kind, drawn from its options ----- */
/* the Story's picture: a wide block picture in the Media frame (components/media.js: the app's shape, bleed and dim) */
/* the Story block's picture: the block's own (its words' pic: the square's story shows the square), else its kind's (the palace front) */
function storyPic(b){var ref=kindWords(b,"story").pic;return compHtml("media",{cls:"story-pic",pic:'<img alt="" src="'+mediaSrc(ref)+'" style="object-position:'+mediaFocus(ref)+'">',wide:true})}
/* a small picture filling its tile (a timeline card, a related point, an answer): the frame with no corner of its own (its host clips it) */
function tilePic(k){return compHtml("media",{pic:'<img alt="" src="'+mediaSrc(k)+'">',fill:true})}
function hstrip(items){return '<div class="hstrip">'+items.join("")+'</div>'}
/* the condition part (merge P6.0, H6; call 17 F23 / F30; call 67 a; call 72 R2): the Status block's own part, which Compare Points
   reuses, over the wall's one condition scale (D.wall.conditions, Marker Config › 2.4 › Condition: conditionStep). As on the markers (the
   default): the step as the marker draws it on the wall, its badge (the row's symbol on a disc), a sample of its outline (the step's line
   style, the marker ring's own dash rhythm: a full line for Intact, dotted for Lost), its word and a line under it (the year). Scale: a step
   bar, one joined segment per step filled up to this place's, the step's word under it (a reading, never boxes that look like buttons).
   Ring: one arc per step after the first, counting what survives (Intact all, Lost none: an empty ring, never a full one), the step's word
   beside it and a line under it. Its words say the step, never colour alone; no percentage (Unity's data has none). name: Compare's place
   (its row: the name, then the sample and the step's word). Unity: StatusBlockView's ConditionScale part (the badge and the line the
   marker's own sprites), reused by ComparePointsBlockView */
function conditionHtml(step,look,line,name){var C=D.wall.conditions,cs=conditionStep(step)||conditionStep(C[0].key),i=cs.i,word=L(cs.row.name),key=cs.row.key,
    ln=line?'<small class="cond__line">'+esc(line)+'</small>':"";
  /* not an icon (a condition line sample, dash-driven): drawn here, Unity Painter2D */
  if(look==="marker"){var sample='<svg class="cond__lsample'+(cs.line.faint?" cond__lsample--faint":"")+'" viewBox="0 0 48 4" aria-hidden="true"><line x1="2" y1="2" x2="46" y2="2" stroke-dasharray="'+cs.line.dash.join(" ")+'"/></svg>';
    return'<div class="cond cond--marker" data-cond="'+key+'" data-line="'+cs.line.key+'" role="img" aria-label="'+esc((name?name+": ":"")+word+(line?", "+line:""))+'"><span class="cond__badge" data-badge="'+esc(cs.row.badge)+'" data-colour="'+esc(cs.colour)+'" style="--cond:var('+cs.colour+')">'+uiIcon(cs.row.badge)+'</span><span class="cond__words">'+
      (name?'<b class="cond__name">'+esc(name)+'</b><span class="cond__meta">'+sample+'<b class="cond__word">'+esc(word)+'</b></span>':'<b class="cond__word">'+esc(word)+'</b><span class="cond__meta">'+sample+ln+'</span>')+'</span></div>'}
  var nm=name?'<b class="cond__name">'+esc(name)+'</b>':"";
  /* not an icon (a condition progress ring): drawn here, Unity Painter2D */
  if(look==="ring"){var arcs=C.length-1,left=arcs-i,each=100/arcs;return nm+'<div class="cond cond--ring" data-cond="'+key+'"><svg class="cond__ring" viewBox="0 0 36 36" aria-hidden="true">'+C.slice(1).map(function(s0,a){return'<circle class="cond__arc'+(a<left?" cond__arc--on":"")+'" cx="18" cy="18" r="15" pathLength="100" stroke-dasharray="'+(each-4)+" "+(100-each+4)+'" stroke-dashoffset="'+(-each*a-2)+'"/>'}).join("")+'</svg><div class="cond__words"><b class="cond__word">'+esc(word)+'</b>'+ln+'</div></div>'}
  return nm+'<div class="cond cond--scale" data-cond="'+key+'" role="img" aria-label="'+esc(fmt(TXT("status_scale_label"),word,i+1,C.length))+'"><span class="cond__bar">'+C.map(function(s0,j){return'<i class="cond__seg'+(j<=i?" cond__seg--on":"")+'"></i>'}).join("")+'</span><b class="cond__word">'+esc(word)+'</b></div>'+ln}
/* the condition step of the place the card stands on (its key: Places › the POI, a row of 2.4 › Condition); null when the card's point
   stands on no place of the wall or its place has no step */
function statusStep(){var p=pointPlace();return p&&conditionStep(p.status)?p.status:null}
/* Quick Facts' category fact (call 72 R1, E7): the category of the place the card stands on (Marker Config › 2.1: its name and symbol)
   and its level's name (2.2), in a language (none: the visitor's); null when the card's point stands on no place of the wall, or its place
   has no category. Unity: QuickFactsBlockView reads the marker's category_styles row and hierarchy level */
function factsCategory(lang){var p=pointPlace(),c=p&&wallCat(p),lv=p&&placeLevel(p),w=function(o){return lang?wordIn(o,lang):L(o)};
  return c&&c.key?{name:w(c.name),level:lv?w(lv.name):"",symbol:c.symbol}:null}
/* Related's places (call 72 R1): the wall's places (Places' list, D.wall.pois), never words of its own. Linked (round P10.7f: the old
   hand-picked list migrated, its Castle Hill now the castle's own link, its Twin-tower church proposed by the code): the card's place's
   Linked places (world/suggest.js placeLinkedIds); Same category: the places of the card's place's category (2.1); Nearest: the closest
   places on the wall. Never the card's own place, at most 6; a card on no place of the wall has none */
/* the places a Compare Points block compares (call 81 a): the card's own place, then the place it compares with, a place of the wall by its
   key (the block's Compares, Places › 3.3.7; else its kind's) */
function comparePlaces(b){var me=pointPlace(b&&b.point),w=placeById(kindWords(b,"compare_points").with);return[me,w!==me?w:null].filter(Boolean)}
function relatedPlaces(from){var me=pointPlace(),others=D.wall.pois.filter(function(p){return p!==me}),d=function(p){return Math.hypot(p.pos.x-me.pos.x,p.pos.y-me.pos.y)};
  var out=from==="category"?(me?others.filter(function(p){return p.category===me.category}):[]):from==="nearest"?(me?others.slice().sort(function(a,b){return d(a)-d(b)}).slice(0,3):[]):
    me?placeLinkedIds(me).map(placeById).filter(Boolean):[];
  return out.slice(0,6)}
/* a block's words: its own (b.c: the wall's other points) or its kind's on the demo point's card (KWORDS, core/content.js), field by field
   (round 17b: a block's own words with no lines, facts, events… keep their kind's for that field; before, a Dialogue whose own words had no
   lines, or a page drawing its kind with no block, read lines of nothing and the page stopped). kind: the renderer's own kind, for a call
   with no block. Unity: the block's serialized fields, each falling back to the kind's defaults in the Block Library */
function kindWords(b,kind){var base=KWORDS[kind||b&&b.kind]||{},own=b&&b.c||{},out={};Object.keys(base).forEach(function(k){out[k]=base[k]});
  Object.keys(own).forEach(function(k){var v=own[k];if(v!=null&&!(Array.isArray(v)&&!v.length))out[k]=v});return out}
/* a block kind's name as the visitor reads it (Up next, the page's top bar and chips, Contents): its registry word (kind_<key>, CardStrings),
   in the language now; never the Editor's name (M3) */
function kindName(k){var d=BLOCK_KIND[k];return d?TXT(d.nameKey):""}
/* a word in one language, for the visitor's audience (its one cell, services/language.js wordFor: no other language or audience stands
   in for an empty one), or one string for every language; aud: another audience (the voice's registry, the Editor's own labels) */
function wordIn(o,lang,aud){return o==null?"":typeof o==="string"?nameFill(o,lang):nameFill(String(wordFor(o,lang,"",aud)),lang)}
/* the Knowledge Check (merge P6.0, H4; call 16; BLOCKS_MAP P6.4): one question at a time on the Choice component (components/talk.js): a tap
   answers (its ✓ / ✗ marks and the explanation line: "Correct! …" / "Actually… …"), Next question goes on, the last answer shows the
   score when Score is At the end and Try again when Retry is on. The questions: the block's first (q, choices, ok, why) and its more. The
   visitor's answers this visit: ui.kq[block id] (the card and the page share them). Unity: KnowledgeCheckBlockView on ChoiceView, its
   questions list and each question's explanation */
function kqQuestions(w){return[{q:w.q,choices:w.choices||[],ok:w.ok||0,why:w.why,pics:w.pics}].concat(w.more||[])}
function kqHtml(w,id,qt){var qs=kqQuestions(w),n=qs.length,st=(ui.kq||{})[id]||{i:0,sel:-1,right:0},q=qs[Math.min(st.i,n-1)],ans=st.sel>=0,ok=q.ok||0,last=st.i>=n-1,
    of=n<2?"":kopt("knowledge_check","progress")==="words"?'<small class="kq__of">'+esc(fmt(TXT("knowledge_question_of"),st.i+1,n))+'</small>':
      compHtml("progress",{form:"segments",n:st.i+1,m:n,label:TXT("knowledge_question_of").replace("{0}","{n}").replace("{1}","{m}"),hook:"kq__prog"});
  var line=function(r){return TXT(r?"knowledge_correct":"knowledge_wrong")+(q.why?" "+L(q.why):"")},foot="";
  if(ans&&!last)foot=compHtml("button",{label:TXT("knowledge_next"),kind:"tonal",attrs:" data-kqnext"});
  else if(ans){if(kopt("knowledge_check","score")==="end")foot='<div class="kq__score"><b class="'+compCls("type",["stat"])+'">'+esc(fmtNum(st.right))+'<small>/'+esc(fmtNum(n))+'</small></b><span class="'+compCls("type",["caption"])+'">'+esc(fmt(TXT("quiz_score"),st.right,n))+'</span></div>';if(kopt("knowledge_check","retry")==="true")foot+=compHtml("button",{label:TXT("quiz_retry"),kind:"outline",attrs:" data-kqretry"})}
  return'<div class="kq'+(qt==="tf"?" kq--tf":"")+'" data-kq="'+esc(id||"")+'">'+of+'<b class="kq__q '+compCls("type",["question"])+'">'+esc(L(q.q))+'</b>'+
    compHtml("choice",{layout:qt==="tf"?"tf":qt==="pic"?"grid":"list",items:q.choices.map(function(c,i){return{text:L(c),pic:q.pics?mediaSrc(q.pics[i]):"",attrs:(i===ok?' data-ok="1"':"")+' data-kqa="'+i+'"'}}),sel:ans?st.sel:-1,correct:ans?ok:null,explain:ans?[line(true),line(false)]:null})+
    (qt==="tf"&&!ans?'<small class="kq__hint">'+TXH("knowledge_swipe_hint")+'</small>':"")+(foot?'<div class="kq__foot">'+foot+'</div>':"")+'</div>'}
/* a quiz block's words wherever it is drawn (the card, the demo card, a point's card, its page) and its question type's own (True or false,
   Picture choice: their sample statement and pictures until P6.4 gives them their fields) */
function kqWordsOf(id){var all=D.poi.card.concat(LAB.demoCard),b=all.filter(function(x){return x.id===id})[0],t=kopt("knowledge_check","qtype"),m=/^(.+)_n(\d+)$/.exec(id||""),h=!b&&m&&all.filter(function(x){return x.id===m[1]})[0];
  /* an embedded quiz (call 68): its host's own words for it (Places › the POI › Card › the host block, filled in place) */
  if(!b)b=h&&h.nest&&h.nest[m[2]]?{kind:"knowledge_check",c:h.nest[m[2]]}:{kind:"knowledge_check"};
  if(t==="tf")return{q:T("The opera house stood for only seven months.","A ópera durou apenas sete meses."),choices:[TXT("knowledge_true"),TXT("knowledge_false")],ok:0,why:T("It opened in March 1755 and fell in November.","Abriu em março de 1755 e caiu em novembro.")};
  if(t==="pic")return{q:T("Which picture shows the palace before 1755?","Que imagem mostra o palácio antes de 1755?"),choices:["","","",""],pics:["media:paco_before_1755","media:paco_gallery_2","media:paco_gallery_1","media:paco_gallery_3"],ok:0,why:T("The tower at the corner is the Torreão.","A torre do canto é o Torreão.")};
  return kindWords(b,"knowledge_check")}
/* a tap in a quiz: an answer (once a question), Next question, Try again; only that quiz is drawn again */
ph.addEventListener("click",function(e){var t=e.target,box=t.closest&&t.closest("[data-kq]");if(!box||!box.dataset.kq)return;var id=box.dataset.kq,K=ui.kq=ui.kq||{},st=K[id]||(K[id]={i:0,sel:-1,right:0}),a=t.closest("[data-kqa]");
  if(a&&st.sel<0){st.sel=+a.dataset.kqa;if(a.dataset.ok)st.right++}else if(t.closest("[data-kqnext]")){st.i++;st.sel=-1}else if(t.closest("[data-kqretry]"))K[id]={i:0,sel:-1,right:0};else return;
  box.outerHTML=kqHtml(kqWordsOf(id),id,kopt("knowledge_check","qtype"))});
/* the self-test's signature: the quiz at its end (its score and Try again follow their rows) */
on("modelSig.before",function(cx){var keep=ui.kq,qt=kopt("knowledge_check","qtype"),w=kqWordsOf("sig");ui.kq={sig:{i:kqQuestions(w).length-1,sel:0,right:1}};try{cx.kqEnd=kqHtml(w,"sig",qt)}finally{ui.kq=keep}});
on("modelSig.sig",function(s,cx){return s+(cx.kqEnd||"")});
/* the Wall Locator (merge P6.0, H5): the wall's places (D.wall.pois, P4.1) at their positions along the wall; this place's mark lit and
   named This place (a child of its mark, above the strip); the visitor's own place a person mark named You are here (under the strip, only
   while the camera sees this wall: visitorAlongWall, world/wall.js). Neighbours: the places beside this one in the wall's order, by name.
   Unity: WallLocatorBlockView over WallConfigData's positions and the AR camera's pose */
function wallLocatorHtml(look){var w=(D.wall.plane||{}).w||1,ps=(D.wall.pois||[]).slice().sort(function(a,b){return a.pos.x-b.pos.x}),here=ui.m.poi||"painting",mi=ps.findIndex(function(p){return p.point===here}),me=ps[mi];
  var at=function(f){return Math.max(0,Math.min(100,f*100))},end=function(x){return x<15?"start":x>85?"end":""};
  if(look==="neighbours"){var nb=function(p,dir){return'<span>'+(p?(dir<0?"&#8592; ":"")+esc(L(p.name))+(dir>0?" &#8594;":""):"")+'</span>'};
    return'<div class="nbrs">'+nb(ps[mi-1],-1)+'<b>'+(me?esc(L(me.name)):"")+'</b>'+nb(mi>=0?ps[mi+1]:null,1)+'</div>'}
  var h=ps.map(function(p){var x=at(p.pos.x/w),mine=p===me,e=end(x);return'<i class="wloc__mark'+(mine?" wloc__mark--this":"")+'" data-wloc="'+esc(p.id)+'" style="left:'+x.toFixed(1)+'%">'+(mine?'<span class="wloc__name'+(e?" wloc__name--"+e:"")+'">'+TXH("wall_locator_this")+'</span>':"")+'</i>'}).join("");
  var you=visitorAlongWall();if(you!=null){var y=at(you),ey=end(y);h+='<span class="wloc__you'+(ey?" wloc__you--"+ey:"")+'" data-wloc="you" style="left:'+y.toFixed(1)+'%">'+uiIcon("user")+'<span class="wloc__name">'+TXH("wall_locator_you")+'</span></span>'}
  var mk=pipe("wloc.marks",h);return'<div class="wloc'+(mk!==h?" wloc--more":"")+'"><span class="wloc__track"></span>'+mk+'</div>'}
/* a recording's chapters (merge P6.0, H3; the Audio Guide and the Video's page): List rows (the list component, a row per chapter, its time
   at its end) or Chips on a row that scrolls; a tap starts the player. Unity: the chapters' ListRowView / ChipView */
function chaptersHtml(look,chs){if(look==="off"||!chs||!chs.length)return"";var rows=look!=="chips";
  return'<div class="achap achap--'+(rows?"rows":"chips")+'"><small class="achap__label">'+TXH("video_chapters")+'</small>'+(rows?compHtml("list",{label:TXT("video_chapters"),rows:chs.map(function(c,i){return{title:L(c[1]),trail:{meta:c[0]},button:true,attrs:' data-achap="'+i+'"'}})}):
    compHtml("chipRow",{layout:"scroll",chips:chs.map(function(c,i){return compHtml("chip",{kind:"suggestion",label:L(c[1]),value:c[0],attrs:' data-achap="'+i+'"'})})}))+'</div>'}
/* guidance round 16: a block's words as the guide's automatic tour reads them (guide/autotour.js), in one language, from the same place the
   preview draws them: a title, a text (its back on a flip card), the facts as [label, value], the events as [date, words], a caption and a
   count, a question and its choices, the rows of practical info, the dialogue's lines, a before and after's two labels. A kind with no
   words of its own answers {} (its rule in Guide › 7.2 The tour › What each block says decides what the guide does there) */
function blockSays(b,lang){var w=kindWords(b),x=function(o){return wordIn(o,lang)},k=b.kind,dc=LAB.demoC||{};
  if(k==="quick_facts")return{facts:(w.facts||[]).map(function(f){return[x(f[0]),x(f[1])]}),cat:kopt("quick_facts","cat")!=="no"&&factsCategory(lang)?[wordIn(D.words.tx.facts_category,lang),factsCategory(lang).name]:null};
  if(k==="inline"){if(b.c&&b.c.text)return{title:x(w.title),text:x(w.text)};var p=patternById(b.pattern),fl=p&&p.rows[0]&&p.rows[0].kind==="callout"&&(styleById(p.rows[0].style)||{o:{}}).o.calltap==="flip";
    return{title:fl?wordIn(D.words.tx.fun_fact_label,lang):"",text:x(w.text),back:fl?x(w.back):"",flip:!!fl}}
  if(k==="story"){var cw=b.c||{};return{title:x(cw.title||DEMO.title),text:x(cw.lede||DEMO.lede)}}
  if(k==="timeline")return{events:(w.events||[]).map(function(e){return[e[0],x(e[1])]})};
  if(k==="gallery")return{cap:x(w.cap),n:w.n||4,caps:(w.imgs||["media:paco_gallery_1","media:paco_gallery_2","media:paco_gallery_3","media:paco_before_1755"]).map(function(i){var r=mediaRec(i);return r&&r.caption?x(r.caption):""}).filter(Boolean)};
  if(k==="knowledge_check")return{q:x(w.q),choices:(w.choices||[]).map(x)};
  if(k==="poll")return{q:x(w.q),choices:(w.choices||[]).map(x)};
  if(k==="practical_info")return{rows:(w.rows||[]).map(function(r){return[x(r[0]),x(r[1])]})};
  if(k==="dialogue")return{lines:(w.lines||[]).map(x)};
  if(k==="status"){var cs=conditionStep(statusStep());return{text:cs?wordIn(cs.row.name,lang)+(w.year?", "+w.year:""):""}}
  if(k==="compare_points")return{points:comparePlaces(b).map(function(p){return x(p.name)})};
  if(k==="before_after"){var ba=b.c&&b.c.blabel?b.c:dc.before_after||{};return{labels:[x(ba.blabel),x(ba.alabel)]}}
  if(k==="video")return{cap:x((b.c&&b.c.cap)||(dc.video||{}).cap).replace(/\s*·\s*\d+:\d+\s*$/,"")};
  if(k==="audio_guide")return{cap:x((b.c&&b.c.cap)||(dc.audio||{}).cap).replace(/\s*·\s*\d+:\d+\s*$/,"")};
  return{}}
/* a Story the visitor left half read shows Continue reading (4.3 › Story › Continue reading: On), its one row in place of the Open Row */
/* how far the visitor read each point's story (0-1), kept on the device (P.storyRead, by point): the story page's scroll as it is left.
   Continue reading shows only for a story left half read (more than a glance, not finished); a new visitor sees its Open Row */
P.storyRead=P.storyRead||{};
function storyReadOf(){return+(P.storyRead[ui.m&&ui.m.poi||"painting"]||0)}
function storyResumes(b){var f=storyReadOf();return b.kind==="story"&&kopt("story","resume")==="true"&&f>=0.05&&f<0.95}
/* the minutes still to read: the story's own minutes past where the visitor stopped (at least 1) */
function storyMinsLeft(b){return Math.max(1,Math.ceil(minsOf(b)*(1-storyReadOf())))}
on("screenChanged",function(d){if(d.from!=="story"||d.to==="story"||d.kind!=="screen")return;var r=scr.scrollHeight-scr.clientHeight;
  P.storyRead[ui.m&&ui.m.poi||"painting"]=r>0?Math.min(1,Math.max(+(P.storyRead[ui.m&&ui.m.poi||"painting"]||0),scr.scrollTop/r)):1});
var KPREV={
 /* Status (call 75 b): the condition of the place the card stands on (Places › the POI › its condition, a step of 2.4), never a step kept
    in the block; the block keeps only its own line (the year). A card on no place of the wall draws no step */
 "status":function(b){var sw=kindWords(b,"status"),lk=kopt("status","look"),st=statusStep();return st?conditionHtml(st,lk,lk==="scale"?"":sw.year||""):""},
 "quick_facts":function(b){return function(b){var lk=kopt("quick_facts","look"),cat=kopt("quick_facts","cat"),qw=kindWords(b,"quick_facts"),f=(qw.facts||[]).map(function(x){return[L(x[0]),L(x[1])]});
   var fc=cat!=="no"?factsCategory():null,v=function(x){return(x[2]?uiIcon(x[2]):"")+esc(x[1])};if(fc)f.unshift([TXT("facts_category"),fc.name+(cat==="catlevel"&&fc.level?" · "+fc.level:""),fc.symbol]);
   if(lk==="chips")return '<div class="qchips">'+f.map(function(x){return'<span><small>'+esc(x[0])+'</small>'+v(x)+'</span>'}).join("")+'</div>';
   if(lk==="big")return '<div class="qbig"><div><b>c. 1500</b><small>'+esc(f[f.length-2][0])+'</small></div><div><b>1755</b><small>'+esc(f[f.length-1][0])+'</small></div>'+(fc?'<div class="wide"><small>'+esc(f[0][0])+'</small>'+v(f[0])+'</div>':"")+'</div>';
   if(lk==="rows")return '<div class="qf qf--rows">'+f.map(function(x){return'<div class="qf__row"><small>'+esc(x[0])+'</small><b>'+v(x)+'</b></div>'}).join("")+'</div>';
   return '<div class="qf">'+f.map(function(x){return'<div><small>'+esc(x[0])+'</small><b>'+v(x)+'</b></div>'}).join("")+'</div>'}(b)+pipe("quickFacts.after","",b)},
 /* Actions (P6.2): every button the Button / Icon button component; one main (the accent, L, across the block), the quiet ones tonal two by
    two, so no action ever wraps alone; Circles: icon buttons with their words (the first the main one); Sticky: the main Button L */
 "actions":function(){var lk=kopt("actions","look"),a=[["pin",TXT("locate_label")],["bookOpen",L(T("Read the story","Ler a história"))],["chat",L(T("Share","Partilhar"))]];
   if(lk==="circles")return '<div class="acirc">'+a.map(function(x,i){return compHtml("iconButton",{icon:x[0],label:x[1],size:"l",kind:i?"":"main"})}).join("")+'</div>';
   if(lk==="sticky")return '<div class="asticky">'+compHtml("button",{label:TXT("show_on_wall_button"),icon:"pin",size:"l",width:"full"})+'<small>'+esc(L(T("Pinned at the card's foot (Card Controls › Sticky Action).","Fixo no fundo do cartão (Card Controls › Sticky Action).")))+'</small></div>';
   return '<div class="apills">'+a.map(function(x,i){return compHtml("button",{label:x[1],icon:i?"":x[0],kind:i?"tonal":"main",size:i?"s":"l",width:"full"})}).join("")+'</div>'},
 /* the Story (P6.2, M9): one row while the visitor has a story half read, the Button "Continue reading · N min left" (the pill only: the
    Open Row leaves, storyResumes); its title's hyphenated words never break (typeNoBreak: "beira-rio") */
 /* round B3: a block's own title and lede (another point's story: S4 on the square's card) over the demo's; the story's ways in under it
    (world/story-show.js joins story.preview: ▶ Watch · Tell it on the wall) */
 "story":function(b){var custom=(b.preview&&b.preview!=="inherit"?b.preview:kopt("story","preview"))==="custom",cw=b.c||{},ti=typeNoBreak(esc(L(cw.title||DEMO.title)));
   var h=custom?'<div class="bt bt--stories">'+esc(L(UI.where))+'</div><h3>'+ti+'</h3>'+renderEl("pull_quote",defStyle("pull_quote"),{},0,true):
     storyPic(b)+'<div class="bt bt--stories">'+esc(L(UI.where))+'</div><h3>'+ti+'</h3><p class="capfade">'+esc(L(cw.lede||DEMO.lede))+'</p>';
   h=pipe("story.preview",h,b);
   return h+(storyResumes(b)?'<div class="resume">'+compHtml("button",{label:TXT("story_resume")+" · "+fmt(TXT("story_resume_left"),storyMinsLeft(b)),kind:"tonal",icon:"bookOpen",attrs:' data-go="story"',hook:"resume__go"})+'</div>':"")},
 /* the Timeline (P6.3, "the river of time"): Rail of pictures, the default: each event a tall picture (the Media frame) with its date set
    large on the numerals face over its top, its words under it; a rail of time runs across the top, one dot an event, the event at the
    strip's inset lit (stripFollow: the dot moves as the strip snaps, M1). Unity: NavStrip of TileViews, the rail a line element and dot
    elements, the date's scrim a ramp sprite */
 "timeline":function(b){var tw=kindWords(b,"timeline"),ev=(tw.events||[]).slice(),now=kopt("timeline","now")==="true",pics=kopt("timeline","pics")==="true",lk=kopt("timeline","look");
   // the "Now" event's picture is the block's content (80 → 100 %: was a code literal), as each event's own
   if(now&&tw.now)ev.push([TXT("timeline_now"),tw.now,tw.nowPic||""]);
   if(lk==="vertical")return '<div class="tl">'+ev.map(function(e,i){return'<div><b>'+esc(e[0])+'</b><span>'+esc(L(e[1]))+'</span>'+pipe("timeline.event","",e,i)+'</div>'}).join("")+'</div>';
   if(lk==="strip")return hstrip(ev.map(function(e){return'<div class="tcard">'+(pics?tilePic(e[2]||"media:paco_gallery_1"):"")+'<b>'+esc(e[0])+'</b><span>'+esc(L(e[1]))+'</span></div>'}));
   // round B1: each event's date read by the one date parser (its span on the event); the lit event follows the wall's time while it is
   // away from home (world/time-plan.js timeLitIndex), else the first
   var lit=timeAway()?Math.max(0,timeLitIndex(ev.map(function(e){return e[0]}),timeYear("years",timeState().years))):0,span=function(d){var p=parseDate(d);return p?' data-lo="'+p.lo+'" data-hi="'+p.hi+'"':""};
   return '<div class="hstrip tlr" data-follow>'+ev.map(function(e,i){return'<div class="tlr__ev'+(i===lit?" is-at":"")+'"'+span(e[0])+'><span class="tlr__node"><i class="tlr__dot"></i></span><div class="tlr__card">'+(pics?tilePic(e[2]||"media:paco_gallery_1"):"")+
     '<b class="tlr__date">'+esc(e[0])+'</b></div><span class="tlr__words">'+esc(L(e[1]))+'</span>'+pipe("timeline.event","",e,i)+'</div>'}).join("")+'</div>'},
 /* Compare Points (P6.5, B.3): the places it compares are the wall's (world/places.js, placeById), as Related's: each one's name in the
    visitor's language and its own condition (Places › the POI), never words of its own */
 "compare_points":function(b){var lk=kopt("compare_points","look");return '<div class="cmp cmp--'+lk+'">'+comparePlaces(b).map(function(p){return'<div class="cmp__pt">'+conditionHtml(p.status,lk,lk==="ring"?TXT("status_heading"):"",L(p.name))+'</div>'}).join("")+'</div>'},
 /* the Dialogue (P6.3, "a scene at court"): Chat, the default: the speaker's line in the Bubble component under their name, the visitor's
    own (You) on the other side in the accent, hugging its words (never the card's width), then the replies as suggestion Chips; Script:
    a play's page, each name in small capitals before its line. Every part a component (the [reuse] ratchet at 0). Unity: BubbleView
    (its person form; the visitor's the accent fill, Native) and ChipView */
 "dialogue":function(b){var dw=kindWords(b,"dialogue"),ln=dw.lines||[],who=L(dw.who||""),you=TXT("dialogue_you"),rp=(dw.replies||[]).map(L).concat([TXT("dialogue_continue")]);
   var replies=compHtml("chipRow",{layout:"wrap",chips:rp.map(function(w){return compHtml("chip",{kind:"suggestion",label:w})})});
   if(kopt("dialogue","look")==="script")return '<div class="dlg dlg--script">'+[[who,ln[0]],[you,ln[1]]].map(function(x){return'<p class="dlg__line">'+compHtml("type",{role:"eyebrow",text:x[0],hook:"dlg__who"})+'<span>'+esc(L(x[1]||""))+'</span></p>'}).join("")+replies+'</div>';
   return '<div class="dlg ts-bubble__thread">'+compHtml("bubble",{chat:"person",who:who,text:L(ln[0]||"")})+compHtml("bubble",{chat:"visitor",who:you,text:L(ln[1]||"")})+replies+'</div>'},
 "gallery":function(b){var all=kopt("gallery","from")==="all",gw=kindWords(b,"gallery"),pt=b&&b.point||null;return galleryHtml(kstyle("gallery","carousel"),{imgs:gw.imgs||galleryPics(pt),point:pt||""},true)+'<div class="fmt">'+esc(fmt(TXT("gallery_count"),all?9:gw.n||4))+(gw.cap?" · "+esc(L(gw.cap)):"")+(all?" · "+esc(L(T("every picture on the card","todas as imagens do cartão"))):"")+'</div>'},
 "before_after":function(b){return renderEl("before_after",kstyle("before_after","before_after"),b&&b.c||{},0,true)},
 "hotspot_image":function(b){return renderEl("hotspot",kstyle("hotspot_image","hotspot"),{spots:kindWords(b,"hotspot_image").spots},0,true)},
 "video":function(){return renderEl("video",kstyle("video","video"),{rest:kopt("video","rest")},0,true)},
 "model_3d":function(b){return renderEl("model_3d",kstyle("model_3d","model_3d"),b&&b.c?Object.assign({key:b.id},b.c):{},0,true)},
 "panorama_360":function(b){return renderEl("panorama",kstyle("panorama_360","panorama"),b&&b.c?Object.assign({key:b.id},b.c):{},0,true)},
 "audio_guide":function(b){return renderEl("audio",kstyle("audio_guide","audio"),{coverOn:kopt("audio_guide","cover")},0,true)+chaptersHtml(kopt("audio_guide","chapters"),kindWords(b,"audio_guide").chapters)},
 "knowledge_check":function(b){var id=b&&b.id||"";return kqHtml(kqWordsOf(id),id,kopt("knowledge_check","qtype"))},
 /* the Play and Community family (merge P6.4): one question type (the Question role, Knowledge Check, Poll and Feedback) on one Choice
    with one chosen state (Choice's selected: the accent's ring and ✓); a pick always leaves its trace (M2) */
 /* Poll, "the city votes": the question, then its answers (Choice); a vote turns them into the results, each answer's share as a bar with
    its percent (Choice's poll fill), the visitor's keeping its ✓, and a line with how many voted (Results: Bars after a vote) */
 "poll":function(b){var pw=kindWords(b,"poll"),id=b&&b.id||"",sel=chosenOf(id),ch=pw.choices||[],res=sel>=0&&kopt("poll","results")!=="none",
     votes=ch.map(function(c,i){return(+(pw.votes||[])[i]||0)+(i===sel?1:0)}),tot=votes.reduce(function(a,v){return a+v},0);
   return '<div class="poll'+(res?" poll--results":"")+'" data-chosen="'+esc(id)+'"><b class="kq__q '+compCls("type",["question"])+'">'+esc(L(pw.q))+'</b>'+
     compHtml("choice",{items:ch.map(function(c,i){return{text:L(c),pct:tot?Math.round(votes[i]/tot*100):0,attrs:' data-pick="'+i+'"'}}),sel:sel,poll:res})+
     (sel>=0?chosenLine(TXT("poll_thanks")+(res?" · "+fmt(TXT("poll_votes"),fmtNum(tot)):"")):"")+'</div>'},
 /* Collect, "a stamp for your album" (the album's face on the card, screen/album.js, call 14): this place's stamp (components/lists.js
    Stamp: its tile of the wall once in the album, else its slot with its category's symbol), the album's count as a bar, and the button;
    a tap adds the place (the stamp turns, the Button's done state) and the album opens from it. Look: Stamp (large) or Row (small) */
 "collect":function(b){var c=albumCount(),id=b&&b.id||"",pl=pointPlace(b&&b.point),got=chosenOf(id)>=0||!!pl&&albumFound(pl.id),row=kopt("collect","look")==="row";
   var stamp=pl?compHtml("stamp",{style:got?tapPicture(pl):"",got:got,symbol:wallCat(pl).symbol,size:row?"s":"l",label:got?L(pl.name):TXT("album_not_yet")}):"";
   return '<div class="collect collect--'+(row?"row":"stamp")+(got?" collect--got":"")+'" data-collect="'+c.got+'/'+c.all+'" data-chosen="'+esc(id)+'">'+stamp+
     '<div class="collect__text">'+(pl?'<b class="'+compCls("type",["title"])+'">'+esc(L(pl.name))+'</b>':"")+'<span class="'+compCls("type",["caption"])+'">'+esc(fmt(TXT("collect_progress"),fmtNum(c.got),fmtNum(c.all)))+'</span>'+
       compHtml("progress",{form:"bar",v:c.all?c.got/c.all:0})+'</div>'+
     compHtml("button",{label:TXT(got?"collect_collected":"collect_add"),kind:"tonal",width:"full",state:got?"done":"",attrs:got?"":' data-pick="0"'})+
     (got?compHtml("button",{label:TXT("collect_album"),kind:"text",width:"full",icon:"grid",attrs:' data-album="open"'}):"")+'</div>'},
 /* Feedback, "was this useful?": the question, then Thumbs (Choice, the true-or-false layout, each answer with its line icon from the set,
    M13) or Stars (icon buttons); a pick stays chosen and says thank you (M2) */
 "feedback":function(b){var id=b&&b.id||"fbk",sel=chosenOf(id),done=sel>=0?chosenLine(TXT("feedback_thanks")):"";
   if(kopt("feedback","answer")==="stars")return '<div class="fbk" data-chosen="'+esc(id)+'"><b class="kq__q '+compCls("type",["question"])+'">'+TXH("feedback_stars_question")+'</b><div class="stars">'+[1,2,3,4,5].map(function(n){return compHtml("iconButton",{icon:"star",aria:fmt(TXT("feedback_star"),n,5),state:n<=sel+1?"selected":"",attrs:' data-pick="'+(n-1)+'"'})}).join("")+'</div>'+done+'</div>';
   return '<div class="fbk" data-chosen="'+esc(id)+'"><b class="kq__q '+compCls("type",["question"])+'">'+TXH("feedback_thumbs_question")+'</b>'+compHtml("choice",{layout:"tf",items:[{text:TXT("feedback_thumb_up"),icon:"thumbUp",attrs:' data-pick="0"'},{text:TXT("feedback_thumb_down"),icon:"thumbDown",attrs:' data-pick="1"'}],sel:sel})+done+'</div>'},
 /* Place In AR (P6.5, M12): the still of the model it places (its record's still, Library › 5.1: the arch the 3D Model turns) in the one
    media frame on the model's plate, its tag the kind's name; then the block's one main Button, the app's (components/buttons.js: Actions
    draws the same main, one emphasis rule); its note under it. Button only, or a model with no still: the Button and its note */
 "place_in_ar":function(){var cfg=modelCfg(null),still=modelStill(cfg),pic=kopt("place_in_ar","look")!=="button"&&!!mediaRec(still);
   return '<div class="placear">'+(pic?compHtml("media",{cls:"arstill",pic:'<img alt="" src="'+mediaSrc(still)+'">',wide:true,tag:kindName("model_3d")}):"")+
     compHtml("button",{label:TXT("place_in_ar_button"),icon:"frame",kind:"main",size:"l",width:"full",attrs:' data-arplace="1"',hook:"placear__go"})+'<small>'+TXH("place_in_ar_not_localised")+'</small></div>'},
 "wall_locator":function(){return wallLocatorHtml(kopt("wall_locator","look"))},
 /* Today Map (P6.3, "where it stands today"): the map edge to edge, then the place in words, never coordinates: its name on the display
    face, its area, where the lost place stood; the coordinates only build the directions (the Open Row). Then and now: the wall's place
    beside today's. Unity: TodayMapBlockView, MapElement and the place's words (the POI's today fields) */
 /* round 80 % · The map (M14): the map is the place's static map, drawn from the open map data (world/geo-way.js tmapMapHtml), with its
    Show it on the wall and Directions under it */
 "today_map":function(b){var tmapReal=function(){return typeof tmapMapHtml==="function"?tmapMapHtml():renderEl("map",defStyle("map"),{},0,true)},w=kindWords(b,"today_map"),h=kopt("today_map","look")==="thennow"?'<div class="tnmap"><div><small>'+TXH("today_map_then")+'</small>'+tilePic("media:paco_gallery_3")+'</div><div><small>'+TXH("today_map_now")+'</small>'+tmapReal()+'</div></div>':'<div class="tmap__map">'+tmapReal()+'</div>';
   return h+'<div class="tmap__words">'+compHtml("type",{role:"eyebrow",text:L(w.area||""),hook:"tmap__area"})+'<b class="tmap__place">'+esc(typeof tmapTodayName==="function"?tmapTodayName():"")+'</b>'+(w.stood?'<p class="tmap__stood">'+esc(L(w.stood))+'</p>':"")+'</div>'+(typeof tmapButtons==="function"?tmapButtons():"")},
 /* Related (P6.3, "around it on the wall"): the wall's places (relatedPlaces, by their names in the visitor's language), Picture cards by
    default: each a picture with its category's symbol on a disc at its corner (Marker Config › 2.1), its category as the eyebrow and its
    name on the display face, on a strip that snaps (M1); List: one row a place (the List component); Next along the wall: one large card */
 "related":function(){var ps=relatedPlaces(kopt("related","from")),lk=kopt("related","look"),pic=function(i){return["media:paco_gallery_1","media:paco_gallery_2","media:paco_before_1755"][i%3]};
   if(lk==="next"){var p0=ps[0];return '<div class="nextalong">'+tilePic(pic(1))+'<div><small>'+esc(L(T("Next along the wall","A seguir na parede")))+'</small><b>'+esc(p0?L(p0.name):"")+'</b></div>'+uiIcon("chev")+'</div>'}
   if(lk==="list")return compHtml("list",{rows:ps.map(function(p){var c=wallCat(p);return{lead:{icon:c.symbol},title:L(p.name),line:L(c.name),trail:{chev:1},attrs:' data-rel="'+esc(p.id)+'"'}})});
   return '<div class="hstrip rel" data-follow>'+ps.map(function(p,i){var c=wallCat(p);return'<div class="rel__card'+(i?"":" is-at")+'" data-rel="'+esc(p.id)+'"><div class="rel__pic">'+tilePic(pic(i))+'<span class="rel__sym" data-cat="'+esc(c.key)+'">'+uiIcon(c.symbol)+'</span></div>'+
     compHtml("type",{role:"eyebrow",text:L(c.name),hook:"rel__cat"})+'<b class="rel__name">'+esc(L(p.name))+'</b></div>'}).join("")+'</div>'},
 /* Learn more (decision pass, call 229 (3)): the place's links (place.learnMore, Feedback's data, 3.3.7 › Learn more) wherever the author
    places the block, drawn as the card's foot draws them (fbLinksHtml: the List's rows, or Chips); a tap opens the link (fbOpenLink).
    Unity: LearnMoreBlockView on ListRowView, Application.OpenURL */
 "learn_more":function(b){return'<div class="lmore">'+fbLinksHtml(pointPlace(b&&b.point),kopt("learn_more","look"))+'</div>'},
 /* Sources (P6.3, "the editorial footnote"): Footnotes by default: numbered as a book's notes (the numerals face), the author in small
    capitals, the title in italics, the year; a tap on one marks it chosen (M2: ui.chosen, the List's selected row) and says what the card
    took from it. List and With confidence (Verified / Draft badges) stay. Unity: SourcesBlockView on ListRowView */
 "sources":function(b){var lk=kopt("sources","look"),w=kindWords(b,"sources"),r=w.list||[],id=b&&b.id||"src",sel=chosenOf(id),more='<div class="fmt">'+esc(fmt(L(T("{0} sources","{0} fontes")),w.n||r.length))+'</div>';
   if(lk!=="notes"){var conf=lk==="confidence";return '<ul class="srcs">'+r.map(function(x){return'<li>'+esc(x.author+", "+x.title+", "+x.year)+(conf?' '+compHtml("badge",{text:TXT(x.conf==="v"?"sources_verified":"sources_draft"),tone:x.conf==="v"?"accent":"soft"}):"")+'</li>'}).join("")+'</ul>'+more}
   return '<div class="srcn" data-chosen="'+esc(id)+'">'+compHtml("list",{dividers:"full",rows:r.map(function(x,i){return{button:true,chosen:i===sel,hook:"srcn__note",attrs:' data-pick="'+i+'"',
     titleHtml:'<span class="srcn__n">'+(i+1)+'</span><span class="srcn__author">'+esc(x.author)+'</span>, <i class="srcn__title">'+esc(x.title)+'</i>, <span class="srcn__year">'+esc(x.year)+'</span>',line:i===sel&&x.use?L(x.use):""}})})+more+'</div>'},
 /* Contents (P6.3, "a calm way to jump"): the card's sections as List rows, each led by its icon in its own colour, its name, how much of
    it is read and a chevron; a tap jumps there as the bar does (cardJumpTo). Every block: one row a block, its read tick. Unity:
    ListRowView rows (nav-contents__row folded in), the section's icon tile tinted by its family */
 "nav_contents":function(){var runs=cardRuns(),ev=kopt("nav_contents","rows")==="every",tk=kopt("nav_contents","ticks")==="true";
   if(ev)return compHtml("list",{hook:"cblock",rows:D.poi.card.slice(0,6).map(function(b,j){return{title:kindName(b.kind),tick:tk?"end":"",read:tk&&j<2,button:true,attrs:' data-jumpsec="'+esc(grpOf(b))+'"'}})});
   return compHtml("list",{hook:"cblock",rows:runs.map(function(r,k){return{lead:{icon:r.sec.icon},title:L(r.sec.name),trail:{meta:fmt(TXT("nav_contents_section_read"),tk&&k===0?1:0,r.blocks.length),chev:1},button:true,attrs:' data-jumpsec="'+esc(r.sec.id)+'" style="--fam:var(--ts-family-'+esc(r.sec.colour||"about")+')"'}})})}};
on("blockPreviewHtml.answer",function(b,i){var bd=D.card.blockDefs[b.kind]||{},f=KPREV[b.kind];if(b.tap==="page"&&nestHasBlock(b))b=Object.assign({},b,{tap:"orow"});
  /* the Header is the card's hero (cardScreen), never an item of the body: no empty item under it (P6.2) */
  if(b.kind==="header")return"";
  if(b.kind==="practical_info"||b.kind==="inline"||!f)return;
  var m=effectResolve({look:b.enter==="family"?D.blocks.family:b.enter}),page=bd.page&&(b.tap==="page"||b.tap==="orow"),h=f(b);
  /* the Open Row: its component (components/card.js), the block's own look (Plain, Nudge, Shine) or the card's (4.6) */
  var or=page&&!storyResumes(b)?compHtml("openRow",{label:openWords(b),look:b.orow,attrs:b.tap==="orow"?' data-go="'+(b.kind==="story"?"story":b.kind==="gallery"?"gallery":"kpage")+'" data-kind="'+esc(b.kind)+'"':""}):b.tap==="expand"?compHtml("openRow",{label:TXT("open_row_expand"),kind:"expand"}):"";
  h=blockLabelHtml(b)+h;var nest=nestedRowsHtml(b);
  var go=b.tap==="page"?' data-go="'+(b.kind==="story"?"story":b.kind==="gallery"?"gallery":"kpage")+'" data-kind="'+esc(b.kind)+'"':b.tap==="expand"?" data-expand":"";
  var inner='<div class="bprev'+(b.tap==="page"?" tap":"")+(b.tap==="expand"?" expand":"")+'"'+go+'>'+h+or+nest+'</div>';
  return '<div class="item" data-ref="b:'+b.id+'">'+wrapMv(inner,m,0)+'</div>'});
on("blockPreviewHtml.frame",function(h,b){return frameOf(b,h)});
function frameOf(b,h){var fr=(D.card.blockDefs[b.kind]||{}).frame;return fr&&fr!=="normal"&&D.card.secCfg.look==="cards"?h.replace('class="bprev','class="bprev ts-frame ts-frame--frame-'+fr):h}
/* a block whose kind is not offered leaves every card */
on("cardRuns.runs",function(runs){return runs.map(function(r){return{sec:r.sec,blocks:r.blocks.filter(function(b){return(D.card.blockDefs[b.kind]||{}).offered!==false})}})});
/* the hero: its look, words on the picture, motion, the Listen pill. P6.2: its slow drift is a use of the shared looks (Slow Zoom, Pan:
   effectResolve), so its form decides (both are still under Calm and Reduced: "none", the picture at rest); Unity: the RawImage's uvRect tween */
function heroMotion(){var m=kopt("header","motion");if(m==="none")return"none";var r=effectResolve({look:m==="zoom"?"self_zoom":"self_pan"});return!r||r.fx.form==="still"?"none":m}
on("cardScreen.html",function(h){var d=document.createElement("div");d.innerHTML=h;var hero=d.querySelector(".hero");
  if(hero){var lk=kopt("header","look"),w=hero.querySelector(".w"),hm=heroMotion();hero.classList.add("hl-"+lk,"hw-"+kopt("header","words"),"hm-"+hm,"ht-"+kopt("header","title"),"hd-"+kopt("header","depth"));if(hm==="none")hero.classList.add("fx-still");
    /* P6.2: the eyebrow is the Type roles' eyebrow (its Small labels option), the era's digits on the numerals face */
    var ey=w&&w.querySelector("small");if(ey){ey.className=compCls("type",["eyebrow","mark"],{hook:"hero__eyebrow"});ey.innerHTML=ey.innerHTML.replace(/\d+/g,'<span class="hero__num">$&</span>')}
    if(lk==="text")hero.style.backgroundImage="none";
    // Split then and now: the Header's own pictures (80 → 100 %: were code literals): Then (D.poi.hero.then) and the Second picture (pic2)
    if(lk==="split")hero.insertAdjacentHTML("afterbegin",'<div class="hsplit"><span style="background-image:url('+mediaSrc(D.poi.hero.then||D.poi.hero.pic)+')">'+compHtml("badge",{text:TXT("header_then"),tag:true,glass:true})+'</span><span style="background-image:url('+mediaSrc(D.poi.hero.pic2||D.poi.hero.pic)+')">'+compHtml("badge",{text:TXT("header_now"),tag:true,glass:true})+'</span></div>');
    if(lk==="spotlight")hero.style.backgroundSize=(+kopt("header","zoom")*100)+"%";
    if(lk==="video")hero.insertAdjacentHTML("afterbegin",'<span class="hloop">'+compHtml("badge",{text:"\u25B6 loop",tag:true,glass:true})+'</span>');
    if(lk==="model")hero.insertAdjacentHTML("afterbegin",'<span class="hloop">'+compHtml("badge",{text:"3D",tag:true,glass:true})+'</span>');
    if(w){var gs=w.querySelector(".gstart"),listen=kopt("header","listen")==="true"&&lk!=="compact";if(gs||listen){var row1=document.createElement("div");row1.className="hact";if(gs)row1.appendChild(gs);
      if(listen)row1.insertAdjacentHTML("beforeend",'<button type="button" class="hlisten">'+sicon("headphones",15)+esc(fmt(TXT("hero_listen"),"3:11"))+'</button>');w.appendChild(row1)}}}
  return d.innerHTML});
on("modelSig.before",function(cx){var keep=ui.view,pk=ui.pageKind,look=D.card.secCfg.look,x="";
  if(sigWant(/blockDefs|D\.card\.ctl\.(player|pageChips)|^o\.|^style\.|D\.poi\.card\.\d+\./)){viewAs("kpage");PAGE_KINDS.forEach(function(k){if(k!=="story"&&k!=="gallery"){ui.pageKind=k;x+=kpageScreen()}})}
  if(sigWant(/D\.card\.ctl\.viewer/)){viewAs("viewer");x+=viewerScreen()}
  if(sigWant(/D\.card\.secCfg\.(glass|rim)|frame/)){D.card.secCfg.look="cards";viewAs("main");x+="#cards#"+demoCardScreen();D.card.secCfg.look=look}
  if(sigWant(/D\.card\.secCfg\.divSec/)){var st=pv("D.card.secCfg.start");viewAs("main");scopeSet("D.card.secCfg.start","fade",{fill:false});x+="#fade#"+cardScreen();scopeSet("D.card.secCfg.start",st,{fill:false})}
  if(sigWant(/D\.card\.ctl\.term/)){x+="#gloss#"+gloss("[[Torreão]] [[Torreão]]");ui._gseen={}}
  /* the Story's Open Row (its look) shows while nothing is half read: drawn with Continue reading Off (P6.2: On, the pill stands in its place) */
  if(sigWant(/blockDefs\.story\.(orow|tap)|D\.card\.ctl\.orow|^cb\.(orow|tap)$/)){var rs=D.card.blockDefs.story.o.resume,sb=D.poi.card.filter(function(b){return b.kind==="story"})[0];D.card.blockDefs.story.o.resume="false";try{if(sb)x+="#storyrow#"+blockPreview(sb,0)}finally{D.card.blockDefs.story.o.resume=rs}}
  /* Continue reading shows for a story left half read: drawn with the story half read */
  if(sigWant(/blockDefs\.story\.o\.resume/)){var sr=P.storyRead,sb2=D.poi.card.filter(function(b){return b.kind==="story"})[0];P.storyRead={};P.storyRead[ui.m&&ui.m.poi||"painting"]=0.5;try{if(sb2)x+="#storyhalf#"+blockPreview(sb2,0)}finally{P.storyRead=sr}}
  viewAs(keep);ui.pageKind=pk;cx.pages=x});on("modelSig.sig",function(s,cx){return s+cx.pages});
var FOCUS8={s5viewer:["viewer",".viewer .vtop"],s5player:["kpage",".vplayer"],s5chip:["main",".hero"]};Object.keys(FOCUS8).forEach(function(k){FOCUS[k]=FOCUS8[k]});
ed.addEventListener("toggle",function(e){var d=e.target;if(!d.dataset||d.dataset.fo!=="s5player"||!d.open)return;ui.pageKind="video"},true);
/* block thumbnails: the kind's own preview, where it has one */
/* the Header's (P6.3): the card's hero in small, its picture and its title (it has no preview of its own: it is the card's top) */
on("libThumb.answer",function(name){if(name!=="header")return;return noBtn('<div class="thumb cv '+themeClasses()+'"><div class="tin"><div class="bprev hthumb">'+compHtml("media",{pic:'<img alt="" src="'+mediaSrc(D.poi.hero.pic)+'">',fill:true})+'<b class="hthumb__t">'+esc(L(D.poi.hero.title))+'</b></div></div></div>')});
on("libThumb.answer",function(name){var f=KPREV[name];if(!f||name==="quick_facts")return;var h;try{h=f({kind:name,id:"thumb"})}catch(e){return}return noBtn('<div class="thumb cv '+themeClasses()+'"><div class="tin"><div class="bprev">'+h+'</div></div></div>')});
/* ----- the hero keeps one action: the guide button (the Listen pill left; the Audio Guide block plays the audio) ----- */
KOPT.header=KOPT.header.filter(function(o){return o[0]!=="listen"});delete D.card.blockDefs.header.o.listen;
/* ----- each block row's demo (Blocks › Blocks › a block): that block in view, the marker's card when it holds it, else
   the demo card, ringed (Offered Off: its section, where it was); an option of its full page opens the page; Entrance plays it once;
   Tap and Open Row ring its Open Row; Page chrome, Breadcrumb and Previous / Next open its page at that part. One builder for every
   kind (blockRowDemo); the rows made in editor/card-tab.js (Entrance, Open Row, Page chrome) use it too. Unity: the row's preview
   action opens the reference card at that block (CardTestInput.IntoReach) ----- */
var KOPT_PAGE={story:["layout"],video:["captions"],"model_3d":["room"]};
function blockAt(kind){if(kind==="header")return{view:"main",sel:".hero"};var b=D.poi.card.filter(function(x){return x.kind===kind})[0],v="main";
  if(!b){b=LAB.demoCard.filter(function(x){return x.kind===kind})[0];v="democard"}return{view:v,sel:(b?'[data-ref="b:'+b.id+'"]|':"")+'[data-ref="sec:'+secOfKind(kind)+'"]'}}
function blockRowDemo(kind,field){var o=field.indexOf("o.")===0?field.slice(2):null,first=function(){return blockAt(kind).sel.split("|")[0]};
  if(o&&(KOPT_PAGE[kind]||[]).indexOf(o)>=0)return{page:kind,wait:0,ring:{layout:".chapbar|.pg .blk",captions:".vcap|.vplayer",room:".placear__go|.pg .blk",score:".kscore|.pg .blk",retry:".ubtn2|.pg .blk"}[o]};
  if(field==="chrome"||field==="crumb")return{page:kind,wait:0,ring:field==="crumb"?".scr > .ts-topbar .ts-topbar__mid|.scr > .ts-topbar":".scr > .ts-topbar"};
  if(field==="prevnext")return{page:kind,wait:0,scroll:".ts-pagefoot|.pg",ring:".ts-pagefoot|.pg"};
  /* the quiz's Score and Retry: the quiz answered to its end, its foot ringed */
  if(kind==="knowledge_check"&&(o==="score"||o==="retry"))return{block:kind,wait:0,ringAfter:60,act:function(){var b=D.poi.card.concat(LAB.demoCard).filter(function(x){return x.kind===kind})[0];if(!b)return;(ui.kq=ui.kq||{})[b.id]={i:kqQuestions(kqWordsOf(b.id)).length-1,sel:0,right:1};renderPhone(false)},ring:function(){return first()+" .kq__foot|"+blockAt(kind).sel}};
  var sp={block:kind,wait:0};
  if(field==="enter"){sp.act=function(){var e=phFind(blockAt(kind).sel);if(e)replayIn(e)};sp.ringAfter=60}
  if(field==="tap"||field==="orow")sp.ring=sp.scroll=function(){return first()+" .ts-openrow|"+blockAt(kind).sel};
  return sp}
rowDemos(function(key){var m=/^D\.card\.blockDefs\.([^.]+)\.(offered|frame|tap|label|labelText\.\w+|o\.\w+)$/.exec(key);if(m&&D.card.blockDefs[m[1]])return blockRowDemo(m[1],m[2])});
