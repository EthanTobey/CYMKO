using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyingBombController : MonoBehaviour
{
    private Rigidbody2D rb;
    private float speed;   //the speed of the bomb
    private int damage;
    private float explosionRadius;

    //tracks if the player has already been hit so that bomb can't damage twice
    private bool playerHit = false;

    private SpriteRenderer explosionSprite;

    //initialize the bomb with inputs
    public void Initialize(float _speed, int _damage, float _radius) 
    {
        speed = _speed;
        damage = _damage;
        explosionRadius = _radius;
    } 

    //initialization that happens automatically on instantiation
    private void Awake() 
    {
        rb = GetComponent<Rigidbody2D>();
        explosionSprite = transform.Find("Explosion").gameObject.GetComponent<SpriteRenderer>();  //get the explosionSprite
        explosionSprite.enabled = false;  //make sure the explosion starts hidden
    }

    //set initial velocity, bomb lifecycle
    private void Start() 
    {
        rb.velocity = Vector2.down * speed;  //make the bomb move down
        StartCoroutine("SelfDestruct");    //make the bomb automatically explode after a time if hits nothing
    }

    //handles collision
    private void OnTriggerEnter2D(Collider2D collision) 
    {
        //if hit anything other than enemy - currently coded to pass through other enemies
        if (!collision.CompareTag("Enemy")) {
            Debug.Log("Bomb collided");
            Explode();
        }
    }

    //makes bomb explode - note to deal damage, player must have "Player" tag
    private void Explode()
    {
        //collect all colliders in AOE radius
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, explosionRadius);

        //for each collider, check if it is the player
        foreach (Collider2D collider in colliders) {
            if (collider.CompareTag("Player") && !playerHit) {  //if hit player
                PlayerHealth playerHealth = collider.GetComponent<PlayerHealth>();  //get player's health
                if (playerHealth != null) {
                    playerHealth.takeDamage(damage);   //damage the player
                    playerHit = true;
                }
            }
        }

        //show explosion and despawn the bomb object
        StartCoroutine(ShowExplosion());        
    }

    //coroutine to show explosion sprite for a moment & then despawn bomb
    private IEnumerator ShowExplosion() {
        explosionSprite.enabled = true;  //show the explosion
        rb.velocity = Vector2.zero;
        Debug.Log("Showed explosion");
        yield return new WaitForSeconds(0.15f);
        Destroy(gameObject);  //despawn the bomb
    }

    //make the bomb automatically explorde if hits nothing
    private IEnumerator SelfDestruct() {
        yield return new WaitForSeconds(3);
        Explode();
    }
}