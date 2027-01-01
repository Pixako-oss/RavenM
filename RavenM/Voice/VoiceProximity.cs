using UnityEngine;

namespace RavenM.Voice
{
    /// <summary>
    /// How loud a voice is on each ear during a match.
    /// </summary>
    public static class VoiceProximity
    {
        /// <summary>
        /// In meters. Up to the first one, voices are as loud as in the lobby. After the second one, they can't be heard.
        /// </summary>
        public const float FULL_DISTANCE = 8f;
        public const float MAX_DISTANCE = 120f;

        public static float GetGain(float distance)
        {
            float rest = 1f - Mathf.Clamp01((distance - FULL_DISTANCE) / (MAX_DISTANCE - FULL_DISTANCE));
            return rest * rest;
        }

        /// <param name="offset">from us to the other player</param>
        /// <param name="right">where our right ear is</param>
        /// <returns>the volume for the left and the right ear</returns>
        public static Vector2 GetGains(Vector3 offset, Vector3 right)
        {
            float distance = offset.magnitude;
            // Somebody next to us in a vehicle should not only be on one ear.
            float side = Vector3.Dot(offset, right) / Mathf.Max(distance, FULL_DISTANCE) * 0.8f;
            return new Vector2(Mathf.Sqrt(1f - side), Mathf.Sqrt(1f + side)) * GetGain(distance);
        }
    }
}
