using UnityEngine;

namespace Projects.Features.Player
{
    public class CheckLayer
    {
        public enum SurfaceType { None, Ground, Water }

        private static readonly int WaterLayer = LayerMask.NameToLayer("Water");
        private static readonly int GroundLayer = LayerMask.NameToLayer("Ground");

        public SurfaceType Surface { get; private set; } = SurfaceType.None;

        private readonly CapsuleCollider _capsule;
        private readonly float _rayLength;
        private readonly LayerMask _walkableLayers;
        private RaycastHit _groundHit;

        public CheckLayer(CapsuleCollider capsule, float rayLength, LayerMask walkableLayers)
        {
            _capsule = capsule;
            _rayLength = rayLength;
            _walkableLayers = walkableLayers;
        }

        public void CheckSurface()
        {
            if (!Physics.Raycast(_capsule.bounds.center, Vector3.down, out _groundHit, _rayLength, _walkableLayers))
            {
                Surface = SurfaceType.None;
                return;
            }

            int hitLayer = _groundHit.collider.gameObject.layer;

            if (hitLayer == WaterLayer)
                Surface = SurfaceType.Water;
            else if (hitLayer == GroundLayer)
                Surface = SurfaceType.Ground;
            else
                Surface = SurfaceType.Ground;
        }
    }
}
