// On tap's app settings (app/on-tap.json): its item lists, its In the world cell and composer cells
using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    // App > Screens > On tap (Editor node 1.3 app.screens.on-tap; the Lab's D.app.onTap, rounds M2 and L2b): three item lists over the
    // app's one action registry (Services' ItemRef: an action, its icon and words over the action's own, On/Off), its float as a wall
    // panel (world: Marker Config > 2.7 On tap > In the world), and the composer's cells (1.3.5: OnTapComposeRule): the Recipe and each part's override.
    //   - buttons: the row a tap shows, left to right (OT-11: Guide · About · Media · Save) (at most OnTapRule.RowMax shown, more a warning); "media" is the media slot;
    //   - media: what the media slot offers (one medium: its own button; several: Media and its chooser);
    //   - found: the summary card's row when a place picked in the search is off the screen.
    [Serializable]
    public class OnTapSettings
    {
        public List<ItemRef> buttons = new()
        {
            new ItemRef("guide", "sparkles", "tap_guide"), new ItemRef("card", "info", "tap_about"),
            new ItemRef("media", "image", "tap_media"), new ItemRef("save", "heart", "tap_save"),
        };
        public List<ItemRef> media = new()
        {
            new ItemRef("then_now", "compare", "tap_then_now"), new ItemRef("gallery", "gallery", "tap_gallery"),
            new ItemRef("model_screen", "ar", "tap_3d"), new ItemRef("pano", "compass", "tap_360"),
        };
        public List<ItemRef> found = new()
        {
            new ItemRef("card", "info", "tap_about"), new ItemRef("save", "heart", "tap_save"), new ItemRef("take", "route", "tap_take"),
        };
        // The float as a wall panel (class "panel"): turn, size, under a control, line at most; empty fields inherit (WorldClassResolver)
        public WorldCell world = new();
        // the Recipe: a design cell per style x mode (a recipe key); empty = the style's own (Premium Plaque, Playful Balloon bunch)
        [Scoped(ScopeKind.Design)]
        public List<ScopeCell> recipe = new();
        // each part's override: design cells per style x mode, "recipe" or one of the part's options; a part not listed = the recipe's
        public List<TapComposeCells> compose = new();
    }

    // One part's override cells (D.app.onTap.compose.<part>; JsonUtility reads no dictionary): the part key (OnTapComposeRule.Order)
    [Serializable]
    public class TapComposeCells
    {
        public string part = "";
        [Scoped(ScopeKind.Design)]
        public List<ScopeCell> cells = new();
    }
}
