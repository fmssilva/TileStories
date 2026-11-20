// test10o (Node, no browser): node tests/test10o.js -> PASS/FAIL per check. Merge round P2.3a: the language service, services/language.js,
// run as the page runs it (the module in one context with core/ext.js, its page roots stood in), LANG_MOTION_MAP.md §3.1:
// [resolve] langResolve(pick, langs, env): the visitor's pick when the wall offers it; else, with Opens in = The phone's, the phone's
//   language by its exact locale or code, then (Same language, another region = Use it) the same language in another region (pt-BR ->
//   pt); else the fallback, else the first language; a wall language pt-BR beats pt for a Brazilian phone; an empty list gives no language;
// [word] wordFor (merge P3.5b4, call 37 b): the language's text or nothing: an empty word (blank, an empty list) shows nothing, no other
//   language stands in (neither the wall's fallback nor any other); a list comes back as its list (an empty one as []); no entry at
//   all: the key; a string is itself;
// [format] fmtNum and fmtList in the language's own form (1,5 in Portuguese), the tour's own "and" where it has the language, the serial
//   comma only where the pack asks (English), Intl's own conjunction for a language with no "and" word;
// [packs] a part a language has, the plain form for one without (never English's), the missing parts listed; withLang renders in another
//   language for a moment and puts it back, even on an error.
// MUTATE=1: Same language, another region ignored (always used), wordFor standing in the fallback for an empty word, a missing pack given English's,
//   withLang not putting the language back on an error: [resolve], [word], [packs] turn red.
const fs = require('fs'), path = require('path'), vm = require('vm');
const LAB = path.join(__dirname, '..');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
let src = fs.readFileSync(path.join(LAB, 'src', 'services', 'language.js'), 'utf8');
if (process.env.MUTATE) {
  const mut = [['nr=langs.near!=="fallback"&&list.filter', 'nr=list.filter'],
    ['return v!=null&&String(v).trim()!==""?v:""}', 'return v!=null&&String(v).trim()!==""?v:(scopeWordCell(o,{lang:D.wall.langs.fallback,audience:aud||audienceNow()})||"")}'],
    ['return p.by.hasOwnProperty(lang)?p.by[lang]:p.plain', 'return p.by.hasOwnProperty(lang)?p.by[lang]:p.by.en'],
    ['try{return fn()}finally{LANG_FORCE=keep}', 'var r=fn();LANG_FORCE=keep;return r']];
  mut.forEach(m => { if (src.indexOf(m[0]) < 0) { console.log('MUTATION NOT APPLIED: ' + m[0]); process.exit(1) } src = src.replace(m[0], m[1]) });
  console.log('MUTATION: another region always used, the fallback standing in for an empty word, English\'s pack for a language with none, withLang not put back');
}
/* wordFor reads a word's cell (core/scope.js scopeWordCell, the real one: FIELDS stands in for core/catalogues.js's element kinds, none
   here) for the audience now (core/profile.js audienceNow: the visitor's default, Expert, stands in) */
const cx = { D: { wall: {}, app: {} }, P: { profile: { lang: '' } }, LAB: {}, FIELDS: {}, audienceNow: () => 'expert', console, Intl, navigator: { language: 'en-US' } };
vm.createContext(cx);
vm.runInContext(fs.readFileSync(path.join(LAB, 'src', 'core', 'ext.js'), 'utf8'), cx);
vm.runInContext(fs.readFileSync(path.join(LAB, 'src', 'core', 'scope.js'), 'utf8'), cx);
vm.runInContext(src, cx);
const run = s => vm.runInContext(s, cx);
const WALL = () => ({ list: [{ code: 'en', name: 'English', locale: 'en-GB' }, { code: 'pt', name: 'Português (Portugal)', locale: 'pt-PT' }], fallback: 'en', opensIn: 'phone', near: 'use' });
cx.W = WALL;
const R = (pick, langs, phone) => { cx._a = [pick, langs, { phone }]; return run('langResolve(_a[0],_a[1],_a[2])') };

