"""Mutation check for the Guide kit: copy the kit to a scratch folder, apply one mutation at a time, build and run with Unity's csc
(the kit's own build_and_run.sh, which compiles the M2, WallTime and M3 kits and Unity's AudioSpeedRule once into the scratch folder),
record which tests turn red. Never touches the kit itself.
The P mutations change the M2 Services kit's offer pace: the kits this one compiles are copied beside it in the scratch folder, and the
dependency DLL is rebuilt for each of those.
Usage: python mutate.py <kit dir> <scratch dir> [ids...]      (python mutate.py <kit dir> <scratch dir> --check: only checks that
every mutation applies once)"""
import json, os, shutil, subprocess, sys

KIT, SCRATCH = sys.argv[1], sys.argv[2]
R = 'Runtime/Rules/'
# the one offer pace lives at the end of the M2 Services kit's UnpromptedRule.cs since its K3 ('M2:' = a path in that kit's copy)
OFP = 'M2:Runtime/Rules/Unprompted/UnpromptedRule.cs'
OMR, GGR = R + 'Pacing/OfferMomentRule.cs', R + 'Pacing/GuidanceGateRule.cs'
VLK, RAR, GVR = R + 'Voice/VoiceLineKey.cs', R + 'Voice/ReadAlongRule.cs', R + 'Voice/GuideVoiceResolver.cs'
TSR, TPR, TIR = R + 'Tour/TourStageRule.cs', R + 'Tour/TourPlanRule.cs', R + 'Tour/TourIntroRule.cs'
AIR, AER, AQR = R + 'Ask/AskIntentRule.cs', R + 'Ask/AskEngineRule.cs', R + 'Ask/AskRequestRule.cs'
AAR, ATR, GAR = R + 'Ask/AskAnswerRule.cs', R + 'Ask/AskToolRule.cs', R + 'Ask/GameAskRule.cs'
TFR = R + 'Words/TextFoldRule.cs'
M = [
    # The one pace (suggest-plan.js offerPace, paceAfter, offerFirst; test13w, test13z, test14b)
    ('P1 How often Off ignored', OFP, 'if (gap == null && kind != OfferKind.Show) return new PaceAnswer(false, "off");', 'if (false) return new PaceAnswer(false, "off");'),
    ('P2 LAB: over an answer (Busy ignored)', OFP, 'if (st.Busy) return', 'if (false) return'),
    ('P3 a Solemn scene ignored', OFP, 'if (st.Solemn) return', 'if (false) return'),
    ('P4 no quiet after a Solemn scene', OFP, 'if (st.SolemnEnd != null && now - st.SolemnEnd.Value < SolemnMin * 60)', 'if (false)'),
    ('P5 LAB test13z: the pace always lets a show speak', OFP, 'if (st.Shows >= ShowMax)', 'if (st.Shows >= 9)'),
    ('P6 two shows in a row', OFP, 'if (st.LastBigKind == OfferKind.Show) return', 'if (false) return'),
    ('P7 a show right after a scene', OFP, 'if (st.LastBig != null && now - st.LastBig.Value < ShowGapMin * 60)', 'if (false)'),
    ('P8 more than three asks', OFP, 'if (kind == OfferKind.Ask && st.Asks >= AsksMax)', 'if (false)'),
    ('P9 three not nows end the asks too', OFP, 'if (kind != OfferKind.Ask && st.NotNow >= NotNowMax)', 'if (st.NotNow >= NotNowMax)'),
    ('P10 the ambient offer held by the first minutes', OFP, 'if (kind != OfferKind.Ambient && st.T0 != null', 'if (st.T0 != null'),
    ('P11 two ignored never double the gap', OFP, '(st.Ignored >= IgnoredToDouble ? 2 : 1)', '1'),
    ('P12 no gap', OFP, 'if (st.Last != null && now - st.Last.Value < g)', 'if (false)'),
    ('P13 a show offered not counted', OFP, 'if (kind == OfferKind.Show && outcome == OfferOutcome.Shown) s.Shows++;', ''),
    ('P14 a played scene not remembered', OFP, 's.LastBigKind = kind;', 's.LastBigKind = null;'),
    ('P15 an ask shown not counted', OFP, 'if (kind == OfferKind.Ask) s.Asks++;', ''),
    ('P16 a not now not counted', OFP, '                    s.NotNow++;\n', ''),
    ('P17 an answer keeps the ignored', OFP, 'case OfferOutcome.Taken:\n                    s.Ignored = 0;', 'case OfferOutcome.Taken:'),
    ('P18 the state changed in place', OFP, 'var s = (st ?? new OfferPaceState()).Copy();', 'var s = st ?? new OfferPaceState();'),
    ('P19 two due: the first listed', OFP, 'return due.OrderBy(k => Order.ToList().IndexOf(k)).First();', 'return due.First();'),
    ('P20 Rarely is Sometimes', OFP, 'case "rarely": return RarelyGapMin;', 'case "rarely": return SometimesGapMin;'),
    # The voice-line keys and the estimator (voice.js fnvKey, voiceKey, recFile, lineSecs)
    ('K1 not voicebench\'s hash', VLK, 'unchecked { h *= 0x01000193; }', 'unchecked { h *= 0x01000197; }'),
    ('K2 the text not trimmed', VLK, '(text ?? "").Trim())', '(text ?? ""))'),
    ('K3 the recipe out of the key', VLK, '(string.IsNullOrEmpty(recipe) ? "" : recipe + "|")', '""'),
    ('K4 a stand-in not said', VLK, 'return new VoiceLineFound(plain, !string.IsNullOrEmpty(recipe));', 'return new VoiceLineFound(plain, false);'),
    ('K5 the recipe\'s own clip never found', VLK, 'if (!string.IsNullOrEmpty(recipe) && lines.TryGetValue(Key(lang, text, recipe), out var own)) return new VoiceLineFound(own, false);', ''),
    ('K6 the rendered words ignored', VLK, 'if (w != null && w.Count >= 2) return w[w.Count - 1] / sp + GapS;', 'if (false) return 0;'),
    ('K7 an empty line takes no time', VLK, 'return Math.Max(1, WordCount(text)) * 60 / (WordsPerMinute * sp) + GapS;', 'return WordCount(text) * 60 / (WordsPerMinute * sp) + GapS;'),
    ('K8 no gap between lines', VLK, 'public const double GapS = 0.7;', 'public const double GapS = 0;'),
    ('K9 the address without its language', VLK, '=> set + "/" + lang + "/" + key;', '=> set + "/" + key;'),
    ('K10 the speed ignored on a rendered line', VLK, 'return w[w.Count - 1] / sp + GapS;', 'return w[w.Count - 1] + GapS;'),
    # The reading head (readalong.js, voice.js recPlay)
    ('R1 no 20 ms lead', RAR, 'if (words[2 * j] <= t + LeadS) k = j;', 'if (words[2 * j] <= t) k = j;'),
    ('R2 a slow frame skips words', RAR, 'for (int q = prev >= 0 && prev < k ? prev + 1 : k; q < k; q++) o.Add(q);', ''),
    ('R3 a seek starts the clip at 0', RAR, 'return from > 0 && from < n ? words[2 * from] : 0;', 'return 0;'),
    ('R4 a word under 60 ms', RAR, 'return Math.Max(MinWordMs, (words[2 * k + 1] - words[2 * k]) * 1000 / (rate > 0 ? rate : 1));', 'return (words[2 * k + 1] - words[2 * k]) * 1000 / (rate > 0 ? rate : 1);'),
    ('R5 the clip\'s rate ignored', RAR, '* 1000 / (rate > 0 ? rate : 1));', '* 1000);'),
    ('R6 a device word a whole timed word a character', RAR, '(msPerChar > 0 ? msPerChar : TimedWordMs(speed) / 6)', '(msPerChar > 0 ? msPerChar : TimedWordMs(speed))'),
    ('R7 an unlikely pace kept', RAR, 'if (!(per > 15 && per < 400)) return prevMsPerChar;', ''),
    ('R8 the pace not smoothed', RAR, 'return prevMsPerChar > 0 ? prevMsPerChar * 0.6 + per * 0.4 : per;', 'return per;'),
    ('R9 the estimate without spaces', RAR, 'c += lineWords[k].Length + 1;', 'c += lineWords[k].Length;'),
    ('R10 the time followed over word events', RAR, 'deviceSpeaking && !eventSeen && !ended && sinceStartS > NoEventS', 'deviceSpeaking && !ended && sinceStartS > NoEventS'),
    ('R11 the head passes its word', RAR, 'public const double MaxShare = 0.97;', 'public const double MaxShare = 1.5;'),
    ('R12 an ended line not lit whole', RAR, 'if (ended) return n;', ''),
    ('R13 the head behind its word', RAR, 'return k >= 0 && h < k ? k : h;', 'return h;'),
    ('R14 no step without the glide', RAR, 'if (!glide) return ended ? n : k < 0 ? 0 : k + 1 - 1e-6;', 'if (!glide) return k;'),
    ('R15 the glide under Reduce Motion', RAR, 'glideOn && MotionRule.Of("follow the voice", motion, reduced) == MotionForm.Play', 'glideOn'),
    ('R16 the glide twice as fast', RAR, 'Math.Min(1, dtMs / 90)', 'Math.Min(1, dtMs / 45)'),
    # The voice resolver (voice.js guideVoiceFor; test10l and its MUTATE twins)
    ('V1 LAB test10l: answers ordered as lines', GVR, 'Order = answer ? new List<VoiceSource> { live, rec, tail } : new List<VoiceSource> { rec, live, tail },', 'Order = new List<VoiceSource> { rec, live, tail },'),
    ('V2 an answer ends Silent', GVR, 'var tail = !answer && V.no_rec == "silent"', 'var tail = V.no_rec == "silent"'),
    ('V3 a Gemini set\'s own voices', GVR, 'set.Provider != "gemini" && !string.IsNullOrEmpty(sv)', '!string.IsNullOrEmpty(sv)'),
    ('V4 LAB test10l: the live voice not the set\'s', GVR, 'string voice = set != null && LiveOfSet.TryGetValue(set.Provider ?? "", out var sp) && sp == prov && set.Provider != "gemini" && !string.IsNullOrEmpty(sv)', 'string voice = false'),
    ('V5 an Edge set not Azure', GVR, '{ "edge", "azure" }, ', ''),
    ('V6 a live voice with no key', GVR, 'bool key = env.LiveKeys.Contains(prov);', 'bool key = true;'),
    ('V7 a live voice in any build', GVR, 'string why = !env.LiveAllowed ? "no live voice in this build" :', 'string why ='),
    ('V8 a device voice the phone lacks', GVR, 'Voice = !string.IsNullOrEmpty(pick) && dv.Contains(pick) ? pick : dv.FirstOrDefault() ?? ""', 'Voice = !string.IsNullOrEmpty(pick) ? pick : dv.FirstOrDefault() ?? ""'),
    ('V9 the visitor\'s pick not offered', GVR, 'bool mine = vis.VoiceOffered && vis.Voice != null && (vis.Voice == Device || env.Offered.Contains(vis.Voice));', 'bool mine = vis.Voice != null;'),
    ('V10 LAB test10l: the phone\'s voice not for answers', GVR, 'if (id == Device)\n', 'if (id == Device && !answer)\n'),
    ('V11 LAB test10l: the visitor\'s speed ignored', GVR, 'float v = visitor != null && visitor.SpeedOffered && visitor.Speed != null ? visitor.Speed.Value : voice.speed;', 'float v = voice.speed;'),
    ('V12 Off is not normal speed', GVR, 'if (voice.speeds == AudioSpeedRule.Off) return AudioSpeedRule.Normal;', ''),
    ('V13 the stand-in with the fewest lines', GVR, '.ThenByDescending(s => s.Lines)', '.ThenBy(s => s.Lines)'),
    ('V14 the live provider always Azure', GVR, '? (set != null && LiveOfSet.TryGetValue(set.Provider ?? "", out var p) ? p : "azure")', '? "azure"'),
    ('V15 a failed source speaks', GVR, 'if (s.Kind == VoiceSourceKind.Device || s.Kind == VoiceSourceKind.Silent || s.Ok) return s;', 'return s;'),
    ('V16 the ElevenLabs model lost', GVR, 'Model = prov == "eleven" ? L.model ?? "" : ""', 'Model = ""'),
    # The tour's stage (tour-stage.js; test12o [stage], test12q)
    ('S1 a Where the kind does not allow', TSR, 'if (!string.IsNullOrEmpty(where) && allow.Contains(where))', 'if (!string.IsNullOrEmpty(where))'),
    ('S2 the kind\'s default ignored', TSR, 'else if (decl != null) { s = decl.Def; from = "kind"; }', ''),
    ('S3 the kind\'s fall ignored', TSR, 's = decl != null && !string.IsNullOrEmpty(decl.Fall) && s == decl.Def ? decl.Fall : Quieter(s);', 's = Quieter(s);'),
    ('S4 LAB test12o: the fallback ignored', TSR, 'if (has != null && !has(s))', 'if (false)'),
    ('S5 Reduce Motion keeps Out of the wall', TSR, 'if (reduceMotion && (s == "out" || s == "through")) s = "wall";', ''),
    ('S6 the wall\'s stages not a Bead', TSR, 'return i >= 0 && i <= 3 ? wall : asks ? ask : tell;', 'return asks ? ask : tell;'),
    ('S7 past Panel no card', TSR, 'return i < 0 ? "caption" : i >= BalloonSizes.Count - 1 ? "card" : BalloonSizes[i + 1];', 'return i < 0 ? "caption" : BalloonSizes[Math.Min(i + 1, BalloonSizes.Count - 1)];'),
    ('S8 an unknown stage quieter to Around you', TSR, 'return Ladder[Math.Min(Ladder.Count - 1, i < 0 ? 4 : i + 1)];', 'return Ladder[Math.Min(Ladder.Count - 1, i + 1)];'),
    # The tour's plan (audiences.js stepFits, tour.js, wall-moments.js, step-onwall.js, controls.js)
    ('T1 every step told (Depth and audience ignored)', TPR, '.Where(s => s != null && ShownRule.StepShown(s.tags, itemOf?.Invoke(s.@ref), options) && (fits == null || fits(s)))', '.Where(s => s != null && (fits == null || fits(s)))'),
    ('T2 the block\'s tags ignored', TPR, 'ShownRule.StepShown(s.tags, itemOf?.Invoke(s.@ref), options)', 'ShownRule.StepShown(s.tags, null, options)'),
    ('T3 the other domains\' fits ignored', TPR, '&& (fits == null || fits(s)))', ')'),
    ('T4 a step without words says nothing', TPR, 'return own != "" ? own : WordCellRule.For(blockWords, lang, audience);', 'return own;'),
    ('T5 the minutes rounded up at once', TPR, 'Math.Ceiling(secs / 60 - 0.15)', 'Math.Ceiling(secs / 60)'),
    ('T6 two minutes is short', TPR, '=> minutes < ShortTourMin;', '=> minutes <= ShortTourMin;'),
    ('T7 StepK counts every step', TPR, 'if (s != null && s.@ref == st.@ref && s.act != "intro" && s.act != "teaser") k++;', 'if (s != null && s.act != "intro" && s.act != "teaser") k++;'),
    ('T8 LAB test12q: one word for every version', TPR, 'return c != null && int.TryParse(c.value, out int n) && n >= 0 ? new StepMoment("word", n, false) : new StepMoment("start", -1, true);', 'return int.TryParse(words?.FirstOrDefault()?.value, out int n) ? new StepMoment("word", n, false) : new StepMoment("start", -1, true);'),
    ('T9 At the end plays at the start', TPR, 'return new StepMoment(a == "end" ? "end" : "start", -1, false);', 'return new StepMoment("start", -1, false);'),
    ('T10 a step never goes to its time', TPR, 'if (id != "") return new TourTimeMove(id, false);', ''),
    ('T11 the next step never sweeps home', TPR, 'return new TourTimeMove("", timeMovedByStep);', 'return new TourTimeMove("", false);'),
    ('T12 LAB: the tour\'s end leaves the wall in 1580', TPR, 'return new TourTimeMove("", step != null && step.act == "end" && timeMovedByStep);', 'return new TourTimeMove("", false);'),
    ('T13 Stop takes the visitor\'s own time home', TPR, 'timeMovedByStep || (lastMover == TimeMover.Step && away)', 'timeMovedByStep || away'),
    ('T14 back and on swapped', TPR, 'bool back = stopIndex < prevIndex;', 'bool back = stopIndex > prevIndex;'),
    ('T15 the date said twice', TPR, 'return new TimeLead(back ? "at_time_back" : "at_time_on", dated && !said);', 'return new TimeLead(back ? "at_time_back" : "at_time_on", dated);'),
    ('T16 a lead-in for any audience', TPR, 'if (stopIndex == prevIndex || (audience != "fun" && audience != "expert")) return new TimeLead("", false);', 'if (stopIndex == prevIndex) return new TimeLead("", false);'),
    ('T17 Previous from the line\'s start', TPR, 'for (int j = 0; j < Math.Min(k, n); j++)', 'for (int j = 0; j < 0; j++)'),
    ('T18 a second tap replays again', TPR, 'bool again = lastTapAt != null && now - lastTapAt.Value < PreviousAgainS;', 'bool again = false;'),
    # The warm link lines (autotour.js round 16c)
    ('I1 a sentence ends after a title', TIR, r'(?<!\b(?:D|Dr|St|Sta|Sto|Mr|Mrs|c)\.)', ''),
    ('I2 a long first sentence dropped', TIR, 'if (outp.Count > 0 && n + w > cap) break;', 'if (n + w > cap) break;'),
    ('I3 Kept whole counts no words over', TIR, 'if (whole) over = Words(r) - cap;', 'if (whole) over = 0;'),
    ('I4 Cut keeps a word too many', TIR, '.Take(cap - 1)', '.Take(cap)'),
    ('I5 Cut keeps its comma', TIR, '"[,;:]$", "") + "…"', '"$^", "") + "…"'),
    ('I6 no stride per place', TIR, '=> seed + Salt(set) + k * Math.Max(1, places);', '=> seed + Salt(set) + k;'),
    ('I7 no salt per set', TIR, '=> Math.Max(0, Sets.ToList().IndexOf(set));', '=> 0;'),
    ('I8 a place\'s seed from its id only', TIR, '            if (i >= 0) return i;\n', ''),
    ('I9 the name in every line', TIR, 'if (!_used.Contains(x.Key) && !(x.Names && _names >= 2 && !free)) p = x;', 'if (!_used.Contains(x.Key)) p = x;'),
    ('I10 a line twice in a tour', TIR, '            _used.Add(p.Key);\n', ''),
    ('I11 a free line counted', TIR, 'if (p.Names && !noName && !free) _names++;', 'if (p.Names && !noName) _names++;'),
    ('I12 the name a third time', TIR, 'p.Text.Replace("{point}", noName ? _nameIt : _name)', 'p.Text.Replace("{point}", _name)'),
    ('I13 a line over the cap picked', TIR, '.Where(x => x != null && x.Text.Trim() != "" && x.MaxWords <= _cap)', '.Where(x => x != null && x.Text.Trim() != "")'),
    ('I14 a lead-in before a heading\'s colon', TIR, 'if (lead && (body == "" || Regex.IsMatch(body, @"^[^.!?…:]{1,60}:\\s")))', 'if (lead && body == "")'),
    ('I15 the block\'s first word keeps its capital', TIR, 'return link + (body != "" ? " " + (lead ? LowerFirst(body, lang) : cap1(body)) : "");', 'return link + (body != "" ? " " + (lead ? body : cap1(body)) : "");'),
    ('I16 a name lower-cased', TIR, 'if ((" " + list + " ").IndexOf(" " + w.ToLowerInvariant() + " ", StringComparison.Ordinal) < 0) return t;', ''),
    ('I17 one language\'s words for all', TIR, 'string list = LowerWords.TryGetValue(lang ?? "", out var l) ? l : "";', 'string list = LowerWords["en"];'),
    ('I18 no full stop', TIR, 'return t == "" || Regex.IsMatch(t, "[.!?…]$") ? t : t + ".";', 'return t;'),
    # The guide's moments (ask.js answerOpen, tour-asks.js, route-ambient.js)
    ('M1 Ask about the view is no answer', OMR, '=> askAnswerOpen || askAboutTheViewOpen;', '=> askAnswerOpen;'),
    ('M2 LAB (item 219): an offer over an answer', OMR, 'f == null || f.AnswerOpen || f.Speaking', 'f == null || f.Speaking'),
    ('M3 an ask over a game', OMR, '!f.OnTapOpen && !Busy(f) && !f.GamePlaying;', '!f.OnTapOpen && !Busy(f);'),
    ('M4 the ambient offer over a sentence', OMR, '!f.TourPlaying && !f.OnTapOpen && !Busy(f);', '!f.TourPlaying && !f.OnTapOpen;'),
    ('M5 no default seconds', OMR, '=> authored >= 1 ? authored : AmbientDefaultS;', '=> authored;'),
    ('M6 the dwell wakes late', OMR, 'Woke = now - w.Since >= seconds ? id : null', 'Woke = now - w.Since > seconds ? id : null'),
    ('M7 another place keeps the clock', OMR, 'if (w == null || w.Id != id) return new Dwell { Id = id, Since = now, Woke = null };', 'if (w == null) return new Dwell { Id = id, Since = now, Woke = null };'),
    ('M8 a place offered twice a visit', OMR, '!(offeredThisVisit?.Contains(id) ?? false)', 'true'),
    ('M9 an ask twice a visit', OMR, '!(mem?.AskedThisVisit.Contains(a.Id) ?? false)', 'true'),
    ('M10 a prompted ask paced', OMR, 'a != null && !a.Prompted &&', 'a != null &&'),
    ('M11 Not now is silence', OMR, 'if (pick == "notnow") return new AskAnswer(false, "", OfferOutcome.NotNow);', ''),
    ('M12 any pick writes the setting', OMR, 'return a != null && a.Answers.Contains(pick) ?', 'return a != null ?'),
    ('M13 an ask folds before its line ends', OMR, '=> OfferPaceRule.FoldS + lineSecs;', '=> OfferPaceRule.FoldS;'),
    # The tips' fixed gates (scheduler.js gdGate, gdTourGate)
    ('G1 a tip over a sentence', GGR, 'if (c.Speaking) return "never over a sentence: the guide is speaking";', ''),
    ('G2 a tip over a panel', GGR, 'if (!string.IsNullOrEmpty(c.Panel)) return', 'if (false) return'),
    ('G3 two at a time', GGR, 'if (!string.IsNullOrEmpty(c.Showing)) return', 'if (false) return'),
    ('G4 the phone\'s move 0.5 s', GGR, 'now - c.MovedAt.Value < MoveS', 'now - c.MovedAt.Value < 0.5'),
    ('G5 a card opening held by the touch', GGR, 'if (c.CardOpening) return null;', ''),
    ('G6 the card\'s first 1.5 s inclusive', GGR, 'now - c.CardAt.Value < CardS', 'now - c.CardAt.Value <= CardS'),
    ('G7 any item between steps', GGR, 'if (duringTour != "between") return', 'if (false) return'),
    ('G8 between steps at any moment', GGR, 'if (!c.BetweenSteps) return', 'if (false) return'),
    ('G9 quiet in a tour outside one', GGR, 'if (c == null || !c.InTour) return null;', 'if (c == null) return null;'),
    ('G10 Guidance Off ignored', GGR, 'if (c == null || !c.On) return "Guidance is Off";', 'if (c == null) return "Guidance is Off";'),
    ('G11 the touch 0.5 s', GGR, 'now - c.TouchAt.Value < TouchS', 'now - c.TouchAt.Value < 0.5'),
    # Ask's intents (ask-plan.js; test13u [ask])
    ('A1 no half an hour', AIR, 'if (Regex.IsMatch(t, " (half an hour|half hour|meia hora) ")) min = 30;', 'if (false) min = 30;'),
    ('A2 no minutes', AIR, 'else if (mm.Success) min = Val(mm.Groups[1].Value);', ''),
    ('A3 hours as minutes', AIR, 'else if (hh.Success) min = Val(hh.Groups[1].Value) * 60;', 'else if (hh.Success) min = Val(hh.Groups[1].Value);'),
    ('A4 no top limit', AIR, '|| min > MaxMin) return null;', ') return null;'),
    ('A5 never more', AIR, 'bool more = Regex.IsMatch(t, " (more|another|extra|left|mais|outros|outras|restam|resta) ");', 'bool more = false;'),
    ('A6 the text not folded', AIR, 'string t = TextFoldRule.Padded(q);', 'string t = " " + (q ?? "").ToLowerInvariant() + " ";'),
    ('A7 no hour and a half', AIR, '" (an|one|uma) (hour|hora) and a half | (an|one|uma) (hour|hora) e meia | hora e meia "', '"zzz"'),
    ('A8 the places not by distance', AIR, '.Where(v => v.Ok).OrderBy(v => v.D)', '.Where(v => v.Ok)'),
    ('A9 offline every place', AIR, 'if (!(minutes > 0)) return ids.Take(Offline).ToList();', 'if (!(minutes > 0)) return ids;'),
    ('A10 the fill past the minutes', AIR, 'for (int i = 0; i < ids.Count && t < minutes.Value * 60; i++)', 'for (int i = 0; i < ids.Count; i++)'),
    ('A11 the accents kept', TFR, 'if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) b.Append(c);', 'b.Append(c);'),
    # Ask's engine (agent.js agProvider, agentSample, agErr, agNote)
    ('E1 AI in a release build', AER, 'if (!d.DevelopmentBuild) return', 'if (false) return'),
    ('E2 AI with no key', AER, 'if (!d.HasKey) return', 'if (false) return'),
    ('E3 AI before the consent', AER, 'if (d.Consent != ConsentAnswer.Yes) return', 'if (d.Consent == ConsentAnswer.No) return'),
    ('E4 AI offline', AER, 'if (!d.Online) return', 'if (false) return'),
    ('E5 a question past the cap', AER, 'if (d.AskedThisSession >= s.cap) return', 'if (d.AskedThisSession > s.cap) return'),
    ('E6 Answers from ignored', AER, 'if (s.answers_from != "ai") return new AskEngineChoice(AskEngine.Offline, "");', ''),
    ('E7 tools on the last step', AER, '=> step < (s?.steps ?? 3);', '=> true;'),
    ('E8 a cancel reported as a timeout', AER, 'if (cancelled) return AskFailure.Cancelled;\n            if (timedOut) return AskFailure.Timeout;', 'if (timedOut) return AskFailure.Timeout;\n            if (cancelled) return AskFailure.Cancelled;'),
    ('E9 429 a plain HTTP error', AER, 'if (httpStatus == 429) return AskFailure.RateLimited;', ''),
    ('E10 a refusal shown as an answer', AER, 'if (stopReason == "refusal") return AskFailure.Refusal;', ''),
    ('E11 a cancel gets a note', AER, '=> f == AskFailure.Cancelled || f == AskFailure.None ? "" :', '=> f == AskFailure.None ? "" :'),
    ('E12 a cancel falls back', AER, '=> f != AskFailure.None && f != AskFailure.Cancelled;', '=> f != AskFailure.None;'),
    ('E13 the status lost', AER, 'case AskFailure.Http: return "http_" + httpStatus;', 'case AskFailure.Http: return "http";'),
    # The request (agent.js agContext, agPrompt, antSample's body)
    ('Q1 the longest answer as the token cap', AQR, 'MaxTokens = Math.Max(s.max_out, MinRequestTokens),', 'MaxTokens = s.max_out,'),
    ('Q2 effort medium', AQR, 'public const string Effort = "low";', 'public const string Effort = "medium";'),
    ('Q3 tools on the last step', AQR, 'ToolChoiceNone = !AskEngineRule.ToolsAllowed(s, step),', 'ToolChoiceNone = false,'),
    ('Q4 a photo from the card', AQR, 'bool photo = s.photo && context.OnWall;', 'bool photo = s.photo;'),
    ('Q5 the context sent when off', AQR, '            if (sendContext)\n', '            if (true)\n'),
    ('Q6 show_how when off', AQR, '            if (showHow)\n', '            if (true)\n'),
    ('Q7 general knowledge always', AQR, 'b.Append(generalKnowledge\n', 'b.Append(true\n'),
    ('Q8 quotes not escaped', AQR, 'case \'"\': b.Append("\\\\\\""); break;', 'case \'"\': b.Append(c); break;'),
    ('Q9 places in view from the card', AQR, '            if (c.OnWall)\n', '            if (true)\n'),
    ('Q10 the question not last', AQR, 'b.Append("VISITOR: ").Append(question ?? "");', 'b.Insert(0, "VISITOR: " + question + "\\n");'),
    ('Q11 the audience unnamed', AQR, 'AudienceWords.TryGetValue(audience ?? "", out var a) ? a : "a"', '"a"'),
    ('Q12 the game\'s rule not sent', AQR, 'if (!string.IsNullOrEmpty(gameRule)) b.Append(gameRule).Append(\'\\n\');', ''),
    # The answer (agent.js agClean, ask.js searchAnswer)
    ('N1 any cited id kept', AAR, 'if (targets != null && targets.Contains(id) && !r.Cites.Contains(id)) r.Cites.Add(id);', 'if (!r.Cites.Contains(id)) r.Cites.Add(id);'),
    ('N2 a citation\'s name lost', AAR, 'return name != null ? (char.IsWhiteSpace(m.Value[0]) ? " " : "") + name.Trim() : "";', 'return "";'),
    ('N3 a space before the full stop', AAR, 's = Regex.Replace(s, @"\\s+([.,;!?])", "$1").Trim();', 's = s.Trim();'),
    ('N4 a point out of view cited', AAR, '&& !r.Cites.Contains(id) && (inView == null || inView.Contains(p.Id))) r.Cites.Add(id);', '&& !r.Cites.Contains(id)) r.Cites.Add(id);'),
    ('N5 the source never the library', AAR, 'r.Source = r.Cites.Count > 0 ? "library" : generalKnowledge ? "general" : "";', 'r.Source = generalKnowledge ? "general" : "";'),
    ('N6 a streamed citation\'s name lost', AAR, 'm.Groups[1].Success && m.Groups[1].Value != "" ? " " + m.Groups[1].Value : ""', '""'),
    ('N7 no synonyms', AAR, 'if (synonyms.TryGetValue(w, out var more)) words.AddRange(more);', '{ }'),
    ('N8 the whole passage said', AAR, 'return (best, Regex.Split(best.Text ?? "", @"(?<=\\.)\\s")[0]);', 'return (best, best.Text);'),
    # The tools (tools.js agTools, agListPlaces)
    ('O1 a tool Off offered', ATR, 'if (PolicyOf(s, name) == "off") return false;', ''),
    ('O2 the wall\'s tools on the card', ATR, 'if (WallOnly.Contains(name) && !onWall) return false;', ''),
    ('O3 Actions Off drops the link cards', ATR, 'if (!ReadOnly.Contains(name) && name != "show_links" && !s.actions) return false;', 'if (!ReadOnly.Contains(name) && !s.actions) return false;'),
    ('O4 link cards Off ignored', ATR, 'if (name == "show_links" && !s.links) return false;', ''),
    ('O5 show_how with nothing to teach', ATR, 'if (name == "show_how" && !hasHowItems) return false;', ''),
    ('O6 a read-only tool offered as a button', ATR, 'if (ReadOnly.Contains(name) || pol == "auto") return', 'if (pol == "auto") return'),
    ('O7 Confirm is Suggest', ATR, 'return new ToolCallDecision(ToolCallOutcome.Offer, pol == "confirm", OfferedReply);', 'return new ToolCallDecision(ToolCallOutcome.Offer, false, OfferedReply);'),
    ('O8 unknown ids accepted', ATR, 'if (bad.Count > 0) return "unknown id " + string.Join(", ", bad);', ''),
    ('O9 no ids accepted', ATR, 'return (ids?.Count ?? 0) == 0 ? "no ids" : "";', 'return "";'),
    ('O10 a place twice in the list', ATR, 'if ((hasStory?.Invoke(id) ?? true) && !o.Contains(id)) o.Add(id);', 'if (hasStory?.Invoke(id) ?? true) o.Add(id);'),
    ('O11 more than 5 places', ATR, 'if (o.Count >= AskIntentRule.ListMax) break;', ''),
    ('O12 list_add runs by itself', ATR, '{ "list_add", "suggest" }', '{ "list_add", "auto" }'),
    ('O13 the author\'s policy ignored', ATR, 'return c != null && c.value != "" ? c.value : Defaults', 'return Defaults'),
    # Asking during a game (game-ask.js)
    ('X1 asking for the answer not counted', GAR, 'r.About = r.AsksForIt || (', 'r.About = ('),
    ('X2 Normal as Loose', GAR, ': sh >= 2 || r.FromChoices >= 1);', ': sh >= 1);'),
    ('X3 Strict without the ratio', GAR, 'level == "strict" ? ra >= Ratio && (sh >= 2 || r.FromChoices >= 1)', 'level == "strict" ? (sh >= 2 || r.FromChoices >= 1)'),
    ('X4 Loose as Normal', GAR, 'level == "loose" ? sh >= 1 :', 'level == "loose" ? sh >= 2 :'),
    ('X5 a choice\'s word not counted', GAR, 'if (go.Contains(s)) r.FromChoices++;', ''),
    ('X6 one-digit numbers kept', GAR, '(Regex.IsMatch(w, "^[0-9]+$") ? w.Length >= 2 : w.Length >= 3)', '(Regex.IsMatch(w, "^[0-9]+$") ? w.Length >= 1 : w.Length >= 3)'),
    ('X7 no stems', GAR, '=> Regex.IsMatch(w, "^[0-9]+$") ? w : w.Substring(0, Math.Min(5, w.Length));', '=> w;'),
    ('X8 the stop words kept', GAR, '&& !Stop.Contains(w)).ToList();', ').ToList();'),
    ('X9 the faded choice faded again', GAR, 'if (i != g.Right && g.Out != i) return i;', 'if (i != g.Right) return i;'),
    ('X10 one out of two choices', GAR, '&& g.Choices.Count >= 3 && WrongOf(g) >= 0;', '&& WrongOf(g) >= 0;'),
    ('X11 where to look with nowhere', GAR, 'if (s.hint_where && (!string.IsNullOrEmpty(g.Hint) || whereFound)) o.Add(1);', 'if (s.hint_where) o.Add(1);'),
    ('X12 past the last the first again', GAR, 'steps[Math.Min(Math.Max(0, taken), steps.Count - 1)]', 'steps[Math.Max(0, taken) % steps.Count]'),
    ('X13 the band\'s edge the answer', GAR, 'if (m > from && m < to && m != g.Year) { r = m; break; }', 'if (m > from && m < to) { r = m; break; }'),
    ('X14 always after', GAR, 'return g.Year < r ? new YearBand(from, r.Value, "before", r.Value) : new YearBand(r.Value, to, "after", r.Value);', 'return new YearBand(r.Value, to, "after", r.Value);'),
    ('X15 the band never narrows', GAR, 'double from = g.BandFrom ?? g.From, to = g.BandTo ?? g.To', 'double from = g.From, to = g.To'),
    ('X16 an answered game guarded', GAR, '=> g != null && !g.Answered && (g.Kind == "quiz"', '=> g != null && (g.Kind == "quiz"'),
    ('X17 the answer not named to the model', GAR, '(ans != "" ? "THE ANSWER, never', '(false ? "THE ANSWER, never'),
    ('X18 a shared word is the answer', GAR, 'else if (!wrong.Contains(s)) words.Add(s);', 'else words.Add(s);'),
    ('X19 the answer\'s number said', GAR, 'return keys.Value.Words.Any(tk.Contains) || keys.Value.Nums.Any(tk.Contains);', 'return keys.Value.Words.Any(tk.Contains);'),
    ('X20 the guard drops everything', GAR, 'return string.Join(" ", Sentences(answer).Where(s => !Spoils(s, k)));', 'return "";'),
]


