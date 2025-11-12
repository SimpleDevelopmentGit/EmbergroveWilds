using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SlimeAI : MonoBehaviour
{
    [Header("Jump Settings")]
    public float jumpHeight = 1.5f;     // Peak height of jump
    public float moveTime = 0.5f;       // Time to move between cells
    public AnimationCurve moveCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    public GameManager gameManager;
    public Transform SlimeSprite;       // The child sprite that jumps

    private float spriteBaseY;

    void Start()
    {
        spriteBaseY = SlimeSprite.localPosition.y;
        StartCoroutine(PeriodicTask());
    }

    void Update()
    {
        
    }

    IEnumerator PeriodicTask()
    {
        while (true)
        {
            Jump();
            yield return new WaitForSeconds(2f); 
        }
    }

    public void Jump()
    {
        Vector3 start = transform.position;
        Vector3 end = RandomCellInRange(1, transform.position);

        StartCoroutine(MoveParentOverTime(transform, start, end, moveTime));
        StartCoroutine(SpriteJumpOverTime(moveTime));
    }

    private IEnumerator MoveParentOverTime(Transform target, Vector3 startPos, Vector3 endPos, float duration)
    {
        float t = 0f;

        while (t < duration)
        {
            float progress = t / duration;
            float curveValue = moveCurve.Evaluate(progress);

            target.position = Vector3.Lerp(startPos, endPos, curveValue);

            t += Time.deltaTime;
            yield return null;
        }

        target.position = endPos;
    }

    private IEnumerator SpriteJumpOverTime(float duration)
    {
        float t = 0f;

        while (t < duration)
        {
            float progress = t / duration; // 0 → 1
            float jumpProgress = progress * Mathf.PI; // 0 → π
            float yOffset = Mathf.Sin(jumpProgress) * jumpHeight;

            // Only move the local Y of the sprite
            Vector3 localPos = SlimeSprite.localPosition;
            localPos.y = spriteBaseY + yOffset;
            SlimeSprite.localPosition = localPos;

            t += Time.deltaTime;
            yield return null;
        }

        // Reset to base position
        Vector3 resetPos = SlimeSprite.localPosition;
        resetPos.y = spriteBaseY;
        SlimeSprite.localPosition = resetPos;
    }

    public Vector3 RandomCellInRange(int range, Vector3 currentPosition)
    {
        Vector3Int currentCell = gameManager.grid.WorldToCell(currentPosition);

        int AddedX = Random.Range(-range - 1, range + 1);
        int AddedY = Random.Range(-range -1, range + 1);

        Vector3 nextCell = gameManager.grid.GetCellCenterWorld(currentCell + new Vector3Int(AddedX, AddedY, 0));
        return nextCell;
    }
}
