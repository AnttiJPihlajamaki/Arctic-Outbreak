using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float speedVariation = 0.5f;
    public Transform trailTransform;

    private void Start()
    {
        speed *= RandomNumberGenerator.Range(speedVariation, 1f);

        trailTransform = GetComponentInChildren<TrailRenderer>().transform;
    }

    void Update()
    {
        transform.Translate(Vector2.up * speed * Time.deltaTime);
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