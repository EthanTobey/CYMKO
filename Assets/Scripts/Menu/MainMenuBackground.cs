using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; 

public class MainMenuBackground : MonoBehaviour
{

    public float maxTime;
    public float xmin;
    public float xmax;
    public float delay;
    private RectTransform transf;

    private float currentXPos;

    // Start is called before the first frame update
    void Start()
    {
        transf = GetComponent<RectTransform>();
        StartCoroutine(MoveBackAndForth());
    }

    private IEnumerator MoveBackAndForth(){
        while (true) // Infinite loop to keep moving back and forth
        {
            // Moving from startX to endX
            yield return StartCoroutine(MoveBox(xmin, xmax));

            yield return new WaitForSeconds(delay);
            // Moving from endX back to startX
            yield return StartCoroutine(MoveBox(xmax, xmin));

            yield return new WaitForSeconds(delay);
        }
    }

    protected virtual IEnumerator MoveBox(float start, float end){
            float startTime = Time.time;
            
            // Loop from 0 to 1 over the duration using a for loop
            while (Time.time - startTime < maxTime){
                // Calculate the elapsed time as a fraction of the duration
                float t = (Time.time - startTime) / maxTime;
                t = Mathf.Clamp01(t); // Ensure t doesn't exceed 1

                // Interpolate between startX and endX using the fraction t
                float currentX = Mathf.Lerp(start, end, t);

                // Update the object's position along the x-axis
                transf.position = new Vector3(currentX, transf.position.y, transf.position.z);

                yield return null;
            }
            // Ensure the position is exactly at the end after the loop completes
            transform.position = new Vector3(end, transform.position.y, transform.position.z);
    }
}
