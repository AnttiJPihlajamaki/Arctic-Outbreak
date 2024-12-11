using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float velocity = 50f;
    public Transform trailTransform;

    private void Start()
    {
        trailTransform = GetComponentInChildren<TrailRenderer>().transform;
    }

    void Update()
    {
        transform.Translate(Vector2.up * velocity * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
         trailTransform.parent = null;
    }
}