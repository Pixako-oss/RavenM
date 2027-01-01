using System;

namespace RavenM.Vehicles
{
    /// <summary>
    /// How ships get where they want to without running into anything. Large ships need long to turn and to stop, so everyone looks
    /// ahead at the way the ship would really take, and knows what the others are about to do.
    /// </summary>
    public partial class FleetTactics
    {
        internal const int STEPS = 14;
        private const float STEP = 1.5f;
        private const int COURSES = 32;
        /// <summary>From here on it is worth it to do something about a risk</summary>
        private const float RISKY = 0.2f;

        private static readonly float[] detours = { 0f, 20f, -20f, 40f, -40f, 65f, -65f, 95f, -95f, 135f, -135f, 180f };
        private static readonly float[] speeds = { 1f, 0.35f, -0.8f, 0f };
        private readonly float[] planX = new float[STEPS], planZ = new float[STEPS], planHeading = new float[STEPS];

        #region Looking ahead

        /// <summary>
        /// Fills in where the ship would be if it took this course.
        /// </summary>
        private void Predict(Ship ship, float course, float throttle, float[] toX, float[] toZ, float[] headings)
        {
            const int PARTS = 2;
            const float TIME = STEP / PARTS;
            float x = ship.X, z = ship.Z, speedX = ship.SpeedX, speedZ = ship.SpeedZ, heading = ship.Heading;
            float push = ship.TopSpeed * (throttle < 0f ? throttle * 0.5f : throttle), gain = 1f - (float)Math.Exp(-ship.Drag * TIME), slide = (float)Math.Exp(-ship.SideDrag * TIME);
            for (int i = 0; i < STEPS; i++)
            {
                for (int part = 0; part < PARTS; part++)
                {
                    float turn = Clamp(Difference(heading, course) / (18f * DEGREES), -1f, 1f) * ship.TurnRate * TIME;
                    float left = Math.Abs(Difference(heading, course));
                    heading += Clamp(turn, -left, left);
                    float sin = (float)Math.Sin(heading), cos = (float)Math.Cos(heading), ahead = speedX * sin + speedZ * cos, side = (speedX * cos - speedZ * sin) * slide;
                    ahead += (push - ahead) * gain;
                    speedX = sin * ahead + cos * side;
                    speedZ = cos * ahead - sin * side;
                    x += speedX * TIME;
                    z += speedZ * TIME;
                }
                toX[i] = x;
                toZ[i] = z;
                headings[i] = heading;
            }
        }

        /// <summary>
        /// How bad this course is, from 0 to about 1: the sooner and the closer something is, the worse.
        /// </summary>
        private void Rate(Ship ship, float course, float throttle, out float crash, out float land)
        {
            Predict(ship, course, throttle, planX, planZ, planHeading);
            land = RateLand(ship);
            crash = 0f;
            for (int i = 0; i < Ships.Count; i++)
                crash = Math.Max(crash, RateOther(ship, Ships[i], false));
            for (int i = 0; i < Obstacles.Count; i++)
                crash = Math.Max(crash, RateOther(ship, Obstacles[i], true));
        }

        private static float Urgency(int step) => 1f - (step + 1f) / (STEPS * 1.25f);

        private float RateLand(Ship ship)
        {
            var layer = LayerOf(ship);
            float need = ship.HalfWidth + (ship.IsIdle ? 1f : chart.Cell * 0.5f + 1f);
            for (int end = -1; end <= 1; end++)
            {
                float length = end * ship.HalfLength;
                // Some start close to land, for example at a pier. They only mustn't get even closer.
                float here = chart.SpaceAt(layer, ship.X + (float)Math.Sin(ship.Heading) * length, ship.Z + (float)Math.Cos(ship.Heading) * length);
                ends[end + 1] = Math.Min(need, here - 0.1f);
            }
            for (int i = 0; i < STEPS; i++)
            {
                float sin = (float)Math.Sin(planHeading[i]), cos = (float)Math.Cos(planHeading[i]);
                for (int end = -1; end <= 1; end++)
                {
                    if (chart.SpaceAt(layer, planX[i] + sin * end * ship.HalfLength, planZ[i] + cos * end * ship.HalfLength) < ends[end + 1])
                        return Urgency(i);
                }
            }
            return 0f;
        }

        private readonly float[] ends = new float[3];

