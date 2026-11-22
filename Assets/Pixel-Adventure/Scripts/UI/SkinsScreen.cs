using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SkinsScreen : MonoBehaviour
{
    public SkinSlot[] skinSlots;
    public CharacterSkin currentSkinId;
    [SerializeReference] TMP_Text skinNameLabel;

    void Awake()
    {
        foreach (var slot in skinSlots)
        {
            var captured = slot;
            slot.skinSlotButton.onClick.AddListener(() => SelectSkin(captured));
        }
    }

    void SelectSkin(SkinSlot selected)
    {
        currentSkinId = selected.skinId;
        skinNameLabel.text = selected.skinName.ToUpper();

        foreach (var slot in skinSlots)
        {
            slot.ToggleSkin(slot == selected);
            slot.skinStage.gameObject.SetActive(slot == selected);
        }

        InGameManager.Instance.SetCurrentCharacterSkinId(currentSkinId);
    }
}
