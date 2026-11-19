/* Card, Sections and Card Controls as in Unity, merged with the Lab's: the accents, the corners, the strips, the section starts, the bar's shape and fill, the term popups. */
/* ----- state: the merged options and their defaults ----- */
Object.assign(D.card.cardCfg,{fullHeight:"top",backBtn:"step",strips:"edge",openOne:false,earbuds:"pause",lockScreen:"pause",resume:true});
if(D.card.cardCfg.topBand==="clear")D.card.cardCfg.topBand="fade";
Object.assign(D.card.secCfg,{glass:true,rim:true,motion:"reveal",divSec:"none",nextUp:true});
Object.assign(D.card.ctl.bar,{shape:"floating",fill:"solid",chosenIcon:"filled",chosenColour:"section",minBlocks:8,showAt:"both",showFrom:"hero",more:6});
Object.assign(D.card.ctl,{stickySlide:true,contents:{on:true,rows:"sections",ticks:true,chips:true},term:{opens:"popup",underline:"first"},pageChips:true,pageChipDot:"hide",viewer:{counter:"chips"},player:{captions:true}});
D.card.sections.forEach(function(s){if(s.shown===false)s.shown=false;else s.shown=true});
/* the section icons: Unity's set (CardIcons.All) + the Lab's star and ar */
Object.assign(SICON,{home:'<path d="M4 11l8-7 8 7v9H4z"/><path d="M10 20v-5h4v5"/>',clock:'<circle cx="12" cy="12" r="9"/><path d="M12 7v5l3 2"/>',map:'<path d="M3.5 6.5l5.5-2 6 2 5.5-2v13l-5.5 2-6-2-5.5 2z"/><path d="M9 4.5v13M15 6.5v13"/>',
 camera:'<rect x="3.5" y="7" width="17" height="12" rx="2"/><circle cx="12" cy="13" r="3.5"/><path d="M9 7l1.5-2.5h3L15 7"/>',music:'<path d="M9 18V5l11-2v13"/><circle cx="6.5" cy="18" r="2.5"/><circle cx="17.5" cy="16" r="2.5"/>',
 question:'<circle cx="12" cy="12" r="9"/><path d="M9.5 9.5a2.5 2.5 0 1 1 3.5 2.3c-.6.3-1 .9-1 1.6v.6M12 17v.4"/>',people:'<circle cx="9" cy="8" r="3"/><circle cx="17" cy="9" r="2.4"/><path d="M3.5 19c0-3 2.5-5 5.5-5s5.5 2 5.5 5M14.5 14.5c3 0 5.5 1.7 5.5 4.5"/>',
 crown:'<path d="M4 17l-1-9 5 4 4-7 4 7 5-4-1 9z"/><path d="M4 20h16"/>',ship:'<path d="M3 16l2 4h14l2-4z"/><path d="M12 3v13M12 4l6 8h-6M12 6l-5 6h5"/>',church:'<path d="M12 2v4M10 4h4M6 21V11l6-5 6 5v10z"/><path d="M10 21v-4a2 2 0 0 1 4 0v4"/>',
 tower:'<path d="M7 21V8h10v13zM7 8V4h2v2h2V4h2v2h2V4h2v4"/><path d="M11 21v-3h2v3"/>',tree:'<path d="M12 21v-6"/><path d="M12 3l6 8h-3l4 5H5l4-5H6z"/>',ticket:'<path d="M3.5 8.5V6h17v2.5a2.5 2.5 0 0 0 0 5V16h-17v-2.5a2.5 2.5 0 0 0 0-5z"/><path d="M14 6v10" stroke-dasharray="2 2"/>',
 access:'<circle cx="12" cy="4.5" r="1.8"/><path d="M5 8.5l7 1.5 7-1.5M12 10v4l-3 7M12 14l3 7"/>',landmark:'<path d="M3 21h18M5 18h14M6 18V10M10 18V10M14 18V10M18 18V10M4 10h16L12 4z"/>',sparkle:'<path d="M12 3l1.8 5.2L19 10l-5.2 1.8L12 17l-1.8-5.2L5 10l5.2-1.8z"/><path d="M19 15l.8 2.2L22 18l-2.2.8L19 21l-.8-2.2L16 18l2.2-.8z"/>',
 heart:'<path d="M12 20s-7-4.4-7-10a4 4 0 0 1 7-2.6A4 4 0 0 1 19 10c0 5.6-7 10-7 10z"/>',flag:'<path d="M5 21V4M5 4h12l-2 4 2 4H5"/>',sun:'<circle cx="12" cy="12" r="4"/><path d="M12 2v2.5M12 19.5V22M2 12h2.5M19.5 12H22M4.9 4.9l1.8 1.8M17.3 17.3l1.8 1.8M4.9 19.1l1.8-1.8M17.3 6.7l1.8-1.8"/>',
 water:'<path d="M12 3s6 6.5 6 11a6 6 0 0 1-12 0c0-4.5 6-11 6-11z"/>',key:'<circle cx="8" cy="15" r="4"/><path d="M11 12l9-9M17 6l3 3M15 8l2 2"/>',route:'<circle cx="6" cy="18" r="2.5"/><circle cx="18" cy="6" r="2.5"/><path d="M8.5 18H15a3 3 0 0 0 0-6H9a3 3 0 0 1 0-6h6.5"/>'});
