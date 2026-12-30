// The glass as last measured on the real app, beside its token.
// Reads TestEvidence/Harness/glass_seen.json (GlassSeenSceneTests writes it): one face a line, its look, token and seen opacity.
// Line(look) is the 1.2.2 Glass row's read-only note; Off(look) when a face is seen more than Tolerance from its token.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace TileStories.Editor
{
    public static class GlassSeenRecord
    {
        public const float Tolerance = 0.05f;

        public readonly struct Face
        {
            public readonly string Look, Part;
            public readonly float Token, Seen;

            public Face(string look, string part, float token, float seen)
            {
                Look = look; Part = part; Token = token; Seen = seen;
            }

            public bool Off => float.IsNaN(Seen) || Mathf.Abs(Seen - Token) > Tolerance;
        }

        public static string FilePath => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "TestEvidence", "Harness", "glass_seen.json"));

        private static readonly Regex FaceLine = new(@"""look"":""([\w-]+)"",""part"":""([\w-]+)"",""token"":([\d.]+|NaN),""seen"":([\d.-]+|NaN)");
        private static readonly Regex AtLine = new(@"""at"":""([^""]+)""");

        public static (string At, List<Face> Faces) Parse(string json)
        {
            var faces = new List<Face>();
            if (string.IsNullOrEmpty(json)) return ("", faces);
            foreach (Match m in FaceLine.Matches(json))
                faces.Add(new Face(m.Groups[1].Value, m.Groups[2].Value, Number(m.Groups[3].Value), Number(m.Groups[4].Value)));
            var at = AtLine.Match(json);
            return (at.Success ? at.Groups[1].Value : "", faces);
        }

        private static float Number(string s) => float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out float v) ? v : float.NaN;

        private static (string At, List<Face> Faces) _read;
        private static System.DateTime _stamp;

        public static (string At, List<Face> Faces) Read()
        {
            string path = FilePath;
            if (!File.Exists(path)) return ("", new List<Face>());
            var stamp = File.GetLastWriteTimeUtc(path);
            if (stamp != _stamp) { _read = Parse(File.ReadAllText(path)); _stamp = stamp; }
            return _read;
        }

        public static string Line(string look, (string At, List<Face> Faces) record)
        {
            var mine = record.Faces.Where(f => f.Look == look).ToList();
            if (mine.Count == 0) return "Seen on the real app: not measured yet (GlassSeenSceneTests)";
            return "Seen on the real app: " + string.Join(" · ", mine.Select(f => f.Part + " " + f.Seen.ToString("0.##", CultureInfo.InvariantCulture)
                + " for " + f.Token.ToString("0.##", CultureInfo.InvariantCulture))) + (record.At != "" ? " (" + record.At + ")" : "");
        }

        public static bool Off(string look, (string At, List<Face> Faces) record) => record.Faces.Any(f => f.Look == look && f.Off);
    }
}
