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
                RaycastHit2D hit = Physics2D.CircleCast(bossController.BossPosition, bossController.AttackStats.biteRange, 
                                                        bossController.Facing, 0f, bossController.AttackStats.viewableLayer);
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
                Vector2 tailWhipDirection = new Vector2(-bossController.Facing.x, 0);
        
                RaycastHit2D hit = Physics2D.CircleCast(bossController.BossPosition, bossController.AttackStats.tailWhipRange, 
                tailWhipDirection, 0f, bossController.AttackStats.viewableLayer);
        
                if (hit.collider != null && hit.collider.tag == "Player") {

                    PlayerHealth playerHealth = hit.collider.GetComponent<PlayerHealth>();
                    if (playerHealth != null)
                        playerHealth.takeDamage(bossController.AttackStats.tailWhipDamage); 
                        
                    Rigidbody2D playerRB = hit.collider.GetComponent<Rigidbody2D>();
                    if (playerRB != null)
                        playerRB.AddForce(new Vector2(bossController.Facing.x * -1, 0) * bossController.AttackStats.knockbackForce, ForceMode2D.Impulse);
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

                bool isPlayerBehind = bossController.PlayerPosition.x < bossController.BossPosition.x && bossController.Facing.x > 0 ||
                                      bossController.PlayerPosition.x > bossController.BossPosition.x && bossController.Facing.x < 0;
        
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
                Vector2 direction = (bossController.PlayerPosition - bossController.BossPosition).normalized;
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

        /// <summary>
        /// Represents the pursuit action for the boss whenever an attack cannot be completed.
        /// </summary>
        public class PursuitAction : ActionNode {
            public PursuitAction(Boss2Controller bossController) : base(boss => boss.GetComponent<PursuitAction>().Execute(bossController)) {}

            public override bool Execute(Boss2Controller bossController) 
            {
                return true; // Implement pursuit condition here
            }
        }

        /// <summary>
        /// Condition to check if the boss can pursue the player.
        /// </summary>
        public class PursuitCondition : ConditionNode {
            public PursuitCondition(Boss2Controller bossController) : base(boss => boss.GetComponent<PursuitCondition>().Execute(bossController)) {}

            public override bool Execute(Boss2Controller bossController) 
            {
                return true; // Implement pursuit handling here
            }
        }
    }
}