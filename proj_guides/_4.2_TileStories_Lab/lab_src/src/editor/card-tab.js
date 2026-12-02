/* The Detail Card tab (edCard, its point edCard.html), the @path options and the steps bar. */
/* the Detail Card's document (edCardDoc): every section its modules make or fill through edCard.html, the guide's too; the tree
   (editor/tree.js) places its parts on the Detail Card's nodes, and the guide's on the Guide's */
/* edCardDoc("guide"): the guide's part only (the Guide tab's draw): the card's own sections are not drawn, so each joiner works on the
   guide's foldouts alone (guidance round 14: the Guide tab's draw went from about 1.3 s to a fraction of it) */
/* edCardDoc("library"): the element looks only (Blocks › Elements), for the Library's Media looks (5.2), without the card's other sections
   nor the guide's (each joiner gets the part and works on what is there) */
function edCardDoc(part){var h="";if(part==="guide")return pipe("edCard.html",h,part);
  if(part==="library")return pipe("edCard.html",fo("s3","Blocks",null,fo("s3e","Elements",null,extractInner(edCardV3(),"elements"),2),1),part);
  /* 0. Test */
  h+=fo("s0","Test",["test","TEST"],
    row("Show the demo card",pseg("LAB.test.on",["true","false"],["On","Off"]),"Adds the Block Components demo block at the top of the chosen marker's first section, in Scene and Play only.")+
    row("On marker",sel("test.poi",POIS,LAB.test.poi),"The reference card: the Ribeira Palace.",true)+row("Follow my edits",seg("focusOn",["true","false"],["On","Off"],String(LAB.focusOn)),"The demo jumps to the part you edit and dims the rest.",true)+
    '<div class="note">On the phone: the floating Preview bar (focus, the devices, the camera, the phone\'s language). The visitor\'s language, look, mode and text: the profile bar above the tabs.</div>',1);
  /* 1. Card */
  var c1=fo("s1a","Sheet",null,row("Enable Detail Card",pseg("D.card.cardCfg.enabled",["true","false"],["On","Off"]),"Off: tapping a marker shows only its label.")+
     row("Opens at",pseg("D.card.cardCfg.openAt",["peek","half","full"],["Peek","Half","Full"]),"The stop the card opens at.")+row("Half height max",pslider("D.card.cardCfg.halfMax",0.4,0.8,0.01),"The Half stop's share of the screen.")+
     row("Peek next card",pseg("D.card.cardCfg.peekNext",["true","false"],["On","Off"]),"At Peek, a chip names the next point in the wall's order (Places › POIs); a tap opens its card at Half. (Unity's Peek Next Card, the strips' slice of the next item, is Card layout › Swipe strips.)")+row("Tap outside closes",pseg("D.card.cardCfg.tapOutside",["true","false"],["On","Off"]),""),2)+
   fo("s1b","Card layout and top band",null,
     row("Layout",pseg("D.card.cardCfg.layout",["scroll","tabs","pages","accordion"],["One scroll","Tabs","Pages","Accordion"]),"How the sections are laid out: one long scroll (default) or one section at a time.")+
     row("Top band",pseg("D.card.cardCfg.topBand",["fade","glass","clear"],["Fade","Glass","Clear"]),"The band behind the title after the hero."),2)+
   comp("s1mini","keeps the audio playing on the wall after the card closes",row("Shown",pseg("D.card.cardCfg.keepAudio",["true","false"],["On","Off"]),""));
  h+=fo("s1","Card",["ext","WAS CARD CONTAINER"],c1,1);
  /* 2. Sections */
  var cfg=row("Look",pseg("D.card.secCfg.look",["open","cards"],["Open","Cards"]),"Open: sections flow on one ground. Cards: each section on its own sheet.")+
   row("Start",pseg("D.card.secCfg.start",["tiles","wave","arches","skyline","plain"],["Tiles","Wave","Arches","Skyline","Plain"]),"What marks a section's start (Card effects › Edges).")+
   row("Divider",pseg("D.card.secCfg.divider",["none","l_hair","l_tile"],["None","Hairline","Tile Ornament"]),"Between blocks inside a section.")+
   row("Colour",pseg("D.card.secCfg.colour",["section","accent","neutral"],["Section colour","Accent","Neutral"]),"The tint at a section's top.")+
   row("Intensity",pslider("D.card.secCfg.intensity",0,0.2,0.01),"How strong the tint is (capped so text stays 7:1).")+row("Tint depth (pt)",pslider("D.card.secCfg.tint",40,340,5),"How far down the tint fades.")+
   row("Block order",pseg("D.card.secCfg.order",["sections","placed"],["By section","As placed"]),"By section: blocks gather in their section's order. As placed: the marker's own order.");
  var sx=fo("s2cfg","Sections config <span class=\"sub\">· for every section</span>",null,cfg,2);
  D.card.sections.forEach(function(sec,i){var col=colVar(sec.colour);
    var body=row("Name",kWords(sec.name,function(lg){return'data-path="D.card.sections.'+i+'.name.'+lg+'"'}),"The word on the Navigation Bar and the section's eyebrow.")+
     row("Icon",'<div class="assets">'+SECTION_ICONS.map(function(k){return'<button type="button" data-secicon="'+sec.id+'|'+k+'" aria-pressed="'+(sec.icon===k)+'" style="background:#2E2E2E;color:#EEE;display:grid;place-items:center;width:34px;height:30px">'+sicon(k,16)+'</button>'}).join("")+'</div>',"Its icon on the bar.")+
     row("Colour",'<div class="assets">'+SCOLOURS.map(function(c){return'<button type="button" class="cv '+themeClasses()+'" data-seccol="'+sec.id+'|'+c[0]+'" aria-pressed="'+(sec.colour===c[0])+'" title="'+c[1]+'" style="background:'+colVar(c[0])+';width:30px;height:26px"></button>'}).join("")+'</div>',"A theme colour: the bar icon, the eyebrow, the tint, the family colour of its elements.")+
     row("Start",seg("@D.card.sections."+i+".start",["inherit","tiles","wave","arches","plain"],["As configured","Tiles","Wave","Arches","Plain"],pv("D.card.sections."+i+".start")),"Override the Sections config for this section only.")+
     kTagsRow(sec,"s:"+sec.id)+
     row("On the bar",seg("@D.card.sections."+i+".onBar",["true","false"],["On the card and the bar","On the card only"],String(sec.onBar!==false)),"On the card only: its blocks stay on the card, with no bar item. Who sees the section (its visit lengths and audiences; Never: off every card) is its Shown, above.")+
     /* its blocks (call 75 d, edit in place): a link to each block's own foldout on 4.3, where its Section row moves it */
     '<div class="sub2">Its blocks <span class="sub">· '+sec.kinds.length+', each set in its own foldout (4.3 Blocks › the block › Section)</span></div><div class="filters">'+sec.kinds.map(function(k){return'<button class="chip" type="button" data-gonode="4.3|bd:'+esc(k)+'">'+esc(blockKindName(k))+' &#8250;</button>'}).join("")+'</div>'+
     '<div class="btnrow"><button class="del" type="button" data-secmove="'+i+'" data-dir="-1">Move earlier</button><button class="del" type="button" data-secmove="'+i+'" data-dir="1">Move later</button><button class="del" type="button" data-secdel="'+i+'" '+(sec.kinds.length?"disabled title=\"Move its blocks first\"":"")+'>Delete</button></div>';
    var sh=fo("sec:"+sec.id,'<span style="display:inline-grid;place-items:center;width:22px;height:22px;border-radius:50%;background:'+col+';color:#fff" class="cv '+themeClasses()+'">'+sicon(sec.icon,14)+'</span>'+esc(wordIn(sec.name,"en"))+' <span class="sub">· '+sec.kinds.length+' block kinds'+(sec.onBar===false?" · on the card only":"")+'</span>'+kTagMarks(sec),null,body,2,ui.sel.layer==="section"&&ui.sel.section===sec.id);
    /* its tags (merge P3.5b7): the chip on its header, the foldout dimmed with its reason when the scope bar leaves it out */
    sx+=kTagWhy(sec)?kTagDimFo(sh):sh});
  sx+='<div class="btnrow"><button class="ubtn sm" type="button" data-secadd="1">+ Add section</button></div>';
  h+=fo("s2","Sections",["ext","ONE PLACE FOR GROUPS"],sx,1);
  /* 3. Blocks */
  var bc="";var elv=edCardV3();
  bc+=fo("s3e","Elements <span class=\"sub\">· the smallest parts, with named styles</span>",["new","NEW"],extractInner(elv,"elements"),2);
  bc+=fo("s3p","Block layouts <span class=\"sub\">· elements composed, linked</span>",["new","NEW"],extractInner(elv,"patterns"),2);
  var bl='<div class="note">A block = a part with behaviour, data or an owner. Its defaults: the section it lives in, its preview on the card, and its full page. A marker places it and may override.</div><div class="bgrid">';
  BLOCK_KINDS.forEach(function(r){if(!matchQ(r.name))return;bl+='<button class="sc bcard" type="button" data-blockdef="'+esc(r.key)+'" aria-pressed="'+(ui.sel.blockDef===r.key)+'">'+libThumb(r.key)+'<span class="nm">'+esc(r.name)+(r.isNew?' '+badge("new","NEW"):'')+'</span><span class="from">'+esc(L(secById(secOfKind(r.key)).name))+' · '+esc(r.from)+'</span></button>'});bl+='</div>';
  var bd=D.card.blockDefs[ui.sel.blockDef];if(bd){var k=ui.sel.blockDef,q="D.card.blockDefs."+k+".";
    var prev=row("Entrance",sel("@"+q+"enter",motionOpts("entrance",true),bd.enter),"How its preview comes into view.")+row("Tap",seg("@"+q+"tap",["page","expand","nothing"],["Open its page","Expand here","Nothing"],bd.tap),"What a tap on the preview does.")+
      (bd.tap==="page"?row("Open Row",seg("@"+q+"orow",["plain","nudge","shine"],["Plain","Nudge","Shine"],bd.orow),"The words inviting the tap, and their motion."):"");
    var page=bd.page?row("Page chrome",seg("@"+q+"chrome",["inherit","override"],["As in Navigation &amp; Controls","Override"],bd.chrome),"The top bar, breadcrumb and Previous / Next of its page.")+row("Starts with",'<span class="uses">'+(k==="story"?"Chapter Opener (block layout)":"its own layout")+'</span>',"A new page of this block starts with these rows (a template).")
      :'<div class="note">This block has no page: everything shows on the card.</div>';
    bl+=fo("bd:"+k,'<b>'+esc(blockKindName(k))+'</b> <span class="sub">· in '+esc(L(secById(secOfKind(k)).name))+'</span>',null,'<div class="sub2">Preview · on the card</div>'+prev+'<div class="sub2">Full page</div>'+page,9,true)}
  bc+=fo("s3b","Blocks <span class=\"sub\">· the Block Library: preview + full page defaults</span>",["ext","EXTENDED"],bl,2);
  h+=fo("s3","Blocks",["new","NEW"],bc,1);
  /* 4. Motion and card effects */
  var me=fo("s4m","Motion",["new","NEW"],extractInner(elv,"motion"),2)+fo("s4i","Interaction",["new","NEW"],extractInner(elv,"interaction"),2)+fo("s4f","Card effects",["ext","EXTENDED"],extractInner(elv,"effects"),2);
  h+=fo("s4","Motion and card effects",["new","NEW"],me,1);
  /* 5. Navigation & Controls */
  var b=D.card.ctl.bar,nc=fo("s5bar","Navigation Bar",null,row("Enabled",pseg("D.card.ctl.bar.on",["true","false"],["On","Off"]),"The bar of sections.")+row("Position",pseg("D.card.ctl.bar.pos",["bottom","top"],["Bottom","Top"]),"")+
     row("Indicator",pseg("D.card.ctl.bar.indicator",["raised","pill","underline"],["Raised","Pill","Underline"]),"How the chosen section is marked.")+(b.indicator==="raised"?row("Raised depth",pslider("D.card.ctl.bar.depth",-1,1,0.1),"+1 a bell, 0 flat, below 0 a cradle.",true):"")+
     row("Icon colour",pseg("D.card.ctl.bar.iconColour",["section","accent","neutral"],["Section colour","Accent","Neutral"]),"")+row("Labels",pseg("D.card.ctl.bar.labels",["both","icon","text"],["Icon and text","Icon only","Text only"]),"")+
     row("Hide while scrolling",pseg("D.card.ctl.bar.hide",["true","false"],["On","Off"]),"")+'<div class="note">Its items are the Sections (section 2): no second list of groups here.</div>',2)+
   fo("s5jump","Jumps",null,row("Jump motion",pseg("D.card.ctl.jump.motion",["smooth","instant"],["Smooth","Instant"]),"How the card travels to a section.")+row("A jump opens the card to",pseg("D.card.ctl.jump.opens",["half","full"],["Half","Full"]),""),2)+
   fo("s5top","Top Bar",null,row("Title on the bar",pseg("D.card.ctl.top.title",["true","false"],["Shown","Hidden"]),"The point's name beside the round buttons after the hero.")+row("Settings button",pseg("D.card.ctl.top.settings",["true","false"],["Shown","Hidden"]),"Language, theme, motion for the visitor."),2)+
   fo("s5page","Page Chrome",null,row("Breadcrumb",pseg("D.card.ctl.crumb",["pages","off"],["On pages","Off"]),"Point › section › page, on a block's page.")+row("Previous / Next",pseg("D.card.ctl.prevnext",["true","false"],["Shown","Hidden"]),"At a page's foot: the neighbouring pages.")+row("Open Row",pseg("D.card.ctl.openrow",["plain","nudge","shine"],["Plain","Nudge","Shine"]),"The default emphasis of the words that open a page."),2)+
   fo("s5loc","Locate Button",null,row("Shown",pseg("D.card.ctl.locate.on",["true","false"],["On","Off"]),"Lowers the card and shows the point on the wall.")+row("Style",pseg("D.card.ctl.locate.style",["pin","pin_label","glass"],["Floating Pin","Pin + Label","Glass + Ping"]),"")+
     row("Colour",pseg("D.card.ctl.locate.colour",["teal","green","cyan","accent"],["AR Teal","Fresh Green","Cyan","Accent"]),"")+row("Size",pslider("D.card.ctl.locate.size",0.6,2,0.05),"1 = the chosen section's disc.")+row("Float",pseg("D.card.ctl.locate.float",["true","false"],["On","Off"]),""),2)+
   fo("s5sticky","Sticky Action",null,row("Sticky action",pseg("D.card.ctl.sticky",["auto","shown","off"],["Automatic","Shown","Off"]),"Automatic: off while the Navigation Bar sits at the bottom."),2);
  h+=fo("s5","Card Controls",["ext","WAS NAVIGATION + CARD COMPONENTS + LOCATE"],nc,1);
  h+=jsonBox("config.json · card_settings",{card:D.card.cardCfg,sections_config:D.card.secCfg,sections:D.card.sections.map(function(s){return{key:s.id,name:s.name,icon:s.icon,colour:s.colour,tags:s.tags||{},on_bar:s.onBar!==false,start:s.start,blocks:s.kinds}}),controls:D.card.ctl,block_defaults:D.card.blockDefs});
  return pipe("edCard.html",h);}
