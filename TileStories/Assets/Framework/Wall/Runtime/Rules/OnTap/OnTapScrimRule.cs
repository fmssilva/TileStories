// On tap's bleed ramp: tone, alpha and stops baked at import
using System;
using System.Collections.Generic;
using System.Linq;

namespace TileStories.Wall
{
    // The bleed's ramp, baked per picture at import (the Lab's on-tap-compose.js tcpRampTone, tcpScrimFit, rounds L3b, L3c; Compose ›
    // Picture Bleed with scrim; the developer: "a much softer scrim, just enough for 4.5:1 on the words"; TAP_DECL.scrim, .ramp). The
    // importer reads the picture's small mip under the words (the Lab's 20 x 10 samples), writes scrim_tint, scrim_paper, scrim_alpha on
    // the media record; no pixel is read at run time.
    //   - Tone(samples, kind): the ramp's tone from the picture's own pixels: "deep" their darkest quarter scaled down to DeepLum (the hue
    //     kept), "paper" their lightest quarter mixed toward white up to PaperLum. KindOf(mode): the light Mode paper, the dark deep.
    //   - Alpha(samples, tint, inks): the least alpha from Min to Max by Step whose tint over the worst sample keeps every ink at Target:1
    //     (a margin over 4.5); none: Max, not met (named by the importer).
    //   - Stops(y0, extent, alpha): clear above Start of the clear picture, rising eased (smoothstep, Steps) to alpha at the words' top,
    //     alpha + Foot (at most 0.97) at the foot. Texture: the stops as a 1 x 64 ramp for TsMaskedImage.
    // Colours are sRGB 0-255; blending is in linear light (the theme's themeOver, ThemeContrastTests.LinearOver).
    public static class OnTapScrimRule
    {
        public static string KindOf(string mode, TapRampDecl decl = null)
        {
            var K = decl ?? OnTapDecl.Ramp;
            return mode == "dark" ? K.Dark : K.Light;
        }

        // The ramp's tone (rgb 0-255) from the samples under the words (rgb 0-255)
        public static int[] Tone(IReadOnlyList<int[]> samples, string kind, TapRampDecl decl = null)
        {
            var K = decl ?? OnTapDecl.Ramp;
            var by = samples.OrderBy(Lum).ToList();
            int n = Math.Max(1, (int)Math.Floor(by.Count / 4.0 + 0.5));
            var part = kind == "paper" ? by.Skip(by.Count - n) : by.Take(n);
            var c = new double[3];
            foreach (var x in part)
                for (int i = 0; i < 3; i++) c[i] += Lin(x[i]) / n;
            double l = 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2];
            if (kind == "paper")
            {
                double t = l >= K.PaperLum ? 0 : (K.PaperLum - l) / (1 - l);
                for (int i = 0; i < 3; i++) c[i] += (1 - c[i]) * t;
            }
            else
            {
                double k = l <= K.DeepLum ? 1 : K.DeepLum / l;
                for (int i = 0; i < 3; i++) c[i] *= k;
            }
            return c.Select(Gamma).ToArray();
        }

        // The least alpha keeping every ink (rgba, alpha 0-1) at Target:1 over the worst sample, the worst ground with it and its ratio
        public static TapScrim Alpha(IReadOnlyList<int[]> samples, int[] tint, IReadOnlyList<double[]> inks, TapScrimDecl decl = null)
        {
            var K = decl ?? OnTapDecl.Scrim;
            (double k, int[] g) Worst(double t)
            {
                double m = 1e9;
                int[] g = null;
                foreach (var q in samples)
                {
                    var u = Over(tint[0], tint[1], tint[2], t, q);
                    foreach (var ink in inks)
                    {
                        double k = Contrast(ink, u);
                        if (k < m)
                        {
                            m = k;
                            g = u;
                        }
                    }
                }
                return (m, g);
            }
            // the Lab's own steps (t += Step from Min), so the alpha is the same double
            for (double t = K.Min; t <= K.Max + 1e-6; t += K.Step)
            {
                var r = Worst(t);
                if (r.k >= K.Target) return new TapScrim(t, r.g, r.k, true);
            }
            var w = Worst(K.Max);
            return new TapScrim(K.Max, w.g, w.k, false);
        }

