/* Lists and tiles (merge P3.2; COMPONENT_MAP §2.1 rows 8-9; W's dsList / dsRow and the tag card). A row is 56 pt (one line) or 72
   (two lines, or a picture); it leads with an icon tile, a dot or a picture (F9), ends with a chevron, a switch, a badge or small words
   (F10), may carry a read tick at its start or end (F11) and sit in under its section (F12). A tile is the compact card (a thumb, a name,
   a line). Unity: CompactRowView lifted into Components/ListRowView (long lists in a ListView) and Components/TileView (new). */
var KIT_LIST={remove:T("Remove from my list","Tirar da minha lista"),tours:T("Tours","Percursos"),toursLine:T("3 walks · 20–40 min","3 passeios · 20–40 min"),stories:T("Stories","Histórias"),blocks:T("6 blocks","6 blocos"),
  palace:T("The Ribeira Palace","O Paço da Ribeira"),years:T("1511–1755","1511–1755"),before:T("The palace before 1755","O paço antes de 1755"),quake:T("The earthquake","O terramoto"),
  min4:T("4 min","4 min"),min3:T("3 min","3 min"),sound:T("Sound","Som"),games:T("Games","Jogos"),newB:T("New","Novo"),square:T("Terreiro do Paço","Terreiro do Paço"),
  away:T("2 min away","a 2 min"),tower:T("The Torreão","O Torreão"),tower2:T("The corner tower, about 1580","A torre de canto, cerca de 1580")};

/* ----- List and row ----- */
/* round L1c: the entrance a list's rows or a choice's options take when the surface appears (the host's enter: true), one after another
   (--ts-stagger): Rise · Alternate sides · Fade · None. A design cell: Playful's cards come from alternating sides */
var COMP_ENTER={key:"enter",label:"Entrance",values:["rise","side","fade","none"],labels:["Rise","Alternate sides","Fade","None"],def:{glass:"rise",balloons:"rise"},varies:"design",
  help:"How the rows enter when their surface appears (the card opening, a page): one after another, --ts-stagger apart (at most 6). Rise: up from below. Alternate sides: from the left, then the right. Fade. None. Reduce Motion: a 0.2 s fade. A redraw never replays it."};
