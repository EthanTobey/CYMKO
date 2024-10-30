using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RainProjectileController : EnemyProjectileController {

// Start is called before the first frame update
    protected override void Start() {
        _rb.gravityScale = 1;
        _rb.velocity = _direction * _speed;
        _selfDestructTime = 8;
        StartCoroutine("SelfDestruct");
        _personalTag = "Enemy";
        _targetTag = "Player";

        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        switch (_color) { // set projectile color to match enemy color, requires a white base projectile sprite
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