var SLIDERS='<svg viewBox="0 0 24 24" width="17" height="17" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" aria-hidden="true"><path d="M4 7h9M17 7h3M4 17h3M11 17h9"/><circle cx="15" cy="7" r="2"/><circle cx="9" cy="17" r="2"/></svg>';
var DOTS='<svg viewBox="0 0 24 24" width="18" height="18" fill="currentColor" aria-hidden="true"><circle cx="5" cy="12" r="1.8"/><circle cx="12" cy="12" r="1.8"/><circle cx="19" cy="12" r="1.8"/></svg>';
function shownOnCard(s){return s&&s.shown!==false&&D.poi.poiSec[s.id]!=="hide"}
function shownOnBar(s){return s&&s.shown===true&&D.poi.poiSec[s.id]!=="hide"}
var SEC_STARTS=[["tiles","Tiles"],["wave","Wave"],["arches","Arches"],["skyline","Skyline"],["fade","Fade (the tint only)"],["plain","Plain (no edge, no tint)"],["own","Own strip picture"]];
function startOpts(withInherit){var o=SEC_STARTS.slice();D.blocks.effects.filter(function(f){return f.grp==="edge"&&["e_wave","e_tiles","e_arches","e_skyline"].indexOf(f.id)<0}).forEach(function(f){o.push([f.id,f.name+" (Card effects)"])});return withInherit?[["inherit","As configured ("+D.card.secCfg.start+")"]].concat(o):o}

