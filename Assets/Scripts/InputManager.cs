using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// New Unity input system manager that reads player input and provides static properties for movement and jump states.
/// </summary>
[RequireComponent(typeof(PlayerInput))]
public sealed class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }
    public static Vector2 Movement => Instance != null ? Instance._movement : Vector2.zero;
    public static bool JumpWasPressed => Instance != null && Instance._jumpWasPressed;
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