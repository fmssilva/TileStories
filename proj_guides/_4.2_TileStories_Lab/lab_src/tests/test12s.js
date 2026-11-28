// test12s (about 1 s, Node only): node tests/test12s.js -> PASS/FAIL per check. Round P9.3 (calls 114-115, study _4.4 §4.3-§4.7): the
// media record's pure rules in core/media.js, run as the page runs it (core/state.js, core/media.js, world/places.js for the wall's plane).
// [ai]      the AI record is derived from make (Generate: used, with its tool and model, prompt and date; any other how: not), and no
//           record keeps an ai field of its own;
// [label]   the label rule (call 115 e): a reconstruction "Reconstruction", with AI "Reconstruction · AI"; an AI file that brings the
//           real wall to life (it moves, frame 0 the wall) "Animated with AI"; any other AI file "Made with AI"; else none; the
//           shipped records keep their labels (the voices and sounds Made with AI, the reconstructions);
// [checks]  mediaProblems' four new checks: a generated record from inputs of unknown rights; a moving video / layers / sprite with no
//           code twin (a model needs only its still); a reconstruction with no How we know in any language; a box outside the wall; a
//           record not in a pack is never a problem; the shipped records clean;
// [quote]   the quote: takes x the format's seconds x the row's price (4 x 6 s x $0.07 = $1.68), the month against the cap (over: Generate
//           off, and why), a credit plan in credits with its share of the plan (3 x 20 s x 40 = 2,400 credits, 1.8 %), free on this
//           computer, a price row older than 30 days says when it was checked;
// [rights]  a provider is offered only for inputs whose rights allow it: never for unknown rights, never a provider that trains on
//           inputs for a partner's picture, always this computer;
// [ladder]  the ladder (call 115 g): an approved file plays; a Draft plays its code twin (the Editor's review previews it); Reduce Motion
//           its still; Calm, a tier 0 phone, a load failure and another video playing its code twin; loading its still; no twin its
//           still; no still nothing; each with its why;
// [make]    every Make media kind names a record kind of MEDIA_KINDS, its sources of MEDIA_SOURCES, its generators priced, its code twin
//           a Wall Life look; a template's kind (video -> Living panel).
// Round P9.4 (call 117):
// [heroes]  the developer's approvals (and H2c's cracks, played by the brief): H2's GLB (the fall track's default, its rung the file for visitors), its still, H3's layers (no
//           label: the depths only, no pixel made by AI), the carriage and its still; H2's video stays a Draft choice; the demo wall's
//           budget 25;
// [proto]   every record made from the CC BY-SA photos is for the prototype only (its inputRights, or a record it was made from): the
//           Lab's stage carries them, the shipped stage (python build.py --published) names each one, and an own-photo record never;
// [credits] the photos' credit (Vitor Oliveira, CC BY-SA 2.0) on every record made from them; the credits page lists each approved
//           record's credit once (the photos' among them), never a Draft's nor a stand-in's; How we know's lines (media/library.js) take
//           the same words; the files the records name under hero/ (what the publish stages), never the source photos.
// MUTATE=1 (or a list: label, checks, quote, ladder, proto): the label ignores frame 0; the rights check dropped; the quote ignores the
//   takes; the ladder plays a Draft for visitors; the shipped stage forgets the prototype's records. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['label', 'checks', 'quote', 'ladder', 'proto'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src');
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, T(en, pt) { return { en, pt } }, ph: null, ed: null }; vm.createContext(cx);
['core/state.js', 'core/media.js', 'core/effects.js'].forEach(f => { try { vm.runInContext(fs.readFileSync(path.join(SRC, f), 'utf8'), cx, { filename: f }) } catch (e) { if (f !== 'core/effects.js') throw e } });
const run = s => vm.runInContext(s, cx);
run('D.wall=D.wall||{};D.wall.plane={w:640,h:441.5,pxcm:3.8}');
vm.runInContext(fs.readFileSync(path.join(SRC, 'world/wall-moments.js'), 'utf8'), cx, { filename: 'world/wall-moments.js' });
if (MUT.includes('label')) { run('mediaAnimates=function(r){return!!(r&&r.moves)}'); console.log('MUTATION: the label ignores frame 0'); }
if (MUT.includes('checks')) { run('var _mp=mediaProblems;mediaProblems=function(a,b){return _mp(a,b).filter(function(p){return p.what!=="rights"})}'); console.log('MUTATION: the rights check dropped'); }
if (MUT.includes('quote')) { run('var _mq=mediaQuote;mediaQuote=function(q){return _mq(Object.assign({},q,{takes:1}))}'); console.log('MUTATION: the quote ignores the takes'); }
if (MUT.includes('proto')) { run('mediaProtoOnly=function(){return false}'); console.log('MUTATION: the shipped stage forgets the prototype\'s records'); }
if (MUT.includes('ladder')) { run('var _mr=mediaRung;mediaRung=function(r,c){return _mr(r,Object.assign({},c,{preview:true}))}'); console.log('MUTATION: the ladder plays a Draft for visitors'); }

