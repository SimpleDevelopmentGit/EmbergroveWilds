using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDropped : MonoBehaviour
{
    [Header("Main")]
    public SpriteRenderer spriteRenderer;
    public Material OutlineMat;
    public Material DefaultMat;
    public ItemDataObject itemData;

    //Private
    public GameManager gameManager;

    [Header("Variables")]
    public bool IsHovering;
    public bool IsClose;
    
    private void Start()
    {
        //Set starting variables
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
        gameManager.droppedItems.Add(this);
        SetOutlineThickness(false);
    }

    private void Update()
    {
        IsHovering = (gameManager.CurrentItemHover != null && gameManager.CurrentItemHover == gameObject.GetComponent<ItemDropped>());
        IsClose = (Vector3.Distance(gameManager.player.transform.position, transform.position) < 0.5f);

        SetOutlineThickness(gameManager.CurrentItemClose == this);

        if (Input.GetKeyDown("e") && gameManager.CurrentItemClose == this)
        {
            gameManager.hotbar.AddItem(itemData);
            GameObject.Destroy(transform.gameObject);
        }
    }

    public void SetOutlineThickness(bool value)
    {
        spriteRenderer.material = value ? OutlineMat : DefaultMat;
    }

    private void OnDestroy()
    {
        gameManager.droppedItems.Remove(this);
    }
}
