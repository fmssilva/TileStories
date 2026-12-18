# Média · v1 (EXEMPLO DE FORMATO, não é fonte de decisões)
Estado: maqueta
Este doc diz só o que é agora. O que foi e porquê: `decisions_log.md`. Peças usadas em mais de um sítio vivem no doc da tab App.

## 1. Painel de filtros
![agora](screens/filtros.jpg)

- **Fica:** hierarquia painel › linha do tempo afundada › sub-linha levantada; teclas dos períodos em relevo; contador «All · 12» com ⌃.
- **Comporta-se:** tocar em «All · 12» abre e fecha; 1755 abre a sub-linha; ⌃ fecha só o seu nível.
- **Peças:** Sub-row, Segmented e Chip da tab App, sem versão própria.
- **Código:** `Framework/Media/Runtime/Page/`
- **Editor:** 1.2.12 › Gallery › Filters
- **Dados:** nada novo
- **Prova:** print ao lado deste, nos 4 looks; `MediaGallerySceneTests`

![looks](screens/filtros-looks.jpg)

### Notas
> GUARDAR: esta sub-row está bem, a linha azul em cima e o ⌄ no canto.
>
> ![nota](screens/nota-sub-row.jpg)

> MUDAR: «Story order» mais discreto. (nota inventada, só para mostrar o formato)
