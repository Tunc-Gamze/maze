using UnityEngine;

namespace RunnerGame
{
    // Handheld maze toy feel: tilt accelerates a small steel ball, it keeps its
    // momentum, slides along walls without friction and bounces lightly off them.
    [RequireComponent(typeof(Rigidbody), typeof(PlayerInput))]
    [DisallowMultipleComponent]
    public sealed class PlayerMotor : MonoBehaviour
    {
        [Min(0.1f)] [SerializeField] private float maxSpeed = 7.5f;
        [Tooltip("Acceleration at full tilt (units/s²).")]
        [Min(0.1f)] [SerializeField] private float tiltAcceleration = 18f;
        [Tooltip("Rolling resistance while tilted (1/s).")]
        [Min(0f)] [SerializeField] private float rollingDrag = 0.8f;
        [Tooltip("Extra slowdown when the phone is held level (1/s).")]
        [Min(0f)] [SerializeField] private float levelDrag = 2.5f;
        [Range(0f, 1f)] [SerializeField] private float wallBounce = 0.3f;
        private Rigidbody body;
        private PlayerInput controls;
        private bool canMove = true;
        public Rigidbody Body => body;
        public PlayerInput Controls => controls;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            controls = GetComponent<PlayerInput>();
            // Friction against walls is what made the ball stick; steel on a smooth
            // toy track slides. Speed loss comes from the drag terms below instead.
            var steel = new PhysicsMaterial("Steel ball")
            {
                staticFriction = 0f,
                dynamicFriction = 0f,
                frictionCombine = PhysicsMaterialCombine.Minimum,
                bounciness = wallBounce,
                bounceCombine = PhysicsMaterialCombine.Maximum
            };
            foreach (Collider part in GetComponents<Collider>()) part.sharedMaterial = steel;
        }

        public void SetMovementEnabled(bool value)
        {
            canMove = value;
            controls.SetAccepting(value);
            Stop();
        }

        public void Stop()
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }

        private void FixedUpdate()
        {
            if (!canMove || controls.IsCalibrating) { Stop(); return; }
            float dt = Time.fixedDeltaTime;
            Vector2 input = controls.Movement;
            Vector3 velocity = body.linearVelocity;
            Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);
            horizontal += new Vector3(input.x, 0f, input.y) * (tiltAcceleration * dt);
            float drag = rollingDrag + (input.sqrMagnitude < 0.001f ? levelDrag : 0f);
            horizontal *= Mathf.Max(0f, 1f - drag * dt);
            horizontal = Vector3.ClampMagnitude(horizontal, maxSpeed);
            body.linearVelocity = new Vector3(horizontal.x, velocity.y, horizontal.z);
        }
    }
}
