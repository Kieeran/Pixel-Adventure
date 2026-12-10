using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelCell : MonoBehaviour
{
    public int levelId;
    [SerializeField] Button levelCellButton;
    [SerializeField] Image levelCellImage;
    [SerializeField] Image levelCellCurrentImage;
    [SerializeField] Transform levelCellLocked;
    [SerializeField] TMP_Text levelNameText;

    void Start()
    {
        levelCellButton.onClick.AddListener(() =>
        {
            InGameManager.Instance.currentLevelId = levelId;
            InGameManager.Instance.eventChannel.OnStartGameplay?.Invoke();
        });
    }

    public void SetLevelCellCurrent()
    {
        levelCellCurrentImage.gameObject.SetActive(true);
        levelCellLocked.gameObject.SetActive(false);

        levelCellButton.targetGraphic = levelCellCurrentImage;
    }

    public void SetLevelCellLocked()
    {
        levelCellCurrentImage.gameObject.SetActive(false);
        levelCellLocked.gameObject.SetActive(true);
        levelNameText.gameObject.SetActive(false);
        levelCellButton.enabled = false;
    }

    public void SetLevelName(string name)
    {
        levelNameText.text = name;
    }
}