def free_gb():
    """Free physical memory in GB (Windows GlobalMemoryStatusEx); None elsewhere."""
    try:
        import ctypes

        class MS(ctypes.Structure):
            _fields_ = [('len', ctypes.c_ulong), ('load', ctypes.c_ulong), ('total', ctypes.c_ulonglong), ('avail', ctypes.c_ulonglong),
                        ('tpage', ctypes.c_ulonglong), ('apage', ctypes.c_ulonglong), ('tvirt', ctypes.c_ulonglong), ('avirt', ctypes.c_ulonglong), ('ext', ctypes.c_ulonglong)]
        m = MS()
        m.len = ctypes.sizeof(MS)
        ctypes.windll.kernel32.GlobalMemoryStatusEx(ctypes.byref(m))
        return m.avail / 2 ** 30
    except Exception:
        return None


def run(kit, out):
    # one compile at a time, and only with 2 GB free (the PC also runs Unity): wait otherwise
    import time
    while (free_gb() or 99) < 2.0:
        print('waiting: under 2 GB free', flush=True)
        time.sleep(30)
    p = subprocess.run([shutil.which('bash'), os.path.join(kit, '_compile_check', 'build_and_run.sh'), out], capture_output=True, text=True, encoding='utf-8', errors='replace')
    return p.returncode, (p.stdout + p.stderr).splitlines()


