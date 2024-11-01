using UnityEngine;

public class EnemyColor : AbstractColorState {

    [Tooltip("An array of the different color sprite for the enemy in order: white, cyan, yellow, magenta")]
    [SerializeField] private Sprite[] sprites = new Sprite[4];
    protected override void Awake() { //overrides base case to get correct sprite and set a random color
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<CapsuleCollider2D>();
        sprite = GetComponent<SpriteRenderer>(); //enemies have SpriteRenderers attached to main gameobject

        //assigns a random color from those available in the game world, including white/colorless
        currentColor = (ColorStates)Random.Range(0, StaticGameState.colorsUnlocked+1); //we can change this if we want more control over colors

        sprite.sprite = sprites[(int)currentColor]; // sets enemy sprite color to match their color state

    }

}
