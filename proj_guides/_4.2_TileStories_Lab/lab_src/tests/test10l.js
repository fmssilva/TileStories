// test10l (Node, no browser): node tests/test10l.js -> PASS/FAIL per check. Merge round P2.1: the voice resolver, services/voice.js's
// guideVoiceFor(ctx), run as the page runs it (the module in one context, its page hooks stood in), every rule of VOICE_MAP.md §2:
// [order] a line: recorded, live, then the device (or Silent with A line with no recording = Silent); an answer: live, recorded, the
//   device, never Silent;
// [live] the live voice derives from the set: an Azure set speaks live in its own voices, an ElevenLabs set in its voice ids, an Edge
//   set as Azure with the same names, a Gemini set as Azure's Ryan and Duarte; a chosen live provider (with its ids) wins over the set's;
//   the live voice set to the device voice never speaks;
// [keys] a live voice with no key here does not speak and says why; the published Lab (no key ever) says so, even with keys;
// [device] the device voice: the author's pick for the language when this device has it, else the best for the accent;
// [visitor] the visitor's voice replaces the set only when Settings offers the voice and the set is offered (100 %); the phone's voice
//   speaks every line AND every answer (merge plan §5 call 12); a set not offered, or the voice not offered, keeps the author's;
// [speed] the visitor's speed over the author's (only when offered); Off is normal speed; one list per AudioSpeedRule preset (Narration
//   0.75-1.5, Wide 0.5-2, Off 1); the chip's next speed wraps, and a speed the list lacks goes to normal (AudioSpeedRule.Next);
// [label] the set's name ("Sonia · Raquel (Azure)"), "The phone's voice"; a set not on the page: a published set stands in (the most
//   lines, a private set last) and the label says so.
// MUTATE=1: answers ordered as lines, the phone's voice leaving the answers live, the live voice ignoring the set's voices (always the
//   default), the visitor's speed ignored: [order], [visitor], [live] and [speed] turn red.
const fs = require('fs'), path = require('path'), vm = require('vm');
const LAB = path.join(__dirname, '..');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
let src = fs.readFileSync(path.join(LAB, 'src', 'services', 'voice.js'), 'utf8');
if (process.env.MUTATE) {
  const mut = [['order:answer?[lv,rec,tail]:[rec,lv,tail]', 'order:[rec,lv,tail]'], ['if(id==="device")return{order:[device]', 'if(id==="device"&&!answer)return{order:[device]'],
    ['voice=set&&LIVE_OF_SET[set.provider]===prov&&set.provider!=="gemini"&&sv?sv:', 'voice='], ['var v=offer&&offer.speed!==false&&visitor&&visitor.speed!=null?+visitor.speed:+voice.speed', 'var v=+voice.speed']];
  mut.forEach(m => { if (src.indexOf(m[0]) < 0) { console.log('MUTATION NOT APPLIED: ' + m[0]); process.exit(1) } src = src.replace(m[0], m[1]) });
  console.log('MUTATION: answers as lines, the phone\'s voice not for answers, the live voice not the set\'s, the visitor\'s speed ignored');
}
// the page's shared names the file calls as it loads (stubs): renderEditorLater since P3.5b3b (call 39 a: one Editor redraw for the late arrivals);
// offlineFormDef since round L2e (services/offline.js: the voice's offline and slow forms)
const cx = { window: {}, document: {}, on() {}, scriptFirst() {}, renderEditor() {}, renderEditorLater() {}, offlineFormDef() {}, labLocal() { return true }, setInterval() {}, console, TextEncoder };
vm.createContext(cx); vm.runInContext(src, cx);
const V = o => Object.assign({ set: 'azure-ryan-duarte', live: { provider: 'set', ids: {}, model: 'eleven_flash_v2_5' }, device: { en: '', pt: '' }, noRec: 'voice', speed: 1, speeds: 'wide', answers: { spoken: true } }, o || {});
const SETS = [
  { id: 'azure-ryan-duarte', provider: 'azure', voices: { en: 'en-GB-RyanNeural', pt: 'pt-PT-DuarteNeural' }, n: 596, name: 'Ryan · Duarte (Azure)' },
  { id: 'azure-sonia-raquel', provider: 'azure', voices: { en: 'en-GB-SoniaNeural', pt: 'pt-PT-RaquelNeural' }, n: 596, name: 'Sonia · Raquel (Azure)' },
  { id: 'eleven-a-b', provider: 'eleven', voices: { en: 'idEN', pt: 'idPT' }, n: 58, name: 'Bella · Luis (ElevenLabs)' },
  { id: 'edge-sonia-raquel', provider: 'edge', voices: { en: 'en-GB-SoniaNeural', pt: 'pt-PT-RaquelNeural' }, n: 59, private: true, name: 'Sonia · Raquel (Edge, this computer only)' },
  { id: 'gemini-kore-kore', provider: 'gemini', voices: { en: 'Kore', pt: 'Kore' }, n: 8, name: 'Kore · Kore (Gemini)' }];
