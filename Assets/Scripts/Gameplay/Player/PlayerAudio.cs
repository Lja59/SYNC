using UnityEngine;
public class PlayerAudio : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;

    // Sons ponctuels
    [SerializeField] private AudioClip[] _jumpSounds;
    [SerializeField] private AudioClip[] _landSounds;

    // Son continu
    [SerializeField] private AudioSource _moveAudioSource;
    [SerializeField] private AudioClip _moveLoopSound;

    public void PlayMove(bool isMoving, float speed)
    {
        if (_moveAudioSource == null)
            return;

        if (isMoving)
        {
            if (!_moveAudioSource.isPlaying)
                _moveAudioSource.Play();
            _moveAudioSource.pitch = Mathf.Lerp(0.9f, 1.1f, speed);
        }
        else
        {
            if (_moveAudioSource.isPlaying)
                _moveAudioSource.Stop();
        }
    }
    public void PlayJump() => PlayRandom(_jumpSounds);
    public void PlayLand() => PlayRandom(_landSounds);
    private void PlayRandom(AudioClip[] clips)
    {
        if (_audioSource == null || clips == null || clips.Length == 0)
            return;

        _audioSource.pitch = Random.Range(0.97f, 1.03f);
        _audioSource.PlayOneShot(clips[Random.Range(0, clips.Length)]);
        _audioSource.pitch = 1f;
    }
}