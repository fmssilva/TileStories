# Definições · v1
Estado: plano (U-SETTINGS, d9ecb05); a juntar num só doc pela ronda U-SET-DOC
As escolhas do visitante (o 5.º eixo de cada ronda): um só dono, um registo de chaves, uma página de Definições, uma casa no Editor para os valores por omissão.

**Este é o único doc das Definições.** Até a U-SET-DOC fechar, o conteúdo ainda está em 4 fontes, que ela junta aqui e depois arquiva (`arquivo/`):
- `settings_ontology.md` (14 Dez, [SIM]/[X] por linha) → §1 e §2;
- `TestEvidence/rounds/U-SETTINGS/plan.md` e `keys.md` (o plano e as 36 chaves) → §1, §3, §4;
- `_4.2_TileStories_Lab/design_review/decisions/settings-explore-you.md` (SE-xx) → §2, §3 (as linhas de decisão ficam lá, aqui só o que está em vigor);
- `_4.1.12_Onboarding_Settings_OnTap.md` §2: **velho** (Lab v20, «App › 3/7»), não se usa.

## Estado por bloco
| Bloco | O quê | Unity | Próxima ronda |
|---|---|---|---|
| Registo | chaves, serviço, guarda, migração | ✗ (só lojas espalhadas) | U-SET1 |
| Editor | 1.3.3 › Defaults | ✗ | U-SET2 |
| Página | Definições + «New visitor» | ✗ | U-SET3 |
| Som e vibração | volumes por canal, vibração | ✗ (só ligado/desligado) | U-SET1 (chaves) · U-SET3 (página) |

## Plano por rondas (por esta ordem)
| # | Ronda | Faz | Prova no fim | Estado |
|---|---|---|---|---|
| 0 | U-SET-DOC (S, só docs) | junta as 4 fontes neste doc, sem duplicar; arquiva as velhas; corrige o SET3 (a maqueta existe) | `rules_check` + este doc | por lançar |
| 1 | U-SET1 · o registo (L) | plano §8.1 + as chaves de som de §4 | testes EditMode, `round_check` | **plano aceite 22 Dez** (Q2 A, Q4, Q6 sim); arranca depois da U-KIT-MOTION-1 (mesmo dono do Unity) |
| 2 | U-SET2 · Editor e o resto (M) | plano §8.2: 1.3.3 › Defaults (E-A), F12 | testes de linha + 1 clique real por tipo | depois da 1 |
| 3 | U-SET3 · a página (M) | a página de Definições pela maqueta `st1_settings.html` (ST1c) + «New visitor» | prints nos 4 looks | depois da 2 |

## 1. Registo de chaves
- **Decidido 22 Dez:** um dono global (`SettingsRegistry` + `SettingsService` em Services); cada domínio declara as suas chaves (`<D>Registrations`), o `keys.md` legível é gerado (Q2 = A). Os domínios só leem e escrevem chaves.
- **Memória não é definição** (21 Dez): página, scroll, secção, ponto, tempo = estado da página no router (NB-60..84). A posição de retoma da Média = memória na fatia `media` (Q4 sim); só `media.resume_ask` é chave do autor.
- **Legendas:** uma só chave `sound.captions` para vídeo, áudio e Guia (SE-19), por omissão a do 1.2.9 (Q6 sim).

## 2. A página de Definições
- **Uma só página** (SE-30, SE-39): «Most used» no topo (a entrada em pequeno, SE-49), depois as áreas que abrem no sítio, uma de cada vez. Abrir as Definições a partir de um sítio da app = essa área aberta, as outras fechadas, **e a página rolada até ela** (22 Dez: o rolar fica decidido).
- ⚙ só na Home (definições da parede) e no painel do Guia (SE-27..29, 36, 37); painel junto ao ⚙ com «All settings».
- **Maqueta existe** (22 Dez, corrige o plano): `_4.2_TileStories_Lab/design_review/st1_settings.html` (ST1c, ST1b, ST1) e prints em `design_review/st1s/`. A U-SET3 parte dela (as peças passam a ser as do kit de hoje).

## 3. Editor
- **Decidido 22 Dez (E-A):** os valores por omissão em App › 1.3 Screens › 1.3.3 Settings and You › Defaults, uma linha por chave; a chave com casa melhor (1.1, 1.2, 1.2.9, 8.1) mostra o valor e liga para lá. Assim cada valor muda-se num só sítio.
- **Entrada + Definições juntas na tab App** (22 Dez): 1.3.2 Start and first run (as perguntas da entrada) e 1.3.3 Settings and You (áreas, ordem, «may change», Defaults) ficam lado a lado em 1.3 Screens: o developer vê ali as páginas da app e os valores por omissão de cada escolha.

## 4. Som e vibração (área nova, 22 Dez)
- **Decidido 22 Dez:** o visitante regula por canal: **voz** (Guia e vídeos com voz), **música do lugar** (ambiente durante a visita; hoje `guide.music_volume`), **efeitos** (sons do kit) e **vibração** (ligada/desligada + força). O autor dá os valores por omissão (1.4 Sound and haptics); o visitante só ajusta.
- Código: cada canal tem um só sítio que multiplica o volume (efeitos: dentro de `UiCueService.Play`, preparado na U-KIT-MOTION-1; voz e música: nos seus donos de reprodução). Chaves novas no registo: `sound.voice_volume`, `sound.music_volume` (substitui `guide.music_volume`), `sound.effects_volume`, `sound.haptic_strength`.

## 5. Movimento
- **Decidido 22 Dez (F12):** o interruptor «Reduce motion» do Cartão sai; passa a valer o nível de movimento da parede (`MotionRule`), uma só fonte.
- **Decidido 22 Dez:** o visitante muda-o nas Definições: a chave `motion.reduce` passa a 3 valores, **Full · Calm · Reduced** (o do telemóvel por omissão). Calm é hoje só do autor; passa a poder ser escolhido pelo visitante.

### Notas
