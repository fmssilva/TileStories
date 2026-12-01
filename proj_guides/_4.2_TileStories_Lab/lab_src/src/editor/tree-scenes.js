/* The Editor tree's console scene: ed_planned, a node the Lab draws no part of, one dimmed line with its milestone (round L1).
   Pressed by hand from the console and by test10y [todo]. Lab only. */
AGSCENES.push({id:"ed_planned",where:"editor",label:"The Editor's index · a planned node: Library › 5.4 Wall Kits, one dimmed line, PLANNED · M14, its TODO lines with their milestones",
  q:T("nothing: opens Library › 5.4 Wall Kits","nada: abre Biblioteca › 5.4 Kits da parede"),
  expect:T("5.4 Wall Kits is one dimmed line marked PLANNED · M14; open, it lists the rows still to design, each with M14.","5.4 Kits da parede é uma linha esbatida marcada PLANNED · M14; aberta, lista as linhas por desenhar, cada uma com M14."),
  setup:function(){goScreen("main",{stop:"closed"})},
  act:function(){ui.tab="library";ui.level=1;ui.q="";ui.op={"n:5.4":true};renderAll(false);
    return gsWait(400).then(function(){var d=ed.querySelector('[data-node="5.4"]'),s=d&&d.querySelector(":scope > summary"),
        t=d?[].map.call(d.querySelectorAll(".todo"),function(x){return x.querySelector(".todo__t").textContent+" · "+x.querySelector(".todo__r").textContent}):[];
      if(d)d.scrollIntoView({block:"center"});
      var ok=!!d&&d.classList.contains("locked")&&/PLANNED · M14/.test(s.textContent)&&t.length>0&&t.every(function(x){return / · M14$/.test(x)});
      return[ok,ok?"5.4 is dimmed, PLANNED · M14, with "+t.length+" TODO lines":"5.4 is not drawn as a planned node",{todo:t}]})}});
