/* The block registry (merge P6.1, BLOCKS_MAP §2.3; Unity: BuiltInBlocks.Register and BlockKindDefinition): one declaration per block kind,
   keyed by Unity's key, the one home of what every reader asks of a kind:
     family, name     Unity's family and DisplayName (the Editor's name for it: Detail Card › 4.3 Blocks, Places › 3.3.7);
     isNew, why, from the Block Library's card (NEW, why it is a block, what it is built from);
     nameKey          its visitor name, a word of the word table (kind_<key>: Up next, the page's top bar, the page chips, Contents): no
                      Editor name ever reaches the phone (M3);
     label, labelKey  its label row (M7, call 16): its default, "auto" or "none" (Header, Story, Inline), and Auto's words (labelKey: its
                      heading, else its visitor name); the Block Library's Label row picks Auto / Own words / None (D.card.blockDefs[key]
                      .label), Own words its own (labelText, a sample until the author types them);
     openKey          its Open Row's words (M8: "Read the story", "See all {0} pictures"; the expanding kinds' See more);
     stage            where it plays in a tour on the wall (call 106 d, src/world/tour-stage.js): its default stage and the others it
                      allows ({def, allow, needs}: needs names the part of the place the default needs, "parts" Quick facts' named parts,
                      "model" a model standing on the wall; without it the step falls one stage quieter); a kind with none plays in the
                      balloon (Detail Card › 4.3 › the kind › In the world);
     parts            what the reach test reads on the demo card (c: [selector, property, token]; at: a selector of the card instead of the
                      block), the kind's own CSS (css: [file under src/, selector pattern]) and drawing functions (js) the build scans for a
                      literal or a re-implemented part, and its own parts no component has (own: [[marker, why]]): tools/block_check.js,
                      tests/reachcard.js (test11c / test11d), read in Node by tools/block_registry.js. Complete (P6.6, the build's [reach]):
                      every function its drawing calls in card/ and media/ is in js, every class it draws that a card/ or media/ stylesheet
                      styles is in css, every pattern styles a rule; its Editor rows are 4.3's foldout and 3.3.7's (tests/test12j.js).
   Data only (no call at load), so Node reads it as the page does. Nesting (call 68): a block layout's row may be an element, a component or
   another block; BLOCK_NEST_MAX is how deep (a block inside a block, no deeper), and the build refuses a layout past it or a block that
   embeds its own kind (tools/block_check.js [nest]). */
var BLOCK_KINDS=[],BLOCK_KIND={},BLOCK_NEST_MAX=2;
function blockKind(key,def){def.key=key;BLOCK_KINDS.push(def);BLOCK_KIND[key]=def}
/* a kind's name in the Editor (Unity's DisplayName) */
function blockKindName(key){var d=BLOCK_KIND[key];return d?d.name:String(key||"")}
blockKind("header",{family:"About",name:"Header",why:"The hero: its own owner (motion, words on a picture).",from:"hero picture, eyebrow, title, line, Tone",nameKey:"kind_header",label:"none",labelKey:"kind_header",
  parts:{at: '.hero', c: [['.w', 'color', '--ts-on-scrim'], ['.w h2', 'font-size', '--ts-size-hero-narrow'], ['.hero__eyebrow', 'font-size', '--ts-size-eyebrow']], css: [['card/hero.css', '\\.hero'], ['card/blocks.css', '\\.hero|\\.hsplit|\\.hloop|\\.hlisten']], js: ['heroMotion', 'heroDepth']}});
blockKind("inline",{stage:{def:"out",allow:["balloon"],needs:"tile",only:"flip",fall:"balloon"},family:"About",name:"Inline",isNew:true,why:"NEW: elements and patterns placed straight on the card, no page. Takes over Rich Text, Pull Quote, Process Steps, Fun Fact, Person.",from:"any elements / patterns",nameKey:"kind_inline",label:"none",labelKey:"kind_inline",
  parts:{c: [['.flip b', 'font-size', '--ts-size-eyebrow'], ['.flip__cue', 'color', '--ts-ink-2']], css: [['card/card-base.css', '\\.flip'], ['card/elements.css', '\\.el-callout|\\.postcard']], js: ['renderEl:callout']}});
blockKind("story",{family:"About",name:"Story",why:"Preview + its own page (chapters as an option, from Story Chapters).",from:"a page of elements / patterns",nameKey:"kind_story",label:"none",labelKey:"kind_story",openKey:"open_row_story",
  parts:{c: [['h3', 'font-size', '--ts-size-heading']], css: [['card/blocks.css', '\\.capfade|\\.resume|\\.story-pic|\\.bt--stories']], js: ['KPREV.story', 'storyPic']}});
