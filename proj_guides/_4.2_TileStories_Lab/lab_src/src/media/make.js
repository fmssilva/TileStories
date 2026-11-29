/* Make media (round P9.3, calls 114-115; study _4.4 §4.2-§4.6, §9.2-§9.4): content generation as a framework of options for authors,
   in place. One foldout of the study's steps, opened where the author is:
   - Places › the POI › 3.3.4 Media: + Make media (at the list's end);
   - Places › the POI › 3.3.5 On the wall: each use's passive line (what it plays now and why: the ladder) and Make media for this use
     (the flow opens in the use's own foldout, pre-filled: the template's kind, the use's region).
   The steps: What (MEDIA_MAKE's kinds) · For (the region, its crop with frame 0 marked) · Source (code look: no file, the flow closes;
   generate; Blender; upload) · With (the kind's default generator, 5.7's pick, as a passive line; another allowed one is a pick, never
   an override) · Prompt (the kind's template filled from the style guide and the place, editable text) · Quote (mediaQuote: the takes,
   the cost, the provider's month against its cap; over it Generate is off and says why). Generate writes a job card (Q1 a: generation
   runs from a job the Architect runs locally with the keys; no key ever in a page): kind, crop, input and its rights, prompt, generator,
   quote; Copy or Download. Add the files takes the Architect's result (its QA JSON) back as Draft takes. Review on the wall: the take
   plays on the use's region (the ladder's preview), the takes side by side, the code twin a toggle, the auto-check chips, Approve (the
   take approved, the use plays it, its label computed: Animated with AI, Reconstruction · AI).
   - Library › 5.1 All media gains the Review queue (Draft takes by job) and its chips (Made by, input rights unknown, no code twin).
   - Library › 5.7 Authoring v0: the providers (key found yes / no in this Lab's keys, never the key; the prices' date), each kind's
     default generator and format, the monthly caps and the spend meter, the style guide (the palette from the wall's art, the
     negatives, the motion rules, the generation source), the prompt templates, the jobs.
   Unity: MediaMakeWindow (an Editor window on the POI Editor's Media and On the wall rows), MediaJob (the job card's JSON, the same
   file), MediaQuoteRule, the Authoring settings asset (account-wide, E6). */

/* ----- the author's authoring settings (5.7; account-wide, stored once and shown in every wall: E6) ----- */
D.authoring={
  /* the monthly cap per provider: $10 (Q7 a); ElevenLabs counted in credits (about $10 of its Creator plan) */
  caps:{gemini:10,kling:10,fal:10,stability:10,meshy:10,runway:10,elevenlabs:59500},
  /* each kind's default generator (a pick among the kind's own, MEDIA_MAKE) */
  kinds:(function(){var o={};MEDIA_MAKE.forEach(function(k){if(!k.later&&k.gen&&k.gen.length)o[k.id]=k.gen[0]});return o})(),
  /* the wall's style guide: what every prompt must avoid, how things move; the palette is the wall's art's (computed, never typed) */
  style:{negatives:"no photorealism, no 3D look, no new objects, no text or lettering, no zoom, no pan, no colours outside the panel's cobalt and tin white",
    motion:"a locked camera; calm, painterly motion; small movements that loop with no seam; painted figures move in 2-4 frame wobbles, never smooth realism"},
  /* the prompt templates per kind: {place} the place, {region} the region, {negatives} and {motion} the style guide */
  templates:{
    living:"A blue-and-white 18th-century Portuguese azulejo tile painting of {region} at {place} comes gently alive. {motion}. Keep the hand-painted cobalt-on-white brush style, flat; {negatives}.",
    repaint:"Repaint only {region} at {place} as it may have looked in colour, using the reference painting for its colours; keep every line, window and tile joint of the tile painting exactly in place; painted, flat; {negatives}.",
    cover:"Remove the {region} and paint plain wall and tiles in its place, matching the tile painting around it exactly; {negatives}.",
    panel:"One square comic panel of a story beat at {place}, painted as a Portuguese azulejo tile panel in the style of the reference tiles: cobalt brushwork on a tin-white glaze, a grid of square tiles with thin grout joints, a simple blue border; flat, hand-painted; {negatives}.",
    cutout:"Cut out {region} from the tile painting with clean edges (an alpha matte).",
    layers:"Split the tile painting of {region} into 3 layers by depth (sky, the far city, the near quay with its figures), each with the background filled behind its objects.",
    walk:"The painted {region} of the azulejo moves a few steps to the right on a plain ground; {motion}; {negatives}.",
    model:"A 3D model of {region} at {place}, in the style of the tile painting, under 2 MB.",
    fall:"The {region} of {place} breaks into tile-sized shards that fall (Blender: Cell Fracture and rigid bodies, the slab textured with the crop, an orthographic camera matching the wall).",
    bed:"A seamless 20 s loop of the sound of {region} at {place}, far away, no voices, no music.",
    sfx:"A short sound of {region} at {place}, no voices, no music.",
    music:"A soft instrumental bed for a story told at {place}, calm, no voices."},
  /* the generation jobs (the queue), written by Generate, their results added by Add the files */
  jobs:[]};
