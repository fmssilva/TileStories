// U-AT5 look study: named family variants as theme cells and kit options, laid in memory; a harness owns its State (U-CL K10, no
// statics): the variant shown, its ground, the column style being built (its kit options over the app's) and the run's progress.
// Phase 1b adds bolder D/E variants; f17-f22 are U-CL A5's option sheets (DemoPagesGalleryTests.Prints_A5Options).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using TileStories.Services;

namespace TileStories.DevTools
{
    public static class ComponentGalleryStudy
    {
        public readonly struct Cell
        {
            public readonly string Style, Mode, Token, Value;
            public Cell(string style, string mode, string token, string value) { Style = style; Mode = mode; Token = token; Value = value; }
        }

        public sealed class Variant
        {
            public string Family, Key, Name, Page, Ground = "camera";
            public int[] Looks;
            public List<Cell> Cells = new();
            public Dictionary<string, string> Options = new();
        }

        public const string Glass = "glass", Balloons = "balloons", Light = "light", Dark = "dark", KnobCell = "knob:";
        public static readonly int[] PremiumLooks = { 0, 1 }, PlayfulLooks = { 2, 3 }, DarkLooks = { 1, 3 }, AllLooks = { 0, 1, 2, 3 };

        public sealed class State
        {
            public bool Plain { get; set; }
            public Variant Current { get; set; }
            public string Style { get; private set; } = Glass;
            public string Done { get; internal set; } = "";
            public bool Running { get; internal set; }

            public string Option(string key, string style, string fallback)
            {
                if (Current == null) return fallback;
                if (Current.Options.TryGetValue(key + "@" + style, out string own)) return own;
                return Current.Options.TryGetValue(key, out string all) ? all : fallback;
            }

            public string Opt(string key, string fallback) => Option(key, Style, fallback);

            public void UseOptions(string look) => Style = look == "playful" ? Balloons : Glass;

            public Dictionary<string, string> PartOptions() => new(ThemeController.PartOptions)
            {
                [KitOptions.Chevron.Name] = Opt("chevron", TsChevron.Looks[0]),
                [KitOptions.TitleWeight.Name] = Opt("title", TsTopBar.TitleWeights[0]),
                [KitOptions.ButtonShine.Name] = Opt("shine", KitOptions.ButtonShine.Default),
            };
        }

        private static Cell C(string style, string mode, string token, string value) => new(style, mode, token, value);

        private static Variant V(string family, string key, string name, string page, int[] looks, string ground, Cell[] cells, params (string k, string v)[] options)
        {
            var v = new Variant { Family = family, Key = key, Name = name, Page = page, Looks = looks, Ground = ground };
            v.Cells.AddRange(cells);
            foreach (var (k, val) in options) v.Options[k] = val;
            return v;
        }

        private static readonly Cell[] None = Array.Empty<Cell>();

