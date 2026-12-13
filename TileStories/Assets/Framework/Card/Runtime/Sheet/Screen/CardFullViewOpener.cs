using System;
using System.Collections.Generic;
using UnityEngine;
using TileStories.Services;

namespace TileStories.Card
{
    // What opens in the full view over the card (_3.2 steps 12, 16): a block among its siblings, a block's own pages (a gallery's
    // lightbox); and, over a rebind of the SAME point, the block that was open, opened again
    public sealed class CardFullViewOpener
    {
        private readonly PoiCardSheetView _sheet;
        private readonly BlockRegistry _registry;
        // What was open before a rebind of the same point, opened again once the card is bound (null = nothing)
        private string _reopenBlock;

        public CardFullViewOpener(PoiCardSheetView sheet, BlockRegistry registry)
        {
            _sheet = sheet;
            _registry = registry;
            // - a jump moves the card under the full view: the visitor would see nothing of it, so the full view closes (an Open Block
            //   button or a hotspot pin used inside it lands on the card)
            sheet.Nav.Jumped += sheet.Takeover.Close;
        }

        // Before the card rebinds to `next`: a block in the full view stays there over a rebind of the SAME point (a live edit, a language
        // switch) -- remember it, to draw it again from the new stack. Another point replaces the full-screen view of the old one
        public void KeepAcrossRebind(BlockBindContext next)
        {
            var fullView = _sheet.FullView;
            bool samePoint = fullView.IsOpen && next.Poi?.id != null && next.Poi?.id == _sheet.Context?.Poi?.id;
            _reopenBlock = samePoint ? fullView.BlockKey : null;
        }

        // Once the card is bound again: reopen what KeepAcrossRebind remembered, once. A block the rebind dropped (a live edit deleted it)
        // is not reopened: OpenFullView finds no entry
        public void ReopenAfterRebind()
        {
            string block = _reopenBlock;
            _reopenBlock = null;
            if (block != null) OpenFullView(block);
        }

        // A block asked for the full-screen view: its pages are named `name`
        // A block's own pages (a picture's viewer, a video's player) are one line of the path: "<the page or card under it>/m:<n>"
        public void OpenTakeover(string name, int pageCount, int startPage, TakeoverPageDrawer drawPage)
        {
            string poi = _sheet.Context?.Poi?.id;
            string under = _sheet.FullView.IsOpen ? CardPath.BlockAddress(poi, _sheet.FullView.BlockKey) : CardPath.AddressOf(poi);
            OpenPages(_ => name, pageCount, startPage, drawPage, kind: CardPath.ViewerKind,
                addressOfPage: page => under == "" ? "" : ShowTarget.Child(under, ShowTarget.Media, (page + 1).ToString()));
        }

        // The full-screen view with a name per page. Each page is a line of the
        // app's path (`addressOfPage`, `kind`): what it opens over keeps its state first (the card's scroll and stop, a block page's scroll)
        private void OpenPages(Func<int, string> nameOfPage, int pageCount, int startPage, TakeoverPageDrawer drawPage, Func<int, string> iconOfPage = null,
            string kind = "", Func<int, string> addressOfPage = null)
        {
            var context = _sheet.Context;
            if (!_sheet.IsOpen || context == null) return;
            var router = _sheet.Path.Router;
            // - a page of the card always sits above the card's own line (a card shown without the host: dev scenes, a path left elsewhere)
            string card = CardPath.AddressOf(context.Poi?.id);
            if (router != null && card != "" && router.Here != card && !router.Here.StartsWith(card + "/")) CardPath.Opened(context.Poi.id);
            if (router != null && _sheet.Takeover.IsOpen && _sheet.FullView.IsOpen && router.Here == _sheet.Takeover.Address)
                router.Keep(_sheet.Takeover.Address, new CardFullPageState { Block = _sheet.FullView.BlockKey, Scroll = _sheet.FullView.Scroll.scrollOffset.y });
            else if (!_sheet.Takeover.IsOpen) _sheet.Path.KeepCard();
            // - never stacked: the full view replaces what was open over the card
            _sheet.Overlay.Close();
            _sheet.Takeover.Open(nameOfPage, pageCount, startPage, context.Media, drawPage, context.Strings, iconOfPage, addressOfPage,
                PageChromeRule.Wall(context.Settings?.components));
            if (router != null && _sheet.Takeover.IsOpen && _sheet.Takeover.Address != "") router.Visit(_sheet.Takeover.Address, kind);
            // - the head's path and ✕'s name follow the line just visited
            if (_sheet.Takeover.IsOpen) _sheet.Takeover.Named(context.Strings);
        }

        // The router returned to a block's page of this card (PageReturned): that page again, at the scroll the visitor left it -- one level
        // (_3.3 S2b: a story's picture opened its viewer, its video its player)
        public void ReturnToPage(string block, CardFullPageState state)
        {
            OpenFullView(block);
            if (state != null && _sheet.FullView.IsOpen && _sheet.FullView.BlockKey == block) _sheet.FullView.ReturnTo(state.Scroll);
        }



        // A block asked for its full view (an open compact row's button): the page holds a second view of its kind, one page per
        // SIBLING (FullViewSiblingRule: its section's blocks that support the full view, a swipe or a chip away), each named by the words its
        // compact row shows. A key that is not on this card opens nothing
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
            // - a page with siblings: each chip carries its block's KIND icon (a page alone has no chips to tell apart: its number stays)
            string poi = context.Poi?.id;
            var keys = pages.ConvertAll(p => p.Instance.key);
            OpenPages(page => CompactRowRule.Of(pages[page], _registry, at, words).Words, pages.Count, start,
                _sheet.FullView.PagesFor(pages, context), page => pages[page].Definition?.IconKey,
                CardPath.BlockKind, page => page >= 0 && page < keys.Count ? CardPath.BlockAddress(poi, keys[page]) : "");
            // - E5: the page zooms out of the block's preview on the card (the style's page role; Reduce Motion: a fade or a cut)
            if (_sheet.Takeover.IsOpen) UiEffects.OpenFromOriginWhenLaidOut(_sheet.Takeover.Root, stack.SlotOfBlock(blockKey));
        }
    }
}
