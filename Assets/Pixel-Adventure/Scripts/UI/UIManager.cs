using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager _instance;
    public static UIManager Instance => _instance;

    void Awake()
    {
        if (_instance != null)
            Destroy(_instance);
        else
            _instance = this;
    }

    public MainCanvas mainCanvas;
    [SerializeField] List<Sprite> backGroundSprites;

    public Sprite GetRandomBackGroundSprite()
    {
        int randomIndex = Random.Range(0, backGroundSprites.Count - 1);
        return backGroundSprites[randomIndex];
    }
}
