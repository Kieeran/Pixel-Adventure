using System.Collections;
using UnityEngine;

public enum PageScreen { Loading, Home, Gameplay }

public class MainCanvas : MonoBehaviour
{
    public HomePage homePage;
    public GameplayPage gameplayPage;
    public Transform loadingPage;

    [SerializeField] BackgroundScroll backgroundScroll;

    void Start()
    {
        InGameManager.Instance.eventChannel.OnStartGameplay += () =>
        {
            NavigatetoScreen(PageScreen.Gameplay);
        };

        InGameManager.Instance.eventChannel.OnBackHome += () =>
        {
            NavigatetoScreen(PageScreen.Home);
        };

        InGameManager.Instance.eventChannel.OnInitCompleted += () =>
        {
            StartCoroutine(WaitOneSec());
        };

        NavigatetoScreen(PageScreen.Loading);
    }

    void NavigatetoScreen(PageScreen s)
    {
        homePage.gameObject.SetActive(s == PageScreen.Home);
        gameplayPage.gameObject.SetActive(s == PageScreen.Gameplay);
        loadingPage.gameObject.SetActive(s == PageScreen.Loading);
    }

    // Chổ này làm tạm cái hiệu ứng loading page, về sau thêm UI và hiệu ứng loading
    private static readonly WaitForSeconds _waitForSeconds1 = new(1);
    IEnumerator WaitOneSec()
    {
        yield return _waitForSeconds1;

        NavigatetoScreen(PageScreen.Home);
    }
}