        // The ramp's stops: px from the picture's top (a landscape Fan-out: its left) to its foot (extent), the scrim's alpha at each
        public static IReadOnlyList<TapRampStop> Stops(double y0, double extent, double alpha, TapRampDecl decl = null)
        {
            var K = decl ?? OnTapDecl.Ramp;
            double ya = y0 * K.Start;
            var st = new List<TapRampStop> { new TapRampStop(ya, 0) };
            for (int s = 1; s <= K.Steps; s++)
            {
                double u = (double)s / K.Steps, e = u * u * (3 - 2 * u);
                st.Add(new TapRampStop(ya + (y0 - ya) * u, alpha * e));
            }
            st.Add(new TapRampStop(extent, Math.Min(0.97, alpha + K.Foot)));
            return st;
        }

        // The stops as a ramp texture of n texels over the extent (each texel's centre, linear between stops; before the first its alpha,
        // past the last its alpha)
        public static double[] Texture(IReadOnlyList<TapRampStop> stops, double extent, int n = 64)
        {
            var o = new double[n];
            for (int i = 0; i < n; i++)
            {
                double y = (i + 0.5) / n * extent;
                if (y <= stops[0].At) o[i] = stops[0].Alpha;
                else if (y >= stops[stops.Count - 1].At) o[i] = stops[stops.Count - 1].Alpha;
                else
                    for (int j = 1; j < stops.Count; j++)
                        if (y <= stops[j].At)
                        {
                            var a = stops[j - 1];
                            var b = stops[j];
                            o[i] = b.At > a.At ? a.Alpha + (b.Alpha - a.Alpha) * (y - a.At) / (b.At - a.At) : b.Alpha;
                            break;
                        }
            }
            return o;
        }

        // ----- the theme's colour maths (core/theme.js themeLin, themeGamma, themeLum, themeOver, themeContrast) -----
        private static double Lin(int c)
        {
            double v = c / 255.0;
            return v <= 0.04045 ? v / 12.92 : Math.Pow((v + 0.055) / 1.055, 2.4);
        }

        private static double LinD(double c)
        {
            double v = c / 255.0;
            return v <= 0.04045 ? v / 12.92 : Math.Pow((v + 0.055) / 1.055, 2.4);
        }

        private static int Gamma(double l)
        {
            double c = l <= 0.0031308 ? l * 12.92 : 1.055 * Math.Pow(l, 1 / 2.4) - 0.055;
            return (int)Math.Floor(Math.Max(0, Math.Min(1, c)) * 255 + 0.5);
        }

        public static double Lum(int[] c) => 0.2126 * Lin(c[0]) + 0.7152 * Lin(c[1]) + 0.0722 * Lin(c[2]);

        private static double LumD(double[] c) => 0.2126 * LinD(c[0]) + 0.7152 * LinD(c[1]) + 0.0722 * LinD(c[2]);

        // rgb at alpha a over an opaque rgb, in linear light
        private static int[] Over(double r, double g, double b, double a, int[] under) => new[]
        {
            Gamma(Lin(under[0]) * (1 - a) + LinD(r) * a), Gamma(Lin(under[1]) * (1 - a) + LinD(g) * a), Gamma(Lin(under[2]) * (1 - a) + LinD(b) * a),
        };

        // The contrast of an ink (rgba) on an opaque ground (rgb)
        public static double Contrast(double[] ink, int[] ground)
        {
            double l1 = ink.Length > 3 && ink[3] < 1 ? Lum(Over(ink[0], ink[1], ink[2], ink[3], ground)) : LumD(ink), l2 = Lum(ground);
            return (Math.Max(l1, l2) + 0.05) / (Math.Min(l1, l2) + 0.05);
        }
    }
}
