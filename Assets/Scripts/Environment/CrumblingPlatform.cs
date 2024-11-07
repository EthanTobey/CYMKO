using System.Collections;
using UnityEngine;

public class CrumblingPlatform : MonoBehaviour
{

    public float crumbleWait = 0.5f;
    public float destroyWait = 1f;

    [Header("Shake Settings")]
    public float shakeIntensity = 0.1f;
    public float shakeFrequency = 0.05f;

    private bool isCrumbling = false;
    private Rigidbody2D rb;
    private Vector2 originalPosition;
    private Vector2 shakeOffset;

    // Start is called before the first frame update
    void Start()
    {

        rb = GetComponent<Rigidbody2D>();
        originalPosition = transform.position;
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isCrumbling && collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(Crumble());
        }
    }

    private IEnumerator Crumble()
    {


        isCrumbling = true;

        float elapsedTime = 0f;

        while (elapsedTime < crumbleWait)
        {
            shakeOffset = Random.insideUnitSphere * shakeIntensity;
            transform.position = originalPosition + shakeOffset;

            elapsedTime += Time.deltaTime;

            yield return new WaitForSeconds(shakeFrequency);
        }

        transform.position = originalPosition;

        rb.bodyType = RigidbodyType2D.Dynamic;


        Destroy(gameObject, destroyWait);
    }

           




    }