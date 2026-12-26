// What a laid piece draws: a picture's quad or a model.
// U-MD-3D-WORLD: WorldPiece keeps one body and hands it its pose, size, draw seat, cut, shadow and frame each frame; PictureQuadContent draws a picture (frame, ghost, See through), Object3DContent a model (opaque, its ring while it floats, no frame, no ghost). Made by WorldPiece.Make only.
using System;
using UnityEngine;

namespace TileStories.Wall
{
    public interface IPieceBody : IDisposable
    {
        GameObject Body { get; }
        Vector2 SizeM { get; }
        float Alpha { get; set; }
        void Size(Vector2 sizeM);
        void Place(Vector3 centre, Quaternion rotation, Transform wall);
        void Stack(WorldLayerId id, float cm, int rank);
        void Cut(Transform wall, Vector3 eye, PieceLook look);
        void Shade(Transform wall, Vector3 foot, Quaternion flat, float depthM, Color shadow);
        void Frame(PieceFrameAsk ask);
        void Use(Texture picture);
    }
}
