/* The finder's pure rules (round P10.7b, call 141 a; study _4.6 S1, S10, §5.2-§5.3): one finder answers every "find X" in the app: the
   search field on Main AR and in Explore (world/find.js) and the agent's find (agent/tools.js). No drawing, no state: its callers pass in
   what it searches; tests/test13k runs it in Node on the Lab wall's real places, sections, finds and Terms.
   - What it searches: a place's names (every language), its keywords, the synonyms of the wall's Terms (8.2) that touch its names or
     keywords, its category's names (a category's name lists its places: "religious"), a section's names, a find's names (the hunt's
     details), or any target a caller builds (the agent's blocks, pages and points).
   - How it matches: lower case and accents folded ("paco" finds "Paço"), each query word a word's prefix ("pal" -> "Palace"), else a
     substring of the name (3 letters or more), and one typo (an edit, a swap) for a word of 5 letters or more, used only when nothing
     matched exactly (the field then says "Did you mean …").
   - How it ranks: places, then sections, then details; then the match (the name's prefix, the name, a keyword, a synonym, the category);
     then near you (the section you stand in, then the distance along the wall); then the level; then the wall's order.
   - Hidden ids: a running game names its answers (ctx.hidden: an entry's id or its find tag) and the finder leaves them out, counting
     the ones the words would have found (res.hid: the field offers the game's hint instead, round P10.7e, S8).
   - The facets (round P10.7c's categories; round P10.7e's interests and 1755 fate, study _4.7 §6.6): a place's categories are a list, its
     main one and up to two Also (each searched by its names, each a filter's chip); ctx.filter {cats, ints, fates, sec} keeps the places
     through the one reader facetFilter (any value within a facet, every facet chosen), and the chips and the sheet count the typed words'
     places per value (findFacetCounts).
   Unity (PROPOSED): PlaceFinder (FindQuery) over a SearchIndex (FindEntry rows), plain C# EditMode-tested on the same fixtures. */
var FIND_RULES={rows:5,rowsL:4,typoFrom:5,substrFrom:3,recentKept:6,recentShown:3,nearShown:3,liveMs:300};
/* the match tiers, best first: a word's prefix in the name, a substring of the name, a keyword, a synonym, the category's name; a typo last */
var FIND_TIERS={name:0,sub:1,key:2,syn:3,cat:4,typo:9};
var FIND_KINDS={place:0,target:0,section:1,detail:2};
/* a text folded for matching: lower case, accents off (NFD marks dropped), every other sign a space; each letter keeps its place, so a
   match's offsets mark the original text (findMarks) */
function foldText(s){return String(s==null?"":s).normalize("NFD").replace(/[\u0300-\u036f]/g,"").normalize("NFC").toLowerCase().replace(/[^a-z0-9]/g," ")}
/* a text's words, folded (empty ones dropped) */
function findWords(s){return foldText(s).split(" ").filter(Boolean)}
/* a word's text in every language a word object holds ({en, pt}, a TAud's "en|fun" cells), or the string itself */
function findTexts(w){if(w==null)return[];if(typeof w==="string")return[w];return Object.keys(w).map(function(k){return w[k]}).filter(function(x){return typeof x==="string"&&x})}
/* a comma list's items (a keyword field, a Terms row's words) in every language */
function findList(w){var out=[];findTexts(w).forEach(function(s){s.split(",").forEach(function(x){x=x.trim();if(x)out.push(x)})});return out}
/* one entry the finder searches: o {id, kind, names, keys, syns, cats (arrays of texts), at (0..1 along the wall, or null), sec (its
   section's id), level (1 = the most important), order (the wall's order), also (a find tag), n (a section's places), soon, catKeys (a
   place's categories: its main one, then its Also), ints (its interests' ids, _4.7 §6.6), fate (its 1755 fate: lost, damaged, survived
   or ""), today (round P10.7f: "standing" when it still stands, PLACE_TODAY)}. Each text field is kept folded */