        private float RateOther(Ship ship, Ship other, bool isObstacle)
        {
            if (other == ship)
                return 0f;
            float between = Distance(ship.X, ship.Z, other.X, other.Z), sizes = ship.HalfLength + other.HalfLength;
            float otherSpeed = (float)Math.Sqrt(other.SpeedX * other.SpeedX + other.SpeedZ * other.SpeedZ);
            if (between > sizes + 30f + (ship.TopSpeed + Math.Max(otherSpeed, 5f)) * STEPS * STEP)
                return 0f;
            bool isBig = ship.Kind != ShipKind.Boat, isOtherBig = other.Kind != ShipKind.Boat;
            float hulls = ship.HalfWidth + other.HalfWidth, margin = isBig && isOtherBig ? 22f : isBig ? 5f : isOtherBig ? 14f : 9f;
            float now = Gap(ship.X, ship.Z, ship.Heading, ship.HalfLength, other.X, other.Z, other.Heading, other.HalfLength) - hulls;
            bool hasPlan = !isObstacle && time - other.PlanTime < 1f;
            float most = 0f;
            for (int i = 0; i < STEPS; i++)
            {
                float t = (i + 1) * STEP;
                float x = hasPlan ? other.PlanX[i] : other.X + other.SpeedX * t, z = hasPlan ? other.PlanZ[i] : other.Z + other.SpeedZ * t;
                float heading = hasPlan ? other.PlanHeading[i] : other.Heading;
                if (Distance(planX[i], planZ[i], x, z) > sizes + hulls + margin)
                    continue;
                float gap = Gap(planX[i], planZ[i], planHeading[i], ship.HalfLength, x, z, heading, other.HalfLength) - hulls;
                // It is fine to get away from someone who is too close.
                if (gap >= margin || now < margin && gap > now + 0.2f * t)
                    continue;
                most = Math.Max(most, Urgency(i) * (gap < 2f ? 1f : 0.25f + 0.5f * (1f - gap / margin)));
            }
            return most;
        }

        /// <summary>
        /// The distance between the middle lines of two ships. 0 if they cross.
        /// </summary>
        private static float Gap(float x1, float z1, float heading1, float half1, float x2, float z2, float heading2, float half2)
        {
            float ax = (float)Math.Sin(heading1) * half1, az = (float)Math.Cos(heading1) * half1, bx = (float)Math.Sin(heading2) * half2, bz = (float)Math.Cos(heading2) * half2;
            float dx = x2 - x1, dz = z2 - z1, cross = ax * bz - az * bx;
            if (Math.Abs(cross) > 0.001f && Math.Abs(dx * bz - dz * bx) <= Math.Abs(cross) && Math.Abs(dx * az - dz * ax) <= Math.Abs(cross))
                return 0f;
            return Math.Min(
                Math.Min(ToSegment(x1 - ax, z1 - az, x2 - bx, z2 - bz, x2 + bx, z2 + bz), ToSegment(x1 + ax, z1 + az, x2 - bx, z2 - bz, x2 + bx, z2 + bz)),
                Math.Min(ToSegment(x2 - bx, z2 - bz, x1 - ax, z1 - az, x1 + ax, z1 + az), ToSegment(x2 + bx, z2 + bz, x1 - ax, z1 - az, x1 + ax, z1 + az)));
        }

        /// <summary>
        /// Tells the others what this ship does next.
        /// </summary>
        private void Announce(Ship ship, float course, float throttle)
        {
            Predict(ship, course, throttle, ship.PlanX, ship.PlanZ, ship.PlanHeading);
            ship.PlanTime = time;
        }

        #endregion

