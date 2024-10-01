using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBulletController : MonoBehaviour
{
    private Rigidbody2D rb;            
    private Vector2 direction;         
    private float speed;
    private int damage;               

    [SerializeField] private string environmentParentName = "Environment";

    public void Initialize(Vector2 _direction, float _speed, int _damage)
    {
        direction = _direction.normalized;  
        speed = _speed;
        damage = _damage;
        Debug.Log("Enemy range attack performed");
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.gravityScale = 0;
    }

    private void Start()
    {
        rb.velocity = direction * speed;
        StartCoroutine("SelfDestruct");
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag("Player")) {    
            Debug.Log("Player hit");

            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            if (playerHealth != null) {
                playerHealth.takeDamage(damage); 
                Destroy(gameObject); 
            } 
        } 

        else if (collision.transform.parent != null && collision.transform.parent.name == environmentParentName) {
            Debug.Log("Hit wall");
            Destroy(gameObject);  
        }
    }

    private IEnumerator SelfDestruct() {
        yield return new WaitForSeconds(3);
        Destroy(gameObject);
    }
}
