using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss1Color : MonoBehaviour, IColorState {
    private ColorStates currentColor;
    [SerializeField] public ScriptableBoss1AttackStats _cyanStats;
    private Rigidbody2D _rb;                                //rigidbody component for movement
    private CapsuleCollider2D _col;                         //collider
    private Boss1Controller b1C;
    private SpriteRenderer sprite;

    void Start() {
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<CapsuleCollider2D>();
        b1C = GetComponent<Boss1Controller>(); // will allow jump attacks to override Boss1Controller gravity definitions (see player dash attack for similar functionality)
        sprite = gameObject.transform.GetChild(0).GetComponent<SpriteRenderer>(); //this assumes the same design as player where Sprite is a child object

        currentColor = ColorStates.cyan;
    }
    public ColorStates getColor() {
        return currentColor;
    }
    public void colorShift(ColorStates bossColor) {
        currentColor = bossColor; // not used for cyan boss which only has one color state (there is no color less than cyan)
        // theoretical sprite changes for other bosses
    }
    public bool canAttack(ColorStates playerColor) { //function checks boss's current color state against player
        return currentColor != playerColor; // for cyan this will always be true since player only has greyscale state, and will never be immune to a cyan attack
    }
    public bool isInvincibleAgainst(ColorStates playerColor) { //checks current color of player against boss
        return currentColor == playerColor; // for cyan this will always be false since player only has a greyscale attack, and will never use a cyan attack
    }
}
