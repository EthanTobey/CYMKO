using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpitProjectileController : MonoBehaviour
{
    private Rigidbody2D rb;
    private Boss2Controller bossController;
    Boolean playerHit = false;  //check if the player has already been hit in case of multiple colliders

    //not currently needed, but save while start position is varying just in case.
   // private readonly float timeAdjust = 4.01f;  //Calculated time adjustment for projectile calculation


    //initialize the spit projectile with inputs
    public void Initialize(Boss2Controller _bossController) {
        this.bossController = _bossController;
    }

    //initialization that happens automatically on instantiation
    private void Awake() 
    {
        rb = GetComponent<Rigidbody2D>(); 
        StartCoroutine("SelfDestruct");    //make the spit automatically disappear after a time if hits nothing
    }

    //set initial velocity with direction to player
    private void Start() {
        rb.velocity = CalculateLaunchVelocity(); 
    }

    ///handles collision
    private void OnTriggerEnter2D(Collider2D collision) {
        //get player's health component
         PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();

        //if hit player, do damage
        if (collision.CompareTag("Player")) {       //CURRENTLY works where gives no puddle if direct hit
            if (playerHealth != null  && !playerHit) {
                playerHealth.takeDamage(bossController.AttackStats.spitImpactDamage);
                playerHit = true;
                Destroy(gameObject); 
            } 
        }
        //if hit anything else that is not enemy
        else if (!collision.CompareTag("Enemy")) {  
            //instantiate the spit puddle
            GameObject spitPuddle = Instantiate(bossController.AttackStats.spitPuddlePrefab, transform.position, Quaternion.identity);
            SpitPuddleController puddleController = spitPuddle.GetComponent<SpitPuddleController>();

            //run the Initialize method for the spit puddle
            if (puddleController != null) {
                puddleController.Initialize(bossController.AttackStats);
            }
            Destroy(gameObject);
        }
    }

    //helper method to calculate initial velocity for spit projectile
    private Vector2 CalculateLaunchVelocity() {
        //use kinematics: xDist = xVelo * time  | yDist = yVelo*time - 0.5g*t^2
        float xDist = bossController.PlayerPosition.x - bossController.HeadPosition.x;  
        float yDist = bossController.PlayerPosition.y - bossController.HeadPosition.y;
        //calculate t - //Note - spit speed is being used as horizontal speed
        float timeToTarget = Mathf.Abs(xDist) / bossController.AttackStats.spitSpeed;  
        //calculate xVelo
        float xVelo = xDist / Mathf.Abs(xDist) * bossController.AttackStats.spitSpeed;  //xDist / abs(xDist) targets left or right
        //calculate yVelo: Vy = (dy + 0.5gt^2) / t
        float yVelo = (yDist + -0.5f * Physics2D.gravity.y * rb.gravityScale * Mathf.Pow(timeToTarget, 2)) / timeToTarget;

        //return the launch vector
        return new Vector2(xVelo, yVelo);
    }

    //automatically destroy the projectile if not triggered in 3 seconds
    private IEnumerator SelfDestruct() {
        yield return new WaitForSeconds(10);
        Destroy(gameObject);
    }
}