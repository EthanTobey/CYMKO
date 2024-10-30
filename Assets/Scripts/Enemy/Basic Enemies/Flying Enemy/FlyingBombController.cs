using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//not derived from abstractprojectile because, while ostensibly very similar, it's different enough to override pretty much every method
public class FlyingBombController : MonoBehaviour { 
    private Rigidbody2D rb;
    private float speed;   //the speed of the bomb
    private float duration; // duration before explosion
    private int damage;
    private float explosionRadius;
    private ColorStates color;

    //tracks if the player has already been hit so that bomb can't damage twice
    private bool playerHit = false;

    private SpriteRenderer explosionSprite;

    //initialize the bomb with inputs
    public void Initialize(float _speed, int _damage, float _radius, ColorStates _color, float _duration)  {
        speed = _speed;
        damage = _damage;
        explosionRadius = _radius;
        color = _color;
        duration = _duration;
    } 

    //initialization that happens automatically on instantiation
    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
        explosionSprite = transform.Find("Explosion").gameObject.GetComponent<SpriteRenderer>();  //get the explosionSprite
        explosionSprite.enabled = false;  //make sure the explosion starts hidden
    }

    //set initial velocity, bomb lifecycle
    private void Start() {
        rb.velocity = Vector2.down * speed;  //make the bomb move down
        Color visualColor = Color.white;
        switch (color) {
            case ColorStates.cyan: 
                visualColor = Color.cyan; 
                break;
            case ColorStates.yellow:
                visualColor = Color.yellow;
                break;
            case ColorStates.magenta:
                visualColor = Color.magenta;
                break;
        }
        GetComponent<SpriteRenderer>().color = visualColor*0.88f; //slightly dimmer pre-explosion
        explosionSprite.color = visualColor;
        StartCoroutine(SelfDestruct());    //make the bomb automatically explode after a time if hits nothing
    }

    //handles collision
    private void OnTriggerEnter2D(Collider2D collision) {
        //if hit anything other than enemy - currently coded to pass through other enemies
        if (!collision.CompareTag("Enemy")) {
            Explode();
        }
    }

    //makes bomb explode - note to deal damage, player must have "Player" tag
    private void Explode() {
        
        //collect all colliders in AOE radius
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, explosionRadius);

        //for each collider, check if it is the player
        foreach (Collider2D collider in colliders) {
            if (collider.CompareTag("Player") && !playerHit) {  //if hit player
                PlayerHealth playerHealth = collider.GetComponent<PlayerHealth>();  //get player's health
                if (playerHealth != null) {
                    playerHealth.takeDamage(damage, color);   //damage the player with color check
                    playerHit = true;
                }
            }
        }

        //show explosion and despawn the bomb object
        StartCoroutine(ShowExplosion());        
    }

    //coroutine to show explosion sprite for a moment & then despawn bomb
    protected IEnumerator ShowExplosion() {
       
        rb.velocity = Vector2.zero;
        if(!playerHit)
            yield return new WaitForSeconds(duration); //only delays if player not hit directly
        explosionSprite.enabled = true;  //show the explosion
        yield return new WaitForSeconds(0.15f);
        Destroy(gameObject);  //despawn the bomb
    }

    //make the bomb automatically explode if hits nothing
    private IEnumerator SelfDestruct() {
        yield return new WaitForSeconds(3f); //self-destruction allows for 3 second freefall time, Explode() will add a duration wait if player not hit anyway
        Explode();
    }
}