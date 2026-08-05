using UnityEngine;

public sealed class ScreenAudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource _source;
    [SerializeField] private AudioClip _next, _back, _select, _confirm, _intro, _outro;

    public void PlayIntro() => AudioExtensions.PlaySound(_source, _intro);
    public void PlayOutro() => AudioExtensions.PlaySound(_source, _outro);

    public void PlayNext() => AudioExtensions.PlaySound(_source, _next);
    public void PlayBack() => AudioExtensions.PlaySound(_source, _back);
    public void PlaySelect() => AudioExtensions.PlaySound(_source, _select);
    public void PlayConfirm() => AudioExtensions.PlaySound(_source, _confirm);
}