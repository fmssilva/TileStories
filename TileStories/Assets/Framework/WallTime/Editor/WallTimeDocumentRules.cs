using System;
using System.Collections.Generic;
using TileStories.WallTime;

namespace TileStories.Editor
{
    // The time family's Editor-side rules: TimeValidator's problems as warnings of the wall data validator.
    // Warnings at every moment for now: the severity is decided with the node's editable rows (its block).
    public sealed class WallTimeDocumentRules : IWallDocumentRules
    {
        public string Family => WallTimeRegistrations.Time.Id;

        public void Validate(WallDocumentSet documents, ValidationMoment moment, List<WallDataFinding> findings)
        {
            var time = documents.Record(WallTimeRegistrations.Time);
            foreach (string problem in TimeValidator.Problems(new TimeRule(time, DateTime.UtcNow.Year), documents.Languages))
                findings.Add(new WallDataFinding(false, WallTimeRegistrations.Time.Path, problem));
        }
    }
}
