using UnityEngine;

public class OnOffBlockAudio : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip[] _enableSounds;
    [SerializeField] private AudioClip[] _disableSounds;

    public void PlayState(bool active) => AudioExtensions.PlaySound(_audioSource, active ? _enableSounds : _disableSounds);
}