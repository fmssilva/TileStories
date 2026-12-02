/* Themed routes, a route's topics and icon, Make it mine (round P10.11; study _4.5 T3, §5.3; _4.5.1 §6.1's P10.11 row; Unity PROPOSED:
   WallRouteBuilder's topic filter, WallRoute.topics and .icon).
   - Every wall topic (the wall's interests, 4.7 / 8.2) that gathers at least 3 places with a card becomes a route by itself: "Automatic ·
     topic" in 6.1 (routeThemes, world/route-plan.js: one stop per card, left to right), named "{topic} along the wall". Never stored: a
     new place on the topic joins it. The author may Hide one, or Make it mine (a written copy in D.wall.routes, its stops and topic
     copied, editable; the automatic one then hidden).
   - Ranked by the visitor's interests (onboarding's), then by its stops. The wall's welcome offers at most 3 routes beside its tour (Fun:
     the story route first, "the story tour"); the rest are in Explore › Tours.
   - A route's Topics (from 4.7) and its Icon are rows of 6.1's route, in place.
   State: D.wall.routeThemes {hidden: [topic]} (the author's). */
D.wall.routeThemes={hidden:[]};
["rt_theme_name","rt_theme_intro","rt_story_tour"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
/* the icons a route may carry (UI icons of 1.2) */
var RTH_ICONS=[["route","A route"],["bookOpen","A story"],["sparkle","Something special"],["clock","Through time"],["search","A hunt"]];
/* the topic routes now: one record per topic (kept, so a route keeps its identity), hidden ones marked */
var RTH={recs:{}};
function rthThemes(){return routeThemes(D.wall.pois,placeInterests,function(c){return!!POINTS[c]},ROUTE_FLEX.theme_min)}
function rthRec(t){var r=RTH.recs[t]||(RTH.recs[t]={id:"theme:"+t,from:"topic",topic:t,who:"azu",type:"list",roles:{},lengths:["quick","classic","deep"],icon:"route",topics:[t]});return r}
/* every topic route (all: the hidden ones too, for 6.1) */
function rthRoutes(all){var hid=D.wall.routeThemes.hidden||[];return rthThemes().map(function(x){var r=rthRec(x.topic);r.hidden=hid.indexOf(x.topic)>=0;return r}).filter(function(r){return all||!r.hidden})}
/* ranked for this visitor (their interests first) */
function rthRanked(){var ok=rthRoutes().map(function(r){return r.topic}),th=rthThemes().filter(function(x){return ok.indexOf(x.topic)>=0});
  return routeThemesRank(th,(P.profile&&P.profile.interests)||[]).map(function(x){return rthRec(x.topic)})}
function rthStops(r){var x=rthThemes().filter(function(t){return t.topic===r.topic})[0];return x?x.stops:[]}
function rthTopicName(t){return lensName(t)}
/* its name: "{topic} along the wall", in each language */
function rthName(r){return fmt(TXT("rt_theme_name"),rthTopicName(r.topic))}
on("routes.auto",function(id){var m=/^theme:(.+)$/.exec(String(id||""));if(!m)return;return rthRoutes(true).filter(function(r){return r.topic===m[1]})[0]});
/* its start: the theme's intro line (warm, never "Now + name"), then the route as any (route.entry: the first stop only) */
on("route.entry",function(R,place){var r=rtRoute(R.id);if(!r||r.from!=="topic"||R.played)return;return rtFill(TXT("rt_theme_intro"),[rthTopicName(r.topic),null,rtName(place)],{1:fmtNum(R.stops.length)})});

/* ----- where the visitor meets them: the welcome (at most 3, ranked; Fun: the story tour first) and Explore › Tours (all) ----- */
function rthWelcome(){var out=[];if(audienceNow()==="fun")D.wall.routes.forEach(function(r){if(rtStoryOf(r))out.push({id:r.id,label:TXT("rt_story_tour")+" · "+rtRouteName(r)})});
  rthRanked().forEach(function(r){out.push({id:r.id,label:rthName(r)})});return out.slice(0,ROUTE_FLEX.welcome_max)}
on("welcome.routes",function(list){return list.concat(rthWelcome())});
on("explore.tourRows",function(rows){var add=rthRanked().map(function(r){var n=rthStops(r).length,of=rtHeldOffer(r.id);
    return{lead:{icon:r.icon||"route"},title:rthName(r),line:of?of.label:rtFill(TXT("rt_explore_line"),null,{0:fmtNum(n),1:fmtNum(rtHonestMin(r))}),trail:{chev:1},attrs:' data-xproute="'+esc(r.id)+'"'+(of?' data-xpcont="1"':"")+' tabindex="0"'}}),
    k=rows.filter(function(x){return/data-xproute=/.test(x.attrs||"")}).length;return rows.slice(0,k).concat(add,rows.slice(k))});

/* ----- the Editor: 6.1's topic routes (Automatic · topic: Hide, Make it mine) and every route's Topics and Icon ----- */
on("expRoutes.auto",function(items,cur){return items.concat(rthRoutes(true).map(function(r){var n=rthStops(r).length;
  return{fo:"route:"+r.id,title:rthName(r)+(r.hidden?" (hidden)":""),sub:"Automatic · topic: "+rthTopicName(r.topic)+" · "+rtWhoLine(r.who),count:n+(n===1?" stop":" stops"),cur:cur===r}}))});
on("expRoute.other",function(r){if(r.from!=="topic")return;var st=rthStops(r).map(function(s){return nameMid(rtName(s.place),"en")});
  return rowRo("Made from","the places about "+rthTopicName(r.topic)+" (each place's interests: its blocks', Places › its card): "+st.join(", "),"Automatic · topic (T3): every wall topic with at least "+ROUTE_FLEX.theme_min+" places with a card is a route, one stop a card, left to right; a new place on the topic joins it by itself. Never stored.")+
    rowRo("Shown","ranked "+(rthRanked().indexOf(r)+1||"—")+" of "+rthRanked().length+" for the scope bar's visitor (their interests first); at most "+ROUTE_FLEX.welcome_max+" routes at the wall's welcome, all in Explore › Tours","The visitor's interests (onboarding) rank the topic routes; the welcome stays short.")+
    rowRo("Plays at",rtPlaysAt(r),"Its three references' real times, as any route.")+
    row("This route",'<button class="del" type="button" data-rth="'+(r.hidden?"show":"hide")+'|'+esc(r.topic)+'">'+(r.hidden?"Show it again":"Hide")+'</button> <button class="del" type="button" data-rth="mine|'+esc(r.topic)+'">Make it mine</button> <button class="del" type="button" data-rttry="'+esc(r.id)+'">Play it on the wall</button>',
      "Hide: visitors no longer see it (6.1 keeps it, to show again). Make it mine: a written copy (its stops and topic) joins the routes, to edit (its name, its stops' roles, its icon); this automatic one is then hidden. One click each.")});
/* a route's Topics (chips of the wall's topics, 4.7) and its Icon, in place (the authored and written routes) */
on("expRoute.rows",function(h,r){var i=D.wall.routes.indexOf(r);if(i<0)return h;var tg=r.topics||[];
  return h+row("Topics",'<div class="filters ktopics">'+wallInterests().map(function(l){return'<button class="chip" type="button" data-rttopic="'+i+'|'+esc(l.id)+'" aria-pressed="'+(tg.indexOf(l.id)>=0)+'">'+esc(L(l.name))+'</button>'}).join("")+'</div>',
      "What the route is about (the wall's topics, 4.7): read by the suggestions and the search; a topic route has its own topic.")+
    row("Icon",psel("D.wall.routes."+i+".icon",RTH_ICONS),"Its icon on Explore's row and in the welcome (a UI icon, 1.2).",true)});
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-rth],[data-rttopic]");if(!t)return;e.preventDefault();e.stopPropagation();
  if(t.dataset.rttopic){var q=t.dataset.rttopic.split("|"),r=D.wall.routes[+q[0]];if(!r)return;var tg=(r.topics||[]).slice(),j=tg.indexOf(q[1]);if(j>=0)tg.splice(j,1);else tg.push(q[1]);r.topics=tg;renderAll(true);return}
  var a=t.dataset.rth.split("|"),H=D.wall.routeThemes,hid=(H.hidden||[]).slice();
  if(a[0]==="hide"){if(hid.indexOf(a[1])<0)hid.push(a[1]);H.hidden=hid;renderAll(true);return}
  if(a[0]==="show"){H.hidden=hid.filter(function(x){return x!==a[1]});renderAll(true);return}
  if(a[0]==="mine"){var r=rthMakeMine(a[1]);if(r){ui.routeEd=r.id;Object.keys(ui.op).forEach(function(k){if(k.indexOf("route:")===0)ui.op[k]=false});ui.op["route:"+r.id]=true}renderAll(true)}},true);
