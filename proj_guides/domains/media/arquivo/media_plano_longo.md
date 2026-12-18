# Média de um lugar (MD) · plano final v1 (13 dez)
O plano final da Média, como se o planeamento fechasse hoje. Ganha a decisão mais recente; uma decisão que vence só em parte fica com a parte que vale (a parte e o print dizem-se em cada ecrã). Abre com Ctrl+Shift+V.
- **Lei:** `../../_4.2_TileStories_Lab/design_review/decisions/media.md` (MD-01..608; «Conjunto atual» no topo) + as linhas NB/DC/LY/OT citadas.
- **Ecrãs canónicos:** `screens/` (um print por ecrã) + `screens/screens.json` (ecrã → print, IDs, partes de outras rondas, looks, Editor). `python tools/sheet.py proj_guides/domains/media/screens/screens.json` faz a folha maqueta | Unity.
- **Histórico:** `md2_media.html` (R1..R13, doc final, MD17..MD20, looks LY-MD) + `ap1_caminho_app.html` (o caminho, dono AppShell). O estudo antigo da Fase A está em `archive/_media_faseA.md`.
- **Pacotes Unity:** `../../_6.15_Foundation_Review/plans/U-MD/` (um por bloco) + `_ledger.md` (o líder da Média). Este ficheiro substitui `U-MD_media_plano.md`.
- **Prints:** telemóvel ao alto, Premium claro, EN. Os looks e formatos (Premium/Playful × claro/escuro; tablet/deitado) ficam ligados por ecrã, nunca copiados.

## 1. Ecrãs (31)
Onze prints são novos e integrados (MD-F): md-01, 03..09, 13, 19, 27 (o md-12 fica com o print MD18: a cópia do Lab não tem item de foto alta). Juntam as linhas mais recentes que nenhum print único tinha:
- as duas filas + Panel bar (MD18);
- o caminho R na cabeça desde o 3.º nível (AP1b, NB-95);
- tipo · data na 1.ª linha do painel (NB-81, MD-554).

Os outros ecrãs ficam com o print decidido.

### Página do item (todos os tipos)
O que vale para md-03..09, 12, 13 e 27:
- **Uma página para os 7 tipos (MD-247):**
  - em cima, a cabeça (Panel bar: ✕ · título · caminho · Ecrã ‖ Parede · ⌄/‹);
  - depois a peça na moldura (`TsMediaFrame`);
  - depois as duas filas: a linha do tipo, e a barra base de 4 lugares fixos encostados à direita (Animate · Compose · On the wall · Full) (MD-475/476);
  - por fim o painel (tipo · data, título, crédito curto, texto, pontos, convites).
- **Carrossel e estado:**
  - o carrossel muda de item sem sair;
  - cada nível guarda o estado (ponto, scroll, tempo) e volta como estava (MD-516/545);
  - o ‹ volta uma página (router, NB-69/85).
- **IDs comuns:** MD-3, 22, 41, 44, 52, 53, 58, 59, 61, 62, 63, 65, 66, 71, 72, 81, 82, 84, 88, 89, 91, 95, 96, 98, 105, 111, 114, 118, 135, 136, 151, 230, 247, 272, 278, 281, 284, 304, 310, 320, 344, 346, 387, 475, 476, 477, 478, 554

### md-01 · Gallery · screen (Grid)
![md-01](../screens/md-01-gallery-s.jpg)
*The place's media in the card: Grid ‖ Timeline + the one filter Field-button, the kinds rail, the grid; no path (level 2).* **(new integrated print, MD-F)**
- **IDs:** MD-5, 16, 19, 34, 40, 51, 75, 99, 107, 108, 109, 115, 120, 127, 129, 130, 131, 133, 148, 168, 184, 186, 282, 283, 322, 323, 337, 338, 340, 388; other domains NB-95
- **Parts from other rounds:** filter bar, one line in every format/look (MD18 §3 md18_g_rec); grid, pinch 1-6, audio wide tile (LY-MD ly_gal_s_pl, ly_gal_pinch_s); kinds rail fade (R13 m16_head, MD-322); scroll: line 1 pinned under the compact strip (ly_gal_scroll_s)
- **Looks + formats:** [ly_gal_s_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_gal_s_pd.jpg) · [ly_gal_s_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_gal_s_yl.jpg) · [ly_gal_s_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_gal_s_yd.jpg) · [ly_gal_s_tp_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_gal_s_tp_pl.jpg) · [ly_gal_s_tl_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_gal_s_tl_pl.jpg) · [ly_gal_s_pl_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_gal_s_pl_pl.jpg)
- **Editor:** 1.2.12 Media kit › Gallery; 3.1.8 The wall's media; 3.3.4 Media of the place

### md-02 · Gallery · on the wall (dock)
![md-02](../screens/md-02-gallery-wall.jpg)
*The same gallery as a dock over the wall: filter + strip at rest, grid when pulled.*
- **IDs:** MD-214, 215, 235
- **Parts from other rounds:** dock strip 74 pt + filter (R10 m13_m_*, MD-214); opens taller (440 pt) with the same filter line (R11 MD-235)
- **Looks + formats:** [ly_gal_w_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_gal_w_pd.jpg) · [ly_gal_w_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_gal_w_yl.jpg) · [ly_gal_w_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_gal_w_yd.jpg) · [ly_gal_w_tp_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_gal_w_tp_pl.jpg) · [ly_gal_w_tl_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_gal_w_tl_pl.jpg) · [ly_gal_w_pl_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_gal_w_pl_pl.jpg)
- **Editor:** 1.2.12 › Gallery; 4.3 Dock height by family

### md-03 · Item · video
![md-03](../screens/md-03-item-video.jpg)
*One item page: Panel bar head with the path, the video, the segment bar, two rows (video row | common base bar), the panel with type · date first.* **(new integrated print, MD-F)**
- **IDs:** MD-10, 73, 83, 97, 231, 343; other domains NB-79, NB-81, NB-95
- **+ every item page:** see «Item page (all kinds)» below.
- **Parts from other rounds:** two rows + Panel bar (MD18 md18_rec_video); path R in the head (AP1b ap1b_head_R_child); type · date → panel 1st line (NB-81, MD-554); segment bar, label 1 s (R11 MD-231); carousel above (R6 MD-135)
- **Looks + formats:** [ly_is_video_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_video_pd.jpg) · [ly_is_video_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_video_yl.jpg) · [ly_is_video_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_video_yd.jpg) · [ly_is_video_tp_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_video_tp_pl.jpg) · [ly_is_video_tl_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_video_tl_pl.jpg) · [ly_is_video_pl_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_video_pl_pl.jpg)
- **Editor:** 1.2.12 › Item page; 5.1 a record › Chapters · Transcript

### md-04 · Item · audio
![md-04](../screens/md-04-item-audio.jpg)
*Audio = the video page; the picture is the Effect (rings + bars), an image or a carousel; «Words», never «CC».* **(new integrated print, MD-F)**
- **IDs:** MD-11, 64, 74, 92, 102, 288, 324; other domains NB-81
- **+ every item page:** see «Item page (all kinds)» below.
- **Parts from other rounds:** Effect rings + bars (R3 m6_au_playing, MD-324); rows + head (MD18 + AP1b); transcript lit line (MD-11)
- **Looks + formats:** [ly_is_audio_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_audio_pd.jpg) · [ly_is_audio_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_audio_yl.jpg) · [ly_is_audio_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_audio_yd.jpg)
- **Editor:** 5.1 › Image of the audio; 1.2.12 › Item page

### md-05 · Item · 3D
![md-05](../screens/md-05-item-3d.jpg)
*The model on the stage; the turn glyph (cube in two arrows); Parts · Tour in the kind row.* **(new integrated print, MD-F)**
- **IDs:** MD-12, 48, 56, 132, 252, 479
- **+ every item page:** see «Item page (all kinds)» below.
- **Parts from other rounds:** glyph B, rows (MD18 md18_rec_m3d, MD-479); stage options A-D: A recommended (LY-MD ly_st_*); parts list «On the model» (MD-485)
- **Looks + formats:** [ly_is_m3d_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_m3d_pd.jpg) · [ly_is_m3d_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_m3d_yl.jpg) · [ly_is_m3d_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_m3d_yd.jpg)
- **Editor:** 5.1 › 3D (entry view, size, parts, tour); 1.2.12 › Item page › Stage 3D

### md-06 · Item · 360°
![md-06](../screens/md-06-item-360.jpg)
*The 360 in a window, «Turn with the phone», views of the same group, the mini-plan cone.* **(new integrated print, MD-F)**
- **IDs:** MD-14, 254, 345
- **+ every item page:** see «Item page (all kinds)» below.
- **Parts from other rounds:** turn with the phone icon (MD-345); rows + head (MD18 + AP1b); screen print (doc final mf_it_pano_s)
- **Looks + formats:** [ly_is_pano_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_pano_pd.jpg) · [ly_is_pano_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_pano_yl.jpg) · [ly_is_pano_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_pano_yd.jpg)
- **Editor:** 5.1 › 360 (name, group, order, north, entry view)

### md-07 · Item · then and now
![md-07](../screens/md-07-item-then-now.jpg)
*Slide ‖ Fade with the years on both sides; on the wall it lays over the tiles.* **(new integrated print, MD-F)**
- **IDs:** MD-110, 216
- **+ every item page:** see «Item page (all kinds)» below.
- **Parts from other rounds:** divider with years (R1 09_then_now); screen print (doc final mf_it_then_s)
- **Looks + formats:** [ly_is_then_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_then_pd.jpg) · [ly_is_then_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_then_yl.jpg) · [ly_is_then_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_then_yd.jpg)
- **Editor:** 5.1 › Then and now

### md-08 · Item · animation
![md-08](../screens/md-08-item-animation.jpg)
*Animate in place: the first plays over the same picture, only the kind row swaps, the panel scrolls to «Watch it come alive · N».* **(new integrated print, MD-F)**
- **IDs:** MD-79, 116, 119, 138, 139, 140, 153, 154
- **+ every item page:** see «Item page (all kinds)» below.
- **Parts from other rounds:** Animate in place, list in the panel (R7 m10_a_play, MD-139/153); rows + head (MD18 + AP1b)
- **Looks + formats:** [ly_is_anim_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_anim_pd.jpg) · [ly_is_anim_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_anim_yl.jpg) · [ly_is_anim_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_anim_yd.jpg)
- **Editor:** 1.2.12 › Animation view; 5.1 an animation › Effect preset · Loops

### md-09 · Item · wide picture
![md-09](screens/md-09-item-wide.jpg)
*A wide picture fills the stage edge to edge; zoom/pan; the same rows.* **(new integrated print, MD-F)**
- **IDs:** MD-321
- **+ every item page:** see «Item page (all kinds)» below.
- **Parts from other rounds:** rows + head (MD18 md18_rec_photo); points on the picture (MD18 §5)
- **Looks + formats:** [ly_is_wide_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_wide_pd.jpg) · [ly_is_wide_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_wide_yl.jpg) · [ly_is_wide_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_wide_yd.jpg) · [ly_is_wide_tp_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_wide_tp_pl.jpg) · [ly_is_wide_tl_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_wide_tl_pl.jpg) · [ly_is_wide_pl_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_wide_pl_pl.jpg)
- **Editor:** 5.1 › Points & links

### md-10 · Dock head (every tab)
![md-10](screens/md-10-dock-head.jpg)
*The thin dock head: grip zone 12 pt, one 40 pt line; it swaps filters ↔ page commands with a 200 ms cross-fade.*
- **IDs:** MD-190, 192, 257, 264, 266, 267, 309
- **Parts from other rounds:** one line in every tab (R13 m16_head); swap 200 ms (MD-309)
- **Looks + formats:** [ly_dock_300_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_dock_300_pd.jpg) · [ly_dock_300_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_dock_300_yl.jpg) · [ly_dock_300_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_dock_300_yd.jpg)
- **Editor:** 1.2.8 Page templates › Page in a dock; 4.3 Dock height

### md-11 · Gallery · Timeline
![md-11](screens/md-11-timeline.jpg)
*The periods bar (Time domain stops and eras) with the media by date; a period's panel is the About block.*
- **IDs:** MD-6, 7, 21, 57, 93, 300, 318, 327, 349; other domains TI-06
- **Parts from other rounds:** periods = Time stops + eras (MD-327/349); period panel = About (MD-339)
- **Looks + formats:** [ly_tl_s_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_tl_s_pd.jpg) · [ly_tl_s_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_tl_s_yl.jpg) · [ly_tl_s_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_tl_s_yd.jpg)
- **Editor:** 1.2.12 › Gallery › Timeline; 8.2 Terms (eras)

### md-12 · Item · photo (tall)
![md-12](screens/md-12-item-photo.jpg)
*The base item page: a tall photo grows to the stage height, the rest filled by itself; See through, Animate, Compose, On the wall, Full. (MD18 print; head path + type · date in the panel as on md-03..09; the Lab copy has no tall-photo item, so no MD-F print.)*
- **IDs:** MD-42, 43, 60, 100, 101, 233, 253
- **+ every item page:** see «Item page (all kinds)» below.
- **Parts from other rounds:** tall frame (MD-321, R6 m9_k_tall); rows + Panel bar (MD18 md18_rec_photo); path + panel 1st line (AP1b, MD-554); credit line under the title (MD-320)
- **Looks + formats:** [ly_is_wide_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_wide_pd.jpg) · [ly_is_wide_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_wide_yl.jpg) · [ly_is_wide_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_wide_yd.jpg) · [ly_is_wide_tp_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_wide_tp_pl.jpg) · [ly_is_wide_tl_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_wide_tl_pl.jpg) · [ly_is_wide_pl_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_is_wide_pl_pl.jpg)
- **Editor:** 1.2.12 › Item page; 5.1 a record

### md-13 · Item on the wall · video
![md-13](../screens/md-13-item-wall-video.jpg)
*The video laid on the tiles; time line on the piece's edge; the capsule of commands under the piece; the dock below.* **(new integrated print, MD-F)**
- **IDs:** MD-76, 77, 171, 172, 173, 174, 176, 179, 180, 188, 189, 191, 193, 194, 195, 196, 197, 198, 200, 207, 208, 209, 210, 213, 221, 226, 227, 228, 229, 232, 234, 237, 243, 249, 301, 329
- **+ every item page:** see «Item page (all kinds)» below.
- **Parts from other rounds:** capsule 40 pt under the piece (R10/R11 MD-208/232); time line on the edge, no names (MD-231); world prints (doc final mf_*_w, ly_iw_*)
- **Looks + formats:** [ly_iw_video_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_iw_video_pd.jpg) · [ly_iw_video_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_iw_video_yl.jpg) · [ly_iw_video_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_iw_video_yd.jpg)
- **Editor:** 1.2.11 In the world; 5.1 › In the world (verb, spot)

### md-14 · Animate page
![md-14](../screens/md-14-animate.jpg)
*Animations by group: the wall first, then over the wall; the playing row marked.*
- **IDs:** MD-46, 49, 55, 68, 69, 80, 94, 117, 137, 199, 217, 218, 236, 255, 263, 265
- **Parts from other rounds:** by group A (R13 m16_ani_s, MD-263); on the wall + map (ly_ani_w, ly_ani_map)
- **Looks + formats:** [ly_ani_s_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_ani_s_pd.jpg) · [ly_ani_s_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_ani_s_yl.jpg) · [ly_ani_s_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_ani_s_yd.jpg)
- **Editor:** 1.2.12 › Animate; 5.2 Effect presets (Wall Life)

### md-15 · About in the dock (same skeleton)
![md-15](../screens/md-15-about.jpg)
*The About tab on the dock skeleton (Stories · Games the same); the item panel is «almost an About block».*
- **IDs:** MD-90, 339
- **Parts from other rounds:** About · Stories · Games on one skeleton (R13 m16_abt_w, m16_sto_w, m16_gam_w); guide in About (MD19 md19_about)
- **Looks + formats:** [ly_abt_w_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_abt_w_pd.jpg) · [ly_abt_w_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_abt_w_yl.jpg) · [ly_abt_w_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_abt_w_yd.jpg)
- **Editor:** 4.x card blocks (DC); 1.2.8 › Page in a dock

### md-16 · Points and links
![md-16](../screens/md-16-points-links.jpg)
*A point's number goes Selected and the panel goes to its entry; a point can open any show address.*
- **IDs:** MD-403, 404, 405, 406, 407, 412, 414, 415, 484, 485
- **Parts from other rounds:** one «point with link» type (MD17 md17_A, MD-403); tap → panel to the entry (MD18 §5 md18_p_rec, MD-484/485); in the world (md18_p_world)
- **Editor:** 5.1 › Points & links (N); 9.6 Broken links; 1.2.4 › Point marker

### md-17 · Not found («not there yet»)
![md-17](../screens/md-17-not-found.jpg)
*A link to a missing target opens the nearest that exists with the «Coming soon» state, calm, never blank.*
- **IDs:** MD-408, 488, 489, 490
- **Parts from other rounds:** Coming soon pill (MD18 §7 md18_nf1, MD-488/489); same in the world (md18_nf_w, MD-490)
- **Editor:** 1.2.4 › States › Empty · Coming soon

