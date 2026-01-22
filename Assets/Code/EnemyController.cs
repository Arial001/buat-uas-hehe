using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float fireRate = 0.2f;

    void Start()
    {
        InvokeRepeating(nameof(ShootCircle), 1f, fireRate);
    }

    void ShootCircle()
    {
        int bulletCount = 20;
        float angleStep = 360f / bulletCount;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

            GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            bullet.GetComponent<BulletBase>().Initialize(dir);
        }
    }

    void ShootAtPlayer(Transform player)
    {
        Vector2 dir = (player.position - transform.position).normalized;

        BulletBase bullet = BulletPool.Instance.GetBullet();
        if (bullet != null)
        {
            bullet.transform.position = transform.position;
            bullet.Initialize(dir);
        }
    }

}
