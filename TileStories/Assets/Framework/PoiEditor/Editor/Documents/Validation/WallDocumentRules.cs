using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using TileStories.Wall;

namespace TileStories.Editor
{
    // One document family's Editor-side rules, written by its owner in <Domain>/Editor/ and found by family id.
    // The validator calls Validate with the wall's whole document set (a family's rule may read the config's languages or another
    // family's record); findings join WallDataValidator.Run. A version step joins this interface with the first family that needs one.
    public interface IWallDocumentRules
    {
        // The family's id (WallDocumentFamily.Id)
        string Family { get; }

        // Add this family's findings; warnings never block, an error cancels the bake at the build moment
        void Validate(WallDocumentSet documents, ValidationMoment moment, List<WallDataFinding> findings);
    }

    // Every family's rules, found once through Unity's TypeCache in the TileStories.Editor assembly only
    public static class WallDocumentRules
    {
        private static List<IWallDocumentRules> _all;

        public static IReadOnlyList<IWallDocumentRules> All => _all ??= TypeCache.GetTypesDerivedFrom<IWallDocumentRules>()
            .Where(t => t.Assembly == typeof(IWallDocumentRules).Assembly && !t.IsAbstract)
            .OrderBy(t => t.FullName, StringComparer.Ordinal)
            .Select(t => (IWallDocumentRules)Activator.CreateInstance(t)).ToList();

        // What is wrong with a list of rules: two for one family, one naming no family
        public static List<string> Problems(IEnumerable<IWallDocumentRules> rules, WallDocumentFamilyRegistry families)
        {
            var problems = new List<string>();
            foreach (var group in rules.GroupBy(r => r.Family))
            {
                if (group.Count() > 1)
                    problems.Add("the family '" + group.Key + "' has " + group.Count() + " rule sets: " + string.Join(", ", group.Select(r => r.GetType().Name)));
                if (families.All.All(f => f.Id != group.Key))
                    problems.Add(group.First().GetType().Name + " names the family '" + group.Key + "', which is not registered");
            }
            return problems;
        }
    }
}
