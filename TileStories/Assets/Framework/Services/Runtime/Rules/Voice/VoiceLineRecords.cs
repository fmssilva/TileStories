using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // One rendered line of a voice set (Data.VoiceSetManifest holds them). SERVICES-OWNED, as M2's ScopeCell and MediaRecord: the voice
    // rules in Services read it, and the Data document holds a list of it (Data references Services, never the other way).
    [Serializable]
    public class VoiceLineEntry
    {
        public string key = "";
        public string text = "";
        public string recipe = "";

        // Each word's start and end in seconds at speed 1, one pair per whitespace word of the text: [s0, e0, s1, e1, ...]
        public List<float> words = new List<float>();

        // The mouth curve (the Lab's base-36 string), for the mascot's lips; "" = none
        public string mouth = "";
    }

    // A line's recording found in a set: its entry, and whether it is the plain recording standing in for a recipe's (the service says
    // "no Secret line recording in Ryan - Duarte yet: its normal recording")
    public sealed class VoiceLineFound
    {
        public readonly VoiceLineEntry Entry;
        public readonly bool Plain;

        public VoiceLineFound(VoiceLineEntry entry, bool plain)
        {
            Entry = entry;
            Plain = plain;
        }
    }
}
