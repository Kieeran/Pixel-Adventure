using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum PlatformType { Web, Desktop, Mobile }

public static class PlatformUtil
{
    public static PlatformType Current
    {
        get
        {
#if UNITY_WEBGL
            return PlatformType.Web;
#elif UNITY_ANDROID
            return PlatformType.Mobile;
#else
            return PlatformType.Desktop;   // Windows (và Editor)
#endif
        }
    }
}

public interface IEventRegistrable
{
    void RegisterEvents();
}

public interface IInit
{
    // Prepare chỉ chuẩn bị trạng thái của chính mình.
    // Không phát event, không gọi manager khác.
    IEnumerator Prepare();
}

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

    public int furthestLevelId;
    public int currentLevelId;

    private CharacterSkin currentCharacterSkinId;
    public AnimatorOverrideController GetCurrentCharacterSkin()
    {
        return characterSkinDatabase.AnimatorsBySkin[currentCharacterSkinId];
    }
    public void SetCurrentCharacterSkinId(CharacterSkin currentCharacterSkinId) { this.currentCharacterSkinId = currentCharacterSkinId; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        StartCoroutine(Init());
    }

    IEnumerator Init()
    {
        currentLevelId = gameData.currentLevelId;
        furthestLevelId = gameData.furthestLevelId;

        SetCameraProperties();
        SpawnManagers();
        RegisterAllEvents();

        yield return RunInit();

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
        List<IEventRegistrable> listeners = new();
        listeners.AddRange(FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).OfType<IEventRegistrable>());

        foreach (IEventRegistrable listener in listeners)
            listener.RegisterEvents();
    }

    IEnumerator RunInit()
    {
        List<IInit> tasks = new();
        tasks.AddRange(FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).OfType<IInit>());
        int remaining = tasks.Count;

        foreach (IInit task in tasks)
            StartCoroutine(RunOne(task, () => remaining--));

        yield return new WaitUntil(() => remaining == 0);
    }

    IEnumerator RunOne(IInit task, System.Action onDone)
    {
        yield return task.Prepare();
        onDone?.Invoke();
    }
}
