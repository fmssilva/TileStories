/* The scope (merge P3.5b, call 33; STATE_MAP.md "The cells"): the one place a value that varies by the visitor's options is read and
   written. Five dimensions, fixed: style, mode, lang, audience, length (the order of every cell key). Each one's options are data, read
   from the dimension's one owner (never copied here): style = the theme's look options, mode = the theme's modes, lang = the wall's
   languages, audience = D.app.audiences, length = D.app.times.
   A DECLARED field holds one cell per combination of the options of the dimensions it varies by, in place in D: its value IS its cell
   table, {"style:premium|mode:light": "heritage", ...}. What a field varies by is declared once, by kind (SCOPE_KINDS: design = Style ·
   Mode, words = Language · Audience; call 34: what shows is a tag on the content, never a cell), or by the row itself (SCOPE_FIELDS).
   Reading: pv(path) is the cell for the phone's options, exactly; an empty cell is "" (its reader shows nothing), never another
   option's. Writing: scopeSet(path, v) writes the current cell; with fill (0 · Editor tools › "Filling an empty field": For everyone,
   the default, ui.scopeFill) the same value goes into every other EMPTY cell of the field, and a cell that has a value is never touched;
   a clear ("") empties its own cell only, never copied. An undeclared path reads and writes as it is (getPath / setPath), so every
   Editor row reads with pv and writes with scopeSet (at the scope bar's options: editor/kit.js scopeBarAt).
   Unity: one ProfileValues service (plain C#: a cell table per declared field, Get(field, options) / Set(field, value, fill)) over a
   ScopeDimensions asset (the five dimensions, each pointing at its options' owner: the ThemeAsset's styles and modes, the wall's
   languages, AudienceSettings, TimeSettings) and the field declarations (an attribute on the config field, by kind). */
var SCOPE_DIMS=["style","mode","lang","audience","length"];
/* the kinds: what a field of each kind varies by (call 33 g; call 34 keeps "what shows and how much" out of the cells) */
var SCOPE_KINDS={design:["style","mode"],words:["lang","audience"]};
/* the declared fields: a path ("*" = any one key or index) and its kind, or the dimensions the row declares itself (a named look varies
   by Style and Audience: call 33 g, D4; the mascot's character, who the visitor meets, by Audience alone: 1.1's Character column, one
   value per audience whatever the style). The components' options declare theirs on the option (varies, components/registry.js) */
var SCOPE_KNOB_SLOTS=["accent","roundness","density","glass","motion","edges","cards","shadows","focus"];
var SCOPE_FIELDS=[]
  .concat(SCOPE_KNOB_SLOTS.map(function(k){return["D.app.theme."+k,"design"]}))
  .concat(SCOPE_KNOB_SLOTS.map(function(k){return["D.wall.theme."+k,"design"]}))
  .concat([["D.card.secCfg.start",["style","audience"]],["D.card.secCfg.divSec",["style","audience"]],["D.card.secCfg.divider",["style","audience"]],
    ["D.card.secCfg.motion",["style","audience"]],["D.card.sections.*.start",["style","audience"]],["D.card.cardCfg.topBand",["style","audience"]],
    ["D.guide.azuStyle",["audience"]],["D.guide.azuModel",["audience"]]]);
// Declare one more field (its owner's module: a component option that varies); kind = a SCOPE_KINDS key or a list of dimensions
function scopeDeclare(path,kind){SCOPE_FIELDS.push([path,kind]);SCOPE_DIMS_OF={}}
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
function scopeDims(path){if(SCOPE_DIMS_OF.hasOwnProperty(path))return SCOPE_DIMS_OF[path];var r=null;
  for(var i=0;i<SCOPE_FIELDS.length;i++)if(scopeMatch(SCOPE_FIELDS[i][0],path)){var k=SCOPE_FIELDS[i][1],d=typeof k==="string"?SCOPE_KINDS[k]:k;
    if(!d)throw new Error("scope: "+path+" declares an unknown kind "+k);r=SCOPE_DIMS.filter(function(x){return d.indexOf(x)>=0});break}
  return SCOPE_DIMS_OF[path]=r}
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
// The value for the phone's options (ctx: the options, the phone's now when omitted): the exact cell, or "" when it is empty
function pv(path,ctx){if(!scopeDims(path))return getPath(path);var t=scopeTable(path);if(!t)return "";
  var k=scopeKey(path,ctx||scopeNow());if(k===null)return "";var v=t[k];return scopeEmpty(v)?"":v}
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
// its cells, the value the phone showed for every combination; a field already in cells, or a wall field not set, is left as it is
function scopeExpandAll(){var n=0;SCOPE_FIELDS.forEach(function(f){scopeExpandPaths(f[0]).forEach(function(p){var v=getPath(p);
    if(v===undefined||(v!==null&&typeof v==="object"))return;setPath(p,scopeFull(p,v));n++})});return n}
