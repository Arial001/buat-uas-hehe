using UnityEngine;

public class HitboxIndicator : MonoBehaviour
{
    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.enabled = false;
    }

    void Update()
    {
        sr.enabled = Input.GetKey(KeyCode.LeftShift);
    }
}
