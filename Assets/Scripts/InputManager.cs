using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Singleton that reads raw input once per frame and exposes it via static properties.
/// All game code should read from this class rather than polling <see cref="Input"/> or
/// <see cref="InputAction"/> directly, centralising the input layer.
/// </summary>
[RequireComponent(typeof(PlayerInput))]
public sealed class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    /// <summary>Normalised horizontal/vertical movement input this frame.</summary>
    public static Vector2 Movement => Instance != null ? Instance._movement : Vector2.zero;

    /// <summary><c>true</c> during the single frame the jump button was first pressed.</summary>
    public static bool JumpWasPressed => Instance != null && Instance._jumpWasPressed;

    /// <summary><c>true</c> while the jump button is held down.</summary>
    public static bool JumpIsHeld => Instance != null && Instance._jumpIsHeld;

    private Vector2 _movement;
    private bool _jumpWasPressed;
    private bool _jumpIsHeld;

    private InputAction _moveAction;
    private InputAction _jumpAction;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        var playerInput = GetComponent<PlayerInput>();

        _moveAction = playerInput.actions["Move"];
        _jumpAction = playerInput.actions["Jump"];

        if (_moveAction == null || _jumpAction == null)
        {
            Debug.LogError("[InputManager] Required actions 'Move' or 'Jump' not found in InputActionAsset.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        _movement = _moveAction.ReadValue<Vector2>();
        _jumpWasPressed = _jumpAction.WasPressedThisFrame();
        _jumpIsHeld = _jumpAction.IsPressed();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}