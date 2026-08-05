using UnityEngine;

public sealed class MusicAudioManager : MonoBehaviour
{
    public static MusicAudioManager Instance { get; private set; }

    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip defaultMusic;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (source == null)
            source = GetComponent<AudioSource>();

        source.loop = true;
        source.playOnAwake = false;

        if (defaultMusic != null)
            Play(defaultMusic);
    }

    public void Play(AudioClip clip)
    {
        if (clip == null)
            return;

        if (source.clip == clip && source.isPlaying)
            return;

        source.clip = clip;
        source.Play();
    }

    public void Stop()
    {
        source.Stop();
    }

    public void Pause()
    {
        source.Pause();
    }

    public void Resume()
    {
        source.UnPause();
    }
}