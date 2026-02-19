using UnityEngine;

/// <summary>
/// A trigger the player walks into to toggle all blocks and portals of a matching colour.
/// The switch fires an <see cref="OnOffStateChanged"/> event on the <see cref="GameEventBus"/>;
/// it also listens for that same event so multiple switches sharing a colour stay in sync.
/// </summary>
public sealed class OnOffSwitch : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private OnOffColor _color = OnOffColor.Blue;
    [SerializeField] private OnOffColorPalette _colorPalette;
    [Tooltip("The state this switch is in at the start of a level.")]
    [SerializeField] private bool _startActive = true;
    [Tooltip("Minimum seconds between state changes, preventing rapid toggling.")]
    [SerializeField, Range(0f, 1f)] private float _cooldownDuration = 0.1f;

    [Header("Visual Components")]
    [SerializeField] private SpriteRenderer _spriteBlock;
    [SerializeField] private SpriteRenderer _spriteBlockBorder;
    [SerializeField] private SpriteRenderer _spriteBlockIcon;

    [Header("Icon Sprites")]
    [SerializeField] private Sprite _spriteOn;
    [SerializeField] private Sprite _spriteOff;

    [Header("Audio")]
    [SerializeField] private AudioClip _switchSound;

    private bool _isActive;
    private float _cooldownTimer;
    private bool _onCooldown;
    private AudioSource _audioSource;

    public bool IsActive => _isActive;
    public bool StartActive => _startActive;
    public OnOffColor Color => _color;

    private void Awake()
    {
        _isActive = _startActive;

        if (_switchSound != null)
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.playOnAwake = false;
            _audioSource.clip = _switchSound;
        }

        GameEventBus.Subscribe<OnOffStateChanged>(OnStateChanged);
        UpdateVisuals(_isActive);
    }

    private void Start()
    {
        // Broadcast initial state so blocks/portals initialise correctly.
        GameEventBus.Publish(new OnOffStateChanged(_color, _isActive));
    }

    private void OnDestroy()
    {
        GameEventBus.Unsubscribe<OnOffStateChanged>(OnStateChanged);
    }

    private void Update()
    {
        if (!_onCooldown) return;

        _cooldownTimer -= Time.deltaTime;
        if (_cooldownTimer <= 0f)
            _onCooldown = false;
    }

    /// <summary>Configures this switch from serialised level data.</summary>
    public void Initialize(SwitchData data)
    {
        _color = data.color;
        _startActive = data.startActive;
        _isActive = _startActive;
        UpdateVisuals(_isActive);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_onCooldown) return;
        if (!other.CompareTag("Player")) return;

        // Determine the new state to broadcast.
        // If startActive == true  → switch starts ON, player press makes it OFF, etc.
        // We publish the *inverse* of the current global state for this colour.
        bool nextState = _startActive ? !_isActive : _isActive;
        GameEventBus.Publish(new OnOffStateChanged(_color, nextState));
    }
    private void OnStateChanged(OnOffStateChanged evt)
    {
        if (evt.Color != _color) return;

        _isActive = _startActive ? evt.IsOn : !evt.IsOn;

        _onCooldown = true;
        _cooldownTimer = _cooldownDuration;

        _audioSource?.Play();
        UpdateVisuals(_isActive);
    }
    private void UpdateVisuals(bool active)
    {
        if (_colorPalette == null) return;

        var primary = _colorPalette.GetColor(_color, active, principal: true);
        var secondary = _colorPalette.GetColor(_color, active, principal: false);

        if (_spriteBlock != null) _spriteBlock.color = primary;
        if (_spriteBlockBorder != null) _spriteBlockBorder.color = secondary;

        if (_spriteBlockIcon != null)
        {
            _spriteBlockIcon.sprite = active ? _spriteOn : _spriteOff;
            _spriteBlockIcon.color = secondary;
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (_colorPalette == null)
            Debug.LogWarning("[OnOffSwitch] ColorPalette is not assigned.", this);

        if (_spriteOn == null || _spriteOff == null)
            Debug.LogWarning("[OnOffSwitch] ON/OFF sprites are not assigned.", this);

        if (Application.isPlaying && _colorPalette != null)
            UpdateVisuals(_isActive);
    }

    private void OnDrawGizmos()
    {
        if (_colorPalette == null) return;

        var gizmoColor = _colorPalette.GetColor(_color, _startActive, principal: true);
        Gizmos.color = gizmoColor;
        Gizmos.DrawWireSphere(transform.position, 0.5f);

        bool displayActive = Application.isPlaying ? _isActive : _startActive;
        if (displayActive)
            Gizmos.DrawSphere(transform.position, 0.3f);

        if (!Application.isPlaying)
            UpdateVisuals(_startActive);
    }
#endif
}