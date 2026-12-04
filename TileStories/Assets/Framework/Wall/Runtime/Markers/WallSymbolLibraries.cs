using System.Collections;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using TileStories.Services;

namespace TileStories.Wall
{
    // A wall's own symbol libraries (icons, label fonts), loaded by Addressables address.
    // The assets live in Apps/<Wall>/Content/Symbols/ and are found by address "<wall id>/symbols/icons" and "<wall id>/symbols/fonts"
    // (the POI Editor gives a library its address when it makes it). A wall without one gets null: the prefab's framework library.
    // Load is the wall's async path (WallSession waits for it before the markers spawn); LoadNow is the same lookup finished at once,
    // for a session handed its config without a load. Holds the handles until Release.
    public sealed class WallSymbolLibraries
    {
        private AsyncOperationHandle<SpriteKeyLibrary> _icons;
        private AsyncOperationHandle<FontKeyLibrary> _fonts;
        private string _loadedFor;

        public SpriteKeyLibrary Icons { get; private set; }
        public FontKeyLibrary Fonts { get; private set; }

        // A wall's icon library address ("living_room/symbols/icons")
        public static string IconsAddress(string wallId) => wallId + "/symbols/icons";

        // A wall's label font library address ("living_room/symbols/fonts")
        public static string FontsAddress(string wallId) => wallId + "/symbols/fonts";

        // Load the wall's libraries (once per wall id), waiting for each
        public IEnumerator Load(string wallId) => Run(wallId, false);

        // The same load, finished before it returns
        public void LoadNow(string wallId)
        {
            var run = Run(wallId, true);
            while (run.MoveNext()) { }
        }

        // Give the libraries back
        public void Release()
        {
            if (_icons.IsValid()) Addressables.Release(_icons);
            if (_fonts.IsValid()) Addressables.Release(_fonts);
            _icons = default;
            _fonts = default;
            Icons = null;
            Fonts = null;
            _loadedFor = null;
        }

        // Each library: its address asked first (a wall without one is a normal case, and loading an unknown key logs an error),
        // then loaded; `now` waits on each handle instead of yielding it
        private IEnumerator Run(string wallId, bool now)
        {
            if (_loadedFor == wallId) yield break;
            Release();
            _loadedFor = wallId;
            if (string.IsNullOrWhiteSpace(wallId)) yield break;

            var icons = Addressables.LoadResourceLocationsAsync(IconsAddress(wallId), typeof(SpriteKeyLibrary));
            if (now) icons.WaitForCompletion(); else yield return icons;
            if (Known(icons))
            {
                _icons = Addressables.LoadAssetAsync<SpriteKeyLibrary>(IconsAddress(wallId));
                if (now) _icons.WaitForCompletion(); else yield return _icons;
                Icons = _icons.Status == AsyncOperationStatus.Succeeded ? _icons.Result : null;
            }

            var fonts = Addressables.LoadResourceLocationsAsync(FontsAddress(wallId), typeof(FontKeyLibrary));
            if (now) fonts.WaitForCompletion(); else yield return fonts;
            if (Known(fonts))
            {
                _fonts = Addressables.LoadAssetAsync<FontKeyLibrary>(FontsAddress(wallId));
                if (now) _fonts.WaitForCompletion(); else yield return _fonts;
                Fonts = _fonts.Status == AsyncOperationStatus.Succeeded ? _fonts.Result : null;
            }
        }

        // True when the lookup found the address; the lookup's handle is given back
        private static bool Known(AsyncOperationHandle<IList<IResourceLocation>> where)
        {
            bool known = where.Status == AsyncOperationStatus.Succeeded && where.Result != null && where.Result.Count > 0;
            Addressables.Release(where);
            return known;
        }
    }
}
