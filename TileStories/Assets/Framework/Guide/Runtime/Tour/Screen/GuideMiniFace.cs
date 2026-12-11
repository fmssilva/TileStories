using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Guide
{
    // The guide's face of the Mini (the Lab's mini-player.js while the guide speaks): the place's name with "Step n of m", the capsule
    // (ring = progress, a tap pauses or resumes) and -10 s (and Stop with the Stop controls), the caption row (the sentence being said),
    // the picture box of a step that points at a block with a picture. It wants the Mini while a tour plays. X while it speaks asks first
    // or stops at once as the guide's Stop says (MiniRule.CloseAsks). It reads the tour host; it holds no tour state.
    public sealed class GuideMiniFace : IMiniFace
    {
        public const string CapsuleName = "mini-capsule", BackName = "mini-back10", StopName = "mini-stop";

        private readonly Func<GuideTourHost> _host;
        private readonly Func<TourSettings> _settings;
        private TsMini _mini;
        private GuideCapsule _capsule;
        private TsIconButton _back, _stop;
        private string _controls = "", _popStep = "";
        private Texture2D _popPicture;
        private string _popPath = "";

        public GuideMiniFace(Func<GuideTourHost> host, Func<TourSettings> settings)
        {
            _host = host;
            _settings = settings;
        }

        public MiniFace Kind => MiniFace.Guide;

        // The visitor's Captions (Settings > The guide); on until the Settings page has the switch
        public Func<bool> CaptionsOn { get; set; } = () => true;

        // A picture of the wall's media by path (the card's media source), and the place's block whose step it is; null: no picture box
        public Func<string, Texture2D> LoadImage { get; set; }
        public Action<string> ReleaseImage { get; set; }

        // X was tapped while the guide speaks: true = ask first ("Stop the visit?"), false = stop at once
        public event Action<bool> CloseTapped;

        // The name or the line was tapped with the card face's job: open the card on the screen (the place's id)
        public event Action<string> OpenRequested;

        // The picture box was tapped: the place's id and the block's key to open the card at
        public event Action<string, string> PopRequested;

        public bool Playing => _host()?.Runner?.Playing == true;
        public bool Wants => Playing;

        public GuideCapsule Capsule => _capsule;

        public void Bind(TsMini mini)
        {
            _mini = mini;
            _controls = "";
            mini.CloseTapped += OnClose;
            mini.OpenTapped += OnName;
            mini.PopTapped += OnPop;
        }

        public void Release(TsMini mini)
        {
            mini.CloseTapped -= OnClose;
            mini.OpenTapped -= OnName;
            mini.PopTapped -= OnPop;
            DropPop();
            _popStep = "";
            _capsule = null;
            _back = _stop = null;
            _mini = null;
            var host = _host();
            if (host?.Caption != null) host.Caption.Suppressed = false;
        }

        public void Tick(TsMini mini)
        {
            var host = _host();
            var runner = host?.Runner;
            if (runner == null) return;
            var settings = _settings() ?? new TourSettings();
            string controls = settings.mini_ctl ?? MiniRule.ControlsPause;
            if (controls != _controls) Rebuild(mini, controls);
            if (host.Caption != null) host.Caption.Suppressed = true;
            bool paused = runner.Phase == TourPhase.Paused;
            string caption = CaptionOn() ? Sentence(host, runner) : "";
            bool captionRow = MiniRule.CaptionShows(true, CaptionsOn(), caption);
            string step = captionRow ? "" : AppWords.Get("mini_step").Replace("{0}", (runner.Index + 1).ToString()).Replace("{1}", runner.Steps.Count.ToString());
            mini.Name(PlaceText.Name(host.Place), step, null);
            mini.Caption(captionRow ? caption : "");
            if (_capsule != null)
            {
                _capsule.Progress = GuideMiniRule.Progress(runner.Index, runner.Steps.Count);
                _capsule.Paused = paused;
                _capsule.tooltip = AppWords.Get(paused ? "gcap_resume" : "gcap_pause");
            }
            mini.OpenButton.tooltip = AppWords.Get(controls == MiniRule.ControlsLine ? (paused ? "gcap_resume" : "gcap_pause") : "mini_open_here");
            mini.CloseButton.tooltip = AppWords.Get("card_close");
            // - the card's flow (WP-110): Up on the Mini -> the card at Half (the Name tap's way, OpenRequested)
            mini.End("up", AppWords.Get("mini_open_here"), () => OpenRequested?.Invoke(_host()?.Place?.id));
            DrawPop(mini, host, runner);
        }

        private bool CaptionOn() => CaptionsOn();

        private static string Sentence(GuideTourHost host, TourRunner runner)
        {
            var words = host.Caption?.Words.ToList();
            return GuideMiniRule.Sentence(words, Math.Max(0, runner.Word));
        }

        private void Rebuild(TsMini mini, string controls)
        {
            _controls = controls;
            mini.Controls.Clear();
            _capsule = null;
            _back = _stop = null;
            if (controls == MiniRule.ControlsLine) return;
            // - WP-108: back 10 s at the left of the guide's capsule
            _back = new TsIconButton("back10", "glass", "s", () => _host()?.Runner?.SeekBy(-TourRunner.SeekS)) { name = BackName };
            _back.tooltip = AppWords.Get("dock_back10");
            mini.Controls.Add(_back);
            _capsule = new GuideCapsule { name = CapsuleName, Voice = () => _host()?.Voice?.Player?.Level ?? 0f };
            _capsule.clicked += TogglePause;
            mini.Controls.Add(_capsule);
            if (MiniRule.StopButtonShown(controls, true))
            {
                _stop = new TsIconButton("stop", "glass", "s", () => CloseTapped?.Invoke(MiniRule.CloseAsks(true, _settings()?.stop_undo))) { name = StopName };
                _stop.tooltip = AppWords.Get("guide_stop_ask");
                mini.Controls.Add(_stop);
            }
        }

        private void TogglePause()
        {
            var runner = _host()?.Runner;
            if (runner == null) return;
            if (runner.Phase == TourPhase.Paused) runner.Resume();
            else runner.Pause();
        }

        private void OnClose() => CloseTapped?.Invoke(MiniRule.CloseAsks(Playing, _settings()?.stop_undo));

        private void OnName()
        {
            if (_controls == MiniRule.ControlsLine) TogglePause();
            else OpenRequested?.Invoke(_host()?.Place?.id);
        }

        private void OnPop()
        {
            var step = _host()?.Runner?.Step;
            if (step != null) PopRequested?.Invoke(_host().Place?.id, step.@ref);
        }

        private void DrawPop(TsMini mini, GuideTourHost host, TourRunner runner)
        {
            var step = runner.Step;
            string path = step == null ? "" : BlockMediaRule.ForStepRef(host.Place, step.@ref);
            string id = step?.id ?? "";
            if (id == _popStep) return;
            _popStep = id;
            DropPop();
            if (!MiniRule.ImageBoxShows(true, path != "") || LoadImage == null)
            {
                mini.Pop(null, "", "");
                return;
            }
            _popPath = path;
            _popPicture = LoadImage(path);
            mini.Pop(_popPicture, AppWords.Get("mpop_eyebrow"), StepTitle(host.Place, step));
        }

        private void DropPop()
        {
            if (_popPicture != null) ReleaseImage?.Invoke(_popPath);
            _popPicture = null;
            _popPath = "";
            _mini?.Pop(null, "", "");
        }

        private static string StepTitle(POIData place, GuideStep step)
        {
            if (step.@ref != null && step.@ref.StartsWith("b:"))
            {
                var block = place?.card?.blocks?.Find(b => b != null && b.key == step.@ref.Substring(2));
                var title = block?.fields?.Find(f => f != null && f.key == "title");
                string text = title == null ? "" : PlaceText.Visitor.Of(title.text);
                if (text != "") return text;
            }
            return PlaceText.Name(place);
        }
    }
}
