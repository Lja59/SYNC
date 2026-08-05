using System.Collections.Generic;
using UnityEngine;

public class ObjectsPool : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject _blockPrefab;
    [SerializeField] private GameObject _switchPrefab;
    [SerializeField] private GameObject _portalPrefab;
    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private GameObject _goalPrefab;

    [Header("LevelContainer")]
    [SerializeField] private Transform _gameContainer;
    [SerializeField] private Transform _blocksContainer;
    [SerializeField] private Transform _switchesContainer;
    [SerializeField] private Transform _portalsContainer;

    [Header("Pool")]
    private readonly Stack<OnOffBlock> _blocksPool = new();
    private readonly Stack<OnOffSwitch> _switchesPool = new();
    private readonly Stack<OnOffPortal> _portalsPool = new();
    private PlayerMovement _player = null;
    private LevelGoal _goal = null;
    [SerializeField] private Transform _poolContainer;
    [SerializeField] private int _numberBlocks, _numberSwitches, _numberPortals;

    private void Awake()
    {
        InitializeObjects(_blockPrefab, _blocksPool, _numberBlocks);
        InitializeObjects(_switchPrefab, _switchesPool, _numberSwitches);
        InitializeObjects(_portalPrefab, _portalsPool, _numberPortals);

        _player = InitializeObject<PlayerMovement>(_playerPrefab);
        _goal = InitializeObject<LevelGoal>(_goalPrefab);
    }
    #region Initialize
    private void InitializeObjects<T>(GameObject prefab, Stack<T> pool, int count) where T : Component
    {
        for (int i = 0; i < count; i++)
            InitializeObject(prefab, pool);
    }
    private void InitializeObject<T>(GameObject prefab, Stack<T> pool) where T : Component
    {
        var obj = Instantiate(prefab, _poolContainer);
        if (obj.TryGetComponent(out T component))
        {
            obj.SetActive(false);
            pool.Push(component);
        }
        else
            Destroy(obj);
    }
    private T InitializeObject<T>(GameObject prefab) where T : Component
    {
        var obj = Instantiate(prefab, _poolContainer);

        if (obj.TryGetComponent(out T component))
        {
            obj.SetActive(false);
            return component;
        }

        Destroy(obj);
        return null;
    }
    #endregion
    #region GetObject
    private T GetObject<T>(Stack<T> pool, Transform parent) where T : Component
    {
        if (pool.Count == 0)
            return null;

        T obj = pool.Pop();

        obj.transform.SetParent(parent);
        obj.gameObject.SetActive(true);

        return obj;
    }
    private T GetObject<T>(T content, Transform parent) where T : Component
    {
        if (content == null)
            return null;

        content.transform.SetParent(parent);
        content.gameObject.SetActive(true);

        return content;
    }
    public OnOffBlock GetBlock() => GetObject(_blocksPool, _blocksContainer);
    public OnOffSwitch GetSwitch() => GetObject(_switchesPool, _switchesContainer);
    public OnOffPortal GetPortal() => GetObject(_portalsPool, _portalsContainer);
    public PlayerMovement GetPlayer() => GetObject(_player, _gameContainer);
    public LevelGoal GetGoal() => GetObject(_goal, _gameContainer);
    #endregion
    #region ReleaseObject
    private void ReleaseObject<T>(Stack<T> pool, T obj) where T : Component
    {
        obj.gameObject.SetActive(false);

        obj.transform.SetParent(_poolContainer, false);
        obj.transform.position = Vector3.zero;

        pool.Push(obj);
    }
    private void ReleaseObject<T>(T obj) where T : Component
    {
        obj.gameObject.SetActive(false);

        obj.transform.SetParent(_poolContainer, false);
        obj.transform.position = Vector3.zero;
    }
    public void ReleaseBlock(OnOffBlock block) => ReleaseObject(_blocksPool, block); 
    public void ReleaseSwitch(OnOffSwitch sw) => ReleaseObject(_switchesPool, sw); 
    public void ReleasePortal(OnOffPortal portal) => ReleaseObject(_portalsPool, portal);
    public void ReleasePlayer(PlayerMovement player) => ReleaseObject(player);
    public void ReleaseGoal(LevelGoal goal) => ReleaseObject(goal);
    #endregion
}