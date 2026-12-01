using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using TileStories.Data;

namespace TileStories.Wall
{
    // Reads a wall's runtime files from StreamingAssets, on every platform
    public static class WallConfigLoader
    {
        // Load and parse a wall's runtime config from StreamingAssets (relativePath under it, "LivingRoom/config.json")
        public static IEnumerator LoadFromStreamingAssets(string relativePath, Action<WallConfigData> onLoaded)
        {
            string json = null;
            yield return LoadText(relativePath, text => json = text);
            if (json == null)
            {
                onLoaded?.Invoke(null);
                yield break;
            }

            var config = JsonUtility.FromJson<WallConfigData>(json);
            if (config == null)
            {
                Debug.LogError("[WallConfigLoader] Failed to parse wall config JSON.");
            }

            onLoaded?.Invoke(config);
        }

        // Read one text file from StreamingAssets (a jar: URL on Android goes through UnityWebRequest); null when it is missing
        public static IEnumerator LoadText(string relativePath, Action<string> onLoaded, bool logMissing = true)
        {
            var fullPath = Path.Combine(Application.streamingAssetsPath, relativePath);

            if (fullPath.Contains("://") || fullPath.StartsWith("jar:"))
            {
                using var req = UnityWebRequest.Get(fullPath);
                yield return req.SendWebRequest();

                if (req.result != UnityWebRequest.Result.Success)
                {
                    if (logMissing) Debug.LogError($"[WallConfigLoader] Failed to load {fullPath} ({req.error})");
                    onLoaded?.Invoke(null);
                    yield break;
                }

                onLoaded?.Invoke(req.downloadHandler.text);
                yield break;
            }

            if (!File.Exists(fullPath))
            {
                if (logMissing) Debug.LogError($"[WallConfigLoader] File not found at: {fullPath}");
                onLoaded?.Invoke(null);
                yield break;
            }

            onLoaded?.Invoke(File.ReadAllText(fullPath));
        }
    }
}