using UnityEngine;
using UnityEngine.UI;

public class LevelCompletePopup : MonoBehaviour
{
    [SerializeField] Button retryButton;
    [SerializeField] Button homeButton;
    [SerializeField] Transform keyHint;

    void Start()
    {
        retryButton.onClick.AddListener(() =>
        {
            EventChannel.Instance.OnChangeLevel?.Invoke();
        });

        homeButton.onClick.AddListener(() =>
        {
            EventChannel.Instance.OnBackHome?.Invoke();
        });

        if (PlatformUtil.Current == PlatformType.Mobile)
        {
            keyHint.gameObject.SetActive(false);
        }
    }
}
