using UnityEngine;
using UnityEngine.InputSystem;

namespace Abyssal.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float _acceleration = 25f;
        [SerializeField] private float _maxSpeed = 6f;
        [SerializeField] private float _drag = 3f;

        [Header("Push-off Kick")]
        [Tooltip("Extra acceleration multiplier applied for a brief moment when starting to move from a near-standstill.")]
        [SerializeField] private float _kickMultiplier = 3f;
        [Tooltip("How long the kick boost lasts, in seconds.")]
        [SerializeField] private float _kickDuration = 0.15f;
        [Tooltip("Speed below which the player is considered 'at rest' and eligible for a new kick.")]
        [SerializeField] private float _kickRestThreshold = 0.5f;

        private Rigidbody2D _rb;
        private Vector2 _moveInput;
        private float _kickTimeRemaining;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0f;
        }

        private void Update()
        {
            _moveInput = ReadMoveInput();

            bool wasAtRest = _rb.linearVelocity.sqrMagnitude < _kickRestThreshold * _kickRestThreshold;
            if (_moveInput.sqrMagnitude > 0f && wasAtRest && _kickTimeRemaining <= 0f)
            {
                _kickTimeRemaining = _kickDuration;
            }

            if (_kickTimeRemaining > 0f)
            {
                _kickTimeRemaining -= Time.deltaTime;
            }
        }

        private void FixedUpdate()
        {
            float accel = _acceleration;
            if (_kickTimeRemaining > 0f)
            {
                accel *= _kickMultiplier;
            }

            Vector2 velocity = _rb.linearVelocity;
            velocity += _moveInput * accel * Time.fixedDeltaTime;

            velocity *= Mathf.Clamp01(1f - _drag * Time.fixedDeltaTime);

            if (velocity.magnitude > _maxSpeed)
            {
                velocity = velocity.normalized * _maxSpeed;
            }

            _rb.linearVelocity = velocity;
        }

        private static Vector2 ReadMoveInput()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return Vector2.zero;
            }

            Vector2 input = Vector2.zero;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) input.y += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) input.y -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input.x += 1f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input.x -= 1f;

            return input.sqrMagnitude > 1f ? input.normalized : input;
        }
    }
}