/* ----- the Editor: Card ----- */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  setRow(d,"s1a","Opens at",row("Opens at",pseg("D.card.cardCfg.openAt",["peek","half"],["Peek","Half"]),"How far the card opens when a marker is tapped. It never opens Full by itself, so the wall stays in view (D8)."));
  setRow(d,"s1a","Half height max",row("Half height max",pslider("D.card.cardCfg.halfMax",0.30,0.60,0.01),"How much of the screen the Half stop covers; the wall stays visible above it. 0.40 is the measured Half (337.6 of 844 pt)."));
  addRows(d,"s1a",row("Full height",pseg("D.card.cardCfg.fullHeight",["top","strip"],["To the top","Leave a camera strip"]),"How high the card rises at Full: to the top of the screen, or 48 pt short so a strip of the live camera stays above it."),"Tap outside closes");
  setRow(d,"s1a","Tap outside closes",row("Tap outside closes",pseg("D.card.cardCfg.tapOutside",["true","false"],["On","Off"]),"A tap on the camera closes the card. A tap on a marker still selects it; a drag never closes; the X and a swipe down always close."));
  addRows(d,"s1a",row("Phone's Back button",pseg("D.card.cardCfg.backBtn",["step","app"],["Steps the card down","Left to the app"]),"Android. Each press undoes the innermost thing: a full view, a list, the row opened last, then one height down, then close."));
  addRows(d,"s1b",row("Open one at a time",pseg("D.card.cardCfg.openOne",["false","true"],["Off","On"]),"With the Accordion layout, and for every Expand Row: opening one folds the open one; the tapped row keeps its place.",true),"Top band");
  setRow(d,"s1b","Top band",row("Top band",pseg("D.card.cardCfg.topBand",["fade","glass"],["Fade","Glass"]),"What sits under the title row after the hero. Fade: the sheet's own colour, solid under the row, then nothing. Glass: frosted. (Clear is gone: the title would sit on scrolling text.)"));
  addRows(d,"s1b",row("Swipe strips",pseg("D.card.cardCfg.strips",["edge","whole"],["Show the next item's edge","Whole items only"]),"Every horizontal strip (a peek Carousel, the Timeline strip, Related): a slice of the next item shows at the edge, and a swipe ends on a whole item."));
  addRows(d,"s1mini",prow("Resume where the visitor left",pseg("D.card.cardCfg.resume",["true","false"],["On","Off"]),"Within one visit, an audio or a story opens where the visitor stopped."));
  addRows(d,"s0card",row("Saved answers",'<button class="ubtn sm" type="button" data-forget="1">Forget saved answers</button>',"Forgets on this computer everything this wall's cards saved: answers, votes, revealed questions, Contents ticks and the picked language."));
  /* ----- Sections ----- */
  addRows(d,"s2cfg",row("Glass light",pseg("D.card.secCfg.glass",["true","false"],["On","Off"]),"Cards style only: slow coloured light moving behind each section's glass sheet. Still under Reduce Motion.",true)+
    row("Rim light",pseg("D.card.secCfg.rim",["true","false"],["On","Off"]),"Cards style only: one rim light rides the block nearest the middle; never two. It is the card's one glow (D5).",true),"Block order");
  setRow(d,"s2cfg","Block order",row("Block order",pseg("D.card.secCfg.order",["sections","placed","placed_sources"],["By section","As placed","As placed, Sources last"]),"By section: blocks gather in their section's order. As placed: the marker's own order. As placed, Sources last: the marker's order, with the sources closing the card."));
  var cardsNote=D.card.secCfg.look==="cards"?'<div class="note warn">Style is Cards: section starts, dividers between sections and tints do not draw.</div>':"";
  setRow(d,"s2start","Style",row("Style",psel("D.card.secCfg.start",startOpts(false)),"What marks where a section begins: an edge, the tint alone (Fade), or nothing (Plain). Any edge of Card effects can be one.")+
    row("Motion",pseg("D.card.secCfg.motion",["reveal","still"],["Reveal","Still"]),"Reveal: the start's tiles turn in one by one as the row rises from the Navigation Bar to a third of the way up; Replay follows Motion › Replay. Reduce Motion shows them whole.")+cardsNote);
  setRow(d,"s2div","Style",row("Between sections",psel("D.card.secCfg.divSec",[["none","None"],["l_hair","Hairline"],["l_tile","Tile Ornament"],["e_tiles","Tile Row"],["e_mosaic","Mosaic Strip"],["own","Own strip picture"]]),"Only before a Fade or Plain start: an edge start is the one ornament at its boundary.")+
    row("Between blocks",psel("D.card.secCfg.divider",[["none","None"]].concat(D.blocks.effects.filter(function(f){return f.grp==="line"}).map(function(f){return[f.id,f.name]}))),"The line between two blocks of one section. Every line divider of Card effects.")+cardsNote);
  setRow(d,"s2tint","Colour",row("Colour",pseg("D.card.secCfg.colour",["section","accent","neutral"],["Section colour","Accent","Neutral"]),"Neutral: a warm grey tint."));
  setRow(d,"s2tint","Intensity",row("Intensity",pslider("D.card.secCfg.intensity",0.04,0.20,0.01),"At 0.30 even white fails 7:1 over a dark tinted start, so 0.20 is the top."));
  var f2n=d.querySelector('[data-fo="s2next"]');if(f2n){var b2=f2n.querySelector(".badge");if(b2)b2.remove();if(!innerOf(d,"s2next"))f2n.insertAdjacentHTML("beforeend",'<div class="inner"></div>');
    addRows(d,"s2next",row("Shown",pseg("D.card.secCfg.nextUp",["true","false"],["On","Off"]),"In the flow at a section's end: the next block's name, its place on the card (left out under Pages) and Next. At the card's end: \"You have reached the end\", no button."))}
  D.card.sections.forEach(function(sec,i){var id="sec:"+sec.id;
    setRow(d,id,"Start",row("Start",psel("D.card.sections."+i+".start",startOpts(true)),"Overrides All sections › Section start for this section only."));
    setRow(d,id,"On the bar",row("Shown",pseg("D.card.sections."+i+".shown",["true","card","false"],["On the card and the bar","On the card only","Hidden"]),"On the card only: its blocks stay on the card, with no bar item. Hidden: the section and its blocks leave every card."))});
  var s2i=innerOf(d,"s2");if(s2i){var br=s2i.querySelector(":scope > .btnrow:last-of-type");var busy=D.card.sections.filter(shownOnBar).length;
    var html='<div class="btnrow"><button class="ubtn sm" type="button" data-secreset="1">Reset to the framework\'s sections</button></div>'+(busy>D.card.ctl.bar.more?'<div class="note warn">'+esc(L(D.poi.hero.title))+' shows '+busy+' sections and the bar holds '+D.card.ctl.bar.more+': the rest go under More.</div>':"");
    if(br)br.insertAdjacentHTML("afterend",html);else s2i.insertAdjacentHTML("beforeend",html)}
  /* ----- Motion: the wall's level ----- */
  /* ----- Card Controls ----- */
  dropRow(d,"s5top","Settings button");
  addRows(d,"s5top",'<div class="note">The settings button is always shown: it holds the visitor\'s language, light / dark, motion and text size.</div>');
  setRow(d,"s5bar","Indicator",row("Indicator",pseg("D.card.ctl.bar.indicator",["raised","pill","underline","none"],["Raised","Pill","Underline","None"]),"How the chosen section is marked. None: only the bolder icon and word mark it."));
  addRows(d,"s5bar",row("Shape",pseg("D.card.ctl.bar.shape",["floating","full"],["Floating","Full width"]),"Floating: rounded and inset from the sides. Full width: edge to edge, square corners.")+
    row("Fill",pseg("D.card.ctl.bar.fill",["solid","glass","clear"],["Solid","Glass","Clear"]),"Only Solid has a shadow. Over the hero, Glass and Clear turn white on dark glass; Clear is solid after the hero.")+
    row("Chosen icon",pseg("D.card.ctl.bar.chosenIcon",["filled","plain"],["Filled","Plain"]),"Filled: in a disc of the chosen colour. Plain: the icon alone in that colour. The chosen item is always bold (a fixed rule: never colour alone).")+
    row("Chosen colour",pseg("D.card.ctl.bar.chosenColour",["section","accent","ink"],["Section colour","Accent","Ink"]),"The colour of the chosen item's disc, pill or underline."),"Hide while scrolling");
  setRow(d,"s5bar","Labels",row("Labels",pseg("D.card.ctl.bar.labels",["both","icon","text","chosen"],["Icon and text","Icon","Text","Text on the chosen"]),"An icon alone is still named for screen readers."));
  addRows(d,"s5bar",row("Shown from",pslider("D.card.ctl.bar.minBlocks",2,30,1),"A card with fewer blocks shows no bar and simply scrolls (Tabs and Pages too). The bar also needs two sections.")+
    row("Shown at",pseg("D.card.ctl.bar.showAt",["both","full"],["Half and Full","Full only"]),"Full only keeps Half's room for the content; with Position = Top.")+
    row("Shown from the start",pseg("D.card.ctl.bar.showFrom",["always","hero"],["Always","After the hero"]),"After the hero: the bar comes once the hero's picture scrolls away.")+
    row("Items before More",pseg("D.card.ctl.bar.more",["4","5","6"],["4","5","6"]),"With more sections, the last item is More; it opens the Contents sheet."),"Hide while scrolling");
  setRow(d,"s5bar","After a tap, the card is at",row("After a tap, the card is at",pseg("D.card.ctl.jump.opens",["full","stay"],["Full","Where it is"]),"The bar never shows at Peek, so a tap either raises the card to Full or leaves it where it is."));
  var cs=d.querySelector('[data-fo="s5contents"]');if(cs){var b3=cs.querySelector(".badge");if(b3)b3.remove();if(!innerOf(d,"s5contents"))cs.insertAdjacentHTML("beforeend",'<div class="inner"></div>');
    addRows(d,"s5contents",row("Shown",pseg("D.card.ctl.contents.on",["true","false"],["On","Off"]),"Opened from the bar's More, or from a Contents block. Section rows with their counts are fixed.")+
      row("Rows",pseg("D.card.ctl.contents.rows",["sections","every"],["Sections first","Every block"]),"Sections first: the sections, each opening to its blocks. Every block: one flat list.",true)+
      row("Read ticks",pseg("D.card.ctl.contents.ticks",["true","false"],["Shown","Hidden"]),"A tick beside what this visitor has read, kept on the device.",true)+
      row("Filter chips",pseg("D.card.ctl.contents.chips",["true","false"],["Shown","Hidden"]),"Up to 2 / 5 min, No headphones, No camera, No network, and Clear.",true)+
      '<div class="btnrow"><button class="ubtn sm" type="button" data-contents-try="1">Open it on the phone</button></div>')}
  var pgr=d.querySelector('[data-fo="s5pager"]');if(pgr){var b4=pgr.querySelector(".badge");if(b4)b4.remove();if(!innerOf(d,"s5pager"))pgr.insertAdjacentHTML("beforeend",'<div class="inner"></div>');
    addRows(d,"s5pager",'<div class="note">No options. Under Pages it is always there ("2 of 6" between chevrons, and the next page\'s edge with its icon and name): the way between pages without a swipe (WCAG 2.5.7). Under Tabs it shows while the bar is off. Set Card › Look › Layout to Pages to see it.</div>')}
  addRows(d,"s5expand",edRefRow("Open one at a time","D.card.cardCfg.openOne","4.1","s1b"));
  addRows(d,"s5pagechrome",row("Page chips",pseg("D.card.ctl.pageChips",["true","false"],["Shown","Hidden"]),"Under the page's top bar: one icon chip per block of the section; a swipe goes to the next one.")+
    row("Section dot",pseg("D.card.ctl.pageChipDot",["hide","show"],["Hide","Show"]),"The section's dot on each page chip. Every chip on a page belongs to the same section, so the dot tells nothing there: Hide (the default), and the ✓ alone marks the chosen one. Chips that mix sections (search, filters) always keep their dot (call 25 G13)."));
  addRows(d,"s5sticky",row("Slides away while reading",pseg("D.card.ctl.stickySlide",["true","false"],["On","Off"]),"It slides away while the visitor reads down, and comes back on a move up or at the top or the end."));
  addRows(d,"s5term",row("Opens as",pseg("D.card.ctl.term.opens",["popup","under"],["Popup by the word","Under the paragraph"]),"Where a tap on an underlined word shows its definition; a second tap closes it.")+
    prow("Underline a term",pseg("D.card.ctl.term.underline",["first","every"],["The first time on the card","Every time"]),"Repeated underlines clutter the body text."));
  setRow(d,"s5loc","Style",row("Style",pseg("D.card.ctl.locate.style",["pin","pin_label","glass"],["Floating Pin","Pin + Label","Glass + Ping"]),"Pin + Label: the pin with \"Find it on the wall\" while there is room. Glass + Ping: the pin in a glass disc that pings."));
  addRows(d,"s5loc",'<div class="note">Hidden without the camera. It does not depend on the Navigation Bar.</div>');
  /* each card part's foldout says which component draws it (App › Design system › Components) and what its use sets; a value another
     node owns is a reference row to it, never a second switch (EDITOR_INDEX §1.4) */
  addRows(d,"s5pagechrome",'<div class="note">A block may set its own page chrome (Blocks › its block › Page chrome: Override).</div>');
  addRows(d,"s5opener",edRefRow("Start","D.card.secCfg.start","4.2","s2start")+edRefRow("Motion","D.card.secCfg.motion","4.2","s2start")+edRefRow("Colour","D.card.secCfg.colour","4.2","s2tint")+edRefRow("Its eyebrow: the section's name",null,"4.2","s2cfg"));
  addRows(d,"s5frame",edRefRow("Look","D.card.secCfg.look","4.2","s2cfg")+edRefRow("Glass light","D.card.secCfg.glass","4.2","s2cfg")+edRefRow("Rim light","D.card.secCfg.rim","4.2","s2cfg")+
    '<div class="note">Each block\'s own frame (Normal, Featured, Quiet) is set on the block (Blocks › its block, and Places › its POI › Card), under the Cards look.</div>');
  CARD_PART_COMPS.forEach(function(x){if(innerOf(d,x[0]))addRows(d,x[0],compUseRows(x[1]))});
  /* new components: the viewers and the placed model chip */
  var s5=innerOf(d,"s5");if(s5){var anchor=s5.querySelector(':scope > [data-fo="s5term"]');
    var nv=comp("s5viewer","the full-screen picture: swipe, pinch, double tap",row("Counter",pseg("D.card.ctl.viewer.counter",["chips","count","none"],["Chips","3 of 12","None"]),"How the viewer shows which picture this is. Double tap zooms 2x; a pinch 1-4x; one finger pans when zoomed."))+
      comp("s5player","the video page and the full-screen player",row("Captions",pseg("D.card.ctl.player.captions",["true","false"],["On at start","Off at start"]),"A block may override. Captions help in noisy rooms and with the sound off."))+
      comp("s5chip","above the card while a model placed in the room stands",'<div class="note">No options: it shows at every stop while a model stands, and its Remove is the only way to take the model away.</div>');
    if(anchor)anchor.insertAdjacentHTML("beforebegin",nv);else s5.insertAdjacentHTML("beforeend",nv);
    ["s5viewer","s5player","s5chip"].forEach(function(o){var f=innerOf(d,o);if(f)f.insertAdjacentHTML("beforeend",ownbar(o)+ownPanels(o))})}
  return d.innerHTML});

