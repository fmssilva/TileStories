# Cartão de detalhe — o conteúdo do cartão (DC)
Comentários lidos até 2026-12-09T07:17:11Z (página DC1 PKSfXwtCE5Snz3Y1Ppqgiz).
Limites: o corpo do cartão: herói (imagem, título, parallax e esvair), blocos (texto, média, factos, tempo, «Listen», perguntas sugeridas, ligações), ordem, rolagem, fundo por estilo, estados vazios. Fora: o fluxo do cartão (estados, cabeçalho, barra de secções, Mini, tablet → wall-panel.md WP-110..136), o guia no cartão (GuideCardStrip → WP-116/123..125), a pesquisa. Cartão no ecrã e glossário → card.md.
Linha: `- [ ] ID · decisão · estado · fonte · dono Lab`. Página: `design_review/dc1_detail_card.html` (prints `dc1/`).

## Decisões
- [ ] DC-01 · Herói: a imagem enche o que o cartão mostra (meio ecrã = a altura do meio; ecrã inteiro = o ecrã todo); ao pé: sobretítulo · título · linha da categoria · uma só ação focal «Start the guide · N min» com o Azu, igual no Premium e no Playful (WP-134) · rec. · DC1 · card/hero.js, guide/hero-start.js
- [ ] DC-02 · Sem pílula «Listen» no herói: o áudio toca no bloco Audio Guide (secção Ouvir); o Unity tira o aspeto Audio Guide › Hero Chip e a palavra `hero_listen` (o Lab já a tirou; `_3.3` §8.3 D5); acaba a faixa escura vazia por baixo do «Listen» no meio ecrã · rec. · DC1 · card/blocks.js (KOPT.header sem listen)
- [ ] DC-03 · Herói ao rolar: a imagem em parallax (0,45), as palavras sobem mais depressa e esvaem nos primeiros 60 % (Scroll depth = Words lift away, papel Parallax da tab App; parado com Reduzir movimento); com uma folha empilhada por cima o título não aparece (ST-86, ST-88) · rec. (mantido) · DC1 · card/hero.js heroDepth
- [ ] DC-04 · Ordem dos blocos: por família — Sobre → Histórias → Média → Ouvir → Jogar → Visitar; o Cabeçalho sempre primeiro; «See it as» logo a seguir ao herói (filtra o cartão todo); framework por omissão `block_order` = `by_family` (hoje `end_families_last`) · rec. · DC1 · card/sections.js
- [ ] DC-05 · «Stories here» (as histórias que passam pelo lugar) entra na secção Histórias, depois do bloco História; sem bloco História, a prateleira é a secção Histórias, a seguir a Sobre · rec. · DC1 · story shelf (6.4)
- [ ] DC-06 · «Up next» no fim de cada secção desligado por omissão (4.2 › Next Up = Off): a barra de secções e a rolagem já levam à seguinte (uma só maneira); a linha fica como opção · rec. · DC1 · D.card.secCfg.nextUp
- [ ] DC-07 · O bloco Guia («Meet … with the guide») não entra num cartão cujo herói já tem «Start the guide» (uma só entrada para o guia; 4.3 › The guide on a card) · rec. · DC1 · D.guide.block
- [ ] DC-08 · «Listen» = o bloco Audio Guide na secção Ouvir: leitor curto (capa com ▶, título, tempo, 1×) e capítulos em chips numa faixa horizontal (Chapters = Chips por omissão; List rows fica opção) · rec. · DC1 · D.card.blockDefs.audio_guide.o.chapters
- [ ] DC-09 · Perguntas sugeridas: faixa «Ask Azu» no fim da secção Sobre, até 3 chips do lugar (3.3.7 › Suggested questions) numa faixa horizontal com o Azu à esquerda; tocar abre o painel do guia com a pergunta (WP-135, AR-12); lugar sem perguntas = sem faixa; linhas novas em 4.3 › The guide on a card: «Suggested questions on the card» (Shown · Hidden) e «How many» (1-3, 3) · rec. · DC1 · novo (guide/ + card/)
- [ ] DC-10 · Fundo por estilo: o cartão aberto usa o papel «Sheet glass» da tab App (Premium; valores ST-84/ST-86) e no Playful o papel sólido opaco; no Unity o `.poi-card__stack` deixa `card_glass.png` + `--ts-glass-ground` (claro 0,62) e lê o papel folha → acaba o cinzento do Playful a meio · rec. · DC1 · Unity PoiCard.uss
- [ ] DC-11 · Blocos: cada bloco = sobretítulo do tipo (CA-08) + conteúdo; pré-visualização até metade da altura do ecrã inteiro; faixas só na horizontal (nada rola na vertical dentro do cartão); o bloco inteiro abre a sua página (`_3.3` §8.4) · rec. (mantido) · DC1 · card/blocks.js
- [ ] DC-12 · Tempo no cartão: a linha de vida dentro dos Factos (built · lost · today; cada ponto leva a parede a esse ano); o bloco Linha do tempo só quando o lugar o tem · rec. (mantido) · DC1 · quick_facts.o.life
- [ ] DC-13 · Estados vazios: secção sem blocos não aparece; a barra de secções só com ≥ 2 secções com conteúdo e ≥ `min_blocks`; lugar pobre (texto + 1 foto) = herói + Sobre + prateleira de histórias (se houver) + pé, sem barra · rec. · DC1 · card/sections.js barAfterHero
- [ ] DC-14 · Fim do cartão = o pé «Learn more» (ligações do lugar, 3.3.6 › Learn more) + «Suggest a correction» · «Add something»; sai o «You have reached the end» (vinha do Next Up) · rec. · DC1 · feedback foot

