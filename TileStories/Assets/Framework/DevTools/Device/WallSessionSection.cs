// The dev panel's Wall session section: lose, find, a phone without AR, heavy load
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Wall;
using static TileStories.DevTools.DevPanelParts;

namespace TileStories.DevTools
{
    // The dev panel's "Wall session" section (M3c; developer English; development builds only, as the whole panel):
    //   - Lose the wall: the AR session host's device stand-in says the device lost tracking (Lost; the markers fade after 1 s, the hint);
    //   - Find the wall: the device's own tracking again (Relocalising until the tracker's next lock, then Tracking, same markers);
    //   - Phone without AR: the host's no-AR stand-in (App > 1.3.4 > A phone without AR: the flat wall or Explore); again: off;
    //   - Heavy load: the effect director reads a planted 50 ms frame (over the frame guard's 33 ms budget): after 2 s the Wall Life
    //     loops drop to Calm (still); Heavy load again, and 10 s later they come back (M3h);
    //   - the state, the hint and whether the flat wall shows, the frame guard's steps and the phone's tier, every 250 ms.
    // Turn off: Find the wall, Phone without AR again, Heavy load again; nothing is saved, a restart forgets them.
    public sealed class WallSessionSection : VisualElement
    {
        // The planted frame time over the guard's budget (ms)
        public const double HeavyFrameMs = 50;

        public Button LoseButton { get; }
        public Button FindButton { get; }
        public Button NoArButton { get; }
        public Button HeavyButton { get; }
        public Label Readout { get; }

        public WallSessionSection()
        {
            name = "wall-session";
            Add(Text("Stands in for the device: lose the wall, find it again, behave as a phone without AR, or a heavy load (nothing saved).", 12, Dim));
            LoseButton = Action("Lose the wall", "wall-lose", Lose);
            FindButton = Action("Find the wall", "wall-find", Find);
            NoArButton = Action("Phone without AR", "wall-noar", ToggleNoAr);
            HeavyButton = Action("Heavy load", "wall-heavy", ToggleHeavy);
            Add(Buttons(8, 100, LoseButton, FindButton));
            Add(Buttons(2, 100, NoArButton, HeavyButton));
            Readout = Text("No wall.", 13, Color.white, "wall-session-readout");
            Readout.style.marginTop = 8;
            Add(Readout);
            schedule.Execute(Refresh).Every(250);
        }

        private static WallSession Session() => Object.FindAnyObjectByType<WallSession>();

        private static WallArSessionHost Host()
        {
            var session = Session();
            return session != null ? WallArSessionHost.Of(session) : null;
        }

        private static EffectDirector Director()
        {
            var session = Session();
            return session != null ? EffectDirector.Of(session) : null;
        }

        public void Lose()
        {
            var host = Host();
            if (host != null) host.DeviceStandIn = DeviceTracking.None;
            Refresh();
        }

        public void Find()
        {
            var host = Host();
            if (host != null) host.DeviceStandIn = null;
            Refresh();
        }

        public void ToggleNoAr()
        {
            var host = Host();
            if (host != null) host.NoArStandIn = !host.NoArStandIn;
            Refresh();
        }

        public void ToggleHeavy()
        {
            var d = Director();
            if (d != null) d.PlantedFrameMs = d.PlantedFrameMs.HasValue ? (double?)null : HeavyFrameMs;
            Refresh();
        }

        private void Refresh()
        {
            var host = Host();
            var d = Director();
            Mark(LoseButton, host != null && host.DeviceStandIn == DeviceTracking.None);
            Mark(NoArButton, host != null && host.NoArStandIn);
            Mark(HeavyButton, d != null && d.PlantedFrameMs.HasValue);
            Readout.text = host == null ? "No wall."
                : "State: " + WallArSession.NameOf(host.State) + (host.Flat ? " (flat wall)" : "") + "  steady " + host.WallSteady
                  + "  content " + host.ContentShown + "\nHint: " + host.Hint
                  + (d == null ? "" : "\nEffects: guard steps " + d.Player.Guard.Steps + ", floor " + (d.Player.Floor.HasValue ? d.Player.Floor.Value.ToString() : "none")
                     + ", tier " + AppDevice.Tier + ", " + d.Player.Uses.Count + " uses");
        }
    }
}
