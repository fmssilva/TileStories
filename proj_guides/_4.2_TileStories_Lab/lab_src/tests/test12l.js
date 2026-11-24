// test12l (Playwright + the installed Edge): node tests/test12l.js -> PASS/FAIL per check. Azu's placement gestures (P8.1,
// _3.9_Azu_Alive_Study.md §4 "The placement gestures fix the corner cases"; mascot/placement.js, the placers gdSolve and besideWords,
// mascot/peek.js, mascot/azu3d.js's stance, 7.1 › Gestures), measured by this file's own arithmetic on the pixels that show.
// [edge]   the wall's Tap here. at the Ribeira Palace's own pan: none of the four places beside the target leaves the bubble a side (each
//          one's best bubble sits above or below the head), so the edge lean wins: Azu partly past the phone's right edge, its head in
//          view, 35-70 % of its figure in the phone (the canvas's opaque pixels against the phone), its bubble inward and on a free side
//          (over no marker, ring or name), its tail on the head (4 px); side on (the stance's root turned, measured on the model). Under
//          Reduce Motion: the same place, no travel (no arc: one translate jump inside a fade), the pose set at once.
// [sit]    on a told block's top edge (the tour, step 2): the figure's part that shows (its opaque pixels inside the sit box) covers no
//          word and no picture of the card; the peek on Quick facts (its old place covered the guide block's words): no free point, so
//          no peek; a block whose edge is crowded gets none.
// [hop]    the tour's change of side over the told block: the arc's lowest point over the block (its keyframes, the figure's bottom
//          against the block's top where the figure is out of its two columns) clears the block's top; Calm (the motion level) lower,
//          still clear; Reduce Motion a fade with no arc.
// [editor] 7.1 › Gestures: the three placement records (Lean on the edge, Sit on a block's edge, Hop over a block), each with its ▶
//          and its Unity key; Lean on the edge's ▶ (a real click) takes Azu to its case (the wall's Tap here.: at the edge); the sit's
//          passive mark on a block whose edge has words.
// MUTATE=1 (or a list): the edge never chosen, the sit spot ignoring the words, the hop ignoring the block, the ▶ and the marks cut off.
const { chromium, labUrl, tipPlaced, tourLanded } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const ALL = ['edge', 'sit', 'hop', 'editor'];
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ALL : process.env.MUTATE.split(',')) : [];
  const T0 = Date.now(), tsec = s => console.log('TIME ' + s + ' ' + Math.round((Date.now() - T0) / 1000) + ' s');
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(800);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('JSON.stringify(' + src + ')').then(JSON.parse);
  const until = async (cond, ms) => { const t = Date.now(); while (Date.now() - t < ms) { if (await R(cond)) return true; await W(100) } return false };
  const base = (o) => `ui.device="phone_p";DEVICES.phone_p.h=844;if(G.on)stopTour();gdStop("test");azSitEnd(false);D.guidance.on=false;D.card.hints.on=false;LAB.previewBar=false;LAB.rowDemo=false;P.profile.lang="en";P.guide.mute=true;P.introSeen=true;P.profile.motion="${o && o.reduce ? 'reduced' : 'phone'}";LAB.phone=LAB.phone||{};LAB.phone.reduce=false;D.app.theme.motion=scopeFull("D.app.theme.motion","${o && o.calm ? 'calm' : 'follow'}");P.profile.audience="expert";D.guide.mascot=true;D.guide.gbtn="both";D.guide.panel="dock";D.guide.azuModel=scopeFull("D.guide.azuModel","explorer");emit("profileChanged","motion");gestureReset();`;
  /* the figure as drawn: the opaque pixels of the live canvas (else the still) in client px, object-fit: contain */
  const FIG = 'var fig=function(host){var c=host.querySelector("canvas.az3d"),i=c&&c.getClientRects().length?c:host.querySelector(".azstill"),r=i.getBoundingClientRect(),k=document.createElement("canvas");k.width=i.naturalWidth||i.width;k.height=i.naturalHeight||i.height;var x=k.getContext("2d");x.drawImage(i,0,0);var d=x.getImageData(0,0,k.width,k.height).data,L=1e9,T=1e9,Rr=-1,B=-1;for(var y=0;y<k.height;y++)for(var q=0;q<k.width;q++)if(d[(y*k.width+q)*4+3]>40){L=Math.min(L,q);Rr=Math.max(Rr,q);T=Math.min(T,y);B=Math.max(B,y)}var s=Math.min(r.width/k.width,r.height/k.height),ox=r.left+(r.width-k.width*s)/2,oy=r.top+(r.height-k.height*s)/2;return{l:ox+L*s,r:ox+(Rr+1)*s,t:oy+T*s,b:oy+(B+1)*s}},ov=function(a,b){var x=Math.min(a.r,b.r)-Math.max(a.l,b.l),y=Math.min(a.b,b.b)-Math.max(a.t,b.t);return x>0&&y>0?x*y:0};';
  await R(base() + 'goScreen("main");sheetTo("half");renderPhone(false);startTour();pauseTour();""');
  ok('[setup] the explorer drawn live', await until('Azu3D.state().ready&&!!Azu3D.canvas()', 60000));
  await R('stopTour();""');

  // ---------- [edge] ----------
  if (MUT.includes('edge')) await R('AZ_EDGE_COST=1e6;""');
  const tip = async (o) => {
    await R(base(o) + 'D.guidance.on=true;D.guidance.items.gbhint.on=false;gdGroupById("inview").on=false;D.guidance.pace=scopeFull("D.guidance.pace",5);G.gd.demo=false;gdChip(null);setOverlay("ask",false);setOverlay("menu",false);setWall("ribeira");ui.view="main";ui.stop="closed";renderPhone(false);G.gd.manual=true;gdStop("test");gdResetVisitor();G.gd.movedAt=null;G.gd.onWall=false;gdAdvance(250);var t0=gdNow();while(gdNow()-t0<40000){gdAdvance(250);if(G.gd.cur&&G.gd.cur.item.id==="tapmarker")break}""');
    await tipPlaced(p, 8000, 'tapmarker'); await W(o && o.reduce ? 150 : 900);
    return J('(function(){' + FIG + 'var az=ph.querySelector(".azfab"),bub=ph.querySelector(".gdbub"),P=ph.getBoundingClientRect(),q=P.height/ph.offsetHeight;if(!az||!bub)return null;var F=fig(az),Fs={l:Math.max(F.l,P.left),r:Math.min(F.r,P.right),t:F.t,b:F.b},w=Fs.r-Fs.l,h=Fs.b-Fs.t,H={l:Fs.l+w*.2,r:Fs.r-w*.2,t:Fs.t,b:Fs.t+h*.4},' +
      'B=bub.getBoundingClientRect(),tl=bub.querySelector(".gdtail").getBoundingClientRect(),k=bub.dataset.tail,m=gdMarker(),mx=P.left+m.x*q,my=P.top+m.y*q,ring={l:mx-GD_RING*q,r:mx+GD_RING*q,t:my-GD_RING*q,b:my+GD_RING*q},' +
      'words=[].filter.call(ph.querySelectorAll("#wall .mk b,#wall .mk span,.campins .cpin b,.campins .cpin i"),gdSeen).map(function(e){return e.getBoundingClientRect()}),sv=gdSolve(G.gd.cur,bub.offsetWidth,bub.offsetHeight),' +
      'four=["right","left","above","below"].map(function(sd){var c=sv.all.filter(function(x){return x.side===sd}).sort(function(a,b){return a.s-b.s})[0];return c?c.tail:"none"}),an=az.getAnimations().map(function(a){return a.effect.getKeyframes().map(function(f){return f.translate||""}).filter(function(v,i,s){return v&&s.indexOf(v)===i}).length});' +
      'return{side:G.gd.az&&G.gd.az.side,place:az.dataset.azPlace||"",share:(Math.min(F.r,P.right)-Math.max(F.l,P.left))/(F.r-F.l),headIn:H.l>=P.left-0.5&&H.r<=P.right+0.5&&H.t>=P.top,tail:k,inward:k==="right"&&B.right<=Fs.l+1,gap:Math.round(Math.abs(tl.right-H.l)*10)/10,along:(tl.top+tl.bottom)/2>=H.t-1&&(tl.top+tl.bottom)/2<=H.b+1,' +
      'free:ov(B,ring)===0&&words.every(function(x){return ov(B,x)===0}),four:four,yaw:Azu3D.stance().yaw,yawTo:Azu3D.stance().to&&Azu3D.stance().to.yaw,anims:an,hop:!!G.azHop}})()');
  };
  const e1 = await tip();
  ok('[edge] the wall\'s Tap here. at its own pan: none of the four places beside the marker leaves the bubble a side (their best bubbles above or below the head), so the edge lean is chosen: Azu at the right edge (data-az-place edge-right)',
    !!e1 && e1.four.every(t => t === 'down' || t === 'up' || t === 'none') && e1.side === 'edge-right' && e1.place === 'edge-right', e1);
  ok('[edge] ...partly past the edge: 35-70 % of its figure in the phone (its opaque pixels), its head in view, side on (the root turned, measured on the model)',
    !!e1 && e1.share >= 0.35 && e1.share <= 0.7 && e1.headIn && Math.abs(e1.yaw) > 20, e1 && { share: e1.share, headIn: e1.headIn, yaw: e1.yaw });
  ok('[edge] ...its bubble inward (left of the head), on a free side (over no marker, ring or name), its tail on the head (4 px)',
    !!e1 && e1.inward && e1.free && e1.gap <= 4 && e1.along, e1 && { inward: e1.inward, free: e1.free, gap: e1.gap, along: e1.along });
  const e2 = await tip({ reduce: true });
  ok('[edge] Reduce Motion: the same place, no travel (no arc: at most two translates, inside its fade), the pose set at once',
    !!e2 && e2.side === 'edge-right' && e2.anims.every(n => n <= 2) && !e2.hop && Math.abs(e2.yaw - e2.yawTo) < 0.01, e2 && { side: e2.side, anims: e2.anims, yaw: [e2.yaw, e2.yawTo] });
  await R('gdStop("test");D.guidance.on=false;""');
  tsec('edge');

  // ---------- [sit] ----------
  if (MUT.includes('sit')) await R('azSitSpot=function(e,w,ww,h){return{x:Math.round(e.r-ww-22),y:Math.round(e.t)}};""');
  const COVER = FIG + 'var cover=function(box){var host=box.querySelector(".azpeek-in"),F=fig(host),Bx=box.getBoundingClientRect(),V={l:Math.max(F.l,Bx.left),r:Math.min(F.r,Bx.right),t:Math.max(F.t,Bx.top),b:Math.min(F.b,Bx.bottom)},a=0,w=document.createTreeWalker(scr,NodeFilter.SHOW_TEXT),n,rg=document.createRange();' +
    'while((n=w.nextNode())){if(!/\\S/.test(n.nodeValue)||!n.parentElement||getComputedStyle(n.parentElement).visibility==="hidden")continue;rg.selectNodeContents(n);[].forEach.call(rg.getClientRects(),function(r){a+=ov(V,r)})}' +
    'scr.querySelectorAll("img,canvas,video").forEach(function(x){if(gdSeen(x)){var r=x.getBoundingClientRect();if(r.width>=16&&r.height>=16)a+=ov(V,r)}});return{px:Math.round(a),V:V,edge:Bx.bottom}};';
  await R(base() + 'setWall("ribeira");goScreen("main");sheetTo("full");renderPhone(false);startTour();G.i=2;runStep();""'); await tourLanded(p, 8000).catch(() => {}); await R('pauseTour();""'); await W(600);
  const s1 = await J('(function(){' + COVER + 'var el=stepEl(D.tour.guideSteps[G.i]),sp=azPeek(el,{hold:true,key:"t"});if(!sp)return{sp:null};return{sp:sp}})()'); await W(1400);
  const s1m = await J('(function(){' + COVER + 'var b=ph.querySelector(".azpeek.azsit");if(!b)return null;var c=cover(b),P=ph.getBoundingClientRect(),q=P.height/ph.offsetHeight,e={top:P.top+azSurface(stepEl(D.tour.guideSteps[G.i])).t*q};return{c:c,onEdge:Math.abs(c.edge-e.top)<1.5,above:c.V.b<=e.top+1}})()');
  ok('[sit] on the told block\'s top edge (the tour, step 2): the sit box\'s bottom on the edge (its visible surface, P8.2), the figure\'s part that shows above it, covering no word and no picture of the card (0 px², its opaque pixels)',
    !!s1.sp && !!s1m && s1m.onEdge && s1m.above && s1m.c.px === 0, { s1, s1m });
  await R('azSitEnd(false);stopTour();""');
  await R(base() + 'setWall("ribeira");goScreen("main",{stop:"full"});renderPhone(false);""'); await W(800);
  await R('var el=scr.querySelector(\'[data-ref="b:b_facts"]\');scr.scrollTop+=el.getBoundingClientRect().top-scr.getBoundingClientRect().top-260;""'); await W(500);
  const pk = await J('(function(){var el=scr.querySelector(\'[data-ref="b:b_facts"]\'),e=gdPR(el),f=azSitFig(),old={l:e.r-92+f.l*70,r:e.r-92+f.r*70,t:e.t-52+f.t*52,b:e.t},oldOver=wordBoxes(el).filter(function(b){return b.r>old.l&&b.l<old.r&&b.b>old.t&&b.t<old.b}).length,sp=azPeek(el);return{sp:sp,why:G.azSitWhy,box:!!ph.querySelector(".azpeek"),oldOver:oldOver}})()');
  await W(1400); const pkc = await J('(function(){' + COVER + 'var b=ph.querySelector(".azpeek");return b?cover(b).px:null})()');
  ok('[sit] the peek likewise: on Quick facts below the guide block (its old place, right - 92 on the element\'s box, covered the guide block\'s words), it rises at a point of its visible surface whose figure covers no word (0 px²)',
    pk.oldOver > 0 && !!pk.sp && pk.box && pkc === 0, { pk, pkc });
  tsec('sit');

  // ---------- [hop] ----------
  if (MUT.includes('hop')) await R('hopArc=eval("("+hopArc.toString().replace("obs.forEach(function(o){if(fx<o.r","[].forEach(function(o){if(fx<o.r")+")");""');
  const hop = async (o) => {
    await R(base(o) + 'setWall("ribeira");goScreen("main");sheetTo("full");renderPhone(false);startTour();G.i=7;runStep();""'); await tourLanded(p, 8000).catch(() => {});
    await R('pauseTour();window.__keep=window.__keep||azuKeep;azuKeep=function(){};(function(){var m=ph.querySelector(".mascot"),e=gdPR(stepEl(D.tour.guideSteps[G.i]));m.style.transition="none";m.style.top=Math.round(e.t+8)+"px";void m.offsetWidth;m.style.transition=""})();""'); await W(900);
    const r = await J('(function(){var m=ph.querySelector(".mascot"),el=stepEl(D.tour.guideSteps[G.i]),x=azuEdgeX(m,"left"),from=gdPR(m);azuEdgeSet(m,{at:"edge-left",y:Math.round(parseFloat(m.style.top)),right:Math.round(x.right)},el);var to={l:m.offsetLeft,t:m.offsetTop},fr=G.azTourFr||gdFigRel(m,to),blk=gdPR(el),' +
      'an=m.getAnimations().map(function(a){return a.effect.getKeyframes()}).filter(function(k){return k.some(function(f){return f.translate})})[0]||[],tr=an.map(function(f){var v=String(f.translate||"0px 0px").split(" ").map(parseFloat);return{x:v[0],y:v[1]||0,op:f.opacity}}),' +
      'colA=[from.l+fr.l,from.l+fr.l+fr.w],colB=[to.l+fr.l,to.l+fr.l+fr.w],inCol=function(a,c){return a<c[1]&&a+fr.w>c[0]},low=null,n=0;' +
      'tr.forEach(function(t){var fl=to.l+fr.l+t.x,fb=to.t+fr.t+fr.h+t.y;if(inCol(fl,colA)||inCol(fl,colB))return;if(fl<blk.r&&fl+fr.w>blk.l){n++;var c=blk.t-fb;low=low==null?c:Math.min(low,c)}});' +
      'var ys=tr.map(function(t){return to.t+fr.t+t.y});return{n:n,low:low,top:Math.min.apply(null,ys.length?ys:[0]),kinds:tr.length,distinct:tr.map(function(t){return t.x+","+t.y}).filter(function(v,i,s){return s.indexOf(v)===i}).length,fade:an.some(function(f){return f.opacity!=null&&+f.opacity===0}),hop:!!G.azHop,arcH:G.azLastArc&&G.azLastArc.h}})()');
    await W(1200); await R('azuKeep=window.__keep;stopTour();""'); return r;
  };
  const h1 = await hop(), h2 = await hop({ calm: true }), h3 = await hop({ reduce: true });
  ok('[hop] the tour\'s change of side over the told block: where the figure is over the block (out of its two columns, its keyframes), its bottom clears the block\'s top (the lowest point >= 0 px)',
    h1.n >= 3 && h1.low >= 0 && h1.hop, h1);
  ok('[hop] ...Calm (the motion level) arcs lower and still clears', h2.n >= 3 && h2.low >= 0 && h2.top > h1.top && h2.arcH < h1.arcH, { h1: [h1.top, h1.arcH], h2 });
  ok('[hop] ...Reduce Motion: no arc, a fade out and in (its keyframes: an opacity of 0, two places only)', h3.fade && h3.distinct <= 2 && !h3.hop, h3);
  tsec('hop');

  // ---------- [editor] ----------
  if (MUT.includes('editor')) await R('gsDemoCase=function(){};gestureSignals=function(){return[]};""');
  const settled = () => until('!edLaterT&&performance.now()-lastRender>200', 10000);
  const openFo = async (id, drawn) => { await settled(); await p.click(`[data-fo="${id}"] > summary`); return until(`ui.op[${JSON.stringify(id)}]===true&&!!document.querySelector(${JSON.stringify(drawn)})`, 15000) };
  await R(base() + 'goScreen("main");renderPhone(false);ui.tab="guide";ui.op={};ui.op["7.1"]=true;renderEditor();""');
  const o1 = await openFo('gt:gestures', '[data-fo="gt:gestures"][open] [data-fo="gs:hop"] > summary [data-gsplay]');
  const rows = await J('[].map.call(document.querySelectorAll("[data-fo=\\"gt:gestures\\"] [data-fo^=\\"gs:\\"] > summary"),function(s){return s.textContent.replace(/\\s+/g," ").trim()+"|"+!!s.querySelector("[data-gsplay]")})');
  const o2 = await openFo('gs:edge', '[data-fo="gs:edge"][open] > .inner > .row');
  const er = await J('[].map.call(document.querySelectorAll("[data-fo=\\"gs:edge\\"] > .inner > .row > label"),function(l){return l.textContent.trim()})');
  const unity = await J('D.guide.gestures.filter(function(g){return/^(edge|sit|hop)$/.test(g.id)}).map(function(g){return g.unity.ik||g.unity.trigger})');
  ok('[editor] 7.1 › Gestures by a real click: sixteen gestures, the three placement records among them (Lean on the edge, Sit on a block\'s edge, Hop over a block · Placement), each with its ▶; Lean on the edge opened: Side on, In view, Where its ▶ shows it, its Unity key; each record names its Unity path',
    o1 && o2 && rows.length === 16 && ["Lean on the edge · Placement", "Sit on a block's edge · Placement", "Hop over a block · Placement"].every(t => rows.some(r => r.indexOf(t) === 0 && /\|true$/.test(r))) &&
    ['Side on (°)', 'In view (share)', 'Where its ▶ shows it', 'Unity'].every(t => er.indexOf(t) >= 0) && unity.every(u => u && u.length > 20), { rows, er, unity });
  await R('D.guidance.on=true;""'); await settled(); await p.click('[data-gsplay="edge"]');
  const ed1 = await until('!!(G.gd.cur&&G.gd.cur.placedAt&&G.gd.az&&/^edge-/.test(G.gd.az.side))', 10000);
  ok('[editor] Lean on the edge\'s ▶ (a real click) takes the guide\'s Azu to its case: the wall\'s Tap here., Azu at the edge', ed1, await J('[G.gd.cur&&G.gd.cur.item.id,G.gd.az&&G.gd.az.side]'));
  await R('gdStop("test");' + base() + 'setWall("ribeira");goScreen("main");sheetTo("full");renderPhone(false);startTour();G.i=D.tour.guideSteps.findIndex(function(s){return s.ref==="b:b_gal"});runStep();""'); await tourLanded(p, 8000).catch(() => {}); await R('pauseTour();""'); await W(600);
  const sitFree = await R('!!azSitOn(stepEl(D.tour.guideSteps[G.i]))');
  await R('renderEditor();""'); await settled();
  const sig = await J('[].map.call(document.querySelectorAll("[data-gssig=\\"sit\\"]"),function(e){return e.textContent+"|"+e.title})');
  ok('[editor] the sit\'s passive mark, with no click: on a told block whose edge has no free point (the gallery\'s step), "edge has words" on its line', !sitFree && sig.some(s => /^edge has words\|This block's edge has words/.test(s)), { sitFree, sig });
  await R('stopTour();""');
  tsec('editor');

  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  if (MUT.length) console.log('MUTATION: ' + MUT.join(', '));
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); await b.close(); process.exit(fails ? 1 : 0);
})().catch(e => { console.error(e); process.exit(1) });
