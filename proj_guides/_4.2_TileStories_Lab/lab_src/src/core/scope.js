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
/* the kinds: what a field of each kind varies by (call 33 g; call 34 keeps "what shows and how much" out of the cells) */
var SCOPE_KINDS={design:["style","mode"],words:["lang","audience"]};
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
    ["D.guide.azuStyle",["audience"]],["D.guide.azuModel",["audience"]]]);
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
function scopeKey(path,ctx){var d=scopeDims(path);if(!d)return null;var parts=[];
  for(var i=0;i<d.length;i++){var v=ctx&&ctx[d[i]];if(v==null||v==="")return null;parts.push(d[i]+":"+v)}return parts.join("|")}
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
function scopeSet(path,v,opts){opts=opts||{};if(!scopeDims(path)){setPath(path,v);return}
  var t=scopeTable(path);if(!t){t={};setPath(path,t)}
  var k=scopeKey(path,Object.assign(scopeNow(),opts.at||{}));if(k===null)throw new Error("scope: no cell of "+path+" for the options now");
  var fill=opts.fill!==undefined?opts.fill:ui.scopeFill!=="one";
  t[k]=v;if(fill&&!scopeEmpty(v))scopeCells(path).forEach(function(c){if(c.empty)t[c.key]=v})}
/* the concrete paths of one template ("*" walks every key of the object there) */
function scopeExpandPaths(tpl){var segs=tpl.split("."),out=[];
  (function walk(i,pre,o){if(i===segs.length){out.push(pre.join("."));return}if(o==null||typeof o!=="object")return;
    var keys=segs[i]==="*"?Object.keys(o):[segs[i]];keys.forEach(function(k){if(segs[i]==="*"||k in o)walk(i+1,pre.concat(k),o[k])})})(1,[segs[0]],pathRoot(segs[0]));
  return out}
// Every empty cell of every declared field that is set (a wall field not set follows the app: no cell of its own), in the
// declarations' order: [{path, key, ctx}] (the scope bar's "⚠ n empty" and its list read this)
function scopeEmptyAll(){var out=[];SCOPE_FIELDS.forEach(function(f){scopeExpandPaths(f[0]).forEach(function(p){if(scopeTable(p)===undefined)return;
    scopeCells(p).forEach(function(c){if(c.empty)out.push({path:p,key:c.key,ctx:c.ctx})})})});return out}
// A full table: the same value in every cell of the field, or v(options) per cell
function scopeFull(path,v){var t={};scopeCombos(scopeDims(path)).forEach(function(c){t[scopeKey(path,c)]=typeof v==="function"?v(c):v});return t}
// On load: every declared field still holding a plain value (the shipped defaults, an older config, a restored list) is expanded into
// its cells, the value the phone showed for every combination (recorded as its shipped value); a table keyed by other dimensions (an
// older config: the card's named looks were Style · Audience until call 37 a) or by an option a dimension renamed (the three audiences
// until call 33 d) is re-keyed (scopeRekey); a field already in its cells, or a wall field not set, is left as it is
function scopeExpandAll(){var n=0;SCOPE_FIELDS.forEach(function(f){scopeExpandPaths(f[0]).forEach(function(p){var v=getPath(p);
    if(v===undefined)return;if(v!==null&&typeof v==="object"){if(scopeOtherKeys(p,v)){setPath(p,scopeRekey(p,v));n++}return}
    SCOPE_SHIPPED[p]=v;setPath(p,scopeFull(p,v));n++})});return n}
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