// [ai]
const a1 = run('[mediaAi(mRec({make:{how:"generate",tool:"Gemini API",model:"gemini-omni-1.2-flash",prompt:"p",when:"2026-11"}})),mediaAi(mRec({make:{how:"blender",tool:"Blender"}})).used,mediaAi(mRec({})).used,D.media.filter(function(r){return"ai"in r}).length]');
ok('[ai] the AI record is derived from make: Generate is used, with its tool and model, prompt and date; Blender and an upload are not; no record keeps an ai field', JSON.stringify(a1) === JSON.stringify([{ used: true, tool: 'Gemini API · gemini-omni-1.2-flash', prompt: 'p', when: '2026-11' }, false, false, 0]), a1);

// [label]
const l1 = run('var G={make:{how:"generate"}},live=mRec(Object.assign({kind:"video",moves:true,fits:{box:[1,1,2,2],frame0:true}},G)),lost=mRec(Object.assign({kind:"picture",evidence:{kind:"reconstruction",how:T("x","x")}},G)),' +
  'clip=mRec(Object.assign({kind:"video",moves:true,fits:{box:[1,1,2,2],frame0:false}},G)),still=mRec(Object.assign({kind:"picture",fits:{frame0:true}},G)),hand=mRec({kind:"video",moves:true,make:{how:"blender"},fits:{frame0:true}});' +
  '[mediaLabel(live),mediaLabel(lost),mediaLabel(clip),mediaLabel(still),mediaLabel(hand),mediaLabel(mRec({evidence:{kind:"reconstruction",how:T("x","x")}})),mediaLabel(null)]');
ok('[label] Animated with AI when an AI file brings the real wall to life (it moves, frame 0 the wall); Reconstruction · AI for a lost state; Made with AI otherwise; a Blender clip none; a reconstruction alone Reconstruction',
  JSON.stringify(l1) === JSON.stringify(['animated-ai', 'reconstruction-ai', 'ai', 'ai', 'none', 'reconstruction', 'none']), l1);
const l2 = run('D.media.map(function(r){return r.id+":"+mediaLabel(r)}).filter(function(x){return!/:none$/.test(x)}).join(",")');
ok('[label] the shipped records keep their labels: the voices and the sounds Made with AI, the reconstructions Reconstruction',
  l2 === 'paco_before_1755:reconstruction,scene_quake1755:reconstruction,azulejo_arch:reconstruction,azulejo_arch_still:reconstruction,voice_azure_sonia_raquel:ai,voice_azure_ryan_duarte:ai,voice_eleven:ai,sfx_quake_rumble:ai,sfx_tiles_clink:ai,sfx_dust_settle:ai,sfx_bell_distant:ai,sfx_rebuild_chord:ai' || /^paco_before_1755:reconstruction,scene_quake1755:reconstruction,azulejo_arch:reconstruction,azulejo_arch_still:reconstruction,voice_azure_sonia_raquel:ai,voice_azure_ryan_duarte:ai,voice_eleven:ai,sfx_quake_rumble:ai,sfx_tiles_clink:ai,sfx_dust_settle:ai,sfx_bell_distant:ai,sfx_rebuild_chord:ai/.test(l2), l2);

