/* Azu's face: its moods (each step's, a Solemn point's) and the mouth by the letters, shown by the 3D model's mouth morphs (mascot/azu3d.js's
   visemes; mascot/mouth.js moves the same morphs by Azure's curves or the loudness). Unity: the mascot's blend shapes, set by viseme. */
D.guide.lips=true;D.guide.moods=true;ui.m=ui.m||{};D.poi.solemn=false;
var MOODS={smile:"Smile",big:"Delighted",surprised:"Surprised",thinking:"Thinking",serious:"Serious"};
/* the mouth's one entry for a shape (a letter's: A, E, O, M; a mood's rest: big, surprised, serious, thinking, rest; chew): the model's
   Open, Wide and Round morphs ease to it */
function azMouth(shape){Azu3D.viseme(shape)}
function azMood(){var st=D.tour.guideSteps[G.i];if(!D.guide.moods)return"smile";var mo=firstAnswer("azMood.answer");if(mo)return mo;if(D.poi.solemn)return st&&st.mood==="big"?"smile":(st&&st.mood==="surprised"?"thinking":"serious");return(st&&st.mood)||"smile"}
function restShape(md){return{big:"big",serious:"serious",surprised:"surprised",thinking:"thinking"}[md]||"rest"}
/* the demo point's moods: the loss in 1755 is serious, the fun fact surprising, the quiz thoughtful, the end delighted */
(function(){var md={g1:"serious",g2:"surprised",g7:"serious",g9:"thinking",g10:"big"};D.tour.guideSteps.forEach(function(s){if(md[s.id])s.mood=md[s.id]})})();
/* the guide's Azu takes the step's mood: its mouth rests in the mood's shape (a delighted smile open, a surprise round) */
function azApply(){var m=ph.querySelector(".mascot");if(!m)return;var md=azMood();m.dataset.mood=md;m.classList.toggle("lively",guideLife()==="lively");if(!G.lipT)azMouth(restShape(md))}
/* the mouth follows the words: each word's letters give 1-3 shapes over the word's time (the voice's own visemes in the app) */
function shapesOf(w){var out=[],m={a:"A",á:"A",à:"A",ã:"A",â:"A",e:"E",é:"E",ê:"E",i:"E",í:"E",o:"O",ó:"O",ô:"O",õ:"O",u:"O",ú:"O",m:"M",b:"M",p:"M"};
  String(w).toLowerCase().replace(/[^\p{L}]/gu,"").split("").forEach(function(c){var s=m[c];if(s&&out[out.length-1]!==s)out.push(s)});if(!out.length)out.push("E");
  if(out.length>3)out=[out[0],out[Math.floor(out.length/2)],out[out.length-1]];return out}
on("markWord.after",function(k){if(!D.guide.lips||motionOf("mascot")!=="play"||!G.words[k])return;if(!ph.querySelector(".mascot"))return;
  (G.lipT||[]).forEach(clearTimeout);var sh=shapesOf(G.words[k].w),dur=Math.max(120,wordMs(k)),per=dur/(sh.length+.6);
  G.lipT=sh.map(function(s,i){return setTimeout(function(){azMouth(s)},i*per)}).concat([setTimeout(function(){G.lipT=null;azMouth(restShape(azMood()))},sh.length*per)])});
on("renderGuide.after",function(){var m=ph.querySelector(".mascot");if(!m)return;m.setAttribute("role","button");m.setAttribute("aria-label",TXT("mascot_name"));m.tabIndex=-1;azApply()});
on("stopTour.before",function(){(G.lipT||[]).forEach(clearTimeout);G.lipT=null});

/* Editor: Guide tab > Mascot gets its mouth and moods; Places › Guide script gets Solemn and each step's mood */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  addRows(d,"s7mascot",row("Mouth",pseg("D.guide.lips",["true","false"],["Follows the words","Still"]),"The mouth changes shape with each word being said (from its letters here; from the voice's visemes in the app).")+
    row("Moods",pseg("D.guide.moods",["true","false"],["On","Off"]),"Each step's mood (in the Guide script): smile, delighted, surprised, thinking, serious. Between words the mouth rests in the mood's shape (delighted open, surprised round, the others closed). On a Solemn point the face stays serious or thoughtful."));
  return d.innerHTML});
/* the place's Solemn point, first in its Guide script (3.3.1 borrows it), and each step's mood in its foldout (guide/tour.js gstepFo) */
on("gscript.top",function(t){return row("Solemn point",pseg("D.poi.solemn",["false","true"],["No","Yes"]),"A memorial, a church, a tragedy: the mascot keeps a serious face, and no Fun shows on it (Guide › 7.3 Games on the tour and 4 · The mascot speaks up › Fun: no game, no joke, no hunt invitation, no seasonal line; fixed).")+t});
on("gstep.first",function(h,st){return h+row("The mascot's mood",kSelectTag('data-azmood="'+st.id+'"')+Object.keys(MOODS).map(function(k){return'<option value="'+k+'"'+((st.mood||"smile")===k?" selected":"")+'>'+MOODS[k]+'</option>'}).join("")+'</select>',"The mascot's face during this step.")});
ed.addEventListener("change",function(e){var t=e.target;if(!t.dataset||!t.dataset.azmood)return;e.stopImmediatePropagation();byId(D.tour.guideSteps,t.dataset.azmood).mood=t.value;azApply()},true);
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("D\\.guide\\.(","D\\.guide\\.(lips|moods|").replace("^@?(","^@?(D\\.poi\\.solemn|"));
/* each row's demo: the mouth and the mood on step 2; Solemn point's (Places › Guide script): the tour on this point, Azu's face ringed */
rowDemos({"D.guide.lips":{tour:"g1",ring:".mascot"},"D.guide.moods":{tour:"g1",ring:".mascot"},"D.poi.solemn":{tour:"g1",ring:".mascot"}});
