using UnityEngine;

public class OnOffSwitchRenderer : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _renderer;
    [SerializeField] private OnOffSpritePalette _palette;
    public void UpdateVisuals(ObjectType objectType, OnOffColor color, bool active) => OnOffRenderer.UpdateVisuals(_palette, _renderer, objectType, color, active);
}