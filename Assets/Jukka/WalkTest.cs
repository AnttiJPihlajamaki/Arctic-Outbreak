using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkTest : MonoBehaviour
{
    private Animator animator;



    void Start()

    {

        animator = GetComponent<Animator>();

    }



    void Update()

    {

        if (Input.GetKeyDown(KeyCode.Space))

        {

            animator.SetTrigger("animate");

        }

    }
}
