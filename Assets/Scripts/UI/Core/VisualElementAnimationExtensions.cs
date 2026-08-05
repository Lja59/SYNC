using System;
using UnityEngine.UIElements;

/// <summary>
/// Shared fade + translate animation helpers used by every screen's
/// PlayIntro/PlayOutro. Centralizing this avoids re-implementing the same
/// "set initial style, schedule the transition-in, schedule the outro
/// callback" pattern in every IScreen, and keeps timings/behavior consistent.
/// </summary>
public static class VisualElementAnimationExtensions
{
    /// <summary>
    /// Sets the element to its "hidden" state (opacity 0, translated to
    /// <paramref name="from"/>) then schedules a transition to
    /// (opacity 1, translated to <paramref name="to"/>) after
    /// <paramref name="delayMs"/> milliseconds. Safe to call with a null
    /// element (e.g. if a UXML class name was renamed/removed).
    /// </summary>
    public static void FadeTranslateIn(this VisualElement element, Translate from, Translate to, int delayMs = 0)
    {
        if (element == null)
            return;

        element.style.opacity = 0;
        element.style.translate = from;

        element.schedule.Execute(() =>
        {
            element.style.opacity = 1;
            element.style.translate = to;
        }).StartingIn(delayMs);
    }

    /// <summary>
    /// Convenience overload for the common case where the element animates
    /// in to its natural position (translate 0,0).
    /// </summary>
    public static void FadeTranslateIn(this VisualElement element, Translate from, int delayMs = 0)
    {
        element.FadeTranslateIn(from, new Translate(0, 0), delayMs);
    }

    /// <summary>
    /// Immediately puts the element back into its "hidden" state
    /// (opacity 0, translated to <paramref name="from"/>). Used at the start
    /// of an outro, before the screen's root schedules the actual
    /// navigation callback. Safe to call with a null element.
    /// </summary>
    public static void FadeTranslateOut(this VisualElement element, Translate from)
    {
        if (element == null)
            return;

        element.style.opacity = 0;
        element.style.translate = from;
    }

    /// <summary>
    /// Schedules <paramref name="onComplete"/> to run after
    /// <paramref name="delayMs"/> milliseconds, using <paramref name="root"/>'s
    /// scheduler. Small helper so outro methods don't repeat the same
    /// schedule.Execute(...).StartingIn(...) boilerplate.
    /// </summary>
    public static void ScheduleAfter(this VisualElement root, int delayMs, Action onComplete)
    {
        root.schedule.Execute(() => onComplete?.Invoke()).StartingIn(delayMs);
    }
}