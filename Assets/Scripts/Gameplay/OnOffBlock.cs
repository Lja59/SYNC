using UnityEngine;

/// <summary>
/// A solid block that activates or deactivates in response to an <see cref="OnOffStateChanged"/>
/// event matching its configured colour.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public sealed class OnOffBlock : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private OnOffColor _color = OnOffColor.Blue;
    [SerializeField] private OnOffColorPalette _colorPalette;
    [Tooltip("When true this block is solid while the switch is ON; when false it is solid while the switch is OFF.")]
    [SerializeField] private bool _activeWhenOn = true;

    [Header("Visual Components")]
    [SerializeField] private SpriteRenderer _spriteBlock;
    [SerializeField] private SpriteRenderer _spriteBlockBorder;

    private Collider2D _collider;
    private bool _isActive;
    public bool IsActive => _isActive;
    public OnOffColor Color => _color;
    public bool ActiveWhenOn => _activeWhenOn;
    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
        GameEventBus.Subscribe<OnOffStateChanged>(OnStateChanged);
        SetActive(_activeWhenOn);
    }

    private void OnDestroy()
    {
        GameEventBus.Unsubscribe<OnOffStateChanged>(OnStateChanged);
    }
    /// <summary>
    /// Configures this block from serialised level data.
    /// Safe to call at any point after <c>Awake</c> has run.
    /// </summary>
    public void Initialize(BlockData data)
    {
        _color = data.color;
        _activeWhenOn = data.activeWhenOn;

        // Ensure the collider reference is valid if Initialize is called before Awake.
        if (_collider == null)
            _collider = GetComponent<Collider2D>();

        SetActive(_activeWhenOn);
    }
    private void OnStateChanged(OnOffStateChanged evt)
    {
        if (evt.Color != _color) return;

        bool shouldBeActive = _activeWhenOn ? evt.IsOn : !evt.IsOn;
        SetActive(shouldBeActive);
    }
    private void SetActive(bool active)
    {
        _isActive = active;

        if (_collider != null)
            _collider.enabled = active;

        UpdateVisuals(active);
    }

    private void UpdateVisuals(bool active)
    {
        if (_colorPalette == null) return;

        var primary = _colorPalette.GetColor(_color, active, principal: true);
        var secondary = _colorPalette.GetColor(_color, active, principal: false);

        if (_spriteBlock != null) _spriteBlock.color = primary;
        if (_spriteBlockBorder != null) _spriteBlockBorder.color = secondary;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (_colorPalette == null)
            Debug.LogWarning("[OnOffBlock] ColorPalette is not assigned.", this);

        if (Application.isPlaying && _colorPalette != null)
            UpdateVisuals(_isActive);
    }

    private void OnDrawGizmos()
    {
        if (_colorPalette == null) return;

        var gizmoColor = _colorPalette.GetColor(_color, principal: true, isOn: true);
        gizmoColor.a = Application.isPlaying ? (_isActive ? 1f : 0.3f) : 1f;
        Gizmos.color = gizmoColor;

        var size = GetComponent<Collider2D>()?.bounds.size ?? Vector3.one;
        Gizmos.DrawWireCube(transform.position, size);

        if (!_activeWhenOn)
        {
            // Draw an X to indicate "active when OFF".
            var p = transform.position;
            Gizmos.DrawLine(p + new Vector3(-0.2f, -0.2f), p + new Vector3(0.2f, 0.2f));
            Gizmos.DrawLine(p + new Vector3(-0.2f, 0.2f), p + new Vector3(0.2f, -0.2f));
        }

        if (!Application.isPlaying)
            UpdateVisuals(_activeWhenOn);
    }
#endif
}