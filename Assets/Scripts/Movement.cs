using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public float speed;

    public GameObject player;

    public Rigidbody2D playerRB;

    public Camera playerCamera;

    public Transform cameraTransform;


    // Start is called before the first frame update
    void Start()
    {
        playerRB = player.GetComponent<Rigidbody2D>();
        playerCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        PlayerMovement();
        PointToMouse();

        playerCamera.transform.position = new Vector3(cameraTransform.position.x, cameraTransform.position.y, playerCamera.transform.position.z);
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
        Vector2 LookDir = mouse - playerRB.position;

        float angle = Mathf.Atan2(LookDir.y, LookDir.x) * Mathf.Rad2Deg - 90f;

        print(LookDir.x +", "+LookDir.y);

        playerRB.rotation = angle;
    }
}
