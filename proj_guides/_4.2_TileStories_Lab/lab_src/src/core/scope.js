/* The scope (merge P3.5b, call 33; STATE_MAP.md "The cells"): the one place a value that varies by the visitor's options is read and
   written. Five dimensions, fixed: theme, mode, lang, audience, length (the order of every cell key). Each one's options are data, read
   from the dimension's one owner (never copied here): theme = the Themes (D.app.themes, each picking a style), mode = the theme's modes, lang = the wall's
   languages, audience = D.app.audiences, length = D.app.times.
   A DECLARED field holds one cell per combination of the options of the dimensions it varies by, in place in D: its value IS its cell
   table, {"theme:premium|mode:light": "heritage", ...}. What a field varies by is declared once, by kind (SCOPE_KINDS: design = Theme ·
   Mode, words = Language · Audience; call 34: what shows is a tag on the content, never a cell), or by the row itself (SCOPE_FIELDS).
   Reading: pv(path) is the cell for the phone's options, exactly, never another option's. An empty cell (call 37 b) is decided here by
   the field's kind, in one place: a DESIGN cell shows its Theme's style's own value (scopeOwn: what the declaration names as the style's own,
   e.g. Playful's Cobalt accent, the theme's token for that style and mode); any other cell (a word, a picture) is "" and shows nothing.
   scopeCell(path) is the raw cell ("" when empty): the Editor's controls and the ⚠ read it. Writing: scopeSet(path, v) writes the current cell; with fill (0 · Editor tools › "Filling an empty field": For everyone,
   the default, ui.scopeFill) the same value goes into every other EMPTY cell of the field, and a cell that has a value is never touched;
   a clear ("") empties its own cell only, never copied. An undeclared path reads and writes as it is (getPath / setPath), so every
   Editor row reads with pv and writes with scopeSet (at the scope bar's options: editor/kit.js scopeBarAt).
   Unity: one ProfileValues service (plain C#: a cell table per declared field, Get(field, options) / Set(field, value, fill)) over a
   ScopeDimensions asset (the five dimensions, each pointing at its options' owner: the ThemeAsset's styles and modes, the wall's
   languages, AudienceSettings, TimeSettings) and the field declarations (an attribute on the config field, by kind). */
var SCOPE_DIMS=["theme","mode","lang","audience","length"];
/* the kinds: what a field of each kind varies by (call 33 g; call 34 keeps "what shows and how much" out of the cells): design (Style ·
   Mode), words (Language · Audience: the content's words, what a visitor reads and hears about the place, merge P3.5b5) and ui (Language
   only: the app's own words, its interface) */
var SCOPE_KINDS={design:["theme","mode"],words:["lang","audience"],ui:["lang"]};
/* a word's cell key is its options alone, in the fixed order: "en|fun" for a content word, "en" for an interface word, so an interface
   word's {en, pt} is already its two cells (the word table, CardStrings) and a content word reads as its language and its audience */
var SCOPE_WORD_KINDS={words:true,ui:true};
/* the declared fields: [a path ("*" = any one key or index), its kind or the dimensions the row declares itself, the style's own value].
   Design varies only by Style and Mode (call 37 a): the theme's knobs and the card's named looks are design; the audience changes only
   content. The mascot's character, who the visitor meets, varies by Audience alone (1.1's Character column, one value per audience
   whatever the style). The style's own value (call 37 b), what an empty design cell shows: a function of the cell's options, a value per
   style ({premium, playful}), or one value; none declared = the field's shipped value (scopeExpandAll records it). The components'
   options declare theirs on the option (varies and def, components/registry.js) */
var SCOPE_KNOB_SLOTS=["accent","roundness","density","motion","edges","shadows","focus","depth","voice","motif","buttons","wobble"];
var SCOPE_FIELDS=[]
  .concat(SCOPE_KNOB_SLOTS.map(function(k){return["D.app.theme."+k,"design",function(c){return themeOwn(c.theme,k)}]}))
  .concat(SCOPE_KNOB_SLOTS.map(function(k){return["D.wall.theme."+k,"design",function(c){return themeOwn(c.theme,k)}]}))
  .concat([["D.card.secCfg.start","design"],["D.card.secCfg.divSec","design"],["D.card.secCfg.divider","design"],
    ["D.card.secCfg.motion","design"],["D.card.sections.*.start","design"],["D.card.cardCfg.topBand","design"],
    ["D.guide.azuModel",["audience"]],
    /* the pace's numbers vary by Visit length (call 34): the guidance's At most a tour, one cell per visit length (merge P3.5b7) */
    ["D.guidance.kinds.*.groups.*.perTour",["length"]]])
  /* the words (merge P3.5b5), each family declared here once by its kind. CONTENT (words: Language · Audience), what a visitor reads and
     hears about the place: the story's and the term pages' elements (every word field of an element kind, core/catalogues.js FIELDS:
     ltext and litems), the blocks' texts and Open Row words, the hero's title and line, the sections' names, the guide's steps (Says,
     Tell me more, After the gesture), the quiz (question, answers, why, hint), the guess's question, the find's name, the suggested
     questions and the tour's end questions, the terms' definitions, the topic names, the mascot's introduction and every word a
     guidance item owns (its Says and their variants, a returning visit's line, its chips: declared by guidance/catalog.js, one per word,
     merge P3.5b7). INTERFACE (ui: Language only), the app's own words: the word table (D.words.tx: CardStrings, Settings, the buttons,
     the onboarding's question, the audiences' and visit lengths' names, the guidance's shared words). Language only too, as data keyed by language, not words:
     Don't say it!'s word and span (D.tour.tourWord, picked from each language's told text), the wall's point names (identity fields) */
  .concat((function(){var f=[];Object.keys(FIELDS).forEach(function(k){FIELDS[k].forEach(function(x){if((x[1]==="ltext"||x[1]==="litems")&&f.indexOf(x[0])<0)f.push(x[0])})});
    var out=[];f.forEach(function(n){["D.poi.story.*.c.","D.poi.story.*.slots.*.","D.poi.card.*.c.","D.wall.terms.*.page.*.c."].forEach(function(p){out.push([p+n,"words"])})});return out})())
  .concat([["D.poi.card.*.orw","words"],["D.poi.hero.title","words"],["D.poi.hero.eyebrow","words"],["D.poi.hero.line","words"],["D.card.sections.*.name","words"],
    ["D.tour.guideSteps.*.text","words"],["D.tour.guideSteps.*.more","words"],["D.tour.guideSteps.*.after","words"],
    ["D.tour.tours.*.written.*.text","words"],["D.tour.tours.*.written.*.more","words"],["D.tour.tours.*.written.*.after","words"],
    ["D.tour.tourQ.*.q","words"],["D.tour.tourQ.*.a.*","words"],["D.tour.tourQ.*.why","words"],["D.tour.tourQ.*.hint","words"],
    ["D.tour.tourGuess.*.q","words"],["D.tour.tourFind.thing","words"],["D.tour.guideAsks.*","words"],["D.guide.teQs.*.*","words"],
    ["D.wall.terms.*.def","words"],["D.wall.terms.*.name","words"],["D.words.tx.guide_intro","words"],["D.words.tx.*","ui"]]);
