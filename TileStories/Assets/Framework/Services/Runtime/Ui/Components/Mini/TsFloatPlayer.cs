// The Float player: a playing video left small at the top right.
// A glass panel (MD-590): the frame, then a row of its play key, the progress over the time, and its close key.
// The client owns what plays (its play, close and reopen); the kit owns the face.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace TileStories.Services
{
    public sealed class TsFloatPlayer
    {
        public const string Block = "ts-float-player";

        public TsPanel Root { get; }
        public Image Frame { get; }
        public TsIconButton PlayKey { get; }
        public TsProgress Progress { get; }
        public TsText Time { get; }
        public TsIconButton CloseKey { get; }

        public TsFloatPlayer(Texture2D poster, Action play, Action close, Action reopen, string playName, string closeName)
        {
            Root = new TsPanel("glass") { name = "float-player" };
            Root.AddToClassList(Block);
            Frame = new Image { name = "frame", scaleMode = ScaleMode.ScaleAndCrop };
            Frame.AddToClassList(Block + "__frame");
            Frame.AddToClassList(TsMediaFrame.Letterbox);
            if (poster != null) TsMediaFrame.Show(Frame, poster);
            TsTap.Hook(Frame, () => reopen?.Invoke(), look: TsTap.Looks.None);
            Root.Add(Frame);
            var row = new VisualElement { name = "row" };
            row.AddToClassList(Block + "__row");
            PlayKey = new TsIconButton(TsIcons.Pause, "glass", "s", play) { name = "float-play", tooltip = playName ?? "" };
            row.Add(PlayKey);
            var words = new VisualElement { pickingMode = PickingMode.Ignore };
            words.AddToClassList(Block + "__words");
            Progress = new TsProgress("bar", 0f) { name = "progress", Thin = true };
            words.Add(Progress);
            Time = new TsText("", "small") { name = "time", pickingMode = PickingMode.Ignore };
            Time.AddToClassList(Block + "__time");
            words.Add(Time);
            row.Add(words);
            CloseKey = new TsIconButton(TsIcons.Close, "glass", "s", close) { name = "float-close", tooltip = closeName ?? "" };
            row.Add(CloseKey);
            Root.Add(row);
        }
    }
}
