using UnityEngine;

public static class LevelCameraUtility
{
    public static (float Size, Vector3 Position) GetGameCameraSettings(int width, int height, float aspect)
    {
        float size = Mathf.Max(height * 0.5f, width / (2f * aspect));
        Vector3 position = new((width - 1) * 0.5f, (height - 1) * 0.5f, -10f);
        return (size, position);
    }

    public static (float Size, Vector3 Position) GetEditorCameraSettings(int width, int height, float aspect)
    {
        float size = Mathf.Max(height * 0.5f, width / (2f * aspect));
        size += 1f;

        const float leftOffset = 2f;
        Vector3 position = new((width - 1) * 0.5f + leftOffset, (height - 1) * 0.5f,-10f);
        return (size, position);
    }
}