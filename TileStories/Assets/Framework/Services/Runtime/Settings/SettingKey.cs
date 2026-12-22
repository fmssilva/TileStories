// One visitor choice: its id, kind, default, scope and store key.
// A domain declares its keys in its Registrations; keys.md is generated from those declarations (tools/settings_catalog.py).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace TileStories.Services
{
    public enum SettingKind
    {
        Bool,
        Choice,
        Int,
        Float,
        List,
    }

    [Flags]
    public enum SettingScope
    {
        App = 0,
        Visitor = 1,
        Wall = 2,
    }

    public enum SettingArea
    {
        Look = 1,
        Guide = 2,
        Wall = 3,
        Sound = 4,
        Media = 5,
        Visit = 6,
    }

    public static class SettingsStore
    {
        public const string ProfilePrefix = "ts.profile.";
        public const string PrefsPrefix = "ts.prefs.";
        public const string On = "on", Off = "off";
    }

    public sealed class SettingKey
    {
        public readonly string Id;
        public readonly string Owner;
        public readonly SettingArea Area;
        public readonly SettingKind Kind;
        public readonly string Default;
        public readonly IReadOnlyList<string> Options;
        public readonly string OptionsFrom;
        public readonly float Min, Max;
        public readonly SettingScope Scope;
        public readonly string Field;
        public readonly IReadOnlyList<string> OldKeys;
        public readonly string EditorRow;
        public readonly string Reader;
        public readonly bool InSettings;

        public SettingKey(string id, string owner, SettingArea area, SettingKind kind, string @default, string options = "", string optionsFrom = "",
            string range = "", SettingScope scope = SettingScope.Visitor, string field = "", string oldKeys = "", string editorRow = "",
            string reader = "", bool inSettings = true)
        {
            Id = id ?? "";
            Owner = owner ?? "";
            Area = area;
            Kind = kind;
            Default = @default ?? "";
            Options = Split(options, '|');
            OptionsFrom = optionsFrom ?? "";
            var r = (range ?? "").Split(new[] { ".." }, StringSplitOptions.None);
            Min = r.Length == 2 ? Number(r[0]) : float.NaN;
            Max = r.Length == 2 ? Number(r[1]) : float.NaN;
            Scope = scope;
            Field = field ?? "";
            OldKeys = Split(oldKeys, '|');
            EditorRow = editorRow ?? "";
            Reader = reader ?? "";
            InSettings = inSettings;
        }

        public bool Stored => (Scope & SettingScope.Visitor) != 0;

        public string Slice => !Stored ? "" : Field != "" ? SaveSlices.Profile : SaveSlices.Prefs;

        public string StoreKey => !Stored ? "" : Field != "" ? SettingsStore.ProfilePrefix + Field : SettingsStore.PrefsPrefix + Id;

        public bool Accepts(string value, out string normal)
        {
            normal = value ?? "";
            switch (Kind)
            {
                case SettingKind.Bool:
                    if (normal == SettingsStore.On || normal == "true") { normal = SettingsStore.On; return true; }
                    if (normal == SettingsStore.Off || normal == "false") { normal = SettingsStore.Off; return true; }
                    return false;
                case SettingKind.Choice:
                    return Options.Count == 0 || Options.Contains(normal);
                case SettingKind.Int:
                    if (!int.TryParse(normal, NumberStyles.Integer, CultureInfo.InvariantCulture, out int i)) return false;
                    normal = i.ToString(CultureInfo.InvariantCulture);
                    return InRange(i);
                case SettingKind.Float:
                    if (!float.TryParse(normal, NumberStyles.Float, CultureInfo.InvariantCulture, out float f)) return false;
                    normal = f.ToString("R", CultureInfo.InvariantCulture);
                    return Options.Count > 0 ? Options.Any(o => Math.Abs(Number(o) - f) < 0.0001f) : InRange(f);
                default:
                    normal = string.Join(",", Split(normal, ','));
                    return true;
            }
        }

        public static float Number(string text) =>
            float.TryParse((text ?? "").Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float f) ? f : float.NaN;

        private bool InRange(float v) => (float.IsNaN(Min) || v >= Min) && (float.IsNaN(Max) || v <= Max);

        private static IReadOnlyList<string> Split(string text, char by) =>
            (text ?? "").Split(by).Select(s => s.Trim()).Where(s => s != "").ToList();
    }
}
