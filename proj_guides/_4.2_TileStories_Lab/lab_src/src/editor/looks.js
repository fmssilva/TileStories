/* The Library's looks (Library › 5.2 Media looks, merge P4.0, EDITOR_INDEX §4.5): "Looks by kind", every look of the effects foundation
   (core/effects.js) by its kind, each with "Used by N" and a link to each use (V3). A look is edited at its one home: the Library's own
   kinds here (Wall Life), in place, one Undo step an edit, and every use takes it (the resolver reads the look); a kind homed elsewhere
   (the card's motions and effects 4.4, the marker looks 2.4, the On-tap looks 1.3) shows "Edit in its home ›". Each look's Calm and
   Reduced forms, its still, its cost class and its cue are shown with it. Unity: the Media Library window's looks list (EffectLibrary),
   its Used by from the uses' picks */

/* the Library's own kinds (index 5.2 owns them): edited here */
var LOOKS_OWN=["wall life","model on wall","time of day"];
/* a numeric knob's range in the Library (W's ranges where its Editor had them: 22_wall_life_rows.js) */
var LOOKS_RANGE={count:[1,20,1],speed_cm_s:[5,60,1],size_cm:[2,20,1],every_min_s:[2,60,1],every_max_s:[2,90,1],delay_s:[0,5,0.1],stay_s:[0.5,10,0.5],
  wipe_s:[0,6,0.1],rise_s:[0,4,0.1],feather_cm:[0,10,0.5],strength:[0,1,0.05],amp_cm:[0,5,0.1],speed:[0.2,3,0.1],angle_deg:[0,120,5],dur_s:[0,3,0.1],
  /* the time of day (80 → 100 %): a grade's strength, the windows' glows, the mist (a nested knob by its path) */
  "grade.k":[0,1,0.02],glows:[0,1,0.05],mist:[0,1,0.05]};
/* a choice knob's options in the Library (its values in words: core/effects.js EFFECT_VALUES) */
var LOOKS_CHOICE={"grade.blend":["screen","multiply"],chalk:["off","fun","always"]};
/* a form in words: "same", "still", or the knobs it changes, each by its word label (core/effects.js EFFECT_LABELS) */
function looksForm(f,at){return f==="same"?"as it is":f==="still"?"still":Object.keys(f).map(function(k){var p=at?at+"."+k:k,v=f[k];
  return v&&typeof v==="object"&&!Array.isArray(v)?looksForm(v,p):effectLabel(p)+" "+effectValueWord(p,v)}).join(", ")}
function looksCue(id){var c=EFFECT_CUES.filter(function(x){return x.id===id})[0];return c?c.name:id}
/* one look's declared forms, its cost and its cue, read only */
function looksDecl(l){return rowRo("Calm · Reduced · still",looksForm(l.calm)+" · "+looksForm(l.reduced)+" · "+l.still,"What the visitor gate picks: Calm (no loop the visitor did not start), Reduced (no travel), and the still a look shows when it does not move. The gate only ever picks a quieter form (the visitor's Reduce Motion, Calm, the look and the audience).")+
  rowRo("Cost · cue",l.cost+" ("+EFFECT_COSTS[l.cost]+" pt) · "+looksCue(l.cue),"Its cost class counts against the wall's budget (Places › The wall); its cue is when it plays unless a use picks another.")}
/* its uses: Used by N, then one line each with a link to it */
function looksUses(l){var us=effectUsesOf(l.id);return '<div class="note">Used by '+us.length+(us.length?": an edit here reaches every one.":".")+'</div>'+
  us.map(function(u){var n=edNode(u.node);return refRow(u.where,null,'data-gonode="'+esc(u.node)+'"',"Go to "+(n?edNodeNum(n)+" "+n.title:u.node),"Opens the Editor where this use picks the look.")}).join("")}
/* a knob of an own look, edited in place: a slider (a number), On / Off (a switch), or its value read only */
/* (80 → 100 %) a knob that holds knobs (a time of day's grade: blend, tint, strength) is drawn knob by knob, each by its path */
function looksKnob(i,n,v){var p="D.effects.looks."+i+".o."+n,r=LOOKS_RANGE[n]||LOOKS_RANGE[n.split(".").pop()],k=effectLabel(n),ch=LOOKS_CHOICE[n];
  if(v&&typeof v==="object"&&!Array.isArray(v))return Object.keys(v).map(function(m){return looksKnob(i,n+"."+m,v[m])}).join("");
  if(ch)return row(k,pseg(p,ch,ch.map(function(x){return effectValueWord(n,x)})),"A knob of this look: every use takes the new value (one Undo step).");
  if(typeof v==="number"&&r)return row(k,pslider(p,r[0],r[1],r[2]),"A knob of this look: every use takes the new value (one Undo step).");
  if(typeof v==="boolean")return row(k,pseg(p,["true","false"],["On","Off"]),"A knob of this look: every use takes the new value (one Undo step).");
  return rowRo(k,Array.isArray(v)?"rgb("+v.join(", ")+")":effectValueWord(n,v),"A knob of this look, fixed in the Lab.")}