const ENV = o => Object.assign({ keys: { azure: true, eleven: true }, published: false, sets: SETS, offered: ['azure-ryan-duarte', 'azure-sonia-raquel', 'device'], deviceVoices: { en: ['Natural EN', 'Plain EN'], pt: ['Natural PT'] } }, o || {});
const F = (o) => cx.guideVoiceFor(Object.assign({ lang: 'en', kind: 'line', voice: V(), visitor: {}, offer: { voice: true, speed: true }, env: ENV() }, o));
const srcs = r => r.order.map(s => s.src).join(',');
const live = r => r.order.filter(s => s.src === 'live')[0];

// ---------- [order] ----------
ok('[order] a line: recorded, live, then the device', srcs(F({})) === 'recorded,live,device', srcs(F({})));
ok('[order] an answer: live, recorded, then the device', srcs(F({ kind: 'answer' })) === 'live,recorded,device', srcs(F({ kind: 'answer' })));
ok('[order] A line with no recording = Silent: a line ends Silent, an answer never does', srcs(F({ voice: V({ noRec: 'silent' }) })) === 'recorded,live,silent' && srcs(F({ kind: 'answer', voice: V({ noRec: 'silent' }) })) === 'live,recorded,device');
// ---------- [live] ----------
const lv = (set, lang, o) => live(F(Object.assign({ lang: lang || 'en', voice: V(Object.assign({ set: set }, o || {})) })));
ok('[live] an Azure set: Azure live in its own voices (Sonia in EN, Raquel in PT)', lv('azure-sonia-raquel').provider === 'azure' && lv('azure-sonia-raquel').voice === 'en-GB-SoniaNeural' && lv('azure-sonia-raquel', 'pt').voice === 'pt-PT-RaquelNeural', [lv('azure-sonia-raquel'), lv('azure-sonia-raquel', 'pt').voice]);
ok('[live] an ElevenLabs set: ElevenLabs live in its voice ids, with the model', lv('eleven-a-b').provider === 'eleven' && lv('eleven-a-b', 'pt').voice === 'idPT' && lv('eleven-a-b').model === 'eleven_flash_v2_5', lv('eleven-a-b'));
ok('[live] an Edge set: Azure live with the same voice names; a Gemini set: Azure\'s Ryan and Duarte', lv('edge-sonia-raquel').provider === 'azure' && lv('edge-sonia-raquel').voice === 'en-GB-SoniaNeural' && lv('gemini-kore-kore').provider === 'azure' && lv('gemini-kore-kore', 'pt').voice === 'pt-PT-DuarteNeural', [lv('edge-sonia-raquel'), lv('gemini-kore-kore', 'pt')]);
const own = lv('azure-sonia-raquel', 'pt', { live: { provider: 'eleven', ids: { en: 'x', pt: 'luisPT' }, model: 'eleven_multilingual_v2' } });
const az = lv('azure-sonia-raquel', 'pt', { live: { provider: 'azure', ids: { en: 'x', pt: 'luisPT' } } });
ok('[live] a chosen provider wins over the set\'s, in its own ids and model; chosen as the set\'s own provider, the set\'s voices', own.provider === 'eleven' && own.voice === 'luisPT' && own.model === 'eleven_multilingual_v2' && az.voice === 'pt-PT-RaquelNeural', [own, az]);
const dv = lv('azure-ryan-duarte', 'en', { live: { provider: 'device', ids: {} } });
ok('[live] the live voice set to the device voice never speaks (and says why)', dv.ok === false && /device/.test(dv.why), dv);
// ---------- [keys] ----------
const nk = live(F({ env: ENV({ keys: {} }) })), pub = live(F({ env: ENV({ published: true }) }));
ok('[keys] no Azure key on this page: the live voice does not speak, and says so', nk.ok === false && nk.why === 'no Azure key on this page', nk);
ok('[keys] the published Lab: never live, even with keys, labelled "no live voice in the published Lab"', pub.ok === false && pub.why === 'no live voice in the published Lab', pub);
ok('[keys] with its key on this page the live voice speaks', live(F({})).ok === true);
// ---------- [device] ----------
const dev = r => r.order.filter(s => s.src === 'device')[0].voice;
ok('[device] the author\'s pick for the language when this device has it; else the best for the accent', dev(F({ voice: V({ device: { en: 'Plain EN', pt: '' } }) })) === 'Plain EN' && dev(F({ voice: V({ device: { en: 'Not here', pt: '' } }) })) === 'Natural EN' && dev(F({ lang: 'pt' })) === 'Natural PT');
// ---------- [visitor] ----------
const vs = F({ visitor: { voice: 'azure-sonia-raquel' } });
ok('[visitor] an offered set picked by the visitor replaces the author\'s: its recordings and its live voice', vs.set === 'azure-sonia-raquel' && vs.order[0].set === 'azure-sonia-raquel' && live(vs).voice === 'en-GB-SoniaNeural', vs.order);
const ph1 = F({ visitor: { voice: 'device' } }), ph2 = F({ visitor: { voice: 'device' }, kind: 'answer' });
ok('[visitor] the phone\'s voice speaks every line AND every answer, labelled', srcs(ph1) === 'device' && srcs(ph2) === 'device' && ph2.label === 'The phone\'s voice', [srcs(ph1), srcs(ph2)]);
ok('[visitor] a set not offered (ElevenLabs, 58 lines) keeps the author\'s set', F({ visitor: { voice: 'eleven-a-b' } }).set === 'azure-ryan-duarte');
ok('[visitor] the voice not offered in Settings: the visitor\'s pick is ignored', F({ visitor: { voice: 'device' }, offer: { voice: false } }).set === 'azure-ryan-duarte');
ok('[visitor] the author\'s own "The phone\'s voice": every line and answer on the device', srcs(F({ voice: V({ set: 'device' }), kind: 'answer' })) === 'device');
// ---------- [speed] ----------
ok('[speed] the visitor\'s speed over the author\'s; not offered: the author\'s', F({ visitor: { speed: 1.5 } }).speed === 1.5 && F({ visitor: { speed: 1.5 }, offer: { speed: false } }).speed === 1 && F({ voice: V({ speed: 0.75 }) }).speed === 0.75);
ok('[speed] Off: normal speed whatever was picked, one speed offered', F({ voice: V({ speeds: 'off' }), visitor: { speed: 2 } }).speed === 1 && F({ voice: V({ speeds: 'off' }) }).speeds.join() === '1');
ok('[speed] one list per AudioSpeedRule preset: Narration 0.75-1.5, Wide 0.5-2', F({ voice: V({ speeds: 'narration' }) }).speeds.join() === '0.75,1,1.25,1.5' && F({}).speeds.join() === '0.5,0.75,1,1.25,1.5,2');
ok('[speed] the chip: the next speed wraps; a speed the list lacks goes to normal (AudioSpeedRule.Next)', cx.speedNext([0.75, 1, 1.25, 1.5], 1.5) === 0.75 && cx.speedNext([0.75, 1, 1.25, 1.5], 1) === 1.25 && cx.speedNext([0.75, 1, 1.25, 1.5], 0.85) === 1);
// ---------- [label] ----------
ok('[label] the set\'s name and the phone\'s voice', F({ voice: V({ set: 'azure-sonia-raquel' }) }).label === 'Sonia · Raquel (Azure)' && F({ voice: V({ set: 'device' }) }).label === 'The phone\'s voice');
const si = F({ voice: V({ set: 'azure-libby-fernanda' }), env: ENV({ sets: SETS.slice(2) }) });
ok('[label] a set not on this page: a published set stands in (the most lines; a private set last), and says so', si.set === 'eleven-a-b' && si.standIn === 'Libby · Fernanda (Azure) is not on this page: Bella · Luis (ElevenLabs) stands in', si);
console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
process.exit(fails ? 1 : 0);
