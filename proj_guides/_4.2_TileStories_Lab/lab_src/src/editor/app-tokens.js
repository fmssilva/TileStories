/* App › 1.2.1 Tokens › Token table: every theme token by family, its value in the four looks (DEV, read only).
   Unity: ThemeAsset -> Theme.default.uss, one token of the same name each.
   The author changes the look through 1.2.1 knobs and 1.2.4 options, never a token. */
// [key, name, test(name, kind)]: first match wins, the last is the catch-all
var TOK_FAMILIES=[["colours","Colour roles",function(n,k){return k==="colours"&&!/glass/.test(n)}],
  ["tints","Tints · Gradient",function(n,k){return k==="tints"||k==="gradients"}],
  ["type","Type sizes",function(n){return /^--ts-size-|tracking|leading/.test(n)}],
  ["space","Space",function(n){return /^--ts-space-|gutter|gap/.test(n)}],
  ["radius","Radius",function(n){return /radius/.test(n)}],
  ["lines","Lines and outlines",function(n){return /line-width|outline|edge|stroke|focus/.test(n)}],
  ["shadows","Shadows and elevation",function(n,k){return k==="shadows"||/shadow|elevation/.test(n)}],
  ["glass","Glass",function(n){return /glass/.test(n)}],
  ["motion","Motion",function(n,k){return k==="durations"||k==="easings"||/stagger|spring/.test(n)}],
  ["alphas","Alphas",function(n,k){return k==="numbers"&&/alpha|opacity|scrim-alpha/.test(n)}],
  ["layers","Layers",function(n){return /layer|z-/.test(n)}],
  ["sizes","Sizes",function(){return true}]];
var TOK_LOOKS=[["premium","light","Premium light"],["premium","dark","Premium dark"],["playful","light","Playful light"],["playful","dark","Playful dark"]];
// Every token name of the table (shared, card, modes, styles, knob options) with its kind, unique, in the table's order
function appTokenKinds(){var out={},lay=function(set){THEME_KINDS.forEach(function(k){(set&&set[k]||[]).forEach(function(t){if(!out[t.name])out[t.name]=k})})},mode=function(o){(o.modes||[]).forEach(function(m){lay(m.tokens)})};
  lay(D.theme.shared);lay(D.theme.card);mode(D.theme);
  D.theme.styles.concat(D.theme.knobs).forEach(function(o){lay(o.shared);mode(o)});return out}
// One look's cell: a colour as swatch + value (+ contrast on the card's ground), else the value
function appTokenCell(name,kind,v,ground,fam){if(v===undefined)return"-";var s=kind==="colours"?appAddVal(v):esc(String(v)),a=themeRgba(v),g=themeRgba(ground||"");
  return s+(fam==="colours"&&a&&g?" "+themeContrast(a,g).toFixed(1)+":1":"")}
// The Tokens body: one foldout per family, one read-only row per token (additions first, then by name)
function appTokens(){var kinds=appTokenKinds(),names=Object.keys(kinds),add={},res=TOK_LOOKS.map(function(l){return themeResolve(l[1],Object.assign({},themePicks(),{style:themeStyleOf(l[0])}))}),fams={};
  themeAdditions().forEach(function(x){add[x.name]=1});
  TOK_FAMILIES.forEach(function(f){fams[f[0]]=[]});
  names.forEach(function(n){for(var i=0;i<TOK_FAMILIES.length;i++)if(TOK_FAMILIES[i][2](n,kinds[n])){fams[TOK_FAMILIES[i][0]].push(n);return}});
  return note("Developer rows, read only: the token tests pin every value. Addition = a value Unity's ThemeAsset lacks yet.")+TOK_FAMILIES.filter(function(f){return fams[f[0]].length}).map(function(f){
    var L=fams[f[0]].sort(function(a,b){return(add[b]?1:0)-(add[a]?1:0)||(a<b?-1:a>b?1:0)}),k=L.filter(function(n){return add[n]}).length;
    return fo("ap:tok:"+f[0],f[1]+' <span class="sub">· '+L.length+' tokens'+(k?', '+k+' additions':'')+'</span>',null,function(){
      return L.map(function(n){var r=APP_TOKEN_ROWS[n],vs=res.map(function(m){return m[n]}),same=vs.every(function(v){return v===vs[0]}),
        cells=same?appTokenCell(n,kinds[n],vs[0],res[0]["--ts-sheet-open"],f[0])+" <small>all looks</small>":
          TOK_LOOKS.map(function(l,i){return"<small>"+l[2]+"</small> "+appTokenCell(n,kinds[n],vs[i],res[i]["--ts-sheet-open"],f[0])}).join(" &middot; ");
        return row(r?r[0]:n.replace("--ts-",""),'<span class="ro" data-tok="'+n+'"><code>'+n+'</code> '+cells+'</span>'+(add[n]?" "+badge("new","Addition"):""),r?r[1]:"Its value per look; Unity: the ThemeAsset token of the same name.")}).join("")},2)}).join("")}
