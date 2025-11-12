using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem; // <- New Input System
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [Header("Main Game Props")]
    public Grid grid; // Reference to your Grid component
    public Camera mainCamera; // Camera to raycast from
    public Transform ObjectToMove;
    public Vector3 snappedWorldPos;
    public HotBar hotbar;

    [Header("Player")]
    public IsometricPlayerController player;

    [Header("Public Object Refs")]
    public ItemDropped CurrentItemHover;
    public ItemDropped CurrentItemClose;

    [Header("Floating Menus")]
    public GameObject InfoBox;
    public Vector3 Offset;

    [HideInInspector] public List<ItemDropped> droppedItems = new List<ItemDropped>();

    void Update()
    {
        Vector3 mouseWorldPos = GetMouseWorldPosition();
        Vector3Int cellPos = grid.WorldToCell(mouseWorldPos);
        snappedWorldPos = grid.GetCellCenterWorld(cellPos);
        ObjectToMove.position = snappedWorldPos;

        //Object Detection
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);

        //Hovering over a dropped item
        if(hit.collider != null && hit.collider.gameObject.GetComponent<ItemDropped>())
        {
            CurrentItemHover = hit.collider.gameObject.GetComponent<ItemDropped>();
        }
        else
        {
            CurrentItemHover = null;
        }

        //Handle stuff
        FindClosestItem();
        HandleInfoBox();
    }

    void FindClosestItem()
    {
        float minDistance = float.MaxValue;
        ItemDropped closest = null;

        foreach (var item in droppedItems)
        {
            float dist = Vector3.Distance(player.transform.position, item.transform.position);
            if (dist < 0.5f && dist < minDistance)
            {
                minDistance = dist;
                closest = item;
            }
        }

        CurrentItemClose = closest;
    }

    void HandleInfoBox()
    {
        //Info Box
        if (CurrentItemClose != null)
        {
            InfoBox.GetComponent<InfoBox>().itemDataObject = CurrentItemClose.itemData;
            InfoBox.transform.position = mainCamera.WorldToScreenPoint(CurrentItemClose.transform.position + Offset);
        }

        InfoBox.SetActive(CurrentItemClose);
    }

    Vector3 GetMouseWorldPosition()
    {
        // Get current mouse position from the new Input System
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();

        // For orthographic camera, z = distance from camera to grid plane
        float z = Mathf.Abs(mainCamera.transform.position.z);

        return mainCamera.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, z));
    }
}
