using UnityEngine;

namespace VirtualOnRevived.Mech
{
    /// <summary>
    /// Velocity-based mech movement motor with responsive acceleration,
    /// directional quick-dash, and jump/thruster lift.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class MechMotor : MonoBehaviour
    {
        [Header("Speeds")]
        public float groundSpeed = 16f;
        public float flySpeed = 22f;
        public float groundAcceleration = 90f;
        public float groundDeceleration = 95f;
        public float airAcceleration = 40f;

        [Header("Thrusters & Jump")]
        public float jumpImpulse = 9f;
        public float thrusterForce = 28f;
        public float maxRiseSpeed = 14f;

        [Header("Quick Dash")]
        public float dashSpeed = 34f;
        public float dashDuration = 0.18f;
        public float dashCooldown = 0.65f;

        [Header("Ground Check")]
        [SerializeField] private float groundCheckDistance = 1.25f;
        [SerializeField] private LayerMask groundMask = ~0;

        private Rigidbody _rb;
        private bool _isFlying;
        private bool _wasThrustersHeld;
        private float _dashTimer;
        private float _dashCooldownTimer;
        private Vector3 _dashDirection;

        public bool IsGrounded { get; private set; }
        public bool IsDashing => _dashTimer > 0f;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.constraints = RigidbodyConstraints.FreezeRotation;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        }

        private void FixedUpdate()
        {
            UpdateGroundState();

            if (_dashCooldownTimer > 0f)
            {
                _dashCooldownTimer -= Time.fixedDeltaTime;
            }

            if (_dashTimer > 0f)
            {
                _dashTimer -= Time.fixedDeltaTime;
                Vector3 vel = _dashDirection * dashSpeed;
                vel.y = Mathf.Max(0f, _rb.linearVelocity.y * 0.5f);
                _rb.linearVelocity = vel;
            }
        }

        public void Move(Vector3 direction)
        {
            if (IsDashing) return;

            Vector3 flatDir = new Vector3(direction.x, 0f, direction.z);
            if (flatDir.sqrMagnitude > 1f) flatDir.Normalize();

            float targetSpeed = _isFlying || !IsGrounded ? flySpeed : groundSpeed;
            Vector3 targetVel = flatDir * targetSpeed;

            Vector3 currentVel = _rb.linearVelocity;
            Vector3 currentHoriz = new Vector3(currentVel.x, 0f, currentVel.z);

            float accel = IsGrounded
                ? (flatDir.sqrMagnitude > 0.001f ? groundAcceleration : groundDeceleration)
                : airAcceleration;

            Vector3 nextHoriz = Vector3.MoveTowards(currentHoriz, targetVel, accel * Time.fixedDeltaTime);
            _rb.linearVelocity = new Vector3(nextHoriz.x, currentVel.y, nextHoriz.z);
        }

        public void TryDash(Vector3 direction)
        {
            if (IsDashing || _dashCooldownTimer > 0f) return;

            Vector3 flatDir = new Vector3(direction.x, 0f, direction.z);
            _dashDirection = flatDir.sqrMagnitude > 0.001f ? flatDir.normalized : transform.forward;
            _dashTimer = dashDuration;
            _dashCooldownTimer = dashCooldown;
        }

        public void ApplyThrusters()
        {
            _isFlying = true;

            if (!_wasThrustersHeld && IsGrounded)
            {
                Vector3 vel = _rb.linearVelocity;
                vel.y = Mathf.Max(vel.y, jumpImpulse);
                _rb.linearVelocity = vel;
            }

            if (_rb.linearVelocity.y < maxRiseSpeed)
            {
                _rb.AddForce(Vector3.up * thrusterForce, ForceMode.Acceleration);
            }

            _wasThrustersHeld = true;
        }

        public void StopThrusters()
        {
            _isFlying = false;
            _wasThrustersHeld = false;
        }

        private void UpdateGroundState()
        {
            Vector3 origin = transform.position + Vector3.up * 0.25f;
            IsGrounded = Physics.SphereCast(
                origin, 0.35f, Vector3.down, out _, groundCheckDistance, groundMask, QueryTriggerInteraction.Ignore);
        }
    }
}
