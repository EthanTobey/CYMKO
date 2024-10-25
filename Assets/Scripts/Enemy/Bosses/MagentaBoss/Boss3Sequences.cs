using System.Collections;
using UnityEngine;

using static Boss3AI.Boss3Node;

namespace Boss3SequenceManager {
    /// <summary>
    /// Contains attack sequences for the boss.
    /// </summary>
    public class Boss3Sequences : MonoBehaviour {
        // damage event trigger for debugging
        void Update() { if (Input.GetKeyDown(KeyCode.F)) GetComponent<EnemyHealth>().takeDamage(20); }

        #region Action Nodes

        #region Claw Attack
        /// <summary>
        /// Represents the claw action performed by the boss.
        /// </summary>
        public class ClawAction : ActionNode {
            public ClawAction(Boss3Controller bossController) : base(boss => boss.GetComponent<ClawAction>().Execute(bossController)) {}

            public override bool Execute(Boss3Controller bossController) {
                if (Vector2.Distance(bossController.ClawPosition, bossController.PlayerPosition) > bossController.AttackStats.minClawRange) {
                    Debug.Log("Swoop Claw Attack");
                    // Swoop down towards the player
                    bossController.Swooping = true;
                    bossController.GetComponent<Boss3Sequences>().StartSwoop();
                } else {
                    bossController.BossRB.velocity = Vector2.zero;

                    // Attack
                    RaycastHit2D hit = Physics2D.CircleCast(bossController.ClawPosition, bossController.AttackStats.beakRange, Vector2.right, 0f, bossController.AttackStats.playerLayer);
                    if (hit.collider != null && hit.collider.tag == "Player") {
                        PlayerHealth playerHealth = hit.collider.GetComponent<PlayerHealth>();
                        if (playerHealth != null)
                            playerHealth.takeDamage(bossController.AttackStats.clawDamage);
                    }
                    bossController.LastClawTime = Time.time;
                }
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a claw attack.
        /// </summary>
        public class ClawCondition : ConditionNode {
            public ClawCondition(Boss3Controller bossController) : base(boss => boss.GetComponent<ClawCondition>().Execute(bossController)) {}

            public override bool Execute(Boss3Controller bossController) {
                return !bossController.IsGrounded
                    && Time.time >= bossController.LastClawTime + bossController.AttackStats.clawCooldown
                    && bossController.DistanceToPlayer <= bossController.AttackStats.clawRange;
            }
        }
        #endregion

        #region Beak Attack
        /// <summary>
        /// Represents the beak action performed by the boss.
        /// </summary>
        public class BeakAction : ActionNode {
            public BeakAction(Boss3Controller bossController) : base(boss => boss.GetComponent<BeakAction>().Execute(bossController)) {}

            public override bool Execute(Boss3Controller bossController) {
                Debug.Log("Beak Attack");

                if (bossController.PlayerPosition.x < bossController.BossPosition.x)
                    bossController.Facing = -1;  // Face left
                else
                    bossController.Facing = 1;   // Face right

                RaycastHit2D hit = Physics2D.Raycast(bossController.HeadPosition, Vector2.right * bossController.Facing, bossController.AttackStats.beakRange, bossController.AttackStats.playerLayer);

                if (hit.collider != null && hit.collider.tag == "Player") {
                    PlayerHealth playerHealth = hit.collider.GetComponent<PlayerHealth>();
                    if (playerHealth != null)
                        playerHealth.takeDamage(bossController.AttackStats.beakDamage);
                }

                bossController.LastBeakTime = Time.time;
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a beak attack.
        /// </summary>
        public class BeakCondition : ConditionNode {
            public BeakCondition(Boss3Controller bossController) : base(boss => boss.GetComponent<BeakCondition>().Execute(bossController)) {}

            public override bool Execute(Boss3Controller bossController) {
                if (!Boss3Sequences.IsOnSamePlatform(bossController)) return false;

                if (Time.time <= bossController.LastBeakTime + bossController.AttackStats.beakCooldown)
                    return false;

                if (Mathf.Abs(bossController.PlayerPosition.x - bossController.BossPosition.x) <= bossController.AttackStats.beakRange) {
                    return true;
                }

                return false;
            }
        }
        #endregion

        #region Ink Bomb
        /// <summary>
        /// Represents the ink bomb action performed by the boss.
        /// </summary>
        public class InkBombAction : ActionNode {
            public InkBombAction(Boss3Controller bossController) : base(boss => boss.GetComponent<InkBombAction>().Execute(bossController)) {}

            public override bool Execute(Boss3Controller bossController) {
                Debug.Log("Ink Bomb");
                GameObject bomb = Instantiate(bossController.AttackStats.bombPrefab, bossController.BossPosition, Quaternion.identity);  //create a bomb
            FlyingBombController bombController = bomb.GetComponent<FlyingBombController>();  //get the bomb controller

            //run the Initialize method for the bomb
            if (bombController != null) {
                bombController.Initialize(bossController.AttackStats.bombFlySpeed, bossController.AttackStats.bombDamage, bossController.AttackStats.bombExplosionRadius, ColorStates.magenta,bossController.AttackStats.bombDuration); //magenta bomb
            }
            bossController.LastInkBombTime = Time.time;
            //set bomb attack on cooldown
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform an ink bomb attack.
        /// </summary>
        public class InkBombCondition : ConditionNode {
            public InkBombCondition(Boss3Controller bossController) : base(boss => boss.GetComponent<InkBombCondition>().Execute(bossController)) {}

            public override bool Execute(Boss3Controller bossController) {
                return bossController.GetComponent<Boss3Sequences>().PlayerInBombRange(bossController) && Time.time >= bossController.LastInkBombTime + bossController.AttackStats.bombCooldown && !bossController.IsGrounded;
            }
        }
        #endregion

        #region Pursuit
        /// <summary>
        /// Represents the pursuit action for the boss whenever an attack cannot be completed.
        /// </summary>
        public class PursuitAction : ActionNode {
            public PursuitAction(Boss3Controller bossController) : base(boss => boss.GetComponent<PursuitAction>().Execute(bossController)) {}

            /// <summary>
            /// This Execute override will move the boss in the direction of the player's relative horizontal position.
            /// </summary>
            /// <param name="bossController">Reference to the boss' controller script.</param>
            /// <returns>True if boss successfully completes its pursuit action; false otherwise.</returns>
            public override bool Execute(Boss3Controller bossController) 
            {
                // boss 2D position + relative horizontal position of the player
                float horizontalPlayerDistance = bossController.PlayerPosition.x - bossController.transform.position.x;

                //tolerance to prevent over-pursuing
                if(Mathf.Abs(horizontalPlayerDistance) > bossController.AttackStats.beakRange) 
                {
                    // calculates a new position for the boss and applies a vector to the RB
                    Vector2 direction = new Vector2(horizontalPlayerDistance,0).normalized;
                    bossController.BossRB.velocity = direction * bossController.AttackStats.pursuitSpeed;       

                    // if the player has moved behind the boss
                    if(direction.x != bossController.Facing) 
                    {
                        bossController.transform.localScale = new Vector2(direction.x, 1); // flips the boss to face the player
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
            public PursuitCondition(Boss3Controller bossController) : base(boss => boss.GetComponent<PursuitCondition>().Execute(bossController)) {}

            /// <summary>
            /// Returns true as a fall-through case.
            /// </summary>
            /// <param name="bossController">Reference to the boss' controller script.</param>
            /// <returns></returns>
            public override bool Execute(Boss3Controller bossController) 
            {
                return true;
            }
        }
        #endregion

        #endregion

        #region Helper Functions
        // If the boss is on ground
        public static bool IsGrounded(Boss3Controller bossController) {
            Vector2 rayOrigin = new Vector2(bossController.transform.position.x, bossController.GetComponent<Collider2D>().bounds.min.y);
            RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.down, 0.1f, bossController.AttackStats.obstacleLayer);

            Debug.Log(hit.collider != null);
            return hit.collider != null && hit.collider.tag != "Player";
        }

        /// Checks if the player and boss are on the same platform by comparing y-axis positions with tolerance.
        public static bool IsOnSamePlatform(Boss3Controller bossController) {
            float yTolerance = bossController.AttackStats.yTolerance; // Use the yTolerance from AttackStats
            return Mathf.Abs(bossController.PlayerPosition.y - bossController.BossPosition.y) <= yTolerance;
        }

        public bool PlayerInBombRange(Boss3Controller bossController) {
            bool abovePlayer = transform.position.y > bossController.PlayerPosition.y + bossController.AttackStats.minBombHeight;
            float horizontalDistance = Vector2.Distance(new Vector2(transform.position.x, 0), 
                                                        new Vector2(bossController.PlayerPosition.x, 0));
            float verticalDistance = Vector2.Distance(new Vector2(0, transform.position.y), 
                                                        new Vector2(0, bossController.PlayerPosition.y));

            //if horizontally above player and in vertical range
            if (horizontalDistance <= bossController.AttackStats.bombHorizError && verticalDistance <= bossController.AttackStats.maxBombHeight && abovePlayer) {
                return true;
            } else {
                return false;
            }
        }

        #region Coroutine Callers
        public void StartSwoop() {
            StartCoroutine(Swoop());
        }
        #endregion

        #endregion

        #region Coroutines
        private IEnumerator Swoop() {
            Boss3Controller bossController = GetComponent<Boss3Controller>();
            bool damageDealt = false;

            while (!IsGrounded(bossController)) {
                Vector2 swoopDirection = (bossController.PlayerPosition - bossController.ClawPosition).normalized;
                bossController.BossRB.velocity = swoopDirection * bossController.AttackStats.swoopSpeed;             
                if (bossController.BossRB.velocity.y > -bossController.AttackStats.minFallSpeed)
                    bossController.BossRB.velocity = new Vector2(bossController.BossRB.velocity.x, -bossController.AttackStats.minFallSpeed);

                // Attack
                if(!damageDealt) {
                    RaycastHit2D hit = Physics2D.CircleCast(bossController.ClawPosition, bossController.AttackStats.beakRange, Vector2.right, 0f, bossController.AttackStats.playerLayer);

                    if (hit.collider != null && hit.collider.tag == "Player") {
                        PlayerHealth playerHealth = hit.collider.GetComponent<PlayerHealth>();
                        playerHealth.takeDamage(bossController.AttackStats.clawDamage);
                        damageDealt = true;
                    }
                }
                yield return null;
            }

            //this next section duplicates some stuff from Boss3Controller, but otherwise it would be annoying to properly record LastClawTime
            Debug.Log("Grounded");
            bossController.Swooping = false;
            bossController.IsGrounded = true;
            yield return new WaitForSeconds(bossController.AttackStats.groundTime);

            Debug.Log("Taking flight");
            bossController.IsGrounded = false;
            bossController.Swooping = true;
            bossController.BossRB.gravityScale = -1.0f;
            while (transform.position.y <= bossController.AttackStats.maxAltitude) yield return null;

            Debug.Log("Cruising Altitude");
            bossController.Swooping = false;
            bossController.BossRB.gravityScale = 0.0f;
            bossController.LastClawTime = Time.time;
        }
        #endregion
    }
}