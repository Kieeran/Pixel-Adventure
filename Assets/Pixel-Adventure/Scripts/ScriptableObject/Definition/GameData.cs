using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "GameData", menuName = "Scriptable Objects/GameData")]
public class GameData : ScriptableObject
{
    public int currentLevelId;
    public int furthestLevelId;
    public CharacterSkin currentCharacterSkin;
}