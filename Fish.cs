using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Fishing/Fish")]
public class Fish : ScriptableObject
{
    public string fishName;
    public Sprite fishSprite;
    public float rarity; //Unnormalize weight
}
