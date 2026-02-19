using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Displays real-time debug information about the active level during play.
/// Toggle visibility with the configured key (default F3).
/// </summary>
public sealed class LevelDebugger : MonoBehaviour
{
    // ── Inspector ─────────────────────────────────────────────────────────────

    [Header("UI References")]
    [SerializeField] private Text _levelNameText;
    [SerializeField] private Text _levelNumberText;
    [SerializeField] private Text _objectCountText;
    [SerializeField] private Text _playerPositionText;

    [Header("Settings")]
    [SerializeField] private bool _showOnStart = true;
    [SerializeField] private KeyCode _toggleKey = KeyCode.F3;

    // ── Unity lifecycle ───────────────────────────────────────────────────────

    private void Start()
    {
        SetVisible(_showOnStart);
    }

    private void Update()
    {
        if (Input.GetKeyDown(_toggleKey))
            SetVisible(!gameObject.activeSelf);

        if (gameObject.activeSelf)
            Refresh();
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    private void SetVisible(bool visible) => gameObject.SetActive(visible);

    private void Refresh()
    {
        var level = LevelManager.Instance?.CurrentLevel;
        if (level != null)
        {
            if (_levelNameText != null) _levelNameText.text = $"Level: {level.levelName}";
            if (_levelNumberText != null) _levelNumberText.text = $"#: {level.levelNumber}";
            if (_objectCountText != null) _objectCountText.text = $"Objects: {level.GetTotalObjectCount()}";
        }

        var player = LevelManager.Instance?.CurrentPlayer;
        if (player != null && _playerPositionText != null)
        {
            var p = player.transform.position;
            _playerPositionText.text = $"Player: ({p.x:F2}, {p.y:F2})";
        }
    }
}