/* the generation source (call 115 d): the high-resolution photo of the Grande Panorama on Wikimedia Commons, registered to the wall's
   Lab photo (the crops are given in the wall's units and mapped on it by the Architect's runner). The wall's media (3.1) */
D.wall.genSource="media:wall_source_commons";
ui.mk=null;ui.mkJob="";ui.mkReview=null;
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.authoring\\.|D\\.wall\\.genSource$|"));

/* ----- the rules over the author's settings ----- */
/* a provider's month: its jobs' quotes this month ($, or credits) */
function mkMonth(prov,month){return D.authoring.jobs.filter(function(j){return j.generator&&j.generator.provider===prov&&String(j.when).slice(0,7)===month}).reduce(function(n,j){return n+(j.quote&&(j.quote.credits||j.quote.usd)||0)},0)}
function mkToday(){return new Date().toISOString().slice(0,10)}
/* the flow's values now: each from its declaration (the kind, 5.7's default, the style guide, the use) unless the author picked another */
function mkState(){var m=ui.mk;if(!m)return null;var K=mediaMakeKind(m.kind)||MEDIA_MAKE[0],src=K.sources&&K.sources.indexOf(m.source)>=0?m.source:mediaSourceStart(K);
  var genId=m.gen&&(K.gen||[]).indexOf(m.gen)>=0?m.gen:src==="blender"?"blender":D.authoring.kinds[K.id]||(K.gen||[])[0],row=mediaPriceRow(src==="blender"?"blender":genId),inp=mediaRec(D.wall.genSource),rights=inp?inp.inputRights:"unknown";
  var p=placeById(m.home),reg=mkRegions(p),R=reg.filter(function(x){return x.key===m.part})[0]||reg[0]||null,takes=+m.takes||K.takes||1;
  var q=src==="generate"||src==="blender"?mediaQuote({row:row,format:K.format,takes:takes,month:row?mkMonth(row.provider,mkToday().slice(0,7)):0,cap:row?D.authoring.caps[row.provider]:null,today:mkToday()}):null,al=row?mediaGenAllowed(row,rights):{ok:false,why:"no generator"};
  return{K:K,src:src,genId:genId,row:row,place:p,region:R,regions:reg,takes:takes,quote:q,allowed:al,rights:rights,input:inp,prompt:m.prompt!=null?m.prompt:mkPrompt(K,p,R)}}
/* the place's regions a file may fit: its named parts with a box, its closed shapes, the use's own box */
function mkRegions(p){if(!p)return[];var out=(p.world.parts||[]).filter(function(q){return q.box}).map(function(q){return{key:"part:"+q.key,name:L(q.name),box:q.box}});
  p.world.shapes.forEach(function(sh){var g=wallShape(sh,D.wall.plane.pxcm);if(g.pts.length>1)out.push({key:"shape:"+sh.key,name:sh.name,box:wallBox(g.pts)})});return out}
/* the kind's prompt template filled from the style guide and the place */
function mkPrompt(K,p,R){var t=D.authoring.templates[K.prompt]||"",st=D.authoring.style;return t.replace("{place}",p?L(p.name):"the wall").replace("{region}",R?R.name.toLowerCase():"the region").replace("{negatives}",st.negatives).replace("{motion}",st.motion)}
/* the job card (MediaJob): what the Architect's runner needs and nothing secret */
/* its id the next number (a job written for a use the author did not make here, such as the sound walk's, is named by that use) */
function mkJobOf(s,m){var n=D.authoring.jobs.filter(function(j){return/^job_\d+$/.test(j.id)}).length+1,b=s.region?s.region.box:null;return{id:"job_"+("000"+n).slice(-4),kind:s.K.id,record:{kind:s.K.kind,role:s.K.role},home:m.home,use:m.use||"",
  crop:b?{wall:"lisbon_1755",box:[b.x0,b.y0,b.x1,b.y1].map(function(v){return Math.round(v*10)/10}),units:"the wall's plane (640 x 441.5, 3.8 a cm)",margin:0.1,frame0:!!s.K.format.frame0}:null,
  input:{record:D.wall.genSource,name:s.input?s.input.name:"",rights:s.rights},source:s.src,generator:s.row?{id:s.row.id,provider:s.row.provider,model:s.row.model,version:s.row.version}:null,
  format:s.K.format,takes:s.takes,prompt:s.prompt,negatives:D.authoring.style.negatives,twin:s.K.twin?"look:"+s.K.twin:"",
  quote:s.quote?{usd:s.quote.usd,credits:s.quote.credits,line:s.quote.line,prices_checked:MEDIA_PRICES.checked}:null,when:mkToday(),state:"written",
  returns:"a result JSON: {job, takes: [{file, qa: {palette_de, grid, seam, flicker, length_s, size_mb}}]} with the files beside the Lab"}}
