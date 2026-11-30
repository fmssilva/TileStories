namespace TileStories.Services
{
    // The disclosure label a record carries (the Lab's mediaLabel ids: "none", "ai", "animated-ai", "reconstruction",
    // "reconstruction-ai"). Its visitor words are interface words (Localization); a story panel's "Drawn for you by the app" is its credit
    public enum MediaLabel
    {
        None,
        // Made with AI
        Ai,
        // Animated with AI: an AI file that brings the real wall to life
        AnimatedAi,
        // Reconstruction: a lost or changed state
        Reconstruction,
        // Reconstruction, with the AI mark
        ReconstructionAi,
    }

    // A record's AI record, derived from how it was made (the Lab's mediaAi {used, tool, prompt, when}): it cannot disagree with the job.
    // On a phone only `Used` is known (the bake keeps make.how alone)
    public readonly struct MediaAi
    {
        public readonly bool Used;
        // The tool and its model, "Gemini API · gemini-omni-1.2-flash"; "" when no AI was used
        public readonly string Tool;
        public readonly string Prompt;
        public readonly string When;

        public MediaAi(bool used, string tool, string prompt, string when)
        {
            Used = used;
            Tool = tool;
            Prompt = prompt;
            When = when;
        }
    }

    // The labelling rule, fixed (the Lab's core/media.js mediaAi, mediaAnimates, mediaLabel, mediaIsRecon; EU AI Act Art. 50, call
    // 115 e; EditorIndex library.labels-credits-and-partners.the-label-rules, "fixed today"): a reconstruction shows Reconstruction,
    // with the AI mark when AI took part; an AI file that brings the real wall to life (it moves, its frame 0 is the wall) shows
    // Animated with AI; any other AI-made record Made with AI; anything else none. Pure.
    public static class MediaLabelRule
    {
        // AI was used when the record was generated; its tool is the tool and the model, joined
        public static MediaAi Ai(MediaRecord r)
        {
            var m = r?.make;
            bool used = m != null && m.how == MediaVocabulary.HowGenerate;
            string tool = "";
            if (used)
            {
                string t = m.tool ?? "", model = m.model ?? "";
                tool = t != "" && model != "" ? t + " · " + model : t + model;
            }
            return new MediaAi(used, tool, m?.prompt ?? "", m?.when ?? "");
        }

        // A file that brings what is there to life: it moves, and its frame 0 is the real wall
        public static bool Animates(MediaRecord r) => r != null && r.moves && r.fits != null && r.fits.frame0;

        public static bool IsReconstruction(MediaRecord r) => r?.evidence != null && r.evidence.kind == MediaVocabulary.EvidenceReconstruction;

        public static MediaLabel Of(MediaRecord r)
        {
            if (r == null) return MediaLabel.None;
            bool ai = Ai(r).Used;
            if (IsReconstruction(r)) return ai ? MediaLabel.ReconstructionAi : MediaLabel.Reconstruction;
            if (ai) return Animates(r) ? MediaLabel.AnimatedAi : MediaLabel.Ai;
            return MediaLabel.None;
        }

        // The Lab's stored id of a label (the Editor's chip, the review queue's "the label derived on approval")
        public static string Id(MediaLabel label)
        {
            switch (label)
            {
                case MediaLabel.Ai: return "ai";
                case MediaLabel.AnimatedAi: return "animated-ai";
                case MediaLabel.Reconstruction: return "reconstruction";
                case MediaLabel.ReconstructionAi: return "reconstruction-ai";
                default: return "none";
            }
        }
    }
}
