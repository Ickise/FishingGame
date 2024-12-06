using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObject/FishData")]
public class FishData : ScriptableObject
{
    [SerializeField] private Sprite fishSprite;
    [SerializeField] private Sprite shadowSprite;

    [SerializeField] private string fishName;

    [SerializeField] private int fishValue;

    [SerializeField] private int requiredSlices;
    
    public Sprite FishSprite => fishSprite;
    public Sprite ShadowSprite => shadowSprite;

    public string FishName => fishName;

    public int FishValue => fishValue;

    public int RequiredSlices => requiredSlices;
    
    public bool isCollected;
}