/* the card's parts and the components that draw them (components/): their foldouts in 4.1, 4.2 and 4.6 */
var CARD_PART_COMPS=[["s1a","sheet"],["s1peek","chip"],["s2start","sectionOpener"],["s2next","nextUp"],["s5top","topBar"],["s5bar","navBar"],["s5contents","sheet"],["s5pager","iconButton"],["s5openrow","openRow"],
  ["s5expand","openRow"],["s5back","iconButton"],["s5crumb","topBar"],["s5pagechrome","chipRow"],["s5prevnext","pageFoot"],["s5opener","sectionOpener"],["s5frame","blockFrame"],["s5loc","locatePin"],["s5sticky","button"]];
/* ----- parts drawn alone (editor/plan.js's edPart): the card's sound policy (App › 1.5 Policy) and the visitor's Settings panel (App ›
   1.3 Screens › Settings and You); their data stays D.card.cardCfg until P4's D.app.policy (STATE_MAP) ----- */
edPart("s1c",function(){return comp("s1c","what plays at once: another sound, earbuds, the locked screen",
  row("When another sound starts",pseg("D.card.cardCfg.audioOverlap",["fade","duck","queue"],["Fade out and switch","Lower the other","Queue the new one"]),"What the playing sound does when the visitor starts another (an audio or a video). Fade out and switch: it fades in 0.5 s and waits on its play button. Lower the other: it goes on quietly under the new one. Queue: a new audio waits for the playing one (a video still fades the audio out). Never two voices at full volume.")+
  prow("When earbuds disconnect",pseg("D.card.cardCfg.earbuds",["pause","speaker"],["Pause","Keep playing on the speaker"]),"Pause is the phones' own convention: a narration never bursts from the speaker in a quiet room.")+
  prow("With the screen locked",pseg("D.card.cardCfg.lockScreen",["pause","play"],["Pause","Keep playing"]),"Keep playing lets a walking visitor listen with the phone in a pocket."))});
