using System;
using System.Collections;
using UnityEngine;

public class SpitProjectileController : AbstractProjectileController {

    Vector2 _playerPos;
    Vector2 _headPos;
    private float _spitGravScale;
    private GameObject _spitPuddlePrefab;
    private int _spitTickDamage;
    private int _spitTimePerTick;
    private float _spitDuration;


    Boolean playerHit = false;  //check if the player has already been hit in case of multiple colliders

    //not currently needed, but save while start position is varying just in case.
   // private readonly float timeAdjust = 4.01f;  //Calculated time adjustment for projectile calculation


    //initialize the spit projectile with inputs
    public void Initialize(float speed, int damage, Vector2 playerPos, Vector2 headPos, float spitGravScale, GameObject spitPuddlePrefab, int spitTickDamage, int spitTimePerTick, float spitDuration) {  //pass in speed, damage, spitGravScale, spitPuddlePrefab, spitTickDamage, spitTimePerTick, spitDuration
        _speed = speed;
        _damage = damage;
        _playerPos = playerPos;
        _headPos = headPos;
        _spitGravScale = spitGravScale;
        _spitPuddlePrefab = spitPuddlePrefab;
        _spitTickDamage = spitTickDamage;
        _spitTimePerTick = spitTimePerTick;
        _spitDuration = spitDuration;
    }

    //set initial velocity with direction to player
    protected override void Start() {
        _rb.gravityScale = _spitGravScale;  //NOTE - must be called before CalculateLaunchVelocity!!!
        _rb.velocity = CalculateLaunchVelocity();
        _selfDestructTime = 10;
        StartCoroutine("SelfDestruct");    //make the spit automatically disappear after a time if hits nothing
    }

    ///handles collision
    protected override void OnTriggerEnter2D(Collider2D collision) {
        //get player's health component
        PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();

        //if hit player, do damage
        if (collision.CompareTag("Player")) {       //CURRENTLY works where gives no puddle if direct hit
            if (playerHealth != null  && !playerHit) {
                playerHealth.takeDamage(_damage, ColorStates.yellow); //deals yellow color-type damage
                playerHit = true;
                Destroy(gameObject); 
            } 
        }
        //if hit anything else that is not enemy
        else if (!collision.CompareTag("Enemy")) {  
            //instantiate the spit puddle
            GameObject spitPuddle = Instantiate(_spitPuddlePrefab, transform.position, Quaternion.identity);
            SpitPuddleController puddleController = spitPuddle.GetComponent<SpitPuddleController>();

            //run the Initialize method for the spit puddle
            if (puddleController != null) {
                puddleController.Initialize(_spitTickDamage, _spitTimePerTick, _spitDuration);
            }
            Destroy(gameObject);
        }
    }

    //helper method to calculate initial velocity for spit projectile
    private Vector2 CalculateLaunchVelocity() {
        //use kinematics: xDist = xVelo * time  | yDist = yVelo*time - 0.5g*t^2
        float xDist = _playerPos.x - _headPos.x;  
        float yDist = _playerPos.y - _headPos.y;
        //calculate t - //Note - spit speed is being used as horizontal speed
        float timeToTarget = Mathf.Abs(xDist) / _speed; 
        //calculate xVelo
        float xVelo = xDist / Mathf.Abs(xDist) * _speed;  //xDist / abs(xDist) targets left or right
        //calculate yVelo: Vy = (dy + 0.5gt^2) / t
        float yVelo = (yDist + -0.5f * Physics2D.gravity.y * _rb.gravityScale * Mathf.Pow(timeToTarget, 2)) / timeToTarget;

        //return the launch vector
        return new Vector2(xVelo, yVelo);
    }
}