// Declare one more field (its owner's module: a component option that varies); kind = a SCOPE_KINDS key or a list of dimensions; own =
// the style's own value (see SCOPE_FIELDS)
function scopeDeclare(path,kind,own){SCOPE_FIELDS.push([path,kind,own]);SCOPE_DIMS_OF={};SCOPE_FIELD_OF={}}
// The options of one dimension, from its owner
function scopeOptions(dim){
  if(dim==="theme")return Object.keys(D.app.themes);
  if(dim==="mode")return D.theme.modes.map(function(m){return m.key});
  if(dim==="lang")return(D.wall.langs&&D.wall.langs.list||[]).filter(function(l){return l&&l.code}).map(function(l){return l.code});
  if(dim==="audience")return Object.keys(D.app.audiences);
  if(dim==="length")return Object.keys(D.app.times);
  throw new Error("scope: no dimension "+dim)}
/* a declaration's template matches a path segment by segment ("*" any one) */
function scopeMatch(tpl,path){var a=tpl.split("."),b=path.split(".");if(a.length!==b.length)return false;for(var i=0;i<a.length;i++)if(a[i]!=="*"&&a[i]!==b[i])return false;return true}
// The dimensions a path varies by, in the fixed order, or null when the path declares nothing (memoised per path: every Editor row
// asks it, editor/kit.js rowWarn; a declaration clears it)
var SCOPE_DIMS_OF={};
function scopeDims(path){if(SCOPE_DIMS_OF.hasOwnProperty(path))return SCOPE_DIMS_OF[path];var f=scopeField(path),r=null;
  if(f){var k=f[1],d=typeof k==="string"?SCOPE_KINDS[k]:k;if(!d)throw new Error("scope: "+path+" declares an unknown kind "+k);r=SCOPE_DIMS.filter(function(x){return d.indexOf(x)>=0})}
  return SCOPE_DIMS_OF[path]=r}
// The declaration a path matches, or null (memoised per path; a declaration clears it): a declaration that names the path in full wins
// over a template ("*"), so one word of the table can be declared apart from the rest (a guidance item's words, the introduction)
var SCOPE_FIELD_OF={};
function scopeField(path){if(SCOPE_FIELD_OF.hasOwnProperty(path))return SCOPE_FIELD_OF[path];var r=null,i;
  for(i=0;i<SCOPE_FIELDS.length&&!r;i++)if(SCOPE_FIELDS[i][0]===path)r=SCOPE_FIELDS[i];
  for(i=0;i<SCOPE_FIELDS.length&&!r;i++)if(scopeMatch(SCOPE_FIELDS[i][0],path))r=SCOPE_FIELDS[i];
  return SCOPE_FIELD_OF[path]=r}
/* a design field is one declared of the kind design: an empty cell of it shows the style's own value (call 37 b) */
function scopeIsDesign(path){var f=scopeField(path);return!!f&&f[1]==="design"}
/* the shipped value of a declared field with no own value declared (scopeExpandAll records it as it expands it): every style's own */
var SCOPE_SHIPPED={};
// The style's own value of a design field for some options (what its empty cell shows): its declaration's, else its shipped value
function scopeOwn(path,ctx){var f=scopeField(path),o=f&&f[2];
  if(typeof o==="function")return o(ctx);if(o!==null&&typeof o==="object"){var s=themeStyleOf(ctx.theme);return o.hasOwnProperty(s)?o[s]:""}
  if(o!==undefined)return o;return SCOPE_SHIPPED.hasOwnProperty(path)?SCOPE_SHIPPED[path]:""}
// The cell key of a field for a context (only the dimensions the field varies by, in the fixed order), or null when ctx lacks one
function scopeKey(path,ctx){var d=scopeDims(path);if(!d)return null;var parts=[],bare=scopeIsWord(path);
  for(var i=0;i<d.length;i++){var v=ctx&&ctx[d[i]];if(v==null||v==="")return null;parts.push(bare?v:d[i]+":"+v)}return parts.join("|")}
/* a word field (kind words or ui): its key is its options alone, a fill stays in its language, and the word list counts its empty cells */
function scopeIsWord(path){var f=scopeField(path);return!!f&&SCOPE_WORD_KINDS[f[1]]===true}
// The phone's current options (the profile resolved: core/profile.js; the language: services/language.js)
function scopeNow(){var o=profileOptions(P.profile,D.app,wallThemeAt(null),profileEnv());return{theme:o.theme,mode:o.mode,lang:langNow().lang,audience:o.audience,length:o.length}}
/* a cell is empty when it holds nothing */
function scopeEmpty(v){return v==null||v===""}
/* the table a declared path holds now: an object, or undefined (a wall field not set); a plain value is an error, never read as a cell */
function scopeTable(path){var t=getPath(path);if(t===undefined||(t!==null&&typeof t==="object"&&!Array.isArray(t)))return t;
  throw new Error("scope: "+path+" holds a plain value ("+JSON.stringify(t)+"): a declared field holds cells; write it with scopeSet")}
