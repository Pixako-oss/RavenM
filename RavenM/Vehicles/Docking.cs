using System;

namespace RavenM.Vehicles
{
    /// <summary>
    /// How a boat goes straight to a jetty until its bow touches it, and holds there. Knows nothing about the game, so that it can be
    /// checked on its own.
    /// </summary>
    public class Docking
    {
        /// <summary>From how far away boats begin to go in. There has to be nothing in the way from there.</summary>
        public const float LANE = 32f;
        private const float DEGREES = (float)Math.PI / 180f, LOOK_AHEAD = 10f, GAP = 0.4f;

        /// <summary>Where the bow should be, and the direction that it should have. Its length is 1.</summary>
        public float X, Z, WayX, WayZ;

        /// <summary>It came in askew and goes back for another try.</summary>
        public bool IsRetrying { get; private set; }
        public bool IsThere { get; private set; }

        /// <param name="heading">In radians, 0 is to +Z and it grows to +X</param>
        /// <param name="speed">To the front</param>
        /// <param name="room">How far it can go until it hits someone</param>
        /// <param name="turn">To the right, from -1 to 1</param>
        public void Steer(float x, float z, float heading, float speed, float halfLength, float topSpeed, float room, out float turn, out float throttle)
        {
            float toX = X - x, toZ = Z - z;
            float left = toX * WayX + toZ * WayZ - halfLength - GAP, side = toX * WayZ - toZ * WayX;
            float way = (float)Math.Atan2(WayX, WayZ), askew = Math.Abs(Difference(heading, way));

            if (IsRetrying)
                IsRetrying = left < LANE - halfLength - 6f;
            else if (left < 6f && (Math.Abs(side) > 2.2f || askew > 25f * DEGREES) && !(IsThere && Math.Abs(side) < 3f && askew < 40f * DEGREES))
                IsRetrying = true;
            IsThere = !IsRetrying && left < 0.8f && Math.Abs(speed) < 1f;

            // Towards a place on the middle of the lane, a bit ahead. Side is how far to the right the lane is.
            float aimX = WayX * LOOK_AHEAD + WayZ * side, aimZ = WayZ * LOOK_AHEAD - WayX * side;
            float error = Difference(heading, left < 2f ? way : (float)Math.Atan2(aimX, aimZ));
            float wanted;
            if (IsRetrying)
            {
                // Backwards, and already looks to where it has to go.
                wanted = -3f;
                error = Difference(heading, way);
            }
            else
            {
                wanted = Math.Max(-1f, Math.Min(left > 1f ? Math.Max(0.8f, left * 0.3f) : left * 0.8f, 6f));
                if (Math.Abs(error) > 25f * DEGREES)
                    wanted = Math.Min(wanted, 1.5f);
                wanted = Math.Min(wanted, Math.Max(0f, (room - 1f) * 0.4f));
            }
            turn = Math.Max(-1f, Math.Min(1f, error / (20f * DEGREES)));
            throttle = Push(wanted, speed, topSpeed);
        }

        /// <summary>
        /// The throttle that leads to this speed. Boats have only half of the power when they go back.
        /// </summary>
        public static float Push(float wanted, float speed, float topSpeed)
        {
            float push = wanted / Math.Max(3f, topSpeed) + (wanted - speed) * 0.35f;
            return Math.Max(-1f, Math.Min(1f, push < 0f ? push * 2f : push));
        }

        private static float Difference(float from, float to) => (float)Math.IEEERemainder(to - from, 2.0 * Math.PI);
    }
}
