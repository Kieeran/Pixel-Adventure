using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelsScreen : MonoBehaviour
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

    void Start()
    {
        pageArrowLeft.onClick.AddListener(() =>
        {
            // int pageNumber = currentPageNumber--;
            // if (pageNumber <= 0)
            // {
            //     pageArrowLeft.gameObject.SetActive(false);
            // }

            // if (!pageArrowRight.gameObject.activeSelf)
            // {
            //     pageArrowRight.gameObject.SetActive(true);
            // }

            // // Chổ này chuyển page thì cần render lại
        });
        pageArrowRight.onClick.AddListener(() =>
        {
            // int pageNumber = currentPageNumber++;
            // if (pageNumber >= totalLevelsAmount / levelCellPerGrid)     // Race condition
            // {
            //     pageArrowRight.gameObject.SetActive(false);
            // }

            // if (!pageArrowLeft.gameObject.activeSelf)
            // {
            //     pageArrowLeft.gameObject.SetActive(true);
            // }

            // // Chổ này chuyển page thì cần render lại
        });
    }

    void OnEnable()
    {
        totalLevelsAmount = LevelManager.Instance.GetTotalLevelsAmount();
        currentPageNumber = InGameManager.Instance.furthestLevelId / levelCellPerGrid;

        int pageDotAmount = totalLevelsAmount / levelCellPerGrid;
        for (int i = 0; i <= pageDotAmount; i++)
        {
            Transform pageDot = Instantiate(pageDotPrefab, pageDotsContainer);
            pageDot.gameObject.SetActive(true);

            if (i == currentPageNumber)
            {
                pageDot.GetChild(0).gameObject.SetActive(true);
            }
        }

        Render();
    }

    void OnDisable()
    {
        foreach (Transform tf in levelCellContainer.transform)
        {
            if (!tf.gameObject.activeSelf) continue;
            Destroy(tf.gameObject);
        }

        foreach (Transform tf in pageDotsContainer.transform)
        {
            if (!tf.gameObject.activeSelf) continue;
            Destroy(tf.gameObject);
        }
    }

    void Render()
    {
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
    }
}