// The raw cell for some options (ctx: the phone's now when omitted): its value, or "" when it is empty (what the Editor shows)
function scopeCell(path,ctx){var t=scopeTable(path);if(!t)return "";var k=scopeKey(path,ctx||scopeNow());if(k===null)return "";var v=t[k];return scopeEmpty(v)?"":v}
// The value for the phone's options (ctx: the options, the phone's now when omitted): the exact cell; an empty one by the field's kind,
// decided here only: a design cell shows the style's own value, any other cell "" (nothing)
function pv(path,ctx){if(!scopeDims(path))return getPath(path);ctx=ctx||scopeNow();var v=scopeCell(path,ctx);return v===""&&scopeIsDesign(path)?scopeOwn(path,ctx):v}
/* ----- what shows (merge P3.5b6, call 34; round P10.7t, calls 143, 145, 147, study _4.6.1 V2, §6.2-§6.3): never a cell. Each block, story
   row, guide step and place carries ONE tag set, item.tags = {imp, more, len, aud, interests}:
   - imp, its importance (1-10, 1 matters most; study V2): how soon it is told when time is short. The Depth levels are references, never
     targets: Quick is the items of importance 1-3, Normal 1-6, Deep all (DEPTH_LEVELS). An item with no imp is for every Depth (1);
   - more, its Tell me more's importance (a deeper part told after it, 7 or 8 after the migration);
   - len "none": Never, on no visit (a step's old Skip); it is not an importance;
   - aud, the audiences it is for (a list, never empty; all of them is never stored);
   - interests, the wall's interests it is about (Languages & Terms › 8.2, kind Interest; _4.7 §6.6).
   No tags, or no key, means every Depth and every audience: a new item is for everyone. A guide step with its own words has its own
   importance; a step that reads a block or a story row takes that item's. A place's own importance is its hierarchy level's rank
   (world/places.js levelRank); the experience's Depth also says which places show (world/visit-time.js depthOf).
   One reader for every kind: scopeShown(item, ctx), as pv reads a cell; no reader looks at a Depth level's own data.
   Unity: a ShownTags struct {Importance, MoreImportance, Never, Audiences, Interests} on BlockInstanceData, StoryRow, GuideStep and the
   POI, read by one ShownRule.IsShown(tags, options) and ImportanceRule (PROPOSED) ----- */
/* the Depth levels' thresholds (code tokens, App › 1.1 shows them): the highest importance each level tells */
var DEPTH_LEVELS={quick:3,classic:6,deep:10};
/* an item's importance (1 when it has none: for every Depth) */
function scopeImp(item){var v=item&&item.tags&&+item.tags.imp;return v>=1&&v<=10?Math.round(v):1}
/* the first Depth level that tells an importance (Quick for 1-3, Normal for 4-6, Deep for 7-10) */
function depthLevelOf(imp){var ls=Object.keys(DEPTH_LEVELS);for(var i=0;i<ls.length;i++)if(imp<=DEPTH_LEVELS[ls[i]])return ls[i];return ls[ls.length-1]}
/* a Depth level's threshold (an option of D.app.times; an unknown one tells everything) */
function depthTh(len){return DEPTH_LEVELS[len]||10}
// The dimensions an item's tags leave it out of for these options (ctx: the phone's now when omitted): [] when it is shown; "length"
// and / or "audience" (the Editor's reason reads it). o.noImp: the importance is the caller's (a step with its own words reads its block
// for the audience and Never only)
function scopeTagsOff(item,ctx,o){var t=item&&item.tags,out=[];if(!item)return out;ctx=ctx||scopeNow();
  if(t&&t.len==="none")out.push("length");else if(!(o&&o.noImp)&&ctx.length&&scopeImp(item)>depthTh(ctx.length))out.push("length");
  else if(item.level!==undefined&&item.pos&&ctx.length&&typeof depthPlaceOk==="function"&&!depthPlaceOk(item,ctx.length))out.push("length");
  if(t&&t.aud&&t.aud.indexOf(ctx.audience)<0)out.push("audience");return out}
// The one reader: is this item (a block, a story row, a step, a place; null = nothing to restrict) shown for these options?
function scopeShown(item,ctx,o){return!scopeTagsOff(item,ctx,o).length}
// Shown for at least one option (a step at rest: the saved place's numbering, the tour's end step): the reader over every audience and Depth
function scopeShownSome(item){return scopeCombos(["audience","length"]).some(function(c){return scopeShown(item,c)})}
/* a guide step's importance: its own when it has its own words or number, else the block or story row it reads (item) */
function stepImp(st,item){return st&&st.tags&&+st.tags.imp>=1?scopeImp(st):scopeImp(item)}
/* a guide step told at these options: its importance against the Depth, Never and the audience on itself, its item's audience and Never */
function stepShown(st,item,ctx){ctx=ctx||scopeNow();if(!scopeShown(st,ctx,{noImp:true})||item&&!scopeShown(item,ctx,{noImp:true}))return false;return!ctx.length||stepImp(st,item)<=depthTh(ctx.length)}
// The one write of a tag (the Editor's chips): imp = 1-10 ("" clears it: for every Depth); len = "none" (Never) or "" (shown again);
// aud = one audience toggled (the last one left is kept: an item for no audience is Never). No key for everyone
function scopeTagSet(item,dim,v){var t=item.tags||{},as=scopeOptions("audience");
  if(dim==="imp"||dim==="more"){var n=Math.round(+v);if(!(n>=1&&n<=10))delete t[dim];else t[dim]=n}
  else if(dim==="len"){if(v==="none")t.len="none";else delete t.len}
  else if(dim==="aud"){var cur=t.aud||as.slice(),i=cur.indexOf(v);if(i>=0){if(cur.length<2)return false;cur.splice(i,1)}else cur.push(v);
    cur=as.filter(function(a){return cur.indexOf(a)>=0});if(cur.length===as.length)delete t.aud;else t.aud=cur}
  if(Object.keys(t).length)item.tags=t;else delete item.tags;return true}
/* ----- the migration M3, "wow first" (round P10.7t, call 143 e, 145 c; study _4.6.1 §6.3; Unity, PROPOSED: ImportanceRule.Migrate): each
   item's class, then its number. Pure: scopeImpM3(list) over one place's items in the author's order ----- */
