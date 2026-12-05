using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Guide
{
    // One rendered line from a voice pack (Addressables, the group voice-<set>-<lang>; Guide kit README section 3 "The voice"): the
    // set's manifest for the language, the line found by what it says (VoiceLineKey), then its clip. Holds both handles until Release,
    // so the clip stays loaded while it plays. A line the pack lacks is a Failure, never an exception: GuideVoiceService then hands the
    // line on (the live voice, else the words alone).
    public sealed class VoicePackLoader
    {
        private AsyncOperationHandle<TextAsset> _manifestHandle;
        private AsyncOperationHandle<AudioClip> _clip;
        private string _set = "", _lang = "";

        // The pack's manifest for the language (null before LoadManifest, or when the pack is missing)
        public VoiceSetManifest Manifest { get; private set; }
        public VoiceLineFound Found { get; private set; }
        public AudioClip Clip { get; private set; }

        // Why the line has no clip ("" when it has one)
        public string Failure { get; private set; } = "";

        // Load the clip of `text` from the set's pack for the language
        public IEnumerator Load(string set, string lang, string text, string recipe = "")
        {
            yield return LoadManifest(set, lang);
            if (Manifest != null) yield return LoadClip(text, recipe);
        }

        // Load the set's manifest for the language (kept until Release; loading the same one again does nothing)
        public IEnumerator LoadManifest(string set, string lang)
        {
            if (Manifest != null && _set == set && _lang == lang) { ReleaseClip(); yield break; }
            Release();
            _set = set ?? "";
            _lang = lang ?? "";
            string manifestAddress = VoiceLineKey.ManifestAddressOf(set, lang);
            // - asked for its locations first: a missing pack is a normal case, and LoadAssetAsync on an unknown key logs an error
            var where = Addressables.LoadResourceLocationsAsync(manifestAddress, typeof(TextAsset));
            yield return where;
            bool known = where.Status == AsyncOperationStatus.Succeeded && where.Result != null && where.Result.Count > 0;
            Addressables.Release(where);
            if (!known)
            {
                Failure = "no voice pack " + set + "/" + lang;
                yield break;
            }
            _manifestHandle = Addressables.LoadAssetAsync<TextAsset>(manifestAddress);
            yield return _manifestHandle;
            if (_manifestHandle.Status != AsyncOperationStatus.Succeeded || _manifestHandle.Result == null)
            {
                Failure = "the voice pack " + set + "/" + lang + " did not load";
                yield break;
            }
            Manifest = JsonUtility.FromJson<VoiceSetManifest>(_manifestHandle.Result.text);
        }

        // Load the clip of `text` from the manifest loaded last
        public IEnumerator LoadClip(string text, string recipe = "")
        {
            ReleaseClip();
            if (Manifest == null)
            {
                if (Failure == "") Failure = "no voice pack " + _set + "/" + _lang;
                yield break;
            }
            Found = VoiceLineKey.Find(VoiceLineKey.Index(Manifest.lines), _lang, text, recipe);
            if (Found == null)
            {
                Failure = "the pack " + _set + "/" + _lang + " has no recording of this line";
                yield break;
            }
            _clip = Addressables.LoadAssetAsync<AudioClip>(VoiceLineKey.AddressOf(_set, _lang, Found.Entry.key));
            yield return _clip;
            if (_clip.Status != AsyncOperationStatus.Succeeded || _clip.Result == null)
            {
                Failure = "the clip " + Found.Entry.key + " did not load";
                Found = null;
                yield break;
            }
            Clip = _clip.Result;
            Failure = "";
        }

        // Give the clip back (the manifest stays)
        public void ReleaseClip()
        {
            if (_clip.IsValid()) Addressables.Release(_clip);
            _clip = default;
            Found = null;
            Clip = null;
            Failure = "";
        }

        // Give the pack's assets back
        public void Release()
        {
            ReleaseClip();
            if (_manifestHandle.IsValid()) Addressables.Release(_manifestHandle);
            _manifestHandle = default;
            Manifest = null;
            _set = _lang = "";
        }
    }
}
