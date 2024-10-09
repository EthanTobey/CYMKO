using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpitProjectileController : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector2 velocity;   //the speed & direction of the bomb
    private ScriptableBoss2AttackStats AttackStats;

    //initialize the spit projectile with inputs
    public void Initialize(Vector2 _velocity, ScriptableBoss2AttackStats _stats) {
        this.velocity = _velocity;
        this.AttackStats = _stats;
    }

    //initialization that happens automatically on instantiation
    private void Awake() 
    {
        rb = GetComponent<Rigidbody2D>();
        StartCoroutine("SelfDestruct");    //make the spit automatically disappear after a time if hits nothing
    }

    //set initial velocity with direction to player
    private void Start() {
        rb.velocity = velocity;
    }

    ///handles collision
    private void OnTriggerEnter2D(Collider2D collision) {
        //get player's health component
         PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();

        //if hit player, do damage
        if (collision.CompareTag("Player")) {       //CURRENTLY works where gives no puddle if direct hit
            if (playerHealth != null) {
                playerHealth.takeDamage(AttackStats.spitImpactDamage); 
                Destroy(gameObject); 
            } 
        }
        //if hit anything else that is not enemy
        else if (!collision.CompareTag("Enemy")) {  
            //instantiate the spit puddle
            GameObject spitPuddle = Instantiate(AttackStats.spitPuddlePrefab, transform.position, Quaternion.identity);
            SpitPuddleController puddleController = null; //spitPuddle.GetComponent<SpitPuddleController>();

            //run the Initialize method for the spit puddle
            if (puddleController != null) {
                //puddleController.Initialize(constructorInfo)
            }
            Destroy(gameObject);
        }
    }

    //automatically destroy the projectile if not triggered in 3 seconds
    private IEnumerator SelfDestruct() {
        yield return new WaitForSeconds(3);
        Destroy(gameObject);
    }
}