// ---------- [resolve] ----------
let r = R('pt', WALL(), 'en-US'); ok('[resolve] the visitor\'s pick, offered by the wall: Portuguese, "picked"', r.lang === 'pt' && r.locale === 'pt-PT' && r.why === 'picked', r);
r = R('fr', WALL(), 'pt-PT'); ok('[resolve] a pick the wall does not offer (French): the phone\'s language decides', r.lang === 'pt' && r.why === 'phone', r);
r = R('', WALL(), 'pt-PT'); ok('[resolve] no pick, a pt-PT phone: Portuguese by the exact locale', r.lang === 'pt' && r.why === 'phone', r);
r = R('', WALL(), 'pt'); ok('[resolve] no pick, a phone that says only "pt": Portuguese by the code', r.lang === 'pt' && r.why === 'phone', r);
r = R('', WALL(), 'pt_PT'); ok('[resolve] a phone tag with an underscore (pt_PT) reads as pt-PT', r.lang === 'pt', r);
r = R('', WALL(), 'pt-BR'); ok('[resolve] a Brazilian phone, Same language another region = Use it: Portuguese, "phone, another region"', r.lang === 'pt' && r.why === 'phone, another region', r);
let w = WALL(); w.near = 'fallback'; r = R('', w, 'pt-BR'); ok('[resolve] a Brazilian phone, Same language another region = The fallback: English, "fallback"', r.lang === 'en' && r.why === 'fallback', r);
w = WALL(); w.opensIn = 'fallback'; r = R('', w, 'pt-PT'); ok('[resolve] Opens in = The fallback: English even on a pt-PT phone', r.lang === 'en' && r.why === 'fallback', r);
r = R('', WALL(), 'fr-FR'); ok('[resolve] a French phone, the wall without French: the fallback', r.lang === 'en' && r.why === 'fallback', r);
w = WALL(); w.fallback = 'de'; r = R('', w, 'ja-JP'); ok('[resolve] a fallback the wall lacks: the first language', r.lang === 'en' && r.why === 'fallback', r);
w = WALL(); w.fallback = 'pt'; r = R('', w, 'en-US'); ok('[resolve] an en-US phone on an en-GB wall: English by its code\'s region (not the pt fallback)', r.lang === 'en' && r.why === 'phone, another region', r);
w = WALL(); w.list.push({ code: 'pt-BR', name: 'Português (Brasil)', locale: 'pt-BR' }); r = R('', w, 'pt-BR'); ok('[resolve] a wall language pt-BR wins over pt for a Brazilian phone', r.lang === 'pt-BR' && r.why === 'phone', r);
w = WALL(); delete w.list[1].locale; r = R('', w, 'pt-PT'); ok('[resolve] a language with no locale takes its code\'s default (pt -> pt-PT)', r.lang === 'pt' && r.locale === 'pt-PT', r);
r = R('pt', { list: [], fallback: 'en' }, 'pt-PT'); ok('[resolve] an empty list: no language', r.lang === '' && r.why === 'no language', r);

// ---------- [word] ----------
cx.D.wall.langs = WALL(); cx.P.profile.lang = 'pt';
const WF = (o, lang, key) => { cx._o = [o, lang, key]; return run('wordFor(_o[0],_o[1],_o[2])') };
ok('[word] the language asked', WF({ en: 'Close', pt: 'Fechar' }, 'pt') === 'Fechar');
ok('[word] no language named: the language now (the visitor\'s pick)', WF({ en: 'Close', pt: 'Fechar' }) === 'Fechar');
ok('[word] a blank text (spaces) in the language: nothing (the wall\'s fallback never stands in)', WF({ en: 'Close', pt: '   ' }, 'pt') === '', WF({ en: 'Close', pt: '   ' }, 'pt'));
ok('[word] no text in the language: nothing (an empty word shows nothing, call 37 b)', WF({ en: 'Close' }, 'pt') === '' && WF({ de: 'Schliessen', it: 'Chiudi' }, 'fr') === '');
ok('[word] blank everywhere: nothing, not the key (the entry exists)', WF({ en: ' ', pt: '' }, 'pt', 'close') === '');
ok('[word] a string is itself', WF('Lisboa', 'pt') === 'Lisboa');
ok('[word] no entry at all: the key, else ""', WF(null, 'pt', 'k') === 'k' && WF(undefined, 'pt') === '');
ok('[word] a list per language (a block\'s items): the language\'s list; an empty one is [] (no other language stands in)', JSON.stringify(WF({ en: ['a', 'b'], pt: [] }, 'pt')) === '[]' && JSON.stringify(WF({ en: ['a'], pt: ['x', 'y'] }, 'pt')) === '["x","y"]');

