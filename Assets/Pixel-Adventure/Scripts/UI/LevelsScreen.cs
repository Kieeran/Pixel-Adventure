using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelsScreen : MonoBehaviour, ICustomInit
{
    readonly int levelCellPerGrid = 10;
    [SerializeField] Transform levelCellContainer;
    [SerializeField] LevelCell levelCellPrefab;
    [Space(10)]
    [SerializeField] Button pageArrowLeft;
    [SerializeField] Button pageArrowRight;
    [Space(10)]
    [SerializeField] Transform pageDotsContainer;
    [SerializeField] Transform pageDotPrefab;

    int totalLevelsAmount = 0;
    int currentPageNumber = 0;

    public void PostInit()
    {
        totalLevelsAmount = LevelManager.Instance.GetTotalLevelsAmount();
        int pageDotAmount = totalLevelsAmount / levelCellPerGrid;

        // Khởi tạo số pageDot ứng với số trang
        for (int i = 0; i <= pageDotAmount; i++)
        {
            Transform pageDot = Instantiate(pageDotPrefab, pageDotsContainer);
            pageDot.gameObject.SetActive(true);
        }

        pageArrowLeft.onClick.AddListener(() =>
        {
            currentPageNumber--;

            if (!pageArrowRight.gameObject.activeSelf)
            {
                pageArrowRight.gameObject.SetActive(true);
            }

            Render();
        });
        pageArrowRight.onClick.AddListener(() =>
        {
            currentPageNumber++;

            if (!pageArrowLeft.gameObject.activeSelf)
            {
                pageArrowLeft.gameObject.SetActive(true);
            }

            Render();
        });
    }

    void OnEnable()
    {
        currentPageNumber = InGameManager.Instance.furthestLevelId / levelCellPerGrid;
        Render();
    }

    void Render()
    {
        // Reset pageDots
        foreach (Transform tf in pageDotsContainer.transform)
        {
            if (tf.gameObject.activeSelf)
                tf.GetChild(0).gameObject.SetActive(false);
        }

        // Bật pageDot ứng với trang hiện tại
        if (currentPageNumber < 0 || currentPageNumber >= pageDotsContainer.childCount + 1) return;
        pageDotsContainer.GetChild(currentPageNumber + 1).GetChild(0).gameObject.SetActive(true);

        // Clear all level cells
        foreach (Transform tf in levelCellContainer.transform)
        {
            if (!tf.gameObject.activeSelf) continue;
            Destroy(tf.gameObject);
        }

        List<Level> levels = LevelManager.Instance.GetLevelInRange(
            currentPageNumber * levelCellPerGrid,
            (currentPageNumber + 1) * levelCellPerGrid - 1
        );

        foreach (Level level in levels)
        {
            LevelCell levelCell = Instantiate(levelCellPrefab, levelCellContainer);
            levelCell.gameObject.SetActive(true);
            levelCell.levelId = level.levelData.levelID;

            // render current level cell
            if (level.levelData.levelID == InGameManager.Instance.furthestLevelId)
            {
                levelCell.SetLevelCellCurrent();
                levelCell.SetLevelName((level.levelData.levelID + 1).ToString());
            }
            // render unlocked level cell
            else if (level.levelData.isUnlocked)
            {
                levelCell.SetLevelName((level.levelData.levelID + 1).ToString());
            }
            // render locked level cell
            else if (!level.levelData.isUnlocked)
            {
                levelCell.SetLevelCellLocked();
            }
        }

        if (currentPageNumber <= 0)
        {
            pageArrowLeft.gameObject.SetActive(false);
        }

        else if (currentPageNumber >= totalLevelsAmount / levelCellPerGrid)
        {
            pageArrowRight.gameObject.SetActive(false);
        }
    }
}
