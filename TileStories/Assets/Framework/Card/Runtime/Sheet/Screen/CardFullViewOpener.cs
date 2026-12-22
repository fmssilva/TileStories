// What opens in the full view over the card.
// A block among its siblings (_3.2 steps 12, 16) grows from its slot on the card and goes back into it; a block's pages (a gallery's
// lightbox) are viewer lines over it. The takeover's PathPage keeps and restores them; a rebind of the same point reopens the open block.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Card
{
    public sealed class CardFullViewOpener
    {
        private readonly PoiCardSheetView _sheet;
        private readonly BlockRegistry _registry;
        private string _reopenBlock;

        public CardFullViewOpener(PoiCardSheetView sheet, BlockRegistry registry)
        {
            _sheet = sheet;
            _registry = registry;
            sheet.Nav.Jumped += sheet.Takeover.Close;
            sheet.Takeover.Path.Restore = Restore;
            sheet.Takeover.View.Scroll(sheet.FullView.Scroll);
        }

        public void KeepAcrossRebind(BlockBindContext next)
        {
            var fullView = _sheet.FullView;
            bool samePoint = fullView.IsOpen && next.Poi?.id != null && next.Poi?.id == _sheet.Context?.Poi?.id;
            _reopenBlock = samePoint ? fullView.BlockKey : null;
        }

        public void ReopenAfterRebind()
        {
            string block = _reopenBlock;
            _reopenBlock = null;
            if (block != null) OpenFullView(block);
        }

        public void OpenTakeover(string name, int pageCount, int startPage, TakeoverPageDrawer drawPage)
        {
            string poi = _sheet.Context?.Poi?.id;
            string under = _sheet.FullView.IsOpen ? CardPath.BlockAddress(poi, _sheet.FullView.BlockKey) : CardPath.AddressOf(poi);
            OpenPages(_ => name, pageCount, startPage, drawPage, kind: CardPath.ViewerKind,
                addressOfPage: page => CardPath.ViewerAddress(under, page));
        }

        private void OpenPages(Func<int, string> nameOfPage, int pageCount, int startPage, TakeoverPageDrawer drawPage, Func<int, string> iconOfPage = null,
            string kind = "", Func<int, string> addressOfPage = null, VisualElement origin = null)
        {
            var context = _sheet.Context;
            if (!_sheet.IsOpen || context == null) return;
            var router = _sheet.Path.Router;
            string card = CardPath.AddressOf(context.Poi?.id);
            if (router != null && card != "" && router.Here != card && !router.Here.StartsWith(card + "/")) CardPath.Opened(context.Poi.id);
            if (!_sheet.Takeover.IsOpen && !PathPage.Replaying) _sheet.Path.KeepCard();
            _sheet.Overlay.Close();
            _sheet.Takeover.Open(nameOfPage, pageCount, startPage, context.Media, drawPage, context.Strings, iconOfPage, addressOfPage,
                PageChromeRule.Wall(context.Settings?.components), kind, origin);
        }

        private void Restore(PageState state)
        {
            var segments = ShowTarget.Parse(state.Address);
            if (segments == null || segments.Count != 2 || segments[0].Prefix != ShowTarget.Place || segments[1].Prefix != ShowTarget.Block)
            {
                _sheet.Takeover.View.Shut();
                return;
            }
            string poi = segments[0].Id, block = segments[1].Id;
            if (_sheet.Context?.Poi?.id == poi)
            {
                OpenFullView(block);
                return;
            }
            _sheet.Takeover.Close();
            SelectionEventBus.Select(poi);
            _sheet.Root.schedule.Execute(() =>
            {
                if (_sheet.IsOpen && _sheet.Context?.Poi?.id == poi) OpenFullView(block);
            }).ExecuteLater(120);
        }

        public void OpenFullView(string blockKey)
        {
            var context = _sheet.Context;
            var stack = _sheet.Stack;
            if (!_sheet.IsOpen || context == null || !stack.TryGetEntryOfBlock(blockKey, out var entry)) return;
            var pages = new List<BlockStackBuilder.Entry>();
            foreach (string sibling in FullViewSiblingRule.Siblings(_sheet.Nav.Model, _registry, blockKey))
                if (stack.TryGetEntryOfBlock(sibling, out var siblingEntry)) pages.Add(siblingEntry);
            if (pages.Count < 2) pages = new List<BlockStackBuilder.Entry> { entry };
            int start = Mathf.Max(0, pages.FindIndex(p => p.Instance.key == blockKey));
            Func<string, string> words = context.Strings != null ? context.Strings.Get : null;
            var at = context.At;
            string poi = context.Poi?.id;
            var keys = pages.ConvertAll(p => p.Instance.key);
            OpenPages(page => CompactRowRule.Of(pages[page], _registry, at, words).Words, pages.Count, start,
                _sheet.FullView.PagesFor(pages, context), page => pages[page].Definition?.IconKey,
                CardPath.BlockKind, page => page >= 0 && page < keys.Count ? CardPath.BlockAddress(poi, keys[page]) : "", stack.SlotOfBlock(blockKey));
        }
    }
}
