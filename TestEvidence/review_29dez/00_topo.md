# Revisão geral · 29 Dez
O que foi feito de 25 a 29 Dez, com os prints de cada coisa e as decisões que faltam. A página lê-se de cima para baixo: (1) o estado da app, (2) as decisões que só tu podes tomar, (3) a ordem que proponho, (4) um capítulo por domínio, cada um com: feito · prints · decisões · o que falta.
Etiquetas dos prints: **[MAQUETA]** = o alvo decidido · **[DEMO UNITY]** = página de demo da tab App · **[APP UNITY]** = a página real da app no Unity. Cada print diz «O que avaliar» (o pormenor a olhar) e «Estado» (✓ igual à maqueta · ~ diferente · ✗ defeito).

## 1. Estado da app num relance
| Domínio | Estado | O que falta (curto) |
|---|---|---|
| Kit / tab App (esqueletos, barra de topo, ícones, Helpers, gestos) | quase | Find, cabeça do Guia, Tempo, entrada e marcadores ainda fora do kit; folha final dos Helpers por escolher |
| Cartão | quase (~75 %) | R8 (a acabar agora) + R8b; bloco História como dc-14 (Watch, Tell it on the wall, Stories here); R9 herói; R10 «See it as» |
| Média | quase | Animate (bloco D) por fazer; limpeza (títulos = nome do ficheiro, ids como nomes, capítulos); prints novos de 3D, 360, então e agora |
| Contentor no mundo + On tap | quase | as tuas 6 escolhas da pele; aspeto do On tap no Playful; sessão no tablet |
| Navegação (barra + caminho) | quase | 3 perguntas antigas (lista de secções, contraste, altura do ✦) |
| Guia no ecrã e no mundo | quase | 4 defeitos de aspeto (ver capítulo Guia) |
| **Guia IA** (Ask, painel de contexto, visita guiada) | **aberto** | o Ask ainda não responde; espera o guião (5 Jan), o modelo (6 Jan) e as vozes (8-10 Jan) |
| Definições | aberto | só o registo de chaves; Editor (U-SET2) e página (U-SET3) por fazer |
| **Marcadores · regiões · vida da parede** | **aberto** | o aspeto dos marcadores é anterior ao kit; regiões não se desenham na app; animações da parede quase só no Lab |
| Tempo (Through time, 1755) | aberto | controlo feito, fora do kit; lupa, dia/noite, cena 1755 por fazer |
| Pesquisa / Explore | aberto | funciona, fora do kit; guiar até ao marcador por fazer |
| Inquéritos do estudo | aberto | motor feito; **falta a página de inquérito para o visitante** |
| Percursos · Jogos · Histórias · Tu · Álbum · Partilha | não começados | — |
| Testes | quase | lints verdes; 5 vermelhos com dono; **sem FULL desde 27 Dez** |

## 2. Decisões que só tu podes tomar (por importância)
1. **🔔 O que entra no estudo com utilizadores (25-31 Jan)?** O plano mede inquéritos na app, conclusão de circuitos e o tour com voz; nada disto está pronto e faltam ~3 semanas. Circuitos (versão mínima) sim ou não? Ask com IA sim ou não? **Rec.: sim aos dois, circuitos mínimos** (ordem abaixo). Se não couber, o estudo corre sem circuitos.
2. **🔔 Ordem dos próximos domínios** (secção 3). Rec.: a tua ideia — marcadores + regiões + vida da parede primeiro.
3. **Folha final dos Helpers** (à espera desde 25 Dez, 6 escolhas) — capítulo Kit, decisão 1.
4. **Folha da pele do contentor** (6 escolhas, sobretudo o texto ilegível do cartão no Playful claro) — capítulo Mundo.
5. **Vidro do papel do cartão e da barra** (de hoje): mais opaco, para o texto não se ler através. Rec.: sim (a R8 já o faz).
6. As restantes decisões estão em cada capítulo, cada uma com a recomendação. As «tomadas pela recomendação» só precisam de um olhar.