/* Make it mine: a written copy of a topic route (its name in each language, its stops, its topic), the automatic one hidden */
function rthMakeMine(t){var r=rthRec(t),st=rthStops(r);if(!st.length)return null;var tx=D.words.tx.rt_theme_name||{},nm=lensWordsOf(t),fill=function(l){return String(tx[l]||tx.en||"{0}").split("{0}").join(nm[l]||nm.en||t)};
  var w={id:"mine_"+t+"_"+(D.wall.routes.length+1),from:"",type:"list",who:"azu",roles:{},lengths:["quick","classic","deep"],name:T(fill("en"),fill("pt")),stops:st.map(function(s){return{place:s.place,card:s.card}}),topics:[t],icon:"route",made:"theme:"+t};
  D.wall.routes.push(w);var H=D.wall.routeThemes;H.hidden=(H.hidden||[]).concat(H.hidden.indexOf(t)<0?[t]:[]);emit("routes.made",w.id);return w}
/* a topic's name in each language (its term's) */
function lensWordsOf(id){var l=wallInterests().filter(function(x){return x.id===id})[0];return l&&l.name?l.name:{en:id,pt:id}}
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.routeThemes\\.|"));
/* the voice registry: each topic route's intro at its first stop (warm), and Fun's story tour door (a word, not said) */
on("voice.lines",function(V){V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";rthRoutes(true).forEach(function(r){var st=rthStops(r);if(!st.length)return;
  st.forEach(function(s){V.add("world/route-themes","Routes · "+rthName(r)+" · its start at "+rtName(s.place)+who,rtFill(V.tx("rt_theme_intro"),[rthTopicName(r.topic),null,rtName(s.place)],{1:fmtNum(st.length)}))})})})});
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("route.doors",{cls:"offer",priority:32,pace:"once",once:true,name:"The welcome's doors (up to 3 routes, once, at the start)",node:"6.1",unity:"RouteThemesRule"});
