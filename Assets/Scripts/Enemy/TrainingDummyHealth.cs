using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrainingDummyHealth : EnemyHealth
{
    [SerializeField] private GameObject dummyPrefab;
    [Tooltip("The time, in seconds, before a new training dummy replaces this one after death")]
    [SerializeField] private float respawnInterval;
    private EnemyHealthBar healthBar;
    private Vector3 startingPos;

    protected override void Start(){
        this.startingPos = this.transform.position;
        base.Start();
        sprite.enabled = true;
        this.healthBar = this.transform.GetChild(0).gameObject.GetComponent<EnemyHealthBar>();
    }
    
    public override void takeDamage(int damage) {
        base.takeDamage(damage);
        healthBar.UpdateHealth(currentHealth, maxHealth);
    }

    public override void Die(){
        Debug.Log("died");
        sprite.enabled = false;
        StartCoroutine(RespawnWait());
    }

    private IEnumerator RespawnWait() {
        yield return new WaitForSeconds(respawnInterval);
        this.healthBar.UpdateHealth(maxHealth, maxHealth); //so maxHealth doesn't have to be static for HealthBar
        Instantiate(dummyPrefab, startingPos, Quaternion.identity);
        base.Die();
    }

}
