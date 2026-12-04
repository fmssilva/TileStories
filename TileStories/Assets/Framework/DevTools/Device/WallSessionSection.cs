// The dev panel's Wall session section: lose, find, a phone without AR
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Wall;
using static TileStories.DevTools.DevPanelParts;

namespace TileStories.DevTools
{
    // The dev panel's "Wall session" section (M3c; developer English; development builds only, as the whole panel):
    //   - Lose the wall: the AR session host's device stand-in says the device lost tracking (Lost; the markers fade after 1 s, the hint);
    //   - Find the wall: the device's own tracking again (Relocalising until the tracker's next lock, then Tracking, same markers);
    //   - Phone without AR: the host's no-AR stand-in (App > 1.3.4 > A phone without AR: the flat wall or Explore); again: off;
    //   - the state, the hint and whether the flat wall shows, every 250 ms.
    // Turn off: Find the wall, and Phone without AR again; nothing is saved, a restart forgets both.
    public sealed class WallSessionSection : VisualElement
    {
        public Button LoseButton { get; }
        public Button FindButton { get; }
        public Button NoArButton { get; }
        public Label Readout { get; }

        public WallSessionSection()
        {
            name = "wall-session";
            Add(Text("Stands in for the device: lose the wall, find it again, or behave as a phone without AR (nothing saved).", 12, Dim));
            LoseButton = Action("Lose the wall", "wall-lose", Lose);
            FindButton = Action("Find the wall", "wall-find", Find);
            NoArButton = Action("Phone without AR", "wall-noar", ToggleNoAr);
            Add(Buttons(8, 100, LoseButton, FindButton));
            Add(Buttons(2, 100, NoArButton));
            Readout = Text("No wall.", 13, Color.white, "wall-session-readout");
            Readout.style.marginTop = 8;
            Add(Readout);
            schedule.Execute(Refresh).Every(250);
        }

        private static WallArSessionHost Host()
        {
            var session = Object.FindAnyObjectByType<WallSession>();
            return session != null ? WallArSessionHost.Of(session) : null;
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

        private void Refresh()
        {
            var host = Host();
            Mark(LoseButton, host != null && host.DeviceStandIn == DeviceTracking.None);
            Mark(NoArButton, host != null && host.NoArStandIn);
            Readout.text = host == null ? "No wall."
                : "State: " + WallArSession.NameOf(host.State) + (host.Flat ? " (flat wall)" : "") + "  steady " + host.WallSteady
                  + "  content " + host.ContentShown + "\nHint: " + host.Hint;
        }
    }
}
