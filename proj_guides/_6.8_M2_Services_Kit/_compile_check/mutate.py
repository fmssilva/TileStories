"""Mutation check for the M2 Services kit: copy the kit to a scratch folder, apply one mutation at a time, build and run with
Unity's csc (the kit's own build_and_run.sh), record which tests turn red. Never touches the kit itself.
Usage: python mutate.py <kit dir> <scratch dir>"""
import json, os, shutil, subprocess, sys

KIT, SCRATCH = sys.argv[1], sys.argv[2]
R = 'Runtime/Rules/'
M = [
    # Scope
    ('S1 dims kept in the declared order', R + 'Scope/ScopeField.cs', 'return ScopeDimensions.Order.Where(set.Contains).ToArray();', 'return dimensions.Distinct().ToArray();'),
    ('S2 a star never matches', R + 'Scope/ScopeField.cs', 'if (a[i] != "*" && a[i] != b[i]) return false;', 'if (a[i] != b[i]) return false;'),
    ('S3 a template wins over the full path', R + 'Scope/ScopeField.cs', 'fields.FirstOrDefault(f => f.Path == path) ?? fields.FirstOrDefault(f => Matches(f.Path, path))', 'fields.FirstOrDefault(f => Matches(f.Path, path))'),
    ('S4 a new declaration not seen', R + 'Scope/ScopeField.cs', 'fields.Add(field);\n            remembered.Clear();', 'fields.Add(field);'),
    ('S5 eight knob slots', R + 'Scope/ScopeField.cs', '"shadows", "focus" };', '"shadows" };'),
    ('S6 a word key names its dimensions', R + 'Scope/ProfileValues.cs', 'parts.Add(field.IsWord ? v : Name(d) + ":" + v);', 'parts.Add(Name(d) + ":" + v);'),
    ('S7 a key with an empty option', R + 'Scope/ProfileValues.cs', 'if (string.IsNullOrEmpty(v)) return null;\n                parts', 'if (v == null) return null;\n                parts'),
    ('S8 a key read back with its colon', R + 'Scope/ProfileValues.cs', 'result = result.With(d, parts[i].Substring(colon + 1));', 'result = result.With(d, parts[i].Substring(colon));'),
    ('S9 an empty design cell shows nothing', R + 'Scope/ProfileValues.cs', 'return v == "" && field != null && field.IsDesign ? field.Own(options) : v;', 'return v;'),
    ('S10 LAB: an empty cell falls back to another option', R + 'Scope/ProfileValues.cs', 'return cell == null || string.IsNullOrEmpty(cell.value) ? "" : cell.value;', 'return cell == null || string.IsNullOrEmpty(cell.value) ? (cells.FirstOrDefault(c => c != null && !string.IsNullOrEmpty(c.value))?.value ?? "") : cell.value;'),
    ('S11 LAB: the fill copies over values', R + 'Scope/ProfileValues.cs', 'if (c.Empty && (!field.IsWord', 'if ((true) && (!field.IsWord'),
    ('S12 a word filled into every language', R + 'Scope/ProfileValues.cs', '(!field.IsWord || c.Options.Lang == at.Lang)', '(true)'),
    ('S13 Only this option fills anyway', R + 'Scope/ProfileValues.cs', 'if (fill && value != "")', 'if (value != "")'),
    ('S14 a clear does nothing', R + 'Scope/ProfileValues.cs', 'value = value ?? "";\n            Write(cells, key, value);', 'value = value ?? "";\n            if (value == "") return cells;\n            Write(cells, key, value);'),
    ('S15 cells not kept in order', R + 'Scope/ProfileValues.cs', '            Order(cells, field, dimensions);\n            return cells;', '            return cells;'),
    ('S16 one option per dimension', R + 'Scope/ScopeDimension.cs', 'foreach (var o in options[d])', 'foreach (var o in options[d].Take(1))'),
    ('S17 the empty list counts words and unset fields', R + 'Scope/ProfileValues.cs', 'if (v.Field == null || v.Field.IsWord || v.Cells == null) continue;', 'if (v.Field == null) continue;'),
    ('S18 expand loses the value', R + 'Scope/ProfileValues.cs', 'return Full(field, dimensions, o => plain);', 'return Full(field, dimensions, o => "");'),
    ('S19 at ignored', R + 'Scope/ScopeDimension.cs', 'if (over.Get(d) != "") result', 'if (false) result'),
    ('S20 a read takes the first cell', R + 'Scope/ProfileValues.cs', 'var cell = Find(cells, key);\n            return cell == null || string.IsNullOrEmpty(cell.value) ? "" : cell.value;', 'var cell = cells.Count > 0 ? cells[0] : null;\n            return cell == null || string.IsNullOrEmpty(cell.value) ? "" : cell.value;'),
    # Words
    ('W1 LAB: the fallback stands in for an empty word', R + 'Words/WordCellRule.cs', 'return v != null && v.Trim() != "" ? v : "";', 'return v != null && v.Trim() != "" ? v : (Cell(word, "en", audience) ?? "");'),
    ('W2 the audience cell ignored', R + 'Words/WordCellRule.cs', 'var own = Find(word, lang + "|" + audience);', 'ScopeCell own = null;'),
    ('W3 no entry is not the key', R + 'Words/WordCellRule.cs', 'if (word == null) return key ?? "";', 'if (word == null) return "";'),
    ('W4 the word fill copies over values', R + 'Words/WordCellRule.cs', 'if (cell != null && string.IsNullOrEmpty(cell.value)) cell.value = v;', 'if (cell != null) cell.value = v;'),
    ('W5 the language cell never read', R + 'Words/WordCellRule.cs', 'return Find(word, lang)?.value;', 'return null;'),
    ('W6 an interface word written as a content cell', R + 'Words/WordCellRule.cs', '                Write(word, lang, text);\n                return;', '                Write(word, lang + "|" + audience, text);\n                return;'),
    ('L1 LAB: another region always used', R + 'Words/LanguageRule.cs', 'if (near != NearRegion.Fallback)', 'if (true)'),
    ('L2 the pick ignored', R + 'Words/LanguageRule.cs', '!follow && Find(pick).HasValue)', '!follow && Find(pick).HasValue && false)'),
    ('L3 an underscore kept', R + 'Words/LanguageRule.cs', '(phone ?? "").Replace(\'_\', \'-\').ToLowerInvariant()', '(phone ?? "").ToLowerInvariant()'),
    ('L4 Opens in and the follow pick ignored', R + 'Words/LanguageRule.cs', 'if ((follow || opensIn != OpensIn.Fallback) && ph != "")', 'if (opensIn != OpensIn.Fallback && ph != "")'),
    ('L5 the fallback is the last language', R + 'Words/LanguageRule.cs', '(list.Count > 0 ? list[0] : (LanguageOption?)null)', '(list.Count > 0 ? list[list.Count - 1] : (LanguageOption?)null)'),
    ('L6 a missing locale stays empty', R + 'Words/LanguageRule.cs', 'return language.Locale != "" ? language.Locale : LocalesOf(language.Code)[0];', 'return language.Locale;'),
    ('L7 an unknown code is en-GB', R + 'Words/LanguageRule.cs', 'return new[] { code ?? "" };', 'return new[] { "en-GB" };'),
    ('L8 no language is the fallback', R + 'Words/LanguageRule.cs', 'l.HasValue ? why : LanguageWhy.NoLanguage', 'why'),
    ('P1 LAB: English\'s pack for a language with none', R + 'Words/LanguagePacks.cs', 'return p.By.TryGetValue(lang ?? "", out var v) ? v : p.Plain;', 'return p.By.TryGetValue(lang ?? "", out var v) ? v : (p.By.TryGetValue("en", out var e) ? e : p.Plain);'),
    ('P2 the gaps reversed', R + 'Words/LanguagePacks.cs', 'Where(k => !parts[k].By.ContainsKey(lang ?? ""))', 'Where(k => parts[k].By.ContainsKey(lang ?? ""))'),
    ('F1 LAB: numbers in the computer\'s form', R + 'Words/FormatRule.cs', 'return n.ToString(format, CultureInfo.GetCultureInfo(locale ?? ""));', 'return n.ToString(format, CultureInfo.InvariantCulture);'),
    ('F2 the serial comma everywhere', R + 'Words/FormatRule.cs', '(list.Count > 2 && serial ? ", " : " ")', '(list.Count > 2 ? ", " : " ")'),
    # Profile
    ('PR1 LAB: Expert locks Deep', R + 'Profile/ProfileRule.cs', 'o.Length = One(context.Lengths, profile.length, context.DefaultLength);', 'o.Length = o.Audience == "expert" ? "deep" : One(context.Lengths, profile.length, context.DefaultLength);'),
    ('PR2 LAB: Fun opens Playful', R + 'Profile/ProfileRule.cs', 'o.Style = One(context.Styles, profile.style, context.WallStyle);', 'o.Style = o.Audience == "fun" && string.IsNullOrEmpty(profile.style) ? "playful" : One(context.Styles, profile.style, context.WallStyle);'),
    ('PR3 LAB: a style\'s own option over the cell', R + 'Profile/ProfileRule.cs', '            r.Picks["style"] = r.Options.Style;', '            r.Picks["style"] = r.Options.Style;\n            if (r.Options.Style == "playful") r.Picks["roundness"] = "round";'),
    ('PR4 the audience changes the design', R + 'Profile/ProfileRule.cs', 'knobsAt?.Invoke(r.Options.Style, r.Options.Mode)', 'knobsAt?.Invoke(r.Options.Audience == "fun" ? "playful" : r.Options.Style, r.Options.Mode)'),
    ('PR5 LAB: Forget keeps an audience', R + 'Profile/ProfileRule.cs', 'audience = context.DefaultAudience ?? "",', 'audience = "fun",'),
    ('PR6 one age band', R + 'Profile/ProfileRule.cs', 'out var band) ? band : "";', 'out var band) ? "12+" : "";'),
    ('PR7 an unknown pick kept', R + 'Profile/ProfileRule.cs', 'if (!string.IsNullOrEmpty(pick) && options.Contains(pick)) return pick;', 'if (!string.IsNullOrEmpty(pick)) return pick;'),
    ('PR8 Phone mode not the phone\'s', R + 'Profile/ProfileRule.cs', 'visitorPick == VisitorProfile.Phone ? phoneMode : visitorPick,', 'visitorPick,'),
    ('PR9 the phone\'s Reduce Motion ignored by the profile', R + 'Profile/ProfileRule.cs', 'MotionRule.ParseLevel(r.Picks["motion"]), context.PhoneReduce);', 'MotionRule.ParseLevel(r.Picks["motion"]), false);'),
    ('PR10 the scope options swapped', R + 'Profile/ProfileRule.cs', 'new ScopeOptions(Style, Mode, lang, Audience, Length);', 'new ScopeOptions(Style, Mode, lang, Length, Audience);'),
    ('PR11 a follow mode stored as follow', R + 'Profile/ProfileRule.cs', 'mode = context.WallMode == "follow" ? VisitorProfile.Phone : context.WallMode ?? "",', 'mode = context.WallMode ?? "",'),
    ('T1 Phone text previews as S', R + 'Profile/TextStepRule.cs', '            return Medium;\n        }', '            return "s";\n        }'),
    ('T2 no floor', R + 'Profile/TextStepRule.cs', 'return Math.Max(Floor, Math.Floor(px * step * 10 + 0.5) / 10);', 'return Math.Floor(px * step * 10 + 0.5) / 10;'),
    ('T3 truncated, not rounded', R + 'Profile/TextStepRule.cs', 'Math.Floor(px * step * 10 + 0.5) / 10', 'Math.Floor(px * step * 10) / 10'),
    # Shown
    ('SH1 an importance over 10 kept', R + 'Profile/ShownRule.cs', 'tags.imp >= 1 && tags.imp <= 10 ? tags.imp : 1', 'tags.imp >= 1 ? tags.imp : 1'),
    ('SH2 a Depth level one short', R + 'Profile/ShownRule.cs', 'if (importance <= l.Value) return l.Key;', 'if (importance < l.Value) return l.Key;'),
    ('SH3 LAB: Deep-only shown on Normal', R + 'Profile/ShownRule.cs', 'if (l.Key == length) return l.Value;', 'if (l.Key == length) return 10;'),
    ('SH4 LAB: the reader ignores the audiences tag', R + 'Profile/ShownRule.cs', '&& !tags.aud.Contains(options.Audience)) off |= ShownOff.Audience;', '&& false) off |= ShownOff.Audience;'),
    ('SH5 an empty audience list is no one', R + 'Profile/ShownRule.cs', 'tags.aud != null && tags.aud.Count > 0 && !tags.aud', 'tags.aud != null && !tags.aud'),
    ('SH6 Never ignored', R + 'Profile/ShownRule.cs', 'if (tags != null && tags.len == Never) off |= ShownOff.Length;', 'if (false) off |= ShownOff.Length;'),
    ('SH7 a step\'s own importance ignored', R + 'Profile/ShownRule.cs', 'step != null && step.imp >= 1 ? Importance(step) : Importance(item);', 'Importance(item);'),
    ('SH8 the last audience let go', R + 'Profile/ShownRule.cs', 'if (current.Count < 2) return false;', ''),
    ('SH9 every audience stored', R + 'Profile/ShownRule.cs', 't.aud = current.Count == audiences.Count ? null : current;', 't.aud = current;'),
    ('SH10 empty tags kept', R + 'Profile/ShownRule.cs', 'tags = empty ? null : t;', 'tags = t;'),
    ('SH11 an importance truncated', R + 'Profile/ShownRule.cs', '? (int)Math.Floor(d + 0.5) : 0;', '? (int)d : 0;'),
    ('SH12 shown for some means for all', R + 'Profile/ShownRule.cs', '.Any(o => IsShown(tags, o));', '.All(o => IsShown(tags, o));'),
    # Motion
    ('MO1 LAB: the phone ignored', R + 'Motion/MotionRule.cs', ': pick == MotionPick.Phone && phoneReduce ? MotionReason.Phone', ': false ? MotionReason.Phone'),
    ('MO2 LAB: Calm stops the transitions', R + 'Motion/MotionRule.cs', 'new MotionKind("transition", "one view becoming another", "play", "play", Reduced),', 'new MotionKind("transition", "one view becoming another", "play", "off", Reduced),'),
    ('MO3 LAB: Cuts ignored', R + 'Motion/MotionRule.cs', 'return reduced == ReducedTransition.Cut ? MotionForm.Cut : MotionForm.Fade;', 'return MotionForm.Fade;'),
    ('MO4 LAB: an unknown kind plays', R + 'Motion/MotionRule.cs', 'if (k == null) throw new ArgumentException(', 'if (k == null) return MotionForm.Play;\n            if (k == null) throw new ArgumentException('),
    ('MO5 calm over reduced', R + 'Motion/MotionRule.cs', 'm.Reduce ? MotionLevel.Reduced : m.Calm ? MotionLevel.Calm : MotionLevel.Follow;', 'm.Calm ? MotionLevel.Calm : m.Reduce ? MotionLevel.Reduced : MotionLevel.Follow;'),
    ('MO6 Calm says no reason', R + 'Motion/MotionRule.cs', 'calm ? MotionReason.Wall : MotionReason.None);', 'MotionReason.None);'),
    ('MO7 the stored calm not read', R + 'Motion/MotionRule.cs', 'option == "calm" ? MotionLevel.Calm', 'option == "Calm" ? MotionLevel.Calm'),
    ('MO8 spring is out-cubic', R + 'Motion/MotionRule.cs', '                case "overshoot":\n                case "spring": return "out-back";', '                case "overshoot": return "out-back";'),
    # Consent
    ('C1 the consent asked with metrics off', R + 'Consent/ConsentRule.cs', '=> metricsOn && answer == ConsentAnswer.Unasked;', '=> answer == ConsentAnswer.Unasked;'),
    ('C2 LAB: the metrics ignore the consent', R + 'Consent/ConsentRule.cs', 'case SendKind.Metrics: return metricsOn && answer == ConsentAnswer.Yes;', 'case SendKind.Metrics: return metricsOn;'),
    ('C3 a development build asks for crashes', R + 'Consent/ConsentRule.cs', 'return crashReportsOn && (developmentBuild || answer == ConsentAnswer.Yes);', 'return crashReportsOn && answer == ConsentAnswer.Yes;'),
    ('C4 the opinion always carries the id', R + 'Consent/ConsentRule.cs', '=> answer == ConsentAnswer.Yes ? anonymousId ?? "" : "";', '=> anonymousId ?? "";'),
    ('C5 the id rounds', R + 'Consent/ConsentRule.cs', '(int)Math.Floor(random() * IdAlphabet.Length)', '(int)Math.Round(random() * IdAlphabet.Length)'),
    ('C6 LAB: the schema keeps every field', R + 'Consent/MetricsEventRule.cs', 'if (v == null || v is string s && s == "") return;', 'if (v == null) return;'),
    ('C7 an unknown event kept', R + 'Consent/MetricsEventRule.cs', 'if (!Kinds.Contains(ev)) return null;', ''),
    ('C8 what not cut', R + 'Consent/MetricsEventRule.cs', 'what.Length > WhatMax ? what.Substring(0, WhatMax) : what', 'what'),
    ('C9 the variant shared', R + 'Consent/MetricsEventRule.cs', 'new Dictionary<string, string>(visit.Variant.ToDictionary(p => p.Key, p => p.Value))', '(Dictionary<string, string>)visit.Variant'),
]