edPart("s5settings",function(){return comp("s5settings","opened by the Top Bar's settings button: language and light / dark",'<div class="note">The panel offers, in this order: Language (only with 2+ languages, by their own names), Appearance (Light / Dark / Follow the phone), Motion (Follow the phone / Reduced), Text size (Default / Large / Larger) and Haptics and sounds (On / Off). A visitor\'s reading needs are never the wall\'s to switch off. Tap the settings mark on the phone to try it.</div>'+ownbar("s5settings")+ownPanels("s5settings"))});
/* ----- writes that need more than the state ----- */
/* the card's mode and motion level, undone or redone: shown as their Editor change showed them (the dark and still phone, P as resolved) */
on("setOpt.answer",function(key,v){
  if(key==="@D.card.ctl.bar.more"){D.card.ctl.bar.more=+v;renderAll(true);show("card");return true}});
var SECTIONS0=JSON.stringify(D.card.sections);

/* ----- the phone: stops, accent, roundness, strips ----- */
on("stopTop.answer",function(st){var H=devH();if(st==="closed")return;if(devLand())return 0;if(st==="peek")return H-64;if(st==="full")return D.card.cardCfg.fullHeight==="strip"?42:0});
/* sections on the card: the merged starts, the dividers between sections, Next Up, the order with Sources last */
function startOf(sec){return sec.start==="inherit"?D.card.secCfg.start:sec.start}
function ownStrip(){return '<div class="ownstrip" style="height:24px;background:repeating-linear-gradient(90deg,var(--fam) 0 12px,color-mix(in srgb,var(--fam) 35%,transparent) 12px 24px)"></div>'}
on("cardScreen.before",function(){ui._gseen={}});
on("cardScreen.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  h=null;
  var secs=d.querySelectorAll(".gsec[data-ref]"),runs=cardRuns(),total=D.poi.card.length,pages=D.card.cardCfg.layout==="pages";
  secs.forEach(function(x,i){var sid=x.dataset.ref.slice(4),sec=secById(sid);if(!sec)return;var st=startOf(sec);
    /* the rim: on the first block under Cards (one rim, never two: D5), the block frame's rim */
    if(D.card.secCfg.look==="cards"&&D.card.secCfg.rim&&i===0){var b0=x.querySelector(".bprev");if(b0)b0.classList.add("ts-frame","ts-frame--rim")}
    if(i>0&&D.card.secCfg.look==="open"&&D.card.secCfg.divSec!=="none"&&(st==="fade"||st==="plain")){var f=effectById(D.card.secCfg.divSec),dv=document.createElement("div");dv.className="secdiv";dv.innerHTML=D.card.secCfg.divSec==="own"?ownStrip():f?(f.grp==="edge"?edgeSvg(f):lineSvg(f)):"";x.parentNode.insertBefore(dv,x)}
    if(D.card.secCfg.nextUp&&D.card.cardCfg.layout!=="accordion"){var ri=-1;runs.forEach(function(r,k){if(r.sec.id===sid&&ri<0)ri=k});var nx=runs[ri+1],nb=nx&&nx.blocks[0];
      /* Next up (Sections › Next Up): its component (components/card.js); its button's hook data-act="nextsec:<id>" */
      x.insertAdjacentHTML("beforeend",nb?compHtml("nextUp",{eyebrow:TXT("nav_next_up"),title:L(nx.sec.name)+" · "+nb.kind,line:pages?"":fmt(TXT("nav_next_up_position"),D.poi.card.indexOf(nb)+1,total),button:{label:TXT("nav_next_button")+" ›",act:"nextsec:"+nx.sec.id}}):compHtml("nextUp",{end:TXT("nav_next_up_done")}))}});
  var lp=d.querySelector(".card-pager");if(lp){var ids=runs.map(function(r){return r.sec.id}),k=ids.indexOf(ui.activeSec);if(k<0)k=0;var nxs=secById(ids[(k+1)%ids.length]);
    lp.outerHTML=cardPager(ids[(k-1+ids.length)%ids.length],ids[(k+1)%ids.length],'<b>'+esc(L(secById(ids[k]).name))+'</b> '+esc(fmt(TXT("nav_pager_position"),k+1,ids.length)));
    var lp2=d.querySelector(".card-pager");lp2.insertAdjacentHTML("afterend",'<div class="card-pgedge">'+compHtml("chip",{kind:"suggestion",label:L(nxs.name)+" ›",dot:"--ts-"+SEC_TOKEN_OF(nxs.colour),attrs:' data-pagesec="'+nxs.id+'"'})+'</div>')}
  if(D.card.cardCfg.layout==="tabs"&&!D.card.ctl.bar.on){var tb=d.querySelector(".card-tabs");if(tb){var ids2=runs.map(function(r){return r.sec.id}),k2=Math.max(0,ids2.indexOf(ui.activeSec)),cs=secById(ids2[k2]);
    tb.insertAdjacentHTML("afterend",cardPager(ids2[(k2-1+ids2.length)%ids2.length],ids2[(k2+1)%ids2.length],'<b>'+esc(L(cs.name))+'</b> '+esc(fmt(TXT("nav_pager_position"),k2+1,ids2.length))))}}
  if(D.card.cardCfg.openOne&&D.card.cardCfg.layout==="accordion")d.querySelectorAll(".card-acc").forEach(function(a){a.dataset.one="1"});
  return d.innerHTML});
