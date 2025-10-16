using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class bullet : MonoBehaviour
{
    public float speed;
    Rigidbody rb;
    public float lifetime;
    public GameObject DestroyParticles;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        Destroy(gameObject, lifetime);
    }
    void FixedUpdate()
    {
        if (speed != 0)
        {
            rb.velocity = transform.forward * speed;
        }
    }
    void OnCollisionEnter(Collision other)
    {
        Instantiate(DestroyParticles, transform.position, quaternion.identity);
        Destroy(gameObject);
    }
}
