using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    public InputAction resetLevelAction;
    public InputAction continueAction;
    public InputAction exitPopupAction;
    public InputAction moveAction;
    public InputAction jumpAction;
    public event Action OnJump;

    Vector2 move = Vector2.zero;

    public Vector2 GetMoveValue() { return move; }

    bool isEnable = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        Init();

        InGameManager.Instance.eventChannel.OnStartGameplay += () =>
        {
            gameObject.SetActive(true);
        };
        InGameManager.Instance.eventChannel.OnBackHome += () =>
        {
            gameObject.SetActive(false);
        };

        gameObject.SetActive(false);
    }

    public void OnEnable()
    {
        isEnable = true;

        moveAction.Enable();
        jumpAction.Enable();

        resetLevelAction.Enable();
        continueAction.Enable();
        exitPopupAction.Enable();
    }

    public void OnDisable()
    {
        isEnable = false;

        moveAction.Disable();
        jumpAction.Disable();

        resetLevelAction.Disable();
        continueAction.Disable();
        exitPopupAction.Disable();
    }

    void Init()
    {
        if (PlatformUtil.Current == PlatformType.Mobile)
        {
            UIManager.Instance.mainCanvas.gameplayPage.OnJumpButtonPressed += () =>
            {
                if (isEnable) OnJump?.Invoke();
            };
        }
        else
        {
            jumpAction.started += ctx =>
            {
                OnJump?.Invoke();
            };

            resetLevelAction.started += ctx =>
            {
                InGameManager.Instance.eventChannel.OnChangeLevel?.Invoke();
            };
            continueAction.started += ctx =>
            {
                InGameManager.Instance.eventChannel.OnContinue?.Invoke();
            };
            exitPopupAction.started += ctx =>
            {
                InGameManager.Instance.eventChannel.OnExitPopup?.Invoke();
            };
        }

        isEnable = true;
    }

    void Update()
    {
        if (!isEnable) return;

        if (PlatformUtil.Current == PlatformType.Mobile)
        {
            move = UIManager.Instance.mainCanvas.gameplayPage.GetMoveButtonSignal();
        }
        else
        {
            move = moveAction.ReadValue<Vector2>();
        }
    }
}
