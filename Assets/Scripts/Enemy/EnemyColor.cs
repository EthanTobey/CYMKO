using UnityEngine;

public class EnemyColor : AbstractColorState {

    protected override void Awake() { //overrides base case to get correct sprite and set a random color
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<CapsuleCollider2D>();
        sprite = GetComponent<SpriteRenderer>(); //enemies have SpriteRenderers attached to main gameobject

        //assigns a random color from those available in the game world, including white/colorless
        currentColor = (ColorStates)Random.Range(0, StaticGameState.colorsUnlocked+1); //we can change this if we want more control over colors

        switch(currentColor) { // sets enemy sprite color to match their color state, requires a white base sprite
            case ColorStates.cyan:
                sprite.color = Color.cyan;
                break;
            case ColorStates.yellow:
                sprite.color = Color.yellow;
                break;
            case ColorStates.magenta:
                sprite.color = Color.magenta;
                break;
            default:
                sprite.color = Color.white;
                break;
        }
    }

}
