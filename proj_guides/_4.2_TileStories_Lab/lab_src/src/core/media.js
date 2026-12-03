/* The Media Library v0 (merge P5.3, call 18; research/MEDIA_SOURCING.md §1, EFFECTS_ORGANISATION.md §4): ONE record per file or
   component the Lab uses (D.media), the one place a file name is written. Every use (a card block, a story row, the hero, 3.3.4's
   configurations, the wall's uses and photos) names its record by `media:<id>` and reads the file only through mediaSrc(ref).
   A record holds: what it is (kind, name, file, size, home); a picture's caption (the visitor's words: the Media frame's caption, the viewer, a
   gallery's Tell me more); where it comes from (source, licence; its credit, the visitor's words in every language: mediaCredit); its AI record (made or
   changed by AI: which tool, which prompt, when); its evidence and how sure we are (a record of the place, or a reconstruction); its
   levels of detail; a still for anything that moves (Reduce Motion, a still capture, while it loads); its review state (Draft › In
   review › Approved); its pack tier (Essential, Full, Showcase; none for the Lab's own stand-ins). Its disclosure label is a fixed rule
   over its evidence and its AI record (mediaLabel: EU AI Act Art. 50; EFFECTS_ORGANISATION §4), shown on the record and, for a
   reconstruction, on the phone (the Reconstruction label component, components/messages.js, and its How we know sheet).
   Only approved records ship: mediaProblems names every record in a pack that is not approved and every moving record without a still;
   the build's media check (tools/media_check.js) warns in the Lab and fails a published build (python build.py --published).
   Edited on the Library tab (5.1 All media, the one home: media/library.js, with the phone's label and How we know); 3.3.4 and the
   uses link to it. This file is the records and their pure rules only (tools/media_check.js runs it in Node).
   Round P9.3 (calls 114-115, study _4.4 §4.3-§4.7): one record shape for every source (upload, generate, Blender, code, capture, stock):
   its role on the wall, its files per target, its format, how it fits the wall (the box, frame 0, the feather, the grout, the palette),
   how it was made (make: the tool, model and version, the inputs, the prompt, the takes, the cost, the job, the human steps), the rights
   of its inputs and its code twin (fallback). Its AI record is derived from make (never typed: mediaAi). The label adds "Animated with
   AI" for a file that brings the real wall to life (call 115 e). mediaProblems adds four checks (a generated record with inputs of
   unknown rights, a moving wall file with no code twin, a reconstruction with no How we know, a box outside the wall). The prices
   (MEDIA_PRICES, dated) and the quote (mediaQuote), the providers' licence facts (mediaGenAllowed), the ladder (mediaRung: the file, its
   code twin, its still) and the Make media kinds (MEDIA_MAKE, media/make.js draws the flow) are pure rules here.
   Unity: MediaRecord entries in the wall's MediaLibrary asset (PROPOSED: the fields above), MediaRef (a `media:<id>` string field),
   MediaReadyRule (the build check), MediaQuoteRule, MediaLadderRule, ReconstructionLabelView. */
var MEDIA_KINDS={picture:"Picture",video:"Video",map:"Map layer (baked)",layers:"Depth layers",sprite:"Sprite sheet",model:"3D model",panorama:"360 panorama",voice:"Voice set",music:"Music track",sound:"Sound effect",text:"Guide lines",stand:"Camera stand-in",scene:"Wall scene"};
/* what a record does on the wall (its role): the living panel, an epoch repaint, a cover patch, a cut-out, a mask, one of the depth
   layers, a sound bed, a one-shot, a keyframe, a golden frame of the style guide, a scene's effect clip (the fall, the dust) */
var MEDIA_ROLES=[["","(none)"],["living","Living panel"],["repaint","Repaint"],["cover","Cover patch"],["cutout","Cut-out"],["mask","Mask"],["layer","Depth layers"],["bed","Sound bed"],["oneshot","One-shot"],["keyframe","Keyframe"],["golden","Golden frame"],["effect","A scene's effect clip"],["panel","A story's panel (the tile comic)"]];
/* how a record was made (make.how): its AI record follows (mediaAi) */
var MEDIA_HOW=[["upload","Upload"],["generate","Generate (AI)"],["blender","Blender"],["code","Code"],["capture","Capture"],["stock","Stock"],["geo","Geo (baked from open map data)"]];
/* the rights of a record's inputs (study §4.5 rule 2: a provider is offered only for inputs whose rights allow it; unknown blocks uploads) */
var MEDIA_RIGHTS=[["own","Our own"],["pd","Public domain"],["open","An open licence (credited)"],["prototype","An open licence, for the prototype only (credited)"],["partner","A partner, with written leave"],["unknown","Unknown"]];
/* the kinds that play on the wall in place of a code look: a moving file of these needs its code twin (the ladder's second rung) */
var MEDIA_TWIN_KINDS=["video","layers","sprite"];
var MEDIA_REVIEW=[["draft","Draft"],["review","In review"],["approved","Approved"]];
var MEDIA_TIERS=[["essential","Essential"],["full","Full"],["showcase","Showcase"],["none","Not in a pack"]];
var MEDIA_SURE=[["high","High"],["medium","Medium"],["low","Low"]];
/* the fields of a use that name a record (a picture, a list of pictures, a model, a panorama, a still); a Timeline's events name theirs
   third (D.poi.card's Timeline, POINTS' t_time): mediaRefs reads both */
var MEDIA_FIELDS=["img","imgs","before","after","pic","pic2","model","pano","still","media"];
var COMMONS="https://commons.wikimedia.org/wiki/File:";
function mRec(o){return Object.assign({size:0,home:"pois/painting",source:{by:"",from:"",url:""},licence:"",credit:T("",""),make:{how:"upload"},inputRights:"unknown",role:"",
  files:null,format:null,fits:null,fallback:"",caption:T("",""),evidence:{kind:"record",sure:"high",how:T("","")},lods:[],moves:false,still:"",review:"approved",tier:"full",focus:[50,50]},o)}