/* reuse the Blocks bodies (motion, interaction, effects, elements, patterns) by rendering edCardV3 and lifting them out */
function extractInner(html,id){var d=document.createElement("div");d.innerHTML=html;var f=d.querySelector('[data-fo="'+id+'"] > .inner');return f?f.innerHTML:""}
/* a row on a path of D ("@D.x.y"): its value goes into the cell of the scope bar's options (call 35); typing and a slider's drag write
   that cell alone, and their change (the edit's end) fills the empty cells when "Filling an empty field" says For everyone */
on("setOpt.answer",function(key,v){if(key[0]==="@"){var path=key.slice(1);scopeSet(path,pval(v),{at:scopeBarAt()});
    if(path.indexOf("D.card.sections.")===0){var sid=D.card.sections[+path.split(".")[3]].id;ui.sel.layer="section";ui.sel.section=sid;renderAll(true);show("main","sec:"+sid);return true}
    if(path.indexOf("D.card.blockDefs.")===0){renderAll(true);var b=D.poi.card.filter(function(x){return x.kind===ui.sel.blockDef})[0];show("main",b?"b:"+b.id:null);return true}
    renderAll(true);show("main");return true}});
ed.addEventListener("change",function(e){var t=e.target,k=t.dataset.sel;if(!k)return;
  if(k[0]==="@"){e.stopImmediatePropagation();setOpt(k,t.value);return}},true);