blockKind("quick_facts",{stage:{def:"wall",allow:["balloon"],needs:"parts"},family:"About",name:"Quick Facts",why:"Structured pairs the hero and search read.",from:"label / value pairs",nameKey:"kind_quick_facts",label:"auto",labelKey:"kind_quick_facts",
  parts:{c: [['.qf small', 'font-size', '--ts-size-eyebrow'], ['.qf small', 'color', '--ts-ink-2']], css: [['card/card-base.css', '\\.qf\\b'], ['card/blocks.css', '\\.qf--rows|\\.qchips|\\.qbig']], js: ['KPREV.quick_facts']}});
blockKind("status",{family:"About",name:"Status",why:"Data (open, closed, under works).",from:"badge + line",nameKey:"kind_status",label:"auto",labelKey:"status_heading",
  parts:{own: [['class="cond__ring', 'call 17 F30: the condition ring is the Status block\'s own part (the progress ring is for progress only)'], ['class="cond__lsample', 'call 72 R2: a sample of the marker outline, its line style (Unity: the line of its ring sprite); no component draws a dashed line']], c: [['.cond__word', 'font-size', '--ts-size-body'], ['.cond__word', 'color', '--ts-ink'], ['.bt', 'font-size', '--ts-size-eyebrow']], css: [['card/blocks.css', '\\.cond']], js: ['KPREV.status', 'conditionHtml']}});
blockKind("actions",{family:"About",name:"Actions",why:"Buttons with behaviour (the sticky action).",from:"buttons",nameKey:"kind_actions",label:"auto",labelKey:"kind_actions",
  parts:{c: [['.apills .ts-btn', 'border-top-left-radius', '--ts-pill-radius', {playful: null}]   /* Playful: its frame's corners (Outline Generated: the pill; light only until Stage 2) */], css: [['card/blocks.css', '\\.apills|\\.acirc|\\.asticky']], js: ['KPREV.actions']}});
blockKind("timeline",{family:"Stories",name:"Timeline",why:"Dated rows with their own order rule.",from:"Timeline element",nameKey:"kind_timeline",label:"auto",labelKey:"kind_timeline",openKey:"open_row_timeline",
  parts:{c: [['.tlr__words', 'font-size', '--ts-size-caption'], ['.tlr__words', 'color', '--ts-ink']], css: [['card/blocks.css', '\\.hstrip|\\.tcard|\\.tlr'], ['card/card-base.css', '\\.tl\\b']], js: ['KPREV.timeline', 'hstrip', 'tilePic']}});
blockKind("compare_points",{family:"Stories",name:"Compare Points",why:"Reads another point's card.",from:"Picture Pair + data",nameKey:"kind_compare_points",label:"auto",labelKey:"compare_heading",openKey:"open_row_compare_points",
  parts:{own: [['class="cond__ring', 'call 17 F30: the Status block\'s condition part, reused'], ['class="cond__lsample', 'call 72 R2: the sample of the marker outline line of Status, reused']], c: [['.cmp--marker .cond__word', 'font-size', '--ts-size-eyebrow'], ['.cmp--marker .cond__name', 'font-size', '--ts-size-body']], css: [['card/blocks.css', '\\.cond|\\.cmp']], js: ['KPREV.compare_points', 'conditionHtml']}});
blockKind("dialogue",{family:"Stories",name:"Dialogue",why:"Turn-by-turn lines with taps.",from:"lines + taps",nameKey:"kind_dialogue",label:"auto",labelKey:"kind_dialogue",openKey:"open_row_dialogue",
  parts:{c: [['.dlg .ts-bubble', 'padding-top', '--ts-space-3']], css: [['card/blocks.css', '\\.dlg']], js: ['KPREV.dialogue']}});
blockKind("gallery",{family:"Media",name:"Gallery",why:"The picture viewer (zoom included, from Zoom Image).",from:"Carousel + viewer",nameKey:"kind_gallery",label:"auto",labelKey:"kind_gallery",openKey:"open_row_gallery",
  parts:{c: [['.fmt', 'color', '--ts-ink-2'], ['.fmt', 'font-size', '--ts-size-eyebrow']], css: [['media/gallery.css', '\\.ts-gallery'], ['card/elements.css', '\\.el-car|\\.cmarks|\\.cgrid|\\.cfilm|\\.cstack|\\.cone|\\.carr|\\.thumbsrow'], ['card/blocks.css', '\\.fmt\\b']], js: ['KPREV.gallery', 'galleryHtml', 'galleryOne', 'carouselStill', 'galleryCapHtml', 'galleryYearsHtml']}});