D.media=[
  mRec({id:"paco_hero",alt:T("A painting of the palace square by the river in 1662: the long palace front, boats on the water, people in the square.","Uma pintura do largo do palácio junto ao rio em 1662: a longa fachada do palácio, barcos na água, gente no largo."),kind:"picture",caption:T("The Terreiro do Paço in 1662","O Terreiro do Paço em 1662"),name:"Terreiro do Paço in 1662",file:"assets/paco_hero.jpg",size:48698,tier:"essential",
    source:{by:"Dirk Stoop",from:"Wikimedia Commons",url:COMMONS+"Terreiro_do_Pa%C3%A7o_em_1662.jpg"},licence:"Public domain",inputRights:"pd",credit:T("Dirk Stoop, c. 1662","Dirk Stoop, c. 1662"),
    evidence:{kind:"record",sure:"high",how:T("A painting made in 1662, while the palace stood: the river front as Dirk Stoop saw it.","Uma pintura de 1662, quando o paço existia: a frente ribeirinha como Dirk Stoop a viu.")}}),
  mRec({id:"paco_gallery_1",alt:T("A royal procession crossing the square, with banners and carriages.","Um cortejo real a atravessar o largo, com estandartes e coches."),kind:"picture",caption:T("A painting of the square with the palace and its corner tower by the river","Uma pintura da praça com o paço e o seu torreão junto ao rio"),name:"Royal procession, 23 April 1662",file:"assets/paco_gallery_1.jpg",size:52533,tier:"essential",
    source:{by:"Unknown",from:"Wikimedia Commons",url:COMMONS+"Cortejo_Real_no_Terreiro_do_Pa%C3%A7o,_23_de_Abril_de_1662.png"},licence:"Public domain",inputRights:"pd",credit:T("Anonymous, 1662","Anónimo, 1662"),
    evidence:{kind:"record",sure:"high",how:T("A print of the royal procession of 1662 in the square, made at the time.","Uma gravura do cortejo real de 1662 na praça, feita na época.")}}),
  mRec({id:"paco_gallery_2",alt:T("The opera house in ruins after the earthquake: broken arches and fallen stone.","A ópera em ruínas depois do terramoto: arcos partidos e pedra caída."),kind:"picture",caption:T("An engraving of the ruins the earthquake left","Uma gravura das ruínas que o terramoto deixou"),name:"Ruins of the Ópera do Tejo, 1757",file:"assets/paco_gallery_2.jpg",size:112843,
    source:{by:"Jacques Philippe Le Bas",from:"Wikimedia Commons",url:COMMONS+"Ruinas_da_%C3%93pera_do_Tejo_ap%C3%B3s_o_Terramoto_de_1755_-_Jacques_Philippe_Le_Bas,_1757.png"},licence:"Public domain",inputRights:"pd",credit:T("Jacques Philippe Le Bas, 1757","Jacques Philippe Le Bas, 1757"),
    evidence:{kind:"record",sure:"high",how:T("An engraving of the ruins two years after the earthquake.","Uma gravura das ruínas dois anos depois do terramoto.")}}),
  mRec({id:"paco_gallery_3",alt:T("The palace front and its formal garden, seen from the river.","A fachada do palácio e o seu jardim, vistos do rio."),kind:"picture",caption:T("A drawing of fireworks over a garden laid out on the square","Um desenho de fogo de artifício sobre um jardim desenhado na praça"),name:"The palace front and garden, 1687",file:"assets/paco_gallery_3.jpg",size:125714,focus:[50,47],
    source:{by:"João dos Reis",from:"Wikimedia Commons",url:COMMONS+"Fogo_artif%C3%ADcio_representado_no_terreno_do_Pa%C3%A7o.jpg"},licence:"Public domain",inputRights:"pd",credit:T("João dos Reis, 1687","João dos Reis, 1687"),
    evidence:{kind:"record",sure:"high",how:T("A print of fireworks in the palace square, made in 1687.","Uma gravura de fogo de artifício na praça do paço, de 1687.")}}),
  mRec({id:"paco_before_1755",alt:T("The square before the earthquake: the palace along the river, its tower at the far end.","O largo antes do terramoto: o palácio ao longo do rio, com o torreão ao fundo."),kind:"picture",caption:T("The palace as it looked before 1755","O paço tal como era antes de 1755"),name:"The square before the 1755 earthquake",file:"assets/paco_before_1755.jpg",size:87337,tier:"essential",
    source:{by:"Unknown",from:"Wikimedia Commons",url:COMMONS+"Terreiro_do_Pa%C3%A7o_antes_do_Terramoto_de_1755.png"},licence:"Public domain",inputRights:"pd",credit:T("Anonymous","Anónimo"),
    evidence:{kind:"reconstruction",sure:"medium",how:T("An anonymous view of the square before the earthquake. Its maker and its date are not known, so it is a reconstruction: its palace front agrees with the painting of 1662 and the print of 1687.","Uma vista anónima da praça antes do terramoto. Não se sabe quem a fez nem quando, por isso é uma reconstituição: a frente do paço concorda com a pintura de 1662 e a gravura de 1687.")}}),
  /* a wall scene's record (round P9.1, world/wall-scene.js): no file of its own (it is drawn from the wall's picture), its Reconstruction
     label and How we know; its still the engraving of the ruins */
  mRec({id:"scene_quake1755",kind:"scene",make:{how:"code"},inputRights:"own",name:"The earthquake of 1755 (a scene on the wall)",file:"",size:0,tier:"full",moves:true,still:"media:paco_gallery_2",home:"_wall",
    source:{by:"TileStories, from the accounts of 1755",from:"the project",url:""},licence:"The project's own",credit:T("TileStories","TileStories"),
    evidence:{kind:"reconstruction",sure:"medium",how:T("A reconstruction of the morning of 1 November 1755, drawn from the accounts of those who lived it and the engravings of the ruins: the shaking and the cracks are shown to tell the story, not measured.","Uma reconstituição da manhã de 1 de novembro de 1755, feita a partir dos relatos de quem a viveu e das gravuras das ruínas: o tremor e as fendas mostram-se para contar a história, não foram medidos.")}}),
  mRec({id:"azulejo_arch",kind:"model",name:"Azulejo arch (a stand-in)",file:"assets/media/azulejo_arch.glb",size:15476,tier:"showcase",review:"approved",moves:true,still:"media:azulejo_arch_still",
    lods:[{level:"LOD0",size:15476}],source:{by:"Unity's sample (TileStories/CardMedia/models)",from:"the framework",url:""},licence:"The project's own",credit:T("TileStories","TileStories"),
    evidence:{kind:"reconstruction",sure:"low",how:T("A stand-in for the lost palace: an arch from the framework's samples, not the palace itself. The heritage model will come from a partner's reconstruction.","Um substituto do paço perdido: um arco das amostras da framework, não o próprio paço. O modelo patrimonial virá da reconstituição de um parceiro.")}}),
  /* the model's still (P6.6): the arch itself, drawn by the Lab's own stage at a three-quarter turn on a clear ground (tools: the round's
     still script), so every host that shows the model's still (Place In AR's frame, the 3D frame while it loads, Reduce Motion) shows the
     model it places, on its own plate */
  mRec({id:"azulejo_arch_still",kind:"picture",caption:T("The azulejo arch, the 3D model's still","O arco de azulejos, a imagem fixa do modelo 3D"),name:"Azulejo arch · its still",file:"assets/azulejo_arch_still.png",size:30096,tier:"showcase",
    source:{by:"A still of the 3D model (the Lab's stage)",from:"the framework",url:""},licence:"The project's own",credit:T("TileStories","TileStories"),
    evidence:{kind:"reconstruction",sure:"low",how:T("A still of the arch the 3D model turns: a stand-in from the framework's samples, not the palace itself.","Uma imagem fixa do arco que o modelo 3D roda: um substituto das amostras da framework, não o próprio paço.")}}),
  mRec({id:"tiled_room_360",kind:"panorama",name:"Tiled room (a sample)",file:"assets/media/tiled_room_360.jpg",size:289114,review:"approved",tier:"full",
    source:{by:"Unity's sample (TileStories/CardMedia)",from:"the framework",url:""},licence:"The project's own",credit:T("TileStories","TileStories"),
    evidence:{kind:"record",sure:"high",how:T("A sample panorama of a tiled room, not a room of the palace.","Um panorama de amostra de uma sala azulejada, não uma sala do paço.")}}),
  mRec({id:"wall_lisbon_1755",kind:"stand",name:"Lisbon before 1755 (the camera's stand-in)",file:"assets/wall/lisbon_1755.jpg",size:305349,tier:"none",home:"_wall",
    source:{by:"",from:"the Lab",url:""},licence:"A stand-in: never shipped"}),
  mRec({id:"wall_belem",kind:"stand",name:"Belém tile wall (the camera's stand-in)",file:"assets/belem_wall.jpg",size:785425,tier:"none",home:"_wall",
    source:{by:"",from:"the Lab",url:""},licence:"A stand-in: never shipped"}),
  mRec({id:"voice_azure_sonia_raquel",kind:"voice",name:"Sonia · Raquel (Azure)",file:"voicebench/out/azure-sonia-raquel/",size:48088560,home:"guide",tier:"essential",set:"azure-sonia-raquel",
    source:{by:"The guide's written lines",from:"Azure Speech",url:""},licence:"Azure Speech terms (neural voices)",credit:T("Voices: Microsoft Azure","Vozes: Microsoft Azure"),
    make:{how:"generate",tool:"Azure Speech, the set's two neural voices: Sonia (en-GB) and Raquel (pt-PT)",prompt:"each line of the guide, as written (voicebench/render.py)",when:"2026-11"},inputRights:"own"}),
  mRec({id:"voice_azure_ryan_duarte",kind:"voice",name:"Ryan · Duarte (Azure)",file:"voicebench/out/azure-ryan-duarte/",size:46039517,home:"guide",set:"azure-ryan-duarte",
    source:{by:"The guide's written lines",from:"Azure Speech",url:""},licence:"Azure Speech terms (neural voices)",credit:T("Voices: Microsoft Azure","Vozes: Microsoft Azure"),
    make:{how:"generate",tool:"Azure Speech, the set's two neural voices: Ryan (en-GB) and Duarte (pt-PT)",prompt:"each line of the guide, as written (voicebench/render.py)",when:"2026-11"},inputRights:"own"}),
  mRec({id:"voice_eleven",kind:"voice",name:"ElevenLabs set",file:"voicebench/out/eleven-hpp4j3vqnfwauoo0d1us-ejartsrf33xovlh9hmuy/",size:2895717,home:"guide",review:"approved",set:"eleven-hpp4j3vqnfwauoo0d1us-ejartsrf33xovlh9hmuy",
    source:{by:"The guide's written lines",from:"ElevenLabs",url:""},licence:"ElevenLabs terms (to be checked for commercial use)",credit:T("Voices: ElevenLabs","Vozes: ElevenLabs"),
    make:{how:"generate",tool:"ElevenLabs text to speech",prompt:"each line of the guide, as written (voicebench/render.py)",when:"2026-11"},inputRights:"own"})
].concat([
  /* the earthquake scene's five sounds (call 113, world/wall-scene.js; generated with ElevenLabs Sound Effects on the developer's go, their
     prompts and seconds as sfx/quake/sfx.json logs them) */
  ["quake_rumble","The rumble",129192,8,"Deep low earthquake rumble, a distant ground roar that swells then slowly decays, stone grinding, no music, no voices"],
  ["tiles_clink","Tiles falling",48944,3,"A few glazed ceramic tiles falling one by one and clinking on stone pavement, sparse, close, no voices"],
  ["dust_settle","The dust settles",65244,4,"Soft hiss of dust and small debris settling after a collapse, quiet and still, no voices"],
  ["bell_distant","A distant bell",81127,5,"A single distant church bell tolling once over a quiet city, reverberant and solemn, no voices"],
  ["rebuild_chord","The rebuilding chord",65244,4,"A warm hopeful rising string chord, gentle and short, uplifting, soft ending"]].map(function(t){
  return mRec({id:"sfx_"+t[0],kind:"sound",name:"Sound · "+t[1]+" ("+t[3]+" s)",file:"sfx/quake/"+t[0]+".mp3",size:t[2],home:"_wall",tier:"full",
    source:{by:"Generated for TileStories",from:"ElevenLabs Sound Effects",url:""},licence:"ElevenLabs terms (to be checked for commercial use)",credit:T("Sound effects: ElevenLabs","Efeitos sonoros: ElevenLabs"),
    make:{how:"generate",tool:"ElevenLabs Sound Effects",model:"eleven_text_to_sound_v3",prompt:t[4],when:"2026-11"},inputRights:"own"})})).concat([["exploration",9446112,"exploration.mp3"],["bards-tale",3810344,"bards-tale.mp3"],["harvest-season",8568245,"harvest-season.mp3"],["rejoicing",4117555,"rejoicing.mp3"],["cabezon-duuiensela",4704971,"cabezon-duuiensela.ogg"]].map(function(t){
  /* a music track's source, licence and author are its track list's (music/tracks.js, the music's one manifest): mediaProv reads them */
  return mRec({id:"music_"+t[0].replace(/-/g,"_"),kind:"music",name:"Music · "+t[0],file:"music/"+t[2],size:t[1],home:"guide",track:t[0],source:null,licence:null,make:{how:"stock"}})})).concat([
  /* round P9.3 (study _4.4 §6, §9.6): the hero tests' records, made by the asset maker into hero/ (each READY.json: its files, its
     placement in the Lab photo's px, how it was made, its source photo: Wikimedia Commons, Vitor Oliveira, CC BY-SA 2.0, registered to
     the Lab's photo). H2: the roofline's fall in Blender, as a stacked-alpha video (its 180 x 180 px window) and as a GLB with its clip
     "fall" (cm on the wall, its origin the Roofline box's centre). H3: the palace in four depth layers with the grout as one overlay
     that never moves, the carriage's four-frame cycle with its cover patch. Drafts until the developer approves them (5.1): until then
     their uses play the code. H1 is a code look (core/effects.js wl_flow_sky, wl_flow_river): no file, no record.
     Round P9.4 (call 117): approved by the developer: H2's GLB (the fall track's default, world/wall-moments.js) and its still, H3's
     layers (no AI label: Depth Anything set the depths only, it made no pixel, call 117 d) and the carriage with its still; H2's video
     stays a Draft, the fall track's other choice. Every record made from the CC BY-SA photos is "prototype" (call 117 b: an open
     licence, for the prototype only, credited): the Lab's publish carries it, a shipped app's build refuses it (mediaProblems' stage).
     H2 re-exported (the asset maker, P9.4): the clip 3.27 s (98 frames; still from frame 92, 3.03 s), its own cover patch (RGBA, the
     panel's houses one tile row up, Poisson-blended round the roofline's box, from the shards' first motion) in place of the code's */
  mRec({id:"h2_fall_video",kind:"video",role:"effect",name:"The roofline falls (Blender, a stacked-alpha video, 3.3 s)",file:"hero/H2/roofline_fall_stacked.mp4",size:570741,home:"_wall",tier:"full",review:"draft",moves:true,still:"media:h2_fall_still",
    files:{lab:"hero/H2/roofline_fall_stacked.mp4",unity:"hero/H2/roofline_fall_stacked.mp4"},format:{codec:"h264-stacked-alpha",w:720,h:720,fps:30,s:3.267,loop:"once",first_motion_s:0.2,still_from_s:3.03},
    fits:{wall:"lisbon_1755",box:[341,287.5,431,377.5],frame0:false,feather_cm:0,grout:false,palette:"",cover:{file:"hero/H2/roofline_cover_patch.png",box:[356,294,416,318]}},fallback:"scene:quake1755.fall",
    make:{how:"blender",tool:"Blender 5.2.3 by script (Cell Fracture 0.2.1, Bullet rigid bodies, Cycles; ffmpeg stacked alpha)",model:"",version:"5.2.3",inputs:["media:wall_source_commons"],when:"2026-11",
      steps:["the Roofline crop of the registered photo, upscaled 4x","a slab fractured into 40 tile-sized cells, rigid bodies, the top row stiff","baked to keyframes by hand, the painted faces kept to the viewer","an orthographic camera on the wall, film transparent, stacked alpha"]},inputRights:"prototype",
    source:{by:"TileStories, from Vitor Oliveira's photo (Flickr: Portuguese_eyes)",from:"Wikimedia Commons",url:COMMONS+"Museu_do_Azulejo_-_Lisboa_-_Portugal_(51193736496).jpg"},licence:"The project's own, from a CC BY-SA 2.0 photo (credited)",credit:T("TileStories · photo: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons","TileStories · foto: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons"),evidence:{kind:"reconstruction",sure:"medium",how:T("The palace's roofline falling on 1 November 1755, simulated tile by tile from the panel's own picture: it shows the story, it was not measured.","O telhado do paço a cair a 1 de novembro de 1755, simulado azulejo a azulejo a partir da própria imagem do painel: mostra a história, não foi medido.")}}),
  mRec({id:"h2_fall_glb",kind:"model",role:"effect",name:"The roofline falls (Blender, a GLB with its clip)",file:"hero/H2/roofline_fall.glb",size:277484,home:"_wall",tier:"full",review:"approved",moves:true,still:"media:h2_fall_still",
    files:{lab:"hero/H2/roofline_fall.glb",unity:"hero/H2/roofline_fall.glb"},format:{clip:"fall",s:3.267,first_motion_s:0.2,still_from_s:3.03},
    fits:{wall:"lisbon_1755",box:[341,287.5,431,377.5],origin:[386,306],units:"cm",frame0:false,cover:{file:"hero/H2/roofline_cover_patch.png",box:[356,294,416,318]}},
    make:{how:"blender",tool:"Blender 5.2.3 by script (Cell Fracture 0.2.1, Bullet rigid bodies; the glTF exporter, unlit materials)",model:"",version:"5.2.3",inputs:["media:wall_source_commons"],when:"2026-11",
      steps:["the slab fractured into 40 cells, rigid bodies","baked to keyframes by hand","40 per-node clips merged into one clip, fall"]},inputRights:"prototype",
    source:{by:"TileStories, from Vitor Oliveira's photo (Flickr: Portuguese_eyes)",from:"Wikimedia Commons",url:COMMONS+"Museu_do_Azulejo_-_Lisboa_-_Portugal_(51193736496).jpg"},licence:"The project's own, from a CC BY-SA 2.0 photo (credited)",credit:T("TileStories · photo: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons","TileStories · foto: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons"),evidence:{kind:"reconstruction",sure:"medium",how:T("The palace's roofline falling on 1 November 1755, simulated tile by tile from the panel's own picture: it shows the story, it was not measured.","O telhado do paço a cair a 1 de novembro de 1755, simulado azulejo a azulejo a partir da própria imagem do painel: mostra a história, não foi medido.")}}),
  mRec({id:"h3_palace_layers",kind:"layers",role:"layer",name:"The palace front in four depth layers",file:"hero/H3/layer_0_sky.png",size:4544993,home:"pois/ribeira_palace",tier:"full",review:"approved",moves:false,
    files:{lab:[{file:"hero/H3/layer_0_sky.png",cm:0,box:[280,100,500,441.5]},{file:"hero/H3/layer_1_far_city.png",cm:1.2,box:[280,109,500,329]},{file:"hero/H3/layer_2_palace.png",cm:2.6,box:[280,298,500,362]},{file:"hero/H3/layer_3_quay.png",cm:4,box:[280,342,500,441.5]}],
      grout:{file:"hero/H3/grout_overlay.png",box:[280,100,500,441.5]}},format:{layers:4,cm:[0,1.2,2.6,4]},
    fits:{wall:"lisbon_1755",box:[280,100,500,441.5],frame0:true,feather_cm:3},
    make:{how:"code",tool:"OpenCV and hand cuts (hero/scripts/h3_layers.py); the depths set by Depth Anything V2 Small (an analysis model: it made no pixel)",version:"2026-11",inputs:["media:wall_source_commons"],when:"2026-11",
      steps:["the tile grid traced and taken out (OpenCV inpainting), back as one overlay that never moves","depths by band from Depth Anything V2 Small: 0, 1.2, 2.6, 4 cm","hand cuts along the roofs","the holes behind each layer mirrored and inpainted"]},inputRights:"prototype",
    source:{by:"TileStories, from Vitor Oliveira's photo (Flickr: Portuguese_eyes)",from:"Wikimedia Commons",url:COMMONS+"Museu_do_Azulejo_-_Lisboa_-_Portugal_(51193736496).jpg"},licence:"The project's own, from a CC BY-SA 2.0 photo (credited)",credit:T("TileStories · photo: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons","TileStories · foto: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons")}),
  mRec({id:"h3_carriage_cycle",kind:"sprite",role:"cutout",name:"The carriage's cycle (4 frames, a sprite sheet)",file:"hero/H3/carriage_sheet.png",size:126040,home:"_wall",tier:"full",review:"approved",moves:true,still:"media:h3_carriage_still",
    files:{lab:"hero/H3/carriage_sheet.png"},format:{frames:4,fps:8,w:164,h:77,facing:"left"},fits:{wall:"lisbon_1755",box:[22.25,332.75,63.25,352],frame0:true,cover:{file:"hero/H3/carriage_cover.png",box:[22.25,332.75,63.25,352]}},fallback:"look:wl_carriage",
    make:{how:"code",tool:"a hand cut-out and four hand warps (hero/scripts/h3_carriage.py)",version:"2026-11",inputs:["media:wall_source_commons"],when:"2026-11",steps:["cut from the registered photo with a hand polygon","four hand warps: the coach rocks, the legs swing, the head nods, the wheels turn","its place inpainted as a cover patch"]},inputRights:"prototype",
    source:{by:"TileStories, from Vitor Oliveira's photo (Flickr: Portuguese_eyes)",from:"Wikimedia Commons",url:COMMONS+"Museu_do_Azulejo_-_Lisboa_-_Portugal_(50043934777).jpg"},licence:"The project's own, from a CC BY-SA 2.0 photo (credited)",credit:T("TileStories · photo: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons","TileStories · foto: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons")}),
  /* round P10.8 (the developer, 2026-11-28; the hero agent's hero/H6/READY.json): the sound walk's two beds, ElevenLabs Sound Effects v3
     20 s loops (their seams checked), Drafts for the developer to judge on the wall; both very quiet (RMS -47 and -42 dBFS), so each
     carries its gain (format.gain_db: +20 dB the river, +12 dB the market) to sit as a bed under Azu's voice */
  mRec({id:"h6_bed_river",kind:"sound",role:"bed",name:"Sound · the river at the quay (20 s loop)",file:"hero/H6/sound_river_3.mp3",size:321035,home:"pois/ribeira_palace",tier:"full",review:"draft",moves:false,
    files:{lab:"hero/H6/sound_river_3.mp3",unity:"hero/H6/sound_river_3.mp3"},format:{s:20,loop:true,gain_db:20},fits:{wall:"lisbon_1755",part:"river",box:[150,382,640,441.5],pan:"hrtf"},
    make:{how:"generate",tool:"ElevenLabs Sound Effects",model:"eleven_text_to_sound_v3",version:"3",prompt:"gentle river water lapping at a stone quay, distant gulls, no voices, no music",takes:3,picked:3,cost:{usd:0,credits:660},when:"2026-11",steps:["loop on","seam check"]},inputRights:"own",
    source:{by:"Generated for TileStories",from:"ElevenLabs Sound Effects",url:""},licence:"ElevenLabs terms (to be checked for commercial use)",credit:T("Sound effects: ElevenLabs","Efeitos sonoros: ElevenLabs")}),
  mRec({id:"h6_bed_market",kind:"sound",role:"bed",name:"Sound · a far market (20 s loop)",file:"hero/H6/sound_market_1.mp3",size:321035,home:"pois/ribeira_palace",tier:"full",review:"draft",moves:false,
    files:{lab:"hero/H6/sound_market_1.mp3",unity:"hero/H6/sound_market_1.mp3"},format:{s:20,loop:true,gain_db:12},fits:{wall:"lisbon_1755",part:"palace_front",box:[280,280,500,390],pan:"hrtf"},
    make:{how:"generate",tool:"ElevenLabs Sound Effects",model:"eleven_text_to_sound_v3",version:"3",prompt:"a quiet 18th-century market murmur, far away, no clear words",takes:3,picked:1,cost:{usd:0,credits:660},when:"2026-11",steps:["loop on","seam check"]},inputRights:"own",
    source:{by:"Generated for TileStories",from:"ElevenLabs Sound Effects",url:""},licence:"ElevenLabs terms (to be checked for commercial use)",credit:T("Sound effects: ElevenLabs","Efeitos sonoros: ElevenLabs")}),
  /* round P10.9 (call 174 d: the prototype's media are drafts only, picked for the effect's wow; labDraft: a Draft the prototype plays on
     the wall, never a shipped build, mediaRung): the heroes' drafts on the wall. H4: the living quay, draft b's finished preview as it is (take 2:
     palette lock, motion mask, grout, ping-pong; the 720p take 3 waits for a finish: no H.264 encoder on this PC), on the River's
     Living panel (rp3), labelled Animated with AI. H6: the church door's cover patch (take 3) under the Twin-tower church's door, a grain
     pass in code hiding its outline (tw4); the palace in colour (take 2: a domed palace pasted in, the most striking) revealed along the
     tile grid by the Repaint host (rp6), Reconstruction · AI */
  mRec({id:"h4_quay_living",kind:"video",role:"living",name:"The quay, living (Gemini Omni, a draft: take 2, finished, ping-pong)",file:"hero/H4/quay_living_draft_stacked.mp4",size:478271,home:"pois/ribeira_palace",tier:"full",review:"draft",labDraft:true,moves:true,still:"media:h4_quay_still",
    files:{lab:"hero/H4/quay_living_draft_stacked.mp4",unity:"hero/H4/quay_living_draft_stacked.mp4"},format:{codec:"h264-stacked-alpha",w:1280,h:376,fps:24,s:11.92,loop:"pingpong"},
    fits:{wall:"lisbon_1755",box:[190,380,400,441.5],frame0:true,feather_cm:2,grout:true,palette:"panel"},fallback:"look:wl_flow_river",
    make:{how:"generate",tool:"Gemini API",model:"gemini-omni-1.2-flash",version:"001",inputs:["media:wall_source_commons"],prompt:"study 6's prompt + two holding sentences (hero/H4/READY.json prompt_c_adds)",takes:3,picked:2,cost:{usd:1.1765},when:"2026-11",
      steps:["360p drafts","palette lock","frame 0 = the wall","motion mask","grout","ping-pong","stacked alpha"]},inputRights:"prototype",
    source:{by:"Generated for TileStories from Vitor Oliveira's photo",from:"Gemini API",url:""},licence:"The project's own (an AI draft from a CC BY-SA 2.0 photo, credited)",credit:T("Animated with Gemini · photo: Vitor Oliveira, CC BY-SA 2.0","Animado com Gemini · foto: Vitor Oliveira, CC BY-SA 2.0"),evidence:{kind:"record"}}),
  mRec({id:"h4_quay_still",kind:"picture",name:"The quay at rest (H4's still: frame 0, the wall)",file:"hero/H4/quay_living_draft_first.png",size:967014,home:"pois/ribeira_palace",tier:"full",review:"draft",labDraft:true,
    make:{how:"code",tool:"the living quay's frame 0",when:"2026-11"},inputRights:"prototype",source:{by:"TileStories, from Vitor Oliveira's photo",from:"Wikimedia Commons",url:""},licence:"The project's own, from a CC BY-SA 2.0 photo (credited)",credit:T("TileStories · photo: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons","TileStories · foto: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons")}),
  mRec({id:"h6_door_cover",kind:"picture",role:"cover",name:"The church door's cover patch (plain wall, a draft: take 3)",file:"hero/H6/door_cover.png",size:23508,home:"_wall",tier:"full",review:"draft",labDraft:true,
    files:{lab:"hero/H6/door_cover.png"},format:{w:88,h:128,px_per_unit:4,grain:true},fits:{wall:"lisbon_1755",box:[523,332,545,364]},
    make:{how:"generate",tool:"Gemini API",model:"gemini-nano-banana-2.1",version:"2.1",inputs:["media:wall_source_commons"],takes:4,picked:3,cost:{usd:0.1605},when:"2026-11",steps:["ECC align","colour map onto the wall","cut to the door + 3 Lab px, feathered","the grain pass in code (the wall's own glaze over it)"]},inputRights:"prototype",
    source:{by:"Generated for TileStories from Vitor Oliveira's photo",from:"Gemini API",url:""},licence:"The project's own (an AI draft from a CC BY-SA 2.0 photo, credited)",credit:T("Restored with Gemini · photo: Vitor Oliveira, CC BY-SA 2.0","Restaurado com Gemini · foto: Vitor Oliveira, CC BY-SA 2.0"),
    evidence:{kind:"reconstruction",sure:"medium",how:T("Restored infill: plain wall drawn where the door is, so the door can open; it is labelled as restored.","Preenchimento restaurado: parede lisa desenhada onde está a porta, para que a porta possa abrir; está marcado como restaurado.")}}),
  mRec({id:"h6_palace_colour",kind:"picture",role:"repaint",name:"The palace in colour (a reconstruction, a draft: take 2)",file:"hero/H6/takes/colour_take2.jpg",size:1063362,home:"pois/ribeira_palace",tier:"full",review:"draft",labDraft:true,
    files:{lab:"hero/H6/takes/colour_take2.jpg"},format:{w:2752,h:1536,reveal:"grid"},fits:{wall:"lisbon_1755",box:[280,273.125,500,396.875],grout:true},fallback:"look:wl_colour",
    make:{how:"generate",tool:"Gemini API",model:"gemini-3-pro-image",version:"3",inputs:["media:wall_source_commons","media:paco_hero"],takes:6,picked:2,cost:{usd:0.8259},when:"2026-11"},inputRights:"prototype",
    source:{by:"Generated for TileStories from Vitor Oliveira's photo and Dirk Stoop's painting (c. 1662, public domain)",from:"Gemini API",url:""},licence:"The project's own (an AI draft, credited)",credit:T("Repainted with Gemini · after Dirk Stoop, c. 1662 · photo: Vitor Oliveira, CC BY-SA 2.0","Repintado com Gemini · segundo Dirk Stoop, c. 1662 · foto: Vitor Oliveira, CC BY-SA 2.0"),
    evidence:{kind:"reconstruction",sure:"low",how:T("A draft: the palace as it may have looked in colour, painted by AI after the 1662 painting by Dirk Stoop. The historian checks it before any final.","Um rascunho: o paço como talvez fosse a cores, pintado por IA a partir da pintura de Dirk Stoop de 1662. O historiador verifica-o antes de qualquer versão final.")}}),
  /* round P10.9 (the hero agent's hero/H7/READY.json, read at the round's end: the one swap): E3's act files on the palace's region,
     drafts the prototype plays (labDraft). Act 3: the AI draft take 1 (the panel itself seems rebuilt: Reconstruction · AI), the library
     pick (an old painting of the square, recoloured by code: Reconstruction) its other choice; act 4: a photo of today from the river
     (CC BY 4.0, its credit shown) */
  mRec({id:"h7_act3_ai_take1",kind:"picture",role:"repaint",name:"The rebuilt Pombaline square (an AI draft, take 1)",file:"hero/H7/act3_ai_take1.jpg",size:626220,home:"pois/ribeira_palace",tier:"full",review:"draft",labDraft:true,
    files:{lab:"hero/H7/act3_ai_take1.jpg"},fits:{wall:"lisbon_1755",box:[280,273.125,500,396.875],grout:true},fallback:"scene:quake1755.rebuild",
    make:{how:"generate",tool:"Gemini API",model:"gemini-nano-banana-2.1",version:"2.1",inputs:["media:wall_source_commons"],takes:2,picked:1,cost:{usd:0.0414},when:"2026-11",steps:["1K on the palace crop","resized to 1760 x 990","chroma lock onto the wall's cobalt axis","the grout overlay on top"]},inputRights:"prototype",
    source:{by:"Generated for TileStories",from:"Gemini API (Nano Banana 2.1)",url:""},licence:"Google Gemini API terms (to be checked for commercial use)",credit:T("Image: Google Gemini (AI), draft · photo: Vitor Oliveira, CC BY-SA 2.0","Imagem: Google Gemini (IA), rascunho · foto: Vitor Oliveira, CC BY-SA 2.0"),
    evidence:{kind:"reconstruction",sure:"low",how:T("An AI draft of the rebuilt Pombaline square painted on the panel: the arcaded wings, the arch and the statue where the palace stood. The historian checks it.","Um rascunho por IA da praça pombalina reconstruída, pintada no painel: as alas com arcadas, o arco e a estátua onde estava o paço. O historiador verifica-o.")}}),
  /* round Time 80 % (A3, L1): Night's painted part, the palace crop at night (a draft, take 1 of 2: hero/scripts/t3_night.py, Nano
     Banana 2.1, $0.09 for both): drawn on the palace's region at the Day axis's Night, over the night grade */
  mRec({id:"t3_night",kind:"picture",role:"repaint",name:"The palace at night (an AI draft, take 1)",file:"assets/media/t3_night_take1.jpg",size:386980,home:"pois/ribeira_palace",tier:"full",review:"draft",labDraft:true,depicts:"c. 1700",
    files:{lab:"assets/media/t3_night_take1.jpg"},fits:{wall:"lisbon_1755",box:[280,273.125,500,396.875]},fallback:"look:tod_night",
    make:{how:"generate",tool:"Gemini API",model:"gemini-nano-banana-2.1",version:"2.1",inputs:["media:wall_source_commons"],takes:2,picked:1,cost:{usd:0.091},when:"2026-11",steps:["1K on H7's palace crop","resized to 1760 x 990"]},inputRights:"prototype",
    source:{by:"Generated for TileStories",from:"Gemini API (Nano Banana 2.1)",url:""},licence:"Google Gemini API terms (to be checked for commercial use)",credit:T("Image: Google Gemini (AI), draft · photo: Vitor Oliveira, CC BY-SA 2.0","Imagem: Google Gemini (IA), rascunho · foto: Vitor Oliveira, CC BY-SA 2.0"),
    evidence:{kind:"reconstruction",sure:"low",how:T("An AI draft of the panel at night: the same buildings, a darker cobalt sky, candlelight in some windows. How the city was lit around 1700 is for the historian to check.","Um rascunho por IA do painel à noite: os mesmos edifícios, um céu de cobalto mais escuro, luz de velas em algumas janelas. Como a cidade se iluminava por volta de 1700 fica para o historiador verificar.")}}),
  /* round 80 % Stories (F5, _4.9 §5.7; call 178's five-story pilot): the tile comic's panels, drawn for a story where the painting cannot show
     its beat (S2's ship and ravens, S3's opera house), each a beat's media with the role Panel (revealed tile by tile beside its place, the
     reel's frame), labelled as the app's drawing; and the library's engravings first (Wikimedia Commons, public domain, recoloured by code
     into the tile's blue): Lisbon's arms (S2), Le Bas's ruins of the opera (S3). hero/scripts/s11_media.py, ledger run s11 */
  mRec({id:"s11_s2_panel",kind:"picture",role:"panel",name:"S2's panel: the ship and the two ravens (an AI draft, take 1)",file:"assets/media/s11_s2_panel_take1.jpg",size:855161,home:"_wall",tier:"full",review:"draft",labDraft:true,
    files:{lab:"assets/media/s11_s2_panel_take1.jpg"},format:{w:1024,h:1024,reveal:"grid",tiles:8},
    make:{how:"generate",tool:"Gemini API",model:"gemini-nano-banana-2.1",version:"2.1",inputs:["media:wall_source_commons"],takes:2,picked:1,cost:{usd:0.0823},when:"2026-11",steps:["1K square, the wall's palace crop as the style reference"]},inputRights:"prototype",
    source:{by:"Generated for TileStories",from:"Gemini API (Nano Banana 2.1)",url:""},licence:"Google Gemini API terms (to be checked for commercial use)",credit:T("Drawn for you by the app · Google Gemini (AI), a draft","Desenhado para si pela app · Google Gemini (IA), rascunho"),
    evidence:{kind:"reconstruction",sure:"low",how:T("The legend drawn as a tile picture: a ship on the river with a raven at each end, as on Lisbon's arms. It shows the legend, not an event anyone saw.","A lenda desenhada como um painel de azulejo: um navio no rio com um corvo em cada ponta, como nas armas de Lisboa. Mostra a lenda, não algo que alguém viu.")}}),
  mRec({id:"s11_s3_panel",kind:"picture",role:"panel",name:"S3's panel: the opera house by the river (an AI draft, take 1)",file:"assets/media/s11_s3_panel_take1.jpg",size:942972,home:"pois/ribeira_palace",tier:"full",review:"draft",labDraft:true,depicts:"1755",
    files:{lab:"assets/media/s11_s3_panel_take1.jpg"},format:{w:1024,h:1024,reveal:"grid",tiles:8},
    make:{how:"generate",tool:"Gemini API",model:"gemini-nano-banana-2.1",version:"2.1",inputs:["media:wall_source_commons"],takes:2,picked:1,cost:{usd:0.0822},when:"2026-11",steps:["1K square, the wall's palace crop as the style reference"]},inputRights:"prototype",
    source:{by:"Generated for TileStories",from:"Gemini API (Nano Banana 2.1)",url:""},licence:"Google Gemini API terms (to be checked for commercial use)",credit:T("Drawn for you by the app · Google Gemini (AI), a draft","Desenhado para si pela app · Google Gemini (IA), rascunho"),
    evidence:{kind:"reconstruction",sure:"low",how:T("Imagined: the Ópera do Tejo is not in the tiles (they were painted about fifty years before it), and no picture of its front survives for sure. The historian checks it against Le Bas's engraving of its ruins.","Imaginada: a Ópera do Tejo não está nos azulejos (foram pintados uns cinquenta anos antes) e não há imagem segura da sua fachada. O historiador compara-a com a gravura das ruínas de Le Bas.")}}),
  mRec({id:"s11_s2_arms",kind:"picture",role:"keyframe",name:"Lisbon's arms, the ship and the ravens (a 19th-century print, recoloured by code)",file:"assets/media/s11_s2_arms.jpg",size:67820,home:"_wall",tier:"full",review:"draft",labDraft:true,
    files:{lab:"assets/media/s11_s2_arms.jpg"},format:{w:403,h:467},
    make:{how:"stock",tool:"Wikimedia Commons + code (recoloured into the tile's blue)",takes:1,picked:1,cost:{usd:0},when:"2026-11"},inputRights:"pd",
    source:{by:"Unknown author (Archivo historico nº 34, 1890)",from:"Wikimedia Commons",url:"https://commons.wikimedia.org/wiki/File:Bras%C3%A3o_de_Lisboa_-_Archivo_historico_N%C2%BA34_(1890).jpg"},licence:"Public domain",
    credit:T("Lisbon's arms, from the Archivo histórico (19th century). Public domain, via Wikimedia Commons","Brasão de Lisboa, do Archivo histórico (século XIX). Domínio público, via Wikimedia Commons"),evidence:{kind:"record",sure:"high",how:T("A print of the city's arms: the ship with a raven at the bow and one at the stern.","Uma impressão das armas da cidade: o navio com um corvo na proa e outro na popa.")}}),
  /* Time, part 2: the year's sounds (13 June, Christmas: world/sound-walk.js's date beds), library sounds only (CC0, public domain),
     Wikimedia Commons' MP3 of each file, unedited. Drafts */
  mRec({id:"sfx_june13_fireworks",kind:"sound",role:"bed",name:"Sound · Fireworks in the distance (46 s)",file:"sfx/time/june13_fireworks.mp3",size:732027,home:"_wall",tier:"full",review:"draft",labDraft:true,
    format:{s:46,loop:true},make:{how:"stock",tool:"Wikimedia Commons (its MP3 transcode)",takes:1,picked:1,cost:{usd:0},when:"2026-11"},inputRights:"pd",
    source:{by:"ezwa",from:"Wikimedia Commons",url:"https://commons.wikimedia.org/wiki/File:Fireworks_in_distance_3.ogg"},licence:"Public domain",
    credit:T("Fireworks: ezwa, public domain, via Wikimedia Commons","Fogo de artifício: ezwa, domínio público, via Wikimedia Commons")}),
  mRec({id:"sfx_christmas_bells",kind:"sound",role:"bed",name:"Sound · Christmas bells (64 s)",file:"sfx/time/christmas_bells.mp3",size:1687773,home:"_wall",tier:"full",review:"draft",labDraft:true,
    format:{s:64,loop:true},make:{how:"stock",tool:"Wikimedia Commons (its MP3 transcode)",takes:1,picked:1,cost:{usd:0},when:"2026-11"},inputRights:"pd",
    source:{by:"Mxsmanic",from:"Wikimedia Commons (2011 Christmas bells at Notre-Dame de Paris, an excerpt)",url:"https://commons.wikimedia.org/wiki/File:2011_Christmas_bells_at_Notre-Dame_de_Paris_(excerpt).wav"},licence:"CC0",
    credit:T("Bells: Mxsmanic, CC0, via Wikimedia Commons","Sinos: Mxsmanic, CC0, via Wikimedia Commons")}),
  /* (80 → 100 % · The map, part 2, S1) the day's beds (world/sound-walk.js daySounds): CC0 recordings from Freesound (its HQ MP3 previews,
     unedited; fetched by the Architect, the ids and authors below), Drafts. Dawn birds: the ocean dawn chorus, the plain dawn chorus its
     second take; the night watchman composed: the crickets' loop, his steps and his hand bell now and then */
  mRec({id:"sfx_dawn_chorus_ocean",kind:"sound",role:"bed",name:"Sound · Dawn chorus near the ocean (89 s)",file:"sfx/time/dawn_chorus_ocean.mp3",size:2038960,home:"_wall",tier:"full",review:"draft",labDraft:true,
    format:{s:89,loop:true},make:{how:"stock",tool:"Freesound (its HQ MP3 preview)",takes:2,picked:1,cost:{usd:0},when:"2026-11"},inputRights:"pd",
    source:{by:"jackmichaelking",from:"Freesound, sound 518670 (Dawn chorus distant ocean.WAV)",url:"https://freesound.org/people/jackmichaelking/sounds/518670/"},licence:"CC0",
    credit:T("Dawn birds: jackmichaelking, CC0, via Freesound","Pássaros da madrugada: jackmichaelking, CC0, via Freesound")}),
  mRec({id:"sfx_dawn_chorus",kind:"sound",role:"bed",name:"Sound · Dawn chorus (174 s, the second take)",file:"sfx/time/dawn_chorus.mp3",size:4006400,home:"_wall",tier:"full",review:"draft",labDraft:true,
    format:{s:174,loop:true},make:{how:"stock",tool:"Freesound (its HQ MP3 preview)",takes:2,picked:2,cost:{usd:0},when:"2026-11"},inputRights:"pd",
    source:{by:"squashy555",from:"Freesound, sound 269244 (dawn chorus.wav)",url:"https://freesound.org/people/squashy555/sounds/269244/"},licence:"CC0",
    credit:T("Dawn chorus: squashy555, CC0, via Freesound","Coro da madrugada: squashy555, CC0, via Freesound")}),
  mRec({id:"sfx_night_crickets",kind:"sound",role:"bed",name:"Sound · Crickets at night (169 s)",file:"sfx/time/night_crickets.mp3",size:3947184,home:"_wall",tier:"full",review:"draft",labDraft:true,
    format:{s:169,loop:true},make:{how:"stock",tool:"Freesound (its HQ MP3 preview)",takes:1,picked:1,cost:{usd:0},when:"2026-11"},inputRights:"pd",
    source:{by:"Defelozedd94",from:"Freesound, sound 522298 (Crickets At Night - Clean sound)",url:"https://freesound.org/people/Defelozedd94/sounds/522298/"},licence:"CC0",
    credit:T("Crickets: Defelozedd94, CC0, via Freesound","Grilos: Defelozedd94, CC0, via Freesound")}),
  mRec({id:"sfx_watch_steps",kind:"sound",role:"effect",name:"Sound · The watchman's steps (14 s)",file:"sfx/time/watch_steps.mp3",size:337920,home:"_wall",tier:"full",review:"draft",labDraft:true,
    format:{s:14},make:{how:"stock",tool:"Freesound (its HQ MP3 preview)",takes:1,picked:1,cost:{usd:0},when:"2026-11"},inputRights:"pd",
    source:{by:"Jess_Weddle_6121",from:"Freesound, sound 695945 (accented steps .wav)",url:"https://freesound.org/people/Jess_Weddle_6121/sounds/695945/"},licence:"CC0",
    credit:T("Steps: Jess_Weddle_6121, CC0, via Freesound","Passos: Jess_Weddle_6121, CC0, via Freesound")}),
  mRec({id:"sfx_hand_bell",kind:"sound",role:"effect",name:"Sound · The watchman's hand bell (9 s)",file:"sfx/time/hand_bell.mp3",size:206784,home:"_wall",tier:"full",review:"draft",labDraft:true,
    format:{s:9},make:{how:"stock",tool:"Freesound (its HQ MP3 preview)",takes:1,picked:1,cost:{usd:0},when:"2026-11"},inputRights:"pd",
    source:{by:"WebbFilmsUK",from:"Freesound, sound 200318 (Hand Bell.wav)",url:"https://freesound.org/people/WebbFilmsUK/sounds/200318/"},licence:"CC0",
    credit:T("Hand bell: WebbFilmsUK, CC0, via Freesound","Sineta: WebbFilmsUK, CC0, via Freesound")}),
  /* Time, part 2: the zoom's own pictures (the earthquake's zoom ruler: Noon and the day after), two plates of Le Bas's 1757 Recueil
     des plus belles ruines de Lisbonne (BnF, via Wikimedia Commons, public domain), cropped to the plate. Drafts picked for the zoom */
  mRec({id:"lebas_patriarchal_tower",kind:"picture",role:"keyframe",caption:T("The Patriarchal tower in ruins, engraved in 1757","A Torre da Patriarcal em ruínas, gravada em 1757"),name:"The Patriarchal tower in ruins (Le Bas, 1757)",file:"assets/lebas_1757_patriarchal_tower.jpg",size:181002,home:"pois/ribeira_palace",tier:"full",review:"draft",labDraft:true,depicts:"1755",
    format:{w:845,h:573},make:{how:"stock",tool:"Wikimedia Commons (the plate cropped from its page)",takes:1,picked:1,cost:{usd:0},when:"2026-11"},inputRights:"pd",
    source:{by:"Jacques-Philippe Le Bas",from:"Wikimedia Commons (BnF Gallica btv1b52517404c, plate 3 of 14)",url:"https://commons.wikimedia.org/wiki/File:Colle%C3%A7ao_de_algunes_ruinas_de_Lisboa_causadas_pelo_terremoto_e_pelo_fogo_do_primeiro_de_novembro_do_anno_1755_-_btv1b52517404c_(03_of_14).jpg"},licence:"Public domain",
    credit:T("Jacques-Philippe Le Bas, 1757. Public domain, via Wikimedia Commons","Jacques-Philippe Le Bas, 1757. Domínio público, via Wikimedia Commons"),evidence:{kind:"record",sure:"high",how:T("An engraving of 1757, from drawings made in the ruins: the tower beside the palace after the earthquake and the fire.","Uma gravura de 1757, a partir de desenhos feitos nas ruínas: a torre junto ao paço depois do terramoto e do incêndio.")}}),
  mRec({id:"lebas_patriarchal_square",kind:"picture",role:"keyframe",caption:T("The Patriarchal square in ruins, engraved in 1757","A Praça da Patriarcal em ruínas, gravada em 1757"),name:"The Patriarchal square in ruins (Le Bas, 1757)",file:"assets/lebas_1757_patriarchal_square.jpg",size:198771,home:"pois/ribeira_palace",tier:"full",review:"draft",labDraft:true,depicts:"1755",
    format:{w:896,h:579},make:{how:"stock",tool:"Wikimedia Commons (the plate cropped from its page)",takes:1,picked:1,cost:{usd:0},when:"2026-11"},inputRights:"pd",
    source:{by:"Jacques-Philippe Le Bas",from:"Wikimedia Commons (BnF Gallica btv1b52517404c, plate 13 of 14)",url:"https://commons.wikimedia.org/wiki/File:Colle%C3%A7ao_de_algunes_ruinas_de_Lisboa_causadas_pelo_terremoto_e_pelo_fogo_do_primeiro_de_novembro_do_anno_1755_-_btv1b52517404c_(13_of_14).jpg"},licence:"Public domain",
    credit:T("Jacques-Philippe Le Bas, 1757. Public domain, via Wikimedia Commons","Jacques-Philippe Le Bas, 1757. Domínio público, via Wikimedia Commons"),evidence:{kind:"record",sure:"high",how:T("An engraving of 1757, from drawings made in the ruins: the square beside the palace, its buildings broken and burnt.","Uma gravura de 1757, a partir de desenhos feitos nas ruínas: a praça junto ao paço, os seus edifícios partidos e queimados.")}}),
  mRec({id:"s11_s3_ruins",kind:"picture",role:"keyframe",name:"The ruins of the opera (Le Bas, 1757, recoloured by code)",file:"assets/media/s11_s3_lebas_ruins.jpg",size:436848,home:"pois/ribeira_palace",tier:"full",review:"draft",labDraft:true,depicts:"1757",
    files:{lab:"assets/media/s11_s3_lebas_ruins.jpg"},format:{w:1280,h:960},
    make:{how:"stock",tool:"Wikimedia Commons + code (recoloured into the tile's blue)",takes:1,picked:1,cost:{usd:0},when:"2026-11"},inputRights:"pd",
    source:{by:"Jacques-Philippe Le Bas",from:"Wikimedia Commons",url:"https://commons.wikimedia.org/wiki/File:Opera_do_Tejo_ruins_by_Jacques_Philippe_Le_Bas_1757.jpg"},licence:"Public domain",
    credit:T("Jacques-Philippe Le Bas, 1757. Public domain, via Wikimedia Commons","Jacques-Philippe Le Bas, 1757. Domínio público, via Wikimedia Commons"),evidence:{kind:"record",sure:"high",how:T("An engraving of the opera house's ruins after the earthquake, from Le Bas's 1757 series.","Uma gravura das ruínas da casa da ópera depois do terramoto, da série de Le Bas de 1757.")}}),
  mRec({id:"h7_act3_vista",kind:"picture",role:"repaint",name:"The rebuilt square, after an old painting (recoloured by code, a draft)",file:"hero/H7/act3_vista_terreiro.jpg",size:443710,home:"pois/ribeira_palace",tier:"full",review:"draft",labDraft:true,
    files:{lab:"hero/H7/act3_vista_terreiro.jpg"},fits:{wall:"lisbon_1755",box:[280,273.125,500,396.875],grout:true},fallback:"scene:quake1755.rebuild",
    make:{how:"stock",tool:"Wikimedia Commons + code (palette lock, glaze, grout)",takes:1,picked:1,cost:{usd:0},when:"2026-11"},inputRights:"pd",
    source:{by:"Unknown author",from:"Wikimedia Commons",url:"https://commons.wikimedia.org/wiki/File:Vista_do_Terreiro_do_Pa%C3%A7o,_s%C3%A9c._XVIII.png"},licence:"Public domain",credit:T("Unknown author, 18th century. Public domain, via Wikimedia Commons","Autor desconhecido, século XVIII. Domínio público, via Wikimedia Commons"),
    evidence:{kind:"reconstruction",sure:"low",how:T("An imagined view of the square as first planned (domed corner towers never built so), recoloured by code into the panel's blue: the historian checks it.","Uma vista imaginada da praça tal como primeiro planeada (torres de cúpula nunca construídas assim), recolorida por código no azul do painel: o historiador verifica-a.")}}),
  mRec({id:"h7_act4_today",kind:"picture",role:"keyframe",name:"Today's river front (a photo from the Tagus)",file:"hero/H7/act4_today_halun_9656.jpg",size:626913,home:"pois/ribeira_palace",tier:"full",review:"draft",labDraft:true,
    files:{lab:"hero/H7/act4_today_halun_9656.jpg"},fits:{wall:"lisbon_1755",box:[280,273.125,500,396.875],grout:false,blend:"crossfade"},
    make:{how:"stock",tool:"Wikimedia Commons + code (crop, a gentle grade)",takes:1,picked:1,cost:{usd:0},when:"2026-11"},inputRights:"open",
    source:{by:"Jakub Hałun",from:"Wikimedia Commons",url:"https://commons.wikimedia.org/wiki/File:View_of_Pra%C3%A7a_do_Com%C3%A9rcio_from_the_Tagus_River_in_Lisbon,_20250604_2038_9656.jpg"},licence:"CC BY 4.0",
    credit:T("Photo: Jakub Hałun, CC BY 4.0, via Wikimedia Commons","Foto: Jakub Hałun, CC BY 4.0, via Wikimedia Commons"),depicts:"2025",evidence:{kind:"photo",sure:"high",how:T("A photo from the Tagus, 4 June 2025: the arch, the statue and the east wing.","Uma fotografia tirada do Tejo, a 4 de junho de 2025: o arco, a estátua e a ala nascente.")}}),
  /* round P10.9 (E3): the acts' own records, the code's patches until their files come (call 174 d: then one swap): the rebuilding's
     arcades (a tinted repaint by code: Reconstruction) and today's river front (its colours by code until its photo, which carries its credit) */
  mRec({id:"scene_rebuild1758",kind:"scene",make:{how:"code"},inputRights:"own",name:"The rebuilding, 1758 (act 3 of the scene)",file:"",size:0,tier:"full",moves:true,still:"media:scene_rebuild1758_still",home:"_wall",review:"approved",
    source:{by:"TileStories, after Pombal's plan for the Baixa",from:"the project",url:""},licence:"The project's own",credit:T("TileStories","TileStories"),
    evidence:{kind:"reconstruction",sure:"medium",how:T("The Praça do Comércio's arcades as the plan of 1758 laid them out, painted by code over the palace's place: an impression of the rebuilding, not a measured drawing.","As arcadas da Praça do Comércio tal como o plano de 1758 as traçou, pintadas por código no lugar do paço: uma impressão da reconstrução, não um desenho medido.")}}),
  mRec({id:"scene_today",kind:"scene",make:{how:"code"},inputRights:"own",name:"Today's river front (act 4 of the scene)",file:"",size:0,tier:"full",moves:true,still:"media:scene_today_still",home:"_wall",review:"approved",
    source:{by:"TileStories",from:"the project",url:""},licence:"The project's own",credit:T("TileStories","TileStories"),
    evidence:{kind:"reconstruction",sure:"low",how:T("Today's square in its colours, painted by code over the palace's place until its photo comes: an impression, not a photograph.","A praça de hoje nas suas cores, pintada por código no lugar do paço até chegar a sua fotografia: uma impressão, não uma fotografia.")}}),
  /* round L1c: the two acts' stills (Reduce Motion, a still capture, while it loads), each a draft capture of its own act on the palace
     (the scene playing in the Lab, cropped to the palace): the project's own, as its scene; a final still comes with the act's own file */
  mRec({id:"scene_rebuild1758_still",kind:"picture",caption:T("The rebuilding, 1758: the scene's still","A reconstrução, 1758: a imagem fixa da cena"),name:"The rebuilding, 1758 · its still (a capture of act 3)",file:"assets/scene_rebuild1758_still.jpg",size:32915,tier:"full",home:"_wall",review:"approved",
    make:{how:"code"},inputRights:"own",source:{by:"A still of the scene (the Lab's capture)",from:"the project",url:""},licence:"The project's own",credit:T("TileStories","TileStories"),
    evidence:{kind:"reconstruction",sure:"medium",how:T("A still of act 3: the arcades as the plan of 1758 laid them out, painted by code: an impression, not a measured drawing.","Uma imagem fixa do ato 3: as arcadas tal como o plano de 1758 as traçou, pintadas por código: uma impressão, não um desenho medido.")}}),
  mRec({id:"scene_today_still",kind:"picture",caption:T("Today's river front: the scene's still","A frente ribeirinha de hoje: a imagem fixa da cena"),name:"Today's river front · its still (a capture of act 4)",file:"assets/scene_today_still.jpg",size:20664,tier:"full",home:"_wall",review:"approved",
    make:{how:"code"},inputRights:"own",source:{by:"A still of the scene (the Lab's capture)",from:"the project",url:""},licence:"The project's own",credit:T("TileStories","TileStories"),
    evidence:{kind:"reconstruction",sure:"low",how:T("A still of act 4: today's square painted by code over the palace's place: an impression, not a photograph.","Uma imagem fixa do ato 4: a praça de hoje pintada por código no lugar do paço: uma impressão, não uma fotografia.")}}),
  /* round B2 (_4.10 §5.1, M1-M3): the map layers, baked into the wall's units from open map data (world/geo-plan.js geoBake: the
     baked lines are written into each record's baked field at the bake; a new fit bakes them again); never Google's (the build refuses
     it); the credit shows while a layer shows. Unity: MapLayerAsset entries in the wall's MediaLibrary */
  mRec({id:"geo_streets",kind:"map",make:{how:"geo",from:["osm"],tool:"world/geo-plan.js geoBake"},inputRights:"open",name:"Today's streets (a map layer, baked)",file:"",size:0,tier:"essential",moves:false,home:"_wall",review:"approved",
    source:{by:"OpenStreetMap contributors",from:"OpenStreetMap, one Overpass API query (world/geo-osm-lab.js)",url:"https://www.openstreetmap.org/copyright"},licence:"ODbL 1.0 (Open Database License)",credit:T("© OpenStreetMap contributors","© contribuidores do OpenStreetMap"),
    evidence:{kind:"data",sure:"medium",how:T("Today's main streets from OpenStreetMap, projected onto the painting through the wall's georeference: where they run today, drawn to the fit's error (Places › The wall › Tracking › Georeference).","As ruas principais de hoje, do OpenStreetMap, projetadas na pintura pela georreferência da parede: por onde passam hoje, desenhadas com o erro do ajuste.")}}),
  mRec({id:"geo_shore",kind:"map",make:{how:"geo",from:["osm"],tool:"world/geo-plan.js geoBake"},inputRights:"open",name:"Today's shoreline (a map layer, baked)",file:"",size:0,tier:"essential",moves:false,home:"_wall",review:"approved",
    source:{by:"OpenStreetMap contributors",from:"OpenStreetMap, one Overpass API query (world/geo-osm-lab.js)",url:"https://www.openstreetmap.org/copyright"},licence:"ODbL 1.0 (Open Database License)",credit:T("© OpenStreetMap contributors","© contribuidores do OpenStreetMap"),
    evidence:{kind:"data",sure:"medium",how:T("Today's riverbank (OpenStreetMap's coastline) projected onto the painting: the land the city won from the Tagus lies between it and the painted quay.","A margem de hoje (a linha de costa do OpenStreetMap) projetada na pintura: a terra que a cidade ganhou ao Tejo fica entre ela e o cais pintado.")}}),
  mRec({id:"geo_spots",kind:"map",make:{how:"geo",from:["osm","wikidata","author"],tool:"world/geo-plan.js geoBake"},inputRights:"open",name:"Where each place stands today (a map layer, baked)",file:"",size:0,tier:"essential",moves:false,home:"_wall",review:"approved",
    source:{by:"OpenStreetMap contributors",from:"OpenStreetMap, one Overpass API query (world/geo-osm-lab.js)",url:"https://www.openstreetmap.org/copyright"},licence:"ODbL 1.0 (Open Database License)",credit:T("© OpenStreetMap contributors","© contribuidores do OpenStreetMap"),
    evidence:{kind:"data",sure:"medium",how:T("Each place's spot today (Places › the place › What it is › Today), projected onto the painting: the building, or the site where it stood.","O lugar de hoje de cada sítio, projetado na pintura: o edifício, ou o lugar onde esteve.")}}),
  /* round P9.4 (call 117, the asset maker's hero/H2c/READY.json): the quake's cracks as an asset, a crack mask over the whole wall (its
     colour and coverage: a dark core, a light chipped-glaze edge on the lit side, a faint shadow, the chips) with its reveal map (each
     pixel the time its nearest crack appears, 0 the palace, 1 the last: linear data); played by the scene's cracks part, its progress
     eased; Fun stops at 0.35 (the palace's part of the wall). Drawn by code (Python by script, no AI; only the joints measured on the
     Lab photo): our own. Its still is itself, fully revealed. Its code twin the scene's hairlines (world/wall-scene.js). Played by the
     brief (P9.4 B): the developer's look at the print confirms it */
  mRec({id:"h2c_cracks",kind:"picture",role:"mask",name:"The quake's cracks (a crack mask and its reveal map)",file:"hero/H2c/crack_mask_2x.png",size:425690,home:"_wall",tier:"full",review:"approved",moves:true,still:"media:h2c_cracks",
    files:{lab:"hero/H2c/crack_mask_2x.png",reveal:"hero/H2c/crack_reveal_2x.png",unity:"hero/H2c/crack_mask_2x.png"},format:{w:2560,h:1766,px_per_unit:4,reveal:"time",soft:0.015,ease:"out2",fun_k:0.35},
    fits:{wall:"lisbon_1755",box:[0,0,640,441.5],frame0:false},fallback:"scene:quake1755.cracks",
    make:{how:"code",tool:"Python (numpy, OpenCV) by script (hero/scripts/h2c_cracks.py, seeded)",version:"2026-11",inputs:[],when:"2026-11",
      steps:["the joints fitted on the wall's photo (their places only, no pixel)","a seeded network out from the palace along the joints, cracks across the glaze, chips","rendered at 4 px a Lab px: the core, the lit edge, the shadow; the reveal map the nearest crack's time"]},inputRights:"own",
    source:{by:"TileStories",from:"the project",url:""},licence:"The project's own",credit:T("TileStories","TileStories"),
    evidence:{kind:"reconstruction",sure:"low",how:T("The cracks of 1 November 1755 drawn along the tiles' joints and across the glaze to tell the story: where each one ran is not known.","As fendas de 1 de novembro de 1755 desenhadas pelas juntas dos azulejos e pelo vidrado para contar a história: não se sabe por onde correu cada uma.")}}),
  /* the stills (D8: every moving record has one): the fall's end, the shards at rest on the street; the carriage's cut-out at rest */
  mRec({id:"h2_fall_still",kind:"picture",name:"The roofline fallen (H2's still: the shards at rest)",file:"hero/H2/roofline_fall_end.png",size:230293,home:"_wall",tier:"full",review:"approved",caption:T("The palace's roofline fallen, its tiles on the street","O telhado do paço caído, os azulejos na rua"),
    make:{how:"blender",tool:"Blender 5.2.3 (the fall's last frame)",when:"2026-11"},inputRights:"prototype",source:{by:"TileStories, from Vitor Oliveira's photo",from:"Wikimedia Commons",url:COMMONS+"Museu_do_Azulejo_-_Lisboa_-_Portugal_(51193736496).jpg"},licence:"The project's own, from a CC BY-SA 2.0 photo (credited)",
    credit:T("TileStories · photo: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons","TileStories · foto: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons"),evidence:{kind:"reconstruction",sure:"medium",how:T("The roofline after its fall in the simulation: it shows the story, it was not measured.","O telhado depois da queda na simulação: mostra a história, não foi medido.")}}),
  mRec({id:"h3_carriage_still",kind:"picture",name:"The carriage at rest (H3's still: its cut-out)",file:"hero/H3/carriage_cutout.png",size:31811,home:"_wall",tier:"full",review:"approved",caption:T("A carriage on the quay, from the panel","Uma carruagem no cais, do painel"),
    make:{how:"code",tool:"a hand cut-out (hero/scripts/h3_carriage.py)",when:"2026-11"},inputRights:"prototype",source:{by:"TileStories, from Vitor Oliveira's photo",from:"Wikimedia Commons",url:COMMONS+"Museu_do_Azulejo_-_Lisboa_-_Portugal_(50043934777).jpg"},licence:"The project's own, from a CC BY-SA 2.0 photo (credited)",
    credit:T("TileStories · photo: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons","TileStories · foto: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons")}),
  /* the generation source (call 115 d): the high-resolution photo of the Grande Panorama on Wikimedia Commons (the asset maker's
     source/SOURCE.json), registered to the wall's Lab photo; no file in the Lab (the Architect's runner holds it). Its licence is CC BY-SA
     2.0 (credited; EU DSM Art. 14 may leave a faithful photo of a public-domain work free: a question for the developer) */
  mRec({id:"wall_source_commons",kind:"picture",name:"The Grande Panorama de Lisboa, high resolution (the generation source)",file:"",size:0,home:"_wall",tier:"none",review:"approved",inputRights:"prototype",
    source:{by:"Vitor Oliveira (Flickr: Portuguese_eyes)",from:"Wikimedia Commons",url:COMMONS+"Museu_do_Azulejo_-_Lisboa_-_Portugal_(51193736496).jpg"},licence:"CC BY-SA 2.0",credit:T("Photo: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons","Foto: Vitor Oliveira, CC BY-SA 2.0, via Wikimedia Commons")}),
  /* the hosts' fixtures (tools/fixtures.js, assets/fixtures/; the Lab's own, never shipped): each host is tested with its fixture, so the
     hosts never wait on the hero assets */
  mRec({id:"fx_arch_fall",kind:"model",role:"effect",name:"The arch falls (a fixture, its clip fall)",file:"assets/fixtures/arch_fall.glb",size:16816,home:"_wall",tier:"none",review:"draft",moves:true,
    files:{lab:"assets/fixtures/arch_fall.glb"},format:{clip:"fall",s:2.5},fits:{wall:"lisbon_1755",box:[356,280,416,318],frame0:false},make:{how:"code",tool:"tools/fixtures.js (a fixture)",when:"2026-11"},source:{by:"",from:"the Lab",url:""},licence:"A fixture: never shipped"}),
  mRec({id:"fx_palace_layers",kind:"layers",role:"layer",name:"The palace in two layers (a fixture)",file:"assets/fixtures/palace_far.png",size:394972,home:"pois/ribeira_palace",tier:"none",review:"draft",moves:false,
    files:{lab:[{file:"assets/fixtures/palace_far.png",cm:1},{file:"assets/fixtures/palace_near.png",cm:4}]},format:{layers:2,cm:[1,4]},fits:{wall:"lisbon_1755",box:[280,280,500,390],frame0:true,feather_cm:1},make:{how:"code",tool:"tools/fixtures.js (a fixture)",when:"2026-11"},source:{by:"",from:"the Lab",url:""},licence:"A fixture: never shipped"}),
  mRec({id:"fx_carriage_cycle",kind:"sprite",role:"cutout",name:"The carriage's cycle (a fixture, 3 frames)",file:"assets/fixtures/carriage_cycle.png",size:38606,home:"_wall",tier:"none",review:"draft",moves:true,
    files:{lab:"assets/fixtures/carriage_cycle.png"},format:{frames:3,fps:6,w:100,h:45},fits:{wall:"lisbon_1755",box:[20,330,70,352.5],frame0:true,cover:{file:"assets/fixtures/carriage_cover.png",box:[20,330,70,352.5]}},fallback:"look:wl_carriage",make:{how:"code",tool:"tools/fixtures.js (a fixture)",when:"2026-11"},source:{by:"",from:"the Lab",url:""},licence:"A fixture: never shipped"}),
  mRec({id:"fx_quay_living",kind:"video",role:"living",name:"The quay, living (a fixture, 2 s)",file:"assets/fixtures/quay_living_2s.mp4",size:118435,home:"pois/ribeira_palace",tier:"none",review:"draft",moves:true,
    files:{lab:"assets/fixtures/quay_living_2s.mp4"},format:{codec:"h264-stacked-alpha",w:420,h:124,fps:24,s:2,loop:"pingpong"},
    fits:{wall:"lisbon_1755",box:[190,380,400,441.5],frame0:true,feather_cm:2,grout:true,palette:"panel"},fallback:"look:wl_flow_river",
    make:{how:"code",tool:"tools/fixtures.js (a fixture)",when:"2026-11",steps:["fixture"]},inputRights:"unknown",source:{by:"",from:"the Lab",url:""},licence:"A fixture: never shipped"})]);