function findEntry(o){var f=function(a){return(a||[]).map(foldText).map(function(s){return s.replace(/\s+/g," ").trim()}).filter(Boolean)};
  return{id:o.id,kind:o.kind||"place",also:o.also||"",at:o.at==null?null:o.at,sec:o.sec||"",level:o.level||9,order:o.order||0,n:o.n||0,soon:!!o.soon,catKeys:o.catKeys||[],ints:o.ints||[],fate:o.fate||"",today:o.today||"",eras:o.eras||[],
    f:{name:f(o.names),key:f(o.keys),syn:f(o.syns),cat:f(o.cats)}}}
/* the synonym groups of the wall's Terms (a row's words, every one equal for the search) that touch these texts (a group's word is one
   of the texts' words, or a phrase of them): their words */
function findSynonyms(texts,groups){var hay=" "+(texts||[]).map(foldText).join(" ").replace(/\s+/g," ")+" ",out=[];
  (groups||[]).forEach(function(g){var ws=g.map(foldText).map(function(s){return s.replace(/\s+/g," ").trim()}).filter(Boolean);
    if(ws.some(function(w){return hay.indexOf(" "+w+" ")>=0}))g.forEach(function(w){if(out.indexOf(w)<0)out.push(w)})});return out}
/* the wall's entries: src {places [{id, name, keywords, category, also (up to two more category keys), level, pos, soon, ints, fate}], cats [{key, name}], plane {w}, sections [{id, name,
   x0, x1}], finds [{id, find, name, box}], terms [{words}] (each row a synonym group)}. A place's section is the one its x falls in */
function findEntriesOf(src){var W=src.plane&&src.plane.w||1,secs=src.sections||[],groups=(src.terms||[]).map(function(t){return findList(t.words)}),
    secOf=function(x){var s=secs.filter(function(z){return x>=z.x0&&x<z.x1})[0]||secs[secs.length-1];return s?s.id:""},catOf=function(k){return(src.cats||[]).filter(function(c){return c.key===k})[0]},
    out=[];
  (src.places||[]).forEach(function(p,i){var names=findTexts(p.name),keys=findList(p.keywords),ck=[p.category].concat(p.also||[]).filter(function(k){return!!catOf(k)}),
      cn=[];ck.forEach(function(k){cn=cn.concat(findTexts(catOf(k).name))});
    out.push(findEntry({id:p.id,kind:"place",names:names,keys:keys,syns:findSynonyms(names.concat(keys),groups),cats:cn,catKeys:ck,ints:p.ints,fate:p.fate,today:placeToday(p),eras:typeof placeEras==="function"&&typeof termsOf==="function"?placeEras(p,termsOf("era")):[],at:p.pos.x/W,sec:secOf(p.pos.x),level:levelRank(p,src.levels),order:i,soon:p.soon}))});
  secs.forEach(function(s,i){out.push(findEntry({id:s.id,kind:"section",names:findTexts(s.name),at:(s.x0+s.x1)/2/W,sec:s.id,level:5,order:i,n:(src.places||[]).filter(function(p){return secOf(p.pos.x)===s.id}).length}))});
  (src.finds||[]).forEach(function(z,i){var x=(z.box.x0+z.box.x1)/2;out.push(findEntry({id:z.id,kind:"detail",also:z.find,names:findTexts(z.name),at:x/W,sec:secOf(x),level:6,order:i}))});
  return out}
/* two words one edit apart (an insertion, a deletion, a substitution, or two neighbours swapped: optimal string alignment distance 1) */
function findNear1(a,b){if(a===b)return true;var la=a.length,lb=b.length;if(Math.abs(la-lb)>1)return false;var i=0;while(i<la&&i<lb&&a[i]===b[i])i++;
  if(la===lb)return a.slice(i+1)===b.slice(i+1)||(a[i]===b[i+1]&&a[i+1]===b[i]&&a.slice(i+2)===b.slice(i+2));
  return la<lb?a.slice(i)===b.slice(i+1):a.slice(i+1)===b.slice(i)}
/* one query word against an entry: its best tier (FIND_TIERS), or -1 */
function findWordTier(e,w){var best=-1,pre=function(arr){return arr.some(function(s){return s.split(" ").some(function(t){return t.indexOf(w)===0})})},take=function(t){if(best<0||t<best)best=t};
  if(pre(e.f.name))take(FIND_TIERS.name);else if(w.length>=FIND_RULES.substrFrom&&e.f.name.some(function(s){return s.indexOf(w)>=0}))take(FIND_TIERS.sub);
  if(best<0&&pre(e.f.key))take(FIND_TIERS.key);if(best<0&&pre(e.f.syn))take(FIND_TIERS.syn);if(best<0&&pre(e.f.cat))take(FIND_TIERS.cat);return best}
