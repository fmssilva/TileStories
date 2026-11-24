/* The 3D models to choose from (AZ3D_MODELS): the explorer (the default), Azu, the mouse, the poet, the soldier. Each model and its
   thumbnail is a file in assets/mascot/ (build.py copies them from proj_guides/mascote/3d), loaded over http (tools/serve.py). Its
   bones: the head and the body the look-at and the lean pose (mascot/azu3d.js), as named in its GLB (the skin's joints: the Blender
   rig's head and body, rig_meshy.py; the soldier's Mixamo skeleton, mixamorig:Head and mixamorig:Spine). Unity: the Humanoid avatar's
   Head and Spine, or the rig's named Transforms. */
var AZ3D_MODELS=[
  {id:"azu",name:"The tile, detailed",file:"azu.glb",glb:"assets/mascot/azu.glb",thumb:"assets/mascot/thumbs/azu.png",bones:{head:"head",body:"body"},
   about:"Meshy model of the tile with the Belém tower (CC BY 4.0: credit Meshy), reduced to 24,000 triangles; the arms lift freely"},
  {id:"mouse",name:"The mouse",file:"mouse.glb",glb:"assets/mascot/mouse.glb",thumb:"assets/mascot/thumbs/mouse.png",bones:{head:"head",body:"body"},
   about:"Meshy model (CC BY 4.0) with a swinging tail; its arms are part of the coat, so it points and waves with the arm out, not up"},
  {id:"explorer",name:"The explorer",file:"explorer.glb",glb:"assets/mascot/explorer.glb",thumb:"assets/mascot/thumbs/explorer.png",bones:{head:"head",body:"body"},
   about:"Meshy model (CC BY 4.0); points and waves with the spyglass, the arm out (its arms are part of the coat)"},
  {id:"poet",name:"The poet",file:"poet.glb",glb:"assets/mascot/poet.glb",thumb:"assets/mascot/thumbs/poet.png",bones:{head:"head",body:"body"},
   about:"Meshy model (CC BY 4.0) with a book and a quill; its arms are part of the robe, so its gestures are small"},
  {id:"soldier",name:"The soldier",file:"soldier.glb",glb:"assets/mascot/soldier.glb",thumb:"assets/mascot/thumbs/soldier.png",bones:{head:"mixamorig:Head",body:"mixamorig:Spine"},
   about:"Meshy model (CC BY 4.0) on Meshy's own skeleton (elbows, knees, a spine) with its walk; the halberd stays upright, the shield arm waves and points"}];
D.guide.azuModel="explorer";
function az3dModelOf(id){for(var i=0;i<AZ3D_MODELS.length;i++)if(AZ3D_MODELS[i].id===id)return AZ3D_MODELS[i];return AZ3D_MODELS[0]}
/* the model to draw: the one the Editor picks */
function az3dModel(){var m=az3dModelOf(pv("D.guide.azuModel"));return{id:m.id,name:m.name+" ("+m.file+")",glb:m.glb,bones:m.bones}}
/* the model changes nothing the phone's picture can show until the 3D model is drawn: a behaviour for the self-test */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.guide\\.azuModel|"));

/* Editor: Guide tab > Azu > Mascot source = 3D model: the Model picker, one card per model with its picture */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  if(az3dOn()){var r=rowEl(d,"s7mascot","Mascot source");
    if(r)r.insertAdjacentHTML("afterend",row("Model",'<div class="thumbs az3dpick">'+AZ3D_MODELS.map(function(m){return'<button class="sc" type="button" data-set="@D.guide.azuModel" data-v="'+m.id+'" aria-pressed="'+(pv("D.guide.azuModel")===m.id)+'" title="'+esc(m.about)+'"><img src="'+m.thumb+'" alt="" width="96" height="96"><span class="nm"><span>'+esc(m.name)+'</span></span></button>'}).join("")+'</div>',
      "Which 3D model is the mascot. Each has the same skeleton contract: the clips idle, talk, listen, think, point, walk and wave; the morphs Blink, Open, Wide and Round; the front arm as its own mesh. "+AZ3D_MODELS.map(function(m){return m.name+": "+m.about+"."}).join(" ")+" Import… below tries a GLB of your own.",true))}
  return d.innerHTML});
/* the row's demo: the guide's Azu as that model */
rowDemos({"D.guide.azuModel":{tour:"g1",ring:".mascot"}});
/* the mascot where it is not drawn live (the Azu beside the guide button, the guide block): the chosen 3D model's picture, else the 2D tile; Unity: a sprite rendered from the model */
function mascotIsModel(){return pv("D.guide.azuStyle")==="glb"}
function mascotStill(){return mascotIsModel()?'<img class="azstill" src="'+az3dModelOf(pv("D.guide.azuModel")).thumb+'" alt="">':MASCOT}
