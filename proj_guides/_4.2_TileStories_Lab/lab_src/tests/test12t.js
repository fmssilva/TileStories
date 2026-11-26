// test12t (about 200 s, Playwright + the installed Edge): node tests/test12t.js -> PASS/FAIL per check. Round P9.3 (calls 114-115, study
// _4.4 §9): Make media in place and the wall's file hosts (media/make.js, world/wall-hosts.js, media/model.js's clip slot, media/make-scenes.js),
// by real mouse clicks on the Lab's Editor and phone; the hosts with their fixtures (assets/fixtures/).
// [flow]      Places › the palace › On the wall › The river, living: its Plays line (its code look: no file); Make media for this use (a real
//             click) opens the flow in the use's foldout, pre-filled (Living panel, the river, Generate, Gemini Omni 1.2 Flash, the quote
//             "4 takes · about $1.68 · Gemini API this month $0.00 of $10.00"); Generate (a real click) writes the job card: 2 clicks;
// [files]     Add the files by a real file pick (the Architect's result JSON): two Draft takes made by the job, their auto-check chips;
// [review]    a take On the wall (a real click): it plays on the river's region (a take under review); Side by side: the two takes and the
//             code twin in a row; Approve: the use plays it for visitors, its label "Animated with AI" over the region; 5.1's Review queue
//             lists the Drafts by job;
// [authoring] Library › 5.7: the providers (Gemini's key found: no in the headless probe, never a key), each kind's default generator, a
//             cap's slider writes D.authoring.caps (its demo declared), the palette's six colours from the wall's art, the templates, the job;
// [scenes]    Ask Azu's console scenes, each as the developer presses it: mm_video (the Living panel plays its fixture, then Calm, tier 0,
//             Reduce Motion, a broken file down the ladder), mm_layers (registered from the front, apart as the phone turns, flat under
//             Reduce Motion), mm_sound (an HRTF panner following its region; Sounds Off silent with why), mm_glb (a GLB's clip on the
//             fall track; round P9.4: H2's approved GLB, the fall's default, and How we know's credit), mm_make, mm_review (its
//             label clear of the names and markers, under review and approved) and mm_sprite (round P9.4: a sprite sheet over its
//             cover patch, the fixture then H3's carriage);
// [flow60]    H1's flow loops with no seam over 60 s: its frame at 59.98 s is closer to 0 s's than 1 s's is (the period divides 60).
//             Its clock is set, never waited on (round P9.4, call 117: it was red 2 of 3 at the threshold): the river's flow look is drawn
//             at each time straight into its own canvas in one synchronous call (whFlowDraw with WH.flowAt held), so nothing else on
//             the wall (Wall Life, the frame's own clock) is in the pixels, and the same time draws the same pixels;
// [avoid]     the ✦ off the places: with the palace's marker under the ✦ after a tour stops, the ✦ folds or moves and a real tap on the
//             marker opens the palace's On tap.
// [download]  (round P10.0) the job card's Download (a real click): through the viewer's save when the page has it (the artifact
//             capability downloads: save({filename, data}) with the job's JSON), its outcome beside the button (saved; declined, Copy
//             still works); without it, the plain download of the same file.
// MUTATE=1 (or a list: flow, ladder, layers, sound, avoid, download): Generate writes nothing; the ladder always plays the file; the
//   layers never part; the panner stays in the middle; the ✦ never moves off a place; Download always makes a plain download. Each turns
//   its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['flow', 'ladder', 'layers', 'sound', 'avoid', 'download'] : process.env.MUTATE.split(',')) : [];
  const T0 = Date.now();
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(1200);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  const until = async (cond, ms) => { const t0 = Date.now(); while (Date.now() - t0 < (ms || 30000)) { if (await R('!!(' + cond + ')')) return true; await W(150); } return false; };
  const click = async (sel, root) => { const c = await J(`(function(){var e=${root || 'ed'}.querySelector('${sel}');if(!e||!e.getClientRects().length)return null;e.scrollIntoView({block:"center"});var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true; };
  if (MUT.includes('flow')) { await R('mkJobOf=function(){return{id:"",crop:null,input:{},quote:null}};var _ap=D.authoring.jobs.push;D.authoring.jobs.push=function(){return 0};""'); console.log('MUTATION: Generate writes nothing'); }
  if (MUT.includes('ladder')) { await R('var _mr=mediaRung;mediaRung=function(r,c){return _mr(r,Object.assign({},c,{preview:true,calm:false,tier:2,reduce:false,failed:false}))};""'); console.log('MUTATION: the ladder always plays the file'); }
  if (MUT.includes('layers')) { await R('whLift=function(b){return{a:b.x1-b.x0,b:0,c:0,d:b.y1-b.y0,e:b.x0,f:b.y0}};""'); console.log('MUTATION: the layers never part'); }
  if (MUT.includes('sound')) { await R('var _wtS=worldToScreen;worldToScreen=function(x,y,z){var s=_wtS(x,y,z);return s};lifeSound=(function(f){return function(e,s){var c=ui.camX;f(e,s);var n=WH.sndNow&&WH.sndNow[s.o.u.id];if(n)n.pos.x=0}})(lifeSound);""'); console.log('MUTATION: the panner stays in the middle'); }
  if (MUT.includes('avoid')) { await R('gbAvoid=function(){};""'); console.log('MUTATION: the ✦ never moves off a place'); }
  await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t12t")}P.prefs.life=true;setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);""');

  // ---------- [flow] a use -> Make media for this use -> Generate ----------
  await R('ui.tab="places";ui.level=9;ui.op={};ui.op["pl:onwall"]=true;ui.op["pw:rp3"]=true;renderEditor();""');
  const plays0 = await J('(function(){var f=ed.querySelector(\'[data-fo="pw:rp3"]\'),rs=f?[].slice.call(f.querySelectorAll(".row")):[],r=rs.filter(function(x){var l=x.querySelector("label");return l&&/^Plays/.test(l.textContent)})[0];return r?r.textContent:""})()');
  let clicks = 0; if (await click('[data-mkuse="rp3"]')) clicks++; await until('ed.querySelector("[data-mkflow]")', 5000);
  const f1 = await J('(function(){var s=mkState();return{kind:s&&s.K.id,part:s&&s.region&&s.region.key,src:s&&s.src,gen:s&&s.genId,quote:(ed.querySelector("[data-mkquote]")||{}).textContent,with:(ed.querySelector("[data-mkwith]")||{}).textContent,prompt:s&&s.prompt}})()');
  if (await click('[data-mkgo]')) clicks++; await until('ed.querySelector("[data-mkjob] .json")', 5000);
  const job = await J('(function(){var j=D.authoring.jobs[D.authoring.jobs.length-1];return j?{id:j.id,kind:j.kind,crop:j.crop&&j.crop.box,gen:j.generator&&j.generator.model,usd:j.quote&&j.quote.usd,rights:j.input.rights,use:j.use,prompt:j.prompt,card:!!ed.querySelector("[data-mkjob] .json")}:null})()');
  ok('[flow] the use\'s Plays line says its code look plays (no file yet)', /Plays its code look: no file/.test(plays0), plays0);
  ok('[flow] Make media for this use opens the flow in the use\'s foldout, pre-filled: Living panel, the river, Generate, Gemini Omni 1.2 Flash, the template\'s prompt, the quote',
    f1.kind === 'living' && f1.part === 'part:river' && f1.src === 'generate' && f1.gen === 'omni_720' && /^Gemini Omni 1\.2 Flash · 720p · 6 s · 4 takes$/.test(f1.with) && /^4 takes · about \$1\.68 · Gemini API this month \$0\.00 of \$10\.00$/.test(f1.quote) && /azulejo tile painting of the river at The Ribeira Palace/.test(f1.prompt), f1);
  ok('[flow] Generate writes the job card in 2 clicks from the use: kind, the river\'s crop, the input\'s rights, the prompt, the generator, the quote', !!job && clicks === 2 && job.id === 'job_0001' && job.kind === 'living' && JSON.stringify(job.crop) === '[150,382,640,441.5]' && job.gen === 'gemini-omni-1.2-flash' && job.usd === 1.68 && job.rights === 'prototype' && job.use === 'rp3' && job.card, { clicks, job });

  // ---------- [download] the job card's Download (round P10.0): the viewer's save when the page has it, else the plain download ----------
  if (MUT.includes('download')) { await R('mkDownload=function(j){var a=document.createElement("a");a.href=URL.createObjectURL(new Blob([JSON.stringify(j,null,2)],{type:"application/json"}));a.download=j.id+".json";a.click()};""'); console.log('MUTATION: Download always makes a plain download'); }
  await R('window.__mkSave=null;MK_DL={save:function(o){window.__mkSave=o;return Promise.resolve({status:"saved"})}};""');
  await click('[data-mkdown]'); await until('ed.querySelector("[data-mksaved]")', 3000);
  const dl1 = await J('(function(){var o=window.__mkSave,d=null;try{d=o&&JSON.parse(o.data)}catch(e){}return{name:o&&o.filename,id:d&&d.id,kind:d&&d.kind,line:(ed.querySelector("[data-mksaved]")||{}).textContent||""}})()');
  await R('MK_DL={save:function(){return Promise.reject({code:"declined",message:"no"})}};""'); await click('[data-mkdown]'); await until('/declined/.test((ed.querySelector("[data-mksaved]")||{}).textContent||"")', 3000);
  const dl2 = await R('(ed.querySelector("[data-mksaved]")||{}).textContent||""');
  await R('MK_DL=null;""'); const dlw = p.waitForEvent('download', { timeout: 5000 }).then(d => d.suggestedFilename(), () => null);
  await click('[data-mkdown]'); const dl3 = await dlw;
  ok('[download] through the viewer\'s save: the job\'s JSON as <job>.json, the outcome beside the button', !!job && dl1.name === job.id + '.json' && dl1.id === job.id && dl1.kind === 'living' && /^Saved through the viewer: /.test(dl1.line), dl1);
  ok('[download] declined by the viewer: said beside the button, Copy still works; without the viewer\'s save, the plain download of the same file', /^Not saved \(declined\): Copy still works$/.test(dl2) && dl3 === (job && job.id) + '.json', { dl2, dl3 });

  // ---------- [files] Add the files: the Architect's result, by a real file pick ----------
  const result = { job: (job && job.id) || 'job_0001', takes: [{ file: 'assets/fixtures/quay_living_2s.mp4', qa: { palette_de: 3.1, grid: true, seam: 1.3, flicker: 0.4, length_s: 2, size_mb: 0.11 } }, { file: 'assets/fixtures/quay_living_2s.mp4', qa: { palette_de: 7.2, grid: false, seam: 4, flicker: 1.6, length_s: 2, size_mb: 0.11 } }] };
  const inp = await p.$('[data-mkfiles]');
  if (inp) await inp.setInputFiles({ name: 'job_0001.result.json', mimeType: 'application/json', buffer: Buffer.from(JSON.stringify(result)) });
  await until('mkTakes("job_0001").length===2&&ed.querySelectorAll("[data-mkjob] .mm-chips").length===2', 8000);
  const fl = await J('({takes:mkTakes("job_0001").map(function(r){return[r.id,r.review,r.make.how,r.make.job,r.inputRights,r.fallback,mediaLabel(r)]}),warn:[].map.call(ed.querySelectorAll("[data-mkjob] .mm-chips"),function(c){return c.querySelectorAll(".chip.warn").length}),state:(D.authoring.jobs[0]||{}).state})');
  ok('[files] Add the files (a real file pick): two Draft takes made by the job (generated, their input rights for the prototype only (call 117 b), the flow look their twin), their chips (take 2\'s palette, grid, seam and flicker marked)',
    fl.takes.length === 2 && fl.takes.every(t => t[1] === 'draft' && t[2] === 'generate' && t[3] === 'job_0001' && t[4] === 'prototype' && t[5] === 'look:wl_flow_river') && fl.warn.join() === '0,4' && fl.state === 'returned', fl);

  // ---------- [review] on the wall, side by side, Approve ----------
  await click('[data-mkview="job_0001_t1"]');
  const rv1 = await until('(function(){var v=lifeHostNow().video.filter(function(x){return x.id==="job_0001_t1"})[0];return v&&v.drawn>5})()', 20000);
  const rr = await J('lifeHostNow().rung.rp3');
  ok('[review] On the wall (a real click): take 1 plays on the river\'s region, the ladder\'s preview (a take under review)', rv1 && rr.rung === 'file' && /under review/.test(rr.why), rr);
  await click('[data-mkside]'); await until('lifeHostNow().side', 8000); const sd = await J('lifeHostNow().side');
  ok('[review] Side by side: the two takes and the code twin in a row across the region', sd && sd.order.join() === 'job_0001_t1,job_0001_t2,code twin', sd);
  const q1 = await J('ed.querySelectorAll(\'[data-fo="mk:queue"]\').length');
  await click('[data-mkok="job_0001_t1"]'); await until('ph.querySelector(\'[data-whlabel="rp3"] .ts-recon\')', 10000);
  const ap = await J('({media:placeById("ribeira_palace").world.onWall[2].media,review:(mediaRec("media:job_0001_t1")||{}).review,picked:((mediaRec("media:job_0001_t1")||{}).make||{}).picked,rung:lifeHostNow().rung.rp3,label:(ph.querySelector(\'[data-whlabel="rp3"] .ts-recon\')||{}).textContent,undo:undoCan().undo})');
  ok('[review] Approve: the use plays take 1 for visitors (the approved file), its label "Animated with AI" over the region', ap.media === 'media:job_0001_t1' && ap.review === 'approved' && ap.picked === 1 && ap.rung.rung === 'file' && /approved/.test(ap.rung.why) && ap.label === 'Animated with AI', ap);
  await R('ui.tab="library";ui.level=1;ui.op={};ui.op["mk:queue"]=true;renderEditor();""');
  const qu = await J('(function(){var f=ed.querySelector(\'[data-fo="mk:queue"]\');return f?{text:f.querySelector("summary").textContent,job2:/job_0001, take 2/.test(f.textContent),rows:f.querySelectorAll(".row").length}:null})()');
  ok('[review] Library › 5.1\'s Review queue lists the Drafts by job (take 2 still waiting)', !!qu && qu.job2 && /Draft records, by job/.test(qu.text), qu);

  // ---------- [authoring] Library › 5.7 ----------
  await R('ui.tab="library";ui.level=9;ui.op={};["mk:providers","mk:kinds","mk:caps","mk:style","mk:templates","mk:jobs"].forEach(function(k){ui.op[k]=true});renderEditor();""');
  const au = await J('(function(){var t=function(id){var f=ed.querySelector(\'[data-fo="\'+id+\'"]\');return f?f.textContent:""};return{prov:/Gemini API.*key found: no/.test(t("mk:providers")),date:/prices checked on 2026-11-26/.test(t("mk:providers")),nokey:!/AIza/.test(ed.innerHTML),kinds:ed.querySelectorAll(\'[data-fo="mk:kinds"] select\').length,pal:+(ed.querySelector("[data-mkpal]")||{dataset:{}}).dataset.mkpal,tpl:ed.querySelectorAll("[data-mktpl]").length,jobs:/job_0001/.test(t("mk:jobs")),node:(ED_NODES.filter(function(n){return n.id==="5.7"})[0]||{}).planned||""}})()');
  const capSet = await J('(function(){var e=ed.querySelector(\'[data-fo="mk:caps"] [data-num="@D.authoring.caps.gemini"]\');return{has:!!e,demo:!!firstAnswer("rowDemo.spec","D.authoring.caps.gemini")}})()');
  ok('[authoring] 5.7: the providers with key found yes / no (never a key) and the prices\' date, each kind\'s default generator, the palette\'s six colours from the wall\'s art, the templates, the job; the node built',
    au.prov && au.date && au.nokey && au.kinds >= 9 && au.pal === 6 && au.tpl === 11 && au.jobs && !au.node, au);
  ok('[authoring] a provider\'s cap is a row with its path (D.authoring.caps.gemini) and its demo', capSet.has && capSet.demo, capSet);
  await R('placeById("ribeira_palace").world.onWall[2].media="";ui.mk=null;ui.mkJob="";ui.mkReview=null;WH.side=null;goScreen("main",{stop:"closed"});renderPhone(false);""');

  // ---------- [flow60] H1 loops with no seam over 60 s ----------
  // the look drawn at time t into a canvas of its own (the river's box at 1.5 px a wall unit), its clock held for that one call
  const pix = t => J(`(function(){var b={x0:150,y0:382,x1:640,y1:441.5},k=1.5,c=document.createElement("canvas");c.width=Math.round((b.x1-b.x0)*k);c.height=Math.round((b.y1-b.y0)*k);
    var x=c.getContext("2d");x.setTransform(k,0,0,k,-b.x0*k,-b.y0*k);var r=effectResolve({look:"wl_flow_river",intensity:"normal"}),keep=WH.flowAt;WH.flowAt=${t};
    try{whFlowDraw({sc:k,dpr:1,ctx:x},r,b,0)}finally{WH.flowAt=keep}if(WH.flowT!==${t})return null;
    return[].slice.call(x.getImageData(0,0,c.width,c.height).data).filter(function(v,i){return i%37===0})})()`);
  await until('whGLReady()', 20000);
  const a0 = await pix(0) || [], a1 = await pix(1) || [], a0b = await pix(0) || [], a59 = await pix(59.98) || [];
  const dist = (x, y) => x.reduce((s, v, i) => s + Math.abs(v - (y[i] || 0)), 0) / Math.max(1, x.length);
  ok('[flow60] H1 (the river\'s flow) loops with no seam at 60 s: its frame at 59.98 s is far closer to 0 s\'s than 1 s\'s is', a0.length > 100 && dist(a0, a59) < dist(a0, a1) * 0.5 && dist(a0, a59) <= dist(a0, a0b) * 1.5 + 0.1 && dist(a0, a1) > 0.5, { d59: dist(a0, a59), d1: dist(a0, a1), noise: dist(a0, a0b), n: a0.length });

  // ---------- [scenes] Ask Azu's console scenes ----------
  const scene = async id => J(`(function(){var i=AGSCENES.findIndex(function(s){return s.id==="${id}"});return agRunScene(i).then(function(r){return r})})()`);
  for (const [id, re] of [['mm_video', /played/], ['mm_layers', /near/], ['mm_sound', /HRTF/], ['mm_glb', /clip/], ['mm_make', /job card/], ['mm_review', /Animated with AI/], ['mm_sprite', /cover patch/]]) {
    const r = await scene(id); ok('[scenes] ' + id + ': ' + (r && r.note || ''), !!r && r.ok && re.test(r.note), r && { note: r.note, ans: r.answer });
  }

  // ---------- [avoid] the ✦ off the palace's marker after a tour stops ----------
  await R('twSetup();D.app.comfort.phoneUp=900;""'); await R('Promise.resolve(twStart())'); await until('G.on', 15000); await R('stopTour();wtEnd();goScreen("main",{stop:"closed"});renderPhone(false);""'); await until('ph.querySelector(".gbtn-wrap:not(.intour)")', 8000);
  // the palace's marker framed right under the ✦ (its button and its label)
  await R('(function(){var w=ph.querySelector(".gbtn-wrap:not(.intour)"),a=phRect(w),p=twPlace();ui.camZoom=2.4;var g=camGeom(),pl=D.wall.plane,tx=a.l+a.w*0.75,ty=a.t+a.h*0.3;ui.camX=(tx-p.pos.x/pl.w*g.dw)/(g.W-g.dw);ui.camY=(ty-p.pos.y/pl.h*g.dh)/(g.H-g.dh);camPaint();renderPhone(false);worldKick()})();""');
  await W(700);
  const av = await J('(function(){var p=twPlace(),P=worldToScreen(p.pos.x,p.pos.y),r=ph.getBoundingClientRect(),q=r.width/ph.offsetWidth,e=document.elementFromPoint(r.left+P.x*q,r.top+P.y*q);return{avoid:G.gb.avoid,under:e?!!e.closest(".gbtn-wrap"):null,at:e?String(e.className||e.tagName).slice(0,40):"",P:[Math.round(P.x),Math.round(P.y)],wrap:phRect(ph.querySelector(".gbtn-wrap:not(.intour)")),x:r.left+P.x*q,y:r.top+P.y*q}})()');
  await p.mouse.click(av.x, av.y); await until('ui.tap==="ribeira_palace"||ph.querySelector(".tapc")', 6000);
  const tp = await J('({tap:ui.tap,menu:overlayOn("menu"),tapc:!!ph.querySelector(".tapc")})');
  ok('[avoid] with the palace\'s marker under the ✦ after a tour stops, the ✦ folds its label or takes the other side (Azu beside it lets the tap through), and a real tap on the marker opens the palace (never the ✦\'s menu)', (!av.under || /through/.test(av.avoid) && /azfab/.test(av.at)) && /(folded|side|through)/.test(av.avoid) && !tp.menu && (tp.tap === 'ribeira_palace' || tp.tapc), { av, tp });
  await R('tapClose();twPut([]);""');

  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  } catch (e) { fails++; console.log('FAIL the run stopped: ' + e.message); }
  await b.close();
  console.log((fails ? 'FAILED ' + fails : 'ALL PASS') + ' (' + Math.round((Date.now() - T0) / 1000) + ' s)');
  process.exit(fails ? 1 : 0);
})();
