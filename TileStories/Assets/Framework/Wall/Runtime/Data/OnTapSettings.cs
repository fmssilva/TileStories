// On tap's app settings (app/on-tap.json, Editor 1.3 On tap).
// Three item lists over the action registry (buttons OT-11, media slot, found), an item's icon a function id ("" = the action's own; Data cannot see TsIcons);
// its float as a wall panel (world, 2.7 In the world) and the composer's Recipe and part cells (1.3.5, OnTapComposeRule).
using System;
using System.Collections.Generic;
using TileStories.Services;

namespace TileStories.Data
{
    [Serializable]
    public class OnTapSettings
    {
        public List<ItemRef> buttons = new()
        {
            new ItemRef("guide", "", "tap_guide"), new ItemRef("card", "about", "tap_about"),
            new ItemRef("media", "", "tap_media"), new ItemRef("save", "", "tap_save"),
        };
        public List<ItemRef> media = new()
        {
            new ItemRef("then_now", "before_after", "tap_then_now"), new ItemRef("gallery", "gallery", "tap_gallery"),
            new ItemRef("model_screen", "model_3d", "tap_3d"), new ItemRef("pano", "view_360", "tap_360"),
        };
        public List<ItemRef> found = new()
        {
            new ItemRef("card", "about", "tap_about"), new ItemRef("save", "", "tap_save"), new ItemRef("take", "arrow", "tap_take"),
        };
        public WorldCell world = new();
        [Scoped(ScopeKind.Design)]
        public List<ScopeCell> recipe = new();
        public List<TapComposeCells> compose = new();
    }

    [Serializable]
    public class TapComposeCells
    {
        public string part = "";
        [Scoped(ScopeKind.Design)]
        public List<ScopeCell> cells = new();
    }
}
