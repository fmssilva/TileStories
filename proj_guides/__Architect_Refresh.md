# Refresh do Arquiteto — as regras que não se esquecem
Ler depois de cada compactação e sempre que o developer pedir. Em caso de dúvida, os ficheiros de regras completos ganham (`__AI_Architect.md`, `__AI_worker.md`, `.clinerules/`).

## 1. Como trabalhamos (a big picture)
1. **O Lab primeiro.** Cada domínio é desenhado e decidido no Lab, e o Unity só implementa.
2. **Eu valido cada bloco no Lab:**
   - prints em 4 looks × telemóvel/tablet × ao alto/deitado × texto P/M/G × PT/EN;
   - cada linha do Editor mudada, com o efeito visto no ecrã;
   - corrigir até ficar limpo.
3. **Página de validação** (artifact, PT-PT): os prints, o que confirmar, onde abrir no Lab e as decisões com recomendação.
4. **O developer valida**, e o lote fica confirmado.
5. **Kit** ao lado: as regras em C# fora do Unity, com testes e mutações.
6. **Brief para o Unity** → builder Opus → volta visual → testes → commit por caminho → `update-ref`.
7. **Sempre ≥ 2 blocos validados por ele à frente do Unity.** Se faltarem, aviso logo e digo o que tem de ir ver ao Lab.

## 2. Falar com o developer
- PT-PT, curto. Uma linha por lançamento; explicar cada ronda uma vez, quando volta.
- **Em cada relatório, o ponto de situação:**
  - o que está a correr;
  - os próximos 3 blocos;
  - para cada um, "validado por ti?" (✅ / ❌ / técnico).
- **O conteúdo em palavras, nunca só códigos.** "M3b → M3k" sozinho não diz nada.
- Perguntas: primeiro explicar a funcionalidade, depois a recomendação. Nunca formulários.
- Modo contínuo: não parar à espera. Decidir pela recomendação e reportar.

## 3. A ordem dos domínios
- **Até aos testes** (25–31 jan, no tablet dele e na parede impressa), por ordem:
  1. Fundações ✓
  2. M2 · serviços e ecrãs
  3. M3 · parede e On tap
  4. M4 · tempo
  5. M5 · guia de IA: tour, Azu, Ask
  6. M10 · percursos e pesquisa
  7. M13 · inquéritos e estudo
  8. PR · semana de prontidão (18–22 jan)
- **Depois dos testes:** M2c Editor e Publicar → M14a Chafariz (fevereiro) → PUB, o servidor intermédio do Ask → M12a → M6 momentos → M7 jogos → M8 jogar em grupo → M9 a cidade hoje → M11 álbum → M12b → M14b → M15 lançamento.

## 4. Cada ronda
- **Ordem:**
  1. implementar e compilar;
  2. volta visual: cada botão, cada variante, cada formato, e cada linha do Editor com o seu efeito no ecrã;
  3. um print feio bloqueia;
  4. testes automáticos da funcionalidade e dos casos-limite;
  5. commit.
- **Cadência:**
  - testes da funcionalidade em cada ronda;
  - **CORE a cada 4–5 rondas**;
  - **FULL a cada 12–15 rondas**, ou na véspera de uma build para o tablet.
  - Nunca "um CORE" por defeito. Contar no diário as rondas desde o último CORE e o último FULL.
- **Pronto** = prova refeita por mim (prints abertos, testes vistos). Palavras de estado não são prova.

## 5. Custos e paralelo
- **Nunca Fable.** Opus para o difícil e o design; Sonnet para seguir padrões; Haiku para pesquisas.
- **O máximo de paralelo que for seguro:**
  - um só dono do Unity;
  - um só builder do Lab em `src/`;
  - kits, briefs e validações correm ao lado.
- Rondas até ~350 mil tokens; parar um worker a ~450 mil.
- **Uma coisa pesada de cada vez:** o lock `ts_heavy.lock`, ≥ 1,5 GB livres. Nunca dois testes pesados ao mesmo tempo.

## 6. Git e segurança
- **Git:**
  - `git add` e `git commit -m "…" -- <caminhos>`, nunca `add -A`;
  - nunca push;
  - com o Unity aberto, nunca mudar de branch: `git update-ref refs/heads/master HEAD`, nunca `git push .`.
- **Chaves:** nunca imprimir, commitar ou publicar uma chave. Antes de cada commit e de cada publicação, procurar chaves.
- **Não tocar:** `___todo.md`, `___oliv.md`, `.claude/settings.local.json`, `IPCE/`, `__cond.md`.

## 7. Média
- **Vozes:** Azure F0, Ryan · Duarte, é grátis. Gravar sem perguntar e dizer os caracteres gastos.
- **Outros média pagos:** perguntar antes.
- **No Lab:** só rascunhos, escolhidos pelo efeito "uau".

## 8. Factos fixos (nunca voltar a perguntar)
- Parede impressa: é a final. Testes no tablet Android dele.
- Formatos: telemóvel e tablet, ao alto e deitado.
- Línguas: PT (por "tu") e EN.
- Pronta para crianças: consentimento do adulto + o sim da criança. O caminho da criança muda o consentimento e já escolhe Playful + Fun.
- Média todos dentro da app.
- Ficheiros de sessão exportados sem fios.
- O Ask com o Claude entra nos testes.
- Segunda parede em fevereiro.

## 9. Onde está cada coisa
- **Plano:** `_6.0_Unity_Implementation_Plan.md` §4.
- **Briefs:** `_6.15_Foundation_Review/`.
- **Tracker e diário:** `__curr_plan_tracker.md`, `__night_diary.md`.
- **Lab:** https://claude.ai/artifact/7JRP5QuZwQNg3592A59ATc
- **Kits:** `_6.8` (Serviços), `_6.9` (Parede), `_6.10` (Guia).
- **Páginas de validação:** `_4.2_TileStories_Lab/design_review/v*_validacao.html`, publicadas como artifact.
