# Tempo (TI)
Limites: controlo e painel do tempo, palavras do tempo.
Linha: `- [ ] ID · decisão · estado · fonte · dono Lab`. `DEC:n` = linha n do DECISIONS.md em c6a687c. Divisão mecânica (DEC1): dono Lab por preencher (—) quando a ronda do domínio o confirmar.

## Decisões
- [ ] TI-01 · Controlo do tempo aberto em baixo empurra o Azu para cima; o painel do tempo é uma folha como o Mini · decidido (página) · V1b H (04 dez); DEC:230 · —
- [ ] TI-02 · O painel do tempo aberto no tablet não esconde os nomes: sobem com linha fina (rec.; a V1f4 prefere esconder sob folha) · rec. · V4 #3 (04 dez) → ver Contradições; DEC:231 · —
- [ ] TI-03 · «Tempo em palavras simples» e distâncias em metros/passos como traços de público · decidido (página) · L2c §7 (01 dez); DEC:232 · —
- [ ] TI-04 · Pendentes Unity do tempo: ordem do 3.3.1, linha «The axes», looks da hora do dia, dono do `time.grows`; M4 pele à espera da validação · decidido (página) · Refresh §10.2 (05 dez); DEC:233 · —
- [ ] TI-05 · Não foram encontradas páginas de design_review dedicadas ao Tempo; verificar `_4.12` / decisões M4 · decidido (página) · DEC:234 · —
- [ ] TI-06 · Nota da Média (MD-460): `TimeTagRule.Fits` trata um eixo "" como «sempre cabe»; o `when` da Média lê-se antes por `MediaWhenRule.Tags` ("" = o eixo Years). Quando o Tempo mexer em `Fits`, decidir se a regra passa para lá (então `Tags` desaparece) · decidido: a regra passa para `Fits` (eixo "" lê-se como o eixo Years quando a etiqueta tem paragens, datas ou era; etiqueta vazia cabe sempre), `MediaWhenRule.Tags` apagada · U-TI-ERA (14 dez; Arquiteto) · líder Média, U-MD4a (12 dez) · —
- [ ] TI-07 · Eras (MD-349/362, MD-300/327): `eras.json › terms[] {key, kind:"era", name, short, from, to}` (registo `ErasDocument {format, version, terms[]}`, família `eras`) só eras; chave = id do Lab (`er_*`); nomes e `short` por língua; `from` inclusive, `to` exclusivo, "" = aberto (como `ParseDate`); `short` vazio = usa-se o nome; as 5 eras do Lab portadas · decidido · U-TI-ERA (14 dez; Arquiteto) · —
- [ ] TI-08 · `EraRule` pura em WallTime (`Of(ano)`, `OfYears`, `SpanOf`, `Name`/`ShortName`, `Problems`); `TimeRule.Eras` enchida pelo `WallTimeHost` lendo a família `eras` (o Live empurra-as com o tempo: o aplicador ouve `time` + `eras`); `TimeTag.era` lido por `TimeTagRule.Fits` e `Words` (era que a parede não tem = cabe sempre, como um eixo em falta); eras que se sobrepõem = aviso do `TimeValidator`, nunca erro · decidido · U-TI-ERA (14 dez; Arquiteto Q1a, Q2a) · —
- [ ] TI-09 · Média lê eras: `when` com `era` = o seu intervalo (fim aberto = este ano; início aberto = só o fim); um período «era» da galeria (`PeriodBarRule.Era`) serve os registos com essa era ou com data própria dentro dela; a pele é do U-MD4b · decidido · U-TI-ERA · líder Média, U-MD4b
- [ ] TI-10 · Editor 8.2 Terms › Eras (parte `w2:eras`): acordeão no sítio, Nome e Nome curto (célula da língua do alvo), From, To, Remove, + Add an era (começa onde a última acaba); a chave nunca se mostra · decidido · U-TI-ERA (14 dez; Arquiteto Q3) · —
- [ ] TI-11 · As eras vivem em `eras.json`, família própria `eras` (WallTime, versão 1): `terms.json` já é a família de nós de config `terms` (glossário + `synonym_groups`) e o registo recusa dois donos de um caminho; sem campo novo em `WallConfigData` (`.clinerules/10-structure.md`), sem versão nova de `terms.json`. Bloco futuro «terms.json → família de registo» pode juntá-los · decidido · U-TI-ERA (14 dez; Arquiteto) · —
- [ ] TI-12 · Editor 8.2 Terms: as eras têm o seu próprio título, o desdobrável «Eras» ao lado de «Glossary» (parte `w2:eras` deixa de ser `inline`; fechado esconde a lista e o «+ Add an era»); o índice já recusava dois inline no 8.2 · decidido · U-FX3 (14 dez; Arquiteto Q1a) · —

## Rejeitado / substituído

## Conflitos / por confirmar
