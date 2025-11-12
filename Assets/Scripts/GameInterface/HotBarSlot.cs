using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HotBarSlot : MonoBehaviour
{
    public Sprite icon;
    public int amount;

    public Image iconImage;
    public TMP_Text amountText;

    private void Update()
    {
        if(icon != null)
        {
            iconImage.sprite = icon;
        }
    }
}

