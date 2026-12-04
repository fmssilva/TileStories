/* Numbers on the wall's places, and markers ranked by the visit's topic (round The developer's notes, calls 225-226).
   - Numbers (Marker Config › 2.3 Labels and tags › Numbers on the places: Off · On): each place's name on the wall starts with its
     number, the same number as Today's city's pins and its list (placeNumber: the place's place among the places shown, in the wall's
     order), so a family or a class can say "I'm looking at 23". Unity: the marker label's prefix (MarkerLabelView), PlaceNumberRule.
   - The topic (Marker Config › 2.4 › Markers by the visit's topic: On · Off): while a topic route plays or a search filter is on, its
     places' markers are a size bigger and the others a size smaller (TOPIC_RANK; the filter already dims the others). Unity:
     MarkerPresenter's scale by TopicRankRule. */
D.wall.labelNumbers="off";D.wall.topicRank="on";
/* the fixed sizes: a place on the topic one size up, the rest one size down */
var TOPIC_RANK={up:1.3,down:0.8};
/* a place's number: its place among the places shown, in the wall's order (1-based); 0 when it is not shown */
function placeNumber(p){var n=0,at=0;D.wall.pois.forEach(function(q){if(!scopeShown(q,scopeNow()))return;n++;if(q===p)at=n});return at}
on("world.labelName",function(name,p){return D.wall.labelNumbers==="on"&&placeNumber(p)?fmtNum(placeNumber(p))+" · "+name:name});
/* the self-test's signature (round L2e, L2d's NO EFFECT): the names the wall draws on its canvas, which the page's DOM never shows */
on("modelSig.before",function(cx){if(!sigWant(/^@D\.wall\.labelNumbers$/))return;cx.lbnames=D.wall.pois.map(function(p){return pipe("world.labelName",L(p.name),p)}).join("|")});
on("modelSig.sig",function(s,cx){return s+(cx.lbnames||"")});

/* the visit's topic now: the places of the topic route playing, else the search filter's (null when neither) */
function topicPlaces(){var R=ui.route,rec=R&&typeof rtRoute==="function"?rtRoute(R.id):null;
  if(rec&&(rec.from==="topic"||rec.topic))return(R.state&&R.state.order||[]).map(function(x){return typeof x==="string"?x:x&&(x.place||x.id)}).filter(Boolean);
  if(typeof findFilterOn==="function"&&findFilterOn())return D.wall.pois.filter(function(p){return findCatOk(p)}).map(function(p){return p.id});return null}
on("world.placeRank",function(p){if(D.wall.topicRank==="off")return;var T0=topicPlaces();if(!T0)return;return T0.indexOf(p.id)>=0?TOPIC_RANK.up:TOPIC_RANK.down});

/* ----- the Editor ----- */
edPart("lb:numbers",function(){return row("Numbers on the places",pseg("D.wall.labelNumbers",["off","on"],["Off","On"]),"On: each place's name on the wall starts with its number (“23 · The Ribeira Palace”), the same number as Today's city's pins and its list, so a family or a class can say which one they are looking at. Unity: the label's prefix.")});
edPart("mk:rank",function(){return row("Markers by the visit's interest",pseg("D.wall.topicRank",["on","off"],["On","Off"]),"While a topic route plays or a search filter is on, its places' markers grow a size ("+TOPIC_RANK.up+"x) and the others shrink a size ("+TOPIC_RANK.down+"x). Off: the markers keep their sizes (the filter still dims the others).")});
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.topicRank$|"));
function pnDemo(){if(G.on)stopTour();if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.view!=="main"){goScreen("main",{stop:"closed"});renderPhone(false)}worldKick()}
rowDemos(function(key){if(key==="D.wall.labelNumbers"||key==="D.wall.topicRank")return{wall:true,wait:600,act:function(){pnDemo()},ring:"#world"}});