/* the classes: W a wow item (a wall moment, a scene, a 3D model, a before / after, the flip), G a game (a quiz, a request that is not a W),
   V pictures (a gallery, a timeline, a carousel, a video, a panorama), T words (text, facts, a paragraph). The numbers by the item's old tag:
   untagged (From Quick), From Normal, Deep only; the heart (the place's first W that moves, else its first W, else its first item) 1; the
   place's opening words (its first T when the heart is not it) and a game's answer 3; Tell me more 7 for pictures, else 8. 10 is the
   author's. The guard: a game is never more important than the item holding its answer */
var IMP_M3={heart:1,opening:3,answer:3,W:{"":2,classic:4,deep:7},G:{"":2,classic:4,deep:7},V:{"":4,classic:5,deep:8},T:{"":5,classic:6,deep:9},more:{V:7,T:8}};
/* list: [{id, cls (W | G | V | T), moves, len ("" | "classic" | "deep" | "none"), ans (the id of the item holding a game's answer), more
   (it has a Tell me more), moreCls, head (a heading: the smallest number of its rows)}]; fresh: no item of the place ranked yet (else the heart
   and the opening words are not picked again: a new item takes its class's number). Returns {id: {imp, more}} */
function scopeImpM3(list,fresh){var out={},open=(list||[]).filter(function(x){return!x.len}),heart=null,opening=null,isAns={};
  if(fresh!==false){heart=open.filter(function(x){return x.cls==="W"&&x.moves&&!x.head})[0]||open.filter(function(x){return x.cls==="W"&&!x.head})[0]||open.filter(function(x){return!x.head})[0]||null;
    var ft=open.filter(function(x){return x.cls==="T"&&!x.head})[0];opening=ft&&ft!==heart?ft:null}
  list.forEach(function(x){if(x.ans)isAns[x.ans]=true});
  list.forEach(function(x){if(x.len==="none"||x.head)return;var col=x.len==="classic"||x.len==="deep"?x.len:"",n=(IMP_M3[x.cls]||IMP_M3.T)[col];
    if(!col){if(x===heart)n=IMP_M3.heart;else if(x===opening)n=Math.min(n,IMP_M3.opening);else if(isAns[x.id])n=Math.min(n,IMP_M3.answer)}
    out[x.id]={imp:n};if(x.more)out[x.id].more=IMP_M3.more[x.moreCls==="V"?"V":"T"]});
  // the guard: a game after the item with its answer
  list.forEach(function(x){if(x.ans&&out[x.id]&&out[x.ans])out[x.id].imp=Math.max(out[x.id].imp,out[x.ans].imp)});
  // a heading: the smallest number of its rows (it shows whenever one of them does)
  list.forEach(function(x,i){if(!x.head)return;var m=10;for(var j=i+1;j<list.length&&!list[j].head;j++)if(out[list[j].id])m=Math.min(m,out[list[j].id].imp);out[x.id]={imp:m}});
  return out}
/* a card block's or story row's class (the page's data: its kind, its pattern's slots, a flip card's Interactive pattern) */
function impClassOf(it){if(!it)return"T";var k=it.kind||"",pat=it.pattern&&typeof patternById==="function"?patternById(it.pattern):null,sl=it.slots||[];
  if(k==="model_3d")return"W";if(k==="before_after"||sl.some(function(q){return q&&(q.before||q.model)}))return"W";if(k==="inline"&&pat&&pat.cat==="Interactive")return"W";
  if(k==="knowledge_check"||k==="poll"||k==="collect")return"G";
  if(/^(gallery|timeline|carousel|video|panorama_360|hotspot_image)$/.test(k)||!k&&sl.some(function(q){return q&&q.img}))return"V";return"T"}
/* one place's items for scopeImpM3: its card blocks (card order), its story rows (story order), its written tour's steps (tour order:
   a step reads its block or row's class, a wall moment or a scene makes it a W that moves, a quiz a G, a step that opens a page words) */
function impM3Items(arr,kind,pt){return(arr||[]).map(function(it){var t=it.tags||{},len=t.len||"";
  if(kind==="step"){var m=/^(b|r):(.+)$/.exec(String(it.ref||"")),ref=m?byId(m[1]==="b"?pt.card||[]:pt.story||[],m[2]):null,cls=impClassOf(ref),ow=it.onWall&&it.onWall!=="none";
    if(ow)cls="W";else if(it.kind==="quiz")cls="G";else if(it.kind==="request"&&cls!=="W")cls="G";else if(it.act==="open")cls="T";
    return{id:it.id,cls:cls,moves:!!ow,len:len,ans:it.ans||"",more:!!it.more,moreCls:"T",read:!it.text,ref:ref,head:/^(teaser|end|intro|recap)$/.test(it.act)?"frame":false}}
  return{id:it.id,cls:impClassOf(it),moves:it.kind==="model_3d",len:len,ans:it.ans||"",more:true,moreCls:impClassOf(it)==="V"?"V":"T",head:it.kind==="heading"}})}
/* apply M3's numbers to the items still without one */
function impM3Apply(todo,res){var n=0;todo.forEach(function(x){var it=x.src,r=res[x.id];if(!r)return;var t=it.tags=it.tags||{};
  if(t.imp==null){t.imp=r.imp;n++}if(t.len&&t.len!=="none")delete t.len});return n}
/* one place's M3 (pt: its card and story; steps: its written tour, or none): the written tour first (a step with its own words gets its
   number, a step that reads gives its number to the item it reads, once), then the card's blocks (the card's own heart and opening words)
   and the story's rows (no second heart when the tour ranked some of them) */
function impM3Place(pt,steps){var n=0,has=function(o){return!!(o&&o.tags&&o.tags.imp!=null)},xsOf=function(arr,kind){var xs=impM3Items(arr,kind,pt);xs.forEach(function(x,i){x.src=arr[i]});return xs};
  if(steps&&steps.length){var xs=xsOf(steps,"step").filter(function(x){return x.head!=="frame"}),
      todo=xs.filter(function(x){return x.read&&x.ref?!has(x.ref):!has(x.src)});
    if(todo.length){var res=scopeImpM3(xs,!xs.some(function(x){return has(x.src)||x.read&&has(x.ref)}));
      todo.forEach(function(x){var r=res[x.id];if(!r)return;var st=x.src;if(st.tags&&st.tags.len&&st.tags.len!=="none"){delete st.tags.len;if(!Object.keys(st.tags).length)delete st.tags}
        var it=x.read&&x.ref?x.ref:st,t=it.tags=it.tags||{};t.imp=r.imp;if(t.len&&t.len!=="none")delete t.len;n++})}}
  [["card","block"],["story","row"]].forEach(function(k){var arr=pt[k[0]]||[],xs=xsOf(arr,k[1]),todo=xs.filter(function(x){return!has(x.src)&&!(x.head&&false)});if(!todo.length)return;
    n+=impM3Apply(todo,scopeImpM3(xs,!xs.some(function(x){return has(x.src)})))});
  return n}
