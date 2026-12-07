using System;

namespace TileStories.Wall
{
    // How far a class's piece turns toward the camera when the phone is at yaw deg to the wall (the Lab's world.js worldTurn;
    // wall-panel.js: wpPlace's turn and seen; on-tap-compose.js's facing; Unity WallPanelTurnRule = WorldTurnRule, the marker orientation
    // resolver with one more mode, yaw_capped):
    //   - Cap (yaw_capped): follows the yaw up to the cap, either way: the panel's 30 deg means 0, 20, 30, 30, -30 for 0, 20, 45, -60;
    //   - Face / Up: all the way (the yaw); Plane: none (lies on the wall); Inherit: no turn of its own (null: the marker's).
    // The view turns by Turn and the wall's seen angle is what is left (yaw - turn): the part of the angle the piece does not follow.
    // On tap's float turns by the same rule (OT-90: its old hinge past 30 deg, OnTapFacingRule, is gone).
    public static class WallPanelTurnRule
    {
        public static double? Turn(double yaw, WorldTurnMode mode, double? cap)
        {
            switch (mode)
            {
                case WorldTurnMode.Cap:
                    double c = Math.Abs(cap ?? 0);
                    return Math.Max(-c, Math.Min(c, yaw));
                case WorldTurnMode.Face:
                case WorldTurnMode.Up:
                    return yaw;
                case WorldTurnMode.Plane:
                    return 0;
                default:
                    return null;
            }
        }

        public static double? Turn(double yaw, WorldClassEntry c) => Turn(yaw, c.TurnMode, c.TurnCap);

        // The angle at which the wall is still seen by the piece: what the piece does not follow
        public static double Seen(double yaw, double turn) => yaw - turn;

        // A panel that turns all the way (a cap of 90 or more, or Face) faces the phone: its content lies on the phone's plane, not the
        // wall's (the composer's plan.facing)
        public static bool FacesPhone(WorldTurnMode mode, double? cap) => (cap ?? 0) >= 90 || mode == WorldTurnMode.Face;
    }
}