/* round 80 % · The map (_4.10 M13, M14): the static maps of today's city, drawn by hero/scripts/m13_static_maps.py from the open map data
   (the streets fixture world/geo-osm-lab.js; the footprints of hero/H8/source when present), their credit drawn on each: the section's map
   (Today's city screen, with no street names: the page draws them by the audience; its dark form, Fun's treasure map and its dark form) and each place's window round its spot today (the card's Today Map). Each
   its bbox [south, west, north, east] and size (world/geo-way-plan.js geoMapPx places the pins). Unity: the same PNGs as Texture2D in the
   wall's MediaLibrary, or Cesium's 2D view later (M13 Unity). */
[["map_city_lab","Today's city, the Lab section and east to the Praça do Comércio",[38.6995,-9.157,38.715,-9.132],1200,953,["","_dark","_treasure","_treasure_dark"]],
 ["map_today_twin_tower_church","Today's map round the Igreja de São Paulo",[38.706161,-9.149158,38.709759,-9.141782],720,450,["","_dark"]],
 ["map_today_domed_church","Today's map round the São Pedro de Alcântara convent",[38.713211,-9.149058,38.716809,-9.141682],720,450,["","_dark"]],
 ["map_today_arched_gate","Today's map round the Conde Barão square",[38.707001,-9.152908,38.710599,-9.145532],720,450,["","_dark"]],
 ["map_today_castle_hill","Today's map round the Jesus convent",[38.710991,-9.154108,38.714589,-9.146732],720,450,["","_dark"]],
 ["map_today_ribeira_palace","Today's map round the Praça do Comércio",[38.705701,-9.140078,38.709299,-9.132702],720,450,["","_dark"]]].forEach(function(m){m[5].forEach(function(v){
  D.media.push(mRec({id:m[0]+v,kind:"map",role:"",name:m[1]+(v==="_dark"?" (dark)":v==="_treasure"?" (Fun's treasure map)":v==="_treasure_dark"?" (Fun's treasure map, dark)":"")+" (a static map, drawn)",file:"assets/media/"+m[0]+v+".png",home:"_wall",tier:"essential",review:"draft",labDraft:true,
    format:{w:m[3],h:m[4],bbox:m[2]},make:{how:"geo",from:["osm"],tool:"hero/scripts/m13_static_maps.py",cost:{usd:0},when:"2026-11"},inputRights:"open",
    source:{by:"OpenStreetMap contributors",from:"OpenStreetMap, one Overpass API query (world/geo-osm-lab.js), drawn by the project",url:"https://www.openstreetmap.org/copyright"},licence:"ODbL 1.0 (Open Database License)",
    credit:T("© OpenStreetMap contributors","© contribuidores do OpenStreetMap"),evidence:{kind:"data",sure:"medium",how:T("Today's streets, shore and landmarks from OpenStreetMap, drawn as a plain map by the project.","As ruas, a margem e os marcos de hoje, do OpenStreetMap, desenhados como um mapa simples pelo projeto.")}}))})});
