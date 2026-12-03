using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Wall
{
    // What the visitor sees of the AR session (the Lab's src/world/ar-states.js, rounds L3f and L3g; README §9). ArSessionRule keeps the
    // wall's session (six states, the timers of lost and walked off); this rule is the layer over it: one notice at a time (words under
    // the search, one quiet mark, or none), the scan frame under the chrome and what the markers do, for the twelve things the visitor
    // can meet. The host (WallArSessionHost) asks, each frame, `Now` with the session's report and `Hint` / `Content` of that notice.
    //   Finding the wall (Localising) .... corners breathe in the middle, no marker; words after 3 s
    //   Wall found (the lock) ............ visual only, 700 ms, the markers fade in; after Finding, Lost or Relocalising
    //   Pointed away (Tracking) .......... the wall off the screen: words and the mini-map at once
    //   Too dark, Moving fast, Too far ... Limited by the device's reason: one line each at once (Too far hides the markers)
    //   Too close ........................ Standing spots' own pill: no AR words over it
    //   Lost the wall .................... the markers stay 1 s, then fade; the words then
    //   Finding it again (Relocalising) .. the corners where the wall was, the markers ghosted; words after 4 s
    //   A phone without AR ............... the flat wall, one quiet mark "AR is off"
    //   The camera off mid-visit ......... the flat wall, the words and Turn on
    //   No camera yet .................... the camera not on (Continue without camera, or refused): the flat wall, a mark and Turn on
    // The session starts only at the camera's Allow (or back from Settings with it allowed): Continue without camera, refused and the
    // panel again never start it (`StartsAt`). Everything but the drawing is here; the Lab's AR menu (its stand-in for the device) is not.
    public static class ArStateRule
    {
        public static readonly IReadOnlyList<ArStateDef> Defs = new List<ArStateDef>
        {
            new ArStateDef { Notice = ArNotice.Finding, Key = "finding", Name = "Finding the wall", Words = ArWords.After, After = ArDelay.FindWordsS, Visual = ArVisual.Scan, Markers = "hidden",
                Icon = "scan", Title = "ar_find", Line = "ar_find_line", Unity = "Localising",
                Trigger = "the session's first lock is still looked for: Localising, or just started at the camera's Allow", Exit = "the first lock: Wall found" },
            new ArStateDef { Notice = ArNotice.Found, Key = "found", Name = "Wall found", Words = ArWords.None, Visual = ArVisual.Lock, Markers = "fade in",
                Unity = "the lock (Localising or Relocalising → Tracking)",
                Trigger = "the device reports Tracking after Finding, Lost or Relocalising", Exit = "700 ms later" },
            new ArStateDef { Notice = ArNotice.Away, Key = "away", Name = "Pointed away", Words = ArWords.Now, Visual = ArVisual.None, Markers = "off the screen",
                Icon = "scan", Title = "main_hint", Line = "main_hint_line", Unity = "Tracking · LookAwayRule Away",
                Trigger = "tracking, the wall off the screen (App › Main AR screen › hints on)", Exit = "the wall back in view" },
            new ArStateDef { Notice = ArNotice.Dark, Key = "dark", Name = "Too dark", Words = ArWords.Now, Visual = ArVisual.None, Markers = "shown",
                Icon = "sun", Title = "ar_dark", Line = "ar_dark_line", Unity = "Limited · InsufficientLight",
                Trigger = "Limited, the device sees too little light", Exit = "the device tracks again" },
            new ArStateDef { Notice = ArNotice.Fast, Key = "fast", Name = "Moving fast", Words = ArWords.Now, Visual = ArVisual.None, Markers = "shown",
                Icon = "wave", Title = "ar_fast", Line = "ar_fast_line", Unity = "Limited · ExcessiveMotion",
                Trigger = "Limited, the phone moves too fast (any other Limited reason too)", Exit = "the device tracks again" },
            new ArStateDef { Notice = ArNotice.Far, Key = "far", Name = "Too far", Words = ArWords.Now, Visual = ArVisual.None, Markers = "hidden",
                Icon = "frame", Title = "ar_far", Line = "ar_far_line", Unity = "Limited · InsufficientFeatures, the wall's plane past its reach",
                Trigger = "Limited for too few features while the wall's plane is past its reach", Exit = "the device tracks again" },
            new ArStateDef { Notice = ArNotice.Close, Key = "close", Name = "Too close", Words = ArWords.Owner, Visual = ArVisual.None, Markers = "shown", Unity = "StandingSpotRule (safety)",
                Trigger = "Standing spots' A step back shows (safety)", Exit = "the visitor steps back" },
            new ArStateDef { Notice = ArNotice.NoWall, Key = "nowall", Name = "Lost the wall", Words = ArWords.After, After = ArDelay.LostFadeS, Visual = ArVisual.None, Markers = "hidden after 1 s",
                Icon = "scan", Title = "main_hint", Line = "main_hint_line", Unity = "ArSessionState Lost, no reason known",
                Trigger = "the device lost tracking with no reason", Exit = "the device tracks again: Finding it again, then Wall found" },
            new ArStateDef { Notice = ArNotice.Reloc, Key = "reloc", Name = "Finding it again", Words = ArWords.After, After = ArDelay.AgainWordsS, Visual = ArVisual.Scan, Markers = "ghosted",
                Icon = "scan", Title = "ar_again", Line = "ar_again_line", Unity = "Relocalising",
                Trigger = "back from a pause, after Lost, or the camera turned on again", Exit = "the next lock: Wall found" },
            new ArStateDef { Notice = ArNotice.Flat, Key = "flat", Name = "A phone without AR", Words = ArWords.Mark, Visual = ArVisual.Flat, Markers = "shown",
                Icon = "grid", Title = "main_flat", Unity = "ARSession None / Unsupported",
                Trigger = "the phone cannot do AR (App › 1.3.4 › A phone without AR: The flat wall)", Exit = "none: the flat wall is the visit" },
            new ArStateDef { Notice = ArNotice.CamOff, Key = "camoff", Name = "The camera off", Words = ArWords.Now, Visual = ArVisual.Flat, Markers = "shown",
                Icon = "camera", Title = "ar_camoff", Line = "ar_camoff_line", Action = "ar_camoff_on", Tone = ArTone.Warn, Unity = "CameraUnavailable, permission revoked",
                Trigger = "the camera stopped mid-visit (another app took it, or its permission was turned off in the phone's settings)", Exit = "Turn on: Finding it again" },
            new ArStateDef { Notice = ArNotice.NoCam, Key = "nocam", Name = "No camera yet", Words = ArWords.Mark, Visual = ArVisual.Flat, Markers = "shown",
                Icon = "camera", Title = "ar_nocam", Action = "ar_nocam_on", Unity = "camera permission not granted: the session never started (FlatWallView)",
                Trigger = "Continue without camera, or refused at the camera's panel (App › 1.3.4 › Without the camera: The wall's photo)", Exit = "Turn on the camera: the panel again; its Allow starts the session" },
        };

        public static ArStateDef Def(ArNotice n) => Defs.FirstOrDefault(d => d.Notice == n);

        // the Lab's AR_STATES row as text (what the export compares)
        public static string Label(ArStateDef d) => string.Join("|", d.Key, d.Name,
            d.Words == ArWords.None ? "none" : d.Words == ArWords.After ? "after" : d.Words == ArWords.Now ? "now" : d.Words == ArWords.Mark ? "mark" : "its owner",
            d.After == ArDelay.FindWordsS ? "find_words_s" : d.After == ArDelay.LostFadeS ? "lost_fade_s" : d.After == ArDelay.AgainWordsS ? "again_words_s" : "",
            d.Visual == ArVisual.Scan ? "scan" : d.Visual == ArVisual.Lock ? "lock" : d.Visual == ArVisual.Flat ? "flat" : "none",
            d.Markers, d.Icon ?? "", d.Title ?? "", d.Line ?? "", d.Action ?? "", d.Unity);

        public static double DelayS(ArDelay d, ArStateRules rules) =>
            d == ArDelay.FindWordsS ? rules.FindWordsS : d == ArDelay.LostFadeS ? rules.LostFadeS : d == ArDelay.AgainWordsS ? rules.AgainWordsS : 0;

        // What the device reports, from the wall's session (ArSessionRule.Step's Next.State), the device's reason when it is Limited, the
        // camera and the plane's reach. Decided while porting: a Limited state with no reason the notices tell apart is Moving fast (its
        // line, "a little slower", is the kit's MoveSlowly); Too far needs both too few features and the plane past its reach; the
        // background is not seen, so it reads Relocalising (the step out of it is one)
        public static ArDevice DeviceOf(ArSessionState state, LimitedReason reason, bool cameraUnavailable, bool planeFar)
        {
            if (cameraUnavailable) return ArDevice.CamOff;
            switch (state)
            {
                case ArSessionState.Localising: return ArDevice.Finding;
                case ArSessionState.Lost: return ArDevice.NoWall;
                case ArSessionState.Relocalising:
                case ArSessionState.Background: return ArDevice.Reloc;
                case ArSessionState.Limited:
                    return reason == LimitedReason.InsufficientLight ? ArDevice.Dark
                        : reason == LimitedReason.InsufficientFeatures && planeFar ? ArDevice.Far
                        : ArDevice.Fast;
                default: return ArDevice.Tracking;
            }
        }

        // The device reports a state (the Lab's arSet). A lock after Finding, Lost or Relocalising plays Wall found; the time in the state
        // restarts. The host calls it each frame: the same state again changes nothing, unless `restart` (a session start)
        public static ArStateMemory Report(ArStateMemory prev, ArDevice dev, double nowS, bool restart = false)
        {
            prev = prev ?? new ArStateMemory();
            if (dev == prev.Dev && !restart) return prev;
            bool lock_ = dev == ArDevice.Tracking && (prev.Dev == ArDevice.Finding || prev.Dev == ArDevice.NoWall || prev.Dev == ArDevice.Reloc);
            return new ArStateMemory { Dev = dev, SinceS = nowS, LockAtS = lock_ ? nowS : prev.LockAtS };
        }

        // The notice now (the Lab's arNow; None = tracking, the wall in view). The order is the Lab's: no camera on this screen, then
        // the camera's permission, the camera off, no AR, the device's state, the lock's 700 ms, a step back, pointed away
        public static ArNotice Now(ArStateInput inp, ArStateMemory mem, double nowS, ArStateRules rules = null)
        {
            rules = rules ?? new ArStateRules();
            mem = mem ?? new ArStateMemory();
            if (!inp.CameraScreen) return ArNotice.None;
            if (!inp.CamAllowed) return ArNotice.NoCam;
            if (mem.Dev == ArDevice.CamOff) return ArNotice.CamOff;
            if (inp.NoAr) return ArNotice.Flat;
            switch (mem.Dev)
            {
                case ArDevice.Finding: return ArNotice.Finding;
                case ArDevice.Dark: return ArNotice.Dark;
                case ArDevice.Fast: return ArNotice.Fast;
                case ArDevice.Far: return ArNotice.Far;
                case ArDevice.NoWall: return ArNotice.NoWall;
                case ArDevice.Reloc: return ArNotice.Reloc;
            }
            if (Math.Round((nowS - mem.LockAtS) * 1000, 6) < rules.LockMs) return ArNotice.Found;
            if (inp.Close) return ArNotice.Close;
            return inp.WallAway ? ArNotice.Away : ArNotice.None;
        }

        // The wall's flat photo shows (no AR, the camera off, no camera yet)
        public static bool IsFlat(ArNotice n) => Def(n)?.Visual == ArVisual.Flat;

        // What the wall's content does for the notice, `forS` seconds into the device's state (the Lab's arContent): hidden while the wall
        // is looked for, too far, or lost past its fade; ghosted while it is found again. Not ArSessionStep.ContentShown, which cannot tell
        // Too far: markers read this one
        public static ArContent Content(ArNotice n, double forS, ArStateRules rules = null)
        {
            rules = rules ?? new ArStateRules();
            if (n == ArNotice.Finding || n == ArNotice.Far || (n == ArNotice.NoWall && forS >= rules.LostFadeS)) return ArContent.Hidden;
            return n == ArNotice.Reloc ? ArContent.Ghost : ArContent.Shown;
        }

        // The words or mark to show for the notice, `forS` seconds into the device's state (the Lab's arHintHtml). `hintsOn` is App ›
        // Main AR screen › hints on (the camera off always speaks); `pagesOpen` the first pages are open (their camera panel says it
        // already). A notice whose words belong to another rule (Too close) or that is visual only (Wall found) shows nothing here
        public static ArHint Hint(ArNotice n, double forS, bool hintsOn, bool pagesOpen, ArStateRules rules = null)
        {
            rules = rules ?? new ArStateRules();
            var none = new ArHint { Notice = n, Kind = ArHintKind.None };
            var d = Def(n);
            if (d == null || d.Words == ArWords.None || d.Words == ArWords.Owner) return none;
            if (d.Words == ArWords.Mark)
            {
                if (n == ArNotice.NoCam && pagesOpen) return none;
                return new ArHint { Notice = n, Kind = ArHintKind.Mark, Icon = d.Icon, Title = d.Title, Line = "", Action = d.Action ?? "", Tone = ArTone.Info };
            }
            if (n != ArNotice.CamOff && !hintsOn) return none;
            if (d.Words == ArWords.After && forS < DelayS(d.After, rules)) return none;
            return new ArHint { Notice = n, Kind = ArHintKind.Words, Icon = d.Icon, Title = d.Title, Line = d.Line, Action = d.Action ?? "", Tone = d.Tone, Wide = true };
        }

        // Words are over the wall now (Azu steps back, nothing unprompted starts: the Lab's arHinting; a mark is not words)
        public static bool Hinting(ArHint h) => h != null && h.Kind == ArHintKind.Words;

        // The unprompted manager holds back while the AR words show, the pointed-away hint and the flat mark excepted (the Lab's unprompted.busy)
        public static bool HoldsUnprompted(ArNotice n, ArHint h) => n != ArNotice.None && n != ArNotice.Away && n != ArNotice.Flat && Hinting(h);

        // Where the session starts: only the camera's Allow, or back from Settings with the camera allowed, and never on a phone without AR
        public static bool StartsAt(ArStartTrigger trigger, bool camAllowed, bool noAr) =>
            (trigger == ArStartTrigger.Allow || trigger == ArStartTrigger.SettingsBack) && camAllowed && !noAr;

        // The session starts (the Lab's arStartSession): Finding the wall; any other trigger leaves the memory as it is
        public static ArStateMemory Start(ArStateMemory mem, ArStartTrigger trigger, bool camAllowed, bool noAr, double nowS) =>
            StartsAt(trigger, camAllowed, noAr) ? Report(mem, ArDevice.Finding, nowS, true) : mem ?? new ArStateMemory();

        // With no device to lock (the Editor, the dev wall), Finding lasts StartMs and then the lock plays. On a device the tracker's own
        // lock ends Finding (ArSessionRule.Step), so a host with a device never calls this
        public static ArStateMemory FindingDone(ArStateMemory mem, double nowS, ArStateRules rules = null)
        {
            rules = rules ?? new ArStateRules();
            mem = mem ?? new ArStateMemory();
            if (mem.Dev != ArDevice.Finding || Math.Round((nowS - mem.SinceS) * 1000, 6) < rules.StartMs) return mem;
            return Report(mem, ArDevice.Tracking, nowS);
        }

        // The flat wall's whole-wall zoom (the Lab's arFitZoom): the wall fits the screen, never under FlatMin of the screen's height (a
        // long wall on a phone held upright would be a thin strip); the zoom runs from min(1, this) to FlatZoomMax
        public static double FitZoom(double screenW, double screenH, double wallW, double wallH, ArStateRules rules = null)
        {
            rules = rules ?? new ArStateRules();
            double c = Math.Max(screenW / wallW, screenH / wallH);
            return Math.Max(Math.Min(screenW / wallW, screenH / wallH) / c, rules.FlatMin * screenH / (wallH * c));
        }

        public const double FlatZoomMax = 3.2;
    }
}
