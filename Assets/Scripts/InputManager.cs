using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public sealed class InputManager : MonoBehaviour
{
    [SerializeField] private Grid _grid;

    public static InputManager Instance { get; private set; }

    // Game input properties
    public static Vector2 Movement => Instance != null ? Instance._movement : Vector2.zero;
    public static bool JumpWasPressed => Instance != null && Instance._jumpWasPressed;
    public static bool JumpIsHeld => Instance != null && Instance._jumpIsHeld;

    // Editor input properties
    public static TilePosition? MousePos => Instance != null ? Instance._mousePos : null; 
    public static Vector2 MouseWorldPos => Instance._mouseWorldPos; 
    public static bool LeftPressed => Mouse.current.leftButton.wasPressedThisFrame;
    public static bool RightPressed => Mouse.current.rightButton.wasPressedThisFrame;

    public static bool LeftHeld => Mouse.current.leftButton.isPressed;
    public static bool RightHeld => Mouse.current.rightButton.isPressed;

    private Vector2 _movement;
    private bool _jumpWasPressed;
    private bool _jumpIsHeld;
    private InputAction _moveAction;
    private InputAction _jumpAction;
    private TilePosition _mousePos;
    private Vector2 _mouseWorldPos;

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

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int cellPos = _grid.WorldToCell(worldPos);
        _mouseWorldPos = new(worldPos.x, worldPos.y);
        _mousePos = new(cellPos.x, cellPos.y);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}