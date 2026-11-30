# voicebench: the guide's narration, rendered once with a provider's voice

The guide's lines are rendered at authoring time into audio files, each with every word's start and end. The Lab's voice service
(`lab_src/src/services/voice.js`; Guide › 1 · The mascot › Voice › The voice) plays them as the app will, and the Voice test compares
voices blind. The Unity app reads the same files: one MP3 and a word-times list per line, found by what the line says.

## The accounts and keys

- **Accounts:** the steps for each one (Azure Speech F0, ElevenLabs, Google AI Studio) are in
  [`__Services_And_Keys.md`](../../__Services_And_Keys.md).
- **Keys:** they are read from the workspace's one key file, `.secrets/keys.env`, which git ignores. Copy
  `.secrets/keys.env.example` to start it.
- **Voices:**
  - Azure pt-PT: Raquel, Duarte and Fernanda. Azure en-GB: Sonia, Ryan, Libby and others.
  - ElevenLabs: a voice id from the Voice Library (filter: Portuguese, Portugal accent).
  - Gemini: its prebuilt voices.

## Rendering

```
node export_script.js                                                  # every line the guide says (the Lab's registry) -> script.json
pip install azure-cognitiveservices-speech                             # once, for Azure
python render.py azure  --en en-GB-SoniaNeural --pt pt-PT-RaquelNeural
python render.py azure  --en en-GB-RyanNeural  --pt pt-PT-DuarteNeural
python render.py eleven --en <voice id> --pt <voice id>
python render.py gemini --en Kore --pt Kore               # needs: pip install lameenc (MP3)
```

- **Gemini TTS** (`gemini-3.8-flash-tts`, the AI Studio key):
  - **Word times:** it gives none, so they are estimated by characters over the part of the audio with sound, and the set is
    marked `timings: estimated`.
  - **Style direction:** in square brackets before the text. It is followed and not read aloud, but a direction ending in a
    colon is spoken (the line 11.5 s against 6.8 s): never end one with a colon.
  - **Free tier:** about 10 requests a minute, so a 7 s pause between lines, and a retry after 20 s on a 429.
  - **Daily cap:** 10 requests a day for each TTS model, so a full set (both languages, every
    audience) needs the paid tier, a few cents a set. Gemini is developer-only: its partial set is not kept.
  - **Voices:** the prebuilt ones (Kore, Puck, Charon, Fenrir, Aoede…). The accent comes from the direction (European
    Portuguese, Lisbon).

- **Output:** `out/<set>/` (MP3 + `set.json`) and `out/voicesets.js`, which the Lab loads.
- **The script** (`script.json`, from `export_script.js`): the Lab's line registry (`services/voice-coverage.js`'s `voiceLines()`): every
  line a module of the guide says, each with where it is said and its owner, for the Ribeira wall's four points with a card, both
  languages, every audience, and every count a game can say (the quiz's score for each number of questions, Don't say it!'s result and
  its callback for each slip count, its false taps 3 to 12). Lines made as the visitor plays or asks (the answers, a year's distance, the
  points in view) are live and never in it. 2792 lines, 216,376 characters.
- **The sets:** `azure-ryan-duarte` (the guide's default) covers the whole script (every line with the mouth's curves) and is the
  only set rendered and published from 2026-11-27 (the developer: the Lab version's 256 MiB; size work waits for Unity).
  `azure-sonia-raquel` stays on this computer as it was (1773 lines, 2026-11-27), never published (`tools/publish.py` `HOME_ONLY_SETS`). The ElevenLabs set `eleven-hpp4j3vqnfwauoo0d1us-ejartsrf33xovlh9hmuy` (Luis, pt-PT, and
  Bella, en-US; Multilingual v2) keeps its 58 lines: it is a developer option (Creator plan credits), not offered to visitors. The Edge
  sets are this computer's only (`out-private/`). Each set keeps a few lines whose text has since changed (harmless, a few KB).
- **Rendering what is missing:** after a change of words, `node export_script.js`, then `render.py` for each Azure set: a line already
  rendered with the same text is skipped, `--mouth` renders again an Azure line kept without the mouth's curves. Then pack both sets in
  one call: `python pack.py azure-ryan-duarte azure-sonia-raquel` (a call writes `packs.js` with only the sets named in it).
- **Install:** `python -m pip install azure-cognitiveservices-speech` (plain `pip` on this computer installs into a conda
  environment, not the Python that runs `render.py`).
- **The mouth's curves (Azure):** each Azure line keeps `mouth`: Azure's facial blend shapes as open / round / wide, 30
  frames a second, three characters a frame (`MOUTH_ALPHA`). `--mouth` renders again the Azure lines kept without them.
- **Size:** the whole script is 216,376 characters a voice (both languages, every audience), about 43.3 % of Azure F0's month.
- **edge** (`python render.py edge ...`): Microsoft Edge's online Read Aloud voices, the same voices as Azure.
  - It is an undocumented service with no licence, so it writes to `out-private/` (ignored by git, never published) for a
    private A/B on this computer only.
  - Use Azure F0 for anything kept.

## Publishing

- The Lab (over `lab_src/tools/serve.py`, from disk, and published) loads `voicebench/out/voicesets.js` and the audio beside it;
  how the Lab publishes: `lab_src/README.md`, "Publish".
- **Packs:** the published Lab is one artifact holding at most 511 files, and each Azure set has 819 lines. So `python pack.py
  azure-ryan-duarte azure-sonia-raquel` packs both sets' MP3s into a few scripts of data URIs (`out/<set>/pack-N.js`, about 7 MB each,
  listed in `out/packs.js`; git-ignored, made again before each publish, both sets in one call). The page loads them when it is not
  opened from this computer; over `tools/serve.py` or from disk it reads the MP3s directly.
- Publish `voicesets.js`, `packs.js` and the packs with the page (the Architect does it with the Artifact tool's `files`); the
  older sets' MP3s stay published one file each.
- The Voice test's scores are saved in the published Lab's shared data, each listener's own.
