using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public sealed class PlayerMovement : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private PlayerMovementData _data;

    [Header("Colliders")]
    [SerializeField] private BoxCollider2D _bodyCollider;
    [SerializeField] private BoxCollider2D _feetCollider;

    public event Action<bool> GroundedChanged;
    public event Action Jumped;
    public bool IsGrounded => _isGrounded;

    private Rigidbody2D _rb;
    private float _velocityX;
    private bool _isGrounded;
    private bool _movementEnabled = true;

    private float _lastGroundedTime;
    private float _lastJumpPressedTime;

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
        _lastJumpPressedTime = -1f;
    }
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
    private void ApplyHorizontalMovement()
    {
        float inputX = InputManager.Movement.x;

        if (Mathf.Abs(inputX) < _data.InputDeadZone)
            inputX = 0f;

        float targetVelocityX = inputX * _data.MaxSpeed;
        float delta = (inputX != 0f ? _data.Acceleration : _data.Deceleration)
            * Time.fixedDeltaTime;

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

        _lastJumpPressedTime = -1f;
        Jumped?.Invoke();
    }
    private void ApplyGravity()
    {
        var velocity = _rb.linearVelocity;

        if (_isGrounded && velocity.y <= 0f)
            velocity.y = _data.GroundingForce;
        else
        {
            float gravityThisFrame = velocity.y < 0f ? _data.Gravity * _data.FallGravityMultiplier : _data.Gravity;
            velocity.y -= gravityThisFrame * Time.fixedDeltaTime;
            velocity.y = Mathf.Max(velocity.y, -_data.MaxFallSpeed);
        }

        velocity.x = _velocityX;
        _rb.linearVelocity = velocity;
    }
    public void ForceJump(float force)
    {
        var velocity = _rb.linearVelocity;
        velocity.y = force;
        _rb.linearVelocity = velocity;
        Jumped?.Invoke();
    }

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