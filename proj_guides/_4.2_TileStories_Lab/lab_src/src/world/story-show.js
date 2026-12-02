/* A story told: the two hosts, the show's two ways (round B3, calls 178, 187; study _4.9 §5.2, §5.3, §5.8; the rules: world/story-plan.js).
   One runner, G.story, plays a story's plan (storyPlan) beat by beat, the guide telling it:
   - On the wall (AR; the default with the camera on, "at the wall, the wall first"): each beat's When set on the wall's one clock (B1: the
     years sweep to its stop; a zoom stop shows the scene's still), its target lit (the tour's spotlight on its box, the rest dimmed) with
     the show's aim target on it (an arrow at the edge when it is off the screen), its use fired, the guide pointing, its line in the
     caption with the kind label, "people say" on a disputed beat, a cameo's card ("as he might have said" and its prop). Next and the
     tap move on; the guide's line ending moves on by itself.
   - Like a film (the reel; the default with no camera, or the visitor's way of the show, sgMem().showWay): the rest view frames each beat's
     detail upright 9:16 (letterboxed), gliding by pan and zoom (Reduce Motion: a cut; Calm: at most 1.5x, no drift, no moving on by
     itself), the segments on top, the captions under the line (text L: 140 characters a caption), a tap anywhere moves forward (the tap
     always wins over any animation). It ends on Look up: the camera back to the wall, the aim target on the story's last place, then
     "Another story here · Back to the wall" (no feed, nothing plays the next story by itself).
   - A find (aim and hold 1.2 s; the film: a tap on the picture) with its ladder (a hint, then "I'll show you"); the end (a question, Fun's
     tell it back, an offer: the show's square part, labelled "Added by the app"); How we know from the kind label.
   - The ways in (_4.9 §5.4, derived): the card's Story block (▶ Watch · Tell it on the wall), the ✦ menu's "A story here", the guide's
     offer at a place held in view (the one pace, the one unprompted manager's offer pace (services/unprompted-plan.js)'s ambient), the finale's "Tell me the story" (Expert, after the quake's acts).
   Unity PROPOSED: StoryRunner (a WallMoment-like Timeline per plan, EffectUse cues, TimeState moves), ReelView (UI Toolkit over RestView,
   a Cinemachine camera per beat), HonestyLabelView, StoryOfferRule. */