/* the Architect's result back as Draft takes (one record each, made by the job; Unity: MediaRecord drafts in the wall's MediaLibrary) */
function mkAddFiles(res){var j=D.authoring.jobs.filter(function(x){return x.id===res.job})[0];if(!j)return{ok:false,why:"no job "+res.job+" in this wall"};var K=mediaMakeKind(j.kind),added=[];
  (res.takes||[]).forEach(function(t,i){var id=j.id+"_t"+(i+1);if(mediaRec("media:"+id))return;
    D.media.push(mRec({id:id,kind:j.record.kind,role:j.record.role,name:K.name+" · "+j.id+", take "+(i+1),file:t.file,size:Math.round((+(t.qa||{}).size_mb||0)*1048576),home:j.home?"pois/"+j.home:"_wall",tier:"full",review:"draft",moves:K.kind!=="picture",
      files:{lab:t.file},format:j.format,fits:j.crop?{wall:j.crop.wall,box:j.crop.box,frame0:j.crop.frame0,feather_cm:j.format.feather_cm,grout:!!j.format.grout,palette:j.format.palette||""}:null,fallback:j.twin,
      make:{how:j.source==="blender"?"blender":"generate",tool:j.generator?mediaProvider(j.generator.provider).name:"",model:j.generator?j.generator.model:"",version:j.generator?j.generator.version:"",inputs:[j.input.record],prompt:j.prompt,takes:j.takes,picked:null,
        cost:{usd:j.quote?j.quote.usd/Math.max(1,j.takes):0},when:j.when.slice(0,7),job:j.id,steps:t.steps||["the job's chain"]},inputRights:j.input.rights,qa:t.qa||{},
      source:{by:"Generated for TileStories",from:j.generator?mediaProvider(j.generator.provider).name:"",url:""},licence:"The project's own",credit:T("",""),
      evidence:{kind:K.recon?"reconstruction":"record",sure:"medium",how:T("","")}}));added.push(id)});
  j.state="returned";return{ok:true,added:added}}
/* the auto-check chips from a take's QA JSON (study §4.2 step 7): each a word and whether it passes */
function mkChips(qa){qa=qa||{};var c=[];if(qa.palette_de!=null)c.push(["Palette ΔE "+qa.palette_de,qa.palette_de<=6]);if(qa.grid!=null)c.push(["Grid "+(qa.grid?"steady":"swims"),!!qa.grid]);
  if(qa.seam!=null)c.push(["Loop seam "+qa.seam,qa.seam<=2]);if(qa.flicker!=null)c.push(["Flicker "+qa.flicker,qa.flicker<=1]);if(qa.length_s!=null)c.push([qa.length_s+" s",true]);if(qa.size_mb!=null)c.push([qa.size_mb+" MB",qa.size_mb<=2]);return c}
/* approve a take: approved, picked in its job, played by the use it was made for (the label is computed from then on) */
function mkApprove(id){var r=mediaRec("media:"+id);if(!r)return false;r.review="approved";var j=D.authoring.jobs.filter(function(x){return x.id===r.make.job})[0];
  if(j){r.make.picked=+String(id).split("_t").pop();var u=mkUseOf(j);if(u)u.media="media:"+id;j.state="approved"}if(ui.mkReview&&ui.mkReview.take===id)ui.mkReview=null;return true}
function mkUseOf(j){var p=placeById(j.home),all=p?(p.world.onWall||[]):D.wall.onWall||[];return all.filter(function(u){return u.id===j.use})[0]||null}
/* the takes of a job */
function mkTakes(jobId){return D.media.filter(function(r){return r.make&&r.make.job===jobId})}

