/* The search map's pure geometry (round P10.7c, call 143 k, call 145 B4; study _4.6.1 B5, §5.6, §6.1): the strip at the search panel's
   foot and the square loupe above the finger, as numbers. No drawing, no state: world/wall-strip.js (the strip) and world/wall-loupe.js
   (the loupe) ask it; tests/test13m runs it in Node on the real 22.5 m wall and on the Lab's own wall.
   - The strip: the whole wall at the panel's width, or, for a wall nearer a square, a thumbnail at most 64 pt tall (one rule on both
     walls: the real wall 358 x 18.2 pt, 15.9 pt a metre; the Lab's 93 x 64 pt, 55 pt a metre). It never picks a place.
   - The loupe: a 160 pt square (200 at text L), 28 pt above the strip, centred on the finger and kept 16 pt inside the screen; its scale
     84 pt a metre, or the scale that keeps every pair of places 44 pt apart (rounded up to 10 pt a metre), at most 8x the strip's; its
     zoom steps 3x, 5.3x and 8x the strip's (the default the middle one); places closer than 44 pt in it are one cluster; a press on
     a place that moves past the touch slop (6 pt) pans the loupe instead of picking it.
   - The layout with the keyboard up (the study's phone, iPhone 15: 852 pt, the keyboard with its predictive bar about 336 pt): the
     strip just above the keyboard, the loupe 28 pt above the strip, and the height the field, the chips, the rows and the strip need.
   Unity (PROPOSED): WallGeometry (the strip's frame and the loupe's crop from one geometry, so they cannot drift) and WallLoupeRules,
   plain C# EditMode-tested on the same fixtures. */
var LOUPE_RULES={size:160,sizeL:200,gap:28,ppm:84,ppmStep:10,pair:44,maxX:8,steps:[3,5.3,8],gutter:16,panelW:358,thumbMax:64,label:24,slop:6};
/* the study's phone and the search panel's parts (pt): an estimate of the keyboard with its predictive bar, the home bar, the safe top */
var SEARCH_LAYOUT={H:852,W:393,top:59,kb:336,home:34,field:60,chips:40,row:48,rowL:64,strip:24,gap:8};
/* the strip of a wall w x h metres: the panel's width, or the thumbnail's height cap (pt); its scale (pt a metre) */
function stripGeom(wall,o){o=o||LOUPE_RULES;var r=wall.w/wall.h,w=Math.min(o.panelW,o.thumbMax*r);return{w:w,h:w/r,ppm:w/wall.w}}
/* the closest two points of a list ({x, y} in metres): their distance (m), Infinity for fewer than two */
function pairMin(pts){var best=Infinity;for(var i=0;i<pts.length;i++)for(var j=i+1;j<pts.length;j++)best=Math.min(best,Math.hypot(pts[i].x-pts[j].x,pts[i].y-pts[j].y));return best}
/* the loupe's default scale on a wall: {map (the strip's pt a metre), need (the pt a metre that puts the closest pair 44 pt apart), ppm}:
   the larger of 84 and need (need rounded up to 10 pt a metre), never over 8x the strip */
function loupeScale(wall,pts,o){o=o||LOUPE_RULES;var map=stripGeom(wall,o).ppm,d=pairMin(pts),need=isFinite(d)&&d>0?o.pair/d:0,
    ppm=need>o.ppm?Math.ceil(need/o.ppmStep)*o.ppmStep:o.ppm;return{map:map,need:need,ppm:Math.min(ppm,o.maxX*map)}}
/* the zoom steps (pt a metre): − and + as 3x and 8x against the default's 5.3x, + never past 8x the strip */
function loupeSteps(ppm,map,o){o=o||LOUPE_RULES;var s=o.steps;return[ppm*s[0]/s[1],ppm,Math.min(ppm*s[2]/s[1],o.maxX*map)]}
/* what a square loupe of size pt shows at ppm: the wall's width shown (m), the wall's band in it (pt), the label margins above and below
   (pt) and its frame's width on the strip (pt) */
function loupeView(size,ppm,wall,map){var band=Math.min(size,wall.h*ppm);return{shown:size/ppm,band:band,margin:(size-band)/2,frame:size/ppm*map}}
/* the loupe's centre on the screen for a finger at fx (pt): kept between the gutters (96-297 pt on a 393 pt phone at 160); the tail's
   offset from the centre to the finger, kept inside the loupe's lower edge */
function loupeCentre(fx,size,W,o){o=o||LOUPE_RULES;var lo=o.gutter+size/2,hi=W-o.gutter-size/2,x=Math.max(lo,Math.min(hi,fx)),t=size/2-o.gutter;return{x:x,tail:Math.max(-t,Math.min(t,fx-x)),lo:lo,hi:hi}}
/* the layout on the phone L (SEARCH_LAYOUT): the strip just above the keyboard (or the home bar when it is down), the loupe gap pt above
   the strip, and the room left above the loupe for the field, the chips and the first rows ([top, bottom] in pt from the screen's top) */
function searchLayout(L,size,kbUp,o){o=o||LOUPE_RULES;var st=L.H-(kbUp?L.kb:L.home)-L.strip,lb=st-o.gap,lt=lb-size;return{strip:[st,st+L.strip],loupe:[lt,lb],room:lt-L.top-L.field}}
/* the height the search panel needs over the keyboard with n rows (text L's taller rows), and the height free there */
function searchHeight(L,n,textL,strip){var s=strip==null?L.strip:strip;return{need:L.field+s+L.gap+L.chips+n*(textL?L.rowL:L.row),free:L.H-L.top-L.kb}}
/* the loupe's crop of the wall (m) around a centre c {x, y}: size/ppm square, kept on the wall (the content stops at its ends); a wall
   shorter than the square keeps its middle */
function loupeCrop(c,size,ppm,wall){var s=size/ppm,cl=function(v,len){return len<=s?(len-s)/2:Math.max(0,Math.min(len-s,v-s/2))};return{x0:cl(c.x,wall.w),y0:cl(c.y,wall.h),s:s}}
/* the places in the loupe ({id, x, y} in pt, in the wall's order) gathered into clusters: each place joins the first cluster whose leader
   (its first place) is closer than minPt, else it leads a new one (no chaining: a cluster never grows along the wall); each cluster {ids,
   x, y} stands at its leader, so two clusters are always a fingertip apart; one place a cluster of one */
function loupeClusters(pts,minPt){var out=[];pts.forEach(function(p){var c=out.filter(function(k){return Math.hypot(p.x-k.x,p.y-k.y)<minPt})[0];if(c)c.ids.push(p.id);else out.push({ids:[p.id],x:p.x,y:p.y})});return out}
