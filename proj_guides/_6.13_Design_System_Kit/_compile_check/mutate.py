"""Mutation check for the M2.0 Design System kit: copy the kit to a scratch folder, apply one mutation at a time, build and run with
Unity's csc (the kit's own build_and_run.sh, which compiles the M2 Services kit once into the scratch folder), record which tests turn
red. Never touches the kit itself.
Usage: python mutate.py <kit dir> <scratch dir> [ids...]      (python mutate.py <kit dir> <scratch dir> --check: only checks that
every mutation applies once)"""
import json, os, shutil, subprocess, sys

KIT, SCRATCH = sys.argv[1], sys.argv[2]
R = 'Runtime/Rules/'
REG, ILR = R + 'Actions/ActionRegistry.cs', R + 'Actions/ItemListRule.cs'
CEL, TTR, GSS = R + 'Theme/ThemeCellRule.cs', R + 'Theme/ThemeTableRule.cs', R + 'Theme/GeneratedSheetSpec.cs'
EXP = R + 'Motion/EnterExitPresetRule.cs'
ACT = 'Runtime/Records/ActionRecords.cs'
GRD = 'Tests/EditMode/Guards/LiteralGuardSpec.cs'
M = [
    # the registry (screen/router.js actionDef, doAction)
    ('A1 a taken key replaces the first', REG, 'if (byKey.ContainsKey(def.Key))\n                throw', 'if (false)\n                throw'),
    ('A2 an unoffered action runs', REG, 'if (d == null || d.Run == null || (d.Offers != null && !d.Offers(ctx))) return false;', 'if (d == null || d.Run == null) return false;'),
    ('A3 offers ignored', REG, 'return d != null && (d.Offers == null || d.Offers(ctx ?? new ActionContext()));', 'return d != null;'),
    ('A4 the guard misses a missing icon', REG, 'if (d.Icon == "") result.Add(who + ": no icon");', ''),
    ('A5 scopes ignored', ACT, 'if (Scopes.Count == 0) return true;', 'return true;'),
    ('A6 the label ignored', REG, 'if (def?.Label == null) return "";', 'return "";'),
    ('A7 an unknown key without its reason', REG, 'reason = d != null ? "" : "\\"" + (key ?? "") + "\\" is not an action of the app (no feature registers it)";', 'reason = "";'),
    # the item list (world/on-tap.js tapItems, editor/world-rows.js wrTapList)
    ('I1 an unknown item skipped silently', ILR, 'problems.Add(new ItemProblem(ItemProblemKind.Unknown, i, spec.Name + ", " + spec.ItemWord + " " + (i + 1) + ": " + reason + ": left out"));', ''),
    ('I2 an unoffered item shown', ILR, 'if (def.Offers != null && !def.Offers(ctx)) continue;', ''),
    ('I3 an Off item shown', ILR, 'if (it == null || !it.on) continue;\n                var def = Known(', 'if (it == null) continue;\n                var def = Known('),
    ('I4 the item\'s words over the label', ILR, 'string word = label != "" ? label : it.word != "" ? it.word : def.Word;', 'string word = it.word != "" ? it.word : label != "" ? label : def.Word;'),
    ('I5 the action\'s icon over the item\'s', ILR, 'it.icon != "" ? it.icon : def.Icon', 'def.Icon'),
    ('I6 no pin', ILR, 'var ordered = offered.Where(x => x.pinned).Concat(offered.Where(x => !x.pinned)).Select(x => x.item).ToList();', 'var ordered = offered.Select(x => x.item).ToList();'),
    ('I7 the cap truncates silently', ILR, 'if (result.Hidden.Count > 0)\n                result.Problems.Add(', 'if (false)\n                result.Problems.Add('),
    ('I8 no cap', ILR, 'int max = spec.Max > 0 ? spec.Max : int.MaxValue;', 'int max = int.MaxValue;'),
    ('I9 an action for another list kept', ILR, 'if (!def.Fits(spec.Scope))', 'if (false)'),
    ('I10 the Editor counts Off items', ILR, 'if (it == null || !it.on) continue;\n                on++;', 'if (it == null) continue;\n                on++;'),
    ('I11 add repeats the first', ILR, 'choices.FirstOrDefault(c => !used.Contains(c.Key)) ?? choices.FirstOrDefault()', 'choices.FirstOrDefault()'),
    ('I12 hidden dropped', ILR, 'result.Hidden.AddRange(ordered.Skip(max));', ''),
    # the design cell (wallThemeAt, pv, scopeOwn)
    ('C1 the app\'s cells over the wall\'s', CEL, 'var cells = wallCells ?? appCells;', 'var cells = appCells ?? wallCells;'),
    ('C2 a cell naming no option kept', CEL, 'if (raw != "" && knob.IsOption(raw))', 'if (raw != "")'),
    ('C3 LAB: an empty design cell shows nothing', CEL, 'return new CellValue(own, own != "" ? CellSource.StyleOwn : CellSource.None, raw);', 'return new CellValue(raw, CellSource.None, raw);'),
    ('C4 the wall\'s empty cell falls to the app\'s', CEL, 'string raw = ProfileValues.Cell(cells, field, at);', 'string raw = ProfileValues.Cell(cells, field, at);\n            if (raw == "" && wallCells != null) raw = ProfileValues.Cell(appCells, field, at);'),
    ('C5 every style the first style\'s own', CEL, 's.Own.TryGetValue(k, out var v) ? v : ""', 'styles[0].Own.TryGetValue(k, out var v) ? v : ""'),
    ('C6 the Editor never warns', CEL, 'if (!c.Empty && !knob.IsOption(c.Value))', 'if (false)'),
    # the resolve (themeResolve; test10g)
    ('R1 LAB test10g: the card metrics not laid', TTR, 'Lay(table.Card);', ''),
    ('R2 an option\'s mode values ignored', TTR, 'Lay(o.ModeOrNull(mode));', ''),
    ('R3 no text step', TTR, 'if (step != 1)', 'if (false)'),
    ('R4 the 13 pt floor ignored', TTR, 'Number(TextStepRule.Size(Leading(value), step))', 'Number(Math.Floor(Leading(value) * step * 10 + 0.5) / 10)'),
    ('R5 roles unresolved', TTR, 'while (RefOf(v) != null && r.Has(v) && hops++ < 4) v = r[v];', ''),
    ('R6 a later lay moves the name', TTR, 'if (!values.ContainsKey(name)) names.Add(name);', 'names.Remove(name);\n            names.Add(name);'),
    # the sheet (applyTokens, themeTextRules, themeClasses)
    ('G1 the shared values not in each mode', GSS, 'Add(Tokens(root + ".ts-mode-" + m.Key, table.Shared));', ''),
    ('G2 the knobs in reverse', GSS, 'foreach (var k in ThemeTable.KnobOrder.Concat(ThemeTable.StateOrder))\n                foreach (var o in table.Options(k))', 'foreach (var k in ThemeTable.KnobOrder.Concat(ThemeTable.StateOrder).Reverse())\n                foreach (var o in table.Options(k))'),
    ('G3 no cut rule', GSS, 'if (cut != null) Add(Tokens(root + ".ts-motion-reduced." + ReduceCutClass, cut));', ''),
    ('G4 the style\'s text sizes missing', GSS, 'Add(Sizes(root + ".ts-style-" + o.Option + ".ts-text-" + step.Key, o.Shared, step.Value));', '{ }'),
    ('G5 a Lab-only token written', GSS, 'public static bool InUss(TokenDef t) => !t.LabOnly && ', 'public static bool InUss(TokenDef t) => '),
    ('G6 easings as curves in USS', GSS, 'if (kind == TokenKind.Colours) return ColourText(value);\n            return value ?? "";\n        }\n\n        // A value as the Lab', 'if (kind == TokenKind.Colours) return ColourText(value);\n            return Css(value, kind);\n        }\n\n        // A value as the Lab'),
    ('G7 the motion pick, not the level', GSS, 'string v = k == "motion" ? LevelName(motion) : ', 'string v = '),
    ('G8 an opaque colour as rgba', GSS, 'c[3] >= 1 ?', 'c[3] > 1 ?'),
    ('G13 the light states not laid', GSS, 'ThemeTable.KnobOrder.Concat(ThemeTable.StateOrder))\n                foreach', 'ThemeTable.KnobOrder)\n                foreach'),
    ('G14 a style\'s own bright option on the shared class', GSS, '(o.Style != "" ? ".ts-style-" + o.Style : "")', '""'),
    ('G15 no sun class on the root', GSS, 'foreach (var s in ThemeTable.StateOrder) c.Add("ts-" + s + "-" + (sun == "bright" ? "bright" : "normal"));', ''),
    ('G16 Bright never reaches the root', GSS, '(sun == "bright" ? "bright" : "normal")', '"normal"'),
    ('G9 a face the library lacks written', GSS, 'if (type.DisplayFont != "" && known(type.DisplayFont))', 'if (type.DisplayFont != "")'),
    ('G10 an empty rule written', GSS, 'if (r.Declarations.Count > 0) rules.Add(r);', 'rules.Add(r);'),
    ('G11 no cut class on the root', GSS, 'if (reduceCut) c.Add(ReduceCutClass);', ''),
    # the presets (decision 4; MotionRule)
    ('E1 the motion kind ignored', EXP, 'var how = MotionRule.Of(preset.MotionKind, motion, reduced);', 'var how = MotionForm.Play;'),
    ('E2 a still floor ignored', EXP, 'if (floor == EffectForm.Still) how = MotionForm.Still;', 'if (false) how = MotionForm.Still;'),
    ('E3 Reduced travels', EXP, 'p.Ease = "linear";', 'p.Ease = "linear";\n                    p.FromTranslateY = 12;'),
    ('E4 Reduced keeps the stagger', EXP, 'p.Ease = "linear";', 'p.Ease = "linear";\n                    p.DelayS = index * 0.12;'),
    ('E5 Reduced at the preset\'s duration', EXP, 'p.DurationS = Seconds(token(FadeDuration));', 'p.DurationS = Seconds(token(preset.DurationToken));'),
    ('E6 a cut lasts', EXP, 'p.DurationS = 0;\n                    p.Ease = "";', 'p.DurationS = 0.2;\n                    p.Ease = "";'),
    ('E7 the stagger not per item', EXP, ' * Math.Min(StaggerCap, Math.Max(0, index))', ' * Math.Max(0, index)'),
    ('E8 a hold plays', EXP, 'case MotionForm.Fade:\n                case MotionForm.Hold: return PresetForm.Fade;', 'case MotionForm.Fade: return PresetForm.Fade;\n                case MotionForm.Hold: return PresetForm.Play;'),
    ('E9 still not shown', EXP, 'if (p.Form == PresetForm.Still) p.FromOpacity = p.ToOpacity;', ''),
    ('E10 ms read as s', EXP, 'return (value ?? "").Trim().EndsWith("ms") ? n / 1000 : n;', 'return n;'),
    ('E11 a reduced floor ignored', EXP, 'else if (floor == EffectForm.Reduced && how == MotionForm.Play)', 'else if (false)'),
    ('E12 the scale not applied', EXP, 'case PresetMove.Scale: p.FromScale = preset.FromScale; p.AtAnchor = preset.AtAnchor; break;', 'case PresetMove.Scale: break;'),
    # the guard (UiKitGuardTests)
    ('L1 the hairline rejected', GRD, '(?!(?:0|1)px\\b)', '(?!0px\\b)'),
    ('L2 comments counted', GRD, 'string clean = StripComments(text ?? "", kind == GuardFileKind.CSharpView);', 'string clean = text ?? "";'),
    ('L3 a selector\'s id a colour', GRD, '(?<=:[^;{}]*)#', '#'),
    ('L4 a literal style value passes', GRD, '\\.style\\.\\w+\\s*=(?!=)', '\\.style\\.\\w+\\s*=(?!=)(?!)'),
    ('L5 the generated sheet scanned', GRD, 'if (p.Contains("/Generated/") || ', 'if ('),
    ('L6 the ratchet lets one more', GRD, 'hits > allowance ? RatchetVerdict.Fail', 'hits > allowance + 1 ? RatchetVerdict.Fail'),
    ('L7 named colours pass', GRD, '(?<![-\\w])(?:color|', '(?<![-\\w])(?:colourx|'),
    ('L8 a // in a string strips the line', GRD, 'if (csharp && c == \'"\') str = true;', ''),
    ('L9 a negative px passes', GRD, '-?(?:\\d+\\.?\\d*|\\.\\d+)px', '(?:\\d+\\.?\\d*|\\.\\d+)px'),
    # more, so every test is seen red once
    ('A8 an unknown key finds an action', REG, 'byKey.TryGetValue(key, out var d) ? d : null;', 'byKey.TryGetValue(key, out var d) ? d : defs.FirstOrDefault();'),
    ('C7 a new field empty', CEL, 'o => knob.OwnByStyle.TryGetValue(o.Style, out var v) ? v : ""', 'o => ""'),
    ('R8 an unknown option lays the last', TTR, 'var o = table.Option(k, option);\n                if (o == null) continue;', 'var o = table.Option(k, option) ?? table.Options(k).LastOrDefault();\n                if (o == null) continue;'),
    ('R9 the styles reversed', 'Runtime/Records/ThemeTable.cs', 'public IReadOnlyList<string> Styles => Options("style").Select(o => o.Option).ToList();', 'public IReadOnlyList<string> Styles => Options("style").Select(o => o.Option).Reverse().ToList();'),
    ('R10 every colour opaque', TTR, 'double a = m.Groups[2].Success ? double.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) : 1;', 'double a = 1;'),
    ('G12 the root two selectors', GSS, 'public static string Root(ThemeTable table) => ".ts-app.ts-theme-" + table.Key;', 'public static string Root(ThemeTable table) => ".ts-app .ts-theme-" + table.Key;'),
    ('E13 Rise from space-4', EXP, 'new EnterExitPreset("rise", "Rise", false, PresetMove.Rise, "--ts-space-3"', 'new EnterExitPreset("rise", "Rise", false, PresetMove.Rise, "--ts-space-4"'),
    ('E15 Grow from 0.7', EXP, 'PresetMove.Scale, "", 0.6,', 'PresetMove.Scale, "", 0.7,'),
    ('E16 Slide rises', EXP, 'case PresetMove.Slide: p.FromTranslateY = -distance; break;', 'case PresetMove.Slide: p.FromTranslateY = distance; break;'),
    ('E17 Side never from the right', EXP, 'double sign = index % 2 == 1 ? 1 : -1;', 'double sign = -1;'),
    ('E18 Reveal not a travel', EXP, 'case PresetMove.Reveal: p.Reveal = true; break;', 'case PresetMove.Reveal: break;'),
    ('E19 the exit ease out-cubic', EXP, '"--ts-duration-exit", "--ts-ease-exit"', '"--ts-duration-exit", "--ts-ease"'),
    ('E20 Pop at the base duration', EXP, '"--ts-duration-pop", "--ts-ease-emphasis", "--ts-stagger"', '"--ts-duration", "--ts-ease-emphasis", "--ts-stagger"'),
    ('E14 the start class unnamed', 'Runtime/Records/EnterExitPreset.cs', '(Exit ? "ts-exit-" : "ts-enter-") + Key', '(Exit ? "ts-exit-" : "ts-in-") + Key'),
    ('L10 new Color passes', GRD, '@"\\bnew\\s+Color(?:32)?\\s*\\("', '@"\\bnew\\s+Color(?:32)?\\s*\\((?!)"'),
    ('L11 a Color constant passes', GRD, '|clear)\\b(?!\\s*\\()"', '|clear)\\b(?!\\s*\\()(?!)"'),
    ('L12 ColorUtility passes', GRD, '@"\\bColorUtility\\.TryParseHtmlString\\b"', '@"\\bColorUtility\\.TryParseHtmlStringX\\b"'),
    ('L13 every style assignment rejected', GRD, '=(?!=)\\s*(?:-?\\d|', '=\\s*(?:|-?\\d|'),
    ('L14 token reads and classes rejected', GRD, '@"\\bColorUtility\\.TryParseHtmlString\\b"', '@"\\b(?:ColorUtility\\.TryParseHtmlString|TryColour|AddToClassList)\\b"'),
    ('L15 lines counted from 0', GRD, 'hits.Add(new LiteralHit(i + 1,', 'hits.Add(new LiteralHit(i,'),
    ('L16 every file is UI', GRD, 'bool ui = p.Contains("/Runtime/Ui/") || p.Contains("/Screen/");', 'bool ui = true;'),
    ('L17 the Editor scanned', GRD, ' || p.Contains("/Editor/")', ''),
    ('L18 DevTools scanned', GRD, ' || p.Contains("/DevTools/")', ''),
    ('L19 the tests scanned', GRD, ' || p.Contains("/Tests/")', ''),
    ('L20 USS never scanned', GRD, 'if (p.EndsWith(".uss")) return true;', ''),
    ('L21 a view read as USS', GRD, 'kind = GuardFileKind.CSharpView;\n                return true;', 'return true;'),
    ('L22 hex passes', GRD, '[0-9a-fA-F]{3,4})\\b"', '[0-9a-fA-F]{3,4})\\b(?!)"'),
    ('L23 rgba and hsl pass', GRD, '@"\\b(?:rgba?|hsla?)\\s*\\("', '@"\\b(?:rgb)\\s*\\("'),
    ('L24 transparent passes', GRD, '|silver|transparent";', '|silver";'),
    ('L25 px passes', GRD, '(?:\\d+\\.?\\d*|\\.\\d+)px\\b"', '(?:\\d+\\.?\\d*|\\.\\d+)px\\b(?!)"'),
    ('L26 a decimal px passes', GRD, '-?(?:\\d+\\.?\\d*|\\.\\d+)px', '-?(?:\\d+)px'),
    ('L27 a percent rejected', GRD, '(?:\\d+\\.?\\d*|\\.\\d+)px\\b"', '(?:\\d+\\.?\\d*|\\.\\d+)(?:px\\b|%)"'),
    ('L28 a var() colour rejected', GRD, '(?:" + NamedColours + @")\\b"', '(?:" + NamedColours + @"|var)\\b"'),
]


def run(kit, out):
    p = subprocess.run([shutil.which('bash'), os.path.join(kit, '_compile_check', 'build_and_run.sh'), out], capture_output=True, text=True)
    return p.returncode, (p.stdout + p.stderr).splitlines()


only = [a for a in sys.argv[3:] if a != '--check']
if '--check' in sys.argv:
    bad = 0
    for label, rel, old, new in M:
        n = open(os.path.join(KIT, rel), encoding='utf-8').read().count(old)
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
rc, lines = run(work, out)
alltests = sorted(l[5:] for l in lines if l.startswith('PASS '))
print('baseline rc', rc, 'tests', len(alltests), flush=True)
red, report = {}, []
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
silent = [r['m'] for r in report if not r.get('red')]
print('tests never red:', never)
print('mutations with no red test:', silent)
json.dump({'tests': alltests, 'report': report, 'never': never, 'silent': silent}, open(os.path.join(SCRATCH, 'mutation_report.json'), 'w'), indent=1)
