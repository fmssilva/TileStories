using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace TileStories.Services
{
    // The local sink (_6.0 §4.6, M2a): one JSON-lines file per session on the device, every event of the session one line, pulled
    // wirelessly (the dev panel's Export sessions -> Android's share sheet). The line is the event's schema (MetricsEventRule.Pairs:
    // its fields in order, an empty one dropped), whole: the profile's fields stay in this local study file (_6.0 §9 Privacy).
    //   - Consent declined: no file is written (nor before the answer). A child's session runs on the guardian's consent AND the child's
    //     assent (ConsentFlowRule, round L2e): a yes names who said it; a yes with no who (a guardian's consent alone, never stored by the
    //     flow) writes nothing. M2a1's dev panel, before the consent view, may read the one answer (MayWrite(answer)).
    //   - Each line is written as it happens (an app kill loses at most the line being written: Events skips a broken last line).
    // Pure: the host's SessionFileSink appends Line(e) + "\n" to FileName(session) in persistentDataPath.
    public static class SessionLineRule
    {
        public static bool MayWrite(ConsentAnswer answer) => answer == ConsentAnswer.Yes;

        // From M2a6 (the consent view): a yes and who said it, an adult or a child with the guardian's consent and assent
        public static bool MayWrite(ConsentAnswer answer, ConsentWho who) => answer == ConsentAnswer.Yes && who != ConsentWho.None;

        public static string FileName(string sessionId) => "tilestories-session-" + (sessionId ?? "") + ".jsonl";

        // One event as one line (no line break inside)
        public static string Line(MetricsEvent e)
        {
            var s = new StringBuilder("{");
            bool first = true;
            foreach (var p in MetricsEventRule.Pairs(e))
            {
                if (!first) s.Append(',');
                first = false;
                Str(s, p.Key);
                s.Append(':');
                Value(s, p.Value);
            }
            return s.Append('}').ToString();
        }

        // A session file's events: one field list per line, in the line's order; a broken line (the app killed mid-write) is skipped
        // and counted
        public static List<List<KeyValuePair<string, object>>> Events(string fileText, out int broken)
        {
            broken = 0;
            var result = new List<List<KeyValuePair<string, object>>>();
            foreach (var raw in (fileText ?? "").Split('\n'))
            {
                string line = raw.TrimEnd('\r');
                if (line.Trim() == "") continue;
                var e = Read(line);
                if (e == null) broken++;
                else result.Add(e);
            }
            return result;
        }

        // One line's fields (string, long, bool, or a string map for the variant); null when the line is not one flat JSON object
        public static List<KeyValuePair<string, object>> Read(string line)
        {
            try
            {
                int i = 0;
                var o = Obj(line ?? "", ref i, true);
                Ws(line, ref i);
                return i == line.Length ? o : null;
            }
            catch (FormatException)
            {
                return null;
            }
        }

        private static void Value(StringBuilder s, object v)
        {
            switch (v)
            {
                case string t: Str(s, t); break;
                case bool b: s.Append(b ? "true" : "false"); break;
                case int n: s.Append(n.ToString(CultureInfo.InvariantCulture)); break;
                case IDictionary<string, string> d:
                    s.Append('{');
                    bool first = true;
                    foreach (var p in d)
                    {
                        if (!first) s.Append(',');
                        first = false;
                        Str(s, p.Key);
                        s.Append(':');
                        Str(s, p.Value ?? "");
                    }
                    s.Append('}');
                    break;
                default: Str(s, Convert.ToString(v, CultureInfo.InvariantCulture)); break;
            }
        }

        private static void Str(StringBuilder s, string t)
        {
            s.Append('"');
            foreach (char c in t ?? "")
            {
                switch (c)
                {
                    case '"': s.Append("\\\""); break;
                    case '\\': s.Append("\\\\"); break;
                    case '\n': s.Append("\\n"); break;
                    case '\r': s.Append("\\r"); break;
                    case '\t': s.Append("\\t"); break;
                    default:
                        if (c < 0x20) s.Append("\\u").Append(((int)c).ToString("x4"));
                        else s.Append(c);
                        break;
                }
            }
            s.Append('"');
        }

        private static List<KeyValuePair<string, object>> Obj(string t, ref int i, bool top)
        {
            var o = new List<KeyValuePair<string, object>>();
            Ws(t, ref i);
            Expect(t, ref i, '{');
            Ws(t, ref i);
            if (Peek(t, i) == '}')
            {
                i++;
                return o;
            }
            while (true)
            {
                Ws(t, ref i);
                string k = ReadStr(t, ref i);
                Ws(t, ref i);
                Expect(t, ref i, ':');
                Ws(t, ref i);
                char c = Peek(t, i);
                object v;
                if (c == '"') v = ReadStr(t, ref i);
                else if (c == '{' && top) v = Obj(t, ref i, false).ToDictionary(p => p.Key, p => p.Value as string ?? throw new FormatException());
                else if (t.Substring(i).StartsWith("true")) { v = true; i += 4; }
                else if (t.Substring(i).StartsWith("false")) { v = false; i += 5; }
                else v = ReadNum(t, ref i);
                o.Add(new KeyValuePair<string, object>(k, v));
                Ws(t, ref i);
                if (Peek(t, i) == ',') { i++; continue; }
                Expect(t, ref i, '}');
                return o;
            }
        }

        private static string ReadStr(string t, ref int i)
        {
            Expect(t, ref i, '"');
            var s = new StringBuilder();
            while (true)
            {
                char c = Peek(t, i++);
                if (c == '"') return s.ToString();
                if (c != '\\') { s.Append(c); continue; }
                char e = Peek(t, i++);
                switch (e)
                {
                    case 'n': s.Append('\n'); break;
                    case 'r': s.Append('\r'); break;
                    case 't': s.Append('\t'); break;
                    case 'u':
                        if (i + 4 > t.Length) throw new FormatException();
                        s.Append((char)int.Parse(t.Substring(i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                        i += 4;
                        break;
                    default: s.Append(e); break;
                }
            }
        }

        private static long ReadNum(string t, ref int i)
        {
            int a = i;
            if (Peek(t, i) == '-') i++;
            while (i < t.Length && char.IsDigit(t[i])) i++;
            if (i == a || !long.TryParse(t.Substring(a, i - a), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long n)) throw new FormatException();
            return n;
        }

        private static char Peek(string t, int i) => i < t.Length ? t[i] : throw new FormatException();

        private static void Expect(string t, ref int i, char c)
        {
            if (Peek(t, i) != c) throw new FormatException();
            i++;
        }

        private static void Ws(string t, ref int i)
        {
            while (i < t.Length && char.IsWhiteSpace(t[i])) i++;
        }
    }
}
