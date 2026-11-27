using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum HomePageScreen { Main, Skins, Levels, Settings }

public class HomePage : MonoBehaviour
{
    [SerializeField] Transform mainScreen;
    [SerializeField] SkinsScreen skinsScreen;
    [SerializeField] LevelsScreen levelsScreen;
    [SerializeField] Transform settingsScreen;
    [Space(10)]
    [SerializeField] Button levelsButton;
    [SerializeField] Button skinsButton;
    [SerializeField] Button settingsButton;
    [Space(10)]
    [SerializeField] Button levelsBackButton;
    [SerializeField] Button skinsBackButton;
    [SerializeField] Button settingsBackButton;
    [Space(10)]
    [SerializeField] Transform homePlayer;
    [Space(10)]
    [SerializeField] Button playButton;
    [Space(10)]
    [SerializeField] Transform pinkManHomePlayer;
    [SerializeField] Transform ninjaFrogHomePlayer;
    [SerializeField] Transform maskDudeHomePlayer;
    [SerializeField] Transform virtualGuyHomePlayer;
    Dictionary<CharacterSkin, Transform> TransformBySkin;

    void Awake()
    {
        levelsButton.onClick.AddListener(() => NavigatetoScreen(HomePageScreen.Levels));
        skinsButton.onClick.AddListener(() => NavigatetoScreen(HomePageScreen.Skins));
        settingsButton.onClick.AddListener(() => NavigatetoScreen(HomePageScreen.Settings));

        levelsBackButton.onClick.AddListener(() => NavigatetoScreen(HomePageScreen.Main));
        skinsBackButton.onClick.AddListener(() => NavigatetoScreen(HomePageScreen.Main));
        settingsBackButton.onClick.AddListener(() => NavigatetoScreen(HomePageScreen.Main));

        playButton.onClick.AddListener(() =>
        {
            InGameManager.Instance.currentLevelId = InGameManager.Instance.furthestLevelId;
            EventChannel.Instance.OnStartGameplay?.Invoke();
        });

        TransformBySkin = new()
        {
            [CharacterSkin.PinkMan] = pinkManHomePlayer,
            [CharacterSkin.NinjaFrog] = ninjaFrogHomePlayer,
            [CharacterSkin.MaskDude] = maskDudeHomePlayer,
            [CharacterSkin.VirtualGuy] = virtualGuyHomePlayer
        };

        NavigatetoScreen(HomePageScreen.Main);
    }

    void OnEnable()
    {
        NavigatetoScreen(HomePageScreen.Main);
    }

    public IEnumerator Init()
    {
        yield break;
    }

    void NavigatetoScreen(HomePageScreen s)
    {
        mainScreen.gameObject.SetActive(s == HomePageScreen.Main);
        skinsScreen.gameObject.SetActive(s == HomePageScreen.Skins);
        levelsScreen.gameObject.SetActive(s == HomePageScreen.Levels);
        settingsScreen.gameObject.SetActive(s == HomePageScreen.Settings);

        homePlayer.gameObject.SetActive(s == HomePageScreen.Main);

        if (s == HomePageScreen.Main)
        {
            foreach (var pair in TransformBySkin)
            {
                pair.Value.gameObject.SetActive(skinsScreen.currentSkinId == pair.Key);
            }
        }
    }
}
