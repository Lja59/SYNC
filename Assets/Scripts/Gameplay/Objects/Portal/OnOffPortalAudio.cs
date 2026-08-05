using System;
using UnityEngine;

public class OnOffPortalAudio : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip[] _teleportSounds;

    public void PlayTeleport() => AudioExtensions.PlaySound(_audioSource, _teleportSounds);
}