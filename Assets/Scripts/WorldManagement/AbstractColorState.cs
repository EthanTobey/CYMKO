using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbstractColorState : MonoBehaviour { // abstract class for keeping track of color state
    protected ColorStates currentColor;
    protected Rigidbody2D _rb;             //rigidbody component for movement
    protected CapsuleCollider2D _col;      //collider
    protected SpriteRenderer sprite;

    public void Awake() { //used Awake so Start can be used in derived without overriding/duplicating -- check in builds to make sure this doesn't break anything
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<CapsuleCollider2D>();
        sprite = transform.Find("Sprite").GetComponent<SpriteRenderer>(); //this assumes all sprite renderers exist in a sprite child object (so we should make them that way, or override this)
    }
    public ColorStates getColor() {
        return currentColor;
    }
    public virtual void colorShift(ColorStates newColor) { //will be overridden by pretty much every inheritor to specify sprite transitions
        currentColor = newColor;
    }
    public bool canAttack(ColorStates opponentColor) { //function checks entity's current color state against the opponent they are facing's
        return currentColor != opponentColor; //true if entity has a different color
    }
    public bool isInvincibleAgainst(ColorStates opponentColor) { //checks current color of opponent against current entity's
        return currentColor == opponentColor; //true if entity has the same color
    }
}