// [checks]
const c1 = run('var base={id:"x",name:"X",still:"media:paco_hero",review:"approved",tier:"full"},M=function(o){return mRec(Object.assign({},base,o))};' +
  '[mediaProblems([M({make:{how:"generate"},inputRights:"unknown"})]).map(function(p){return p.what}),mediaProblems([M({make:{how:"generate"},inputRights:"pd"})]).length,' +
  'mediaProblems([M({kind:"video",moves:true})]).map(function(p){return p.what}),mediaProblems([M({kind:"video",moves:true,fallback:"look:wl_ships"})]).length,mediaProblems([M({kind:"model",moves:true})]).length,' +
  'mediaProblems([M({evidence:{kind:"reconstruction",sure:"low",how:T("","")}})]).map(function(p){return p.what}),mediaProblems([M({evidence:{kind:"reconstruction",sure:"low",how:T("","Porque sim")}})]).length,' +
  'mediaProblems([M({fits:{box:[600,400,700,440]}})]).map(function(p){return p.what}),mediaProblems([M({fits:{box:[10,10,20,20]}})]).length,' +
  'mediaProblems([M({tier:"none",kind:"video",moves:true,make:{how:"generate"},inputRights:"unknown",fits:{box:[-1,0,1,1]}})]).length,mediaProblems().filter(function(p){return/^(rights|twin|how|box)$/.test(p.what)}).length,mediaProblems([M({kind:"video",moves:true})])[0].line]');
ok('[checks] the four new checks: AI from inputs of unknown rights; a moving video with no code twin (a model needs only its still); a reconstruction with no How we know in any language; a box outside the wall; a record not in a pack never; the shipped records clean',
  JSON.stringify(c1) === JSON.stringify([['rights'], 0, ['twin'], 0, 0, ['how'], 0, ['box'], 0, 0, 0, 'X: it moves on the wall and has no code twin']), c1);

// [quote]
const q1 = run('var o=mediaPriceRow("omni_720"),e=mediaPriceRow("eleven_sfx3"),b=mediaPriceRow("blender");[mediaQuote({row:o,format:{s:6},takes:4,month:3.4,cap:10,today:"2026-11-26"}),mediaQuote({row:o,format:{s:6},takes:4,month:9,cap:10,today:"2026-11-26"}),' +
  'mediaQuote({row:e,format:{s:20},takes:3,month:800,cap:59500,today:"2026-11-26"}),mediaQuote({row:b,format:{},takes:1,today:"2026-11-26"}),mediaQuote({row:mediaPriceRow("nb_pro"),takes:6,month:0,cap:10,today:"2027-01-10"})].map(function(q){return[q.usd,q.credits,q.over,q.free,q.stale,q.line,q.why]})');
ok('[quote] 4 takes x 6 s x $0.07 = $1.68 against the month and the cap; over the cap Generate is off and says why; a credit plan in credits and its share; free on this computer; a price row over 30 days old says when it was checked',
  q1[0][0] === 1.68 && q1[0][5] === '4 takes · about $1.68 · Gemini API this month $3.40 of $10.00' && !q1[0][2] && q1[1][2] && /monthly cap: Generate is off \(the cap lives in Library › Authoring\)/.test(q1[1][6]) &&
  q1[2][1] === 660 && q1[2][5] === '3 takes · 660 credits · 0.5 % of the plan · ElevenLabs this month 800 of 59,500 credits' && q1[3][3] && q1[3][0] === 0 && /free/.test(q1[3][5]) &&
  q1[4][0] === 0.804 && q1[4][4] && /prices checked on 2026-11-26$/.test(q1[4][5]) && !q1[0][4], q1);

// [rights]
const g1 = run('[mediaGenAllowed(mediaPriceRow("omni_720"),"unknown"),mediaGenAllowed(mediaPriceRow("omni_720"),"pd"),mediaGenAllowed(mediaPriceRow("aleph2"),"partner"),mediaGenAllowed(mediaPriceRow("aleph2"),"own"),mediaGenAllowed(mediaPriceRow("blender"),"unknown")].map(function(x){return x.ok})');
ok('[rights] a provider is offered only for inputs whose rights allow it: never unknown rights, never a provider that trains on inputs for a partner\'s picture; this computer always', JSON.stringify(g1) === JSON.stringify([false, true, false, true, true]), g1);

// [ladder]
const r1 = run('var F=mRec({id:"f",kind:"video",moves:true,review:"approved",fallback:"look:wl_ships",still:"media:paco_hero"}),Dr=Object.assign({},F,{review:"draft"}),NT=Object.assign({},F,{fallback:""}),NS=Object.assign({},F,{fallback:"",still:""});' +
  '[mediaRung(F,{}),mediaRung(Dr,{}),mediaRung(Dr,{preview:true}),mediaRung(F,{reduce:true,calm:true}),mediaRung(F,{calm:true}),mediaRung(F,{tier:0}),mediaRung(F,{failed:true}),mediaRung(F,{busy:true}),mediaRung(F,{loading:true}),mediaRung(NT,{calm:true}),mediaRung(NS,{reduce:true}),mediaRung(null,{}),mediaRung(mRec({kind:"layers",moves:false,review:"approved"}),{reduce:true})].map(function(x){return x.rung+"|"+x.why})');
