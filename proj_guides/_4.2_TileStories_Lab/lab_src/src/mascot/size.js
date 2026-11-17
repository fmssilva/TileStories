/* The mascot's size, and a character per audience. */
/* ----- the size: one factor, a CSS variable on the phone; the guide's Azu, its bubble and the floating button follow it (the peek and the walk keep theirs) ----- */
var AZU_SIZES={s:.8,m:1,l:1.35};
D.guide.azuSize="m";
function azSize(){return AZU_SIZES[D.guide.azuSize]||1}
/* ----- a character per audience: "" keeps the guide's own; "light", "tile", or "glb:<model id>" (mascot/models.js) ----- */
function azCharOpts(){return[["","Same as the guide"],["light","Tile of light"],["tile","Tile (2.5D)"]].concat(AZ3D_MODELS.map(function(m){return["glb:"+m.id,"3D · "+m.name]}))}
/* the audience's character (App › Profiles › Audience › Character) is written into the guide's settings when the audience (or its pick) changes */
function azCharApply(){var a=audienceNow(),c=D.app.audiences[a].character||"",key=a+"|"+c;if(ui.audCharApplied===key)return;ui.audCharApplied=key;if(!c)return;
  if(c.indexOf("glb:")===0){D.guide.azuStyle="glb";D.guide.azuModel=c.slice(4)}else D.guide.azuStyle=c}
on("renderPhone.before",function(keep){azCharApply();ph.style.setProperty("--azs",azSize())});
/* both act on the guide's Azu, which the card screens the self-test compares do not draw: behaviour */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.guide\\.azuSize|D\\.app\\.audiences\\.[a-z]+\\.character|"));

/* ----- Editor: Guide tab > Mascot gets Size; App › Profiles › Audience gets Character ----- */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  var r=rowEl(d,"s7mascot","Liveliness");
  if(r)r.insertAdjacentHTML("beforebegin",row("Size",pseg("D.guide.azuSize",["s","m","l"],["Small","Medium","Large"]),"How big the mascot is on the card and as the guide's button: Small (80 %), Medium, Large (135 %). Its peek from behind a block and its walk to the wall keep their own sizes. Unity: the mascot element's scale."));
  return d.innerHTML});
on("appAudienceRows",function(rows){return rows.concat([["Character",function(a){return psel("D.app.audiences."+a+".character",azCharOpts())},"The mascot each audience meets: Same as the guide, or another character (Guide › the mascot's styles)."]])});
/* the row's demo: the guide's Azu at that size */
rowDemos({"D.guide.azuSize":{tour:"g1",ring:".mascot"}});
