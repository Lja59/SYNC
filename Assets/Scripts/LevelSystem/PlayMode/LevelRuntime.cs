using UnityEngine;
public class LevelRuntime : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] private LevelRuntimeBuilder _builder;

    private float _startTime;

    private void Awake()
    {
        GameEventBus.Subscribe<OnLevelCompleted>(OnLevelCompleted);
    }
    private void OnDestroy()
    {
        GameEventBus.Unsubscribe<OnLevelCompleted>(OnLevelCompleted);
    }
    public void SetupGame(LevelRuntimeData levelData)
    {
        _builder.LoadLevel(levelData);
        _builder.EnabledPlayer();
        _startTime = Time.time;

        (float size, Vector3 pos) = LevelCameraUtility.GetGameCameraSettings(levelData.levelWidth, levelData.levelHeight, _camera.aspect);
        _camera.orthographicSize = size;
        _camera.transform.position = pos;
    }
    public void ResetGame() { }
    private void OnLevelCompleted(OnLevelCompleted e)
    {
        float elapsedTime = Time.time - _startTime;
        Debug.Log($"Level completed in {elapsedTime:F2} seconds.");
    }
}
