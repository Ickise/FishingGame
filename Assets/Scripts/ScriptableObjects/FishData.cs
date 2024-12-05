using UnityEngine;

public class FishData : ScriptableObject
{
    [SerializeField] private Sprite fishSprite;
    [SerializeField] private Sprite shadowSprite;

    [SerializeField] private string fishName;

    [SerializeField] private float fishValue;

    [SerializeField] private int requiredSlices;
    
    public Sprite FishSprite => fishSprite;
    public Sprite ShadowSprite => shadowSprite;

    public string FishName => fishName;

    public float FishValue => fishValue;

    public int RequiredSlices => requiredSlices;
    
    public bool isCollected;
}