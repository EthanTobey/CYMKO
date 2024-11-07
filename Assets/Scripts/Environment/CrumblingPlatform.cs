using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrumblingPlatform : MonoBehaviour
{

    public float crumbleWait = 2f;
    public float destroyWait = 1f;

    [Header("Shake Parameters")]
    public float shakeIntensity = 0.1f;
    public float shakeFrequency = 0.05f;
    
    private bool isCrumbling;
    private Rigidbody2D rb;
    private Vector2 originalPosition;
    
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        originalPosition = transform.position;
    }

    // Update is called once per frame
   

     private void OnCollisionEnter2D(Collision2D collision) {
        if(!isCrumbling && collision.gameObject.CompareTag("Player")) {
            StartCoroutine(Crumble());
        }
    }

    private IEnumerator Crumble()
    {
        isCrumbling = true;

        // Shake the platform
        float elapsedTime = 0f;
        while (elapsedTime < crumbleWait)
        {
            Vector2 shakeOffset = Random.insideUnitCircle * shakeIntensity;
            transform.position = originalPosition + shakeOffset;

            elapsedTime += Time.deltaTime;
            yield return new WaitForSeconds(shakeFrequency);
        }

        // Reset position after shaking
        transform.position = originalPosition;

        // Optional: Add a small delay before platform starts falling
        yield return new WaitForSeconds(0.2f); // Short delay before it falls (you can adjust this time)

        // Switch to dynamic physics for crumbling effect
        rb.bodyType = RigidbodyType2D.Dynamic;

        // Optional: Play a sound effect here, if you have one
        // AudioManager.Play("PlatformCrumbles");

        // Destroy after the set delay
        Destroy(gameObject, destroyWait);
    }




}
