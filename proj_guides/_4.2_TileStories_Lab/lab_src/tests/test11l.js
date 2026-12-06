// test11l (about 60 s): node tests/test11l.js -> PASS/FAIL per check. Merge round P3.5b1: expand-all, the scope's no-visible-change
// proof (core/scope.js, call 33). Every declared field is in its cells (core/boot.js's scopeExpandAll), every reader asks pv.
// [same] for EVERY combination of today's options (style Premium / Playful x mode light / dark x audience Expert / Fun x visit length
//   Quick / Classic / Deep x language EN / PT: 48; the dimensions are independent, call 36 c), the phone's signature is the one the base
//   commit's page had (tests/test11l_base.json): the four screens of the self-test's modelSig (the card with its bar, the demo, the
//   story, the gallery), the root's theme classes (the knobs' picks) and the mascot's style and model;
// [one] one changed cell changes only its own combinations: the divider between blocks for Playful · Dark (a design field, Style ·
//   Mode, call 37 a), the accent for Premium · Dark, the mascot for Expert (each written with Only this option): exactly the
//   combinations of that cell differ, every other is as before; put back, all 48 match again.
// RECORD=1 (with LAB_PORT on the base commit's copy) writes tests/test11l_base.json instead of checking. The base is P3.5b3b's base
//   commit (333db2c), recorded with its three audiences turned into Expert · Fun through its own data (call 33 d): Expert signs as its
//   Explorer with Expert's words where Expert had its own (the base texts become them, the glossary marking "corner tower" as
//   card/terms.js now does), Fun as its Family (its own words, and Explorer's where the base changed under it). So the check proves that
//   the migration changed nothing else: Fun is Family entirely, Expert Explorer's values with Expert's words.
//   Recorded again in P3.5b6, with two intended changes over that base and nothing else: since merge P3.5b5 the tour made from the card
//   reads each audience's own words (Fun's 24 combinations sign with Fun's r2 and r4 in that tour: guide/autotour.js atRowSays, through
//   wordIn); since P3.5b6 a first sentence over the made tour's limit is Kept whole (call 42 b: Expert's 24 sign with its r2 in full).
//   Recorded again in P3.5b9 on the tree, with two intended changes over P3.5b6's base and nothing else (the two compared tag by tag on
//   a copy of P3.5b6's commit, e059a53): since merge P3.5b7 the quiz promise Expert hears in the dock is its own words, tour_promise's
//   Expert cell (calls 40 b, 43 c: "Want three tough questions at the end?"; Expert's 24 combinations); since P3.5b9 the Navigation
//   Bar's section icons carry no inline size (the bar sizes them, --ts-icon-size: the same 18 px, every combination).
//   Recorded again in P5.0 on its tree, over a base recorded first on P4's last commit (5bab871, the copy FULL ran: P4's screens, the wall
//   and the card's chrome, every one of the 48 combinations changed by them): P5.0's intended changes are the card's Before and After
//   block and its story row drawn by Compare (media/compare.js) and the Gallery block by the gallery (media/gallery.js), in every
//   combination; the signatures are hashes, so the two bases were compared combination by combination, not tag by tag.
//   Recorded again in P6.5 on its tree (the core run on 512b6ea found all 48 changed): P6.0-P6.5's intended changes are every block
//   kind's new preview (each family designed anew on the components: the About, Stories, Visit, Play, Community, Media, Guides and AR
//   blocks), the Story's Open Row back for a story not half read, Compare Points' names from world/places.js, in every combination.
//   Recorded again in P8.6 on its tree (call 105 d), over P6.7's base (07f8d84, which a copy of that commit signs 48 of 48): its signature
//   compared piece by piece differs in two places only, both P7-P8's intended changes in all 48: the kit's psst bubble group (calls 97 c, 98)
//   and the try steps made Requests (a step's does try -> show: g2, g6, g9, the card tour's d4, r6, d11, d17; calls 100 d, 101 a). The
//   pixels outside the signature (the chips' and nav labels' 500, calls 90 c, 91 a; the tight bar, 93 a; the model's still, 93 b) were
//   looked at pair by pair (the round's t11l_diffs.png).
//   Recorded again in P9.0 on its tree (calls 106, 108), over P8.6's base (a copy of 8f1e833 with its voice sets signs 48 of 48): the
//   views, the theme classes and the mascot sign as before; the JSON tail has three named changes only: the token --ts-duration-spring
//   in the motion durations (106 b), the Ribeira Palace's named parts (106 d), Words during a tour In the balloon (106, Q6 a).
//   Recorded again in P9.2 on its tree (call 113), over P9.1's base (a copy of 3e4abc4, its unhashed signatures compared line by line
//   with the tree's in all 48): the views, the theme classes and the mascot sign as before; the JSON tail has two named changes only,
//   the Library's five sound records (the earthquake's sounds, 113 a) and the Ribeira Palace's Roofline and River parts (113 a).
//   Recorded again in P9.3 on its tree (calls 114-115), over P9.2's base (a copy of 8ff1453, its unhashed signature compared part by
//   part with the tree's): the views, the theme classes and the mascot sign as before; three named changes only: the Wall Life looks
//   (#looks: the Living panel, the flow looks, depth layers, a sound, the carriage), the Library's hero and fixture records (#media, the
//   Ready line) and the wall's and the palace's new uses with the palace's part palace_front (#world).
//   Recorded again in P9.4 on its tree (calls 116-117), over P9.3's base (a copy of 1b961be, compared part by part the same way): two
//   named changes only: Settings' About opens the credits page (#faces: its link's data-vhelp="credits", 21 characters) and the
//   Library's records (#media: the heroes approved, H2c's cracks, the photos' records for the prototype only, the Ready line).
//   Recorded again in P10.2 on its tree (calls 121, 123), over P10.1's base (a copy of e307810 with its voice sets, its unhashed signature
//   compared part by part with the tree's): one named change only: Explore's "A tour of the wall" says the plan's honest minutes (#away:
//   the plan fitted to the time left from where the visitor stands, Deep at its own pace; Classic 6 -> 7 min, Fun's Quick 5 -> 4 min). The
//   Lab's phone column (part 10) is outside the signature.
//   Recorded again in V7g1 on its tree: the test drove the profile by a field that no longer exists (pf.style, since V7a pf.theme), so for
//   many rounds Premium and Playful signed the same phone and its [one] saw one dark cell shared by both (a Playful-dark edit "changed"
//   Premium-dark: the same combinations twice, not a shared cell). The test now sets pf.theme and writes its cells by {theme, mode}; [one]
//   passes as designed (12 combinations each, the other 36 as before). The base predates V7 (the themes' own looks, V7d-V7d3's tokens,
//   Marigold, the new entry): all 48 differ from it, by those intended changes, so it is recorded again here.
// MUTATE=1: one reader skips its move (a section's start read as the raw field, not through pv): [same] turns red.
const fs = require('fs'), path = require('path');
const { chromium, labUrl } = require('./pw');
const BASE = path.join(__dirname, 'test11l_base.json');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe'), { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = s => p.evaluate(x => LAB.run(x), s), J = s => R(s).then(JSON.parse), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info) : '')); };
  if (process.env.MUTATE) {
    await R('startOf=function(sec){return sec.start==="inherit"?D.card.secCfg.start:sec.start};""');
    console.log('MUTATION: a section\'s start read as the raw field (its move to pv skipped)');
  }
  // the page's signature for one combination of the options (what a visitor sees: an internal attribute such as Settings' data-prof,
  // renamed in this round, is left out, and so is the Lab-only kit page's "(the look's)" note, gone with the look's store it named, call 33 h;
  // P3.5b2a's renames are read back as the base had them: the style classes ts-style-* were ts-look-*, the gear's name Settings / Definições
  // was Card settings / Definições do cartão; the visitor's Settings sheet itself is left out, renamed and reordered in P3.5b2a and
  // pinned by test11m: the base is recorded again without it, on P3.5b2a's base commit, whose phone is b1's); the profile's fields as the page names them (style / length, or the
  // base commit's look / time when recording), the mascot's model through pv where the page has it (its source read as the base had it: the
  // 3D model, "glb", the one source since call 93)
  await R(`window.__t11l=function(c){var pf=P.profile;if("theme" in pf){pf.theme=c[0];pf.length=c[3]}else if("style" in pf){pf.style=c[0];pf.length=c[3]}else{pf.look=c[0];pf.time=c[3]}pf.mode=c[1];pf.audience=(window.__t11lAud||{})[c[2]]||c[2];pf.lang=c[4];
      emit("profileChanged","test");var _sp=settingsPanel;settingsPanel=function(){return""};var az=typeof pv==="function"?["glb",pv("D.guide.azuModel")]:[D.guide.azuStyle,D.guide.azuModel];
      var s=(modelSig()+"|"+themeClasses()+"|"+az.join(",")).replace(/ data-prof="[^"]*"/g,"").replace(/ [(]the look's[)]/g,"").replace(/ts-style-/g,"ts-look-").replace(/="Settings"/g,'="Card settings"').replace(/="Definições"/g,'="Definições do cartão"'),h=5381;settingsPanel=_sp;for(var i=0;i<s.length;i++)h=((h<<5)+h+s.charCodeAt(i))|0;return(h>>>0).toString(36)+"."+s.length};
    if(G.on)stopTour();closeOverlays();LAB.previewBar=false;LAB.rowDemo=false;D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile.asked=true;
    P.profile.text="phone";P.profile.motion="phone";LAB.phone=LAB.phone||{};LAB.phone.reduce=false;pointOpen("painting");goScreen("main",{stop:"half",reset:true});renderAll(false);""`);
  if (process.env.RECORD) {
    /* the base commit's three audiences as Expert · Fun, through its own data (call 33 d): each new audience signs as its old one, and
       Expert's own words become the texts (Fun keeping what Family read where the text changes under it) */
    await R(`if(PROFILE_AUDIENCES.indexOf("explorer")>=0){window.__t11lAud={expert:"explorer",fun:"family"};
      ovFields().forEach(function(f){var e=ovEntry(f.id,"expert");if(!e)return;if(!ovEntry(f.id,"family"))setOv(f.id,"family",{en:f.get.en,pt:f.get.pt});
        f.get.en=e.text.en.replace("its corner tower.","its [[corner tower]].");f.get.pt=e.text.pt.replace("o seu torreão.","o seu [[torreão]].");delete D.words.ov[f.id].expert});ovMap()}""`);
  }
  const combos = [];
  for (const s of ['premium', 'playful']) for (const m of ['light', 'dark']) for (const a of ['expert', 'fun']) for (const n of ['quick', 'classic', 'deep']) for (const l of ['en', 'pt']) combos.push([s, m, a, n, l]);
  const sigs = () => J('JSON.stringify(' + JSON.stringify(combos) + '.map(function(c){return window.__t11l(c)}))').then(a => { const o = {}; combos.forEach((c, i) => o[c.join('|')] = a[i]); return o });
  /* settled: the page's late parts (the 3D mascot's model, the fonts) loaded, two runs alike */
  let now = await sigs();
  for (let i = 0; i < 6; i++) { await p.waitForTimeout(2000); const again = await sigs(); if (JSON.stringify(again) === JSON.stringify(now)) break; now = again }
  if (process.env.RECORD) {
    fs.writeFileSync(BASE, JSON.stringify({ recorded: process.env.RECORD_NOTE || 'P3.5b3b\'s base commit (333db2c), its three audiences as Expert · Fun through its data (call 33 d)', combos: combos.length, sigs: now }, null, 1));
    console.log('RECORDED ' + combos.length + ' combinations into tests/test11l_base.json'); await b.close(); process.exit(0);
  }
  const base = JSON.parse(fs.readFileSync(BASE, 'utf8')).sigs;
  const diff = (a, b) => Object.keys(b).filter(k => a[k] !== b[k]);
  // ---------- [same] ----------
  const d0 = diff(now, base);
  ok('[same] every one of the ' + combos.length + ' combinations of today\'s options signs exactly as the base (card, demo, story, gallery, the theme classes, the mascot)', combos.length === 48 && Object.keys(base).length === 48 && d0.length === 0, d0.slice(0, 6));
  ok('[same] the combinations differ from each other (the signature sees the options: ' + new Set(Object.values(now)).size + ' distinct)', new Set(Object.values(now)).size >= 8);
  // ---------- [one] ----------
  const one = async (label, path, at, v, match) => {
    const was = await R(`JSON.stringify(getPath("${path}"))`);
    await R(`scopeSet("${path}",${JSON.stringify(v)},{fill:false,at:${JSON.stringify(at)}});""`);
    const d = diff(await sigs(), now), want = combos.filter(match).map(c => c.join('|'));
    await R(`setPath("${path}",${was});""`);
    ok(`[one] ${label}: exactly its ${want.length} combinations change, the other ${combos.length - want.length} are as before`, want.length > 0 && d.length === want.length && want.every(k => d.indexOf(k) >= 0), { changed: d.length, want: want.length, extra: d.filter(k => want.indexOf(k) < 0).slice(0, 3) });
  };
  const line = await R('D.blocks.effects.filter(function(f){return f.grp==="line"})[0].id');
  await one('the divider between blocks for Playful · Dark (' + line + ')', 'D.card.secCfg.divider', { theme: 'playful', mode: 'dark' }, line, c => c[0] === 'playful' && c[1] === 'dark');
  await one('the accent for Premium · dark (Garden)', 'D.app.theme.accent', { theme: 'premium', mode: 'dark' }, 'garden', c => c[0] === 'premium' && c[1] === 'dark');
  await one('the mascot for Expert (the poet; it varies by audience alone)', 'D.guide.azuModel', { audience: 'expert' }, 'poet', c => c[2] === 'expert');
  const d1 = diff(await sigs(), base);
  ok('[one] ...each put back: all ' + combos.length + ' combinations sign as before again', d1.length === 0, d1.slice(0, 4));
  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? `${fails} FAILED` : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
