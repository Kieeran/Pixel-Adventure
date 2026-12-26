using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InGameManager : MonoBehaviour
{
    public static InGameManager Instance { get; private set; }
    [SerializeField] UIManager uIManager;
    [SerializeField] PoolManager poolManager;
    [SerializeField] LevelManager levelManager;
    [SerializeField] InputManager inputManager;
    [SerializeField] Camera mainCamera;

    [Space(10)]
    public EventChannel eventChannel;
    [SerializeField] FanGroupSequencer fanGroupSequencer;
    [SerializeField] CharacterSkinDatabase characterSkinDatabase;

    [Space(10)]
    public GameData gameData;

    /// <summary>
    /// Id của level xa nhất mà player có thể chơi tới (level này vẫn chưa được unlocked), bắt đầu bằng 0
    /// </summary>
    public int furthestLevelId;

    /// <summary>
    /// Id của level hiện tại mà player đang đứng (có thể có trường hợp currentLevelId = furthestLevelId), bắt đầu bằng 0
    /// </summary>
    public int currentLevelId;

    List<ICustomInit> listeners = new();

    private CharacterSkin currentCharacterSkinId;
    public AnimatorOverrideController GetCurrentCharacterSkin()
    {
        return characterSkinDatabase.AnimatorsBySkin[currentCharacterSkinId];
    }
    public void SetCurrentCharacterSkinId(CharacterSkin currentCharacterSkinId) { this.currentCharacterSkinId = currentCharacterSkinId; }
    public CharacterSkin GetCurrentCharacterSkinId() { return currentCharacterSkinId; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Work on a runtime copy: in the Editor, writing straight to the asset dirties GameData.asset
        // (git diffs, and a "fresh run" test keeps old data). The copy dies on quit, exactly like a build.
        if (gameData != null)
        {
            gameData = Instantiate(gameData);
            gameData.name = "GameData (Runtime)";
        }

        StartCoroutine(Init());
    }

    IEnumerator Init()
    {
        // Read the save before copying into the runtime fields. No save = keep the SO's defaults.
        SaveSystem.Load(gameData);

        currentLevelId = gameData.currentLevelId;
        furthestLevelId = gameData.furthestLevelId;
        currentCharacterSkinId = gameData.currentCharacterSkin;

        SetCameraProperties();
        SpawnManagers();

        listeners.Clear();
        listeners.AddRange(FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None).OfType<ICustomInit>());

        RegisterAllEvents();

        yield return RunInit();

        RunPostInit();

        eventChannel.OnInitCompleted?.Invoke();
        yield break;
    }

    void SetCameraProperties()
    {
        switch (PlatformUtil.Current)
        {
            case PlatformType.Web:     /* WebGL trên máy tính */
            case PlatformType.Desktop: /* app Windows */
                break;
            case PlatformType.Mobile:  /* Android */
                mainCamera.orthographicSize = 11.5f;
                mainCamera.transform.eulerAngles = new Vector3(11.75f, 0, 0);

                Application.targetFrameRate = 60;
                Screen.sleepTimeout = SleepTimeout.NeverSleep;
                break;
        }
    }

    void SpawnManagers()
    {
        Instantiate(poolManager);
        Instantiate(levelManager);
        Instantiate(uIManager);
        Instantiate(inputManager);
    }

    void RegisterAllEvents()
    {
        foreach (ICustomInit listener in listeners)
            listener.RegisterEvents();
    }

    IEnumerator RunInit()
    {
        int remaining = listeners.Count;
        foreach (ICustomInit task in listeners)
            StartCoroutine(RunOne(task, () => remaining--));

        yield return new WaitUntil(() => remaining == 0);
    }

    IEnumerator RunOne(ICustomInit task, System.Action onDone)
    {
        yield return task.Prepare();
        onDone?.Invoke();
    }

    void RunPostInit()
    {
        foreach (ICustomInit listener in listeners)
            listener.PostInit();
    }

    void OnApplicationQuit()
    {
        if (Instance != this) return;
        SaveProgress();
    }

    /// <summary>Copies the runtime state back into GameData, then writes it to PlayerPrefs.</summary>
    public void SaveProgress()
    {
        if (gameData == null) return;

        gameData.currentLevelId = currentLevelId;
        gameData.furthestLevelId = furthestLevelId;
        gameData.currentCharacterSkin = currentCharacterSkinId;

        SaveSystem.Save(gameData);
    }

#if UNITY_EDITOR
    [ContextMenu("Clear Save")]
    void ClearSave()
    {
        SaveSystem.Clear();
        Debug.Log("[SaveSystem] Save cleared");
    }
#endif
}
