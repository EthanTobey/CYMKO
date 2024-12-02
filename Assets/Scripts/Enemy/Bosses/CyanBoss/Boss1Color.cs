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
        [SerializeField] private AudioClip boss1Bite, boss1Dash, boss1Crash, boss1Slam;



        private bool assessingOnBackCoroutine = false;  //avoid calling coroutine more than once at same time
        void Start() {
            currentColor = ColorStates.cyan; //defines boss as cyan
        }
        
        // void Update() {
        //     if (Input.GetKeyDown(KeyCode.B)) //temporary cheat kill for boss
        //         GetComponent<EnemyHealth>().takeDamage(20);
        // }

        #region ActionNodes

        #region Bite Attack
        /// <summary>
        /// Represents the bite action performed by the boss.
        /// The attack sequence is comprised by its handling and condition.
        /// </summary>
        public class BiteAction : ActionNode {
            public BiteAction(Boss1Controller bossController) : base(boss => boss.GetComponent<BiteAction>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController) {
                Debug.Log("Bite");
                //animator call
                bossController.Biting = true;   //for animations
                bossController.BossAnimator.SetTrigger("Bite");
                bossController.GetComponent<Boss1Color>().ExecuteBite(bossController);
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a bite attack.
        /// </summary>
        public class BiteCondition : ConditionNode {
            public BiteCondition(Boss1Controller bossController) : base(boss => boss.GetComponent<BiteCondition>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController) {
                return Time.time > bossController.LastBiteTime + bossController.AttackStats.biteCooldown && bossController.DistanceToPlayer <= bossController.AttackStats.biteRange;
            }
            
        }
        #endregion

        #region Slam Attack
        /// <summary>
        /// Represents the claw action performed by the boss.
        /// </summary>
        public class SlamAction : ActionNode {
            public SlamAction(Boss1Controller bossController) : base(boss => boss.GetComponent<SlamAction>().Execute(bossController)) {}

            private Boss1Controller bossController;

            public override bool Execute(Boss1Controller bossController) {
                Debug.Log("Slam");
                this.bossController = bossController; //for the CompleteExecution, instead of passing it through a chain of method inputs
                bossController.Slamming = true;
                bossController.BossAnimator.SetTrigger("Slam");
                bossController.GetComponent<Boss1Color>().SlamDelay(bossController, this); //initial delay
                return true;
            }

            public void CompleteExecution() { 
                RaycastHit2D hit = Physics2D.CircleCast(bossController.AttackPosition, bossController.AttackStats.slamRange, Vector2.down, 1, bossController.AttackStats.playerLayer);
                if(hit.collider != null && hit.collider.tag == "Player") {
                    PlayerHealth PlayerHealth = hit.collider.GetComponent<PlayerHealth>();
                    PlayerHealth.takeDamage(bossController.AttackStats.slamDamage);
                    bossController.ControllingPlayer = true;
                    hit.collider.GetComponent<PlayerController>()._isDashing = true; //after essentially performing the bite attack, forces player into dash backward
                    hit.collider.GetComponent<Rigidbody2D>().velocity = new Vector2(bossController.Facing*bossController.AttackStats.pushBack, 0f);
                    bossController.GetComponent<Boss1Color>().StopThrow(hit.collider.GetComponent<PlayerController>(), bossController.AttackStats.flyTime);
                }
                bossController.LastSlamTime = Time.time;
                bossController.Slamming = false;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a claw attack.
        /// </summary>
        public class SlamCondition : ConditionNode {
            public SlamCondition(Boss1Controller bossController) : base(boss => boss.GetComponent<SlamCondition>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController) {
                return Time.time > bossController.LastSlamTime + bossController.AttackStats.slamCooldown && bossController.DistanceToPlayer <= bossController.AttackStats.slamRange - 1;
            }

        }
        #endregion

        #region Charge Attack
        /// <summary>
        /// Represents the charge action performed by the boss.
        /// COLORED Attack - Cyan
        /// </summary>
        public class ChargeAction : ActionNode {
            private bool doWindup;

            public ChargeAction(Boss1Controller bossController, bool doWindup) : base(boss => boss.GetComponent<ChargeAction>().Execute(bossController)) {
                this.doWindup = doWindup;
            }

            //take boolean input of whether or not to skip windup
            public override bool Execute(Boss1Controller bossController) {
                Debug.Log("Charging");

                bossController.Charging = true;
                bossController.BossAnimator.SetTrigger("PrimeCharge");
                bossController.GetComponent<Boss1Color>().ExecuteCharge(bossController, doWindup);
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a charge attack.
        /// </summary>
        public class ChargeCondition : ConditionNode
        {
            public ChargeCondition(Boss1Controller bossController) : base(boss => boss.GetComponent<ChargeCondition>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController) {
                 return Time.time > bossController.LastChargeTime + bossController.AttackStats.chargeCooldown && bossController.DistanceToPlayer <= bossController.AttackStats.chargeRange;
            }
        }

        //triggers if player is standing on boss' back
        public class PlayerOnBackCondition : ConditionNode
        {
            public PlayerOnBackCondition(Boss1Controller bossController) : base(boss => boss.GetComponent<PlayerOnBackCondition>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController) {
                bool betweenHeadAndTail = ((bossController.PlayerPosition.x >= bossController.TailPosition.x && bossController.PlayerPosition.x <= bossController.AttackPosition.x) ||  
                                        (bossController.PlayerPosition.x <= bossController.TailPosition.x && bossController.PlayerPosition.x >= bossController.AttackPosition.x));
                bool onBackLevel = bossController.PlayerPosition.y > bossController.AttackPosition.y && bossController.PlayerPosition.y < bossController.BossTopPosition.y;

                bool alreadyAssessingOnBack = bossController.GetComponent<Boss1Color>().assessingOnBackCoroutine;

                if (betweenHeadAndTail && onBackLevel && !alreadyAssessingOnBack) {
                    //start coroutine to check if player on back for long enough
                    bossController.GetComponent<Boss1Color>().ExecuteOnBackLongEnough(bossController);
                }
                else {
                    bossController.PlayerOnBackLongEnough = false;
                }

                return bossController.PlayerOnBackLongEnough;
            }
        }
        #endregion

        #region Pursuit
        /// <summary>
        /// Represents the pursuit action for the boss whenever an attack cannot be completed.
        /// </summary>
        public class PursuitAction : ActionNode {
            public PursuitAction(Boss1Controller bossController) : base(boss => boss.GetComponent<SlamAction>().Execute(bossController)) {}

            /// <summary>
            /// This Execute override will move the boss in the direction of the player's relative horizontal position.
            /// </summary>
            /// <param name="bossController">Reference to the boss' controller script.</param>
            /// <returns>True if boss successfully completes its pursuit action; false otherwise.</returns>
            public override bool Execute(Boss1Controller bossController) 
            {
                // boss 2D position + relative horizontal position of the player
                float horizontalPlayerDistance = bossController.PlayerPosition.x - bossController.transform.position.x;
                bool inHorizontalPursuitRange = Math.Abs(bossController.PlayerPosition.x - bossController.AttackPosition.x) > bossController.AttackStats.biteRange && Math.Abs(horizontalPlayerDistance) > bossController.AttackStats.biteRange;

                if (inHorizontalPursuitRange) { //tolerance to prevent over-pursuing
                    if (!bossController.BossAnimator.GetCurrentAnimatorStateInfo(0).IsName("Boss1Run")) //don't set trigger if already walking
                        bossController.BossAnimator.SetTrigger("Pursue");
                    // calculates a new position for the boss and applies a vector to the RB
                    Vector2 direction = new Vector2(horizontalPlayerDistance, 0).normalized;
                    bossController.BossRB.velocity = direction * bossController.AttackStats.pursuitSpeed;

                    if(direction.x != bossController.Facing) { // if the player has moved behind the boss
                        bossController.transform.localScale = new Vector2(direction.x,1); // flips the boss to face the player
                        bossController.Facing *= -1;
                    }
                }
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can pursue the player.
        /// </summary>
        public class PursuitCondition : ConditionNode {
            public PursuitCondition(Boss1Controller bossController) : base(boss => boss.GetComponent<SlamCondition>().Execute(bossController)) {}

            /// <summary>
            /// Returns true as a fall-through case.
            /// </summary>
            /// <param name="bossController">Reference to the boss' controller script.</param>
            /// <returns></returns>
            public override bool Execute(Boss1Controller bossController) {
                return bossController.Charging == false;
            }
        }
        #endregion

        #endregion

        #region Coroutine Callers
        
        public void ExecuteBite(Boss1Controller bossController) {
            StartCoroutine(Bite(bossController));
        }

        public void SlamDelay(Boss1Controller bossController, SlamAction SlamNode) {
            StartCoroutine(SDelay(bossController, SlamNode));
        }

        public void StopThrow(PlayerController pC, float flyTime) {
            StartCoroutine(SThrow(pC, flyTime));
        }

        public void ExecuteCharge(Boss1Controller bossController, bool doWindup) {
            StartCoroutine(Charge(bossController, doWindup));
        }

        public void ExecuteOnBackLongEnough(Boss1Controller bossController) {
            StartCoroutine(OnBackLongEnough(bossController));
        }
        #endregion

        #region Coroutines

        private IEnumerator Bite(Boss1Controller bossController) {
            //stop moving - remove all velocity
            bossController.BossRB.velocity = Vector2.zero;
            
            //wait 1/2 of stop time for windup
            yield return new WaitForSeconds(bossController.AttackStats.biteStopTime / 2);

            SFXManager.instance.playSoundFXClip(boss1Bite, bossController.AttackPosition, 1.0f);

            RaycastHit2D hit = Physics2D.CircleCast(bossController.AttackPosition, bossController.AttackStats.biteRange, Vector2.right, 0f, bossController.AttackStats.playerLayer);
                if(hit.collider != null && hit.collider.tag == "Player") {
                    PlayerHealth PlayerHealth = hit.collider.GetComponent<PlayerHealth>();
                    if(PlayerHealth != null)
                        PlayerHealth.takeDamage(bossController.AttackStats.biteDamage);
                }
                bossController.LastBiteTime = Time.time;

            //wait remaining 1/3 stop time for recovery
            yield return new WaitForSeconds(bossController.AttackStats.biteStopTime / 3);
            
            bossController.Biting = false;  //no longer animating
        }

        //magic number warning - what are all these floating point numbers?? - where do they come from?? 
        private IEnumerator SDelay(Boss1Controller bossController, SlamAction SlamNode) {
            yield return new WaitForSeconds(bossController.AttackStats.slamDelay);
            SFXManager.instance.playSoundFXClip(boss1Slam, bossController.AttackPosition, 1.0f);
            transform.localEulerAngles = Vector3.zero; //resets to normal rotation
            SlamNode.CompleteExecution(); //executes the slam attack damage/knockback
        }

        private IEnumerator SThrow(PlayerController pC, float flyTime) {
            yield return new WaitForSeconds(flyTime);        //wait for player to stop flying backward
            pC._isDashing = false;                     //set current dashing state to false
            GetComponent<Boss1Controller>().ControllingPlayer = false;
        }

        private IEnumerator Charge(Boss1Controller bossController, bool doWindup) {
            float delay = bossController.AttackStats.chargeDelay;
            bossController.BossRB.velocity = Vector2.zero;
   
            //if we want to skip windup -- *implemented for player-on-back dashes which already have a delay
            if (doWindup) {
                for (int i=0; i<delay*2; i++) { //flashes the boss white a few times to telegraph the charge
                    bossController.BossSprite.color = Color.cyan;
                    yield return new WaitForSeconds(delay/4);
                    bossController.BossSprite.color = Color.white;
                    yield return new WaitForSeconds(delay/4);
                }
            }

            SFXManager.instance.playSoundFXClip(boss1Dash, bossController.AttackPosition, 1.0f);
            bossController.BossAnimator.SetTrigger("Charge");
            bossController.NewCharge = true; //can now deal damage
            bossController.BossRB.velocity = new Vector2(bossController.Facing * bossController.AttackStats.chargingPower,0);
            bossController.TR.emitting=true;

            float timeCharged = 0;
            Collider2D playerCol = bossController.Player.GetComponent<Collider2D>();
            while (timeCharged < bossController.AttackStats.chargeAttackDuration && Mathf.Abs(bossController.BossRB.velocity.x) > 0.5f) { //cut short if hit a wall
                if (bossController.NewCharge && bossController.DistanceToPlayer < 1 && bossController.BossCol.IsTouching(playerCol)) { //knockback + damage on player hit
                    bossController.Player.GetComponent<PlayerHealth>().takeDamage(bossController.AttackStats.chargeDamage, bossController.AttackStats.chargeColor); //deals color damage to player if in contact during the charge
                    bossController.NewCharge = false;
                    bossController.ControllingPlayer = true;
                    bossController.Player.GetComponent<PlayerController>()._isDashing = true; //after essentially performing the bite attack, forces player into dash backward
                    bossController.Player.GetComponent<Rigidbody2D>().velocity = new Vector2(bossController.Facing * bossController.AttackStats.chargingPower*1.25f, 0f);
                    StopThrow(bossController.Player.GetComponent<PlayerController>(), bossController.AttackStats.flyTime);
                }
                timeCharged += Time.deltaTime;
                yield return null;
            }

            bossController.BossSprite.color = Color.gray;
            bossController.BossRB.velocity = Vector2.left*bossController.Facing*3.5f; //slight bounce back to stop player from getting pinned
            bossController.BossAnimator.SetTrigger("EndCharge");
            SFXManager.instance.playSoundFXClip(boss1Crash, bossController.AttackPosition, 1.0f);
            yield return new WaitForSeconds(0.3f); //yes it looks a bit awkward, but I think better than getting stuck
            bossController.BossRB.velocity = Vector2.zero;
            bossController.TR.emitting=false;

            yield return new WaitForSeconds(bossController.AttackStats.stunDuration - 0.3f); //remaining stun time
            bossController.BossAnimator.SetTrigger("EndStun");
            bossController.BossSprite.color = Color.white;
            bossController.NewCharge = false;
            bossController.Charging = false;
            bossController.LastChargeTime = Time.time;
        }

        private IEnumerator OnBackLongEnough(Boss1Controller bossController) {
            Debug.Log("assessing");
            //make sure not to call multiple instances of coroutine
            assessingOnBackCoroutine = true;

            float endTime = Time.time + bossController.AttackStats.backStandTimer;

            bool betweenHeadAndTail = ((bossController.PlayerPosition.x >= bossController.TailPosition.x && bossController.PlayerPosition.x <= bossController.AttackPosition.x) ||  
                                        (bossController.PlayerPosition.x <= bossController.TailPosition.x && bossController.PlayerPosition.x >= bossController.AttackPosition.x));
            bool onBackLevel = bossController.PlayerPosition.y > bossController.AttackPosition.y && bossController.PlayerPosition.y < bossController.BossTopPosition.y;

            while (Time.time < endTime && betweenHeadAndTail && onBackLevel) {
                //update booleans
                betweenHeadAndTail = ((bossController.PlayerPosition.x >= bossController.TailPosition.x && bossController.PlayerPosition.x <= bossController.AttackPosition.x) ||  
                                        (bossController.PlayerPosition.x <= bossController.TailPosition.x && bossController.PlayerPosition.x >= bossController.AttackPosition.x));
                onBackLevel = bossController.PlayerPosition.y > bossController.AttackPosition.y && bossController.PlayerPosition.y < bossController.BossTopPosition.y;
                yield return null;
            }

            //if we made it to end time, set OnBackLongEnough to true
            if (Time.time >= endTime) 
                bossController.PlayerOnBackLongEnough = true;
            else 
                bossController.PlayerOnBackLongEnough = false;

            assessingOnBackCoroutine = false;  //no longer assessing on back coroutine
        }
        #endregion

    }
}