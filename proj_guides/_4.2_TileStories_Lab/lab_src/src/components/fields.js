/* Fields (V7b; COMPONENT_MAP §2.1): the text field and the search box, one family. The field is a box (its ground, its form: plain, a
   filled ground, or outlined, a hairline ring) holding an input, a leading icon (the search's glass) and a clear ✕ once it has words;
   its states: empty (the placeholder, quieter), focus (the ring), filled, error (the error edge, a ! and its message under it), disabled
   (lower ink, no edge), loading (a spinner in place of the clear ✕). A host that lays out its own box (the guide's ask bar, Find's search
   row) takes only its input part (part "input"); the message under any control is the field's part "msg" (the controls' error).
   Unity: Components/FieldView (new): a TextField restyled (ts-field, ts-field__input, ts-field--<state>), the message a Label under it. */
var KIT_FIELD={name:T("Your name","O seu nome"),search:T("Search the wall","Procurar na parede"),paco:T("Paço","Paço"),ana:T("Ana","Ana"),
  short:T("Write at least two letters","Escreva pelo menos duas letras"),label:T("Name on the postcard","Nome no postal")};
componentDef("field",{name:"Text field and search box",family:"fields",cls:"ts-field",unity:"FieldView (new): a TextField restyled; the search box its search kind (the leading glass, the clear ✕); the message a Label under it",
  options:[{key:"form",label:"Form",values:["plain","outlined"],labels:["Plain (a filled ground)","Outlined (a hairline ring)"],def:{glass:"plain",balloons:"outlined"},varies:"design",
    help:"The box of every field and search box. Plain: the second surface, no ring until it has the focus. Outlined: a hairline ring on the card's ground (3:1 on it: a field's shape is its only cue). A style may pick its own (Balloons: Outlined)."},
    compMaterialOption(["glass","solid","balloon"],{glass:"glass",balloons:"solid"},"What a search box wears in the app chrome (the AR screen's top row places it over the camera): Glass, the light glass of every piece over the camera; Solid, the action ground.")],
  variants:{kinds:[["text","Text field","tonal"],["search","Search box","tonal"]],states:["empty","focus","filled","error","disabled","loading"],contexts:["content","chrome"],
    na:function(v){return v.context==="chrome"&&v.kind==="text"?"Only the search box sits over the camera":""}},
  sample:function(v){var s=v.kind==="search",st=v.state;return{kind:v.kind,state:st==="empty"?"":st,label:s?"":L(KIT_FIELD.label),placeholder:L(s?KIT_FIELD.search:KIT_FIELD.name),value:st==="filled"||st==="error"||st==="loading"?L(s?KIT_FIELD.paco:KIT_FIELD.ana).slice(0,st==="error"?1:9):"",
    error:st==="error"?L(KIT_FIELD.short):"",context:v.context}},
  props:[["kind","text (a text field) / search (the search box: the leading glass, the clear ✕)"],["state","focus / filled / error / disabled / loading (empty: none)"],["value","its words"],["placeholder","the words when empty"],["label","its name above it (a text field)"],["error","its message under it"],
    ["context","content / chrome (over the camera: it wears the Material)"],["part","input: the input alone, in a host's own box; msg: a message under a control"],["text","the input's type role: body (the default) / chip / caption"],["attrs","the host's hooks on the input"]],
  // p: {kind, state, value, placeholder, label, error, context, attrs (the input's), hook (the box's), id, text} | {part:"input", ...} | {part:"msg", text}
  html:function(p){if(p.part==="msg")return'<small class="ts-field__msg" role="alert">'+uiIcon("alert")+'<span>'+esc(p.text)+'</span></small>';
    var input='<input data-visitor class="ts-field__input'+(p.text&&p.text!=="body"?" ts-field__input--"+p.text:"")+(p.inputHook?" "+p.inputHook:"")+'" type="'+(p.kind==="search"?"search":"text")+'"'+(p.value?' value="'+esc(p.value)+'"':"")+(p.placeholder?' placeholder="'+esc(p.placeholder)+'"':"")+
      (p.state==="disabled"?" disabled":"")+(p.error?' aria-invalid="true"':"")+(p.attrs||"")+'>';
    if(p.part==="input")return input;
    var st=p.state||"",s=p.kind==="search";
    return(p.label?'<label class="ts-field__label">'+esc(p.label)+'</label>':"")+'<div class="'+compCls("field",[s?"search":"text",st,p.error?"error":"",p.context==="chrome"?"chrome":""],Object.assign({},p,{kind:"tonal"}))+'"'+(st==="loading"?' aria-busy="true"':"")+'>'+
      (s?uiIcon("search"):"")+input+(st==="loading"?'<span class="ts-state__spin ts-state__spin--s" aria-hidden="true"></span>':p.value&&st!=="disabled"?'<span class="ts-field__clear" aria-hidden="true">'+uiIcon("close")+'</span>':"")+'</div>'+
      (p.error?compHtml("field",{part:"msg",text:p.error}):"")},
  kit:function(){return""}});