/* a block's or step's Tell me more importance: its own (tags.more), else M3's: 7 for pictures, 8 for words */
function scopeMoreImp(item){var v=item&&item.tags&&+item.tags.more;return v>=1&&v<=10?Math.round(v):IMP_M3.more[impClassOf(item)==="V"?"V":"T"]}
/* the migration (the one rule, run first by scopeExpandAll: a shipped default, an older config, a restored list): the stores the tags
   replace become tags, then go. D.app.audiences.<a>.hidden[ref] (a block "b:" or a story row "r:" hidden for that audience, on every point
   that has it) leaves that audience out of the item's aud (hidden for every audience: Never); a step's len, "notquick" (Not on Quick) its
   From Normal, "deep" its Deep only; a step's skip (Keep / Skip, call 21) its Never; D.app.times.<k>.shortTour / deepDive go (Quick is
   the items from Quick; Deep adds the Deep-only items and Tell me more's deep parts). Returns how many it changed */
function scopeTagsMigrate(){var n=0,A=D.app&&D.app.audiences,TM=D.app&&D.app.times,pts=[D.poi].filter(Boolean);
  /* each store is its domain's: one not loaded (a unit test's D) has nothing to migrate */
  if(typeof POINTS!=="undefined")Object.keys(POINTS).forEach(function(k){if(pts.indexOf(POINTS[k])<0)pts.push(POINTS[k])});
  if(A){var as=Object.keys(A);as.forEach(function(a){var h=A[a].hidden;if(!h)return;Object.keys(h).forEach(function(ref){var m=/^([br]):(.+)$/.exec(ref);if(!h[ref]||!m)return;
      pts.forEach(function(p){var it=byId((m[1]==="b"?p.card:p.story)||[],m[2]);if(!it)return;var t=it.tags=it.tags||{},cur=(t.aud||as).filter(function(x){return x!==a});
        if(cur.length)t.aud=cur;else{delete t.aud;t.len="none"}})});delete A[a].hidden;n++})}
  if(TM){var ls=Object.keys(TM);
    if(D.tour)[D.tour.guideSteps,ui.fullSteps].concat(Object.keys(D.tour.tours||{}).map(function(k){return D.tour.tours[k].written})).forEach(function(list){(list||[]).forEach(function(st){if(st.len===undefined&&st.skip===undefined)return;var t=st.tags=st.tags||{};
      if(st.len==="notquick")t.len=ls[1];else if(st.len==="deep")t.len=ls[ls.length-1];if(st.skip)t.len="none";delete st.len;delete st.skip;n++})});
    ls.forEach(function(k){var T=TM[k];if("shortTour" in T||"deepDive" in T){delete T.shortTour;delete T.deepDive;n++}})}
  /* merge P3.5b7: the guidance's own columns. An item's Only if audience (aud), a beat's audiences (auds) and tour length (tourLen), the
     On the tour group's audiences (auds) become their tags; the group's three caps (perTour, perQuick, perDeep) its At most a tour's
     cells by visit length; an item's line per audience (saysAud) that audience's cells of each of its Says words (the variant's word
     goes); a card section's Shown (shown: Hidden its Never, On the card only its onBar Off); the introduction's own review flag
     (D.guide.introRev, introOk) the word box's AI-draft mark */
  var GI=D.guidance,as2=A?Object.keys(A):[],ls2=TM?Object.keys(TM):[];
  var audTag=function(o,on){var t=o.tags=o.tags||{},keep=as2.filter(function(a){return on.indexOf(a)>=0});if(!keep.length){delete t.aud;t.len="none"}else if(keep.length<as2.length)t.aud=(t.aud||as2).filter(function(a){return keep.indexOf(a)>=0})};
  var tidy=function(o){if(o.tags&&!Object.keys(o.tags).length)delete o.tags};
  if(GI&&GI.items&&as2.length){Object.keys(GI.items).forEach(function(id){var it=GI.items[id];if(!it)return;
      if("aud" in it){if(it.aud)audTag(it,[it.aud]);delete it.aud;n++}
      if("auds" in it){audTag(it,as2.filter(function(a){return it.auds&&it.auds[a]}));delete it.auds;n++}
      if("tourLen" in it){var t=it.tags=it.tags||{};if(it.tourLen==="notquick")t.len=ls2[1];else if(it.tourLen==="deep")t.len=ls2[ls2.length-1];delete it.tourLen;n++}
      if("saysAud" in it){Object.keys(it.saysAud||{}).forEach(function(a){var vk=it.saysAud[a],vw=vk&&D.words.tx[vk];if(!vw)return;
          [].concat(it.says||[]).forEach(function(sk){var sw=D.words.tx[sk];if(!sw||sk===vk)return;scopeWordExpand("D.words.tx."+sk,sw);
            scopeOptions("lang").forEach(function(l){var v=scopeWordCell(vw,{lang:l,audience:a});if(v!=null&&String(v).trim())sw[l+"|"+a]=v})});
          var still=Object.keys(GI.items).some(function(x){var o=GI.items[x];return o&&o!==it&&[].concat(o.says||[],o.saysBack||[],o.saysCard||[]).indexOf(vk)>=0});
          if(!still){delete D.words.tx[vk];Object.keys(TXO).forEach(function(o){var i=TXO[o].indexOf(vk);if(i>=0)TXO[o].splice(i,1)})}});delete it.saysAud;n++}
      tidy(it)});
    (GI.kinds||[]).forEach(function(k){(k.groups||[]).forEach(function(g){if("auds" in g){audTag(g,as2.filter(function(a){return g.auds&&g.auds[a]}));delete g.auds;tidy(g);n++}
      if(("perQuick" in g||"perDeep" in g)&&ls2.length){var c={};ls2.forEach(function(x,i){c["length:"+x]=i===0&&"perQuick" in g?+g.perQuick:i===ls2.length-1&&"perDeep" in g?+g.perDeep:+g.perTour});g.perTour=c;delete g.perQuick;delete g.perDeep;n++}})})}
  if(D.card&&D.card.sections)D.card.sections.forEach(function(s){if(!("shown" in s))return;if(s.shown===false){s.tags=s.tags||{};s.tags.len="none"}if(s.shown==="card")s.onBar=false;else if(!("onBar" in s))s.onBar=true;delete s.shown;n++});
  if(D.guide&&D.guide.introRev){var iw=D.words.tx.guide_intro;Object.keys(D.guide.introRev).forEach(function(l){if(D.guide.introRev[l]!==false||!iw)return;scopeWordExpand("D.words.tx.guide_intro",iw);
      iw.ai=iw.ai||{};as2.forEach(function(a){iw.ai[l+"|"+a]={flags:[]}})});delete D.guide.introRev;delete D.guide.introOk;n++}
  /* merge P3.5b7c (call 45): how much Azu speaks. The Guidance level (preset), Talkativeness (talk), the breathing room, At most a minute
     and a visit, each kind's cap and gap, the 3-point Mix and each audience's guidancePreset become Talkativeness's two fields, cells by
     Audience × Visit length: each audience takes the set it had in force (its guidancePreset's package when it named another than
     Overall's level, else Overall's own values) with Talkativeness's factors applied; the pace is the tighter of the breathing room and
     one tip per 60 / At most a minute s, the ratio the Mix on arrival (its start) and at the end (its end); every visit length the same.
     Then the old keys go. The old packages and factors live here only, for this rule */
  var oldKeys=["preset","talk","breathing","perMinute","perVisit","mix"];
  if(GI&&as2.length&&ls2.length&&(oldKeys.some(function(k){return k in GI})||as2.some(function(a){return"guidancePreset" in A[a]}))){
    var OLD_FIRST={talk:"balanced",breathing:15,perMinute:2,mix:{app:[70,40,15],content:[25,50,60],fun:[5,10,25]}},
      OLD_SETS={first:OLD_FIRST,returning:{talk:"balanced",breathing:20,perMinute:2,mix:{app:[35,20,10],content:[55,65,65],fun:[10,15,25]}},
        family:{talk:"balanced",breathing:12,perMinute:2,mix:{app:[60,35,15],content:[25,40,45],fun:[15,25,40]}},
        expert:{talk:"quiet",breathing:15,perMinute:2,mix:{app:[40,20,10],content:[55,70,70],fun:[5,10,20]}},
        quiet:Object.assign({},OLD_FIRST,{talk:"quiet"}),chatty:Object.assign({},OLD_FIRST,{talk:"chatty"})},
      OLD_TALK={quiet:{room:2,limits:0.4},balanced:{room:1,limits:1},chatty:{room:0.6,limits:1.5}},
      own={talk:GI.talk||OLD_FIRST.talk,breathing:"breathing" in GI?+GI.breathing:OLD_FIRST.breathing,perMinute:"perMinute" in GI?+GI.perMinute:OLD_FIRST.perMinute,mix:GI.mix||OLD_FIRST.mix},
      kinds=Object.keys(own.mix).concat(Object.keys(OLD_FIRST.mix)).filter(function(k,i,l){return l.indexOf(k)===i});
    var pace={},ratio={};kinds.forEach(function(k){ratio[k]={start:{},end:{}}});
    as2.forEach(function(a){var p=A[a].guidancePreset,set=p&&p!==GI.preset&&OLD_SETS[p]?OLD_SETS[p]:own,f=OLD_TALK[set.talk]||OLD_TALK.balanced,
        room=Math.round(+set.breathing*f.room),pm=+set.perMinute>0?Math.max(1,Math.round(+set.perMinute*f.limits)):0,pc=Math.max(room,pm?Math.round(60/pm):0);
      ls2.forEach(function(l){var key="audience:"+a+"|length:"+l;pace[key]=pc;
        kinds.forEach(function(k){var m=(set.mix[k]||[0,0,0]).map(Number);ratio[k].start[key]=m[0];ratio[k].end[key]=m[m.length-1]})});
      delete A[a].guidancePreset});
    GI.pace=pace;GI.ratio=ratio;oldKeys.forEach(function(k){delete GI[k]});n++}
  if(GI&&GI.kinds)GI.kinds.forEach(function(k){if("cap" in k||"gap" in k){delete k.cap;delete k.gap;n++}});
  /* round P10.7t (call 143 e, study _4.6.1 §6.3): the importance. Each place's blocks, story rows and written tour ranked by M3 (once: a
     new item takes its class's number); the items with no duration (a guidance item or group, a card section) keep only their group:
     From Normal becomes 4, Deep only 7 */
  if(typeof POINTS!=="undefined"&&D.tour&&typeof atIsGen==="function"){var open=ui.m&&ui.m.poi||"painting";Object.keys(POINTS).forEach(function(k){var pt=k===open?D.poi:POINTS[k];if(!pt||!pt.card)return;
    var tw=D.tour.tours&&D.tour.tours[k],own=k===open?(ui.fullSteps||D.tour.guideSteps):null,steps=own&&!atIsGen(own)?own:tw&&tw.src==="written"&&tw.written?tw.written:null;n+=impM3Place(pt,steps)})}
  var lenImp=function(o){var t=o&&o.tags;if(!t||t.len!=="classic"&&t.len!=="deep")return;if(t.imp==null)t.imp=t.len==="deep"?7:4;delete t.len;n++};
  if(GI&&GI.items)Object.keys(GI.items).forEach(function(id){lenImp(GI.items[id])});if(GI&&GI.kinds)GI.kinds.forEach(function(k){(k.groups||[]).forEach(lenImp)});
  if(D.card&&D.card.sections)D.card.sections.forEach(lenImp);(D.wall.pois||[]).forEach(lenImp);
  return n}
