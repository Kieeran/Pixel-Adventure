using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour, ICustomInit
{
    public int currentLevelID;
    public Level currentLevel;
    public List<Level> preFabLevels = new();
    public Dictionary<int, Level> levels = new();

    public Level GetCurrentLevel() { return currentLevel; }

    public PlayerController _prefabCharacter;
    private PlayerController player;

    public event Action CurrentLevelLoaded;

    public string levelAddressableLabel = "Level";

    public void SetIsReadyToLoad()
    {
        LoadLevel();
    }

    public int GetTotalLevelsAmount() { return levels.Values.Count; }

    public static LevelManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        Init();
    }

    public IEnumerator Prepare()
    {
        bool done = false;

        LoadPrefabsByLabel(levelAddressableLabel, () =>
        {
            preFabLevels.Sort((a, b) => a.levelData.levelID.CompareTo(b.levelData.levelID));
            done = true;
        });

        yield return new WaitUntil(() => done == true);
    }

    public void PostInit()
    {
        // An old save may point at a level that no longer exists -> clamp to be safe.
        int lastLevelId = levels.Count > 0 ? levels.Count - 1 : 0;
        InGameManager.Instance.furthestLevelId = Mathf.Clamp(InGameManager.Instance.furthestLevelId, 0, lastLevelId);
        InGameManager.Instance.currentLevelId = Mathf.Clamp(InGameManager.Instance.currentLevelId, 0, lastLevelId);

        // furthestLevelId is the single source of truth; isUnlocked is just recomputed at startup.
        foreach (Level level in levels.Values)
        {
            if (level.levelData == null) continue;
            level.levelData.isUnlocked = level.levelData.levelID < InGameManager.Instance.furthestLevelId;
        }
    }

    void LoadPrefabsByLabel(string label, Action onComplete)
    {
        Debug.Log("Start to LoadPrefabsByLabel Level");
        AddressableHandler.Instance.GetKeysByLabel(label, keys =>
        {
            if (keys == null || keys.Count == 0)
            {
                Debug.Log("Can't get keys with label " + label);
                onComplete?.Invoke();
                return;
            }

            int remaining = keys.Count;
            foreach (var key in keys)
            {
                AddressableHandler.Instance.LoadPrefab(key, prefab =>
                {
                    if (prefab != null)
                    {
                        if (prefab.TryGetComponent<Level>(out var level))
                        {
                            preFabLevels.Add(level);
                            levels[level.levelData.levelID] = level;
                        }
                        else
                        {
                            Debug.Log("Unvalid prefab");
                        }
                    }

                    remaining--;
                    if (remaining <= 0)
                    {
                        Debug.Log($"Load complete prefabs with label {label}");
                        onComplete?.Invoke();
                    }
                });
            }
        });
    }

    void Init()
    {
        InGameManager.Instance.eventChannel.OnStartGameplay += StartGameplay;
        InGameManager.Instance.eventChannel.OnBackHome += ExitGameplay;
    }

    void StartGameplay()
    {
        Debug.Log("Start to load level");
        player = Instantiate(_prefabCharacter);

        LoadLevel();
    }

    void ExitGameplay()
    {
        Destroy(player.gameObject);
        currentLevel.Unload();
        Destroy(currentLevel.gameObject);
    }

    void LoadLevel()
    {
        if (currentLevel != null)
        {
            currentLevel.Unload();
            Destroy(currentLevel.gameObject);
        }

        currentLevelID = InGameManager.Instance.currentLevelId;
        currentLevel = Instantiate(levels[currentLevelID]);

        player.Reset();
        player.transform.SetPositionAndRotation(currentLevel.levelData.playerStartPosition, Quaternion.identity);

        currentLevel.Load(() =>
        {
            CurrentLevelLoaded?.Invoke();
        });
    }

    public void GoToNextLevel()
    {
        int currentLevelId = InGameManager.Instance.currentLevelId + 1;
        if (currentLevelId >= preFabLevels.Count) return;

        InGameManager.Instance.currentLevelId = currentLevelId;
        InGameManager.Instance.eventChannel.OnChangeLevel?.Invoke();
    }

    public void GoToPreviousLevel()
    {
        int currentLevelId = InGameManager.Instance.currentLevelId - 1;
        if (currentLevelId < 0) return;

        InGameManager.Instance.currentLevelId = currentLevelId;
        InGameManager.Instance.eventChannel.OnChangeLevel?.Invoke();
    }

    public void RestartLevel()
    {
        InGameManager.Instance.eventChannel.OnChangeLevel?.Invoke();
    }

    public List<Level> GetLevelInRange(int from, int to)
    {
        List<Level> result = new();

        for (int i = from; i <= to; i++)
        {
            if (!levels.ContainsKey(i)) break;
            result.Add(levels[i]);
        }

        return result;
    }
}