using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LootableHealth : EnemyHealth {

    [SerializeField] ScriptableBasicEnemyStats _stats;

    public override void Die() { this.alive = false; DropLoot(); Destroy(gameObject); }

    private void DropLoot() { 
        if (Random.Range(0,3) == 1) { // 1 in 3 chance, for more complex percentages, use Random.value < 0.x for x percentage
            Instantiate(_stats.healthPackPrefab, transform.position, Quaternion.identity);
        }
    }
}
