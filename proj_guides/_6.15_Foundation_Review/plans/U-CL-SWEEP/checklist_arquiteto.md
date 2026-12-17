# U-CL SWEEP · checklist do Arquiteto (17 dez)
Imagens do plano: `v8_final_DECIDED.jpg` + as 4 folhas `at1/u_cl/v8_unity_*.jpg`. Vi todas (são as que aprovaste em AT-241).

| ID / pedido | O que diz | No plano | |
|---|---|---|---|
| AT-240 / AT-241 | todas as páginas seguem os tokens V8; tamanhos ficam | todas as páginas reais ×4 looks, ao lado da peça V8 | ✅ |
| Prova (não palavras) | cada peça visível marcada: V8 do kit · sem volume de propósito · fora | `SurfaceCensus` (teste) + folha por página + lista «fora» com dono | ✅ |
| Regra 8 | corrigir no dono da tab App | só ficheiros do kit; pintura local nas páginas fica listada com a sua ronda A | ✅ |
| Índice de componentes | uma lista final para ninguém fazer diferente | `domains/app-tab/_kit_index.md`, ~70 peças: nome · ficheiro · página demo · IDs · imagem | ✅ |
| AT-233..239 | vidro, faces planas, reflexos por look | contagem do censo por look | ✅ |
| AT-216 / AT-217 | dourado só CTA + Guia | o censo marca dourado fora disso | ✅ |
| PR-27 | avisos nunca vidro | conflito com o toast em vidro (`Surfaces.uss:84`): só reportado | ✅ |
| Guia IA | nuvem e cometa | fora (é a V9); só o vidro e a borda | ✅ |
| Trabalho parado da C8 | não mexer | lista de ficheiros intocáveis | ✅ |

## Respostas às perguntas do worker
1. Definições: imprimir a página demo + Downloads, linha «não construída → U-ST1». ✅
2. Só falhas do kit; pintura local listada. ✅
3. Toast vs PR-27: só reportar. ✅
4. Guia: só vidro e borda. ✅
5. Filas de comandos (`commands-*`): **levam já os tokens de vidro V8** (AT-240: todas as páginas seguem o vidro decidido). A C6 p2 (AT-226) só decide a separação das duas filas, por cima disto.
6. Ficheiros sem dono: `AppDesignHost.cs` e `GalleryFilterBar.cs` (1 linha cada) = trabalho parado da C8; `TsLight.cs` e os ~50 testes do PoiEditor = só fins de linha. Não mexer; compilam (consola limpa).

**Veredicto: aprovado → GO.**