componentDef("list",{name:"List and row",family:"lists",cls:"ts-list",parts:["ts-row"],unity:"ListRowView (CompactRowView lifted into Components/; result-row, nav-contents__row folded in)",
  options:[COMP_ENTER,{key:"dividers",label:"Dividers",values:["inset","full","none"],labels:["Inset","Full width","None"],def:"inset",
    help:"The line between two rows. Inset: under the words only (the leading part stands free). Full width: across the row. None: the rows' spacing alone."}],
  props:[["leading","icon tile / dot / picture (F9)"],["trailing","chevron / switch / badge / meta (F10)"],["tick","none / start / end (F11)"],["indent","a sub-row (F12)"],["lines","one (56) / two (72)"],
    ["chosen","a button row the visitor picked (M2): marked and pressed (P6.3: a source's note)"],["state","a row's pressed / disabled / focus (V7b)"],["destructive","a row whose tap removes or stops for good: the danger ink and its icon (V7b)"],["rich title","a title with its own emphasis (an italic title, small capitals: P6.3's footnotes), the host's trusted markup"]],
  // p: {rows:[{lead:{icon|dot|pic (a url)|crop (the host's crop of a bigger picture: its background style)}, title, line, trail:{chev|sw (html)|badge (html)|meta}, tick, read, indent, attrs (the host's data hooks)}]}
  // p: {rows:[{title, titleHtml (the host's trusted markup: search's bold letters), cell (a grid row's cell id), line, lineIcon (a UI icon before the line's words: a place's category symbol), lead, trail, tick, read, indent, attrs, hook, button (a row that acts on a tap: a button)}], role (the host's: menu), label, attrs, hook}
  // role "grid" (round P10.7b: search's suggestions, the APG grid combobox): each row a row, its words a gridcell (r.cell its id, the
  // field's aria-activedescendant), a trailing control the host's second cell (the ♥)
  html:function(p){var grid=p.role==="grid"||p.role==="rowgroup",rr=p.role==="menu"?"menuitem":grid?"row":"listitem";return'<div class="'+compCls("list",[],p)+'" role="'+(p.role||"list")+'"'+(p.label?' aria-label="'+esc(p.label)+'"':"")+(p.attrs||"")+'>'+p.rows.map(function(r,i){var tg=r.button?"button":"div";var lead=r.lead||{},tr=r.trail||{},tick='<span class="ts-row__tick'+(r.read?" ts-row__tick--read":"")+'">'+(r.read?uiIcon("check"):"")+'</span>';
      var en=p.enter?compOpt("list","enter"):"";
      return'<'+tg+(r.button?' type="button"':"")+' role="'+rr+'" class="ts-row'+(en&&en!=="none"?" "+uiEnterCls(en,i):"")+(r.line||lead.pic||lead.crop?" ts-row--two":"")+(r.indent?" ts-row--indent":"")+(r.button?" ts-row--button":"")+(r.chosen?" ts-row--chosen":"")+(r.state?" ts-row--"+r.state:"")+(r.destructive?" ts-row--destructive":"")+(r.hook?" "+r.hook:"")+'"'+(r.button&&r.chosen!=null?' aria-pressed="'+!!r.chosen+'"':"")+(r.button&&r.state==="disabled"?" disabled":"")+(en&&en!=="none"?' style="--i:'+Math.min(i,6)+'"':"")+(r.attrs||"")+'>'+(r.tick==="start"?tick:"")+
        (lead.icon?'<span class="ts-row__tile">'+uiIcon(lead.icon)+'</span>':lead.dot?'<span class="ts-row__dot"></span>':lead.pic?'<span class="ts-row__pic" style="background-image:url('+lead.pic+')"></span>':lead.crop?'<span class="ts-row__pic" style="'+lead.crop+'"></span>':"")+
        '<span class="ts-row__main"><span class="ts-row__text"'+(grid?' role="gridcell"'+(r.cell?' id="'+esc(r.cell)+'"':""):"")+'><b>'+(r.titleHtml!=null?r.titleHtml:esc(r.title))+'</b>'+(r.line?'<small>'+(r.lineIcon?uiIcon(r.lineIcon):"")+esc(r.line)+'</small>':"")+'</span>'+
        '<span class="ts-row__trail">'+(tr.meta?'<small>'+esc(tr.meta)+'</small>':"")+(tr.badge||"")+(tr.sw||"")+(r.tick==="end"?tick:"")+(tr.chev?uiIcon("chev"):"")+'</span></span></'+tg+'>'}).join("")+'</div>'},
  /* V7b: a row's kinds and states (a button row: pressed, chosen, disabled, focus); Destructive: the danger ink with its icon */
  variants:{kinds:[["row","Row","tonal"],["destructive","Destructive row","destructive"]],states:["normal","pressed","selected","disabled","focus"],
    na:function(v){return v.kind==="destructive"&&v.state==="selected"?"A destructive row acts at once: it is never the chosen one":""}},
  sample:function(v){var d=v.kind==="destructive";return{rows:[{lead:{icon:d?"close":"bookOpen"},title:L(d?KIT_LIST.remove:KIT_LIST.stories),button:true,destructive:d,chosen:v.state==="selected",state:v.state==="pressed"||v.state==="disabled"||v.state==="focus"?v.state:"",trail:d?{}:{chev:1}}]}},
  kit:function(){var K=ui.kit;
    return kitRow("Leading: icon tile, dot, picture (F9); trailing (F10)",compHtml("list",{enter:true,rows:[{lead:{icon:"tour"},title:L(KIT_LIST.tours),line:L(KIT_LIST.toursLine),trail:{chev:1}},
        {lead:{dot:1},title:L(KIT_LIST.stories),line:L(KIT_LIST.blocks),trail:{chev:1}},{lead:{pic:mediaSrc("media:paco_hero")},title:L(KIT_LIST.palace),line:L(KIT_LIST.years),trail:{chev:1}},
        {lead:{icon:"star"},title:L(KIT_LIST.games),trail:{badge:compHtml("badge",{text:L(KIT_LIST.newB)}),chev:1}},
        {lead:{icon:"sound"},title:L(KIT_LIST.sound),trail:{sw:compHtml("switch",{on:K.sw[0],label:L(KIT_LIST.sound),kit:0})}}]}),"col")+
      kitRow("Read ticks at the start (F11, default) and indent (F12)",compHtml("list",{rows:[{lead:{dot:1},title:L(KIT_LIST.stories)},{tick:"start",read:true,indent:true,title:L(KIT_LIST.before),trail:{meta:L(KIT_LIST.min4)}},
        {tick:"start",indent:true,title:L(KIT_LIST.quake),trail:{meta:L(KIT_LIST.min3)}}]}),"col")+
      kitRow("Read ticks at the end (F11)",compHtml("list",{rows:[{lead:{icon:"bookOpen"},tick:"end",read:true,title:L(KIT_LIST.before),trail:{meta:L(KIT_LIST.min4)}},{lead:{icon:"bookOpen"},tick:"end",title:L(KIT_LIST.quake),trail:{meta:L(KIT_LIST.min3)}}]}),"col")}});