["st_kind_history","st_kind_legend","st_kind_curiosity","st_kind_imagined","st_kind_legend_line","st_kind_imagined_line","st_people_say","st_people_say_line","st_as_said",
 "st_sure_high","st_sure_medium","st_sure_low","st_sources","st_watch","st_onwall","st_next","st_look_line","st_another","st_another_line","st_back","st_menu",
 "st_finale","st_offer","st_offer_yes","st_fill_yes","st_added","st_answer","st_find_tap","st_find_hint","st_find_show",
 "st_myth","st_fact","st_myth_right","st_myth_wrong","st_drawn","st_eyes"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
["name","hook","kind_line","beats.*.line","beats.*.after","beats.*.pick","beats.*.choice.join","beats.*.sounds","end.line","end.answer","end.look","end.tell","end.hint","end.find_line","end.reader","tease","gist","callback"].forEach(function(f){scopeDeclare("D.wall.stories.*."+f,"words")});
/* the host's rules (code): a glide between two frames (s); the drift over a beat (Ken Burns, full form only); the frame round a beat's box;
   the detail lifted above the caption (the frame's share); a find's wider frame (the visitor looks for it);
   the find's ladder (s); an offer's fold (s); a place held in view this long before the guide offers its story (s); the reel's frame; the
   pause between two steps (s); the answer shown (s); the app's addition shown (s); round P10.11: a dilemma's wait before the first
   branch plays by itself (s); a link's marker pulse (s, none at Calm or Reduce Motion); the guide's size on the wall (pt) */
/* round 80 % Stories: the tile comic's panel (F5): its unfold along its tile grid (s; Calm and Reduce Motion: at once), its tiles a side,
   its share of the phone's width; a sound beat's bed level (F8); the verdict shown (s) */
var ST_RULES={glide_s:1.3,drift:0.07,margin:1.7,lift:0.12,find_margin:2,hint_s:6,show_s:12,fold_s:8,held_s:12,ratio:16/9,gap_s:0.5,answer_s:2.5,added_s:4,choice_s:12,pulse_s:1.2,guide_pt:64,
  panel_s:1.4,panel_tiles:8,panel_w:0.46,eyes_gain:0.7,verdict_s:1.2};
var ST={el:{},raf:0,held:{id:"",t0:0},iv:0};
G.story=null;G.storyLast=null;G.storyHeard=G.storyHeard||[];
/* the visitor's options for a plan */
function stCtx(){var p=profileNow();return{len:lengthNow(),aud:audienceNow(),lang:langNow().lang,motion:{reduce:motionOf("transition")!=="play",calm:motionCalm()},text:p.text}}
/* the default way: no camera, the film; with it, the wall first, unless the visitor picked the film for the show this visit */
function stWayDefault(){if(!cameraOn())return"film";return sgMem().showWay==="film"?"film":"wall"}

/* ----- the run ----- */
/* tell a story (its id: storyOf's), o {way, by}: whatever plays stops first (a tour, a scene, the time control, today's city) */
function storyPlay(id,o){o=o||{};var sto=storyOf(id);if(!sto)return false;if(G.story)storyEnd("another story");if(G.on)stopTour();if(G.scene)sceneEnd("aborted");if(ui.tc)tcHide();if(ui.city&&ui.city.on)mlClose();
  if(ui.view!=="main"||ui.stop!=="closed")goScreen("main",{stop:"closed"});
  var way=o.way==="film"||o.way==="wall"?o.way:stWayDefault(),plan=storyPlan(sto,Object.assign(stCtx(),{lastAsk:typeof storyLastAsk==="function"&&storyLastAsk(stMem())}));
  var s=G.story={id:id,sto:sto,plan:plan,way:way,by:o.by||"visitor",route:o.route||"",step:-1,steps:stSteps(plan),tok:0,log:[],seen:[],lit:null,litT0:0,fr:null,pose:null,cap:null,word:0,said:[],taps:0,find:null,offer:null,stop:-1,linking:null,choosing:null,chose:null};
  if(way==="film"){s.pose={x:ui.camX,y:ui.camY,z:ui.camZoom,yaw:ui.camYaw,pitch:ui.camPitch,roll:ui.camRoll};ph.classList.add("st-filming")}
  stLog(s,"start",way+" · "+plan.len+" · "+plan.aud+" · "+plan.form+(o.stop?" · from stop "+(o.stop+1):""));emit("story.started",s);stLoop();stGo(stStepOfStop(s,o.stop||0));return true}
/* round P10.11: a story route continued at its cut stop: the first step of that stop's first beat (its kind line and hook were heard) */
function stStepOfStop(s,k){if(!k)return 0;for(var j=0;j<s.steps.length;j++){var st=s.steps[j];if(st.i!=null&&(s.plan.beats[st.i].stop||0)>=k)return j}return 0}
/* the steps a plan plays: its kind's line (a legend, an imagined story), its hook, each beat (a find first where it has one), its end, Look up */
function stSteps(p){var out=[];if(p.kind_line)out.push({k:"kind"});if(p.hook)out.push({k:"hook"});p.beats.forEach(function(b,i){if(b.find)out.push({k:"find",i:i});out.push({k:"beat",i:i})});
  if(p.end&&p.end.kind!=="none")out.push({k:"end"});out.push({k:"look"});return out}
function stLog(s,what,why){s.log.push({what:what,why:why||"",at:performance.now()})}
/* go to step j: each step says its words, then moves on (the reel at Calm waits for a tap); a newer step drops an older step's callback */
function stGo(j){var s=G.story;if(!s)return;stopSpeech();if(G.azProp&&G.azProp.by==="story")azPropOff();s.choosing=null;s.choiceGo=null;s.step=j;stPanelOff(s);stEyesOff(s);var st=s.steps[j];if(!st){storyEnd("its end");return}var tok=++s.tok,P=s.plan,
    next=function(){if(G.story===s&&s.tok===tok)stGo(j+1)},after=function(){if(G.story!==s||s.tok!==tok)return;if(s.way==="film"&&!P.auto&&st.k==="beat")return;setTimeout(next,ST_RULES.gap_s*1000)};
  s.word=0;stLog(s,st.k,st.i!=null?P.beats[st.i].id:"");
  if(st.k==="kind"){var kt=P.kind_text||TXT(P.kind_line);stCap(s,{text:kt});stSay(s,kt,after);return}
  if(st.k==="hook"){var b0=P.beats[0];if(b0&&b0.where&&!b0.find)stLight(s,b0.where.box,b0.where.place,true);stCap(s,{text:P.hook,hook:true});stSay(s,P.hook,after);return}
  if(st.k==="find"){stFind(s,P.beats[st.i],next);return}
  if(st.k==="beat"){stBeat(s,P.beats[st.i],after);return}
  if(st.k==="end"){stEnd(s,after,next);return}
  if(st.k==="look"){stLook(s);return}}
/* the guide says a line (its words follow in the caption), then cb */
function stSay(s,text,cb,recipe){if(!text){if(cb)cb();return}s.said.push(text);say(text,function(i){s.word=i;stCapWord(s)},function(){if(cb)cb()},recipe?{recipe:recipe}:undefined)}
/* a beat: its When on the wall's clock, its target lit, its use (or the show's part) fired, the guide pointing, its line (and a cameo's,
   then the guide's after it), "people say" said once a story before its first disputed beat (a cameo's own after-line says it already) */
function stBeat(s,b,after){s.seen.push(b.id);if(b.when)stWhen(s,b.when);if(b.where)stLight(s,b.where.box,b.where.place,true);
  // round P10.11: the stop this beat plays at (a story route's place kept for Continue); a link beat (T4) walks the guide along the ledge
  // to its stop, the stop's marker pulsing
  if(b.stop!=null&&b.stop!==s.stop){s.stop=b.stop;emit("story.stop",s,b.stop)}s.linking=b.link||null;
  if(b.media)stMedia(s,b);
  if(b.use)lifeFire(b.use,"a story's beat");if(b.moment){var m=momentById(b.moment.id),st=m&&(m.stills||[]).filter(function(x){return x.key===b.moment.part})[0];if(st)st.uses.forEach(function(u){lifeFire(u,"a story's beat")})}
  if(s.way==="wall")gesturePlay("point",{why:"a story's beat: "+b.id});
  var pre=b.disputed&&!b.cameo&&!s.peopleSaid?TXT("st_people_say_line"):"";if(pre)s.peopleSaid=true;
  // a cameo (F6, call 190 a): the guide wears its prop while the cameo speaks, in the cameo's voice (its recipe), and takes it off for its own
  // line after; a dilemma (F9) asks, then waits for the visitor's pick
  var done=b.choice?function(){if(G.story!==s||s.choiceDone)return;s.choiceDone=true;s.choiceGo=null;stChoice(s,b,after)}:after;if(b.choice){s.choiceDone=false;s.choiceGo=done}
  var line=function(){if(b.cameo&&b.cameo.prop)azPropWear(b.cameo.prop,"story");stCap(s,{beat:b,text:b.line});stSay(s,b.line,function(){if(G.story!==s)return;
    if(b.after){if(G.azProp&&G.azProp.by==="story")azPropOff();stCap(s,{beat:b,text:b.after,after:true});stSay(s,b.after,done)}else done()},b.cameo&&b.cameo.recipe)};
  if(pre){stCap(s,{beat:b,text:pre,pre:true});stSay(s,pre,function(){if(G.story===s)line()})}else line()}
/* round 80 % Stories (P10.11d): a beat's media. A picture (the tile comic's panel, F5, labelled as the app's drawing; or a library
   engraving with its credit) unfolds tile by tile beside its place on the wall, or over the reel's frame in the film. A sound (F8, close
   your eyes): the bed plays under the line, the wall dims (the film: the frame goes dark), the cue "Close your eyes" (Reduce Motion: a
   still cue, no breathing ring); the captions name the sounds */
function stMedia(s,b){var r=mediaRec(b.media);if(!r)return;if(r.kind==="sound"){stEyes(s,b,r);return}if(r.kind!=="picture")return;
  var I=whImg(r.file),ai=r.make&&r.make.how==="generate",lab=ai?TXT("st_drawn"):L(r.credit);s.panel={b:b.id,rec:r.id,I:I,t0:0,ai:ai,lab:lab,n:0,cut:s.plan.cut||s.plan.form==="calm"};stPanelDraw(s)}
function stPanelOff(s){if(s&&s.panel){s.panel=null;stDraw("panel",null,null)}}
/* the panel's place: beside its beat's box on the wall (the side with more room), or over the upper reel frame */
function stPanelDraw(s){var P=s.panel;if(!P)return;var film=s.way==="film"&&!s.looking,W=ph.offsetWidth,w=Math.round(W*(film?0.72:ST_RULES.panel_w));
  var e=stDraw("panel","st-panel"+(film?" st-panel--film":"")+(P.ai?" st-panel--ai":""),'<canvas width="'+w*2+'" height="'+w*2+'" style="width:'+w+'px;height:'+w+'px"></canvas>'+compHtml("badge",{text:P.lab,tone:"soft"}));
  if(!e)return;e.setAttribute("role","img");e.setAttribute("aria-label",P.lab);P.el=e;P.w=w;stPanelPlace(s)}
function stPanelPlace(s){var P=s.panel;if(!P||!P.el)return;var film=s.way==="film"&&!s.looking,W=ph.offsetWidth,H=ph.offsetHeight,e=P.el,w=P.w;
  if(film){e.style.left=Math.round((W-w)/2)+"px";e.style.top=Math.round(H*0.16)+"px";return}
  // beside its place, always whole on the screen and clear of the caption (the place off the screen: the panel on that side, the aim's arrow
  // points on to it)
  var L0=s.lit&&s.lit.box,c=L0?worldToScreen((L0.x0+L0.x1)/2,(L0.y0+L0.y1)/2):{x:W/2,y:H/2},right=c.x<W/2,cl=function(v){return Math.max(12,Math.min(W-w-12,v))},x=right?cl(c.x+24):cl(c.x-w-24),
    cap=ST.el.cap&&ST.el.cap.isConnected?ST.el.cap.offsetTop:H*0.62,h=e.offsetHeight||w+28,top=Math.max(72,Math.min(cap-h-8,c.y-w/2));
  if(c.x<0||c.x>W)x=c.x<0?12:W-w-12;
  e.style.left=Math.round(x)+"px";e.style.top=Math.round(top)+"px";P.side=right?"right":"left"}
/* each frame: the tiles drawn so far, from the place's side (an unfold along the grid); at Calm and Reduce Motion all at once */
function stPanelTick(s,now){var P=s.panel;if(!P||!P.el||!P.I.ok)return;var cv=P.el.querySelector("canvas");if(!cv)return;if(!P.t0)P.t0=now;var N=ST_RULES.panel_tiles,k=P.cut?1:Math.min(1,(now-P.t0)/(ST_RULES.panel_s*1000)),n=Math.round(k*N*N);
  if(n===P.n)return;P.n=n;var c=cv.getContext("2d"),im=P.I.im,cw=cv.width,tw=cw/N,sw=im.naturalWidth/N,sh=im.naturalHeight/N,from=P.side==="left"?N-1:0,order=[];
  for(var y=0;y<N;y++)for(var x=0;x<N;x++)order.push({x:x,y:y,d:Math.abs(x-from)+Math.abs(y-N/2)*0.35});order.sort(function(a,b){return a.d-b.d});
  c.clearRect(0,0,cw,cw);order.slice(0,n).forEach(function(t){c.drawImage(im,t.x*sw,t.y*sh,sw,sh,t.x*tw,t.y*tw,Math.ceil(tw),Math.ceil(tw))});P.done=n>=N*N}
/* close your eyes (F8): the section's bed (its record) under the line, the wall dimmed, the cue; the bed stops at the next step */
function stEyes(s,b,r){stEyesOff(s);s.eyes={b:b.id,rec:r.id,on:false,still:s.plan.cut};stEyesTry(s);
  ph.classList.add("st-eyes");stDraw("eyesdim","st-eyes-dim","");stDraw("eyes","st-eyes-cue"+(s.eyes.still?" st-eyes-cue--still":""),'<span class="st-eyes-cue__ring" aria-hidden="true">'+uiIcon("sound")+'</span><b>'+esc(TXT("st_eyes"))+'</b>');worldKick()}
/* the bed started (its file decoded once: it may take a few frames, the loop tries again) at the bed's level, lower at Calm */
function stEyesTry(s){var E=s.eyes;if(!E||E.on||typeof swStart!=="function")return;var ref="media:"+E.rec,SN=swStart("story_eyes",ref);if(!SN)return;E.on=true;
  try{SN.gn.gain.setTargetAtTime(ST_RULES.eyes_gain*swRecGain(ref)*(motionCalm()?0.6:1),actx.currentTime,0.4)}catch(e){}}
function stEyesOff(s){if(!s||!s.eyes)return;if(typeof swStop==="function")swStop("story_eyes");s.eyes=null;ph.classList.remove("st-eyes");stDraw("eyes",null,null);stDraw("eyesdim",null,null);worldKick()}
/* the one dilemma (F9): its two branches as chips; a pick plays its branch at once, then the join line (what was real), then the story goes
   on; with no pick its first branch plays after ST_RULES.choice_s */
function stChoice(s,b,after){s.choosing={b:b,t0:performance.now(),after:after};stCap(s,{beat:b,text:b.line});clearTimeout(s.choiceT);
  s.choiceT=setTimeout(function(){if(G.story===s&&s.choosing&&s.choosing.b===b)stPick(s,"a","waited")},ST_RULES.choice_s*1000)}
function stPick(s,k,how){var c=s.choosing;if(!c||!c.b.choice[k])return;clearTimeout(s.choiceT);s.choosing=null;var x=Object.assign({},c.b.choice[k],{stop:c.b.stop});s.chose={beat:c.b.id,pick:k,id:x.id,how:how};stLog(s,"chose",k+" "+x.id+" ("+how+")");emit("story.chose",s.chose);
  stopSpeech();stBeat(s,x,function(){if(G.story!==s)return;var j=c.b.choice.join;if(!j){c.after();return}stCap(s,{beat:c.b,text:j});stSay(s,j,c.after)})}
/* the guide on the wall for a story that walks (its plan has stops): on the ledge by its stop, walking to the next at a link beat (T4;
   mascot/walk.js azWallStand: Reduce Motion and Calm's travel, he appears there); the figure by the guide button steps aside meanwhile.
   Mascot Off: none */
function stGuideTick(s){var on=s.way==="wall"&&!s.looking&&!s.done&&s.plan.stops&&s.plan.stops.length>1&&guideSetting("mascot")!==false;ph.classList.toggle("st-walking",!!on);
  if(!on){if(s.walker){azWallOff();s.walker=false}return}var id=s.linking||s.plan.stops[Math.max(0,s.stop)],p=placeById(id);if(!p)return;
  var P=worldToScreen(p.pos.x,p.pos.y),W=ph.offsetWidth,H=ph.offsetHeight,g=typeof wtAzuSize==="function"?wtAzuSize():ST_RULES.guide_pt,to={x:Math.max(g/2+8,Math.min(W-g/2-8,P.behind?W/2:P.x)),y:Math.max(g*2,Math.min(H*0.55,P.behind?H/2:P.y+g*0.4))},first=!s.walker;
  s.walker=true;azWallStand(to,g,first,null,!first)}
/* the When of a beat (B1): the years sweep to its stop (Reduce Motion: a cut), then its zoom stop (the scene's still); none: a zoom open closes */
function stWhen(s,w){var TS=timeState(),z=function(){if(w.zoom)setZoom(w.zoom.id,w.zoom.v,"story");else if(timeState().zoom)setZoom(null,0,"story")};
  if(TS.zoom&&(!w.zoom||TS.zoom.id!==w.zoom.id))setZoom(null,0,"story");if(Math.abs(TS.years-w.v)<0.01){z();return}
  if(s.plan.cut){setTime("years",w.v,"story");z();return}timeGlide(w.v,"story",z)}
/* a beat's target lit (the tour's spotlight, world.told), the film framing it */
function stLight(s,box,place,frame){s.lit={box:box,place:place};s.litT0=performance.now();if(s.way==="film"&&frame!==false)stFrame(s,box);worldKick()}
on("world.placeTime",function(p){var s=G.story;if(s&&s.way==="film"&&!s.looking&&(!s.lit||s.lit.place!==p.id))return{a:0}});
on("world.told",function(){var s=G.story;if(s&&s.eyes&&!s.done)return{id:"",box:{x0:0,y0:0,x1:0,y1:0},k:1,dim:true};if(!s||!s.lit||s.done)return;var now=performance.now(),k=Math.min(1,(now-s.litT0)/400);
  if(s.linking&&motionOf("ambient loop")==="play"&&!motionCalm())k*=0.72+0.28*Math.cos((now-s.litT0)/1000*2*Math.PI/ST_RULES.pulse_s);return{id:s.lit.place||"",box:s.lit.box,k:k,dim:true}});

/* ----- the film's frame: upright 9:16, the beat's detail, a glide by pan and zoom ----- */
/* the frame {cx, cy, span} that holds a box in the 9:16 frame, no closer than the plan's zoom allows */
function stFrameOf(s,b){var pl=D.wall.plane,W=ph.offsetWidth,H=Math.min(ph.offsetHeight,W*ST_RULES.ratio),bw=(b.x1-b.x0)*ST_RULES.margin,bh=(b.y1-b.y0)*ST_RULES.margin,
    wl=curWall(),k0=Math.max(W/wl.w,ph.offsetHeight/wl.h),rest=W*pl.w/(wl.w*k0),span=Math.max(bw,bh*W/H,rest/s.plan.zoom_max);
  span=Math.min(pl.w,span);return{cx:(b.x0+b.x1)/2,cy:(b.y0+b.y1)/2+ST_RULES.lift*H*span/W,span:span}}
function stFrame(s,box){var to=stFrameOf(s,box),from=s.fr||to;s.glide={from:from,to:to,t0:performance.now(),d:s.plan.cut||!s.fr?0:ST_RULES.glide_s*1000};s.fr=to}
/* one loop while a story plays: the film's frame, the aim target and its arrow, the find's hold, the reel's segments */
function stLoop(){if(ST.raf)return;(function f(){ST.raf=0;var s=G.story;if(!s){stClearAll();return}var now=performance.now();
  if(s.way==="film"&&s.glide&&!s.looking){var g=s.glide,k=g.d?Math.min(1,(now-g.t0)/g.d):1,e=1-Math.pow(1-k,3),A=g.from,B=g.to,d=s.plan.form==="full"?1-ST_RULES.drift*Math.min(1,(now-g.t0)/12000):1;
    wchFilmPut({cx:A.cx+(B.cx-A.cx)*e,cy:A.cy+(B.cy-A.cy)*e,span:(A.span+(B.span-A.span)*e)*d})}
  if(s.lit&&(s.way==="wall"||s.looking)){var b=s.lit.box,P=worldToScreen((b.x0+b.x1)/2,(b.y0+b.y1)/2),W=ph.offsetWidth,H=ph.offsetHeight,mid=!P.behind&&Math.abs(P.x-W/2)<W*0.3&&Math.abs(P.y-H/2)<H*0.3;
    aimTargetAt(P,false);s.aimOn=mid}else aimTargetClear();
  if(s.find)stFindTick(s,now);stGuideTick(s);if(s.panel){if(s.way==="wall"&&!s.looking)stPanelPlace(s);stPanelTick(s,now)}if(s.eyes&&!s.eyes.on)stEyesTry(s);
  if(s.way==="film"&&!s.looking)stSegs(s,now);
  ST.raf=requestAnimationFrame(f)})()}
function stClearAll(){Object.keys(ST.el).forEach(function(k){if(ST.el[k])ST.el[k].remove();ST.el[k]=null});aimTargetClear();ph.classList.remove("st-filming")}
function stEl(k,cls){var e=ST.el[k];if(e&&e.isConnected)return e;e=ST.el[k]=document.createElement("div");e.className=cls;ph.appendChild(e);return e}
function stDraw(k,cls,html){if(html==null){if(ST.el[k]){ST.el[k].remove();ST.el[k]=null}return null}var e=stEl(k,cls);e.className=cls;if(e._h!==html){e.innerHTML=html;e._h=html}return e}

/* ----- the caption (the wall: a card above the action bar; the film: under the frame's picture) ----- */
/* the kind label: the Reconstruction label's story variant; its tap opens How we know */
function stKindHtml(s){return compHtml("recon",{story:s.id,kind:s.plan.kind})}
function stBig(){return["l","xl"].indexOf(profileNow().text)>=0}
/* the caption for what is said now: o {text, beat, hook, pre, after}; text L's captions page by the word being said */
function stCap(s,o){s.cap=o;s.word=0;s.capPages=storyCaptions(o.text||"",stBig()?STORY_RULES.text_l_chars:STORY_RULES.reel_chars);stCapDraw(s)}
function stCapWord(s){if(s.capPages&&s.capPages.length>1)stCapDraw(s)}
function stCapDraw(s){var o=s.cap||{},b=o.beat,P=s.plan,film=s.way==="film"&&!s.looking,pg=s.capPages||[],n=0,k=0;pg.some(function(c,i){n+=(c.match(/\S+/g)||[]).length;k=i;return s.word<n});
  var cam=b&&b.cameo&&!o.after&&!o.pre?'<div class="st-cameo">'+(b.cameo.prop?'<span class="st-guide" aria-hidden="true">'+mascotStill()+'</span>':"")+'<span class="st-cameo__who"><b>'+esc(b.cameo.who)+'</b><i>'+esc(b.cameo.quote==="as_said"?TXT("st_as_said"):b.cameo.source)+'</i></span></div>':"",
    tags=(b&&b.disputed?compHtml("badge",{text:TXT("st_people_say"),tone:"soft"}):"")+(o.verdict?compHtml("badge",{text:o.verdict,tone:o.right?"correct":"soft"})+(o.stars?'<span class="st-stars" aria-hidden="true">★★★</span>':""):"")+(s.added&&s.addedOn?compHtml("badge",{text:TXT("st_added"),tone:"soft"}):""),
    ch=function(w,k,ic,x){return compHtml("chip",{label:TXT(w),icon:ic,kind:"suggestion",attrs:' data-st="'+k+'"'+(x||"")})},
    acts=s.myth?compHtml("chip",{label:TXT("st_myth"),kind:"suggestion",attrs:' data-st="myth" data-pick="myth"'})+compHtml("chip",{label:TXT("st_fact"),kind:"suggestion",attrs:' data-st="myth" data-pick="fact"'}):s.choosing&&s.choosing.b===b?compHtml("chip",{label:b.choice.a.pick,icon:"next",kind:"suggestion",attrs:' data-st="pick" data-pick="a"'})+compHtml("chip",{label:b.choice.b.pick,icon:"next",kind:"suggestion",attrs:' data-st="pick" data-pick="b"'}):s.looking?(s.other?ch("st_another","another","bookOpen",' data-story="'+esc(s.other)+'"'):"")+ch("st_back","back","scan"):s.offer?ch("st_fill_yes","yes","sparkles")+ch("ws_not_now","no"):
      film?"":ch("st_next","next","next")+compHtml("iconButton",{icon:"close",size:"s",aria:TXT("close"),attrs:' data-st="stop"'}),
    who='<span class="st-cap__who">'+esc(b&&b.cameo&&!o.after&&!o.pre?b.cameo.who:mascotName())+'</span>';
  var html='<div class="st-cap__top">'+pipe("st.capTop","",s,b)+stKindHtml(s)+tags+(film?"":'<span class="st-cap__name">'+esc(P.name||"")+'</span>')+'</div>'+cam+'<p class="st-cap__line">'+who+esc(pg[k]||o.text||"")+'</p>'+(o.hint?'<p class="st-cap__hint">'+esc(o.hint)+'</p>':"")+(b&&b.sounds&&!o.after&&!o.pre&&s.eyes?'<p class="st-cap__hint st-cap__sounds">'+esc(b.sounds)+'</p>':"")+
    (acts?'<div class="st-cap__acts">'+acts+'</div>':"");
  if(film){stReel(s);var r=ST.el.reel;if(!r)return;var c=r.querySelector(".st-reel__cap");if(c&&c._h!==html){c.innerHTML=html;c._h=html}stDraw("cap",null,null);return}
  var e=stDraw("cap","st-cap"+(stBig()?" st-cap--big":"")+(s.looking?" st-cap--look":""),html);stPlaceCap(e)}
/* above the action bar, clear of the guide's ledge */
function stPlaceCap(e){if(!e)return;var lo=[".gbtn-wrap",".mainc .mn-bar"].map(function(q){var x=ph.querySelector(q);return x&&x.getClientRects().length?x.offsetTop:ph.offsetHeight});e.style.bottom=(ph.offsetHeight-Math.min.apply(null,lo)+8)+"px"}
/* the reel: the letterbox, the segments, the head (the story's name, ×), the caption box */
function stReel(s){var e=ST.el.reel;if(e&&e.isConnected)return e;e=stEl("reel","st-reel"+(s.plan.form==="reduced"?" st-reel--cut":""));e.setAttribute("role","region");e.setAttribute("aria-label",s.plan.name||"");
  var W=ph.offsetWidth,H=Math.min(ph.offsetHeight,W*ST_RULES.ratio);e.style.setProperty("--st-band",Math.max(0,(ph.offsetHeight-H)/2)+"px");
  e.innerHTML='<div class="st-reel__band"></div><div class="st-reel__frame"><div class="st-reel__segs">'+s.plan.beats.map(function(){return'<i><b></b></i>'}).join("")+'</div>'+
    '<div class="st-reel__head"><b>'+esc(s.plan.name||"")+'</b>'+compHtml("iconButton",{icon:"close",size:"s",aria:TXT("close"),attrs:' data-st="stop"'})+'</div><div class="st-reel__cap"></div></div><div class="st-reel__band"></div>';return e}
/* the segments: the beats before full, the one playing filling by its time */
function stSegs(s,now){var e=ST.el.reel;if(!e)return;var st=s.steps[s.step]||{},cur=st.i==null?(st.k==="end"?s.plan.beats.length:-1):st.i,segs=e.querySelectorAll(".st-reel__segs b"),b=s.plan.beats[cur],d=b?(b.t1-b.t0)*1000:1;
  if(s.lastSeg!==cur){s.lastSeg=cur;s.beatT0=now}
  [].forEach.call(segs,function(x,i){var v=i<cur?1:i>cur?0:Math.min(1,(now-(s.beatT0||now))/Math.max(1,d));x.style.setProperty("--st-k",v.toFixed(3))})}

/* ----- the find: aim and hold (the film: a tap on the picture), its ladder ----- */
function stFind(s,b,next,text){var f=b.find,w=b.where;s.find={b:b,t0:performance.now(),held:0,said:0,done:false,next:next,box:w&&w.box,hint:f.hint?storyWord(f.hint,stCtx()):TXT("st_find_hint")};
  // the hook asked the question; the target waits unlit until it is found, or shown
  s.lit=null;if(s.way==="film"&&F0box(s))stFrame(s,F0box(s));stCap(s,{text:text||s.plan.hook,hook:true,hint:s.way==="film"?TXT("st_find_tap"):""})}
/* the find's box grown by its margin (the film frames it wide, so the visitor still has to look) */
function F0box(s){var b=s.find&&s.find.box;if(!b)return null;var m=ST_RULES.find_margin,cx=(b.x0+b.x1)/2,cy=(b.y0+b.y1)/2,w=(b.x1-b.x0)*m/2,h=(b.y1-b.y0)*m/2;return{x0:cx-w,y0:cy-h,x1:cx+w,y1:cy+h}}
function stFindTick(s,now){var F=s.find;if(!F||F.done||!F.box)return;var t=(now-F.t0)/1000,b=F.box;
  if(s.way==="wall"){var P=worldToScreen((b.x0+b.x1)/2,(b.y0+b.y1)/2),Q0=worldToScreen(b.x0,b.y0),Q1=worldToScreen(b.x1,b.y1),W=ph.offsetWidth,H=ph.offsetHeight,
      // round 80 % Stories: in the middle of the view: its centre across, and its box reaching into the middle band (a find at the wall's foot,
      // the river's ships, counts when the phone is turned down to it)
      mid=!P.behind&&Math.abs(P.x-W/2)<W*0.3&&(Math.abs(P.y-H/2)<H*0.3||Math.min(Q0.y,Q1.y)<H*0.8&&Math.max(Q0.y,Q1.y)>H*0.2);
    if(mid){if(!F.held)F.held=now;if(now-F.held>=STORY_RULES.find_hold_s*1000){stFound(s,"held");return}}else F.held=0}
  if(F.said<1&&t>=ST_RULES.hint_s){F.said=1;stCap(s,{text:F.hint,hook:true});stSay(s,F.hint)}
  if(F.said<2&&t>=ST_RULES.show_s){F.said=2;stLight(s,F.box,F.b.where.place,true);stCap(s,{text:TXT("st_find_show"),hook:true});stSay(s,TXT("st_find_show"),function(){stFound(s,"shown")})}}
function stFound(s,how){var F=s.find;if(!F||F.done)return;F.done=true;F.how=how;s.find=null;stLog(s,"found",how);s.found=how;feedback("found");if(F.next)F.next()}

/* ----- the end and Look up ----- */
function stEnd(s,after,next){var E=s.plan.end;
  // (round Time, part 3, J3) the quiet (no words, the wall as the last beat left it), then the line as the wall reaches its stop
  if(E.kind==="quiet"){stCap(s,{text:""});stLog(s,"quiet",STORY_RULES.quiet_s+" s");clearTimeout(s.quietT);s.quietT=setTimeout(function(){if(G.story!==s)return;if(E.when){var w=storyBeatWhen({when:E.when});if(w)stWhen(s,w)}stLog(s,"after the quiet",E.line);
    stCap(s,{text:E.line});stSay(s,E.line,after)},STORY_RULES.quiet_s*1000);return}
  stCap(s,{text:E.line});
  // round P10.11: a callback finds an earlier beat's thing again (S5: Tomé's ship on the river), then Fun tells it back
  if(E.kind==="callback"){var tell=function(){if(G.story!==s)return;if(E.tell){stCap(s,{text:E.tell});stSay(s,E.tell,after)}else after()};
    stSay(s,E.line,function(){if(G.story!==s)return;if(!E.find){tell();return}stFind(s,{id:"end",find:{part:"end",hint:s.sto.end&&s.sto.end.hint},where:E.find},tell,E.line)});return}
  if(E.kind==="offer"){stSay(s,E.line,function(){if(G.story!==s)return;s.offer={t0:performance.now()};stOfferChips(s,next)});return}
  // round 80 % Stories (F10 a): myth or fact: the claim, Myth · Fact (no pick in ST_RULES.choice_s: the verdict told anyway), the verdict
  // (Fun: stars for a right one), then its find (F11) and Fun's tell it back with the Reader's line
  if(E.kind==="myth"){stSay(s,E.line,function(){if(G.story!==s)return;s.myth={t0:performance.now(),after:after};stCapDraw(s);clearTimeout(s.mythT);s.mythT=setTimeout(function(){if(G.story===s&&s.myth)stMyth(s,"","waited")},ST_RULES.choice_s*1000)});return}
  if(E.kind==="told"||E.kind==="tellback"){stSay(s,E.line,function(){if(G.story===s)stTell(s,after)});return}
  stSay(s,E.line,function(){if(G.story!==s)return;if(E.kind==="question"&&E.answer){stCap(s,{text:TXT("st_answer")+": "+E.answer});setTimeout(after,ST_RULES.answer_s*1000)}else after()})}
/* the visitor's pick (myth | fact; "" when none came): the verdict, then the find, then Fun's tell it back */
function stMyth(s,pick,how){var M=s.myth,E=s.plan.end;if(!M)return;clearTimeout(s.mythT);s.myth=null;var right=!!pick&&pick===E.verdict,fun=s.plan.aud==="fun",vw=TXT(E.verdict==="fact"?"st_fact":"st_myth");
  s.mythPick={pick:pick,right:right,how:how};stLog(s,"myth",(pick||"none")+" ("+how+")"+(right?" right":""));emit("story.myth",s.mythPick);if(pick)feedback(right?"success":"tap");
  stCap(s,{text:E.answer,verdict:pick?TXT(right?"st_myth_right":"st_myth_wrong")+" · "+vw:vw,right:right,stars:fun&&right});
  stSay(s,E.answer,function(){if(G.story!==s)return;var go=function(){if(G.story===s)stTell(s,M.after)};if(!E.find){go();return}
    stCap(s,{text:E.find_line});stSay(s,E.find_line,function(){if(G.story!==s)return;stFind(s,{id:"end",find:{part:"end",hint:s.sto.end&&s.sto.end.hint},where:E.find},go,E.find_line)})})}
/* Fun's tell it back (the Reader's For the grown-up line under it), then the end goes on */
function stTell(s,after){var E=s.plan.end;if(!E.tell){after();return}stCap(s,{text:E.tell,hint:E.reader});stSay(s,E.tell,after)}
/* the end's offer: Yes (its use plays, labelled the app's addition) · Not now; it folds by itself */
function stOfferChips(s,next){s.offerNext=next;stCapDraw(s);s.offerT=setTimeout(function(){if(G.story===s&&s.offer){stLog(s,"offer","folded");s.offer=null;next()}},ST_RULES.fold_s*1000)}
function stOfferAnswer(s,yes){var o=s.plan.end.offer||{};clearTimeout(s.offerT);s.offer=null;stLog(s,"offer",yes?"yes":"no");
  if(!yes){s.offerNext();return}s.added=o.use||"";s.addedOn=true;if(o.use)lifeFire(o.use,"a story's end offer");var w=o.use?storyUseWhere(o.use):null;if(w&&w.box)stLight(s,w.box,w.place,true);
  stCap(s,{text:TXT("st_added")});setTimeout(function(){if(G.story===s){s.addedOn=false;s.offerNext()}},ST_RULES.added_s*1000)}
/* Look up: the film gives the wall back (the camera's pose), the aim target on the story's last place, the line; then Another story here ·
   Back to the wall (nothing plays by itself) */
function stLook(s){var P=s.plan,last=P.beats.filter(function(b){return b.where}).slice(-1)[0];s.looking=true;stDraw("reel",null,null);ph.classList.remove("st-filming");
  if(s.pose){var q=s.pose;ui.camX=q.x;ui.camY=q.y;ui.camZoom=q.z;camTurn(q.yaw,q.pitch,q.roll);camPaint();camLayer()}
  if(last)stLight(s,last.where.box,last.where.place,false);var line=P.look||TXT("st_look_line"),other=stAnother(s);s.other=other;
  stCap(s,{text:line});
  stPanelOff(s);stEyesOff(s);stLog(s,"look up",other||"");emit("story.heard",{id:s.id,end:s.plan.end.kind});stSay(s,line,function(){if(other&&G.story===s)stSay(s,TXT("st_another_line"))})}
/* another story at the place the story ends on (none: no chip) */
function stAnother(s){var last=s.plan.beats.filter(function(b){return b.where&&b.where.place}).slice(-1)[0],pid=last&&last.where.place;if(!pid)return"";
  var o=storyList().filter(function(x){return x.id!==s.id&&storyPlaces(x).indexOf(pid)>=0})[0];return o?o.id:""}
/* the story ends (its end, Back to the wall, ×, another story): the wall home, its time home, the camera given back */
function storyEnd(why){var s=G.story;if(!s)return;G.story=null;s.done=true;stopSpeech();clearTimeout(s.offerT);clearTimeout(s.choiceT);clearTimeout(s.mythT);stPanelOff(s);stEyesOff(s);if(G.azProp&&G.azProp.by==="story")azPropOff();if(s.walker){azWallOff();s.walker=false}ph.classList.remove("st-walking");if(s.pose&&!s.looking){var q=s.pose;ui.camX=q.x;ui.camY=q.y;ui.camZoom=q.z;camTurn(q.yaw,q.pitch,q.roll)}
  if(timeState().zoom)setZoom(null,0,"story");if(timeAway())timeHome("story");stClearAll();stLog(s,"end",why);
  G.storyLast={id:s.id,way:s.way,plan:{len:s.plan.len,aud:s.plan.aud,form:s.plan.form,kind:s.plan.kind,beats:s.plan.beats.map(function(b){return b.id}),len_s:s.plan.len_s},seen:s.seen,said:s.said,
    log:s.log.map(function(x){return x.what+(x.why?" "+x.why:"")}),found:s.found||"",myth:s.mythPick||null,end:s.plan.end.kind,added:s.added||"",other:s.other||"",why:why,route:s.route||"",stop:s.stop,stops:s.plan.stops||[],chose:s.chose};
  emit("story.ended",G.storyLast);camPaint();camLayer();worldKick()}

/* ----- the taps: the reel moves forward (the tap always wins), Next, ×, the end's chips, the find's tap ----- */
ph.addEventListener("click",function(e){var s=G.story,t=e.target.closest&&e.target.closest("[data-st],[data-storyhow],.st-reel");if(!t)return;
  if(t.dataset.storyhow!=null){e.preventDefault();e.stopPropagation();feedback("tap");stHow(t.dataset.storyhow);return}
  if(!s)return;e.preventDefault();e.stopPropagation();feedback("tap");var k=t.dataset.st;s.taps++;
  if(k==="stop"||k==="back"){storyEnd(k==="back"?"back to the wall":"stopped");return}
  if(k==="another"){storyPlay(t.dataset.story,{way:s.way,by:"another story"});return}
  if(k==="yes"||k==="no"){if(s.offer)stOfferAnswer(s,k==="yes");return}
  if(k==="pick"){if(s.choosing)stPick(s,t.dataset.pick,"tapped");return}
  if(k==="myth"){if(s.myth)stMyth(s,t.dataset.pick,"tapped");return}
  if(s.myth){stLog(s,"tap","to the verdict");stopSpeech();stMyth(s,"","skipped");return}
  // Next during the dilemma's question goes to its two picks (a dilemma is never skipped)
  if(s.choiceGo&&!s.choiceDone){stLog(s,"tap","to the dilemma");stopSpeech();s.choiceGo();return}
  if(s.find&&s.way==="film"){var b=s.find.box,r=ph.getBoundingClientRect(),q=r.width/ph.offsetWidth,W=worldFromScreen((e.clientX-r.left)/q,(e.clientY-r.top)/q),m=8;
    if(W.x>=b.x0-m&&W.x<=b.x1+m&&W.y>=b.y0-m&&W.y<=b.y1+m)stFound(s,"tapped");return}
  if(k==="next"||!k){var st=s.steps[s.step];if(!st||st.k==="look"||s.offer||s.choosing)return;stLog(s,"tap","forward");stGo(s.step+1)}},true);
/* How we know (the kind label's tap): the kind and how sure, the sources, "people say" and a cameo's label */
function stHow(id){var sto=storyOf(id);if(!sto)return;var c=stCtx(),P=storyPlan(sto,c),src=(sto.sources||[]).map(function(x){return'<li><b>'+esc(x.by)+'</b> · '+esc(storyWord(x.title,c))+'</li>'}).join("");
  var e=stDraw("how","st-how",'<div class="st-how__head"><b>'+esc(TXT("howknow_title"))+'</b>'+compHtml("iconButton",{icon:"close",size:"s",aria:TXT("close"),attrs:' data-sthow="close"'})+'</div>'+
    '<p>'+compHtml("recon",{kind:sto.kind,inert:true})+' '+esc(TXT("st_sure_"+(sto.sure||"medium")))+'</p>'+(src?'<p class="st-how__sub">'+esc(TXT("st_sources"))+'</p><ul>'+src+'</ul>':"")+
    (P.beats.some(function(b){return b.disputed})?'<p>'+compHtml("badge",{text:TXT("st_people_say"),tone:"soft"})+' '+esc(TXT("st_people_say_line"))+'</p>':"")+
    (P.beats.some(function(b){return b.cameo&&b.cameo.quote==="as_said"})?'<p><i>'+esc(TXT("st_as_said"))+'</i></p>':""));if(e)e.setAttribute("role","dialog")}
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest('[data-sthow="close"]');if(!t)return;e.preventDefault();e.stopPropagation();stDraw("how",null,null)},true);

