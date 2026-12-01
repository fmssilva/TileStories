---
name: lab-publish
description: Architect publishes the TileStories Lab artifact (link 7JRP5QuZwQNg3592A59ATc) from a staged build, in parts, without keys.
---

# Lab publish (Architect)
- Link: `https://claude.ai/artifact/7JRP5QuZwQNg3592A59ATc`; always republish over it. Capabilities: sample, db (voicerate rules), user, downloads.
- Builder in `src/` → publish from a clean worktree of HEAD (copy `lab_src/node_modules` in).
- `python tools/publish.py --stage <scratchpad dir>` → Artifact publish, `root` = that dir, `files` as a list, in parts (64 MB / 255 files a call; omitted files kept).
- Web types only: models as `<id>.glb.js`.
- Check the stage holds no key (only public voice ids match `.secrets/keys.env`).
