using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public sealed class OnOffPortal : MonoBehaviour
{
    [SerializeField] private OnOffPortalRenderer _renderer;
    [SerializeField] private OnOffPortalAudio _audio;

    [Header("Gameplay")]
    [SerializeField] private OnOffPortal _linkedPortal;
    [SerializeField] private Vector2 _spawnOffset = Vector2.zero;
    [SerializeField, Range(0.1f, 2f)] private float _cooldownDuration = 0.5f;
    [SerializeField] private ObjectType _objectType = ObjectType.Portal;
    [SerializeField] private OnOffColor _color = OnOffColor.Blue;
    [SerializeField] private OnOffSpritePalette _spritePalette;
    [SerializeField] private bool _activeWhenOn = true;
    private bool _enabled = false;
    private bool _isActiveBySwitch;
    private bool _canTeleport = true;
    private float _cooldownTimer;
    public void SetLinkedPortal(OnOffPortal portal) => _linkedPortal = portal;
    private bool _initialized;

    private void Awake()
    {
        GameEventBus.Subscribe<OnOffStateChanged>(OnStateChanged);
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
    public void Initialize(PortalRuntimeData data)
    {
        _enabled = true;
        _color = data.Color;
        _activeWhenOn = data.ActiveWhenOn;
        SetActiveBySwitch(_activeWhenOn);
    }
    public void ResetPortal()
    {
        _enabled = false;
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
        if (!_enabled)
            return;

        if (evt.Color != _color) 
            return;

        bool shouldBeActive = _activeWhenOn ? evt.IsOn : !evt.IsOn;
        SetActiveBySwitch(shouldBeActive);
    }
    private void SetActiveBySwitch(bool active)
    {
        bool stateChanged = _isActiveBySwitch != active;

        _isActiveBySwitch = active;

        _renderer.UpdateVisuals(_objectType, _color, active);

        _initialized = true;
    }
    private void ExecuteTeleport()
    {
        var destination = _linkedPortal.transform.position + (Vector3)_linkedPortal._spawnOffset;
        GameEventBus.Publish(new OnEnterPortal(destination));

        _audio.PlayTeleport();

        _canTeleport = false;
        _cooldownTimer = _cooldownDuration;

        _linkedPortal._canTeleport = false;
        _linkedPortal._cooldownTimer = _cooldownDuration;
    }
}