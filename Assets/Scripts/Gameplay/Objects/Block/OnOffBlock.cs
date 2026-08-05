using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public sealed class OnOffBlock : MonoBehaviour
{
    [SerializeField] private OnOffBlockRenderer _renderer;
    [SerializeField] private OnOffBlockAudio _audio;

    [Header("Gameplay")]
    [SerializeField] private Collider2D _collider;
    [SerializeField] private ObjectType _objectType = ObjectType.Block;
    [SerializeField] private OnOffColor _color = OnOffColor.Blue;
    [SerializeField] private bool _activeWhenOn = true;
    private bool _enabled = false;
    private bool _isActive;
    private bool _initialized;

    private void Awake()
    {
        GameEventBus.Subscribe<OnOffStateChanged>(OnStateChanged);
    }
    private void OnDestroy()
    {
        GameEventBus.Unsubscribe<OnOffStateChanged>(OnStateChanged);
    }
    public void Initialize(BlockRuntimeData data)
    {
        _enabled = true;
        _color = data.Color;
        _activeWhenOn = data.ActiveWhenOn;

        SetActive(_activeWhenOn);
    }
    public void ResetBlock()
    {
        _enabled = false;
    }
    private void OnStateChanged(OnOffStateChanged evt)
    {
        if (!_enabled)
            return;

        if (evt.Color != _color) 
            return;

        bool shouldBeActive = _activeWhenOn ? evt.IsOn : !evt.IsOn;
        SetActive(shouldBeActive);
    }
    private void SetActive(bool active)
    {
        bool stateChanged = _isActive != active;

        _isActive = active;
        _collider.enabled = active;

        if (_initialized && stateChanged)
            _audio.PlayState(active);

        _renderer.UpdateVisuals(_objectType, _color, active);

        _initialized = true;
    }
}