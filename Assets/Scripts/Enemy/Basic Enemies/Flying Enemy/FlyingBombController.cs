using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//not derived from abstractprojectile because, while ostensibly very similar, it's different enough to override pretty much every method
public class FlyingBombController : MonoBehaviour { 
    private Rigidbody2D _rb;
    private float _speed;   //the speed of the bomb
    private float _duration; // duration before explosion
    private int _damage;
    private float _explosionRadius;
    private ColorStates _color;
    private float _gravityScale;  //used only for lobbed mode
    private Vector2 _playerPos;  //used only for lobbed mode
    private Vector2 _launchPos;  //used only for lobbed mode

    //tracks if the player has already been hit so that bomb can't damage twice
    private bool playerHit = false;
    private SpriteRenderer explosionSprite;

    [SerializeField] private AudioClip boss3BombDrop, boss3BombExplosion, boss3BombCrack;


    //initialize the bomb in basic state (drop straight down)
    public void InitializeDroppedBomb(float speed, int damage, float radius, ColorStates color, float duration)  {
        //SFXManager.instance.playSoundFXClip(boss3BombDrop, _launchPos, 1.0f);
        _speed = speed;
        _damage = damage;
        _explosionRadius = radius;
        _duration = duration;
        _color = color;

        //start moving down
        _rb.velocity = Vector2.down * _speed;  //make the bomb move down
    } 

    //initialize the bomb in lobbed state - shoots as projectile - TODO - should probably just make this a child class of FlyingBombController - deal with later
    public void InitializeLobbedBomb(ScriptableBoss4AttackStats attackStats, Vector2 launchPos, Vector2 playerPos, ColorStates color) {
        _speed = attackStats.bombFlySpeed;
        _damage = attackStats.bombDamage;
        _explosionRadius = attackStats.bombExplosionRadius;
        _duration = attackStats.bombDuration;
        _gravityScale = attackStats.bombGravityScale;
        _launchPos = launchPos;
        _playerPos = playerPos;
        _color = color;

        LobBomb();

    }

    //initialization that happens automatically on instantiation
    private void Awake() {
        _rb = GetComponent<Rigidbody2D>();
        explosionSprite = transform.Find("Explosion").gameObject.GetComponent<SpriteRenderer>();  //get the explosionSprite
        explosionSprite.enabled = false;  //make sure the explosion starts hidden
    }

    //set initial velocity, bomb lifecycle
    private void Start() {
        //rb.velocity = Vector2.down * _speed;  //make the bomb move down

        Color visualColor = Color.white;
        switch (_color) {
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
        //scale explosion sprite by explosion radius
        explosionSprite.transform.localScale = explosionSprite.transform.localScale * _explosionRadius;

        StartCoroutine(SelfDestruct());    //make the bomb automatically explode after a time if hits nothing
    }

    //handles collision
    private void OnTriggerEnter2D(Collider2D collision) {
        //if hit anything other than enemy - currently coded to pass through other enemies
        if (!collision.CompareTag("Enemy")) {
            Explode();
        }
    }

    //moves bomb for lob instead of default drop
    private void LobBomb() {
        _rb.gravityScale = _gravityScale;
        _rb.velocity = CalculateLaunchVelocity();
    }

    //calculates velocity to launch lobbed bomb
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

        //return the launch vector
        return new Vector2(xVelo, yVelo);
    }

    //makes bomb explode - note to deal damage, player must have "Player" tag
    private void Explode() {
        
        //collect all colliders in AOE radius
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, _explosionRadius);

        //for each collider, check if it is the player
        foreach (Collider2D collider in colliders) {
            if (collider.CompareTag("Player") && !playerHit) {  //if hit player
                PlayerHealth playerHealth = collider.GetComponent<PlayerHealth>();  //get player's health
                if (playerHealth != null) {
                    playerHealth.takeDamage(_damage, _color);   //damage the player with color check
                    playerHit = true;
                }
            }
        }

        //show explosion and despawn the bomb object
        StartCoroutine(ShowExplosion());
        
    }

    //coroutine to show explosion sprite for a moment & then despawn bomb
    protected IEnumerator ShowExplosion() {
       
        _rb.velocity = Vector2.zero;
        _rb.gravityScale = 0;  //make sure doesn't fall through floor
        if(!playerHit)
            yield return new WaitForSeconds(_duration); //only delays if player not hit directly

        explosionSprite.enabled = true;  //show the explosion
        SFXManager.instance.playSoundFXClip(boss3BombExplosion, _launchPos, 1.0f);
        yield return new WaitForSeconds(0.15f);
        Destroy(gameObject);  //despawn the bomb
    }

    //make the bomb automatically explode if hits nothing
    private IEnumerator SelfDestruct() {
        yield return new WaitForSeconds(3f); //self-destruction allows for 3 second freefall time, Explode() will add a duration wait if player not hit anyway
        Explode();
    }
}