/* ----- the ways in ----- */
/* the card's Story block: ▶ Watch (the film) and Tell it on the wall (with the camera) under its preview; zero clicks to a reel */
on("story.preview",function(h,b){var pt=ui.m&&ui.m.poi||"painting",sto=storyOf("card:"+pt);if(!sto||!sto.beats.length)return h;
  return h+'<div class="st-acts">'+compHtml("button",{label:TXT("st_watch"),icon:"play",kind:"tonal",size:"s",attrs:' data-stplay="film|card:'+esc(pt)+'"'})+
    (cameraOn()?compHtml("button",{label:TXT("st_onwall"),icon:"scan",kind:"tonal",size:"s",attrs:' data-stplay="wall|card:'+esc(pt)+'"'}):"")+'</div>'});
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-stplay]");if(!t)return;e.preventDefault();e.stopPropagation();feedback("tap");var q=t.dataset.stplay.split("|");
  if(G.story&&G.story.id===q[1])return;storyPlay(q[1],{way:q[0],by:"the card"})},true);
/* the ✦ menu: a story here (the storied place nearest the middle of the view) */
function storyHere(){if(!worldOn())return null;var c=worldFromScreen(ph.offsetWidth/2,ph.offsetHeight/2),best=null;storyList().forEach(function(x){storyPlaces(x).forEach(function(id){var p=placeById(id);if(!p)return;var d=Math.hypot(p.pos.x-c.x,p.pos.y-c.y);if(!best||d<best.d)best={d:d,sto:x,place:id}})});return best}
on("gb.items",function(out){if(ui.stop!=="closed"||G.on||G.scene||G.story||!storyHere())return out;var i=out.indexOf("time");out=out.slice();out.splice(i>=0?i:out.length,0,"story");return out});
on("gb.item",function(k){if(k!=="story")return;var h=storyHere();return h?{title:TXT("st_menu"),line:storyWord(h.sto.name,stCtx())||L(placeById(h.place).name),icon:"bookOpen"}:undefined});
on("gb.go",function(k){if(k!=="story")return;var h=storyHere();if(h)storyPlay(h.sto.id,{by:"the ✦ menu"});return true});
/* the finale (Expert, after the quake's acts): Tell me the story, in the time control's acts after the scene */
function stFinaleStory(){var sc=G.scene&&G.scene.sc;if(!sc||!ui.tc||ui.tc.host!=="journey"||audienceNow()!=="expert")return null;
  return storyList().filter(function(x){return storyReach(x).some(function(r){return r.kind==="finale"&&r.scene===sc.id})})[0]||null}