/* (80 → 100 % · The map, part 3, _4.10 M8) Tinoco's 1650 plan of Lisbon, the oldest known, as a drape (world/geo-oldmap.js): the west of
   the Biblioteca Nacional's public copy of the 1853 lithograph, its paper taken away (hero/scripts/m8_tinoco.py), one draft. Its own control
   points are its record's (geo: each a feature drawn on the plan, in the scan's pixels, and its spot today; crop and k turn the scan's pixels
   into the draft's), never the wall's. It reaches only the painting's east end (the Bairro Alto and the Chiado): the plan stops at the city
   of 1650's west edge. */
D.media.push(mRec({id:"tinoco_1650",kind:"picture",role:"oldmap",name:"Tinoco's plan of Lisbon, 1650 (the 1853 lithograph, its west part, the ink alone)",file:"assets/tinoco_1650_plan.png",size:536569,home:"_wall",tier:"full",review:"draft",labDraft:true,depicts:"1650",
  format:{w:900,h:1380},make:{how:"stock",tool:"hero/scripts/m8_tinoco.py (the west part cut, the paper taken away)",takes:1,picked:1,cost:{usd:0},when:"2026-11"},inputRights:"pd",
  source:{by:"João Nunes Tinoco (1650); lithograph, Imprensa Nacional, Lisbon, 1853",from:"Biblioteca Nacional de Portugal, C.C. 1081 A, its public copy (purl.pt)",url:"https://purl.pt/4503"},
  licence:"Public domain (by age: the author died in 1689, the lithograph is of 1853; the library's public copy states no other terms)",
  credit:T("Plan: João Nunes Tinoco, 1650 (copy of 1853), Biblioteca Nacional de Portugal","Planta: João Nunes Tinoco, 1650 (cópia de 1853), Biblioteca Nacional de Portugal"),
  evidence:{kind:"record",sure:"medium",how:T("The oldest known plan of Lisbon, drawn by the royal architect in 1650 and printed again in 1853: its streets laid on the painting through the wall's georeference and the plan's own nine points. An old plan has its own errors; they add to the panel's.","A planta mais antiga de Lisboa que se conhece, desenhada pelo arquiteto régio em 1650 e impressa de novo em 1853: as suas ruas postas sobre a pintura pela georreferência da parede e pelos nove pontos da própria planta. Uma planta antiga tem os seus erros; somam-se aos do painel.")},
  geo:{crop:[150,100],k:0.6,lambda:0.002,points:[
    {id:"tp_saoroque",what:T("The São Roque church","A igreja de São Roque"),px:[680,422],at:{lat:38.7136,lon:-9.14344},from:"osm:way/1350027072",weight:1},
    {id:"tp_trindade",what:T("The Trindade convent","O convento da Trindade"),px:[772,873],at:{lat:38.71189,lon:-9.14265},from:"wikidata:Q2398829",weight:0.5},
    {id:"tp_carmo",what:T("The Carmo convent","O convento do Carmo"),px:[1033,982],at:{lat:38.71219,lon:-9.14026},from:"osm:way/96301719",weight:1},
    {id:"tp_loreto",what:T("The Loreto church","A igreja do Loreto"),px:[515,1153],at:{lat:38.71086,lon:-9.14276},from:"osm:way/96359446",weight:1},
    {id:"tp_catarina_gate",what:T("The Santa Catarina gate (gone)","A Porta de Santa Catarina (desaparecida)"),px:[535,1195],at:{lat:38.71052,lon:-9.1428},from:"author",weight:0.5},
    {id:"tp_saofrancisco",what:T("The São Francisco convent","O convento de São Francisco"),px:[800,1852],at:{lat:38.70916,lon:-9.14081},from:"wikidata:Q17117709",weight:1},
    {id:"tp_saojuliao",what:T("The São Julião church","A igreja de São Julião"),px:[1377,1823],at:{lat:38.70857,lon:-9.13795},from:"author",weight:0.5},
    {id:"tp_saocristovao",what:T("The São Cristóvão church","A igreja de São Cristóvão"),px:[2072,1205],at:{lat:38.71281,lon:-9.13553},from:"osm:way/102019495",weight:1},
    {id:"tp_castelo",what:T("The castle's keep","A alcáçova do castelo"),px:[2565,1130],at:{lat:38.71389,lon:-9.13333},from:"wikidata:Q636780",weight:0.5}]}}));