/* ----- the flow, one foldout (drawn where it was opened: 3.3.4, or in the use's foldout on 3.3.5) ----- */
function mkOpen(o){var p=placeById(o.home),K=mediaMakeKind(o.kind)||MEDIA_MAKE[0];ui.mk=Object.assign({home:o.home,use:"",kind:K.id,part:"",source:mediaSourceStart(K),gen:"",prompt:null,takes:0},o);
  ui.op["mk:flow"]=true;ui.mkJob="";return ui.mk}
function mkFlow(where){var m=ui.mk;if(!m||(m.use||"")!==(where||""))return"";var s=mkState(),K=s.K;
  return fo("mk:flow",'Make media <span class="sub">· '+esc(K.name)+(s.region?' for '+esc(s.region.name):"")+'</span>',null,function(){
    var b=s.region&&s.region.box,ch=s.src==="code";
    return'<div class="mm-flow" data-mkflow="1">'+
      row("What",kSelect('data-mk="kind"',MEDIA_MAKE.map(function(k){return[k.id,k.name+(k.later?" (later: "+k.later+")":""),!!k.later]}),K.id),"What to make: each kind declares its record, the template that plays it, its sources, its generators, its format and its prompt template (Library › 5.7 Authoring holds the defaults).")+
      row("For",kSelect('data-mk="part"',s.regions.map(function(x){return[x.key,x.name]}),s.region?s.region.key:"")+(b?'<canvas class="mm-crop" data-mkcrop="'+[b.x0,b.y0,b.x1,b.y1].join(",")+'" aria-label="The crop" width="'+Math.round((b.x1-b.x0)*2)+'" height="'+Math.round((b.y1-b.y0)*2)+'"></canvas><span class="uses">Frame 0: the wall as it is, so the file grows out of the real tiles</span>':""),"The region the file fits (a part or a shape of the place; started from a use, its anchor): its crop from the wall, at the box plus 10 % (the job card names it in the wall's units).")+
      row("Source",segOf(mediaSourcesOf(K).map(function(v){var w=(MEDIA_SOURCES.filter(function(x){return x[0]===v})[0]||[v,v])[1];return{attrs:'data-mksrc="'+v+'"',label:esc(w),on:v===s.src}})),"Library first (a fixed rule): the sources in this order. Code look: the use keeps its look, no file (the first choice for what the code already draws well). Stock: a free library asset (CC0, public domain, CC BY with its credit), palette-locked to the wall. Upload: a file you have. Blender: a job for the Architect's Blender script. Capture: a photo or a scan. Generate: a job for the Architect's runner, last, when no library asset fits or the asset grows from the wall.")+
      (ch?note("The code look: nothing to make. "+(K.twin?"Its look, "+((effectResolve({look:K.twin})||{}).name||K.twin)+", plays on the region (the code twin of any file).":"")):
       (s.src==="upload"?note("Upload: put the file beside the Lab and add it with Add the files (its record is a Draft until you approve it)."):
        row("With",'<span class="ro" data-mkwith="1">'+esc(s.row?s.row.name+(K.format.s?" · "+K.format.s+" s":"")+" · "+s.takes+(s.takes===1?" take":" takes"):"no generator")+'</span>'+
          (s.src==="generate"&&(K.gen||[]).length>1?kSelect('data-mk="gen"',K.gen.map(function(g){var r=mediaPriceRow(g),a=mediaGenAllowed(r,s.rights);return[g,r.name+(a.ok?"":" (not for these inputs)"),!a.ok]}),s.genId):""),
          "The kind's default generator (Library › 5.7) with its format and takes; another of the kind's generators is a pick here, never a value changed. A provider whose terms do not fit the input's rights is not offered.")+
        rowRo("Input",(s.input?s.input.name:"(none)")+" · "+mediaWord(MEDIA_RIGHTS,s.rights),"What the generator is given: the wall's generation source (call 115 d: the Wikimedia high-resolution photo, CC BY-SA 2.0, credited), the crop mapped on it. Its rights decide which providers may take it.")+
        row("Prompt",kArea('data-mk="prompt"',s.prompt,4),"Filled from the kind's template (Library › 5.7), the style guide's negatives and motion rules, and the place: edit the words here (the prompt is content).")+
        row("Quote",'<span class="ro" data-mkquote="1">'+esc(s.quote?s.quote.line:"")+'</span>'+(s.quote&&s.quote.why?note(esc(s.quote.why),"warn"):"")+(!s.allowed.ok?note(esc(s.allowed.why),"warn"):"")+
          ' <button class="ubtn sm" type="button" data-mkgo="1"'+(s.quote&&!s.quote.over&&s.allowed.ok?"":" disabled")+'>Generate</button>',"The takes, the cost (MEDIA_PRICES, checked "+MEDIA_PRICES.checked+") and the provider's month against its cap. Generate writes the job card: the Architect runs it with the keys, every paid job asked first (D14); no key is ever in a page.")))+
      mkJobHtml()+'</div>'},where?4:3)}