on("tc.acts",function(h){var sto=stFinaleStory();return sto?h+compHtml("chip",{label:TXT("st_finale"),icon:"bookOpen",kind:"suggestion",attrs:' data-stfinale="'+esc(sto.id)+'"'}):h});
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-stfinale]");if(!t)return;e.preventDefault();e.stopPropagation();feedback("tap");storyPlay(t.dataset.stfinale,{by:"the finale"})},true);
/* the guide's offer (P7): a story's first place held in the middle of the view (route-ambient.js's look, 12 s), asked through the one owner of
   the unprompted offers (amb.woke: world/story-shelf.js, after the one pace) once a visit a story; Tell me · Not now, folding by itself */
function stOfferAsk(h){unpromptedAfter("story.offer","shown");var line=fmt(TXT("st_offer"),storyWord(h.sto.name,stCtx())),id=h.sto.id;
  var e=stDraw("ask","st-ask",'<p>'+esc(line)+'</p><div class="st-ask__acts">'+compHtml("chip",{label:TXT("st_offer_yes"),icon:"play",kind:"suggestion",attrs:' data-stask="yes"'})+compHtml("chip",{label:TXT("ws_not_now"),kind:"suggestion",attrs:' data-stask="no"'})+'</div>');stPlaceCap(e);
  e.dataset.story=id;say(line,function(){},function(){});ST.askT=setTimeout(function(){if(ST.el.ask){stDraw("ask",null,null);unpromptedAfter("story.offer","ignored")}},UNPROMPTED_PACE.offer.fold_s*1000)}
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-stask]");if(!t)return;e.preventDefault();e.stopPropagation();feedback("tap");var a=ST.el.ask,id=a&&a.dataset.story;clearTimeout(ST.askT);stDraw("ask",null,null);
  if(t.dataset.stask==="yes"){unpromptedAfter("story.offer","taken");if(id)storyPlay(id,{by:"the guide's offer"})}else unpromptedAfter("story.offer","notnow")},true);
