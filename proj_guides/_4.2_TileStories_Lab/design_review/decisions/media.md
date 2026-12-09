# Média de um lugar (MD)
Comentários lidos até 2026-12-09T10:00:48Z (DC2 BqKkzHZhJdzX746DvSdADD).
Limites: vistas da Média (mosaico, Timeline), visualizadores por tipo, 3D/Rooms/360, zona (mapa na parede), vidro da Média. Fora: barra do cartão e Sub-row (navbar, DC), relógio da parede (time.md). Estudo: `proj_guides/domains/media/_media.md`.
Linha: `- [ ] ID · decisão · estado · fonte · dono Lab`.

## Decisões
- [ ] MD-01 · Domínio Média = vistas + visualizadores + Timeline + 3D/360/zona; a organização DC-24..35 mantém-se · rec.
- [ ] MD-02 · Papel novo da tab App «Media glass» `--ts-glass-media`: Premium claro 40 %, escuro 48 %, Bright light 70 %; Playful = moldura sólida com câmara à volta · rec. · Dev 09 dez
- [ ] MD-03 · Nenhum visualizador com fundo preto: sai «always dark» (`media.css`, `Media.uss`, model/pano ecrã inteiro); 3D e mapa sobre a câmara; 360 em janela · Dev 09 dez
- [ ] MD-04 · Palavras só em placas `--ts-glass-over`; Unity sobe o alfa da placa até ≥ 5:1 no pior píxel da câmara (PictureLuminance) · rec.
- [ ] MD-05 · Galeria com Mosaic ‖ Timeline; filtros Kind (≥ 2 tipos) + When; Timeline com ≥ 3 registos datados · rec.
- [ ] MD-06 · Uma só Timeline (elemento da tab App) para o bloco Stories, a faixa By date e a Média; fonte = Depicts dos registos; faixas = eixo Years da parede · rec.
- [ ] MD-07 · Rolar a Timeline move o relógio da parede (TimeState); chip «In <ano> ×» volta a casa · rec.
- [ ] MD-08 · Visualizador: placa de baixo com Find it on the wall · Ask Azu · Where it was taken; ano → Timeline · rec.
- [ ] MD-09 · Foto «Lay it on the wall» (fade sobre a câmara no sítio da parede) · rec.
- [ ] MD-10 · Vídeo: capítulos em segmentos, legendas on, ±10 s, PiP → Mini · rec.
- [ ] MD-11 · Áudio: transcrição sincronizada (tocar salta) + capítulo com `part` acende a parede · rec.
- [ ] MD-12 · 3D sobre a câmara; Rooms (dollhouse, pisos) → 360 da divisão com voo + fade · rec. · Dev 09 dez
- [ ] MD-13 · 3D através do tempo: fases do modelo no relógio da parede (3 lives) · rec.
- [ ] MD-14 · 360 em janela + giroscópio + mini-planta com cone + hotspots; Step in; planeta pequeno Off · rec.
- [ ] MD-15 · Zona: afastar do 3D / See the area → prédios OSM, You are here, pinos de média onde foi tirada, planta antiga, relógio · rec. · Dev 09 dez
- [ ] MD-16 · Mapa não é tipo da Sub-row (Sub-row fica Gallery · Then & now · 3D · 360°) · rec.
- [ ] MD-17 · Dados novos: registo `spot`, `transcript`; `model_3d.rooms[]`, `phases[]`; `panorama_360.room`, `north`, `links[]` · rec.
- [ ] MD-18 · (Dev 09 dez: sim, domínio próprio) Código: casa própria `Framework/Media/Runtime/` (MediaViewer, Timeline, Rooms, Area); blocos ficam em Card, registos em Services, regras do tempo em WallTime · por confirmar (limpeza entre domínios)
- [ ] MD-19 · Lugar pobre: sem Timeline com < 3 datados; sem Rooms sem divisões; sem See the area sem georreferência · rec.
- [ ] MD-20 · Placas por trás das palavras = Panel glass 82 % (Premium claro); o Media glass fica 40 % · rec. · MD2 (MD-04 ajustado)
- [ ] MD-21 · Timeline: só a faixa na linha do agora abre a sua média; as outras são uma linha «ano · nome · N», para a parede se ver entre elas · rec. · MD2
- [ ] MD-22 · Palcos sobre a câmara (3D, janela 360, zona, áudio, Lay it on the wall) sem Media glass; o vidro é dos visualizadores (foto, vídeo, antes e agora) e da Timeline · rec. · MD2
- [ ] MD-23 · O vídeo que fica pequeno flutua à direita por baixo da pesquisa (pausa, progresso, ✕), nunca sobre a barra · rec. · MD2
- [ ] MD-24 · Média = domínio próprio com «esqueleto» pronto a usar, como o world container: tokens + componentes na tab App e o fluxo inteiro (vistas, visualizadores, Timeline, 3D/360/zona) dentro da Média; os clientes só o usam · Dev 09 dez · MD3
- [ ] MD-25 · Matriz anfitriões × sujeitos: anfitriões = cartão (inteiro, meio, Mini), tablet, parede, On tap; sujeitos = um lugar, um percurso, uma zona/área da parede, a parede inteira · Dev 09 dez · MD3
- [ ] MD-26 · Tab App 1.2.12 «Media kit»: regras gerais, Apresentações (Na folha · Sobre a câmara · No mundo · Pequeno), Visualizador, Palcos, Quem usa; a parede só muda em 3.1.8 · rec. · MD3
- [ ] MD-27 · Um só `MediaService` (Open · Go · Back · Close de volta à origem), uma reprodução de cada vez, eventos para o contexto do guia · rec. · MD3
- [ ] MD-28 · Contrato do cliente: o sujeito entrega um `MediaSet {subject, items[], stages, axis}`; o anfitrião entrega origem, apresentações e faixa; nenhum anfitrião desenha peças da Média · rec. · MD3
- [ ] MD-29 · Matriz: piloto = coluna «um lugar» + parede inteira × parede; percurso, zona e página da parede planeados (Editor e dados) · rec. · MD3
- [ ] MD-30 · Código: `Framework/Media/Runtime/` (assembly própria entre Geo e Card) + `IMediaPort` em Services (o On tap no Wall abre a Média); migração §11.3; componentes do kit em `Services/Runtime/Ui/Components/Media/` · rec. · MD3 (MD-18 ✅)
- [ ] MD-31 · Editor: 3.3.4 = casa do conjunto do lugar; novos 3.2 › Its media e 6.1 › Its media; 4.6 Media viewer e 5.2 The presentation passam para 1.2.12 · rec., por confirmar (muda nós) · MD3
- [ ] MD-32 · Dados: `app/media.json` (novo) + parede `Data/media.json` (só mudanças); conjuntos no ficheiro do sujeito; um percurso lê a média dos seus lugares, nunca copia · rec. · MD3
- [ ] MD-33 · Tablet: o visualizador abre num painel central a 60 % de largura com Media glass à volta (ponto de quebra geral, sem esperar sessão) · rec. · MD3
- [ ] MD-34 · Cartão a meio = faixa da galeria + Sub-row compacta em chips; sem filtros nem Mosaic ‖ Timeline · rec. · MD4
- [ ] MD-35 · Fechar o visualizador com áudio a tocar → o Mini mostra capa, capítulo, ▶‖ e progresso; um toque reabre no mesmo ponto · rec. · MD4
- [ ] MD-36 · Da Sub-row do On tap, uma vista (ex.: janela 360) abre por baixo do painel sem sair do On tap; fechar volta ao balão · rec. · MD4
- [ ] MD-37 · Na parede, o 3D fica de pé e os pinos de média pousam nos azulejos onde cada foto foi tirada; um pino abre o visualizador sobre a câmara · rec. · MD4
- [ ] MD-38 · Sujeitos planeados (percurso, zona, Timeline da parede inteira) só no Editor e nos dados; usam o kit sem mudança, o sujeito só dá o conjunto · rec. · MD4
- [ ] MD-39 · Parede inteira × parede (★) = a zona da cidade com todos os pinos de média e um botão «Media · N» · rec. · MD4
