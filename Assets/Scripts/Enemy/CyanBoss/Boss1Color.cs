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
        void Start() {
            currentColor = ColorStates.cyan; //defines boss as cyan
        }

        /// <summary>
        /// Represents the bite action performed by the boss.
        /// The attack sequence is comprised by its handling and condition.
        /// </summary>
        public class BiteAction : ActionNode {
            public BiteAction(Boss1Controller bossController) : base(boss => boss.GetComponent<BiteAction>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController) {
                RaycastHit2D hit = Physics2D.CircleCast(bossController.BossPosition, bossController.AttackStats.biteRange, bossController.Facing, 0f, bossController.AttackStats.viewableLayer);
                if(hit.collider != null && hit.collider.tag == "Player") {
                    PlayerHealth PlayerHealth = hit.collider.GetComponent<PlayerHealth>();
                    if(PlayerHealth != null)
                        PlayerHealth.takeDamage(bossController.AttackStats.damage[0]);
                }
                bossController.LastBiteTime = Time.time;
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a bite attack.
        /// </summary>
        public class BiteCondition : ConditionNode {
            public BiteCondition(Boss1Controller bossController) : base(boss => boss.GetComponent<BiteCondition>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController) {
                return Time.time > bossController.LastBiteTime + 1f && bossController.DistanceToPlayer <= bossController.AttackStats.biteRange;
            }

        }

        /// <summary>
        /// Represents the claw action performed by the boss.
        /// </summary>
        public class ClawAction : ActionNode {
            public ClawAction(Boss1Controller bossController) : base(boss => boss.GetComponent<ClawAction>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController) {
                bossController.GetComponent<Boss1Color>().ClawDelay(bossController.AttackStats.clawDelay); //initial delay
                RaycastHit2D hit = Physics2D.CircleCast(bossController.BossPosition, bossController.AttackStats.clawRange, bossController.Facing, 0f, bossController.AttackStats.viewableLayer);
                if(hit.collider != null && hit.collider.tag == "Player") {
                    PlayerHealth PlayerHealth = hit.collider.GetComponent<PlayerHealth>();
                    PlayerHealth.takeDamage(bossController.AttackStats.damage[1]);
                    hit.collider.GetComponent<PlayerController>()._isDashing = true; //after essentially performing the bite attack, forces player into dash backward
                    hit.collider.GetComponent<Rigidbody2D>().velocity = new Vector2(bossController.Facing.x*bossController.AttackStats.pushBack, 0f);
                    bossController.GetComponent<Boss1Color>().StopThrow(hit.collider.GetComponent<PlayerController>(), bossController.AttackStats.flyTime);
                }
                bossController.LastClawTime = Time.time;
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a claw attack.
        /// </summary>
        public class ClawCondition : ConditionNode {
            public ClawCondition(Boss1Controller bossController) : base(boss => boss.GetComponent<ClawCondition>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController) {
                return Time.time > bossController.LastClawTime + 2.5f && bossController.DistanceToPlayer <= bossController.AttackStats.clawRange;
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


        public void ClawDelay(float delay)
        {
            StartCoroutine(CDelay(delay));
        }

        public void StopThrow(PlayerController pC, float flyTime)
        {
            StartCoroutine(SThrow(pC, flyTime));
        }
        private IEnumerator CDelay(float delay)
        {
            yield return new WaitForSeconds(delay); //small delay before claw attack makes contact (will be telegraphed visually)
        }

        private IEnumerator SThrow(PlayerController pC, float flyTime)
        {
            yield return new WaitForSeconds(flyTime);        //wait for player to stop flying backward
            pC._isDashing = false;                     //set current dashing state to false
        }

    }
}