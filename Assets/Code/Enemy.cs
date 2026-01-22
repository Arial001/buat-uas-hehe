using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int maxHP = 5;
    int currentHP;

    void Start()
    {
        currentHP = maxHP;
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;

        if (currentHP <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        GameManager.Instance?.OnEnemyKilled();
        Destroy(gameObject);
    }
}
