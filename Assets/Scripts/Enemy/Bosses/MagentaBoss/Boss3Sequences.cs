using System.Collections;
using Unity.Collections;
using UnityEngine;

using static Boss3AI.Boss3Node;

namespace Boss3SequenceManager {
    /// <summary>
    /// Contains attack sequences for the boss.
    /// </summary>
    public class Boss3Sequences : MonoBehaviour {
        // damage event trigger for debugging
        [SerializeField] private AudioClip boss3Beak, boss3Swoop, boss3Dash, boss3Bomb;
        private bool swoopFXPlayed = false;

        private bool assessingOnBackCoroutine = false;  //avoid calling coroutine more than once at same time
        // void Update() { if (Input.GetKeyDown(KeyCode.B)) GetComponent<EnemyHealth>().takeDamage(20); }

        #region Action Nodes

        #region Claw Attack
        /// <summary>
        /// Represents the claw action performed by the boss.
        /// </summary>
        public class ClawAction : ActionNode {
            public ClawAction(Boss3Controller bossController) : base(boss => boss.GetComponent<ClawAction>().Execute(bossController)) {}

            public override bool Execute(Boss3Controller bossController) {
                bossController.BossAnimator.SetTrigger("isClaw");

                if (Vector2.Distance(bossController.ClawPosition, bossController.PlayerPosition) > bossController.AttackStats.minClawRange) {
                    Debug.Log("Swoop Claw Attack");
                    // Swoop down towards the player
                    bossController.Animating = true;
                    bossController.GetComponent<Boss3Sequences>().StartSwoop();
                } else {
                    bossController.BossRB.velocity = Vector2.zero;

                    // Attack
                    RaycastHit2D hit = Physics2D.CircleCast(bossController.HeadPosition/*ClawPosition*/, bossController.AttackStats.beakRange, Vector2.right, 0f, bossController.AttackStats.playerLayer);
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
                bossController.BossAnimator.SetTrigger("isBeak");
                bossController.Animating = true;
                bossController.GetComponent<Boss3Sequences>().ExecuteBeak(bossController);
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a beak attack.
        /// </summary>
        public class BeakCondition : ConditionNode {
            public BeakCondition(Boss3Controller bossController) : base(boss => boss.GetComponent<BeakCondition>().Execute(bossController)) {}

            public override bool Execute(Boss3Controller bossController) {
                if (!IsOnSamePlatform(bossController)) return false;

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
                bossController.BossAnimator.SetTrigger("isInkBomb");
                GameObject bomb = Instantiate(bossController.AttackStats.bombPrefab, bossController.BombPosition, Quaternion.identity);  //create a bomb
                FlyingBombController bombController = bomb.GetComponent<FlyingBombController>();  //get the bomb controller
                var bossSequences = bossController.GetComponent<Boss3Sequences>();

                //run the Initialize method for the bomb
                if (bombController != null) {
                    bombController.InitializeDroppedBomb(bossController.AttackStats.bombFlySpeed, bossController.AttackStats.bombDamage, bossController.AttackStats.bombExplosionRadius, ColorStates.magenta ,bossController.AttackStats.bombDuration); //magenta bomb
                    SFXManager.instance.playSoundFXClip(bossSequences.boss3Bomb, bossController.BombPosition, 1.0f);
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

        #region Ink Spit
        /// <summary>
        /// Represents the ink spit action performed by the boss.
        /// </summary>
        public class InkSpitAction : ActionNode {
            public InkSpitAction(Boss3Controller bossController) : base(boss => boss.GetComponent<InkSpitAction>().Execute(bossController)) { }

            public override bool Execute(Boss3Controller bossController) {
                Debug.Log("Bird InkSpit");
                bossController.BossAnimator.SetTrigger("isInkSpit");
                bossController.Spitting = true;
                bossController.Animating = true;
                bossController.GetComponent<Boss3Sequences>().ExecuteSpit(bossController);
                return true; 
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform an ink spit attack.
        /// </summary>
        public class InkSpitCondition : ConditionNode {
            public InkSpitCondition(Boss3Controller bossController) : base(boss => boss.GetComponent<InkSpitCondition>().Execute(bossController)) { }

            public override bool Execute(Boss3Controller bossController) {
                return Time.time > bossController.LastSpitTime + bossController.AttackStats.spitCooldown &&
                       bossController.DistanceToPlayer >= bossController.AttackStats.minSpitRange &&
                       bossController.DistanceToPlayer <= bossController.AttackStats.maxSpitRange &&
                       !bossController.GetComponent<Boss3Sequences>().PlayerInBombRange(bossController);
            }
        }

        #endregion

        #region Charge Attack        (Cyan Charge Attack - Imported from boss 1)
        /// <summary>
        /// Represents the charge action performed by the boss.
        /// COLORED Attack - Cyan
        /// </summary>
        public class ChargeAction : ActionNode {
            private bool doWindup;

            public ChargeAction(Boss3Controller bossController, bool doWindup) : base(boss => boss.GetComponent<ChargeAction>().Execute(bossController)) {
                this.doWindup = doWindup;
            }

            public override bool Execute(Boss3Controller bossController) {
                Debug.Log("Bird Charge");
                bossController.BossAnimator.SetTrigger("isCharge");
                bossController.Charging = true;
                bossController.Animating = true;   //uopdate animating to match charging
                bossController.GetComponent<Boss3Sequences>().ExecuteCharge(bossController, doWindup);
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a charge attack.
        /// </summary>
        public class ChargeCondition : ConditionNode {
            public ChargeCondition(Boss3Controller bossController) : base(boss => boss.GetComponent<ChargeCondition>().Execute(bossController)) {}

            public override bool Execute(Boss3Controller bossController) {
                return Time.time > bossController.LastChargeTime + bossController.AttackStats.chargeCooldown && bossController.DistanceToPlayer <= bossController.AttackStats.chargeRange &&
                        bossController.IsGrounded;   //must be grounded to charge normally
            }
        }

        //triggers if player is standing on boss' back
        public class PlayerOnBackCondition : ConditionNode
        {
            public PlayerOnBackCondition(Boss3Controller bossController) : base(boss => boss.GetComponent<PlayerOnBackCondition>().Execute(bossController)) {}

            public override bool Execute(Boss3Controller bossController) {
                bool betweenHeadAndTail = ((bossController.PlayerPosition.x >= bossController.TailPosition.x && bossController.PlayerPosition.x <= bossController.HeadPosition.x) ||  
                                        (bossController.PlayerPosition.x <= bossController.TailPosition.x && bossController.PlayerPosition.x >= bossController.HeadPosition.x));
                bool onBackLevel = bossController.PlayerPosition.y > bossController.HeadPosition.y && bossController.PlayerPosition.y < bossController.BossTopPosition.y;

                bool alreadyAssessingOnBack = bossController.GetComponent<Boss3Sequences>().assessingOnBackCoroutine;

                if (betweenHeadAndTail && onBackLevel && !alreadyAssessingOnBack) {
                    //start coroutine to check if player on back for long enough
                    bossController.GetComponent<Boss3Sequences>().ExecuteOnBackLongEnough(bossController);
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
            public PursuitAction(Boss3Controller bossController) : base(boss => boss.GetComponent<PursuitAction>().Execute(bossController)) {}

            /// <summary>
            /// This Execute override will move the boss in the direction of the player's relative horizontal position.
            /// </summary>
            /// <param name="bossController">Reference to the boss' controller script.</param>
            /// <returns>True if boss successfully completes its pursuit action; false otherwise.</returns>
            public override bool Execute(Boss3Controller bossController)  {

                bossController.BossAnimator.SetTrigger("isPursuit");
                // boss 2D position + relative horizontal position of the player
                float horizontalPlayerDistance = bossController.PlayerPosition.x - bossController.transform.position.x;

                if(Mathf.Abs(horizontalPlayerDistance) > bossController.AttackStats.beakRange) { //tolerance to prevent over-pursuing

                    Vector2 direction = new Vector2(horizontalPlayerDistance,0).normalized;

                    if (!bossController.IsGrounded) //sets pursuit speed dependening on whether or not boss is grounded
                        // calculates a new position for the boss and applies a vector to the RB
                        bossController.BossRB.velocity = direction * bossController.AttackStats.pursuitSpeed;
                    else //grounded/walking pursuit
                        bossController.BossRB.velocity = direction * bossController.AttackStats.walkSpeed;

                    // if the player has moved behind the boss
                    if(direction.x != bossController.Facing) {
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
            public override bool Execute(Boss3Controller bossController) {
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

        public void ExecuteBeak(Boss3Controller bossController) {
            StartCoroutine(Beak(bossController));
        }

        public void ExecuteSpit(Boss3Controller bossController) {
            StartCoroutine(Spit(bossController));
        }

        public void ExecuteCharge(Boss3Controller bossController, bool doWindup) {
            StartCoroutine(Charge(bossController, doWindup));
        }
        public void ExecuteOnBackLongEnough(Boss3Controller bossController) {
            StartCoroutine(OnBackLongEnough(bossController));
        }
        #endregion

        #endregion

        #region Coroutines
        private IEnumerator StopKnockback(PlayerController pC, float flyTime) {
            yield return new WaitForSeconds(flyTime);        //wait for player to stop flying backward
            pC._isDashing = false;                     //set current dashing state to false
            GetComponent<Boss3Controller>().ControllingPlayer = false;
        }

        private IEnumerator Beak(Boss3Controller bossController) {
            //stop moving - remove all velocity
            bossController.BossRB.velocity = Vector2.zero;
            //wait 2/3 of stop time for windup
            yield return new WaitForSeconds(bossController.AttackStats.beakStopTime / 1.5f);
            SFXManager.instance.playSoundFXClip(boss3Beak, bossController.AttackPosition, 1.0f);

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
            //wait remaining 1/3 stop time for recovery
            yield return new WaitForSeconds(bossController.AttackStats.beakStopTime / 3);

            bossController.Animating = false;
            bossController.LastBeakTime = Time.time;
        }

        private IEnumerator Swoop() {
            Boss3Controller bossController = GetComponent<Boss3Controller>();
            bool damageDealt = false;

            while (!IsGrounded(bossController)) {
                Vector2 swoopDirection = (bossController.PlayerPosition - bossController.ClawPosition).normalized;
                if (!swoopFXPlayed)
                {
                    SFXManager.instance.playSoundFXClip(boss3Swoop, bossController.AttackPosition, 1.0f);
                    swoopFXPlayed = true;
                }


                 bossController.BossRB.velocity = swoopDirection * bossController.AttackStats.swoopSpeed;     

                if (bossController.BossRB.velocity.y > -bossController.AttackStats.minFallSpeed)
                    bossController.BossRB.velocity = new Vector2(bossController.BossRB.velocity.x, -bossController.AttackStats.minFallSpeed);

                int xDir = ((swoopDirection.x.GetHashCode() >> 31) * 2) + 1;
                if ((xDir != bossController.Facing)
                        && (Mathf.Abs(bossController.PlayerPosition.x - bossController.ClawPosition.x) > bossController.AttackStats.beakRange)) {
                    bossController.transform.localScale = new Vector2(xDir, 1); // flips the boss to face the player
                    bossController.Facing *= -1;
                }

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
            bossController.BossRB.gravityScale = 1;
            Debug.Log("Grounded");
            bossController.Animating = false;
            bossController.IsGrounded = true;
            yield return new WaitForSeconds(bossController.AttackStats.minGroundTime);

            //ensure not animating anything on the ground before taking off and flying again
            while (bossController.Animating) yield return null;

            Debug.Log("Taking flight");
            bossController.IsGrounded = false;
            bossController.Animating = true;
            bossController.BossRB.gravityScale = 0;  //reset to 0 gravity - don't want to balloon up
            bossController.BossRB.velocity = new Vector2(bossController.BossRB.velocity.x, bossController.AttackStats.ascendSpeed);
            while (transform.position.y <= bossController.AttackStats.maxAltitude) yield return null;

            Debug.Log("Cruising Altitude");
            bossController.Animating = false;
            bossController.BossRB.gravityScale = 0;
            bossController.LastClawTime = Time.time;
        }

        //spit abstracted to coroutine to support movement stopping during spit
        private IEnumerator Spit(Boss3Controller bossController) {
            //stop moving - remove all momentum
            bossController.BossRB.velocity = Vector2.zero;

            //wait one third of delay time before shooting
            //yield return new WaitForSeconds(bossController.AttackStats.spitStopMoveDuration / 3f);
            //flashes the boss white a few times to telegraph the charge
            for (int i = 0; i < bossController.AttackStats.spitStopMoveDuration; i++) {
                foreach (SpriteRenderer s in bossController.BossParts)
                    s.color = Color.yellow;
                yield return new WaitForSeconds(bossController.AttackStats.spitStopMoveDuration/12);
                foreach (SpriteRenderer s in bossController.BossParts)
                    s.color = Color.white;
                yield return new WaitForSeconds(bossController.AttackStats.spitStopMoveDuration/12);
            }

            //make sure facing player after delay
            facePlayerDuringAttack(bossController);

            //create three vectors for inkspit targets adjusted by error margin
            Vector2[] targets = new Vector2[] { 
                new Vector2(bossController.PlayerPosition.x * (1 - bossController.AttackStats.spitErrorMargin), bossController.PlayerPosition.y),
                new Vector2(bossController.PlayerPosition.x, bossController.PlayerPosition.y),
                new Vector2(bossController.PlayerPosition.x * (1 + bossController.AttackStats.spitErrorMargin), bossController.PlayerPosition.y)
            };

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
            bossController.LastSpitTime = Time.time;

            //stand still for remaining 2/3 delay time after shooting
            yield return new WaitForSeconds(bossController.AttackStats.spitStopMoveDuration / 2);
            bossController.Spitting = false;  //spit action done --> allow movement again
            bossController.Animating = false;
        }

        //helper method for shooting attacks to make sure boss faces player
        private void facePlayerDuringAttack(Boss3Controller bossController)
        {
            Vector2 direction = new Vector2(bossController.PlayerPosition.x - bossController.HeadPosition.x, 0).normalized;

            if (direction.x != bossController.Facing)
            { // if the player has moved behind the boss
                bossController.transform.localScale = new Vector2(direction.x, 1); // flips the boss to face the player
                bossController.Facing *= -1;
                bossController.HeadPosition = (Vector2)bossController.transform.position + new Vector2(bossController.Facing * bossController.ColliderShift, -0.2f); //used to recalculate WeaponPosition before frame update
            }
        }

        private IEnumerator Charge(Boss3Controller bossController, bool doWindup) 
        {
            float delay = bossController.AttackStats.chargeDelay;
            bossController.BossRB.velocity = Vector2.zero;
            
            if (doWindup) {
                //flashes the boss white a few times to telegraph the charge
                for (int i = 0; i < delay * 2; i++) 
                {
                    foreach (SpriteRenderer s in bossController.BossParts)
                        s.color = Color.cyan;
                    yield return new WaitForSeconds(delay/4);
                    foreach (SpriteRenderer s in bossController.BossParts)
                        s.color = Color.white;
                    yield return new WaitForSeconds(delay/4);
                }
            }

            SFXManager.instance.playSoundFXClip(boss3Dash, bossController.AttackPosition, 1.0f);

            bossController.NewCharge = true; //can now deal damage
            bossController.BossRB.velocity = new Vector2(bossController.Facing * bossController.AttackStats.chargingPower,0);
            bossController.TR.emitting=true;
            float timeCharged = 0;
            Collider2D playerCol = bossController.Player.GetComponent<Collider2D>();
            while (timeCharged < bossController.AttackStats.chargeAttackDuration && Mathf.Abs(bossController.BossRB.velocity.x) > 0.5f) { //cut short if hit a wall
                if (bossController.NewCharge && bossController.DistanceToPlayer < 1.5 && bossController.BossCol.IsTouching(playerCol)) { //knockback + damage on player hit
                    bossController.Player.GetComponent<PlayerHealth>().takeDamage(bossController.AttackStats.chargeDamage, bossController.AttackStats.chargeColor); //deals color damage to player if in contact during the charge
                    bossController.NewCharge = false;
                    bossController.ControllingPlayer = true;
                    bossController.Player.GetComponent<PlayerController>()._isDashing = true; //after essentially performing the bite attack, forces player into dash backward
                    bossController.Player.GetComponent<Rigidbody2D>().velocity = new Vector2(bossController.Facing * bossController.AttackStats.chargingPower*1.25f, 0f);
                    StartCoroutine(StopKnockback(bossController.Player.GetComponent<PlayerController>(), bossController.AttackStats.flyTime));
                }
                timeCharged += Time.deltaTime;
                yield return null;
            }

            foreach (SpriteRenderer s in bossController.BossParts) 
                 s.color = Color.gray;
            bossController.BossRB.velocity = Vector2.left*bossController.Facing*3.5f; //slight bounce back to stop player from getting pinned
            yield return new WaitForSeconds(0.3f); //yes it looks a bit awkward, but I think better than getting stuck
            bossController.BossRB.velocity = Vector2.zero;
            bossController.TR.emitting=false;

            yield return new WaitForSeconds(bossController.AttackStats.stunDuration - 0.3f); //remaining stun time
            foreach (SpriteRenderer s in bossController.BossParts) 
                s.color = Color.magenta;
            bossController.NewCharge = false;
            bossController.Charging = false;
            bossController.Animating = false;  //update animating to match charging
            bossController.LastChargeTime = Time.time;
        }

        private IEnumerator OnBackLongEnough(Boss3Controller bossController) {
            Debug.Log("assessing");
            //make sure not to call multiple instances of coroutine
            assessingOnBackCoroutine = true;

            float endTime = Time.time + bossController.AttackStats.backStandTimer;

            bool betweenHeadAndTail = ((bossController.PlayerPosition.x >= bossController.TailPosition.x && bossController.PlayerPosition.x <= bossController.HeadPosition.x) ||  
                                        (bossController.PlayerPosition.x <= bossController.TailPosition.x && bossController.PlayerPosition.x >= bossController.HeadPosition.x));
            bool onBackLevel = bossController.PlayerPosition.y > bossController.HeadPosition.y && bossController.PlayerPosition.y < bossController.BossTopPosition.y;

            while (Time.time < endTime && betweenHeadAndTail && onBackLevel) {
                //update booleans
                betweenHeadAndTail = ((bossController.PlayerPosition.x >= bossController.TailPosition.x && bossController.PlayerPosition.x <= bossController.HeadPosition.x) ||  
                                        (bossController.PlayerPosition.x <= bossController.TailPosition.x && bossController.PlayerPosition.x >= bossController.HeadPosition.x));
                onBackLevel = bossController.PlayerPosition.y > bossController.HeadPosition.y && bossController.PlayerPosition.y < bossController.BossTopPosition.y;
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