"""Mutation check for the M3 Wall kit: copy the kit to a scratch folder, apply one mutation at a time, build and run with Unity's
csc (the kit's own build_and_run.sh, which compiles the M2, WallTime and Design System kits once into the scratch folder), record which tests turn
red. Never touches the kit itself.
Usage: python mutate.py <kit dir> <scratch dir> [ids...]      (python mutate.py <kit dir> <scratch dir> --check: only checks that
every mutation applies once)"""
import json, os, shutil, subprocess, sys

KIT, SCRATCH = sys.argv[1], sys.argv[2]
R = 'Runtime/Rules/'
GEO, UNI, FAC = R + 'Geometry/WallShapeRule.cs', R + 'Units/WallUnits.cs', R + 'Faces/WallFaceRule.cs'
SEC, ZON, COP = R + 'Sections/WallSectionRule.cs', R + 'Sections/WallZoneRule.cs', R + 'Copy/WallCopyRule.cs'
ARS, LAW, TAP = R + 'Session/ArSessionRule.cs', R + 'Session/LookAwayRule.cs', R + 'OnTap/OnTapRule.cs'
SPOT = R + 'OnTap/OnTapSpotRule.cs'
COMP, ROUTE, ARC = R + 'OnTap/OnTapComposeRule.cs', R + 'OnTap/OnTapRouteRule.cs', R + 'OnTap/OnTapArcRule.cs'
FACE, IDLE, GUARD = R + 'OnTap/OnTapFacingRule.cs', R + 'OnTap/OnTapIdleRule.cs', R + 'WallLife/EffectGuardRule.cs'
TIER = R + 'WallLife/DeviceTierRule.cs'
WLL, WLT, WLD = R + 'WallLife/WallLifeLookRule.cs', R + 'WallLife/WallLifeTriggerRule.cs', R + 'WallLife/WallLifeDirector.cs'
FREC = 'Runtime/Records/WallFaceRecords.cs'
M = [
    # Geometry (src/world/geometry.js)
    ('G1 a path\'s ends follow the default', GEO, 'if (shape.type == "path" && (i == 0 || i == n - 1)) return "sharp";', 'if (false) return "sharp";'),
    ('G2 a rect is two corners', GEO, 'return new List<WallPoint> { new WallPoint(x0, y0), new WallPoint(x1, y0), new WallPoint(x1, y1), new WallPoint(x0, y1) };', 'return new List<WallPoint> { new WallPoint(x0, y0), new WallPoint(x1, y1) };'),
    ('G3 a smooth tangent a third', GEO, '(nx.x - pr.x) / 6.0, (nx.y - pr.y) / 6.0', '(nx.x - pr.x) / 3.0, (nx.y - pr.y) / 3.0'),
    ('G4 a radius in units, not cm', GEO, 'Math.Min(Math.Min(p.radius * unitsPerCm, d1 / 2), d2 / 2)', 'Math.Min(Math.Min(p.radius, d1 / 2), d2 / 2)'),
    ('G5 a radius past half the edge', GEO, 'Math.Min(Math.Min(p.radius * unitsPerCm, d1 / 2), d2 / 2)', 'p.radius * unitsPerCm'),
    ('G6 the winding ignored', GEO, 'double s = closed ? (Area(p) > 0 ? -1 : 1) : 1;', 'double s = 1;'),
    ('G7 the mitre not lengthened', GEO, '1 / Math.Max(0.35, m.X * n1.Value.X + m.Y * n1.Value.Y)', '1'),
    ('G8 a slice ends at a sample', GEO, 'double u = (goal - acc) / (l == 0 ? 1 : l);', 'double u = 1;'),
    ('G9 a window starts at its end', GEO, 'if (outp.Count == 0) outp.Add(new WallPoint(a.X + (b.X - a.X) * u0, a.Y + (b.Y - a.Y) * u0));', 'if (outp.Count == 0) outp.Add(new WallPoint(a.X + (b.X - a.X) * u1, a.Y + (b.Y - a.Y) * u1));'),
    ('G10 past the end no tangent', GEO, 'return new WallPointAt(b2.X, b2.Y, (b2.X - a2.X) / l2, (b2.Y - a2.Y) / l2);', 'return new WallPointAt(b2.X, b2.Y, 0, 0);'),
    ('G11 the collinear kept', GEO, 'if (cr > tol) outp.Add(b);', 'outp.Add(b);'),
    ('G12 LAB test11w: corner smoothing in units', GEO, 'double rMax = s * 6 * unitsPerCm;', 'double rMax = s * 6;'),
    ('G13 inside not even-odd', GEO, '+ a.X) c = !c;', '+ a.X) c = true;'),
    ('G14 a box\'s top is its foot', GEO, 'new WallBox(p.Min(q => q.X), p.Min(q => q.Y), p.Max(q => q.X), p.Max(q => q.Y))', 'new WallBox(p.Min(q => q.X), p.Max(q => q.Y), p.Max(q => q.X), p.Max(q => q.Y))'),
    # Units
    ('U1 cm divided', UNI, 'public double ToCm(double units) => units * CmPerUnit;', 'public double ToCm(double units) => units / CmPerUnit;'),
    ('U2 a measured length before it is verified', UNI, 'Verified && _measuredM > 0 ? _measuredM : PhotoLengthM', '_measuredM > 0 ? _measuredM : PhotoLengthM'),
    ('U3 LAB: a distance shown unverified', UNI, 'Verified ? Math.Abs(Metres(x0, x1)) : (double?)null', 'Math.Abs(Metres(x0, x1))'),
    ('U4 units a metre of the photo', UNI, 'Width / Math.Max(0.01, LengthM)', 'Width / Math.Max(0.01, PhotoLengthM)'),
    ('U5 no scale is zero', UNI, 'plane.cm_per_unit > 0 ? plane.cm_per_unit : 1', 'plane.cm_per_unit'),
    ('U6 the media plane turned', UNI, 'new TileStories.Services.WallPlane((float)Width, (float)Height)', 'new TileStories.Services.WallPlane((float)Height, (float)Width)'),
    # Faces
    ('F1 every face holds its right end', FAC, 'bool lastOfRun = i == ordered.Count - 1 || ordered[i + 1].x0_cm > x1 + EdgeToleranceCm;', 'bool lastOfRun = true;'),
    ('F2 no face holds its right end', FAC, '(lastOfRun && xCm <= x1 + Slack)', '(false)'),
    ('F3 below the foot is on the face', FAC, 'if (f == null || yCm < -Slack || (f.h_cm > 0 && yCm > f.h_cm + Slack)) return null;', 'if (f == null) return null;'),
    ('F4 a joined face at its chain\'s origin', FAC, 'p.Value.OriginX + p.Value.DirX * len', 'p.Value.OriginX'),
    ('F5 the turn ignored', FAC, 'Yaw(p.Value.DirX, p.Value.DirZ, f.turn_deg)', '(p.Value.DirX, p.Value.DirZ)'),
    ('F6 the yaw the other way', FAC, 'double rx = x * c + z * s, rz = -x * s + z * c;', 'double rx = x * c - z * s, rz = x * s + z * c;'),
    ('F7 the front faces away', FREC, 'public double NormalX => DirZ;', 'public double NormalX => -DirZ;'),
    ('F8 down is up', FAC, '-spot.Value.V / 100.0', 'spot.Value.V / 100.0'),
    ('F9 a straight join is a corner', FAC, '&& byId.ContainsKey(f.joins) && f.turn_deg != 0)', '&& byId.ContainsKey(f.joins))'),
    ('F10 no margin at a corner', FAC, 'if (Math.Abs(xCm - c.XCm) <= marginCm) return c;', 'if (Math.Abs(xCm - c.XCm) <= 0) return c;'),
    ('F11 overlaps unseen', FAC, 'if (ordered[i].x0_cm < ordered[i - 1].x0_cm + ordered[i - 1].w_cm - EdgeToleranceCm)', 'if (false)'),
    ('F12 a join\'s gap unseen', FAC, 'else if (Math.Abs(prev.x0_cm + prev.w_cm - f.x0_cm) > EdgeToleranceCm)', 'else if (false)'),
    ('F13 a loop unseen', FAC, 'else if (!frames.ContainsKey(f.id ?? "")) result.Add(NameOf(f) + ": its chain of faces loops");', 'else if (false) { }'),
    ('F14 a taken id allowed', FAC, 'else if (!seen.Add(f.id)) result.Add(n + ": its id " + f.id + " is taken");', 'else seen.Add(f.id);'),
    ('F15 the wall\'s end by the face\'s start', FAC, 'f.x0_cm + f.w_cm > units.WidthCm + EdgeToleranceCm', 'f.x0_cm > units.WidthCm + EdgeToleranceCm'),
    # Sections (test13e [cut])
    ('S1 C5 truncated', SEC, 'Math.Max(1, (int)JsRound(realM / sectionM))', 'Math.Max(1, (int)(realM / sectionM))'),
    ('S2 LAB test13e: the names ignore the cards first', SEC, 'var from = (withCard.Count > 0 ? withCard : inBand)', 'var from = (inBand)'),
    ('S3 the last band loses the wall\'s end', SEC, '(p.X < x1 || (last && p.X <= x1))', '(p.X < x1)'),
    ('S4 edges not rounded', SEC, 'double r1 = JsRound(x1 * 10) / 10;', 'double r1 = x1;'),
    ('S5 an empty own name wins', SEC, 'HasWords(own) ? own', 'own != null ? own'),
    ('S6 names joined by a comma', SEC, 'string.Join(" · ", placeIds', 'string.Join(", ", placeIds'),
    ('S7 a nameless place is blank', SEC, 'return c != null ? c.value : id;', 'return c != null ? c.value : "";'),
    ('S8 a band from the wall\'s start', SEC, 'new WallSection(z.id, pts.Min(p => p.X), pts.Max(p => p.X), z)', 'new WallSection(z.id, 0, pts.Max(p => p.X), z)'),
    ('S9 a gap after a band loses its end', SEC, 'bool endHeld = i == sections.Count - 1 || sections[i + 1].X0 > s.X1;', 'bool endHeld = i == sections.Count - 1;'),
    ('S10 a recut loses the story', SEC, 'story = was?.story ?? new List<ScopeCell>(),', 'story = new List<ScopeCell>(),'),
    ('S11 a recut loses the spot', SEC, 'spot = was?.spot ?? "",', 'spot = "",'),
    ('S12 a recut drops the finds', SEC, 'result.AddRange((zones ?? new List<ZoneData>()).Where(z => z != null && z.kind != ZoneKinds.Section));', ''),
    ('S13 a band with no height', SEC, 'new WallKnot((float)b.X1, (float)units.Height)', 'new WallKnot((float)b.X1, 0)'),
    ('S14 west to east by id', SEC, '(places ?? new List<WallPlaceFacts>()).OrderBy(p => p.X).ThenBy', '(places ?? new List<WallPlaceFacts>()).OrderBy(p => p.Id).ThenBy'),
    ('S15 the sections in the files\' order', SEC, 'return result.OrderBy(s => s.X1).ThenBy(s => s.X0).ToList();', 'return result;'),
    # Zones
    ('Z1 each zone its own find', ZON, '                    by[z.find] = f;\n', ''),
    ('Z2 a find only at its home', ZON, 'finds?.FirstOrDefault(f => f.Zones.Contains(zoneId))', 'finds?.FirstOrDefault(f => f.Home.id == zoneId)'),
    ('Z3 a zone\'s middle its first knot', ZON, 'return WallShapeRule.Box(pts).Mid;', 'return pts[0];'),
    ('Z4 the last zone, not the smallest', ZON, 'if (a < area)', 'if (true)'),
    ('Z5 any kind under the finger', ZON, 'if (z == null || z.kind != kind) continue;', 'if (z == null) continue;'),
    ('Z6 a place in no section unseen', ZON, 'if (WallSectionRule.SectionOf(p.X, sections) == null) result.Add(', 'if (false) result.Add('),
    ('Z7 a place missing from the order unseen', ZON, 'foreach (var p in ps.Where(p => !placeOrder.Contains(p.Id))) result.Add(', 'foreach (var p in ps.Where(p => false)) result.Add('),
    ('Z8 twice in the order unseen', ZON, '.Where(g => g.Count() > 1)', '.Where(g => g.Count() > 2)'),
    ('Z9 overlapping sections unseen', ZON, 'if (sections[i].X0 < sections[i - 1].X1) result.Add(', 'if (false) result.Add('),
    ('Z10 a section with no band unseen', ZON, 'if (z.kind == ZoneKinds.Section && pts.Count < 2) result.Add(n + " (section): no band");', ''),
    ('Z11 past the wall\'s end unseen', ZON, 'if (b.X0 < 0 || b.X1 > units.Width ||', 'if (b.X0 < 0 ||'),
    ('Z12 a zone named in Portuguese', ZON, 'c != null && c.key == "en" && !string.IsNullOrEmpty(c.value)', 'c != null && c.key == "pt" && !string.IsNullOrEmpty(c.value)'),
    # The tiled wall copy
    ('C1 the bleed not counted against the cap', COP, 'core = Math.Max(1, maxPx - 2 * bleedPx)', 'core = Math.Max(1, maxPx)'),
    ('C3 each tile rounded alone', COP, 'Px(e1, pxPerCm) - Px(e0, pxPerCm)', 'Px(e1 - e0, pxPerCm)'),
    ('C4 the density raised to the cap', COP, 'Math.Min(pxPerCm, maxPx / heightCm)', 'maxPx / heightCm'),
    ('C5 the last tile loses its end', COP, '(i == tiles.Count - 1 && x <= t.X1)', '(false)'),
    ('C6 the bleed not in the uv', COP, 'double px = tile.BleedPx + units.ToCm(x - tile.X0) * pxPerCm;', 'double px = units.ToCm(x - tile.X0) * pxPerCm;'),
    ('C7 v down from the top', COP, 'return (px / tile.TexturePx, 1 - py / tile.HeightPx);', 'return (px / tile.TexturePx, py / tile.HeightPx);'),
    ('C8 a box reads only tiles inside it', COP, 't.X1 > x0 && t.X0 < x1', 't.X0 >= x0 && t.X1 <= x1'),
    ('C9 LAB tapPicture: no smallest crop', COP, 'Math.Max(units.ToUnits(MinCropWidthCm), box.Width)', 'box.Width'),
    ('C10 a 20 % margin', COP, 'public const double CropPad = 0.18;', 'public const double CropPad = 0.2;'),
    ('C11 an exact box padded', COP, 'if (exact) return box;', ''),
    ('C12 the height from the width', COP, 'int heightPx = Px(units.HeightCm, pxPerCm);', 'int heightPx = Px(units.WidthCm, pxPerCm);'),
    # The AR session
    ('A1 the background ignored', ARS, 'if (!inp.Foreground) next = ArSessionState.Background;', 'if (false) next = ArSessionState.Background;'),
    ('A2 the resume trusts the old pose', ARS, 'next = hadWall ? ArSessionState.Relocalising : ArSessionState.Localising;', 'next = hadWall ? ArSessionState.Tracking : ArSessionState.Localising;'),
    ('A3 a lock without the device counts', ARS, 'inp.Localised && inp.Device != DeviceTracking.None ? Found(inp.Device)', 'inp.Localised ? Found(inp.Device)'),
    ('A4 LAB: relocalising does not wait', ARS, 'next = inp.Localised ? Found(inp.Device) : ArSessionState.Relocalising;', 'next = Found(inp.Device);'),
    ('A5 LAB _4.3 F1: a lost wall never fades', ARS, '|| (next == ArSessionState.Lost && status.StateS < rules.LostFadeS)', '|| (next == ArSessionState.Lost)'),
    ('A6 relocalising is steady', ARS, 'WallSteady = next == ArSessionState.Tracking || next == ArSessionState.Limited,', 'WallSteady = next == ArSessionState.Tracking || next == ArSessionState.Limited || next == ArSessionState.Relocalising,'),
    ('A7 the gap not counted gone', ARS, 'double goneTotal = wasGone ? prev.GoneS + dt : 0;', 'double goneTotal = wasGone ? prev.GoneS : 0;'),
    ('A8 the walk-off again and again', ARS, ' && prev.GoneS < rules.WalkOffS,', ','),
    ('A9 the resume gap only its last step', ARS, 'resumed = prev.StateS + dt;', 'resumed = dt;'),
    ('A10 limited is tracking', ARS, 'device == DeviceTracking.Limited ? ArSessionState.Limited : ArSessionState.Tracking;', 'ArSessionState.Tracking;'),
    ('A11 no hint when limited', ARS, ': next == ArSessionState.Limited ? TrackingHint.MoveSlowly', ': next == ArSessionState.Limited ? TrackingHint.None'),
    ('A13 the tracker\'s failures lose the wall', ARS, 'else next = Found(inp.Device);', 'else next = inp.Localised ? Found(inp.Device) : ArSessionState.Lost;'),
    ('A12 gone before the wall was found', ARS, 'bool wasGone = prev.HadWall && IsGone(prev.State);', 'bool wasGone = IsGone(prev.State);'),
    # Look-away (test12o [look])
    ('L1 LAB test12o: the grace ignored', LAW, 'else if (!inp.Leash || off >= cfg.GraceS) st = LookState.Away;', 'else if (!inp.Leash || off >= 0) st = LookState.Away;'),
    ('L2 a glance is a rest', LAW, 'if (inp.Rest || low >= LowerHoldS)', 'if (inp.Rest || low > 0)'),
    ('L3 never lost', LAW, 'else if (!inp.Tracking) st = LookState.Lost;', 'else if (false) st = LookState.Lost;'),
    ('L4 the return anywhere on the screen', LAW, '&& !(inp.Dead && inp.OnScreen))', '&& !(inp.OnScreen))'),
    ('L5 every step waits', LAW, '(state == LookState.Away || state == LookState.Lost) && StageNeedsWall(stage)', '(state == LookState.Away || state == LookState.Lost)'),
    ('L6 lowered comes back away', LAW, 'st = prev.State == LookState.Lowered ? LookState.Edging :', 'st = prev.State == LookState.Lowered ? LookState.Away :'),
    ('L7 the tilt not held', LAW, 'double low = inp.TiltDeg >= cfg.TiltDeg ? prev.LowS + dt : 0;', 'double low = inp.TiltDeg >= cfg.TiltDeg ? dt : 0;'),
    # On tap
    ('T1 the whole touch target', TAP, 'half = touchTargetPx / 2;', 'half = touchTargetPx;'),
    ('T2 the first point, not the nearest', TAP, 'if (d <= half && d < bd)', 'if (d <= half && best == null)'),
    ('T3 a region-only place has a point', TAP, 'if (c == null || c.Presence == TapPresence.Region || !c.OnScreen) continue;', 'if (c == null || !c.OnScreen) continue;'),
    ('T4 a point off the screen hit', TAP, 'if (c == null || c.Presence == TapPresence.Region || !c.OnScreen) continue;', 'if (c == null || c.Presence == TapPresence.Region) continue;'),
    ('T5 the first region, not the smallest', TAP, 'if (a < area)', 'if (a > area || best == null)'),
    ('T6 a point-only place has regions', TAP, 'if (c == null || c.Presence == TapPresence.Point) continue;', 'if (c == null) continue;'),
    ('T7 a tour before a feature', TAP, 'if (answered) return new WallTap(WallTapKind.Handled, hit);', 'if (answered && !tourPlaying) return new WallTap(WallTapKind.Handled, hit);'),
    ('T8 LAB test11w: the empty wall closes nothing', TAP, 'return new WallTap(lookOpen ? WallTapKind.Close : WallTapKind.Nothing);', 'return new WallTap(WallTapKind.Nothing);'),
    ('T9 one medium shown as Media', TAP, 'if (md.Count == 1) return new TapButton(', 'if (false) return new TapButton('),
    ('T10 a coming-soon place offers buttons', TAP, 'var row = new OnTapRow();\n            if (p == null || p.Soon || !p.Card) return row;\n            var md', 'var row = new OnTapRow();\n            if (p == null || !p.Card) return row;\n            var md'),
    ('T11 LAB test15j: the media flattened into the row', TAP, 'var res = ItemListRule.Resolve(settings.buttons, registry, ButtonsSpec, p.Context());', 'var res = ItemListRule.Resolve(settings.buttons.Where(x => x.action != MediaSlotKey).Concat(settings.media).ToList(), registry, ButtonsSpec, p.Context());'),
    ('T12 eight buttons a row', TAP, 'public const int RowMax = 5;', 'public const int RowMax = 8;'),
    ('T13 the slot one of its own media', TAP, 'var list = (settings.media ?? new List<ItemRef>()).Where(it => it != null && it.action != MediaSlotKey).ToList();', 'var list = (settings.media ?? new List<ItemRef>()).ToList();'),
    ('T14 the level over the place', TAP, '!string.IsNullOrEmpty(own) ? own : !string.IsNullOrEmpty(level) ? level', '!string.IsNullOrEmpty(level) ? level : !string.IsNullOrEmpty(own) ? own'),
    ('T15 a tag never holds the buttons', TAP, 'acts?.Kind == "in_tag" || (tag != null && tag.Buttons && acts == null)', 'acts?.Kind == "in_tag"'),
    ('T16 docked whenever off the screen', TAP, 'fromSearch && !inView ? TapPlacement.Docked', '!inView ? TapPlacement.Docked'),
    ('T17 a coming-soon tag opens the card', TAP, 'p.Soon ? "soon" : p.Card ? "card" : ""', 'p.Card ? "card" : p.Soon ? "soon" : ""'),
    ('T18 the hidden buttons dropped', TAP, 'row.Hidden.AddRange(res.Hidden.Select(Slot));', ''),
    ('T19 the row problems dropped', TAP, 'row.Hidden.AddRange(res.Hidden.Select(Slot));\n            row.Problems.AddRange(res.Problems);', 'row.Hidden.AddRange(res.Hidden.Select(Slot));'),
    ('T20 the search row is the buttons', TAP, 'ItemListRule.Resolve(settings.found, registry, FoundSpec', 'ItemListRule.Resolve(settings.buttons, registry, FoundSpec'),
    ('T21 a lifted look on the wall', TAP, 'lifted || facing == "phone"', 'facing == "phone"'),
    ('T22 a coil drawn on', TAP, 'line == "spring" || line == "pencil" ? TapLineEntrance.Shown', 'line == "pencil" ? TapLineEntrance.Shown'),
    ('T23 Calm draws the line', TAP, 'default: return TapLineEntrance.Shown;', 'default: return TapLineEntrance.Draw;'),
    ('T24 Reduced shows the line at once', TAP, 'case EffectForm.Reduced: return TapLineEntrance.Fade;', 'case EffectForm.Reduced: return TapLineEntrance.Shown;'),
    ('T25 the media slot offered without media', TAP, 'MediaSpec, ctx).Shown.Count > 0;', 'MediaSpec, ctx).Shown.Count >= 0;'),
    ('T26 the Editor misses the buttons', TAP, 'return ItemListRule.Problems(settings.buttons, registry, ButtonsSpec)\n                .Concat(', 'return new List<ItemProblem>()\n                .Concat('),
    # The free spot (src/world/on-tap.js tapSpotSolve; test15j [world])
    ('P1 LAB test15j: the solver blind to obstacles', SPOT, 'if (obstacles.Any(r => Hit(b, r, gap))) continue;', ''),
    ('P2 not sticky', SPOT, '(k == prev ? StickyBonus : 0)', '0'),
    ('P3 the band ignored', SPOT, 'if (!InBand(b, band, project)) continue;', ''),
    ('P4 past the line reach', SPOT, 'if (len > maxPx) continue;', ''),
    ('P5 the line not weighed', SPOT, ' - fit.Length * LineWeight', ''),
    ('P7 the free wall blind to obstacles', SPOT, 'f = Math.Min(f, Math.Max(dx, dy));', ''),
    ('P8 no slides', SPOT, 'slides.Add(-z);\n                    slides.Add(z);', ''),
    ('P9 the tag place ignored', SPOT, 'if (place == TapTagPlace.Above && !k.Contains("t") || place == TapTagPlace.Below && !k.Contains("b")) continue;', ''),
    ('P10 the last side wins a tie', SPOT, 'if (best == null || sc > best.Score)', 'if (best == null || sc >= best.Score)'),
    ('P11 the look gap ignored', SPOT, 'double d0 = Math.Max(gap, lookGap);', 'double d0 = gap;'),
    ('P12 a corner behind the camera accepted', SPOT, 'if (s.Behind || s.X < band.X0', 'if (s.X < band.X0'),
    ('P13 boxes touch with no gap', SPOT, 'a.X < b.X + b.W + g && b.X < a.X + a.W + g', 'a.X < b.X + b.W && b.X < a.X + a.W'),
    ('P14 facing the phone not kept in the band', SPOT, 'double x = Math.Max(band.X0, Math.Min(band.X1 - spot.W, seenMiddle.X - spot.W / 2));', 'double x = seenMiddle.X - spot.W / 2;'),
    ('P15 a corner a full step out', SPOT, 'double q = d * Math.Sqrt(0.5);', 'double q = d;'),
    ('P16 no Line at most reaches nothing', SPOT, '(lineCm > 0 ? lineCm : 60)', 'lineCm'),
    ('P17 the scale unbounded', SPOT, 'Math.Max(1, Math.Min(1.25, zoom))', 'Math.Max(1, zoom)'),
    # The composer (src/world/on-tap-compose.js; test15n [compose], [recipes], [fallback])
    ('K1 LAB test15n: Line None loses its need', COMP, 'new TapPartDef("none", "None", "no line", "none", "string", TapNeed.PartNot(Place, "On strings needs a line", "strings"))', 'new TapPartDef("none", "None", "no line", "none", "string")'),
    ('K2 an env need never fails', COMP, 'if (!(env.Get(n.Env) >= n.Min)) return n;', 'if (false) return n;'),
    ('K3 a not-in need ignored', COMP, 'if (n.Not != null && n.Not.Contains(v) || n.In != null && !n.In.Contains(v)) return n;', 'if (n.In != null && !n.In.Contains(v)) return n;'),
    ('K4 an in need ignored', COMP, 'if (n.Not != null && n.Not.Contains(v) || n.In != null && !n.In.Contains(v)) return n;', 'if (n.Not != null && n.Not.Contains(v)) return n;'),
    ('K5 the overrides ignored', COMP, 'over.TryGetValue(part.Key, out var o) && !string.IsNullOrEmpty(o) && o != FromRecipe ? o : own', 'own'),
    ('K6 "recipe" read as an option', COMP, '&& o != FromRecipe ? o : own', '? o : own'),
    ('K7 an unknown key taken silently', COMP, 'warns.Add(new TapComposeWarning(part.Key, want, own, part.Name + ": no option " + want + ": using the recipe\'s " + (part.Def(own)?.Name ?? own)));', ''),
    ('K8 the fallback ignored', COMP, '!string.IsNullOrEmpty(d.Fallback) && !seen.Contains(d.Fallback) ? d.Fallback : ', ''),
    ('K9 a silent change', COMP, 'if (k != want) warns.Add(', 'if (false) warns.Add('),
    ('K10 the last failed need named', COMP, 'first = first ?? f;', 'first = f;'),
    ('K11 the place\'s marker loses', COMP, 'if (!string.IsNullOrEmpty(placeTapMarker)) over[Marker] = placeTapMarker;', ''),
    ('K12 an unknown cell silent', COMP, 'else if (v.Unknown != "") over[part] = v.Unknown;', ''),
    ('K13 the Recipe cell ignored', COMP, 'ThemeCellRule.Resolve(RecipeDef, settings?.recipe, null, style, mode).Value', 'ThemeCellRule.Resolve(RecipeDef, null, null, style, mode).Value'),
    ('K14 Playful\'s default the Plaque', COMP, '["premium"] = "plaque", ["playful"] = "balloon" }', '["premium"] = "plaque", ["playful"] = "plaque" }'),
    ('K15 the Marker part on any place', COMP, 'open && !docked && hasModelOrRegion && plan != null', 'open && !docked && plan != null'),
    ('K16 Reduce Motion keeps the entrance', COMP, 'form == EffectForm.Reduced ? "fade" : ', ''),
    ('K17 a recipe record changed', COMP, '"post", "direct", "dot", "inline", "wall", "swing", "sway")', '"post", "direct", "dot", "inline", "wall", "swing", "none")'),
    # The line's route (tcpRoute, tcpCoil)
    ('O1 the elbow not scaled', ROUTE, 'double r = OnTapDecl.ElbowPt * s;', 'double r = OnTapDecl.ElbowPt;'),
    ('O2 always round the right side', ROUTE, 'int side = e.X >= m.X + m.W / 2 ? 1 : -1;', 'int side = 1;'),
    ('O3 hugging the model', ROUTE, '? m.X + m.W + ClearPt * s : m.X - ClearPt * s', '? m.X + m.W : m.X'),
    ('O4 round a model it misses', ROUTE, 'route == "direct" || model == null || !Crosses(a, e, model.Value)', 'route == "direct" || model == null'),
    ('O5 the coil not eased', ROUTE, 'double env = Math.Min(1, Math.Min(ss / ease, (tot - ss) / ease))', 'double env = 1'),
    ('O6 the spring not coiled', ROUTE, 'return kind == "spring" ? Coil(basePts, s) : basePts;', 'return basePts;'),
    ('O7 from the marker, not its ring', ROUTE, 'var basePts = Route(Start(a, e, ringRadius), e,', 'var basePts = Route(a, e,'),
    ('O8 String straight when direct', ROUTE, 'if (curve)\n                    return Bezier(', 'if (false)\n                    return Bezier('),
    ('O10 a halo on one side', ROUTE, 'WidthPt(kind, s) + 2 * OnTapDecl.HaloPt * s', 'WidthPt(kind, s) + OnTapDecl.HaloPt * s'),
    ('O11 one ring for a shown marker', ROUTE, '(marker == "show" ? OnTapDecl.RingShowPt : OnTapDecl.RingPt)', 'OnTapDecl.RingPt'),
    ('O12 the Lab\'s elbow past the joint', ROUTE, 'if (Math.Abs(e.X - cx) <= r + 1)\n            {', 'if (false)\n            {'),
    # The arc (tcpArc)
    ('Q1 always under the marker', ARC, 'bool down = a.Y + r + disc / 2 + lab <= bandY1;', 'bool down = true;'),
    ('Q2 the span uncapped', ARC, 'Math.Min(Math.PI * 0.95, 0.72 * (n - 1))', '0.72 * (n - 1)'),
    ('Q3 the labels outside the box', ARC, 'y1 = Math.Max(y1, y + disc / 2 + lab);', 'y1 = Math.Max(y1, y + disc / 2);'),
    ('Q4 the model not an obstacle', ARC, 'if (model != null) o.Add(model.Value);', ''),
    ('Q5 the arc not an obstacle', ARC, 'if (arc != null) o.Add(arc.Box);', ''),
    ('Q6 Ring turn ignored', ARC, 'var media = ringTurnOpen ? row.FirstOrDefault', 'var media = false ? row.FirstOrDefault'),
    # The hinge (tapDepth; test15n [turn])
    ('H1 LAB test15n: the hinge the whole yaw', FACE, '(a - hingeDeg) * (yawDeg > 0 ? 1 : -1)', 'a * (yawDeg > 0 ? 1 : -1)'),
    ('H2 facing the phone hinges', FACE, 'facing == "wall" && a > hingeDeg', 'a > hingeDeg'),
    ('H3 always the left edge', FACE, 'return new TapFacing(hinge, yawDeg > 0,', 'return new TapFacing(hinge, false,'),
    ('H4 leaning while hinged', FACE, 'facing.HingeDeg != 0 ? 0 : lean', 'lean'),
    # The idle (tcpIdle, tcpHeld; test15n [idle])
    ('I1 Calm not halved', IDLE, 'if (form == EffectForm.Calm && look.calm?.kind == LookForms.Changes)', 'if (false)'),
    ('I2 Reduce Motion keeps it moving', IDLE, 'if (form == EffectForm.Reduced || form == EffectForm.Still) return', 'if (form == EffectForm.Still) return'),
    ('I3 a big float\'s corner past 4 pt', IDLE, 'double tilt = Math.Min(Math.Min(OnTapDecl.IdleMaxDeg, Num(look, "tilt_deg", form)), turnCap);', 'double tilt = Math.Min(OnTapDecl.IdleMaxDeg, Num(look, "tilt_deg", form));'),
    ('I4 the travel uncapped', IDLE, 'double amp = Math.Min(OnTapDecl.IdleMaxPt, Num(look, "amp_pt", form));', 'double amp = Num(look, "amp_pt", form);'),
    ('I5 not held after the finger lifts', IDLE, 'fingerDown || secondsSinceUp < OnTapDecl.IdleHoldS', 'fingerDown'),
    # The frame guard (frameGuardStep, effectGuardForm; test15n [guard])
    ('E1 never back', GUARD, 'if (under >= policy.back_s)', 'if (false)'),
    ('E2 no cap on the steps', GUARD, 'if (over >= policy.over_s && steps < MaxSteps)', 'if (over >= policy.over_s)'),
    ('E3 a good frame keeps the over time', GUARD, 'over = 0;\n                under += dt;', 'under += dt;'),
    ('E4 highest priority first', GUARD, 'new[] { "wall life", "marker effect", "idle" }', 'new[] { "idle", "marker effect", "wall life" }'),
    ('E5 one step quiets every kind', GUARD, 'int n = Order.Count, d = steps / n + (r < steps % n ? 1 : 0);', 'int n = Order.Count, d = steps;'),
    ('E6 a step every frame once over', GUARD, 'steps++;\n                    over = 0;', 'steps++;'),
    ('D25 the open float\'s idle takes no slot', WLD, ' - ctx.LoopsTaken;', ';'),
    # The device tier (the developer's decision, 2026-12-01)
    ('V1 the hint wins over the measure', TIER, 'return new DeviceTierState(measured ?? FromHint(hint, p), measured.HasValue);', 'return new DeviceTierState(FromHint(hint, p), measured.HasValue);'),
    ('V2 the mean, not the median', TIER, 'double m = Median(frameMs);', 'double m = frameMs.Average();'),
    ('V3 a handful of frames decides', TIER, 'if (frameMs == null || frameMs.Count < Math.Max(1, p.min_samples)) return null;', 'if (frameMs == null || frameMs.Count < 1) return null;'),
    ('V4 a low GPU class ignored', TIER, 'if (hint.RamMb < p.hint_low_ram_mb || hint.GpuClass == "low") return DeviceTier.Low;', 'if (hint.RamMb < p.hint_low_ram_mb) return DeviceTier.Low;'),
    ('V5 no headroom gain', TIER, 'bonus = Math.Min(bonus + 1, DefOf(st.Tier, p).loops);', 'bonus = Math.Min(bonus, DefOf(st.Tier, p).loops);'),
    ('V6 every tier gains', TIER, 'if (st.Tier != DeviceTier.High || frameMs >= p.headroom_ms)', 'if (frameMs >= p.headroom_ms)'),
    ('V7 a slow frame keeps the count', TIER, 'return new DeviceTierState(st.Tier, st.Measured, 0, st.LoopBonus, g);', 'return new DeviceTierState(st.Tier, st.Measured, st.HeadroomS, st.LoopBonus, g);'),
    ('V8 the gain kept over budget', TIER, 'if (g.Steps > 0 || thermal != ThermalWarning.None) return new DeviceTierState(st.Tier, st.Measured, 0, 0, g);', 'if (thermal != ThermalWarning.None) return new DeviceTierState(st.Tier, st.Measured, 0, 0, g);'),
    ('V9 past the tier loops', TIER, 'return Math.Min(max, Math.Min(policyLoops, max) + Math.Max(0, st.LoopBonus));', 'return Math.Min(policyLoops, max) + Math.Max(0, st.LoopBonus);'),
    ('V10 heat ignored', TIER, 'if (thermal != ThermalWarning.None) f = f == EffectForm.Full ? EffectForm.Calm : EffectForm.Still;', ''),
    ('V11 the starting form ignored', TIER, 'var f = FormOf(DefOf(st.Tier, p).form);', 'var f = EffectForm.Full;'),
    ('V12 the guard floor ignored', TIER, 'if (g.HasValue && g.Value > f) f = g.Value;', ''),
    ('V13 Low plays showcases', TIER, 'showcase && !DefOf(tier, p).showcase', 'false'),
    # Wall Life's looks
    ('W1 the knobs not read', WLL, 'if (k != null && !string.IsNullOrEmpty(k.key)) f.Knobs[k.key] = k.value ?? "";', 'if (false) f.Knobs[k.key] = k.value ?? "";'),
    ('W2 same is missing', WLL, 'case LookForms.Same: return EffectFormDecl.Same;', 'case LookForms.Same: return EffectFormDecl.Missing;'),
    ('W3 changes with none missing', WLL, 'return changes.Length > 0 ? EffectFormDecl.Change(changes) : EffectFormDecl.Same;', 'return changes.Length > 0 ? EffectFormDecl.Change(changes) : EffectFormDecl.Missing;'),
    ('W4 every Calm reachable', WLL, '.Form == EffectForm.Calm;', '.Form != EffectForm.Full;'),
    ('W5 M2 DECISION 11: the unreachable Calm values unseen', WLL, 'if (facts.Calm.Kind == EffectFormKind.Changes && !CalmReachable(facts))', 'if (false)'),
    ('W6 no upper bound', WLL, 'else if (v < decl.Min || v > decl.Max)', 'else if (v < decl.Min)'),
    ('W7 an undeclared knob unseen', WLL, '                        result.Add(n + ": the knob " + kv.Key + " is not a Wall Life knob");\n', ''),
    ('W8 no template unseen', WLL, 'if (string.IsNullOrEmpty(part)) result.Add(n + ": no template");', 'if (string.IsNullOrEmpty(part)) { }'),
    ('W9 every kind checked as Wall Life', WLL, 'if (l == null || l.kind != Kind) continue;', 'if (l == null) continue;'),
    ('W10 a reachable Calm dropped', WLL, '|| CalmReachable(Facts(look))) return false;', ') return false;'),
    ('W11 the Lab\'s speed range', WLL, 'new LookKnob("speed_cm_s", "Speed (cm/s)", KnobType.Number, 0.5, 60', 'new LookKnob("speed_cm_s", "Speed (cm/s)", KnobType.Number, 5, 60'),
    ('W12 the flicker undeclared', WLL, '            new LookKnob("flicker", "Flicker", KnobType.Number, 0, 1, 0.02, "glow"),\n', ''),
    ('W13 every use fits at home', WLL, 'Placement = use.placement?.anchor ?? "", WhenFitsHome = whenFitsHome,', 'Placement = use.placement?.anchor ?? "", WhenFitsHome = true,'),
    ('W14 a use with no cue has none', WLL, 'string cue = !string.IsNullOrEmpty(use.cue) ? use.cue : look.Cue ?? "";', 'string cue = use.cue ?? "";'),
    ('W15 the gate\'s still ignored', WLL, 'Still = gate.Form == EffectForm.Still,', 'Still = false,'),
    # When and how long
    ('R1 only a step is a cue', WLT, 'if (cue == "step" || cue == "line" || cue == EffectKinds.CueMoment) return LifeTrigger.Cue;', 'if (cue == "step") return LifeTrigger.Cue;'),
    ('R2 a hinged piece every N-M s', WLT, 'if (part == "hinged" || cue == "focus") return LifeTrigger.Focus;', 'if (cue == "focus") return LifeTrigger.Focus;'),
    ('R3 only layers stand', WLT, 'if (part == "layers" || part == "sound" || part == "glow") return LifeTrigger.Stand;', 'if (part == "layers") return LifeTrigger.Stand;'),
    ('R4 a look\'s own motion ignored', WLT, '!string.IsNullOrEmpty(look?.Motion) ? look.Motion : EffectKinds.Find(look?.Kind)?.Motion', 'EffectKinds.Find(look?.Kind)?.Motion'),
    ('R5 particles with no margin', WLT, '(spanCm + ParticlesMarginCm) / K("speed_cm_s")', '(spanCm) / K("speed_cm_s")'),
    ('R6 an agent with no tail', WLT, 'pathCm / K("speed_cm_s") + 0.6', 'pathCm / K("speed_cm_s")'),
    ('R7 a hinged piece opens only', WLT, 'return K("dur_s") * 2 + 2;', 'return K("dur_s") + 2;'),
    ('R8 a guest with no way in or out', WLT, 'return 0.7 + K("stay_s") + 0.7;', 'return K("stay_s");'),
    # The director (test11w [life], test12r [spot], test12q [onwall])
    ('D1 LAB test11w: the director ignores the policy', WLD, 'if (loops >= loopCap)', 'if (loops >= 99)'),
    ('D2 a due run ignores the policy', WLD, 'if (loops >= ctx.Loops)', 'if (loops >= 99)'),
    ('D3 no slot left to an occasional run', WLD, 'int loopCap = ctx.Loops - (ctx.Loops > 1 && all.Any(', 'int loopCap = ctx.Loops - (false && all.Any('),
    ('D4 a scene suspends nothing', WLD, 'if (!string.IsNullOrEmpty(ctx.Suspend))', 'if (false)'),
    ('D5 the When ignored', WLD, 'if (!u.WhenFits)', 'if (false)'),
    ('D6 the When does not restart', WLD, 'st.Paused = "its When (" + u.WhenWords + ")";\n                    r.RunStart = -1;', 'st.Paused = "its When (" + u.WhenWords + ")";'),
    ('D7 a place\'s time ignored', WLD, 'if (!string.IsNullOrEmpty(u.TimeWait))', 'if (false)'),
    ('D8 LAB test12q: a step\'s moment never fires', WLD, 'r.RunStart = now;\n                        state.ShowUntil = now + rl;', 'state.ShowUntil = now + rl;'),
    ('D9 a stale fire kept', WLD, 'now - f.At > FireTtlS', 'now - f.At > 99'),
    ('D10 two moments at once', WLD, 'if (now < state.ShowUntil)', 'if (false)'),
    ('D11 LAB test12r: the spotlight pauses nothing outside', WLD, 'if (u.Place != ctx.Told)', 'if (false)'),
    ('D12 every loop inside the told place', WLD, 'if (!u.Showcase && ++inside > 1)', 'if (!u.Showcase && ++inside > 9)'),
    ('D13 the spotlight pauses a focus', WLD, 'if (ctx.Spotlight && !string.IsNullOrEmpty(ctx.Told) && u.Trigger != LifeTrigger.Focus)', 'if (ctx.Spotlight && !string.IsNullOrEmpty(ctx.Told))'),
    ('D14 LAB test11w: Calm shows the repeating rows', WLD, 'if (u.Trigger != LifeTrigger.Every) st.Env = 1;', 'st.Env = 1;'),
    ('D15 a still loop takes a slot', WLD, '                if (u.Still)\n                {', '                if (false)\n                {'),
    ('D16 two showcases at once', WLD, 'if (u.Showcase) state.ShowUntil = now + d;', ''),
    ('D17 a window always closes', WLD, 'if (!isF && r.OpenT > r.CloseT && u.CloseOnUnfocus) r.CloseT = now;', 'if (!isF && r.OpenT > r.CloseT) r.CloseT = now;'),
    ('D18 no easing', WLD, 'private static double Ease(double v) => 1 - Math.Pow(1 - Clamp01(v), 3);', 'private static double Ease(double v) => Clamp01(v);'),
    ('D19 a guest plays over a card', WLD, 'if (u.HideOnCard && ctx.CardOpen)', 'if (false)'),
    ('D20 the first run at its start', WLD, 'if (r.Next < 0) r.Next = u.StartS + Rand(random, 0.5, 2);', 'if (r.Next < 0) r.Next = u.StartS;'),
    ('D21 the next run before this one ends', WLD, 'r.Next = now + u.RunS + Rand(random, u.EveryMinS, u.EveryMaxS);', 'r.Next = now + Rand(random, u.EveryMinS, u.EveryMaxS);'),
    ('D22 a fire for a use the wall lacks', WLD, 'if (uses == null || !uses.Any(u => u.Id == id)) return false;', 'if (uses == null) return false;'),
    ('D24 a fired repaint shown at once', WLD, 'st.Env = rp > 0 ? Math.Max(0, Math.Min(1, Math.Min(tq / rp, (rl - tq) / Math.Min(rp, 0.6)))) : 1;', 'st.Env = 1;'),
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