/* the job card just written, and its result: Add the files, the takes, Review on the wall, Approve */
function mkJobHtml(){var j=D.authoring.jobs.filter(function(x){return x.id===ui.mkJob})[0];if(!j)return"";var ts=mkTakes(j.id),R=ui.mkReview;
  return'<div class="mm-job" data-mkjob="'+esc(j.id)+'">'+jsonBox("Job card · "+j.id,j)+'<div class="btnrow"><button class="ubtn sm" type="button" data-mkcopy="1">Copy</button> <button class="ubtn sm" type="button" data-mkdown="1">Download</button>'+(ui.mkSaved&&ui.mkSaved.id===j.id?' <span class="uses" data-mksaved="1">'+esc(ui.mkSaved.line)+'</span>':"")+'</div>'+
    row("Add the files",kInput("file",'accept=".json,application/json" data-mkfiles="'+esc(j.id)+'"'),"The Architect's result for this job (a JSON naming each take's file and its auto-checks): each take becomes a Draft record of the Library, made by this job.")+
    (ts.length?'<div class="sub2">The takes <span class="sub">· '+ts.length+', on the wall one at a time or side by side</span></div>'+ts.map(function(r,i){var on=R&&R.take===r.id,lab=MEDIA_LABEL_WORDS[mediaLabel(r)];
      return row("Take "+(i+1),'<span class="mm-chips">'+mkChips(r.qa).map(function(c){return'<span class="chip'+(c[1]?"":" warn")+'">'+esc(c[0])+'</span>'}).join("")+'</span> <span class="uses">'+esc(mediaWord(MEDIA_REVIEW,r.review)+(r.review==="approved"?" · "+lab:""))+'</span>'+
        ' <button class="ubtn sm" type="button" data-mkview="'+esc(r.id)+'" aria-pressed="'+!!on+'">On the wall</button> <button class="ubtn sm" type="button" data-mkok="'+esc(r.id)+'"'+(r.review==="approved"?" disabled":"")+'>Approve</button>',
        "This take on the use's region, playing in place (the review's preview: a Draft never plays for visitors). Its auto-checks from the job's QA: palette ΔE, the grid steady, the loop's seam, flicker, length, size. Approve: the use plays it, and its label is computed ("+lab+").")}).join("")+
      row("Compare",'<button class="ubtn sm" type="button" data-mkside="1" aria-pressed="'+!!(R&&R.side)+'">Side by side</button> <button class="ubtn sm" type="button" data-mktwin="1" aria-pressed="'+!!(R&&R.take==="")+'">The code twin</button>',"Side by side: every take on the wall in a row across the region, the code twin last. The code twin: the region's code look in place, the one every take is judged against."):"")+'</div>'}
/* each use's passive line on 3.3.5: what it plays now (the ladder's rung) and why, and Make media for this use (pipe from world-rows.js) */
on("wrUseRows.after",function(h,b,u){var lk=effectLook(u.look),part=lk&&lk.o&&lk.o.part,K=mediaMakeForTemplate(part);if(!K)return h;var p=placeEdited();
  var rec=u.media?mediaRec(u.media):null,g=mediaRung(rec,{tier:LAB.deviceTier}),line=g.rung==="file"?"Plays: "+rec.name+" · "+MEDIA_KINDS[rec.kind]+" · "+mediaWord(MEDIA_REVIEW,rec.review):
    g.rung==="twin"?"Plays its code look: "+g.why:g.rung==="still"?"Plays its still: "+g.why:"Plays nothing: "+g.why;
  return h+rowRo("Plays",line,"Which rung of the ladder plays (the approved file, its code twin on a weak phone, a failure, Calm or while a Draft, its still under Reduce Motion), and why.")+
    row("Make media",'<button class="ubtn sm" type="button" data-mkuse="'+esc(u.id)+'" data-mkkind="'+esc(K.id)+'" data-mkpart="'+esc((u.placement||{}).part?"part:"+u.placement.part:(u.placement||{}).anchor?"shape:"+u.placement.anchor:"")+'">Make media for this use</button>',"Opens Make media here, pre-filled: this template's kind ("+K.name+") and this use's region; the file it makes plays in this use's place.")+mkFlow(u.id)});
