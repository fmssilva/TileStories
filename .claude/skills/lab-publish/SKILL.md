---
name: lab-publish
description: Architect publishes the TileStories Lab artifact (link 7JRP5QuZwQNg3592A59ATc) from a staged build, in parts, without keys.
---

# Lab publish (Architect)
- Link: `https://claude.ai/artifact/7JRP5QuZwQNg3592A59ATc`; always republish over it. Capabilities: sample, db (voicerate rules), user, downloads.
- Builder in `src/` → publish from a clean copy of HEAD (copy `lab_src/node_modules` in).
  - `git archive HEAD proj_guides/_4.2_TileStories_Lab tools | tar -x` into a SHORT path (`C:/Users/franc/AppData/Local/Temp/tsp/src`; the scratchpad path breaks Windows' path limit in build.py).
  - Also copy in (outside the archive): `lab_src/assets/` (untracked media), `lab_src/stage_hero/`, `TileStories/.../Resources/TileStories/CardMedia/{models,panoramas}`, `proj_guides/mascote/3d`, `EditorIndex.json` from HEAD (`git show`).
  - `python build.py` then `tools/publish.py --stage`; copy the changed parts (page + `assets/`) into the scratchpad as `root` (publish reads only there).
- `python tools/publish.py --stage <scratchpad dir>` → Artifact publish, `root` = that dir, `files` as a list, in parts (64 MB / 255 files a call; omitted files kept).
- Web types only: models as `<id>.glb.js`.
- Check the stage holds no key (only public voice ids match `.secrets/keys.env`).
