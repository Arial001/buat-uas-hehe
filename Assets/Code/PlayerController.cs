using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;

    [Header("Graze")]
    public int grazeCount = 0;

    bool isAlive = true;

    void Update()
    {
        if (!isAlive) return;
        Move();
    }

    void Move()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        Vector2 movement = new Vector2(x, y).normalized;
        transform.Translate(movement * speed * Time.deltaTime);
    }

    public void AddGraze()
    {
        grazeCount++;
        Debug.Log("Graze! Total: " + grazeCount);
    }

    public void Die()
    {
        Debug.Log("Player Dead");
        isAlive = false;
        Time.timeScale = 0f;
    }
}
