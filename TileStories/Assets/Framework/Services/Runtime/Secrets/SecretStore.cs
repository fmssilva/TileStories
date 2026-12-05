using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Android;

namespace TileStories.Services
{
    // The names of the secrets the app keeps on a device
    public static class SecretNames
    {
        // The Anthropic API key Ask uses on the developer's own device (_6.0 section 9): pasted once in a development build's
        // developer settings, never in the build, git or a log; unused until the guide's block
        public const string AskApiKey = "ask_api_key";

        // Azure's speech key and region for the guide's live voice (_6.0 M5a): pasted once in the same panel, kept the same way
        public const string AzureSpeechKey = "azure_speech_key";
        public const string AzureSpeechRegion = "azure_speech_region";
    }

    // A small store of secrets by name. A reader never logs a value; Has is what a status line shows.
    public interface ISecretStore
    {
        bool Has(string name);
        // The value, or null when none is stored
        string Get(string name);
        // Keep value under name (replacing one); false when the device refused
        bool Put(string name, string value);
        // Forget name; true when nothing is stored under it afterwards
        bool Remove(string name);
    }

    // Where this device keeps its secrets: Android's keystore on an Android phone, a memory store everywhere else (the Editor never
    // writes a secret to disk or EditorPrefs)
    public static class DeviceSecrets
    {
        // Editor Play Mode only: a name's value from the workspace's git-ignored local file (.secrets/keys.env), read by the Editor's
        // LocalSecretsFile (TileStories.Editor, never in a build); null everywhere else
        public static System.Func<string, string> LocalFile;

        // A store for this device; each call is a fresh handle on the same storage
        public static ISecretStore Open() =>
            Application.platform == RuntimePlatform.Android ? new AndroidKeystoreSecretStore() : new MemorySecretStore(LocalFile);
    }

    // Forgets everything with the object: the Editor's and the tests' store. `fallback` answers a name the store does not hold (the
    // Editor's local file); a stored or removed name never asks it
    public sealed class MemorySecretStore : ISecretStore
    {
        private readonly Dictionary<string, string> _values = new Dictionary<string, string>();
        private readonly HashSet<string> _removed = new HashSet<string>();
        private readonly System.Func<string, string> _fallback;

        public MemorySecretStore(System.Func<string, string> fallback = null) => _fallback = fallback;

        public bool Has(string name) => !string.IsNullOrEmpty(Get(name));
        public string Get(string name) =>
            _values.TryGetValue(name, out string v) ? v : _removed.Contains(name) ? null : _fallback?.Invoke(name);
        public bool Put(string name, string value) { _values[name] = value; _removed.Remove(name); return true; }
        public bool Remove(string name) { _values.Remove(name); _removed.Add(name); return true; }
    }

    // Android: the value is encrypted with an AES-GCM key that never leaves the Android Keystore and kept in the app's private
    // preferences (Plugins/Android/SecureKeyStore.java). Uninstalling the app deletes both.
    public sealed class AndroidKeystoreSecretStore : ISecretStore
    {
        private const string PluginClass = "pt.tilestories.secrets.SecureKeyStore";

        public bool Has(string name) => Call<bool>("has", name);
        public string Get(string name) => Call<string>("get", name);
        public bool Put(string name, string value) => Call<bool>("put", name, value);
        public bool Remove(string name) => Call<bool>("remove", name);

        // One static call on the plugin with the activity as its context
        private static T Call<T>(string method, params object[] args)
        {
            using (var plugin = new AndroidJavaClass(PluginClass))
            {
                var all = new object[args.Length + 1];
                all[0] = AndroidApplication.currentActivity;
                args.CopyTo(all, 1);
                return plugin.CallStatic<T>(method, all);
            }
        }
    }
}