        /// <summary>
        /// Takes the course closest to the wanted one that doesn't lead into land or another ship.
        /// </summary>
        private void Steer(Ship ship)
        {
            float forwardX = (float)Math.Sin(ship.Heading), forwardZ = (float)Math.Cos(ship.Heading);
            float speed = ship.SpeedX * forwardX + ship.SpeedZ * forwardZ;
            bool wantsTurn = ship.WantedX != 0f || ship.WantedZ != 0f;
            if (!wantsTurn)
            {
                ship.WantedX = forwardX;
                ship.WantedZ = forwardZ;
            }

            var layer = LayerOf(ship);
            float space = SpaceOf(ship);
            // It stands too close to land already, for example at a pier.
            float here = chart.SpaceAt(layer, ship.X, ship.Z);
            bool isClose = here < ship.HalfLength * 0.8f;
            space = Math.Min(space, Math.Max(ship.HalfWidth * 0.5f, here * 0.9f));
            float ahead = ship.HalfLength + Math.Max(8f, ship.TopSpeed) * 8f;
            float best = float.MinValue, courseX = forwardX, courseZ = forwardZ, risk = 0f;
            for (int i = -1; i < COURSES; i++)
            {
                float angle = i * 2f * (float)Math.PI / COURSES, x = i < 0 ? ship.WantedX : (float)Math.Sin(angle), z = i < 0 ? ship.WantedZ : (float)Math.Cos(angle);
                float way = chart.FreeWay(layer, ship.X, ship.Z, x, z, space, ahead);
                // Both ends of a long ship swing out when it turns.
                float wide = chart.FreeWay(layer, ship.X, ship.Z, x, z, Math.Max(space, Math.Min(ship.HalfLength * 0.8f + 5f, here * 0.9f)), ahead);
                float score = x * ship.WantedX + z * ship.WantedZ + 0.15f * (x * forwardX + z * forwardZ);
                score -= 2f * (1f - way / ahead) + (1f - wide / ahead) + (way < ship.HalfLength + 10f ? 2f : 0f);
                if (isClose)
                    score += Math.Max(-1f, Math.Min(1f, (chart.SpaceAt(layer, ship.X + x * 30f, ship.Z + z * 30f) - here) / 30f));
                // The rest can only make it worse.
                if (score <= best)
                    continue;
                Rate(ship, (float)Math.Atan2(x, z), ship.WantedSpeed, out float crash, out float land);
                score -= 5f * crash + 3f * land;
                if (score <= best)
                    continue;
                best = score;
                courseX = x;
                courseZ = z;
                risk = Math.Max(crash, land);
            }

            float course = (float)Math.Atan2(courseX, courseZ), error = Difference(ship.Heading, course);
            ship.Turn = Clamp(error / (18f * DEGREES), -1f, 1f);
            float throttle = ship.WantedSpeed;
            // Slower in narrow places, and when it still looks somewhere else
            float free = chart.FreeWay(layer, ship.X, ship.Z, forwardX, forwardZ, space, ahead);
            throttle *= Math.Min(1f, Math.Max(0.15f, (free - ship.HalfLength) / (ahead - ship.HalfLength) * 1.5f));
            if (Math.Abs(error) > 60f * DEGREES)
                throttle *= 0.5f;
            float limit = throttle * ship.TopSpeed;
            ship.Throttle = ship.WantedSpeed <= 0f ? Clamp(-speed * 0.5f, -1f, 1f) : speed > limit + 1f ? -0.6f : throttle;
            float behind = chart.FreeWay(layer, ship.X, ship.Z, -forwardX, -forwardZ, space, ship.HalfLength + 30f);
            if (free < ship.HalfLength + 10f && Math.Abs(error) > 20f * DEGREES && speed < 2f)
                ship.Throttle = behind > ship.HalfLength + 10f ? -0.6f : 0f;
            if (ship.WantedSpeed <= 0f && !wantsTurn)
            {
                ship.Turn = 0f;
                course = ship.Heading;
            }

            // Nothing moves, whatever the chart says.
            bool isStill = ship.WantedSpeed > 0f && Math.Abs(speed) < 0.6f && risk < RISKY;
            if (!isStill)
                ship.StuckSince = -1f;
            else if (ship.StuckSince < 0f)
                ship.StuckSince = time;
            else if (time - ship.StuckSince > 8f)
            {
                ship.BackUntil = time + 7f;
                ship.StuckSince = -1f;
                ship.Side = -ship.Side;
            }
            if (time < ship.BackUntil)
            {
                ship.Throttle = behind > ship.HalfLength + 10f ? -1f : 0.5f;
                ship.Turn = ship.Side * 0.5f;
                course = ship.Heading + ship.Side * 9f * DEGREES;
            }

            // Its real speed can differ from the wanted one, and another speed may help if no course does.
            Avoid(ship, ref course);
            Announce(ship, course, ship.Throttle);
        }

        /// <summary>
        /// The last check: changes course and speed if what the ship is about to do ends badly.
        /// </summary>
        private bool Avoid(Ship ship, ref float course, bool mayLand = false)
        {
            float throttle = ship.Throttle;
            Rate(ship, course, throttle, out float crash, out float land);
            // Someone who wants to go to the beach may do so.
            float goal = mayLand ? land : 0f;
            if (Math.Max(crash, land - goal) < RISKY)
                return false;
            float best = 5f * crash + 3f * (land - goal) - 0.3f, wanted = course;
            bool hasChanged = false;
            foreach (float detour in detours)
            {
                float other = wanted + detour * DEGREES;
                foreach (float pace in speeds)
                {
                    bool isStop = pace == 0f;
                    if (isStop && detour != 0f)
                        continue;
                    // Most evade to the right, so that two don't go the same way.
                    float price = Math.Abs(detour) / 180f * 0.8f + (detour < 0f ? 0.1f : 0f) + (isStop ? 0.8f : Math.Abs(pace - throttle) * 0.25f);
                    if (price >= best)
                        continue;
                    Rate(ship, other, pace, out crash, out land);
                    price += 5f * crash + 3f * Math.Max(0f, land - goal);
                    if (price >= best)
                        continue;
                    best = price;
                    course = other;
                    ship.Throttle = pace;
                    hasChanged = true;
                }
            }
            if (hasChanged)
                ship.Turn = Clamp(Difference(ship.Heading, course) / (18f * DEGREES), -1f, 1f);
            return hasChanged;
        }

        /// <summary>
        /// The game steers this ship, and it only looks at land. So this tells it when someone is in the way.
        /// </summary>
        private void Warn(Ship ship)
        {
            float speed = (float)Math.Sqrt(ship.SpeedX * ship.SpeedX + ship.SpeedZ * ship.SpeedZ);
            if (!ship.HasGameInput || Math.Abs(ship.GameThrottle) < 0.05f && speed < 1f)
                return;
            float course = ship.Heading + (float)Math.Asin(Clamp(ship.GameTurn, -1f, 1f));
            ship.Turn = ship.GameTurn;
            ship.Throttle = ship.GameThrottle;
            ship.IsWarned = Avoid(ship, ref course, ship.IsTransport && !ship.KeepsOff);
            Announce(ship, course, ship.Throttle);
        }

        private static float Clamp(float value, float least, float most) => Math.Max(least, Math.Min(most, value));
    }
}
