/* The scope (merge P3.5b, call 33; STATE_MAP.md "The cells"): the one place a value that varies by the visitor's options is read and
   written. Five dimensions, fixed: style, mode, lang, audience, length (the order of every cell key). Each one's options are data, read
   from the dimension's one owner (never copied here): style = the theme's look options, mode = the theme's modes, lang = the wall's
   languages, audience = D.app.audiences, length = D.app.times.
   A DECLARED field holds one cell per combination of the options of the dimensions it varies by, in place in D: its value IS its cell
   table, {"style:premium|mode:light": "heritage", ...}. What a field varies by is declared once, by kind (SCOPE_KINDS: design = Style ·
   Mode, words = Language · Audience; call 34: what shows is a tag on the content, never a cell), or by the row itself (SCOPE_FIELDS).
   Reading: pv(path) is the cell for the phone's options, exactly, never another option's. An empty cell (call 37 b) is decided here by
   the field's kind, in one place: a DESIGN cell shows the style's own value (scopeOwn: what the declaration names as the style's own,
   e.g. Playful's Cobalt accent, the theme's token for that style and mode); any other cell (a word, a picture) is "" and shows nothing.
   scopeCell(path) is the raw cell ("" when empty): the Editor's controls and the ⚠ read it. Writing: scopeSet(path, v) writes the current cell; with fill (0 · Editor tools › "Filling an empty field": For everyone,
   the default, ui.scopeFill) the same value goes into every other EMPTY cell of the field, and a cell that has a value is never touched;
   a clear ("") empties its own cell only, never copied. An undeclared path reads and writes as it is (getPath / setPath), so every
   Editor row reads with pv and writes with scopeSet (at the scope bar's options: editor/kit.js scopeBarAt).
   Unity: one ProfileValues service (plain C#: a cell table per declared field, Get(field, options) / Set(field, value, fill)) over a
   ScopeDimensions asset (the five dimensions, each pointing at its options' owner: the ThemeAsset's styles and modes, the wall's
   languages, AudienceSettings, TimeSettings) and the field declarations (an attribute on the config field, by kind). */
var SCOPE_DIMS=["style","mode","lang","audience","length"];
/* the kinds: what a field of each kind varies by (call 33 g; call 34 keeps "what shows and how much" out of the cells): design (Style ·
   Mode), words (Language · Audience: the content's words, what a visitor reads and hears about the place, merge P3.5b5) and ui (Language
   only: the app's own words, its interface) */
var SCOPE_KINDS={design:["style","mode"],words:["lang","audience"],ui:["lang"]};
/* a word's cell key is its options alone, in the fixed order: "en|fun" for a content word, "en" for an interface word, so an interface
   word's {en, pt} is already its two cells (the word table, CardStrings) and a content word reads as its language and its audience */
var SCOPE_WORD_KINDS={words:true,ui:true};
/* the declared fields: [a path ("*" = any one key or index), its kind or the dimensions the row declares itself, the style's own value].
   Design varies only by Style and Mode (call 37 a): the theme's knobs and the card's named looks are design; the audience changes only
   content. The mascot's character, who the visitor meets, varies by Audience alone (1.1's Character column, one value per audience
   whatever the style). The style's own value (call 37 b), what an empty design cell shows: a function of the cell's options, a value per
   style ({premium, playful}), or one value; none declared = the field's shipped value (scopeExpandAll records it). The components'
   options declare theirs on the option (varies and def, components/registry.js) */
var SCOPE_KNOB_SLOTS=["accent","roundness","density","glass","motion","edges","cards","shadows","focus"];
var SCOPE_FIELDS=[]
  .concat(SCOPE_KNOB_SLOTS.map(function(k){return["D.app.theme."+k,"design",function(c){return themeStyleOwn(c.style,k)}]}))
  .concat(SCOPE_KNOB_SLOTS.map(function(k){return["D.wall.theme."+k,"design",function(c){return themeStyleOwn(c.style,k)}]}))
  .concat([["D.card.secCfg.start","design"],["D.card.secCfg.divSec","design"],["D.card.secCfg.divider","design"],
    ["D.card.secCfg.motion","design"],["D.card.sections.*.start","design"],["D.card.cardCfg.topBand","design"],
    ["D.guide.azuStyle",["audience"]],["D.guide.azuModel",["audience"]]])
  /* the words (merge P3.5b5), each family declared here once by its kind. CONTENT (words: Language · Audience), what a visitor reads and
     hears about the place: the story's and the term pages' elements (every word field of an element kind, core/catalogues.js FIELDS:
     ltext and litems), the blocks' texts and Open Row words, the hero's title and line, the sections' names, the guide's steps (Says,
     Tell me more, After the gesture), the quiz (question, answers, why, hint), the guess's question, the find's name, the suggested
     questions and the tour's end questions, the terms' definitions, the topic names and the mascot's introduction. INTERFACE (ui:
     Language only), the app's own words: the word table (D.words.tx: CardStrings, Settings, the buttons, the onboarding's question, the
     audiences' and visit lengths' names, the guidance's lines until P3.5b7). Language only too, as data keyed by language, not words:
     Don't say it!'s word and span (D.tour.tourWord, picked from each language's told text), the wall's point names (identity fields) */
  .concat((function(){var f=[];Object.keys(FIELDS).forEach(function(k){FIELDS[k].forEach(function(x){if((x[1]==="ltext"||x[1]==="litems")&&f.indexOf(x[0])<0)f.push(x[0])})});
    var out=[];f.forEach(function(n){["D.poi.story.*.c.","D.poi.story.*.slots.*.","D.poi.card.*.c.","D.wall.terms.*.page.*.c."].forEach(function(p){out.push([p+n,"words"])})});return out})())
  .concat([["D.poi.card.*.orw","words"],["D.poi.hero.title","words"],["D.poi.hero.eyebrow","words"],["D.poi.hero.line","words"],["D.card.sections.*.name","words"],
    ["D.tour.guideSteps.*.text","words"],["D.tour.guideSteps.*.more","words"],["D.tour.guideSteps.*.after","words"],
    ["D.tour.tours.*.written.*.text","words"],["D.tour.tours.*.written.*.more","words"],["D.tour.tours.*.written.*.after","words"],
    ["D.tour.tourQ.*.q","words"],["D.tour.tourQ.*.a.*","words"],["D.tour.tourQ.*.why","words"],["D.tour.tourQ.*.hint","words"],
    ["D.tour.tourGuess.*.q","words"],["D.tour.tourFind.thing","words"],["D.tour.guideAsks.*","words"],["D.guide.teQs.*.*","words"],
    ["D.wall.terms.*.def","words"],["D.wall.lenses.*.name","words"],["D.words.tx.guide_intro","words"],["D.words.tx.*","ui"]]);
