/* Caption anchors (round The developer's notes, calls 225-226): the panel's physical captions (the museum's printed labels on or by the
   tiles) become anchors. The author marks each caption's spot on the painting and links it to its place (Places › 3.1 The wall › On the
   wall › Caption anchors); a visitor who taps a caption seen through the camera lights its place, a line drawn from the caption to it,
   and the place's name. Reading the caption's text is out of v1 (call 226): the anchor is its spot, not its words.
   The Lab's painting has no physical captions: its two anchors are stand-ins (stand:true), drawn as small plaques on the wall so the
   flow can be pressed; the real wall's are the museum's own, never drawn.
   Unity: CaptionAnchor (data on WallConfigData: id, wall spot, place), a tap's ray hitting an anchor's spot on the tracked wall, the
   line a LineRenderer in the wall's frame to the place's marker (CaptionAnchorView). */
D.wall.captions=[{id:"cap_1",name:T("Caption 1 (stand-in)","Legenda 1 (substituta)"),at:{x:452,y:268},place:"ribeira_palace",stand:true},
  {id:"cap_2",name:T("Caption 2 (stand-in)","Legenda 2 (substituta)"),at:{x:210,y:250},place:"castle_hill",stand:true}];
/* the fixed rules: how long the place stays lit (s), the plaque's size on the Lab's wall (wall units), the tap's reach (px) */
var CA_RULES={lit_s:4,plaque:[18,7],reach_px:30};
var CA_ART={plaque:[244,236,214],edge:[90,70,40],line:[255,255,255]};
ui.ca={lit:null,t0:0};
function caList(){return D.wall.captions||[]}
/* the stand-ins' plaques (Lab only: the real wall's captions are printed) and the lit place's line */
on("world.drawOver",function(e,now){if(LAB.wall!=="lisbon")return;var x=e.ctx,P=CA_RULES.plaque;caList().forEach(function(c){if(!c.stand)return;x.save();x.fillStyle=c32(CA_ART.plaque,0.92);x.strokeStyle=c32(CA_ART.edge,0.9);x.lineWidth=0.8;
    x.beginPath();x.rect(c.at.x-P[0]/2,c.at.y-P[1]/2,P[0],P[1]);x.fill();x.stroke();x.fillStyle=c32(CA_ART.edge,0.8);for(var i=0;i<3;i++)x.fillRect(c.at.x-P[0]/2+3,c.at.y-P[1]/2+1.6+i*1.5,P[0]-6-(i===2?6:0),0.6);x.restore()});
  var L0=ui.ca.lit,c=L0&&caList().filter(function(q){return q.id===L0})[0],p=c&&placeById(c.place);if(!p)return;var k=(now-ui.ca.t0)/CA_RULES.lit_s;if(k>=1){ui.ca.lit=null;return}WORLD.busy=true;
  var a=k<0.85?1:(1-k)/0.15,u=1/e.sc;x.save();x.globalAlpha=a;x.strokeStyle=c32(CA_ART.line,0.95);x.lineWidth=2.2*u;x.shadowColor=c32([0,0,0],0.5);x.shadowBlur=6*u;
  var still=motionOf("feedback")!=="play",gk=still?1:Math.min(1,k/0.15);x.beginPath();x.moveTo(c.at.x,c.at.y);x.lineTo(c.at.x+(p.pos.x-c.at.x)*gk,c.at.y+(p.pos.y-c.at.y)*gk);x.stroke();
  x.beginPath();x.arc(p.pos.x,p.pos.y,14*u,0,7);x.stroke();x.restore()});
/* a tap: on a caption's spot (within reach) it lights its place; the place's own tap is left to On tap */
function caAt(sx,sy){var best=null,bd=CA_RULES.reach_px;caList().forEach(function(c){var s=worldToScreen(c.at.x,c.at.y),d=Math.hypot(s.x-sx,s.y-sy);if(d<bd){bd=d;best=c}});return best}
function caLight(c){if(!c)return false;ui.ca.lit=c.id;ui.ca.t0=performance.now()/1000;WORLD.focus=c.place;WORLD.focusT0=ui.ca.t0;feedback("tap");worldKick();emit("caption.lit",c.id,c.place);return true}
ph.addEventListener("click",function(e){if(!worldOn()||ui.view!=="main"||ui.stop!=="closed"||e.target.closest&&e.target.closest("button,a,.ts-panel,.mainc .mn-top,.mn-bar"))return;var r=ph.getBoundingClientRect(),q=r.width/ph.offsetWidth,
    c=caAt((e.clientX-r.left)/q,(e.clientY-r.top)/q);if(!c)return;e.preventDefault();e.stopPropagation();caLight(c)},true);

/* ----- the Editor: Places › 3.1 The wall › On the wall › Caption anchors (an accordion, in place) ----- */
edPart("wall:captions",function(){var Ls=caList();return fo("wall:captions",'Caption anchors <span class="sub">· '+Ls.length+' · the panel\'s printed captions, each linked to its place</span>',null,function(){
  return note("Each physical caption on or by the panel: its spot on the painting and its place. A visitor who taps it through the camera lights the place, with a line from the caption. The Lab's painting has no printed captions: these two are stand-ins, drawn as plaques.")+
    Ls.map(function(c,i){var B="D.wall.captions."+i,pl=placeById(c.place);return fo("ca:"+c.id,esc(L(c.name))+' <span class="sub">· '+esc(pl?L(pl.name):c.place)+(c.stand?" · a stand-in":"")+'</span>',null,function(){
      return row("Its place",psel(B+".place",D.wall.pois.map(function(p){return[p.id,L(p.name)]})),"The place it lights.")+
        row("Its spot",'<span class="ro">x '+esc(fmtNum(c.at.x))+' · y '+esc(fmtNum(c.at.y))+'</span>',"On the painting, in the wall's units (Unity: a handle in the Scene view on the tracked wall).")+
        row("Try",'<button class="ubtn sm" type="button" data-catry="'+esc(c.id)+'">Tap it</button>',"Taps the caption on the preview phone.")},4)}).join("")},3)});
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-catry]");if(!t)return;e.preventDefault();e.stopPropagation();caDemo(t.dataset.catry)},true);
function caDemo(id){if(G.on)stopTour();if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.view!=="main"){goScreen("main",{stop:"closed"});renderPhone(false)}var c=caList().filter(function(q){return q.id===id})[0]||caList()[0];if(!c)return;
  mainLookAt(c.at.x/D.wall.plane.w,c.at.y/D.wall.plane.h);caLight(c)}
rowDemos(function(key){if(/^D\.wall\.captions\./.test(key))return{wall:true,wait:900,act:function(){var m=/captions\.(\d+)/.exec(key),c=caList()[m?+m[1]:0];caDemo(c&&c.id)},ring:"#world"}});