/* 3.3.4: + Make media at the list's end, the flow under it */
edPart("pl:make",function(){var p=placeEdited();if(!p)return"";return row("Make media",'<button class="ubtn sm" type="button" data-mkadd="1">+ Make media</button>',"Make a file for this place: a living panel, a repaint, depth layers, a walk cycle, a 3D model, a sound… from code, a generator, Blender or an upload, each with its quote, then reviewed on the wall.")+mkFlow("")});

/* ----- the Editor's events ----- */
ed.addEventListener("change",function(e){var t=e.target;if(!t.dataset)return;if(t.dataset.mk&&ui.mk){var k=t.dataset.mk;ui.mk[k]=t.value;if(k==="kind"){ui.mk.gen="";ui.mk.prompt=null;ui.mk.source=""}if(k==="part")ui.mk.prompt=null;renderEditor();return}
  if(t.dataset.mkfiles&&t.files&&t.files[0]){var f=t.files[0],rd=new FileReader();rd.onload=function(){var r;try{r=mkAddFiles(JSON.parse(rd.result))}catch(x){r={ok:false,why:x.message}}ui.mkAdded=r;renderAll(true)};rd.readAsText(f)}},true);
ed.addEventListener("input",function(e){var t=e.target;if(t.dataset&&t.dataset.mk==="prompt"&&ui.mk)ui.mk.prompt=t.value},true);
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-mkadd],[data-mkuse],[data-mksrc],[data-mkgo],[data-mkcopy],[data-mkdown],[data-mkview],[data-mkok],[data-mkside],[data-mktwin]");if(!t)return;e.stopPropagation();
  var d=t.dataset,p=placeEdited();
  if(d.mkadd!=null){mkOpen({home:p?p.id:"",use:""});renderEditor();return}
  if(d.mkuse){mkOpen({home:p?p.id:"",use:d.mkuse,kind:d.mkkind,part:d.mkpart||""});renderEditor();return}
  if(d.mksrc&&ui.mk){ui.mk.source=d.mksrc;renderEditor();return}
  if(d.mkgo&&ui.mk){var s=mkState();if(!s.quote||s.quote.over||!s.allowed.ok)return;var j=mkJobOf(s,ui.mk);D.authoring.jobs.push(j);ui.mkJob=j.id;emit("make.job",j);renderEditor();return}
  var j0=D.authoring.jobs.filter(function(x){return x.id===ui.mkJob})[0];
  if(d.mkcopy&&j0){try{navigator.clipboard.writeText(JSON.stringify(j0,null,2))}catch(x){}ui.mkCopied=j0.id;return}
  if(d.mkdown&&j0){mkDownload(j0);return}
  if(d.mkview){var u=j0&&mkUseOf(j0);ui.mkReview={use:u?u.id:"",take:d.mkview,side:!!(ui.mkReview&&ui.mkReview.side),job:j0?j0.id:""};mkShowOnWall(j0);renderEditor();return}
  if(d.mkside&&j0){var u2=mkUseOf(j0),R=ui.mkReview||{use:u2?u2.id:"",take:(mkTakes(j0.id)[0]||{}).id||"",job:j0.id};R.side=!R.side;ui.mkReview=R;mkShowOnWall(j0);renderEditor();return}
  if(d.mktwin&&j0){var u3=mkUseOf(j0);ui.mkReview={use:u3?u3.id:"",take:"",side:false,job:j0.id};mkShowOnWall(j0);renderEditor();return}
  if(d.mkok){mkApprove(d.mkok);renderAll(true)}},true);
/* the job card's Download (round P10.0): in the published Lab the viewer blocks a plain download, so the page asks for the viewer's
   own save (the artifact capability downloads: claude.use("downloads"), save({filename, data}): the viewer confirms it); locally,
   and wherever that is not offered, the plain download. What happened is said beside the button (a refusal too: Copy stays) */
var MK_DL=null;(window.claude&&window.claude.use?window.claude.use("downloads"):Promise.resolve(null)).then(function(x){MK_DL=x}).catch(function(){});
function mkDownload(j){var name=j.id+".json",data=JSON.stringify(j,null,2),said=function(line){ui.mkSaved={id:j.id,line:line};renderEditor()};
  if(MK_DL&&MK_DL.save){MK_DL.save({filename:name,data:data}).then(function(){said("Saved through the viewer: "+name)}).catch(function(e){said((e&&e.code==="declined"?"Not saved (declined)":"Not saved here ("+(e&&e.code||"unavailable")+")")+": Copy still works")});return}
  var a=document.createElement("a");a.href=URL.createObjectURL(new Blob([data],{type:"application/json"}));a.download=name;a.click();setTimeout(function(){URL.revokeObjectURL(a.href)},2000);said("Downloaded: "+name)}
