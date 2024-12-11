using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FieldOfView : MonoBehaviour
{
    public float radius = 5f;
    [Range(1, 360)] public float angle = 45f;
    public LayerMask targetLayer;
    public LayerMask obstructionLayer;

    public float fovCheckTimer = 0.2f;

    public GameObject player;

    public bool targetInView = false;
    public bool targetSeen = false;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        StartCoroutine(FOVCheck());
    }

    public IEnumerator FOVCheck()
    {
        while (true)
        {
            yield return new WaitForSeconds(fovCheckTimer);
            FOV();
        }
    }

    private void FOV()
    {
        Collider2D[] rangeCheck = Physics2D.OverlapCircleAll(transform.position, radius, targetLayer);

        if(rangeCheck.Length > 0)
        {
            Transform target = rangeCheck[0].transform;

            Vector2 directionToTarget = (target.position - transform.position).normalized;

            if(Vector2.Angle(transform.up, directionToTarget) < angle / 2)
            {
                float distanceToTarget = Vector2.Distance(transform.position, target.position);

                if(!Physics2D.Raycast(transform.position, directionToTarget, distanceToTarget, obstructionLayer))
                {
                    targetInView = true;
                    targetSeen = true;
                }
                else
                {
                    targetInView = false;
                }
            }
            else if(targetInView)
            {
                targetInView = false;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
