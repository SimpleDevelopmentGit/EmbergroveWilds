using UnityEngine;

[CreateAssetMenu(fileName = "NewItemData", menuName = "ItemData/ItemDataObject", order = 1)]
public class ItemDataObject : ScriptableObject
{
    //Basics
    public string ItemName;
    public string Description;
    public Sprite sprite;
    public bool defaultSlot;
}

