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
   Unity: MediaRecord entries in the wall's MediaLibrary asset (PROPOSED), MediaRef (a `media:<id>` string field), MediaReadyRule (the
   build check), ReconstructionLabelView. */
var MEDIA_KINDS={picture:"Picture",model:"3D model",panorama:"360 panorama",voice:"Voice set",music:"Music track",sound:"Sound effect",stand:"Camera stand-in",scene:"Wall scene"};
var MEDIA_REVIEW=[["draft","Draft"],["review","In review"],["approved","Approved"]];
var MEDIA_TIERS=[["essential","Essential"],["full","Full"],["showcase","Showcase"],["none","Not in a pack"]];
var MEDIA_SURE=[["high","High"],["medium","Medium"],["low","Low"]];
/* the fields of a use that name a record (a picture, a list of pictures, a model, a panorama, a still); a Timeline's events name theirs
   third (D.poi.card's Timeline, POINTS' t_time): mediaRefs reads both */
var MEDIA_FIELDS=["img","imgs","before","after","pic","pic2","model","pano","still","media"];
var COMMONS="https://commons.wikimedia.org/wiki/File:";
function mRec(o){return Object.assign({size:0,home:"pois/painting",source:{by:"",from:"",url:""},licence:"",credit:T("",""),ai:{used:false,tool:"",prompt:"",when:""},
  caption:T("",""),evidence:{kind:"record",sure:"high",how:T("","")},lods:[],moves:false,still:"",review:"approved",tier:"full",focus:[50,50]},o)}
