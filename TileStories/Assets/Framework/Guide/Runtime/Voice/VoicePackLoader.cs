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
    // so the clip stays loaded while it plays. A line the pack lacks is a Failure, never an exception: the step is then silent and
    // its words still show (the kit's GuideVoiceResolver adds the live and device voices with the guide's block).
    public sealed class VoicePackLoader
    {
        private AsyncOperationHandle<TextAsset> _manifest;
        private AsyncOperationHandle<AudioClip> _clip;

        public VoiceLineFound Found { get; private set; }
        public AudioClip Clip { get; private set; }
        // Why the line has no clip ("" when it has one)
        public string Failure { get; private set; } = "";

        // Load the clip of `text` from the set's pack for the language
        public IEnumerator Load(string set, string lang, string text, string recipe = "")
        {
            Release();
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

            _manifest = Addressables.LoadAssetAsync<TextAsset>(manifestAddress);
            yield return _manifest;
            if (_manifest.Status != AsyncOperationStatus.Succeeded || _manifest.Result == null)
            {
                Failure = "the voice pack " + set + "/" + lang + " did not load";
                yield break;
            }
            var manifest = JsonUtility.FromJson<VoiceSetManifest>(_manifest.Result.text);
            Found = VoiceLineKey.Find(VoiceLineKey.Index(manifest?.lines), lang, text, recipe);
            if (Found == null)
            {
                Failure = "the pack " + set + "/" + lang + " has no recording of this line";
                yield break;
            }

            _clip = Addressables.LoadAssetAsync<AudioClip>(VoiceLineKey.AddressOf(set, lang, Found.Entry.key));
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

        // Give the pack's assets back
        public void Release()
        {
            if (_clip.IsValid()) Addressables.Release(_clip);
            if (_manifest.IsValid()) Addressables.Release(_manifest);
            _clip = default;
            _manifest = default;
            Found = null;
            Clip = null;
            Failure = "";
        }
    }
}