        public static readonly List<Variant> Variants = new()
        {
            V("f1", "a", "Today", "item", PremiumLooks, "camera", None),
            V("f1", "b", "Denser + glow", "item", PremiumLooks, "camera", new[]
            {
                C(Glass, Light, "--ts-glass-panel", "#FBFAF7@0.90"), C(Glass, Light, "--ts-glass-bar", "#FBFAF7@0.80"),
                C(Glass, Dark, "--ts-glass-panel", "#1A1B1E@0.94"), C(Glass, Dark, "--ts-glass-bar", "#1A1B1E@0.90"),
                C(Glass, Light, "--ts-glass-volume", "inset 0 1px 0 rgba(255,255,255,1), inset 0 0 0 1px rgba(255,255,255,.6), inset 0 18px 20px -14px rgba(255,255,255,.45), inset 0 -16px 20px -10px rgba(20,17,13,.16)"),
                C(Glass, Dark, "--ts-glass-volume", "inset 0 1px 0 rgba(255,255,255,.55), inset 0 0 0 1px rgba(255,255,255,.18), inset 0 18px 20px -14px rgba(255,255,255,.14), inset 0 -16px 20px -10px rgba(0,0,0,.5)"),
            }),
            V("f1", "c", "Airy + bright rim", "item", PremiumLooks, "camera", new[]
            {
                C(Glass, Light, "--ts-glass-panel", "#FBFAF7@0.55"), C(Glass, Light, "--ts-glass-bar", "#FBFAF7@0.50"),
                C(Glass, Dark, "--ts-glass-panel", "#1A1B1E@0.66"), C(Glass, Dark, "--ts-glass-bar", "#1A1B1E@0.60"),
                C(Glass, Light, "--ts-glass-volume", "inset 0 2px 0 rgba(255,255,255,1), inset 0 0 0 1.5px rgba(255,255,255,.8), inset 0 24px 24px -16px rgba(255,255,255,.6), inset 0 -16px 20px -10px rgba(20,17,13,.12)"),
                C(Glass, Dark, "--ts-glass-volume", "inset 0 1.5px 0 rgba(255,255,255,.7), inset 0 0 0 1px rgba(255,255,255,.3), inset 0 22px 22px -14px rgba(255,255,255,.18), inset 0 -16px 20px -10px rgba(0,0,0,.45)"),
            }),

            V("f2", "a", "Today", "settings", PremiumLooks, "plain", None),
            V("f2", "b", "Soft, hugging", "settings", PremiumLooks, "plain", new[]
            {
                C(Glass, Light, "--ts-glass-drop", "0 0 0 1px rgba(20,17,13,.12), 0 2px 6px rgba(20,17,13,.12), 0 16px 32px -12px rgba(20,17,13,.30)"),
                C(Glass, Light, "--ts-well-drop", "0 2px 8px rgba(20,17,13,.18)"),
                C(Glass, Dark, "--ts-glass-drop", "0 0 0 1px rgba(255,255,255,.08), 0 2px 6px rgba(0,0,0,.45), 0 18px 36px -10px rgba(0,0,0,.65)"),
                C(Glass, Dark, "--ts-well-drop", "0 4px 14px rgba(0,0,0,.5)"),
            }),
            V("f2", "c", "Deep, layered", "settings", PremiumLooks, "plain", new[]
            {
                C(Glass, Light, "--ts-glass-drop", "0 0 0 1px rgba(20,17,13,.20), 0 4px 10px rgba(20,17,13,.22), 0 30px 60px -16px rgba(20,17,13,.55)"),
                C(Glass, Light, "--ts-well-drop", "0 6px 20px rgba(20,17,13,.38)"),
                C(Glass, Dark, "--ts-glass-drop", "0 0 0 1px rgba(0,0,0,.6), 0 4px 10px rgba(0,0,0,.55), 0 30px 60px -14px rgba(0,0,0,.8)"),
                C(Glass, Dark, "--ts-well-drop", "0 8px 28px rgba(0,0,0,.65)"),
            }),

            V("f3", "a", "Opaque (today)", "item", PlayfulLooks, "camera", None),
            V("f3", "b", "A touch of glass", "item", PlayfulLooks, "camera", new[]
            {
                C(Balloons, Light, "--ts-glass-panel", "#FFF8EC@0.88"), C(Balloons, Light, "--ts-glass-bar", "#FFF8EC@0.80"),
                C(Balloons, Dark, "--ts-glass-panel", "#262E6B@0.86"), C(Balloons, Dark, "--ts-glass-bar", "#262E6B@0.84"),
            }),
            V("f3", "c", "Clear glass", "item", PlayfulLooks, "camera", new[]
            {
                C(Balloons, Light, "--ts-glass-panel", "#FFF8EC@0.74"), C(Balloons, Light, "--ts-glass-bar", "#FFF8EC@0.66"),
                C(Balloons, Dark, "--ts-glass-panel", "#262E6B@0.74"), C(Balloons, Dark, "--ts-glass-bar", "#262E6B@0.66"),
            }),

            V("f4", "a", "Today", "gallery", AllLooks, "camera", None),
            V("f4", "b", "Wall shows a little", "gallery", AllLooks, "camera", new[]
            {
                C(Glass, Light, "--ts-glass-sheet", "#FBFAF7@0.70"), C(Glass, Dark, "--ts-glass-sheet", "#1A1B1E@0.80"),
                C(Balloons, Light, "--ts-glass-sheet", "#FFF8EC@0.82"), C(Balloons, Dark, "--ts-glass-sheet", "#182050@0.82"),
            }),
            V("f4", "c", "Wall shows through", "gallery", AllLooks, "camera", new[]
            {
                C(Glass, Light, "--ts-glass-sheet", "#FBFAF7@0.52"), C(Glass, Dark, "--ts-glass-sheet", "#1A1B1E@0.64"),
                C(Balloons, Light, "--ts-glass-sheet", "#FFF8EC@0.64"), C(Balloons, Dark, "--ts-glass-sheet", "#182050@0.64"),
            }),

            V("f5", "a", "Today", "item", AllLooks, "camera", None),
            V("f5", "b", "Clear glass", "item", AllLooks, "camera", new[]
            {
                C(Glass, Light, "--ts-button-glass", "#FFFFFF@0.30"), C(Glass, Light, "--ts-button-glass-edge", "#FFFFFF@0.80"),
                C(Glass, Dark, "--ts-button-glass", "#FFFFFF@0.12"), C(Glass, Dark, "--ts-button-glass-edge", "#FFFFFF@0.26"),
                C(Balloons, Light, "--ts-button-glass", "#FFF8EC@0.62"), C(Balloons, Dark, "--ts-button-glass", "#3B4279@0.62"),
            }),
            V("f5", "c", "Frosted", "item", AllLooks, "camera", new[]
            {
                C(Glass, Light, "--ts-button-glass", "#FBFAF7@0.90"), C(Glass, Light, "--ts-button-glass-edge", "#14110D@0.18"),
                C(Glass, Dark, "--ts-button-glass", "#2A2B30@0.90"), C(Glass, Dark, "--ts-button-glass-edge", "#FFFFFF@0.18"),
                C(Balloons, Light, "--ts-button-glass", "#F2E9E1@0.92"), C(Balloons, Dark, "--ts-button-glass", "#3B4279@0.88"),
            }),

            V("f6", "a", "Today", "guide", new[] { 3 }, "camera", None),
            V("f6", "b", "Softer line", "guide", new[] { 3 }, "camera", new[]
            {
                C(Balloons, Dark, "--ts-outline", "#FFF8EC@0.70"), C(Balloons, Dark, "--ts-button-glass", "#3B4279@0.80"),
            }),
            V("f6", "c", "Lavender line", "guide", new[] { 3 }, "camera", new[]
            {
                C(Balloons, Dark, "--ts-outline", "#C9C5E6"), C(Balloons, Dark, "--ts-button-glass", "#262E6B@0.75"),
            }),

            V("f7", "a", "Today", "settings", AllLooks, "plain", None),
            V("f7", "b", "Raised thumb", "settings", AllLooks, "plain", new[]
            {
                C(Glass, Light, "--ts-chosen-volume", "inset 0 1px 0 rgba(255,255,255,1)"), C(Glass, Light, "--ts-chosen-drop", "0 1px 2px rgba(20,17,13,.18), 0 4px 10px rgba(20,17,13,.16)"),
                C(Glass, Dark, "--ts-chosen-volume", "inset 0 1px 0 rgba(255,255,255,.35)"), C(Glass, Dark, "--ts-chosen-drop", "0 1px 2px rgba(0,0,0,.5), 0 4px 12px rgba(0,0,0,.45)"),
                C(Glass, Light, "--ts-control-edge", "#14110D@0.10"), C(Glass, Dark, "--ts-control-edge", "#FFFFFF@0.10"),
            }),
            V("f7", "c", "Glow thumb", "settings", AllLooks, "plain", new[]
            {
                C(Glass, Light, "--ts-chosen-volume", "inset 0 1px 0 rgba(255,255,255,1)"), C(Glass, Light, "--ts-chosen-drop", "0 0 0 1px rgba(30,58,138,.25), 0 4px 14px rgba(30,58,138,.28)"),
                C(Glass, Dark, "--ts-chosen-volume", "inset 0 1px 0 rgba(255,255,255,.35)"), C(Glass, Dark, "--ts-chosen-drop", "0 0 0 1px rgba(242,181,68,.35), 0 4px 16px rgba(242,181,68,.30)"),
                C(Glass, Light, "--ts-control-edge", "#14110D@0.06"), C(Glass, Dark, "--ts-control-edge", "#FFFFFF@0.06"),
            }),

            V("f8", "a", "Today", "settings", DarkLooks, "plain", None),
            V("f8", "b", "Three steps", "settings", DarkLooks, "plain", new[]
            {
                C(Glass, Dark, "--ts-bg", "#0E0D0B"), C(Glass, Dark, "--ts-glass-panel", "#23211E@0.92"), C(Glass, Dark, "--ts-sheet-open", "#2E2B27"), C(Glass, Dark, "--ts-glass-over-edge", "#FFFFFF@0.14"),
                C(Balloons, Dark, "--ts-bg", "#0C1233"), C(Balloons, Dark, "--ts-glass-panel", "#1F2860@0.94"), C(Balloons, Dark, "--ts-sheet-open", "#2B3578"),
            }),
            V("f8", "c", "Bold steps + rim", "settings", DarkLooks, "plain", new[]
            {
                C(Glass, Dark, "--ts-bg", "#0A0908"), C(Glass, Dark, "--ts-glass-panel", "#2A2723@0.94"), C(Glass, Dark, "--ts-sheet-open", "#3A3631"), C(Glass, Dark, "--ts-glass-over-edge", "#FFFFFF@0.22"),
                C(Balloons, Dark, "--ts-bg", "#090E2A"), C(Balloons, Dark, "--ts-glass-panel", "#252F70@0.96"), C(Balloons, Dark, "--ts-sheet-open", "#33408C"),
            }),

            V("f9", "a", "Today", "guide", AllLooks, "camera", None),
            V("f9", "b", "Soft edges, lifted", "guide", AllLooks, "camera", new[]
            {
                C(Glass, Light, "--ts-control-edge", "#14110D@0.08"), C(Glass, Dark, "--ts-control-edge", "#FFFFFF@0.08"),
                C(Glass, Light, "--ts-raised-drop", "0 1px 2px rgba(20,17,13,.18), 0 6px 14px rgba(20,17,13,.18)"),
                C(Glass, Dark, "--ts-raised-drop", "0 1px 2px rgba(0,0,0,.5), 0 6px 16px rgba(0,0,0,.45)"),
            }),
            V("f9", "c", "No edges, deep lift", "guide", AllLooks, "camera", new[]
            {
                C(Glass, Light, "--ts-control-edge", "#14110D@0.0"), C(Glass, Dark, "--ts-control-edge", "#FFFFFF@0.0"),
                C(Glass, Light, "--ts-raised-drop", "0 2px 4px rgba(20,17,13,.20), 0 10px 22px rgba(20,17,13,.24)"),
                C(Glass, Dark, "--ts-raised-drop", "0 2px 4px rgba(0,0,0,.55), 0 10px 24px rgba(0,0,0,.55)"),
            }),

            V("f2", "d", "Floating", "settings", AllLooks, "plain", new[]
            {
                C(Glass, Light, "--ts-glass-drop", "0 0 0 1px rgba(20,17,13,.30), 0 6px 12px rgba(20,17,13,.28), 0 36px 64px -8px rgba(20,17,13,.70)"),
                C(Glass, Light, "--ts-well-drop", "0 2px 4px rgba(20,17,13,.30), 0 10px 28px rgba(20,17,13,.50)"),
                C(Glass, Dark, "--ts-glass-drop", "0 0 0 1px rgba(255,255,255,.16), 0 8px 16px rgba(0,0,0,.8), 0 40px 72px -8px rgba(0,0,0,.95)"),
                C(Glass, Dark, "--ts-well-drop", "0 0 0 1px rgba(255,255,255,.12), 0 12px 32px rgba(0,0,0,.85)"),
                C(Balloons, Light, "--ts-glass-drop", "0 6px 0 rgba(14,36,102,.22), 0 18px 32px -6px rgba(14,36,102,.35)"),
                C(Balloons, Dark, "--ts-glass-drop", "0 6px 0 rgba(4,6,26,.9), 0 20px 36px -6px rgba(0,0,0,.7)"),
            }),
            V("f2", "e", "Stacked plates", "settings", AllLooks, "plain", new[]
            {
                C(Glass, Light, "--ts-glass-drop", "0 0 0 1.5px rgba(20,17,13,.45), 0 2px 0 rgba(20,17,13,.30), 0 14px 24px -6px rgba(20,17,13,.55), 0 48px 80px -16px rgba(20,17,13,.45)"),
                C(Glass, Light, "--ts-well-drop", "0 0 0 1px rgba(20,17,13,.20), 0 4px 0 rgba(20,17,13,.18), 0 12px 24px rgba(20,17,13,.40)"),
                C(Glass, Dark, "--ts-glass-drop", "0 0 0 1.5px rgba(255,255,255,.22), 0 0 32px 2px rgba(255,236,200,.10), 0 24px 48px rgba(0,0,0,.95)"),
                C(Glass, Dark, "--ts-well-drop", "0 0 0 1px rgba(255,255,255,.18), 0 0 20px rgba(255,236,200,.08)"),
                C(Balloons, Light, "--ts-glass-drop", "0 10px 0 rgba(14,36,102,.32), 0 28px 44px -8px rgba(14,36,102,.45)"),
                C(Balloons, Dark, "--ts-glass-drop", "0 10px 0 rgba(4,6,26,1), 0 28px 48px -8px rgba(0,0,0,.85)"),
            }),

            V("f6", "d", "Soft cream, see-through face", "guide", new[] { 3 }, "camera", new[]
            {
                C(Balloons, Dark, "--ts-outline", "#FFF8EC@0.55"), C(Balloons, Dark, "--ts-button-glass", "#262E6B@0.66"),
            }),

            V("f7", "d", "Raised thumbs, sunk tracks", "settings", AllLooks, "plain", new[]
            {
                C(Glass, Light, "--ts-chosen-volume", "inset 0 1px 0 rgba(255,255,255,1), inset 0 -2px 3px rgba(20,17,13,.10)"),
                C(Glass, Light, "--ts-chosen-drop", "0 1px 2px rgba(20,17,13,.30), 0 6px 14px rgba(20,17,13,.28)"),
                C(Glass, Light, "--ts-knob-volume", "inset 0 1px 0 rgba(255,255,255,1)"),
                C(Glass, Light, "--ts-knob-drop", "0 1px 2px rgba(20,17,13,.35), 0 4px 10px rgba(20,17,13,.30)"),
                C(Glass, Light, "--ts-track-volume", "inset 0 2px 4px rgba(20,17,13,.22), inset 0 -1px 0 rgba(255,255,255,.8)"),
                C(Glass, Light, "--ts-control-edge", "#14110D@0.06"),
                C(Glass, Dark, "--ts-chosen-volume", "inset 0 1px 0 rgba(255,255,255,.45)"),
                C(Glass, Dark, "--ts-chosen-drop", "0 2px 4px rgba(0,0,0,.7), 0 8px 18px rgba(0,0,0,.6)"),
                C(Glass, Dark, "--ts-knob-volume", "inset 0 1px 0 rgba(255,255,255,.45)"),
                C(Glass, Dark, "--ts-knob-drop", "0 2px 4px rgba(0,0,0,.7), 0 6px 14px rgba(0,0,0,.6)"),
                C(Glass, Dark, "--ts-track-volume", "inset 0 2px 5px rgba(0,0,0,.7), inset 0 -1px 0 rgba(255,255,255,.10)"),
                C(Balloons, Light, "--ts-track-volume", "inset 0 3px 0 rgba(14,36,102,.16), inset 0 3px 6px rgba(14,36,102,.28)"),
                C(Balloons, Light, "--ts-knob-drop", "0 3px 0 rgba(14,36,102,.9), 0 6px 10px rgba(14,36,102,.25)"), C(Balloons, Light, "--ts-chosen-drop", "0 3px 0 rgba(14,36,102,.9), 0 6px 10px rgba(14,36,102,.25)"),
                C(Balloons, Dark, "--ts-track-volume", "inset 0 3px 0 rgba(0,0,0,.35), inset 0 3px 7px rgba(0,0,0,.6)"),
                C(Balloons, Dark, "--ts-knob-drop", "0 3px 0 rgba(6,10,34,1), 0 6px 12px rgba(0,0,0,.5)"), C(Balloons, Dark, "--ts-chosen-drop", "0 3px 0 rgba(6,10,34,1), 0 6px 12px rgba(0,0,0,.5)"),
            }),
            V("f7", "e", "Deep wells, no lines", "settings", AllLooks, "plain", new[]
            {
                C(Glass, Light, "--ts-chosen-volume", "inset 0 2px 0 rgba(255,255,255,1), inset 0 -3px 6px rgba(20,17,13,.12)"),
                C(Glass, Light, "--ts-chosen-drop", "0 0 0 1px rgba(20,17,13,.08), 0 2px 3px rgba(20,17,13,.35), 0 10px 22px rgba(20,17,13,.35)"),
                C(Glass, Light, "--ts-knob-volume", "inset 0 2px 0 rgba(255,255,255,1)"),
                C(Glass, Light, "--ts-knob-drop", "0 2px 3px rgba(20,17,13,.40), 0 8px 18px rgba(20,17,13,.35)"),
                C(Glass, Light, "--ts-track-volume", "inset 0 3px 6px rgba(20,17,13,.32), inset 0 -1px 0 rgba(255,255,255,1)"),
                C(Glass, Light, "--ts-control-edge", "#14110D@0.0"),
                C(Glass, Dark, "--ts-chosen-volume", "inset 0 1px 0 rgba(255,255,255,.5)"),
                C(Glass, Dark, "--ts-chosen-drop", "0 0 0 1px rgba(242,181,68,.45), 0 0 18px rgba(242,181,68,.35), 0 6px 14px rgba(0,0,0,.7)"),
                C(Glass, Dark, "--ts-knob-volume", "inset 0 1px 0 rgba(255,255,255,.5)"),
                C(Glass, Dark, "--ts-knob-drop", "0 0 14px rgba(242,181,68,.30), 0 4px 10px rgba(0,0,0,.7)"),
                C(Glass, Dark, "--ts-track-volume", "inset 0 3px 7px rgba(0,0,0,.85), inset 0 -1px 0 rgba(255,255,255,.14)"),
                C(Glass, Dark, "--ts-control-edge", "#FFFFFF@0.0"),
                C(Balloons, Light, "--ts-track-volume", "inset 0 4px 0 rgba(14,36,102,.22), inset 0 4px 8px rgba(14,36,102,.38)"),
                C(Balloons, Light, "--ts-knob-drop", "0 4px 0 rgba(14,36,102,1), 0 9px 14px rgba(14,36,102,.32)"), C(Balloons, Light, "--ts-chosen-drop", "0 4px 0 rgba(14,36,102,1), 0 9px 14px rgba(14,36,102,.32)"),
                C(Balloons, Dark, "--ts-track-volume", "inset 0 4px 0 rgba(0,0,0,.45), inset 0 4px 9px rgba(0,0,0,.75)"),
                C(Balloons, Dark, "--ts-knob-drop", "0 4px 0 rgba(4,6,26,1), 0 9px 16px rgba(0,0,0,.6)"), C(Balloons, Dark, "--ts-chosen-drop", "0 4px 0 rgba(4,6,26,1), 0 9px 16px rgba(0,0,0,.6)"),
            }),

            V("f8", "d", "Clear steps", "settings", DarkLooks, "plain", new[]
            {
                C(Glass, Dark, "--ts-bg", "#0B0A09"), C(Glass, Dark, "--ts-glass-panel", "#24221F@0.96"), C(Glass, Dark, "--ts-sheet-open", "#34312C"),
                C(Glass, Dark, "--ts-surface-2", "#3E3A34"), C(Glass, Dark, "--ts-app-glass-edge", "#FFFFFF@0.20"), C(Glass, Dark, "--ts-glass-over-edge", "#FFFFFF@0.22"),
                C(Glass, Dark, "--ts-glass-volume", "inset 0 1px 0 rgba(255,255,255,.35), inset 0 0 0 1px rgba(255,255,255,.12), inset 0 18px 20px -14px rgba(255,255,255,.10), inset 0 -16px 20px -10px rgba(0,0,0,.5)"),
                C(Balloons, Dark, "--ts-bg", "#080C26"), C(Balloons, Dark, "--ts-glass-panel", "#1E2766@0.97"), C(Balloons, Dark, "--ts-sheet-open", "#2C3889"),
                C(Balloons, Dark, "--ts-surface-2", "#36439A"),
            }),
            V("f8", "e", "Lit layers", "settings", DarkLooks, "plain", new[]
            {
                C(Glass, Dark, "--ts-bg", "#070605"), C(Glass, Dark, "--ts-glass-panel", "#2B2824@0.97"), C(Glass, Dark, "--ts-sheet-open", "#3D3933"),
                C(Glass, Dark, "--ts-surface-2", "#48433C"), C(Glass, Dark, "--ts-app-glass-edge", "#FFFFFF@0.28"), C(Glass, Dark, "--ts-glass-over-edge", "#FFFFFF@0.30"),
                C(Glass, Dark, "--ts-glass-volume", "inset 0 1.5px 0 rgba(255,255,255,.55), inset 0 0 0 1px rgba(255,255,255,.16), inset 0 28px 28px -18px rgba(255,236,200,.10), inset 0 -16px 20px -10px rgba(0,0,0,.5)"),
                C(Glass, Dark, "--ts-well-volume", "inset 0 1px 0 rgba(255,255,255,.40)"),
                C(Balloons, Dark, "--ts-bg", "#050820"), C(Balloons, Dark, "--ts-glass-panel", "#232D78@0.98"), C(Balloons, Dark, "--ts-sheet-open", "#3442A0"),
                C(Balloons, Dark, "--ts-surface-2", "#3F4EB0"),
            }),

            V("f9", "d", "Lifted, hairline", "guide", AllLooks, "camera", new[]
            {
                C(Glass, Light, "--ts-control-edge", "#14110D@0.10"), C(Glass, Dark, "--ts-control-edge", "#FFFFFF@0.12"),
                C(Glass, Light, "--ts-raised-drop", "0 1px 2px rgba(20,17,13,.30), 0 8px 18px -2px rgba(20,17,13,.40)"),
                C(Glass, Dark, "--ts-raised-drop", "0 0 0 1px rgba(255,255,255,.10), 0 3px 6px rgba(0,0,0,.7), 0 12px 24px -2px rgba(0,0,0,.7)"),
                C(Glass, Light, "--ts-raised-volume", "inset 0 1.5px 0 rgba(255,255,255,1), inset 0 -2px 4px rgba(20,17,13,.08)"),
                C(Glass, Dark, "--ts-raised-volume", "inset 0 1px 0 rgba(255,255,255,.45)"),
                C(Balloons, Light, "--ts-raised-drop", "0 3px 0 rgba(14,36,102,.85)"), C(Balloons, Dark, "--ts-raised-drop", "0 3px 0 rgba(6,10,34,1)"),
            }),
            V("f9", "e", "Floating, no edge", "guide", AllLooks, "camera", new[]
            {
                C(Glass, Light, "--ts-control-edge", "#14110D@0.0"), C(Glass, Dark, "--ts-control-edge", "#FFFFFF@0.0"),
                C(Glass, Light, "--ts-raised-drop", "0 3px 6px rgba(20,17,13,.45), 0 18px 32px -4px rgba(20,17,13,.60)"),
                C(Glass, Dark, "--ts-raised-drop", "0 0 0 1px rgba(255,255,255,.16), 0 0 16px rgba(255,236,200,.10), 0 14px 28px rgba(0,0,0,.9)"),
                C(Glass, Light, "--ts-raised-volume", "inset 0 2px 0 rgba(255,255,255,1), inset 0 -4px 8px rgba(20,17,13,.10)"),
                C(Glass, Dark, "--ts-raised-volume", "inset 0 1.5px 0 rgba(255,255,255,.6), inset 0 14px 14px -10px rgba(255,255,255,.12)"),
                C(Balloons, Light, "--ts-raised-drop", "0 5px 0 rgba(14,36,102,.9), 0 10px 18px rgba(14,36,102,.25)"),
                C(Balloons, Dark, "--ts-raised-drop", "0 5px 0 rgba(4,6,26,1), 0 10px 20px rgba(0,0,0,.5)"),
            }),

            V("f10", "a", "Today .55", "gallery", AllLooks, "camera", None),
            V("f10", "b", "Softer .40", "gallery", AllLooks, "camera", new[] { C("", "", DemoHandRule.RingToken, "0.40") }),
            V("f10", "c", "Faint .28", "gallery", AllLooks, "camera", new[] { C("", "", DemoHandRule.RingToken, "0.28") }),

            V("f11", "a", "Today", "gallery", PremiumLooks, "camera", None),
            V("f11", "b", "Wider", "gallery", PremiumLooks, "camera", new[] { C(Glass, Light, ChosenBlurRule.Alpha, "0.55"), C(Glass, Light, ChosenBlurRule.Size, "6px"), C(Glass, Light, ChosenBlurRule.Down, "2px"), C(Glass, Dark, ChosenBlurRule.Alpha, "0.55"), C(Glass, Dark, ChosenBlurRule.Size, "6px"), C(Glass, Dark, ChosenBlurRule.Down, "2px") }),
            V("f11", "c", "Halo", "gallery", PremiumLooks, "camera", new[] { C(Glass, Light, ChosenBlurRule.Alpha, "0.40"), C(Glass, Light, ChosenBlurRule.Size, "10px"), C(Glass, Light, ChosenBlurRule.Down, "0px"), C(Glass, Dark, ChosenBlurRule.Alpha, "0.40"), C(Glass, Dark, ChosenBlurRule.Size, "10px"), C(Glass, Dark, ChosenBlurRule.Down, "0px") }),

            V("f12", "a", "Today", "settings", AllLooks, "camera", None, ("subrow", "rule")),
            V("f12", "b", "Line to the tips", "settings", AllLooks, "camera", None, ("subrow", "arc"), ("chevron", "bold-light")),
            V("f12", "c", "Line to the tips + relief", "settings", AllLooks, "camera", None, ("subrow", "arc-relief"), ("chevron", "bold-light")),

            V("f13", "a", "Today", "item", AllLooks, "camera", None, ("chevron", "plain")),
            V("f13", "b", "Bolder", "item", AllLooks, "camera", None, ("chevron", "bold")),
            V("f13", "c", "Bolder, light face", "item", AllLooks, "camera", None, ("chevron", "bold-light")),

            V("f14", "d", "Capsule, title medium", "item", AllLooks, "camera", None, ("topbar", "capsule"), ("title@balloons", "medium")),

            V("f15", "a", "Today", "guide", AllLooks, "camera", None, ("navbar", "today")),
            V("f15", "b", "Glass", "guide", AllLooks, "camera", new[]
            {
                C(Glass, Light, "--ts-navbar-glass", "#FAF8F4@0.62"), C(Glass, Dark, "--ts-navbar-glass", "#1A1B1E@0.74"),
                C(Balloons, Light, "--ts-navbar-glass", "#FFF8EC@0.84"), C(Balloons, Dark, "--ts-navbar-glass", "#262E6B@0.84"),
            }, ("navbar", "glass")),
            V("f15", "c", "Clear glass", "guide", AllLooks, "camera", new[]
            {
                C(Glass, Light, "--ts-navbar-glass", "#FAF8F4@0.48"), C(Glass, Dark, "--ts-navbar-glass", "#1A1B1E@0.62"),
                C(Balloons, Light, "--ts-navbar-glass", "#FFF8EC@0.70"), C(Balloons, Dark, "--ts-navbar-glass", "#262E6B@0.70"),
            }, ("navbar", "glass")),

            V("f16", "a", "No comet", "guide", PlayfulLooks, "camera", None, ("comet", "off")),
            V("f16", "b", "Comet on the hand line", "guide", PlayfulLooks, "camera", None, ("comet", "hand")),

            V("f17", "a", "Navy ramp, halo words", "guide", PlayfulLooks, "camera", None, ("navbar", "clear-scrim"), ("ramp", "0.35 0.82 0.94")),
            V("f17", "b", "Frosted pill (0.72 light, 0.94 dark)", "guide", PlayfulLooks, "camera", None, ("navbar", "clear-frost"), ("frost", "0.72 0.94")),
            V("f17", "c", "Always solid", "guide", PlayfulLooks, "camera", None, ("navbar", "clear-solid")),

            V("f18", "a", "Half circle 0.5", "media", AllLooks, "plain", None),
            V("f18", "b", "Flatter 0.32 (--ts-arch-rise)", "media", AllLooks, "plain", new[] { C("", "", "--ts-media-arch-rise-frame", "0.32") }),

            V("f19", "z", "No veil (reference)", "gallery", AllLooks, "plain", None),
            V("f19", "a", "Today: light 0.72, dark 0.82", "gallery", AllLooks, "plain", None, ("veil", "on")),
            V("f19", "b", "Dark 0.92, light 0.72", "gallery", AllLooks, "plain", new[] { C("", Dark, "--ts-veil-glass", "#1C1A17@0.92") }, ("veil", "on")),
            V("f19", "c", "Dark 0.92, light 0.6", "gallery", AllLooks, "plain", new[] { C("", Light, "--ts-veil-glass", "#FBF8F2@0.6"), C("", Dark, "--ts-veil-glass", "#1C1A17@0.92") }, ("veil", "on")),
            V("f20", "a", "Panel glass 0.88", "item", new[] { 1 }, "camera", new[] { C(Glass, Dark, "--ts-glass-panel", "#1A1B1E@0.88") }),
            V("f20", "b", "Panel glass 0.94", "item", new[] { 1 }, "camera", new[] { C(Glass, Dark, "--ts-glass-panel", "#1A1B1E@0.94") }),
            V("f20", "c", "Today 0.78", "item", new[] { 1 }, "camera", None),
            V("f21", "a", "Nav glass 0.86", "guide", new[] { 1 }, "camera", new[] { C(Glass, Dark, "--ts-navbar-glass", "#1A1B1E@0.86") }),
            V("f21", "b", "Nav glass 0.94", "guide", new[] { 1 }, "camera", new[] { C(Glass, Dark, "--ts-navbar-glass", "#1A1B1E@0.94") }),
            V("f21", "c", "Today (--ts-glass-over, 0.65)", "guide", new[] { 1 }, "camera", None),
            V("f22", "a", "Chosen face opaque tint", "guide", PremiumLooks, "camera", new[] { C(Glass, Light, "--ts-result-fill", "#DCDFE8@1"), C(Glass, Dark, "--ts-result-fill", "#302A22@1") }),
            V("f22", "b", "Chosen face tint 0.3", "guide", PremiumLooks, "camera", new[] { C(Glass, Light, "--ts-result-fill", "#1E3A8A@0.3"), C(Glass, Dark, "--ts-result-fill", "#F2B544@0.24") }),
            V("f22", "c", "Today (0.14 / 0.10)", "guide", PremiumLooks, "camera", None),
        };

