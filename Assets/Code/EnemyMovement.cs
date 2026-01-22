using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 2f;
    public Vector2 direction = Vector2.down;
    public bool useSineWave = true;
    public float waveAmplitude = 1f;
    public float waveFrequency = 2f;

    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        Move();
    }

    void Move()
    {
        Vector3 movement = (Vector3)direction.normalized * speed * Time.deltaTime;

        if (useSineWave)
        {
            movement.x += Mathf.Sin(Time.time * waveFrequency) * waveAmplitude * Time.deltaTime;
        }

        transform.Translate(movement);
    }
}
