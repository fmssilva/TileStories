using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Media
{
    // One item page's way to its sound: Média's audio or video owner.
    // Play/pause, -10/+10, seek, speed, time and length, the video's frame; what plays keeps playing (the Mini takes it).
    public sealed class ItemPlayback : IDisposable
    {
        public const float Skip = 10f;

        private readonly IMediaAudio _audio;
        private readonly IMediaVideo _video;
        private readonly AudioTrack _audioTrack;
        private readonly VideoTrack _videoTrack;
        private float _pending = -1f;

        public MediaRecord Record { get; }
        public bool IsVideo { get; }

        public ItemPlayback(MediaRecord record, IMediaAudio audio, IMediaVideo video)
        {
            Record = record;
            IsVideo = MediaKindsRule.KindOf(record) == MediaRecordKinds.Video;
            _audio = audio;
            _video = video;
            string poi = PoiOf(record);
            string title = MediaItemPage.Name(record);
            if (IsVideo) _videoTrack = new VideoTrack(poi, record?.file, title, true);
            else _audioTrack = new AudioTrack(poi, record?.file, title);
            if (IsVideo && _video != null) _video.Changed += Relay;
            if (!IsVideo && _audio != null) _audio.Changed += Relay;
        }

        public static string PoiOf(MediaRecord record) => "md:" + (record?.id ?? "");

        public event Action Changed;

        public bool HasOwner => IsVideo ? _video != null : _audio != null;
        public bool Mine => IsVideo ? _video != null && _video.IsCurrent(_videoTrack) : _audio != null && _audio.IsCurrent(_audioTrack);
        public bool Playing => Mine && (IsVideo ? _video.State == MediaVideoState.Playing : _audio.State == MediaAudioState.Playing);
        public float Position => Mine ? (IsVideo ? _video.Position : _audio.Position) : Mathf.Max(0f, _pending);
        public float Length
        {
            get
            {
                float owner = Mine ? (IsVideo ? _video.Length : _audio.Length) : 0f;
                return owner > 0f ? owner : Mathf.Max(0f, Record?.length ?? 0f);
            }
        }
        public float Speed => IsVideo ? _video?.Speed ?? AudioSpeedRule.Normal : _audio?.Speed ?? AudioSpeedRule.Normal;
        public bool HasFrame => IsVideo && Mine && _video.HasFrame;
        public Texture Frame => HasFrame ? _video.Texture : null;

        public void Toggle()
        {
            if (!HasOwner) return;
            bool starts = !Mine;
            if (IsVideo) _video.Toggle(_videoTrack);
            else _audio.Toggle(_audioTrack);
            if (starts && _pending > 0f && Mine) Seek(_pending);
            if (Mine) _pending = -1f;
        }

        public void Pause()
        {
            if (!Playing) return;
            if (IsVideo) _video.Pause();
            else _audio.Pause();
        }

        public void Seek(float seconds)
        {
            float at = Mathf.Clamp(seconds, 0f, Length > 0f ? Length : seconds);
            if (!Mine) { _pending = at; Changed?.Invoke(); return; }
            if (IsVideo) _video.Seek(at);
            else _audio.Seek(at);
        }

        public void Step(float by) => Seek(Position + by);

        public void NextSpeed(string preset)
        {
            var options = AudioSpeedRule.OptionsOf(preset);
            if (options.Count < 2) return;
            float next = AudioSpeedRule.Next(options, Speed);
            if (IsVideo) _video?.SetSpeed(next);
            else _audio?.SetSpeed(next);
        }

        public void Dispose()
        {
            if (_video != null) _video.Changed -= Relay;
            if (_audio != null) _audio.Changed -= Relay;
        }

        private void Relay() => Changed?.Invoke();

        public static IReadOnlyList<ChapterRule.Chapter> ChaptersOf(MediaRecord record, float length)
        {
            var rows = new List<(float At, string Label)>();
            if (record?.chapters != null)
                foreach (var c in record.chapters)
                    if (c != null) rows.Add((c.at, PlaceText.Visitor.Of(c.name)));
            return ChapterRule.From(rows, length);
        }
    }
}
