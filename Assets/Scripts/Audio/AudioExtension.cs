using UnityEngine;

public static class AudioExtensions
{
    public static void PlaySound(AudioSource source, AudioClip[] clips, float minValue = 0.95f, float maxValue = 1.05f)
    {
        if (source == null)
            return;

        if (clips == null || clips.Length == 0)
            return;

        source.pitch = Random.Range(minValue, maxValue);
        source.PlayOneShot(clips[Random.Range(0, clips.Length)]);
        source.pitch = 1f;
    }
    public static void PlaySound(AudioSource source, AudioClip clip)
    {
        if (source == null)
            return;

        if (clip == null)
            return;

        source.PlayOneShot(clip);
    }
}