blockKind("before_after",{stage:{def:"wall",allow:["full"]},family:"Media",name:"Before and After",why:"The compare slider.",from:"Before / After element",nameKey:"kind_before_after",label:"auto",labelKey:"kind_before_after",
  parts:{c: [['.ts-compare__label .ts-badge', 'background-color', '--ts-tag']], css: [['media/compare.css', '\\.ts-compare']], js: ['KPREV.before_after']}});
blockKind("hotspot_image",{family:"Media",name:"Hotspot Image",why:"Spots that open blocks.",from:"Hotspot Picture element",nameKey:"kind_hotspot_image",label:"auto",labelKey:"kind_hotspot_image",openKey:"open_row_hotspot_image",
  parts:{own: [['class="pin', 'a numbered spot on the picture: no shared component has it (Unity: the HotspotImageBlockView\'s pin)']], c: [['.pin', 'width', '--ts-touch-target'], ['.pin', 'color', '--ts-ink']], css: [['card/card-base.css', '\\.hs\\b'], ['card/elements.css', '\\.hs\\b']], js: ['KPREV.hotspot_image', 'hotspotHtml']}});
blockKind("video",{family:"Media",name:"Video",why:"The one video owner.",from:"Video element",nameKey:"kind_video",label:"auto",labelKey:"kind_video",openKey:"open_row_video",
  parts:{c: [['.ts-media', 'border-top-left-radius', '--ts-radius-m']], css: [['card/elements.css', '\\.el-vid|\\.vbadge'], ['core/base.css', '\\.el-vid']], js: ['KPREV.video', 'renderEl:video']}});
blockKind("model_3d",{stage:{def:"out",allow:["full"],needs:"model"},family:"Media",name:"3D Model",why:"A turntable stage.",from:"3D Model element",nameKey:"kind_model_3d",label:"auto",labelKey:"kind_model_3d",openKey:"open_row_model_3d",
  parts:{c: [['.ts-media', 'border-top-left-radius', '--ts-radius-m']], css: [['media/media.css', '\\.ts-model(?!-wall)']], js: ['KPREV.model_3d']}});
blockKind("panorama_360",{family:"Media",name:"360 Panorama",why:"Drag and gyro.",from:"360 element",nameKey:"kind_panorama_360",label:"auto",labelKey:"kind_panorama_360",openKey:"open_row_panorama_360",
  parts:{c: [['.ts-pano__hint .ts-badge', 'padding-left', '--ts-space-2'], ['.ts-pano', 'height', '--ts-media-height']], css: [['media/media.css', '\\.ts-pano']], js: ['KPREV.panorama_360']}});
blockKind("audio_guide",{family:"Guides",name:"Audio Guide",why:"The one audio owner.",from:"Audio element",nameKey:"kind_audio_guide",label:"auto",labelKey:"kind_audio_guide",
  parts:{c: [['.audio__title', 'font-size', '--ts-size-body'], ['.audio__time', 'color', '--ts-ink-2'], ['.achap .ts-row', 'min-height', '--ts-touch-target']], css: [['card/card-base.css', '\\.audio'], ['card/blocks.css', '\\.achap']], js: ['KPREV.audio_guide', 'audioPlayerHtml', 'audioCoverHtml', 'chaptersHtml']}});
blockKind("place_in_ar",{family:"AR",name:"Place In AR",why:"Places a model in the world.",from:"button + AR",nameKey:"kind_place_in_ar",label:"auto",labelKey:"kind_place_in_ar",
  parts:{c: [['.placear small', 'color', '--ts-ink-2'], ['.placear .ts-btn--main', 'background-color', '--ts-accent'], ['.placear .arstill', 'background-color', '--ts-surface-2']], css: [['card/blocks.css', '\\.placear']], js: ['KPREV.place_in_ar']}});
blockKind("knowledge_check",{family:"Play",name:"Knowledge Check",why:"Questions and answers.",from:"questions",nameKey:"kind_knowledge_check",label:"auto",labelKey:"knowledge_check_heading",openKey:"open_row_knowledge_check",
  parts:{c: [['.kq__q', 'font-size', '--ts-size-lede'], ['.ts-choice__opt', 'min-height', '--ts-touch-target']], css: [['card/card-base.css', '\\.kq|\\.kpic'], ['card/blocks.css', '\\.kq|\\.kpic|\\.kscore']], js: ['KPREV.knowledge_check', 'kqHtml']}});
