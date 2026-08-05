using System;
using System.IO;
using UnityEditor;
using UnityEngine;
public class LevelThumbnail : MonoBehaviour
{
    [SerializeField] private LevelRuntimeBuilder _levelBuilder;

    [Header("Thumbnail")]
    [SerializeField] private Camera _thumbnailCamera;
    [SerializeField] private Sprite _emptyThumbnail;
    [SerializeField] private int _pixelPerTiles = 64;
    private RenderTexture _thumbnailTexture;

    public static LevelThumbnail Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[LevelThumbnail] Duplicate instance detected — destroying the new one.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;

        if (_thumbnailTexture != null)
        {
            _thumbnailTexture.Release();
            _thumbnailTexture = null;
        }
    }

    public Sprite GenerateThumbnail(LevelRuntimeData level)
    {
        if (level.IsNewLevel())
            return _emptyThumbnail;

        Texture2D texture = GenerateThumbnailTexture(level);
        if (texture == null)
            return null;

        return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
    }

    private Texture2D GenerateThumbnailTexture(LevelRuntimeData level)
    {
        int width = level.levelWidth * _pixelPerTiles;
        int height = level.levelHeight * _pixelPerTiles;

        EnsureRenderTexture(width, height);

        var previousLevel = _levelBuilder.CurrentLevel;

        RenderTexture previousTarget = _thumbnailCamera.targetTexture;
        float previousSize = _thumbnailCamera.orthographicSize;
        Vector3 previousPosition = _thumbnailCamera.transform.position;

        try
        {
            (float size, Vector3 position) = LevelCameraUtility.GetGameCameraSettings(level.levelWidth, level.levelHeight, _thumbnailCamera.aspect);

            _thumbnailCamera.orthographicSize = size;
            _thumbnailCamera.transform.position = position;

            _levelBuilder.LoadLevel(level);

            _thumbnailCamera.targetTexture = _thumbnailTexture;
            _thumbnailCamera.Render();

            return RenderTextureToTexture2D(_thumbnailTexture);
        }
        finally
        {
            _thumbnailCamera.targetTexture = previousTarget;
            _thumbnailCamera.orthographicSize = previousSize;
            _thumbnailCamera.transform.position = previousPosition;

            _levelBuilder.UnloadLevel();

            if (previousLevel != null)
                _levelBuilder.LoadLevel(previousLevel);
        }
    }

    private void EnsureRenderTexture(int width, int height)
    {
        if (_thumbnailTexture != null && _thumbnailTexture.width == width && _thumbnailTexture.height == height) 
            return;

        if (_thumbnailTexture != null)
        {
            _thumbnailTexture.Release();
            Destroy(_thumbnailTexture);
        }

        _thumbnailTexture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
        _thumbnailTexture.Create();
    }

    private static Texture2D RenderTextureToTexture2D(RenderTexture renderTexture)
    {
        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = renderTexture;

        Texture2D texture = new(renderTexture.width, renderTexture.height, TextureFormat.RGBA32, false);
        texture.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
        texture.Apply();

        RenderTexture.active = previous;

        return texture;
    }
}