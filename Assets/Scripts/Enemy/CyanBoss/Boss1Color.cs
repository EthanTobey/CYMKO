using System;
using System.Collections;
using UnityEngine;

using static Boss1AI.Boss1Node;

namespace Boss1ColorState
{
    /// <summary>
    /// Contains attack sequences for the boss.
    /// </summary>
    public class Boss1Color : AbstractColorState {
        void Start() {
            currentColor = ColorStates.cyan; //defines boss as cyan
        }

        //temporary cheat kill for boss
        void Update() {
            if (Input.GetKeyDown(KeyCode.Y))      //changed to Y
                GetComponent<EnemyHealth>().takeDamage(20);
        }

        /// <summary>
        /// Represents the bite action performed by the boss.
        /// The attack sequence is comprised by its handling and condition.
        /// </summary>
        public class BiteAction : ActionNode {
            public BiteAction(Boss1Controller bossController) : base(boss => boss.GetComponent<BiteAction>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController) {
                Debug.Log("Bite");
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
                Debug.Log("Claw");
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
          
            private Vector2 _chargeDir;

            public ChargeAction(Boss1Controller bossController) : base(boss => boss.GetComponent<ChargeAction>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController)
            {
                Debug.Log("Charging");
                
                bossController.GetComponent<Boss1Color>().ExecuteCharge(bossController.AttackStats.chargeDelay, bossController);

                    bossController.GetComponent<Boss1Color>().StopCharge(bossController.AttackStats.chargeAttackDuration, bossController);
                    bossController.LastChargeTime = Time.time;
                return true; // Implement charge attack actions here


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
                 return Time.time > bossController.LastChargeTime + 10f && bossController.DistanceToPlayer <= bossController.AttackStats.chargeRange;
              
            }

        }

        /// <summary>
        /// Represents the pursuit action for the boss whenever an attack cannot be completed.
        /// </summary>
        public class PursuitAction : ActionNode {
            public PursuitAction(Boss1Controller bossController) : base(boss => boss.GetComponent<PursuitAction>().Execute(bossController)) {}

            /// <summary>
            /// This Execute override will move the boss in the direction of the player's relative horizontal position.
            /// </summary>
            /// <param name="bossController">Reference to the boss' controller script.</param>
            /// <returns>True if boss successfully completes its pursuit action; false otherwise.</returns>
            public override bool Execute(Boss1Controller bossController) 
            {
                // boss 2D position + relative horizontal position of the player
                Vector2 bossPosition = bossController.BossPosition;
                Vector2 horizontalPlayerPosition = new Vector2(bossController.PlayerPosition.x, bossController.BossPosition.y);

                // calculates a new position for the boss and applies a vector to the RB
                Vector2 updatedPosition = Vector2.MoveTowards(bossPosition, horizontalPlayerPosition, bossController.AttackStats.pursuitSpeed * Time.deltaTime);
                Vector2 direction = (updatedPosition - bossPosition).normalized;
                bossController.BossRB.velocity = direction * bossController.AttackStats.pursuitSpeed;

                // flips the boss to face the player
                bossController.BossSprite.flipX = direction.x > 0;
                if(direction.x > 0)
                    bossController.Facing = -bossController.Facing;
                
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can pursue the player.
        /// </summary>
        public class PursuitCondition : ConditionNode {
            public PursuitCondition(Boss1Controller bossController) : base(boss => boss.GetComponent<PursuitCondition>().Execute(bossController)) {}

            /// <summary>
            /// Returns true as a fall-through case.
            /// </summary>
            /// <param name="bossController">Reference to the boss' controller script.</param>
            /// <returns></returns>
            public override bool Execute(Boss1Controller bossController) 
            {
                return bossController.isCharging == false;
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

     

        public void ExecuteCharge(float delay, Boss1Controller bossController) {
            
           
            StartCoroutine(ChaDelay(delay, bossController));
            
        }
        public void StopCharge(float duration, Boss1Controller bossController) {
            StartCoroutine(SCharge(duration, bossController));
        }

        private IEnumerator ChaDelay(float delay, Boss1Controller bossController) {
            bossController.isCharging = true;
            bossController.BossRB.velocity = Vector2.zero;
            yield return new WaitForSeconds(delay);
           
            bossController.BossRB.velocity = bossController.Facing * bossController.AttackStats.chargingPower;
            Debug.Log("Charge");
            
        }

        private IEnumerator SCharge(float duration, Boss1Controller bossController) {
            
            yield return new WaitForSeconds(duration);
            bossController.isCharging = false;
            bossController.BossRB.velocity = Vector2.zero;
        }

    }
}