ok('[ladder] the approved file; a Draft its code twin (the review previews it); Reduce Motion its still; Calm, tier 0, a failure, another video its code twin; loading its still; no twin its still; no still nothing; layers that do not move by themselves keep their file under Reduce Motion; each says why',
  JSON.stringify(r1.map(x => x.split('|')[0])) === JSON.stringify(['file', 'twin', 'file', 'still', 'twin', 'twin', 'twin', 'twin', 'still', 'still', 'hidden', 'twin', 'file']) &&
  /still a Draft/.test(r1[1]) && /under review/.test(r1[2]) && /Reduce Motion/.test(r1[3]) && /one decoder at a time/.test(r1[7]) && /no code twin/.test(r1[9]) && /nothing plays/.test(r1[10]), r1);

// [make]
const m1 = run('var looks=(typeof D.effects!=="undefined"&&D.effects.looks||[]).map(function(l){return l.id});[MEDIA_MAKE.filter(function(k){return!MEDIA_KINDS[k.kind]}).map(function(k){return k.id}),' +
  'MEDIA_MAKE.filter(function(k){return!k.later&&!k.sources.every(function(s){return MEDIA_SOURCES.some(function(x){return x[0]===s})})}).map(function(k){return k.id}),' +
  'MEDIA_MAKE.filter(function(k){return!k.later&&!(k.gen||[]).every(function(g){return mediaPriceRow(g)})}).map(function(k){return k.id}),(mediaMakeForTemplate("video")||{}).id,(mediaMakeForTemplate("flow")||{}).id,(mediaMakeForTemplate("agent")||{}).id,MEDIA_MAKE.filter(function(k){return k.later}).length]');
ok('[make] every Make media kind names a record kind, its sources, its generators priced; a template makes its kind (video and the flow look a Living panel, the agent a Walk cycle); 360 and Guide lines listed for later',
  JSON.stringify(m1) === JSON.stringify([[], [], [], 'living', 'living', 'walk', 2]), m1);

// [heroes]
const h1 = run('var R=function(i){return mediaRec("media:"+i)},fall=D.wall.scenes[0].parts.filter(function(q){return q.key==="fall"})[0];' +
  '[["h2_fall_glb","h2_fall_still","h3_palace_layers","h3_carriage_cycle","h3_carriage_still","h2_fall_video"].map(function(i){return i+":"+R(i).review}).join(","),fall.media,mediaRung(mediaRec(fall.media),{tier:2}).rung,' +
  '["h2_fall_glb","h3_palace_layers","h3_carriage_cycle"].map(function(i){return mediaLabel(R(i))}).join(","),typeof D.wall.budget==="number"?D.wall.budget:null]');
ok('[heroes] approved: H2\'s GLB and its still, H3\'s layers, the carriage and its still; H2\'s video a Draft choice; the fall track\'s default the GLB, the file for visitors; labels: the GLB Reconstruction (Blender, no AI), H3 none (the depths only); the budget 25',
  JSON.stringify(h1) === JSON.stringify(['h2_fall_glb:approved,h2_fall_still:approved,h3_palace_layers:approved,h3_carriage_cycle:approved,h3_carriage_still:approved,h2_fall_video:draft', 'media:h2_fall_glb', 'file', 'reconstruction,none,none', 25]), h1);

const h2 = run('var c=mediaRec("media:h2c_cracks"),q=D.wall.scenes[0].parts.filter(function(x){return x.key==="cracks"})[0];[q.media,c.review,mediaLabel(c),mediaProtoOnly(c),mediaRung(c,{tier:2}).rung,mediaRung(c,{reduce:true}).rung,mediaRung(c,{tier:0}).rung,c.fallback,mediaRecFiles([c]).join(","),mediaProblems([c]).length]');
ok('[heroes] the cracks as an asset (H2c): the scene\'s cracks part plays its mask and reveal map, our own (no prototype rights), a Reconstruction drawn by code (no AI); the file for visitors, its still itself under Reduce Motion, the code twin on a tier 0 phone; both its files published; ready',
  JSON.stringify(h2) === JSON.stringify(['media:h2c_cracks', 'approved', 'reconstruction', false, 'file', 'still', 'twin', 'scene:quake1755.cracks', 'hero/H2c/crack_mask_2x.png,hero/H2c/crack_reveal_2x.png', 0]), h2);

