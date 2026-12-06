"""Mutation check for the M3 Wall kit: copy the kit to a scratch folder, apply one mutation at a time, build and run with Unity's
csc (the kit's own build_and_run.sh, which compiles the M2, WallTime and Design System kits once into the scratch folder), record which tests turn
red. Never touches the kit itself.
Usage: python mutate.py <kit dir> <scratch dir> [ids...] [--fixtures=A,B]      (python mutate.py <kit dir> <scratch dir> --check: only
checks that every mutation applies once; --fixtures: run only those test fixtures, so a batch stays under its time cap)"""
import json, os, shutil, subprocess, sys

KIT, SCRATCH = sys.argv[1], sys.argv[2]
R = 'Runtime/Rules/'
GEO, UNI, FAC = R + 'Geometry/WallShapeRule.cs', R + 'Units/WallUnits.cs', R + 'Faces/WallFaceRule.cs'
SEC, ZON, COP = R + 'Sections/WallSectionRule.cs', R + 'Sections/WallZoneRule.cs', R + 'Copy/WallCopyRule.cs'
ARS, LAW, TAP = R + 'Session/ArSessionRule.cs', R + 'Session/LookAwayRule.cs', R + 'OnTap/OnTapRule.cs'
SPOT = R + 'OnTap/OnTapSpotRule.cs'
# M3c (Lab L3f-L3h): the visitor's AR notices and the wall's welcome wait
ARST, WWR = R + 'Session/ArStateRule.cs', R + 'Session/WallWelcomeRule.cs'
COMP, ROUTE, ARC = R + 'OnTap/OnTapComposeRule.cs', R + 'OnTap/OnTapRouteRule.cs', R + 'OnTap/OnTapArcRule.cs'
FACE, IDLE, GUARD = R + 'OnTap/OnTapFacingRule.cs', R + 'OnTap/OnTapIdleRule.cs', R + 'WallLife/EffectGuardRule.cs'
# M3-0 (Lab L3b-L3e): the bunch, the ramp, the depth, the crop, the row and the exit; the composer's records
BUNCH, SCRIM, DEPTH = R + 'OnTap/OnTapBunchRule.cs', R + 'OnTap/OnTapScrimRule.cs', R + 'OnTap/OnTapDepthRule.cs'
PICT, ROW, EXIT = R + 'OnTap/OnTapPictureRule.cs', R + 'OnTap/OnTapRowRule.cs', R + 'OnTap/OnTapExitRule.cs'
CREC = 'Runtime/Records/OnTapComposeRecords.cs'
# The device tier's V mutations moved with DeviceTierRule to the M2 Services kit (_6.8 _compile_check/mutate.py, DT1-DT13), 2026-12-02
WLL, WLT, WLD = R + 'WallLife/WallLifeLookRule.cs', R + 'WallLife/WallLifeTriggerRule.cs', R + 'WallLife/WallLifeDirector.cs'
FREC = 'Runtime/Records/WallFaceRecords.cs'
# WC-W0 (the world container, 2026-12-06): the free-side solver, the band, size, turn, the ladder, the scale, the panel's state
WSP, SBR, WSZ = R + 'World/WorldSpotRule.cs', R + 'World/ScreenBandRule.cs', R + 'World/WorldSizeRule.cs'
WTR, WLD2, WSC = R + 'World/WallPanelTurnRule.cs', R + 'World/PriorityLadder.cs', R + 'World/ScreenScale.cs'
WREC = 'Runtime/Records/WorldRecords.cs'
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
    # K the composer (rewritten for Lab L3b-L3e, M3-0: Body first, no fallback chain, unused parts, the greyed options, the cascade)
    ('K1 LAB test15n: Line None loses its need', COMP, 'new TapPartDef("none", "None", "no line", "none", TapNeed.PartNot(Place, "the buttons on strings tie onto the line", "strings"))', 'new TapPartDef("none", "None", "no line", "none")'),
    ('K2 a width need never fails', COMP, 'return env.Get(n.Env) >= n.Min;', 'return true;'),
    ('K3 a not-in need ignored', COMP, 'return !(n.Not != null && n.Not.Contains(v) || n.In != null && !n.In.Contains(v));', 'return !(n.In != null && !n.In.Contains(v));'),
    ('K4 an in need ignored', COMP, 'return !(n.Not != null && n.Not.Contains(v) || n.In != null && !n.In.Contains(v));', 'return !(n.Not != null && n.Not.Contains(v));'),
    ('K5 the overrides ignored', COMP, 'string want = over != null && over.TryGetValue(part.Key, out o) && !string.IsNullOrEmpty(o) && o != FromRecipe ? o : own;', 'string want = own;'),
    ('K6 "recipe" read as an option', COMP, '&& o != FromRecipe ? o : own;', '? o : own;'),
    ('K7 an unknown key taken silently', COMP, 'warns.Add(new TapComposeWarning(part.Key, want, own, part.Name + ": no option " + want + ": using the recipe\'s " + (part.Def(own)?.Name ?? own)));', ''),
    ('K8 the body\'s uses ignored', COMP, 'if (!Uses(plan, part.Key, registry))\n                {', 'if (false)\n                {'),
    ('K9 a silent change', COMP, 'warns.Add(new TapComposeWarning(part.Key, want, got,', 'if (false) warns.Add(new TapComposeWarning(part.Key, want, got,'),
    ('K10 a yield skips the recipe\'s', COMP, 'string got = NeedFail(part.Def(own), plan, env) == null ? own : first.Key;', 'string got = first.Key;'),
    ('K11 the place\'s marker loses', COMP, 'if (!string.IsNullOrEmpty(placeTapMarker)) over[Marker] = placeTapMarker;', ''),
    ('K12 an unknown cell silent', COMP, 'else if (v.Unknown != "") over[part] = v.Unknown;', ''),
    ('K13 the Recipe cell ignored', COMP, 'ThemeCellRule.Resolve(RecipeDef, settings?.recipe, null, style, mode).Value', 'ThemeCellRule.Resolve(RecipeDef, null, null, style, mode).Value'),
    ('K14 Premium\'s default the Plaque', COMP, '["premium"] = "fan", ["playful"] = "balloon" }', '["premium"] = "plaque", ["playful"] = "balloon" }'),
    ('K15 the Marker part on any place', COMP, 'open && !docked && hasModelOrRegion && plan != null', 'open && !docked && plan != null'),
    ('K16 Reduce Motion keeps the entrance', COMP, 'form == EffectForm.Reduced ? "fade" : ', ''),
    ('K17 a recipe record changed', COMP, '"post", "direct", "look", "show", "inline", "flat", "wall", "swing", "sway")', '"post", "direct", "look", "show", "inline", "flat", "wall", "swing", "none")'),
    ('K18 nothing works and the part is used', COMP, 'plan[part.Key] = want;\n                    unused.Add(part.Key);', 'plan[part.Key] = want;'),
    ('K19 any need read as all', COMP, 'if (NeedOk(m, plan, env)) return true;\n                return false;', 'if (!NeedOk(m, plan, env)) return false;\n                return true;'),
    ('K20 a roles need ignored', COMP, 'return b == null || b.Value == n.Eq.Value;', 'return true;'),
    ('K21 an unknown roles flag fails', COMP, 'return b == null || b.Value == n.Eq.Value;', 'return b != null && b.Value == n.Eq.Value;'),
    ('K22 the grey counts the width', COMP, 'if (noEnv && n.Yields) continue;', ''),
    ('K23 the grey ignores the roles', CREC, 'public bool Yields => Env != null && Eq == null;', 'public bool Yields => Env != null;'),
    ('K24 an unknown body draws nothing', COMP, 'return b == null || b.Uses == null || b.Uses.Contains(part);', 'return b != null && b.Uses != null && b.Uses.Contains(part);'),
    ('K25 the cascade keeps a broken override', COMP, 'if (recipeOk) kept.Remove(part.Key);\n                else kept[part.Key] = to;', ''),
    ('K26 the cascade names nothing', COMP, 'changes.Add(new TapCascadeChange(part.Key, want, to));', ''),
    ('K27 the cascade keeps an unknown override', COMP, '&& part.Def(o) != null ? o : null;', '? o : null;'),
    ('K28 the level over the place', COMP, 'Recipe(placeTap) != null ? placeTap\n            : Recipe(levelTap) != null ? levelTap', 'Recipe(levelTap) != null ? levelTap\n            : Recipe(placeTap) != null ? placeTap'),
    ('K29 the balloon body yields again (L2b)', CREC, 'new TapPartDef(key, name, unityPath, cost, new TapNeed[0], uses, unused);', 'new TapPartDef(key, name, unityPath, cost, key == "balloon" ? new[] { TapNeed.PartIn("layers", "w", "single") } : new TapNeed[0], uses, unused);'),
    # B the bunch (tcpBunchFit, tcpTiesDraw, tcpTieAt)
    ('B1 the fan never narrowed', BUNCH, 'double step = n > 1 ? Math.Min(B.StepDeg, 2 * B.SpreadDeg / (n - 1)) : 0;', 'double step = n > 1 ? B.StepDeg : 0;'),
    ('B2 the outer strings as short as the inner', BUNCH, '(B.LenPt[0] + (B.LenPt[1] - B.LenPt[0]) * Math.Abs(u)) * bk', 'B.LenPt[0] * bk'),
    ('B3 the hand at the tie', BUNCH, 'ty + B.HandPt * bk - len * Math.Cos(th)', 'ty - len * Math.Cos(th)'),
    ('B4 a landscape band not held beside', BUNCH, 'bool held = balloon && land;', 'bool held = false;'),
    ('B5 the columns not staggered', BUNCH, '+ (i % 2 == 1 ? rb * 2.3 : 0), y0c + i * stc)', ', y0c + i * stc)'),
    ('B6 a panel\'s row not staggered', BUNCH, 'coreH + r + (i % 2 == 1 ? gap : 0)', 'coreH + r'),
    ('B7 the picture balloon on the other shoulder', BUNCH, 'balloon ? new SpotPoint(coreW * B.PicAt[0], coreH * B.PicAt[1])', 'balloon ? new SpotPoint(coreW * (1 - B.PicAt[0]), coreH * B.PicAt[1])'),
    ('B8 the hub not the Media balloon', BUNCH, 'if (buttons[i].Media) { hub = i; break; }', 'if (false) { hub = i; break; }'),
    ('B9 the kinds on the near side', BUNCH, 'double side = h.X >= tx ? 1 : -1', 'double side = h.X >= tx ? -1 : 1'),
    ('B10 a landscape bloom not farther', BUNCH, 'B.KindsRPt * (land ? B.LandRK : 1)', 'B.KindsRPt'),
    ('B11 large text blooms as normal', BUNCH, 'bigText ? B.BigFromDeg : B.KindsFromDeg', 'B.KindsFromDeg'),
    ('B12 nothing gives way', BUNCH, 'if (bigText && !land && balloon)', 'if (false)'),
    ('B13 the corner ignores the ball\'s offset', BUNCH, 'cen[i].X - it.BallX - it.BallW / 2', 'cen[i].X - it.BallW / 2'),
    ('B14 no room for the balloon\'s foot', BUNCH, 'coreH + (balloon ? 10 : 0)', 'coreH'),
    ('B15 a balloon\'s ties at the panel\'s points', BUNCH, 'balloon ? B.HandPt * (land ? B.LandK : 1) : ', ''),
    ('B16 past the string its far end', BUNCH, '            return points[0];\n', '            return points[points.Count - 1];\n'),
    # J the ramp (tcpRampTone, tcpScrimFit)
    ('J1 paper from the darkest quarter', SCRIM, 'var part = kind == "paper" ? by.Skip(by.Count - n) : by.Take(n);', 'var part = by.Take(n);'),
    ('J2 the tone from one sample', SCRIM, 'int n = Math.Max(1, (int)Math.Floor(by.Count / 4.0 + 0.5));', 'int n = 1;'),
    ('J3 paper not lightened', SCRIM, 'for (int i = 0; i < 3; i++) c[i] += (1 - c[i]) * t;', ''),
    ('J4 deep not darkened', SCRIM, 'for (int i = 0; i < 3; i++) c[i] *= k;', ''),
    ('J5 the target 4.5 without its margin', SCRIM, 'if (r.k >= K.Target) return', 'if (r.k >= 4.5) return'),
    ('J6 one ink only', SCRIM, 'foreach (var ink in inks)\n                    {', 'foreach (var ink in inks.Take(1))\n                    {'),
    ('J7 not met: the least alpha', SCRIM, 'return new TapScrim(K.Max, w.g, w.k, false);', 'return new TapScrim(K.Min, w.g, w.k, false);'),
    ('J8 the ramp linear', SCRIM, 'e = u * u * (3 - 2 * u);', 'e = u;'),
    ('J9 the ramp from the top', SCRIM, 'double ya = y0 * K.Start;', 'double ya = 0;'),
    ('J10 no foot', SCRIM, 'Math.Min(0.97, alpha + K.Foot)', 'alpha'),
    ('J11 the texture upside down', SCRIM, 'double y = (i + 0.5) / n * extent;', 'double y = (n - i - 0.5) / n * extent;'),
    ('J12 the contrast without its flare', SCRIM, '(Math.Max(l1, l2) + 0.05) / (Math.Min(l1, l2) + 0.05)', '(Math.Max(l1, l2) + 0.05) / (Math.Min(l1, l2) + 0.01)'),
    # M the depth (tapDepth)
    ('M1 the lift not capped at 10 cm', DEPTH, 'Math.Min(OnTapDecl.LiftCm, OnTapDecl.LiftMaxCm)', 'OnTapDecl.LiftMaxCm'),
    ('M2 a refit lowers nothing', DEPTH, 'z *= RefitK;', 'z *= 1;'),
    ('M3 six refits', DEPTH, 'i < MaxRefits && z > 0.5', 'i < 6 && z > 0.5'),
    ('M4 the layered picture on the front plane', DEPTH, 'layered ? z * K.Pic : z', 'z'),
    ('M5 the line meets the front plane', DEPTH, 'z * (layered ? K.Words : 1)', 'z'),
    ('M6 a layered float leans', DEPTH, 'lean = layered ? 0 : Math.Max(', 'lean = Math.Max('),
    ('M7 a hinged float leans', DEPTH, 'if (facing.HingeDeg != 0) lean = 0;', ''),
    ('M8 the lean not clamped', DEPTH, 'Math.Max(-leanMaxDeg, Math.Min(leanMaxDeg, lean))', 'lean'),
    # N the picture's crop (tapPictureCrop)
    ('N1 the crop not grown', PICT, 'public const double Grow = 1.36;', 'public const double Grow = 1;'),
    # N2: either floor implies the other (cw >= bh * k >= frameW * 0.4 * 1.36), so the floor itself is mutated, not one axis's
    ('N2 a big frame blows the picture up', PICT, 'public const double UnitsPerPx = 0.4;', 'public const double UnitsPerPx = 0;'),
    ('N3 the crop leaves the picture', PICT, 'Math.Max(0, Math.Min(planeW - cw, cx - cw / 2))', 'cx - cw / 2'),
    ('N4 a wide crop stretched', PICT, 'cw = planeW;\n                ch = cw / k;', 'cw = planeW;'),
    # V the kept spot (tapClampFlat, tapSpotKeep)
    ('V1 the front clamp off', SPOT, 'double x = Math.Max(band.X0, Math.Min(band.X1 - b.W, b.X))', 'double x = b.X'),
    ('V2 a box wider than the band not centred', SPOT, 'if (sb.W > band.X1 - band.X0) dx = (band.X0 + band.X1) / 2 - (sb.X + sb.W / 2);', 'if (false) dx = 0;'),
    ('V3 the move not taken back onto the wall', SPOT, 'var u = unproject(new SpotPoint(c.X + mv.dx, c.Y + mv.dy));', 'var u = new SpotPoint(c.X + mv.dx, c.Y + mv.dy);'),
    ('V4 behind the phone stays on the wall', SPOT, 'if (sb == null) return new TapClamp(cur, false, true);', 'if (sb == null) return new TapClamp(cur, true, true);'),
    ('V5 the kept offset ignores the anchor', SPOT, 'offset.X + oldAnchor.X - newAnchor.X, offset.Y + oldAnchor.Y - newAnchor.Y', 'offset.X, offset.Y'),
    ('V6 a far solved spot taken', SPOT, ') < KeepNearPx;', ') < 1e9;'),
    ('V7 the slide linear', SPOT, 'e = 1 - Math.Pow(1 - k, 3);', 'e = k;'),
    # X the row and the exit (tcpFit, tapExit, tcpOut)
    ('X1 no slack on the row', ROW, 'rowW <= clientW + 1 ? TapRowFit.Normal', 'rowW <= clientW ? TapRowFit.Normal'),
    ('X2 the row never wraps', ROW, 'tightW <= clientW + 1 ? TapRowFit.Tight : TapRowFit.Wrap', 'TapRowFit.Tight'),
    ('X3 no floor on the clear picture', ROW, 'Math.Max((decl ?? OnTapDecl.Ramp).MinClearPt, marginPt - over)', 'marginPt - over'),
    ('X4 the band not over the fit scale', ROW, 'floatH - bandH / FitScale', 'floatH - bandH'),
    ('X5 a landscape piece gives up its picture', ROW, 'if (!bleed || landscape) return marginPt;', 'if (!bleed) return marginPt;'),
    ('X6 the exit halfway back', EXIT, 'public const double Share = 0.3;', 'public const double Share = 0.5;'),
    ('X7 Reduce Motion plays the exit', EXIT, 'buttonAction || reduceMotion ||', 'buttonAction ||'),
    ('X8 no float still animates', EXIT, '|| !hasFloat;', ';'),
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
    # The visitor's AR notices (ar-states.js, rounds L3f-L3g) and the wall's welcome wait (wall-welcome.js wlReady)
    ('AS1 LAB: Wall found never plays', ARST, 'if (Math.Round((nowS - mem.LockAtS) * 1000, 6) < rules.LockMs) return ArNotice.Found;', 'if (false) return ArNotice.Found;'),
    ('AS2 LAB: every return to tracking is a lock', ARST, 'bool lock_ = dev == ArDevice.Tracking && (prev.Dev == ArDevice.Finding || prev.Dev == ArDevice.NoWall || prev.Dev == ArDevice.Reloc);', 'bool lock_ = dev == ArDevice.Tracking;'),
    ('AS3 LAB L3g: no camera yet is not a notice', ARST, 'if (!inp.CamAllowed) return ArNotice.NoCam;', ''),
    ('AS4 a phone without AR shows the device', ARST, 'if (inp.NoAr) return ArNotice.Flat;', ''),
    ('AS5 a step back is never shown', ARST, 'if (inp.Close) return ArNotice.Close;', ''),
    ('AS6 pointed away is nothing', ARST, 'return inp.WallAway ? ArNotice.Away : ArNotice.None;', 'return ArNotice.None;'),
    ('AS7 the camera off is ignored', ARST, 'if (mem.Dev == ArDevice.CamOff) return ArNotice.CamOff;', ''),
    ('AS8 another screen shows the notice', ARST, 'if (!inp.CameraScreen) return ArNotice.None;', ''),
    ('AS9 LAB: Too far shows the markers', ARST, 'n == ArNotice.Finding || n == ArNotice.Far ||', 'n == ArNotice.Finding ||'),
    ('AS10 LAB: a lost wall keeps its markers', ARST, '(n == ArNotice.NoWall && forS >= rules.LostFadeS)', '(false)'),
    ('AS11 LAB: finding it again is not ghosted', ARST, 'return n == ArNotice.Reloc ? ArContent.Ghost : ArContent.Shown;', 'return ArContent.Shown;'),
    ('AS12 LAB: the words ignore their delay', ARST, 'if (d.Words == ArWords.After && forS < DelayS(d.After, rules)) return none;', ''),
    ('AS13 the hints switch silences the camera off', ARST, 'if (n != ArNotice.CamOff && !hintsOn) return none;', 'if (!hintsOn) return none;'),
    ('AS14 a second mark over the camera panel', ARST, 'if (n == ArNotice.NoCam && pagesOpen) return none;', ''),
    ('AS15 LAB L3g: any answer starts the session', ARST, '(trigger == ArStartTrigger.Allow || trigger == ArStartTrigger.SettingsBack) && camAllowed && !noAr;', 'trigger != ArStartTrigger.TurnOn && !noAr;'),
    ('AS16 the session starts on a phone without AR', ARST, '&& camAllowed && !noAr;', '&& camAllowed;'),
    ('AS17 the lock before 1.8 s', ARST, 'Math.Round((nowS - mem.SinceS) * 1000, 6) < rules.StartMs) return mem;', 'Math.Round((nowS - mem.SinceS) * 1000, 6) < 0) return mem;'),
    ('AS18 the start timer overrides the device', ARST, 'if (mem.Dev != ArDevice.Finding || Math.Round', 'if (Math.Round'),
    ('AS19 too few features alone is Too far', ARST, 'reason == LimitedReason.InsufficientFeatures && planeFar ? ArDevice.Far', 'reason == LimitedReason.InsufficientFeatures ? ArDevice.Far'),
    ('AS20 the background is tracking', ARST, 'case ArSessionState.Background: return ArDevice.Reloc;', 'case ArSessionState.Background: return ArDevice.Tracking;'),
    ('AS21 the camera gone is outranked', ARST, 'if (cameraUnavailable) return ArDevice.CamOff;', ''),
    ('AS22 the pointed-away hint holds unprompted', ARST, 'n != ArNotice.None && n != ArNotice.Away && n != ArNotice.Flat && Hinting(h)', 'n != ArNotice.None && Hinting(h)'),
    ('AS23 the flat wall has no floor', ARST, 'rules.FlatMin * screenH / (wallH * c)', '0 * screenH / (wallH * c)'),
    ('AS24 every frame restarts the time in the state', ARST, 'if (dev == prev.Dev && !restart) return prev;', ''),
    ('AS25 a second start does not restart', ARST, 'Report(mem, ArDevice.Finding, nowS, true)', 'Report(mem, ArDevice.Finding, nowS)'),
    ('AS26 the camera off is not a warning', ARST, 'Action = "ar_camoff_on", Tone = ArTone.Warn, ', 'Action = "ar_camoff_on", '),
    ('AS27 Limited with no reason is Too dark', ARST, ': ArDevice.Fast;\n                default', ': ArDevice.Dark;\n                default'),
    ('WW1 the welcome ignores Wall found', WWR, 'f.Notice == ArNotice.Finding || f.Notice == ArNotice.Found || f.Notice == ArNotice.Reloc', 'f.Notice == ArNotice.Finding || f.Notice == ArNotice.Reloc'),
    ('WW2 the welcome ignores Finding the wall', WWR, 'f.Notice == ArNotice.Finding || f.Notice == ArNotice.Found || f.Notice == ArNotice.Reloc', 'f.Notice == ArNotice.Found || f.Notice == ArNotice.Reloc'),
    ('WW3 the welcome ignores Finding it again', WWR, 'f.Notice == ArNotice.Finding || f.Notice == ArNotice.Found || f.Notice == ArNotice.Reloc', 'f.Notice == ArNotice.Finding || f.Notice == ArNotice.Found'),
    ('WW4 the welcome waits for the flat wall', WWR, 'f.Notice == ArNotice.Found || f.Notice == ArNotice.Reloc) return', 'f.Notice == ArNotice.Found || f.Notice == ArNotice.Reloc || f.Notice == ArNotice.NoCam) return'),
    ('WW5 the welcome over the first pages', WWR, 'if (f.FirstPagesOpen) return "the first pages are open";', ''),
    ('WW6 the welcome with the wall out of view', WWR, 'if (f.WallAway) return "the wall is out of view";', ''),
    ('WW7 the wake ignores Reduce Motion', WWR, 'motionPlays ? WakeS : WakeReducedS', 'WakeS'),
    ('WW8 the welcome over a route offer', WWR, 'if (f.OfferShown) return "a route\'s offer shows";', ''),
    ('WD1 the side is always the first that fits', WSP, 'if (best == null || sc > best.Score) best = new WorldSpot', 'if (best == null) best = new WorldSpot'),
    ('WD2 the solver blind to obstacles', WSP, 'if (obstacles.Any(r => Hit(b, r, gap))) continue;', ''),
    ('WD3 the band without the bar', SBR, 'else bot = Math.Min(bot, bb.T - gap);', 'else { }'),
    ('WD4 a rail is a bar at the foot', SBR, 'if (bb.H > bb.W) right = Math.Min(right, bb.L - gap);', 'if (false) right = 0;'),
    ('WD5 every control bounds the band', SBR, 'if (c.T + c.H > screenH * LowShare) bot', 'if (true) bot'),
    ('WD6 the band may invert', SBR, 'bot = Math.Max(top, bot);', ''),
    ('WD7 a hidden row takes room', SBR, 'if (b.H > 0) top = Math.Max', 'if (true) top = Math.Max'),
    ("WD8 the notch's insets unseen", SBR, 'double top = margin + insets.Top,', 'double top = margin,'),
    ('WD9 the size without a maximum', WSZ, 'if (c.Max.HasValue) px = Math.Min(px, c.Max.Value.Px(screenW));', ''),
    ('WD10 the size without a minimum', WSZ, 'if (c.Min.HasValue) px = Math.Max(px, c.Min.Value.Px(screenW));', ''),
    ('WD11 a percent read as px', WREC, 'Unit == WorldUnit.Percent ? Value / 100 * screenW : Value;', 'Value;'),
    ('WD12 the distance may be zero', WSZ, 'Math.Max(0.05, d)', 'd'),
    ('WD13 the turn without a cap', WTR, 'return Math.Max(-c, Math.Min(c, yaw));', 'return yaw;'),
    ('WD14 the seen angle added', WTR, 'public static double Seen(double yaw, double turn) => yaw - turn;', 'public static double Seen(double yaw, double turn) => yaw + turn;'),
    ('WD15 the ladder upside down', WLD2, 'return i >= 0 && j >= 0 && i > j;', 'return i >= 0 && j >= 0 && i < j;'),
    ('WD16 a tie gives way', WLD2, 'rankA > rankB ? -1 : rankA < rankB ? 1 : 0;', 'rankA >= rankB ? -1 : 1;'),
    ('WD17 the sticky side not kept', WSP, '(k == prev ? StickyBonus : 0)', '0'),
    ('WD18 boxes touch with no gap', WSP, 'a.X < b.X + b.W + g && b.X < a.X + a.W + g && a.Y < b.Y + b.H + g && b.Y < a.Y + a.H + g;', 'a.X < b.X + b.W && b.X < a.X + a.W && a.Y < b.Y + b.H && b.Y < a.Y + a.H;'),
    ('WD19 a corner behind the camera is fine', WSP, 'if (s.Behind || s.X < band.X0', 'if (s.X < band.X0'),
    ('WD20 the inset unseen', WSP, 'var bd = look.Inset != 0 ?', 'var bd = false ?'),
    ('WD21 Near takes none', WSP, 'if (dn < nearest)', 'if (dn > nearest)'),
    ("WD22 a candidate's own obstacles unseen", WSP, 'if (own != null && own(b, k).Any(r => Hit(b, r, gap))) continue;', ''),
    ('WD23 the tag place unseen', WSP, 'look.Place == SpotPlace.Above && !k.Contains("t") || ', ''),
    ('WD24 no reach reads as none', WSC, '(lineCm.HasValue && lineCm.Value > 0 ? lineCm.Value : DefaultReachCm)', '(lineCm ?? 0)'),
    ('WD25 the line wider than 6', WSC, 'Math.Min(LineMaxPx, cm * pxPerCm)', 'cm * pxPerCm'),
    ('WD26 the marker without its minimum', WREC, 'new WorldLimit(44, WorldUnit.Px), null, WorldHide.Hide),', 'null, null, WorldHide.Hide),'),
    ('WD27 a pinch alone is not a move', WREC, ' || Math.Abs(Zoom - 1) > 0.005;', ';'),
    ("WD28 the panel's ceiling 45 %", WREC, 'new WorldLimit(60, WorldUnit.Percent), WorldHide.Hide, 60)', 'new WorldLimit(45, WorldUnit.Percent), WorldHide.Hide, 60)'),
]


FIX = next((a.split('=', 1)[1] for a in sys.argv[3:] if a.startswith('--fixtures=')), '')


def run(kit, out):
    env = dict(os.environ, KIT_FIXTURES=FIX)
    p = subprocess.run([shutil.which('bash'), os.path.join(kit, '_compile_check', 'build_and_run.sh'), out], capture_output=True, text=True, env=env)
    return p.returncode, (p.stdout + p.stderr).splitlines()


only = [a for a in sys.argv[3:] if a != '--check' and not a.startswith('--fixtures=')]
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
