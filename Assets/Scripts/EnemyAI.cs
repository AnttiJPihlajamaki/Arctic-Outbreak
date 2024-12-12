using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;
using UnityEngine.Rendering.Universal;

public class EnemyAI : MonoBehaviour
{
    public Transform target;
    public Player player;

    public float speed = 200f;
    public float nextWaypointDistance = 3f;

    public Path path;
    public int currentWaypoint = 0;
    public bool reachedEndOfPath = false;

    public Animator animator;

    public FieldOfView fov;
    public Seeker seeker;
    public Rigidbody2D rb;

    public bool attacking = false;
    public float attackRate = 0.5f;
    public float attackRange = 2f;
    public float attackDamage = 50f;

    public float health = 200f;
    public bool dead = false;

    public bool disableFOVLightOnDetection = false;
    public bool disableFOVLightOnDeath = true;

    public GameObject[] bloodStains;
    public GameObject bloodSpatter;

    public bool detectionSound = true;

    // Start is called before the first frame update
    public void Start()
    {
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();
        fov = GetComponent<FieldOfView>();
        player = FindObjectOfType<Player>();
        if(target == null)
        {
            target = player.transform;
        }

        InvokeRepeating("UpdatePath", 0f, .5f);
    }

    public void Update()
    {
        Animate();
        if(fov.targetSeen && GetComponentInChildren<Light2D>() && disableFOVLightOnDetection)
        {
            GetComponentInChildren<Light2D>().enabled = false;
        }
        if(fov.targetSeen && detectionSound)
        {
            detectionSound = false;
            AudioManager.instance.CreateSound("Detect", transform);
        }
    }

    public void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWaypoint = 0;
        }
    }

    // Update is called once per frame
    public void FixedUpdate()
    {
        if (health > 0 && fov.targetSeen && !player.dead)
        {
            MoveToTarget();

            if(rb.velocity.magnitude > 0.5f)
            {
                FaceTarget();
            }
        }
        else if(health <= 0 && !dead)
        {
            dead = true;

            gameObject.layer = 0;
            rb.constraints = RigidbodyConstraints2D.FreezePosition;
            GetComponent<Collider2D>().isTrigger = true;
            GetComponentInChildren<SpriteRenderer>().sortingOrder = 1;
            GetComponentInChildren<ShadowCaster2D>().enabled = false;
            if(disableFOVLightOnDeath && GetComponentInChildren<Light2D>())
            {
                GetComponentInChildren<Light2D>().enabled = false;
            }

            AudioManager.instance.CreateSound("MonsterDeath", transform);

            GetComponent<EnemyAI>().enabled = false;

        }
    }

    public void MoveToTarget()
    {
        if (path == null) return;

        if (currentWaypoint >= path.vectorPath.Count)
        {
            reachedEndOfPath = true;
            return;
        }
        else
        {
            reachedEndOfPath = false;
        }

        Vector2 direction = ((Vector2)path.vectorPath[currentWaypoint] - rb.position).normalized;
        Vector2 force = direction * speed * Time.deltaTime;

        rb.AddForce(force);

        float distance = Vector2.Distance(rb.position, path.vectorPath[currentWaypoint]);

        if (distance < nextWaypointDistance)
        {
            currentWaypoint++;
        }
    }

    public void FaceTarget()
    {
        float angle = Mathf.Atan2(rb.velocity.y, rb.velocity.x) * Mathf.Rad2Deg - 90f;

        rb.rotation = angle;
    }

    public void Animate()
    {
        if (health <= 0)
        {
            animator.SetBool("Walk", false);
            animator.SetBool("Idle", false);
            animator.SetBool("Die", true);
        }
        else if (rb.velocity.magnitude > 1 && !attacking)
        {
            animator.SetBool("Walk", true);
            animator.SetBool("Idle", false);
            animator.SetBool("Die", false);
        }
        else if(!attacking)
        {
            animator.SetBool("Walk", false);
            animator.SetBool("Idle", true);
            animator.SetBool("Die", false);
        }

        float distance = Vector2.Distance(rb.position, new Vector2(target.position.x, target.position.y));

        if (distance < attackRange && !attacking && health > 0)
        {
            attacking = true;

            StartCoroutine(Attack());
        }
    }

    public IEnumerator Attack()
    {
        animator.SetBool("Walk", false);
        animator.SetBool("Idle", false);
        animator.SetBool("Die", false);

        if (target.GetComponent<Player>())
        {

            Player player = target.GetComponent<Player>();

            player.health -= attackDamage;

            Instantiate(bloodSpatter, target.position, target.rotation);

            Instantiate(bloodStains[RandomNumberGenerator.Range(0, bloodStains.Length - 1)], target.position, target.rotation);

            if (player.health <= 0 && target.GetComponent<Rigidbody2D>())
            {
                Rigidbody2D playerRB = target.GetComponent<Rigidbody2D>();

                playerRB.angularDrag = 1f;
                playerRB.drag = 1f;

                playerRB.AddForce((playerRB.position - rb.position).normalized * 200f);
            }
        }

        AudioManager.instance.CreateSound("Hit", target);

        animator.SetTrigger("Attack");

        yield return new WaitForSeconds(attackRate);

        attacking = false;
    }

    public void UpdatePath()
    {
        if (seeker.IsDone() && fov.targetSeen)
        {
            seeker.StartPath(rb.position, target.position, OnPathComplete);
        }
    }
}
