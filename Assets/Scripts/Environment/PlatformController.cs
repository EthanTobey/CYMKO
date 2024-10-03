using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformController : MonoBehaviour
{
    public Transform pointA; // oscillates between point A and B, assign in inspector
    public Transform pointB;
    public float speed = 2f; // platform movement speed
    public float waitTime = 1f; // waits a certain amt of time at each point

    private bool movingToB = true; // direction flag

    void Start()
    {
        StartCoroutine(MovePlatform());
    }

    private IEnumerator MovePlatform()
    {
        while (true)
        {
            Vector3 targetPosition = movingToB ? pointB.position : pointA.position;
            while (Vector3.Distance(transform.position, targetPosition) > 0.1f)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
                yield return null; 
            }

            
            yield return new WaitForSeconds(waitTime);

       
            movingToB = !movingToB;
        }
    }
}
