using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/OnOff Sprite Palette")]
public class OnOffSpritePalette : ScriptableObject
{
    [SerializeField] private List<OnOffSpriteData> _spriteData = new();
    public Sprite GetSprite(ObjectType objectType, OnOffColor colorName, bool active)
    {
        foreach(var obj in _spriteData)
            if (obj.ObjectType == objectType && obj.ColorName == colorName)
                return active ? obj.SpriteOn : obj.SpriteOff;

        Debug.LogError($"[OnOffSpritePalette] No entry found for colour '{colorName}' on object type '{objectType}'.");
        return null;
    }
}

[Serializable]
public struct OnOffSpriteData
{
    public ObjectType ObjectType;
    public OnOffColor ColorName;
    public Sprite SpriteOn;
    public Sprite SpriteOff;
}