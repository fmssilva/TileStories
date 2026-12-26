// The ghost option prints, on the Panorama wall (it needs depth).
// U-WC2-7b: the piece behind the wall (the flat wall strips depth, SnapAidRule.Flat) on the printed tile wall in perspective, the item page in the world over it, walked by SkinPrintWalk (today and the options, 4 looks, a print and a close-up each).
// The printed wall stands in for the camera feed (Feed: drawn first, no depth), as on a phone, so a piece behind the wall shows its ghost; put back after each test.
// Prints (Explicit) → TestEvidence/rounds/U-WC2-7b/raw; tools/sheet.py --skin makes the sheets.
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using TileStories.Wall;

namespace TileStories.Tests
{
    [Category("Wall")]
    public class SkinArPrintsSceneTests : PanoramaWorldFixture
    {
        public static readonly string[] Ar = { "ghost" };
        private const string ZWrite = "_ZWrite";
        private readonly List<(Material Material, int Queue, float ZWrite)> _feed = new();
        private SkinPrintWalk _walk;
        private SkinPrintWalk Walk => _walk ??= new SkinPrintWalk(() => _session, Closed, Feed);

        private IEnumerator Closed()
        {
            SkinDemo.Close(_session);
            yield return Reset();
        }

        private IEnumerator Feed()
        {
            if (_feed.Count == 0)
                foreach (var r in _backdrop.Root.GetComponentsInChildren<MeshRenderer>())
                {
                    var m = r.sharedMaterial;
                    if (m == null || !m.HasProperty(ZWrite)) continue;
                    _feed.Add((m, m.renderQueue, m.GetFloat(ZWrite)));
                    m.SetFloat(ZWrite, 0f);
                    m.renderQueue = (int)RenderQueue.Background;
                }
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator PutBackTheWall()
        {
            foreach (var (m, queue, z) in _feed)
                if (m != null) { m.renderQueue = queue; m.SetFloat(ZWrite, z); }
            _feed.Clear();
            yield return null;
        }

        [UnityTest, Explicit("prints"), Timeout(900000)]
        public IEnumerator Prints_TheGhost_FourLooks_TodayAndTheOptions() => Walk.Prints(Ar);
    }
}
