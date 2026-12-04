// test12g (Playwright + the installed Edge): node tests/test12g.js -> PASS/FAIL per check. Merge round P6.3: the Stories, Visit and
// Navigation blocks designed anew, the vocabularies' loose ends (call 75 a, b) and the Editor edited in place (call 75 d), by real input
// on the phone and on the Editor's own controls. One section per block (its design's measurable promises), then:
// [timeline] Rail of pictures by default: the dates on the numerals face with lining figures, the strip snapping to the card's inset, a
//            real swipe moves the lit dot to the event at the inset (M1), the PT words.
// [dialogue] on the Bubble and Chip components (no button of its own: the [reuse] ratchet has no Dialogue), the visitor's bubble hugs its
//            words (never the block's width) in the accent (no colour-mix), the speaker named over the first line.
// [map]      Today Map says the place in words (its name, its area, where it stood, PT) and never coordinates; its map (round 80 % · The map: the
//            static map of the place, .tmap-real).
// [related]  the wall's places by their PT names, each with its category's symbol (Marker Config › 2.1) and category word; the strip snaps.
// [info]     Practical Info: the values in one column (every value's left edge the same), a real tap on See more opens it (See less), the
//            block drawn again keeps it open (the trace, M2), the label row Visitar.
// [sources]  Footnotes: a real tap on a note marks it chosen and says what the card took from it; a tap on another moves the mark.
// [contents] the List component's rows, one a section with its icon and read count; a real tap jumps to that section.
// [badge]    the badge's colour from 2.4 › Condition: its Colour control (a real pick) reaches the marker's badge disc on the wall and Status's
//            badge; every step's symbol 4.5:1 or more on its disc in the four looks.
// [status]   Status follows the place's own condition (Places › the POI), keeps no step of its own, and draws none for a card on no place.
// [header]   the Header's line reads 2.1: the category's symbol and words (and the step's), and a real edit of 2.1's words reaches it.
// [lost]     Lost has its own line (Faint and broken): its marker ring's dash and alpha differ from Ruin's.
// [inplace]  the Editor's in-place check passes the tree and fails a copy that draws 2.1's table above its accordion, named; on the
//            Editor, 2.1, 2.4 › Condition, 3.3.7 and 8.1 draw no table; 4.3's block Section row (a real pick) moves it and 4.2 links it.
// [shown]    (an [inplace] check) 3.3.7's Story foldout holds its Shown row: Deep only (its button, a real click) and the scope bar's Quick
//            (a real click) dim the Story's line with its reason and the phone leaves the Story out; one Undo restores it.
// [embed]    3.3.7: Ends with (a real pick) embeds the quiz in the Story's foldout; its question typed there is the phone's.
// MUTATE=1 (or a list of the sections): each section's promise broken in the page or the tool; each turns its section red.
const { chromium, labUrl } = require('./pw');
const { bar } = require('./bar');
const fs = require('fs'), path = require('path'), os = require('os'), { spawnSync } = require('child_process');
const LAB = path.join(__dirname, '..');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const ALL = ['timeline', 'dialogue', 'map', 'related', 'info', 'sources', 'contents', 'badge', 'status', 'header', 'lost', 'inplace', 'embed', 'shown'];
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ALL : process.env.MUTATE.split(',')) : [];
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');

  // ---------- [inplace] the check, in Node, on the tree and on a copy of src/ ----------
  const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'p63-'));
  let tool = fs.readFileSync(path.join(LAB, 'tools', 'inplace_check.js'), 'utf8');
  if (MUT.includes('inplace')) { tool = tool.replace('process.exit(twice.length || slots.length ? 1 : 0);', 'process.exit(0);'); console.log('MUTATION: the in-place check passes every copy') }
  fs.writeFileSync(path.join(tmp, 'inplace_check.js'), tool);
  const check = src => spawnSync('node', [path.join(tmp, 'inplace_check.js')], { env: Object.assign({}, process.env, { ACORN: path.join(LAB, 'node_modules', 'acorn'), INPLACE_SRC: src || path.join(LAB, 'src') }), encoding: 'utf8' });
  const cp = path.join(tmp, 'twice'); fs.cpSync(path.join(LAB, 'src'), cp, { recursive: true });
  fs.appendFileSync(path.join(cp, 'editor', 'world-rows.js'), '\nedPart("cat:sum",function(){var C=D.wall.cats;return fo("cat:sum","x",null,function(){return\'<table class="tbl"><tbody>\'+C.map(function(c){return\'<tr><td>\'+c.key+\'</td></tr>\'}).join("")+\'</tbody></table>\'+C.map(function(c){return fo("cat:"+c.key,c.key,null,"",3)}).join("")},2)});\n');
  const k0 = check(), k1 = check(cp);
  ok('[inplace] the in-place check passes the tree (0 lists drawn twice) and fails a copy whose 2.1 part draws a table above its accordion, the file named',
    k0.status === 0 && /0 lists drawn twice/.test(k0.stdout) && k1.status === 1 && /src\/editor\/world-rows\.js:\d+ draws C twice/.test(k1.stdout), { k0: k0.stdout.trim().slice(-160), k1: k1.stdout.trim().slice(0, 260) });

  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse);
  // the mutations, in the page
  const M = {
    timeline: 'stripFollow=function(){};', dialogue: 'document.head.insertAdjacentHTML("beforeend","<style>.dlg .ts-bubble--msg-visitor{max-width:none;align-self:stretch}</style>");',
    map: 'var _tm=KPREV.today_map;KPREV.today_map=function(b){return _tm(b)+"<div class=fmt>38.7075, -9.1364</div>"};', related: 'var _rp=relatedPlaces;relatedPlaces=function(f){return _rp(f).map(function(p){return Object.assign({},p,{name:T(wordIn(p.name,"en"),wordIn(p.name,"en")),category:""})})};',
    info: 'ph.addEventListener("click",function(){setTimeout(function(){ui.opened={}},0)},true);', sources: 'var _ch=chosenOf;chosenOf=function(id){return/^d\\d+$/.test(id)&&LAB.demoCard.some(function(b){return b.id===id&&b.kind==="sources"})?-1:_ch(id)};',
    contents: 'cardJumpTo=function(){};', badge: 'var _cs2=conditionStep;conditionStep=function(k){var s=_cs2(k);return s&&Object.assign({},s,{colour:"--ts-ink"})};',
    status: 'statusStep=function(){return"lost"};', header: 'heroLineHtml=function(){return esc(L(T("Royal palace, lost in 1755","Palácio real, perdido em 1755")))};',
    shown: 'kTagsRow=function(){return""};kTagDimFo=function(h){return h};',
    lost: 'D.wall.conditions.filter(function(c){return c.key==="lost"})[0].line="dotted";', embed: 'var _kw=kqWordsOf;kqWordsOf=function(id){return/_n\\d+$/.test(id||"")?kindWords({kind:"knowledge_check"}):_kw(id)};'
  };
  for (const k of MUT) if (M[k]) { await R(M[k] + '""'); console.log('MUTATION: ' + k) }
  const base = 'if(G.on)stopTour();gdStop("test");closeOverlays();D.guidance.on=false;D.card.hints.on=false;P.guide.mute=true;P.introSeen=true;P.profile.asked=true;LAB.previewBar=false;D.guide.mascot=false;ui.device="phone_p";ui.kq={};ui.chosen={};ui.opened={};D.wall.theme={};';
  const prof = (style, mode, lang, text) => R(base + `P.profile.theme="${style}";P.profile.mode="${mode}";P.profile.lang="${lang}";P.profile.text="${text || 'l'}";P.profile.motion="reduced";emit("profileChanged","test");""`);
  const demo = async () => { await R('closeOverlays();goScreen("democard",{stop:"full",reset:true});renderAll(false);""'); await W(500) };
  const bid = kind => R(`(LAB.demoCard.filter(function(x){return x.kind===${JSON.stringify(kind)}})[0]||{}).id`);
  const at = async kind => { const id = await bid(kind); await R(`var e=scr.querySelector('[data-ref="b:${id}"]');if(e)scr.scrollTop=Math.max(0,e.getBoundingClientRect().top-scr.getBoundingClientRect().top+scr.scrollTop-90);""`); await W(300); return `[data-ref="b:${id}"]` };
  const openEd = async (tab, folds) => { await R(`ui.tab="${tab}";ui.level=1;ui.op={};${JSON.stringify(folds)}.forEach(function(k){ui.op[k]=true});if("${tab}"==="places")ui.m.poi="painting";renderEditor();""`); await W(400) };
  const tapIn = async sel => { const l = p.locator('#ph ' + sel).first(); if (!(await l.count())) return false; await l.scrollIntoViewIfNeeded(); await l.click(); await W(350); return true };
  await prof('premium', 'light', 'pt');

  // ---------- [timeline] ----------
  await demo(); let s = await at('timeline');
  const tl0 = await J(`(function(){var blk=scr.querySelector('${s}'),st=blk.querySelector(".tlr"),d=blk.querySelector(".tlr__date"),cs=d&&getComputedStyle(d),ss=st&&getComputedStyle(st);return{rail:!!st,dates:[].map.call(blk.querySelectorAll(".tlr__date"),function(x){return x.textContent}),
    words:[].map.call(blk.querySelectorAll(".tlr__words"),function(x){return x.textContent}),font:cs&&cs.fontFamily,num:themeVar("--ts-font-numerals"),fv:cs&&cs.fontVariantNumeric,snap:ss&&ss.scrollSnapType,pad:ss&&ss.scrollPaddingLeft,gutter:themeVar("--ts-card-gutter"),
    align:st&&getComputedStyle(st.children[0]).scrollSnapAlign,at:[].map.call(blk.querySelectorAll(".tlr__ev"),function(x){return x.classList.contains("is-at")})}})()`);
  const sb = await p.locator('#ph ' + s + ' .tlr').first().boundingBox();
  await p.mouse.move(sb.x + sb.width / 2, sb.y + sb.height / 2); await p.mouse.wheel(sb.width * 0.7, 0); await W(900);
  const tl1 = await J(`[].map.call(scr.querySelectorAll('${s} .tlr__ev'),function(x){return x.classList.contains("is-at")})`);
  ok('[timeline] Rail of pictures by default: the dates on the numerals face with lining figures, the PT events\' words, the strip snapping to the card\'s inset',
    tl0.rail && tl0.dates.join('|') === 'c. 1500|1580s|1755' && tl0.words[0] === 'A corte muda-se para o rio' && tl0.font.indexOf(tl0.num.split(',')[0].replace(/["']/g, '').trim()) >= 0 && /lining-nums/.test(tl0.fv) && /x/.test(tl0.snap) && tl0.pad === tl0.gutter && tl0.align === 'start', tl0);
  ok('[timeline] a real swipe along the strip moves the lit dot from the first event to the one at the inset (M1)', tl0.at[0] && !tl0.at[1] && !tl1[0] && tl1.indexOf(true) >= 1, { before: tl0.at, after: tl1 });
  tsec('timeline');

  // ---------- [dialogue] ----------
  s = await at('dialogue');
  const dl = await J(`(function(){var blk=scr.querySelector('${s} .bprev'),br=blk.getBoundingClientRect(),v=blk.querySelector(".ts-bubble--msg-visitor"),them=blk.querySelector(".ts-bubble--msg-person"),vs=v&&getComputedStyle(v),probe=document.createElement("i");probe.style.color="var(--ts-accent)";blk.appendChild(probe);var acc=getComputedStyle(probe).color;probe.remove();
    return{you:v?v.getBoundingClientRect().width/br.width:1,bg:vs&&vs.backgroundColor,acc:acc,who:them&&(them.querySelector(".ts-bubble__who")||{}).textContent,chips:blk.querySelectorAll(".ts-chip").length,own:blk.querySelectorAll("button:not(.ts-chip):not([class*=ts-])").length,line:them&&them.textContent}})()`);
  const rat = JSON.parse(fs.readFileSync(path.join(LAB, 'tools', 'block_ratchet.json'), 'utf8'));
  ok('[dialogue] on the Bubble and Chip components: the speaker named over the first line, the replies as chips, no button of its own, Dialogue off the [reuse] ratchet',
    dl.who === 'O mestre de obras' && /Majestade/.test(dl.line) && dl.chips === 2 && dl.own === 0 && !(rat.reuse || {}).dialogue, dl);
  ok('[dialogue] the visitor\'s bubble hugs its words (under 60 % of the block\'s width) in the accent itself (no colour-mix tint)', dl.you < 0.6 && dl.bg === dl.acc, dl);
  tsec('dialogue');

  // ---------- [map] ----------
  s = await at('today_map');
  const mp = await J(`(function(){var blk=scr.querySelector('${s}');return{text:blk.innerText,place:(blk.querySelector(".tmap__place")||{}).textContent,area:(blk.querySelector(".tmap__area")||{}).textContent,map:!!blk.querySelector(".tmap__map .map,.tmap__map .tmap-real")}})()`);
  ok('[map] the place in words (Praça do Comércio, Baixa, Lisboa, where the palace stood) and never coordinates', mp.place === 'Praça do Comércio' && /Baixa, Lisboa/i.test(mp.area) && /O paço ficava/.test(mp.text) && !/\d+\.\d{3,}/.test(mp.text) && mp.map, mp);
  tsec('map');

  // ---------- [related] ----------
  s = await at('related');
  const rl = await J(`(function(){var blk=scr.querySelector('${s}'),st=blk.querySelector(".rel"),ss=st&&getComputedStyle(st);return{cards:[].map.call(blk.querySelectorAll(".rel__card"),function(c){var p=placeById(c.dataset.rel),k=wallCat(p);return{name:(c.querySelector(".rel__name")||{}).textContent,want:wordIn(p.name,"pt"),cat:(c.querySelector(".rel__cat")||{}).textContent,wantCat:wordIn(k.name,"pt"),sym:(c.querySelector(".rel__sym")||{}).innerHTML||"",wantSym:uiIcon(k.symbol)}}),snap:ss&&ss.scrollSnapType,pad:ss&&ss.scrollPaddingLeft,gutter:themeVar("--ts-card-gutter")}})()`);
  const norm = h => h.replace(/<(path|circle|rect|line|polyline|polygon)([^>]*?)\/>/g, '<$1$2></$1>');
  ok('[related] the wall\'s places by their PT names, each with its category\'s symbol (2.1) and its category\'s PT word; the strip snaps to the inset',
    rl.cards.length >= 2 && rl.cards.every(c => c.name === c.want && c.cat === c.wantCat && c.sym && norm(c.sym) === norm(c.wantSym)) && rl.cards.some(c => c.name === 'A Colina do Castelo') && /x/.test(rl.snap) && rl.pad === rl.gutter, rl);
  tsec('related');

  // ---------- [info] ----------
  s = await at('practical_info');
  const in0 = await J(`(function(){var blk=scr.querySelector('${s}');return{label:(blk.querySelector(".blabel")||{}).textContent,open:(blk.querySelector(".ts-openrow__words")||{}).textContent}})()`);
  await tapIn(s + ' .ts-openrow--expand');
  const in1 = await J(`(function(){var blk=scr.querySelector('${s}');return{xs:[].map.call(blk.querySelectorAll(".info dd"),function(d){return Math.round(d.getBoundingClientRect().left)}),shown:[].filter.call(blk.querySelectorAll(".info dd"),function(d){return d.getBoundingClientRect().height>0}).length,open:(blk.querySelector(".ts-openrow__words")||{}).textContent}})()`);
  await R('renderPhone(false);""'); await W(400);
  const in2 = await J(`(function(){var blk=scr.querySelector('${s}');return{opened:!!blk.querySelector(".bprev.opened"),open:(blk.querySelector(".ts-openrow__words")||{}).textContent,shown:[].filter.call(blk.querySelectorAll(".info dd"),function(d){return d.getBoundingClientRect().height>0}).length}})()`);
  ok('[info] the label row Visitar; a real tap on Ver mais opens every row, the values in one column (one left edge), the Open Row says Ver menos',
    /visitar/i.test(in0.label) && /Ver mais/.test(in0.open) && in1.shown === 3 && new Set(in1.xs).size === 1 && /Ver menos/.test(in1.open), { in0, in1 });
  ok('[info] the trace (M2): the block drawn again stays open, See less still on its Open Row', in2.opened && in2.shown === 3 && /Ver menos/.test(in2.open), in2);
  tsec('info');

  // ---------- [sources] ----------
  s = await at('sources');
  await tapIn(s + ' .srcn__note >> nth=1');
  const so1 = await J(`[].map.call(scr.querySelectorAll('${s} .srcn__note'),function(n){return{c:n.classList.contains("ts-row--chosen"),p:n.getAttribute("aria-pressed"),use:(n.querySelector("small")||{}).textContent||""}})`);
  await tapIn(s + ' .srcn__note >> nth=0');
  const so2 = await J(`[].map.call(scr.querySelectorAll('${s} .srcn__note'),function(n){return{c:n.classList.contains("ts-row--chosen"),use:(n.querySelector("small")||{}).textContent||""}})`);
  const st0 = await J(`(function(){var a=scr.querySelector('${s} .srcn__author');return a?getComputedStyle(a).fontVariantCaps:""})()`);
  ok('[sources] Footnotes: a real tap on note 2 marks it chosen and says what the card took from it; a tap on note 1 moves the mark; the author in small capitals',
    so1.length === 2 && so1[1].c && so1[1].p === 'true' && /Torreão/.test(so1[1].use) && !so1[0].c && so2[0].c && !so2[1].c && /biblioteca/.test(so2[0].use) && st0 === 'small-caps', { so1, so2, st0 });
  tsec('sources');

  // ---------- [contents] ----------
  s = await at('nav_contents');
  const ct0 = await J(`[].map.call(scr.querySelectorAll('${s} .ts-row'),function(r){return{t:(r.querySelector("b")||{}).textContent,icon:!!r.querySelector(".ts-row__tile svg"),meta:(r.querySelector(".ts-row__trail small")||{}).textContent,btn:r.tagName}})`);
  await tapIn(s + ' [data-jumpsec="visit"]'); await W(700);
  const ct1 = await J(`(function(){var el=scr.querySelector('[data-ref="sec:visit"]');return{active:ui.activeSec,top:scr.scrollTop,want:el?el.offsetTop-60:null}})()`);
  ok('[contents] the List component\'s rows: a section a row, its icon and read count; a real tap on Visitar jumps there',
    ct0.length >= 5 && ct0.every(r => r.icon && /de \d+ lidos/.test(r.meta) && r.btn === 'BUTTON') && ct0.some(r => r.t === 'Visitar') && ct1.active === 'visit' && ct1.want != null && Math.abs(ct1.top - ct1.want) < 80, { ct0: ct0.slice(0, 3), ct1 });
  tsec('contents');

  // ---------- [badge] ----------
  const drawnFills = (status) => J(`(function(){var c=document.createElement("canvas");c.width=c.height=160;var x=c.getContext("2d"),fills=[],fl=x.fill;x.fill=function(){fills.push(String(this.fillStyle));return fl.apply(this,arguments)};
    var r=effectResolve({look:"pt_tiledisc"});drawWallPoint(x,80,80,1.5,Object.assign({},placeById("ribeira_palace"),{status:${JSON.stringify(status)}}),r,{a:1});return fills})()`);
  const want = await J('[themeVar("--ts-status-5"),themeVar("--ts-status-3")]');
  const f0 = await drawnFills('lost');
  await openEd('global', ['n:2.4', 'cond:table', 'cond:lost']);
  const col = p.locator('#ed [data-fo="cond:lost"] select[data-sel="@D.wall.conditions.4.colour"]').first(); const hasCol = await col.count();
  if (hasCol) { await col.scrollIntoViewIfNeeded(); await col.selectOption('--ts-status-3'); await W(500) }
  const f1 = await drawnFills('lost'); await demo(); s = await at('status');
  const sb1 = await J(`(function(){var b=scr.querySelector('${s} .cond__badge');return b?{col:b.dataset.colour,bg:getComputedStyle(b).backgroundColor}:null})()`);
  const hex2rgb = h => { const m = /#?([0-9a-f]{6})/i.exec(h); if (!m) return h; const n = parseInt(m[1], 16); return `rgb(${n >> 16}, ${(n >> 8) & 255}, ${n & 255})` };
  const norm2 = c => /^#/.test(String(c).trim()) ? hex2rgb(c) : String(c).replace(/\s+/g, ' ');
  ok('[badge] Lost\'s badge disc on the wall is its 2.4 colour (the deep red); its Colour control (a real pick: Red) reaches the marker\'s disc and Status\'s badge',
    !!hasCol && f0.map(norm2).indexOf(norm2(want[0])) >= 0 && f1.map(norm2).indexOf(norm2(want[1])) >= 0 && f1.map(norm2).indexOf(norm2(want[0])) < 0 && sb1 && sb1.col === '--ts-status-3' && norm2(sb1.bg) === norm2(want[1]), { want, f0, f1, sb1 });
  await R('undo();""'); await W(300);
  const lum = c => { const v = String(norm2(c)).match(/[\d.]+/g).map(Number); return v.slice(0, 3).map(x => { x /= 255; return x <= 0.03928 ? x / 12.92 : Math.pow((x + 0.055) / 1.055, 2.4) }).reduce((a, x, i) => a + x * [0.2126, 0.7152, 0.0722][i], 0) };
  const cr = (a, c) => { const x = lum(a), y = lum(c); return (Math.max(x, y) + 0.05) / (Math.min(x, y) + 0.05) };
  const looks = [];
  for (const [st, md] of [['premium', 'light'], ['premium', 'dark'], ['playful', 'light'], ['playful', 'dark']]) {
    await prof(st, md, 'pt');
    looks.push(...await J(`(function(){var host=document.createElement("div");host.className=themeClasses();host.style.cssText="position:fixed;left:0;top:0";host.innerHTML=D.wall.conditions.map(function(c){return conditionHtml(c.key,"marker","")}).join("");ph.appendChild(host);
      var out=[].map.call(host.querySelectorAll(".cond__badge"),function(b){var cs=getComputedStyle(b);return{look:"${st} ${md}",step:b.closest(".cond").dataset.cond,bg:cs.backgroundColor,fg:cs.color}});host.remove();return out})()`));
  }
  ok('[badge] every step\'s symbol 4.5:1 or more on its coloured disc in the four looks (Unity\'s status roles and the deep red)', looks.length === 20 && looks.every(l => cr(l.fg, l.bg) >= 4.5) && new Set(looks.filter(l => l.look === 'premium light').map(l => l.bg)).size === 5,
    looks.map(l => l.look + ' ' + l.step + ' ' + cr(l.fg, l.bg).toFixed(1)));
  tsec('badge');

  // ---------- [status] ----------
  await prof('premium', 'light', 'pt'); await demo(); s = await at('status');
  const word = () => J(`(scr.querySelector('${s} .cond__word')||{}).textContent||""`);
  const st1 = await word(), kw = await J('Object.keys(KWORDS.status)');
  await R('placeById("ribeira_palace").status="damaged";renderPhone(false);""'); await W(300); const st2 = await word();
  await R('placeById("ribeira_palace").status="lost";pointOpen("torreao");goScreen("democard",{stop:"full",reset:true});renderAll(false);""'); await W(400);
  const st3 = await J(`(function(){var b=LAB.demoCard.filter(function(x){return x.kind==="status"})[0];return KPREV.status(b)})()`);
  await R('pointOpen("painting");renderAll(false);""'); await W(300);
  ok('[status] Status reads the place\'s own condition (Lost, then Damaged once the place says so), keeps no step of its own, and draws none for a card on no place',
    st1 === 'Perdido' && st2 === 'Danificado' && kw.indexOf('step') < 0 && st3 === '', { st1, st2, kw, st3 });
  tsec('status');

  // ---------- [header] ----------
  const hero = () => J(`(function(){var l=scr.querySelector(".hero .hero__line");return l?{cat:(l.querySelector(".hero__cat")||{}).dataset,svg:(l.querySelector(".hero__cat")||{}).innerHTML||"",words:(l.querySelector(".hero__catw")||{}).textContent}:null})()`);
  await R('closeOverlays();goScreen("main",{stop:"full"});renderAll(false);""'); await W(600);
  const h1 = await hero(), crown = await J('uiIcon("crown")');
  await openEd('global', ['n:2.1', 'cat:table', 'cat:category_1']);
  const box = p.locator('#ed [data-path="D.wall.cats.0.name.pt"]').first(); const hasBox = await box.count();
  if (hasBox) { await box.scrollIntoViewIfNeeded(); await box.fill('Paço real'); await box.press('Tab'); await W(400) }
  await R('goScreen("main",{stop:"full"});renderPhone(false);""'); await W(400); const h2 = await hero();
  await R('undo();""'); await W(200);
  ok('[header] the Header\'s line reads 2.1: the crown (the category\'s symbol) and Governo real · Perdido; a real edit of 2.1\'s PT words reaches it',
    !!h1 && !!h1.svg && norm(crown).indexOf(norm(h1.svg).slice(0, 40)) >= 0 && h1.words === 'Governo real · Perdido' && !!hasBox && !!h2 && h2.words === 'Paço real · Perdido', { h1: h1 && h1.words, h2: h2 && h2.words, hasBox });
  tsec('header');

  // ---------- [lost] ----------
  const ring = st2 => J(`(function(){var c=document.createElement("canvas");c.width=c.height=160;var x=c.getContext("2d"),dash=[],alpha=[],sd=x.setLineDash,stk=x.stroke;x.setLineDash=function(d){if(d&&d.length)dash.push(d.join(","));return sd.call(this,d)};x.stroke=function(){if(this.getLineDash().length)alpha.push(this.globalAlpha);return stk.apply(this,arguments)};
    drawWallPoint(x,80,80,1.5,Object.assign({},placeById("ribeira_palace"),{status:${JSON.stringify(st2)}}),effectResolve({look:"pt_medallion"}),{a:1});return{dash:dash[0]||"",alpha:Math.min.apply(null,alpha.concat([1]))}})()`);
  const rl1 = await ring('lost'), rr1 = await ring('ruin'), lk1 = await J('[conditionStep("lost").line.key,conditionStep("ruin").line.key,conditionStep("lost").level]');
  ok('[lost] Lost has its own line, Faint and broken (the fifth outline level): its ring\'s dash differs from Ruin\'s dotted one and it is drawn faint',
    lk1[0] === 'broken' && lk1[1] === 'dotted' && lk1[2] === 5 && rl1.dash && rl1.dash !== rr1.dash && rl1.alpha < 1 && rr1.alpha === 1, { lk1, rl1, rr1 });
  tsec('lost');

  // ---------- [inplace] the Editor ----------
  const tables = async (tab, folds, fo) => { await openEd(tab, folds); return J(`(function(){var f=ed.querySelector('[data-fo="${fo}"]');return f?f.querySelectorAll("table").length:-1})()`) };
  const tb = { cats: await tables('global', ['n:2.1', 'cat:table'], 'cat:table'), cond: await tables('global', ['n:2.4', 'cond:table'], 'cond:table'), card: await tables('places', ['n:3.3', 'poi:painting', 'n:3.3.7', 'mcard', 'cb:b_story', 'pg:story'], 'mcard'), langs: await tables('words', ['w1'], 'w1') };
  ok('[inplace] the Editor draws 2.1, 2.4 › Condition, 3.3.7\'s blocks (and the Story\'s page) and 8.1 as accordions, no summary table', tb.cats === 0 && tb.cond === 0 && tb.card === 0 && tb.langs === 0, tb);
  await openEd('card', ['n:4.3', 's3', 's3b', 'bs:stories', 'bd:timeline']);
  const ss = p.locator('#ed [data-fo="bd:timeline"] select[data-sel="blocksec.timeline"]').first(); const hasSec = await ss.count();
  if (hasSec) { await ss.scrollIntoViewIfNeeded(); await ss.selectOption('visit'); await W(400) }
  const moved = await J('secOfKind("timeline")');
  await openEd('card', ['n:4.2', 's2', 'sec:visit']); const links = await J(`[].map.call(ed.querySelectorAll('[data-fo="sec:visit"] [data-gonode]'),function(b){return b.dataset.gonode})`);
  await R('undo();""'); await W(200); const back = await J('secOfKind("timeline")');
  ok('[inplace] 4.3\'s Timeline: its Section row (a real pick: Visit) moves it; 4.2\'s Visit lists it as a link to its foldout; one Undo puts it back',
    !!hasSec && moved === 'visit' && links.indexOf('4.3|bd:timeline') >= 0 && back === 'stories', { hasSec, moved, links, back });
  tsec('inplace');

  // ---------- [embed] ----------
  await prof('premium', 'light', 'en'); await R('ui.sel.cblock="b_story";""');
  await openEd('places', ['n:3.3', 'poi:painting', 'n:3.3.7', 'mcard', 'cb:b_story']);
  const ew = p.locator('#ed [data-fo="cb:b_story"] select[data-sel="cb.pattern"]').first(); const hasEw = await ew.count();
  if (hasEw) { await ew.scrollIntoViewIfNeeded(); await ew.selectOption('pt9'); await W(500) }
  await R('ui.op["cbn:b_story:0"]=true;renderEditor();""'); await W(300);
  const qb = p.locator('#ed [data-fo="cbn:b_story:0"] [data-path$=".nest.0.q.en"]').first(); const hasQ = await qb.count();
  if (hasQ) { await qb.scrollIntoViewIfNeeded(); await qb.fill('Who lived in the palace?'); await qb.press('Tab'); await W(400) }
  await R('goScreen("main",{stop:"full"});renderPhone(false);""'); await W(400);
  const eq = await J(`(function(){var e=scr.querySelector('[data-ref="b:b_story"] [data-nest] .kq__q');return e?e.textContent:""})()`);
  await R('undo();undo();""'); await W(200);
  ok('[embed] 3.3.7: Ends with (a real pick: Story close: a quiz) embeds the quiz; its question typed in the Story\'s own foldout is the one the phone\'s embedded quiz asks',
    !!hasEw && !!hasQ && eq === 'Who lived in the palace?', { hasEw, hasQ, eq });
  tsec('embed');

  // ---------- [shown] the Story's Shown row in its own foldout (3.3.7), by real clicks ----------
  await R('ui.sel.cblock="b_story";""'); await openEd('places', ['n:3.3', 'poi:painting', 'n:3.3.7', 'mcard', 'cb:b_story']);
  const deep = p.locator('#ed [data-fo="cb:b_story"] [data-tag="b:b_story|len|deep"]').first(); const hasDeep = await deep.count();
  if (hasDeep) { await deep.scrollIntoViewIfNeeded(); await deep.click(); await W(400) }
  await bar(p, 'length', 'quick', 500); await R('goScreen("main",{stop:"full"});renderPhone(false);""'); await W(400);
  const sh1 = await J(`(function(){var f=ed.querySelector('[data-fo="cb:b_story"]');return{dim:!!f&&f.classList.contains("tagdim"),why:f?((f.querySelector(":scope > summary .tagwhy")||{}).textContent||""):"",tags:JSON.stringify((D.poi.card.filter(function(b){return b.id==="b_story"})[0]||{}).tags||{}),onPhone:(function(e){return!!e&&!e.classList.contains("tagout")&&e.getBoundingClientRect().height>0})(scr.querySelector('[data-ref="b:b_story"]'))}})()`);
  await R('undo();""'); await W(300); await R('goScreen("main",{stop:"full"});renderPhone(false);""'); await W(300);
  const sh2 = await J(`(function(){var f=ed.querySelector('[data-fo="cb:b_story"]');return{dim:!!f&&f.classList.contains("tagdim"),onPhone:(function(e){return!!e&&!e.classList.contains("tagout")&&e.getBoundingClientRect().height>0})(scr.querySelector('[data-ref="b:b_story"]'))}})()`);
  await bar(p, 'length', 'classic', 300);
  ok('[inplace] 3.3.7\'s Story foldout holds its Shown row: Deep only (a real click) and the bar\'s Quick dim its line with the reason and leave it off the phone; one Undo restores it',
    !!hasDeep && sh1.dim && !!sh1.why && !sh1.onPhone && !sh2.dim && sh2.onPhone, { hasDeep, sh1, sh2 });
  tsec('shown');

  ok('no page error', errs.length === 0, errs.slice(0, 5));
  await b.close(); fs.rmSync(tmp, { recursive: true, force: true });
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})().catch(e => { console.log('FAIL crash ' + e.message); process.exit(1) });
