// The flat-wall stage for the world container's scene tests and prints.
// Shows the flat wall at zoom 2, pans so the place's marker sits at a screen share (x right, y up; outside 0..1 = off screen, zoom 4, the first side the pan reaches) and hides the markers crowding it.
// Drag: one real finger (its own touchscreen, focus-free) from one pixel to another in steps; Fingers, Turn, DoubleTap, Hold: the same for two fingers, taps and a held finger; Touches: a scripted sequence of finger events. Calm: the AR stage without the room scan, the wall's photo on the wall plane (U-WC2-8h's move prints).
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Tests
{
    public static class WorldSceneStage
    {
        public static IEnumerator Flat(WallSession session, string place, Vector2 at, List<GameObject> hidden)
        {
            Assert.IsNotNull(OnTapHost.Actions, "precondition: the app composed On tap at boot");
            TileStories.Data.AppScreensSettings screens = null;
            var read = session.Documents.Read(TileStories.AppShell.AppShellRegistrations.Screens, r => screens = r);
            while (read.MoveNext()) yield return read.Current;
            var host = WallArSessionHost.Of(session);
            if (host.FlatView == null || !host.FlatView.isActiveAndEnabled)
                host.ShowFlat(true, TileStories.AppShell.AppLaunchHost.Picture(session, screens));
            bool inside = at.x > 0 && at.x < 1 && at.y > 0 && at.y < 1;
            UnityEngine.Object.FindFirstObjectByType<TileStories.Wall.FlatWallView>()?.ZoomTo(inside ? 2f : 4f);
            for (int i = 0; i < 4; i++) yield return null;
            MarkerView Marker() => session.SpawnedMarkers.First(m => m != null && m.PoiId == place);
            var flat = host.FlatView;
            bool OnScreen(Vector2 v) => v.x > 4 && v.x < Screen.width - 4 && v.y > 30 && v.y < Screen.height - 30;
            var tries = inside ? new[] { at } : new[] { at, new Vector2(1f - at.x, at.y), new Vector2(0.5f, 1.6f), new Vector2(0.5f, -0.6f) };
            Vector2 seen = default;
            foreach (var aim in tries)
            {
                var want = new Vector2(Screen.width * aim.x, Screen.height * aim.y);
                for (int i = 0; i < 6; i++)
                {
                    Vector2 px = Camera.main.WorldToScreenPoint(Marker().transform.position);
                    flat.Pan(want - px);
                    yield return null;
                    yield return null;
                }
                seen = Camera.main.WorldToScreenPoint(Marker().transform.position);
                if (OnScreen(seen) == inside) break;
            }
            foreach (var m in session.SpawnedMarkers)
                if (m != null && m.PoiId != place && m.gameObject.activeSelf && Vector2.Distance(Camera.main.WorldToScreenPoint(m.transform.position), seen) < 30f)
                {
                    hidden.Add(m.gameObject);
                    m.gameObject.SetActive(false);
                }
            Assert.AreEqual(inside, OnScreen(seen), "precondition: the place " + (inside ? "on" : "off") + " the screen: " + seen);
        }

        public static IEnumerator Drag(Vector2 fromPx, Vector2 toPx, int moves = 10)
        {
            using var input = new BackgroundSafeInput();
            var finger = BackgroundSafeInput.AddEnabled<Touchscreen>();
            try
            {
                for (int i = 0; i < 2; i++) yield return null;
                const int id = 77;
                InputSystem.QueueStateEvent(finger, new TouchState { touchId = id, phase = UnityEngine.InputSystem.TouchPhase.Began, position = fromPx, pressure = 1f });
                for (int i = 0; i < 3; i++) yield return null;
                for (int m = 1; m <= moves; m++)
                {
                    InputSystem.QueueStateEvent(finger, new TouchState { touchId = id, phase = UnityEngine.InputSystem.TouchPhase.Moved, position = Vector2.Lerp(fromPx, toPx, (float)m / moves), pressure = 1f });
                    yield return null;
                    yield return null;
                }
                InputSystem.QueueStateEvent(finger, new TouchState { touchId = id, phase = UnityEngine.InputSystem.TouchPhase.Ended, position = toPx, pressure = 1f });
                for (int i = 0; i < 3; i++) yield return null;
            }
            finally
            {
                if (finger != null && finger.added) InputSystem.RemoveDevice(finger);
            }
        }

        public static IEnumerator Fingers(Vector2[] fromPx, Vector2[] toPx, int moves = 10, int stagger = 2)
        {
            using var input = new BackgroundSafeInput();
            var screen = BackgroundSafeInput.AddEnabled<Touchscreen>();
            try
            {
                for (int i = 0; i < 2; i++) yield return null;
                for (int f = 0; f < fromPx.Length; f++)
                {
                    InputSystem.QueueStateEvent(screen, new TouchState { touchId = 90 + f, phase = UnityEngine.InputSystem.TouchPhase.Began, position = fromPx[f], pressure = 1f });
                    for (int i = 0; i < stagger; i++) yield return null;
                }
                for (int i = 0; i < 2; i++) yield return null;
                for (int m = 1; m <= moves; m++)
                {
                    for (int f = 0; f < fromPx.Length; f++)
                        InputSystem.QueueStateEvent(screen, new TouchState { touchId = 90 + f, phase = UnityEngine.InputSystem.TouchPhase.Moved, position = Vector2.Lerp(fromPx[f], toPx[f], (float)m / moves), pressure = 1f });
                    yield return null;
                    yield return null;
                }
                for (int f = 0; f < fromPx.Length; f++)
                    InputSystem.QueueStateEvent(screen, new TouchState { touchId = 90 + f, phase = UnityEngine.InputSystem.TouchPhase.Ended, position = toPx[f], pressure = 1f });
                for (int i = 0; i < 3; i++) yield return null;
            }
            finally
            {
                if (screen != null && screen.added) InputSystem.RemoveDevice(screen);
            }
        }

        public static IEnumerator Turn(Vector2 centrePx, float radiusPx, float fromDeg, float toDeg, int moves = 12)
        {
            Vector2 At(float deg, float sign) => centrePx + sign * radiusPx * new Vector2(Mathf.Cos(deg * Mathf.Deg2Rad), Mathf.Sin(deg * Mathf.Deg2Rad));
            yield return Fingers(new[] { At(fromDeg, 1), At(fromDeg, -1) }, new[] { At(toDeg, 1), At(toDeg, -1) }, moves);
        }

        public static IEnumerator Hold(Vector2 px, IEnumerator whileHeld)
        {
            using var input = new BackgroundSafeInput();
            var screen = BackgroundSafeInput.AddEnabled<Touchscreen>();
            try
            {
                for (int i = 0; i < 2; i++) yield return null;
                InputSystem.QueueStateEvent(screen, new TouchState { touchId = 60, phase = UnityEngine.InputSystem.TouchPhase.Began, position = px, pressure = 1f });
                for (int i = 0; i < 4; i++) yield return null;
                while (whileHeld.MoveNext()) yield return whileHeld.Current;
                InputSystem.QueueStateEvent(screen, new TouchState { touchId = 60, phase = UnityEngine.InputSystem.TouchPhase.Ended, position = px, pressure = 1f });
                for (int i = 0; i < 3; i++) yield return null;
            }
            finally
            {
                if (screen != null && screen.added) InputSystem.RemoveDevice(screen);
            }
        }

        public static IEnumerator Touches(System.Action<int> after, params (int Id, UnityEngine.InputSystem.TouchPhase Phase, Vector2 Px)[] steps)
        {
            using var input = new BackgroundSafeInput();
            var screen = BackgroundSafeInput.AddEnabled<Touchscreen>();
            try
            {
                for (int i = 0; i < 2; i++) yield return null;
                for (int k = 0; k < steps.Length; k++)
                {
                    var (id, phase, px) = steps[k];
                    InputSystem.QueueStateEvent(screen, new TouchState { touchId = id, phase = phase, position = px, pressure = 1f });
                    yield return null;
                    yield return null;
                    after?.Invoke(k);
                }
                for (int i = 0; i < 3; i++) yield return null;
            }
            finally
            {
                if (screen != null && screen.added) InputSystem.RemoveDevice(screen);
            }
        }

        public static IEnumerator Calm(WallSession session, List<GameObject> made, List<Renderer> hidden)
        {
            var host = WallArSessionHost.Of(session);
            TileStories.Data.AppScreensSettings screens = null;
            var read = session.Documents.Read(TileStories.AppShell.AppShellRegistrations.Screens, r => screens = r);
            while (read.MoveNext()) yield return read.Current;
            host.ShowFlat(true, TileStories.AppShell.AppLaunchHost.Picture(session, screens));
            for (int i = 0; i < 3; i++) yield return null;
            var photo = host.FlatView != null ? host.FlatView.Photo : null;
            Assert.IsNotNull(photo, "precondition: the wall has a photo");
            var copy = new GameObject("Calm wall photo") { layer = photo.gameObject.layer };
            copy.transform.SetParent(session.MarkerSpawnRoot, false);
            var local = photo.transform.localPosition;
            copy.transform.localPosition = new Vector3(local.x, local.y, WallPrintsBackdrop.WallDepthM);
            copy.transform.localScale = photo.transform.localScale;
            var sprite = copy.AddComponent<SpriteRenderer>();
            var tex = photo.sprite.texture;
            sprite.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), photo.sprite.pixelsPerUnit);
            sprite.sortingOrder = -100;
            made.Add(copy);
            host.ShowFlat(false);
            for (int i = 0; i < 3; i++) yield return null;
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
                if (r.enabled && !r.transform.IsChildOf(session.MarkerSpawnRoot)) { r.enabled = false; hidden.Add(r); }
        }

        public static IEnumerator DoubleTap(Vector2 px)
        {
            using var input = new BackgroundSafeInput();
            var screen = BackgroundSafeInput.AddEnabled<Touchscreen>();
            try
            {
                for (int i = 0; i < 2; i++) yield return null;
                for (int t = 0; t < 2; t++)
                {
                    InputSystem.QueueStateEvent(screen, new TouchState { touchId = 70 + t, phase = UnityEngine.InputSystem.TouchPhase.Began, position = px, pressure = 1f });
                    yield return null;
                    yield return null;
                    InputSystem.QueueStateEvent(screen, new TouchState { touchId = 70 + t, phase = UnityEngine.InputSystem.TouchPhase.Ended, position = px, pressure = 1f });
                    yield return null;
                    yield return null;
                }
                for (int i = 0; i < 3; i++) yield return null;
            }
            finally
            {
                if (screen != null && screen.added) InputSystem.RemoveDevice(screen);
            }
        }
    }
}
