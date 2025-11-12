using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InfoBox : MonoBehaviour
{
    [Header("Object Data")]
    public ItemDataObject itemDataObject;

    [Header("References")]
    public TMP_Text TitleText;
    public TMP_Text SubText;

    void Update()
    {
        if(itemDataObject != null)
        {
            TitleText.text = itemDataObject.ItemName;
            SubText.text = itemDataObject.Description;
        }
    }
}