        public static readonly string[] RecommendedKeys = { "f1b", "f2b", "f3b", "f4b", "f5b", "f6b", "f7b", "f8b", "f9b", "f10b", "f11b", "f12c", "f13c", "f14d", "f15b", "f16b" };

        public static Variant Recommended()
        {
            var r = new Variant { Family = "r", Key = "r", Name = "Recommended", Page = "", Looks = AllLooks };
            foreach (string k in RecommendedKeys)
            {
                var v = Variants.First(x => x.Family + x.Key == k);
                r.Cells.AddRange(v.Cells);
                foreach (var o in v.Options) r.Options[o.Key] = o.Value;
            }
            return r;
        }

        public static Variant Today() => new() { Family = "t", Key = "t", Name = "Today", Page = "", Looks = AllLooks };

        public static string GroundOf(string page) => page == "settings" || page == "states" ? "plain" : "camera";

        internal static void Layer(UnityEngine.UIElements.VisualElement target, string cls, bool over)
        {
            var volume = new TsVolume { name = cls };
            volume.RemoveFromClassList(TsVolume.Block);
            volume.AddToClassList(cls);
            var host = target.parent;
            var box = new UnityEngine.UIElements.VisualElement { name = cls + "-box", pickingMode = UnityEngine.UIElements.PickingMode.Ignore };
            box.style.position = UnityEngine.UIElements.Position.Absolute;
            box.Add(volume);
            host.Insert(over ? host.IndexOf(target) + 1 : host.IndexOf(target), box);
            target.RegisterCallback<UnityEngine.UIElements.GeometryChangedEvent>(e =>
            {
                var r = e.newRect;
                box.style.left = r.x;
                box.style.top = r.y;
                box.style.width = r.width;
                box.style.height = r.height;
                float radius = target.resolvedStyle.borderTopLeftRadius > 0.5f ? target.resolvedStyle.borderTopLeftRadius : r.height * 0.5f;
                box.style.borderTopLeftRadius = box.style.borderTopRightRadius = box.style.borderBottomLeftRadius = box.style.borderBottomRightRadius = radius;
            });
        }

