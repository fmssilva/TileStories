using System;
using System.Collections.Generic;
using TileStories.Data;
using TileStories.Services;

namespace TileStories.Card
{
    // What the facets know about one block: format, needs, minutes.
    // Format and needs from its kind, minutes from ReadingTimeRule (0 = none); plain data the rule judges and a view fills.
    public readonly struct BlockFacts
    {
        public readonly string Format;
        public readonly int Minutes;
        public readonly IReadOnlyList<string> Needs;

        public BlockFacts(string format, int minutes, IReadOnlyList<string> needs)
        {
            Format = format;
            Minutes = minutes;
            Needs = needs ?? Array.Empty<string>();
        }

        public bool NeedsA(string need)
        {
            if (Needs == null) return false;
            for (int i = 0; i < Needs.Count; i++)
                if (Needs[i] == need) return true;
            return false;
        }
    }

    public sealed class NavFacets
    {
        public string Format { get; private set; }
        public int MaxMinutes { get; private set; }
        public IReadOnlyList<string> Without => _without;
        public bool IsActive => Format != null || MaxMinutes > 0 || _without.Count > 0;

        private readonly List<string> _without = new();

        public void ToggleFormat(string format) => Format = Format == format ? null : format;
        public void ToggleMinutes(int minutes) => MaxMinutes = MaxMinutes == minutes ? 0 : minutes;

        public void ToggleWithout(string need)
        {
            if (!_without.Remove(need)) _without.Add(need);
        }

        public void Clear()
        {
            Format = null;
            MaxMinutes = 0;
            _without.Clear();
        }

        public NavFacets Copy()
        {
            var copy = new NavFacets { Format = Format, MaxMinutes = MaxMinutes };
            copy._without.AddRange(_without);
            return copy;
        }

        internal NavFacets WithoutDimension(NavFacetRule.Dimension dimension)
        {
            var copy = Copy();
            if (dimension == NavFacetRule.Dimension.Format) copy.Format = null;
            else if (dimension == NavFacetRule.Dimension.Time) copy.MaxMinutes = 0;
            else copy._without.Clear();
            return copy;
        }
    }

    public static class NavFacetRule
    {
        public const int ShortMinutes = 2;
        public const int MediumMinutes = 5;
        public static readonly int[] TimeLimits = { ShortMinutes, MediumMinutes };

        public enum Dimension { Time, Without, Format }

        public readonly struct Chip
        {
            public readonly Dimension Dimension;
            public readonly string Value;
            public readonly int Minutes;
            public readonly bool Active;

            public Chip(Dimension dimension, string value, int minutes, bool active)
            {
                Dimension = dimension;
                Value = value;
                Minutes = minutes;
                Active = active;
            }

            public void Toggle(NavFacets facets)
            {
                if (Dimension == Dimension.Format) facets.ToggleFormat(Value);
                else if (Dimension == Dimension.Time) facets.ToggleMinutes(Minutes);
                else facets.ToggleWithout(Value);
            }
        }

        public static BlockFacts FactsOf(BlockKindDefinition kind, int minutes) => new(kind?.Format, minutes, kind?.Needs);

        public static string LabelKeyOf(Chip chip)
        {
            if (chip.Dimension == Dimension.Time) return CardStrings.Keys.NavFacetUpTo;
            if (chip.Dimension == Dimension.Format) return CardNavModel.FormatLabelKey(chip.Value);
            switch (chip.Value)
            {
                case CardOptions.NeedHeadphones: return CardStrings.Keys.NavFacetNoHeadphones;
                case CardOptions.NeedCamera: return CardStrings.Keys.NavFacetNoCamera;
                case CardOptions.NeedNetwork: return CardStrings.Keys.NavFacetNoNetwork;
                default: return null;
            }
        }

        public static bool Passes(BlockFacts block, NavFacets facets)
        {
            if (facets == null) return true;
            if (facets.Format != null && block.Format != facets.Format) return false;
            if (facets.MaxMinutes > 0 && (block.Minutes <= 0 || block.Minutes > facets.MaxMinutes)) return false;
            foreach (string need in facets.Without)
                if (block.NeedsA(need)) return false;
            return true;
        }

        public static List<string> Passing(IReadOnlyList<string> blocks, Func<string, BlockFacts> factsOf, NavFacets facets)
        {
            var kept = new List<string>(blocks.Count);
            foreach (string block in blocks)
                if (Passes(factsOf(block), facets)) kept.Add(block);
            return kept;
        }

        public static List<Chip> Chips(IReadOnlyList<BlockFacts> card, NavFacets facets)
        {
            var chips = new List<Chip>();
            foreach (int limit in TimeLimits)
            {
                bool active = facets.MaxMinutes == limit;
                if (active || (Narrows(card, facets, Dimension.Time, f => f.ToggleMinutes(limit)) && (limit == ShortMinutes || HasBetween(card, facets))))
                    chips.Add(new Chip(Dimension.Time, limit.ToString(), limit, active));
            }
            foreach (string need in CardOptions.Needs)
            {
                bool active = ContainsString(facets.Without, need);
                if (active || Narrows(card, facets, Dimension.Without, f => f.ToggleWithout(need)))
                    chips.Add(new Chip(Dimension.Without, need, 0, active));
            }
            foreach (string format in CardOptions.Formats)
            {
                bool active = facets.Format == format;
                if (active || Narrows(card, facets, Dimension.Format, f => f.ToggleFormat(format)))
                    chips.Add(new Chip(Dimension.Format, format, 0, active));
            }
            return chips;
        }

        private static bool Narrows(IReadOnlyList<BlockFacts> card, NavFacets facets, Dimension dimension, Action<NavFacets> switchOn)
        {
            var others = dimension == Dimension.Without ? facets.Copy() : facets.WithoutDimension(dimension);
            var with = others.Copy();
            switchOn(with);
            int pool = 0, kept = 0;
            foreach (var block in card)
            {
                if (!Passes(block, others)) continue;
                pool++;
                if (Passes(block, with)) kept++;
            }
            return kept > 0 && kept < pool;
        }

        private static bool HasBetween(IReadOnlyList<BlockFacts> card, NavFacets facets)
        {
            var others = facets.WithoutDimension(Dimension.Time);
            foreach (var block in card)
                if (Passes(block, others) && block.Minutes > ShortMinutes && block.Minutes <= MediumMinutes) return true;
            return false;
        }

        private static bool ContainsString(IReadOnlyList<string> list, string value)
        {
            for (int i = 0; i < list.Count; i++)
                if (list[i] == value) return true;
            return false;
        }
    }
}
