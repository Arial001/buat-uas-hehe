using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("Fire Settings")]
    public Transform firePoint;
    public float fireRate = 0.15f;
    public int bulletCount = 3;
    public float spreadAngle = 15f;

    [Header("Bullet Prefabs")]
    public GameObject normalBulletPrefab;
    public GameObject homingBulletPrefab;

    float fireTimer;

    void Update()
    {
        fireTimer -= Time.deltaTime;

        if (fireTimer <= 0f)
        {
            Fire();
            fireTimer = fireRate;
        }
    }

    void Fire()
    {
        bool focusMode = Input.GetKey(KeyCode.LeftShift);

        GameObject prefabToUse =
            focusMode ? homingBulletPrefab : normalBulletPrefab;

        if (prefabToUse == null || firePoint == null)
        {
            Debug.LogError("Missing firePoint or bullet prefab!");
            return;
        }

        ShootSpread(prefabToUse);
    }

    void ShootSpread(GameObject prefab)
    {
        if (bulletCount <= 1)
        {
            Instantiate(prefab, firePoint.position, Quaternion.identity);
            return;
        }

        float angleStep = spreadAngle / (bulletCount - 1);
        float startAngle = -spreadAngle / 2f;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = startAngle + angleStep * i;
            Quaternion rot = Quaternion.Euler(0, 0, angle);
            Instantiate(prefab, firePoint.position, rot);
        }
    }
}