DEPKITS = ['_6.8_M2_Services_Kit', '_6.6_M1_WallTime_Kit', '_6.9_M3_Wall_Kit', '_6.13_Design_System_Kit']


def where(guides, kit, rel):
    """A mutation's file: in this kit, or ('M2:') in the M2 Services kit beside it."""
    return os.path.join(guides, DEPKITS[0], rel[3:]) if rel.startswith('M2:') else os.path.join(kit, rel)


only = [a for a in sys.argv[3:] if a != '--check']
if '--check' in sys.argv:
    bad = 0
    for label, rel, old, new in M:
        n = open(where(os.path.dirname(os.path.abspath(KIT)), KIT, rel), encoding='utf-8').read().count(old)
        if n != 1:
            bad += 1
            print('NOT ONCE', n, label)
    print(len(M), 'mutations,', bad, 'not applying once')
    sys.exit(1 if bad else 0)

work = os.path.join(SCRATCH, 'mutkit', os.path.basename(os.path.normpath(KIT)))
out = os.path.join(SCRATCH, 'mutout')
if os.path.exists(os.path.dirname(work)):
    shutil.rmtree(os.path.dirname(work))
shutil.copytree(KIT, work)
for k in DEPKITS:
    shutil.copytree(os.path.join(os.path.dirname(os.path.abspath(KIT)), k), os.path.join(os.path.dirname(work), k))
