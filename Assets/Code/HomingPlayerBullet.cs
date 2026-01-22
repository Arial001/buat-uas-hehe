using UnityEngine;

public class HomingPlayerBullet : MonoBehaviour
{
    public float speed = 10f;
    public float maxLifeTime = 5f;
    public float retargetInterval = 0.25f;
    public int damage = 1;   // ✅ ADD DAMAGE

    Transform target;
    float retargetTimer;

    void Start()
    {
        Destroy(gameObject, maxLifeTime);
    }

    void Update()
    {
        retargetTimer -= Time.deltaTime;

        if (retargetTimer <= 0f)
        {
            FindTarget();
            retargetTimer = retargetInterval;
        }

        Vector2 direction = target != null
            ? (target.position - transform.position).normalized
            : Vector2.up;

        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    void FindTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        float shortest = Mathf.Infinity;
        Transform nearest = null;

        foreach (GameObject e in enemies)
        {
            float d = Vector2.Distance(transform.position, e.transform.position);
            if (d < shortest)
            {
                shortest = d;
                nearest = e.transform;
            }
        }

        target = nearest;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;

        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
            enemy.TakeDamage(damage);

        Destroy(gameObject);
    }
}