/* ----- Tile: the compact card (Nearby, the timeline's and Related's cards in P6) ----- */
componentDef("tile",{name:"Tile",family:"lists",cls:"ts-tile",unity:"TileView (new): card-related cards and card-timeline events (P6)",
  options:[compMaterialOption(["solid","glass"],"solid","What every tile wears: Solid, the card's surface (the default); Glass, the app glass, for tiles over the camera.")],
  props:[["thumb","its picture"],["name","its title"],["line","one line under it"]],
  // p: {pic, name, line}
  // the Card's tile layout (components/surfaces.js, round L2): its thumb, title and line under the Tile's own part names
  html:function(p){return compHtml("card",{layout:"tile",hook:compCls("tile"),thumb:p.pic,thumbHook:"ts-tile__pic",wordsHook:"ts-tile__text",title:p.name,line:p.line,lineTag:"small"})},
  kit:function(){return kitRow("Nearby",compHtml("tile",{pic:mediaSrc("media:paco_gallery_2"),name:L(KIT_LIST.square),line:L(KIT_LIST.away)})+compHtml("tile",{pic:mediaSrc("media:paco_gallery_3"),name:L(KIT_LIST.tower),line:L(KIT_LIST.tower2)}),"col")}});
/* ----- Stamp (merge P6.4, M2: the album's stamp, the wall's tile): one place of the visitor's collection as a square tile of the wall
   itself (the place's own crop of the wall's picture, world/on-tap.js tapPicture), drawn by every part that shows a collected place: the
   album's grid, the sticker of a new find and the card's Collect block. Collected: the tile in full, its frame the accent and a ✓ seal at
   its corner. Not yet: an empty slot on the hair line with the place's category symbol (2.1), never its picture. Sizes: s (the sticker's
   thumb), m (fills its cell: the album), l (a hero tile: Collect). Unity: StampView (new; the wall's texture through a UV rect, the
   seal a child VisualElement) ----- */
componentDef("stamp",{name:"Stamp",family:"lists",cls:"ts-stamp",unity:"StampView (new): the place's tile of the wall texture (a UV rect), its frame, the ✓ seal; empty: the dashed slot and the category's VectorGlyph",
  options:[{key:"seal",label:"Collected",values:["seal","frame"],labels:["Frame and ✓ seal","Frame only"],def:"seal",
      help:"How a collected place's stamp shows it is collected: the accent frame and the ✓ seal at its corner (the default), or the accent frame alone (a quieter album). A place not collected yet is always the dashed slot with its category's symbol."}],
  props:[["picture","the place's crop of the wall (tapPicture)"],["collected","full tile, accent frame, ✓ seal / an empty slot"],["symbol","the category's glyph on an empty slot"],["size","s / m / l"],["art","a medal's own art once collected (round Time, part 3: the Time detective's), instead of its glyph"]],
  // p: {style (the picture's css), got, symbol, size, label (its words for screen readers)}
  html:function(p){var got=!!p.got;return'<span class="'+compCls("stamp",[p.size||"m"])+(got?" ts-stamp--got":"")+'" role="img" aria-label="'+esc(p.label||"")+'"'+(got&&p.style?' style="'+p.style+'"':"")+'>'+
    // a stamp with no picture of the wall (round P10.7: a route's, a badge's) shows its glyph once collected, in the accent
    (got?(p.art?'<span class="ts-stamp__art" aria-hidden="true">'+p.art+'</span>':p.glyph?uiIcon(p.glyph):"")+'<span class="ts-stamp__seal">'+uiIcon("check")+'</span>':uiIcon(p.symbol||"spark"))+'</span>'},
  kit:function(){var pl=D.wall.pois.filter(function(x){return x.id==="ribeira_palace"})[0];
    return kitRow("Collected and not yet (the album, the sticker, Collect)",(pl?compHtml("stamp",{style:tapPicture(pl),got:true,size:"l",label:L(pl.name)}):"")+compHtml("stamp",{symbol:"church",size:"l",label:TXT("album_not_yet")})+(pl?compHtml("stamp",{style:tapPicture(pl),got:true,size:"s",label:L(pl.name)}):""),"row")}});