deps = os.path.join(out, 'GuideKitDeps.dll')
if os.path.exists(deps):
    os.remove(deps)
rc, lines = run(work, out)
alltests = sorted(l[5:] for l in lines if l.startswith('PASS '))
print('baseline rc', rc, 'tests', len(alltests), flush=True)
red, report = {}, []
for label, rel, old, new in M:
    if only and label.split()[0] not in only:
        continue
    path = where(os.path.dirname(work), work, rel)
    src = open(path, encoding='utf-8').read()
    if src.count(old) != 1:
        report.append({'m': label, 'error': 'not applied (%d matches)' % src.count(old)})
        print('NOT APPLIED', label, src.count(old), flush=True)
        continue
    open(path, 'w', encoding='utf-8', newline='').write(src.replace(old, new))
    if rel.startswith('M2:') and os.path.exists(deps):
        os.remove(deps)
    rc, lines = run(work, out)
    open(path, 'w', encoding='utf-8', newline='').write(src)
    if rel.startswith('M2:') and os.path.exists(deps):
        os.remove(deps)
    fails = sorted(l[5:] for l in lines if l.startswith('FAIL '))
    compile_err = [l for l in lines if 'error CS' in l]
    for f in fails:
        red.setdefault(f, []).append(label.split()[0])
    report.append({'m': label, 'red': fails, 'compile': compile_err[:3]})
    print(label, '->', len(fails), 'red', ('COMPILE ERROR ' + compile_err[0]) if compile_err else '', flush=True)
never = [t for t in alltests if t not in red]
silent = [r['m'] for r in report if not r.get('red')]
print('tests never red:', never)
print('mutations with no red test:', silent)
json.dump({'tests': alltests, 'report': report, 'never': never, 'silent': silent}, open(os.path.join(SCRATCH, 'mutation_report.json'), 'w'), indent=1)