// [proto]
const p1 = run('var fromPh=D.media.filter(function(r){return((r.make||{}).inputs||[]).indexOf("media:wall_source_commons")>=0||(r.source||{}).url&&/Museu_do_Azulejo/.test(r.source.url)});' +
  '[fromPh.length,fromPh.filter(function(r){return!mediaProtoOnly(r)}).map(function(r){return r.id}),mediaProblems(null,null,"").filter(function(p){return p.what==="prototype"}).length,' +
  'mediaProblems(null,null,"shipped").filter(function(p){return p.what==="prototype"}).map(function(p){return p.id}).sort().join(","),' +
  'mediaProtoOnly(mRec({inputRights:"own",make:{how:"blender",inputs:["media:wall_source_commons"]}})),mediaProtoOnly(mRec({inputRights:"own",make:{how:"upload"}})),MEDIA_RIGHTS.some(function(x){return x[0]==="prototype"})]');
ok('[proto] every record made from the CC BY-SA photos is for the prototype only; the Lab\'s stage names none, the shipped stage each one in a pack (the source photo itself is in no pack); a record made from one is too; an own photo never',
  // round P10.9: the heroes' drafts made from the photo join them (H4's quay and its still, H6's door patch and colour, H7's act 3)
  p1[0] === 11 && p1[1].length === 0 && p1[2] === 0 && p1[3] === 'h2_fall_glb,h2_fall_still,h2_fall_video,h3_carriage_cycle,h3_carriage_still,h3_palace_layers,h4_quay_living,h4_quay_still,h6_door_cover,h6_palace_colour,h7_act3_ai_take1' && p1[4] === true && p1[5] === false && p1[6] === true, p1);

// [credits]
const k1 = run('var CR="Vitor Oliveira, CC BY-SA 2.0",ph=D.media.filter(function(r){return mediaProtoOnly(r)}),C=mediaCredits();' +
  '[ph.filter(function(r){return!(r.credit&&r.credit.en.indexOf(CR)>=0&&r.credit.pt.indexOf(CR)>=0)}).map(function(r){return r.id}),C.filter(function(c){return c.credit.en.indexOf(CR)>=0}).map(function(c){return c.ids.sort().join(",")}),' +
  'C.length===C.map(function(c){return JSON.stringify(c.credit)}).filter(function(x,i,a){return a.indexOf(x)===i}).length,C.some(function(c){return c.ids.indexOf("h2_fall_video")>=0||c.ids.indexOf("wall_belem")>=0}),' +
  'mediaCredits([mRec({id:"a",credit:T("X","X"),review:"approved"}),mRec({id:"b",credit:T("X","X"),review:"approved"}),mRec({id:"c",credit:T("",""),review:"approved"}),mRec({id:"d",credit:T("Y","Y"),review:"draft"})]).map(function(c){return c.ids.join("+")}).join(","),' +
  'mediaRecFiles().filter(function(f){return f.indexOf("hero/")===0}),mediaRecFiles().some(function(f){return/hero\\/source\\//.test(f)})]');
ok('[credits] the photos\' credit on every record made from them; the credits page lists it once, for the approved records (never the Draft video, never a stand-in); each credit once; a blank credit and a Draft left out',
  k1[0].length === 0 && k1[1].length === 1 && k1[1][0] === 'h2_fall_glb,h2_fall_still,h3_carriage_cycle,h3_carriage_still,h3_palace_layers' && k1[2] === true && k1[3] === false && k1[4] === 'a+b', k1);
ok('[credits] the files the records name under hero/ (what the publish stages): H2\'s video, GLB and still, H3\'s four layers, grout, sheet, cover and cut-out; never the source photos',
  k1[5].length >= 11 && ['hero/H2/roofline_fall.glb', 'hero/H3/grout_overlay.png', 'hero/H3/carriage_cover.png', 'hero/H2/roofline_fall_end.png'].every(f => k1[5].includes(f)) && k1[6] === false, k1[5]);

console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
process.exit(fails ? 1 : 0);