// Declare one more field (its owner's module: a component option that varies); kind = a SCOPE_KINDS key or a list of dimensions; own =
// the style's own value (see SCOPE_FIELDS)
function scopeDeclare(path,kind,own){SCOPE_FIELDS.push([path,kind,own]);SCOPE_DIMS_OF={};SCOPE_FIELD_OF={}}
// The options of one dimension, from its owner
function scopeOptions(dim){
  if(dim==="style")return D.theme.knobs.filter(function(o){return o.knob==="style"}).map(function(o){return o.option});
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
// The declaration a path matches, or null (memoised per path; a declaration clears it)
var SCOPE_FIELD_OF={};
function scopeField(path){if(SCOPE_FIELD_OF.hasOwnProperty(path))return SCOPE_FIELD_OF[path];var r=null;
  for(var i=0;i<SCOPE_FIELDS.length;i++)if(scopeMatch(SCOPE_FIELDS[i][0],path)){r=SCOPE_FIELDS[i];break}
  return SCOPE_FIELD_OF[path]=r}
/* a design field is one declared of the kind design: an empty cell of it shows the style's own value (call 37 b) */
function scopeIsDesign(path){var f=scopeField(path);return!!f&&f[1]==="design"}
/* the shipped value of a declared field with no own value declared (scopeExpandAll records it as it expands it): every style's own */
var SCOPE_SHIPPED={};
// The style's own value of a design field for some options (what its empty cell shows): its declaration's, else its shipped value
function scopeOwn(path,ctx){var f=scopeField(path),o=f&&f[2];
  if(typeof o==="function")return o(ctx);if(o!==null&&typeof o==="object")return o.hasOwnProperty(ctx.style)?o[ctx.style]:"";
  if(o!==undefined)return o;return SCOPE_SHIPPED.hasOwnProperty(path)?SCOPE_SHIPPED[path]:""}
// The cell key of a field for a context (only the dimensions the field varies by, in the fixed order), or null when ctx lacks one
function scopeKey(path,ctx){var d=scopeDims(path);if(!d)return null;var parts=[],bare=scopeIsWord(path);
  for(var i=0;i<d.length;i++){var v=ctx&&ctx[d[i]];if(v==null||v==="")return null;parts.push(bare?v:d[i]+":"+v)}return parts.join("|")}
/* a word field (kind words or ui): its key is its options alone, a fill stays in its language, and the word list counts its empty cells */
function scopeIsWord(path){var f=scopeField(path);return!!f&&SCOPE_WORD_KINDS[f[1]]===true}
// The phone's current options (the profile resolved: core/profile.js; the language: services/language.js)
function scopeNow(){var o=profileOptions(P.profile,D.app,wallThemeAt(null),profileEnv());return{style:o.style,mode:o.mode,lang:langNow().lang,audience:o.audience,length:o.length}}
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
// On load: every declared field still holding a plain value (the shipped defaults, an older config, a restored list) is expanded into
// its cells, the value the phone showed for every combination (recorded as its shipped value); a table keyed by other dimensions (an
// older config: the card's named looks were Style · Audience until call 37 a) or by an option a dimension renamed (the three audiences
// until call 33 d) is re-keyed (scopeRekey); a field already in its cells, or a wall field not set, is left as it is
function scopeExpandAll(){var n=0,done={};SCOPE_FIELDS.forEach(function(f){scopeExpandPaths(f[0]).forEach(function(p){if(done[p])return;done[p]=1;var v=getPath(p);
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
/* a cell key's options, {dim: option} */
function scopeKeyOpts(k){var o={};k.split("|").forEach(function(x){var i=x.indexOf(":");o[x.slice(0,i)]=x.slice(i+1)});return o}
/* a table of an older config: its keys name other dimensions than its field's declaration, or an option a dimension renamed */
function scopeOtherKeys(path,t){var d=scopeDims(path).join();return Object.keys(t).some(function(k){var o=scopeKeyOpts(k);
  return Object.keys(o).join()!==d||Object.keys(o).some(function(dim){return SCOPE_RENAMED[dim]&&SCOPE_RENAMED[dim].hasOwnProperty(o[dim])})})}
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