// ---------- [format] ----------
cx.D.wall.langs = WALL();
run('on("lang.packs",function(R){R.add("list.serial",{en:true,pt:false},false,"the serial comma")})');
const N = (n, lang, d) => { cx._n = [n, lang, d]; return run('fmtNum(_n[0],{lang:_n[1],decimals:_n[2]})') };
ok('[format] a speed in Portuguese: 1,5', N(1.5, 'pt') === '1,5', N(1.5, 'pt'));
ok('[format] a speed in English: 1.5', N(1.5, 'en') === '1.5', N(1.5, 'en'));
ok('[format] at most the decimals asked', N(1.234, 'en', 1) === '1.2', N(1.234, 'en', 1));
const AND = { en: 'and', pt: 'e' }, FL = (items, lang, and) => { cx._l = [items, lang, and]; return run('fmtList(_l[0],{lang:_l[1],and:_l[2]})') };
ok('[format] English with the tour\'s "and": the serial comma (A, B, and C)', FL(['A', 'B', 'C'], 'en', AND) === 'A, B, and C', FL(['A', 'B', 'C'], 'en', AND));
ok('[format] Portuguese with its "e": no serial comma (A, B e C)', FL(['A', 'B', 'C'], 'pt', AND) === 'A, B e C', FL(['A', 'B', 'C'], 'pt', AND));
ok('[format] two items: no comma (A and B)', FL(['A', 'B'], 'en', AND) === 'A and B');
cx.D.wall.langs.list.push({ code: 'fr', name: 'Français', locale: 'fr-FR' });
ok('[format] French, no "and" word in French: the language\'s own (A, B et C), never English\'s', FL(['A', 'B', 'C'], 'fr', AND) === 'A, B et C', FL(['A', 'B', 'C'], 'fr', AND));
ok('[format] one item: itself', FL(['A'], 'pt', AND) === 'A');

// ---------- [packs] ----------
run('on("lang.packs",function(R){R.add("test.article",{en:/^(The)\\s/,pt:/^(O|A)\\s/},null,"a test article")})');
ok('[packs] a language with the part: its own', String(run('langPack("test.article","pt")')) === String(/^(O|A)\s/));
ok('[packs] a language without it (French): the plain form, never English\'s', run('langPack("test.article","fr")') === null, String(run('langPack("test.article","fr")')));
const miss = run('langPackMissing("fr").map(function(x){return x.part})'), missPt = run('langPackMissing("pt").length');
ok('[packs] French lists what it lacks; Portuguese lacks nothing', miss.indexOf('test.article') >= 0 && miss.indexOf('list.serial') >= 0 && missPt === 0, { fr: miss, pt: missPt });
ok('[packs] a joiner added later is read (the registry follows the joiners)', (run('on("lang.packs",function(R){R.add("test.late",{en:1},0,"late")});langPack("test.late","en")')) === 1);
cx.P.profile.lang = 'en';
ok('[packs] withLang: the language for a moment, then back', run('withLang("pt",function(){return langNow().lang})') === 'pt' && run('langNow().lang') === 'en');
let threw = false; try { run('withLang("pt",function(){throw new Error("x")})') } catch (e) { threw = true }
ok('[packs] withLang puts the language back even on an error', threw && run('langNow().lang') === 'en', run('langNow().lang'));
ok('[packs] withLang emits nothing (no profileChanged)', (() => { cx._seen = 0; run('on("profileChanged",function(){_seen++});withLang("pt",function(){})'); return cx._seen === 0 })());

console.log(fails ? fails + ' FAILED' : 'ALL PASS');
process.exit(fails ? 1 : 0);
