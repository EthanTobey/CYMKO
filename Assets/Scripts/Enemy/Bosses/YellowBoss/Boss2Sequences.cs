using System;
using System.Collections;
using Unity.Collections;
using UnityEditor;
using UnityEngine;

using static Boss2AI.Boss2Node;

namespace Boss2SequenceManager
{
    /// <summary>
    /// Contains attack sequences for the boss.
    /// </summary>
    public class Boss2Sequences : MonoBehaviour {

        [SerializeField] private AudioClip boss2Dash, boss2Bite, boss2Spit, boss2tailWhip, boss2Crash;

        // damage event trigger for debugging
        // void Update() { if (Input.GetKeyDown(KeyCode.B)) GetComponent<EnemyHealth>().takeDamage(20); }

        #region Action Nodes

        #region Bite Attack
        /// <summary>
        /// Represents the bite action performed by the boss.
        /// </summary>
        public class BiteAction : ActionNode {
            public BiteAction(Boss2Controller bossController) : base(boss => boss.GetComponent<BiteAction>().Execute(bossController)) {}

            public override bool Execute(Boss2Controller bossController) {
                Debug.Log("Snake Bite");
                bossController.Biting = true;  //for animations
                bossController.GetComponent<Boss2Sequences>().ExecuteBite(bossController);
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a bite attack.
        /// </summary>
        public class BiteCondition : ConditionNode {
            public BiteCondition(Boss2Controller bossController) : base(boss => boss.GetComponent<BiteCondition>().Execute(bossController)) {}

            public override bool Execute(Boss2Controller bossController) {
                return Time.time > bossController.LastBiteTime + bossController.AttackStats.biteCooldown &&
                       bossController.DistanceToPlayer <= bossController.AttackStats.biteRange;
            }
        }
        #endregion

        #region TailWhip Attack
        /// <summary>
        /// Represents the tail whip action performed by the boss.
        /// </summary>
        public class TailWhipAction : ActionNode {
            public TailWhipAction(Boss2Controller bossController) : base(boss => boss.GetComponent<TailWhipAction>().Execute(bossController)) {}

            public override bool Execute(Boss2Controller bossController) {
                Debug.Log("Snake TailWhip");

                

                float hitboxHeight = 0.5f;     // Radius of the capsule
                float detectionHeightOffset = 0.5f; // Vertical offset from the object's position

                Vector2 endPoint1 = bossController.TailPosition + Vector2.up * detectionHeightOffset;
                Vector2 endPoint2 = bossController.HeadPosition + Vector2.up * detectionHeightOffset;
                Vector2 hitboxCenter = new Vector2((bossController.TailPosition.x + bossController.HeadPosition.x) / 2, bossController.HeadPosition.y + detectionHeightOffset);
                float hitboxWidth = Vector2.Distance(endPoint1, endPoint2);

                //do capsule cast above snake for hitbox on back
                Collider2D[] backHitColliders = Physics2D.OverlapCapsuleAll(hitboxCenter, new Vector2(hitboxWidth, hitboxHeight), CapsuleDirection2D.Horizontal, 0, bossController.AttackStats.playerLayer);
                //do circle cast from snake's tail for hitbox behind snake
                RaycastHit2D[] behindTailHits = Physics2D.CircleCastAll(bossController.TailPosition, bossController.AttackStats.tailWhipRange, 
                 new Vector2(-bossController.Facing, 0), 0f, bossController.AttackStats.playerLayer);

                //ensure that player is only hit once by hitboxes
                bool playerHit = false;

                //check each collider from behind tail
                foreach (RaycastHit2D hit in behindTailHits) {
                    assessTailWhipHit(bossController, hit.collider, ref playerHit);
                }
                //check each collider from back hitbox
                foreach (var hitCollider in backHitColliders) {
                    assessTailWhipHit(bossController, hitCollider, ref playerHit);
                }
                //animation
                bossController.BossAnimator.SetTrigger("HitOff");
               

                bossController.LastWhipTime = Time.time;
                return true;   
            }

            private static void assessTailWhipHit(Boss2Controller bossController, Collider2D hitCollider, ref bool playerHit) { //use ref to pass by reference, not value
                Debug.Log("Hit something! " + hitCollider.gameObject.name);
                if (hitCollider != null && hitCollider.tag == "Player" & !playerHit) {
                    PlayerHealth playerHealth = hitCollider.GetComponent<PlayerHealth>();
                    if (playerHealth != null) {
                        playerHealth.takeDamage(bossController.AttackStats.tailWhipDamage);
                        bossController.ControllingPlayer = true;
                        hitCollider.GetComponent<PlayerController>()._isDashing = true; //throwing player, so player is dashing
                        hitCollider.GetComponent<Rigidbody2D>().velocity = new Vector2(bossController.Facing * -1 * bossController.AttackStats.knockbackForce, 5f);
                        bossController.GetComponent<Boss2Sequences>().StopTailWhip(hitCollider.GetComponent<PlayerController>(), bossController.AttackStats.flyTime);
                        playerHit = true;  //set playerHit to true to ensure player only hit once
                        Debug.Log("Player hit by tail whip");
                    }
                }
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a tail whip attack.
        /// </summary>
        public class TailWhipCondition : ConditionNode {
            public TailWhipCondition(Boss2Controller bossController) : base(boss => boss.GetComponent<TailWhipCondition>().Execute(bossController)) {}

            public override bool Execute(Boss2Controller bossController) {
                if (Time.time <= bossController.LastWhipTime + bossController.AttackStats.tailWhipCooldown)
                    return false;

                // bool isPlayerBehind = bossController.PlayerPosition.x < bossController.HeadPosition.x && bossController.Facing > 0 ||
                //                       bossController.PlayerPosition.x > bossController.HeadPosition.x && bossController.Facing < 0;

                bool isPlayerBehind = (((bossController.PlayerPosition.x - bossController.transform.position.x) > 0) ? 1 : -1) != bossController.Facing;

                bool isPlayerOnBack = ((bossController.PlayerPosition.x >= bossController.TailPosition.x && bossController.PlayerPosition.x <= bossController.HeadPosition.x) ||     //if between head and tail
                                        (bossController.PlayerPosition.x <= bossController.TailPosition.x && bossController.PlayerPosition.x >= bossController.HeadPosition.x));
        
                bool isPlayerInRange = (bossController.PlayerPosition.y - bossController.HeadPosition.y <= bossController.AttackStats.tailWhipRange) ||   //vertically above or in tail whip range behind
                                        (Math.Abs(bossController.TailPosition.x - bossController.PlayerPosition.x) > bossController.AttackStats.tailWhipRange);
                return (isPlayerBehind || isPlayerOnBack) && isPlayerInRange;
            }
        }
        #endregion

        #region Spit Attack
        /// <summary>
        /// Represents the ink spit action performed by the boss.
        /// </summary>
        public class InkSpitAction : ActionNode {
            public InkSpitAction(Boss2Controller bossController) : base(boss => boss.GetComponent<InkSpitAction>().Execute(bossController)) {}

            public override bool Execute(Boss2Controller bossController) {
                Debug.Log("Snake InkSpit");
                bossController.Spitting = true;
                bossController.GetComponent<Boss2Sequences>().ExecuteSpit(bossController);
                return true; 
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform an ink spit attack.
        /// </summary>
        public class InkSpitCondition : ConditionNode {
            public InkSpitCondition(Boss2Controller bossController) : base(boss => boss.GetComponent<InkSpitCondition>().Execute(bossController)) {}

            public override bool Execute(Boss2Controller bossController) {
                return Time.time > bossController.LastSpitTime + bossController.AttackStats.spitCooldown &&
                       bossController.DistanceToPlayer >= bossController.AttackStats.minSpitRange &&
                       bossController.DistanceToPlayer <= bossController.AttackStats.maxSpitRange;
            }
        }
        #endregion

        #region Charge Attack        (Cyan Charge Attack - Imported from boss 1)
        /// <summary>
        /// Represents the charge action performed by the boss.
        /// COLORED Attack - Cyan
        /// </summary>
        public class ChargeAction : ActionNode {

            public ChargeAction(Boss2Controller bossController) : base(boss => boss.GetComponent<ChargeAction>().Execute(bossController)) {}

            public override bool Execute(Boss2Controller bossController) {
                Debug.Log("Snake Charge");

                bossController.Charging = true;
                bossController.GetComponent<Boss2Sequences>().ExecuteCharge(bossController);
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a charge attack.
        /// </summary>
        public class ChargeCondition : ConditionNode {
            public ChargeCondition(Boss2Controller bossController) : base(boss => boss.GetComponent<ChargeCondition>().Execute(bossController)) {}

            public override bool Execute(Boss2Controller bossController) {
                bool isPlayerOnBack = ((bossController.PlayerPosition.x >= bossController.TailPosition.x && bossController.PlayerPosition.x <= bossController.HeadPosition.x) ||     //if between head and tail
                                        (bossController.PlayerPosition.x <= bossController.TailPosition.x && bossController.PlayerPosition.x >= bossController.HeadPosition.x));
                return Time.time > bossController.LastChargeTime + bossController.AttackStats.chargeCooldown && bossController.DistanceToPlayer <= bossController.AttackStats.chargeRange && !isPlayerOnBack;
            }
        }
        #endregion

        #region Pursuit
        /// <summary>
        /// Represents the pursuit action for the boss whenever an attack cannot be completed.
        /// </summary>
        public class PursuitAction : ActionNode {
            public PursuitAction(Boss2Controller bossController) : base(boss => boss.GetComponent<PursuitAction>().Execute(bossController)) {}

            /// <summary>
            /// This Execute override will move the boss in the direction of the player's relative horizontal position.
            /// </summary>
            /// <param name="bossController">Reference to the boss' controller script.</param>
            /// <returns>True if boss successfully completes its pursuit action; false otherwise.</returns>
            public override bool Execute(Boss2Controller bossController) 
            {
                // boss 2D position + relative horizontal position of the player
                float horizontalPlayerDistance = bossController.PlayerPosition.x - bossController.transform.position.x;

                // tolerance to prevent over-pursuing
                if(Mathf.Abs(horizontalPlayerDistance) > bossController.AttackStats.biteRange) 
                {
                    // calculates a new position for the boss and applies a vector to the RB
                    Vector2 direction = new Vector2(horizontalPlayerDistance,0).normalized;
                    bossController.BossRB.velocity = direction * bossController.AttackStats.pursuitSpeed;
                }

                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can pursue the player.
        /// </summary>
        public class PursuitCondition : ConditionNode {
            public PursuitCondition(Boss2Controller bossController) : base(boss => boss.GetComponent<PursuitCondition>().Execute(bossController)) {}

            /// <summary>
            /// Returns true as a fall-through case.
            /// </summary>
            /// <param name="bossController">Reference to the boss' controller script.</param>
            /// <returns></returns>
            public override bool Execute(Boss2Controller bossController) 
            {
                return true && !bossController.IsTurning;
            }
        }
        # endregion

        #region Turn
        /// <summary>
        /// Represents the turn action for the boss whenever the boss is not facing the player.
        /// </summary>
        public class TurnAction : ActionNode {
            public TurnAction(Boss2Controller bossController) : base(boss => boss.GetComponent<PursuitAction>().Execute(bossController)) {}

            /// <summary>
            /// This Execute override will call a coroutine which will initiate a pause and then flip the boss around.
            /// </summary>
            /// <param name="bossController">Reference to the boss' controller script.</param>
            /// <returns>True when boss successfully completes its turning action.</returns>
            public override bool Execute(Boss2Controller bossController) 
            {
                Debug.Log("Snake Turn");
                bossController.GetComponent<Boss2Sequences>().ExecuteTurn(bossController);
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the player is on the opposite side of the direction in which the boss is facing.
        /// </summary>
        public class TurnCondition : ConditionNode 
        {    
            public TurnCondition(Boss2Controller bossController) : base(boss => boss.GetComponent<PursuitCondition>().Execute(bossController)) {}

            /// <summary>
            /// This override check if the boss is not facing the player.
            /// </summary>
            /// <param name="bossController">Reference to the boss' controller script.</param>
            /// <returns>True if the boss is not facing the player, false otherwise.</returns>
            public override bool Execute(Boss2Controller bossController) 
            {
                return ((((bossController.PlayerPosition.x - bossController.transform.position.x) > 0) ? 1 : -1) != bossController.Facing) && !bossController.IsTurning;
            }
        }
        #endregion

        #endregion

        #region Coroutine Callers

        public void ExecuteBite(Boss2Controller bossController) {
            StartCoroutine(Bite(bossController));
        }
        public void ExecuteCharge(Boss2Controller bossController) {
            StartCoroutine(Charge(bossController));
        }

        public void ExecuteSpit(Boss2Controller bossController) {
            StartCoroutine(Spit(bossController));
        }

        public void ExecuteTurn(Boss2Controller bossController)
        {
            StartCoroutine(Turn(bossController));
        }

        public void StopTailWhip(PlayerController pC, float flyTime) {
            StartCoroutine(STailWhip(pC, flyTime));
        }
        #endregion

        #region Coroutines

        private IEnumerator Bite(Boss2Controller bossController) {
            //stop moving - remove all velocity
            bossController.BossRB.velocity = Vector2.zero;
            //wait 2/3 of stop time for windup
            yield return new WaitForSeconds(bossController.AttackStats.biteStopTime / 1.5f);
            


            RaycastHit2D hit = Physics2D.CircleCast(bossController.HeadPosition, bossController.AttackStats.biteRange, Vector2.right, 0f, bossController.AttackStats.playerLayer);
            SFXManager.instance.playSoundFXClip(boss2Bite, bossController.AttackPosition, 1.0f);
            if (hit.collider != null && hit.collider.tag == "Player") {
                PlayerHealth PlayerHealth = hit.collider.GetComponent<PlayerHealth>();
                if(PlayerHealth != null)
                    PlayerHealth.takeDamage(bossController.AttackStats.biteDamage);
            }

            //wait remaining 1/3 stop time for recovery
            yield return new WaitForSeconds(bossController.AttackStats.biteStopTime / 3);
            
            bossController.Biting = false;  //no longer animating
            bossController.LastBiteTime = Time.time;
        }

        private IEnumerator STailWhip(PlayerController pC, float flyTime) {
            yield return new WaitForSeconds(flyTime);        //wait for player to stop flying backward
            pC._isDashing = false;                     //set current dashing state to false
            GetComponent<Boss2Controller>().ControllingPlayer = false;
           
        }

        private IEnumerator Charge(Boss2Controller bossController) {
            float delay = bossController.AttackStats.chargeDelay;
            bossController.BossRB.velocity = Vector2.zero;
            
            //flashes the boss cyan a few times to telegraph the charge
            for (int i = 0; i < delay * 2; i++) {
                bossController.BossSprite.color = Color.cyan;
                yield return new WaitForSeconds(delay/4);
                bossController.BossSprite.color = Color.white;
                yield return new WaitForSeconds(delay/4);
            }
            SFXManager.instance.playSoundFXClip(boss2Dash, bossController.AttackPosition, 1.0f);

            bossController.BossAnimator.SetTrigger("HitOff");  //animation
            bossController.NewCharge = true; //can now deal damage
            bossController.BossRB.velocity = new Vector2(bossController.Facing * bossController.AttackStats.chargingPower,0);
            bossController.TR.emitting = true;

          

            float timeCharged = 0;
            Collider2D playerCol = bossController.Player.GetComponent<Collider2D>();
            while (timeCharged < bossController.AttackStats.chargeAttackDuration && Mathf.Abs(bossController.BossRB.velocity.x) > 0.5f) { //cut short if hit a wall
                if (bossController.NewCharge && bossController.DistanceToPlayer < 1.5 && bossController.BossCol.IsTouching(playerCol)) { //knockback + damage on player hit
                    bossController.Player.GetComponent<PlayerHealth>().takeDamage(bossController.AttackStats.chargeDamage, bossController.AttackStats.chargeColor); //deals color damage to player if in contact during the charge
                    bossController.NewCharge = false;
                    bossController.ControllingPlayer = true;
                    bossController.Player.GetComponent<PlayerController>()._isDashing = true; //after essentially performing the bite attack, forces player into dash backward
                    bossController.Player.GetComponent<Rigidbody2D>().velocity = new Vector2(bossController.Facing * bossController.AttackStats.chargingPower*1.25f, 0f);
                    StopTailWhip(bossController.Player.GetComponent<PlayerController>(), bossController.AttackStats.flyTime);
                }
                timeCharged += Time.deltaTime;
                yield return null;
            }

            bossController.BossSprite.color = Color.gray;
            bossController.BossRB.velocity = Vector2.left*bossController.Facing*3.5f; //slight bounce back to stop player from getting pinned
            SFXManager.instance.playSoundFXClip(boss2Crash, bossController.AttackPosition, 1.0f);
            yield return new WaitForSeconds(0.3f); //yes it looks a bit awkward, but I think better than getting stuck
            bossController.BossRB.velocity = Vector2.zero;
            bossController.TR.emitting = false;

            yield return new WaitForSeconds(bossController.AttackStats.stunDuration - 0.3f); //remaining stun time
            bossController.BossSprite.color = Color.white;
            bossController.NewCharge = false;
            bossController.Charging = false;
            bossController.LastChargeTime = Time.time;
        }

        //spit abstracted to coroutine to support movement stopping during spit
        private IEnumerator Spit(Boss2Controller bossController) {
            //stop moving - remove all momentum
            bossController.BossRB.velocity = Vector2.zero;
            bossController.BossAnimator.SetTrigger("SnakeShot");  //ANIMATION

            //wait one third of delay time before shooting
            yield return new WaitForSeconds(bossController.AttackStats.spitStopMoveDuration / 3f);
           
           
           
            //create three vectors for inkspit targets adjusted by error margin
            Vector2[] targets = new Vector2[] { 
                new Vector2(bossController.PlayerPosition.x * (1 - bossController.AttackStats.spitErrorMargin), bossController.PlayerPosition.y),
                new Vector2(bossController.PlayerPosition.x, bossController.PlayerPosition.y),
                new Vector2(bossController.PlayerPosition.x * (1 + bossController.AttackStats.spitErrorMargin), bossController.PlayerPosition.y)
            };

            facePlayerDuringAttack(bossController);

            //create three inkSpits at slightly diff targets
            for (int i = 0; i < 3; i++) {
                //create an inkspit object
                GameObject inkSpit = Instantiate(bossController.AttackStats.spitProjectilePrefab, bossController.HeadPosition, Quaternion.identity);
                SpitProjectileController spitController = inkSpit.GetComponent<SpitProjectileController>();

                //run the Initialize method for the ink spit
                if (spitController != null) {
                    spitController.Initialize(bossController.AttackStats, bossController.HeadPosition, targets[i]);  //shoot projectile at player adjusted for error margin from targets[]
                }
                yield return new WaitForSeconds(0.1f);
            }
            SFXManager.instance.playSoundFXClip(boss2Spit, bossController.AttackPosition, 1.0f);
            bossController.LastSpitTime = Time.time;


            //stand still for remaining 2/3 delay time after shooting
            yield return new WaitForSeconds(bossController.AttackStats.spitStopMoveDuration / 1.5f);
            bossController.Spitting = false;  //spit action done --> allow movement again

        
        }

        //helper method for shooting attacks to make sure boss faces player
        private void facePlayerDuringAttack(Boss2Controller bossController)
        {
            Vector2 direction = new Vector2(bossController.PlayerPosition.x - bossController.HeadPosition.x - 0.5f*bossController.Facing, 0).normalized;

            if (direction.x != bossController.Facing)
            { // if the player has moved behind the boss
                bossController.transform.localScale = new Vector2(direction.x, 1); // flips the boss to face the player
                bossController.Facing *= -1;
                bossController.HeadPosition = (Vector2)bossController.transform.position + new Vector2(bossController.Facing * bossController.ColliderShift, 0); //used to recalculate WeaponPosition before frame update
            }
        }


        // coroutine to reflect boss recation delay in turning around
        private IEnumerator Turn(Boss2Controller bossController) 
        {
            bossController.IsTurning = true; // tracks that boss is already trying to turn around
            
            yield return new WaitForSeconds(bossController.AttackStats.turnReactionTime);
            bossController.transform.localScale = new Vector2((((bossController.PlayerPosition.x - bossController.transform.position.x) > 0) ? 1 : -1), 1); // flips the boss to face the player visually
            bossController.Facing = (int)transform.localScale.x; // update Facing state of the boss
            
            bossController.IsTurning = false; // indicate that boss is done turning around
        }
        #endregion
    }
}