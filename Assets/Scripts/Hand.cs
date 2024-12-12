using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.UI;

public class Hand : MonoBehaviour
{
    public GameObject hand;
    public GameObject pickUpObject;
    public float throwForce;
    public Player player;

    public TextMeshProUGUI ammoCounter;
    public TextMeshProUGUI weaponName;
    public TextMeshProUGUI pickUpIndicator;
    public TextMeshProUGUI reloadIndicator;

    public Weapon equippedWeapon;
    public Animator playerAnimator;

    // Start is called before the first frame update
    void Start()
    {
        player = FindObjectOfType<Player>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!player.dead)
        {
            if (Input.GetButtonDown("Fire2") && pickUpObject != null && hand.transform.childCount == 0)
            {
                PickUp(pickUpObject);
            }
            else if (Input.GetButtonDown("Fire2") && pickUpObject != null && hand.transform.childCount > 0)
            {
                PickUp(pickUpObject);
                ThrowWeapon();
            }
            else if (Input.GetButtonDown("Fire2") && hand.transform.childCount > 0)
            {
                ThrowWeapon();
            }
        }
        else if(hand.transform.childCount > 0)
        {
            ThrowWeapon();
        }
        else if (player.dead)
        {
            playerAnimator.SetBool("Dead", true);
        }

        if(!player.dead && hand.transform.childCount > 0 && equippedWeapon == null)
        {
            equippedWeapon = hand.transform.GetChild(0).GetComponent<Weapon>();
        }

        if(equippedWeapon != null)
        {
            playerAnimator.SetBool("Weapon", true);

            weaponName.text = equippedWeapon.weaponName;
            ammoCounter.text = equippedWeapon.magazine + " / " + equippedWeapon.ammo;
            if (equippedWeapon.reloading)
            {
                reloadIndicator.text = "Reloading...";
            }
            else
            {
                reloadIndicator.text = "";
            }
        }
        else
        {
            playerAnimator.SetBool("Weapon", false);

            weaponName.text = "";
            ammoCounter.text = "";
            reloadIndicator.text = "";
        }

        if (pickUpObject != null)
        {
            pickUpIndicator.text = pickUpObject.GetComponent<Weapon>().weaponName;
        }
        else
        {
            pickUpIndicator.text = "";
        }

    }

    public void ThrowWeapon()
    {
        equippedWeapon = null;
        GameObject pickUp = hand.transform.GetChild(0).gameObject;
        Rigidbody2D pickUpRB = pickUp.GetComponent<Rigidbody2D>();

        pickUp.transform.parent = null;
        pickUpRB.isKinematic = false;
        pickUp.GetComponent<Collider2D>().enabled = true;

        pickUpRB.AddForce(gameObject.transform.up.normalized * throwForce);
        pickUpRB.AddTorque(throwForce / 20);
    }


    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("PickUp"))
        {
            pickUpObject = other.gameObject;
        }

    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("PickUp"))
        {
            pickUpObject = null;
        }
    }

    public void PickUp(GameObject pickUp)
    {
        pickUp.transform.parent = hand.transform;
        pickUp.GetComponent<Rigidbody2D>().isKinematic = true;
        pickUp.GetComponent<Collider2D>().enabled = false;
        pickUp.transform.SetPositionAndRotation(hand.transform.position, hand.transform.rotation);
    }
}
