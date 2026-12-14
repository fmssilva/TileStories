using System;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Media
{
    // An animation playing in place over the item's picture (md-08; MD-559, 116, 139, 140, 153): its clock, its row, «Again».
    // The base picture stays; the overlay keeps the animation's time (mute: never a player of the playback, MD-506, 527), loops by the
    // record or the look (AnimationViewRule.Loops) and ends a one-shot on «Again». Its kind row: play/pause · the progress (a slider the
    // visitor drags) · «0:08 / 0:20» · Style (with styles). What the look draws is a renderer's (Painter: the Wall Life views, U-MD9b);
    // with none registered the frame shows only the picture under it.
    public sealed class AnimationOverlay
    {
        public const string Block = "md-anim";
        public const float DefaultLength = 20f;

        // The Wall Life renderer's seam (U-MD9b): draws `record`'s look at `time` seconds into `layer`; null = nothing drawn yet
        public static Action<MediaRecord, VisualElement, float> Painter;

        public MediaRecord Record { get; private set; }
        public VisualElement Layer { get; }
        public TsIconButton Again { get; }
        public TsIconButton PlayKey { get; private set; }
        public TsSlider Progress { get; private set; }
        public Label Time { get; private set; }
        public TsButton StyleKey { get; private set; }
        public float At { get; private set; }
        public bool Playing { get; private set; }
        public bool Loops { get; private set; }
        public bool Ended { get; private set; }
        public float Length => Record != null && Record.length > 0f ? Record.length : DefaultLength;

        public event Action Changed;

        public AnimationOverlay()
        {
            Layer = new VisualElement { name = "animation", pickingMode = PickingMode.Ignore };
            Layer.AddToClassList(Block);
            Again = new TsIconButton("again", "main", "l", () => { Seek(0f); Play(); }) { name = "again", Label = AppWords.Get("md_again") };
            Again.AddToClassList(Block + "__again");
            Again.style.display = DisplayStyle.None;
            Layer.Add(Again);
        }

        // Play `record` from its start (the list's row or Animate)
        public void Use(MediaRecord record)
        {
            Record = record;
            Loops = AnimationViewRule.Loops(record?.animation?.loops ?? "", null);
            At = 0f;
            Ended = false;
            Playing = record != null;
            Draw();
        }

        public void Stop()
        {
            Record = null;
            Playing = false;
            Ended = false;
            At = 0f;
            Draw();
        }

        public void Play()
        {
            if (Record == null) return;
            if (Ended) { At = 0f; Ended = false; }
            Playing = true;
            Draw();
        }

        public void Toggle()
        {
            if (Playing) { Playing = false; Draw(); }
            else Play();
        }

        public void Seek(float seconds)
        {
            At = Mathf.Clamp(seconds, 0f, Length);
            Ended = false;
            Draw();
        }

        public void Tick(float dt)
        {
            if (!Playing || Record == null) return;
            At += dt;
            if (At >= Length)
            {
                if (Loops) At %= Length;
                else { At = Length; Playing = false; Ended = true; }
            }
            Draw();
        }

        // The kind row while it plays: play/pause, the progress, the time, Style (with styles)
        public void BuildRow(VisualElement row)
        {
            row.Clear();
            PlayKey = new TsIconButton("pause", "main", "l", Toggle) { name = "key-play", tooltip = AppWords.Get("md_key_play"), focusable = false };
            PlayKey.AddToClassList(MediaItemPage.Block + "__key");
            row.Add(PlayKey);
            Progress = new TsSlider("", 0f) { name = "progress", ValueHidden = true };
            Progress.AddToClassList(Block + "__progress");
            Progress.Track.RegisterValueChangedCallback(e => Seek(e.newValue * Length));
            row.Add(Progress);
            Time = new Label { name = "time", pickingMode = PickingMode.Ignore };
            Time.AddToClassList(Block + "__time");
            row.Add(Time);
            int styles = Record?.animation?.styles?.Count ?? 0;
            StyleKey = new TsButton(AppWords.Get("md_style"), "glass", "s") { name = "key-style", Icon = "sparkle" };
            StyleKey.style.display = styles > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            row.Add(StyleKey);
            Draw();
        }

        private void Draw()
        {
            bool showAgain = AnimationViewRule.ShowsAgain(Loops, Ended);
            Again.style.display = showAgain ? DisplayStyle.Flex : DisplayStyle.None;
            Again.pickingMode = PickingMode.Position;
            if (PlayKey != null) PlayKey.Icon = Playing ? "pause" : "play";
            Progress?.Track.SetValueWithoutNotify(Length > 0f ? At / Length : 0f);
            if (Time != null) Time.text = "<b>" + AudioTimeRule.Format(At) + "</b> / " + AudioTimeRule.Format(Length);
            if (Record != null) Painter?.Invoke(Record, Layer, At);
            Changed?.Invoke();
        }
    }
}
