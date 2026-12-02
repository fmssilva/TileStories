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
    ('S5 thirteen knob slots', R + 'Scope/ScopeField.cs', '"buttons", "wobble" };', '"buttons" };'),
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
    ('C8 what not cut', R + 'Consent/MetricsEventRule.cs', 'what.Length > WhatMax ? what.Substring(0, WhatMax) : what', 'what'),
    ('C9 the variant shared', R + 'Consent/MetricsEventRule.cs', 'new Dictionary<string, string>(visit.Variant.ToDictionary(p => p.Key, p => p.Value))', '(Dictionary<string, string>)visit.Variant'),
    # Part 2 · Media labels (test12s [ai], [label])
    ('ML1 LAB: the label ignores frame 0', R + 'Media/MediaLabelRule.cs', '=> r != null && r.moves && r.fits != null && r.fits.frame0;', '=> r != null && r.moves;'),
    ('ML2 any tool is AI', R + 'Media/MediaLabelRule.cs', 'bool used = m != null && m.how == MediaVocabulary.HowGenerate;', 'bool used = m != null && m.how != "upload";'),
    ('ML3 the tool without its model', R + 'Media/MediaLabelRule.cs', 'tool = t != "" && model != "" ? t + " · " + model : t + model;', 'tool = t;'),
    ('ML4 a reconstruction without the AI mark', R + 'Media/MediaLabelRule.cs', 'return ai ? MediaLabel.ReconstructionAi : MediaLabel.Reconstruction;', 'return MediaLabel.Reconstruction;'),
    ('ML5 an AI record unlabelled', R + 'Media/MediaLabelRule.cs', '            if (ai) return Animates(r) ? MediaLabel.AnimatedAi : MediaLabel.Ai;\n', ''),
    # Media library
    ('LB1 a bare id names nothing', R + 'Media/MediaLibraryRule.cs', "return reference.IndexOf(':') < 0 ? reference : null;", 'return null;'),
    ('LB2 a twin read as a record', R + 'Media/MediaLibraryRule.cs', "return reference.IndexOf(':') < 0 ? reference : null;", 'return reference;'),
    ('LB3 a record in no pack counted', R + 'Media/MediaLibraryRule.cs', 'if (i < 0) continue;', 'if (i < 0) i = 1;'),
    ('LB4 the sizes not added', R + 'Media/MediaLibraryRule.cs', 'size[i] += r.size;', 'size[i] = r.size;'),
    # Credits (test12s [credits])
    ('CR1 another language stands in', R + 'Media/MediaCreditRule.cs', ': WordCellRule.For(r.credit, lang, "", "");', ': (WordCellRule.For(r.credit, lang, "", "") is var v && v != "" ? v : WordCellRule.For(r.credit, "en", "", ""));'),
    ('CR2 a Draft credited', R + 'Media/MediaCreditRule.cs', ' || r.review != MediaVocabulary.Approved || Blank(r.credit)) continue;', ' || Blank(r.credit)) continue;'),
    ('CR3 a stand-in credited', R + 'Media/MediaCreditRule.cs', 'if (r == null || r.tier == MediaVocabulary.TierNone || r.review', 'if (r == null || r.review'),
    ('CR4 a blank credit listed', R + 'Media/MediaCreditRule.cs', ' || r.review != MediaVocabulary.Approved || Blank(r.credit)) continue;', ' || r.review != MediaVocabulary.Approved) continue;'),
    ('CR5 the cells order makes another credit', R + 'Media/MediaCreditRule.cs', '.Select(c => c.key + "\\t" + c.value).OrderBy(s => s, System.StringComparer.Ordinal));', '.Select(c => c.key + "\\t" + c.value));'),
    ('CR6 a space is a word', R + 'Media/MediaCreditRule.cs', 'word.All(c => c == null || string.IsNullOrWhiteSpace(c.value));', 'word.All(c => c == null || string.IsNullOrEmpty(c.value));'),
    # Ready (test12s [checks], [proto]; test12b [ready], [still])
    ('RD1 LAB: the check ignores the review state', R + 'Media/MediaReadyRule.cs', 'if (r.review != MediaVocabulary.Approved)\n', 'if (false)\n'),
    ('RD2 LAB: the check ignores the still', R + 'Media/MediaReadyRule.cs', 'if (r.moves && MediaLibraryRule.Find(library, r.still) == null)', 'if (false)'),
    ('RD3 LAB: the rights check dropped', R + 'Media/MediaReadyRule.cs', 'if (MediaLabelRule.Ai(r).Used && r.input_rights == MediaVocabulary.RightsUnknown)', 'if (false)'),
    ('RD4 every moving kind needs a twin', R + 'Media/MediaReadyRule.cs', 'if (r.moves && Contains(MediaVocabulary.TwinKinds, r.kind) && string.IsNullOrEmpty(r.fallback))', 'if (r.moves && string.IsNullOrEmpty(r.fallback))'),
    ('RD5 How we know not asked', R + 'Media/MediaReadyRule.cs', 'if (MediaLabelRule.IsReconstruction(r) && MediaCreditRule.Blank(r.evidence.how))', 'if (false)'),
    ('RD6 an inverted box allowed', R + 'Media/MediaReadyRule.cs', ' || b[2] <= b[0] || b[3] <= b[1]);', ');'),
    ('RD7 a record in no pack checked', R + 'Media/MediaReadyRule.cs', 'if (r == null || r.tier == MediaVocabulary.TierNone) continue;', 'if (r == null) continue;'),
    ('RD8 LAB: the shipped stage forgets the prototype', R + 'Media/MediaReadyRule.cs', 'if (stage == MediaStage.Shipped && ProtoOnly(r, library))', 'if (false)'),
    ('RD9 the prototype refused in the Editor too', R + 'Media/MediaReadyRule.cs', 'if (stage == MediaStage.Shipped && ProtoOnly(r, library))', 'if (ProtoOnly(r, library))'),
    ('RD10 the inputs not followed', R + 'Media/MediaReadyRule.cs', '                if (q != null && q != r && q.input_rights == MediaVocabulary.RightsPrototype) return true;\n', ''),
    ('RD11 a record with no state approved', 'Runtime/Records/MediaRecord.cs', 'public string review = MediaVocabulary.Draft;', 'public string review = MediaVocabulary.Approved;'),
    # Ladder (test12s [ladder])
    ('LD1 LAB: the ladder plays a Draft for visitors', R + 'Media/MediaLadderRule.cs', 'else if (r.review != MediaVocabulary.Approved && !ctx.Preview)', 'else if (false)'),
    ('LD2 Reduce Motion stills the layers', R + 'Media/MediaLadderRule.cs', 'else if (ctx.Reduce && r.moves)', 'else if (ctx.Reduce)'),
    ('LD3 no twin, nothing', R + 'Media/MediaLadderRule.cs', 'twin == "") { want = MediaRungKind.Still;', 'twin == "") { want = MediaRungKind.Hidden;'),
    ('LD4 Calm plays the file', R + 'Media/MediaLadderRule.cs', 'else if (ctx.Calm) {', 'else if (false) {'),
    ('LD5 loading plays the twin', R + 'Media/MediaLadderRule.cs', 'else if (ctx.Loading) { want = MediaRungKind.Still;', 'else if (ctx.Loading) { want = MediaRungKind.Twin;'),
    ('LD6 a tier 0 phone plays the file', R + 'Media/MediaLadderRule.cs', 'else if (ctx.Tier == 0)', 'else if (ctx.Tier < 0)'),
    # Effects: the gate (test11v [resolve])
    ('EG1 LAB: the gate ignores the level and the floor', R + 'Effects/EffectGateRule.cs', '            var kind = EffectKinds.Find(look?.Kind)', '            if (look != null) return new EffectGate(EffectForm.Full, MotionForm.Play);\n            var kind = EffectKinds.Find(look?.Kind)'),
    ('EG2 the floor ignored', R + 'Effects/EffectGateRule.cs', 'if (floor.HasValue && floor.Value > form)', 'if (false)'),
    ('EG3 a floor makes it louder', R + 'Effects/EffectGateRule.cs', 'if (floor.HasValue && floor.Value > form)', 'if (floor.HasValue && floor.Value != form)'),
    ('EG4 a look\'s own motion kind ignored', R + 'Effects/EffectGateRule.cs', 'string mk = !string.IsNullOrEmpty(look.Motion) ? look.Motion : kind.Motion;', 'string mk = kind.Motion;'),
    ('EG5 a still declaration ignored', R + 'Effects/EffectGateRule.cs', 'if (form != EffectForm.Full && DeclOf(look, form).Kind == EffectFormKind.Still) form = EffectForm.Still;', ''),
    ('EG6 a floor at Reduced always fades', R + 'Effects/EffectGateRule.cs', '(reduced == ReducedTransition.Cut ? MotionForm.Cut : MotionForm.Fade)', 'MotionForm.Fade'),
    ('EG7 a fade read as a still', R + 'Effects/EffectGateRule.cs', '? EffectForm.Still\n                : EffectForm.Reduced;', '? EffectForm.Still\n                : EffectForm.Still;'),
    ('EG8 an unknown kind is the first kind', R + 'Effects/EffectGateRule.cs', '?? throw new ArgumentException("effects: no kind \\"" + look?.Kind + "\\" (EffectKinds.All)");', '?? EffectKinds.All[0];'),
    # Effects: the resolver
    ('ER1 the form\'s changes ignored', R + 'Effects/EffectResolver.cs', 'foreach (var c in decl.Changes) knobs[c.Key] = c.Value;', '{ }'),
    ('ER2 a card use takes the intensity', R + 'Effects/EffectResolver.cs', 'string intensity = kind.Surface == EffectSurface.Wall && ', 'string intensity = '),
    ('ER3 the intensity not applied', R + 'Effects/EffectResolver.cs', '(Math.Floor(d * factor * 100 + 0.5) / 100)', '(Math.Floor(d * 100 + 0.5) / 100)'),
    ('ER4 a strength truncated', R + 'Effects/EffectResolver.cs', '(Math.Floor(d * factor * 100 + 0.5) / 100)', '(Math.Floor(d * factor * 100) / 100)'),
    ('ER5 Cuts keep the fade', R + 'Effects/EffectResolver.cs', '(gate.How == MotionForm.Cut ? 0 : fadeMs)', '(fadeMs)'),
    ('ER6 the look itself changed', R + 'Effects/EffectResolver.cs', 'var knobs = new Dictionary<string, string>(look.Knobs ?? new Dictionary<string, string>());', 'var knobs = look.Knobs;'),
    ('ER7 the use\'s cue ignored', R + 'Effects/EffectResolver.cs', 'Cue = !string.IsNullOrEmpty(use.Cue) ? use.Cue : look.Cue ?? "",', 'Cue = look.Cue ?? "",'),
    ('ER8 the easing not Unity\'s', R + 'Effects/EffectResolver.cs', '? MotionRule.EaseName(e) : "";', '? e : "";'),
    # Effects: the build check and the budget (test11v [build], test13z)
    ('EB1 LAB: the check no longer asks for Calm', R + 'Effects/EffectBudgetRule.cs', '                if ((l.Calm ?? EffectFormDecl.Missing).Kind == EffectFormKind.Missing) result.Add(n + ": no Calm form");\n', ''),
    ('EB2 a moment\'s use counted', R + 'Effects/EffectBudgetRule.cs', 'if (l == null || u.Cue == EffectKinds.CueMoment || Alone(u, l)) continue;', 'if (l == null || Alone(u, l)) continue;'),
    ('EB3 a map layer always alone', R + 'Effects/EffectBudgetRule.cs', 'l.Kind == EffectKinds.MapLayer && u.Cue == EffectKinds.CueButton', 'l.Kind == EffectKinds.MapLayer'),
    ('EB4 a time use always alone', R + 'Effects/EffectBudgetRule.cs', 'u.Cue == EffectKinds.CueTime && !u.WhenFitsHome', 'u.Cue == EffectKinds.CueTime'),
    ('EB5 at its budget is over', R + 'Effects/EffectBudgetRule.cs', 'points > budget.Value', 'points >= budget.Value'),
    ('EB6 a taken id allowed', R + 'Effects/EffectBudgetRule.cs', 'if (!seen.Add(l.Id)) result.Add(', 'if (!seen.Add(l.Id) && false) result.Add('),
    ('EB7 a use with no look silent', R + 'Effects/EffectBudgetRule.cs', 'if (EffectResolver.Find(looks, u.Look) == null) result.Add(', 'if (false) result.Add('),
    ('EB8 the cost class unchecked', R + 'Effects/EffectBudgetRule.cs', '                if (l.Cost == null || !EffectKinds.CostPoints.ContainsKey(l.Cost)) result.Add(n + ": no cost class");\n', ''),
    ('EK1 heavy costs 2', R + 'Effects/EffectKinds.cs', '{ "heavy", 4 }', '{ "heavy", 2 }'),
    ('EK2 Strong is 1.5', R + 'Effects/EffectKinds.cs', '{ "strong", 1.4 }', '{ "strong", 1.5 }'),
    ('EK3 no cue In a moment', R + 'Effects/EffectKinds.cs', '("button", "Button"), ("moment", "In a moment"),', '("button", "Button"),'),
    # Part 3 and 5 (2026-12-02). DT: the device tier, moved from the M3 Wall kit (its V1-V13 there, adapted: the guard comes in as numbers)
    ('DT1 the hint wins over the measure', R + 'Device/DeviceTierRule.cs', 'return new DeviceTierState(measured ?? FromHint(hint, p), measured.HasValue);', 'return new DeviceTierState(FromHint(hint, p), measured.HasValue);'),
    ('DT2 the mean, not the median', R + 'Device/DeviceTierRule.cs', 'double m = Median(frameMs);', 'double m = frameMs.Average();'),
    ('DT3 a handful of frames decides', R + 'Device/DeviceTierRule.cs', 'if (frameMs == null || frameMs.Count < Math.Max(1, p.min_samples)) return null;', 'if (frameMs == null || frameMs.Count < 1) return null;'),
    ('DT4 a low GPU class ignored', R + 'Device/DeviceTierRule.cs', 'if (hint.RamMb < p.hint_low_ram_mb || hint.GpuClass == "low") return DeviceTier.Low;', 'if (hint.RamMb < p.hint_low_ram_mb) return DeviceTier.Low;'),
    ('DT5 no headroom gain', R + 'Device/DeviceTierRule.cs', 'bonus = Math.Min(bonus + 1, DefOf(st.Tier, p).loops);', 'bonus = Math.Min(bonus, DefOf(st.Tier, p).loops);'),
    ('DT6 every tier gains', R + 'Device/DeviceTierRule.cs', 'if (st.Tier != DeviceTier.High || frameMs >= p.headroom_ms)', 'if (frameMs >= p.headroom_ms)'),
    ('DT7 a slow frame keeps the count', R + 'Device/DeviceTierRule.cs', 'return new DeviceTierState(st.Tier, st.Measured, 0, st.LoopBonus);', 'return new DeviceTierState(st.Tier, st.Measured, st.HeadroomS, st.LoopBonus);'),
    ('DT8 the gain kept when the guard steps', R + 'Device/DeviceTierRule.cs', 'if (guardSteps > 0 || thermal != ThermalWarning.None)', 'if (thermal != ThermalWarning.None)'),
    ('DT9 past the tier loops', R + 'Device/DeviceTierRule.cs', 'return Math.Min(max, Math.Min(policyLoops, max) + Math.Max(0, st.LoopBonus));', 'return Math.Min(policyLoops, max) + Math.Max(0, st.LoopBonus);'),
    ('DT10 heat ignored', R + 'Device/DeviceTierRule.cs', 'if (thermal != ThermalWarning.None) f = f == EffectForm.Full ? EffectForm.Calm : EffectForm.Still;', ''),
    ('DT11 the starting form ignored', R + 'Device/DeviceTierRule.cs', 'var f = FormOf(DefOf(st.Tier, p).form);', 'var f = EffectForm.Full;'),
    ('DT12 the guard floor ignored', R + 'Device/DeviceTierRule.cs', 'if (guardFloor.HasValue && guardFloor.Value > f) f = guardFloor.Value;', ''),
    ('DT13 Low plays showcases', R + 'Device/DeviceTierRule.cs', 'showcase && !DefOf(tier, p).showcase', 'false'),
    ('DT14 a lower guard floor lifts the tier', R + 'Device/DeviceTierRule.cs', 'if (guardFloor.HasValue && guardFloor.Value > f)', 'if (guardFloor.HasValue)'),
    # WI: the words importer; WC: the CSV; WO: the owners; WJ: the file writer
    ('WI1 the author\'s cell overwritten', R + 'Words/WordImportRule.cs', 'bool untouched = was != null && cur.value == was.value;', 'bool untouched = true;'),
    ('WI2 a conflict never reported', R + 'Words/WordImportRule.cs', 'conflicts.Add(new WordConflict(domain, e.key, inc.key, cur.value, inc.value));', '{ }'),
    ('WI3 a moved owner stays in its old file', R + 'Words/WordImportRule.cs', 'if (at != domain)', 'if (false)'),
    ('WI4 an orphan not reported', R + 'Words/WordImportRule.cs', 'rep.Orphans.Add((f.Key, e.key));', ''),
    ('WI5 an unowned row written', R + 'Words/WordImportRule.cs', 'string domain = owners?.DomainOf(w.Row.Owner) ?? "";', 'string domain = (owners?.DomainOf(w.Row.Owner) ?? "") is var dd && dd == "" ? "Unowned" : dd;'),
    ('WI6 audience rows not joined', R + 'Words/WordImportRule.cs', 'if (audRows.TryGetValue(r.Key, out var own))', 'if (false && audRows.TryGetValue(r.Key, out var own))'),
    ('WI7 LAB: Expert\'s text for every audience lost', R + 'Words/WordImportRule.cs', 'string v = own.TryGetValue(a, out var ar) ? Text(ar, l) : Text(r, l);', 'string v = Text(r, l);'),
    ('WI8 an empty text written as a cell', R + 'Words/WordImportRule.cs', 'if (v != "") cells.Add(new ScopeCell(l, v));', 'cells.Add(new ScopeCell(l, v));'),
    ('WI9 a dropped cell removed though the author changed it', R + 'Words/WordImportRule.cs', 'if (was != null && was.value == cur.value)\n                {\n                    cells.Remove(cur);', 'if (true)\n                {\n                    cells.Remove(cur);'),
    ('WI10 the importer forgets what it wrote', R + 'Words/WordImportRule.cs', 'e.lab = Clone(now);', ''),
    ('WI11 the old file not rewritten after a move', R + 'Words/WordImportRule.cs', '                    plan.Changed.Add(at);\n', ''),
    ('WC1 a doubled quote kept double', R + 'Words/WordCsvRule.cs', 'if (i + 1 < t.Length && t[i + 1] == \'"\') { f.Append(\'"\'); i++; }', 'if (false) { }'),
    ('WC2 where keeps the separator', R + 'Words/WordCsvRule.cs', 'Where = sep < 0 ? "" : c.Substring(sep + OwnerSeparator.Length),', 'Where = sep < 0 ? "" : c.Substring(sep),'),
    ('WC3 LAB: a duplicate key passes', R + 'Words/WordCsvRule.cs', 'if (!seen.Add(r.Key)) bad.Add("duplicate key " + r.Key);', 'seen.Add(r.Key);'),
    ('WC4 an Expert row needs English', R + 'Words/WordCsvRule.cs', 'if (a == null && (!r.Texts', 'if ((!r.Texts'),
    ('WO1 a prefix over the exact part', R + 'Words/WordImportRule.cs', 'if (exact.TryGetValue(owner, out var d)) return d;', ''),
    ('WO2 the first prefix, not the longest', R + 'Words/WordImportRule.cs', 'if (p.Prefix.Length > len && owner', 'if (len < 0 && owner'),
    ('WJ1 the file forgets the lab cells', R + 'Words/WordImportRule.cs', '.Append(",\\n      \\"lab\\": ").Append(Cells(w.lab))', ''),
    # SS: save slices
    ('SS1 Forget clears the packs', R + 'Saves/SaveSliceRegistry.cs', 'Where(s => s.Forget == ForgetKind.Clear)', 'Where(s => true)'),
    ('SS2 the least specific key wins', R + 'Saves/SaveSliceRegistry.cs', 'if (Covers(k, key) && k.Length > len)', 'if (Covers(k, key) && len < 0)'),
    ('SS3 a name that starts like a key is under it', R + 'Saves/SaveSliceRegistry.cs', 'return key.StartsWith(declared + ".", StringComparison.Ordinal);', 'return key.StartsWith(declared, StringComparison.Ordinal);'),
    ('SS4 a key two slices declare', R + 'Saves/SaveSliceRegistry.cs', 'if (other != null) throw new ArgumentException("key "', 'if (false) throw new ArgumentException("key "'),
    ('SS5 the visit memory reported unsaved', R + 'Saves/SaveSliceRegistry.cs', 'Where(k => !session.Contains(k) && OwnerOf(k) == null)', 'Where(k => OwnerOf(k) == null)'),
    ('SS6 a newer file read', R + 'Saves/SaveSliceRegistry.cs', 'if (storedVersion > current)', 'if (false)'),
    ('SS7 a missing step migrates', R + 'Saves/SaveSliceRegistry.cs', 'if (hasStep == null || !hasStep(v))', 'if (hasStep == null)'),
    ('SS8 consent not asked again', R + 'Saves/SaveSliceRegistry.cs', 'ConsentAskedAgain = clear.Contains(SaveSlices.Consent),', 'ConsentAskedAgain = false,'),
    ('SS9 LAB: Forget skips the routes slice', R + 'Saves/SaveSliceRegistry.cs', '"P.routeTime", "tilestories.routePlace." }, block: "M10"),', '"P.routeTime", "tilestories.routePlace." }, ForgetKind.Keep, "M10"),'),
    # SI: session id; EL: event list; PV: privacy; SL: the session line
    ('SI1 look-alikes in the id', R + 'Study/SessionIdRule.cs', '"ABCDEFGHJKMNPQRSTUVWXYZ23456789"', '"ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"'),
    ('SI2 no dash', R + 'Study/SessionIdRule.cs', 'return s.ToString(0, 3) + "-" + s.ToString(3, 3);', 'return s.ToString();'),
    ('SI3 a typed id kept lower case', R + 'Study/SessionIdRule.cs', '.Select(char.ToUpperInvariant)', '.Select(c => c)'),
    ('EL1 an undeclared pair written', R + 'Consent/MetricsEventRule.cs', 'if (list == null || !list.IsDeclared(feature, ev)) return null;', 'if (list == null) return null;'),
    ('EL2 a feature registered twice', R + 'Study/MetricEventList.cs', 'if (Of(decl.Feature) != null) throw', 'if (false) throw'),
    ('EL3 a negative count', R + 'Consent/MetricsEventRule.cs', 'if (n.HasValue) e.N = Math.Max(0, n.Value);', 'if (n.HasValue) e.N = n.Value;'),
    ('EL4 the count never written', R + 'Consent/MetricsEventRule.cs', '            Add("n", e.N);\n', ''),
    ('PV1 the profile sent to a remote service', R + 'Consent/MetricsEventRule.cs', 'if (e.Study != true) r.Aud = r.Look = r.Len = r.Lang = r.Adapt = r.Cond = "";', ''),
    ('PV2 study mode stripped too', R + 'Consent/MetricsEventRule.cs', 'if (e.Study != true) r.Aud', 'if (true) r.Aud'),
    ('PV3 the local event cleaned', R + 'Consent/MetricsEventRule.cs', 'var r = e.Copy();', 'var r = e;'),
    ('SL1 a file without consent', R + 'Study/SessionLineRule.cs', 'public static bool MayWrite(ConsentAnswer answer) => answer == ConsentAnswer.Yes;', 'public static bool MayWrite(ConsentAnswer answer) => answer != ConsentAnswer.No;'),
    ('SL2 a broken line read as an event', R + 'Study/SessionLineRule.cs', 'if (e == null) broken++;\n                else result.Add(e);', 'if (e == null) broken++;\n                result.Add(e);'),
    ('SL3 a quote not escaped', R + 'Study/SessionLineRule.cs', 'case \'"\': s.Append("\\\\\\""); break;', ''),
    ('SL4 trailing text accepted', R + 'Study/SessionLineRule.cs', 'return i == line.Length ? o : null;', 'return o;'),
    # OB: outbox; VC: the visit clock
    ('OB1 a live send waits', R + 'Outbox/OutboxRule.cs', 'state = live ? "sent" : "waiting"', 'state = "waiting"'),
    ('OB2 newest first', R + 'Outbox/OutboxRule.cs', '.OrderBy(e => e.n)', '.OrderByDescending(e => e.n)'),
    ('OB3 sent entries persist', R + 'Outbox/OutboxRule.cs', 'public static List<OutboxEntry> Persisted(IEnumerable<OutboxEntry> queue) => Waiting(queue);', 'public static List<OutboxEntry> Persisted(IEnumerable<OutboxEntry> queue) => (queue ?? Enumerable.Empty<OutboxEntry>()).ToList();'),
    ('VC1 LAB: the clock left to the first route', R + 'Visit/VisitClockRule.cs', '=> ev == Welcome ? now : t0 != 0 ? t0 : now;', '=> t0 != 0 ? t0 : (ev == Welcome ? 0 : now);'),
    ('VC3 thirty minutes away keeps the visit', R + 'Visit/VisitClockRule.cs', '=> awayMs >= GapMs;', '=> awayMs > GapMs;'),
    ('VC2 a route restarts the clock', R + 'Visit/VisitClockRule.cs', '=> ev == Welcome ? now : t0 != 0 ? t0 : now;', '=> ev == Welcome ? now : now;'),
    # NW: the network; OF: the offline forms; PK: packs; MS / MM: the media source and the move test
    ('NW1 LAB: the network always live', R + 'Network/NetworkRule.cs', 'public static bool Live(NetState n) => n == NetState.Wifi || n == NetState.Mobile;', 'public static bool Live(NetState n) => true;'),
    ('NW2 a slow network counts as live', R + 'Network/NetworkRule.cs', 'public static bool Live(NetState n) => n == NetState.Wifi || n == NetState.Mobile;', 'public static bool Live(NetState n) => n != NetState.Offline;'),
    ('NW3 the open card ignored', R + 'Network/NetworkRule.cs', 'if (cardOpen) return', 'if (false) return'),
    ('NW4 A mark only ignored', R + 'Network/NetworkRule.cs', 'var shown = markOnly ? NetNotice.Mark : NetNotice.Banner;', 'var shown = NetNotice.Banner;'),
    ('NW5 back online sends nothing', R + 'Network/NetworkRule.cs', 'sendWaiting: true', 'sendWaiting: false'),
    ('NW6 LAB: the slow wait skipped', R + 'Network/NetworkRule.cs', 'Math.Max(1, slowWaitS > 0 ? slowWaitS : 6) * 1000', 'Math.Max(1, slowWaitS > 0 ? slowWaitS : 6) * 0'),
    ('NW7 the first reading treated as a change', R + 'Network/NetworkRule.cs', 'if (!st.State.HasValue) return new NetStep(new NetFollow(now, st.Shown), true);', ''),
    ('NW8 the mark opens nothing', R + 'Network/NetworkRule.cs', 'shown == NetNotice.Mark ? NetNotice.Banner : shown;', 'shown;'),
    ('NW9 every network is Wi-Fi', R + 'Network/NetworkRule.cs', 'return reachability == 2 ? NetState.Wifi : NetState.Mobile;', 'return NetState.Wifi;'),
    ('OF1 a second record kept beside the first', R + 'Network/OfflineFormRegistry.cs', 'forms.RemoveAll(f => f.Id == form.Id);', ''),
    ('OF2 Wi-Fi takes the offline form', R + 'Network/OfflineFormRegistry.cs', ': n == NetState.Offline ? Offline : "";', ': Offline;'),
    ('PK1 LAB: the Wi-Fi rule ignored', R + 'Packs/PackRule.cs', 'public static bool MayLoad(bool anyNetwork, NetState n) => anyNetwork ? NetworkRule.Live(n) : NetworkRule.OnWifi(n);', 'public static bool MayLoad(bool anyNetwork, NetState n) => NetworkRule.Live(n);'),
    ('PK2 a waiting download never starts', R + 'Packs/PackRule.cs', '(s == PackState.Waiting || s == PackState.Paused) && mayLoad ? Ask', '(s == PackState.Paused) && mayLoad ? Ask'),
    ('PK3 a download goes on without the network', R + 'Packs/PackRule.cs', 's == PackState.Loading && !mayLoad ? PackState.Paused : s;', 's;'),
    ('PK4 the offer twice', R + 'Packs/PackRule.cs', 'offerOn && !offered && full', 'offerOn && full'),
    ('PK5 the offer over the consent', R + 'Packs/PackRule.cs', ' && !consentShowing;', ';'),
    ('PK6 a budget of 0 warns', R + 'Packs/PackRule.cs', 'if (b > 0 && size > b)', 'if (size > b)'),
    ('MS1 a record read as a legacy path', R + 'Media/MediaSourceRule.cs', 'var rec = MediaLibraryRule.Find(library, v);', 'MediaRecord rec = null;'),
    ('MS2 a record outside the catalog loads', R + 'Media/MediaSourceRule.cs', 'inCatalog != null && inCatalog(rec.id)', 'true'),
    ('MS3 the extension kept for Resources', R + 'Media/MediaSourceRule.cs', 'if (dot > slash) p = p.Substring(0, dot);', ''),
    ('MM1 other bytes pass', R + 'Media/MediaSourceRule.cs', 'else if (b != a) problems.Add', 'else if (false) problems.Add'),
    ('MM2 missing before counted as lost', R + 'Media/MediaSourceRule.cs', 'problems.Add(new MediaMoveProblem(MediaMoveProblemKind.MissingBefore, w, then[w].Value));', 'problems.Add(new MediaMoveProblem(MediaMoveProblemKind.Lost, w, then[w].Value));'),
    ('MM3 captions share the picture\'s id', R + 'Media/MediaSourceRule.cs', 'return ext == "vtt" || ext == "srt" ? id + "_captions" : id;', 'return id;'),
    ('MM4 a clash ignored', R + 'Media/MediaSourceRule.cs', 'if (byId.TryGetValue(id, out var other))', 'if (false && byId.TryGetValue(id, out var other))'),
    # K3 (2026-12-02, round L2e). EL/PV: the event list's reference and the Lab's fields; SE: the study's events; SS: slices; SL: the sink
    ('EL5 the reference loses place tap', R + 'Study/MetricEventList.cs', '            D("place", "tap", M2a,', '            D("placex", "tap", M2a,'),
    ('EL6 the v1 freeze leaves out the mark', R + 'Study/MetricEventList.cs', 'd.Block == M2a || d.Block == M2b', 'd.Block == M2a'),
    ('EL7 the parity ignores the events', R + 'Study/MetricEventList.cs', 'if (string.Join(" ", c.Evs) != string.Join(" ", d.Evs)) r.Add', 'if (false) r.Add'),
    ('EL8 the parity ignores the owner', R + 'Study/MetricEventList.cs', 'if (c.Owner != d.Owner) r.Add(c.Feature', 'if (false) r.Add(c.Feature'),
    ('EL9 the parity misses an unregistered feature', R + 'Study/MetricEventList.cs', 'built.Contains(x.Block) && composed?.Of(x.Feature) == null', 'false'),
    ('EL10 the parity counts later blocks', R + 'Study/MetricEventList.cs', 'built.Contains(x.Block) && composed', 'composed'),
    ('EL11 LAB: the build not written', R + 'Consent/MetricsEventRule.cs', '            Add("build", e.Build);\n', ''),
    ('EL12 the adaptation switch not written', R + 'Consent/MetricsEventRule.cs', '            Add("adapt", e.Adapt);\n', ''),
    ('EL13 the condition not copied', R + 'Consent/MetricsEventRule.cs', 'Cond = visit.Cond ?? "",', 'Cond = "",'),
    ('EL14 the fields out of the Lab\'s order', R + 'Consent/MetricsEventRule.cs', '            Add("adapt", e.Adapt);\n            Add("cond", e.Cond);\n', '            Add("cond", e.Cond);\n            Add("adapt", e.Adapt);\n'),
    ('PV4 LAB: the condition sent to a remote service', R + 'Consent/MetricsEventRule.cs', 'r.Adapt = r.Cond = "";', 'r.Adapt = "";'),
    ('SE1 LAB: a study change logged as the visitor\'s', R + 'Study/MetricEventList.cs', 'if (source == "study" || source == "experiment") return null;', 'if (source == "experiment") return null;'),
    ('SE2 the change without its source', R + 'Study/MetricEventList.cs', '(string.IsNullOrEmpty(source) ? "" : " (" + source + ")")', '""'),
    ('SE3 the p95 is the median', R + 'Study/MetricEventList.cs', 'd[Math.Min(d.Count - 1, (int)Math.Floor(d.Count * 0.95))]', 'd[d.Count / 2]'),
    ('SE4 the start before the consent', R + 'Study/MetricEventList.cs', 'new[] { ("app", "consent"), ("session", "start") }', 'new[] { ("session", "start"), ("app", "consent") }'),
    ('SE5 the consent without who', R + 'Study/MetricEventList.cs', '=> "yes · " + (who', '=> "yes" + (who'),
    ('SE6 ended written as an event', R + 'Study/MetricEventList.cs', ': outcome == UnpromptedOutcome.Ignored ? "ignored" : null;', ': outcome == UnpromptedOutcome.Ignored ? "ignored" : "ended";'),
    ('SE7 an end without a Yes', R + 'Study/MetricEventList.cs', '!string.IsNullOrEmpty(session) && answer == ConsentAnswer.Yes', '!string.IsNullOrEmpty(session)'),
    ('SE8 a block at the line counted', R + 'Study/MetricEventList.cs', 'Count(t => t < deepest)', 'Count(t => t <= deepest)'),
    ('SE9 the same query twice', R + 'Study/MetricEventList.cs', '>= SearchMinChars && query != lastWritten', '>= SearchMinChars'),
    ('SS10 LAB: New visitor erases the session files', R + 'Saves/SaveSliceRegistry.cs', 'new SaveSliceDecl(Study, "Services", new[] { "tilestories.session." }, ForgetKind.Keep, "M2a",', 'new SaveSliceDecl(Study, "Services", new[] { "tilestories.session." }, ForgetKind.Clear, "M2a",'),
    ('SS11 LAB: the session left open by New visitor', R + 'Saves/SaveSliceRegistry.cs', 'public bool EndSessionFirst = true;', 'public bool EndSessionFirst = false;'),
    ('SS12 the parity ignores the owner', R + 'Saves/SaveSliceRegistry.cs', 'if (c.Owner != d.Owner) r.Add(c.Id', 'if (false) r.Add(c.Id'),
    ('SS13 the parity ignores what New visitor does', R + 'Saves/SaveSliceRegistry.cs', 'if (c.Forget != d.Forget) r.Add', 'if (false) r.Add'),
    ('SS14 the parity misses an unregistered slice', R + 'Saves/SaveSliceRegistry.cs', 'built.Contains(x.Block) && composed?.Of(x.Id) == null', 'false'),
    ('WH1 who written swapped', R + 'Consent/ConsentRule.cs', 'who == ConsentWho.Adult ? "adult" : who == ConsentWho.GuardianAssent ? "guardian + assent"', 'who == ConsentWho.Adult ? "guardian + assent" : who == ConsentWho.GuardianAssent ? "adult"'),
    ('SL5 LAB: a yes nobody said writes', R + 'Study/SessionLineRule.cs', '=> answer == ConsentAnswer.Yes && who != ConsentWho.None;', '=> answer == ConsentAnswer.Yes;'),
    # CF: the consent's child path and ages; G6: the depth id
    ('CF1 LAB: a guardian\'s consent alone is a yes', R + 'Consent/ConsentRule.cs', 'case ConsentTap.Guardian: return new ConsentTapResult(ConsentStep.Assent, null, ConsentWho.None, null, false);', 'case ConsentTap.Guardian: return new ConsentTapResult(ConsentStep.Closed, ConsentAnswer.Yes, ConsentWho.GuardianAssent, UnpromptedOutcome.Taken, true);'),
    ('CF2 the assent recorded as an adult', R + 'Consent/ConsentRule.cs', 'ConsentAnswer.Yes, ConsentWho.GuardianAssent, UnpromptedOutcome.Taken, true);\n                default', 'ConsentAnswer.Yes, ConsentWho.Adult, UnpromptedOutcome.Taken, true);\n                default'),
    ('CF3 a no starts the session', R + 'Consent/ConsentRule.cs', 'ConsentAnswer.No, ConsentWho.None, UnpromptedOutcome.NotNow, false);', 'ConsentAnswer.No, ConsentWho.None, UnpromptedOutcome.NotNow, true);'),
    ('CF4 the child skips the guardian', R + 'Consent/ConsentRule.cs', 'case ConsentTap.Child: return new ConsentTapResult(ConsentStep.Guardian,', 'case ConsentTap.Child: return new ConsentTapResult(ConsentStep.Assent,'),
    ('CF5 study mode reads the metrics\' age', R + 'Consent/ConsentRule.cs', 'int a = studyOn ? studyAge : metricsAge;', 'int a = metricsAge;'),
    ('CF6 no age set: none', R + 'Consent/ConsentRule.cs', 'return a > 0 ? a : 18;', 'return a;'),
    ('CF7 the study line in the child\'s words', R + 'Consent/ConsentRule.cs', 'if (step == ConsentStep.Assent) return new[] { "fb_assent_l1", "fb_assent_l2", "fb_assent_l3" };', ''),
    ('G6 the default Depth is the Lab\'s key', 'Runtime/Data/ProfilesDefinition.cs', 'public string default_length = "normal";', 'public string default_length = "classic";'),
    ('G6b Normal keyed as classic in the rule', R + 'Profile/ShownRule.cs', 'new KeyValuePair<string, int>("normal", 6),', 'new KeyValuePair<string, int>("classic", 6),'),
    ('G6c the Lab option read as is', R + 'Scope/ProfileValues.cs', 'option == "classic" ? "normal" : option ?? "";', 'option ?? "";'),
    ('G7 the metrics age 16', 'Runtime/Data/FeedbackSettings.cs', 'public int metrics = 13;', 'public int metrics = 16;'),
    # UN: the unprompted manager
    ('UN1 LAB: the manager ignores the system notices', R + 'Unprompted/UnpromptedRule.cs', 'if (slot.Notices != null && slot.Notices.Count > 0) return new PaceAnswer(false, "a system notice shows first', 'if (false) return new PaceAnswer(false, "a system notice shows first'),
    ('UN2 a notice waits for a safety notice too long', R + 'Unprompted/UnpromptedRule.cs', 'if (d.Class == UnpromptedClass.Notice) return new PaceAnswer(true, "");', ''),
    ('UN3 a safety notice beaten by a safety notice', R + 'Unprompted/UnpromptedRule.cs', 'if (d.Class == UnpromptedClass.Safety) return new PaceAnswer(true, "");', ''),
    ('UN4 two at a time', R + 'Unprompted/UnpromptedRule.cs', '&& slot.Showing != d.Id) return', '&& false) return'),
    ('UN5 the answer ignored', R + 'Unprompted/UnpromptedRule.cs', 'if (slot.Answer && d.Class != UnpromptedClass.Answer)', 'if (false)'),
    ('UN6 busy ignored', R + 'Unprompted/UnpromptedRule.cs', 'if (!string.IsNullOrEmpty(slot.Busy)) return new PaceAnswer(false, slot.Busy);', ''),
    ('UN7 once a visit ignored', R + 'Unprompted/UnpromptedRule.cs', 'if (d.Once && done != null && done.Contains(d.Id))', 'if (false)'),
    ('UN8 the offer pace skipped', R + 'Unprompted/UnpromptedRule.cs', 'if (d.Pace == UnpromptedPace.Offer) return OfferPaceRule.May', 'if (false) return OfferPaceRule.May'),
    ('UN9 the priority ignored', R + 'Unprompted/UnpromptedRule.cs', '=> (int)d.Class * 100 - d.Priority;', '=> (int)d.Class * 100;'),
    ('UN10 the priority reversed', R + 'Unprompted/UnpromptedRule.cs', '=> (int)d.Class * 100 - d.Priority;', '=> (int)d.Class * 100 + d.Priority;'),
    ('UN11 a system notice takes the slot', R + 'Unprompted/UnpromptedRule.cs', '                if (!IsSystem(d))\n', '                if (true)\n'),
    ('UN12 played leaves the slot', R + 'Unprompted/UnpromptedRule.cs', 'else if (st.Showing == d.Id && outcome != UnpromptedOutcome.Played)', 'else if (st.Showing == d.Id)'),
    ('UN13 the pace not told', R + 'Unprompted/UnpromptedRule.cs', '                st.Offer = OfferPaceRule.After(st.Offer, kind.Value, o, now);', ''),
    ('UN14 the scene counted as its own kind', R + 'Unprompted/UnpromptedRule.cs', 'var kind = paceKind ?? d.Kind;', 'var kind = d.Kind ?? paceKind;'),
    ('UN15 a mark holds the slot', R + 'Unprompted/UnpromptedRule.cs', 'if (on) (mark ? st.Marks : st.Notices).Add(id);', 'if (on) st.Notices.Add(id);'),
    ('UN16 a notice shown twice', R + 'Unprompted/UnpromptedRule.cs', 'if (on && !was) return UnpromptedOutcome.Shown;', 'if (on) return UnpromptedOutcome.Shown;'),
    ('UN17 a view never folds', R + 'Unprompted/UnpromptedRule.cs', ': now - st.ShownAt < OfferPaceRule.FoldS)', ': true)'),
    ('UN18 LAB: a Solemn end of 0 holds the first minutes', R + 'Unprompted/UnpromptedRule.cs', 'solemnEnd.HasValue && solemnEnd.Value != 0 ? solemnEnd : null', 'solemnEnd'),
    ('UN19 a new visit keeps the once memory', R + 'Unprompted/UnpromptedRule.cs', '            st.Done = new HashSet<string>();\n        }', '        }'),
    ('UN20 a safety notice not seen in the dock', R + 'Unprompted/UnpromptedRule.cs', 'Safety = st.Notices.Any(', 'Safety = false && st.Notices.Any('),
    ('UN21 the speaking guide not busy', R + 'Unprompted/UnpromptedRule.cs', ': guideSpeaking ? "never over a sentence: the guide is speaking"', ': false ? ""'),
    ('UN22 holds names the id', R + 'Unprompted/UnpromptedRule.cs', 'if (n != null) return reg?.Of(n)?.Name ?? n;', 'if (n != null) return n;'),
    ('UN23 a thing twice', R + 'Unprompted/UnpromptedRule.cs', 'if (Of(decl.Id) != null) throw', 'if (false) throw'),
    ('UN24 the dock unordered', R + 'Unprompted/UnpromptedRule.cs', '(ids ?? Enumerable.Empty<string>()).OrderBy(i => RankOf(reg, i)).ToList();', '(ids ?? Enumerable.Empty<string>()).ToList();'),
    ('UN25 free with a client showing', R + 'Unprompted/UnpromptedRule.cs', '&& string.IsNullOrEmpty(s.Showing) && !s.Answer', '&& !s.Answer'),
    ('UN26 the row without its plan', R + 'Unprompted/UnpromptedRule.cs', '(d.Planned != "" ? "(planned, " + d.Planned + ") " : "")', '""'),
    # PK: packs (L2e); DS: the phone's states
    ('PK7 LAB: a cut download starts from 0', R + 'Packs/PackRule.cs', 'if (!mayLoad) return got > 0 ? PackState.Paused : PackState.Waiting;', 'if (!mayLoad) return PackState.Waiting;'),
    ('PK8 LAB: not enough space ignored', R + 'Packs/PackRule.cs', 'if (freeBytes.HasValue && freeBytes.Value < NeedBytes(fullBytes, got)) return PackState.Storage;', ''),
    ('PK9 the space asked for the whole pack', R + 'Packs/PackRule.cs', '=> fullBytes * (1 - got);', '=> fullBytes;'),
    ('PK10 progress never done', R + 'Packs/PackRule.cs', ': got >= 1 ? PackState.Done : s;', ': s;'),
    ('PK11 no Try again', R + 'Packs/PackRule.cs', ': s == PackState.Storage ? "pack_retry" : "";', ': "";'),
    ('PK12 the joiner forgets the space', R + 'Packs/PackRule.cs', '? Ask(s, true, got, freeBytes, fullBytes) : s == PackState.Loading', '? Ask(s, true) : s == PackState.Loading'),
    ('DS1 saver keeps the tier', R + 'Device/DeviceTierRule.cs', '=> saverOn ? DeviceTier.Low : measured;', '=> measured;'),
    ('DS2 saver said every time', R + 'Device/DeviceTierRule.cs', '=> on && !saidBefore ? (true, true)', '=> on ? (true, true)'),
    ('DS3 the line during the call', R + 'Device/DeviceTierRule.cs', '=> !s.CallOn && s.PausedByCall;', '=> s.PausedByCall;'),
    ('DS4 the tour resumes by itself', R + 'Device/DeviceTierRule.cs', 'new CallActions(false, false, musicOn, false, false));', 'new CallActions(false, false, musicOn, false, true));'),
    ('DS5 a tap keeps the line', R + 'Device/DeviceTierRule.cs', '(new CallState(s.CallOn, false), new CallActions(false, false, false, false, tourPaused));', '(new CallState(s.CallOn, s.PausedByCall), new CallActions(false, false, false, false, tourPaused));'),
    ('DS6 the Mini player plays on', R + 'Device/DeviceTierRule.cs', 'new CallActions(tourPlaying, musicOn, false, miniPlaying, false)', 'new CallActions(tourPlaying, musicOn, false, false, false)'),
]

def run(kit, out):
    # forward slashes: Git Bash's dirname does not read a backslash path (os.path.join's on Windows); run with Git's bash first on PATH
    kit, out = kit.replace('\\', '/'), out.replace('\\', '/')
    p = subprocess.run([shutil.which('bash'), os.path.join(kit, '_compile_check', 'build_and_run.sh'), out], capture_output=True, text=True)
    lines = (p.stdout + p.stderr).splitlines()
    return p.returncode, lines

work = os.path.join(SCRATCH, 'mutkit')
out = os.path.join(SCRATCH, 'mutout')
if os.path.exists(work):
    shutil.rmtree(work)
shutil.copytree(KIT, work)
# the EK mutations change the EffectKinds mirror: its check against Unity's is off in the scratch copy
os.environ['KIT_MUTATION'] = '1'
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