/* a kind's body: its own looks in place, or each look a line to its home */
function looksKind(kind){var k=EFFECT_KINDS[kind],own=LOOKS_OWN.indexOf(kind)>=0,home=edNode(k.home),pick=D.effects.picks[kind];
  return(kind==="wall life"?looksLifeKinds():"")+(pick?rowRo("Default look",(effectLook(pick)||{name:pick}).name,"The look a new use starts with ("+(own?"here":"its home")+").") :"")+
    k.looks().map(function(l){var i=D.effects.looks.indexOf(l),us=effectUsesOf(l.id).length;
      if(!own)return fo("lk:l:"+l.id,esc(l.name)+' <span class="sub">· used by '+us+'</span>',null,function(){return refRow("Its home",null,'data-gonode="'+esc(k.home)+'"',"Edit in "+(home?home.id+" "+home.title:k.home),"A look is edited at its one home; the Library shows it with its uses.")+looksDecl(l)+looksUses(l)},4);
      return fo("lk:l:"+l.id,esc(l.name)+' <span class="sub">· used by '+us+'</span>',null,function(){return Object.keys(l.o).map(function(n){return looksKnob(i,n,l.o[n])}).join("")+looksDecl(l)+looksUses(l)},4)}).join("")}
/* round L3f (M3h): Wall Life's seven kinds (world/wall-life.js D.effects.lifeKinds), the list as its accordion: each row its part, where,
   when and its form per device tier; open, the three tiers edited in place (one Undo step), where and when read only, its looks named */
function looksLifeKinds(){var K=D.effects.lifeKinds||[],fw={full:"Full",still:"Still",off:"Off"};
  return fo("lk:lifekinds",'The seven kinds <span class="sub">· where, when and each phone\'s budget</span>',null,function(){
    return note("Each kind Wall Life draws, as one record: where it stands on the wall, when it plays, and how much of it a phone gets by its tier (Low, Mid, High: measured at the first start; Battery saver one step down). Full plays it, Still shows its still form, Off leaves it out. A look's cost still counts against the wall's budget (Places › The wall).")+
      K.map(function(k,i){var p="D.effects.lifeKinds."+i,looks=effectLooks("wall life").filter(function(l){return l.o.part===k.part}).map(function(l){return l.name});
        return fo("lk:lk:"+k.part,esc(k.name)+' <span class="sub">· '+esc(k.where)+' · '+esc(k.when)+' · Low '+fw[k.tiers.low]+' · Mid '+fw[k.tiers.mid]+' · High '+fw[k.tiers.high]+'</span>',null,function(){
          return rowRo("Where",LIFE_WHERE[k.where],"Where this kind stands: what a use's anchor picks (Places › the POI › On the wall).")+rowRo("When",LIFE_WHEN[k.when],"When it plays (a use's cue may fire it as a moment instead).")+
            LIFE_TIERS.map(function(t){return row({low:"On a Low phone",mid:"On a Mid phone",high:"On a High phone"}[t],pseg(p+".tiers."+t,LIFE_FORMS,["Full","Still","Off"]),"What a phone of this tier draws of this kind: Full, its still form, or nothing (the director skips it).")}).join("")+
            rowRo("Its looks",looks.join(" · ")||"none yet","The Library's looks of this kind (above).")},4)}).join("")},4)}
/* the foldout: every kind, its looks counted */
function looksFoldout(){return fo("lk:looks","Looks by kind",null,function(){return note("Every look of this wall by its kind, each with the places that use it. A look is edited at its one home: Wall Life here, the others in their tab (Edit in its home ›). An edit reaches every use.")+
  Object.keys(EFFECT_KINDS).map(function(kind){var k=EFFECT_KINDS[kind],n=k.looks().length,home=edNode(k.home);
    return fo("lk:k:"+kind.replace(/ /g,"-"),esc(k.name)+' <span class="sub">· '+n+(n===1?" look":" looks")+(LOOKS_OWN.indexOf(kind)>=0?"":" · lives in "+(home?home.id:k.home))+'</span>',null,function(){return looksKind(kind)},3)}).join("")},2)}
on("edCard.html",function(h,part){return part==="library"?looksFoldout()+h:h});
/* each own knob's demo: the wall, where a Wall Life look plays (its drawing comes with the wall, P4) */
/* (80 → 100 %) a time of day look's knob: the wall at the stop that picks it, the time control open on its dial (world/time-day.js) */
/* a kind's tier: the wall on a phone of that tier (LAB.deviceTier), the kind's use ringed where it plays */
rowDemos(function(key){var m=/^D\.effects\.lifeKinds\.(\d+)\.tiers\.(low|mid|high)$/.exec(key);if(!m)return;var t=LIFE_TIERS.indexOf(m[2]);
  return{wall:true,wait:0,act:function(){LAB.deviceTier=t;lifeReset();worldKick()},ring:"#wall"}});
rowDemos(function(key){var m=/^D\.effects\.looks\.(\d+)\.o\./.exec(key);if(!m)return;var l=D.effects.looks[+m[1]];
  if(l&&l.kind==="time of day"&&typeof tdShowLook==="function")return{wall:true,wait:0,act:function(){tdShowLook(l.id)},ring:".tc-day|.tc"};return{wall:true,ring:"#wall"}});
/* the self-test: an own knob changes what its look and the wall's uses resolve to (their drawing comes in P4) */
/* (round L3f) a kind's tier changes what that tier's phone draws of every use of that kind: the forms per tier, per use */
on("modelSig.sig",function(h){return sigWant(/D\.effects\.lifeKinds/)?h+"#lifetiers:"+[0,1,2].map(function(t){return lifeUses().map(function(o){var r=effectResolve(o.u);return r?o.u.id+"="+lifeTierForm(r.o.part,t):""}).join(",")}).join("|"):h});
on("modelSig.sig",function(h){return sigWant(/D\.effects\./)?h+"#looks:"+JSON.stringify(LOOKS_OWN.map(function(k){return effectLooks(k).map(function(l){return effectResolve({look:l.id}).o})}).concat(D.wall.onWall.map(function(u){return effectResolve(u).o}))):h});
