using UnityEngine;
using UnityEngine.InputSystem;
using VirtualOnRevived.Camera;
using VirtualOnRevived.Combat;

namespace VirtualOnRevived.Mech
{
    /// <summary>
    /// Modern FPS/TPS player input controller: camera-relative strafing,
    /// quick-dash, thruster jump/hover, and weapon firing.
    /// </summary>
    [RequireComponent(typeof(MechMotor))]
    public class MechPlayerController : MonoBehaviour
    {
        [Header("Rotation")]
        [SerializeField] private float turnSpeed = 16f;

        private MechMotor _motor;
        private Rigidbody _rb;
        private TargetingSystem _targetingSystem;
        private WeaponController _weaponController;
        private MechCameraController _cameraController;

        private Vector2 _moveInput;
        private bool _thrustersHeld;
        private bool _dashQueued;

        private void Awake()
        {
            _motor = GetComponent<MechMotor>();
            _rb = GetComponent<Rigidbody>();
            _targetingSystem = GetComponent<TargetingSystem>();
            _weaponController = GetComponent<WeaponController>();
        }

        private void Start()
        {
            var cam = UnityEngine.Camera.main;
            if (cam != null)
            {
                _cameraController = cam.GetComponent<MechCameraController>();
            }
        }

        private void Update()
        {
            Vector2 move = Vector2.zero;
            bool thrust = false;

            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) move.y += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) move.y -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) move.x += 1f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) move.x -= 1f;
                thrust |= kb.spaceKey.isPressed;
                if (kb.leftShiftKey.wasPressedThisFrame) _dashQueued = true;
            }

            var mouse = Mouse.current;
            if (mouse != null && Cursor.lockState == CursorLockMode.Locked && _weaponController != null)
            {
                if (mouse.leftButton.wasPressedThisFrame) _weaponController.UsePrimaryAttack();
                if (mouse.rightButton.wasPressedThisFrame) _weaponController.UseSecondaryAttack();
            }

            var pad = Gamepad.current;
            if (pad != null)
            {
                Vector2 stick = pad.leftStick.ReadValue();
                if (stick.sqrMagnitude > 0.04f)
                {
                    move = stick;
                }
                thrust |= pad.buttonSouth.isPressed;
                if (pad.buttonEast.wasPressedThisFrame) _dashQueued = true;

                if (_weaponController != null)
                {
                    if (pad.rightTrigger.wasPressedThisFrame) _weaponController.UsePrimaryAttack();
                    if (pad.leftTrigger.wasPressedThisFrame) _weaponController.UseSecondaryAttack();
                }
            }

            _moveInput = move.sqrMagnitude > 1f ? move.normalized : move;
            _thrustersHeld = thrust;
        }

        private void FixedUpdate()
        {
            if (_motor == null) return;

            Vector3 moveDir = ComputeMoveDirection(_moveInput);

            if (_dashQueued)
            {
                _dashQueued = false;
                Vector3 dashDir = moveDir.sqrMagnitude > 0.001f ? moveDir : GetAimForward();
                _motor.TryDash(dashDir);
            }

            _motor.Move(moveDir);

            if (_thrustersHeld)
            {
                _motor.ApplyThrusters();
            }
            else
            {
                _motor.StopThrusters();
            }

            UpdateRotation();
        }

        private Vector3 ComputeMoveDirection(Vector2 input)
        {
            if (input.sqrMagnitude < 0.001f) return Vector3.zero;

            Vector3 forward = GetAimForward();
            Vector3 right = _cameraController != null
                ? _cameraController.PlanarRight
                : Vector3.Cross(Vector3.up, forward).normalized;

            return (forward * input.y + right * input.x).normalized;
        }

        private Vector3 GetAimForward()
        {
            if (_cameraController != null)
            {
                return _cameraController.PlanarForward;
            }

            var cam = UnityEngine.Camera.main;
            if (cam != null)
            {
                Vector3 fwd = cam.transform.forward;
                fwd.y = 0f;
                if (fwd.sqrMagnitude > 0.001f) return fwd.normalized;
            }

            return transform.forward;
        }

        private void UpdateRotation()
        {
            if (_rb == null) return;

            Transform lockTarget = _targetingSystem != null ? _targetingSystem.GetTarget() : null;
            Vector3 lookDir = lockTarget != null
                ? lockTarget.position - transform.position
                : GetAimForward();
            lookDir.y = 0f;

            if (lookDir.sqrMagnitude < 0.001f) return;

            Quaternion targetRot = Quaternion.LookRotation(lookDir.normalized);
            _rb.MoveRotation(Quaternion.Slerp(_rb.rotation, targetRot, turnSpeed * Time.fixedDeltaTime));
        }
    }
}
