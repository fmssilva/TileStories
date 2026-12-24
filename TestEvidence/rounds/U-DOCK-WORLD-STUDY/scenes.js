// U-DOCK-WORLD-STUDY scenes: each fn runs in the Lab page with N = window.DWS (inject.js) and k = the look (pl · pd · yl · yd).
const S = [];
const L4 = ['pl', 'pd', 'yl', 'yd'];
const sc = (id, body) => S.push({ id, looks: L4, fn: new Function('N', 'k', 'N.reset(k);var H=N.H();' + body + ';N.add(N.nav());window.__free=N.free();') });
// today, rebuilt from the code (PageView/AppMediaHost.Put + MediaGalleryPage.Seat): the card's head on top, the dock's plain row, the panel in the scroll
sc('t_open', 'N.add(N.top("title"));N.add(N.dock(Math.round(H*0.47),"todayOpen"))');
// C (recommended): one TsTopBar in the dock (InPanel form) with its Filters option; open = the panel in the dock's head, the dock rises
sc('c_closed', 'N.add(N.top("title"));N.add(N.dock(Math.round(H*0.47),"bar"))');
sc('c_open', 'N.add(N.top("title"));N.add(N.dock(Math.round(H*0.30),"barOpen"))');
// A: the dock keeps its compact row; the open panel goes up into the screen top bar's Filters row
sc('a_closed', 'N.add(N.top("title"));N.add(N.dock(Math.round(H*0.47),"row"))');
sc('a_open', 'N.add(N.top("panel"));N.add(N.dock(Math.round(H*0.47),"rowOpen"))');
// B: the full top bar (title + line A + filters row) over the camera, the dock = the grid only
sc('b_closed', 'N.add(N.top("row"));N.add(N.dock(Math.round(H*0.47),"none"))');
sc('b_open', 'N.add(N.top("open"));N.add(N.dock(Math.round(H*0.47),"none"))');
module.exports = S;
