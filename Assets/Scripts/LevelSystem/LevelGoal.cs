using UnityEngine;

/// <summary>
/// Marks the exit of a level.
/// When the player collider enters the trigger, the level is marked as complete
/// and the next level begins loading after a brief delay.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public sealed class LevelGoal : MonoBehaviour
{
    // ── Inspector ─────────────────────────────────────────────────────────────

    [Header("Visual")]
    [SerializeField] private ParticleSystem _completionParticles;

    [Header("Audio")]
    [SerializeField] private AudioClip _completionSound;

    [Header("Settings")]
    [Tooltip("Seconds to wait before loading the next level.")]
    [SerializeField, Range(0f, 5f)] private float _nextLevelDelay = 1.5f;

    // ── Private state ─────────────────────────────────────────────────────────

    private AudioSource _audioSource;
    private float _levelStartTime;
    private bool _hasBeenCompleted;

    // ── Unity lifecycle ───────────────────────────────────────────────────────

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;

        if (_completionSound != null)
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.playOnAwake = false;
            _audioSource.clip = _completionSound;
        }

        GameEventBus.Subscribe<OnLevelLoaded>(OnLevelLoaded);
    }

    private void OnDestroy()
    {
        GameEventBus.Unsubscribe<OnLevelLoaded>(OnLevelLoaded);
    }

    // ── Event handlers ────────────────────────────────────────────────────────

    private void OnLevelLoaded(OnLevelLoaded evt)
    {
        _levelStartTime = Time.time;
        _hasBeenCompleted = false;
    }

    // ── Collision ─────────────────────────────────────────────────────────────

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_hasBeenCompleted) return;
        if (!other.CompareTag("Player")) return;

        CompleteLevel();
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    private void CompleteLevel()
    {
        _hasBeenCompleted = true;

        float completionTime = Time.time - _levelStartTime;

        if(_completionParticles != null)
            _completionParticles?.Play();
        if(_audioSource != null)
            _audioSource?.Play();

        var currentLevel = LevelManager.Instance?.CurrentLevel;
        if (currentLevel != null)
            GameEventBus.Publish(new OnLevelCompleted(currentLevel, completionTime));

        Invoke(nameof(LoadNextLevel), _nextLevelDelay);
    }

    private void LoadNextLevel() => LevelSequence.Instance?.LoadNextLevel();

    // ── Editor ────────────────────────────────────────────────────────────────

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        var bounds = GetComponent<Collider2D>()?.bounds.size ?? Vector3.one;
        Gizmos.DrawWireCube(transform.position, bounds);

        Gizmos.color = Color.yellow;
        var pos = transform.position;
        Gizmos.DrawLine(pos + Vector3.up * 0.5f, pos + Vector3.down * 0.5f);
        Gizmos.DrawLine(pos + Vector3.left * 0.5f, pos + Vector3.right * 0.5f);
    }
#endif
}