/* round 80 % · The map (_4.10 M6 a): today's city from the painter's eye, the H8 draft (hero/H8: the massing projected through the wall's
   strip camera, rendered in Blender as a ceramic model; transparent where nothing stands). Its massing is the streets-only fallback until
   the footprints' query is made (hero/H8/README.md) */
D.media.push(mRec({id:"h8_city3d",kind:"picture",role:"repaint",name:"Today's city from the painter's eye (a Blender draft from the buildings' footprints, take 2)",file:"hero/H8/city3d_take1.png",home:"_wall",tier:"full",review:"draft",labDraft:true,depicts:"today",
  files:{lab:"hero/H8/city3d_take1.png"},format:{w:2560,h:1766},fits:{wall:"lisbon_1755",box:[0,0,640,441.5],grout:false},
  make:{how:"blender",tool:"hero/H8 (h8_mesh.py, h8_project.js, h8_blender.py)",takes:1,picked:1,cost:{usd:0},when:"2026-11",steps:["the massing on a 4 m grid","projected through the wall's strip camera","Blender Cycles, white glaze, cobalt Freestyle lines"]},inputRights:"open",
  source:{by:"OpenStreetMap contributors (3366 buildings' footprints; heights from height, else levels x 3.2 m, else 12 m)",from:"OpenStreetMap, one Overpass API query (hero/H8/h8_fetch.py, source/osm_buildings.json), rendered by the project",url:"https://www.openstreetmap.org/copyright"},licence:"ODbL 1.0 (Open Database License)",
  credit:T("City in 3D: © OpenStreetMap contributors, heights estimated","Cidade em 3D: © contribuidores do OpenStreetMap, alturas estimadas"),
  evidence:{kind:"reconstruction",sure:"low",how:T("A plain model of today's city blocks along its streets, seen from the painter's own eye through the wall's georeference: a draft of the look, not the buildings one by one.","Um modelo simples dos quarteirões de hoje ao longo das ruas, visto do próprio olhar do pintor pela georreferência da parede: um rascunho do aspeto, não os edifícios um a um.")}}));
