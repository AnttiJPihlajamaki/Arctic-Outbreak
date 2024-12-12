using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public string weaponName = "Weapon";

    public Transform barrel;
    public GameObject projectile;

    public int ammo = 60;
    public int magazineSize = 20;
    public int magazine = 0;

    public float fireDelay = 0.1f;
    public float fireDelayTimer = 0;

    public bool canShoot = true;
    public bool shooting = false;
    public bool reloading = false;

    public float spreadAngle = 3;

    public float bulletVelocityVariation = 0.7f;

    public int pellets = 1;

    public float pelletDelay = 0.001f;

    public float reloadTime = 2f;

    public bool enemyWeapon = false;

    public string soundName = "Rifle1";

    // Start is called before the first frame update
    void Start()
    {
        spreadAngle = spreadAngle / 2 * Mathf.Deg2Rad;
        magazine = magazineSize;
        ammo -= magazineSize;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1") && !enemyWeapon && !reloading)
        {
            shooting = true;
        }
        if (Input.GetButtonUp("Fire1") && !enemyWeapon)
        {
            shooting = false;
        }

        if(transform.parent != null)
        {
            if ((transform.parent.CompareTag("Player")|| transform.parent.CompareTag("Enemy")) && shooting && canShoot && magazine > 0)
            {
                canShoot = false;
                StartCoroutine(Shoot());
            }
            if (transform.parent.CompareTag("Player") && magazine < magazineSize && Input.GetButtonDown("Fire3") && !reloading && !shooting)
            {
                print("Reload");

                StartCoroutine(Reload());
            }
            if(transform.parent.CompareTag("Enemy") && magazine == 0 && !reloading)
            {
                StartCoroutine(Reload());
            }
        }

        if (fireDelayTimer < fireDelay && !canShoot)
        {
            fireDelayTimer += Time.deltaTime;
        }
        if (fireDelayTimer >= fireDelay)
        {
            fireDelayTimer = 0;
            canShoot = true;
        }
    }

    public IEnumerator Shoot()
    {
        for(int i = 0 ; i<pellets ; i++)
        {
            if(pelletDelay > 0)
            {
                yield return new WaitForSeconds(pelletDelay);
                AudioManager.instance.CreateSound(soundName, barrel);
            }

            GameObject instantiate = Instantiate(projectile, barrel.position, new Quaternion(0, 0, barrel.rotation.z + RandomNumberGenerator.Range(-spreadAngle, spreadAngle, i), barrel.rotation.w));
            instantiate.GetComponent<Bullet>().velocity *= RandomNumberGenerator.Range(bulletVelocityVariation, 1, i);
        }

        if(pelletDelay == 0)
        {

            AudioManager.instance.CreateSound(soundName, barrel);
        }

        magazine--;
    }
    public IEnumerator Reload()
    {
        if(ammo > 0)
        {
            canShoot = false; 
            reloading = true;


            yield return new WaitForSeconds(reloadTime);
        }

        if(ammo + magazine >= magazineSize)
        {
            ammo += magazine;
            magazine = 0 + magazineSize;
            ammo -= magazineSize;
        }
        else if(ammo + magazine < magazineSize)
        {
            ammo += magazine;
            magazine = 0 + ammo;
            ammo = 0;
        }

        canShoot = true;
        reloading = false;
    }
}
