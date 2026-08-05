using UnityEngine;

public class OnOffSwitchAudio : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip[] _switchOnSounds;
    [SerializeField] private AudioClip[] _switchOffSounds;

    public void PlayState(bool active) => AudioExtensions.PlaySound(_audioSource, active? _switchOnSounds : _switchOffSounds);
}