using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InkBox : MonoBehaviour
{

    
    public float maxTime;
    public float xmin;
    public float xmax;
    public float delay;
    public bool isInkMoving = false;

    [SerializeField] private AudioClip _inkloopsfx;
    //[SerializeField] private AudioClip _inkreversesfx;

    private float currentXPos;
    [SerializeField] private AudioClip _printerloopsfx;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(MoveBackAndForth());
        playProtectedSFX(isInkMoving);
    }


    private IEnumerator MoveBackAndForth(){
        while (true) // Infinite loop to keep moving back and forth
        {
            // Moving from startX to endX
            SFXManager.instance.playSoundFXClip(_printerloopsfx, transform, 0.6f);
            yield return StartCoroutine(MoveBox(xmin, xmax));

            yield return new WaitForSeconds(delay);
            // Moving from endX back to startX
            yield return StartCoroutine(MoveBox(xmax, xmin));
            //SFXManager.instance.playSoundFXClip(_inkreversesfx, transform, 0.6f);

            yield return new WaitForSeconds(delay);

        }

    }

    private void playProtectedSFX(bool isInkMoving)
    {

        while (true)
        {
            if (isInkMoving)
            {
                SFXManager.instance.playSoundFXClip(_inkloopsfx, transform, 0.6f);
            }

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
                transform.position = new Vector3(currentX, transform.position.y, transform.position.z);

            isInkMoving = true;

                yield return null;
            }

            // Ensure the position is exactly at the end after the loop completes
            transform.position = new Vector3(end, transform.position.y, transform.position.z);
        isInkMoving= false;
    }
}
