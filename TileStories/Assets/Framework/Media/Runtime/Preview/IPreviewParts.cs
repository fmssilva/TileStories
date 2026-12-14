using System;
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Media
{
    // A model slot's nodes (MD-469): paint, pick and place them.
    // Paint by name path, pick one on the stage, find one's place; the item page's own light.
    public interface IPreviewParts
    {
        // The key and fill lights turn with the viewer (the item page's stage: the side it looks at is lit); off: the card's fixed rig
        bool ViewerLight { get; set; }

        // Where a place in the model's own space (a point's `at`, MD-351) sits on the stage at `state` (0..1 from the top left); null: behind
        Vector2? PlaceAt(TurntableState state, Vector3 at);

        // Every drawn node as a path of names below the model's root ("Shade/Bulb"), as PartsOverlayRule.PartOf reads them
        IReadOnlyList<IReadOnlyList<string>> Nodes { get; }

        // Tint each node by `tint` (null: its own colours); takes effect at the next render
        void Paint(Func<IReadOnlyList<string>, Color?> tint);

        // The node under `viewport` (0..1 from the stage's top left) seen at `state`; null: none
        IReadOnlyList<string> Pick(TurntableState state, Vector2 viewport);

        // Where the middle of the nodes `held` accepts sits on the stage at `state` (0..1 from the top left); null: none or behind
        Vector2? Place(TurntableState state, Func<IReadOnlyList<string>, bool> held);
    }
}
