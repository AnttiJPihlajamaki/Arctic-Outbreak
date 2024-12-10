using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public float speed;

    public GameObject player;

    public Rigidbody2D playerRB;

    public Camera playerCamera;

    public GameObject reticle;

    public Transform cameraTransform;

    public float cameraDistanceFromGround = -10;

    public float maxCameraDistance = 5;


    // Start is called before the first frame update
    void Start()
    {
        playerRB = player.GetComponent<Rigidbody2D>();
        playerCamera = Camera.main;

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        PlayerMovement();
        PointToMouse();

        playerCamera.transform.position = new Vector3(cameraTransform.position.x, cameraTransform.position.y, cameraDistanceFromGround);
    }

    public void PlayerMovement()
    {

        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector2 movement = new Vector2(moveHorizontal, moveVertical);
        playerRB.velocity = movement * speed;

    }

    void PointToMouse()
    {

        Vector2 mouse = playerCamera.ScreenToWorldPoint(Input.mousePosition);

        reticle.transform.position = mouse;

        Vector2 LookDir = mouse - new Vector2(transform.position.x, transform.position.y);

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