on("renderPhone.before",function(keep){ph.classList.toggle("strips-whole",D.card.cardCfg.strips==="whole");
});
on("renderPhone.after",function(keep){var inCard=ui.view==="card",nb=document.getElementById("navbar"),c=D.card.ctl.bar;
  if(nb&&inCard){nb.innerHTML=navbar();var vis=D.card.sections.filter(shownOnBar);
    if(D.poi.card.length<c.minBlocks||vis.length<2||(c.showAt==="full"&&c.pos==="top"&&ui.stop!=="full")||(c.showFrom==="hero"&&scr.scrollTop<200))nb.style.display="none";
    nb.className=navBarCls()+(nb.classList.contains("hintring")?" hintring":"")}
  /* Settings keeps its scroll across a redraw (a tap on one of its choices redraws the phone: the sheet stays where the visitor is) */
  var vs=ph.querySelector(".vset"),vsTop=vs?vs.scrollTop:0;
  [".vset",".card-contents",".ts-sheet__head--peek"].forEach(function(k){var o=ph.querySelector(k);if(o)o.remove()});
  if(inCard&&ui.stop==="peek")ph.insertAdjacentHTML("beforeend",compHtml("sheet",{part:"head",peek:true,title:L(D.poi.hero.title),line:L(UI.where)}));
  if(inCard&&overlayOn("settings")){ph.insertAdjacentHTML("beforeend",settingsPanel());var nv=ph.querySelector(".vset");if(nv&&vsTop)nv.scrollTop=vsTop}
  if(inCard&&overlayOn("contents")&&D.card.ctl.contents.on){ph.insertAdjacentHTML("beforeend",contentsSheet())}});
