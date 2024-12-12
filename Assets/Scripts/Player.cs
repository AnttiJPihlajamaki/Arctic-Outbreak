using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public float speed;

    public GameObject player;

    public Rigidbody2D playerRB;

    public Camera playerCamera;

    public GameObject reticle;

    public Transform cameraTransform;

    public float cameraDistanceFromGround = -10;

    public float maxCameraDistance = 5;

    public float health = 200f;

    public bool dead = false;

    public Rigidbody2D legsRB;

    public Animator legsAnimator;

    public TextMeshProUGUI healthCounter;
    public GameObject deathIndicator;

    public int restartIndex;


    // Start is called before the first frame update
    void Start()
    {
        playerRB = player.GetComponent<Rigidbody2D>();
        playerCamera = Camera.main;

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;

        if (!AudioManager.instance.IsMusicPlaying("Battle"))
        {
            AudioManager.instance.PlayMusic("Battle");
        }
    }

    private void Update()
    {
        if (health > 0)
        {
            healthCounter.text = "+" + health;

            if (playerRB.velocity.magnitude > 1)
            {
                legsAnimator.SetBool("Walking", true);
            }
            else
            {
                legsAnimator.SetBool("Walking", false);
            }
        }
        else if (health <= 0 && !dead)
        {
            healthCounter.text = "Dead";
            Destroy(legsRB.gameObject);
            deathIndicator.SetActive(true);
            GetComponentInChildren<SpriteRenderer>().sortingOrder = 0;
            dead = true;
            Destroy(reticle);
        }

        if (Input.GetButtonDown("Restart"))
        {
            SceneManager.LoadScene(restartIndex, LoadSceneMode.Single);
        }
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!dead)
        {
            PlayerMovement();
            PointToMouse();
            legsRB.position = playerRB.position;
        }

        playerCamera.transform.position = new Vector3(cameraTransform.position.x, cameraTransform.position.y, cameraDistanceFromGround);
    }

    public void PlayerMovement()
    {

        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector2 movement = new Vector2(moveHorizontal, moveVertical);
        playerRB.velocity = movement * speed;

        float angle = Mathf.Atan2(movement.y, movement.x) * Mathf.Rad2Deg - 90f;

        legsRB.rotation = angle;
    }

    void PointToMouse()
    {

        Vector2 mouse = playerCamera.ScreenToWorldPoint(Input.mousePosition);

        reticle.transform.position = mouse;

        Vector2 LookDir = mouse - playerRB.position;

        float angle = Mathf.Atan2(LookDir.y, LookDir.x) * Mathf.Rad2Deg - 90f;

        playerRB.rotation = angle;

        if(LookDir.magnitude / 2 <= maxCameraDistance)
        {
            cameraTransform.localPosition = new Vector3(0, LookDir.magnitude / 2, 0);
        }
        else
        {
            cameraTransform.localPosition = new Vector3(0, maxCameraDistance, 0);
        }
    }
}