ST.iv=0;
on("screenChanged",function(){if(G.story&&(ui.view!=="main"||ui.stop!=="closed"))storyEnd("another screen")});


/* ----- the voice registry: the story words said, and each story's lines (each audience) ----- */
on("voice.lines",function(V){var O="world/story-show";V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";
  [["st_kind_legend_line","a legend's opening"],["st_kind_imagined_line","an imagined story's opening"],["st_people_say_line","people say"],["st_look_line","Look up"],["st_another_line","another story here"],["st_offer","the offer at a place ({0} its story)"],
    ["st_find_hint","a find's hint"],["st_find_show","a find shown"]].forEach(function(x){V.add(O,"Stories · "+x[1]+who,V.tx(x[0]))});
  storyList().forEach(function(sto){var c={lang:V.lang,aud:a},nm=storyWord(sto.name,c)||sto.id,add=function(lab,w){var t=storyWord(w,c);if(t)V.add(O,"Story · "+nm+" · "+lab+who,t)};
    // round P10.11: a story's own kind line; a cameo's line in its cameo voice (Q5: its recipe, rendered by the Architect); a dilemma's join;
    // a callback's hint and Fun's tell it back
    add("its kind line",sto.kind_line);add("its hook",sto.hook);(sto.beats||[]).forEach(function(b){var t=storyBeatLine(b,c),rc=storyCameoRecipe(b.teller);
      if(t)V.add(O,"Story · "+nm+" · beat "+b.id+(rc?", the cameo: "+storyWord(b.teller.who,c)+" ("+VOICE_RECIPES[rc].name+")":"")+who,t,undefined,rc);
      if(b.after)add("beat "+b.id+", after",b.after);if(b.find&&b.find.hint)add("beat "+b.id+", the hint",b.find.hint);if(b.choice)add("beat "+b.id+", the dilemma's join",b.choice.join)});
    var E=sto.end||{};add("its end",E.line);add("its end, the hint",E.hint);if(a==="fun")add("its end, tell it back",E.tell);add("Look up",E.look);
    // round 80 % Stories: myth or fact's verdict, its find's line; the weave's tease, gist and callback (world/story-weave.js says them)
    if(E.kind==="myth")add("its end, the verdict",E.answer);add("its end, the find",E.find_line);add("the weave: its tease",sto.tease);add("the weave: its payoff",sto.gist);add("the weave: its callback",sto.callback)})})});
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("story.offer",{cls:"offer",kind:"ambient",priority:25,pace:"offer",el:".st-ask",name:"A story offer at a place held in view",node:"6.2",unity:"StoryOfferRule"});