ed.addEventListener("input",function(e){var t=e.target;if(t.dataset.path){e.stopImmediatePropagation();scopeSet(t.dataset.path,t.value,{at:scopeBarAt(),fill:false});renderPhone(true);refreshJsonV4();return}
  if(t.dataset.num&&t.dataset.num[0]==="@"){e.stopImmediatePropagation();var v=parseFloat(t.value);if(isNaN(v))return;scopeSet(t.dataset.num.slice(1),v,{at:scopeBarAt(),fill:false});ed.querySelectorAll('[data-num="'+t.dataset.num+'"]').forEach(function(o){if(o!==t)o.value=v});renderPhone(true);refreshJsonV4()}},true);
ed.addEventListener("change",function(e){var t=e.target;if(t.dataset.path&&scopeDims(t.dataset.path)){scopeSet(t.dataset.path,t.value,{at:scopeBarAt()});renderEditor();return}
  if(t.dataset.num&&t.dataset.num[0]==="@"){e.stopImmediatePropagation();var v=parseFloat(t.value);if(!isNaN(v))scopeSet(t.dataset.num.slice(1),v,{at:scopeBarAt()});renderEditor();show("main")}},true);
/* ----- Detail Card tab: blocks as accordions, feedback, dividers pool, Card Controls ----- */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  /* 3 > Blocks: one foldout per block, grouped by section, options inside */
  var bl=d.querySelector('[data-fo="s3b"] > .inner');if(bl){var html='<div class="note">A block = a part with behaviour, data or an owner. Each one opens to its defaults: its section, its Preview on the card and its Full Page. A marker places it and may override.</div>';
    D.card.sections.forEach(function(sec){var inner="";sec.kinds.forEach(function(k){if(!matchQ(blockKindName(k)))return;var bd=D.card.blockDefs[k],q="D.card.blockDefs."+k+".";
      /* its section (call 75 d): a block kind lives in one section, set here beside its other defaults; 4.2's section lists it as a link */
      var body=row("Section",sel("blocksec."+k,D.card.sections.map(function(s0){return[s0.id,wordIn(s0.name,"en")]}),sec.id),"The card section this block lives in by default (Detail Card › 2 Sections): its eyebrow colour, its bar item. A place can put one block elsewhere (Places › the POI › Card).")+
        '<div class="sub2">Preview · on the card</div>'+row("Entrance",sel("@"+q+"enter",motionOpts("entrance",true),bd.enter),"How its preview comes into view.")+row("Tap",seg("@"+q+"tap",["page","expand","nothing"],["Open its page","Expand here","Nothing"],bd.tap),"What a tap on the preview does.")+
        (bd.tap==="page"?row("Open Row",seg("@"+q+"orow",["inherit","plain","nudge","shine"],["As in Card Controls ("+D.card.ctl.openrow+")","Plain","Nudge","Shine"],bd.orow),"The words inviting the tap, and their motion."):"")+'<div class="sub2">Full page</div>'+
        (bd.page?row("Page chrome",seg("@"+q+"chrome",["inherit","override"],["As in Card Controls","Override"],bd.chrome),"")+(bd.chrome==="override"?row("Breadcrumb",seg("@"+q+"crumb",["pages","off"],["On","Off"],bd.crumb),"For this block's page only.",true)+row("Previous / Next",seg("@"+q+"prevnext",["true","false"],["Shown","Hidden"],String(bd.prevnext)),"",true):"")+row("Starts with",'<span class="uses">'+(k==="story"?"Chapter Opener (block layout)":"its own layout")+'</span>',"A new page starts with these rows."):'<div class="note">No page: everything shows on the card.</div>');
      inner+=fo("bd:"+k,'<span class="foth cv '+themeClasses()+'"><span class="tin" style="display:block">'+noBtn(libThumb(k)).replace(/class="thumb[^"]*"/,'class=""')+'</span></span>'+esc(blockKindName(k))+' <span class="sub">· '+(bd.tap==="page"?"preview + page":"on the card")+'</span>',null,body,9,ui.sel.blockDef===k)});
      if(inner)html+=fo("bs:"+sec.id,'<span style="color:'+colVar(sec.colour)+'" class="cv '+themeClasses()+'">'+sicon(sec.icon,14)+'</span> '+esc(wordIn(sec.name,"en"))+' <span class="sub">· '+sec.kinds.length+' blocks</span>',null,inner,3)});
    bl.innerHTML=html}
  /* 3 > Elements > Divider: the one pool lives in Effects */
  var dv=d.querySelector('[data-fo="el:divider"] > .inner');if(dv)dv.insertAdjacentHTML("afterbegin",'<div class="tip"><b>One pool of dividers.</b> Every divider artwork (edges and line dividers) lives in Motion and card effects › Card effects. A Divider style here only picks one of them; a section\'s start picks one too. Add or import a new divider there and it is usable everywhere.</div>');
  return d.innerHTML});
/* Sound and haptics: App › 1.4, drawn alone (edPart: the App tab never builds the card's document): a reference row to the channels
   (App › 1.2.5 › Cues, their record D.app.cues: round L2c), the UI sounds, the other Cues (each an accordion row: its haptic and its
   sound) and the audio mix (phone/feedback.js holds the data and the rules) */
function hapName(k){var h=HAPS.filter(function(x){return x[0]===k})[0];return h?h[1]:k}
function sndName(k){var s=sndOpts().filter(function(x){return x[0]===k})[0];return s?s[1]:k}
/* the cues' channels (App › 1.2.5 › Cues, the record's home: Unity's app_design.cues): Haptics and its strength, Sounds and its volume */
function cueChannelRows(){return row("Haptics",pseg("D.app.cues.haptics",["true","false"],["On","Off"]),"Small vibrations on taps and moments. The visitor can turn them off in Settings › Sound and motion › Vibration (shown while this is On).")+
      row("Strength",pseg("D.app.cues.hapticsStrength",["soft","medium","strong"],["Soft","Medium","Strong"]),"",true)+row("Sounds",pseg("D.app.cues.sound",["true","false"],["On","Off"]),"Short UI sounds. Off by default: a visitor in a museum may have the sound on. Never with the phone on silent. The visitor can turn them off in Settings › Sound and motion › Sounds (shown while this is On): it mutes the cues, the scenes and the sound of the place, never the guide or the vibration.")+
      row("Volume",pslider("D.app.cues.volume",0,1,0.05),"",true)}
edPart("s4h",function(){var fb=edRefRow("The cues' channels: Haptics, its strength, Sounds, the volume","D.app.cues.haptics","1.2.5","ap:uicues")+appSetRow("sound")+
      fo("snd:sounds",'UI sounds <span class="sub">· '+D.app.sound.sounds.length+' named sounds, each a look asset</span>',null,function(){
        return D.app.sound.sounds.map(function(s,i){var n=D.app.cues.cues.filter(function(c){return c.snd===s.id}).length;
          return fo("snd:s:"+s.id,esc(s.name)+' <span class="sub">· used by '+n+(n===1?" cue":" cues")+'</span>',null,function(){
            return row("Volume",pslider("D.app.sound.sounds."+i+".vol",0,1,0.05),"This sound's own level, under the app's Volume. Unity: the clip's AudioSource volume.")+
              rowRo("Its file","Lab: drawn by Web Audio · Unity: ui_"+s.id+".ogg, a look asset","One short file a sound; a sound the author replaces keeps its name, so every cue that picks it follows.")+
              row("Try",'<button class="ubtn sm" type="button" data-trysnd="'+s.id+'">Play '+esc(s.name)+'</button>',"Plays it even with Sounds Off (the Editor's preview).")},3)}).join("")},3)+
      fo("snd:cues",'Cues <span class="sub">· '+D.app.cues.cues.length+' named moments: a haptic plus a sound</span>',null,function(){
        return note("A Cue is a named haptic plus a sound. A card, a game, a screen or the mascot picks one by its name; the card's own events pick theirs in Detail Card › 4.1 › Sound.")+
          edRefRow("The design system's six UI cues (Tap, Open, Found, Reward, Soft oops, Page turn)",null,"1.2.5","ap:uicues")+
          D.app.cues.cues.map(function(ev,i){if(UI_CUES.indexOf(ev.id)>=0)return"";return fo("snd:c:"+ev.id,esc(ev.ev)+' <span class="sub">· '+esc(hapName(ev.hap))+' · '+esc(sndName(ev.snd))+'</span>',null,function(){
            return row("Haptic",psel("D.app.cues.cues."+i+".hap",HAPS),"How it vibrates (Soft · Medium · Strong above scales it).")+
              row("Sound",psel("D.app.cues.cues."+i+".snd",sndOpts()),"One of the UI sounds above, or None.")+
              rowRo("Played by",cuePlayedBy(ev.id),"Who plays this cue now.")+
              row("Try",'<button class="del" type="button" data-try="'+ev.id+'">Try</button>',"Plays the cue as the visitor gets it (the channels and the visitor's switches apply).")},3)}).join("")},3)+
      fo("snd:mix",'The audio mix <span class="sub">· the voice first: what ducks under it</span>',null,function(){
        return note("One rule for the whole app: while the guide speaks, everything else steps back. Unity: one AudioMixer, the guide's snapshot.")+
          edRefRow("Under the voice: the music, a scene's sounds, the sound of the place","D.guide.musicDuck","7.1","gt:voice")+
          row("UI sounds while the guide speaks",pseg("D.app.sound.underVoice",["play","quiet"],["As usual","Quieter"]),"Quieter (the default): a tap's sound at half while the guide speaks, so it never covers a word. As usual: the same level.")+
          edRefRow("When another sound starts (an audio, a video)","D.card.cardCfg.audioOverlap","1.5","s1c")},3)+
      '<div class="tip">In the browser: sound through Web Audio; a vibration only on Android Chrome (the phone shows a ring where it would buzz). In Unity: '+badge("bld","BUILD")+' haptics need a native call (iOS UIImpactFeedbackGenerator, Android VibrationEffect) or a package (Nice Vibrations: licence unverified); sounds are AudioSource one-shots '+badge("nat","NATIVE")+'.</div>';
  return fo("s4h","Sound and haptics <span class=\"sub\">· the channels, the UI sounds, the Cues and the audio mix</span>",null,fb,2)});
/* App › 1.2.5 › Cues (round L1c, R2 §3): the design system's six UI cues, each a foldout: On, its volume, its haptic pattern, its sound (a
   draft file, or the stand-in, said), who plays it, Try. The data is the one cue list (phone/feedback.js D.app.cues.cues); 1.4 links here */
edPart("ap:uicues",function(){return fo("ap:uicues",'Cues <span class="sub">· tap, open, found, reward, soft oops, page turn: a sound and a haptic each</span>',null,function(){
  return note("Every moment the visitor makes answers in under 100 ms, seen, heard and felt. Quiet by default (Sounds below is Off until a wall turns it on); the phone on silent, or the visitor's Sounds and Vibration Off, keeps them quiet; Reduce Motion keeps them. Unity: UiCueService (AudioSource.PlayOneShot, ui_&lt;id&gt;.ogg) and the native haptics plugin (iOS UIImpactFeedbackGenerator, Android VibrationEffect); the record app/design.json's cues.")+
    cueChannelRows()+
    UI_CUES.map(function(id){var i=D.app.cues.cues.findIndex(function(e){return e.id===id}),ev=D.app.cues.cues[i];if(!ev)return"";var q="D.app.cues.cues."+i+".";
      return fo("cue:"+id,esc(ev.ev.split(":")[0])+' <span class="sub">· '+(ev.on===false?"Off":esc(hapName(ev.hap))+" · "+esc(sndName(ev.snd)))+'</span>',null,function(){
        return row("On",pseg(q+"on",["true","false"],["On","Off"]),"Off: this moment stays quiet and still (no sound, no haptic).")+
          row("Volume",pslider(q+"vol",0,1,0.05),"Its own level, under the app's Volume (above).",true)+
          row("Haptic",psel(q+"hap",HAPS),"The vibration, in ms on and off: "+hapPattern(ev.hap)+". The Lab buzzes on Android Chrome and rings the phone where it would.")+
          row("Sound",psel(q+"snd",sndOpts()),"Now from "+sndFrom(ev.snd)+".")+
          rowRo("Played by",cuePlayedBy(ev.id),"The events that play it.")+
          row("Try",'<button class="del" type="button" data-try="'+ev.id+'">Try</button>',"Plays the cue as the visitor gets it (the channels and the visitor's switches apply).")},3)}).join("")},1)});
/* Detail Card › 4.1 › Sound: the cue each card event plays (one pick each, from 1.4's Cues) */
edPart("s1snd",function(){return fo("s1snd",'Sound <span class="sub">· the cue each card event plays</span>',null,function(){
  var opts=[["none","None"]].concat(D.app.cues.cues.map(function(c){return[c.id,c.ev]}));
  return note("Each card event plays one Cue (App › 1.4 › Cues: a haptic plus a sound). The visitor's Sounds and Vibration switches still apply.")+
    CARD_SOUND_EVENTS.map(function(e){return row(e[1],psel("D.card.sound."+e[0],opts),"The cue this event plays, or None.")}).join("")+
    edRefRow("The Cues: each one's haptic and sound",null,"1.4","s4h")},2)});
/* ----- the demos of the rows this tab makes: Card, Sections, Feedback and Card Controls (the rows card/controls.js remakes have their
   demos there; a block's rows: card/blocks.js's builder) ----- */
function barRing(){var nb=document.getElementById("navbar");return nb&&nb.style.display!=="none"?"#navbar":".gsec"}
var CARDTAB_DEMOS={
  "D.card.cardCfg.layout":{stop:"full",wait:0,scroll:".card-tabs|.card-acc|.gsec",ring:".card-tabs|.card-acc|.gsec"},
  "D.card.secCfg.look":{stop:"full",wait:0,scroll:".gsec",ring:".gsec"},
  "D.card.secCfg.tint":{stop:"full",wait:0,scroll:'[data-ref="sec:stories"]',ring:'[data-ref="sec:stories"]'},
  "D.card.ctl.top.title":{stop:"full",past:true,wait:0,ring:"#topband .ts-topbar__mid|#topband .ts-topbar"},
  "D.card.ctl.bar.on":{stop:"full",past:true,wait:0,ring:barRing},"D.card.ctl.bar.pos":{stop:"full",past:true,wait:0,ring:barRing},
  "D.card.ctl.bar.depth":{stop:"full",past:true,wait:0,ring:barRing},"D.card.ctl.bar.iconColour":{stop:"full",past:true,wait:0,ring:barRing},
  "D.card.ctl.jump.motion":{stop:"full",past:true,wait:0,act:function(){var b=ph.querySelector('#navbar [data-navsec="media"]');if(b)b.click()},ringAfter:700,ring:'[data-ref="sec:media"]'},
  "D.card.ctl.openrow":{block:"story",wait:0,scroll:function(){return blockAt("story").sel.split("|")[0]+" .ts-openrow"},ring:function(){return blockAt("story").sel.split("|")[0]+" .ts-openrow"}},
  "D.card.ctl.crumb":{view:"story",wait:0,ring:".scr > .ts-topbar .ts-topbar__mid|.scr > .ts-topbar"},
  "D.card.ctl.prevnext":{view:"story",wait:0,scroll:".ts-pagefoot|.pg",ring:".ts-pagefoot|.pg"},
  "D.card.ctl.locate.on":{stop:"half",wait:0,ring:".ts-locate|.hero"},"D.card.ctl.locate.colour":{stop:"half",wait:0,ring:".ts-locate|.hero"},
  "D.card.ctl.locate.size":{stop:"half",wait:0,ring:".ts-locate|.hero"},"D.card.ctl.locate.float":{stop:"half",wait:0,ring:".ts-locate|.hero"},
  "D.card.ctl.sticky":{stop:"half",wait:0,ring:".card-sticky|#navbar"}};
/* Feedback: a tap on a block buzzes (the ring where the phone would vibrate) and, with Sounds On, plays its sound */
["D.app.cues.haptics","D.app.cues.hapticsStrength","D.app.cues.sound","D.app.cues.volume"].forEach(function(k){CARDTAB_DEMOS[k]={block:"knowledge_check",wait:0,act:function(){feedback(k==="D.app.cues.sound"||k==="D.app.cues.volume"?"right":"tap")},ringAfter:60,ring:function(){return".hapring|"+blockAt("knowledge_check").sel}}});
rowDemos(CARDTAB_DEMOS);
rowDemos(function(key){var m=/^D\.card\.blockDefs\.([^.]+)\.(enter|orow|chrome|crumb|prevnext)$/.exec(key);if(m&&D.card.blockDefs[m[1]])return blockRowDemo(m[1],m[2])});
