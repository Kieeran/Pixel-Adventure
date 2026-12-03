using System;
using UnityEngine;

public class PlacedObject : MonoBehaviour
{
    public string Id { get; set; }
    public CustomData customData;

    public virtual void OnSpawn() { }
    public virtual void OnDespawn() { }
    public void EnableObject()
    {
        gameObject.SetActive(true);
        OnSpawn();
    }

    public bool IsActive() { return gameObject.activeSelf; }
    public virtual int GetRewardPoints() { return 0; }
}