/* the phone on the wall at the job's region (the review plays there) */
function mkShowOnWall(j){if(LAB.wall!=="lisbon")setWall("lisbon");goScreen("main",{stop:"closed"});var b=j&&j.crop&&j.crop.box;if(b){ui.camZoom=Math.max(1.2,Math.min(3,1.6*D.wall.plane.w/((b[2]-b[0])*4)));var g=camGeom();
  ui.camX=Math.max(0,Math.min(1,(g.W/2-(b[0]+b[2])/2/D.wall.plane.w*g.dw)/(g.W-g.dw)));ui.camY=Math.max(0,Math.min(1,(g.H/2-(b[1]+b[3])/2/D.wall.plane.h*g.dh)/(g.H-g.dh)))}renderPhone(false);worldKick()}
/* the crop previews: the wall's picture at each box (frame 0) */
on("renderEditor.after",function(){ed.querySelectorAll("canvas[data-mkcrop]").forEach(function(c){var b=c.dataset.mkcrop.split(",").map(Number),pl=D.wall.plane,im=LIFE.img;if(!im||!im.complete||!im.naturalWidth)return;var k=im.naturalWidth/pl.w;
  c.getContext("2d").drawImage(im,b[0]*k,b[1]*k,(b[2]-b[0])*k,(b[3]-b[1])*k,0,0,c.width,c.height)})});

/* ----- Library › 5.1 All media: the Review queue (Draft takes by job); Library › 5.7 Authoring v0 ----- */
function mkQueueFoldout(){var dr=D.media.filter(function(r){return r.review!=="approved"&&r.tier!=="none"}),jobs={};dr.forEach(function(r){var k=r.make&&r.make.job||"(no job)";(jobs[k]=jobs[k]||[]).push(r)});
  return fo("mk:queue",'Review queue <span class="sub">· '+dr.length+' Draft '+(dr.length===1?"record":"records")+', by job</span>',null,function(){
    return note("Every record waiting for its review: a job's takes together, each reviewed on the wall (its use plays it in place) and approved there. A Draft never plays for visitors: its use plays its code twin.")+
      Object.keys(jobs).map(function(k){return'<div class="ml-kind">'+esc(k==="(no job)"?"Not made by a job":k)+' · '+jobs[k].length+'</div>'+jobs[k].map(function(r){var ch=mkRecChips(r);
        return refRow(r.name,mediaWord(MEDIA_REVIEW,r.review)+(ch.length?" · "+ch.join(" · "):""),'data-gonode="5.1|ml:r:'+esc(r.id)+'"',"Its record","Opens the record (Library › 5.1): its review, its rights, its label. A take made by a job is reviewed on the wall from its use's Make media.")}).join("")}).join("")},2)}
