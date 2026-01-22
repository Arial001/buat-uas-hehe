using System.Collections.Generic;
using UnityEngine;

public class BulletPool : MonoBehaviour
{
    public static BulletPool Instance;

    public BulletBase bulletPrefab;
    public int poolSize = 300;

    private List<BulletBase> pool = new List<BulletBase>();

    void Awake()
    {
        Instance = this;

        for (int i = 0; i < poolSize; i++)
        {
            BulletBase bullet = Instantiate(bulletPrefab, transform);
            bullet.gameObject.SetActive(false);
            pool.Add(bullet);
        }
    }

    public BulletBase GetBullet()
    {
        foreach (BulletBase bullet in pool)
        {
            if (!bullet.gameObject.activeInHierarchy)
                return bullet;
        }

        return null; // pool exhausted
    }
}