scr.addEventListener("scroll",function(){if(ui.view!=="card")return;var nb=document.getElementById("navbar"),c=D.card.ctl.bar;if(nb&&c.on&&c.showFrom==="hero"&&ui.stop!=="peek"&&ui.stop!=="closed")nb.style.display=scr.scrollTop<200?"none":"";
  var st=ph.querySelector(".card-sticky");if(st&&D.card.ctl.stickySlide){var y=scr.scrollTop,dir=y>(ui._lastY||0);st.classList.toggle("away",dir&&y>40&&y<scr.scrollHeight-scr.clientHeight-20);ui._lastY=y}},{passive:true});
ph.addEventListener("click",function(e){var t=e.target;
  var ch=t.closest('[data-act="cardsettings"]');if(ch&&ui.view==="card"){e.stopPropagation();setOverlay("settings",!overlayOn("settings"));renderPhone(true);return}
  if(t.closest("[data-vset-close]")){e.stopPropagation();setOverlay("settings",false);renderPhone(true);return}
  var vo=t.closest("[data-vis]");if(vo){e.stopPropagation();var p=vo.dataset.vis.split("|");if(p[0]==="lang"){setProfile("lang",p[1]);renderAll(true);return}if(p[0]==="feedback")P.vis.feedback=p[1]==="true";emit("profileChanged",p[0]);renderAll(true);return}
  /* a profile choice in Settings: the same P.profile field as the profile bar (setProfile, core/profile.js) */
  var pf=t.closest("[data-prof]");if(pf){e.stopPropagation();if(pf.disabled)return;var q=pf.dataset.prof.split("|");setProfile(q[0],q[1]);renderAll(true);return}
  if(t.closest("[data-navmore]")){e.stopPropagation();setOverlay("contents",true);renderPhone(true);return}
  if(t.closest("[data-csheet-close]")){e.stopPropagation();setOverlay("contents",false);renderPhone(true);return}
  var cr=t.closest(".card-contents [data-csec]");if(cr){e.stopPropagation();setOverlay("contents",false);renderPhone(true);return}
  var nx=t.closest('[data-act^="nextsec:"]');if(nx){e.stopPropagation();var nid=nx.dataset.act.slice(8),el=scr.querySelector('[data-ref="sec:'+nid+'"]');ui.activeSec=nid;if(el)scr.scrollTo({top:el.offsetTop-60,behavior:scrollBehavior()});feedback("jump");return}
  var acc=t.closest('.card-acc[data-one="1"]');if(acc){var id=acc.dataset.accsec;Object.keys(ui.openSecs).forEach(function(k){if(k!==id)ui.openSecs[k]=false})}},true);
/* the glossary: the first time only, and under the paragraph */
on("gloss.html",function(h){if(D.card.ctl.term.underline!=="first")return h;ui._gseen=ui._gseen||{};
  return h.replace(/<span class="gterm" tabindex="0" data-gterm="([^"]*)" data-gdef="[^"]*">([\s\S]*?)<\/span>/g,function(m,id,w){if(ui._gseen[id])return w;ui._gseen[id]=1;return m})});
