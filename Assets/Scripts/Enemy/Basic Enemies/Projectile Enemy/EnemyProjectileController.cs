using UnityEngine;

public class EnemyProjectileController : AbstractProjectileController {

    public void Initialize(Vector2 direction, float speed, int damage, ColorStates color) {
        this._direction = direction.normalized;  
        this._speed = speed;
        this._damage = damage;
        this._color = color; //given a color by enemy script since enemies can be different colors
    }

    protected override void Start() {
        base.Start();
        _personalTag = "Enemy";
        _targetTag = "Player";

        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        switch(_color) { // set projectile color to match enemy color, requires a white base projectile sprite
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
