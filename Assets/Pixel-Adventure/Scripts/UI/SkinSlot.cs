using UnityEngine;
using UnityEngine.UI;

public class SkinSlot : MonoBehaviour
{
    public Transform selectedImage;
    public Button skinSlotButton;
    public CharacterSkin skinId;
    public string skinName;
    public Transform skinStage;

    void OnValidate()
    {
        selectedImage = transform.GetChild(0);
        skinSlotButton = GetComponent<Button>();
    }

    public void ToggleSkin(bool b)
    {
        selectedImage.gameObject.SetActive(b);
    }
}
