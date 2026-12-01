using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    // One voice set's manifest for one language (Content/Voice/<set>/<lang>/manifest.json, the Addressables group "voice-<set>-<lang>";
    // guide.schema.json's voice.set): every rendered line, keyed by its text hash. Imported from the Lab's voicebench/out/voicesets.js
    // (its structure only: sets [{id, provider, voices {en, pt}, label, files {key: {src, text, lang, recipe?, words [[s, e], ...],
    // mouth?}}}]); the clip's Addressables key is "<set>/<lang>/<key>". The key is Services.VoiceLineKey.Key(lang, text, recipe):
    // FNV-1a of "lang|text" (or "lang|recipe|text"), the same key voicebench writes, so a clip is found by what it says (a content
    // freeze before rendering: _6.0 section 8).
    // Its lines are Services.VoiceLineEntry (a Services record: VoiceLineKey and ReadAlongRule read it, and Services cannot see Data).
    // Inert: JsonUtility reads it (the word times flattened to one float list, start and end per word, since it cannot read nested
    // arrays); VoiceLineKey and ReadAlongRule are the rules.
    [Serializable]
    public class VoiceSetManifest
    {
        public string format = "voice-set";
        public int version = 1;
        public string id = "";
        public string provider = "";
        public string lang = "";

        // The set's voice for this language (the live voice derives from it: GuideVoiceResolver)
        public string voice = "";

        // How the set is named to visitors ("Ryan - Duarte (Azure)"); built from the voices when empty
        public string label = "";
        public List<VoiceLineEntry> lines = new List<VoiceLineEntry>();
    }
}