        public static readonly string[] BolderFamilies = { "f2", "f7", "f8", "f9" };
        public static readonly string[] StrongestKeys = { "f2e", "f6d", "f7e", "f8e", "f9e" };

        public static Variant Strongest()
        {
            var s = new Variant { Family = "s", Key = "s", Name = "Strongest", Page = "", Looks = AllLooks };
            foreach (string k in StrongestKeys) s.Cells.AddRange(Variants.First(x => x.Family + x.Key == k).Cells);
            return s;
        }

        public static void Apply(ThemeAsset asset, IEnumerable<Cell> cells)
        {
            foreach (var cell in cells) Put(asset, cell);
            Drop(asset);
        }

        public static void Drop(ThemeAsset asset) => asset.ForgetResolvers();

        private static ThemeTokenSet SetOf(ThemeAsset asset, Cell cell)
        {
            if (cell.Style.StartsWith(KnobCell))
            {
                string[] ko = cell.Style.Substring(KnobCell.Length).Split('/');
                var option = asset.Knobs.FirstOrDefault(o => o.knob == ko[0] && o.option == ko[1]);
                return cell.Mode == "" ? option?.shared : option?.modes.Find(m => m.key == cell.Mode)?.tokens;
            }
            if (cell.Style == "") return cell.Mode == "" ? asset.Shared : asset.Mode(cell.Mode)?.tokens;
            var style = asset.Styles.FirstOrDefault(s => s.key == cell.Style);
            return style?.modes.Find(m => m.key == cell.Mode)?.tokens;
        }

