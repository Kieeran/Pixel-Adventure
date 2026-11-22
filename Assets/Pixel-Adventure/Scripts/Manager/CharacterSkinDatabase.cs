using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public enum CharacterSkin { PinkMan, NinjaFrog, MaskDude, VirtualGuy };
[Serializable]
public struct CharacterSkinEntry
{
    public CharacterSkin characterSkinId;
    public AnimatorOverrideController animator;
}

public class CharacterSkinDatabase : MonoBehaviour
{
    [SerializeField] List<CharacterSkinEntry> skinEntries;
    public Dictionary<CharacterSkin, AnimatorOverrideController> AnimatorsBySkin;

    void Awake()
    {
        AnimatorsBySkin = new();
        foreach (var v in skinEntries)
        {
            AnimatorsBySkin[v.characterSkinId] = v.animator;
        }
    }
}