### Comentários DC1 (09 dez) — o domínio passa a «Visitar um lugar»: cartão + Média + Guia no lugar
- [ ] DC-15 · «Listen» sai do herói e deixa de ser secção de 1.º nível; o áudio vai para dentro da Média (ver DC-17); capítulos em lista como hoje · Dev 09 dez (comentários DC1) · card/hero.js, card/blocks
- [ ] DC-16 · Secções do cartão: Guia · Sobre · Histórias · Média · Jogos · Visitar (sai Ouvir; «Play» = jogos; vídeos e áudios = Média) · Dev 09 dez (comentários DC1) · card, nav
- [ ] DC-17 · Média junta imagens, vídeos, áudios, antes/depois, galeria, 3D e 360; maqueta com opções de organização interessante e interativa (ex.: fotos e vídeos dentro do modelo 3D, tipo apresentação Prezi; ideias de outras apps) · Dev 09 dez (comentários DC1) · card/media
- [ ] DC-18 · Barra de navegação do cartão: Média escolhida e subida abre uma Sub-row compacta para cima da barra com os tipos de Média; «Games» pode ser separador da barra · Dev 09 dez (comentários DC1) · nav (NB), Sub-row (tab App 1.2.4)
- [ ] DC-19 · Painel CTA do guia logo depois do herói, o cartão mais atrativo: Azu + linha «toca para o guia te levar a conhecer <lugar>» (tocável), exemplos de perguntas, «ou pergunta e conversa», barra de escrita + micro · Dev 09 dez (comentários DC1) · guide, card
- [ ] DC-20 · Botão Guia na barra do cartão (ecrã inteiro), flutuante no meio ecrã, no Mini (tablet + Mini ou só Mini) também quando o tour não corre (= CTA); tocar a meio do cartão abre o painel do guia a flutuar a partir do botão, sem levar o cartão para o painel CTA (o visitante não perde o sítio) · Dev 09 dez (comentários DC1) · guide, nav, Mini
- [ ] DC-21 · O guia sabe onde o visitante está na app (secção, imagem à vista) e manda esse contexto ao agente; sugestões de perguntas orientadas a esse sítio (ver o que o Unity Guide já faz) · Dev 09 dez (comentários DC1) · guide/ask
- [ ] DC-22 · Ao longo da leitura o CTA do guia é oferecido de forma simples, clara e wow · Dev 09 dez (comentários DC1) · card, guide
- [ ] DC-23 · Confirmar no Unity a barra de navegação a deformar conforme a tab App · Dev 09 dez (comentários DC1) · NB (Unity)

## Rejeitado / substituído

## Conflitos / por confirmar
- [ ] DC-C1 · Fora do domínio (registado, não corrigido aqui): os marcadores da parede veem-se através da folha no ecrã inteiro (fantasma «The Ribeira Palace» + coroa) → world container / WP-138 · rec. · DC1 · —
- [ ] DC-C2 · Fora do domínio: no Playful a face à mão de alguns botões e linhas tapa as palavras («Suggest a correction», «Up next») → estilos / L-DC4 · rec. · DC1 · components/frames.js
