using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpitPuddleController : MonoBehaviour
{
    private Rigidbody2D rb;
    private BoxCollider2D physColider;   //note there are two colliders. This one prevents it from falling through floor
    private int _spitTickDamage;
    private int _spitTimePerTick;
    private float _spitDuration;
    private ColorStates _puddleColor;
    private Color _visibleColor;
    private SpriteRenderer _puddleSprite;
    private Boolean playerInPuddle = false;   //whether the player is currently in puddle


    //initialize the spit puddle with inputs
    public void Initialize(int spitTickDamage, int spitTimePerTick, float spitDuration, ColorStates puddleColor, Color visibleColor) {  //pass in spitTickDamage, spitTimePerTick, spitDuration
        _spitTickDamage = spitTickDamage;
        _spitTimePerTick = spitTimePerTick;
        _spitDuration = spitDuration;
        _puddleSprite = GetComponentInChildren<SpriteRenderer>();
        _puddleColor = puddleColor;
        _visibleColor = visibleColor;
    }
    

    //initialization that happens automatically on instantiation
    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
        physColider = GetComponent<BoxCollider2D>();   
    }

    private void Start() {
        //rb.velocity = Vector2.down * 5;  //make sure puddle moves down
        IgnorePlayerCollision();
        StartCoroutine("Disappear");   //must be in start so that all fields are initialized first
        _puddleSprite.color = _visibleColor;
    }

    //check if player is stepping in puddle
    private void OnTriggerEnter2D(Collider2D enteringObject) {
        //check if is the player is the collision object
        if (enteringObject.CompareTag("Player")) {
            PlayerHealth playerHealth = enteringObject.GetComponent<PlayerHealth>();
            if (playerHealth != null && !playerInPuddle) {   //make sure not double trigerring on two colliders
                playerInPuddle = true; //player is currently in the puddle
                StartCoroutine(DealPuddleDamage(playerHealth));
            }
        }
    }

    //check if player is leaving puddle
    private void OnTriggerExit2D(Collider2D exitingObject) {
        //check if player is the leaving object
        if (exitingObject.CompareTag("Player")) {
            playerInPuddle = false;
        }
    }

    //set to let player pass through
    private void IgnorePlayerCollision() {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Collider2D playerCollider = player.GetComponent<Collider2D>();
        if (playerCollider != null) {
            Physics2D.IgnoreCollision(physColider, playerCollider, true);
        }
    }

    //coroutine to deal DOT to player while in puddle
    private IEnumerator DealPuddleDamage(PlayerHealth playerHealth) {
        //deal damage as long as player is still in puddle
        while (playerInPuddle) {
            playerHealth.takeDamage(_spitTickDamage, _puddleColor);
            yield return new WaitForSeconds(_spitTimePerTick);  //wait tick time before dealing damage again
        }
    }

    private IEnumerator Disappear() {
        yield return new WaitForSeconds(_spitDuration);
        Destroy(gameObject);
    }
}