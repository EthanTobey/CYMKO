using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeEnemyBehavior : MonoBehaviour
{

    public ScriptableMeleeEnemyStats meleeStats;
    private float nextAttackTime = 0f;
    private GameObject player;
    private SpriteRenderer meleeWeapon;
    private EnemyColor color;
    private Animator animator;
    [SerializeField] private AudioClip meleeSFX;


    // Start is called before the first frame update
    void Start() {
        player = GameObject.FindWithTag("Player");
        meleeWeapon = transform.Find("MeleeWeapon").GetComponent<SpriteRenderer>();
        color = GetComponent<EnemyColor>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
       MeleeAttackPlayer();
    }

    private bool PlayerInMeleeRange()
    {
        return Vector3.Distance(transform.position, player.transform.position) <= meleeStats.AttackRange;
    }

    //do melee attack on player if in range
    private void MeleeAttackPlayer()
    {
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        //check if can melee attack player
        if (PlayerInMeleeRange() && Time.time >= nextAttackTime) {
            StartCoroutine(ShowMelee());
            animator.SetBool("IsAttacking", true);
            SFXManager.instance.playSoundFXClip(meleeSFX, new Vector2(player.transform.position.x, player.transform.position.y), 1.0f);
            if (playerHealth != null)
            {
                playerHealth.takeDamage(meleeStats.AttackDamage, color.getColor());
            }
            nextAttackTime = Time.time + meleeStats.AttackCooldown;
        }

        animator.SetBool("IsAttacking", false);
    }

    
    private IEnumerator ShowMelee() {
        Vector2 meleePos;
        meleeWeapon.enabled = true;
        while (meleeWeapon.transform.localRotation.z > 0) {
            meleePos = new Vector2(transform.position.x, transform.position.y-0.17f);
            meleeWeapon.transform.RotateAround(meleePos, transform.localScale.x*Vector3.forward, 120*Time.deltaTime*6);
            yield return null;
        }
        meleeWeapon.transform.localEulerAngles = new Vector3 (0,0,240);
        meleeWeapon.transform.localPosition = new Vector2(-0.165f, -0.075f);
        meleeWeapon.enabled = false;
    }
}
