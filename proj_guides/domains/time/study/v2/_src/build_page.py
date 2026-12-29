"""Writes ../index.html (the Time study v2 page, PT-PT) around the prints of build_v2.py and the T9 diagram (chart.svg)."""
import os

HERE = os.path.dirname(os.path.abspath(__file__))
V2 = os.path.dirname(HERE)
svg = open(os.path.join(HERE, "chart.svg"), encoding="utf8").read()


def fig(src, cap, rec=False, w=200):
    r = '<span class="rec">RECOMENDADO</span>' if rec else ''
    return f'<figure style="width:{w}px"><a href="img/{src}.jpg"><img src="img/{src}.jpg" style="width:{w}px"></a><figcaption>{r}{cap}</figcaption></figure>'


def strip(*figs):
    return '<div class="strip">' + ''.join(figs) + '</div>'


def dec(code, q, rec, why):
    return f'<div class="dec"><b class="red">{code} · {q}</b> → <b class="grn">Recomendado: {rec}</b> <span class="why">({why})</span></div>'


H = f'''<!DOCTYPE html><html lang="pt"><head><meta charset="utf-8"><title>Tempo · estudo do domínio v2</title>
<meta name="viewport" content="width=device-width,initial-scale=1">
<style>
body{{font:15px/1.45 system-ui,Segoe UI,sans-serif;margin:0;background:#f4f1ea;color:#1d1a15}}
main{{max-width:1240px;margin:0 auto;padding:24px}}
h1{{font-size:27px;margin:16px 0 4px}}h2{{margin:36px 0 10px;border-bottom:2px solid #d9cfbd;padding-bottom:4px;font-size:21px}}h3{{margin:18px 0 6px;font-size:16px}}
.lead{{color:#5a5246}}
.strip{{display:flex;gap:12px;flex-wrap:wrap;align-items:flex-start;margin:8px 0}}
figure{{margin:0}}figure img{{border-radius:10px;display:block;box-shadow:0 2px 8px rgba(0,0,0,.15)}}
figcaption{{font-size:12.5px;color:#3e382f;margin-top:4px;line-height:1.3}}
.rec{{display:inline-block;background:#1f6f43;color:#fff;font:700 11px/1 system-ui;padding:3px 6px;border-radius:5px;margin-right:4px;vertical-align:1px}}
.new{{display:inline-block;background:#b5651d;color:#fff;font:700 11px/1 system-ui;padding:2px 6px;border-radius:5px;vertical-align:1px}}
ul{{margin:6px 0 6px 20px;padding:0}}li{{margin:3px 0}}
.tree{{font:13px/1.5 Consolas,monospace;white-space:pre;background:#fff;border-radius:10px;padding:12px 14px;overflow:auto}}
.tree .n{{color:#1f6f43;font-weight:700}}.tree .c{{color:#b5651d;font-weight:700}}.tree .x{{color:#a11;text-decoration:line-through}}
.why{{color:#6b6255;font-size:13px}}
.red{{color:#b3261e}}.grn{{color:#1f6f43}}
.box{{border:3px solid #b3261e;border-radius:10px;padding:10px 16px;background:#fff;margin:14px 0}}
.box ol{{margin:6px 0 4px 22px;padding:0}}.box li{{margin:5px 0}}.box a{{color:#b3261e;font-weight:700;text-decoration:none}}
.dec{{background:#fff;border-left:4px solid #b3261e;padding:8px 12px;margin:10px 0;border-radius:6px}}
table{{border-collapse:collapse;background:#fff;font-size:14px}}td,th{{border:1px solid #e2d9c9;padding:5px 8px;text-align:left;vertical-align:top}}th{{background:#efe8db}}
code{{background:#ece5d8;padding:0 4px;border-radius:4px;font-size:13px}}
</style></head><body><main>
<h1>Tempo · o que se implementa na prática (estudo v2, 29 Dez)</h1>
<p class="lead">O ano na parede, a linha do tempo em baixo, o painel do Tempo e o que muda nos marcadores, na Pesquisa e no cartão. ~10 min. Prints: telemóvel 390×844, Premium claro; os 4 looks e o tablet só na versão recomendada. Inglês dentro dos prints (a app); lugares reais do painel (zona Castelo e Sé, fotos reais dos azulejos). As tuas ideias (linha mínima em baixo com chevron, «sempre um ano», a entrada da Legenda) estão <b>testadas</b> ao lado de alternativas, não tomadas como decididas.</p>

<h2 style="margin-top:20px">Como funciona o domínio</h2>
<ul>
<li><b>O visitante vê sempre um ano.</b> Em baixo, por cima da barra, uma linha curta com o ano («1756 Pombaline ⌃»). Abre em c. 1700, o ano da pintura.</li>
<li><b>Arrastar a linha muda o ano</b>; os marcadores mostram como cada lugar estava nesse ano (de pé, perdido, ainda não construído…). Tocar no ano ou no ⌃ abre o <b>painel do Tempo</b>: régua com épocas e paragens, o que mudou, a entrada da Legenda.</li>
<li><b>Há um só valor: o ano.</b> A época (Barroco, Pombalino…) é só o nome do troço onde o ano está. Uma lista (Pesquisa, galeria) pode mostrar «só esta época», e essa época é sempre a do ano.</li>
<li><b>O Tempo decide QUANDO</b> cada estado se aplica (regras a partir dos eventos de cada lugar). <b>Como</b> cada estado se desenha (contorno, etiqueta, cor) e o painel Legenda são do domínio <b>Marcadores</b>; as etiquetas de lugares fora do ecrã também.</li>
<li><b>Tu (programador):</b> no Editor só mexes nas paragens e nas épocas de cada parede (já existem, 3.1.4) e nas datas de cada lugar (3.3.1). O aspeto da linha escolhe-se uma vez na página de demo da tab App.</li>
<li><b>Peças depois da construção:</b> kit novo <code>TsTimeBar</code> (forma linha + forma régua); o painel = <code>TsSheet</code> forma doca; regras <code>PlaceTimeRule</code> (7 estados) e <code>EraRule</code> (a época de um ano, para todas as listas). Saem <code>TimeControlView</code>, <code>TimeMarkersSettings</code> e a barra de períodos própria da Média.</li>
<li><b>Dados:</b> a tua camada de tempo (<code>time_layer.json</code>: 213 lugares, 36 eventos, 14 épocas) entra pelo conversor depois das correções do §3.1; o Panorama ganha <code>time.json</code> e <code>eras.json</code>.</li>
</ul>

<div class="box"><b class="red" style="font-size:17px">DECISÕES PARA TI (vermelho = a pergunta · verde = a recomendação; cada uma abre o seu bloco com os prints)</b>
<ol>
<li><a href="#T1">T1 · Um ano, um período ou os dois?</a> → <b class="grn">A · sempre um ano; a época é a do ano</b></li>
<li><a href="#T2">T2 · Como é o Tempo fechado, sempre visível?</a> → <b class="grn">A · linha ao centro que esvai nas pontas, ano + ⌃</b></li>
<li><a href="#T3">T3 · Como abre o painel do Tempo?</a> → <b class="grn">A · folha-doca sobre a parede (a parede continua a ver-se)</b></li>
<li><a href="#T4">T4 · Escala da régua</a> → <b class="grn">A · por paragens (8 passos iguais)</b></li>
<li><a href="#T5">T5 · Lugar ainda não construído no ano</a> → <b class="grn">A · fantasma com o ano em que nasce</b></li>
<li><a href="#T6">T6 · Lugar já perdido no ano</a> → <b class="grn">A · oco com «−1755»</b></li>
<li><a href="#T7">T7 · Lugar sem data conhecida</a> → <b class="grn">A · esbatido, sem etiqueta</b></li>
<li><a href="#T8">T8 · Onde se entra na Legenda</a> → <b class="grn">A · no painel do Tempo («neste ano» + Legend ›)</b></li>
<li><a href="#T9">T9 · As regras de QUANDO (danificado, em obra, sem data)</a> → <b class="grn">danificado 25 anos · obra no máx. 50 · sem data = sem facto</b></li>
<li><a href="#T10">T10 · Listas que seguem o tempo</a> → <b class="grn">chip «This era» desligado por omissão; ligado segue o ano</b></li>
<li><a href="#T11">T11 · Peça do kit</a> → <b class="grn">TsTimeBar (linha + régua), a mesma na parede e na galeria</b></li>
</ol></div>

<h2 id="T1">T1 · Um ano, um período ou os dois (o antigo «D1» explicado)</h2>
<ul>
<li><b>O problema:</b> a parede só pode mostrar um estado por lugar. A Conceição Velha está de pé em 1640 e perdida em 1755: num <i>período</i> 1640–1755 não há resposta. Num <i>ano</i> há.</li>
<li><b>A · sempre um ano</b> (a tua ideia): um valor, uma cor (dourado). A época é o nome do troço. Escolher uma época = saltar para a paragem principal dessa época.</li>
<li><b>B · só períodos:</b> duas pegas; a parede não sabe que estado mostrar (nota vermelha no print).</li>
<li><b>C · ano + período (o que o estudo v1 propunha):</b> dourado para a parede, azul para as listas, e uma regra para o azul se apagar quando o ano sai dele. Duas coisas para aprender.</li>
</ul>
<h3>A mesma visita em 4 passos, com A (recomendado)</h3>
{strip(fig("sb1", "A1 · abre em c. 1700: a linha diz o ano", True, 230), fig("sb2", "A2 · arrasta a linha para 1756: a Conceição Velha fica oca «−1755», a Sé e o Castelo danificados", True, 230), fig("sb3", "A3 · na Pesquisa, «This era · Pombaline» mostra o que existiu em 1755–1807 (é a época do ano, não outra)", True, 230), fig("sb4", "A4 · ⌂ C.1700 no painel: tudo volta ao painel pintado", True, 230))}
<h3>Com C (porque não)</h3>
{strip(fig("sbC1", "C1 · escolhe «Baroque» (azul): a parede vai para c. 1700 (dourado) · duas marcas na régua", False, 230), fig("sbC2", "C2 · arrasta para 1900: o azul tem de se apagar sozinho («Baroque cleared») · regra extra", False, 230))}
<h3>As três opções no painel</h3>
{strip(fig("t1_A_year", "Opção A · sempre um ano", True), fig("t1_B_period", "Opção B · só um período: qual estado mostra a Conceição Velha?"), fig("t1_C_both", "Opção C · ano (dourado) + período (azul), mais a tecla «All time»"))}
{dec("T1", "Um ano, um período ou os dois?", "A · sempre um ano; as listas só podem seguir a época desse ano", "um valor, uma cor; a parede tem sempre resposta; nada para reconciliar")}

<h2 id="T2">T2 · O Tempo fechado, sempre visível · Versão recomendada</h2>
<ul>
<li><b>Linha de vidro com 300 pt</b> (tablet 440), 58 pt de alto, centrada, a <b>34 pt da barra</b> (livre do botão Guide, que sobe 26 pt). Esvai nos 22 % de cada ponta.</li>
<li>No centro, o ponto dourado = o ano; por cima <b>«1756 Pombaline ⌃»</b> (ano Fraunces 20 pt, chevron 26 pt num alvo de 44 pt). As paragens vizinhas aparecem a 62 pt umas das outras, a esbater.</li>
<li><b>Arrastar na linha muda o ano</b> sem abrir nada (a fita corre por baixo do ponto). Tocar no ano, no ⌃ ou puxar para cima abre o painel.</li>
<li>O Azu sobe 64 pt (já decidido, TI-01: o controlo empurra o Azu).</li>
</ul>
{strip(fig("t2_A_pl", "Opção A · Premium claro", True), fig("t2_A_pd", "Premium escuro", True), fig("t2_A_ql", "Playful claro", True), fig("t2_A_qd", "Playful escuro", True), fig("t2_A_home", "Em casa: «c. 1700 Baroque»", True))}
{strip(fig("t2_A_tab", "Opção A · tablet 1180×820", True, 520))}
<h3>Opções também analisadas</h3>
{strip(fig("t2_A_pl", "Opção A · linha ao centro", True), fig("t2_B_pl", "Opção B · pílula à esquerda: fica no canto do Azu e lê-se como um botão, não como tempo"), fig("t2_C_pl", "Opção C · na barra: o ponto do ano cai atrás do Guide e a linha fina mal se lê sobre a câmara"), fig("t2_D_pl", "Opção D · chip debaixo da pesquisa: longe do polegar e lê-se como mais um filtro da pesquisa"))}
{dec("T2", "Como é o Tempo fechado?", "A · linha ao centro, esvai nas pontas, ano + ⌃", "lê-se logo como «tempo que se mexe», arrasta-se com o polegar, não tapa nada")}

<h2 id="T3">T3 · O painel do Tempo (aberto) · Versão recomendada</h2>
<ul>
<li><b>Folha-doca</b> (<code>TsSheet</code> forma doca) acima da barra; a parede continua a ver-se e a mudar enquanto se arrasta.</li>
<li>Cabeça: <b>TIME</b> · <b>⌂ C.1700</b> (volta ao painel pintado) · ✕. Depois o ano grande + «época · frase da paragem».</li>
<li><b>Régua:</b> faixas das épocas por cima (a do ano a azul claro; tocar numa = salta para a sua paragem principal), linha com as 8 paragens, polegar dourado 28 pt.</li>
<li><b>A arrastar:</b> polegar 36 pt + bolha com o ano; íman a ±8 pt de cada paragem com um toque háptico; entre paragens o ano anda de 1 em 1. Os marcadores mudam a cada ano (fade 150 ms; Reduzir movimento: sem fade).</li>
<li><b>«Neste ano»:</b> até 3 estados com contagem (13 lost · 11 damaged · 43 not yet) e <b>Legend ›</b> (T8). Puxar para cima: <b>«What changed in 1755»</b>, uma linha por lugar; tocar abre o lugar.</li>
</ul>
{strip(fig("t3_half_pl", "Aberto · 1756", True), fig("t3_drag_pl", "A arrastar · 1743", True), fig("t3_era_pl", "Tocar em «Baroque» → c. 1700", True), fig("t3_full_pl", "Puxado para cima: o que mudou", True))}
{strip(fig("t3_half_pd", "Premium escuro", True), fig("t3_half_ql", "Playful claro", True), fig("t3_half_qd", "Playful escuro", True), fig("t3_half_tab", "Tablet: doca de 680 pt ao centro", True, 520))}
<h3>Movimento ao abrir (o abrir do <code>TsSheet</code>, já no kit; toque, som e háptico do <code>TsPressable</code>)</h3>
{strip(fig("mo_1", "1 · toque na linha", True, 170), fig("mo_2", "2 · a doca sobe", True, 170), fig("mo_3", "3 · aberta", True, 170))}
<h3>Opções também analisadas</h3>
{strip(fig("t3_half_pl", "Opção A · folha-doca", True), fig("t3_B_page", "Opção B · página inteira: deixas de ver a parede mudar, que é o efeito todo"), fig("t3_C_grow", "Opção C · a linha cresce no sítio: sem lugar para «o que mudou» nem para a Legenda"))}
{dec("T3", "Como abre o painel?", "A · folha-doca sobre a parede", "vê-se a parede a mudar enquanto se arrasta; cabe tudo em meia altura")}

<h2 id="T4">T4 · Escala da régua</h2>
<ul><li>As 8 paragens são as do teu estudo (1147 · 1500 · c.1700 · 1755 · 1758 · 1910 · 1974 · Today): «paragens primeiro, régua livre depois» (README §5.1).</li></ul>
{strip(fig("t4_stops", "Opção A · por paragens: 1755 e 1758 têm espaço; o Medieval fica curto", True), fig("t4_eras", "Opção B · por épocas: épocas iguais, mas 1755→1758 quase colados"), fig("t4_linear", "Opção C · linear: 1700–2026 espremido em 1/3 da régua"))}
{dec("T4", "Escala da régua", "A · por paragens", "dá espaço onde há história (1755) e é a mesma escala na linha fechada")}

<h2 id="T5">T5–T7 · Lugares que ainda não existem, já não existem ou não têm data</h2>
<ul>
<li>O aspeto (pontilhado, oco, etiqueta do ano, esbatido) é o que o domínio <b>Marcadores</b> já desenhou (folha M3, abaixo). Aqui escolhe-se <b>qual</b> se usa em cada caso. Danificado e em obra ainda não têm desenho dos Marcadores: nos prints vão com o ponto de estado laranja e a etiqueta «building» como lugar-guardado (pedido aos Marcadores).</li>
<li>Recortes da zona Castelo e Sé; o ano está na linha em baixo.</li>
</ul>
{strip(fig("ref_marcadores_m3_estados", "Referência · folha M3 dos Marcadores (estados, 4 looks)", False, 520))}
<h3>T5 · Ainda não construído (1300: Conceição Velha 1500, Limoeiro 1367)</h3>
{strip(fig("t5_ghost", "Opção A · fantasma + ano", True, 230), fig("t5_hide", "Opção B · escondido: o edifício está pintado e o marcador some; parece avaria", False, 230))}
{dec("T5", "Lugar ainda não construído", "A · fantasma com o ano", "a pintura mostra o edifício; o fantasma diz «isto vem em 1500»")}
<h3 id="T6">T6 · Já perdido (1756: Conceição Velha)</h3>
{strip(fig("t6_hollow", "Opção A · oco + «−1755»", True, 230), fig("t6_hide", "Opção B · escondido: perde-se o «aqui esteve…»", False, 230), fig("t6_fade", "Opção C · esbatido: igual a «sem data», não se distingue", False, 230))}
{dec("T6", "Lugar já perdido", "A · oco com «−ano»", "o gancho mais forte («aqui esteve»), diferente de tudo o resto")}
<h3 id="T7">T7 · Sem data conhecida (hoje: 103 lugares sem facto depois de 1755; antes de 1700: 131 sem início)</h3>
{strip(fig("t7_mute", "Opção A · esbatido (o «fora do filtro» dos Marcadores)", True, 230), fig("t7_hide", "Opção B · escondido: a parede de hoje fica com metade", False, 230), fig("t7_normal", "Opção C · normal: afirma «de pé» sem saber", False, 230))}
{dec("T7", "Lugar sem data", "A · esbatido, sem etiqueta; o cartão diz «date not known»", "honesto e sem desenho novo")}

<h2 id="T8">T8 · A entrada da Legenda</h2>
<ul>
<li>O painel Legenda (cores das categorias, tamanhos, estados no tempo) é dos <b>Marcadores</b>; o último print é só pré-visualização.</li>
<li>O Tempo dá-lhe a entrada mais natural: a linha «neste ano» já mostra os símbolos que estão na parede, com contagem. A Pesquisa decide se também a põe nos filtros (opção C).</li>
</ul>
{strip(fig("t8_A_panel", "Opção A · no painel do Tempo", True), fig("t8_B_info", "Opção B · (i) na linha fechada: mais um botão na linha mínima"), fig("t8_C_filters", "Opção C · só nos filtros: longe de quem está a olhar para o tempo"), fig("t8_legend", "O painel Legenda (pré-visualização · Marcadores)"))}
{dec("T8", "Onde se entra na Legenda", "A · no painel do Tempo", "os símbolos aparecem onde o visitante os vê mudar")}

<h2 id="T9">T9 · As regras de QUANDO (o estado de um lugar num ano)</h2>
<ul>
<li>O estado <b>calcula-se</b> dos eventos do lugar; nunca se guarda por ano. Os 27 tipos de evento da tua camada reduzem-se a 6 classes: começa (<code>built_start</code>) · existe (<code>built, built_end, opened, founded, rebuilt, restored, attested</code>) · danifica (<code>damaged</code>) · ruína (<code>ruin</code>) · acaba (<code>destroyed, demolished, replaced, closed, gone</code>) · planeado (<code>planned</code>, depois). Os outros (<code>function_change, listed, event, renamed…</code>) são só texto e nunca mudam o estado.</li>
<li><b>7 estados:</b> ainda não (T5) · em obra · de pé · danificado · ruína · perdido (T6) · sem data (T7).</li>
<li><b>Danificado</b> dura até ao próximo «existe» ou 25 anos. <b>Em obra</b> sem fim fecha ao fim de 50 anos, salvo a lista de obras longas (Santa Engrácia). <b>Sem data:</b> antes do 1.º facto, se o 1.º facto é o painel; e 25 anos depois do último facto, se não há nenhum depois.</li>
</ul>
<figure>{svg}<figcaption>Diagrama (não é ecrã da app) · 6 lugares na escala por paragens · verde = de pé, amarelo = em obra, laranja = danificado, tracejado = perdido, pontilhado = ainda não, cinza = sem data. A Ópera do Tejo abre a 31 Mar 1755 e está perdida 7 meses depois.</figcaption></figure>
{dec("T9", "Regras de QUANDO", "6 classes de evento; danificado 25 anos; obra no máx. 50; sem data como acima", "os números do teu estudo saem iguais, sem os erros do §3.1 (Nos dados)")}

<h2 id="T10">T10 · Outros ecrãs que leem o ano</h2>
<ul>
<li><b>Pesquisa e galeria:</b> chip «This era · &lt;época do ano&gt;», <b>desligado por omissão</b>; ligado, a lista segue o ano (se o ano muda de época, a lista muda com ele). Ordem «Oldest» por data. O ano da parede vai a dourado nos registos.</li>
<li><b>Cartão:</b> o chip «In 1755 ×» e o eixo «Its life» ficam como estão; «Its life · 13 moments ›» abre a página de eventos (<code>TsTimeline</code>); tocar num ano muda o ano da parede.</li>
</ul>
{strip(fig("sb3", "Pesquisa · «This era» (o painel é do estudo Pesquisa)", True), fig("o_gallery", "Galeria da Torre · parede em 1865 → Liberal", True), fig("o_card_about", "Cartão · About › Its life", True), fig("o_card_life", "Cartão · página Its life", True))}
{dec("T10", "Listas que seguem o tempo", "chip «This era» desligado por omissão; ligado = a época do ano", "uma só regra para a galeria e a Pesquisa; nunca duas épocas ao mesmo tempo")}

<h2 id="T11">T11 · A peça do kit: TsTimeBar <span class="new">kit novo</span></h2>
<ul>
<li>Uma peça L4 com duas formas: <b>linha</b> (fechada) e <b>régua</b> (no painel e nos filtros da galeria). Feita de peças que já existem: <code>TsAxis</code> (linha com marcas), <code>TsPeriodKey</code> (faixas), polegar = «Time point» da tab App (1.2.4).</li>
<li>Página de demo na tab App: as opções escolhem-se ali uma vez e valem para toda a app, sem argumentos nos clientes.</li>
<li>Clientes: a linha da parede, o painel do Tempo, os filtros da galeria (a barra de períodos própria da Média sai).</li>
</ul>
{strip(fig("kit_demo", "TsTimeBar · página de demo (valores por omissão = as recomendações)", True, 260))}
{dec("T11", "Peça do kit", "TsTimeBar com as formas linha e régua", "uma só peça para tudo o que é tempo; a Média deixa de ter a sua")}

<h2>Maqueta final integrada</h2>
{strip(fig("final_phone", "Telemóvel · 1756, linha fechada", True, 260), fig("final_tab", "Tablet · 1756, painel aberto", True, 640))}

<h2>No Editor</h2>
<h3>O que muda e detalhes importantes</h3>
<ul>
<li>Nada novo para escrever por parede: as paragens e as épocas já existem (3.1.4 › The stops; 8.2 Terms). A «Importance» de cada paragem decide quais 5 têm nome na régua.</li>
<li>Sai a linha por parede «Through time» (2.4: esconder / fantasma / oco): o QUANDO é regra fixa (T9), o COMO é dos Marcadores.</li>
<li>O aspeto da linha escolhe-se na tab App, página de demo do TsTimeBar (1 clique por opção).</li>
<li>Datas de cada lugar: hoje Built / Lost in / Today (3.3.1). Depois dos testes, uma tabela «Life» com uma linha por evento (+ Add event: 2 cliques por evento).</li>
</ul>
<h3>Estrutura recomendada (só os nós tocados abertos)</h3>
<div class="tree">▸ 0 · Editor tools
▾ 1 · App
  ▾ 1.2 · Styles
    ▾ 1.2.5 · Level 4 · Components
      <span class="n">+ Time bar (TsTimeBar): Strip place · Scale · Era bands · Stop labels · Snap · States line</span>
  ▾ 1.3 · Screens
    ▾ 1.3.4 · Main AR screen
      <span class="n">+ Time bar on the wall (On · Off; On)</span>
▾ 2 · Marker Config
  ▾ 2.4 · Markers
      <span class="x">Through time (D.wall.timeMarkers · mk:time)</span>
▾ 3 · Places
  ▾ 3.1 · The wall
    ▾ 3.1.4 · The wall's time
      The axes · <span class="c">The stops (Importance = nome na régua)</span> · Highlights · The day · Rules · …
  ▾ 3.3 · A POI
    ▾ 3.3.1 · Identity
      <span class="c">What it is › Built · Lost in · Today  →  depois: Life (uma linha por evento)</span>
▸ 4 · Detail Card  ▸ 5 · Library  ▸ 6 · Experiences  ▸ 7 · Guide
▸ 8 · Languages &amp; Terms (8.2 Terms: as épocas, sem mudança)  ▸ 9 · Publish</div>

<h2>Na estrutura do código</h2>
<h3>O que muda e detalhes importantes</h3>
<ul>
<li><code>TimeState</code> fica o único dono do ano (<code>SetTime</code>); a linha, o painel, o cartão e o Guia escrevem por ele.</li>
<li><code>PlaceTimeRule.At(year)</code> passa de 4 para 7 estados (T9); <code>PlacePresenceRule</code> deixa de ler um modo por parede. A marca recebe o estado e desenha-o (Marcadores).</li>
<li><code>EraRule.Of(year)</code> é a única «época do ano»; <code>GalleryFilterRule.Fits</code> e a Pesquisa chamam-na. <code>WhatChangedRule</code> alimenta «What changed».</li>
<li>Por evento, nunca por frame: o ano muda → <code>TimeState</code> avisa → as marcas leem o estado; a linha «neste ano» conta.</li>
</ul>
<h3>Estrutura de pastas (do disco)</h3>
<div class="tree">TileStories/Assets/Framework/
▸ AppShell  ▸ Card  ▸ Find  ▸ Games  ▸ Guide  ▸ Routes  ▸ Stories  …
▾ Media/Runtime/Rules/
    <span class="c">GalleryFilterRule.cs</span>   (Fits chama EraRule)
    <span class="x">PeriodBarRule.cs</span>        (vai para TsTimeBar + EraRule)
▾ Services/Runtime/Ui/Components/Timeline/
    TsPeriodHead.cs · TsPeriodKey.cs · TsTimeline.cs · Timeline.uss
    <span class="n">TsTimeBar.cs</span>            (kit novo: formas linha e régua)
▾ Wall/Runtime/Data/
    <span class="x">TimeMarkersSettings.cs</span>
▾ WallTime/
  ▾ Editor/
      <span class="x">MarkerTimeRow.cs</span> · PlaceTimeRows.cs · WallTimeAxisRows.cs · …
  ▾ Runtime/
    ▾ Control/Screen/
        <span class="x">TimeControlView.cs · TimeControl.uss</span>
        <span class="n">TimeBarView.cs</span>          (cliente fino: linha + doca, só dados)
    ▾ Rules/
      ▾ Eras/        <span class="c">EraRule.cs</span> (+ Fits: cabe na época do ano)
      ▾ Places/      <span class="c">PlaceTimeRule.cs</span> (7 estados) · <span class="c">PlacePresenceRule.cs</span>
      ▾ WhatChanged/ WhatChangedRule.cs
      ▸ Axes ▸ Dates ▸ Day ▸ Gallery ▸ Loupe ▸ Offers ▸ Sweep ▸ When ▸ Zoom …
    ▾ State/         TimeState.cs · WallTimeHost.cs · TimeEvents.cs

proj_guides/_4.2_TileStories_Lab/lab_src/src/world/
    <span class="c">time-control.js · time-control.css</span>  (linha + doca)
    <span class="c">time-wall.js</span> (estados T9) · time-panel.js · time-card.js · …</div>

<h2>Nos dados</h2>
<h3>O que muda e detalhes importantes</h3>
<ul>
<li><b>Framework:</b> as regras T9 (código, não dados). <b>App:</b> as opções do TsTimeBar no ficheiro da tab App. <b>Parede:</b> <code>time.json</code> (eixo, 8 paragens, casa c1700), <code>eras.json</code>, <code>places/&lt;id&gt;.json</code> (datas). <b>Visitante:</b> nada (o ano vive em memória e volta a casa após 30 min).</li>
<li><b>A tua camada de tempo</b> (<code>_6.5/time_layer/time_layer.json</code>) não é lida pela app: o conversor <code>tools/wall_content_build.py</code> escreve dela as datas dos lugares, as épocas (a partir de 1147: 9) e as paragens no Panorama, que hoje não tem <code>time.json</code> nem <code>eras.json</code>.</li>
<li><b>Correções antes de converter</b> (<code>panorama_strategy.md</code> §3.1, em <code>build_time_layer.py</code>): <code>function_change</code> fazia renascer lugares perdidos (Trindade, São Francisco) · Carmo «em obra» 1389–1755 · Galerias Romanas «de pé» enterradas · Santa Engrácia em obra 1682–1966 · sucessores a 100–200 cm do Paço · Torre 1520 <code>approx</code>.</li>
<li><b>Novo:</b> <code>md</code> («MM-DD») nos eventos para «On this day»; 3 Set 2025 (Glória) com <code>editorial_hold</code>. Depois dos testes: <code>lifecycle[]</code> no lugar substitui <code>built[]</code> / <code>lost_in</code> / <code>today</code>.</li>
</ul>
<h3>Estrutura dos dados</h3>
<div class="tree">Assets/
▾ Apps/Panorama/Data/
    <span class="n">time.json</span>   › axes[years].stops[8] · home "c1700" · events[].md
    <span class="n">eras.json</span>   › terms[9] {{key, name, from, to}}
    <span class="c">places/&lt;id&gt;.json</span> › built[] · lost_in · today.state  (→ lifecycle[] depois)
▾ Apps/LivingRoom/Data/
    time.json · eras.json · places/…  (sem mudança; espelho do Panorama)
▾ Apps/&lt;App&gt;/Data/app/
    <span class="c">ficheiro da tab App</span> › time_bar {{place, scale, eras, labels, snap, states}}
<span class="x">Apps/*/Data/markers.json › time_markers</span>
proj_guides/_6.5_Panorama_Dev_Wall/time_layer/time_layer.json   (fonte; nunca lida pela app)</div>

<h2>Nas definições</h2>
<ul><li><b>Nenhuma chave nova do visitante:</b> o ano não é uma preferência (volta a casa no ⌂, no fim de um tour e após 30 min, regra da parede que já existe). A linha respeita <code>motion.reduce</code> (sem fade nem deslize; Calm: a bolha não cresce) e o texto grande (o ano cresce, as paragens ficam).</li></ul>

<h2>Na navegação</h2>
<ul>
<li>A linha faz parte do ecrã AR (não é página). O painel é uma <code>TsSheet</code> da página principal: abre na linha, fecha no ✕, no Back ou a puxar para baixo; o ano fica.</li>
<li>«What changed» → tocar num lugar → On tap desse lugar; Back volta ao painel aberto. «Legend ›» abre o painel dos Marcadores; Back volta ao painel do Tempo.</li>
<li>No cartão, «Its life ›» é uma <code>PathPage</code>; Back volta ao mesmo sítio do cartão. O Tempo e «Today's city» nunca abertos juntos (regra que já existe).</li>
</ul>

<h2>O que construir · Caminho Unity</h2>
<table><tr><th>#</th><th>Ronda</th><th>Faz</th><th>Antes de 20 Jan?</th></tr>
<tr><td>1</td><td>U-TL-SOURCE</td><td>correções §3.1 na camada + <code>md</code></td><td>sim (já no plano do Panorama)</td></tr>
<tr><td>2</td><td>U-TIME-RULES (M)</td><td>T9 em <code>PlaceTimeRule</code>; <code>EraRule.Fits</code>; a Média passa a cliente</td><td>sim</td></tr>
<tr><td>3</td><td>U-KIT-TIMEBAR (L)</td><td>TsTimeBar + página de demo; a galeria passa a cliente</td><td>sim, se a fila do kit deixar</td></tr>
<tr><td>4</td><td>U-TIME-WALL (M)</td><td>linha + doca; as marcas leem o estado (com os desenhos dos Marcadores); saem <code>TimeControlView</code> e <code>TimeMarkersSettings</code></td><td>sim (perdido / ainda não / de pé / sem data)</td></tr>
<tr><td>5</td><td>U-TIME-FIND (S)</td><td>«This era» na Pesquisa</td><td>depende da Pesquisa</td></tr>
<tr><td>6</td><td>U-TIME-LIFE (L)</td><td><code>lifecycle[]</code> + tabela Life no Editor</td><td>não</td></tr></table>
<p class="why">Depois de aprovado: atualizar <code>EDITOR_INDEX.md</code> + <code>EditorIndex.json</code>, <code>PROTOTYPE_STRUCTURE.md</code>, o <code>_time.md</code> e a estrutura no <code>_6.0_Unity_Implementation_Plan.md</code>.</p>

<h2>O que não está verificado</h2>
<ul>
<li>Maquetas HTML com o CSS do estudo dos Marcadores (tokens de <code>valores.md</code>), não capturas do Lab; o Playful é aproximado.</li>
<li>Danificado e em obra ainda não têm desenho dos Marcadores (aqui: ponto laranja e etiqueta como lugar-guardado). A folha v2 dos Marcadores ainda não existe; usou-se a M3.</li>
<li>Os prints do cartão (Its life) vêm do estudo v1, com o estilo antigo de legenda.</li>
<li>As contagens por ano são as do teu <code>time_layer.json</code> antes das correções §3.1.</li>
</ul>
<p class="why">Fonte das maquetas: <code>v2/_src/build_v2.py</code> e esta página <code>v2/_src/build_page.py</code> (correr a partir da raiz do repo).</p>
</main></body></html>'''
open(os.path.join(V2, "index.html"), "w", encoding="utf8").write(H)
print("wrote index.html")