/* one query word one typo away from an entry's word (the whole word, or the start of a longer one) */
function findWordTypo(e,w){if(w.length<FIND_RULES.typoFrom)return false;var all=e.f.name.concat(e.f.key,e.f.syn,e.f.cat);
  return all.some(function(s){return s.split(" ").some(function(t){return findNear1(w,t)||(t.length>w.length&&findNear1(w,t.slice(0,w.length)))})})}
/* the search: entries E, the text q, ctx {here (0..1 along the wall, or null without the camera), sec (your section's id), hidden (ids or
   find tags left out), kinds (the kinds wanted; all by default), mode ("all": every word must match, the default; "any": the more words the
   better, for the agent), n (rows at most)}. Returns {rows [{e, tier, typo, words}], all (every match, before the cap), places (of them
   places), typo (the rows are the typo's: nothing matched exactly)}; "any" leaves out the words under 3 letters ("of", "a") */
function findQuery(E,q,ctx){ctx=ctx||{};var any=ctx.mode==="any",ws=findWords(q).filter(function(w){return!any||w.length>=FIND_RULES.substrFrom}),hid=ctx.hidden||[],kinds=ctx.kinds,n=ctx.n==null?FIND_RULES.rows:ctx.n,res={rows:[],all:0,places:0,typo:false,hid:0};if(!ws.length)return res;
  var hidden=function(e){return hid.indexOf(e.id)>=0||!!(e.also&&hid.indexOf(e.also)>=0)},
    pool=(E||[]).filter(function(e){return!hidden(e)&&(!kinds||kinds.indexOf(e.kind)>=0)&&(e.kind!=="place"||facetFilter(e,ctx.filter))}),
    score=function(e,typo){var tiers=ws.map(function(w){var t=findWordTier(e,w);if(t<0&&typo&&findWordTypo(e,w))t=FIND_TIERS.typo;return t}),hit=tiers.filter(function(t){return t>=0});
      if(any?!hit.length:hit.length<ws.length)return null;return{e:e,tier:any?Math.min.apply(null,hit):Math.max.apply(null,hit),words:hit.length,typo:hit.some(function(t){return t===FIND_TIERS.typo})}},
    pick=function(typo){return pool.map(function(e){return score(e,typo)}).filter(Boolean)};
  var got=pick(false);if(!got.length){got=pick(true);res.typo=got.length>0}
  /* round P10.7e (S8): the hidden answers the words would have found (any kind, no typo): the field offers the game's hint in their place */
  if(hid.length)res.hid=(E||[]).filter(function(e){return hidden(e)&&score(e,false)}).length;
  var near=ctx.here!=null;got.sort(function(a,b){return(FIND_KINDS[a.e.kind]-FIND_KINDS[b.e.kind])||(any?b.words-a.words:0)||(a.tier-b.tier)||
    (near?((a.e.sec===ctx.sec?0:1)-(b.e.sec===ctx.sec?0:1))||(Math.abs(a.e.at-ctx.here)-Math.abs(b.e.at-ctx.here)):0)||(a.e.level-b.e.level)||(a.e.order-b.e.order)});
  res.all=got.length;res.places=got.filter(function(r){return r.e.kind==="place"}).length;res.rows=got.slice(0,n);return res}
/* the entries nearest you (the focus view's Near you): places only, your section first, then the distance; without the camera the wall's
   order (the most important level first) */
function findNear(E,ctx,n){ctx=ctx||{};var hid=ctx.hidden||[],near=ctx.here!=null;return(E||[]).filter(function(e){return e.kind==="place"&&hid.indexOf(e.id)<0&&facetFilter(e,ctx.filter)}).sort(function(a,b){
    return near?((a.sec===ctx.sec?0:1)-(b.sec===ctx.sec?0:1))||(Math.abs(a.at-ctx.here)-Math.abs(b.at-ctx.here)):(a.level-b.level)||(a.order-b.order)}).slice(0,n==null?FIND_RULES.nearShown:n)}
