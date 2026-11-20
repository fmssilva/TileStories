/* The mascot's size, and a character per audience. */
/* ----- the size: one factor, a CSS variable on the phone; the guide's Azu, its bubble and the floating button follow it (the peek and the walk keep theirs) ----- */
var AZU_SIZES={s:.8,m:1,l:1.35};
D.guide.azuSize="m";
function azSize(){return AZU_SIZES[D.guide.azuSize]||1}
on("renderPhone.before",function(keep){ph.style.setProperty("--azs",azSize())});
/* ----- a character per audience: the mascot's style and model are declared fields (core/scope.js: one cell per audience), so each
   audience's character is its own cell, read through pv by every drawing of the mascot; nothing is written into the guide's settings
   when the audience changes. 1.1's Character column edits one audience's cell; Guide › the mascot edits the profile bar's audience's ----- */
function azCharOpts(){return[["light","Tile of light"],["tile","Tile (2.5D)"]].concat(AZ3D_MODELS.map(function(m){return["glb:"+m.id,"3D · "+m.name]}))}
// One audience's character, as 1.1's column names it ("light", "tile", "glb:<model id>")
function azCharOf(a){var at=Object.assign(scopeNow(),{audience:a}),s=pv("D.guide.azuStyle",at);return s==="glb"?"glb:"+pv("D.guide.azuModel",at):s}
// Set one audience's character (its cell; the model only for a 3D one)
function azCharSet(a,c){var at=Object.assign(scopeBarAt(),{audience:a});if(c.indexOf("glb:")===0){scopeSet("D.guide.azuStyle","glb",{at:at});scopeSet("D.guide.azuModel",c.slice(4),{at:at})}else scopeSet("D.guide.azuStyle",c,{at:at})}
ed.addEventListener("change",function(e){var t=e.target,m=/^azChar\.(\w+)$/.exec(t.dataset.sel||"");if(!m)return;e.stopImmediatePropagation();azCharSet(m[1],t.value);renderAll(true)},true);
/* the self-test's walk reads the column's value as it shows it */
on("curOf.answer",function(key){var m=/^azChar\.(\w+)$/.exec(key);if(m)return azCharOf(m[1])});
/* both act on the guide's Azu, which the card screens the self-test compares do not draw: behaviour */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\.guide\.azuSize|azChar\.|"));

/* ----- Editor: Guide tab > Mascot gets Size; App › Profiles › Audience gets Character ----- */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  var r=rowEl(d,"s7mascot","Liveliness");
  if(r)r.insertAdjacentHTML("beforebegin",row("Size",pseg("D.guide.azuSize",["s","m","l"],["Small","Medium","Large"]),"How big the mascot is on the card and as the guide's button: Small (80 %), Medium, Large (135 %). Its peek from behind a block and its walk to the wall keep their own sizes. Unity: the mascot element's scale."));
  return d.innerHTML});
on("appAudienceRows",function(rows){return rows.concat([["Character",function(a){return sel("azChar."+a,azCharOpts(),azCharOf(a))},"The mascot each audience meets (Guide › the mascot's styles): the mascot's style and model are each audience's own."]])});
/* the row's demo: the guide's Azu at that size */
rowDemos({"D.guide.azuSize":{tour:"g1",ring:".mascot"}});
/* the Character column's demo: the phone as that audience, the mascot in view (as 1.1's other audience rows) */
rowDemos(function(key){var m=/^azChar\.(\w+)$/.exec(key);if(m)return{stop:"half",wait:0,act:function(){P.profile.audience=m[1];emit("profileChanged","audience")},ring:".hero|.gsec"}});
