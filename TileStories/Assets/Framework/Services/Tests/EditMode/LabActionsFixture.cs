using System.Collections.Generic;
using System.Linq;
using TileStories.Services;

namespace TileStories.Editor.Tests
{
    // The Lab's 11 registered actions (screen/router.js: card, tour, guide, ask; screen/you.js: save; world/on-tap.js: media;
    // media/compare.js, gallery.js, model.js, panorama.js: then_now, gallery, model_screen, pano; world/route-mine.js: take), with
    // their names, icons, words, offers and stays as the Lab declares them. A place's facts stand for what each domain reads (its
    // card's blocks, its route): "then_now", "gallery", "model", "pano", "walkable". Each run is recorded in ran. The media slot is
    // On tap's (M3: OnTapRule.MediaSlot); without one given, it is offered when the place has any medium.
    public static class LabActionsFixture
    {
        public static readonly string[] MediaFacts = { "then_now", "gallery", "model", "pano" };

        // D.app.onTap's three lists, as the Lab ships them
        public static List<ItemRef> Buttons() => new List<ItemRef>
        {
            new ItemRef("card", "lines", "tap_story"), new ItemRef("guide", "sparkles", "tap_guide"),
            new ItemRef("save", "heart", "tap_save"), new ItemRef("media", "image", "tap_media"),
        };

        public static List<ItemRef> Media() => new List<ItemRef>
        {
            new ItemRef("then_now", "compare", "tap_then_now"), new ItemRef("gallery", "gallery", "tap_gallery"),
            new ItemRef("model_screen", "ar", "tap_3d"), new ItemRef("pano", "compass", "tap_360"),
        };

        public static List<ItemRef> Found() => new List<ItemRef>
        {
            new ItemRef("card", "lines", "tap_story"), new ItemRef("save", "heart", "tap_save"), new ItemRef("take", "route", "tap_take"),
        };

        public static ActionContext Place(string id, params string[] facts) => new ActionContext { Place = id, Card = id, Host = "on tap", Facts = facts };

        public static ActionRegistry Registry(List<string> ran = null, System.Func<ActionRegistry, ActionDef> mediaSlot = null)
        {
            ran = ran ?? new List<string>();
            var r = new ActionRegistry();
            System.Func<ActionContext, bool> Log(string key) => c =>
            {
                ran.Add(key + ":" + c.Place);
                return true;
            };
            var place = new[] { ActionScope.Place };
            r.Register(new ActionDef("card", "Open the card", "lines", "tap_story", Log("card"), role: ActionRole.Story));
            r.Register(new ActionDef("tour", "Start a tour here", "tour", "tap_guide", Log("tour"), role: ActionRole.Guide));
            r.Register(new ActionDef("guide", "The guide on this place (its tour, else Ask)", "sparkles", "tap_guide", Log("guide"), role: ActionRole.Guide));
            r.Register(new ActionDef("ask", "Ask the guide", "chat", "tap_guide", Log("ask"), role: ActionRole.Guide));
            r.Register(new ActionDef("save", "Save to My list", "heart", "tap_save", Log("save"), stays: true, role: ActionRole.Save));
            r.Register(mediaSlot != null ? mediaSlot(r) : new ActionDef("media", "The place's media (one: its own button; several: Media and its chooser)", "image", "tap_media",
                Log("media"), offers: c => MediaFacts.Any(c.Has), stays: true, scopes: place, role: ActionRole.Media));
            r.Register(new ActionDef("then_now", "Then & now", "compare", "tap_then_now", Log("then_now"), offers: c => c.Has("then_now"), scopes: place, role: ActionRole.Media));
            r.Register(new ActionDef("gallery", "Gallery", "gallery", "tap_gallery", Log("gallery"), offers: c => c.Has("gallery"), scopes: place, role: ActionRole.Media));
            r.Register(new ActionDef("model_screen", "3D viewer", "ar", "tap_3d", Log("model_screen"), offers: c => c.Has("model"), scopes: place, role: ActionRole.Media));
            r.Register(new ActionDef("pano", "360 view", "compass", "tap_360", Log("pano"), offers: c => c.Has("pano"), scopes: place, role: ActionRole.Media));
            r.Register(new ActionDef("take", "Take me there (a route of one place)", "route", "tap_take", Log("take"), offers: c => c.Has("walkable"), scopes: place, role: ActionRole.Story));
            return r;
        }
    }
}