        private static void Put(ThemeAsset asset, Cell cell)
        {
            var set = SetOf(asset, cell) ?? throw new ArgumentException("no set for " + cell.Style + "/" + cell.Mode);
            string kind = KindOf(asset, cell.Token, cell.Value);
            switch (kind)
            {
                case "shadows": Lay(set.shadows, cell.Token, ThemeShadowText.Parse(cell.Value)); break;
                case "tints": Lay(set.tints, cell.Token, float.Parse(cell.Value, CultureInfo.InvariantCulture)); break;
                case "numbers": Lay(set.numbers, cell.Token, float.Parse(cell.Value, CultureInfo.InvariantCulture)); break;
                case "lengths": Lay(set.lengths, cell.Token, new ThemeLength { value = float.Parse(cell.Value.Replace("px", ""), CultureInfo.InvariantCulture), unit = ThemeLengthUnit.Px }); break;
                default: Lay(set.colours, cell.Token, ThemeAsset.ColourOf(cell.Value)); break;
            }
        }

        private static string KindOf(ThemeAsset asset, string token, string value)
        {
            foreach (var (_, s) in Sets(asset))
            {
                if (s == null) continue;
                if (s.lengths.Any(t => t.name == token)) return "lengths";
                if (s.shadows.Any(t => t.name == token)) return "shadows";
                if (s.tints.Any(t => t.name == token)) return "tints";
                if (s.numbers.Any(t => t.name == token)) return "numbers";
                if (s.colours.Any(t => t.name == token)) return "colours";
            }
            if (value.Contains("px")) return "shadows";
            return value.StartsWith("#") || value.StartsWith("rgb") ? "colours" : "numbers";
        }