## 3. Ordem proposta
1. **Já (≤ 1 dia):** fechar R8/R8b do Cartão, ronda de limpeza da Média com prints dos 7 tipos, correr o FULL dos testes.
2. **Marcadores + regiões + vida da parede (~4-5 dias, com limite):** marcador e linha no kit (U-KIT-WORLD-MARK) → marcadores novos (estilos 4.1.8, LOD) → regiões visíveis → animações já decididas + Animate da Média. *Porquê:* é a primeira coisa que o visitante vê e é hoje o aspeto mais antigo da app; Percursos, Jogos, o Guia e a Pesquisa apontam todos para marcadores e regiões.
3. **Inquéritos na app + Definições (~4 dias):** precisos em cada sessão de teste; provados com 2-3 amigos até 15 Jan.
4. **Guia IA (depois de 6 Jan, ~4 dias):** quando chegam o guião, o modelo e as vozes.
5. **Percursos mínimos (~3-4 dias):** um percurso com paragens, sobre os marcadores novos.
6. **18-22 Jan:** FULL + build + sessão no tablet (afinações do contentor, toque e voz reais).
7. **Depois do estudo:** Jogos, Tempo completo, Histórias, Pesquisa no kit, Tu, Álbum, Partilha.

## 4. Prints novos da app inteira (hoje, 09:30, depois da R8)
Todos **[APP UNITY]**: a app real (cena LivingRoom no Editor), Premium claro e Playful escuro. Nota a vermelho em cada print = dados de teste (pontos, áudio, 360, 3D, peças na parede). A câmara RA é simulada no Editor (por isso o fundo rasgado atrás do cartão e do 3D); o resto é a parede em modo foto.
- `img/tour_home.jpg` · Início, marcadores, On tap, estado RA, Explore, Pesquisa · **O que avaliar:** os marcadores (aspeto antigo, o próximo domínio) e a Pesquisa. **✗** Pesquisa no Playful escuro: resultados brancos sobre painel claro, ilegíveis. **~** Explore é só um título (página por fazer).
- `img/tour_card.jpg` · Cartão Peek / Half / Full / About / Stories / quase vazio · **O que avaliar:** o papel opaco e a pílula da secção (R8). **✗** no Full escuro falta «Media» na barra (às vezes sim, às vezes não: a investigar). **✗** «today» cortado em «Its life».
- `img/tour_media.jpg` · Galeria e páginas do item (foto, pontos, então e agora, vídeo, áudio, 360, 3D) · **O que avaliar:** o esqueleto do item em cada tipo. **✗** título = nome do ficheiro («castle_then.jpg»); **✗** título do vídeo cortado; **~** caminho repete «Ribeira Palace › Ribeira Palace» no 360 e no 3D.
- `img/tour_media_2.jpg` · 3D por partes, ecrã inteiro com teclas e limpo · **O que avaliar:** ecrã inteiro. **✗** no 3D por partes as etiquetas sobrepõem-se ao ponto 2.
- `img/tour_world.jpg` · Peças na parede: foto encaixada, vídeo a flutuar, ecrã inteiro, See through, RA simulada, 3D, ajudas · **O que avaliar:** a peça, a cápsula de teclas e o painel. **✗** no Premium claro a barra da peça bate na pílula «Through time».
- `img/tour_guide.jpg` · Guia: painel, Azu em casa / a andar / na moldura / junto do On tap / no cartão · **O que avaliar:** o painel do Guia sobre o cartão. **✗** o título «Ribeira Palace» lê-se através do painel do Guia.
- `img/tour_entry.jpg` · Entrada (início, consentimento, escolher look, «Hi! I'm Azu», câmara), Definições, lista do caminho · **O que avaliar:** a entrada e a lista do caminho. **✗** consentimento: última linha cortada antes dos botões; **✗** Definições não abrem (só a parede — a página ainda não existe); **~** lista do caminho no Playful escuro deixa ver o texto da página por trás.
