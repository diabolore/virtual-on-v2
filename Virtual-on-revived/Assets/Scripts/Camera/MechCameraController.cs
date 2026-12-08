using UnityEngine;
using UnityEngine.InputSystem;
using VirtualOnRevived.Combat;

namespace VirtualOnRevived.Camera
{
    /// <summary>
    /// Modern third-person shooter orbit camera with mouse/right-stick look,
    /// collision avoidance, and optional soft lock-on assist.
    /// </summary>
    public class MechCameraController : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;
        [SerializeField] private TargetingSystem targetingSystem;

        [Header("Orbit & Framing")]
        [SerializeField] private float pivotHeight = 2.2f;
        [SerializeField] private Vector3 shoulderOffset = new Vector3(0.65f, 0.4f, -5.8f);
        [SerializeField] private float followSmoothTime = 0.04f;

        [Header("Look Sensitivity")]
        [SerializeField] private float mouseSensitivity = 0.14f;
        [SerializeField] private float gamepadSensitivity = 160f;
        [SerializeField] private float minPitch = -25f;
        [SerializeField] private float maxPitch = 55f;
        [SerializeField] private float lockOnAssistSpeed = 4f;

        [Header("Collision")]
        [SerializeField] private float cameraRadius = 0.25f;
        [SerializeField] private LayerMask collisionMask = ~0;

        private float _yaw;
        private float _pitch = 10f;
        private Vector3 _pivotVelocity;
        private bool _cursorLocked = true;

        public Vector3 PlanarForward
        {
            get
            {
                Vector3 fwd = Quaternion.Euler(0f, _yaw, 0f) * Vector3.forward;
                return fwd.normalized;
            }
        }

        public Vector3 PlanarRight
        {
            get
            {
                Vector3 right = Quaternion.Euler(0f, _yaw, 0f) * Vector3.right;
                return right.normalized;
            }
        }

        private void Start()
        {
            if (target != null)
            {
                _yaw = target.eulerAngles.y;
            }
            SetCursorLock(true);
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame)
            {
                SetCursorLock(!_cursorLocked);
            }

            if (!_cursorLocked)
            {
                var mouse = Mouse.current;
                if (mouse != null && mouse.leftButton.wasPressedThisFrame)
                {
                    SetCursorLock(true);
                }
                return;
            }

            ReadLookInput();
        }

        private void LateUpdate()
        {
            if (target == null) return;

            ApplyLockOnAssist();

            Quaternion orbitRot = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 desiredPivot = target.position + Vector3.up * pivotHeight;
            Vector3 smoothPivot = Vector3.SmoothDamp(
                transform.position - orbitRot * shoulderOffset,
                desiredPivot,
                ref _pivotVelocity,
                followSmoothTime);

            Vector3 desiredCamPos = smoothPivot + orbitRot * shoulderOffset;
            Vector3 toCam = desiredCamPos - smoothPivot;
            float dist = toCam.magnitude;

            if (dist > 0.01f && Physics.SphereCast(
                smoothPivot, cameraRadius, toCam.normalized, out RaycastHit hit, dist, collisionMask, QueryTriggerInteraction.Ignore))
            {
                if (!hit.transform.IsChildOf(target))
                {
                    desiredCamPos = smoothPivot + toCam.normalized * Mathf.Max(0.5f, hit.distance - 0.1f);
                }
            }

            transform.position = desiredCamPos;
            transform.rotation = orbitRot;
        }

        private void ReadLookInput()
        {
            var mouse = Mouse.current;
            if (mouse != null)
            {
                Vector2 delta = mouse.delta.ReadValue();
                _yaw += delta.x * mouseSensitivity;
                _pitch -= delta.y * mouseSensitivity;
            }

            var pad = Gamepad.current;
            if (pad != null)
            {
                Vector2 stick = pad.rightStick.ReadValue();
                if (stick.sqrMagnitude > 0.01f)
                {
                    _yaw += stick.x * gamepadSensitivity * Time.deltaTime;
                    _pitch -= stick.y * gamepadSensitivity * Time.deltaTime;
                }
            }

            _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);
        }

        private void ApplyLockOnAssist()
        {
            Transform enemy = targetingSystem != null ? targetingSystem.GetTarget() : null;
            if (enemy == null) return;

            Vector3 dir = enemy.position - (target.position + Vector3.up * pivotHeight);
            if (dir.sqrMagnitude < 0.01f) return;

            Quaternion aimRot = Quaternion.LookRotation(dir.normalized);
            Vector3 euler = aimRot.eulerAngles;
            float targetPitch = euler.x > 180f ? euler.x - 360f : euler.x;

            _yaw = Mathf.LerpAngle(_yaw, euler.y, Time.deltaTime * lockOnAssistSpeed);
            _pitch = Mathf.Clamp(Mathf.Lerp(_pitch, targetPitch, Time.deltaTime * lockOnAssistSpeed), minPitch, maxPitch);
        }

        private void SetCursorLock(bool locked)
        {
            _cursorLocked = locked;
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        private void OnDisable()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
