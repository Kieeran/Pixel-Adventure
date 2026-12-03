using UnityEngine;
using UnityEngine.UI;

public class SettingsPopup : MonoBehaviour
{
    [SerializeField] Button resumeButton;
    [SerializeField] Button retryLevelButton;
    [SerializeField] Button homeButton;
    [SerializeField] Button exitPopupButton;
    [Space(10)]
    [SerializeField] Button musicToggleButton;
    [SerializeField] Button soundToggleButton;
    [SerializeField] Transform musicOff;
    [SerializeField] Transform soundOff;
    [Space(10)]
    [SerializeField] Transform keyHint;

    void Start()
    {
        switch (PlatformUtil.Current)
        {
            case PlatformType.Web:
            case PlatformType.Desktop:
                InGameManager.Instance.eventChannel.OnExitPopup += () =>
                {
                    gameObject.SetActive(false);
                };
                break;
            case PlatformType.Mobile:
                keyHint.gameObject.SetActive(false);
                break;
        }

        resumeButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });

        retryLevelButton.onClick.AddListener(() =>
        {
            LevelManager.Instance.RestartLevel();
        });

        homeButton.onClick.AddListener(() =>
        {
            InGameManager.Instance.eventChannel.OnBackHome?.Invoke();
        });

        exitPopupButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });

        musicToggleButton.onClick.AddListener(() =>
        {
            musicOff.gameObject.SetActive(!musicOff.gameObject.activeSelf);
        });

        soundToggleButton.onClick.AddListener(() =>
        {
            soundOff.gameObject.SetActive(!soundOff.gameObject.activeSelf);
        });
    }
}
