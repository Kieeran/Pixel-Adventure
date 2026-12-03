using System;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    public LevelData levelData;
    public Transform placedObjectsHolder;

    List<PlacedObject> placedObjects = new();
    int collectedRewards = 0;

    void Start()
    {
        InGameManager.Instance.eventChannel.OnProgressChanged += OnProgressChanged;
    }

    void OnDestroy()
    {
        InGameManager.Instance.eventChannel.OnProgressChanged -= OnProgressChanged;
    }

    void OnProgressChanged()
    {
        collectedRewards++;
        if (collectedRewards >= levelData.totalRewards)
        {
            Invoke(nameof(LevelComplete), 1f);
        }
    }

    public void AddPlacedObject(PlacedObject placedObject)
    {
        if (placedObject != null)
        {
            placedObjects.Add(placedObject);
            placedObject.transform.SetParent(placedObjectsHolder);
        }
    }

    public void Load(Action onComplete)
    {
        PoolManager.Instance.Spawn(levelData.placedObjectDatas, () =>
        {
            onComplete?.Invoke();
        });
    }

    public void Unload()
    {
        PoolManager.Instance.Despawn(placedObjects);
        placedObjects.Clear();
    }

    void LevelComplete()
    {
        if (!levelData.isUnlocked)
        {
            levelData.isUnlocked = true;
            InGameManager.Instance.furthestLevelId = levelData.levelID + 1;
        }
        InGameManager.Instance.eventChannel.OnLevelComplete?.Invoke();
    }
}