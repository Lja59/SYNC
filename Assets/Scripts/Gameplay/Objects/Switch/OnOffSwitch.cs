using UnityEngine;

public sealed class OnOffSwitch : MonoBehaviour
{
    [SerializeField] private OnOffSwitchRenderer _renderer;
    [SerializeField] private OnOffSwitchAudio _audio;

    [Header("Gameplay")]
    [SerializeField] private ObjectType _objectType = ObjectType.Switch;
    [SerializeField] private OnOffColor _color = OnOffColor.Blue;
    [SerializeField] private OnOffSpritePalette _spritePalette;
    [SerializeField] private bool _startActive = true;
    [SerializeField, Range(0f, 1f)] private float _cooldownDuration = 0.1f;
    private bool _enabled = false;
    private bool _isActive;
    private float _cooldownTimer;
    private bool _onCooldown;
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
        if (!_onCooldown) return;

        _cooldownTimer -= Time.deltaTime;
        if (_cooldownTimer <= 0f)
            _onCooldown = false;
    }
    public void Initialize(SwitchRuntimeData data)
    {
        _enabled = true;
        _color = data.Color;
        _startActive = data.StartActive;
        _isActive = _startActive;
        _renderer.UpdateVisuals(_objectType, _color, _isActive);
    }
    public void ResetSwitch()
    {
        _enabled = false;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_onCooldown) return;
        if (!other.CompareTag("Player")) return;

        bool nextState = _startActive ? !_isActive : _isActive;
        GameEventBus.Publish(new OnOffStateChanged(_color, nextState));
    }
    private void OnStateChanged(OnOffStateChanged evt)
    {
        if (!_enabled)
            return;

        if (evt.Color != _color)
            return;

        _isActive = _startActive ? evt.IsOn : !evt.IsOn;

        _onCooldown = true;
        _cooldownTimer = _cooldownDuration;

        _renderer.UpdateVisuals(_objectType, _color, _isActive);
        _audio.PlayState(evt.IsOn);
    }
}