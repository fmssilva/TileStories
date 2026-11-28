# Services and keys

Every outside service TileStories uses has an entry here, with:

- its account and where its key comes from;
- what reads the key;
- what it costs;
- how to replace the key.

The studies behind the choices are [_3.4 The Guide](_3.4_The_Guide_Study.md) (voices), [_3.6 Guide Agent](_3.6_Guide_Agent_Study.md)
(the live agent) and [_3.7 Mascot Pipeline](_3.7_Mascot_Pipeline_Study.md) (3D and Blender).

## 1. Where the keys live

- **One file:** every key is in `TileStories/.secrets/keys.env`.
  - git ignores the folder; only `keys.env.example` (the same names, empty) is committed.
  - Never copy a key into another file of the repo, a doc, a test or a commit message.
- **Readers:**

| Reader | What it takes | How |
|---|---|---|
| `voicebench/render.py` | Azure, ElevenLabs, Gemini | Reads `.secrets/keys.env` (the environment wins when a variable is set there). |
| The local Lab (file://) | Gemini, Anthropic | `lab_src/keys_local.py` writes `keys.local.js` beside the Lab pages (git ignores it). The Lab's Services panel shows which keys it found, never the key itself. |
| The published Lab (claude.ai) | none | The live agent answers through Claude, through the artifact's own `sample` capability. No key is ever published. |
| The Unity Editor (to build, with the agent's Unity step) | Gemini, Anthropic, Azure, ElevenLabs | A menu item imports `.secrets/keys.env` into EditorPrefs (this machine only), for Editor tests; a build check fails a build whose assets hold a key. |
| The app on a phone | none | The phone asks our token service (a Cloudflare Worker, to build), which holds the keys as secrets. A key in an APK can be read by anyone. |

## 2. The services

Status as of 2026-11-03.

| Service | Used for | Key name(s) | Status | Cost and limits |
|---|---|---|---|---|
| **Google AI Studio** (Gemini) | the agent's model in the local Lab, embeddings for the library, TTS voices | `GEMINI_API_KEY` | **Working.** Text, embeddings and TTS answer. The local Lab's Ask Azu runs on it (Flash-Lite: first words in about 2 s, about $0.0013 a question). A page opened from a file may call it (CORS allows origin `null`). | Free tier for development only: Google may use the data, and EEA users need the paid tier. Text free tier: limits per Google Cloud project (not per key), shown in AI Studio > Rate limits; they reset at midnight Pacific time, and per-minute limits are low (Run all scenes asks two model steps per scene). On a 429 the Lab says `rate_limited`. TTS free tier is 10 requests a day for each model, so voices come from Azure. |
| **Gemini API paid tier** (media) | Omni video, Nano Banana images (the heroes; January's content) | `GEMINI_API_KEY` (the same key) | **Paid Tier on** (2026-11-28): the project TileStories, prepaid about €20 | Prepaid credits expire a year after purchase; the API stops at a zero balance (no surprise bills). Drafts first (`_4.4` §4.6). The Google Cloud $300 welcome credit does not pay for the Gemini API (nor, since 2026-11-16, Gemini on Vertex). |
| **fal.ai** | models Google does not sell: Wan VACE (masked video), Kling, SAM 3, TRELLIS.2, Rodin | `FAL_KEY` | Credit bought (2026-11-28); the key to create | Pay per use from prepaid credits (bought credits last 365 days; bonus credits as the billing page says). About $17 a wall in the recommended mix (`_4.4.1` §8). |
| **Anthropic** (Claude) | the recommended agent model (Haiku 5.5) for the app and the user study | `ANTHROPIC_API_KEY` | Not created | Pay as you go; prompt caching cuts the library's cost. |
| **Azure Speech** (Azure for Students) | recorded voices with exact word times (pt-PT Raquel, Duarte, Fernanda; en-GB Sonia, Ryan) | `AZURE_SPEECH_KEY`, `AZURE_SPEECH_REGION` | **Working** (2026-11-03): a Speech resource, region `germanywestcentral`. The Raquel + Sonia and Duarte + Ryan sets are rendered (every line) and published with the Lab. | F0: 0.5 M neural characters a month, free. A full set is about 5,200 characters. |
| **ElevenLabs** | recorded voices with word times (`with-timestamps`); the live answers' voice (`v9a`) | `ELEVENLABS_API_KEY`, `ELEVENLABS_VOICE_PT`, `ELEVENLABS_VOICE_EN` | **Working** (2026-11-04): the Creator plan (131,000 characters a month, reset on the 3rd); the voices are Luis (pt-PT, professional) and Bella (en-US, premade); a full set is published | Free: 10k characters a month, non-commercial. Starter: $6 a month. Creator: the developer's plan. |
| **3D generators** (Hyper3D Rodin, Hunyuan 3D, Tripo, Meshy) | the cat mascot from its picture, inside Blender (blender-mcp add-on) | the add-on's own fields (not `.secrets`); `MESHY_API_KEY`, `TRIPO_API_KEY` for scripts | None set. The add-on's shared Rodin trial key is empty (`API_INSUFFICIENT_FUNDS`, 2026-11-03). | Free by hand on Meshy's or Tripo's web (download the GLB). API keys: see `_3.7` section 9. The tile-Azu needs none (modelled by script). |
| **Cloudflare Workers** (later) | the token service and the agent's loop for the app | none here: the keys go into the Worker's secrets | Not created | The free plan covers a study. |

### What else the ElevenLabs key allows (every endpoint is enabled), to test later

- **Speech to Text (Scribe):** the talk button's recogniser, where the phone's own one is poor (pt-PT).
- **Forced Alignment:** exact word times for any audio and its text. It would give the Gemini set real times instead of
  estimated ones.
- **Sound Effects:** Azu's earcons (listening, thinking, a found point), from a text prompt.
- **Music:** the soft bed under the narration.
- **Voice Design:** a voice made from a description ("a warm Lisbon museum guide") as Azu's own voice.
- **Voice Isolator:** cleans a recorded human narrator.
- **Dubbing:** the English narration into Portuguese with the same voice.
- **ElevenAgents:** a voice-native conversation mode (`_3.6` section 2).
- The key has "Auto-disable if leaked" on; keep it on.

### Claude: the subscription and the API

- **The developer's Pro/Max plan already serves:** the published Lab's Ask Azu, which runs on the viewer's own plan through
  the artifact's `sample` capability (no key, no cost per token), and Claude Code.
- **The plan has no API key.** An app used by other people (the user study, the stores) needs an API key from the Console,
  billed by tokens and separate from the plan. Haiku 5.5 is about $0.001 a question (`_3.6` section 6).
- **On this computer,** the local Lab can use Gemini (free tier, development only) or the Claude API key, when one exists.

## 3. What the developer does, account by account

What the Architect does after each one is in *italics*.

### Google AI Studio: done

The key is in `.secrets/keys.env`.

*The Architect renders the Gemini voices and runs the live agent in the local Lab with it.*

### Azure Speech (about 5 minutes)

1. Open https://portal.azure.com, signed in with the FCT NOVA account.
2. **Create a resource** > search **Speech** > **Create**.
3. Fill in the form:
   - **Subscription:** Azure for Students.
   - **Resource group:** new, e.g. `tilestories`.
   - **Region:** West Europe.
   - **Name:** e.g. `tilestories-speech`.
   - **Pricing tier:** **Free F0**.
4. **Review + create** > **Create**, then **Go to resource**.
5. **Keys and Endpoint:** copy **KEY 1** into `AZURE_SPEECH_KEY`, and **Location/Region** (e.g. `westeurope`) into
   `AZURE_SPEECH_REGION`.

*The Architect renders two Azure sets (Sonia/Raquel and Ryan/Duarte) and publishes them. They become the default, with exact
word times.*

### ElevenLabs (about 5 minutes)

1. Create the API key:
   1. Go to https://elevenlabs.io > the profile (bottom left) > **API Keys** > **Create API key**.
   2. Allow **Text to Speech** and **Voices: read**.
   3. Copy the key into `ELEVENLABS_API_KEY`.
2. Pick the voices:
   1. Go to **Voices** > **Voice Library**.
   2. Filter by language Portuguese and accent Portugal. Listen, then **Add to my voices**.
   3. On the voice, copy its id into `ELEVENLABS_VOICE_PT`.
   4. Do the same for an English voice, into `ELEVENLABS_VOICE_EN`.
3. Optionally, connect the MCP so Claude Code can browse voices and make sound effects:
   1. In a terminal, run `claude mcp add --scope user --transport http elevenlabs https://api.elevenlabs.io/v1/mcp`.
   2. In the VS Code Claude panel, type `/mcp` > elevenlabs > **Authenticate**.
   3. The MCP signs in with the account and needs no key. The renderer still uses the API key, because only the API returns word
      times.

*Done (2026-11-04): the ElevenLabs set (Luis + Bella) is rendered and published. Bella is American English; for a British
voice beside the Azure sets, put another voice id in `ELEVENLABS_VOICE_EN` and render again.*

### Anthropic (when the agent moves to the app)

1. Go to https://console.anthropic.com > **API Keys** > **Create Key**.
2. Copy the key into `ANTHROPIC_API_KEY`.
3. Add a few dollars of credit and set a monthly limit (**Limits**).

*The Architect switches the local Lab's agent to Haiku 5.5 to compare it with Gemini, then uses it in the token service.*

### Blender and the blender-mcp server (for the 3D mascot)

1. Install Blender 4.x from https://www.blender.org/download.
2. Install `uv`. In PowerShell, run `powershell -ExecutionPolicy ByPass -c "irm https://astral.sh/uv/install.ps1 | iex"`.
3. Install the add-on:
   1. Download `addon.py` from https://github.com/ahujasid/blender-mcp.
   2. In Blender, open **Edit > Preferences > Add-ons > Install from disk** and pick `addon.py`.
   3. Enable **Interface: Blender MCP**.
4. Connect: in the 3D view press **N** > **BlenderMCP** tab > **Connect to Claude**.
5. Register the server in a terminal: `claude mcp add --scope user blender -- uvx blender-mcp`.
   - Always use `--scope user`. Without it, the server is saved for the folder as the terminal spells it
     (`C:/Users/...`), while VS Code opens the same folder as `c:/Users/...`. To Claude Code those are two projects, and the
     chat never sees the server (found on 2026-11-03).
6. Start a new conversation in the VS Code Claude panel (servers load when a conversation starts). Blender must stay open,
   with the add-on connected (port 9876), while the Architect uses it.

*The Architect builds the tile mascot in Blender, rigs it and exports GLB/FBX for Unity (see _3.7).*

### fal.ai (about 3 minutes)

1. fal.ai > Settings > Developer > **API Keys** > Create API key.
2. Name `TileStories`; Expiration: none (or a year); IP allowlist: off (a home IP changes).
3. Permissions: the preset **API** (Recommended: model execution, workflows, storage). Optional in Custom: Balance › Read and Usage › Read, so a script can show the spend.
4. Copy the key at once (it is shown once) into `FAL_KEY=` in `.secrets/keys.env`. Never paste it in a chat.

*The Architect's hero agent runs H5 (Wan VACE and Kling) and the cut-outs with it, drafts first.*

### Meshy or Tripo (optional)

1. Create the account:
   - Meshy: https://www.meshy.ai > **API**.
   - Tripo: https://platform.tripo3d.ai > **API Keys**.
2. Copy the key into `MESHY_API_KEY` or `TRIPO_API_KEY`.

*The Architect sends a picture from `proj_guides/mascote/` and imports the model.*

## 4. Replacing the keys

Do this once the whole system works. Every key is replaced in one file, and nothing else in the repo changes. A key goes
only into `.secrets/keys.env`, never into a script, even for a moment: `keys_local.py` is committed.

1. **Gemini, Azure and ElevenLabs:** all three keys were shown in a chat on 2026-11-03, so all three are replaced.
2. **Gemini:**
   1. In https://aistudio.google.com > **API keys**, delete the current key.
   2. **Create API key** in the same project.
   3. Paste it into `GEMINI_API_KEY`.
3. **Every other key:** create a new one in its console, paste it into `.secrets/keys.env`, then delete the old one.
4. Run `python proj_guides/_4.2_TileStories_Lab/lab_src/keys_local.py` so the local Lab picks up the new keys.
5. Check that each key answers by running `python proj_guides/_4.2_TileStories_Lab/lab_src/keys_local.py --check`. It prints `ok` or
   the HTTP error for each service, never the key.
6. If a key ever reaches a commit:
   1. Delete it in its console first, since the history keeps it.
   2. Then remove it from the repo.
