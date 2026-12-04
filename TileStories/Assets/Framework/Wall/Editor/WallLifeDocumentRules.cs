// Wall Life's data checks: the looks, the flash cap and the wall's budget
using System.Collections.Generic;
using System.Linq;
using TileStories.Data;
using TileStories.Wall;

namespace TileStories.Editor
{
    // The wall-life family's rules for the wall data validator, on the wall's library (the seed, then its own looks) and every use (the
    // wall's own, then each place's on_wall):
    //   - a look over the flash cap (WallLifeFlashRule): an error at build (the bake is refused), a warning at load and Save;
    //   - the kind's checks (WallLifeLookRule.Problems: knobs, ranges, templates, an unreachable Calm) and M2's (EffectBudgetRule: forms,
    //     still, cost, cue, a use whose look is missing, the wall over its budget): warnings.
    public sealed class WallLifeDocumentRules : IWallDocumentRules
    {
        // The looks refused (over the flash cap) or named by the kind's checks, one line each: 9.2's "Looks by kind" line
        [PublishCheck("library.media-looks.looks-by-kind")]
        public static PublishCheckResult Refused(WallDocumentSet documents)
        {
            var record = documents.Record(WallRegistrations.Life);
            return new PublishCheckResult(WallLifeFlashRule.Problems(WallLifeLooks.Library(record.looks)).Concat(WallLifeLookRule.Problems(record.looks)));
        }

        public string Family => WallRegistrations.Life.Id;

        public void Validate(WallDocumentSet documents, ValidationMoment moment, List<WallDataFinding> findings)
        {
            var record = documents.Record(WallRegistrations.Life);
            var library = WallLifeLooks.Library(record.looks);
            string file = WallRegistrations.Life.Path;
            foreach (string p in WallLifeFlashRule.Problems(library)) findings.Add(new WallDataFinding(moment == ValidationMoment.Build, file, p));
            foreach (string p in WallLifeLookRule.Problems(record.looks)) findings.Add(new WallDataFinding(false, file, p));
            var uses = (record.uses ?? new List<EffectUse>()).Concat((documents.Config?.pois ?? new List<POIData>())
                .SelectMany(poi => poi?.on_wall ?? new List<EffectUse>())).Where(u => u != null).ToList();
            var facts = library.Select(WallLifeLookRule.Facts).ToList();
            foreach (string p in TileStories.Services.EffectBudgetRule.Problems(facts,
                         uses.Select(u => WallLifeLookRule.UseFacts(u, true)).ToList(), record.budget))
                findings.Add(new WallDataFinding(false, file, p));
        }
    }
}
