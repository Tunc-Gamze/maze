using UnityEngine;

namespace RunnerGame
{
    // Visual-only rolling for the metal ball. The physics root keeps its rotation
    // frozen; only this child spins, so swapping the model never changes physics.
    public sealed class PlayerVisual : MonoBehaviour
    {
        private Rigidbody body;
        private float radius;

        private void Awake()
        {
            body = GetComponentInParent<Rigidbody>();
            // Unity's sphere mesh has radius 0.5 in local space.
            radius = Mathf.Max(0.01f, 0.5f * transform.lossyScale.x);
        }

        private void LateUpdate()
        {
            if (body == null) return;
            Vector3 velocity = body.linearVelocity;
            velocity.y = 0f;
            float speed = velocity.magnitude;
            if (speed < 0.001f) return;
            // Rolling without slipping: angle = distance / radius around the axis
            // perpendicular to the direction of travel.
            Vector3 axis = Vector3.Cross(Vector3.up, velocity / speed);
            float degrees = speed * Time.deltaTime / radius * Mathf.Rad2Deg;
            transform.Rotate(axis, degrees, Space.World);
        }
    }
}
