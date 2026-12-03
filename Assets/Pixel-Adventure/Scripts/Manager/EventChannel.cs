using System;
using UnityEngine;

public class EventChannel : MonoBehaviour
{
    public Action OnInitCompleted;
    public Action<Box> OnBoxBroken;
    public Action<Box> OnBoxHit;
    public Action OnPlayerDisabled;
    public Action OnChangeLevel;
    public Action OnStartGameplay;
    public Action OnBackHome;
    public Action OnLevelComplete;
    public Action OnContinue;
    public Action OnExitPopup;
    public Action OnProgressChanged;
}
