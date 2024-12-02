using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SpitProjectileController : AbstractProjectileController {

    private Vector2 _playerPos;
    private Vector2 _launchPos;
    private ColorStates _spitColor;
    private Color _visibleColor;
    private AbstractScriptableBossAttackStats _attackStats;
    private SpriteRenderer _spitProjSprite;
    [SerializeField] private AudioClip spitImpact;



    Boolean playerHit = false;  //check if the player has already been hit in case of multiple colliders

    //not currently needed, but save while start position is varying just in case.
   // private readonly float timeAdjust = 4.01f;  //Calculated time adjustment for projectile calculation


    //initialize the spit projectile with inputs and default yellow color
    public void Initialize(AbstractScriptableBossAttackStats attackStats, Vector2 launchPos, Vector2 playerPos) {  
        _speed = attackStats.spitSpeed;
        _damage = attackStats.spitImpactDamage;
        _attackStats = attackStats;
        _launchPos = launchPos;
        _playerPos = playerPos;
        _spitColor = ColorStates.yellow;
        _visibleColor = Color.yellow;
        _spitProjSprite = GetComponentInChildren<SpriteRenderer>();
    }

    //initialize the spit projectile with inputs including nondefault color
    public void Initialize(AbstractScriptableBossAttackStats attackStats, Vector2 launchPos, Vector2 playerPos, ColorStates spitColor) {
        Initialize(attackStats, launchPos, playerPos);
        _spitColor = spitColor;  
        switch (spitColor) {
            case ColorStates.cyan: _visibleColor = Color.cyan; break;
            case ColorStates.yellow: _visibleColor = Color.yellow; break;
            case ColorStates.magenta: _visibleColor = Color.magenta; break;
            default: _visibleColor = Color.white; break;
        }
    }

    //set initial velocity with direction to player
    protected override void Start() {
        _rb.gravityScale = _attackStats.spitGravityScale;  //NOTE - must be called before CalculateLaunchVelocity!!!
        _rb.velocity = CalculateLaunchVelocity();
        if (_rb.velocity.x < 0)
            transform.localScale = new Vector2(-transform.localScale.x, transform.localScale.y);
        if (_rb.velocity.y != 0)
            transform.eulerAngles += Vector3.forward * 45 * _rb.velocity.normalized.y * Mathf.Sign(_rb.velocity.x);
        _selfDestructTime = 10;
        _spitProjSprite.color = _visibleColor;

        StartCoroutine("SelfDestruct");    //make the spit automatically disappear after a time if hits nothing
    }

    ///handles collision
    protected override void OnTriggerEnter2D(Collider2D collision) {
        //get player's health component
        PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();

        //if hit player, do damage
        if (collision.CompareTag("Player")) {       //CURRENTLY works where gives no puddle if direct hit
            SFXManager.instance.playSoundFXClip(spitImpact, _playerPos, 1.0f);
            if (playerHealth != null  && !playerHit) {
                playerHealth.takeDamage(_damage, _spitColor); //deals yellow color-type damage
                playerHit = true;
                Destroy(gameObject); 
            } 
        }
        //if hit anything else that is not enemy
        else if (!collision.CompareTag("Enemy")) {  
            //instantiate the spit puddle
            Vector2 puddlePos = (Vector2)transform.position - _rb.velocity*Time.deltaTime; //shifts the puddle spawn a bit back to help prevent the puddle spawning in walls/ceilings/floors
            GameObject spitPuddle = Instantiate(_attackStats.spitPuddlePrefab, puddlePos, Quaternion.identity);
            SpitPuddleController puddleController = spitPuddle.GetComponent<SpitPuddleController>();
            SFXManager.instance.playSoundFXClip(spitImpact, _playerPos, 1.0f);

            //run the Initialize method for the spit puddle
            if (puddleController != null) {
                puddleController.Initialize(_attackStats.spitTickDamage, _attackStats.spitTimePerTick, _attackStats.spitDuration, _spitColor, _visibleColor);
            }
            Destroy(gameObject);
        }
    }

    //helper method to calculate initial velocity for spit projectile
    private Vector2 CalculateLaunchVelocity() {
        //use kinematics: xDist = xVelo * time  | yDist = yVelo*time - 0.5g*t^2
        float xDist = _playerPos.x - _launchPos.x;  
        float yDist = _playerPos.y - _launchPos.y;
        //calculate t - //Note - spit speed is being used as horizontal speed
        float timeToTarget = Mathf.Abs(xDist) / _speed; 
        //calculate xVelo
        float xVelo = xDist / Mathf.Abs(xDist) * _speed;  //xDist / abs(xDist) targets left or right
        //calculate yVelo: Vy = (dy + 0.5gt^2) / t
        float yVelo = (yDist + -0.5f * Physics2D.gravity.y * _rb.gravityScale * Mathf.Pow(timeToTarget, 2)) / timeToTarget;
        yVelo = Mathf.Clamp(yVelo,-2*_speed, 2*_speed); //limits angle of projectiles

        //return the launch vector
        return new Vector2(xVelo, yVelo);
    }
}