on("storyScreen.before",function(){ui._gseen={}});
ph.addEventListener("click",function(e){var g=e.target.closest(".gterm");if(!g||D.card.ctl.term.opens!=="under")return;setTimeout(function(){var p=ph.querySelector(".gpop");if(!p)return;var par=g.closest("p,.el-par,.el-lede")||g.parentNode;p.classList.add("under","ts-panel--nested");par.insertAdjacentElement("afterend",p)},0)});
on("modelSig.before",function(cx){var keep=ui.view;viewAs("card");var x=(sigWant(/langs|vis/)?settingsPanel():"")+(sigWant(/D\.card\.ctl\.contents|mins/)?contentsSheet():"");viewAs(keep);cx.panels=x});
on("modelSig.sig",function(s,cx){return s+cx.panels+JSON.stringify({navbar:navBarCls(),full:stopTop("full"),peek:stopTop("peek"),theme:themeClasses(),strips:D.card.cardCfg.strips,
    bar:[D.card.ctl.bar.shape,D.card.ctl.bar.fill,D.card.ctl.bar.minBlocks<=D.poi.card.length,D.card.ctl.bar.showAt,D.card.ctl.bar.showFrom,D.card.ctl.bar.pos]})});
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.card\\.cardCfg\\.(backBtn|openOne|earbuds|lockScreen|resume|audioOverlap)|D\\.card\\.ctl\\.(stickySlide|term\\.opens)|"));
delete D.card.cardCfg.peekNext;
/* ----- the demos of the rows made (or remade) here: the card at the stop and the part each row changes, ringed ----- */
function secSel(id){return'[data-ref="sec:'+id+'"]'}
var CTL_DEMOS={
  "D.card.cardCfg.openAt":{stop:function(){return D.card.cardCfg.openAt},wait:0,ring:"#grab|.hero"},
  "D.card.cardCfg.halfMax":{stop:"half",wait:0,ring:"#grab|.hero"},
  "D.card.cardCfg.fullHeight":{stop:"full",wait:0,ring:".scr > .ts-topbar|.hero"},
  "D.card.cardCfg.tapOutside":{stop:"half",wait:0,act:function(){var c=ph.querySelector("#camera");if(c)c.dispatchEvent(new MouseEvent("click",{bubbles:true}))},ringAfter:300,ring:function(){return ui.stop==="closed"?"#wall":".hero"}},
  "D.card.cardCfg.openOne":{block:"Practical Info",wait:0,act:function(){var e=phFind(blockAt("Practical Info").sel),x=e&&e.querySelector("[data-expand]");if(x)x.click()}},
  "D.card.cardCfg.topBand":{stop:"full",past:true,wait:0,ring:"#topband .ts-topbar"},
  "D.card.cardCfg.strips":{block:"Gallery",wait:0},
  "D.card.secCfg.glass":{stop:"full",wait:0,scroll:".gsec",ring:".gsec"},"D.card.secCfg.rim":{stop:"full",wait:0,scroll:".gsec",ring:".ts-frame--rim|.gsec"},
  "D.card.secCfg.order":{stop:"full",wait:0,scroll:".gsec",ring:".gsec"},
  "D.card.secCfg.start":{stop:"full",wait:0,scroll:secSel("stories"),ring:secSel("stories")+" .ts-opener__strip|"+secSel("stories")},
  "D.card.secCfg.motion":{stop:"full",wait:0,scroll:secSel("stories"),ring:secSel("stories")+" .ts-opener__strip|"+secSel("stories")},
  "D.card.secCfg.divSec":{stop:"full",wait:0,scroll:".secdiv|"+secSel("stories"),ring:".secdiv|"+secSel("stories")},
  "D.card.secCfg.divider":{stop:"full",wait:0,scroll:secSel("about"),ring:secSel("about")+" .el-div|"+secSel("about")},
  "D.card.secCfg.colour":{stop:"full",wait:0,scroll:secSel("stories"),ring:secSel("stories")},"D.card.secCfg.intensity":{stop:"full",wait:0,scroll:secSel("stories"),ring:secSel("stories")},
  "D.card.secCfg.nextUp":{stop:"full",wait:0,scroll:".ts-nextup|"+secSel("about"),ring:".ts-nextup|"+secSel("about")},
  "D.card.ctl.bar.minBlocks":{stop:"full",past:true,wait:0,ring:barRing},"D.card.ctl.bar.showAt":{stop:"half",past:true,wait:0,ring:barRing},
  "D.card.ctl.bar.showFrom":{stop:"full",wait:0,ring:function(){return barRing()==="#navbar"?"#navbar":".hero"}},
  "D.card.ctl.bar.more":{stop:"full",past:true,wait:0,ring:"#navbar [data-navmore]|#navbar"},
  "D.card.ctl.jump.opens":{stop:"half",past:true,wait:0,act:function(){var b=ph.querySelector('#navbar [data-navsec="media"]');if(b)b.click()},ringAfter:700,ring:secSel("media")},
  "D.card.ctl.pageChips":{view:"story",wait:0,ring:".card-pagechips|.scr > .ts-topbar"},
  "D.card.ctl.pageChipDot":{view:"story",wait:0,ring:".card-pagechips"},
  "D.card.ctl.stickySlide":{stop:"half",wait:0,act:function(){scr.scrollTop=420},ringAfter:300,ring:".card-sticky|#navbar"},
  "D.card.ctl.term.opens":{view:"story",wait:0,scroll:".gterm",act:function(){var g=scr.querySelector(".gterm");if(g)g.click()},ringAfter:200,ring:".gpop|.gterm"},
  "D.card.ctl.term.underline":{view:"story",wait:0,scroll:".gterm",ring:".gterm"},
  "D.card.ctl.locate.style":{stop:"half",wait:0,ring:".ts-locate|.hero"},
  "D.card.ctl.viewer.counter":{view:"viewer",wait:0,ring:".vchips|.vtop span|.vtop"},
  "D.card.ctl.player.captions":{page:"Video",wait:0,ring:".vcap|.vplayer"}};
["indicator","labels","shape","fill","chosenIcon","chosenColour"].forEach(function(k){CTL_DEMOS["D.card.ctl.bar."+k]={stop:"full",past:true,wait:0,ring:barRing}});
["on","rows","ticks","chips"].forEach(function(k){CTL_DEMOS["D.card.ctl.contents."+k]={stop:"full",past:true,wait:0,act:function(){setOverlay("contents",true);renderPhone(true)},ringAfter:60,ring:{on:".card-contents|#navbar",rows:".card-contents",ticks:".card-contents .ts-row__tick|.card-contents",chips:".card-contents .ts-chiprow|.card-contents"}[k]}});
rowDemos(CTL_DEMOS);
/* each section's own Start and Shown: that section on the card (Hidden: the bar it left) */
rowDemos(function(key){var m=/^D\.card\.sections\.(\d+)\.(start|shown)$/.exec(key),sec=m&&D.card.sections[+m[1]];if(!sec)return;var s=secSel(sec.id);
  return{stop:"full",wait:0,scroll:s+"|.gsec",ring:m[2]==="start"?s+" .ts-opener__strip|"+s:function(){return ph.querySelector(s)?s:barRing()}}});