D.media=[
  mRec({id:"paco_hero",kind:"picture",caption:T("The Terreiro do Paço in 1662","O Terreiro do Paço em 1662"),name:"Terreiro do Paço in 1662",file:"assets/paco_hero.jpg",size:48698,tier:"essential",
    source:{by:"Dirk Stoop",from:"Wikimedia Commons",url:COMMONS+"Terreiro_do_Pa%C3%A7o_em_1662.jpg"},licence:"Public domain",credit:T("Dirk Stoop, c. 1662","Dirk Stoop, c. 1662"),
    evidence:{kind:"record",sure:"high",how:T("A painting made in 1662, while the palace stood: the river front as Dirk Stoop saw it.","Uma pintura de 1662, quando o paço existia: a frente ribeirinha como Dirk Stoop a viu.")}}),
  mRec({id:"paco_gallery_1",kind:"picture",caption:T("A painting of the square with the palace and its corner tower by the river","Uma pintura da praça com o paço e o seu torreão junto ao rio"),name:"Royal procession, 23 April 1662",file:"assets/paco_gallery_1.jpg",size:52533,tier:"essential",
    source:{by:"Unknown",from:"Wikimedia Commons",url:COMMONS+"Cortejo_Real_no_Terreiro_do_Pa%C3%A7o,_23_de_Abril_de_1662.png"},licence:"Public domain",credit:T("Anonymous, 1662","Anónimo, 1662"),
    evidence:{kind:"record",sure:"high",how:T("A print of the royal procession of 1662 in the square, made at the time.","Uma gravura do cortejo real de 1662 na praça, feita na época.")}}),
  mRec({id:"paco_gallery_2",kind:"picture",caption:T("An engraving of the ruins the earthquake left","Uma gravura das ruínas que o terramoto deixou"),name:"Ruins of the Ópera do Tejo, 1757",file:"assets/paco_gallery_2.jpg",size:112843,
    source:{by:"Jacques Philippe Le Bas",from:"Wikimedia Commons",url:COMMONS+"Ruinas_da_%C3%93pera_do_Tejo_ap%C3%B3s_o_Terramoto_de_1755_-_Jacques_Philippe_Le_Bas,_1757.png"},licence:"Public domain",credit:T("Jacques Philippe Le Bas, 1757","Jacques Philippe Le Bas, 1757"),
    evidence:{kind:"record",sure:"high",how:T("An engraving of the ruins two years after the earthquake.","Uma gravura das ruínas dois anos depois do terramoto.")}}),
  mRec({id:"paco_gallery_3",kind:"picture",caption:T("A drawing of fireworks over a garden laid out on the square","Um desenho de fogo de artifício sobre um jardim desenhado na praça"),name:"The palace front and garden, 1687",file:"assets/paco_gallery_3.jpg",size:125714,focus:[50,47],
    source:{by:"João dos Reis",from:"Wikimedia Commons",url:COMMONS+"Fogo_artif%C3%ADcio_representado_no_terreno_do_Pa%C3%A7o.jpg"},licence:"Public domain",credit:T("João dos Reis, 1687","João dos Reis, 1687"),
    evidence:{kind:"record",sure:"high",how:T("A print of fireworks in the palace square, made in 1687.","Uma gravura de fogo de artifício na praça do paço, de 1687.")}}),
  mRec({id:"paco_before_1755",kind:"picture",caption:T("The palace as it looked before 1755","O paço tal como era antes de 1755"),name:"The square before the 1755 earthquake",file:"assets/paco_before_1755.jpg",size:87337,tier:"essential",
    source:{by:"Unknown",from:"Wikimedia Commons",url:COMMONS+"Terreiro_do_Pa%C3%A7o_antes_do_Terramoto_de_1755.png"},licence:"Public domain",credit:T("Anonymous","Anónimo"),
    evidence:{kind:"reconstruction",sure:"medium",how:T("An anonymous view of the square before the earthquake. Its maker and its date are not known, so it is a reconstruction: its palace front agrees with the painting of 1662 and the print of 1687.","Uma vista anónima da praça antes do terramoto. Não se sabe quem a fez nem quando, por isso é uma reconstituição: a frente do paço concorda com a pintura de 1662 e a gravura de 1687.")}}),
  /* a wall scene's record (round P9.1, world/wall-scene.js): no file of its own (it is drawn from the wall's picture), its Reconstruction
     label and How we know; its still the engraving of the ruins */
  mRec({id:"scene_quake1755",kind:"scene",name:"The earthquake of 1755 (a scene on the wall)",file:"",size:0,tier:"full",moves:true,still:"media:paco_gallery_2",home:"_wall",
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
  mRec({id:"wall_lisbon_1755",kind:"stand",name:"Lisbon before 1755 (the camera's stand-in)",file:"assets/wall/lisbon_1755.jpg",size:292624,tier:"none",home:"_wall",
    source:{by:"",from:"the Lab",url:""},licence:"A stand-in: never shipped"}),
  mRec({id:"wall_belem",kind:"stand",name:"Belém tile wall (the camera's stand-in)",file:"assets/belem_wall.jpg",size:785425,tier:"none",home:"_wall",
    source:{by:"",from:"the Lab",url:""},licence:"A stand-in: never shipped"}),
  mRec({id:"voice_azure_sonia_raquel",kind:"voice",name:"Sonia · Raquel (Azure)",file:"voicebench/out/azure-sonia-raquel/",size:48088560,home:"guide",tier:"essential",set:"azure-sonia-raquel",
    source:{by:"The guide's written lines",from:"Azure Speech",url:""},licence:"Azure Speech terms (neural voices)",credit:T("Voices: Microsoft Azure","Vozes: Microsoft Azure"),
    ai:{used:true,tool:"Azure Speech, the set's two neural voices: Sonia (en-GB) and Raquel (pt-PT)",prompt:"each line of the guide, as written (voicebench/render.py)",when:"2026-11"}}),
  mRec({id:"voice_azure_ryan_duarte",kind:"voice",name:"Ryan · Duarte (Azure)",file:"voicebench/out/azure-ryan-duarte/",size:46039517,home:"guide",set:"azure-ryan-duarte",
    source:{by:"The guide's written lines",from:"Azure Speech",url:""},licence:"Azure Speech terms (neural voices)",credit:T("Voices: Microsoft Azure","Vozes: Microsoft Azure"),
    ai:{used:true,tool:"Azure Speech, the set's two neural voices: Ryan (en-GB) and Duarte (pt-PT)",prompt:"each line of the guide, as written (voicebench/render.py)",when:"2026-11"}}),
  mRec({id:"voice_eleven",kind:"voice",name:"ElevenLabs set",file:"voicebench/out/eleven-hpp4j3vqnfwauoo0d1us-ejartsrf33xovlh9hmuy/",size:2895717,home:"guide",review:"approved",set:"eleven-hpp4j3vqnfwauoo0d1us-ejartsrf33xovlh9hmuy",
    source:{by:"The guide's written lines",from:"ElevenLabs",url:""},licence:"ElevenLabs terms (to be checked for commercial use)",credit:T("Voices: ElevenLabs","Vozes: ElevenLabs"),
    ai:{used:true,tool:"ElevenLabs text to speech",prompt:"each line of the guide, as written (voicebench/render.py)",when:"2026-11"}})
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
    ai:{used:true,tool:"ElevenLabs Sound Effects",prompt:t[4],when:"2026-11"}})})).concat([["exploration",9446112,"exploration.mp3"],["bards-tale",3810344,"bards-tale.mp3"],["harvest-season",8568245,"harvest-season.mp3"],["rejoicing",4117555,"rejoicing.mp3"],["cabezon-duuiensela",4704971,"cabezon-duuiensela.ogg"]].map(function(t){
  /* a music track's source, licence and author are its track list's (music/tracks.js, the music's one manifest): mediaProv reads them */
  return mRec({id:"music_"+t[0].replace(/-/g,"_"),kind:"music",name:"Music · "+t[0],file:"music/"+t[2],size:t[1],home:"guide",track:t[0],source:null,licence:null})}));
