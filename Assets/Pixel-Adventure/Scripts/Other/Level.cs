using System;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    public LevelData levelData;
    public PlacedObjectsHolder placedObjectsHolder;

    List<PlacedObject> placedObjects = new();
    List<PlacedObject> requiredCollectibles = new();

    public void AddPlacedObject(PlacedObject placedObject)
    {
        if (placedObject != null)
        {
            placedObjects.Add(placedObject);
            placedObject.transform.SetParent(placedObjectsHolder.transform);

            if (placedObject is Fruit)
            {
                requiredCollectibles.Add(placedObject);
            }
        }
    }

    void OnValidate()
    {
        placedObjectsHolder = GetComponentInChildren<PlacedObjectsHolder>();
    }

    public void Load(Action onComplete)
    {
        PoolManager.Instance.Spawn(levelData.placedObjectDatas, () =>
        {
            onComplete?.Invoke();
            placedObjectsHolder.isLevelLoaded = true;
        });
    }

    public void Unload()
    {
        PoolManager.Instance.Despawn(placedObjects);
        placedObjects.Clear();
        requiredCollectibles.Clear();
    }

    void OnEnable()
    {
        placedObjectsHolder.OnHolderChanged += OnHolderChanged;
    }

    void OnDisable()
    {
        placedObjectsHolder.OnHolderChanged -= OnHolderChanged;
    }

    void OnHolderChanged()
    {
        foreach (var o in requiredCollectibles)
        {
            if (o.IsActive()) return;
        }

        Invoke(nameof(OnLevelComplete), 1f);
    }

    void OnLevelComplete()
    {
        if (!levelData.isUnlocked)
        {
            levelData.isUnlocked = true;
            InGameManager.Instance.furthestLevelId = levelData.levelID + 1;
        }
        InGameManager.Instance.eventChannel.OnLevelComplete?.Invoke();
    }
}