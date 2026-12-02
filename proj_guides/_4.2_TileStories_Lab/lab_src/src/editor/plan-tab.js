/* The Plano tab (LAB ONLY): the Lab -> Unity plan, read only, from _6.0.
   build.py parses proj_guides/_6.0_Unity_Implementation_Plan.md (one home, never copied): §4.2's milestones (block, what, gate, kit, Lab
   round before, status) and §5's Lab finish rounds (round, for block, items) into UNITY_PLAN; a table it cannot parse fails the build.
   One row per block, as lotes (R, P, M0 ... M15, T1) with a plain PT-PT name, its Lab rounds beside it, a status chip (feito, a decorrer,
   pronto, planeado: from §4's status column only, the Architect keeps it current; unknown = planeado), its contents folded under it (the
   accordion is the table). The tab's own words are PT-PT; the contents stay as _6.0 writes them. No control writes. Never in the app. */
var UNITY_PLAN=__UNITYPLAN__;
/* each block's plain name (the tab's own words); a block not named here keeps _6.0's */
var PLANO_NAMES={R:"Ética e acordos",P:"Conteúdos e produção",M0:"Base",M0b:"Reestruturação",M0c:"Módulos",M1:"Esqueleto funcional","M2.0":"Sistema de design",
  T1:"Correção dos testes",M2:"Serviços e estrutura da app",M3:"Parede AR",M4:"Viagem no tempo",M5:"O guia com voz",M6:"Momentos e histórias",M7:"Jogos",
  M8:"Jogo partilhado",M9:"A cidade de hoje",M10:"Percursos e procura",M11:"O álbum e o fim",M12:"Os novos blocos do cartão",M13:"Opiniões e o estudo",
  M14:"Autoria e kits de parede",M15:"Lançamento"};
var PLANO_STATES={done:["nat","feito"],running:["bld","a decorrer"],ready:["ext","pronto"],planned:["","planeado"]};
// A status cell as one of the four (done, running, ready, planned); anything else is planned
function planoState(s){s=String(s||"").toLowerCase();if(/^(✓\s*)?done/.test(s)||/^✓/.test(s))return"done";if(/^running/.test(s))return"running";if(/^(ready|next)/.test(s))return"ready";return"planned"}
// The Lab rounds that come before a block (§5's Before column)
function planoRounds(id){return UNITY_PLAN.rounds.filter(function(r){return r.before===id})}
function planoHtml(){var md=function(t){return esc(String(t||"")).replace(/\*\*([^*]+)\*\*/g,"<b>$1</b>").replace(/`([^`]+)`/g,"<code>$1</code>")};
  return'<div class="edbody plano">'+note(labOnlyTag()+" O plano do Lab para o Unity, lido de <code>_6.0_Unity_Implementation_Plan.md</code> (§4.2 e §5) quando o Lab é construído: um bloco por linha, o seu estado e as rondas do Lab antes dele. Só leitura; o estado vem da coluna Status do §4.2.")+
    UNITY_PLAN.blocks.map(function(b){var st=PLANO_STATES[planoState(b.status)],rs=planoRounds(b.id),nm=PLANO_NAMES[b.id]||b.name;
      return fo("pl:"+b.id,'<b>'+esc(b.id)+'</b> · '+esc(nm)+' <span class="sub">· '+(rs.length?esc(rs.map(function(r){return r.round}).join(", ")):"sem ronda do Lab")+'</span> '+badge(st[0],st[1],'data-plstate="'+planoState(b.status)+'"'),null,function(){
        return rowRo("Estado",b.status||"planeado","A coluna Status do §4.2, como o Architect a escreve.")+
          row("O quê",'<span class="ro">'+md(b.what)+'</span>',"")+row("Prova · quinta no dispositivo",'<span class="ro">'+md(b.gate)+'</span>',"")+
          row("Kit",'<span class="ro">'+md(b.kit)+'</span>',"")+rowRo("Ronda do Lab antes",b.lab||"—","")+
          rs.map(function(r){return row("Ronda "+r.round,'<span class="ro">'+md(r.items)+'</span>',"")}).join("")},2)}).join("")+'</div>'}
/* its tab button, after the eight (never one of ED_TABS: it holds no node of the index) */
(function(){var tabs=document.querySelector(".utabs");if(!tabs)return;var b=document.createElement("button");b.className="ptab";b.type="button";b.setAttribute("role","tab");b.dataset.ptab="plano";b.textContent="Plano";
  b.addEventListener("click",function(){ui.tab="plano";renderEditor()});tabs.appendChild(b)})();
on("renderEditor.after",function(){var b=document.querySelector(".ptab");if(b)b.setAttribute("aria-selected",String(ui.tab==="plano"))});
