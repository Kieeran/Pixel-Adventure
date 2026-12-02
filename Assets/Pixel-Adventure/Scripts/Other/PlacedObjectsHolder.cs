using System;
using UnityEngine;

public class PlacedObjectsHolder : MonoBehaviour
{
    public event Action OnHolderChanged;
    public bool isLevelLoaded = false;

    void OnTransformChildrenChanged()
    {
        if (!isLevelLoaded) return;

        OnHolderChanged?.Invoke();
    }
}
