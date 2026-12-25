// The App tab's Item page demo (1.2.6): the item skeleton with data.
// U-KIT-ITEM. One moment per print (Moment): at rest, dragged, the magnets, hidden with ⌃, full with its commands and after their seconds,
// Animate playing its first, a point revealed, the item laid in the world; full stands on the picture, fitted and blurred (no world: U-WC2-6b). Only data, the look is the kit's.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using Page = TileStories.DevTools.ComponentGalleryHarness.Page;

namespace TileStories.DevTools
{
    public static class ComponentGalleryItemPage
    {
        public const string Owner = "item-demo";
        public const string Rest = "rest", Dragged = "dragged", Max = "max", Hidden = "hidden", Full = "full", Bare = "bare", Animate = "animate",
            Points = "points", World = "world";
        public static readonly string[] Moments = { Rest, Dragged, Max, Hidden, Full, Bare, Animate, Points, World };
        public const float DraggedCm = 6f;

        public static string Moment = Rest;
        public static TsItemPage Shown { get; private set; }

        public static bool Shows(Page page) => page == Page.DemoItem;

        public static VisualElement Build(Page page, Texture2D picture)
        {
            var host = new VisualElement { name = "item-demo-host" };
            host.AddToClassList("cg-page");
            var world = new VisualElement { name = "item-demo-world", pickingMode = PickingMode.Ignore };
            world.style.position = Position.Absolute;
            world.style.left = 0f;
            world.style.right = 0f;
            world.style.bottom = 0f;
            host.Add(world);
            var view = TsItemPage.NewView(host, "item-demo", "item-demo-page", Owner);
            view.PathRouter = () => new DemoPathRouter("Ribeira Palace", "Media");
            view.Open(null, "demo/item", "item");
            view.Bar.SetTitle("The royal procession");
            Shown = Fill(view, StateOf(Moment), picture, world);
            return host;
        }

        public static ItemPageState StateOf(string moment) => moment switch
        {
            Dragged => new ItemPageState { Mode = ItemSplitRule.Free, PanelCm = DraggedCm, LastMode = ItemSplitRule.Free, LastCm = DraggedCm },
            Max => new ItemPageState { Mode = ItemSplitRule.Max },
            Hidden => new ItemPageState { Mode = ItemSplitRule.Hidden },
            Full or Bare => new ItemPageState { Full = true },
            _ => new ItemPageState(),
        };

        public static TsItemPage Fill(PageView view, ItemPageState state, Texture2D picture, VisualElement world = null)
        {
            var item = new TsItemPage(view, state) { FullLine = "Picture · 1662", FullControlsS = Moment == Bare ? 0.05f : -1f };
            var frame = new Image { name = "demo-picture", image = picture, scaleMode = ScaleMode.ScaleAndCrop, pickingMode = PickingMode.Ignore };
            TsStage.Piece(frame);
            item.Stage.Add(frame);
            float aspect = 6f / 5f;
            item.Fit = f =>
            {
                float h = f.Cover ? f.Height : Mathf.Min(f.Width / aspect, f.Height);
                frame.style.width = f.Width;
                frame.style.height = h;
                return h;
            };

            var full = new TsIconButton(TsIcons.FullScreen, "glass", "m", item.ToggleFull) { name = "slot-full", Form = ButtonStateRule.FormChecked };
            item.FullKey(full);
            var animate = new TsIconButton(TsIcons.Animate, "glass", "m", () => item.PlayFirst(true, true)) { name = "slot-animate", Form = ButtonStateRule.FormChecked };
            item.Commands.AddSlot(animate);
            item.Commands.AddSlot(full);

            var heading = new TsText("The royal procession", "title") { name = "heading", pickingMode = PickingMode.Ignore };
            heading.AddToClassList(TsItemPanel.HeadingClass);
            item.Panel.Add(heading);
            item.Panel.Add(new TsText("The king leaves the Ribeira Palace for the river, the court behind him, the crowd along the square.", "body")
                { name = "caption", pickingMode = PickingMode.Ignore });
            item.Panel.Add(TsItemPanel.InfoRow(new TsText("Azulejo panel · 1720 · National Tile Museum", "caption") { Lead = true }));

            item.Points.Show("In this picture · 3", new List<TsPointList.Entry>
            {
                new() { Address = "d:1", Name = "The king's barge", Text = "Gilded, rowed by eighty men.", Box = new Rect(0.1f, 0.5f, 0.2f, 0.2f) },
                new() { Address = "d:2", Name = "The palace", Text = "Lost in the earthquake of 1755.", Box = new Rect(0.55f, 0.15f, 0.3f, 0.3f),
                    Open = Moment == Points, Chosen = Moment == Points, LinkTag = "3D", LinkWords = "The palace in 3D", LinkThumb = picture, Opens = "demo" },
                new() { Address = "d:3", Name = "The crowd", Text = "Who walked behind.", Box = new Rect(0.35f, 0.7f, 0.25f, 0.2f) },
            }, picture);
            item.Panel.Add(item.Points);

            item.PlayList.Show("Watch it come alive", new List<TsPlayList.Entry>
            {
                new("The barge sails", "Animation · 0:24", "The barge leaves the quay and the oars dip in time.", picture),
                new("The crowd cheers", "Animation · 0:18", "Hats in the air as the king passes.", picture),
            });
            item.PlayList.Played += i => item.PlayList.Mark(i, 0.35f, false);
            item.Panel.Add(item.PlayList);

            if (world != null)
                item.LayItem = e =>
                {
                    world.Add(e);
                    return new Laid(e);
                };

            item.UseItem("demo/item", picture);
            if (Moment == Animate) item.PlayFirst(true, true);
            else if (Moment == Points) item.RevealPoint(1);
            else if (Moment == World) item.SetPlace(PagePlace.World);
            return item;
        }

        private sealed class Laid : IDisposable
        {
            private readonly VisualElement _e;
            public Laid(VisualElement e) => _e = e;
            public void Dispose() => _e.RemoveFromHierarchy();
        }
    }
}
