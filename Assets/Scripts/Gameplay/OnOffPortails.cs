using UnityEngine;

/// <summary>
/// A portal that teleports the player to a linked partner portal.
/// Both portals must share the same <see cref="OnOffColor"/>; they activate and deactivate
/// together in response to the matching <see cref="OnOffStateChanged"/> event.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public sealed class OnOffPortal : MonoBehaviour
{
    [Header("Portal Configuration")]
    [SerializeField] private OnOffPortal _linkedPortal;
    [Tooltip("Position offset applied to the destination, relative to the linked portal's transform.")]
    [SerializeField] private Vector2 _spawnOffset = Vector2.zero;
    [Tooltip("Seconds before either portal can teleport again after use.")]
    [SerializeField, Range(0.1f, 2f)] private float _cooldownDuration = 0.5f;

    [Header("OnOff Configuration")]
    [SerializeField] private OnOffColor _color = OnOffColor.Blue;
    [SerializeField] private OnOffColorPalette _colorPalette;
    [Tooltip("When true the portal is active while the switch is ON; when false it is active while OFF.")]
    [SerializeField] private bool _activeWhenOn = true;

    [Header("Visual Components")]
    [SerializeField] private SpriteRenderer _spriteBlock;
    [SerializeField] private SpriteRenderer _spriteBlockBorder;
    [SerializeField] private SpriteRenderer _spriteBlockBorder1;
    [SerializeField] private SpriteRenderer _spriteBlockBorder2;
    [SerializeField] private SpriteRenderer _spriteBlockBorder3;

    [Header("Effects")]
    [SerializeField] private ParticleSystem _activeParticles;
    [SerializeField] private AudioClip _teleportSound;

    private AudioSource _audioSource;
    private bool _isActiveBySwitch;
    private bool _canTeleport = true;
    private float _cooldownTimer;

    public bool IsActiveBySwitch => _isActiveBySwitch;
    public bool ActiveWhenOn => _activeWhenOn;
    public bool CanTeleport => _canTeleport && _isActiveBySwitch;
    public OnOffColor Color => _color;
    public OnOffPortal LinkedPortal => _linkedPortal;

    /// <summary>Assigns the partner portal at runtime (called by <see cref="LevelManager"/>).</summary>
    public void SetLinkedPortal(OnOffPortal portal) => _linkedPortal = portal;

    private void Awake()
    {
        if (_teleportSound != null)
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.playOnAwake = false;
            _audioSource.clip = _teleportSound;
        }

        GameEventBus.Subscribe<OnOffStateChanged>(OnStateChanged);
        SetActiveBySwitch(_activeWhenOn);
    }

    private void OnDestroy()
    {
        GameEventBus.Unsubscribe<OnOffStateChanged>(OnStateChanged);
    }

    private void Update()
    {
        if (_canTeleport) return;

        _cooldownTimer -= Time.deltaTime;
        if (_cooldownTimer <= 0f)
            _canTeleport = true;
    }

    /// <summary>Configures this portal from serialised level data.</summary>
    public void Initialize(PortalData data)
    {
        _color = data.color;
        _activeWhenOn = data.activeWhenOn;
        SetActiveBySwitch(_activeWhenOn);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (!_isActiveBySwitch || !_canTeleport) return;

        if (_linkedPortal == null)
        {
            Debug.LogWarning($"[OnOffPortal] '{name}' has no linked portal.", this);
            return;
        }

        if (!_linkedPortal._isActiveBySwitch) return;

        ExecuteTeleport();
    }
    private void OnStateChanged(OnOffStateChanged evt)
    {
        if (evt.Color != _color) return;

        bool shouldBeActive = _activeWhenOn ? evt.IsOn : !evt.IsOn;
        SetActiveBySwitch(shouldBeActive);
    }
    private void SetActiveBySwitch(bool active)
    {
        _isActiveBySwitch = active;
        UpdateVisuals(active);

        if (_activeParticles != null)
        {
            if (active && !_activeParticles.isPlaying)
                _activeParticles.Play();
            else if (!active && _activeParticles.isPlaying)
                _activeParticles.Stop();
        }
    }

    private void ExecuteTeleport()
    {
        var destination = _linkedPortal.transform.position + (Vector3)_linkedPortal._spawnOffset;
        GameEventBus.Publish(new OnEnterPortal(destination));

        _audioSource?.Play();

        // Share cooldown with the linked portal so the player cannot immediately teleport back.
        _canTeleport = false;
        _cooldownTimer = _cooldownDuration;

        _linkedPortal._canTeleport = false;
        _linkedPortal._cooldownTimer = _cooldownDuration;
    }

    private void UpdateVisuals(bool active)
    {
        if (_colorPalette == null) return;

        var primary = _colorPalette.GetColor(_color, active, principal: true);
        var secondary = _colorPalette.GetColor(_color, active, principal: false);

        if (_spriteBlock != null) _spriteBlock.color = primary;
        if (_spriteBlockBorder != null) _spriteBlockBorder.color = secondary;
        if (_spriteBlockBorder1 != null) _spriteBlockBorder1.color = secondary;
        if (_spriteBlockBorder2 != null) _spriteBlockBorder2.color = secondary;
        if (_spriteBlockBorder3 != null) _spriteBlockBorder3.color = secondary;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (_colorPalette == null)
            Debug.LogWarning("[OnOffPortal] ColorPalette is not assigned.", this);

        if (_linkedPortal == this)
        {
            Debug.LogError("[OnOffPortal] A portal cannot link to itself.", this);
            _linkedPortal = null;
        }

        if (_linkedPortal != null && _linkedPortal._linkedPortal != this)
            Debug.LogWarning("[OnOffPortal] Portal link is not bidirectional.", this);

        if (Application.isPlaying && _colorPalette != null)
            UpdateVisuals(_isActiveBySwitch);
    }

    private void OnDrawGizmos()
    {
        if (_linkedPortal == null || _colorPalette == null) return;

        var gizmoColor = _colorPalette.GetColor(_color, _activeWhenOn, principal: true);
        gizmoColor.a = Application.isPlaying ? (_isActiveBySwitch ? 1f : 0.3f) : 1f;
        Gizmos.color = gizmoColor;

        Gizmos.DrawLine(transform.position, _linkedPortal.transform.position);

        var spawnPos = _linkedPortal.transform.position + (Vector3)_linkedPortal._spawnOffset;
        Gizmos.color = _colorPalette.GetColor(_color, isOn: true, principal: true);
        Gizmos.DrawWireSphere(spawnPos, 0.3f);

        Gizmos.color = gizmoColor;
        UnityEditor.Handles.DrawWireDisc(transform.position, Vector3.forward, 0.5f);

        if (!_activeWhenOn)
        {
            var p = transform.position;
            Gizmos.DrawLine(p + new Vector3(-0.3f, -0.3f), p + new Vector3(0.3f, 0.3f));
            Gizmos.DrawLine(p + new Vector3(-0.3f, 0.3f), p + new Vector3(0.3f, -0.3f));
        }

        if (Application.isPlaying && !_canTeleport)
        {
            Gizmos.color = _colorPalette.GetColor(_color, isOn: true, principal: true);
            float ratio = _cooldownTimer / _cooldownDuration;
            UnityEditor.Handles.DrawWireDisc(transform.position, Vector3.forward, 0.6f * ratio);
        }

        if (!Application.isPlaying)
            UpdateVisuals(_isActiveBySwitch);
    }
#endif
}