blockKind("poll",{family:"Play",name:"Poll",why:"Votes.",from:"options + bars",nameKey:"kind_poll",label:"auto",labelKey:"kind_poll",
  parts:{c: [['.kq__q', 'font-size', '--ts-size-lede'], ['.ts-choice__opt', 'min-height', '--ts-touch-target']], css: [['card/card-base.css', '\\.kq__q'], ['card/blocks.css', '\\.chosen__line']], js: ['KPREV.poll', 'chosenLine']}});
blockKind("collect",{family:"Play",name:"Collect",why:"Stamps across points.",from:"stamp",nameKey:"kind_collect",label:"auto",labelKey:"collect_heading",
  parts:{c: [['.collect .ts-type--caption', 'color', '--ts-ink-2'], ['.collect .ts-stamp', 'border-top-color', '--ts-hair']], css: [['card/blocks.css', '\\.collect']], js: ['KPREV.collect']}});
blockKind("feedback",{family:"Community",name:"Feedback",why:"Thumbs / stars.",from:"buttons",nameKey:"kind_feedback",label:"auto",labelKey:"kind_feedback",
  parts:{c: [['.kq__q', 'font-size', '--ts-size-lede']], css: [['card/card-base.css', '\\.kq__q'], ['card/blocks.css', '\\.fbk|\\.thumbs2|\\.stars|\\.chosen__line']], js: ['KPREV.feedback', 'chosenLine']}});
blockKind("wall_locator",{family:"Visit",name:"Wall Locator",why:"Where the point sits on the wall.",from:"Map element",nameKey:"kind_wall_locator",label:"auto",labelKey:"wall_locator_heading",
  parts:{c: [['.wloc__name', 'font-size', '--ts-size-eyebrow'], ['.wloc__mark--this', 'background-color', '--ts-family-visit']], css: [['card/blocks.css', '\\.wloc|\\.nbrs']], js: ['KPREV.wall_locator', 'wallLocatorHtml']}});
blockKind("today_map",{family:"Visit",name:"Today Map",why:"Directions.",from:"Map element",nameKey:"kind_today_map",label:"auto",labelKey:"today_map_heading",openKey:"open_row_today_map",
  parts:{c: [['.tmap__stood', 'font-size', '--ts-size-caption'], ['.tmap__stood', 'color', '--ts-ink-2']], css: [['card/blocks.css', '\\.tnmap|\\.tmap'], ['card/card-base.css', '\\.map\\b']], js: ['KPREV.today_map', 'tilePic']}});
blockKind("related",{family:"Visit",name:"Related",why:"Other points.",from:"cards",nameKey:"kind_related",label:"auto",labelKey:"related_heading",
  parts:{c: [['.bt', 'font-size', '--ts-size-eyebrow']], css: [['card/blocks.css', '\\.rel\\b|\\.rel__|\\.nextalong|\\.hstrip']], js: ['KPREV.related', 'tilePic']}});
blockKind("practical_info",{family:"Visit",name:"Practical Info",why:"Hours, prices: data.",from:"label / value pairs",nameKey:"kind_practical_info",label:"auto",labelKey:"practical_info_heading",openKey:"open_row_expand",
  parts:{c: [['.info dt', 'color', '--ts-ink-2']], css: [['card/card-base.css', '\\.info\\b'], ['card/blocks.css', '\\.info\\b|\\.info__']], js: ['practicalInfoHtml']}});
blockKind("learn_more",{family:"Visit",name:"Learn more",isNew:true,why:"NEW (call 229): where to go deeper, placed by the author anywhere on the card: the place's own links, the same data as the card's foot (a card with the block leaves them out of its foot).",from:"list",nameKey:"kind_learn_more",label:"auto",labelKey:"kind_learn_more",
  parts:{c: [['.lmore .ts-row__text b', 'font-size', '--ts-size-body'], ['.lmore .ts-row__text small', 'color', '--ts-ink-2']], css: [['card/blocks.css', '\\.lmore']], js: ['KPREV.learn_more']}});
blockKind("sources",{family:"Meta",name:"Sources",why:"Credits and licences.",from:"list",nameKey:"kind_sources",label:"auto",labelKey:"sources_heading",openKey:"open_row_expand",
  parts:{c: [['.srcn .ts-row__text b', 'font-size', '--ts-size-caption']], css: [['card/blocks.css', '\\.srcs|\\.srcn|\\.fmt\\b']], js: ['KPREV.sources']}});
blockKind("nav_contents",{family:"Navigation",name:"Contents",why:"Rebuild planned on the bar's pattern.",from:"list",nameKey:"kind_nav_contents",label:"auto",labelKey:"nav_menu",
  parts:{c: [['.cblock .ts-row__trail small', 'color', '--ts-ink-2']], css: [['card/blocks.css', '\\.cblock']], js: ['KPREV.nav_contents']}});
