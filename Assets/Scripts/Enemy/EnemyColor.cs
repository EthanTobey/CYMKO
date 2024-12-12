using UnityEngine;
using UnityEngine.U2D.Animation;

public class EnemyColor : AbstractColorState {

    private SpriteLibrary _spriteLib;
    [Tooltip("An array of the different color sprite libraries for the enemy in order: white, cyan, yellow, magenta")]
    [SerializeField] private SpriteLibraryAsset[] spriteLibraries = new SpriteLibraryAsset[4];

    protected override void Awake() { //overrides base case to get correct spriteLib and set a random color
        _rb = GetComponent<Rigidbody2D>();
        _col = GetComponent<CapsuleCollider2D>();
        _spriteLib = GetComponent<SpriteLibrary>(); //enemies have SpriteRenderers attached to main gameobject

        //assigns a random color from those available in the game world, including white/colorless
        if(currentColor == ColorStates.white) //default
            currentColor = (ColorStates)Random.Range(0, 3); //up to yellow randomly

        _spriteLib.spriteLibraryAsset = spriteLibraries[(int)currentColor]; // sets enemy spriteLib color to match their color state

    }
    public override void colorShift(ColorStates newColor) {
        base.colorShift(newColor);
        _spriteLib.spriteLibraryAsset = spriteLibraries[(int)currentColor]; // sets enemy spriteLib color to match their color state
    }

}
