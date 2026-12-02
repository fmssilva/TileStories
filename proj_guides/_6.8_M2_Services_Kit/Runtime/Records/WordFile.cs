using System;
using System.Collections.Generic;

namespace TileStories.Services
{
    // One domain's interface words (_6.0 §3: Assets/Framework/<Domain>/Runtime/Words/<Domain>.words.json; a wall rewords in
    // Data/words/<domain>.json, an app in Data/app/words/<domain>.json; chain wall -> app -> framework, same language only). A word is
    // edited only on its element's foldout (Aa); the file is never opened as a table. Written by the words importer (WordImportRule)
    // from the Lab's ui_words.csv, then by the Editor's word box (WordCellRule.Set).
    // SERVICES-OWNED like ScopeCell: Services' word reader reads it at run time (no Data document holds it).
    [Serializable]
    public class WordFile
    {
        public string format = "words";
        public int version = 1;
        public string domain = "";
        public List<WordEntry> words = new List<WordEntry>();
    }

    // One word: its stable key (the Lab's own id, never renamed), its owner (the UI element's part id), where it shows, its cells
    // ([{key, value}]: "<lang>" for an interface word, "<lang>|<audience>" when an audience has its own words). lab: the Lab's cells at
    // the last import, the importer's memory of what it wrote, so a re-run never overwrites a cell the author changed (the run-time
    // reader ignores it).
    [Serializable]
    public class WordEntry
    {
        public string key = "";
        public string owner = "";
        public string where = "";
        public List<ScopeCell> cells = new List<ScopeCell>();
        public List<ScopeCell> lab = new List<ScopeCell>();
    }
}
