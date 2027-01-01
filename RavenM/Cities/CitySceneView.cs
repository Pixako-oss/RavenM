using UnityEngine;

namespace RavenM.Cities
{
    /// <summary>
    /// Lets the player's view start a bit further away while a city is loaded. That makes the depth of far away things
    /// several times more exact, so that they don't flicker. Weapons have their own camera.
    /// </summary>
    public class CitySceneView : MonoBehaviour
    {
        private const float NEAREST = 0.15f;

        private Camera changed;
        private float before;

        private void Update()
        {
            if (changed != null)
                return;
            var player = FpsActorController.instance;
            var camera = player == null ? null : player.fpCamera;
            if (camera == null || camera.nearClipPlane >= NEAREST)
                return;
            before = camera.nearClipPlane;
            camera.nearClipPlane = NEAREST;
            changed = camera;
        }

        private void OnDestroy()
        {
            if (changed != null)
                changed.nearClipPlane = before;
        }
    }
}
