using System;
using UnityEngine;

public class Shuriken : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    private float direction = 1f; // 1 for right, -1 for left

    private void Start()
    {
        Destroy(gameObject, 3.5f);
    }

    void Update()
    {
        float rotation = (float)(Math.Sin(90f) * Time.deltaTime);
        transform.Rotate(0f, 0f, rotation);

        transform.Translate(Vector2.right * direction * speed * Time.deltaTime, Space.World);
    }

    public void SetDirection(float dir)
    {
        direction = dir;
    }
}
