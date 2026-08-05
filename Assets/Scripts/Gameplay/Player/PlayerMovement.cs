using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public sealed class PlayerMovement : MonoBehaviour
{
    [SerializeField] private PlayerRenderer _renderer;
    [SerializeField] private PlayerAudio _audio;

    [Header("Gameplay")]
    [SerializeField] private PlayerMovementData _data;
    [SerializeField] private BoxCollider2D _bodyCollider;
    [SerializeField] private BoxCollider2D _feetCollider;


    public event Action<bool> GroundedChanged;
    public event Action Jumped;

    private Rigidbody2D _rb;
    private float _velocityX;
    private bool _isGrounded;
    private bool _movementEnabled = true;

    private float _lastGroundedTime;
    private float _lastJumpPressedTime;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 0f;
        _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        _rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        GameEventBus.Subscribe<OnEnterPortal>(OnEnterPortal);
    }
    private void OnDestroy()
    {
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
    public void EnabledPlayer()
    {
        _movementEnabled = true;
        _rb.simulated = true;
    }
    public void DisabledPlayer()
    {
        _movementEnabled = false;
        _rb.simulated = false;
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
        {
            if (_isGrounded)
                _audio.PlayLand();

            GroundedChanged?.Invoke(_isGrounded);
        }
    }
    private void UpdateCoyoteTimer()
    {
        if (_isGrounded)
            _lastGroundedTime = Time.time;
    }
    private void ApplyHorizontalMovement()
    {
        float inputX = InputManager.Movement.x;
        _renderer.FlipPlayer(inputX);

        if (Mathf.Abs(inputX) < _data.InputDeadZone)
            inputX = 0f;

        float targetVelocityX = inputX * _data.MaxSpeed;
        float delta = (inputX != 0f ? _data.Acceleration : _data.Deceleration) * Time.fixedDeltaTime;
        _velocityX = Mathf.MoveTowards(_velocityX, targetVelocityX, delta);

        _audio.PlayMove(_isGrounded && Mathf.Abs(_velocityX) > 0.1f, Mathf.Abs(_velocityX) / _data.MaxSpeed);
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
        _audio.PlayJump();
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
    private void OnDrawGizmos()
    {
        if (!Application.isPlaying || _feetCollider == null) return;

        Gizmos.color = _isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireCube(_feetCollider.bounds.center, _feetCollider.bounds.size);
    }
#endif
}