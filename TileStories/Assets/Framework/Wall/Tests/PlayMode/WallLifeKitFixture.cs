// The Wall life kit's stage on the Panorama dev wall.
// For the kit's PlayMode tests: the demo (WallLifeKitDemo), its fixture laid in memory. After each test the demo closes (fixture and motion.reduce as found), the cue switches go back and the camera stands where it was.
// Signature: what a handle draws, comparable between two calls (recipe, target, length, per renderer: material, seat, place, block values; particle caps).
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.TestTools;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    public abstract class WallLifeKitFixture : PanoramaWorldFixture
    {
        protected WallLifeKitDemo Demo => WallLifeKitDemo.Of(_session);
        private bool _sounds, _vibration;
        private UiCueSettings _cues;

        [UnitySetUp]
        public IEnumerator TakeTheStage()
        {
            _sounds = UiCueService.SoundsOn;
            _vibration = UiCueService.VibrationOn;
            _cues = UiCueService.Settings;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator LeaveTheStage()
        {
            Demo.Close();
            UiCueService.SoundsOn = _sounds;
            UiCueService.VibrationOn = _vibration;
            UiCueService.Apply(_cues);
            yield return null;
        }

        protected LifeHandle PlayUse(string id)
        {
            int at = Demo.IndexOf(id);
            NUnit.Framework.Assert.GreaterOrEqual(at, 0, "precondition: the fixture has " + id);
            return Demo.Play(at);
        }

        protected IEnumerator Motion(string pick)
        {
            Demo.Motion(pick);
            for (int i = 0; i < 3; i++) yield return null;
        }

        protected static List<string> Signature(LifeHandle h)
        {
            var o = new List<string> { h.Recipe.Id, h.Target.ToString(), h.Length.ToString("0.###", CultureInfo.InvariantCulture), "pieces " + h.Pieces.Count };
            var root = h.Root.transform;
            foreach (var r in h.Renderers())
            {
                var b = new MaterialPropertyBlock();
                r.GetPropertyBlock(b);
                var at = root.InverseTransformPoint(r.transform.position);
                o.Add(string.Join("|", r.name, r.sharedMaterial != null ? r.sharedMaterial.name : "-", r.sortingLayerID, r.sortingOrder, at.ToString("F4"),
                    b.GetVector(LifeMaterials.Origin), b.GetFloat(LifeMaterials.Mode), b.GetColor(LifeMaterials.Paint), b.GetColor(LifeMaterials.Light),
                    b.GetFloat(LifeMaterials.Edge), b.GetFloat(LifeMaterials.Strength)));
            }
            o.AddRange(h.Pieces.OfType<ParticlePiece>().Select(p => "particles max " + p.MaxParticles));
            return o;
        }

        protected static string Pose(LifeHandle h) => string.Join(";", h.Renderers().Select(r =>
        {
            var b = new MaterialPropertyBlock();
            r.GetPropertyBlock(b);
            return r.transform.position.ToString("F5") + r.transform.rotation.ToString("F5") + b.GetFloat(LifeMaterials.T) + "/" + b.GetFloat(LifeMaterials.Alpha) + "/" + b.GetFloat(LifeMaterials.Clock);
        }));
    }
}
