using UnityEngine;
using UnityEngine.UI;

public class LevelCompletePopup : MonoBehaviour
{
    [SerializeField] Button retryLevelButton;
    [SerializeField] Button homeButton;
    [SerializeField] Button nextLevelButton;
    [SerializeField] Transform keyHint;

    void Start()
    {
        switch (PlatformUtil.Current)
        {
            case PlatformType.Web:
            case PlatformType.Desktop:
                InGameManager.Instance.eventChannel.OnContinue += () =>
                {
                    LevelManager.Instance.GoToNextLevel();
                };
                break;
            case PlatformType.Mobile:
                keyHint.gameObject.SetActive(false);
                break;
        }

        retryLevelButton.onClick.AddListener(() =>
        {
            LevelManager.Instance.RestartLevel();
        });

        nextLevelButton.onClick.AddListener(() =>
        {
            LevelManager.Instance.GoToNextLevel();
        });

        homeButton.onClick.AddListener(() =>
        {
            InGameManager.Instance.eventChannel.OnBackHome?.Invoke();
        });

        if (PlatformUtil.Current == PlatformType.Mobile)
        {
            keyHint.gameObject.SetActive(false);
        }
    }
}
