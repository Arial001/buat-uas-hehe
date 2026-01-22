using UnityEngine;


public abstract class BulletBase : MonoBehaviour
{
    public bool hasBeenGrazed = false;
    public float speed = 5f;
    protected Vector2 direction;

    public virtual void Initialize(Vector2 dir)
    {
        direction = dir.normalized;
        gameObject.SetActive(true);
    }

    protected virtual void Update()
    {
        Move();
        CheckBounds();
    }

    protected virtual void Move()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    void CheckBounds()
    {
        if (Mathf.Abs(transform.position.x) > 10 ||
            Mathf.Abs(transform.position.y) > 6)
        {
            ReturnToPool();
        }
    }

    protected void ReturnToPool()
    {
        gameObject.SetActive(false);
    }
}