        private static IEnumerable<(string, ThemeTokenSet)> Sets(ThemeAsset asset)
        {
            yield return ("shared", asset.Shared);
            yield return ("card", asset.Card);
            foreach (var m in asset.Modes) yield return ("mode", m.tokens);
            foreach (var st in asset.Styles)
            {
                yield return ("palette", st.palette);
                yield return ("style", st.shared);
                foreach (var m in st.modes) yield return ("style-mode", m.tokens);
            }
        }

        private static void Lay<T>(List<ThemeToken<T>> list, string name, T value)
        {
            int at = list.FindIndex(t => t.name == name);
            var token = at >= 0 ? list[at] : new ThemeToken<T> { name = name };
            token.value = value;
            token.role = "";
            if (at >= 0) list[at] = token;
            else list.Add(token);
        }

        public static string FileOf(ComponentGalleryHarness.Page page, int look) =>
            page.ToString().ToLowerInvariant() + "_" + ComponentGalleryHarness.Looks[look].style + "_" + ComponentGalleryHarness.Looks[look].mode + "_phone.png";

        public static ComponentGalleryHarness.Page PageOf(string page) => page switch
        {
            "gallery" => ComponentGalleryHarness.Page.DemoGallery,
            "item" => ComponentGalleryHarness.Page.DemoItem,
            "guide" => ComponentGalleryHarness.Page.DemoGuide,
            "media" => ComponentGalleryHarness.Page.Media,
            "full" => ComponentGalleryHarness.Page.TplFull,
            "world" => ComponentGalleryHarness.Page.DemoWorld,
            "states" => ComponentGalleryHarness.Page.States,
            "subrow" => ComponentGalleryHarness.Page.DemoSubRow,
            "commands" => ComponentGalleryHarness.Page.DemoCommands,
            "timeline" => ComponentGalleryHarness.Page.DemoTimeline,
            _ => ComponentGalleryHarness.Page.DemoSettings,
        };

