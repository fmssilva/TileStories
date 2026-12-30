# Decisões por domínio — índice (substitui o DECISIONS.md)
Cada agente lê o ficheiro do seu domínio antes de planear e marca `[x]` em cada ID que considerou (prova de leitura). Nunca re-decidir nem contradizer uma linha: conflito → o relatório.

## Regras de leitura
- [ ] IX-01 · Uma linha por decisão: `- [ ] ID · decisão · estado · fonte · dono Lab`; IDs estáveis, prefixo por ficheiro; uma ideia, uma linha, uma casa (os outros ficheiros ligam pelo ID) · DEC1 · DEC:4 · —
- [ ] IX-02 · Estado: «Dev ✅ data» (palavras ou OK dele) · «rec.» (recomendação sem OK) · «❌ substituído por X»; nota do developer ganha à recomendação; a data mais recente ganha · DEC1 · DEC:5 · —
- [ ] IX-03 · Fontes: páginas de design_review (V1…V9, V7*, L2c-L3g `l*_ok`), comentários de código «round …», `__night_diary.md`, «As tuas notas», blocos «Dev …»; `DEC:n` = linha n do DECISIONS.md em c6a687c · DEC1 · DEC:6 · —
- [ ] IX-04 · Uma página só está confirmada se consta como ✅ no Refresh §10.4; senão as suas linhas ficam «rec.» · DEC1 · DEC:7 · —
- [ ] IX-05 · Cada ficheiro: cabeçalho (o domínio e os seus limites) + Decisões · Rejeitado / substituído (para ninguém os reviver) · Conflitos / por confirmar (com recomendação) · DEC1 · —
- [ ] IX-06 · Decisão nova: no mesmo dia, com as palavras dele, no ficheiro do domínio (próximo ID livre) · Dev 06 dez · —

## Domínios
Ecrã RA (feitos à mão, todas as fontes):
- `navbar.md` · NB · a barra única (principal + cartão), estado neutro, botão destacado, a barra que sobe no escolhido
- `ontap.md` · OT · On tap + Sub-row + linha até ao marcador + cacho/Balão
- `wall-panel.md` · WP · tablet na parede + Mini + regras do world container
- `ar-screen.md` · AR · linha de cima, painel do guia, Azu, botão RA e avisos RA
- `layouts.md` · LY · formatos: tablet ao alto/deitado e telemóvel deitado, só os layouts que mudam (LY1)

Resto (divisão mecânica do DECISIONS.md; dono Lab por preencher na ronda de cada domínio):
- `process.md` · PR · processo e regras de design
- `styles.md` · ST · estilos Premium/Playful
- `app-tab.md` · AT · tab App (estrutura, componentes, efeitos, modelos)
- `entry.md` · EN · entrada e onboarding
- `card.md` · CA · cartão no ecrã + glossário
- `detail-card.md` · DC · o conteúdo do cartão: herói, blocos, ordem, «Listen», perguntas sugeridas, fundo, estados vazios (DC1)
- `media.md` · MD · Média de um lugar: mosaico, Timeline, visualizadores por tipo em vidro, 3D/Rooms/360, zona (MD1)
- `wall-markers.md` · WM · marcadores, etiquetas, LOD
- `wall-life.md` · WL · vida da parede: o kit de efeitos (5 níveis), as receitas R1-R14, D1-D12, C1-C14, P1-P6 (casa: `domains/wall-life/_wall-life.md` v7)
- `time.md` · TI · tempo
- `guide-voice.md` · GV · guia e voz
- `settings-explore-you.md` · SE · Definições, Explorar, Tu
- `surveys.md` · SU · inquéritos e estudo
- `editor.md` · ED · Editor e índice
- `data-homes.md` · DH · onde vive cada dado: framework → app (`Apps/AppData/`) → parede → visitante (DA1)
- `unity-plans.md` · UP · planos Unity

Auditorias: `_audit_v2c.md` (V2c contra `ontap.md` e `wall-panel.md`).
