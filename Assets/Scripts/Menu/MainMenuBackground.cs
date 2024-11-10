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
            yield return StartCoroutine(MoveBox(xmin, xmax, maxTime));

            yield return new WaitForSeconds(delay);
            // Moving from endX back to startX
            yield return StartCoroutine(MoveBox(xmax, xmin, maxTime));

            yield return new WaitForSeconds(delay);
        }
    }

    protected virtual IEnumerator MoveBox(float start, float end, float duration){
            float startTime = Time.time;
            
            // Loop from 0 to 1 over the duration using a for loop
            while (Time.time - startTime < duration){
                // Calculate the elapsed time as a fraction of the duration
                float t = (Time.time - startTime) / duration;
                t = Mathf.Clamp01(t); // Ensure t doesn't exceed 1

                // Interpolate between startX and endX using the fraction t
                float currentX = Mathf.Lerp(start, end, t);

                // Update the object's position along the x-axis
                transf.anchoredPosition = new Vector2(transf.anchoredPosition.x, currentX);

                yield return null;
            }
        // Ensure it reaches the final position exactly at the end
        transf.anchoredPosition = new Vector2(transf.anchoredPosition.x, end);
    }
}