        public static readonly string[] DemoPages = { "gallery", "item", "guide", "settings" };

        public static List<(Variant variant, string page, string ground)> Plan(string what)
        {
            var plan = new List<(Variant, string, string)>();
            if (what == "p1b")
            {
                foreach (var v in Variants)
                    if ((v.Key == "d" || v.Key == "e") && (Array.IndexOf(BolderFamilies, v.Family) >= 0 || v.Family == "f6"))
                        foreach (string ground in new[] { "camera", "plain" })
                            foreach (string page in DemoPages) plan.Add((v, page, ground));
                return plan;
            }
            if (what == "today" || what == "recommended" || what == "strongest")
            {
                var v = what == "today" ? Today() : what == "strongest" ? Strongest() : Recommended();
                foreach (string ground in new[] { "camera", "plain" })
                    foreach (string page in DemoPages) plan.Add((v, page, ground));
                return plan;
            }
            foreach (var v in Variants)
                if (what == "families" || what == v.Family) plan.Add((v, v.Page, v.Ground));
            return plan;
        }

        public static void Start(ComponentGalleryHarness harness, string what, Func<ThemeAsset, string> regenerate, string outFolder)
        {
            var asset = ThemeController.Load(ThemeController.DefaultThemeKey);
            harness.StartCoroutine(Run(harness, asset, Plan(what), regenerate, outFolder));
        }

