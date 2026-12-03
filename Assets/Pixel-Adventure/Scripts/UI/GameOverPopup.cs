using UnityEngine;
using UnityEngine.UI;

public class GameOverPopup : MonoBehaviour
{
    [SerializeField] Button retryButton;
    [SerializeField] Button homeButton;
    [SerializeField] Transform keyHint;

    void Start()
    {
        retryButton.onClick.AddListener(() =>
        {
            InGameManager.Instance.eventChannel.OnChangeLevel?.Invoke();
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