/* where the typed letters sit in a text (for the row's bold): [[start, length]] of each query word at the start of a word of the text,
   else anywhere in it; ranges merged, in order */
function findMarks(text,q){var t=foldText(text),out=[];findWords(q).forEach(function(w){var re=new RegExp("(^|\\s)"+w.replace(/[^a-z0-9]/g,""),"g"),m,hit=false;
    while((m=re.exec(t))){out.push([m.index+m[1].length,w.length]);hit=true}if(!hit&&w.length>=FIND_RULES.substrFrom){var i=t.indexOf(w);if(i>=0)out.push([i,w.length])}});
  out.sort(function(a,b){return a[0]-b[0]});var m2=[];out.forEach(function(r){var l=m2[m2.length-1];if(l&&r[0]<=l[0]+l[1])l[1]=Math.max(l[1],r[0]+r[1]-l[0]);else m2.push(r.slice())});return m2}
/* the visitor's recent searches after one more (a place picked {id}, or a question asked {q}): newest first, one of each, at most kept */
function findRecentAdd(list,item){var k=function(x){return x.id?"id:"+x.id:"q:"+foldText(x.q).trim()},key=k(item);return[item].concat((list||[]).filter(function(x){return k(x)!==key})).slice(0,FIND_RULES.recentKept)}
/* ----- the facets (round P10.7e, call 145 g; study _4.7 §6.6, §9: Explore's filter sheet, Search's chips, the maps) ----- */
/* the facets a filter holds, in the sheet's order: categories (a place's main one and its Also), interests (the roll-up of its blocks'),
   the 1755 fate (Lost · Damaged · Survived, from its condition), today (Still standing: round P10.7f, _4.7 §6.6), the section (a chapter
   of the map) */
var FACETS=["cats","ints","fates","today","eras","sec"],FATES=["fate_lost","fate_damaged","fate_survived"],TODAYS=["today_standing"];
/* a place's values for one facet: cats / ints / fates / today a list, sec its section's id */
function facetValues(e,k){return k==="cats"?e.catKeys||[]:k==="ints"?e.ints||[]:k==="fates"?(e.fate?[e.fate]:[]):k==="today"?(e.today==="standing"?["today_standing"]:[]):k==="eras"?e.eras||[]:[e.sec||""]}
/* the one filter reader: a place (its entry, or any {catKeys, ints, fate, sec}) passes f {cats, ints, fates (lists: any of them), sec (one
   section's id)}: within a facet any chosen value lets it through, across facets every facet that has a choice must (Religious + Lost:
   the churches lost in 1755). No filter, or one with nothing chosen, passes everything. Read by the finder, findCatOk (the wall's markers,
   the pointers, the mini-map and the search map) and Explore's sections. Unity (PROPOSED): FacetFilterRule */
function facetFilter(e,f){if(!f)return true;for(var i=0;i<FACETS.length;i++){var k=FACETS[i],want=k==="sec"?(f.sec?[f.sec]:[]):f[k]||[];if(!want.length)continue;
    var has=facetValues(e,k);if(!has.some(function(v){return want.indexOf(v)>=0}))return false}return true}
/* a facet's counts: for each of its values, the places the typed words find (every place when nothing is typed) through the filter with
   that facet left aside (several chips of one facet add up: a place shows if it has any of them); a place counts once per value. ctx
   {here, sec, hidden, filter}; facet "cats" | "ints" | "fates" | "today" */
function findFacetCounts(E,q,ctx,facet){ctx=ctx||{};var f=Object.assign({cats:[],ints:[],fates:[],today:[],sec:""},ctx.filter||{}),c={},hid=ctx.hidden||[];f[facet]=[];
  var ps=findWords(q).length?findQuery(E,q,{here:ctx.here,sec:ctx.sec,hidden:hid,kinds:["place"],n:Infinity,filter:f}).rows.map(function(r){return r.e}):(E||[]).filter(function(e){return e.kind==="place"&&hid.indexOf(e.id)<0&&facetFilter(e,f)});
  ps.forEach(function(e){facetValues(e,facet).forEach(function(k){c[k]=(c[k]||0)+1})});return c}
