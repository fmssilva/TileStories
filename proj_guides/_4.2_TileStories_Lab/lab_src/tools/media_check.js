// The media check (merge P5.3, core/media.js): node tools/media_check.js -> one line per problem.
// Only approved records ship: a record in a pack (a path a visitor can reach: its pack tier is not "Not in a pack") that is not approved,
// and a moving record without a still, are problems (mediaProblems, the page's own rule, run here as the page runs it). In the Lab they
// warn (exit 0); a published build fails on any (MEDIA_STAGE=published: python build.py --published, the app's build; exit 1).
// The shipped stage (round P9.4, call 117 b) adds the records made from inputs for the prototype only (the CC BY-SA photos): the Lab's
// publish (tools/publish.py) carries them, a published build refuses them. --files prints the files the records name under hero/.
// MEDIA_SRC=<dir> reads the modules from another copy of src/ (tests/test12b's [ready] and [still] mutations).
const fs = require('fs'), path = require('path'), vm = require('vm');
const SRC = process.env.MEDIA_SRC || path.join(__dirname, '..', 'src');
const published = process.env.MEDIA_STAGE === 'published';
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, T(en, pt) { return { en, pt } }, ph: null, ed: null };
vm.createContext(cx);
['core/state.js', 'core/media.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(SRC, f), 'utf8'), cx, { filename: f }));
// --files: the files the records name beside lab_src (hero/...: the asset maker's), one JSON list (tools/publish.py stages them)
if (process.argv.includes('--files')) {
  console.log(JSON.stringify(vm.runInContext('mediaRecFiles().filter(function(f){return f.indexOf("hero/")===0})', cx)));
  process.exit(0);
}
// the shipped stage (call 117 b): a record for the prototype only is a problem in the app's build, never in the Lab's
const r = vm.runInContext('({n: D.media.length, inPack: D.media.filter(function(r){return r.tier!=="none"}).length, problems: mediaProblems(null,null,' + (published ? '"shipped"' : '""') + ')})', cx);
const word = published ? 'FAIL' : 'warn';
r.problems.forEach(p => console.log(word + ' media: ' + p.line));
console.log((r.problems.length ? word : 'ok  ') + ' media: ' + r.n + ' records, ' + r.inPack + ' in a pack, ' + r.problems.length + ' not ready for visitors' +
  (r.problems.length ? (published ? ' (a published build ships only approved records with their stills, none made for the prototype only)' : ' (a warning in the Lab; python build.py --published fails on it)') : ''));
process.exit(published && r.problems.length ? 1 : 0);
