using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserSight : MonoBehaviour
{
    [SerializeField] private float laserMaxDistance = 100;
    public Transform laserStart;
    public LineRenderer lineRenderer;
    public Transform weaponTransform;
    public LayerMask ignoredLayers;


    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if(weaponTransform.parent != null)
        {
            if (weaponTransform.parent.CompareTag("Player"))
            {
                lineRenderer.enabled = true;
                ShootLaser();
            }
        }
        else
        {
            lineRenderer.enabled = false;
        }
    }

    public void ShootLaser()
    {
        if(Physics2D.Raycast(transform.position, transform.up))
        {
            RaycastHit2D hit = Physics2D.Raycast(laserStart.position, transform.up, laserMaxDistance, ~ignoredLayers) ;
            Draw2DRay(laserStart.position, hit.point);
        }
        else
        {
            Draw2DRay(laserStart.position, laserStart.transform.up * laserMaxDistance);
        }
    }

    void Draw2DRay(Vector2 start, Vector2 end)
    {
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
    }
}
