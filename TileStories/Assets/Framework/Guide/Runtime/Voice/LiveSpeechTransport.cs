using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace TileStories.Guide
{
    // The live voice's network edge: one SSML sentence in, its MP3 out (or why not). AzureSpeechTransport is the app's (Azure's REST
    // voice); tests hand a replay transport that serves a real rendered clip, so the cache, the order and the hand-on run on real
    // code. The Speech SDK (word times from the service) could stand behind the same seam later.
    public interface ILiveSpeechTransport
    {
        // Ask for the sentence's audio; the coroutine ends with `result` filled
        IEnumerator Synthesize(string ssml, LiveSpeechResult result);
    }

    // One request's answer: the audio, or the error (never the key), and whether it ran past its timeout
    public sealed class LiveSpeechResult
    {
        public byte[] Audio;
        public string Error = "";
        public bool TimedOut;
        public long Ms;

        public bool Ok => Audio != null && Audio.Length > 0 && Error == "";
    }

    // Azure's REST text to speech (POST <region>.tts.speech.microsoft.com/cognitiveservices/v1). The key and region are read at each
    // request from the caller's functions (the device's secret store) and go only into the request's header; nothing here logs them.
    public sealed class AzureSpeechTransport : ILiveSpeechTransport
    {
        private readonly Func<string> _key, _region;
        private readonly int _timeoutS;

        public AzureSpeechTransport(Func<string> key, Func<string> region, int timeoutS)
        {
            _key = key;
            _region = region;
            _timeoutS = Math.Max(1, timeoutS);
        }

        public IEnumerator Synthesize(string ssml, LiveSpeechResult result)
        {
            string key = _key?.Invoke(), region = _region?.Invoke();
            if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(region))
            {
                result.Error = "no Azure key or region on this device";
                yield break;
            }
            float t0 = Time.realtimeSinceStartup;
            using (var req = new UnityWebRequest(LiveVoiceRule.Endpoint(region), UnityWebRequest.kHttpVerbPOST))
            {
                req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(ssml ?? ""));
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("Ocp-Apim-Subscription-Key", key);
                req.SetRequestHeader("Content-Type", "application/ssml+xml");
                req.SetRequestHeader("X-Microsoft-OutputFormat", LiveVoiceRule.OutputFormat);
                req.SetRequestHeader("User-Agent", "TileStories");
                req.timeout = _timeoutS;
                yield return req.SendWebRequest();
                result.Ms = (long)((Time.realtimeSinceStartup - t0) * 1000);
                if (req.result == UnityWebRequest.Result.Success)
                {
                    result.Audio = req.downloadHandler.data;
                    if (result.Audio == null || result.Audio.Length == 0) result.Error = "Azure answered with no audio";
                }
                else
                {
                    result.TimedOut = req.result == UnityWebRequest.Result.ConnectionError && result.Ms >= _timeoutS * 1000L - 50;
                    result.Error = "Azure: " + (req.responseCode > 0 ? "HTTP " + req.responseCode : req.error ?? "no answer");
                }
            }
        }
    }
}