// Every combination of the options of some dimensions, as contexts
function scopeCombos(dims){var out=[{}];dims.forEach(function(d){var next=[];out.forEach(function(c){scopeOptions(d).forEach(function(o){var n=Object.assign({},c);n[d]=o;next.push(n)})});out=next});return out}
// Every cell of a field: its key, its options, its value and whether it is empty (the ⚠ and the review views read this)
function scopeCells(path){var d=scopeDims(path);if(!d)return[];var t=scopeTable(path)||{};
  return scopeCombos(d).map(function(c){var k=scopeKey(path,c);return{key:k,ctx:c,value:t[k],empty:scopeEmpty(t[k])}})}
// Write one value: the current cell (opts.at: options over the phone's now: the scope bar's, or one audience's column); opts.fill
// (default: "Filling an empty field", ui.scopeFill: For everyone true, Only this option false): the value also goes into every other
// empty cell. A clear (an empty value) empties its own cell only: never copied. An undeclared path is written as it is.
function scopeSet(path,v,opts){opts=opts||{};if(!scopeDims(path)){if(!scopeWordLangSet(path,v,opts))setPath(path,v);return}
  var t=scopeTable(path);if(!t){t={};setPath(path,t)}
  var k=scopeKey(path,Object.assign(scopeNow(),opts.at||{}));if(k===null)throw new Error("scope: no cell of "+path+" for the options now");
  var fill=opts.fill!==undefined?opts.fill:ui.scopeFill!=="one",at=scopeKeyCtx(path,k),word=scopeIsWord(path);
  t[k]=v;if(fill&&!scopeEmpty(v))scopeCells(path).forEach(function(c){if(c.empty&&(!word||c.ctx.lang===at.lang))t[c.key]=v})}