### md-18 · The path in the head (owner: AppShell)
![md-18](../../navbar/arquivo/screens/ap-04-link-page.jpg)
*The app-wide path «Home › place › … › previous» (AP domain's canonical screen; Média shows it from level 3).*
- **IDs:** MD-486, 487, 514, 539, 544; other domains NB-79, NB-80, NB-81, NB-95
- **Parts from other rounds:** path R (AP1b, NB-79..83); from level 3 only (NB-95)
- **Editor:** 1.2.4 › The path (read only)

### md-19 · Path list on a Média item
![md-19](screens/md-19-path-list.jpg)
*The list «Your path history» grows down from the item head (owner AppShell; ap-07 is the canonical, this is the Média instance).* **(new integrated print, MD-F)**
- **IDs:** MD-515, 516, 517, 518, 519, 540, 541, 542, 543; other domains NB-70, NB-92, NB-93
- **Parts from other rounds:** the head descends (MD20 md20_hist_*, MD-540); rows, words (NB-92/93); owner screen (ap-07-path-list)
- **Editor:** — (no row)

### md-20 · The Guide in Média
![md-20](../screens/md-20-guide.jpg)
*The Guide's Mini on a Média page: ‹ folds it into the Guide button, ⌃ opens the chat; showing a media lands with the gold frame.*
- **IDs:** MD-162, 177, 212, 239, 258, 259, 260, 275, 499, 500, 501, 502, 503, 504, 505, 506, 507, 508, 509, 510, 511, 512, 513, 531, 532, 533, 534, 535, 536, 537, 538; other domains DC-141, DC-192, DC-199
- **Parts from other rounds:** Mini exits ‹ ⌃ (MD20 md20_mini_*); Mini place (MD19 md19_mini_a, MD-501 [!] see conflicts); show on a tile (md19_show_tile); chat over a video (md19_chat_video)
- **Looks + formats:** [ly_gp_show_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_gp_show_pd.jpg) · [ly_gp_show_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_gp_show_yl.jpg) · [ly_gp_show_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_gp_show_yd.jpg)
- **Editor:** 7.1 › The guide's panel

### md-21 · First-time help
![md-21](../screens/md-21-first-help.jpg)
*The first visit shows a short help with a count pill; once only.*
- **IDs:** MD-240, 241, 242
- **Parts from other rounds:** help + count pill (R11 m14_help_2, MD-240..242); steps 1-4 (ly_help1..4)
- **Looks + formats:** [ly_help3_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_help3_pd.jpg) · [ly_help3_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_help3_yl.jpg) · [ly_help3_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_help3_yd.jpg) · [ly_help3_tp_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_help3_tp_pl.jpg) · [ly_help3_tl_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_help3_tl_pl.jpg) · [ly_help3_pl_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_help3_pl_pl.jpg)
- **Editor:** GuidanceCatalog (M5)

### md-22 · Filters open
![md-22](screens/md-22-filters-open.jpg)
*One panel that includes the top line: kinds, periods, order.*
- **IDs:** MD-103, 128, 134, 147, 149, 150, 166, 167, 185, 480, 481
- **Parts from other rounds:** one panel with the top line (MD18 §3, MD-481); earlier panel (R9 m12_f_open)
- **Editor:** 1.2.12 › Gallery › Filters

### md-23 · Full view and See through
![md-23](../screens/md-23-full-see-through.jpg)
*Full: the picture edge to edge with the item bar; commands fade after 2 s. See through: the ruler on the piece.*
- **IDs:** MD-251, 286
- **Parts from other rounds:** full with the item bar (MD-286); See through board (R11 m14_see_board, ly_see_w)
- **Looks + formats:** [ly_full_0_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_full_0_pd.jpg) · [ly_full_0_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_full_0_yl.jpg) · [ly_full_0_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_full_0_yd.jpg)
- **Editor:** 1.2.12 › Item page › Full screen commands

### md-24 · Media Mini (leaving while playing)
![md-24](../screens/md-24-media-mini.jpg)
*Leaving an item while it plays: the Mini holds the sound with cover and chapter; a tap reopens at the same point.*
- **IDs:** MD-23, 35, 274, 287, 389, 491
- **Parts from other rounds:** the built Mini face (MD-287/389, DC-85); Floating video = option Off (MD-274)
- **Looks + formats:** [ly_mini_a_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_mini_a_pd.jpg) · [ly_mini_a_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_mini_a_yl.jpg) · [ly_mini_a_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_mini_a_yd.jpg) · [ly_mini_a_tp_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_mini_a_tp_pl.jpg)
- **Editor:** 1.2.12 › Item page › Leaving while playing; 1.2.4 › Mini player

### md-25 · Entries into Média
![md-25](../screens/md-25-entries.jpg)
*Three decided entries: the card's Best of block, the On tap row (6 tabs + heart; On tap is its own domain), the «on the wall» pill in a text.*
- **IDs:** MD-112, 141, 142, 143, 156, 205, 206, 211, 319, 326; other domains OT-*
- **Parts from other rounds:** Best of block (LY-MD ly_best_pl, R7 m10_b_rec, MD-141/156); On tap tabs (R10 m13_ot_rec, MD-211 (OT)); picture link pill (R10 m13_lk_tap, MD-205/206)
- **Looks + formats:** [ly_best_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_best_pd.jpg) · [ly_best_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_best_yl.jpg) · [ly_best_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_best_yd.jpg) · [ly_best_tp_pl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_best_tp_pl.jpg)
- **Editor:** 5.2 Media looks › Best of; 3.3.4 › Media blocks on the card; 1.2.4 › Text link › Picture link

### md-26 · Lay it on the wall
![md-26](../screens/md-26-lay-on-wall.jpg)
*Snap with the helpers, then the victory: Premium gold seal · Playful confetti · Reduce motion still; off the wall = one question.*
- **IDs:** MD-8, 9, 45, 47, 67, 85, 86, 87, 106, 121, 122, 123, 124, 126, 144, 157, 158, 159, 160, 161, 163, 250, 270, 305, 315, 325
- **Parts from other rounds:** snap + guide (R5 m8_l_snap_pl); victory P / Y / RM (R6 m9_w_pl, m9_w_yl, m9_w_rm); off-wall question (R11 m14_off_q, ly_off_q); helpers auto with w: (MD-250); printer flight (MD-325)
- **Looks + formats:** [ly_off_q_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_off_q_pd.jpg) · [ly_off_q_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_off_q_yl.jpg) · [ly_off_q_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_off_q_yd.jpg)
- **Editor:** 1.2.5 Effects › Celebration; 1.2.11 In the world; 5.1 › In the world

### md-27 · Item on the wall · 3D
![md-27](../screens/md-27-item-wall-3d.jpg)
*The model floats over its ring on the wall; Parts · Tour in the capsule; the most different world piece.* **(new integrated print, MD-F)**
- **IDs:** MD-76, 77, 171, 172, 173, 174, 176, 179, 180, 188, 189, 191, 193, 194, 195, 196, 197, 198, 200, 207, 208, 209, 210, 213, 221, 226, 227, 228, 229, 232, 234, 237, 243, 249, 301, 329
- **+ every item page:** see «Item page (all kinds)» below.
- **Parts from other rounds:** floats over the ring (R11 m14_it_m3d_w); world print (doc final mf_it_m3d_w); glyph (MD-479)
- **Looks + formats:** [ly_iw_m3d_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_iw_m3d_pd.jpg) · [ly_iw_m3d_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_iw_m3d_yl.jpg) · [ly_iw_m3d_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_iw_m3d_yd.jpg)
- **Editor:** 5.1 › 3D › stands, size

### md-28 · The dock that shrinks
![md-28](../screens/md-28-dock-shrink.jpg)
*The dock gallery goes 4 columns → 3 → a strip as the dock gets lower; the visitor's pinch wins.*
- **IDs:** MD-248, 268, 271, 280
- **Parts from other rounds:** 440 / 300 / strip (R12 m15_low_*); pinch in both places (MD-280)
- **Looks + formats:** [ly_dock_strip_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_dock_strip_pd.jpg) · [ly_dock_strip_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_dock_strip_yl.jpg) · [ly_dock_strip_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_dock_strip_yd.jpg)
- **Editor:** 1.2.12 › Breakpoints

### md-29 · The wall playing (head line)
![md-29](../screens/md-29-wall-playing.jpg)
*An animation plays on the wall; the dock head line holds its controls.*
- **IDs:** MD-256
- **Parts from other rounds:** head line (R13 m16_wall_w, MD-256/267)
- **Looks + formats:** [ly_wall_w_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_wall_w_pd.jpg) · [ly_wall_w_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_wall_w_yl.jpg) · [ly_wall_w_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_wall_w_yd.jpg)
- **Editor:** — (no row)

### md-30 · Whole wall ★ (the zone)
![md-30](../screens/md-30-whole-wall.jpg)
*The whole wall as the city zone with every media pin and «Media · N» (oldest look: R1; a new print waits U-MD13).*
- **IDs:** MD-13, 15, 37, 39, 273
- **Parts from other rounds:** zone with pins (R1 11_wall_area, 13_area, MD-15/39/273)
- **Editor:** 3.1.8 The wall's media

### md-31 · Beside or off the wall (wall lost)
![md-31](../screens/md-31-wall-lost.jpg)
*The piece leaves the band: beside = edge guide; lost = pieces fade after 1 s, the dock rises to Half, «Point at the wall to see it there».*
- **IDs:** MD-175, 178
- **Parts from other rounds:** aside states (R10 m13_off_aside); wall lost (MD-175)
- **Looks + formats:** [ly_aside_pd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_aside_pd.jpg) · [ly_aside_yl](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_aside_yl.jpg) · [ly_aside_yd](../../../_4.2_TileStories_Lab/design_review/md2_media/ly_aside_yd.jpg)
- **Editor:** 1.2.11 › Wall lost

## 2. Quatro dimensões
### 2.1 Design · cada peça: local ou global (tab App)
Uma peça global tem um só dono, e os clientes só lhe entregam dados (templates centrais). Ecrã ↔ mundo e Média ↔ Animate ↔ About usam os mesmos esqueletos.

| Peça | Local ou global (dono) | Partilhada por |
|---|---|---|
| Cabeça fina da doca (pega 12 pt, uma linha 40 pt, troca filtros ↔ comandos 200 ms) | global · tab App 1.2.8 «Page in a dock»: `TsSheet` + `DockHeadRule`/`DockHeightRule` (Services.Ui) | Média (galeria, item, Animate), About, Stories, Games, Guia na doca |
| Barra de filtros (Grid ‖ Timeline + Field-botão + trilho de tipos) | global · 1.2.4 `TsSegmented` Compact + `TsField` modo botão + `FadeEdgeRule`; regras locais da Média (`GalleryFilterRule`, `PeriodBarRule`) | galeria no ecrã e na doca, Animate (por grupo), Timeline/By date das Histórias (U-MD5) |
| Barra do item (linha do tipo + barra base de 4 lugares fixos) | global · 1.2.8 Page templates › Item page › Item bar (MD-304); botões por tipo = `KindCommandsRule` + `CommonSlotsRule` (Média) | os 7 tipos, ecrã e mundo; as páginas cheias dos blocos do cartão (visualizador) |
| Cápsula de comandos no mundo / Separador | global · Ornament da tab App (40 pt, botões Quiet 36 pt) + papéis `--ts-glass-tab` e Separador (MD-208/232/312/395) | peças da Média no mundo, Animate na parede, cartão na parede |
| Panel bar (cima/baixo; Gradient · Opaque · Glass) | global, novo · 1.2 a partir de `TsTopBar` (MD-482); topo = corte opaco, depois rampa a 0 (NB-96/98) | cabeça do item, topo do cartão DC, cabeça da doca e das páginas cheias, barra base dos comuns |
| Chevron (Primary · Secondary) | global, novo · 1.2 (MD-483) | ⌃ do painel, ⌃/‹ do Mini do Guia (MD-531), doca, cartão |
| Marcador de ponto + lista «In this picture» | global · 1.2.4 Point marker (MD-405) + List row numerada (MD-485); dados `MediaPoint` (Média) | fotos, 3D, 360, vídeo (momento); o bloco hotspot_image do cartão (MD-414); o mostrar do Guia |
| Caminho (linha da cabeça + lista) | global · AppShell (`RouterRule`, `AppRouter`) + `Services/Runtime/Ui/Path` (`PathLineView`, `PathListView`, NB-92) | todas as páginas a partir do 3.º nível (NB-95): páginas do cartão, Média, Histórias, Jogos, Explorar |
| «Ainda não existe» (Coming soon) | global · 1.2.4 States › Empty · Coming soon (MD-489) + `ShowTargetRegistry.Nearest` (Services) | links da Média, mostrar do Guia (DC-213), links do cartão, regresso do caminho a uma página que falta |
| Mini | global · `TsMini` + `IMiniFace` (um Mini, uma face por dono) | áudio do cartão, item a tocar ao sair (MD-274), Guia dobrado (DC-85), visita guiada |
| Link com miniatura «↑ on the wall» | global · 1.2.4 Text link › Picture link (`TsPictureLink`, MD-205) | textos do About, histórias, conversa do Guia |
| Moldura dourada do mostrar | global · `TsShowFrame` (DC) | mostrar do Guia, link tocado na parede (MD-206), ponto aberto |
| Moldura da média | global · `TsMediaFrame` (DC-224) | palco do item, blocos de imagem do cartão, mosaicos da galeria |
| Barra de segmentos do tempo | regra local da Média (`SegmentBarRule`, construída); vista no U-MD7b | vídeo/áudio/animação do item; os blocos de vídeo e áudio do cartão (clientes dos leitores da Média) |
| Timeline | global · `TsTimeline` + `TimelineLaneRule` (Services.Ui, U-MD5) | galeria, bloco Histórias, By date |
| Vidros Média · Palco · Aba | tokens globais (`--ts-glass-media/stage/tab`, MD-02/312/385) | todas as peças da Média; nenhum componente afina a sua opacidade |
| Vitória do encaixe | global · papel de efeito `celebrate` (ThemeAsset, MD-315) + cues Snapped / Snap hint | Lay it on the wall, «Put it in place» (Jogos) |
| Botão Ecrã ‖ Parede | global · um só par de ícones na cabeça de todas as páginas (MD-277/284/334) | todas as páginas |
| Look «Best of» | local ao bloco Gallery do cartão (5.2), alimentado pelo `MediaHighlightsRule` (Média) | só o cartão |

### 2.2 Editor (nada muda nesta ronda; os nós por ecrã estão no §1)
```
▸ 0 · ▾ 1 App
    ▾ 1.2 Design system
        1.2.1 Theme (glass roles: media · stage · tab · separator)   1.2.4 Components (Point marker · Text link › Picture link · States › Coming soon · Mini player · The path, read only · Panel bar · Chevron)
        1.2.5 Effects › Celebration   1.2.8 Page templates (Page in a dock · Item page › Item bar)   1.2.11 In the world (Wall lost · helpers)
        1.2.12 Media kit (General rules · Gallery · Breakpoints · Item page · Animation view · Gestures, read only)
    1.3.4 Main AR screen (words: «Home»)
▾ 3 Places   3.1.8 The wall's media (This wall changes)   3.3.4 Media of the place (Media blocks on the card)
▸ 4 Card     4.3 Dock height by family · 4.6 Card controls
▾ 5 Library  5.1 All media › a record (Points & links · Linked from · In the world · 3D · 360 · Chapters · Transcript · Image of the audio · an animation › Effect preset · Loops)   5.2 Media looks (Best of · Effect presets)
▸ 7 Guide    7.1 The guide's panel
▸ 9 Checks   9.6 Broken links (warning)
```

### 2.3 Código (pastas no disco; os «novos» saem dos pacotes)
```
TileStories/Assets/Framework/
  Media/            nível 7 (TileStories.Media)
    Runtime/Data      MediaRecords · MediaKinds · MediaSets · MediaKitData
    Runtime/Rules     39 regras puras (Gallery*, Grid*, Carousel, KindCommands, CommonSlots, PointTap, SeeThrough, FullView, ItemFrame, SegmentBar, AudioPicture, AnimationView, Playback, MediaView, PartsOverlay, ModelTour, Panorama*, Backlink, LinkCheck, ZoomPan…)
    Runtime/Service   MediaService (pilha de níveis, Follow, Missing, uma reprodução), MediaState, IMediaPlayer
    Runtime/Playback  os leitores de áudio e vídeo (movidos do cartão, U-MD7a) + MediaPlayback
    Runtime/Sets      MediaFile · PlaceMediaSource · WallMediaSource      Runtime/Show  MediaShowTargets (m: d: p:)
    Runtime/Page      novo · MediaGalleryPage · MediaItemPage · MediaItemPanel · peças (U-MD4b/6b/7b/8b)
    Editor            MediaKitRows · MediaRecordRows · MediaRecordsMove · LivePlayModeMediaApplier
  Services/Runtime/Ui   Components (TsSheet, TsTopBar→Panel bar, TsMini, TsShowFrame, TsMediaFrame, TsListRow…) · Path (PathLineView, PathListView) · Show (ShowTarget, ShowTargetRegistry)
  AppShell          RouterRule · AppRouter · AppMediaHost (liga a Média ao router e ao cartão)
  Card              clientes: blocos Gallery/Video/Audio guide, PoiCardHost, CardOnWallView (a World page)
```

### 2.4 Dados (framework → app → parede → visitante)
- **Framework:** os valores por omissão do `MediaKitDefaults` e as constantes das regras (folga 3 pt, rótulo 1 s, colunas 1-6, 20 linhas do caminho).
- **App:** `Apps/<App>/Data/app/media.json` (família `app.media`), com os valores do kit para todas as paredes.
- **Parede:**
  - `media-kit.json`: o conjunto da parede e «This wall changes»;
  - `media/<id>.json`: o registo, de um só tipo para os 7, com `when` = `List<TimeTag>` do WallTime, `spot`, `world`, `points`, `chapters`, `preview`, `model`, `panorama` e `animation` (os looks vêm do Wall Life);
  - `places/<id>.json › media`: o conjunto do lugar; sem lista = o implícito (MD-302);
  - `card.json › dock.height_cm`.
- **Visitante:** só a sessão, nunca gravado. Inclui o filtro da galeria, o estado de cada nível do item e as linhas do caminho (NB-76), mais `place.last` para o ecrã ou a parede (MD-301).

## 3. Fluxos de uso
1. **Entradas (md-25 → md-01/12):** há sete portas de entrada (MD-326):
   - a barra do cartão abre a galeria All;
   - o Best of abre o item (‹ ao cartão);
   - See all abre a galeria;
   - o On tap Media abre a galeria sobre a câmara (✕ ao balão);
   - o mostrar do Guia e os links abrem o item com a moldura no pormenor (filtrado → All primeiro);
   - um pino ou ponto dourado da parede abre o item (✕ à parede);
   - a pílula «on the wall» de um texto traz a peça à frente (MD-206).
2. **Galeria (md-01/02/22/28/11):**
   - Grid ‖ Timeline;
   - o Field-botão abre um painel com tipos, períodos (as eras do Tempo) e ordem;
   - a pinça vai de 1 a 6 colunas nos dois sítios;
   - na doca, 4 → 3 colunas → fita;
   - uma lista de um só item abre-o logo (single_opens).
3. **Item (md-03..09, 12):**
   - a mesma página para os 7 tipos; só a linha do tipo muda;
   - Full (md-23), See through e Animate no sítio (md-08);
   - Compose pertence ao domínio Álbum;
   - On the wall leva ao mundo (md-13/27).
4. **Links e pontos (md-16):** tocar num ponto põe o número em Selecionado e leva o painel à entrada. Um link abre o alvo e substitui o nível de cima. As ligações de volta são calculadas, nunca guardadas.
5. **Não encontrado (md-17):** abre o mais perto que existe, com «Coming soon». É igual no ecrã e no mundo; no mundo o sítio da peça fica tracejado.
6. **Caminho (md-18/19, dono AppShell):**
   - aparece a partir do 3.º nível: «Home › lugar › … › anterior»;
   - ‹ volta uma página e devolve o estado em pausa;
   - ✕ esvazia o caminho e volta à base;
   - um toque no caminho, ou um toque longo no ‹, abre «O teu caminho».
7. **Guia (md-20):**
   - mostrar uma média = a mão faz os passos do visitante e acaba na moldura dourada; só a página onde aterra entra no caminho (NB-67);
   - o Mini do Guia: ‹ dobra-o, ⌃ abre a conversa;
   - a voz pausa a média e retoma-a no fim (MD-506).
8. **Ajuda da 1.ª vez (md-21):** uma ajuda curta com pílula de contagem, só uma vez por modelo de página (M5 `GuidanceCatalog`).
9. **Parede (md-13/26/27/29/30):**
   - On the wall: com `w:`, a peça voa para o sítio e encaixa com as ajudas automáticas (a ~10 %), seguida da vitória (Premium selo · Playful confetes · Reduzir movimento parado);
   - sem `w:`, a peça flutua;
   - a cápsula de comandos fica por baixo da peça; ✓ volta ao ecrã;
   - a parede inteira ★ = a zona com os pinos.
10. **Parede perdida e fora da parede (md-31, md-26):**
    - ao lado da parede, a guia de borda;
    - parede perdida: 1 s depois as peças esvaem-se, a doca sobe a Half e aparece «Point at the wall to see it there»; nunca volta sozinha ao ecrã;
    - fora da parede: a pergunta «You're not pointing at the wall.».

## 4. Blocos Unity (substitui `U-MD_media_plano.md`)
| Bloco | Estado (14 dez) | Pacote |
|---|---|---|
| U-MD0 spike no tablet | espera tablet (não trava) | U-MD0.md |
| U-MD1a dados · U-MD1b regras, serviço, Editor | construídos (68cfe37; 6db1b89, 2ba4ccc, 036f615) | U-MD1a_go / U-MD1b_go |
| U-MD2a controlos (motor) · U-MD2b pele | 2a construído (a081fda) · 2b go-plan pronto (porta MD-565, MD-598; MD-607/608) | U-MD2.md / U-MD2b_go |
| U-MD3a uma folha (motor) · U-MD3b pele | 3a construído (f775e94) · 3b go-plan pronto: o cartão no `TsSheet`, a doca, Sheet page, linhas 3.3.6; aba de botões e anfitrião do mundo → U-MD10 (MD-599) | U-MD3.md / U-MD3b_go |
| U-MD16a pontos e links · U-MD16b Editor | construídos (9e4fca1, d1021ca) | U-MD16a_go / 16b_go |
| U-MD4a galeria (motor) · U-MD4b pele | 4a construído (970ac03) · 4b espera o porte das eras (MD-349) | U-MD4.md |
| U-MD5a Timeline (motor) · U-MD5b pele | 5a go-plan pronto, depois do U-MD9a (MD-576, MD-600) · 5b depois do U-MD4b | U-MD5.md / U-MD5a_go |
| U-MD6a item (motor) · U-MD6b pele | construídos (de608b7; 95c1c8f, 2f44b20, 1ab4d4c) | U-MD6.md / U-MD6b_go |
| U-MD7a tempo do item (motor) · U-MD7b/7c pele | construídos (6250fb1; 94886b8, 79514e5) | U-MD7.md / U-MD7a_go / U-MD7b_go |
| U-MD8a 3D e 360 (motor) · U-MD8b pele | 8a construído (e0f3bf9) · 8b a correr: 8b-1 (mudança + 3D) → 8b-2 (360 + `start_heading`) | U-MD8.md / U-MD8b_go |
| U-MD9a Animate (motor) · U-MD9b pele | 9a go-plan pronto (motor aberto, MD-575) · 9b depois do 4b, 7b e 3b | U-MD9.md / U-MD9a_go |
| U-MD10 World page | porta: revisão do World container (MD-276); leva a aba de botões e o anfitrião do mundo (MD-599) | U-MD10.md |
| U-MD11 fora da parede | depois do U-MD10 | U-MD11.md |
| U-MD12 cartão e entradas | go-plan pronto, duas partes (entradas + Best of + `short_name`; fusões do cartão), depois do U-MD8b (MD-603) | U-MD12.md / U-MD12_go |
| U-MD13 parede inteira ★ | depois da zona do Geo; precisa de print novo | U-MD13.md |
| U-MD14 ajuda da 1.ª vez | porta M5 `GuidanceCatalog` | U-MD14.md |
| U-MD15 ronda DC | depois do U-MD10 | U-MD15.md |
| U-AP1a/b/c o caminho da app (AppShell) | construídos (00070d0, 3492475, 2d30a49) | ../U-AP1/ |

- **Próximos (MD-606):** U-MD8b-1 → U-MD8b-2 → U-MD2b → U-MD3b; U-MD12 depois do U-MD8b; U-MD9a quando o Unity estiver livre, depois U-MD5a; o porte das eras → U-MD4b → U-MD5b, U-MD9b.
- **Referência de pele:** os ecrãs deste ficheiro (`screens/`), nunca o Lab (CLAUDE.md 7; `visual-check` §1).

## 5. Conflitos encontrados e como ficaram
- **Prints of the looks round vs later decisions:** the `ly_is_*` item prints (LY-MD, 12 Dec) predate MD18 (two rows, Panel bar), AP1b (path R) and NB-81 (type · date leaves the head). → 11 new integrated prints (md-01, 03..09, 13, 19, 27; md-12 = MD18 print, no tall photo in the Lab copy); the `ly_*` prints stay linked as looks + formats.
- **NB-81 «path always» vs NB-95 «from the 3rd level» (dev 13 Dec):** NB-95 wins. The gallery (level 2) has no path; an item shows «Home › The Ribeira Palace › Media». MD-567.
- **Guide's Mini place, MD-501 (12 Dec: replaces the item bar, «as on the card») vs the card rule of 13 Dec (U-DC23 row 5.6: the bar stays, the Guide's Mini on top):** the latest wins and one rule serves the whole app. The item bar stays and the Mini sits on top of it. MD-566 [!] (rec.; he confirms at the md-20 print). **Answered 13 Dec: MD-569** (reuse the Guide/DC Mini and panels; position by space: screen page with room → above the bar, the bar stays; world/dock with little space → over the main bar; owner `GuidePanelHost`, U-MD15).
- **Point label MD-406 (MD17) → MD-484 (MD18):** no label; the number goes Selected and the panel goes to the entry.
- **Not found MD-408 → MD-488/489:** «Coming soon» in the nearest that exists; MD-409 `Nearest` stays.
- **Path forms:** MD-486 (crumb only after a link) → MD-514 (A) → MD-539 (D) → NB-79 (R, AppShell). MD-515 list → MD-540 + NB-92/93. `MediaTrailRule` (MD-521/522) never built; the router owns the path.
- **MD-550 (card step not returned) → NB-88:** the card's step returns with the line.
- **Grid pinch:** MD-271 → MD-280 (pinch in both places; the visitor's zoom wins).
- **Floating video:** MD-23 → MD-274 (the Mini by default; floating = Editor option, Off).
- **Playback move:** MD-556 → MD-563 (`ClipLengthReader` stays in the Card) + MD-564 (`QueuesAudio`).
- **Sketch defects, not decisions (MD-512):** `m15_gui_a`, `m15_gui_show`, `ly_mini_v_pl`, `ly_gp_show_pl` (two Azus, Mini over the commands). None of them is canonical. md-20 uses `md20_mini_a`, md-24 uses `ly_mini_a_pl`.
- **Path on the card (NB-89) rejected by the developer:** the card head follows the mockup (U-AP1c, NB-98). Média item heads follow the integrated prints.
- **Whole wall ★ (md-30):** the only print is R1's (`11_wall_area`, old look), and no later round redrew it. It stays canonical with a note; U-MD13 starts with a new print. MD-568.

## 6. Para o developer
1. **Look at the 11 new prints** (md-01, 03..09, 13, 19, 27; md-12 stays on the MD18 print). They join MD18 + AP1b + NB-81/95 on every item page. Recommended: approve; whatever is not commented counts as approved.
2. **The Guide's Mini on Média pages (md-20, MD-566 [!]) — answered 13 Dec, MD-569 (position by space):**
   - The 13 Dec card rule is that the bar stays and the Guide's Mini sits on top of it.
   - Recommended: the same in Média, where the item bar stays and the Mini sits on top. This replaces MD-501's «replaces the item bar».
3. **Whole wall ★ (md-30):** the only print is in the R1 look. Recommended: a new print only when U-MD13 nears (not now).
4. **The clock button on the AR screen (MD-492):** this is a study for the Time domain, with no mockup. It stays out of Média.

## 7. Do plano Unity antigo (fundido aqui, 13 dez)

### 7.1 A ordem dos blocos tal como foi planeada (o que cada bloco faz)

| Bloco | O quê | Tam. | Tipo | Depende de |
|---|---|---|---|---|
| U-MD0 · Spike no tablet | peça encaixada + aba de botões em world space: legibilidade 1-4 m, alinhamento, sol, 60 fps, teto 1+1+3+1 (MD-196) | S | spike | – (não trava) |
| U-MD1 · Dados e serviço | assembly `TileStories.Media` (nível 7, MD-314); registo inteiro em `MediaRecords.cs` (estende o do U-DC16); `PlaceMediaSet` (`places/<id>.json › media`, implícito sem lista, MD-302); `app/media.json` (`app.media`) + `media-kit.json` (`media-kit`) (MD-313); `MediaService` + `IMediaPort` (Services) + `MediaState`; `Sets/` (Place · Wall; Route · Zone planeados); `PlaybackRule` (o `CardSoundRule` movido, MD-311); `CarouselRule`, `MediaHighlightsRule`, `MediaDepthRule`, `MediaKindsRule`; `MediaRecordsMove` escrito (corre no U-MD6/7, MD-303); Editor 1.2.12 (casa), 3.1.8, 5.1, 3.3.4 | L | motor | – (U-DC16 feito) |
| U-MD2 · Tab App · controlos | papéis de vidro `--ts-glass-media` · `--ts-glass-stage` · `--ts-glass-tab` (MD-312); `TsField` modo botão; `TsSegmented` Compact; `SubRowView` (poço elevado, teclas dos períodos, 2.ª linha); `TsListRow` expanded; `TsAnimatedIcon`; ícones Compose + par Ecrã ‖ Parede; `TsPictureLink` (Components/**Type**); `TsCountdownPill`; papel de efeito `celebrate` (ThemeAsset, MD-315) + `ConfettiRule`; cues `snapped` + `snap_hint` (`design.json › cues`); `GestureMap`; `FadeEdgeRule` + `FadePainter` | L | motor + pele | A1 feito (pele: A2) |
| U-MD3 · Tab App · páginas | **uma só folha:** `SheetStopRule` desce para Services.Ui, `TsSheet` dono da cabeça fina + altura livre (`DockHeadRule`, `DockHeightRule`), `PoiCardSheetView` cliente; `PageView` + `PagePlace` (= APP A7, um só nome); Sheet page + Item page; interruptor Ecrã ‖ Parede em todas as cabeças (MD-278); `CardOnWallView` cresce para anfitrião da World page (MD-311); `TsItemBar` + `ItemBarRule`; `TsOrnament` Tab + `OrnamentAnchorRule` + `CommandRowsRule` | L | motor + pele | U-MD2 |
| U-MD16 · Pontos e links | um só tipo «ponto com link» (`MediaPoint` + rect/time, `MediaRegion : MediaPoint`), `MediaPointRule`, `BacklinkRule`, `LinkCheckRule`, `ShowTargetRegistry.Nearest`, `MediaShowTargets` (m:, d:, p:), eventos link/show declarados, RegionDrawer chaveado (16a); Editor 5.1 «Points & links» + 9.6 (16b) | M | motor + Editor | U-MD1b, U-MD2a |
| U-MD4 · Galeria (4a motor `U-MD4a_go.md`: filtro, períodos sem eras, colapso, colunas, escala, pré-visualização; 4b pele) | `MediaGalleryPage`: grelha, Field-botão + painel (tipos, When, ordem), colapso, pinça (`GridDensityRule`) nos dois sítios e escala na doca (`GridScaleRule`; o zoom do visitante manda, só fica a quebra < 280 pt, MD-280), `GalleryFilterRule`, `PeriodBarRule` | L | motor + pele | U-MD1, 2, 3 |
| U-MD5 · Timeline | `TsTimeline` + `TimelineLaneRule` (Services.Ui) para Média, bloco Stories e By date (`TimelineBlockView` passa a cliente; `TimeLoupeRule` é a lupa, não a régua); escreve `TimeState`; barra interior simples (MD-318) | M | motor + pele | U-MD4, WallTime |
| U-MD6 · Item · moldura | `MediaItemPage` + `MediaItemPanel` (blocos, pontos, convites), foto, então e agora (corre `MediaRecordsMove` para o Antes/depois), Full, See through (`SeeThroughRule`), gestos; `MediaFrame` cliente do `TsMediaFrame` (DC-224); `ZoomPanRule` passa à Média e a pinça do `ZoomPanSurface` lê o `PinchRule` (W8); `CardShowMark` segue | L | motor + pele | U-MD3, 4 |
| U-MD7 · Item · tempo | vídeo, áudio (transcrição, imagem; corre `MediaRecordsMove` para o Audio Guide), animação no sítio (`AnimationViewRule`), `SegmentBarRule` sobre o `ChapterRule`; leitores e coordenadores (`CardSoundCoordinator`, `CardAudioCoordinator`) entram no `MediaService`; Mini ao sair (`CardMiniFace`) | L | motor + pele | U-MD6 |
| U-MD8 · Item · 3D e 360 | palco 30 % (`--ts-glass-stage`), Partes, Tour, giroscópio, Step in (sobre `PanoramaViewRule`, `PanoramaGyroRule`, `ModelTurntableBlockView`) | M | motor + pele | U-MD6 |
| U-MD9 · Animate | secção + página por grupo (`AnimateGroupRule`; predefinições = looks do Wall Life, animações da parede = usos do Wall Life, MD-328), Over the wall, parede a tocar na linha da cabeça | M | motor + pele | U-MD4, 7 |
| U-MD10 · World page | **porta: revisão do World container (MD-276; a lista do que a revisão entrega abre o pacote)**; voo = `WorldFlyRule` do WC (MD-329, o `FlyToWorld` E5 não existe); voo, 4 verbos (`WorldMediaRule`), ajudas e encaixe a 10 % (`SnapAidRule`, novo no WC: `SnapRule` não existe), aba no mundo, doca, cues `snapped`/`snap_hint` disparados, vitória; o Guia dá a voz (`SnapHintVoice` = cliente do Guia; aqui só os eventos) | L | motor + pele | U-MD3, 6, revisão WC |
| U-MD11 · Fora da parede | `WallViewRule` + a pergunta, relocalizar (Fit → Float), impressora (`ScrollFlyRule`), links com miniatura (comportamento do `TsPictureLink`) | M | motor + pele | U-MD10, U-MD0 |
| U-MD12 · Cartão e entradas | Best of (look do `GalleryBlockView`, ordem MD-319), blocos «uau», entradas e origens (tabela `MediaOrigin.Kind`, MD-326), `MediaShowTargets` (regista `m:` e `p:` no `ShowTargetRegistry`) | M | motor + pele | U-MD1, 6 |
| U-MD13 · Parede inteira ★ | a zona da cidade com todos os pinos, «Media · N», «Where it was» (Media passa a referir Geo) | M | motor + pele | U-MD1, Geo |
| U-MD14 · Ajuda da 1.ª vez | grupo Page help + passos por modelo de página | S | motor + pele | M5 `GuidanceCatalog` (não existe), U-MD3 |
| U-MD15 · Ronda DC | as 6 adaptações (MD-260) + DC-16/25 (barra de 6, Sub-row Off); cada peça DC tocada listada (MD-279) | M | pele | U-MD10 |

- **12 dez (líder da Média):** U-MD1 parte-se em U-MD1a (dados, `U-MD1a_go.md`) e U-MD1b (regras, fontes, serviço, Editor); MD-330..359 têm casa (Rastreio); U-MD4 tem uma porta nova: eras no Unity (MD-349). Estado vivo: `U-MD/_ledger.md`.

### 7.2 Ordem, paralelo e portas

- Ordem: U-MD1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 10 → 11 → 12 → 13 → 14 → 15. U-MD0 corre quando houver tablet (não trava). U-MD1 e U-MD2 podem trocar (não dependem um do outro).
- U-MD3 é a base de todas as páginas (também DC, Histórias, Jogos). U-MD6 antes de U-MD7/8/10. U-MD10 antes de U-MD11 e da ronda DC.
- **Um dono do Unity de cada vez.** Ao lado: leituras, prints do Lab, pacotes.
- **Refactors primeiro, sem pontes:** `CardSoundRule` → `PlaybackRule` (U-MD1); `SheetStopRule` → Services.Ui e o cartão cliente do `TsSheet` (U-MD3, passo 1 verde antes de mexer na superfície); leitores e `ZoomPanRule` saem do Card no bloco que os usa (U-MD6/7); `MediaFrame` cliente no U-MD6; registos do Audio Guide / Antes/depois no bloco que muda a vista (MD-303); a Sub-row da Média sai da barra no U-MD15.

### 7.3 Correções (auditoria do código, 12 dez)

| # | O plano / doc dizia | O código tem | Fica |
|---|---|---|---|
| 1 | `SnapRule` existe (MD-250) | não existe (nem `SnapAidRule`, `LayOnWallFitRule`) | `SnapAidRule` novo no WC (U-MD10) |
| 2 | `ReadAlongRule` por fazer | `Services/Runtime/Rules/Voice/ReadAlongRule.cs` (+ `ReadAlongBandRule`, `ReadAlongPlaceRule`, `TsReadAlong`) | reutilizar |
| 3 | `CueRegistry` (MD-124) | `UiCueRule` + `UiCueService`; papéis `success_sound`/`success_haptic` em `EffectRoles` | cue nova = um id (U-MD2) |
| 4 | dados das cues `app/sound.json › cues[]` (MD-124) | `design.json › cues` (`UiCueSettings`) | `design.json › cues` |
| 5 | `MediaService`, `IMediaPort`, `MediaSet`, `MediaState`, `TsOrnament`, `TsItemBar`, `PageView`, `PagePlace` | não existem | novos (U-MD1, U-MD3) |
| 6 | parede `Data/media.json` (MD-32) | a família «media» já é a dos registos (`media/<id>.json`, U-DC16) | `media-kit.json` (MD-313) |
| 7 | assembly «entre Geo e Card» (MD-30) | `Media/Runtime/` só tem `Data/` (asmref → TileStories.Data); o Card não refere o Geo | `TileStories.Media` nível 7, refere Data · Services · Services.Ui · LookKit · Wall · WallTime (MD-314) |
| 8 | «4.6 Media viewer», «5.2 The presentation» (MD-31) | 4.6 = Card Controls (linha «Picture viewer · Video player»); 5.2 = Media looks (grupo «The presentation», «Picture viewer», «The video player's options») | estas linhas passam ao 1.2.12 (entradas `moved`) |
| 9 | 1.2.8 «um UXML por modelo + PageTemplate (ScriptableObject)» (coluna unity do índice) | decisão FX 2 e APP A7: C# | `PageView` + `PagePlace` em C# (Index change, U-MD3) |
| 10 | a doca = `TsSheet` + `SheetStopRule` (MD-191, 264) | duas folhas: `TsSheet` (Services) e `PoiCardSheetView` (Card, `SheetStopRule` no Card, sem `TsSheet`) | uma só folha (Dev 12 dez): U-MD3 |
| 11 | `TsPictureLink` em `Components/Text` (MD-205) | a pasta é `Components/Type/` | `Components/Type/TsPictureLink` |
| 12 | `app/effects.json › celebration` (MD-144) | não existe; efeitos = `EffectRoles` + papéis no ThemeAsset | papel `celebrate` (MD-315) |
| 13 | «nenhuma regra da Média tem teste» (doc final g) | existem `MediaRulesTests`, `AudioMediaTests`, `VideoMediaTests`, `MediaRegionsDataTests`, `MediaSourceTests`, `PanoramaBlockViewTests`, `GeneratedModelAndPanoramaTests` (Card), `CardMediaLibrary*Tests`, `PinchRuleTests`, `GlassRoleGuardTests` (Services) | guardas a manter verdes; as regras novas trazem os seus |
| 14 | OpenFromOrigin novo (MD-273) | `UiEffects.OpenFromOrigin` / `OpenFromOriginWhenLaidOut` / `CloseToOrigin` (FX) | só chamar |
| 15 | `PinchRule` = W8 por fazer | existe (`Services/Runtime/Ui/Shared/PinchRule.cs`), só o `WallPanelView` o usa; `ZoomPanSurface`/`ZoomPanRule` têm pinça própria | juntar no U-MD6 |
| 16 | `MediaFrame` cliente do `TsMediaFrame` (DC-224) | por fazer: o `TsMediaFrame` só aparece na galeria de componentes | U-MD6 |
| 17 | «Card on the wall» / World page nova | existe `Card/Runtime/OnWall/World/CardOnWallView.cs` (cliente do WC) | cresce para anfitrião da World page (U-MD3, MD-311) |
| 18 | uma reprodução de cada vez = nova (MD-27) | `CardSoundRule` + `CardSoundCoordinator` + `CardAudioCoordinator` + `MiniPlayerRule`; `PictureLuminance` (MD-04) existe | `PlaybackRule` (U-MD1) e coordenadores no `MediaService` (U-MD7); `PictureLuminance` reutilizado |
| 19 | aba e disco ⌃ em `--ts-glass-over` (MD-251, 167) | `GlassRoleGuardTests` proíbe `--ts-glass-over` como enchimento | papel `--ts-glass-tab` (MD-312); `Roles` ganha media · stage · tab |
| 20 | MD-266 todo «fora · DC» | o estado `PageControls` da cabeça é do `TsSheet` | estado da cabeça no U-MD3; o Read along fica DC |
| 21 | `SnapHintVoice` no U-MD10 | MD-123 é do Guia | U-MD10 só dá os eventos; a voz = Guia |
| 22 | `TsNavBar` passa a `Navigation/` (APP A4) | está em `Components/Nav/` | fica em `Nav/` |
| 23 | «In the world» | dois nós: 1.2.11 (app) e 2.5 (parede) | escrever sempre número + nome |
| 24 | 3.3.4 e 5.1 «the Media Library window» (coluna unity) | não existe janela; o `RegionDrawer` (3.3.6) existe | `MediaKitRows` + `RegionDrawer` (Index change) |
| 25 | `item.item_bar` em `app/media.json` (doc final f) | o 1.2.8 Item page já tem a opção (MD-247) | uma casa: `design.json › templates` (MD-304) |
| 26 | migrações dos registos num passo do migrador | o `WallDataMigrator` migra um ficheiro de cada vez, não cria ficheiros | `MediaRecordsMove` (como `WorldDocumentMove`), MD-303 |
| 27 | o item sem o ícone da parede (MD-229) | MD-278 (12 dez): o interruptor em todas as cabeças | MD-278 ganha (U-MD3) |
| 28 | U-MD1: `gallery.single_opens` On (MD-109) | MD-131 (mais recente): Off por omissão | corrigido no U-MD1 (código + linha do Editor) |
| 29 | U-MD1: `MediaPart` só com nome | Partes precisam de `nodes`, `color`, `text` (MD-12, 56) | o U-MD8 acrescenta os campos |
| 30 | «FX FlyToWorld (E5)» (MD-195) | não existe; o FX só tem efeitos de ecrã | `WorldFlyRule` do WC (MD-329, porta U-MD10) |
| 31 | régua de zoom dos períodos = nova | `TimeLoupeRule` existe mas é a lupa; `TimeStop`, `TimeHighlight.zoom`, `GalleryOrderRule`, `DepictsRule`, `TimeState` existem | reutilizar os dados do Tempo (MD-327); sem `moments[]` |
| 32 | animações com ficheiros e orçamento próprios (MD-79, 199) | Wall Life (`WallLifeDocument`, `WallLifeDirector`, `WallLifeLookRule`) + `EffectBudgetRule` | predefinições = looks, parede = usos (MD-328) |
| 33 | `CardMiniFace` livre para a face Média | editado na árvore pelo dono atual do Unity (12 dez) | U-MD7 / U-MD15 partem da versão dele |
| 34 | a zona da cidade (MD-15, 39) | o Geo só tem `WallGeoreference` + `GeoSiteHost`; `ZoneData` = secções da parede | U-MD13: só a camada da Média (`IZoneSurface`); a vista da zona é do Geo |
| 35 | `GuidanceCatalog` para a ajuda (MD-240) | não existe (M5); existem `UnpromptedRule`/`UnpromptedRegistry`, `AppUnprompted`, `TsDemoHand`, `GuideShowDirector` | U-MD14 espera o M5 |

### 7.4 Fora daqui (entregas a outros domínios)

| ID | O quê | Dono |
|---|---|---|
| 78, 105 (Compose) | a página Compose | Álbum |
| 122, 220, 238 (Games) | «Put it in place» com níveis; página do jogo | Jogos |
| 219, 238 (Stories) | a página da história no mesmo esqueleto | Histórias |
| 123, 162, 177, 239, 259 | voz do encaixe, 1.ª vez na parede, paragens da visita | Guia |
| 126, 188, 189 | docs do WC, Lugar no mundo, Zonas, `w:` com filho | WC / WM |
| 200, 211 | o 1.º toque e as abas do On tap | On tap (OT) |
| 213, 237, 193 | About na doca, Read along (o conteúdo; o estado da cabeça, MD-266, é do U-MD3) | DC |
| 228 | barra de 6, Visit no About | NB / DC |
| 170 (auditoria) | as bandas brancas fora da Média (`.ts-composed__fade`, `TsChipRow`, `TsTopBar`, `OpenSectionView`; a regra entra no U-MD2) | DC / tab App |
| 146, 165, 183, 204, 225, 245, 262 | listas «para outros domínios» | os domínios nomeados |

## Anexo · Colheita: cada ID com a sua casa (todas ticadas)
Casa = ecrã md-NN, `item` (todas as páginas do item), D:design/editor/code/data (as quatro dimensões), F:flows/formats, P:process (registo), X:<domínio> (entregue a outro domínio). Estado = viva / em parte substituída / substituída (a mais recente ganha). Fonte = a ronda e os seus prints (R0-R13 = `0x_`, `m5_`..`m16_`; MDnn = `mdnn_`; LY-MD = `ly_`; U-MD = construído). IDs 290-299 nunca foram usados.

| ✓ ID | Casa | Estado | Decisão (início) | Fonte |
|---|---|---|---|---|
| [x] MD-1 | P:process | live | Domínio Média = vistas + visualizadores + Timeline + 3D/360/zona; a organização DC-24..35  | — |
| [x] MD-2 | D:design | live | Papel novo da tab App «Media glass» `--ts-glass-media`: Premium claro 40 %, escuro 48 %, B | Dev 09 dez |
| [x] MD-3 | item | live | Nenhum visualizador com fundo preto: sai «always dark» (`media.css`, `Media.uss`, model/pa | Dev 09 dez |
| [x] MD-4 | D:design | live, partly → MD-20 | Palavras só em placas `--ts-glass-over`; Unity sobe o alfa da placa até ≥ 5:1 no pior píxe | — |
| [x] MD-5 | md-01 | live, partly → MD-51, MD-168 | Galeria com Mosaic ‖ Timeline; filtros Kind (≥ 2 tipos) + When; Timeline com ≥ 3 registos  | — |
| [x] MD-6 | md-11 | live | Uma só Timeline (elemento da tab App) para o bloco Stories, a faixa By date e a Média; fon | — |
| [x] MD-7 | md-11 | live, partly → MD-168 | Rolar a Timeline move o relógio da parede (TimeState); chip «In <ano> ×» volta a casa | — |
| [x] MD-8 | md-26 | superseded → MD-44 (depois 98, MD-229) | Visualizador: placa de baixo com Find it on the wall | — |
| [x] MD-9 | md-26 | superseded → MD-227, MD-250 | Foto «Lay it on the wall» (fade sobre a câmara no sítio da parede) | — |
| [x] MD-10 | md-03 | live, partly → MD-23, MD-73 | Vídeo: capítulos em segmentos, legendas on, ±10 s, PiP → Mini | — |
| [x] MD-11 | md-04 | live | Áudio: transcrição sincronizada (tocar salta) + capítulo com `part` acende a parede | — |
| [x] MD-12 | md-05 | live, partly → MD-48, MD-56 | 3D sobre a câmara; Rooms (dollhouse, pisos) → 360 da divisão com voo + fade | Dev 09 dez |
| [x] MD-13 | md-30 | superseded → MD-80 | 3D através do tempo: fases do modelo no relógio da parede (3 lives) | — |
| [x] MD-14 | md-06 | live | 360 em janela + giroscópio + mini-planta com cone + hotspots; Step in; planeta pequeno Off | — |
| [x] MD-15 | md-30 | live | Zona: afastar do 3D / See the area → prédios OSM, You are here, pinos de média onde foi ti | Dev 09 dez |
| [x] MD-16 | md-01 | superseded → MD-128, MD-129 | Mapa não é tipo da Sub-row (Sub-row fica Gallery | — |
| [x] MD-17 | D:data | live, partly → MD-56, MD-80 | Dados novos: registo `spot`, `transcript`; `model_3d.rooms[]`, `phases[]`; `panorama_360.r | — |
| [x] MD-18 | D:code | superseded → MD-30 | (Dev 09 dez: sim, domínio próprio) Código: casa própria `Framework/Media/Runtime/` (MediaV | — |
| [x] MD-19 | md-01 | live, partly → MD-56 | Lugar pobre: sem Timeline com < 3 datados; sem Rooms sem divisões; sem See the area sem ge | — |
| [x] MD-20 | D:design | live | Placas por trás das palavras = Panel glass 82 % (Premium claro); o Media glass fica 40 % | R1 · 0x_* |
| [x] MD-21 | md-11 | live | Timeline: só a faixa na linha do agora abre a sua média; as outras são uma linha «ano | R1 · 0x_* |
| [x] MD-22 | item | live, partly → MD-252 | Palcos sobre a câmara (3D, janela 360, zona, áudio, Lay it on the wall) sem Media glass; o | R1 · 0x_* |
| [x] MD-23 | md-24 | live | O vídeo que fica pequeno flutua à direita por baixo da pesquisa (pausa, progresso, ✕), nun | R1 · 0x_* |
| [x] MD-24 | D:design | live | Média = domínio próprio com «esqueleto» pronto a usar, como o world container: tokens + co | R0 · m3_* |
| [x] MD-25 | D:design | live | Matriz anfitriões × sujeitos: anfitriões = cartão (inteiro, meio, Mini), tablet, parede, O | R0 · m3_* |
| [x] MD-26 | D:design | live, partly → MD-244 | Tab App 1.2.12 «Media kit»: regras gerais, Apresentações (Na folha | R0 · m3_* |
| [x] MD-27 | D:code | live | Um só `MediaService` (Open | R0 · m3_* |
| [x] MD-28 | D:code | live | Contrato do cliente: o sujeito entrega um `MediaSet {subject, items[], stages, axis}`; o a | R0 · m3_* |
| [x] MD-29 | D:code | live | Matriz: piloto = coluna «um lugar» + parede inteira × parede; percurso, zona e página da p | R0 · m3_* |
| [x] MD-30 | D:code | live | Código: `Framework/Media/Runtime/` (assembly própria entre Geo e Card) + `IMediaPort` em S | R0 · m3_* |
| [x] MD-31 | D:editor | live | (Dev 09 dez ✅ juntar 4.6 + 5.2 no 1.2.12: esqueletos/templates num sítio, clientes instanc | R0 · m3_* |
| [x] MD-32 | D:data | live | Dados: `app/media.json` (novo) + parede `Data/media.json` (só mudanças); conjuntos no fich | R0 · m3_* |
| [x] MD-33 | F:formats | live | Tablet: o visualizador abre num painel central a 60 % de largura com Media glass à volta ( | R0 · m3_* |
| [x] MD-34 | md-01 | superseded → MD-129, MD-248 | Cartão a meio = faixa da galeria + Sub-row compacta em chips; sem filtros nem Mosaic ‖ Tim | R1 · m4_* |
| [x] MD-35 | md-24 | live | Fechar o visualizador com áudio a tocar → o Mini mostra capa, capítulo, ▶‖ e progresso; um | R1 · m4_* |
| [x] MD-36 | F:flows | superseded → MD-129, MD-211 | Da Sub-row do On tap, uma vista (ex.: janela 360) abre por baixo do painel sem sair do On  | R1 · m4_* |
| [x] MD-37 | md-30 | superseded → MD-216, MD-235 | Na parede, o 3D fica de pé e os pinos de média pousam nos azulejos onde cada foto foi tira | R1 · m4_* |
| [x] MD-38 | D:design | live | Sujeitos planeados (percurso, zona, Timeline da parede inteira) só no Editor e nos dados;  | R1 · m4_* |
| [x] MD-39 | md-30 | live | Parede inteira × parede (★) = a zona da cidade com todos os pinos de média e um botão «Med | R1 · m4_* |
| [x] MD-40 | md-01 | superseded → MD-51 → MD-168, MD-184 | Cabeça da galeria mais simples: linha de cima = interruptor de vista (Mosaico/«Grid»? ‖ Ti | Dev 09 dez |
| [x] MD-41 | item | live, partly → MD-95, MD-229, MD-247 | Um só modelo de página para todos os visualizadores (foto, vídeo, áudio, antes e agora, 3D | R1 · 0x_* |
| [x] MD-42 | md-12 | live, partly → MD-247 | Foto: a moldura segue a forma da imagem (larga = largura toda, ao alto = mais alta); zoom  | R1 · 0x_* |
| [x] MD-43 | md-12 | live | Painel de descrição = «artigo de revista»: pega em cima para mudar a altura, ⌄ para colaps | R1 · 0x_* |
| [x] MD-44 | item | live, partly → MD-229 | Saem os 4 botões do visualizador (On the wall, in time, Where it was, Ask Azu): «ver na pa | R1 · 0x_* |
| [x] MD-45 | md-26 | superseded → MD-227, MD-250 | «Lay it on the wall» = esqueleto/template como o world container: guia até ao sítio (brilh | R1 · 0x_* |
| [x] MD-46 | md-14 | superseded → MD-79 | Tipo de média novo «Efeitos e animações» (edifício ganha vida: janelas, luzes; simulação d | R1 · 0x_* |
| [x] MD-47 | md-26 | superseded → MD-216, MD-227 | 3D sobre a câmara usa o esqueleto «Lay it on the wall» (navegação igual em toda a app) | R1 · 0x_* |
| [x] MD-48 | md-05 | live | 3D «Partes» flexíveis (torres, entrada, claustro, telhado; numa praça = edifícios), nunca  | R1 · 0x_* |
| [x] MD-49 | md-14 | superseded → MD-80 | 3D: simulações e versões (três vidas, construção, terramoto, afastar para o contexto, esti | R1 · 0x_* |
| [x] MD-50 | P:process | live | Uma página viva por domínio: editar a página MD2 no sítio, sem perder as imagens atuais, j | Dev 09 dez |
| [x] MD-51 | md-01 | live, partly → MD-155, MD-184 | Cabeça da galeria = A, palavra «Grid»: tipos e ordem no botão de filtros; tocar um período | R2 · m5_* |
| [x] MD-52 | item | superseded → MD-98, MD-247 | Controlos próprios de cada tipo numa placa entre a moldura e o painel; faixa de miniaturas | R2 · m5_* |
| [x] MD-53 | item | live, partly → MD-80 | «in time» → os períodos da galeria; «Where it was» → recuar no 3D / pino na zona | R2 · m5_* |
| [x] MD-54 | F:flows | live, partly → MD-121, MD-227 | «Lay it on the wall» = 3 passos (guiar → alvo → pousado); contrato `{content, anchor, size | R2 · m5_* |
| [x] MD-55 | md-14 | superseded → MD-79 | Efeito = um tipo de média (parte, clip/shader/anim, estilos, versão calma); toca sempre no | R2 · m5_* |
| [x] MD-56 | md-05 | live, partly → MD-80 | 3D `parts[] {nodes, color, text, opens}` e `versions[] {kind, ref}` substituem `rooms[]` e | R2 · m5_* |
| [x] MD-57 | md-11 | superseded → MD-75 → MD-185 | Pontos da barra de períodos com os 4 estados da tab App (normal | R2 · m5_* |
| [x] MD-58 | item | superseded → MD-95, MD-229 | Cabeça das páginas de média: ✕ sempre à esquerda, ⌄/‹ à direita; «ver na parede» = um só b | R2 · m5_* |
| [x] MD-59 | item | live, partly → MD-247 | Botão Guia nas páginas de média = o Botão avatar CTA da tab App (DC-57/64); a flutuar = só | R2 · m5_* |
| [x] MD-60 | md-12 | live | Visualizador como um bom programa de imagens: arrastar passa, pinça faz zoom, duplo toque | R2 · m5_* |
| [x] MD-61 | item | superseded → MD-71 | Duas camadas sincronizadas: média em baixo, painel de descrição por cima; painel recolhido | R2 · m5_* |
| [x] MD-62 | item | live, partly → MD-247, MD-253 | Componente [média + comandos]: os comandos sempre logo abaixo da média, colados (miniatura | R2 · m5_* |
| [x] MD-63 | item | superseded → MD-73 | Vídeo tipo YouTube: progresso na borda de baixo do vídeo com capítulos marcados, tempos po | R2 · m5_* |
| [x] MD-64 | md-04 | live, partly → MD-102 | Áudio = exatamente o vídeo; só muda a imagem: o autor escolhe imagem, carrossel ou efeito  | R2 · m5_* |
| [x] MD-65 | item | live | Faixa de miniaturas: as pontas desvanecem quando há mais para os lados | R2 · m5_* |
| [x] MD-66 | item | live, partly → MD-72, MD-251 | Ecrã inteiro (⤢) e «na parede»: os comandos aparecem 1-3 s, desvanecem e fica um ⌃ para os | R2 · m5_* |
| [x] MD-67 | md-26 | superseded → MD-226, MD-227 | «Lay it on the wall» = estudo fundo, talvez a página mais rica da app: fluxos de entrada;  | R2 · m5_* |
| [x] MD-68 | md-14 | live, partly → MD-79, MD-199, MD-255, MD | Animações = página própria com a estrutura comum ([média + comandos] + painel); várias por | R2 · m5_* |
| [x] MD-69 | md-14 | superseded → MD-80 | «Versions» do 3D funde-se com Animações? (versões, simulações, através do tempo, estilos = | R2 · m5_* |
| [x] MD-70 | P:process | superseded → MD-273 (MD4 junta-se no doc | MD4 só se junta depois de a MD2 estar consolidada; não a ler ainda | Dev 09 dez |
| [x] MD-71 | item | live | Painel da página de média: 1 toque por mudança (repartido | R3 · m6_* |
| [x] MD-72 | item | live | Ecrã inteiro: comandos à vista 2 s (1-3 s em 1.2.12), depois só ⌃; o Botão avatar desvanec | R3 · m6_* |
| [x] MD-73 | md-03 | live | Vídeo: progresso na borda de baixo com capítulos, tempos por baixo; linha 1× | R3 · m6_* |
| [x] MD-74 | md-04 | superseded → MD-102 | Imagem do áudio = Auto (≥ 2 imagens carrossel, 1 imagem, 0 «a tocar»); o autor pode forçar | R3 · m6_* |
| [x] MD-75 | md-01 | live, partly → MD-168, MD-185 | Pontos dos períodos com os tokens do iconButton (normal | R3 · m6_* |
| [x] MD-76 | md-13 | superseded → MD-84 → MD-229, MD-230 | Dois botões de parede: o ícone da cabeça (todas as páginas) põe a página inteira de pé no  | R3 · m6_* |
| [x] MD-77 | md-13 | superseded → MD-229, MD-251 | Nos azulejos: [média + comandos] colados por baixo da peça, desvanecem em 2 s → ⌃; o paine | R3 · m6_* |
| [x] MD-78 | X:Album | live | «Compose» (stickers, texto, desenho, eu num poster) é do domínio Álbum; «Share» passa ao 1 | R3 · m6_* |
| [x] MD-79 | md-08 | live | Animação = registo de média `kind:"animation"` com base (região da parede | R3 · m6_* |
| [x] MD-80 | md-14 | live | «Versions» do 3D funde-se nas Animações (chip «Animations» = a página filtrada ao modelo); | R3 · m6_* |
| [x] MD-81 | item | live, partly → MD-114, MD-136 | Pilha de páginas: ‹ recua um nível, migalha diz onde estás (3D › Animações › O terramoto › | R3 · m6_* |
| [x] MD-82 | item | live | Páginas internas: o chevron da cabeça aponta para a esquerda (‹ = recuar), nunca ⌄ (minimi | R3 · m6_* |
| [x] MD-83 | md-03 | live | A linha do tempo do vídeo mostra os intervalos dos capítulos/secções | R3 · m6_* |
| [x] MD-84 | item | live, partly → MD-229, MD-230 | O CTA sai do botão da cabeça (cartão no tablet no mundo) e passa para «Lay it on the wall» | R3 · m6_* |
| [x] MD-85 | md-26 | live, partly → MD-121, MD-227, MD-250 | «Lay it on the wall» com 2 modos: (a) Jogo: a média fica parada ao centro e o visitante ap | R3 · m6_* |
| [x] MD-86 | md-26 | superseded → MD-105, MD-114 | Composição de páginas: média (opcionalmente dentro de Animações) → Lay it on the wall → wo | R3 · m6_* |
| [x] MD-87 | md-26 | superseded → MD-126 | Depois deste estudo, melhorar os docs do world container com estas ajudas (MD-85) | R3 · m6_* |
| [x] MD-88 | item | superseded → MD-96 | Painel de descrição: o chevron mais para o canto de cima à direita | R3 · m6_* |
| [x] MD-89 | item | superseded → MD-98 | Comandos de cada média: estudar a organização das opções (galeria, Lay it on the wall, Ani | R3 · m6_* |
| [x] MD-90 | md-15 | superseded → MD-101 | Painel de descrição = quase um bloco «About» composto (tipo revista online), organizado co | R3 · m6_* |
| [x] MD-91 | item | superseded → MD-100 | Gestos: depois do zoom, como mover? (1 dedo arrasta e no limite passa à seguinte, ou 2 ded | R3 · m6_* |
| [x] MD-92 | md-04 | superseded → MD-102 | Imagem do áudio: A/B/C são níveis no Editor (nada = efeito «a tocar» por omissão; imagem;  | R3 · m6_* |
| [x] MD-93 | md-11 | superseded → MD-103 | Períodos: com um intervalo escolhido, «All» continua lá a cinzento (um toque volta a All); | R3 · m6_* |
| [x] MD-94 | md-14 | superseded → MD-115 | Botão «Animações» também na cabeça da galeria? | R3 · m6_* |
| [x] MD-95 | item | live, partly → MD-226, MD-229 | Todas as páginas de média são internas: ✕ à esquerda, ‹ à direita; ícone da parede na face | R4 · m7_* |
| [x] MD-96 | item | live | Chevron S (36) do painel no canto de cima à direita; pega ao centro; título com a largura  | R4 · m7_* |
| [x] MD-97 | md-03 | live | Barra do vídeo = um segmento por capítulo (3 px de folga, o atual mais alto), nomes por ba | R4 · m7_* |
| [x] MD-98 | item | live, partly → MD-253, MD-254 | Comandos em duas linhas: a do tipo em cima; a comum em baixo (info à esquerda; Animate | R4 · m7_* |
| [x] MD-99 | md-01 | live, partly → MD-129, MD-131 | Animações sem botão na cabeça da galeria: tipo «Animations» nos filtros + chip na Sub-row | R4 · m7_* |
| [x] MD-100 | md-12 | live | Gestos como no Fotos: com zoom, 1 ou 2 dedos movem; na borda resiste e depois passa à segu | R4 · m7_* |
| [x] MD-101 | md-12 | live, partly → MD-136 | Painel de descrição = blocos do cartão ordenados pelo autor (Lede | R4 · m7_* |
| [x] MD-102 | md-04 | live | Imagem do áudio = Efeito (por omissão) | R4 · m7_* |
| [x] MD-103 | md-22 | live | Períodos = pontos (paragens) + intervalos (eras); com escolha, All fica a cinzento normal; | R4 · m7_* |
| [x] MD-104 | F:flows | live, partly → MD-121, MD-227, MD-270 | Lay it on the wall: registo Off | R4 · m7_* |
| [x] MD-105 | item | live, partly → MD-243 | Composição: Média → (Animações) → Lay it on the wall → world container; Animate toca sobre | R4 · m7_* |
| [x] MD-106 | md-26 | superseded → MD-126 | Os docs do world container recebem a lista MD-87 da página na ronda WC | R4 · m7_* |
| [x] MD-107 | md-01 | live | Estrutura: uma página da Média (a secção do cartão = a galeria de tudo, grelha mista, Grid | R5 · m8_* |
| [x] MD-108 | md-01 | superseded → MD-129, MD-131 | Sub-row fica (como as outras secções; pedido dele): Gallery | R5 · m8_* |
| [x] MD-109 | md-01 | live | Por lugar: fotos 5-30, vídeo 0-3, áudio 0-3, antes e agora 0-3, animações 0-5 = coleções ( | R5 · m8_* |
| [x] MD-110 | md-07 | live | Antes e agora = uma foto com «agora» (outra foto ou a parede), uma vez na grelha (mosaico  | R5 · m8_* |
| [x] MD-111 | item | live, partly → MD-247 | Carrossel do item = a lista da galeria ao abrir (com o filtro); de fora da galeria (bloco, | R5 · m8_* |
| [x] MD-112 | md-25 | live, partly → MD-143, MD-211 | Entradas: botão Média → galeria All; bloco → item (‹ volta ao bloco); guia `show` m:/d:/p: | R5 · m8_* |
| [x] MD-113 | D:data | live | Grafo: Lugar 1:1 conjunto; conjunto N:N registo (casa = 1); registo 1:N pormenor, 1:N bloc | R5 · m8_* |
| [x] MD-114 | item | live, partly → MD-226 | Profundidade: máx. 4 níveis (Galeria › Item › Lay it on the wall › Compose); Animate não e | R5 · m8_* |
| [x] MD-115 | md-01 | live, partly → MD-129 | Animações: tipo nos filtros da galeria + botão normal da Sub-row, nunca na cabeça da galer | R5 · m8_* |
| [x] MD-116 | md-08 | live, partly → MD-139, MD-140 | Animate numa foto com animações = no sítio: a moldura anima a mesma foto, a 1.ª (ordem do  | R5 · m8_* |
| [x] MD-117 | md-14 | superseded → MD-139 | Várias animações: chips na própria página e «Animate | R5 · m8_* |
| [x] MD-118 | item | live | Blocos de convite no painel About, automáticos (o autor reordena ou esconde): «This pictur | R5 · m8_* |
| [x] MD-119 | md-08 | live, partly → MD-140, MD-230 | Animação: comandos ❚❚ | R5 · m8_* |
| [x] MD-120 | md-01 | live, partly → MD-134, MD-185 | Períodos V1: as eras numa linha de cabeçalho mais escura (a escolhida azul cheio, acesa na | R5 · m8_* |
| [x] MD-121 | md-26 | live | Lay it on the wall a partir da Média = Visita com todas as ajudas; encaixa quando ~10 % da | R5 · m8_* |
| [x] MD-122 | md-26 | live | Jogo com 3 níveis: Fácil (moldura desde o início + ajuste automático) | R5 · m8_* |
| [x] MD-123 | md-26 | live | O Guia é a interface do encaixe: o Azu (Botão avatar, um só Azu) diz em voz e balão a pist | R5 · m8_* |
| [x] MD-124 | md-26 | live, partly → MD-144 | Encaixe sem olhar: um toque leve (háptico Success) + som suave; pista = Selection tick; fa | R5 · m8_* |
| [x] MD-125 | D:design | live, partly → MD-244 | Esqueletos globais: (a) Media page e Media gallery (1.2.8), Thumbnail strip com marcas de  | R5 · m8_* |
| [x] MD-126 | md-26 | live | Os docs do world container (MD-87/106) recebem a lista corrigida: moldura = TsShowFrame; V | R5 · m8_* |
| [x] MD-127 | md-01 | live, partly → MD-150, MD-168, MD-184, M | Barra de filtros da galeria = UM componente no aspeto da Sub-row (V-A): linha 1 numa placa | R6 · m9_* |
| [x] MD-128 | md-22 | live, partly → MD-168 | Tipos na barra = coluna ícone + palavra (o estilo da Sub-row), pela ordem «uau» 3D | R6 · m9_* |
| [x] MD-129 | md-01 | live | Sai a Sub-row da Média no cartão e no On tap (duplicava os tipos da barra); fica opção do  | R6 · m9_* |
| [x] MD-130 | md-01 | live, partly → MD-168 | Ao rolar a grelha a barra colapsa sozinha: só a linha 1 fica fixa no topo (com o filtro at | R6 · m9_* |
| [x] MD-131 | md-01 | live | Animations é só um filtro; cada tipo = a mesma grelha filtrada (3D, 360 e vídeos também);  | R6 · m9_* |
| [x] MD-132 | md-05 | live | 3D e 360 «quase sempre um só»: não muda a estrutura; abrem como os outros, na vista de ent | R6 · m9_* |
| [x] MD-133 | md-01 | live | Pinça na galeria = densidade da grelha: 1 | R6 · m9_* |
| [x] MD-134 | md-22 | live | Períodos: V1 cabeçalho (por omissão) e V2 separadores ficam os dois como opção do Editor,  | R6 · m9_* |
| [x] MD-135 | item | superseded → MD-247 | Página do item = C2 «carrossel em cima»: cabeça | R6 · m9_* |
| [x] MD-136 | item | live, partly → MD-247, MD-272 | Sem botão Filters nem barra de migalhas na página do item: o subtítulo da cabeça diz a lis | R6 · m9_* |
| [x] MD-137 | md-14 | live | Ícone Animate novo = bola a saltar numa moldura de filme (6 fotogramas, 0,9 s, 2 voltas e  | R6 · m9_* |
| [x] MD-138 | md-08 | live | Lista das animações no painel: título «Watch it come alive | R6 · m9_* |
| [x] MD-139 | md-08 | live | Animate (estrutura dele): a mesma página do item; só a linha do tipo troca para os comando | R6 · m9_* |
| [x] MD-140 | md-08 | live | Repetir: por predefinição do efeito (ambiente repete: luzes, água; história toca 1× e acab | R6 · m9_* |
| [x] MD-141 | md-25 | live, partly → MD-156 | Bloco «Media» no cartão = o bloco Gallery que já existe com um look novo «Best of»: 1 gran | R6 · m9_* |
| [x] MD-142 | md-25 | live | Mais blocos «uau» no cartão: no máximo 1 extra (ex.: «Comes alive | R6 · m9_* |
| [x] MD-143 | md-25 | live, partly → MD-211 | Entradas (grafo atualizado): On tap «About» → cartão (com o bloco Media); On tap «Media» → | R6 · m9_* |
| [x] MD-144 | md-26 | live | Vitória do encaixe: Premium = selo dourado que se desenha à volta da peça + um brilho que  | R6 · m9_* |
| [x] MD-145 | D:design | live | Templates globais (revisão): Filter bar = variante do SubRowView na tab App (1.2.4), també | R6 · m9_* |
| [x] MD-146 | X:other | live, partly → MD-211 | Para outros domínios (linhas, não feitas aqui): On tap (OT) tira a Sub-row da Média e liga | R6 · m9_* |
| [x] MD-147 | md-22 | live | Períodos no painel: o momento que abre uma 2.ª linha = ponto CTA dourado + chevron (⌄ fech | R7 · m10_* |
| [x] MD-148 | md-01 | live, partly → MD-166 | Períodos + momentos = um só bloco «When» no aspeto da Sub-row dentro do painel: cantos red | R7 · m10_* |
| [x] MD-149 | md-22 | live, partly → MD-168 | Tocar «All» também abre o painel; no painel «All» é o 1.º do trilho de tipos (Selected) →  | R7 · m10_* |
| [x] MD-150 | md-22 | live | Painel de filtros: recomendado A2 = linha 1 (Grid ‖ Timeline | R7 · m10_* |
| [x] MD-151 | item | live, partly → MD-247 | Página do item C2 = UM painel: a faixa do carrossel com os cantos de baixo retos, colada a | R7 · m10_* |
| [x] MD-152 | P:process | live | A banda branca por cima do Azu na C2 (R6) era o `.m6-fade` da maqueta: um gradiente branco | R7 · m10_* |
| [x] MD-153 | md-08 | live | Animate: tocar rola o painel de descrição até à lista (mola 300 ms; Reduzir movimento = sa | R7 · m10_* |
| [x] MD-154 | md-08 | live | Cada linha da lista colapsada: pré-visualização | R7 · m10_* |
| [x] MD-155 | D:design | live | Comandos e trilho de tipos usam só os 4 estados globais da tab App: Normal | R7 · m10_* |
| [x] MD-156 | md-25 | live | Bloco «Media» Best of que convida (look do bloco Gallery): frase «Discover every video, an | R7 · m10_* |
| [x] MD-157 | md-26 | superseded → MD-226, MD-229 | «Lay it on the wall» = a 2.ª página do item, na RA; recomendado «Ornamento + doca»: a imag | R7 · m10_* |
| [x] MD-158 | md-26 | superseded → MD-197 → MD-208 → MD-251 | Comandos na RA: ornamento (Animate | R7 · m10_* |
| [x] MD-159 | md-26 | superseded → MD-191, MD-229 | Doca de descrição: ~3 cm (180 pt) em ecrã, no encaixe sobe com a frase «That's exactly whe | R7 · m10_* |
| [x] MD-160 | md-26 | superseded → MD-247, MD-250 | Item a item sem sair: ‹ › na doca ou deslizar na doca; só os registos com lugar na parede  | R7 · m10_* |
| [x] MD-161 | md-26 | live, partly → MD-221, MD-243 | Sair: ✕ ou ‹ = a imagem levanta-se dos azulejos e volta à moldura da página do item (300 m | R7 · m10_* |
| [x] MD-162 | md-20 | live | O Guia = voz do world container: no encaixe o Azu diz a frase da doca (uma vez, voz + lege | R7 · m10_* |
| [x] MD-163 | md-26 | superseded → MD-226 (registo das opções) | Configurações analisadas: B doca com os comandos dentro (calma, mas os comandos longe da i | R7 · m10_* |
| [x] MD-164 | D:design | live, partly → MD-191, MD-226 | Esqueletos globais: «On the wall layout» do Page template Media page (1.2.8) sobre o world | R7 · m10_* |
| [x] MD-165 | X:other | live, partly → MD-251 | Para outros domínios (linhas, não feitas aqui): world container (WC) recebe o ornamento an | R7 · m10_* |
| [x] MD-166 | md-22 | live | Bloco When = elevado por omissão: a linha elevada da Sub-row da tab App (OT-71/77): face ` | R8 · m11_* |
| [x] MD-167 | md-22 | live | 2.ª linha de um momento (1755 aberto): a mesma linha elevada, 4 cantos redondos; o ⌃ num d | R8 · m11_* |
| [x] MD-168 | md-01 | live | Um só controlo de filtros: linha 1 = Grid ‖ Timeline + o Field da tab App (forma de pesqui | R8 · m11_* |
| [x] MD-169 | D:design | live | Botões: só os 4 estados da tab App (`TsIconButton` kind glass/cta × state selected, `Butto | R8 · m11_* |
| [x] MD-170 | D:design | live | Banda branca (regra da tab App): um desvanecer só na borda real de quem rola (`FadePainter | R8 · m11_* |
| [x] MD-171 | md-13 | live, partly → MD-226, MD-229 | Um só modo na parede: «On the wall» (CTA) leva o bloco à vista do cartão para a parede; sa | R8 · m11_* |
| [x] MD-172 | md-13 | superseded → MD-226, MD-228 | Configuração A «A parede é o palco, o cartão é a doca»: a doca = a própria folha do cartão | R8 · m11_* |
| [x] MD-173 | md-13 | live | Forma de cada bloco na parede: herói = imagem pousada no sítio + See through; About/revist | R8 · m11_* |
| [x] MD-174 | md-13 | live, partly → MD-251, MD-267 | Comandos na parede: os da peça num ornamento preso a ela (MD-158: 4 s, depois só o CTA); o | R8 · m11_* |
| [x] MD-175 | md-31 | superseded → MD-207 → MD-234 | Parede perdida: 1 s depois as peças esvaem-se (HIG); a última imagem fica desfocada; a doc | R8 · m11_* |
| [x] MD-176 | md-13 | live, partly → MD-228 | Entradas do modo: cabeçalho do cartão (o botão), item da Média (On the wall), On tap «On t | R8 · m11_* |
| [x] MD-177 | md-20 | live | Os tours ensinam o modo: na 1.ª vez na parede o Azu diz 3 frases com a mão (`TsDemoHand`): | R8 · m11_* |
| [x] MD-178 | md-31 | superseded → MD-226 (registo das opções) | Configurações analisadas: B tablet no mundo (o Parede de hoje: texto em perspetiva, encolh | R8 · m11_* |
| [x] MD-179 | md-13 | live, partly → MD-226, MD-227 | Migração (com o OK dele): botão Ecrã/Parede do cabeçalho → um só «On the wall» (CTA; «no e | R8 · m11_* |
| [x] MD-180 | md-13 | live | Caminho Unity: doca = `SheetStopRule` + `CardBoxRule` (existem) + stop peek3cm; marcas = ` | R8 · m11_* |
| [x] MD-181 | P:process | live | Pesquisa de referência (MD11): Apple HIG AR/Ornaments/Windows/Spatial layout, ARCore UI/UX | R8 · m11_* |
| [x] MD-182 | D:design | live, partly → MD-226, MD-227 | Esqueletos globais: «Card on the wall» = template da tab App (1.2.8) sobre o world contain | R8 · m11_* |
| [x] MD-183 | X:other | live, partly → MD-226 | Para outros domínios (linhas, não feitas aqui): DC/WP o botão único e a migração (MD-179)  | R8 · m11_* |
| [x] MD-184 | md-01 | live | Filtros = UM botão: o Field inteiro (texto + ícone) é o alvo e mostra o estado: premido =  | R9 · m12_* |
| [x] MD-185 | md-22 | live | Períodos tocáveis numa só linha: cada era = tecla elevada (face `--ts-action-button`, luz  | R9 · m12_* |
| [x] MD-186 | md-01 | live | Playful: Grid ‖ Timeline = o Segmented da tab App na forma compacta: uma linha, dois ícone | R9 · m12_* |
| [x] MD-187 | D:design | live | Os 4 estados: confirmado outra vez, sem estudo novo: só `TsIconButton` kind × state da tab | R9 · m12_* |
| [x] MD-188 | md-13 | live | «Lugar no mundo» (pai novo, um por lugar) junta tudo o que o lugar põe na parede: 1 Identi | R9 · m12_* |
| [x] MD-189 | md-13 | live | Árvore da parede: Parede no mundo (1 âncora, `WorldLayer`, 1 passe por frame) → Camada da  | R9 · m12_* |
| [x] MD-190 | md-10 | superseded → MD-226, MD-228, MD-264 | A doca = «Página em doca» (template da tab App 1.2.8, para todos os blocos e domínios): li | R9 · m12_* |
| [x] MD-191 | md-13 | live | Altura livre: arrastar a pega muda a altura sem degraus entre 3 cm e meio ecrã; a doca lem | R9 · m12_* |
| [x] MD-192 | md-10 | superseded → MD-228 | Abas ao rolar para baixo: a fila encolhe para uma linha fina só com os nomes (30 pt; o Bot | R9 · m12_* |
| [x] MD-193 | md-13 | live, partly → MD-266 | Ler sozinho: ▶ no topo do corpo; a tocar, o texto rola ao ritmo de leitura (palavras/min d | R9 · m12_* |
| [x] MD-194 | md-13 | live | Cada bloco decide o que vai à parede e a altura da doca: About 4,5 cm (herói encaixado + i | R9 · m12_* |
| [x] MD-195 | md-13 | live | A doca como impressora: ao rolar, quando o texto chega a uma imagem do bloco, ela sai pela | R9 · m12_* |
| [x] MD-196 | md-13 | live | Cada domínio dá a forma das suas médias no mundo com 4 verbos da tab App: Encaixar (no `w: | R9 · m12_* |
| [x] MD-197 | md-13 | superseded → MD-208 → MD-251 | Comandos da média na parede: presos ao canto de baixo à direita da própria peça, numa cáps | R9 · m12_* |
| [x] MD-198 | md-13 | live, partly → MD-228, MD-247 | O Guia na doca = o Botão avatar de sempre (DC-57/64), a 1.ª aba; sem abas (bloco único) fl | R9 · m12_* |
| [x] MD-199 | md-14 | live, partly → MD-255, MD-263, MD-265 | Aba «Animate» (todas as animações do lugar, sobre a parede): primeiro as da parede (o terr | R9 · m12_* |
| [x] MD-200 | md-13 | live, partly → MD-211 | Fluxo desde a parede: marcador (+ a identidade: região, animação, modelo) → toque = On tap | R9 · m12_* |
| [x] MD-201 | P:process | live | Variantes do cartão inteiro no mundo: A Palco + doca-página (rec.); B Impressora (doca 3 c | R9 · m12_* |
| [x] MD-202 | P:process | live | Pesquisa de referência (MD12): Apple HIG Ornaments, Windows, AR, Sheets; RealityKit Entity | R9 · m12_* |
| [x] MD-203 | D:design | live, partly → MD-244 | Esqueletos globais (tab App): «Dock page» (1.2.8) para todos os blocos e domínios; Ornamen | R9 · m12_* |
| [x] MD-204 | X:other | live, partly → MD-228 | Para outros domínios (linhas, não feitas aqui): DC = doca-página, linha de cima, secção An | R9 · m12_* |
| [x] MD-205 | md-25 | live | Link «↑ on the wall» = pílula no texto (30 pt, 44 ao toque): miniatura 38 × 26 pt da própr | R10 · m13_* |
| [x] MD-206 | md-25 | live | Tocar no link: a peça vem à frente com a moldura dourada (`TsShowFrame`, 1,2 s, toque leve | R10 · m13_* |
| [x] MD-207 | md-13 | live, partly → MD-234 | Vista da parede (`WallViewRule`, puro): Na parede | R10 · m13_* |
| [x] MD-208 | md-13 | superseded → MD-251 | Cápsula compacta (o Ornament da tab App): 40 pt de altura, botões Quiet (`kind plain`, sem | R10 · m13_* |
| [x] MD-209 | md-13 | superseded → MD-230 | Comandos por tipo: na cápsula só o que a peça faz (foto See through | R10 · m13_* |
| [x] MD-210 | md-13 | live | Immersal: a âncora do world container = o `XRSpace` do mapa (cena: XRSpaceRoot → XR Map +  | R10 · m13_* |
| [x] MD-211 | md-25 | live | On tap = as abas da doca, mesma ordem: Guide | R10 · m13_* |
| [x] MD-212 | md-20 | superseded → MD-239 → MD-259 | Guide na doca = o About com a voz do Azu (frase acesa, ❚❚ ■, o Botão Guia aceso a falar),  | R10 · m13_* |
| [x] MD-213 | md-13 | live | About na doca: a R9 mantém-se (MD-190..195) + links com miniatura (MD-205); o herói encaix | R10 · m13_* |
| [x] MD-214 | md-02 | superseded → MD-235 → MD-248 | Media na doca = A «Fita na doca»: repouso = Field-botão do filtro (40 pt) + fita de miniat | R10 · m13_* |
| [x] MD-215 | md-02 | superseded → MD-235 → MD-248 (registo) | Media variações: B Grelha na doca (meio ecrã sempre; tapa a parede → fica como o estado pu | R10 · m13_* |
| [x] MD-216 | md-07 | live | Tipos no mundo: foto/gravura Encaixar; vídeo Encaixar (barra e legendas na doca); áudio =  | R10 · m13_* |
| [x] MD-217 | md-14 | superseded → MD-256 → MD-267 | Animate na doca = A «Lista + leitor»: repouso = a lista (parede primeiro) + Over the wall; | R10 · m13_* |
| [x] MD-218 | md-14 | superseded → MD-255 (registo) | Animate variações: B Teclas do tempo (as teclas elevadas mudam a parede de época → entra c | R10 · m13_* |
| [x] MD-219 | X:other | live, partly → MD-257, MD-267 | Stories na doca: 3,5 cm, capítulo | R10 · m13_* |
| [x] MD-220 | X:other | live, partly → MD-227, MD-257, MD-267 | Games na doca: 3 cm, pergunta | R10 · m13_* |
| [x] MD-221 | md-13 | live, partly → MD-228 | Caminhos (grafo m13_flow): trocar de aba = tocar/deslizar a fila (as peças da anterior vol | R10 · m13_* |
| [x] MD-222 | P:process | live | Esta ronda muda: MD-197 (cápsula → MD-208), MD-175 (doca a Half → MD-207), MD-200 (Enter → | R10 · m13_* |
| [x] MD-223 | D:design | live, partly → MD-248, MD-251 | Esqueletos globais (tab App): Ornament compacto (1.2.4), Picture link (1.2.4 Text link, no | R10 · m13_* |
| [x] MD-224 | P:process | live | Pesquisa (MD13): fonte = o SDK Immersal 2.3.0 no projeto (ImmersalSession, PoseSmoother, X | R10 · m13_* |
| [x] MD-225 | X:other | live | Para outros domínios (linhas, não feitas aqui): OT = as abas e o Guardar (MD-211); WC = `W | R10 · m13_* |
| [x] MD-226 | md-13 | live | Pares «página no ecrã ↔ página no mundo»: recomendado A «Uma página, dois lugares»: o mesm | R11 · m14_* |
| [x] MD-227 | md-13 | live | Nomes: «Screen page» e «World page» no Editor, no código e nos docs (sim): substituem «On  | R11 · m14_* |
| [x] MD-228 | md-13 | live | Barra: a barra do cartão é também a barra da página no mundo (saem as abas do topo da doca | R11 · m14_* |
| [x] MD-229 | md-13 | live, partly → MD-247, MD-251 | Página do item no mundo: a mesma cabeça (sem o ícone da parede, nos dois lugares: um só bo | R11 · m14_* |
| [x] MD-230 | item | live, partly → MD-254 | Comandos por tipo no mundo (a linha do ecrã copiada): foto [See through] / [Animate | R11 · m14_* |
| [x] MD-231 | md-03 | live | Linha do tempo na borda de baixo da peça (vídeo, áudio, animação): um segmento por capítul | R11 · m14_* |
| [x] MD-232 | md-13 | superseded → MD-251 | Cápsula desenhada: as mesmas medidas (40 pt, botões 36, 44 ao toque); cada botão = disco s | R11 · m14_* |
| [x] MD-233 | md-12 | live | See through: A «a linha vira régua»: tocar = a cápsula vira [◐ ——●—— 60 % ✓] no mesmo síti | R11 · m14_* |
| [x] MD-234 | md-13 | live | Fora da parede = uma pergunta (palavras dele): «You’re not pointing at the wall.» | R11 · m14_* |
| [x] MD-235 | md-02 | superseded → MD-248 | Página Media no mundo: abre mais alta (440 pt sobre a barra) com a MESMA linha de filtros, | R11 · m14_* |
| [x] MD-236 | md-14 | live, partly → MD-255, MD-256, MD-263, M | Par Animate: a página Animate no ecrã é a MESMA lista (On the wall | R11 · m14_* |
| [x] MD-237 | md-13 | live | Par About: os mesmos blocos pela mesma ordem; no mundo o herói nos azulejos com a cápsula  | R11 · m14_* |
| [x] MD-238 | X:other | live, partly → MD-257, MD-267 | Pares Stories e Games: o mesmo bloco (título, capítulos ou perguntas, Start/Play); no mund | R11 · m14_* |
| [x] MD-239 | md-20 | live, partly → MD-259 | O Guia = a visita inteira do cartão (palavras dele): a aba Guide abre «Your visit with Azu | R11 · m14_* |
| [x] MD-240 | md-21 | live | Ajuda da 1.ª vez: NÃO é um domínio novo: é um grupo do Guidance (7.4, kind App) «Page help | R11 · m14_* |
| [x] MD-241 | md-21 | live | Pílula de contagem = elemento novo da tab App (1.2.4 «Countdown pill»): anel que esvazia + | R11 · m14_* |
| [x] MD-242 | md-21 | live | Ajuda da 1.ª vez em funcionalidades escondidas (lista inicial): filtro da Media, pinça da  | R11 · m14_* |
| [x] MD-243 | md-13 | live | Tabela botão → resultado (R11·4) decidida; painéis novos só 3: a régua do See through (est | R11 · m14_* |
| [x] MD-244 | D:design | live | Esqueletos no Editor (comentário f): 1.2.8 Page templates (geral: zonas cabeça | R11 · m14_* |
| [x] MD-245 | X:other | live | Para outros domínios (linhas, não feitas aqui): NB = barra com 6 e Visit no About (MD-228) | R11 · m14_* |
| [x] MD-246 | P:process | live | Esta ronda muda: MD-190/192 (abas da doca → a barra do cartão), MD-208/209 (só a linha do  | R11 · m14_* |
| [x] MD-247 | item | live | Barra de itens (comentário 1): recomendado A «a barra de itens em baixo», no lugar e com a | R12 · m15_* |
| [x] MD-248 | md-28 | live | Doca baixa e pontos de quebra (comentário 2): a grelha da Media escala com a altura da doc | R12 · m15_* |
| [x] MD-249 | md-13 | live | Item no mundo = a mesma página (comentário 3): a doca mostra o mesmo painel do ecrã, com a | R12 · m15_* |
| [x] MD-250 | md-26 | live | Ajudas de pousar automáticas (comentário 4): em qualquer página do item no mundo cujo regi | R12 · m15_* |
| [x] MD-251 | md-23 | live | Aba de botões (comentário 5): recomendado A: os botões ficam SEMPRE por baixo da borda de  | R12 · m15_* |
| [x] MD-252 | md-05 | live | 3D na página do ecrã (comentário 6): o modelo sobre um palco transparente a 30 % (papel 30 | R12 · m15_* |
| [x] MD-253 | md-12 | live | Comandos numa linha quando cabem (comentário 7): na página do ecrã, linha do tipo + linha  | R12 · m15_* |
| [x] MD-254 | md-06 | live | Compose em todos (comentário 8): a linha comum de cada item normal tem Compose (foto, víde | R12 · m15_* |
| [x] MD-255 | md-14 | live, partly → MD-263, MD-265 | Página Animate = página Media (comentário 9): recomendado A «Lista»: a mesma cabeça; a mes | R12 · m15_* |
| [x] MD-256 | md-29 | live, partly → MD-267 | A tocar no Animate (comentário 9): animação da parede = a barra de comandos fica EM CIMA d | R12 · m15_* |
| [x] MD-257 | md-10 | live, partly → MD-264, MD-266, MD-267 | As outras abas no mesmo esqueleto (comentário 10): cabeça igual | R12 · m15_* |
| [x] MD-258 | md-20 | live | Painel do Guia nas páginas no mundo (comentário 11): recomendado A: o Botão Guia abre o pa | R12 · m15_* |
| [x] MD-259 | md-20 | live | O Guia não se redesenha aqui (comentário 11): as paragens vêm da importância de cada bloco | R12 · m15_* |
| [x] MD-260 | md-20 | live | Ronda de adaptação do DC (lista, não feita aqui): 1 altura máx. do painel flutuante numa p | R12 · m15_* |
| [x] MD-261 | P:process | live | Esta ronda muda: MD-229 (carrossel no topo → barra de itens em baixo; duas cápsulas → aba  | R12 · m15_* |
| [x] MD-262 | X:other | live | Para outros domínios (linhas, não feitas aqui): tab App = Item bar, Ornament › Placement T | R12 · m15_* |
| [x] MD-263 | md-14 | live | Compose sai da página Animate (comentário 1): a lista não tem linha nem botão Compose; Com | R13 · m16_* |
| [x] MD-264 | md-10 | live | Cabeça fina da doca (comentário 2): zona da pega 12 pt (pega 36 × 4 pt a 4 pt do topo) + U | R13 · m16_* |
| [x] MD-265 | md-14 | live | Filtros do Animate por grupo (comentário 3): recomendado A: na linha, um segmentado por ON | R13 · m16_* |
| [x] MD-266 | md-10 | live | Read along dentro da doca (comentário 4): recomendado A: parado, a linha da cabeça do Abou | R13 · m16_* |
| [x] MD-267 | md-10 | live | Regra da cabeça (comentário 4): comandos da PÁGINA (parede a tocar, leitura, história, jog | R13 · m16_* |
| [x] MD-268 | md-28 | live | Confirmado (comentário 5): a grelha da Media escala com a doca (3 colunas ≥ 400 pt, 4 colu | R13 · m16_* |
| [x] MD-269 | P:process | live | Esta ronda muda: MD-255 (Compose na cabeça, List ‖ Timeline, grupos e Styles na lista → se | R13 · m16_* |
| [x] MD-270 | md-26 | live | Um só campo para «na parede»: o registo diz `world {verb, w?}` (MD-196); sai `lay_on_wall` | doc final · mf_* |
| [x] MD-271 | md-28 | superseded → MD-280 | → substituída por MD-280 | doc final · mf_* |
| [x] MD-272 | item | live | Página do item: a cabeça diz tipo | doc final · mf_* |
| [x] MD-273 | md-30 | live | A MD4 junta-se (MD-70): ficam a média da parede inteira em 3.1.8 «The wall's media» (o con | doc final · mf_* |
| [x] MD-274 | md-24 | live | Fechar a página com um vídeo a tocar = o Mini segura o som com a capa e o capítulo, como o | doc final · mf_* |
| [x] MD-275 | md-20 | live | Guia IA nas páginas da Média = as peças já feitas no DC (painel do guia, botão Avatar, Min | Dev 12 dez «usar o q |
| [x] MD-276 | P:process | live | Rever e melhorar o domínio World container antes do bloco do mundo (U-MD10): todas as funç | Dev 12 dez |
| [x] MD-277 | D:design | live | Ícones Ecrã ‖ Parede: um só par em toda a app, sempre os mesmos; se «On the wall» usa seta | Dev 12 dez |
| [x] MD-278 | item | live | O botão Ecrã ‖ Parede está sempre no cabeçalho de todas as páginas (galeria, item de cada  | Dev 12 dez |
| [x] MD-279 | P:process | live | Merge com o DC: cada bloco U-MD confirma o que o DC já construiu (U-DC4..22) e ajusta em v | Dev 12 dez |
| [x] MD-280 | md-28 | live | Pinça na grelha nos dois sítios (ecrã e doca); quando o visitante usa a pinça, as colunas  | Dev 12 dez |
| [x] MD-300 | md-11 | live | Os intervalos dos períodos são as eras da parede (8.2 Terms, kind Era); o registo guarda s | U-MD1/U-MD4 (built/engine) |
| [x] MD-301 | md-13 | live | Lugar da última aba: visitante (sessão) `place.last` (screen / world); uma aba abre no últ | U-MD3 (built/engine) |
| [x] MD-302 | D:data | live | Conjunto implícito: sem `media.items[]` no lugar, o conjunto = as médias dos blocos do car | U-MD1 (built/engine) |
| [x] MD-303 | D:data | live | Audio Guide e Antes/depois → registos num movimento único do Editor (`MediaRecordsMove`, c | U-MD1 (built/engine) |
| [x] MD-304 | item | live | Barra de itens com uma só casa: 1.2.8 Page templates › Item page › Item bar (`design.json  | U-MD3 (built/engine) |
| [x] MD-305 | md-26 | live | Vitória Playful = 34 confetes; o selo Premium desenha-se com um traço animado (afina MD-14 | U-MD2 (built/engine) |
| [x] MD-306 | D:design | live | Desvanecer das pontas de uma fita: 26-30 pt, só do lado que tem mais (`FadeEdgeRule` + `Fa | U-MD2 (built/engine) |
| [x] MD-307 | D:design | live | Linhas do `GestureMap` (afina MD-60, MD-100): duplo toque = 1× ↔ 2× na foto e vista inicia | U-MD2 (built/engine) |
| [x] MD-308 | D:design | live | Ícone novo da tab App «Compose» (lápis +), ao lado do par Ecrã ‖ Parede (MD-277) | U-MD2 (built/engine) |
| [x] MD-309 | md-10 | live | A linha da cabeça da doca troca (filtros ↔ comandos da página) com esvair cruzado de 200 m | U-MD3 (built/engine) |
| [x] MD-310 | item | live | Página que recua: o ‹ desliza a página para a direita até à de baixo; o painel sobe/desce  | U-MD3 (built/engine) |
| [x] MD-311 | D:code | live | Regra «reutilizar e fundir» (Dev 12 dez) aplicada aos duplicados do código: moldura = `TsM | U-MD1/U-MD3/U-MD6/U-MD7 (built/engine) |
| [x] MD-312 | D:design | live | Vidro da aba de botões e do disco ⌃: papel novo `--ts-glass-tab` (valor do vidro «over»);  | U-MD2 (built/engine) |
| [x] MD-313 | D:data | live | Ficheiros: `app/media.json` (família `app.media`) + parede `media-kit.json` (família `medi | U-MD1 (built/engine) |
| [x] MD-314 | D:code | live | Assembly `TileStories.Media` no nível 7 (`AssemblyLevelTests`), refere Data | U-MD1 (built/engine) |
| [x] MD-315 | md-26 | live | Vitória nos dados = papel de efeito `celebrate` no ThemeAsset (por estilo: Gold seal | U-MD2 (built/engine) |
| [x] MD-316 | D:editor | live | Tabela «Gestures» (só leitura, gerada do `GestureMap`) vive em 1.2.12 Media kit › Gestures | U-MD2 (built/engine) |
| [x] MD-317 | D:data | live | `MediaKind` fica tipos de ficheiro; animação é `kind` do registo e «então e agora» = foto  | U-MD1 (built/engine) |
| [x] MD-318 | md-11 | live | Barra interior dos períodos: simples agora (sem a régua de zoom do Tempo); a régua `TimeLo | U-MD5 (built/engine) |
| [x] MD-319 | md-25 | live | Ordem do Best of: destaques automáticos pela ordem animação | U-MD12 (built/engine) |
| [x] MD-320 | item | live | Crédito do item: a linha curta «© …» fica no painel, por baixo do título; o texto longo é  | U-MD6 (built/engine) |
| [x] MD-321 | md-09 | live | Foto ao alto ou estreita: a moldura cresce até à altura do palco e o resto da largura ench | U-MD6 (built/engine) |
| [x] MD-322 | md-01 | live | Trilho de tipos: mostra os tipos que cabem inteiros + o seguinte meio sob o desvanecer; o  | U-MD4 (built/engine) |
| [x] MD-323 | md-01 | live | Pinça e colapso da galeria: a pinça encaixa no n.º de colunas mais perto e uns pontos (1 | U-MD4 (built/engine) |
| [x] MD-324 | md-04 | live | Efeito «a tocar» do áudio (imagem por omissão, MD-102) = anéis + barras ao ritmo da voz; R | U-MD7 (built/engine) |
| [x] MD-325 | md-26 | live | Impressora: a imagem sai pela borda de cima da doca, inclinada, em 450 ms, voa com rasto e | U-MD11 (built/engine) |
| [x] MD-326 | md-25 | live | Tabela de entradas por origem (`MediaOrigin.Kind`): barra do cartão → galeria All (⌄ do ca | U-MD12 (built/engine) |
| [x] MD-327 | md-11 | live | Dados dos períodos = os do Tempo (existem): pontos = `TimeStop` do eixo Years (com `imp`); | U-MD4 (built/engine) |
| [x] MD-328 | D:code | live | Animações e Wall Life: a predefinição de efeito de uma animação (`animation.preset`, 5.2 E | U-MD9 (built/engine) |
| [x] MD-329 | md-13 | live | Voo para a parede: o «FX FlyToWorld (E5)» do MD-195 não existe (o FX só tem efeitos de ecr | U-MD10 (built/engine) |
| [x] MD-281 | item | live | Subtítulo da página do item = tipo | LY-MD · ly_* |
| [x] MD-282 | md-01 | live | Áudio na grelha da galeria = mosaico largo de uma linha (capa | LY-MD · ly_* |
| [x] MD-283 | md-01 | live | A rolar a galeria no ecrã, a linha 1 (Grid ‖ Timeline + Field-botão) fica presa por baixo  | LY-MD · ly_* |
| [x] MD-284 | item | live | Botão Ecrã ‖ Parede no cabeçalho de todas as páginas = UM botão com o ícone do outro sítio | LY-MD · ly_* |
| [x] MD-285 | D:design | live | Ícone onWall = seta a 45° a entrar nos azulejos (quadrado com a cruz dos azulejos, a seta  | LY-MD · ly_* |
| [x] MD-286 | md-23 | live | Ecrã inteiro com a barra de itens: a imagem de ponta a ponta (preenche, zoom/pan), os pont | LY-MD · ly_* |
| [x] MD-287 | md-24 | live | Mini com vídeo (MD-274) = a face do Mini como foi feita (TsMini, DC-85): ✕ | LY-MD · ly_* |
| [x] MD-288 | md-04 | live | Áudio no ecrã: o botão das palavras diz «Words», como no mundo (MD-230), não «CC» | LY-MD · ly_* |
| [x] MD-289 | F:formats | live | Formatos da Média (só o layout, LY-02): tablet ao alto = página do item num painel central | LY-MD · ly_* |
| [x] MD-330 | D:data | live | Campos de dados como framework (dev 12 dez): nada de «quartos»/«andares» fixos; servem um  | U-MD1 (built/engine) |
| [x] MD-331 | D:data | live | 360°: `panorama` = uma vista: `name` (ex. «The tiled room», «From the viewpoint», «North c | U-MD1 (built/engine) |
| [x] MD-332 | D:data | live | 3D: `parts {id, name, nodes[], color, text, opens, depicts, when}` sem tipos fixos (torre, | U-MD1 (built/engine) |
| [x] MD-333 | D:data | live | Datas de qualquer média (`when` da foto, do vídeo, da parte, da vista) = referência ao dom | U-MD1 (built/engine) |
| [x] MD-334 | D:design | live | Ícone «no ecrã» também com seta, par do «na parede» (seta a 45° para dentro dos azulejos ↔ | LY-MD · ly_* |
| [x] MD-335 | D:design | live | Botões e estados (CTA + Selecionado, Selecionado, CTA, Normal) = só os tokens e elementos  | — |
| [x] MD-336 | D:design | live | Playful leve: chevrons e controlos secundários (sub-row, abrir/fechar) muito leves, transp | LY-MD · ly_* |
| [x] MD-337 | md-01 | live | Linha de filtros fixa ao rolar para encostada à barra principal, sem espaço entre elas | LY-MD · ly_* |
| [x] MD-338 | md-01 | live | Pinça na grelha: de 1 a 6 colunas (rec.; 1 = uma média por linha, 6 = vista geral); o cort | U-MD5 (built/engine) |
| [x] MD-339 | md-15 | live | Painel de cada período/data da Timeline = o bloco About (composable, títulos e separadores | U-MD5 (built/engine) |
| [x] MD-340 | md-01 | live | «6 of 13 have their own spot on the wall» sobe para a linha de cima (total + botão de filt | LY-MD · ly_* |
| [x] MD-341 | D:design | live | Ícones animados (como o Animate): On the wall = seta que vai e volta à parede; Compose = e | LY-MD · ly_* |
| [x] MD-342 | D:design | live | Botões das listas e secções da doca alinhados à direita | LY-MD · ly_* |
| [x] MD-343 | md-03 | live | Nomes das secções na linha do tempo do vídeo/áudio opcionais (só as marcas quando não cabe | U-MD6 (built/engine) |
| [x] MD-344 | item | live | Duas linhas de botões na página do item (comandos do tipo vs comandos comuns) com agrupame | LY-MD · ly_* |
| [x] MD-345 | md-06 | live | 360° «Turn with the phone»: ícone com setas de rotação do telemóvel; com rótulo ao lado qu | LY-MD · ly_* |
| [x] MD-346 | item | live | Pré-visualização a mexer nas listas (animações, vídeo, 3D a rodar, 360 a deslizar); no Edi | U-MD1 (built/engine) |
| [x] MD-347 | D:design | live | Mini e painéis pequenos confirmados contra as peças que já existem (DC: botão do Guia semp | LY-MD · ly_* |
| [x] MD-348 | D:data | live | Datas da Média = `List<TimeTag>` do WallTime (o tipo «When on content» que já existe em Ti | U-MD1a (built/engine) |
| [x] MD-349 | md-11 | live | Eras: no Unity não há Terms kind Era (`terms.json` = só glossário do cartão; o Lab tem `te | U-MD4 (built/engine) |
| [x] MD-350 | D:data | live | Vista de entrada = um só tipo `MediaView {yaw, pitch, zoom}` para 3D e 360 (`model.entry_v | U-MD1a/U-MD8 (built/engine) |
| [x] MD-351 | D:data | live | Pontos = um só tipo `MediaPoint {id, name, text, opens, yaw, pitch, part, at[]}`: no 360 p | U-MD1a/U-MD8 (built/engine) |
| [x] MD-352 | D:data | live | `preview {image, from, to}`: vídeo, áudio e animação em segundos; 3D e 360 em graus de yaw | U-MD1a (built/engine) |
| [x] MD-353 | D:data | live | Identidade do registo vinda da Media Library do Lab: `name` (nome do autor no Editor, nunc | U-MD1a (built/engine) |
| [x] MD-354 | D:data | live | `spot` = um só tipo `MediaSpot {w, model, node, lat, lon, facing_deg}` (um de três: endere | U-MD1a (built/engine) |
| [x] MD-355 | D:data | live | `length` (segundos) nos registos de vídeo, áudio e animação (DC-34), para «0:55» (MD-111)  | U-MD1a (built/engine) |
| [x] MD-356 | D:data | live | Campos por tipo agrupados no registo: `model {entry_view, size_m, stands, parts[], points[ | U-MD1a (built/engine) |
| [x] MD-357 | D:code | live | Animação nova de um item (regra dev 12 dez): 5.1 uma animação › Effect preset tem «New loo | U-MD1a (built/engine) |
| [x] MD-358 | D:code | live | Família de blocos `animate` do cartão a seguir à `media` (Dev 12 dez, linha 30); o lugar n | U-MD9 (built/engine) |
| [x] MD-359 | P:process | live | Casas corrigidas das linhas de 12 dez: MD-337 e 338 → U-MD4 (galeria; `GridDensityRule` 1- | lead |
| [x] MD-360 | D:data | live | Registo como construído (U-MD1a): `animation.base` é `@base` em C# e a chave JSON é «base» | U-MD1a (built/engine) |
| [x] MD-361 | D:data | live | Ficheiros do kit como construídos (U-MD1a): `AppMediaDocument : MediaKitSettings` e `Media | U-MD1a (built/engine) |
| [x] MD-362 | D:data | live | Respostas do Arquiteto (12 dez) às Q1-Q4 do líder: eras entram pela porta Tempo/Palavras a | U-MD1b (built/engine) |
| [x] MD-363 | D:data | live | Conjunto implícito (afina MD-302): quais ficheiros contam diz-o a definição do campo (`Blo | U-MD1b (built/engine) |
| [x] MD-364 | D:code | live | Motor da Média (U-MD1b): `PlaybackRule` = N leitores (ganha o que acabou de começar; empat | U-MD1b (built/engine) |
| [x] MD-365 | D:code | live | `MediaService.FilesOf` = `Func<POIData, CardSettings, IReadOnlyList<MediaFile>>`: a ordem  | U-MD1b (built/engine) |
| [x] MD-366 | D:code | live | O conjunto implícito usa a vista do autor (sem visitante): é o conjunto do lugar, não a pr | U-MD1b (built/engine) |
| [x] MD-367 | D:code | live | Sem `MediaWhenRule.Length`: a duração é `AudioTimeRule.Format` (Services); `Mark(r)` e `He | U-MD1b (built/engine) |
| [x] MD-368 | D:code | live | `MediaState` ainda sem filtro: vindo de uma galeria o carrossel guarda a lista da galeria; | U-MD1b (built/engine) |
| [x] MD-369 | D:code | live | `MediaService.Release(IMediaPlayer)` tira um leitor da regra de uma reprodução (página fec | U-MD1b (built/engine) |
| [x] MD-370 | D:code | live | `Open(set, item, origin)` empilha o nível `gallery` (item «») ou `item`; os níveis `compos | U-MD1b (built/engine) |
| [x] MD-371 | D:code | live | `MediaPort.Resolve` e `MediaService.FilesOf` voltam a null no reset (o valor de um domínio | U-MD1b (built/engine) |
| [x] MD-372 | D:code | live | `MediaOrigin.Element` é um `VisualElement`, por isso `MediaSet.cs` (com `MediaOrigin`) fic | U-MD1b (built/engine) |
| [x] MD-373 | D:data | live | Um campo Per Language (vídeo, guia áudio) é uma só média: conta o seu ficheiro próprio; os | U-MD1b (built/engine) |
| [x] MD-374 | D:editor | live | Respostas do Arquiteto ao plano F (12 dez): cada linha de valor do kit (1.2.12 App e 3.1.8 | U-MD1b (built/engine) |
| [x] MD-375 | D:editor | live | 5.1 lista os registos e também cada média de cartão ainda sem registo («· from a card»); e | U-MD1b (built/engine) |
| [x] MD-376 | D:editor | live | `MediaKindsRule.Limits` devolve (tipo, conta, mín, máx) dos tipos fora do intervalo; as pa | U-MD1b (built/engine) |
| [x] MD-377 | D:editor | live | «Make this order the place's own» (3.3.4) = 1 clique, um passo de Undo; só pergunta quando | U-MD1b (built/engine) |
| [x] MD-378 | D:editor | live | About (5.1) fica só de leitura [!] até o bloco dono da API da gaveta do cartão a abrir; no | U-MD1b (built/engine) |
| [x] MD-379 | D:editor | live | O texto alternativo do registo chama-se «Screen reader text» no Editor (o nome antigo cort | U-MD1b (built/engine) |
| [x] MD-380 | D:editor | live | O 3.1.8 desenha-se acima dos lugares: tem os mesmos controlos em todos os estados (uma lin | U-MD1b (built/engine) |
| [x] MD-381 | D:code | live | U-MD2 parte-se em dois: **U-MD2a motor** (agora, não espera o LY-MD 2b) = `FadeEdgeRule`,  | U-MD2a/U-MD2b (built/engine) |
| [x] MD-382 | D:code | live | Um só dono do desvanecer: `FadeEdgeRule` (LookKit, puro) ao lado do `Fade` que existe (`Fa | U-MD2a (built/engine) |
| [x] MD-383 | D:editor | live | Tabela do `GestureMap` (afina MD-60, 100, 111, 132, 247, 280, 307): foto = deslizar passa | U-MD2a (built/engine) |
| [x] MD-384 | D:editor | live | Cues novos num `design.json` já gravado: uma lista `cues` sem o id lê a entrada de `UiCue. | U-MD2a (built/engine) |
| [x] MD-385 | D:design | live | Valores dos papéis de vidro (Unity à frente, `unity_ahead_tokens.md`): `--ts-glass-media`  | U-MD2a (built/engine) |
| [x] MD-386 | D:code | live | Regras puras dos ícones animados e da vitória: `AnimatedIconRule.FrameAt(t, definição, red | U-MD2a (built/engine) |
| [x] MD-387 | item | live | Página do item, duas linhas de botões (estudo MD-344, versão B): os comuns (Animate, Compo | LY-MD · ly_* |
| [x] MD-388 | md-01 | live | «6 on the wall» (MD-340): na doca alta entra no Field-botão como «All | LY-MD · ly_* |
| [x] MD-389 | md-24 | live | Mini com média (MD-287 + MD-347): o Mini construído (Lab card/mini-player.js, no lugar da  | LY-MD · ly_* |
| [x] MD-390 | F:formats | live | Tablet ao alto, página do item: a página do telemóvel ×1,2 (letra e controlos, LY-03) na c | LY-MD · ly_* |
| [x] MD-391 | F:formats | live | Tablet ao alto, galeria no ecrã: depois da Média seguem as secções seguintes do cartão (se | LY-MD · ly_* |
| [x] MD-392 | D:design | live | Controlos secundários leves (MD-336) nos looks Premium escuro, Playful claro e Playful esc | LY-MD · ly_* |
| [x] MD-393 | D:design | live | Botão no fim de uma linha de lista (MD-342): o disco encosta à borda do conteúdo da linha  | LY-MD · ly_* |
| [x] MD-394 | D:editor | live | Cues «Snapped» e «Snap hint» (MD-384): uma lista guardada antes da ronda lê-os dos valores | U-MD2a (built/engine) |
| [x] MD-395 | D:design | live | Vidro Média, Palco e Separador: --ts-glass-media / --ts-glass-stage / --ts-glass-tab entra | U-MD2a (built/engine) |
| [x] MD-396 | D:design | live | Vidro do Separador é passivo (1.2.1): lê «O vidro de cima, derivado: N %» (a regra GlassRu | U-MD2a (built/engine) |
| [x] MD-397 | D:editor | live | Gestos: 1.2.12 › Gestures (só leitura, uma pasta por superfície, nomes não chaves) e 1.2.1 | U-MD2a (built/engine) |
| [x] MD-398 | D:code | live | U-MD3 parte-se em dois: **U-MD3a motor** (não espera o LY-MD 2b nem o MD17) = o `SheetStop | U-MD3a/U-MD3b (built/engine) |
| [x] MD-399 | D:editor | live | Alturas da doca por família de bloco (afina MD-191, 194; framework): about 4,5 | U-MD3a (built/engine) |
| [x] MD-400 | D:editor | live | Altura livre (afina MD-191): `DockHeightRule.Clamp(cm, disponível)` entre 3 cm e metade do | U-MD3a (built/engine) |
| [x] MD-401 | D:editor | live | Estado da cabeça da doca (MD-257, 264, 266, 267): `DockHeadRule.Of(tipos, itens, comandosD | U-MD3a (built/engine) |
| [x] MD-402 | D:code | live | Lugar da página (MD-226, 278, 284, 301): `PagePlaceRule.Open(last, podeIrÀParede, mundoDis | U-MD3a (built/engine) |
| [x] MD-403 | md-16 | live | Links entre itens = um só tipo «ponto com link» {id, nome, texto, abre, onde}; o onde por  | MD17 · md17_* |
| [x] MD-404 | md-16 | live | Ligações de volta calculadas, nunca guardadas: `BacklinkRule` (Média) lê todos os `opens`; | MD17 · md17_* |
| [x] MD-405 | md-16 | live | Marcador = novo elemento da tab App «Point marker» (1.2.4) = o pino do bloco hotspot promo | MD17 · md17_* |
| [x] MD-406 | md-16 | live | Tocar num ponto (versão A): o rótulo «Point label» (novo elemento 1.2.4) toma o lugar dos  | MD17 · md17_* |
| [x] MD-407 | md-16 | live | Abrir o alvo: a pílula abre o alvo como um nível de item a mais (máx. 2 níveis de item; o  | MD17 · md17_* |
| [x] MD-408 | md-17 | live | «Não encontrado» (versão A): o aviso da tab App (`TsNotice`, nova forma Missing, em-linha) | MD17 · md17_* |
| [x] MD-409 | D:code | live | `ShowTargetRegistry.Nearest(path, here)` → {o nó mais fundo que existe, o segmento que fal | MD17 · md17_* |
| [x] MD-410 | D:code | live | Eventos: a Média emite `link_open {from, to}` e `link_missing {from, to, nearest}`, o regi | MD17 · md17_* |
| [x] MD-411 | D:code | live | Endereços: `m:<id do registo>` debaixo do lugar/parede = a página do item (MD-351 pedia `m | MD17 · md17_* |
| [x] MD-412 | md-16 | live | Editor 5.1 › um registo › «Points & links (N)» (substitui › Details): clicar na imagem (Re | MD17 · md17_* |
| [x] MD-413 | D:code | live | RegionDrawer: o arrastar chaveado pela chave da imagem, não pelo id de controlo IMGUI (fec | MD17 · md17_* |
| [x] MD-414 | md-16 | live | Bloco hotspot_image (Card) = duplicado dos pontos: os spots passam a ler os pontos do regi | MD17 · md17_* |
| [x] MD-415 | md-16 | live | GestureMap (MD-383): uma linha «tocar num ponto» por superfície + vídeo (pausa + rótulo),  | MD17 · md17_* |
| [x] MD-416 | D:code | live | Unity: novo bloco pequeno **U-MD16 | MD17 · md17_* |
| [x] MD-417 | D:code | live | U-MD3a feito (motor, sem peles): `SheetStopRule` movido para Services.Ui (`git mv`; sem Da | U-MD3a (built/engine) |
| [x] MD-418 | D:data | live | Dados da doca: `card.json › dock.height_cm [{family, cm}]` (só o que a parede muda; chave  | U-MD3a (built/engine) |
| [x] MD-419 | D:editor | live | Editor 4.3 › «Dock Height By Family (cm)» (`card.blocks.dock-height-by-family`, linha com  | U-MD3a (built/engine) |
| [x] MD-420 | D:code | live | Limpezas de apoio: `FamilyWords` (Editor) passa a `CardFamilyNames.Words` (um dono para os | U-MD3a (built/engine) |
| [x] MD-421 | D:code | live | Prova Live: `LivePlayModeMediaSettingsTests` (EditMode do assembly Live, entra em Play Mod | U-MD3a (built/engine) |
| [x] MD-422 | D:code | live | Vermelho antigo fechado: `LiveSyncFieldMatrixTests` já estava vermelho antes do U-MD3a por | U-MD3a (built/engine) |
| [x] MD-423 | D:code | live | U-MD16 parte-se: **U-MD16a motor** (agora) = campos aditivos dos pontos + `MediaRegion : M | U-MD16a/U-MD16b (built/engine) |
| [x] MD-424 | D:data | live | Dados do ponto (afina MD-403): `rect` float[4] (x, y, w, h 0-1, `RegionRectRule`), `time`  | U-MD16a (built/engine) |
| [x] MD-425 | D:code | live | Um só dono do m: (afina MD-411): `MediaShowTargets` regista m, d e p (`ShowTarget.Owners`  | U-MD16a (built/engine) |
| [x] MD-426 | D:code | live | `Nearest(path, here)` → {Found: os nós da raiz ao mais fundo que resolveu, Missing: o segm | U-MD16a (built/engine) |
| [x] MD-427 | D:code | live | Ligações de volta e links partidos: um `opens` relativo lê-se debaixo da raiz do sujeito d | U-MD16a (built/engine) |
| [x] MD-428 | D:code | live | Eventos declarados (MD-410): `MediaRegistrations.Register(MetricEventList)` = feature «lin | U-MD16a (built/engine) |
| [x] MD-429 | D:code | live | RegionDrawer (MD-413): `Host.Key` = a chave da imagem; o estado do arrasto chaveado pela c | U-MD16a (built/engine) |
| [x] MD-430 | D:code | live | Um registo em nenhum conjunto de lugar (afina MD-427): um `opens` relativo fica **partido, | U-MD16a (built/engine) |
| [x] MD-431 | D:code | live | As áreas «@x,y,w,h» debaixo de um m: chegam ao resolvedor da Média e voltam ao nó por `Sho | U-MD16a (built/engine) |
| [x] MD-432 | D:code | live | O erro do p: fora de um item de 3D/360 termina em «- the Media domain resolves p:» (o test | U-MD16a (built/engine) |
| [x] MD-433 | D:data | live | `item.point_label` (MD-406 à espera) = só dados: o campo + `IsEmpty`; fora de `MediaKitRul | U-MD16a (built/engine) |
| [x] MD-434 | D:code | live | `RegionRectRule.Of`/`NewId` do Card delegam em `MediaPointRule.RectOf`/`FreeId` (uma só re | U-MD16a (built/engine) |
| [x] MD-435 | D:code | live | O registo da cena lê os registos e os conjuntos da sessão pelo anfitrião do cartão (`PoiCa | U-MD16a (built/engine) |
| [x] MD-436 | D:code | live | Os eventos «link» e «show» vivem uma vez em `EventListV1.Reference` (bloco U-MD16); `Media | U-MD16a (built/engine) |
| [x] MD-437 | D:editor | live | U-MD16b (Editor, sem looks): a linha 5.1 `library.all-media.details` passa a `library.all- | U-MD16b (built/engine) |
| [x] MD-438 | D:editor | live | Clicar sem arrastar numa imagem = um ponto = a caixa mínima (`RegionRectRule.MinSide` 0,04 | U-MD16b (built/engine) |
| [x] MD-439 | D:editor | live | Um só desenhador: o `RegionDrawer` passa a `MediaPoint` (`Host.Points`, `Remove`, `Home` R | U-MD16b (built/engine) |
| [x] MD-440 | D:editor | live | Opens ▾ = o `RegionPicker` generalizado: opções = as linhas 7.5 do lugar-casa do registo p | U-MD16b (built/engine) |
| [x] MD-441 | D:editor | live | Casa de um registo (MD-427/430): `MediaRecordRows.HomeOf` = `poi:` do primeiro lugar, na o | U-MD16b (built/engine) |
| [x] MD-442 | D:editor | live | «Linked from» (5.1, só leitura, `library.all-media.linked-from`): as ligações de volta (`B | U-MD16b (built/engine) |
| [x] MD-443 | D:editor | live | Linha 9.6 «Broken links» (aviso, nunca 9.7): `check {group 9.6, severity warn}` na linha p | U-MD16b (built/engine) |
| [x] MD-444 | D:editor | live | Uma só leitura de caminho relativo: o `WalkPath` do registo usa `ShowTarget.Absolute`; o e | U-MD16b (built/engine) |
| [x] MD-445 | D:editor | live | O U-MD16b mantém a espera de MD-406/407/414: sem linha para `item.point_label` (MD-433), s | U-MD16b (built/engine) |
| [x] MD-446 | D:code | live | U-MD4 parte-se: **U-MD4a motor** (agora, sem palavras nem eras) = `GalleryFilterRule` (tip | U-MD4a/U-MD4b (built/engine) |
| [x] MD-447 | D:data | live | Estado do filtro (sessão, nunca guardado): `GalleryFilter {Kind ("" = All), Period (um `Ti | U-MD4a (built/engine) |
| [x] MD-448 | D:code | live | Filtro por período: o `TimeTagRule.Fits` lê um eixo "" como «sempre cabe», por isso o `whe | U-MD4a (built/engine) |
| [x] MD-449 | D:code | live | Ordem: story = a ordem do conjunto; oldest = `GalleryOrderRule.ByDate` com `MediaWhenRule. | U-MD4a (built/engine) |
| [x] MD-450 | D:code | live | `GalleryCollapseRule`: Open | U-MD4a (built/engine) |
| [x] MD-451 | D:code | live | Colunas: `GridDensityRule.Columns(início, escala)` = round(início / escala) entre 1 e 6, a | U-MD4a (built/engine) |
| [x] MD-452 | D:code | live | `MediaPreviewRule.Range(r)`: vídeo, áudio e animação em segundos (0/0 = 0-3 s); 3D e 360 e | U-MD4a (built/engine) |
| [x] MD-453 | D:editor | live | U-MD16b feito: «Points & links (N)» substitui o Details do 5.1 (picture, 360, 3D, vídeo/áu | U-MD16b (built/engine) |
| [x] MD-454 | D:editor | live | A casa de um registo = o primeiro lugar, pela ordem da parede, cujo conjunto o contém (`Me | — |
| [x] MD-455 | D:editor | live | Linha 9.6 «Broken links» (aviso, nunca bloqueia): `check.line` novo no EditorIndex dá o no | — |
| [x] MD-456 | D:editor | live | «Linked from» (só leitura, 5.1): `BacklinkRule` por nome (registo › ponto) + Go to › que a | — |
| [x] MD-457 | D:editor | live | `ShowTargetRegistry.WalkPath` lê um caminho relativo por `ShowTarget.Absolute(path, here)` | — |
| [x] MD-458 | D:editor | live | A matemática equirectangular dos pontos 360 vive em `MediaPointRule.DirectionOf(uv)` e `Uv | U-MD16b (built/engine) |
| [x] MD-459 | D:editor | live | Layout do «Points & links»: empilhado (uma coluna de rótulos por campo: Name/Text por líng | — |
| [x] MD-460 | D:code | live | Nota para o domínio Tempo: `TimeTagRule.Fits` lê um eixo "" como «sempre cabe»; a Média no | U-MD4a (built/engine) |
| [x] MD-461 | D:code | live | Leitura de um momento (`PeriodBarRule.Reading`): `TimePoint` com o zoom aberto na paragem  | U-MD4a (built/engine) |
| [x] MD-462 | D:code | live | `CarouselRule.ListFor(set, tipo, daGaleria)` fica como delegado fino de `GalleryFilterRule | U-MD4a (built/engine) |
| [x] MD-463 | D:code | live | `GridScaleRule.Of` tal como construída: no ecrã = grelha, a fixada senão a do kit (a altur | U-MD4a (built/engine) |
| [x] MD-464 | D:editor | live | «Breakpoints» (1.2.12 e 3.1.8): duas células «Grid to 4 columns below» e «Strip below» (pt | U-MD4a (built/engine) |
| [x] MD-465 | D:code | live | O filtro da galeria vive só enquanto a pilha da Média está aberta: `MediaService.Open` com | U-MD4a (built/engine) |
| [x] MD-466 | D:code | live | U-MD8 parte-se: **U-MD8a motor** (agora, sem peles nem botões) = `MediaViewRule`, `PartsOv | U-MD8a/U-MD8b (built/engine) |
| [x] MD-467 | D:code | live | `MediaView.zoom` = fator (0 = 1): no 3D o zoom do `TurntableState` (1-3), no 360 o campo d | U-MD8a (built/engine) |
| [x] MD-468 | D:data | live | Vista de entrada do 360 numa casa (MD-350): o bloco panorama_360 lê o `panorama.entry_view | U-MD8a/U-MD8b (built/engine) |
| [x] MD-469 | D:code | live | Partes: `PartsOverlayRule.PartOf` = a primeira parte cujos `nodes` têm o nó ou um antepass | U-MD8a (built/engine) |
| [x] MD-470 | D:code | live | Tour: as paragens do `tour.stops`, ou (sem paragens) os pontos do modelo pela ordem (os «m | U-MD8a (built/engine) |
| [x] MD-471 | D:code | live | Vistas 360: `PanoramaGroupRule.Views` = as do mesmo grupo no conjunto (célula do autor), p | U-MD8a (built/engine) |
| [x] MD-472 | D:code | live | Mini-planta: `PanoramaPlanRule.Cone(north, yaw, fov)` = (de, até) em graus a partir do nor | U-MD8a (built/engine) |
| [x] MD-473 | D:code | live | Uma só matemática equirretangular (MD-458): a Média ganha o núcleo sem arredondar `MediaPo | U-MD8a (built/engine) |
| [x] MD-474 | D:editor | live | Linhas 5.1 (substituem as linhas só de leitura «3D model» e «360 view»): 360 = Name, Group | U-MD8a (built/engine) |
| [x] MD-475 | item | live | Página do item, dois andares (versão R «painel base com linha», dev 12 dez): em cima a méd | MD18 · md18_* |
| [x] MD-476 | item | live | Barra base = 4 lugares fixos encostados à direita: On the wall e Full nunca mudam de sítio | MD18 · md18_* |
| [x] MD-477 | item | live | Barra de tempo: faixa de toque 32 pt (16 pt para cada lado); ≥ 12 pt livres por baixo ante | MD18 · md18_* |
| [x] MD-478 | item | live | Rótulos dos botões sempre visíveis (NN/g Icon usability); nunca escondidos ao fim de 15 s; | MD18 · md18_* |
| [x] MD-479 | md-05 | live | Glifo do 3D = B «cubo dentro de duas setas a rodar» (UiIcons `turn3d`): no «Drag to turn»  | MD18 · md18_* |
| [x] MD-480 | md-22 | live | Barra de filtros da galeria, igual em todos os formatos e looks: Grid ‖ Timeline com texto | MD18 · md18_* |
| [x] MD-481 | md-22 | live | Filtros abertos = um só painel que inclui a linha de cima (a linha é a cabeça do painel);  | MD18 · md18_* |
| [x] MD-482 | D:design | live | Novo elemento da tab App «Panel bar» (1.2, de TsTopBar): barra de cima ou de baixo de pági | MD18 · md18_* |
| [x] MD-483 | D:design | live | Nova família «Chevron» da tab App (1.2), definida uma vez: Primary (disco, aresta, raised: | MD18 · md18_* |
| [x] MD-484 | md-16 | live | Tocar num ponto (substitui MD-406): nenhum rótulo por cima; o número fica Selected, cantos | MD18 · md18_* |
| [x] MD-485 | md-16 | live | As listas «In this picture» / «On the model» = List row da tab App com número + lupa; `ite | MD18 · md18_* |
| [x] MD-486 | md-18 | live | Caminho (breadcrumb) na cabeça só quando se chegou por um link: substitui o subtítulo tipo | MD18 · md18_* |
| [x] MD-487 | md-18 | live | Corte do caminho: degradê à esquerda, o último nível sempre inteiro (NN/g «last level(s)») | MD18 · md18_* |
| [x] MD-488 | md-17 | live | «Ainda não existe» (substitui MD-408 nota no sítio; MD-409 Nearest fica): abre a página do | MD18 · md18_* |
| [x] MD-489 | md-17 | live | Novo elemento da tab App States › Empty, forma «Coming soon» (pílula dourada clara + ilust | MD18 · md18_* |
| [x] MD-490 | md-17 | live | «Ainda não existe» igual no ecrã e no mundo: no mundo o sítio da peça tracejado a dourado  | MD18 · md18_* |
| [x] MD-491 | md-24 | live | Mini: o Mini do cartão (MD-389) fica em baixo no lugar da barra quando nenhuma página/pain | MD18 · md18_* |
| [x] MD-492 | X:Time | live | Botão relógio no ecrã AR (em cima à direita, por baixo das definições: filtro rápido do te | MD18 · md18_* |
| [x] MD-493 | D:data | live | Vista de entrada «não dita» = uma bandeira explícita, nunca zeros: `MediaView` ganha `has_ | U-MD8a (built/engine) |
| [x] MD-494 | D:data | live | O `start_heading` do bloco panorama_360 só vale quando o registo do ficheiro não tem vista | U-MD8a (built/engine) |
| [x] MD-495 | D:data | live | O bloco chega aos registos por um campo novo de `BlockBindContext.MediaRecords` (posto pel | U-MD8a (built/engine) |
| [x] MD-496 | D:code | live | `PanoramaViewRule.From(MediaView)` não leva `northDeg`: a vista é relativa ao centro da im | U-MD8a (built/engine) |
| [x] MD-497 | D:data | live | Plano do movimento (a seco): `MediaRecordsMove.Plan` ganha `PlacePlan.Lines` com palavras  | U-MD8a (built/engine) |
| [x] MD-498 | D:editor | live | Linhas 5.1 do 3D e do 360 como construídas: 360 = Name, Group (palavras), Order, Entry vie | U-MD8a (built/engine) |
| [x] MD-499 | md-20 | live | O Guia na Média = as peças do DC como estão (U-DC4..22), uma regra de lugares para todas a | MD19 · md19_* |
| [x] MD-500 | md-20 | live | Painel grande (conversa) em qualquer página da Média: por cima do que está aberto (doca, p | MD19 · md19_* |
| [x] MD-501 | md-20 | live | Mini do Guia = A «no lugar da barra de baixo», como no ecrã AR (1.3.4 Mini position «Repla | MD19 · md19_* |
| [x] MD-502 | md-20 | live | Mostrar: alvo na parede (peça, parte, ponto) → cantos dourados + Azu ao lado (Playful) ou  | MD19 · md19_* |
| [x] MD-503 | md-20 | live | Visita guiada pára num item (MD-259): abre a página do item no sítio da tabela de entrada  | MD19 · md19_* |
| [x] MD-504 | md-20 | live | Oferta na Média: bolha do Botão Guia da barra de itens/do cartão (regras DC-48); nunca com | MD19 · md19_* |
| [x] MD-505 | md-20 | live | Ajuda da 1.ª vez (MD-240..242) fica: o balão é do Azu no lugar dele (sem 2.º Azu); o paine | MD19 · md19_* |
| [x] MD-506 | md-20 | live | Som: a voz do Guia entra no `PlaybackRule` como mais um leitor: quando o Azu fala, o vídeo | MD19 · md19_* |
| [x] MD-507 | md-20 | live | Full: os comandos (Guia incluído) saem aos 2 s (MD-286); o Mini do Guia que fala ou mostra | MD19 · md19_* |
| [x] MD-508 | md-20 | live | Tudo fechado (ecrã AR): um só Mini; o do Guia ganha enquanto fala/mostra, o do cartão (o s | MD19 · md19_* |
| [x] MD-509 | md-20 | live | «Ainda não existe» (MD-488): o Botão Guia fica, sem nota (DC-244, MD-409); se perguntas, r | MD19 · md19_* |
| [x] MD-510 | md-20 | live | Galeria, Animate e About (páginas da doca): as mesmas regras; na galeria mostrar = a doca  | MD19 · md19_* |
| [x] MD-511 | md-20 | live | Editor: nada novo; a Média lê 1.3.4 Mini position e 4.3 The guide on a card; 1.2.12 Media  | MD19 · md19_* |
| [x] MD-512 | md-20 | live | Esboços antigos com dois/três Azus ou Mini sobre os comandos (m15_gui_a, m15_gui_show, ly_ | MD19 · md19_* |
| [x] MD-513 | md-20 | live | U-MD15 adapta (lista): teto 40 % ecrã e mundo | MD19 · md19_* |
| [x] MD-514 | md-18 | superseded → MD-539 (D, dev 12 dez noite | Caminho = A «‹ From <página anterior>» + contador «n ▾» numa linha, o nome corta no fim; a | MD19 · md19_* |
| [x] MD-515 | md-19 | live, partly → MD-540 | Tocar no caminho abre «Your path | MD19 · md19_* |
| [x] MD-516 | md-19 | live | Página que já está no histórico e volta = c) regressar a ela: o ciclo apaga-se, a página v | MD19 · md19_* |
| [x] MD-517 | md-19 | live | O que entra: uma linha por página (galeria, página do item, páginas da doca, cartão de out | MD19 · md19_* |
| [x] MD-518 | md-19 | live | Nomes longos: no caminho cortam no fim com «…» (uma linha, nunca duas); na lista inteiros  | MD19 · md19_* |
| [x] MD-519 | md-19 | live | Pesquisa MD19 (registo): NN/g Breadcrumbs (lugar, não histórico; trilhos de sessão longos  | MD19 · md19_* |
| [x] MD-520 | D:code | live | U-MD6 parte-se: **U-MD6a motor** (agora, sem peles) = o estado da página do item por nível | U-MD6a/U-MD6b (built/engine) |
| [x] MD-521 | D:code | live | O caminho chama-se `MediaTrailRule` (não `MediaPathRule`: esse nome já é dos ficheiros de  | U-MD6a (built/engine) |
| [x] MD-522 | D:code | live | `MediaTrailRule`: uma linha por página {caminho, tipo (galeria | U-MD6a (built/engine) |
| [x] MD-523 | D:code | live | `MediaService.Follow(path)`: um link substitui o nível de cima (a pilha nunca cresce por u | U-MD6a (built/engine) |
| [x] MD-524 | D:code | live | Botões por tipo, só ids (sem palavras, ícones, tamanhos nem linhas: MD18 é da pele): linha | U-MD6a (built/engine) |
| [x] MD-525 | D:code | live | single_opens ligado: abrir uma galeria cuja lista (já filtrada) tem um só registo abre log | U-MD6a (built/engine) |
| [x] MD-526 | D:code | live | Toque num ponto (MD-484/485): `PointTapRule` com `item.point_label` = «entry» (omissão; op | U-MD6a (built/engine) |
| [x] MD-527 | D:code | live | Voz do Guia no `PlaybackRule` (MD-506): o leitor ganha `IsVoice`; a voz que começa pausa o | U-MD6a (built/engine) |
| [x] MD-528 | D:code | live | Estado da página do item por nível da pilha (sessão): `MediaItemState {Point, PanelStop, S | U-MD6a (built/engine) |
| [x] MD-529 | D:code | live | Regras do pacote U-MD6 sem pele: `FullViewRule` (comandos 2 s, `item.full_controls_s` novo | U-MD6a (built/engine) |
| [x] MD-530 | D:code | live | O `ZoomPanRule` passa do Card para a Média (mesma API, os seus testes mudam de casa sem mu | U-MD6a/U-MD6b (built/engine) |
| [x] MD-531 | md-20 | live | Saídas do Mini do Guia (o painel dobrado, DC-85/278) = A «‹ dobra | R1 · 0x_* |
| [x] MD-532 | md-20 | live | Mini da visita (TsMini, cara do Guia, `GuideMiniFace`) com as mesmas saídas: ✕ à esquerda  | R1 · 0x_* |
| [x] MD-533 | md-20 | live | Dobrado no botão: tocar no Botão Guia = o painel grande cresce dele (DC-43); um novo «most | R1 · 0x_* |
| [x] MD-534 | md-20 | live | Coerência Mini ↔ DC (pergunta dele): o Mini do MD19 = o painel dobrado do DC tal como cons | R1 · 0x_* |
| [x] MD-535 | md-20 | live | Merge MD19 ↔ Guia (DC): um só grafo «o Guia em todas as páginas» (md20_flow) substitui o m | R1 · 0x_* |
| [x] MD-536 | md-20 | live | Ordem DC-199 ganha a ajuda da 1.ª vez (MD-505): tu › painel aberto › Guia a falar › Guia a | R1 · 0x_* |
| [x] MD-537 | md-20 | live | Mostrar um azulejo da galeria (MD-510) = cantos dourados (`TsShowFrame`, DC-173/197) em ve | R1 · 0x_* |
| [x] MD-538 | md-20 | live | Oferta (DC-48): a lista «nunca» ganha som da média a tocar, Full e ajuda da 1.ª vez (MD-50 | R1 · 0x_* |
| [x] MD-539 | md-18 | live | Caminho = D (decisão dele): «<início do caminho> › … › <página anterior>», uma linha, desv | R1 · 0x_* |
| [x] MD-540 | md-19 | live | «Your path history» (comentário 4) = A «a cabeça desce»: a cabeça (✕ | R1 · 0x_* |
| [x] MD-541 | md-19 | live | Unity da lista: `CardMenuOverlay` (véu + painel, tocar no véu fecha) é o precedente: a lis | R1 · 0x_* |
| [x] MD-542 | md-19 | live | Editor MD20: nada novo; 7.1 › The guide's panel › Show while talking (ajuda) ganha «‹ fold | R1 · 0x_* |
| [x] MD-543 | md-19 | live | Dados MD20: nada novo na framework/app/parede; o caminho = visitante só durante a visita ( | R1 · 0x_* |
| [x] MD-544 | md-18 | live | Afinação da D (proposta ao lado da decisão dele, MD-539): a raiz cede primeiro: no máx. 30 | R1 · 0x_* |
| [x] MD-545 | D:code | live | O estado da página do item guarda também `PanelScroll` e `At` (tempo), para a página volta | U-MD6a (built/engine) |
| [x] MD-546 | X:AppShell (U-AP1) | live | U-AP1 = um bloco AppShell antes do U-MD6b: U-AP1a motor (Opus: linhas do `RouterRule`, por | lead |
| [x] MD-547 | X:AppShell (U-AP1) | live | Leitura do NB-72 com NB-64/66: `RouterState.Screens` = a lista de ecrãs de hoje renomeada  | lead |
| [x] MD-548 | X:AppShell (U-AP1) | live | Ordem do Back (NB-69, ‹ e o do sistema iguais): sobreposições › uma linha (quando há págin | lead |
| [x] MD-549 | X:AppShell (U-AP1) | live | Endereços das páginas da Média (NB-74): item = `<sujeito>/m:<id>`; galeria = o bloco de on | lead |
| [x] MD-550 | X:AppShell (U-AP1) | live | «substituída por AP1 §1 (dev 12 dez)»: o degrau do cartão volta (no estado da linha) | lead |
| [x] MD-551 | X:AppShell (U-AP1) | live | Aterragem do Guia (NB-67): `BeginGuide/EndGuide` à volta do `GuideActions.ShowPath`; as vi | lead |
| [x] MD-552 | X:AppShell (U-AP1) | live | Palavras (NB-82): `main_bar_wall` = «Home»/«Início»; nome do ✕ por base `path_close_home/e | lead |
| [x] MD-553 | X:AppShell (U-AP1) | live | Editor do caminho: a linha só de leitura «The path» entra no U-AP1b em 1.2.4 (sempre fora  | lead |
| [x] MD-554 | item | live | MD-281 (tipo | U-MD6b (built/engine) |
| [x] MD-555 | D:code | live | U-MD7 parte-se: U-MD7a motor (agora: a mudança da reprodução única para a Média, `SegmentB | U-MD7a (built/engine) |
| [x] MD-556 | D:code | live | A mudança (MD-27, 311): `Media/Runtime/Playback/` recebe `CardVideoService`, `IVideoOutput | U-MD7a (built/engine) |
| [x] MD-557 | D:code | live | `SegmentBarRule` (MD-97, 231, 343): `Layout(capítulos, duração, largura, folga 3 pt, atual | U-MD7a (built/engine) |
| [x] MD-558 | D:code | live | `AudioPictureRule` (MD-64, 102, 324): `Of(registo)` → Effect (vazio) | U-MD7a (built/engine) |
| [x] MD-559 | D:code | live | `AnimationViewRule` (MD-116, 139, 140, 153): `OnAnimate(estado, animações, plays_first, sc | U-MD7a (built/engine) |
| [x] MD-560 | D:code | live | Editor U-MD7a: 1.2.12 › Animation view › «Scrolls to the list» (`animate.scroll_to_list`,  | U-MD7a (built/engine) |
| [x] MD-561 | D:code | live | `SegmentBarRule`: um primeiro capítulo depois de 0 abre a barra com um segmento sem nome ( | U-MD7a (built/engine) |
| [x] MD-562 | D:code | live | `AudioPictureRule`: o Carrossel mostra a imagem do capítulo (o índice do capítulo, preso à | U-MD7a (built/engine) |
| [x] MD-563 | D:code | live | `ClipLengthReader` fica no Cartão (lê os campos de um bloco: `BlockFieldReader`, `ReadingT | U-MD7a (built/engine) |
| [x] MD-564 | D:code | live | `audio_when_another_starts` (texto do Cartão) lê-se como bool num só sítio: `CardOptions.Q | U-MD7a (built/engine) |
| [x] MD-565 | P:process | live | Plano final = domains/media/_media.md; screens/ mudou; plano U-MD = ponteiro | MD-F |
| [x] MD-566 | md-20 | superseded → MD-569 | Mini do Guia = regra do cartão (barra fica, Mini por cima) | MD-F |
| [x] MD-567 | md-01 | live | Galeria sem caminho; item com caminho desde o nível 3 | MD-F |
| [x] MD-568 | md-30 | live | md-30 precisa de print novo antes do U-MD13 | MD-F |
| [x] MD-569 | md-20 | live | Mini do Guia = Mini e painéis do Guia/DC; posição pelo espaço (ecrã com espaço: acima da barra; mundo/doca: sobre a barra principal) | U-MD15 |
| [x] MD-570 | item | live | U-MD6b leva a parte do item do U-MD3b; duas rondas (peças da tab App; a página) | U-MD6b |
| [x] MD-571 | F:flows | live | A página do item é aberta pelo `AppMediaHost`; o cartão nunca a hospeda | U-MD6b |
| [x] MD-572 | item | live | Prints com a cabeça antiga (md-12/16/17/23) leem-se com a cabeça do md-09 | U-MD6b/7b/8b |
| [x] MD-573 | D:code | live | U-MD7b: peças novas da Média; vistas de vídeo/áudio do cartão ficam clientes; face Média do Mini = `CardMiniFace` | U-MD7b |
| [x] MD-574 | D:code | live | U-MD8b passo 1: o dono das pré-visualizações passa do Cartão para a Média | U-MD8b |
| [x] MD-575 | D:code | live | U-MD9 parte-se: 9a motor (regras, fonte, família, linhas) · 9b pele | U-MD9a/U-MD9b |
| [x] MD-576 | P:process | live | Ordem dos motores: U-MD9a antes do U-MD5a, nunca juntos | U-MD9a/U-MD5 |
| [x] MD-577 | item | live | Discos da cabeça da página: o tamanho é do cliente (`PageTopBar.SetDiscs`), M (44 pt) na página do item da… | U-MD6b |
| [x] MD-578 | D:design | live | Ícones da página do item à frente do Lab no `UiIcons`: «on_wall» (placa + seta, o `onWall` da maqueta LY-MD… | U-MD6b |
| [x] MD-579 | item | live | Blocos About no painel do item: a Média não referencia o Cartão; o `AppMediaHost` dá ao `MediaItemPanel` um… | U-MD6b |
| [x] MD-580 | D:data | live | `MediaRecordsMove` ganha um filtro de tipos (before_after agora; audio_guide no U-MD7b; o `start_heading` d… | U-MD6b |
| [x] MD-581 | md-07 | live | Um só deslizador de então e agora: `ThenNowRule` (Média, puro: posição da pega, limites, quantidade do Fade… | U-MD6b |
| [x] MD-582 | D:design | live | `TsPictureLink` (MD-205) entra no Services.Ui na forma por omissão (miniatura | U-MD6b |
| [x] MD-583 | D:code | live | A página do item monta-se numa camada de páginas do `AppScreensHost` (por cima dos ecrãs, por baixo das sob… | U-MD6b |
| [x] MD-584 | D:code | live | Palavras da Média num ficheiro próprio `Media/Runtime/Words/Media.words.json` (tipos, comandos, «In this pi… | U-MD6b |
| [x] MD-585 | D:design | live | Rótulos dos botões (MD-478): «Always» fixo por agora; a opção «When they fit» e a linha 1.2 Buttons › Label… | U-MD6b/U-MD7b |
| [x] MD-586 | md-03 | live | O rótulo «0:21 / 0:55» sempre visível (MD-231) é substituído pelas maquetas integradas (MD-F): as linhas do… | U-MD7b |
| [x] MD-587 | md-03 | live | A velocidade é um comando `speed` do `KindCommandsRule` (vídeo e áudio, primeiro da linha, só no ecrã); o v… | U-MD7b |
| [x] MD-588 | md-08 | live | As animações desenham-se por uma costura (`AnimationOverlay.Painter`); sem pintor o quadro fica parado e o… | U-MD7b/U-MD9b |
| [x] MD-589 | D:design | live | `TsListRow` ganha Expanded, About e Progress (a lista «Watch it come alive | U-MD7b |
| [x] MD-590 | md-24 | live | As faixas da Média levam uma marca (`AudioTrack/VideoTrack.Media`) e sobrevivem ao `CardShown`/`CardClosed`… | U-MD7b |
| [x] MD-591 | D:editor | live | Words no áudio liga a transcrição no painel (linha acesa); CC no vídeo liga a legenda sobre o quadro; as le… | U-MD7b/U-MD12 |
| [x] MD-592 | D:data | live | O movimento audio_guide (MD-303) escreve o título EN do bloco no `name` do registo; um lugar mais tarde com… | U-MD7b |
| [x] MD-593 | md-04 | live | O disco do Effect mostra `preview.image`, senão um material; o vídeo flutuante (`FloatingVideo`, camada das… | U-MD7b |
| [x] MD-594 | md-03 | live | Uma tecla do tempo ligada (CC, Words) usa o aspeto escolhido da maqueta (anel no acento, fundo claro, ✓ ant… | U-MD7b |
| [x] MD-595 | md-23 | live | Full de um tipo do tempo: uma linha, 1x ‹10 ▶ 10› CC + Full; Compose e On the wall voltam ao sair do Full | U-MD7c |
| [x] MD-596 | md-04 | live | A transcrição mostra as linhas do capítulo até à acesa (as seguintes esperam) e o painel segue a linha aces… | U-MD7c |
| [x] MD-597 | md-25 | live | «Explore all N ›» do bloco Best of mantém o comportamento de hoje da galeria do cartão (o `PictureViewer` s… | U-MD12/U-MD4b |
| [x] MD-598 | P:process | live | A porta de pele do U-MD2b e do U-MD3b = MD-565 (os ecrãs canónicos de `domains/media/screens/` são a referê… | U-MD2b/U-MD3b |
| [x] MD-599 | D:code | live | U-MD3b sem a aba de botões: `TsOrnament`, `OrnamentAnchorRule`, `CommandRowsRule` e o anfitrião da World pa… | U-MD3b/U-MD10 |
| [x] MD-600 | md-11 | live | U-MD5 parte-se: **U-MD5a motor** = `TimelineLanesRule` (as faixas = `PeriodBarRule.Points`, os itens por `G… | U-MD5a/U-MD5b |
| [x] MD-601 | F:flows | live | A coluna ‹/✕ da tabela de entradas (MD-326) é do caminho da app: ‹ = `RouterRule.Back` (uma linha), ✕ = `Cl… | U-MD12 |
| [x] MD-602 | md-25 | live | Best of com 4 destaques: a maqueta md-25 mostra 1 grande + 2 (não os «1 + 3» da MD-156); com um 4.º destaqu… | U-MD12 |
| [x] MD-603 | P:process | live | O U-MD12 corre depois do U-MD8b-1 e do U-MD8b-2 (os mosaicos 3D e 360 do Best of usam o dono das pré-visual… | U-MD12 |
| [x] MD-604 | md-25 | live | O bloco Best of automático (`MediaHighlightsRule.Blocks`, `media.blocks` vazio = Auto) fica em 1.º na secçã… | U-MD12 |
| [x] MD-605 | D:data | live | `short_name` (pergunta 3 de 14 dez): campo opcional do lugar, por língua, palavras do visitante (Places 3.3… | U-MD12 |
| [x] MD-606 | P:process | live | Ordem dos próximos blocos da Média (um dono do Unity): U-MD8b-1 → U-MD8b-2 → U-MD2b (mexe também na `MediaI… | all next blocks |
| [x] MD-607 | D:design | live | Selecionado da maqueta (md-08 Animate, md-23 Full, md-24 ❚❚, as teclas CC/Words da MD-594: anel no acento,… | U-MD2b |
| [x] MD-608 | D:code | live | U-MD2b não refaz o que já existe: `TsPictureLink` (forma por omissão), `TsListRow` Expanded/About/Progress,… | U-MD2b |
