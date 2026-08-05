using System;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(OnOffSpritePalette))]
public class OnOffSpritePaletteEditor : Editor
{
    private SerializedProperty spriteData;

    private void OnEnable()
    {
        spriteData = serializedObject.FindProperty("_spriteData");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        DrawToolbar();

        EditorGUILayout.Space();

        DrawHeader();

        for (int i = 0; i < spriteData.arraySize; i++)
        {
            DrawRow(i);
        }

        serializedObject.ApplyModifiedProperties();
    }

    private void DrawToolbar()
    {
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("+ Ajouter"))
        {
            spriteData.InsertArrayElementAtIndex(spriteData.arraySize);
        }

        if (GUILayout.Button("Générer toutes les combinaisons"))
        {
            GenerateAllCombinations();
        }

        EditorGUILayout.EndHorizontal();
    }

    private void DrawHeader()
    {
        EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);

        GUILayout.Label("Object", GUILayout.Width(100));

        GUILayout.Label("Color", GUILayout.Width(100));

        GUILayout.Label("On");

        GUILayout.Label("Off");

        GUILayout.Label("", GUILayout.Width(30));

        EditorGUILayout.EndHorizontal();
    }

    private void DrawRow(int index)
    {
        SerializedProperty element =
            spriteData.GetArrayElementAtIndex(index);

        SerializedProperty objectType =
            element.FindPropertyRelative("ObjectType");

        SerializedProperty color =
            element.FindPropertyRelative("ColorName");

        SerializedProperty spriteOn =
            element.FindPropertyRelative("SpriteOn");

        SerializedProperty spriteOff =
            element.FindPropertyRelative("SpriteOff");

        EditorGUILayout.BeginHorizontal();

        EditorGUILayout.PropertyField(
            objectType,
            GUIContent.none,
            GUILayout.Width(100));

        EditorGUILayout.PropertyField(
            color,
            GUIContent.none,
            GUILayout.Width(100));

        EditorGUILayout.PropertyField(
            spriteOn,
            GUIContent.none);

        EditorGUILayout.PropertyField(
            spriteOff,
            GUIContent.none);

        if (GUILayout.Button("-", GUILayout.Width(25)))
        {
            spriteData.DeleteArrayElementAtIndex(index);
        }

        EditorGUILayout.EndHorizontal();
    }

    private void GenerateAllCombinations()
    {
        spriteData.ClearArray();

        int index = 0;

        foreach (ObjectType objectType in Enum.GetValues(typeof(ObjectType)))
        {
            if (objectType == ObjectType.None)
                continue;

            foreach (OnOffColor color in Enum.GetValues(typeof(OnOffColor)))
            {
                spriteData.InsertArrayElementAtIndex(index);

                SerializedProperty element = spriteData.GetArrayElementAtIndex(index);

                element.FindPropertyRelative("ObjectType").enumValueIndex = (int)objectType;
                element.FindPropertyRelative("ColorName").enumValueIndex = (int)color;

                index++;
            }
        }
    }
}