import html
S=[
("U1 · Superfícies (nível 1)","b550239","Três profundidades (elevado, plano, afundado) × tom × passo; vidro com desfoque real; tudo num só dono.",["u1_superficies_normal","u1_superficies_sun","u1_superficies_dark"]),
("U2 · Linhas e luz (nível 2)","666528c","Contorno com luz em cima e sombra em baixo; pincel fino do Playful em todos os elementos; brilhos e halos num só dono.",["u2_linhas_normal","u2_linhas_brush_2x","u2_linhas_sun","u2_linhas_dark"]),
("U3 · Elementos (nível 3)","a42e9db","Disco com 7 estados, botões, chips, campo, interruptor, slider, segmentado; cores dos grupos com uma só casa; controlos legíveis.",["u3_elementos_normal","u3_elementos_disc_states","u3_elementos_controls","u3_elementos_sun","u3_elementos_dark"]),
("U4a · Barras e linhas de comando (nível 4)","4cd4a6e","Barra de topo a toda a largura com pesquisa, painel de filtros (peça nova), sub-linha, comandos em dois andares, barra principal e barra do cartão a afundar sob o escolhido.",["u4a_barras_normal","u4a_barras_top_bar","u4a_barras_filters","u4a_barras_sub_row","u4a_barras_commands","u4a_barras_main_bar","u4a_barras_card_bar","u4a_barras_sun","u4a_barras_dark"]),
("U4b · Avisos, Guia e peças pequenas (nível 4)","870f254","Aviso, painel do Guia, conversa, Mini, cartões de escolha, transferências, balão do On tap, linha do tempo e peças pequenas; a pintura própria do kit (KitPaint.Face) foi apagada.",["u4b_normal","u4b_notice","u4b_guide","u4b_chat","u4b_mini","u4b_choices","u4b_transfers","u4b_balloon","u4b_small","u4b_timeline","u4b_sun","u4b_dark"]),
]
DEC=["<b>✦ da barra principal:</b> disco de 48 que sobe 16 pt, medido na maqueta (o doc dizia ~8 pt e tapava a palavra «Guide»).",
"<b>Palavras da barra:</b> mínimo de contraste 4,5:1 (AT-264), não os 7:1 da NB-99; só se escureceram as cores que falhavam.",
"<b>Dourados:</b> o contraste mínimo ganha à tinta da maqueta. Nos claros o dourado do texto e do ✦ passou a rgb(98,72,24); no Premium escuro a rgb(252,212,128). Continua dourado.",
"<b>Brilho do CTA:</b> 0,30 no Premium escuro e 0,32 no Playful escuro (estavam a 0; AT-247).",
"<b>Parede ao sol, Premium escuro:</b> vidro do tom CTA de 0,70 para 0,78 (título 7,06:1, etiqueta 5,06:1).",
"<b>Aviso com duas ações:</b> os dois botões com a mesma face neutra; a cor só no disco e no halo. «OK» com 36 visível e 44 de toque.",
"<b>Pinos do balão:</b> as cores dos grupos não mudam; os pinos usam um tom derivado da mesma cor (claro nos claros, forte nos escuros); o do Guia é dourado. A fita do nome usa o material de fita de papel.",
"<b>Linha do tempo vertical:</b> sem maqueta decidida, usa o cartão do dia e os pontos do U4a.",
"<b>Secções da barra do cartão:</b> fica a lista do print (Guide · About · Stories · Media · Games · Visit), por ser dados. A pergunta do Animate fica contigo.",
"<b>Ícones novos no kit:</b> livro (Stories), digitalizar (AR), cubo, órbita 360°, painéis (Then &amp; now), seta."]
ASK=["<b>Animate na barra do cartão?</b> A MD-228 propõe Guide · About · Media · Animate · Stories · Games, com o Visit no About. Recomendo que sim, se o Animate for novidade a mostrar nos testes.",
"<b>Confirmas o ✦ (48, sobe 16) e o mínimo de 4,5:1 nas palavras da barra?</b> Recomendo que sim.",
"<b>Novo chat de Arquiteto:</b> o hook que trava o worker sem provas ainda não foi provado nesta sessão. Recomendo abrir um chat novo depois do U5."]
LEFT=["No On tap, o disco do tipo mede 38 e devia medir 36 (AT-219).","Etiqueta do Mini no Premium escuro, parede ao sol: 4,19:1 (abaixo de 4,5).","Coroa do balão pequeno nos escuros: 2,6:1.","Balão pequeno no Premium: pouco brilho.","Testes da barra do cartão no domínio Cartão e a placa da V11: vão na propagação."]
img=lambda n:f'<figure><img loading="lazy" src="img/{n}.jpg" alt="{n}"><figcaption>{n.replace("_"," ")} · maqueta em cima, Unity em baixo</figcaption></figure>'
nav=" · ".join(f'<a href="#r{i}">{html.escape(t.split(" · ")[0])}</a>' for i,(t,*_ ) in enumerate(S))
secs="".join(f'<section id="r{i}"><h2>{html.escape(t)}</h2><p class="m">Guardado em <code>{c}</code>. {html.escape(d)}</p>{"".join(img(n) for n in ims)}</section>' for i,(t,c,d,ims) in enumerate(S))
li=lambda xs:"".join(f"<li>{x}</li>" for x in xs)
H=f'''<!DOCTYPE html><html lang="pt"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Aba App · estado do Unity de manhã</title>
<meta name="claude:search" content="Relatório da noite da limpeza da aba App no Unity: estado de cada ronda, decisões tomadas, perguntas em aberto e os prints finais maqueta ao lado do Unity, nos quatro looks.">
<link href="https://fonts.googleapis.com/css2?family=Schibsted+Grotesk:wght@400;800&display=swap" rel="stylesheet"><style>
:root{{color-scheme:light dark;--bg:light-dark(#fff,#04140d);--ink:light-dark(#111,#eee);--em:#00a86b;--pk:light-dark(#ffd6e0,#3a1d26)}}
:root[data-theme=light]{{color-scheme:light}}:root[data-theme=dark]{{color-scheme:dark}}
*{{box-sizing:border-box;min-width:0}}body{{margin:0;background:var(--bg);color:var(--ink);font:16px/1.55 "Schibsted Grotesk",system-ui,sans-serif;overflow-x:clip}}
header{{background:var(--em);color:#fff;padding:32px 16px}}header h1{{font-weight:800;font-size:clamp(30px,5vw,48px);line-height:1.05;margin:0 0 12px;max-width:1240px;margin-inline:auto}}
header p{{max-width:1240px;margin:0 auto;font-size:17px}}main{{max-width:1240px;margin:0 auto;padding:0 16px 48px}}
.grid{{display:grid;grid-template-columns:repeat(auto-fit,minmax(min(100%,360px),1fr));gap:16px;margin:24px 0}}
.box{{background:var(--pk);padding:16px 20px;border-radius:4px}}.box h2{{margin-top:0;font-size:22px}}
table{{border-collapse:collapse;width:100%}}td,th{{border-bottom:1px solid #8884;padding:8px;text-align:left}}
nav{{position:sticky;top:0;background:var(--bg);padding:10px 0;border-bottom:2px solid var(--em);overflow-x:auto;white-space:nowrap;z-index:2}}
nav a{{color:inherit;font-weight:800;margin-right:8px}}h2{{font-size:26px;line-height:1.1}}.m{{max-width:70ch}}
figure{{margin:16px 0 28px}}img{{width:100%;height:auto;display:block;border:1px solid #8884}}figcaption{{font-size:13px;opacity:.75;margin-top:4px}}
</style></head><body><header><h1>A aba App está construída por níveis no Unity: 5 rondas guardadas esta noite</h1>
<p>Superfícies, linhas e luz, elementos, barras e linhas de comando, avisos e Guia. Tudo é feito de tokens globais, e uma prova fica vermelha se aparecer uma cor escrita à mão. Falta o Editor por níveis (U5, a planear), depois a propagação às páginas, a limpeza dos tipos antigos (U6) e os testes completos.</p></header>
<main><div class="grid">
<div class="box"><h2>Estado</h2><table><tr><th>Ronda</th><th>Estado</th><th>Validado por ti?</th></tr>
<tr><td>U1 Superfícies</td><td>Guardada</td><td>Não</td></tr><tr><td>U2 Linhas e luz</td><td>Guardada</td><td>Não</td></tr><tr><td>U3 Elementos</td><td>Guardada</td><td>Não</td></tr><tr><td>U4a Barras e linhas de comando</td><td>Guardada</td><td>Não</td></tr><tr><td>U4b Avisos, Guia e peças pequenas</td><td>Guardada</td><td>Não</td></tr><tr><td>U5 Editor por níveis</td><td>A planear</td><td>Não</td></tr><tr><td>Propagação · U6 · testes completos</td><td>Por fazer</td><td>Não</td></tr></table></div>
<div class="box"><h2>Preciso de ti</h2><ul>{li(ASK)}</ul></div></div>
<h2>Decidi durante a noite</h2><ul>{li(DEC)}</ul>
<h2>Pequenos pendentes, com dono</h2><ul>{li(LEFT)}</ul>
<nav>{nav}</nav>{secs}</main></body></html>'''
open("index.html","w",encoding="utf-8").write(H)