/* a record's chips (5.1): made by, input rights unknown, no code twin */
function mkRecChips(r){var c=["Made by "+mediaWord(MEDIA_HOW,(r.make||{}).how||"upload").replace(" (AI)"," · AI")];if(r.inputRights==="unknown"&&mediaAi(r).used)c.push("Input rights unknown");if(r.moves&&MEDIA_TWIN_KINDS.indexOf(r.kind)>=0&&!r.fallback)c.push("No code twin");return c}
function mkAuthoring(){var month=mkToday().slice(0,7),keys=window.LABKEYS||{};
  return fo("mk:providers",'Providers <span class="sub">· '+MEDIA_PROVIDERS.length+', prices checked on '+MEDIA_PRICES.checked+'</span>',null,function(){
      return note("Each provider, the kinds it makes and whether this Lab holds its key (found or not: never the key itself; the keys live in .secrets/keys.env and the Architect's runner). Prices are MEDIA_PRICES' list prices on "+MEDIA_PRICES.checked+(mediaDays(MEDIA_PRICES.checked,mkToday())>30?" (over 30 days old: check them)":"")+".")+
        MEDIA_PROVIDERS.map(function(pv){var rows=MEDIA_PRICES.rows.filter(function(r){return r.provider===pv.id});return rowRo(pv.name,(pv.free?"free, this computer":(pv.key?"key found: "+(keys[pv.key]?"yes":"no"):"key: the Architect's runner"))+" · "+rows.map(function(r){return r.name+" "+(r.credits?r.credits+" credits/"+r.unit:mediaUsd(r.usd)+"/"+r.unit)}).join("; ")+(pv.trains?" · trains on inputs: never a partner's picture":""),"Its models and prices; its licence facts (a provider whose terms train on inputs is never offered for a partner's picture).")}).join("")},2)+
    fo("mk:kinds",'Each kind\'s generator and format <span class="sub">· the defaults Make media starts from</span>',null,function(){
      return MEDIA_MAKE.filter(function(k){return!k.later&&k.gen&&k.gen.length}).map(function(k){return row(k.name,psel("D.authoring.kinds."+k.id,k.gen.map(function(g){return[g,mediaPriceRow(g).name]}))+' <span class="uses">'+esc(mediaFormatWords(k.format)||"")+'</span>',"This kind's default generator (one of its own) and its format preset (a different format is another named preset: the study's rule, no per-field override).")}).join("")},2)+
    fo("mk:caps",'Caps and spend <span class="sub">· this month\'s jobs against each provider\'s cap</span>',null,function(){
      return note("Every paid job is quoted first and asked (D14); over its provider's cap, Generate is off. ElevenLabs counts credits.")+MEDIA_PROVIDERS.filter(function(pv){return!pv.free}).map(function(pv){var cap=D.authoring.caps[pv.id],sp=mkMonth(pv.id,month),pc=cap?Math.min(100,Math.round(sp/cap*100)):0;
        return row(pv.name+" · cap",pslider("D.authoring.caps."+pv.id,0,pv.credits?131000:50,pv.credits?500:1)+' <span class="ml-meter" data-mkspend="'+pv.id+'" role="meter" aria-valuemin="0" aria-valuemax="100" aria-valuenow="'+pc+'"><i style="width:'+pc+'%"></i></span> <span class="ro">'+(pv.credits?sp.toLocaleString("en-GB")+" of "+(cap||0).toLocaleString("en-GB")+" credits":mediaUsd(sp)+" of "+mediaUsd(cap||0))+' this month</span>',"Its monthly cap ("+(pv.credits?"credits":"$")+") and the spend meter: this month's job quotes.")}).join("")},2)+
    fo("mk:style",'The style guide <span class="sub">· the palette from the wall\'s art, the negatives, the motion rules</span>',null,function(){var pal=whPalette()||[];
      return row("Palette",'<span class="mm-pal" data-mkpal="'+pal.length+'">'+pal.map(function(c){return'<i title="'+c.join(", ")+'" style="background:'+c32(c,1)+'"></i>'}).join("")+'</span>',"The wall's own colours (k-means over its picture, computed, never typed): every file's palette is locked to them, the living panel's and the flow looks' shader included.")+
        row("Negatives",kArea('data-mkstyle="negatives"',D.authoring.style.negatives,2),"What every prompt must avoid ({negatives} in the templates).")+row("Motion rules",kArea('data-mkstyle="motion"',D.authoring.style.motion,2),"How things move ({motion} in the templates).")+
        refRow("Generation source",(mediaRec(D.wall.genSource)||{}).name,'data-gonode="5.1|ml:r:wall_source_commons"',"Its record","The picture generators are given (call 115 d): its rights decide which providers may take it.")},2)+
    fo("mk:templates",'Prompt templates <span class="sub">· one per kind</span>',null,function(){return Object.keys(D.authoring.templates).map(function(k){var K=mediaMakeKind(k);return row(K?K.name:k,kArea('data-mktpl="'+esc(k)+'"',D.authoring.templates[k],3),"The kind's prompt: {place}, {region}, {negatives} and {motion} filled in Make media.")}).join("")},2)+
    fo("mk:jobs",'Jobs <span class="sub">· '+D.authoring.jobs.length+' written</span>',null,function(){return D.authoring.jobs.length?D.authoring.jobs.map(function(j){return rowRo(j.id,j.kind+" · "+j.state+" · "+(j.quote?j.quote.line:"")+" · "+mkTakes(j.id).length+" takes","The job card, its state (written, returned, approved) and its takes.")}).join(""):note("No job yet: Make media's Generate writes one.")},2)}
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset)return;if(t.dataset.mkstyle)D.authoring.style[t.dataset.mkstyle]=t.value;if(t.dataset.mktpl)D.authoring.templates[t.dataset.mktpl]=t.value},true);
on("edCard.html",function(h,part){return part==="library"?h+mkQueueFoldout()+mkAuthoring():h});
/* each row's demo: the wall at the river's Living panel (what Make media makes plays there) */
rowDemos(function(key){if(/^D\.authoring\./.test(key)||key==="D.wall.genSource")return{wall:true,wait:0,act:function(){mkShowOnWall({crop:{box:[190,380,400,441.5]}})},ring:"#world"}});