/* a word's language written by its path (a word box's data-path, "D.card.sections.0.name.en": the word and a language): the cell of that
   language and the audience of opts.at (the scope bar's), filled only with opts.fill true; false when the path is not a word's language */
function scopeWordLangSet(path,v,opts){var i=path.lastIndexOf("."),par=path.slice(0,i);if(i<0||!scopeIsWord(par))return false;var w=getPath(par);if(!w||typeof w!=="object")return false;
  scopeWordSet(w,{lang:path.slice(i+1),audience:opts.at&&opts.at.audience||scopeNow().audience},v,opts.fill===true);return true}
/* a cell key's options ({lang: "en", audience: "fun"}) for a path */
function scopeKeyCtx(path,k){var d=scopeDims(path),o={};if(scopeIsWord(path)){k.split("|").forEach(function(v,i){o[d[i]]=v});return o}return scopeKeyOpts(k)}

/* ----- a word read and written by its object (merge P3.5b5): the readers hold the word, not its path (services/language.js wordFor,
   card/blocks.js wordIn, every L), and the Editor's word box writes the object it draws (editor/kit.js kWords). One cell, exactly:
   a content word's lang|audience cell (its key there), an interface word's language cell; never another option's, and no reader looks
   at a word's other keys (a word not yet in its cells, a word built for a moment as {en, pt}, reads its language: Language only).
   Unity: LocalizedString.GetLocalizedString(locale, audience), the content table keyed by locale and audience ----- */
// The cell of one word for some options ({lang, audience}): its value, or undefined when the word has none
function scopeWordCell(w,ctx){if(w==null||typeof w!=="object")return w;var k=ctx.lang+"|"+ctx.audience;return w.hasOwnProperty(k)?w[k]:w[ctx.lang]}
// A word is a content word in its cells (Language · Audience): it holds the cell of these options
function scopeWordIsCells(w,ctx){return w!=null&&typeof w==="object"&&w.hasOwnProperty(ctx.lang+"|"+ctx.audience)}
// Write one word's cell for some options ({lang, audience}); fill (For everyone): the same text also into the other audiences' cells of
// the same language that are empty (a word is never copied into another language); a clear empties its own cell only
function scopeWordSet(w,ctx,v,fill){if(!scopeWordIsCells(w,ctx)){w[ctx.lang]=v;return}w[ctx.lang+"|"+ctx.audience]=v;if(fill)scopeWordFill(w,ctx)}
// For everyone on a word: its cell for these options copied into every other audience's empty cell of the same language
function scopeWordFill(w,ctx){if(!scopeWordIsCells(w,ctx))return;var v=w[ctx.lang+"|"+ctx.audience];if(scopeEmpty(v)||Array.isArray(v)&&!v.length)return;
  scopeOptions("audience").forEach(function(a){var k=ctx.lang+"|"+a;if(w.hasOwnProperty(k)&&(scopeEmpty(w[k])||Array.isArray(w[k])&&!w[k].length))w[k]=Array.isArray(v)?v.slice():v})}
/* the concrete paths of one template ("*" walks every key of the object there) */
function scopeExpandPaths(tpl){var segs=tpl.split("."),out=[];
  (function walk(i,pre,o){if(i===segs.length){out.push(pre.join("."));return}if(o==null||typeof o!=="object")return;
    var keys=segs[i]==="*"?Object.keys(o):[segs[i]];keys.forEach(function(k){if(segs[i]==="*"||k in o)walk(i+1,pre.concat(k),o[k])})})(1,[segs[0]],pathRoot(segs[0]));
  return out}
// Every empty cell of every declared field that is set (a wall field not set follows the app: no cell of its own), in the
// declarations' order: [{path, key, ctx}] (the scope bar's "⚠ n empty" and its list read this)
function scopeEmptyAll(){var out=[];SCOPE_FIELDS.forEach(function(f){if(SCOPE_WORD_KINDS[f[1]]===true)return;scopeExpandPaths(f[0]).forEach(function(p){if(scopeTable(p)===undefined)return;
    scopeCells(p).forEach(function(c){if(c.empty)out.push({path:p,key:c.key,ctx:c.ctx})})})});return out}