/* ----- the rules (pure) ----- */
function mediaId(ref){return typeof ref==="string"&&ref.indexOf("media:")===0?ref.slice(6):null}
function mediaRec(ref){var id=mediaId(ref);if(!id)return null;for(var i=0;i<D.media.length;i++)if(D.media[i].id===id)return D.media[i];return null}
/* the one reader of a file: a use's `media:<id>` -> its record's file ("" for a ref with no record: the Library's audit names it) */
function mediaSrc(ref){var r=mediaRec(ref);return r?mediaUrl(r):""}
/* a record's file as the page loads it: the hero assets live beside lab_src (../hero/ on this computer's server, hero/ beside the
   published page) */
function mediaUrl(r){return mediaFileUrl(r&&r.file||"")}
function mediaFileUrl(f){return/^hero\//.test(f)&&typeof labLocal==="function"&&labLocal()?"../"+f:f}
/* every file a record names (its file, its files per target for the Lab: one or a list of layers, the layers' grout, its cover patch),
   once each, for the records given (all by default): what a publish carries beside the page (tools/publish.py via media_check --files) */
function mediaRecFiles(recs){var out=[],add=function(f){if(typeof f==="string"&&f&&out.indexOf(f)<0)out.push(f)};(recs||D.media).forEach(function(r){add(r.file);var F=r.files||{},C=(r.fits||{}).cover;
  if(Array.isArray(F.lab))F.lab.forEach(function(l){add(l&&l.file)});else add(F.lab);if(F.grout)add(F.grout.file);add(F.reveal);if(C&&typeof C==="object")add(C.file)});return out}
/* a record's credit as the visitor reads it: its words in the visitor's language (Anonymous / Anónimo), "" for none. Every reader on the
   phone (the Media frame, the gallery, the viewer, How we know) takes it here, never a block of its own */
function mediaCredit(r){return r&&r.credit?L(r.credit):""}
/* the record a file belongs to (the phone's label pass reads what a frame shows) */
function mediaByFile(f){for(var i=0;i<D.media.length;i++)if(D.media[i].file&&(D.media[i].file===f||mediaUrl(D.media[i])===f))return D.media[i];return null}
/* where a record comes from: its own, or (a music track) its track list's */
function mediaProv(r){if(r.track&&typeof MUSICTRACKS!=="undefined"){var t=(MUSICTRACKS||[]).filter(function(x){return x.id===r.track})[0];if(t)return{by:t.author,from:"music/tracks.js",url:t.source,licence:t.licence}}
  return{by:r.source?r.source.by:"",from:r.source?r.source.from:"",url:r.source?r.source.url:"",licence:r.licence||""}}
/* a record's AI record, derived from how it was made (never typed: it cannot disagree with the job): {used, tool, prompt, when} */
function mediaAi(r){var m=r&&r.make||{};return{used:m.how==="generate",tool:m.how==="generate"?[m.tool,m.model].filter(Boolean).join(" · "):"",prompt:m.prompt||"",when:m.when||""}}
/* a file that brings what is there to life: it moves, and its frame 0 is the real wall (a living panel of the panel itself) */
function mediaAnimates(r){return!!(r&&r.moves&&r.fits&&r.fits.frame0)}
/* the disclosure label, a fixed rule (EU AI Act Art. 50; call 115 e): a reconstruction (a lost or changed state) shows "Reconstruction",
   with the AI mark when AI took part; an AI file that brings the real wall to life shows "Animated with AI"; any other AI-made record
   "Made with AI"; anything else none */
function mediaLabel(r){var rec=r&&r.evidence&&r.evidence.kind==="reconstruction",ai=mediaAi(r).used;return rec?(ai?"reconstruction-ai":"reconstruction"):ai?(mediaAnimates(r)?"animated-ai":"ai"):"none"}
function mediaIsRecon(r){return!!r&&r.evidence&&r.evidence.kind==="reconstruction"}
/* a word with no text in any language (a completeness check over every cell, like the scope's empty list: never a reader) */
function mediaWordBlank(w){return!w||Object.keys(w).every(function(k){return!String(w[k]||"").trim()})}
/* a record for the prototype only (call 117 b): its own inputs' rights say so, or a record it was made from does (an input named
   media:<id> in its make.inputs) */
function mediaProtoOnly(r){if(!r)return false;if(r.inputRights==="prototype")return true;return((r.make||{}).inputs||[]).some(function(i){var q=mediaRec(i);return!!q&&q!==r&&q.inputRights==="prototype"})}
/* the problems that keep a record from visitors: in a pack (a path a visitor can reach) but not approved; moving with no still; made by
   AI from inputs whose rights are unknown; a moving wall file (video, layers, sprite) with no code twin; a reconstruction with no How we
   know; a box outside the wall (plane: the wall's units, D.wall.plane); for a shipped app (stage "shipped": python build.py
   --published), a record for the prototype only (call 117 b). Returns [{id, name, what: "approval" | "still" | "rights" | "twin" |
   "how" | "box" | "prototype", line}] ([] = ready) */
function mediaProblems(recs,plane,stage){var out=[],pl=plane||(typeof D!=="undefined"&&D.wall&&D.wall.plane)||null;(recs||D.media).forEach(function(r){if(r.tier==="none")return;
  var add=function(what,line){out.push({id:r.id,name:r.name,what:what,line:r.name+": "+line})};
  if(r.review!=="approved")add("approval",(MEDIA_REVIEW.filter(function(x){return x[0]===r.review})[0]||["","not reviewed"])[1]+", not approved");
  if(r.moves&&!mediaRec(r.still))add("still","it moves, and has no still");
  if(mediaAi(r).used&&r.inputRights==="unknown")add("rights","made by AI from inputs whose rights are unknown");
  if(r.moves&&MEDIA_TWIN_KINDS.indexOf(r.kind)>=0&&!r.fallback)add("twin","it moves on the wall and has no code twin");
  if(mediaIsRecon(r)&&mediaWordBlank(r.evidence.how))add("how","a reconstruction with no How we know");
  var b=r.fits&&r.fits.box;if(b&&pl&&(b[0]<0||b[1]<0||b[2]>pl.w||b[3]>pl.h||b[2]<=b[0]||b[3]<=b[1]))add("box","its box lies outside the wall");
  if(stage==="shipped"&&mediaProtoOnly(r))add("prototype","made from inputs for the prototype only (an open licence the shipped wall does not use: the museum's own photos replace them)")});return out}
/* the credits page's lines (Settings › Help and about › About; its contents Library › 5.6): each credit the visitor can meet once, with
   the records it credits, in the order of the Library: every approved record in a pack with a credit (a Draft plays for no visitor).
   Returns [{credit: {en, pt, ...}, names: [record names], ids: [record ids]}] */
function mediaCredits(recs){var out=[],by={};(recs||D.media).forEach(function(r){if(r.tier==="none"||r.review!=="approved"||mediaWordBlank(r.credit))return;var k=JSON.stringify(r.credit);
  if(!by[k]){by[k]={credit:r.credit,names:[],ids:[]};out.push(by[k])}by[k].names.push(r.name);by[k].ids.push(r.id)});return out}
/* the pack meter: each tier's size (bytes) and its records */
function mediaPacks(){var t={};MEDIA_TIERS.forEach(function(x){if(x[0]!=="none")t[x[0]]={size:0,n:0}});D.media.forEach(function(r){if(t[r.tier]){t[r.tier].size+=r.size||0;t[r.tier].n++}});return t}
/* every use of a record: a walk of the uses' roots (the open point's card, story, hero and gallery; every point's; the wall's terms and
   places; the demo samples; the walls' photos; a moving record's still): [{path, ref}] for every value of a MEDIA_FIELDS field and every Timeline event's picture */
function mediaRefs(){var out=[],seen=[];
  function add(path,v){if(Array.isArray(v))v.forEach(function(x,i){add(path+"."+i,x)});else if(typeof v==="string"||v==null)out.push({path:path,ref:v})}
  function walk(o,path){if(!o||typeof o!=="object"||seen.indexOf(o)>=0)return;seen.push(o);
    if(Array.isArray(o)){o.forEach(function(x,i){walk(x,path+"."+i)});return}
    Object.keys(o).forEach(function(k){var v=o[k];if(MEDIA_FIELDS.indexOf(k)>=0&&!(k==="still"&&/^D\.wall\.scenes\.\d+\.parts\.\d+$/.test(path))&&(typeof v==="string"||Array.isArray(v)&&v.every(function(x){return typeof x==="string"})))add(path+"."+k,v);
      else if(k==="events"&&Array.isArray(v))v.forEach(function(e,i){if(Array.isArray(e)&&e.length>2)add(path+".events."+i+".2",e[2])});else walk(v,path+"."+k)})}
  walk(D.poi,"D.poi");walk(D.wall,"D.wall");if(typeof POINTS!=="undefined")walk(POINTS,"POINTS");if(typeof LAB!=="undefined"&&LAB.demoC)walk(LAB.demoC,"LAB.demoC");
  if(typeof WALLS!=="undefined")Object.keys(WALLS).forEach(function(w){out.push({path:"WALLS."+w+".media",ref:WALLS[w].media})});
  D.media.forEach(function(r,i){if(r.still)out.push({path:"D.media."+i+".still",ref:r.still})});
  return out}
/* "Used in N places": each record's uses */
function mediaUsedBy(id){var r="media:"+id;return mediaRefs().filter(function(u){return u.ref===r})}
/* the record's options for a picker: every record of these kinds, by name (3.3.4's pickers, the still) */
function mediaOpts(kinds){return D.media.filter(function(r){return kinds.indexOf(r.kind)>=0}).map(function(r){return["media:"+r.id,r.name]})}
/* every picture's ref (the Editor's picture pickers) */
function mediaPicRefs(){return D.media.filter(function(r){return r.kind==="picture"}).map(function(r){return"media:"+r.id})}
/* a picture's focus point as an object-position (the centre by default): One at a time and every cover crop keep it in view */
function mediaFocus(ref){var r=mediaRec(ref),f=r&&r.focus||[50,50];return f[0]+"% "+f[1]+"%"}

/* ----- the prices, the providers and the quote (study §4.6; MEDIA_PRICES is the one place prices live, with the day they were
   checked: a quote older than 30 days says so). Unity: MediaQuoteRule over a PriceTable asset ----- */
/* the providers and their licence facts: trains (its standard terms train on inputs: never offered for a partner's picture), its key's
   name in this Lab's keys (never the key: 5.7 shows found or not), credits (a plan counted in credits: its month's credits) */
var MEDIA_PROVIDERS=[{id:"gemini",name:"Gemini API",key:"gemini",trains:false},{id:"kling",name:"Kling",key:"",trains:false},{id:"fal",name:"fal.ai",key:"",trains:false},
  {id:"elevenlabs",name:"ElevenLabs",key:"eleven",trains:false,credits:131000},{id:"stability",name:"Stability AI",key:"",trains:false},{id:"meshy",name:"Meshy",key:"",trains:false},
  {id:"runway",name:"Runway",key:"",trains:true},{id:"local",name:"This computer (open models, Blender)",key:"",trains:false,free:true}];
var MEDIA_PRICES={checked:"2026-11-26",rows:[
  {id:"omni_720",provider:"gemini",name:"Gemini Omni 1.2 Flash · 720p",model:"gemini-omni-1.2-flash",version:"2026-11-05",unit:"s",usd:0.07},
  {id:"wan_vace_720",provider:"fal",name:"Wan 2.2 VACE 14B, masked · 720p",model:"fal-ai/wan-vace-14b/inpainting",version:"2.2",unit:"s",usd:0.08},
  {id:"kling3_720",provider:"kling",name:"Kling 3.0 · 720p",model:"kling-v3",version:"3.0",unit:"s",usd:0.084},
  {id:"aleph2",provider:"runway",name:"Runway Aleph 2 (our own renders only)",model:"aleph-2",version:"2",unit:"s",usd:0.28},
  {id:"nb_pro",provider:"gemini",name:"Nano Banana Pro",model:"gemini-3-pro-image",version:"3",unit:"image",usd:0.134},
  {id:"nb_21",provider:"gemini",name:"Nano Banana 2.1",model:"nano-banana-2.1",version:"2.1",unit:"image",usd:0.0336},
  {id:"sam3",provider:"fal",name:"SAM 3 (masks and cut-outs)",model:"fal-ai/sam-3/image",version:"3",unit:"image",usd:0.005},
  {id:"qwen_layered",provider:"local",name:"Qwen-Image-Layered + Depth Anything 3 Small (this computer)",model:"Qwen-Image-Layered",version:"2025-12",unit:"take",usd:0},
  {id:"blender",provider:"local",name:"Blender 5.2 by script (the Architect)",model:"blender",version:"5.2",unit:"take",usd:0},
  {id:"meshy_71",provider:"meshy",name:"Meshy 7.1 (30 credits a model)",model:"meshy-7.1",version:"7.1",unit:"model",usd:0.6},
  {id:"trellis2",provider:"fal",name:"TRELLIS.2",model:"microsoft/trellis.2-4b",version:"2",unit:"model",usd:0.3},
  /* checked 2026-11-28 on H6's beds (hero/H6/READY.json): a 20 s loop cost 220 credits, 11 a second (the study's 40 was too high) */
  {id:"eleven_sfx3",provider:"elevenlabs",name:"ElevenLabs Sound Effects v3",model:"eleven_text_to_sound_v3",version:"3",unit:"s",usd:0,credits:11,checked:"2026-11-28"},
  {id:"stable_audio",provider:"stability",name:"Stable Audio 2.5",model:"stable-audio-2.5",version:"2.5",unit:"call",usd:0.08}]};
function mediaPriceRow(id){return MEDIA_PRICES.rows.filter(function(r){return r.id===id})[0]||null}
function mediaProvider(id){return MEDIA_PROVIDERS.filter(function(p){return p.id===id})[0]||null}
/* the days between two "YYYY-MM-DD" dates */
function mediaDays(a,b){return Math.round((Date.parse(b)-Date.parse(a))/864e5)}
/* a provider offered for these inputs (study §4.5 rule 2): never for inputs of unknown rights, never a provider that trains on inputs
   for a partner's picture. Returns {ok, why} */
function mediaGenAllowed(row,rights){var pv=row&&mediaProvider(row.provider);if(!row||!pv)return{ok:false,why:"no such generator"};if(pv.free)return{ok:true,why:"it runs on this computer"};
  if(rights==="unknown")return{ok:false,why:"the input's rights are unknown: nothing is uploaded until they are known"};
  if(rights==="partner"&&pv.trains)return{ok:false,why:pv.name+"'s terms train on inputs: never a partner's picture"};return{ok:true,why:""}}
/* the money of a quote ($1.68; under a cent: $0.005) */
function mediaUsd(v){return"$"+(v>0&&v<0.01?v.toFixed(3):v.toFixed(2))}
/* the quote (pure; Unity MediaQuoteRule): q = {row, format, takes, month (the provider's quotes and jobs this month: $, or credits for a
   credit plan), cap ($, or credits), today}. A take costs the row's price times its units (a video's seconds; one image, call, model or
   take). Returns {takes, units, usd, credits, monthAfter, over, stale, free, line, why} */
function mediaQuote(q){var row=q.row,pv=row&&mediaProvider(row.provider),f=q.format||{},takes=Math.max(1,+q.takes||1),units=row&&row.unit==="s"?(+f.s||0):1;
  var out={takes:takes,units:units,usd:0,credits:0,monthAfter:+q.month||0,over:false,stale:false,free:!!(pv&&pv.free),line:"",why:""};if(!row||!pv){out.line="No generator: pick one";out.over=true;out.why="no generator";return out}
  out.stale=q.today?mediaDays(row.checked||MEDIA_PRICES.checked,q.today)>30:false;var tk=takes+(takes===1?" take":" takes");
  if(out.free){out.line=tk+" · free ("+pv.name+")";return out}
  if(pv.credits){out.credits=Math.round(takes*units*(row.credits||0));out.monthAfter=(+q.month||0)+out.credits;out.over=q.cap!=null&&out.monthAfter>q.cap;
    out.line=tk+" · "+out.credits.toLocaleString("en-GB")+" credits · "+(Math.round(out.credits/pv.credits*1000)/10)+" % of the plan · "+pv.name+" this month "+(+q.month||0).toLocaleString("en-GB")+" of "+(+q.cap||0).toLocaleString("en-GB")+" credits"}
  else{out.usd=Math.round(takes*units*row.usd*1000)/1000;out.monthAfter=Math.round(((+q.month||0)+out.usd)*1000)/1000;out.over=q.cap!=null&&out.monthAfter>q.cap;
    out.line=tk+" · about "+mediaUsd(out.usd)+" · "+pv.name+" this month "+mediaUsd(+q.month||0)+" of "+mediaUsd(+q.cap||0)}
  if(out.over)out.why="over "+pv.name+"'s monthly cap: Generate is off (the cap lives in Library › Authoring)";
  if(out.stale)out.line+=" · prices checked on "+MEDIA_PRICES.checked;return out}

/* ----- the ladder (study §4.7, call 115 g; Unity MediaLadderRule): what plays for a use that names a file: the file, else its code
   twin (a weak phone, a load failure, Calm, another video playing, a Draft), else its still (Reduce Motion, loading), else nothing.
   ctx = {preview (the Editor's review plays a take that is not approved yet), tier, calm, reduce, failed, loading, busy}. Returns {rung:
   "file" | "twin" | "still" | "hidden", why, twin, still}: never silent, the use's line says which rung plays and why. A record that
   does not move by itself (depth layers: the visitor's own move makes their parallax) keeps its file under Reduce Motion ----- */
/* round P10.9 (call 174 d): the Lab is the prototype, where a Draft marked labDraft (the developer's pick for the wow) plays on the wall;
   a shipped build never plays a Draft */
var MEDIA_PROTOTYPE=true;
function mediaRung(r,ctx){ctx=ctx||{};var want,why;
  if(!r){want="twin";why="no file: its code look"}
  else if(r.review!=="approved"&&!ctx.preview&&!(r.labDraft&&(ctx.prototype!=null?ctx.prototype:MEDIA_PROTOTYPE))){want="twin";why="the file is still a "+((MEDIA_REVIEW.filter(function(x){return x[0]===r.review})[0]||["","Draft"])[1])}
  else if(ctx.reduce&&r.moves){want="still";why="Reduce Motion: its still"}
  else if(ctx.calm){want="twin";why="Calm: its code look, calm"}
  else if(ctx.tier===0){want="twin";why="a tier 0 phone: its code look"}
  else if(ctx.failed){want="twin";why="the file did not load: its code look"}
  else if(ctx.busy){want="twin";why="another video is playing (one decoder at a time): its code look"}
  else if(ctx.loading){want="still";why="loading: its still until the file is ready"}
  else{want="file";why=r.review==="approved"?"the approved file":r.labDraft&&!ctx.preview?"a draft the prototype plays (call 174 d)":"a take under review"}
  var twin=r?r.fallback||"":"",still=r?r.still||"":"";
  if(want==="twin"&&r&&!twin){want="still";why+=" (it has no code twin: its still)"}
  if(want==="still"&&!still){want="hidden";why+=" (no still: nothing plays)"}
  return{rung:want,why:why,twin:twin,still:still}}

/* the colours of a picture (the style guide's palette, from the wall's own art: study §3.9's palette lock): k-means over its pixels
   (RGBA bytes), started at the brightness quantiles so it gives the same answer every time; the k colours, darkest first. Pure */
function mediaPaletteOf(px,k){var P=[];for(var i=0;i+3<px.length;i+=4)if(px[i+3]>8)P.push([px[i],px[i+1],px[i+2]]);if(!P.length)return[];
  var lum=function(c){return c[0]*0.299+c[1]*0.587+c[2]*0.114},Q=P.slice().sort(function(a,b){return lum(a)-lum(b)}),C=[];for(var j=0;j<k;j++)C.push(Q[Math.min(Q.length-1,Math.floor((j+0.5)/k*Q.length))].slice());
  for(var it=0;it<10;it++){var sum=C.map(function(){return[0,0,0,0]});P.forEach(function(p){var b=0,bd=1e9;C.forEach(function(c,ci){var d=(p[0]-c[0])*(p[0]-c[0])+(p[1]-c[1])*(p[1]-c[1])+(p[2]-c[2])*(p[2]-c[2]);if(d<bd){bd=d;b=ci}});var s=sum[b];s[0]+=p[0];s[1]+=p[1];s[2]+=p[2];s[3]++});
    C=C.map(function(c,ci){var s=sum[ci];return s[3]?[s[0]/s[3],s[1]/s[3],s[2]/s[3]]:c})}
  return C.map(function(c){return c.map(Math.round)}).sort(function(a,b){return lum(a)-lum(b)})}
/* ----- Make media's kinds (study §4.2 step 1, media/make.js draws the flow): each declares its record's kind and role, the template
   that plays it, its allowed sources (code: the look alone, no file), its generators (the first the default; 5.7 may pick another), its
   format, its takes, its code twin (a look of Library › 5.2), its prompt template and whether it shows a lost state (a reconstruction).
   A kind with later is listed, not offered yet. Unity: MediaMakeKind entries (PROPOSED) ----- */
/* the sources in the library-first order (call 173 g, a fixed rule): Code look · Stock (CC0, public domain, CC BY with its credit) · Upload ·
   Blender · Capture · Generate last; each kind lists its own in this order (mediaSourcesOf) and starts on Stock where it has it */
var MEDIA_SOURCES=[["code","Code look (no file)"],["stock","Stock"],["upload","Upload"],["blender","Blender (the Architect)"],["capture","Capture"],["generate","Generate"]];
var MEDIA_MAKE=[
  {id:"living",name:"Living panel",kind:"video",role:"living",template:"video",sources:["code","generate","blender","upload"],gen:["omni_720","wan_vace_720","kling3_720"],
    format:{codec:"h264-stacked-alpha",w:720,h:720,fps:24,s:6,loop:"pingpong",feather_cm:2,grout:true,palette:"panel",frame0:true},takes:4,twin:"wl_flow_river",prompt:"living"},
  {id:"repaint",name:"Epoch repaint",kind:"picture",role:"repaint",template:"repaint",sources:["code","stock","generate","upload"],gen:["nb_pro"],format:{w:1024,h:1024,reveal:"grid"},takes:6,twin:"wl_night",prompt:"repaint",recon:true},
  {id:"cover",name:"Cover patch",kind:"picture",role:"cover",template:"hinged",sources:["generate","upload"],gen:["nb_21","nb_pro"],format:{w:1024,h:1024},takes:4,prompt:"cover"},
  {id:"panel",name:"Story panel (the tile comic)",kind:"picture",role:"panel",sources:["stock","generate","upload"],gen:["nb_21","nb_pro"],format:{w:1024,h:1024,reveal:"grid",tiles:8},takes:2,prompt:"panel",recon:true},
  {id:"cutout",name:"Cut-out",kind:"picture",role:"cutout",sources:["stock","generate","upload"],gen:["sam3"],format:{alpha:true,refine:"BiRefNet"},takes:1,prompt:"cutout"},
  {id:"layers",name:"Depth layers",kind:"layers",role:"layer",template:"layers",sources:["generate","upload"],gen:["qwen_layered"],format:{layers:3,cm:[0,2,4]},takes:1,prompt:"layers"},
  {id:"walk",name:"Walk cycle",kind:"sprite",role:"cutout",template:"agent",sources:["code","blender","generate","upload"],gen:["omni_720"],format:{frames:3,fps:6,s:2},takes:3,twin:"wl_tram",prompt:"walk"},
  {id:"model",name:"3D model",kind:"model",role:"",template:"model",sources:["stock","generate","blender","upload","capture"],gen:["meshy_71","trellis2"],format:{max_mb:2,clip:""},takes:2,prompt:"model"},
  {id:"fall",name:"Fall / dust (Blender)",kind:"video",role:"effect",template:"video",sources:["code","blender"],gen:["blender"],format:{codec:"h264-stacked-alpha",w:720,h:720,fps:24,s:2.5,loop:"once",feather_cm:1,grout:false,palette:"panel"},takes:1,prompt:"fall"},
  {id:"bed",name:"Sound bed",kind:"sound",role:"bed",template:"sound",sources:["generate","upload","stock"],gen:["eleven_sfx3"],format:{s:20,loop:true},takes:3,prompt:"bed"},
  {id:"sfx",name:"Sound effect",kind:"sound",role:"oneshot",template:"sound",sources:["generate","upload","stock"],gen:["eleven_sfx3"],format:{s:4,loop:false},takes:3,prompt:"sfx"},
  {id:"music",name:"Music",kind:"music",role:"bed",sources:["generate","upload","stock"],gen:["stable_audio"],format:{s:120},takes:2,prompt:"music"},
  {id:"pano",name:"360",kind:"panorama",later:"after the hero tests (D5)"},
  {id:"lines",name:"Guide lines",kind:"text",later:"next (study §3.7: drafted from the place's sources)"}];
function mediaMakeKind(id){return MEDIA_MAKE.filter(function(k){return k.id===id})[0]||null}
/* a kind's sources in the library-first order, and the one it starts on: Stock where the kind has it (library first), else Generate where
   it grows from the wall (a living panel, a cover patch), else its first */
function mediaSourcesOf(K){var o=MEDIA_SOURCES.map(function(x){return x[0]});return(K&&K.sources||[]).slice().sort(function(a,b){return o.indexOf(a)-o.indexOf(b)})}
function mediaSourceStart(K){var s=mediaSourcesOf(K);return s.indexOf("stock")>=0?"stock":s.indexOf("generate")>=0?"generate":s[0]}
/* the Make media kind a Wall Life template makes (a use's row starts the flow with it): the video template a living panel, and so on */
function mediaMakeForTemplate(part){return MEDIA_MAKE.filter(function(k){return!k.later&&k.template===(part==="flow"?"video":part)})[0]||null}
