using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public sealed class LevelGoal : MonoBehaviour
{
    [Header("Gameplay")]
    [SerializeField, Range(0f, 5f)] private float _nextLevelDelay = 1.5f;


    [Header("Audio")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip[] _completionSounds;

    private bool _completed;

    private void Start()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_completed)
            return;

        if (!other.CompareTag("Player"))
            return;

        _completed = true;
        StartCoroutine(CompleteLevel());
    }

    private IEnumerator CompleteLevel()
    {
        AudioExtensions.PlaySound(_audioSource, _completionSounds);

        yield return new WaitForSeconds(_nextLevelDelay);

        GameEventBus.Publish(new OnLevelCompleted());
        _completed = false;
    }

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