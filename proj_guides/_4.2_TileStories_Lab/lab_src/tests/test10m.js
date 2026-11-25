// test10m (Playwright + the installed Edge): node tests/test10m.js -> PASS/FAIL per check. Merge round P2.1: the one voice service by
// real input (services/voice.js, world/guide-button.js's Settings › The guide, phone/settings.js's Forget, guide/controls.js, guide/game-ask.js,
// guidance/catalog.js's gdInForce). The audio really plays (the recorded sets' MP3s); every speaker is read in voiceNow().
// [every] Settings › The guide (opened by real taps on the ✦ and its menu) › Sonia · Raquel: every speaker then speaks in Sonia · Raquel:
//   a tour step (Start by a real tap), a spoken tip, a game's beat, an answer, the tour's end, Back to the game; the author's set
//   (D.guide.voice.set) untouched. The phone's voice (a real tap): every speaker on the device, the answers included (call 12).
// [forget] Detail Card › Saved answers › Forget (a real click): P.guide cleared (the voice, the speed, the mute), the author's Ryan · Duarte
//   speaks again.
// [keep] with Sonia · Raquel, a recorded step: Pause and Play (real taps) keep the same audio and source; 10 s back (a real tap) seeks the
//   clip, still recorded; the speed chip (a real tap) changes the clip's rate and P.guide.speed, still recorded; Back to the game (asking
//   during a game, then the Back chip's real tap): the step's line goes on RECORDED from its word (VOICE_MAP's open item: it was the device
//   voice from a stale copy), its audio at that word's time.
// [published] the published Lab (no key may be there, even if one were): an answer is the phone's voice, labelled "no live voice in the
//   published Lab"; on this computer with a key the live voice is first.
// [audience] the scope bar's Audience › Fun and Settings' Fun (real clicks): D unchanged, D.guidance included (its Guidance
//   preset is read: gdInForce gives the Family preset's values, D.guidance keeps the author's); back to Expert: the author's values in force.
// MUTATE=1: Settings writes the author's set (D) instead of P, Forget keeps P.guide, Back to the game says the line on the device voice,
//   the published page tries the live voice, the audience writes its preset into D: [every], [forget], [keep], [published] and [audience]
//   turn red.
const { chromium, labUrl } = require('./pw');
const { bar, barSel, barGroup, barPressed, barNote } = require('./bar');
const url = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(url, { timeout: 120000 }); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(600);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), T0 = Date.now();
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 600) : '')); };
  const until = async (src, ms) => { const t0 = Date.now(); while (Date.now() - t0 < ms) { if (await R(src)) return true; await W(60); } return false; };
  /* a real click at the element's middle (the mouse, as every guide test taps: Playwright's own click waited after a busy page's input
     for its next frame, past its 4 s, and the file stopped there) */
  const tap = async sel => { const l = p.locator(sel).first(); await l.scrollIntoViewIfNeeded({ timeout: 4000 }).catch(() => {}); const r = await l.boundingBox({ timeout: 4000 }); if (!r) throw new Error('no box to tap: ' + sel); await p.mouse.click(r.x + r.width / 2, r.y + r.height / 2); await W(250) };
  await until('voiceSets().length>=2', 10000);
  if (process.env.MUTATE) {
    await R('document.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-gset^=\\"voice|\\"]");if(t){D.guide.voice.set=t.dataset.gset.split("|")[1];setTimeout(function(){P.guide.voice=null},0)}},true);' +
      'document.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-forget]");if(t){var k=JSON.stringify(P.guide);setTimeout(function(){P.guide=JSON.parse(k)},0)}},true);' +
      'voiceRestore=function(k){if(!k)return;var l=VO.line;VO.line={text:k.text,kind:k.kind,onWord:k.onWord,onEnd:k.onEnd,from:k.k,why:[],plan:{order:[{src:"device",voice:""}]}};voiceNext(null)};' +
      'var _ve=voiceEnv;voiceEnv=function(){var e=_ve();e.published=false;return e};' +
      'on("audience.set",function(a){D.guidance.pace=scopeFull("D.guidance.pace",gdPace())});""');
    console.log('MUTATION: Settings writes D, Forget keeps P.guide, Back to the game on the device voice, the published page tries live, the audience writes D.guidance');
  }
  const base = 'if(G.on)stopTour();if(G.gd.pages)gdPagesEnd("test",false);gdStop("test");ph.querySelectorAll(".onb").forEach(function(o){o.remove()});closeOverlays();LAB.previewBar=false;LAB.noCamera=false;LAB.rowDemo=false;D.guidance.on=false;D.card.hints.on=false;P.guide={mute:false};P.introSeen=true;P.profile.lang="en";' +
    'window.LABKEYS={};D.guide.voice.set=VOICE_DEFAULT;D.guide.voice.live.provider="set";D.guide.voice.noRec="voice";D.guide.intro="off";D.guide.panel="dock";D.guide.dockStart="mini";P.profile=profileDefaults();P.profile.asked=true;' +
    'pointOpen("painting");goScreen("main",{stop:"full",reset:true});renderAll(false);""';
  await R(base); await W(300);
  const NOW = 'var n=voiceNow();n?[n.src,n.by,n.text]:null';
  /* each speaker, said by its own module's function; each returns voiceNow() as the line starts */
  const speak = {
    step: async () => { await R('if(G.on)stopTour();scr.scrollTop=0;renderPhone(false)'); await tap('#ph .hero [data-g="start"]'); await until('G.on&&voiceNow()&&voiceSaying(stepText(D.tour.guideSteps[G.i]))', 6000); const r = await R(NOW); await R('stopTour()'); return r },
    tip: async () => { await R('var it=D.guidance.items.inview;gdVoice({text:gdLine(Object.assign({},it,{says:"fab_comment_1"}),false,{point:"the Torreão"}),at:0})'); await W(300); const r = await R(NOW); await R('voiceStop()'); return r },
    beat: async () => { await R('G.gd.bt={kind:"test",clk:{acc:0,at:performance.now()}};gdBeatSay(TXT("tour_back"))'); await W(300); const r = await R(NOW); await R('voiceStop();G.gd.bt=null'); return r },
    answer: async () => { await R('AG.mock={text:L(byId(D.tour.guideSteps,"g8").text)};D.agent.provider="mock";applyProvider();D.guide.voice.answers.spoken=true;agCardAsk();ask("A question?")'); await until('voiceNow()&&voiceNow().answer', 6000); const r = await R(NOW); await R('voiceStop();D.agent.provider="offline";applyProvider()'); return r },
    end: async () => { await R('teAzuAsk()'); await W(300); const r = await R(NOW); await R('voiceStop()'); return r },
    back: async () => { await R('G.ga.on=false;var g=gaSample();gaPause(g,"test");gaBack("test")'); await W(300); const r = await R(NOW); await R('voiceStop();G.ga.on=false'); return r }
  };
  const all = async () => { const o = {}; for (const k of Object.keys(speak)) { o[k] = await speak[k](); await R('voiceStop()'); } return o };
  const openGuideSettings = async () => { await R('if(G.on)stopTour();setOverlay("menu",false);goScreen("main",{stop:"full"});renderAll(false);scr.scrollTop=900;fabLayer()'); await W(400); await tap('#ph .gbtn'); await W(200); await tap('#ph [data-gbgo="settings"]'); await W(300) };

  // ---------- [every] ----------
  const d0 = await R('JSON.stringify(D.guide.voice)');
  await openGuideSettings();
  /* a set that left the offer (a line with no recording, services/voice-coverage.js) is not pickable: the file says so as a check and
     goes on (call 103: its lines wait for the developer's render) */
  const srOff = await R('[voicesOffered().indexOf("azure-sonia-raquel")>=0,voiceOfferWords("azure-sonia-raquel"),!!ph.querySelector(\'#ph [data-gset="voice|azure-sonia-raquel"]\')]');
  if (!srOff[0]) ok('[every] Sonia · Raquel is offered to visitors, so Settings › The guide can pick it (not offered: ' + srOff[1] + '; Settings shows it: ' + srOff[2] + ')', false, srOff);
  else await tap('#ph [data-gset="voice|azure-sonia-raquel"]');
  const pv = await R('[P.guide.voice,JSON.stringify(D.guide.voice)]'); await R('setOverlay("settings",false);renderAll(false)');
  if (srOff[0]) ok('[every] Settings › The guide › Sonia · Raquel (real taps): the visitor\'s choice in P.guide.voice, D.guide.voice untouched', pv[0] === 'azure-sonia-raquel' && pv[1] === d0, pv);
  const s1 = srOff[0] ? await all() : {}, names = srOff[0] ? Object.keys(s1) : [];
  if (srOff[0]) ok('[every] ...every speaker speaks in Sonia · Raquel (a step, a spoken tip, a beat, an answer, the tour\'s end, Back to the game: recorded)', names.every(k => s1[k] && s1[k][0] === 'recorded' && s1[k][1] === 'Sonia · Raquel (Azure)'), s1);
  await openGuideSettings(); await tap('#ph [data-gset="voice|device"]'); await R('setOverlay("settings",false);renderAll(false)');
  const s2 = await all(), n2 = names.length ? names : Object.keys(s2);
  ok('[every] The phone\'s voice (a real tap): every speaker on the device, the answer included (one setting changes every speaker)', n2.length > 0 && n2.every(k => s2[k] && s2[k][0] === 'device'), s2);
  ok('[every] ...Speaking now names it: "The phone\'s voice (the voice chosen is the phone\'s)"', /^The phone's voice \(the voice chosen is the phone's\)/.test(await R('voiceNowText()')), await R('voiceNowText()'));

  // ---------- [forget] ----------
  await R('P.guide.speed=1.5;P.guide.mute=true;ui.tab="card";ui.level=1;ui.op={s0:true,s0card:true};renderEditor();""'); await W(200);
  await tap('#ed [data-forget]'); await W(300);
  const fg = await R('[JSON.stringify(P.guide),guideSpeed()]');
  /* Forget also gives back a new visitor's profile: Who's exploring asks again; answered here, as a visitor would */
  await R('P.guide.mute=false;P.profile.asked=true;ph.querySelectorAll(".onb").forEach(function(o){o.remove()})'); const st = await speak.step();
  ok('[forget] Forget (a real click): P.guide cleared (voice, speed, mute), the author\'s Ryan · Duarte speaks again', fg[0] === '{}' && fg[1] === 1 && st && st[0] === 'recorded' && st[1] === 'Ryan · Duarte (Azure)', { fg, st });

  // ---------- [keep] ----------
  await R(base + ';P.guide.voice="azure-sonia-raquel"'); await R('scr.scrollTop=0;renderPhone(false)'); await tap('#ph .hero [data-g="start"]');
  await R('stopSpeech();G.paused=false;G.i=D.tour.guideSteps.findIndex(function(s){return s.id==="g5"});runStep()');
  await until('G.recAudio&&G.recAudio.currentTime>1.2', 8000);
  const a0 = await R('window.A0=G.recAudio;[voiceNow().src,voiceNow().by]');
  await tap('#ph [data-g="pause"]'); await W(400); const k1 = await R('[G.paused,G.recAudio===A0,A0.paused,A0.currentTime]'); await W(400);
  await tap('#ph [data-g="play"]'); await W(600); const k2 = await R('[G.paused,G.recAudio===A0,!A0.paused,A0.currentTime,voiceNow().src]');
  ok('[keep] Pause and Play (real taps): the same recorded audio holds, then plays on from where it was (Sonia · Raquel)', a0[0] === 'recorded' && a0[1] === 'Sonia · Raquel (Azure)' && k1[0] && k1[1] && k1[2] && !k2[0] && k2[1] && k2[2] && k2[3] > k1[3] && k2[4] === 'recorded', { a0, k1, k2 });
  await until('A0.currentTime>3', 6000);
  await tap('#ph [data-g="back10"]'); await W(700);
  const k3 = await R('var s=G.seekedTo,w=s&&G.recWords&&G.recWords[s.k];[voiceNow().src,voiceNow().by,s&&s.j,s&&s.k,!!G.recAudio&&!!w&&G.recAudio.currentTime>=w[0]-0.05]');
  ok('[keep] 10 s back (a real tap): the tour goes back to the step and word 10 s earlier, its clip seeked to that word, still recorded in Sonia · Raquel', k3[0] === 'recorded' && k3[1] === 'Sonia · Raquel (Azure)' && k3[2] >= 0 && k3[4], k3);
  await R('ui.dockH="peek";renderGuide()'); await W(300); await tap('#ph [data-g="speed"]'); await W(300); const k4 = await R('[!!G.recAudio,G.recAudio&&G.recAudio.playbackRate,P.guide.speed,voiceNow().src,D.guide.voice.speed]');
  ok('[keep] the speed chip (a real tap): the clip\'s rate is the next speed of the preset, the visitor\'s (P.guide.speed), still recorded, D untouched', k4[0] && k4[1] === 1.25 && k4[2] === 1.25 && k4[3] === 'recorded' && k4[4] === 1, k4);
  await R('P.guide.speed=null;voiceSpeed(1);stopSpeech();G.paused=false;G.i=D.tour.guideSteps.findIndex(function(s){return s.id==="g5"});runStep()'); await until('G.recAudio&&G.recAudio.currentTime>2&&G.hl&&G.hl.k>4', 8000);
  const kk = await R('window.K0=G.hl.k;window.TXT0=stepText(D.tour.guideSteps[G.i]);var g=gaSample();G.ga.on=false;gaPause(g,"test");[G.paused,G.ga.voice&&G.ga.voice.k,G.ga.voice&&G.ga.voice.text===TXT0]');
  await R('say("A short answer while the game waits.",function(){},function(){},{kind:"answer"})'); await W(500);
  await R('gaDraw()'); const chip = await p.locator('#ph [data-ga="back"]').count();
  if (chip) await tap('#ph [data-ga="back"]'); else await R('gaBack("Back to the game")');
  await until('voiceSaying(TXT0)&&G.recAudio', 8000); await W(300);
  const k5 = await R('var n=voiceNow(),w=G.recWords&&G.recWords[K0];[n&&n.src,n&&n.by,voiceSaying(TXT0),!!G.recAudio,G.recAudio&&w?G.recAudio.currentTime>=w[0]-0.05:false,G.paused]');
  ok('[keep] Back to the game (asking during a game, then Back): the step\'s line goes on recorded in Sonia · Raquel from its word, its clip at that word\'s time (never the device voice)', kk[0] && kk[2] && k5[0] === 'recorded' && k5[1] === 'Sonia · Raquel (Azure)' && k5[2] && k5[3] && k5[4] && !k5[5], { kk, k5, chip });
  await R('stopTour()');

  // ---------- [published] ----------
  await R(base + ';window.LABKEYS={azure:"az",azureRegion:"westeurope"};window.LABLOCAL0=labLocal;labLocal=function(){return false};""');
  const pb = await R('var r=voicePlan("answer").order[0];[r.src,r.ok,r.why]');
  await R('voiceStop();say("An answer nobody recorded.",function(){},function(){},{kind:"answer"})'); await W(300);
  const pb2 = await R('[voiceNow().src,voiceNowText()]');
  ok('[published] the published Lab: an answer is the phone\'s voice, labelled "no live voice in the published Lab" (even with a key in the page)', pb[0] === 'live' && pb[1] === false && pb2[0] === 'device' && /no live voice in the published Lab/.test(pb2[1]), { pb, pb2 });
  await R('voiceStop();labLocal=LABLOCAL0');
  const lc = await R('var r=voicePlan("answer").order[0];[r.src,r.ok,r.voice]');
  ok('[published] ...on this computer with the key, the live voice comes first (Azure, the set\'s Ryan)', lc[0] === 'live' && lc[1] === true && lc[2] === 'en-GB-RyanNeural', lc);
  await R('window.LABKEYS={}');

  // ---------- [audience] ----------
  await R(base); await R('ui.tab="app";renderAll(false);""'); await W(300);
  const inForce = 'JSON.stringify([gdCtxBase().pace,gdItems().map(function(x){return x.kindRatio})])';
  const dOf = 'JSON.stringify(D)', db = await R(dOf), ex = await R(inForce);
  await bar(p, 'audience', 'fun'); await R('renderPhone(false)'); await W(300);
  const da = await R(dOf), fam = await R('[audienceNow(),gdCtxBase().pace===gdPace({audience:"fun",length:lengthNow()}),gdCtxBase().pace,gdPace({audience:"expert",length:lengthNow()})]');
  ok('[audience] the scope bar\'s Audience › Fun (a real click): D unchanged, D.guidance included; Fun\'s own Talkativeness cells are in force (read, not written)', da === db && fam[0] === 'fun' && fam[1] && fam[2] !== fam[3], fam);
  await openGuideSettings(); await R('var v=ph.querySelector(".vset");if(v)v.scrollTop=0'); await tap('#ph [data-prof="audience|expert"]'); await W(200); await tap('#ph [data-prof="audience|fun"]'); await W(200);
  const ds = await R(dOf);
  await tap('#ph [data-prof="audience|expert"]'); await W(200); const back = await R('[audienceNow(),' + inForce + ']');
  ok('[audience] Settings\' Fun, then Expert (real taps): D still unchanged; Expert\'s own cells are in force again', ds === db && back[0] === 'expert' && back[1] === ex, back[0]);
  await R('setOverlay("settings",false);P.profile=profileDefaults();P.profile.asked=true;renderAll(false)');

  ok('no page errors', errs.length === 0, errs.slice(0, 4));
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  console.log(fails ? `${fails} FAILED` : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
