using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossHealth : EnemyHealth {
    
    private EnemyHealthBar _healthBar;
    private PlayerController _pC;
    private AbstractBossController _bC;
    [SerializeField] private AudioClip _bossDefeated;

    protected override void Start() {
        color = GetComponent<AbstractColorState>();
        setCurrentHealth(maxHealth);                                                         // set current health to maximum health
        alive = getCurrentHealth() > 0;                                                     // validates health value

        sprite = transform.Find("Sprite").GetComponent<SpriteRenderer>();
        this._healthBar = this.transform.GetChild(0).gameObject.GetComponent<EnemyHealthBar>();

        _pC = GameObject.Find("Player").GetComponent<PlayerController>();   //used to disable cc effects when boss dies
    }

    public override void takeDamage(int damage) {
        base.takeDamage(damage);
        Debug.Log($"Boss taking {damage} damage");
        _healthBar.UpdateHealth(currentHealth, maxHealth);
    }

    public override void Die() {
        if (GetComponent<AbstractBossController>().ControllingPlayer) // if the boss was ccing the player when it died, disable this
            _pC._isDashing = false;
        if (SFXManager.instance != null)
            SFXManager.instance.playSoundFXClip(_bossDefeated, transform, 0.7f);
        base.Die();
    }
}
