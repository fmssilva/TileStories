/* The wall's places (merge P4.1; Unity: WallConfigData, the wall's config.json): the frozen World Lab's panorama is the authored wall
   (call 14, SCREENS_MAP decision 1), its six places (01_data.js) with the Ribeira Palace placed on it carrying the card. Places define
   nothing of their look: each picks named looks (core/effects.js) by its level, its own pick or a shape's (define, assign, place).
   D.wall.plane: the wall's units, the reference photo's px (w x h) and how many of them make a centimetre. A colour of the art is a
   Color32. */
D.wall.plane={w:640,h:441.5,pxcm:3.8};
/* the category table (Marker Config › 2.1; Unity category_styles): label and the colour the markers' art takes */
D.wall.cats={category_1:{label:T("Royal Government","Governo real"),color:[255,199,134],icon:"crown"},category_2:{label:T("Religious","Religioso"),color:[203,128,255],icon:"church"},
  category_3:{label:T("Military","Militar"),color:[180,72,72],icon:"tower"},category_4:{label:T("Residential","Residencial"),color:[255,159,252],icon:"house"},
  category_5:{label:T("Economic","Económico"),color:[143,94,72],icon:"anchor"},category_6:{label:T("Infrastructure","Infraestrutura"),color:[157,222,255],icon:"bridge"}};
/* the condition scale (Unity outline_levels): an ordinal axis drawn as the status ring's dash rhythm (in pt), never by colour alone */
D.wall.statusLevels=[{key:"intact",label:T("Intact","Intacto"),dash:[]},{key:"partial_damage",label:T("Partial damage","Danos parciais"),dash:[7,4]},
  {key:"destroyed",label:T("Destroyed","Destruído"),dash:[2.5,3.5]},{key:"unknown",label:T("Unknown","Desconhecido"),dash:[0.1,3.2]}];
/* the hierarchy levels (Marker Config › 2.2): what shows at rest (point, region, label) and each level's look picks ("" = the wall's
   default pick, D.effects.picks), the reveal's delay in s */
D.wall.levels=[{key:"level_1",name:T("Hub","Centro"),layers:{point:true,region:true,label:true},point:"pt_medallion",region:"rg_soft",tap:"",reveal_delay_s:0},
  {key:"level_2",name:T("Landmark","Marco"),layers:{point:false,region:true,label:true},point:"pt_glass",region:"rg_soft",tap:"",reveal_delay_s:0.4},
  {key:"level_3",name:T("Detail","Detalhe"),layers:{point:true,region:false,label:true},point:"pt_dot",region:"rg_hairline",tap:"tap_minimal",reveal_delay_s:0.8}];
function wallKnot(x,y,corner,radius){return{x:x,y:y,corner:corner||"",radius:radius==null?6:radius}}
/* the places: W's six (positions and shapes in the plane's units), each a stand-in card (the Ribeira Palace's, the one card the Lab has:
   card), and the Ribeira Palace itself at the riverside (the Lab's sample, SCREENS_MAP decision 1; point: the point with a card it is). world.onWall: the place's Media here
   on the wall (Places › the POI › On the wall, 3.3.5), each a use of a Wall Life look; placement.anchor names its shape */
