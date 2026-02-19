using UnityEngine;

/// <summary>
/// Tuning parameters for <see cref="PlayerMovement"/>.
/// Stored as a ScriptableObject asset so values can be tweaked without recompiling
/// and shared across multiple player prefab variants.
/// </summary>
[CreateAssetMenu(fileName = "PlayerMovementData", menuName = "Game/Player Movement Data")]
public class PlayerMovementData : ScriptableObject
{
    // ── Ground detection ──────────────────────────────────────────────────────

    [Header("Ground Detection")]
    [Tooltip("Physics layers that count as solid ground.")]
    public LayerMask GroundLayer;

    // ── Horizontal movement ───────────────────────────────────────────────────

    [Header("Horizontal Movement")]
    [Tooltip("Maximum horizontal speed in units/s.")]
    [Range(1f, 20f)]
    public float MaxSpeed = 8f;

    [Tooltip("How quickly the player reaches MaxSpeed (units/s²).")]
    [Range(10f, 200f)]
    public float Acceleration = 80f;

    [Tooltip("How quickly the player comes to a stop when no input is applied (units/s²).")]
    [Range(10f, 200f)]
    public float Deceleration = 100f;

    [Tooltip("Input values below this threshold are treated as zero, preventing controller drift.")]
    [Range(0f, 0.3f)]
    public float InputDeadZone = 0.1f;

    // ── Jump ──────────────────────────────────────────────────────────────────

    [Header("Jump")]
    [Tooltip("Vertical impulse applied at jump start. Increase to jump higher.")]
    [Range(5f, 30f)]
    public float JumpForce = 15f;

    [Tooltip("Seconds after walking off a ledge during which the player can still jump (coyote time).")]
    [Range(0f, 0.3f)]
    public float CoyoteTime = 0.15f;

    [Tooltip("Seconds a jump input is buffered before the player lands.")]
    [Range(0f, 0.3f)]
    public float JumpBufferTime = 0.1f;

    // ── Gravity ───────────────────────────────────────────────────────────────

    [Header("Gravity")]
    [Tooltip("Downward acceleration applied each second while airborne.")]
    [Range(10f, 100f)]
    public float Gravity = 30f;

    [Tooltip("Gravity multiplier applied while the player is falling (negative Y velocity).")]
    [Range(1f, 3f)]
    public float FallGravityMultiplier = 1.5f;

    [Tooltip("Terminal falling speed in units/s.")]
    [Range(10f, 50f)]
    public float MaxFallSpeed = 25f;

    [Tooltip("Small downward force applied while grounded to keep the player snapped to the floor.")]
    [Range(-5f, 0f)]
    public float GroundingForce = -1f;

    // ── Derived values (read-only) ────────────────────────────────────────────

    /// <summary>
    /// Approximate peak jump height in world units.
    /// Derived from kinematics: h = v² / (2·g).
    /// </summary>
    public float ApproximateJumpHeight => JumpForce * JumpForce / (2f * Gravity);
}