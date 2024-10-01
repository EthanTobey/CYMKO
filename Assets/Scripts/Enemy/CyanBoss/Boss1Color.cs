using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

using static BossAI.BossNode;

namespace Boss1ColorState
{
    /// <summary>
    /// Contains attack sequences for the boss.
    /// </summary>
    public class Boss1Color : AbstractColorState {
        [SerializeField] public ScriptableBoss1AttackStats _cyanStats; //contains: damage for each attack type, ranges for the melee attacks, and power/delay for charge
        private Boss1Controller b1C;
        public float lastBiteTime;
        public float lastClawTime;

        void Start() {
            b1C = gameObject.GetComponent<Boss1Controller>(); // will allow jump attacks to override Boss1Controller gravity definitions (see player dash attack for similar functionality)
            currentColor = ColorStates.cyan; //starts as cyan (and stays there
        }

        public void bite() { // bite, circle casts rouhgly where mouth is and deals damage to player
            Vector2 bitePos = new Vector2(transform.position.x + (b1C.facingDir*_col.size.x/2 + _col.offset.x)*transform.localScale.x, transform.position.y - (_col.size.y / 4 + _col.offset.x) * transform.localScale.y);// adjusts boss position for colliders
            Vector2 dir = new Vector2(b1C.facingDir, 0);
            dir.Normalize();
            RaycastHit2D hit = Physics2D.CircleCast(bitePos, _cyanStats.biteRange, dir, 0f, _cyanStats.playerLayer);
            if(hit.collider != null) {
                PlayerHealth PlayerHealth = hit.collider.GetComponent<PlayerHealth>();
                if(PlayerHealth != null)
                    PlayerHealth.takeDamage(_cyanStats.damage[0]);
            }
            lastBiteTime = Time.time;
        }

        public void claw() {
            StartCoroutine(ClawDelay()); //initialdelay
            Vector2 clawPos = new Vector2(transform.position.x + (b1C.facingDir*_col.size.x/2 + _col.offset.x)*transform.localScale.x, transform.position.y - (_col.size.y / 4 + _col.offset.x) * transform.localScale.y);
            Vector2 dir = new Vector2(b1C.facingDir, 0);
            dir.Normalize();
            RaycastHit2D hit = Physics2D.CircleCast(clawPos, _cyanStats.clawRange, dir, 0f, _cyanStats.playerLayer);
            if(hit.collider != null) {
                PlayerHealth PlayerHealth = hit.collider.GetComponent<PlayerHealth>();
                PlayerHealth.takeDamage(_cyanStats.damage[1]);
                hit.collider.GetComponent<PlayerController>()._isDashing = true; //after essentially performing the bite attack, forces player into dash backward
                hit.collider.GetComponent<Rigidbody2D>().velocity = new Vector2(b1C.facingDir*_cyanStats.pushBack, 0f);
                StartCoroutine(StopThrow(hit.collider.GetComponent<PlayerController>()));
            }
            lastClawTime = Time.time;
        }

        private IEnumerator ClawDelay() { 
            yield return new WaitForSeconds(_cyanStats.clawDelay); //small delay before claw attack makes contact (will be telegraphed visually)
        }

        private IEnumerator StopThrow(PlayerController pC) {
            yield return new WaitForSeconds(_cyanStats.flyTime);        //wait for player to stop flying backward
            pC._isDashing = false;                     //set current dashing state to false
        }

        /// <summary>
        /// Represents the bite action performed by the boss.
        /// The attack sequence is comprised by its handling and condition.
        /// </summary>
        public class BiteAction : ActionNode {
            public BiteAction(Boss1Controller bossController) : base(boss => boss.GetComponent<BiteAction>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController) {
                bossController.GetComponent<Boss1Color>().bite();
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a bite attack.
        /// </summary>
        public class BiteCondition : ConditionNode {
            public BiteCondition(Boss1Controller bossController) : base(boss => boss.GetComponent<BiteCondition>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController) {
                return Time.time > bossController.GetComponent<Boss1Color>().lastBiteTime + 1f && bossController._distanceToPlayer <= bossController._attackStats.biteRange;
            }

        }

        /// <summary>
        /// Represents the claw action performed by the boss.
        /// </summary>
        public class ClawAction : ActionNode {
            public ClawAction(Boss1Controller bossController) : base(boss => boss.GetComponent<ClawAction>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController) {
                bossController.GetComponent<Boss1Color>().claw();
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a claw attack.
        /// </summary>
        public class ClawCondition : ConditionNode {
            public ClawCondition(Boss1Controller bossController) : base(boss => boss.GetComponent<ClawCondition>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController) {
                return Time.time > bossController.GetComponent<Boss1Color>().lastClawTime + 2.5f && bossController._distanceToPlayer <= bossController._attackStats.clawRange;
            }

        }

        /// <summary>
        /// Represents the charge action performed by the boss.
        /// </summary>
        public class ChargeAction : ActionNode
        {
            private bool _canChargeAttack = false;
            private Vector2 _chargeDir;

            public ChargeAction(Boss1Controller bossController) : base(boss => boss.GetComponent<ChargeAction>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController)
            {
                
                //StartCoroutine(ChargeDelay())
                if(_canChargeAttack) {
                    _canChargeAttack = false;
                
                    // can add trail renderer to visualize attack

                    // _chargeDir = new Vector2(boss.transform.localScale.x, 0);
                    //_bossRB.velocity = new Vector2(_chargeDir * _cyanStats.chargingPower, 0f);   
                
                }
                return true; // Implement charge attack actions here


            }

            private IEnumerator ChargeDelay() {
            //_bossRB.velocity = 0; // stop enemy from moving while charging
            //yield return new WaitForSeconds(_cyanStats.chargeDelay);        //charge up attack
            yield return new WaitForSeconds(2f);
            _canChargeAttack = true;                                            // set candChargeAttack to true after cooldown finish
        }

        
        }

        /// <summary>
        /// Condition to check if the boss can perform a charge attack.
        /// </summary>
        public class ChargeCondition : ConditionNode
        {
            public ChargeCondition(Boss1Controller bossController) : base(boss => boss.GetComponent<ChargeCondition>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController)
            {
                return true; // Implement condition for charging here
            }

        }

    }
}