/* ----- the rules (pure) ----- */
function mediaId(ref){return typeof ref==="string"&&ref.indexOf("media:")===0?ref.slice(6):null}
function mediaRec(ref){var id=mediaId(ref);if(!id)return null;for(var i=0;i<D.media.length;i++)if(D.media[i].id===id)return D.media[i];return null}
/* the one reader of a file: a use's `media:<id>` -> its record's file ("" for a ref with no record: the Library's audit names it) */
function mediaSrc(ref){var r=mediaRec(ref);return r?r.file:""}
/* a record's credit as the visitor reads it: its words in the visitor's language (Anonymous / Anónimo), "" for none. Every reader on the
   phone (the Media frame, the gallery, the viewer, How we know) takes it here, never a block of its own */
function mediaCredit(r){return r&&r.credit?L(r.credit):""}
/* the record a file belongs to (the phone's label pass reads what a frame shows) */
function mediaByFile(f){for(var i=0;i<D.media.length;i++)if(D.media[i].file===f)return D.media[i];return null}
/* where a record comes from: its own, or (a music track) its track list's */
function mediaProv(r){if(r.track&&typeof MUSICTRACKS!=="undefined"){var t=(MUSICTRACKS||[]).filter(function(x){return x.id===r.track})[0];if(t)return{by:t.author,from:"music/tracks.js",url:t.source,licence:t.licence}}
  return{by:r.source?r.source.by:"",from:r.source?r.source.from:"",url:r.source?r.source.url:"",licence:r.licence||""}}
/* the disclosure label, a fixed rule (EU AI Act Art. 50): a reconstruction shows "Reconstruction", with the AI mark when AI took part;
   an AI-made record that is no reconstruction shows "Made with AI"; anything else none */
function mediaLabel(r){var rec=r&&r.evidence&&r.evidence.kind==="reconstruction",ai=r&&r.ai&&r.ai.used;return rec?(ai?"reconstruction-ai":"reconstruction"):ai?"ai":"none"}
function mediaIsRecon(r){return!!r&&r.evidence&&r.evidence.kind==="reconstruction"}
/* the problems that keep a record from visitors: in a pack (a path a visitor can reach) but not approved; moving with no still.
   Returns [{id, name, what: "approval" | "still", line}] ([] = ready) */
function mediaProblems(recs){var out=[];(recs||D.media).forEach(function(r){if(r.tier==="none")return;
  if(r.review!=="approved")out.push({id:r.id,name:r.name,what:"approval",line:r.name+": "+(MEDIA_REVIEW.filter(function(x){return x[0]===r.review})[0]||["","not reviewed"])[1]+", not approved"});
  if(r.moves&&!mediaRec(r.still))out.push({id:r.id,name:r.name,what:"still",line:r.name+": it moves, and has no still"})});return out}
/* the pack meter: each tier's size (bytes) and its records */
function mediaPacks(){var t={};MEDIA_TIERS.forEach(function(x){if(x[0]!=="none")t[x[0]]={size:0,n:0}});D.media.forEach(function(r){if(t[r.tier]){t[r.tier].size+=r.size||0;t[r.tier].n++}});return t}
/* every use of a record: a walk of the uses' roots (the open point's card, story, hero and gallery; every point's; the wall's terms and
   places; the demo samples; the walls' photos; a moving record's still): [{path, ref}] for every value of a MEDIA_FIELDS field and every Timeline event's picture */
function mediaRefs(){var out=[],seen=[];
  function add(path,v){if(Array.isArray(v))v.forEach(function(x,i){add(path+"."+i,x)});else if(typeof v==="string"||v==null)out.push({path:path,ref:v})}
  function walk(o,path){if(!o||typeof o!=="object"||seen.indexOf(o)>=0)return;seen.push(o);
    if(Array.isArray(o)){o.forEach(function(x,i){walk(x,path+"."+i)});return}
    Object.keys(o).forEach(function(k){var v=o[k];if(MEDIA_FIELDS.indexOf(k)>=0&&(typeof v==="string"||Array.isArray(v)&&v.every(function(x){return typeof x==="string"})))add(path+"."+k,v);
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

