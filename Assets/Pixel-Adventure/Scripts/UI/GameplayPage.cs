using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameplayPage : MonoBehaviour
{
    [SerializeField] Transition transition;
    [Space(10)]
    [SerializeField] MobileHoldButton moveLeftButton;
    [SerializeField] MobileHoldButton moveRightButton;
    [SerializeField] Button jumpButton;
    [SerializeField] Button settingsButton;
    [Space(10)]
    [SerializeField] Transform gameOverPopup;
    [SerializeField] Transform levelCompletePopup;
    [SerializeField] Transform settingsPopup;

    public event Action OnJumpButtonPressed;

    void Start()
    {
        gameOverPopup.gameObject.SetActive(false);
        levelCompletePopup.gameObject.SetActive(false);
        levelCompletePopup.gameObject.SetActive(settingsPopup);
    }

    public IEnumerator Init()
    {
        switch (PlatformUtil.Current)
        {
            case PlatformType.Web:     /* WebGL trên máy tính */
            case PlatformType.Desktop: /* app Windows */
                moveLeftButton.gameObject.SetActive(false);
                moveRightButton.gameObject.SetActive(false);
                jumpButton.gameObject.SetActive(false);
                break;
            case PlatformType.Mobile:  /* Android */
                moveLeftButton.gameObject.SetActive(true);
                moveRightButton.gameObject.SetActive(true);
                jumpButton.gameObject.SetActive(true);
                break;
        }

        jumpButton.onClick.AddListener(() =>
        {
            OnJumpButtonPressed?.Invoke();
        });

        settingsButton.onClick.AddListener(() =>
        {
            settingsPopup.gameObject.SetActive(true);
        });

        transition.Init();

        EventChannel.Instance.OnPlayerDisabled += () =>
        {
            gameOverPopup.gameObject.SetActive(true);
        };
        EventChannel.Instance.OnLevelComplete += () =>
        {
            levelCompletePopup.gameObject.SetActive(true);
        };

        EventChannel.Instance.OnChangeLevel += () =>
        {
            gameOverPopup.gameObject.SetActive(false);
            levelCompletePopup.gameObject.SetActive(false);
            settingsPopup.gameObject.SetActive(false);
        };
        EventChannel.Instance.OnBackHome += () =>
        {
            gameOverPopup.gameObject.SetActive(false);
            levelCompletePopup.gameObject.SetActive(false);
            settingsPopup.gameObject.SetActive(false);
        };

        gameOverPopup.gameObject.SetActive(false);
        levelCompletePopup.gameObject.SetActive(false);
        settingsPopup.gameObject.SetActive(false);

        yield break;
    }

    public Vector2 GetMoveButtonSignal()
    {
        float moveX = 0;
        if (moveLeftButton.IsHeld == true && moveRightButton.IsHeld == false) moveX = -1;
        else if (moveLeftButton.IsHeld == false && moveRightButton.IsHeld == true) moveX = 1;

        return new Vector2(moveX, 0);
    }
}
