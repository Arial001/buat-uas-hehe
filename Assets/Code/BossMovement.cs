using UnityEngine;
using System.Collections;

public class BossMovement : MonoBehaviour
{
    [Header("Entry")]
    public Vector3 entryPosition = new Vector3(0, 4f, 0);
    public float entrySpeed = 3f;

    [Header("Hover Area")]
    public Vector2 minPosition = new Vector2(-2.5f, 2.5f);
    public Vector2 maxPosition = new Vector2(2.5f, 4.5f);

    [Header("Movement")]
    public float moveSpeed = 1.5f;
    public float waitTime = 1.2f;

    Vector3 targetPosition;
    bool entered = false;

    void Start()
    {
        StartCoroutine(EnterAndMove());
    }

    IEnumerator EnterAndMove()
    {
        // Entry phase
        while (Vector3.Distance(transform.position, entryPosition) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                entryPosition,
                entrySpeed * Time.deltaTime
            );
            yield return null;
        }

        entered = true;

        // Main movement loop
        while (true)
        {
            PickNewTarget();

            while (Vector3.Distance(transform.position, targetPosition) > 0.05f)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    targetPosition,
                    moveSpeed * Time.deltaTime
                );
                yield return null;
            }

            yield return new WaitForSeconds(waitTime);
        }
    }

    void PickNewTarget()
    {
        float x = Random.Range(minPosition.x, maxPosition.x);
        float y = Random.Range(minPosition.y, maxPosition.y);
        targetPosition = new Vector3(x, y, 0);
    }
}
