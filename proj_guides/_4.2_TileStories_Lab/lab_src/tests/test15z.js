// test15z (Playwright + the installed Edge, about 4 min): node tests/test15z.js -> PASS/FAIL per check. Round V7b, the design system's
// variants and chain (components/registry.js COMP_ROLES, COMP_STATES, compVariants, compConfigured, compOptChoices; the specimens kit, kit_b,
// kit_c; editor/app-tab.js appKindsRows, appConfiguredRows, + New…, + New style, appStyleOwnRows).
// [variants:<id>] one per family with variants: on its specimen, in Glass light, Balloons light and Glass dark, every kind x state x context
//            drawn (its cell holds the component, its state's class or attribute), a disabled one quieter (opacity under 1) and every
//            word and icon of the others on what is drawn (dsInkParts / dsInkMeasure, the worst pixel: words 4.5:1, icons and large words 3:1).
// [chain]    1.2.7 Dialog's Main button lists exactly the configured buttons (every kind, then the named copies) and + New…; + New…
//            makes a named copy of the one picked, picks it and opens it in 1.2.4; one Undo puts both back.
// [newstyle] + New style (a copy of Balloons): the catalogue entry (its key, name, base, the palette under its own names, the roles
//            pointing to them), read only with its own values until a Theme picks it; picked by Playful, the phone carries its class
//            and its base's, the pane is editable; one Undo removes the pick, another the style.
// [specimen] every component option row's demo opens the component's own specimen (a, b or c) with the part on it.
// MUTATE=variants (Warning's ink = its ground), MUTATE=chain (a stray item in the picks), MUTATE=newstyle (the palette not renamed),
// MUTATE=specimen (every demo on specimen a): the named check goes red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 2400) : '')); };
  const MUT = process.env.MUTATE || '';
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  const T0 = Date.now();
  try {
    const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
    await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
    await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15z")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;D.guidance.on=false;D.card.hints.on=false;P.profile.motion="reduced";P.profile.text="m";P.profile.lang="en";ui.device="phone_p";emit("profileChanged","t15z");""');
    if (MUT === 'variants') { await R('(function(){var st=document.createElement("style");st.textContent=".ts-app{--ts-on-warning:var(--ts-warning)!important}";document.head.appendChild(st)})();""'); console.log('MUTATION: variants'); }
    if (MUT === 'chain') { await R('var _co=compOptChoices;compOptChoices=function(id,op){var r=_co(id,op);return/^configured:/.test(op.source||"")?r.concat([["stray","Stray",""]]):r};""'); console.log('MUTATION: chain'); }
    if (MUT === 'newstyle') { await R('var _sc=appStyleCopy;appStyleCopy=function(f,n){var o=_sc(f,n);o.palette=themeStyle(f).palette.slice();return o};""'); console.log('MUTATION: newstyle'); }
    if (MUT === 'specimen') { await R('compSpecView=function(){return"kit"};""'); console.log('MUTATION: specimen'); }

    // ----- [variants]: per look, per specimen, scrolled chunk by chunk
    const looks = [['premium', 'light'], ['playful', 'light'], ['premium', 'dark']];
    const fam = {};   // id -> {cells, drawn, stateBad, dimBad, ink fails}
    for (const [th, md] of looks) {
      await R(`P.profile.theme="${th}";P.profile.mode="${md}";emit("profileChanged","t15z");""`);
      for (const v of ['kit', 'kit_b']) {
        await R(`goScreen("${v}",{stop:"full",reset:true});renderAll(false);scr.scrollTop=0;""`); await W(700);
        const cells = await J(`[].map.call(ph.querySelectorAll("[data-var]"),function(c){var q=c.dataset.var.split("|"),id=q[0],sp=COMPONENTS[id],root=c.querySelector("."+sp.cls)||c.querySelector("[class*='"+sp.cls+"']"),st=q[2],
          na=!!c.querySelector(".ts-kit__na")||q[2]==="*",cls=root?String(root.className):"",dis=st==="disabled";
          var stOk=na||st==="normal"||st==="empty"||st==="selected"||st==="badge"&&!!c.querySelector(".ts-badge--dot")||cls.indexOf("--"+st)>=0||cls.indexOf("--open")>=0&&st==="selected"||!!c.querySelector("."+sp.cls+"--"+st+",[aria-busy],[disabled],.ts-navbar__item--"+st+",.ts-row--"+st+",.ts-state--"+st)||st==="error"&&!!c.querySelector(".ts-field__msg,.ts-state--error");
          var op=1;for(var e=root;e&&e!==c.parentNode;e=e.parentElement)op*=+getComputedStyle(e).opacity;var el=c.querySelector("[disabled],.ts-navbar__item--disabled,.ts-row--disabled,.ts-field--disabled,.ts-slider--disabled");if(el)op=Math.min(op,+getComputedStyle(el).opacity);
          return{v:c.dataset.var,id:id,na:na,drawn:na||!!root,stOk:stOk,dis:dis,op:op}})`);
        cells.forEach(c => { const f = fam[c.id] = fam[c.id] || { cells: 0, notDrawn: [], stateBad: [], dimBad: [], ink: [], parts: 0 }; f.cells++;
          if (!c.drawn) f.notDrawn.push(th + ' ' + md + ' ' + c.v); if (!c.stOk) f.stateBad.push(c.v); if (c.dis && !c.na && !(c.op < 1)) f.dimBad.push(th + ' ' + md + ' ' + c.v); });
        const sh = await J('[scr.scrollHeight,scr.clientHeight]');
        for (let top = 0; top < sh[0]; top += sh[1] - 60) {
          await R(`scr.scrollTop=${top};""`); await W(150);
          await R(`(function(){var pr=ph.getBoundingClientRect();window._parts=dsInkParts().filter(function(x){var e=document.elementFromPoint(pr.left+x.box.x+x.box.w/2,pr.top+x.box.y+x.box.h/2),c=e&&e.closest("[data-var]");
            var sr=scr.getBoundingClientRect();if(pr.top+x.box.y<sr.top+40||pr.top+x.box.y+x.box.h>sr.bottom-8)return false;if(!c||/\\|disabled\\|/.test(c.dataset.var))return false;x.what=c.dataset.var+" "+x.what;return!(e.closest(".ts-kit__state>small,.ts-kit__vkind,.ts-kit__vnone"))})})();dsInkHide(true);""`); await W(60);
          const png = await p.locator('#ph').screenshot();
          await R('dsInkHide(false);""');
          await p.evaluate(x => { window.__shot = x }, png.toString('base64'));
          const r = await J('dsInkMeasure(window.__shot,window._parts)');
          const seen = await J('window._parts.map(function(x){return x.what.split(" ")[0].split("|")[0]})');
          seen.forEach(id => { if (fam[id]) fam[id].parts++ });
          r.fails.forEach(x => { const id = x.what.split('|')[0]; if (fam[id]) fam[id].ink.push([th + ' ' + md, x.what, x.ratio, x.need]) });
        }
      }
    }
    for (const id of Object.keys(fam).sort()) { const f = fam[id];
      ok(`[variants:${id}] ${f.cells} cells in 3 looks drawn, each state shown, disabled quieter, ${f.parts} parts on what is drawn at their contrast`,
        f.cells > 0 && !f.notDrawn.length && !f.stateBad.length && !f.dimBad.length && !f.ink.length && (f.parts > 0 || id === 'switch'),
        { notDrawn: f.notDrawn.slice(0, 5), stateBad: f.stateBad.slice(0, 5), dimBad: f.dimBad.slice(0, 5), ink: f.ink.slice(0, 8) }); }
    ok('[variants] the families with variants all on a specimen (button, iconButton, chip, segmented, switch, slider, field, list, message, badge, dialog, sheet, navBar)',
      ['button', 'iconButton', 'chip', 'segmented', 'switch', 'slider', 'field', 'list', 'message', 'badge', 'dialog', 'sheet', 'navBar'].every(id => fam[id] && fam[id].cells > 0), Object.keys(fam));

    // ----- [chain]: the Dialog's Main button pick in 1.2.7
    await R('P.profile.theme="premium";P.profile.mode="light";emit("profileChanged","t15z");ui.tab="app";ui.level=1;ui.stylesPane="style";ui.stylesTab="";ui.op={"n:1.2":true,"n:1.2.7":true,"ap:panels":true,"ap:c:dialog":true};renderAll(false);""'); await W(500);
    const SEL = '#ed select[data-sel="@D.app.components.dialog.main"]';
    const opts = await p.$$eval(SEL + ' option', os => os.map(o => [o.value, o.textContent]));
    const want = await J('compConfigured("button").map(function(c){return[c.key,c.name]}).concat([["__new","+ New…"]])');
    ok('[chain] Main button lists exactly the configured buttons and + New… (' + opts.length + ')', JSON.stringify(opts) === JSON.stringify(want), { opts, want });
    const before = await J('{n:(D.app.components.button.configured||[]).length,pick:pv("D.app.components.dialog.main")}');
    await p.selectOption(SEL, '__new'); await W(600);
    const after = await J('{n:(D.app.components.button.configured||[]).length,pick:pv("D.app.components.dialog.main"),last:(D.app.components.button.configured||[]).slice(-1)[0],open:!!ed.querySelector("details[open][data-fo^=\\"ap:cfg:button:\\"]"),drawn:compPickProps("dialog","main")}');
    ok('[chain] + New… makes a named copy of the one picked, picks it and opens it in 1.2.4', after.n === before.n + 1 && after.last && after.pick === after.last.key && after.last.name === 'Primary copy' && after.last.kind === 'main' && after.open, { before, after });
    await p.click('#undo'); await W(400);
    const undone = await J('{n:(D.app.components.button.configured||[]).length,pick:pv("D.app.components.dialog.main")}');
    ok('[chain] one Undo puts the copy and the pick back', undone.n === before.n && undone.pick === before.pick, { before, undone });

    // ----- [newstyle]
    await R('ui.op={"n:1.2":true,"n:1.2.1":true};renderAll(false);""'); await W(300);
    await p.click('#ed [data-edtab="style:new"]'); await W(300);
    await p.fill('#kpop [data-ns="name"]', 'Tiles'); await p.selectOption('#kpop [data-ns="from"]', 'balloons');
    await p.click('#kpop [data-kpop="create"]'); await W(600);
    const ns = await J(`(function(){var s=themeStyle("tiles");if(!s)return null;var txt=JSON.stringify(s.modes);return{base:s.base,name:s.name,pal:s.palette.length,palOwn:s.palette.every(function(x){return x.name.indexOf("--ts-pal-tiles-")===0}),
      rolesOwn:txt.indexOf("--ts-pal-balloons-")<0&&txt.indexOf("--ts-pal-tiles-")>=0,tab:ui.stylesTab,ro:!!ed.querySelector(".edpane--ro [data-style-own=\\"tiles\\"]"),ctrls:ed.querySelectorAll(".edpane--ro [data-set],.edpane--ro [data-sel]").length}})()`);
    ok('[newstyle] + New style (Tiles, a copy of Balloons): its entry, its base, its palette under its own names, its roles pointing to them, read only with its own values',
      ns && ns.base === 'balloons' && ns.name === 'Tiles' && ns.pal > 0 && ns.palOwn && ns.rolesOwn && ns.tab === 'tiles' && ns.ro && ns.ctrls === 0, ns);
    await R('ui.op={"n:1.1":true,"ap:prof":true,"ap:themes":true};renderAll(false);""'); await W(300);
    await p.selectOption('#ed select[data-sel="@D.app.themes.playful"]', 'tiles'); await W(500);
    await R('P.profile.theme="playful";emit("profileChanged","t15z");ui.op={"n:1.2":true,"n:1.2.1":true};renderAll(false);""'); await W(500);
    const picked = await J('{cls:ph.className,ro:!!ed.querySelector(".edpane--ro"),style:profileNow().style,key:profileNow().styleKey}');
    ok('[newstyle] picked by Playful: the phone carries its class and its base\'s, the pane is editable', /ts-style-tiles/.test(picked.cls) && /ts-style-balloons/.test(picked.cls) && !picked.ro && picked.style === 'balloons' && picked.key === 'tiles', picked);
    await p.click('#undo'); await W(300); await p.click('#undo'); await W(400);
    const gone = await J('{style:!!themeStyle("tiles"),pick:D.app.themes.playful}');
    ok('[newstyle] one Undo takes the pick back, another the style', !gone.style && gone.pick === 'balloons', gone);
    await R('P.profile.theme="premium";emit("profileChanged","t15z");renderAll(false);""');

    // ----- [specimen]: every component option row's demo opens its own specimen with the part
    const dem = await J(`(function(){var out=[];COMP_ORDER.forEach(function(id){var op=(COMPONENTS[id].options||[])[0];if(!op)return;var sp=rowDemoOf("D.app.components."+id+"."+op.key);var v=sp&&(typeof sp.view==="function"?sp.view():sp.view);
      out.push({id:id,view:v,want:KIT_VIEW[compSpec(id)]})});return out})()`);
    const bad = dem.filter(d => d.view !== d.want);
    await R('showRowDemo("D.app.components.dialog.main");""'); await W(700);
    const shown = await J('{view:ui.view,part:!!scr.querySelector(".ts-kit__comp[data-comp=\\"dialog\\"]")}');
    ok('[specimen] every component row\'s demo opens its specimen (' + dem.length + ' components), the Dialog\'s on b with its part', bad.length === 0 && dem.length > 15 && shown.view === 'kit_b' && shown.part, { bad, shown });
  } catch (e) { fails++; console.log('FAIL exception ' + (e && e.stack || e)) }
  console.log('TIME ' + Math.round((Date.now() - T0) / 1000) + ' s');
  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  await b.close(); process.exit(fails ? 1 : 0);
})();