        public static IEnumerator Run(ComponentGalleryHarness harness, ThemeAsset asset, IList<(Variant variant, string page, string ground)> plan, Func<ThemeAsset, string> regenerate, string outFolder)
        {
            var study = harness.Study;
            study.Running = true;
            study.Done = "";
            string snapshot = JsonUtility.ToJson(asset);
            string evidence = Path.Combine(Application.dataPath, "..", "TestEvidence", "DesignSystem");
            Directory.CreateDirectory(outFolder);
            var log = new System.Text.StringBuilder();
            try
            {
                foreach (var (variant, page, ground) in plan)
                {
                    JsonUtility.FromJsonOverwrite(snapshot, asset);
                    Apply(asset, variant.Cells);
                    regenerate(asset);
                    study.Current = variant;
                    study.Plain = ground == "plain";
                    for (int f = 0; f < 30; f++) yield return null;
                    var p = PageOf(page);
                    yield return harness.Capture(new[] { p }, null, variant.Looks, new[] { "phone" });
                    foreach (int look in variant.Looks)
                    {
                        string from = Path.Combine(evidence, FileOf(p, look));
                        string to = Path.Combine(outFolder, variant.Family + variant.Key + "_" + page + "_" + look + "_" + ground + ".png");
                        if (File.Exists(from)) { File.Copy(from, to, true); log.Append(Path.GetFileName(to)).Append(' '); }
                    }
                }
            }
            finally
            {
                study.Current = null;
                study.Plain = false;
                JsonUtility.FromJsonOverwrite(snapshot, asset);
                Drop(asset);
                regenerate(asset);
                study.Done = log.ToString();
                study.Running = false;
            }
        }
    }
}
