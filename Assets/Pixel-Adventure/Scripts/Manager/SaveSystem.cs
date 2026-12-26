using System;
using UnityEngine;

/// <summary>
/// The data written to PlayerPrefs.
/// JsonUtility only serializes fields (not properties), so this class holds public fields only.
/// </summary>
[Serializable]
public class SaveData
{
    public int version;
    public int currentLevelId;
    public int furthestLevelId;
    public CharacterSkin currentCharacterSkin;
}

/// <summary>
/// Saves/loads game progress through PlayerPrefs: a single key whose value is a JSON string.
/// One write, so a save is all-or-nothing, and adding a new field keeps old saves loadable.
/// </summary>
public static class SaveSystem
{
    public const string SaveKey = "PA_SAVE_V1";
    public const int CurrentVersion = 1;

    public static bool HasSave() => PlayerPrefs.HasKey(SaveKey);

    /// <summary>
    /// Reads the save file and writes it into GameData.
    /// No save = first run -> keep the SO's authored defaults.
    /// </summary>
    public static void Load(GameData gameData)
    {
        if (gameData == null)
        {
            Debug.LogWarning("[SaveSystem] Load: gameData null");
            return;
        }

        if (!PlayerPrefs.HasKey(SaveKey)) return;

        string json = PlayerPrefs.GetString(SaveKey);
        if (string.IsNullOrEmpty(json)) return;

        SaveData data = null;
        try
        {
            data = JsonUtility.FromJson<SaveData>(json);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[SaveSystem] Corrupted save, ignoring it: {e.Message}");
            return;
        }

        if (data == null) return;

        // A different version means the format changed -> ignore the old save and start from defaults.
        if (data.version != CurrentVersion)
        {
            Debug.LogWarning($"[SaveSystem] Save version {data.version} != {CurrentVersion}, ignoring the old save");
            return;
        }

        gameData.currentLevelId = data.currentLevelId;
        gameData.furthestLevelId = data.furthestLevelId;
        gameData.currentCharacterSkin = data.currentCharacterSkin;
    }

    /// <summary>Serializes GameData to PlayerPrefs. Always calls PlayerPrefs.Save() to flush.</summary>
    public static void Save(GameData gameData)
    {
        if (gameData == null)
        {
            Debug.LogWarning("[SaveSystem] Save: gameData null");
            return;
        }

        SaveData data = new()
        {
            version = CurrentVersion,
            currentLevelId = gameData.currentLevelId,
            furthestLevelId = gameData.furthestLevelId,
            currentCharacterSkin = gameData.currentCharacterSkin
        };

        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    /// <summary>Deletes the save, so the next run behaves like a fresh install.</summary>
    public static void Clear()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();
    }
}
