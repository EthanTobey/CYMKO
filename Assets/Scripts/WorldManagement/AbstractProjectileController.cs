using System;
using System.Collections;
using UnityEngine;

public abstract class AbstractProjectileController : MonoBehaviour {
    protected Rigidbody2D _rb;
    protected Vector2 _direction;
    protected float _speed;
    protected int _damage;
    protected float _selfDestructTime;
    protected string _targetTag;
    protected string _personalTag;
    protected ColorStates _color;

    [Tooltip("The name of the layer for the non-background environment (i.e. walls)")]
    private LayerMask obstacleLayer;

    public void Initialize(Vector2 direction, float speed, int damage) { //given the relevant stats by the script that summons the projectile
        this._direction = direction.normalized; 
        this._speed = speed;
        this._damage = damage;
    }
    private void Awake() {
        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 0;
        obstacleLayer = LayerMask.NameToLayer("Viewable"); //THIS MUST BE UPDATED IF LAYER NAMES ARE CHANGED
    }

    protected virtual void Start() {
        _rb.velocity = _direction * _speed;
        if(_direction.x < 0)
            transform.localScale = new Vector2(-transform.localScale.x, transform.localScale.y);
        if (_direction.y != 0)
            transform.eulerAngles += Vector3.forward * 90*_direction.y*Mathf.Sign(_direction.x);
        _selfDestructTime = 3;
        StartCoroutine("SelfDestruct");
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag(_targetTag)) { //if the projectile hits its target
            AbstractHealth opponentHealth = collision.GetComponent<AbstractHealth>(); //this can pull both Player and Enemy health since they are derived classes
            if (opponentHealth != null) {
                opponentHealth.takeDamage(_damage, _color); //projectiles deal color damage
                Destroy(gameObject);
            }
        } else if (!collision.CompareTag(_personalTag) && collision.gameObject.layer == obstacleLayer) { //If colliding with part of the level map, it is destroyed (cannot pass thru walls)
            Destroy(gameObject);
        }
    }

    protected IEnumerator SelfDestruct() {
        yield return new WaitForSeconds(_selfDestructTime);
        Destroy(gameObject);
    }
}
