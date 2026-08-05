using System;

public interface IScreen
{
    void PlayIntro();
    void PlayOutro(Action onComplete);
}