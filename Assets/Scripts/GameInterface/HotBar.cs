using UnityEngine;
using System.Collections.Generic;

public class HotBar : MonoBehaviour
{
    public List<HotBarItem> hotBarItems = new List<HotBarItem>();
    public List<HotBarSlot> hotBarSlots = new List<HotBarSlot>();

    private void Update()
    {
        for (int i = 0; i < hotBarItems.Count; i++)
        {
            if(hotBarSlots[i] != null)
            {
                hotBarSlots[i].icon = hotBarItems[i].ObjectData.sprite;
                hotBarSlots[i].amountText.text = hotBarItems[i].Amount.ToString();
            }
        }
    }

    public void AddItem(ItemDataObject ObjectData)
    {
        bool AddNewItem = true;

        for (int i = 0; i < hotBarItems.Count; i++)
        {
            if(hotBarItems[i].ObjectData == ObjectData)
            {
                hotBarItems[i].Amount += 1;
                AddNewItem = false;
                break;
            }
        }

        if (AddNewItem == true)
        {
            HotBarItem NewItem = new HotBarItem();
            NewItem.ObjectData = ObjectData;
            NewItem.Amount = 1;

            hotBarItems.Add(NewItem);
        }
    }
}

[System.Serializable]
public class HotBarItem
{
    public ItemDataObject ObjectData;
    public int Amount;
}
