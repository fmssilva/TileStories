// The self-test's page driver (tests/runtest8.ps1 starts it; not a test file of run_tests.js): node tests/selftest_walk.js <hash> <profile
// dir> <minutes>. Opens the Lab at #<hash> (selftest, selftest=<tabs>) in the installed Edge, headless, with its own profile (the runner's
// memory guard watches that profile's processes), the 2D canvas on the CPU (tests/pw.js's LAUNCH_ARGS), the JavaScript heap capped and gc() exposed (the walk collects between its slices); waits until the walk's JSON (#selftest's data-json) is
// written and no longer pending (the walk runs in slices, editor/selftest.js, so the page answers between them), then prints "JSON <its
// json>" on one line, and the page's console errors. A walk still pending after <minutes> prints "TIMEOUT".
const { chromium, labUrl } = require('./pw');
const [, , HASH, PROFILE, MINUTES] = process.argv;
(async () => {
  const ctx = await chromium.launchPersistentContext(PROFILE, { executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', headless: true,
    viewport: { width: 1400, height: 1500 }, args: ['--disable-gpu', '--js-flags=--max-old-space-size=2048 --expose-gc'] });
  const p = ctx.pages()[0] || await ctx.newPage(); const errs = [];
  p.on('console', m => { if (m.type() === 'error') errs.push(m.text().slice(0, 200)) }); p.on('pageerror', e => errs.push('Uncaught ' + e.message.slice(0, 200)));
  await p.goto(labUrl('#' + HASH));
  const json = () => p.evaluate(() => { const b = document.getElementById('selftest'); return b && b.dataset.json || '' }).catch(() => '');
  const until = Date.now() + Number(MINUTES || 20) * 60000; let j = '';
  while (Date.now() < until) { await p.waitForTimeout(3000); j = await json(); if (j && !JSON.parse(j).pending) break }
  errs.slice(0, 15).forEach(e => console.log('CONSOLE ' + e));
  console.log(j && !JSON.parse(j).pending ? 'JSON ' + j : 'TIMEOUT');
  await ctx.close();
})().catch(e => { console.log('FAIL ' + e.message); process.exit(1) });
