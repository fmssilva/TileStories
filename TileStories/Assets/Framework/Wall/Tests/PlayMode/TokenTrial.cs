// A token tried in memory for an option print, then put back.
// The number or pixel cell set to an option's value in the shared resolver (what KitTheme reads) and in every look resolver already made (what a part's own look reads), the theme asset untouched; Dispose puts every changed cell back.
// The option sheets' one door (U-WC2-7 skin, U-KIT-HELPERS-5): using (new TokenTrial(("--ts-cmp-piece-ghost", 0.6f))) { print }.
using System;
using System.Collections.Generic;
using System.Reflection;
using TileStories.Services;

namespace TileStories.Tests
{
    public sealed class TokenTrial : IDisposable
    {
        private const BindingFlags Own = BindingFlags.NonPublic | BindingFlags.Instance;
        private readonly List<(Dictionary<string, float> cells, string key, float was)> _was = new();

        public TokenTrial(params (string token, float value)[] values)
        {
            var asset = ThemeController.Load(ThemeController.DefaultThemeKey);
            var resolvers = new List<ThemeResolver> { asset.SharedResolver };
            if (typeof(ThemeAsset).GetField("_resolvers", Own)?.GetValue(asset) is Dictionary<string, ThemeResolver> looks) resolvers.AddRange(looks.Values);
            foreach (var (token, value) in values)
            {
                bool any = false;
                foreach (var resolver in resolvers)
                {
                    var numbers = (Dictionary<string, float>)typeof(ThemeResolver).GetField("_numbers", Own).GetValue(resolver);
                    var pixels = (Dictionary<string, float>)typeof(ThemeResolver).GetField("_pixels", Own).GetValue(resolver);
                    var roles = (Dictionary<string, string>)typeof(ThemeResolver).GetField("_roles", Own).GetValue(resolver);
                    string key = token;
                    for (int hops = 0; hops < 4 && roles.TryGetValue(key, out var next); hops++) key = next;
                    var into = numbers.ContainsKey(key) ? numbers : pixels.ContainsKey(key) ? pixels : null;
                    if (into == null) continue;
                    _was.Add((into, key, into[key]));
                    into[key] = value;
                    any = true;
                }
                if (!any) throw new ArgumentException(token + " is no number or pixel token of the theme");
            }
        }

        public void Dispose()
        {
            for (int i = _was.Count - 1; i >= 0; i--) _was[i].cells[_was[i].key] = _was[i].was;
            _was.Clear();
        }
    }
}
