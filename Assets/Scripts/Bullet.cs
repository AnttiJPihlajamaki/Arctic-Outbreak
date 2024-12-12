using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage = 20f;
    public float velocity = 50f;
    public Transform trailTransform;

    public GameObject[] bloodStains;
    public GameObject bloodSpatter;

    private void Start()
    {
        trailTransform = GetComponentInChildren<TrailRenderer>().transform;
    }

    void FixedUpdate()
    {
        transform.Translate(Vector2.up * velocity * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<EnemyAI>().health -= damage;

            if (!collision.gameObject.GetComponent<FieldOfView>().targetSeen)
            {
                collision.gameObject.GetComponent<FieldOfView>().targetSeen = true;
            }

            Instantiate(bloodSpatter, transform.position, transform.rotation);
            Instantiate(bloodStains[RandomNumberGenerator.Range(0, bloodStains.Length - 1)], transform.position, transform.rotation);
            AudioManager.instance.CreateSound("Hit", transform);

        }
        else if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<Player>().health -= damage;

            Instantiate(bloodSpatter, transform.position, transform.rotation);
            Instantiate(bloodStains[RandomNumberGenerator.Range(0, bloodStains.Length - 1)], transform.position, transform.rotation);
            AudioManager.instance.CreateSound("Hit", transform);

        }
        else
        {
            AudioManager.instance.CreateSound("WallHit", transform);
        }

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
         trailTransform.parent = null;
    }
}