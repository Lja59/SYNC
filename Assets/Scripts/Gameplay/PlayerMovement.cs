using System;
using UnityEngine;

/// <summary>
/// Platformer movement controller: horizontal sliding, fixed-height jump, coyote time,
/// jump buffering, and custom gravity.
/// Listens to <see cref="GameEventBus"/> for enable/disable and teleport events.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public sealed class PlayerMovement : MonoBehaviour
{
    // ── Inspector ─────────────────────────────────────────────────────────────

    [Header("Configuration")]
    [SerializeField] private PlayerMovementData _data;

    [Header("Colliders")]
    [SerializeField] private BoxCollider2D _bodyCollider;
    [SerializeField] private BoxCollider2D _feetCollider;

    // ── Events ────────────────────────────────────────────────────────────────

    /// <summary>Fired whenever the grounded state changes.</summary>
    public event Action<bool> GroundedChanged;

    /// <summary>Fired on the frame a jump is executed.</summary>
    public event Action Jumped;

    // ── Public API ────────────────────────────────────────────────────────────

    public bool IsGrounded => _isGrounded;

    // ── Private state ─────────────────────────────────────────────────────────

    private Rigidbody2D _rb;
    private float _velocityX;
    private bool _isGrounded;
    private bool _movementEnabled = true;

    private float _lastGroundedTime;
    private float _lastJumpPressedTime;

    // ── Unity lifecycle ───────────────────────────────────────────────────────

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 0f; // Gravity is applied manually for full control.
        _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        _rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        GameEventBus.Subscribe<OnEnabledPlayerMovement>(OnMovementEnabled);
        GameEventBus.Subscribe<OnDisabledPlayerMovement>(OnMovementDisabled);
        GameEventBus.Subscribe<OnEnterPortal>(OnEnterPortal);
    }

    private void OnDestroy()
    {
        GameEventBus.Unsubscribe<OnEnabledPlayerMovement>(OnMovementEnabled);
        GameEventBus.Unsubscribe<OnDisabledPlayerMovement>(OnMovementDisabled);
        GameEventBus.Unsubscribe<OnEnterPortal>(OnEnterPortal);
    }

    private void Update()
    {
        // Record the jump press time immediately so the buffer is as accurate as possible.
        if (_movementEnabled && InputManager.JumpWasPressed)
            _lastJumpPressedTime = Time.time;
    }

    private void FixedUpdate()
    {
        if (!_movementEnabled) return;

        CheckGround();
        UpdateCoyoteTimer();
        ApplyHorizontalMovement();
        TryJump();
        ApplyGravity();
    }

    // ── Event handlers ────────────────────────────────────────────────────────

    private void OnMovementEnabled(OnEnabledPlayerMovement _)
    {
        _movementEnabled = true;
    }

    private void OnMovementDisabled(OnDisabledPlayerMovement _)
    {
        _movementEnabled = false;
        _rb.linearVelocity = Vector2.zero;
        _velocityX = 0f;
    }

    private void OnEnterPortal(OnEnterPortal evt)
    {
        transform.position = evt.Destination;
        _rb.linearVelocity = Vector2.zero;
        _velocityX = 0f;
        _lastJumpPressedTime = -1f; // Cancel any buffered jump after teleporting.
    }

    // ── Ground check ──────────────────────────────────────────────────────────

    private void CheckGround()
    {
        bool wasGrounded = _isGrounded;
        _isGrounded = _feetCollider.IsTouchingLayers(_data.GroundLayer);

        if (_isGrounded != wasGrounded)
            GroundedChanged?.Invoke(_isGrounded);
    }

    private void UpdateCoyoteTimer()
    {
        if (_isGrounded)
            _lastGroundedTime = Time.time;
    }

    // ── Movement ──────────────────────────────────────────────────────────────

    private void ApplyHorizontalMovement()
    {
        float inputX = InputManager.Movement.x;

        if (Mathf.Abs(inputX) < _data.InputDeadZone)
            inputX = 0f;

        float targetVelocityX = inputX * _data.MaxSpeed;
        float delta = (inputX != 0f ? _data.Acceleration : _data.Deceleration) * Time.fixedDeltaTime;

        _velocityX = Mathf.MoveTowards(_velocityX, targetVelocityX, delta);
    }

    private void TryJump()
    {
        bool withinCoyoteWindow = Time.time - _lastGroundedTime <= _data.CoyoteTime;
        bool jumpBuffered = Time.time - _lastJumpPressedTime <= _data.JumpBufferTime;
        bool canJump = _isGrounded || withinCoyoteWindow;

        if (jumpBuffered && canJump)
            ExecuteJump();
    }

    private void ExecuteJump()
    {
        var velocity = _rb.linearVelocity;
        velocity.y = _data.JumpForce;
        _rb.linearVelocity = velocity;

        _lastJumpPressedTime = -1f; // Consume the buffered input.
        Jumped?.Invoke();
    }

    private void ApplyGravity()
    {
        var velocity = _rb.linearVelocity;

        if (_isGrounded && velocity.y <= 0f)
        {
            velocity.y = _data.GroundingForce;
        }
        else
        {
            float gravityThisFrame = velocity.y < 0f
                ? _data.Gravity * _data.FallGravityMultiplier
                : _data.Gravity;

            velocity.y -= gravityThisFrame * Time.fixedDeltaTime;
            velocity.y = Mathf.Max(velocity.y, -_data.MaxFallSpeed);
        }

        velocity.x = _velocityX;
        _rb.linearVelocity = velocity;
    }

    // ── Public utilities ──────────────────────────────────────────────────────

    /// <summary>
    /// Applies an instant vertical impulse — useful for jump pads or bounce surfaces.
    /// </summary>
    public void ForceJump(float force)
    {
        var velocity = _rb.linearVelocity;
        velocity.y = force;
        _rb.linearVelocity = velocity;
        Jumped?.Invoke();
    }

    // ── Editor ────────────────────────────────────────────────────────────────

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (_data == null) Debug.LogWarning("[PlayerMovement] PlayerMovementData is not assigned.", this);
        if (_bodyCollider == null) Debug.LogWarning("[PlayerMovement] Body collider is not assigned.", this);
        if (_feetCollider == null) Debug.LogWarning("[PlayerMovement] Feet collider is not assigned.", this);
    }

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying || _feetCollider == null) return;

        Gizmos.color = _isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireCube(_feetCollider.bounds.center, _feetCollider.bounds.size);
    }
#endif
}