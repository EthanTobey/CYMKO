using System.Collections;
using UnityEngine;

using static Boss2AI.Boss2Node;

namespace Boss2SequenceManager
{
    /// <summary>
    /// Contains attack sequences for the boss.
    /// </summary>
    public class Boss2Sequences : MonoBehaviour
    {
        // damage event trigger for debugging
        void Update() { if (Input.GetKeyDown(KeyCode.B)) GetComponent<EnemyHealth>().takeDamage(20); }

        /// <summary>
        /// Represents the bite action performed by the boss.
        /// </summary>
        public class BiteAction : ActionNode 
        {
            public BiteAction(Boss2Controller bossController) : base(boss => boss.GetComponent<BiteAction>().Execute(bossController)) {}

            public override bool Execute(Boss2Controller bossController) 
            {
                Debug.Log("Snake Bite");
                RaycastHit2D hit = Physics2D.CircleCast(bossController.HeadPosition, bossController.AttackStats.biteRange, 
                                                        new Vector2(bossController.FacingX, bossController.FacingY), 0f, bossController.AttackStats.viewableLayer);
                //if we hit the player
                if (hit.collider != null && hit.collider.tag =="Player") {
                    PlayerHealth playerHealth = hit.collider.GetComponent<PlayerHealth>();
                    if (playerHealth != null)
                        playerHealth.takeDamage(bossController.AttackStats.biteDamage);
                }
                bossController.LastBiteTime = Time.time;
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a bite attack.
        /// </summary>
        public class BiteCondition : ConditionNode 
        {
            public BiteCondition(Boss2Controller bossController) : base(boss => boss.GetComponent<BiteCondition>().Execute(bossController)) {}

            public override bool Execute(Boss2Controller bossController) 
            {
                return Time.time > bossController.LastBiteTime + bossController.AttackStats.biteCooldown &&
                       bossController.DistanceToPlayer <= bossController.AttackStats.biteRange;
            }
        }

        /// <summary>
        /// Represents the tail whip action performed by the boss.
        /// </summary>
        public class TailWhipAction : ActionNode 
        {
            public TailWhipAction(Boss2Controller bossController) : base(boss => boss.GetComponent<TailWhipAction>().Execute(bossController)) {}

            public override bool Execute(Boss2Controller bossController) 
            {
                Debug.Log("SnakeTail Whip");
                Vector2 tailWhipDirection = new Vector2(-bossController.FacingX, 0);
        
                RaycastHit2D hit = Physics2D.CircleCast(bossController.HeadPosition, bossController.AttackStats.tailWhipRange, 
                tailWhipDirection, 0f, bossController.AttackStats.viewableLayer);
        
                if (hit.collider != null && hit.collider.tag == "Player") {

                    PlayerHealth playerHealth = hit.collider.GetComponent<PlayerHealth>();
                    if (playerHealth != null)
                        playerHealth.takeDamage(bossController.AttackStats.tailWhipDamage); 
                        
                    Rigidbody2D playerRB = hit.collider.GetComponent<Rigidbody2D>();
                    if (playerRB != null)
                        playerRB.AddForce(new Vector2(bossController.FacingX * -1, 0) * bossController.AttackStats.knockbackForce, ForceMode2D.Impulse);
                }

                bossController.LastWhipTime = Time.time;
                return true;   
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a tail whip attack.
        /// </summary>
        public class TailWhipCondition : ConditionNode 
        {
            public TailWhipCondition(Boss2Controller bossController) : base(boss => boss.GetComponent<TailWhipCondition>().Execute(bossController)) {}

            public override bool Execute(Boss2Controller bossController) 
            {
                if (Time.time <= bossController.LastWhipTime + bossController.AttackStats.tailWhipCooldown)
                    return false;

                bool isPlayerBehind = bossController.PlayerPosition.x < bossController.HeadPosition.x && bossController.FacingX > 0 ||
                                      bossController.PlayerPosition.x > bossController.HeadPosition.x && bossController.FacingX < 0;
        
                bool isPlayerInRange = bossController.DistanceToPlayer <= bossController.AttackStats.tailWhipRange;

                return isPlayerBehind && isPlayerInRange;
            }
        }

        /// <summary>
        /// Represents the ink spit action performed by the boss.
        /// </summary>
        public class InkSpitAction : ActionNode
        {
            public InkSpitAction(Boss2Controller bossController) : base(boss => boss.GetComponent<InkSpitAction>().Execute(bossController)) {}

            public override bool Execute(Boss2Controller bossController)
            {
                //create the inkSpit
                GameObject inkSpit = Instantiate(bossController.AttackStats.spitProjectilePrefab, bossController.transform.position, Quaternion.identity);
                SpitProjectileController spitController = inkSpit.GetComponent<SpitProjectileController>();

                //run the Initialize method for the ink spit
                if (spitController != null) {
                    spitController.Initialize(CalculateSpitVelocity(bossController), bossController.AttackStats);
                }
                bossController.LastSpitTime = Time.time;
                return true; 
            }

            //helper method to calculate initial velocity for spit projectile
            private Vector2 CalculateSpitVelocity(Boss2Controller bossController) {
                Vector2 direction = (bossController.PlayerPosition - bossController.HeadPosition).normalized;
                Vector2 velocity = direction * bossController.AttackStats.spitSpeed;

                return velocity; 

             /*  code to maybe make projectile track gravity - not working may pursue later with more time   
             
             Vector2 distToPlayer = bossController.PlayerPosition - bossController.BossPosition;

                // calc  time of flight to reach the player horizontally
                float flightTime = distToPlayer.x / bossController.AttackStats.spitSpeed;
                // calc vert velo adjusted for gravity w/ formula verticalVelocity = (verticalDistance + 0.5 * gravity * time^2) / time
                float verticalVelocity = (distToPlayer.y + 0.5f * bossController.AttackStats.spitGravityScale * flightTime * flightTime) / flightTime;

                // final velocity vector adjusted for gravity
                Vector2 velocity = new Vector2(bossController.AttackStats.spitSpeed, verticalVelocity);

                return velocity;  */
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform an ink spit attack.
        /// </summary>
        public class InkSpitCondition : ConditionNode
        {
            public InkSpitCondition(Boss2Controller bossController) : base(boss => boss.GetComponent<InkSpitCondition>().Execute(bossController)) {}

            public override bool Execute(Boss2Controller bossController)
            {
                return Time.time > bossController.LastSpitTime + bossController.AttackStats.spitCooldown &&
                       bossController.DistanceToPlayer >= bossController.AttackStats.minSpitRange &&
                       bossController.DistanceToPlayer <= bossController.AttackStats.maxSpitRange;
            }
        }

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

                if(Mathf.Abs(horizontalPlayerDistance) > bossController.AttackStats.biteRange) { //tolerance to prevent over-pursuing
                    // calculates a new position for the boss and applies a vector to the RB
                    Vector2 direction = new Vector2(horizontalPlayerDistance,0).normalized;
                    bossController.BossRB.velocity = direction * bossController.AttackStats.pursuitSpeed;

                    if(direction.x != bossController.FacingX) { // if the player has moved behind the boss
                        bossController.transform.localScale = new Vector2(-1.4f * direction.x, 1.75f); // flips the boss to face the player
                        bossController.FacingX *= -1;
                    }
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
                return true;
            }
        }
        #endregion
    }
}