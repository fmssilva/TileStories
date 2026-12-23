// A laid picture on the wall: one sprite, no document.
// The piece's body (U-WC2-2, REPLAN risk 4): a SpriteRenderer on the wall's plane (the flat wall photo's own way: the built-in sprite material, never stripped from a device build), its size in metres; turned by the visitor's pose (U-WC2-8g). Made by group.Lay only.
using UnityEngine;

namespace TileStories.Wall
{
    public sealed class PictureQuadContent
    {
        public GameObject Body { get; }
        public SpriteRenderer Renderer { get; }
        public Vector2 SizeM { get; private set; }

        private readonly Sprite _sprite;
        private readonly float _aspect;

        internal PictureQuadContent(Transform parent, int layer, Texture picture, Vector2 sizeM)
        {
            Body = new GameObject("Laid picture") { layer = layer };
            Body.transform.SetParent(parent, false);
            var tex = picture as Texture2D != null ? (Texture2D)picture : Texture2D.whiteTexture;
            _aspect = tex.width > 0 ? (float)tex.height / tex.width : 1f;
            _sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), Mathf.Max(1, tex.width));
            Renderer = Body.AddComponent<SpriteRenderer>();
            Renderer.sprite = _sprite;
            Size(sizeM);
        }

        public void Size(Vector2 sizeM)
        {
            SizeM = sizeM;
            Body.transform.localScale = Scale(Vector3.one);
        }

        public void Place(Vector3 centre, Transform wall, float tiltDeg = 0f) => Place(centre, wall.rotation * Quaternion.AngleAxis(tiltDeg, Vector3.forward), wall);

        public void Place(Vector3 centre, Quaternion rotation, Transform wall)
        {
            Body.transform.SetPositionAndRotation(centre, rotation);
            Body.transform.localScale = Scale(wall.lossyScale);
        }

        private Vector3 Scale(Vector3 parent) =>
            new(SizeM.x / Mathf.Max(1e-6f, parent.x), SizeM.y / Mathf.Max(1e-6f, _aspect) / Mathf.Max(1e-6f, parent.y), 1f);

        public void Dispose()
        {
            if (Body != null) Object.Destroy(Body);
            if (_sprite != null) Object.Destroy(_sprite);
        }
    }
}
