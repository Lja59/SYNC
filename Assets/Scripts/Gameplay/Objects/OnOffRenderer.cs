using UnityEngine;

public static class OnOffRenderer
{
    public static void UpdateVisuals(OnOffSpritePalette palette, SpriteRenderer renderer, ObjectType objectType, OnOffColor color, bool active)
    {
        if (palette == null || renderer == null)
            return;

        Sprite sprite = palette.GetSprite(objectType, color, active);
        if (sprite == null)
            return;

        renderer.sprite = sprite;
    }
}