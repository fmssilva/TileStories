// The wall picture under a wall point, for the kit.
// The world container's pictures register here by their cm on the wall (the Panorama's prints, a tiled copy); else the flat wall's photo.
// AR on real tiles: the copy's alignment is not verified until the 20 Jan session.
using System.Collections.Generic;
using UnityEngine;

namespace TileStories.Wall
{
    [DisallowMultipleComponent]
    public sealed class LifePictures : MonoBehaviour
    {
        public readonly struct Piece
        {
            public readonly Texture Texture;
            public readonly double X0Cm, Y0Cm, WCm, HCm, U0, Du;
            public readonly int Rank;

            public Piece(Texture texture, double x0Cm, double y0Cm, double wCm, double hCm, double u0, double du, int rank)
            {
                Texture = texture;
                X0Cm = x0Cm;
                Y0Cm = y0Cm;
                WCm = wCm;
                HCm = hCm;
                U0 = u0;
                Du = du;
                Rank = rank;
            }

            public bool Covers(double xCm) => Texture != null && xCm >= X0Cm && xCm <= X0Cm + WCm;

            public Vector2 Uv(double xCm, double yCm) =>
                new Vector2((float)(U0 + Du * (xCm - X0Cm) / WCm), (float)(1 - (yCm - Y0Cm) / HCm));

            public Vector2 UvPerCm => new Vector2((float)(Du / WCm), (float)(-1 / HCm));
        }

        private readonly List<Piece> _pieces = new List<Piece>();
        private WallSession _session;

        public IReadOnlyList<Piece> Pieces => _pieces;

        public static LifePictures Of(WallSession session)
        {
            if (session == null) return null;
            var p = session.GetComponent<LifePictures>();
            if (p == null) p = session.gameObject.AddComponent<LifePictures>();
            p._session = session;
            return p;
        }

        public void Add(Texture texture, double x0Cm, double y0Cm, double wCm, double hCm, double u0, double du, int rank)
        {
            if (texture != null && wCm > 0 && hCm > 0) _pieces.Add(new Piece(texture, x0Cm, y0Cm, wCm, hCm, u0, du, rank));
        }

        public void Clear() => _pieces.Clear();

        public bool Find(double xCm, out Piece piece)
        {
            piece = default;
            bool found = false;
            foreach (var p in _pieces)
                if (p.Covers(xCm) && (!found || p.Rank > piece.Rank))
                {
                    piece = p;
                    found = true;
                }
            return found || FlatPhoto(out piece);
        }

        private bool FlatPhoto(out Piece piece)
        {
            piece = default;
            var host = _session != null ? _session.GetComponent<WallArSessionHost>() : null;
            var photo = host != null && host.FlatView != null ? host.FlatView.Photo : null;
            if (photo == null || photo.sprite == null) return false;
            var t = photo.transform;
            double w = photo.sprite.texture.width * t.localScale.x, h = photo.sprite.texture.height * t.localScale.y;
            piece = new Piece(photo.sprite.texture, t.localPosition.x * 100 - w / 2, -(t.localPosition.y * 100 + h / 2), w, h, 0, 1, 0);
            return true;
        }
    }
}
