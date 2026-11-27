/* The wall games' pure rules (round P10.6, call 118 c; study _4.5 G4, G8, G9, §5.5): put the tiles back's pieces and its snap, the quest's
   clues and their order, the family roles' lines. No drawing, no state: world/wall-puzzle.js, world/wall-quest.js and world/game-family.js
   call them, tests/test13g runs them in Node. Unity (PROPOSED): PuzzlePlan and SnapRule (G4), QuestPlan (G8), FamilyRoles (G9), plain C#
   classes EditMode-tested; the pieces are quads under the wall root, a drop is a raycast on the wall plane, in the wall's units.
   - Put the tiles back (G4): a section shows gaps and the pieces float beside the wall; Fun gets 3 big pieces with a magnetic snap, Expert
     5 smaller ones with a tighter snap (PUZZLE_FORMS: a code declaration, shown on Experiences › 6.0). A piece is a square tile of the wall
     round a spot: the section's finds first (their middles, in wall order), then tiles spread evenly over the section, never two pieces
     on each other, never past the wall's edge.
   - The quest (G8): its clues in order, each a find (G1, by looking) then its tile put back (G4); a find only counts as the clue shown
     (the order is the story's); "Lost things" drafts the clues from the hunt's finds: one a section first, then the rest, in wall order.
   - Family roles (G9): the Reader's "psst" line is the find's own line for the grown-up, else the hint; "Pass the phone!" between finds
     (never after the last); the team's stars, one a find the family found together. */
var PUZZLE_FORMS={fun:{n:3,size:56,tol:24,magnet:true},expert:{n:5,size:36,tol:8,magnet:false}};
/* the form an audience plays (an audience with none plays Fun's) */
function puzzleFormOf(aud){return PUZZLE_FORMS[aud]||PUZZLE_FORMS.fun}
/* the pieces of a section: sec {x0, x1}, finds [{id, x, y}] (the section's find zones' middles), n pieces of size s (wall units) on a wall
   W x H. Returns [{id, x, y, s}] (the piece's middle), at most n: the finds first in wall order, then spread tiles ("t1"...), none
   overlapping another or the wall's edge */
function puzzlePieces(sec,finds,n,s,W,H){var out=[],h=s/2,fit=function(x,y){return x-h>=Math.max(0,sec.x0)&&x+h<=Math.min(W,sec.x1)&&y-h>=0&&y+h<=H&&out.every(function(p){return Math.abs(p.x-x)>=s||Math.abs(p.y-y)>=s})};
  (finds||[]).slice().sort(function(a,b){return a.x-b.x}).forEach(function(f){if(out.length<n){var x=Math.max(sec.x0+h,Math.min(sec.x1-h,f.x)),y=Math.max(h,Math.min(H-h,f.y));if(fit(x,y))out.push({id:f.id,x:x,y:y,s:s})}});
  // the rest: tiles over the section, three rows (the painted city's middle band), columns a piece apart, the middle column first
  var cols=Math.max(1,Math.floor((sec.x1-sec.x0)/s)),rows=[0.45,0.65,0.3],k=0;
  for(var r=0;r<rows.length&&out.length<n;r++)for(var c=0;c<cols&&out.length<n;c++){var x=sec.x0+(c+0.5)*(sec.x1-sec.x0)/cols,y=H*rows[r];if(fit(x,y))out.push({id:"t"+(++k),x:x,y:y,s:s})}
  return out}
/* the snap: a piece dropped at drop {x, y} (its middle, wall units) goes home {x, y} when within tol; d its distance */
function snapRule(drop,home,tol){var d=Math.hypot(drop.x-home.x,drop.y-home.y);return{snap:d<=tol,d:d}}
/* the magnet (Fun): while dragged within twice the tolerance, its gap glows (the pull to come) */
function snapNear(drop,home,tol){return Math.hypot(drop.x-home.x,drop.y-home.y)<=2*tol}
/* ----- the quest (G8) ----- */
/* "Lost things": the quest's draft clues from the hunt's finds [{id, x (its home zone's middle)}] and the sections [{x0, x1}]: the first find
   of each section (wall order), then the other finds in the hunt's order, n in all; returned in wall order (the story walks the wall) */
function questDraft(finds,sections,n){var pick=[],has=function(f){return pick.indexOf(f)>=0};
  (sections||[]).forEach(function(s){var f=(finds||[]).filter(function(q){return q.x>=s.x0&&q.x<s.x1+(s===sections[sections.length-1]?1e-9:0)}).sort(function(a,b){return a.x-b.x})[0];if(f&&pick.length<n)pick.push(f)});
  (finds||[]).forEach(function(f){if(pick.length<n&&!has(f))pick.push(f)});
  return pick.sort(function(a,b){return a.x-b.x}).map(function(f){return f.id})}
/* the clue now: the first clue not done, in order (-1: all done); done {find id: true} */
function questNext(clues,done){for(var i=0;i<(clues||[]).length;i++)if(!(done||{})[clues[i].find])return i;return-1}
/* a find counts only as the clue shown (the story's order): clues[i].find */
function questAccepts(clues,i,findId){return i>=0&&!!clues[i]&&clues[i].find===findId}
/* ----- family roles (G9) ----- */
/* the Reader's psst for a find: its line for the grown-up when written, else the hint (the ladder's direction); none without roles */
function familyPsst(on,reader,hint){if(!on)return null;var r=String(reader||"").trim(),h=String(hint||"").trim();return r?{kind:"reader",text:r}:h?{kind:"hint",text:h}:null}
/* "Pass the phone!" after find k of n (0-based) is put back: between finds, never after the last, only with roles */
function familyPass(on,k,n){return!!on&&k>=0&&k<n-1}
/* the team's stars: one a find the family found (co-op: nobody loses one) */
function familyStars(found){return(found||[]).length}
