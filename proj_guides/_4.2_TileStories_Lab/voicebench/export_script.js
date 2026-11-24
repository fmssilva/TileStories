// Exports every line the guide can say to script.json: the Lab's line registry (services/voice-coverage.js's voiceLines: each module that
// says a line adds it, with where it is said and its owner), for the demo points (the Ribeira wall's four points with a card), both
// languages, every audience: the tours with their after-words, Tell me more and the recaps; the first introduction; the nudges; the
// games and every count they can say; the spoken tips and invitations; the tour's end; asking during a game. Live lines (the answers,
// a year's distance, the points in view) are left out: they can never be recorded. A line of a kind with its own voice recipe (the
// Secret line: services/voice.js VOICE_RECIPES) carries its recipe and its settings for its language, which render.py applies.
// node export_script.js   (uses the local Lab build, over the Lab's local server ../lab_src/tools/serve.py; Playwright + the installed Edge,
// from ../lab_src/tests/pw.js)
const { chromium, labUrl } = require('../lab_src/tests/pw');
const fs = require('fs'), path = require('path');
const lab = labUrl('#probe');
(async () => {
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage();
  await p.goto(lab); await p.waitForFunction(() => window.LAB, null, { timeout: 150000 });
  const lines = await p.evaluate(() => LAB.run(`(function(){ui.view="main";renderPhone(false);return voiceLines().filter(function(x){return x.how!=="live"}).map(function(x,i){var o={key:"l"+i,lang:x.lang,text:x.text,where:x.where,owner:x.owner};if(x.recipe){o.recipe=x.recipe;o.settings=VOICE_RECIPES[x.recipe][x.lang]||{}}return o})})()`));
  const old = fs.existsSync(path.join(__dirname, 'script.json')) ? JSON.parse(fs.readFileSync(path.join(__dirname, 'script.json'), 'utf8')) : [];
  fs.writeFileSync(path.join(__dirname, 'script.json'), JSON.stringify(lines, null, 1));
  console.log('lines', lines.length, '(before', old.length + ')', 'characters', lines.reduce((a, l) => a + l.text.length, 0));
  await b.close();
})();
