using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 3f;
    private Vector2 direction;

    public void Initialize(Vector2 shootDirection)
    {
        direction = shootDirection.normalized;
        // Auto-destroy after a few seconds
        Destroy(gameObject, lifetime); 
    }

    void Update()
    {
        transform.position += (Vector3)direction * speed * Time.deltaTime;
    }




}
