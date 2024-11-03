using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrumblingPlatform : MonoBehaviour
{

    public float crumbleWait = 2f;
    public float destroyWait = 1f;
    
    private bool isCrumbling;
    private Rigidbody2D rb;
    
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
   

     private void OnCollisionEnter2D(Collision2D collision) {
        if(!isCrumbling && collision.gameObject.CompareTag("Player")) {
            StartCoroutine(Crumble());
        }
    }

    private IEnumerator Crumble() {
        isCrumbling = true;
        yield return new WaitForSeconds(crumbleWait);
        rb.bodyType = RigidbodyType2D.Dynamic;
        Destroy(gameObject, destroyWait);
    }

    
  
}
