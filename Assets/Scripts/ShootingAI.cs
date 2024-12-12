using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;
using UnityEngine.Rendering.Universal;

public class ShootingAI : EnemyAI
{
    public Weapon weapon;

    public new void Update()
    {
        Animate();
        if (fov.targetSeen && GetComponentInChildren<Light2D>() && disableFOVLightOnDetection)
        {
            GetComponentInChildren<Light2D>().enabled = false;
        }
        if (fov.targetSeen && detectionSound)
        {
            detectionSound = false;
            AudioManager.instance.CreateSound("Detect", transform);
        }

        ShootWeapon();

    }
    public new void FixedUpdate()
    {
        if (health > 0 && fov.targetSeen && !player.dead)
        {
            MoveToTarget();
            FaceTarget();
        }
        else if (health <= 0 && !dead)
        {
            dead = true;

            gameObject.layer = 0;
            rb.constraints = RigidbodyConstraints2D.FreezePosition;
            GetComponent<Collider2D>().isTrigger = true;
            GetComponentInChildren<SpriteRenderer>().sortingOrder = 1;
            GetComponentInChildren<ShadowCaster2D>().enabled = false;
            if (disableFOVLightOnDeath && GetComponentInChildren<Light2D>())
            {
                GetComponentInChildren<Light2D>().enabled = false;
            }

            weapon.enemyWeapon = false;
            weapon.shooting = false;

            GameObject weaponObject = weapon.gameObject;
            Rigidbody2D weaponRB = weaponObject.GetComponent<Rigidbody2D>();

            weaponObject.transform.parent = null;
            weaponRB.isKinematic = false;
            weaponObject.GetComponent<Collider2D>().enabled = true;

            weapon = null;


            GetComponent<EnemyAI>().enabled = false;

        }
    }

    public void ShootWeapon()
    {
        if (fov.targetInView && weapon.magazine > 0 && weapon.canShoot && !dead)
        {
            weapon.shooting = true;
        }
        else
        {
            weapon.shooting = false;
        }
    }

}