def run(kit, out):
    p = subprocess.run([shutil.which('bash'), os.path.join(kit, '_compile_check', 'build_and_run.sh'), out], capture_output=True, text=True)
    lines = (p.stdout + p.stderr).splitlines()
    return p.returncode, lines

work = os.path.join(SCRATCH, 'mutkit')
out = os.path.join(SCRATCH, 'mutout')
if os.path.exists(work):
    shutil.rmtree(work)
shutil.copytree(KIT, work)
rc, lines = run(work, out)
alltests = sorted(l[5:] for l in lines if l.startswith('PASS '))
print('baseline rc', rc, 'tests', len(alltests), flush=True)
red = {}
report = []
only = sys.argv[3:] if len(sys.argv) > 3 else None
for label, rel, old, new in M:
    if only and label.split()[0] not in only:
        continue
    path = os.path.join(work, rel)
    src = open(path, encoding='utf-8').read()
    if src.count(old) != 1:
        report.append({'m': label, 'error': 'not applied (%d matches)' % src.count(old)})
        print('NOT APPLIED', label, src.count(old), flush=True)
        continue
    open(path, 'w', encoding='utf-8', newline='').write(src.replace(old, new))
    rc, lines = run(work, out)
    open(path, 'w', encoding='utf-8', newline='').write(src)
    fails = sorted(l[5:] for l in lines if l.startswith('FAIL '))
    compile_err = [l for l in lines if 'error CS' in l]
    for f in fails:
        red.setdefault(f, []).append(label.split()[0])
    report.append({'m': label, 'red': fails, 'compile': compile_err[:3]})
    print(label, '->', len(fails), 'red', ('COMPILE ERROR ' + compile_err[0]) if compile_err else '', flush=True)
never = [t for t in alltests if t not in red]
print('tests never red:', never)
json.dump({'tests': alltests, 'report': report, 'never': never}, open(os.path.join(SCRATCH, 'mutation_report.json'), 'w'), indent=1)