D.wall.pois=(function(K){return[
  {id:"twin_tower_church",name:T("Twin-tower church","Igreja das duas torres"),summary:T("A baroque church on the river square, lost in 1755.","Uma igreja barroca na praça do rio, perdida em 1755."),
    category:"category_2",level:"level_1",status:"destroyed",pos:{x:536,y:300},card:"painting",
    world:{presence:"",point:"",region:"",tap:"",shapes:[
      {key:"shape_1",name:"Outline",type:"polygon",look:"",default_corner:"sharp",knots:[K(507,372),K(507,279),K(510,277),K(517.5,256),K(525,277),K(528,279),K(528,300),K(538,295),K(556,302),K(560,300),K(560,287),K(566,268),K(573,287),K(574,304),K(614,304),K(632,316),K(632,372)]},
      {key:"shape_2",name:"Door",type:"polygon",look:"rg_media",default_corner:"sharp",knots:[K(525,362),K(525,342),K(534,334,"smooth"),K(543,342),K(543,362)]},
      {key:"shape_3",name:"Windows",type:"points",look:"rg_quiet",default_corner:"sharp",knots:[K(533,321),K(517,322),K(566,322),K(590,332),K(605,332)]},
      {key:"shape_4",name:"Cornice",type:"path",look:"rg_hairline",default_corner:"sharp",knots:[K(575,304),K(620,299)]},
      {key:"shape_5",name:"Tower window",type:"polygon",look:"rg_quiet",default_corner:"sharp",knots:[K(511,300),K(524,300),K(524,318),K(511,318)]}],
     onWall:[{id:"tw1",name:"Night facade",look:"wl_night",intensity:"normal",placement:{anchor:"shape_1"},cue:"view"},
       {id:"tw2",name:"Curtain",look:"wl_curtain",intensity:"normal",placement:{anchor:"shape_5"},cue:"view"}]}},
  {id:"domed_church",name:T("Domed church","Igreja da cúpula"),summary:T("Its dome watched over the upper town.","A sua cúpula vigiava a cidade alta."),
    category:"category_2",level:"level_2",status:"partial_damage",pos:{x:579,y:124},card:"painting",
    world:{presence:"",point:"",region:"rg_wash",tap:"",shapes:[
      {key:"shape_1",name:"Outline",type:"polygon",look:"",default_corner:"sharp",knots:[K(568,156),K(568,123),K(571,118,"smooth"),K(579,115.5,"smooth"),K(587,118,"smooth"),K(591.5,123),K(591.5,140),K(611,140),K(611,156)]},
      {key:"shape_2",name:"Window",type:"polygon",look:"rg_quiet",default_corner:"sharp",knots:[K(573,123),K(586,123),K(586,140),K(573,140)]}],
     onWall:[{id:"dc1",name:"Shutters",look:"wl_window",intensity:"normal",placement:{anchor:"shape_2"},cue:"focus"}]}},
  {id:"arched_gate",name:T("Arched gate","Porta em arco"),summary:T("Where goods came up from the river.","Por onde as mercadorias subiam do rio."),
    category:"category_6",level:"level_3",status:"intact",pos:{x:267,y:356},card:"painting",
    world:{presence:"both",point:"",region:"",tap:"",shapes:[
      {key:"shape_1",name:"Riverside road",type:"path",look:"rg_route",default_corner:"smooth",knots:[K(120,399),K(230,395),K(330,393),K(440,398)]}],
     onWall:[{id:"ag1",name:"Tram",look:"wl_tram",intensity:"normal",placement:{anchor:"shape_1"},cue:"view"}]}},
  {id:"castle_hill",name:T("Castle hill","Colina do castelo"),summary:T("The castle's hill over the town.","A colina do castelo sobre a cidade."),
    category:"category_1",level:"level_2",status:"partial_damage",pos:{x:252,y:178},card:"painting",
    world:{presence:"",point:"",region:"",tap:"",shapes:[
      {key:"shape_1",name:"Outline",type:"polygon",look:"",default_corner:"sharp",knots:[K(220,204),K(220,156),K(228,148),K(236,154),K(236,163),K(254.5,153.5),K(269.5,163),K(270,161.5),K(282,161.5),K(282,204)]}],onWall:[]}},
  {id:"hilltop_convent",name:T("Hilltop convent","Convento no alto"),summary:T("",""),category:"category_2",level:"level_3",status:"",soon:true,pos:{x:149,y:139},card:"",
    world:{presence:"",point:"",region:"",tap:"",shapes:[],onWall:[]}},
  {id:"arcaded_house",name:T("Arcaded house","Casa com arcadas"),summary:T("",""),category:"category_4",level:"level_3",status:"",soon:true,pos:{x:160,y:361},card:"",
    world:{presence:"",point:"",region:"",tap:"",shapes:[],onWall:[]}},
  {id:"ribeira_palace",name:T("The Ribeira Palace","O Paço da Ribeira"),summary:T("The king's palace on the river, before 1755.","O palácio do rei junto ao rio, antes de 1755."),
    category:"category_1",level:"level_1",status:"destroyed",pos:{x:395,y:357},card:"painting",point:"painting",
    /* the lost building rises (merge P5.1): its card's 3D Model block (by its key) stands on the wall here, 24 cm tall, its look the
       showcase's "The lost building rises" (Library › 5.2) */
    world:{presence:"point",point:"",region:"",tap:"",shapes:[],onWall:[{id:"rp1",name:"The palace rises",look:"m3_rise",intensity:"normal",placement:{block:"b_3d",height_cm:24},cue:"view"}]}}]})(wallKnot);
