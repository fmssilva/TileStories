// The one print path: the Game view at 1x.
// Take() returns the frame (the caller destroys it); Save writes a PNG with its surface census; kit_lint S23 keeps ScreenCapture here.
using System.Collections;
using System.IO;
using UnityEngine;

namespace TileStories.Tests
{
    public static class ScreenPrint
    {
        public static Texture2D Take() => ScreenCapture.CaptureScreenshotAsTexture();

        public static string Write(Texture2D shot, string folder, string fileName)
        {
            string png = TestEvidence.PathFor(folder, fileName);
            File.WriteAllBytes(png, shot.EncodeToPNG());
            SurfaceCensus.Evidence(png);
            return png;
        }

        public static IEnumerator Save(string folder, string fileName, float settle = 0f)
        {
            if (settle > 0f) yield return new WaitForSecondsRealtime(settle);
            yield return new WaitForEndOfFrame();
            var shot = Take();
            try { Write(shot, folder, fileName); }
            finally { Object.Destroy(shot); }
        }
    }
}
