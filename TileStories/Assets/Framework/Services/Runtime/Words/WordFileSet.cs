using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Services
{
    // The framework's word files as one list asset, loaded by name at boot (the theme's pattern: Resources/TileStories/Words/Words).
    // Each entry is a domain's <Domain>.words.json, kept at its home (Assets/Framework/<Domain>/Runtime/Words/); the words importer
    // rebuilds the list from every such file (WordImportMenu), never a hand edit. Read() parses them into the word table's layer.
    public sealed class WordFileSet : ScriptableObject
    {
        public const string ResourcePath = "TileStories/Words/Words";

        public List<TextAsset> files = new List<TextAsset>();

        // The app's set, or null when Resources holds none
        public static WordFileSet Load() => Resources.Load<WordFileSet>(ResourcePath);

        // Every listed file as its record, in the list's order (a missing or unreadable entry is skipped)
        public List<WordFile> Read()
        {
            var read = new List<WordFile>();
            foreach (var file in files)
            {
                if (file == null) continue;
                var record = JsonUtility.FromJson<WordFile>(file.text);
                if (record != null) read.Add(record);
            }
            return read;
        }
    }
}