// A full table: the same value in every cell of the field, or v(options) per cell
function scopeFull(path,v){var t={};scopeCombos(scopeDims(path)).forEach(function(c){t[scopeKey(path,c)]=typeof v==="function"?v(c):v});return t}
// Every cell of a declared field filled with its declaration's own value per style (V7d3: a per-style default table, never asked at draw time)
function scopeFullOwn(path){return scopeFull(path,function(c){return scopeOwn(path,c)})}
// On load: every declared field still holding a plain value (the shipped defaults, an older config, a restored list) is expanded into
// its cells, the value the phone showed for every combination (recorded as its shipped value), the stores of what shows become tags
// first (scopeTagsMigrate); a table keyed by other dimensions (an
// older config: the card's named looks were Style · Audience until call 37 a) or by an option a dimension renamed (the three audiences
// until call 33 d) is re-keyed (scopeRekey); a field already in its cells, or a wall field not set, is left as it is; a domain's own record
// migration joins at scope.migrate (round B2: a place's Today string becomes its record, world/places.js)
/* call 113 b: a step's tapped word was one position for every version of its line ("word:N", the Gesture row's and the On the wall row's):
   it becomes the word of Expert EN's version, the one it was tapped in when nothing else is known (world/wall-moments.js stepMomentMigrate) */
function scopeStepWordsMigrate(){var n=0;if(!D.tour||typeof stepMomentMigrate==="undefined")return 0;var def=scopeKey("D.tour.guideSteps.0.text",{lang:"en",audience:"expert"});
  [D.tour.guideSteps,ui.fullSteps].concat(Object.keys(D.tour.tours||{}).map(function(k){return D.tour.tours[k].written})).forEach(function(list){(list||[]).forEach(function(st){
    if(stepMomentMigrate(st,"gestureAt","gestureWord",st.gestureIn,def))n++;if(stepMomentMigrate(st,"onWallAt","onWallWord",st.onWallIn,def))n++})});return n}
function scopeExpandAll(){var n=scopeTagsMigrate()+scopeStepWordsMigrate()+pipe("scope.migrate",0),done={};SCOPE_FIELDS.forEach(function(f){scopeExpandPaths(f[0]).forEach(function(p){if(done[p])return;done[p]=1;var v=getPath(p);
    if(v===undefined)return;if(scopeIsWord(p)){if(scopeWordExpand(p,v))n++;return}
    if(v!==null&&typeof v==="object"){if(scopeOtherKeys(p,v)){setPath(p,scopeRekey(p,v));n++}return}
    SCOPE_SHIPPED[p]=v;setPath(p,scopeFull(p,v));n++})});return n}
/* a word on load (merge P3.5b5): an interface word is already its cells ({en, pt}); a content word written by language (its shape before
   b5, {en, pt}: a shipped default, an older config, a word just added) becomes its Language · Audience cells, each audience's cell its
   language's text (so every audience reads what it read); a content word in its cells gets an empty cell for an option added since (a
   new language: the visitor sees nothing there until it is written). A list word (an element's items) is a list in every cell */
function scopeWordExpand(p,v){if(scopeField(p)[1]!=="words"||v===null||typeof v!=="object"||Array.isArray(v))return false;
  var cs=scopeCells(p),list=scopeOptions("lang").some(function(l){return Array.isArray(v[l])})||cs.some(function(c){return Array.isArray(c.value)}),
    blank=function(){return list?[]:""},copy=function(x){return x==null?blank():Array.isArray(x)?x.slice():x};
  if(cs.some(function(c){return c.value!==undefined})){var n=0;cs.forEach(function(c){if(c.value===undefined){v[c.key]=blank();n++}});return n>0}
  var t=scopeFull(p,function(c){return copy(v[c.lang])});scopeOptions("lang").forEach(function(l){delete v[l]});Object.assign(v,t);return true}
/* the options a dimension renamed (call 33 d: the three audiences became two): an older config's cell keyed by one is read as the cell
   of its new option, and an option left out (the old Expert's own picks, which do not carry) is dropped. Read only by scopeRekey, on
   load: no reader ever meets an old option */
var SCOPE_RENAMED={audience:{explorer:"expert",family:"fun"}};
/* the dimensions renamed (V7a: the visitor's Style became the Theme, its options kept): an older cell key's dimension read as its new name */
var SCOPE_RENAMED_DIMS={style:"theme"};
/* a cell key's options, {dim: option} */
function scopeKeyOpts(k){var o={};k.split("|").forEach(function(x){var i=x.indexOf(":"),d=x.slice(0,i);o[SCOPE_RENAMED_DIMS[d]||d]=x.slice(i+1)});return o}
/* a table of an older config: its keys name other dimensions than its field's declaration, or an option a dimension renamed */
function scopeOtherKeys(path,t){var d=scopeDims(path).join();return Object.keys(t).some(function(k){var o=scopeKeyOpts(k);
  return Object.keys(o).join()!==d||k.split("|").some(function(x){return SCOPE_RENAMED_DIMS.hasOwnProperty(x.slice(0,x.indexOf(":")))})||Object.keys(o).some(function(dim){return SCOPE_RENAMED[dim]&&SCOPE_RENAMED[dim].hasOwnProperty(o[dim])})})}
// Migrate a table of an older config: its renamed options first (SCOPE_RENAMED: Explorer's cell becomes Expert's, Family's Fun's; a
// table that names one is old, so its own "expert" is the old Expert's and is dropped); then each new cell takes the old cell of the same
// options, the visitor's default option (App › 1.1) standing for a dimension the field no longer has (Expert for the audience, Explorer's
// before: nothing changes for the default visitor); a dimension the old keys lacked takes the same value in each of its options; with no
// old cell, the new cell is empty
function scopeRekey(path,t){var d=scopeDims(path),def=profileDims(profileDefaults()),keys=Object.keys(t),
    renamed=function(dim){var m=SCOPE_RENAMED[dim];return m&&keys.some(function(k){return m.hasOwnProperty(scopeKeyOpts(k)[dim])})?m:null},
    old=keys.map(function(k){var o=scopeKeyOpts(k);
      Object.keys(o).forEach(function(dim){var m=renamed(dim);if(m)o[dim]=m.hasOwnProperty(o[dim])?m[o[dim]]:null});
      return{o:o,v:t[k]}}).filter(function(x){return Object.keys(x.o).every(function(dim){return x.o[dim]!==null})});
  return scopeFull(path,function(c){var m=old.filter(function(x){return Object.keys(x.o).every(function(dim){return x.o[dim]===(d.indexOf(dim)>=0?c[dim]:def[dim])})})[0];
    return m&&!scopeEmpty(m.v)?m.v:""})}
