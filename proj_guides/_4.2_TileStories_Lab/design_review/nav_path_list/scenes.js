// NAV-PATH-LIST scenes: each fn runs in the Lab page with N = window.NPL (inject.js) and k = the look (pl · pd · yl · yd).
// a = the list open over a level-4 item page (4 pages) · b = a long history (12 pages, the list scrolls) · c = the path line, whole names
// m = the motion strip (panel-enter) · o = options also analysed.
const S = [];
const sc = (id, fn, o) => S.push(Object.assign({ id, fn }, o || {}));
const L4 = ['pl', 'pd', 'yl', 'yd'];

// the 4-page path: the card (root) › Media (gallery) › The royal procession (Azu showed it) › The palace in 3D (shown)
const P4 = `var P=N.PIC;
  var here={pic:P.arch,title:'The palace in 3D',line:'3D model · c. 1700'};
  var rows=[{pic:P.proc,title:'The royal procession',lineHtml:'Print · 1662 · <em>Azu showed you</em>'},
    {icon:'gallery',title:'Media',line:'Gallery · 12 media'},
    {pic:P.hero,title:'The Ribeira Palace',lineHtml:'<em>Where you started</em> · the card'}];
  var crumb=['Home','The Ribeira Palace','Media','The royal procession'];`;
sc('a_list4', new Function('N', 'k', `N.reset(k);${P4}
  N.add(N.itemPage()); N.add(N.veil());
  N.add(N.list('The palace in 3D',crumb,4,here,rows)); N.fit();`), { looks: L4 });

// 12 pages: most recent first, the root fixed at the end; only the list scrolls, its ends fade; the panel stops 96 pt above the foot
const P12 = `var P=N.PIC;
  var here={pic:P.arch,title:'The palace in 3D',line:'3D model · c. 1700'};
  var rows=[{pic:P.proc,title:'The royal procession',lineHtml:'Print · 1662 · <em>Azu showed you</em>'},
    {pic:P.g2,title:'The tiled pillars',line:'Photo · c. 1750'},
    {icon:'gallery',title:'Media',line:'Gallery · 12 media'},
    {pic:P.sq,title:'From the square to the castle',line:'Video · 2:10'},
    {pic:P.ruins,title:'Two hundred and fifty years by the river',line:'Story · 6 parts'},
    {icon:'list',title:'Stories',line:'4 stories'},
    {pic:P.tw,title:'The Twin-tower church',line:'Place · the card'},
    {icon:'spark',title:'Find the tower',line:'Game · 3 rounds'},
    {pic:P.rebuild,title:'The square in 1758',line:'Then & now'},
    {pic:P.today,title:'Today\\'s city',line:'Map · from the card'},
    {pic:P.hero,title:'The Ribeira Palace',lineHtml:'<em>Where you started</em> · the card'}];
  var crumb=['Home','The Ribeira Palace','Media','The tiled pillars','The royal procession'];`;
sc('b_long', new Function('N', 'k', `N.reset(k);${P12}
  N.add(N.itemPage()); N.add(N.veil());
  N.add(N.list('The palace in 3D',crumb,12,here,rows,{h:738,scroll:210,fade:'fadeTB'})); N.fit();
  N.add(N.ruler(748,'96 pt: the veil shows'));`), { looks: L4 });
sc('b_long_end', new Function('N', 'k', `N.reset(k);${P12}
  N.add(N.itemPage()); N.add(N.veil());
  N.add(N.list('The palace in 3D',crumb,12,here,rows,{h:738,scroll:9999,fade:'fadeT'})); N.fit();
  var s=document.querySelector('#npl .npl-scroll'),i=s.firstChild;i.style.top=(s.clientHeight-i.scrollHeight)+'px';`));
sc('b_long_top', new Function('N', 'k', `N.reset(k);${P12}
  N.add(N.itemPage()); N.add(N.veil());
  N.add(N.list('The palace in 3D',crumb,12,here,rows,{h:738,scroll:0,fade:'fadeB'})); N.fit();`));

// the path line on the closed page: whole names that fit; the middle as one «…»; only an over-long previous ends in «…»
sc('c_line', new Function('N', 'k', `N.reset(k);
  N.add(N.itemPage()); N.add(N.head('The palace in 3D',['Home','The Ribeira Palace','Media','The royal procession'])); N.fit();`), { looks: L4 });
sc('c_cases', new Function('N', 'k', `N.reset(k);
  var y=[18,128,238,348,458];
  N.add('<div class="npl-abs" style="inset:0;background:var(--np-veil)"></div>');
  var cases=[['Level 3 · everything fits whole','The tiled pillars',['Home','The Torreão','Media']],
    ['Level 3 · the place leaves whole','The tiled pillars',['Home','The Ribeira Palace','Media']],
    ['Level 5 · the middle is one «…»','The palace in 3D',['Home','The Ribeira Palace','Media','The Torreão']],
    ['Only the previous is too long: «…» at its end','The palace in 3D',['Home','The Ribeira Palace','Media','From the square to the castle']],
    ['Root = Explore (no wall)','The royal procession',['Explore','The Twin-tower church','Media']]];
  cases.forEach(function(c,i){N.add(N.cap(14,y[i],c[0]));N.add(N.head(c[1],c[2]).replace('top:10px','').replace('class="npl-abs npl-head','style="top:'+(y[i]+26)+'px" class="npl-abs npl-head'))});
  N.fit();`));

// motion: «the head descends» (MD-540, the style's panel-enter): the panel grows down from the head's foot, the veil fades in
const mot = (id, clip, veil) => sc(id, new Function('N', 'k', `N.reset(k);${P4}
  N.add(N.itemPage()); N.add(N.veil({a:${veil}}));
  N.add(N.list('The palace in 3D',crumb,4,here,rows,{clip:${clip}})); N.fit();`));
mot('m_1', 80, .15); mot('m_2', 42, .55); mot('m_3', 0, 1);

// options also analysed (PL only)
// B · the panel as the one glass (ONE GLASS rule; today's Unity: TsSurface «solid» = the n1 glass)
sc('o_glass', new Function('N', 'k', `N.reset(k);${P4}
  N.add(N.itemPage()); N.add(N.veil());
  N.add(N.list('The palace in 3D',crumb,4,here,rows).replace('npl-surf npl-surf--solid','npl-surf')); N.fit();`));
// «You are here» without its thumbnail
sc('o_here_nopic', new Function('N', 'k', `N.reset(k);${P4}
  N.add(N.itemPage()); N.add(N.veil());
  N.add(N.list('The palace in 3D',crumb,4,here,rows)); N.fit();
  var h=document.querySelector('#npl .npl-here .npl-row__pic');h.remove();`));
// thumbnails 64 (today's Unity) instead of 56
sc('o_thumb64', new Function('N', 'k', `N.reset(k);${P4}
  N.add(N.itemPage()); N.add(N.veil());
  N.add(N.list('The palace in 3D',crumb,4,here,rows)); N.fit();
  document.querySelectorAll('#npl .npl-row__pic,#npl .npl-row__ico').forEach(function(e){e.style.width=e.style.height='64px'});`));
module.exports = S;
