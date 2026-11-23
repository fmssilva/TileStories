/* The demo card: one block of every kind (LAB.demoCard), its screen and the demo tile. */
/* ----- the demo card: a card of its own with every block once, seeded once from the Ribeira Palace, then independent of every marker ----- */
function demoCardScreen(){var keep=D.poi.card,kt=LAB.test;D.poi.card=LAB.demoCard;LAB.test={on:true,poi:"painting"};inDemoCard=true;var h;try{h=cardScreen()}finally{D.poi.card=keep;LAB.test=kt;inDemoCard=false}
  h=h.replace(/<i title="([^"]*)">&#10005;<\/i>/,'<i title="$1" data-go="main" role="button" style="cursor:pointer">&#10005;</i>');
  /* the hero's words: its eyebrow keeps the Type role the Header gave it (card/blocks.js), only its words change */
  return h.replace(/(<small[^>]*>)(?:(?!<\/small>)[\s\S])*(<\/small><h2>)The Ribeira Palace(<\/h2>)/,"$1"+TXH("democard_tag")+"$2"+TXH("democard_title")+"$3")}
/* ----- the phone's own words for the test tile, the preview bar and the demo card ----- */
var inDemoCard=false;
/* ----- the demo card: every kept kind once, in its section's order ----- */
LAB.demoCard=[];(function(){var n=0;D.card.sections.forEach(function(sec){sec.kinds.forEach(function(k){var src=D.poi.card.filter(function(b){return b.kind===k})[0];
  var b=src?JSON.parse(JSON.stringify(src)):{kind:k,grp:"inherit",enter:"inherit",tap:"inherit",orow:"inherit"};b.id="d"+(++n);b.grp="inherit";LAB.demoCard.push(b)})})})();
D.poi.card.concat(LAB.demoCard).forEach(function(b){if(b.kind==="story")b.preview="inherit"});
/* the demo card's Story ends with an embedded Knowledge Check (call 68: a block inside a block; its layout Story close: a quiz) */
LAB.demoCard.forEach(function(b){if(b.kind==="story")b.pattern="pt9"});
var DEMOCARD0=JSON.stringify(LAB.demoCard);
/* captures: #dcshot=<kind> opens the demo card at that block, still */
if(location.hash.indexOf("#dcshot=")===0)setTimeout(function(){var dk=decodeURIComponent(location.hash.slice(8)),pv=dk.split("|");P.profile.motion="reduced";LAB.previewBar=false;if(pv[1])setProfile("lang",pv[1]);goScreen("democard",{stop:"full"});renderAll(false);setTimeout(function(){var b=LAB.demoCard.filter(function(x){return x.kind===pv[0]})[0],el=b&&scr.querySelector('[data-ref="b:'+b.id+'"]');if(el)scr.scrollTop=Math.max(0,el.getBoundingClientRect().top-scr.getBoundingClientRect().top+scr.scrollTop-70)},200)},50);
/* ----- the demo: a tile first on every marker's card opens Demo Components; its top button opens the demo card ----- */
delete FOCUS.s0tile;FOCUS.s0card=["main",".testtile","full"];
/* the demo tile ("Test · not in the app", DESIGN_REVIEW I7) is developer-only: Off by default (Detail Card › 4.0 Test › Tile on every
   card), and even On it shows only in the Editor's view of the card (the Detail Card tab open), never in the visitor's (any other tab,
   the review captures). Unity: DevFeatureBuildGuard's rule, Editor-only */
function testTileShown(){return !!LAB.test.on&&LAB.test.poi==="painting"&&ui.tab==="card"}
function testTile(){return inDemoCard?"":'<button class="testtile" type="button" data-go="demo"><div><b>'+TXH("test_tile_tag")+'</b><strong>'+TXH("test_tile_title")+'</strong><span>'+TXH("test_tile_line")+'</span></div><em>&#8250;</em></button>'}
on("demoScreen.html",function(h){return h.replace('<b>'+esc(L(UI.demo))+'</b>','<b>'+TXH("test_tile_title")+'</b>').replace('<div class="pg">','<div class="pg"><button class="testtile demoopen" type="button" data-go="democard"><div><b>'+TXH("test_tile_tag")+'</b><strong>'+TXH("test_demo_title")+'</strong><span>'+TXH("test_demo_line")+'</span></div><em>&#8250;</em></button>')});

screenDef("democard",{name:"The demo card (Lab only)",draw:demoCardScreen});

/* the self-test's signature: the tile as the Editor's view draws it (its words reach the phone there) */
on("modelSig.sig",function(s){var k=LAB.test.on,t=ui.tab;LAB.test.on=true;ui.tab="card";var h=testTile();LAB.test.on=k;ui.tab=t;return s+h});
