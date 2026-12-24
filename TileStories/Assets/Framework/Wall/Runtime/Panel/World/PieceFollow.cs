// A snapped piece's Follow: lets go, rests at the edge, comes back.
// U-WC2-8c. SnapAidRule.Keep on its spot's share of the free area (keep_share, back_share): the active, untouched piece leaves (Leaving, then Away at the Guide rest), back over the share it comes home (Backing: the settle flight, a Soft party; EaseBack: its size eases); a lowered phone keeps RestPt, frozen on the glass.
// WorldPiece owns the flights and asks it each frame (Keep); Stay drops it all.
using UnityEngine;

namespace TileStories.Wall
{
    internal enum FollowAct { None, Leave, Back, BackQuiet }

    internal sealed class PieceFollow
    {
        public bool Away, Leaving, Backing, EaseBack;
        public double UnderS;
        public float ScaleFrom = 1f;
        public Vector2? RestPt;

        public void Stay()
        {
            Away = Leaving = Backing = EaseBack = false;
            UnderS = 0;
            RestPt = null;
        }

        public void Float()
        {
            Leaving = Backing = EaseBack = false;
            UnderS = 0;
        }

        public void Leave(float scale)
        {
            Away = Leaving = true;
            ScaleFrom = scale;
        }

        public void Back(bool party, float scale)
        {
            Stay();
            Backing = party;
            EaseBack = !Mathf.Approximately(scale, 1f);
            ScaleFrom = scale;
        }

        public FollowAct Keep(double share, bool busy, bool follows, double dt, KeepShares shares, bool lowered)
        {
            if (busy)
            {
                UnderS = 0;
                return FollowAct.None;
            }
            if (!follows)
            {
                UnderS = 0;
                return Away ? FollowAct.BackQuiet : FollowAct.None;
            }
            var (held, under) = SnapAidRule.Keep(share, !Away, UnderS, dt, shares, lowered);
            UnderS = under;
            if (!held && !Away) return FollowAct.Leave;
            return held && Away ? FollowAct.Back : FollowAct.None;
        }
    }
}
