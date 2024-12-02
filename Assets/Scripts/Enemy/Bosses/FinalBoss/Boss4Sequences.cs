using System;
using System.Collections;
using UnityEngine;
using static Boss4AI.Boss4Node;

namespace Boss4SequenceManager {
    /// <summary>
    /// Contains attack sequences for the boss.
    /// </summary>
    public class Boss4Sequences : MonoBehaviour {

        [SerializeField] private AudioClip beamSFX, bombDrop, slashSFX, chargeSFX, summonSFX;
        // damage event trigger for debugging
        // void Update() { if (Input.GetKeyDown(KeyCode.B)) GetComponent<EnemyHealth>().takeDamage(20); }

        #region Action Nodes

        #region Switch Colors
        public class SwitchColorAction : ActionNode {
            public SwitchColorAction(Boss4Controller bossController) : base(boss => boss.GetComponent<SwitchColorAction>().Execute(bossController)) { }

            public override bool Execute(Boss4Controller bossController) { //random switches boss color to one of the two remaining
                Debug.Log("Boss is switching colors");
                int currentColor = (int)bossController.ColorState.getColor() - 1; //enum color as int, shifted to ignore white
                int shiftDir = 2*UnityEngine.Random.Range(0, 2) - 1;   // returns +/- 1
                currentColor = (currentColor + shiftDir + 3) % 3;
                bossController.ColorState.colorShift((ColorStates)(currentColor + 1)); //changes boss color, readjusting for white
                bossController.LastColorSwitch = Time.time;
                bossController.ColorSwitchCooldown = bossController.AttackStats.minColorCooldown + UnityEngine.Random.value*(bossController.AttackStats.colorCooldownRange); //random cooldown in allowable range
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a slash attack.
        /// </summary>
        public class SwitchColorCondition : ConditionNode {
            public SwitchColorCondition(Boss4Controller bossController) : base(boss => boss.GetComponent<SwitchColorCondition>().Execute(bossController)) { }

            public override bool Execute(Boss4Controller bossController) {
                return Time.time >= bossController.LastColorSwitch + bossController.ColorSwitchCooldown;
            }
        }
        #endregion

        #region Slash
        /// <summary>
        /// Represents the slash action performed by the boss.
        /// </summary>
        public class SlashAction : ActionNode {
            public SlashAction(Boss4Controller bossController) : base(boss => boss.GetComponent<SlashAction>().Execute(bossController)) { }

            public override bool Execute(Boss4Controller bossController) {
                Debug.Log("Slashing");
                bossController.Slashing = true;  //for animations
                bossController.BossAnimator.SetTrigger("Slash");
                bossController.GetComponent<Boss4Sequences>().ExecuteSlash(bossController);
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a slash attack.
        /// </summary>
        public class SlashCondition : ConditionNode {
            public SlashCondition(Boss4Controller bossController) : base(boss => boss.GetComponent<SlashCondition>().Execute(bossController)) { }

            public override bool Execute(Boss4Controller bossController) {
                return Time.time > bossController.LastSlashTime + bossController.AttackStats.slashCooldown &&
                       bossController.DistanceToPlayer <= bossController.AttackStats.slashRange + 0.2f // compensates somewhat for player's collider size without affecting damage range
                       && bossController.IsGrounded;
            }
        }
        #endregion

        #region Charge Attack        (Current-Color Charge Attack - Adapted from boss 1)
        /// <summary>
        /// Represents the charge action performed by the boss.
        /// COLORED Attack - Cyan
        /// </summary>
        public class ChargeAction : ActionNode {

            public ChargeAction(Boss4Controller bossController) : base(boss => boss.GetComponent<ChargeAction>().Execute(bossController)) { }

            public override bool Execute(Boss4Controller bossController) {
                Debug.Log("Charging");

                bossController.Charging = true;
                bossController.BossAnimator.SetTrigger("PrimeCharge");
                bossController.GetComponent<Boss4Sequences>().ExecuteCharge(bossController);
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a charge attack.
        /// </summary>
        public class ChargeCondition : ConditionNode {
            public ChargeCondition(Boss4Controller bossController) : base(boss => boss.GetComponent<ChargeCondition>().Execute(bossController)) { }

            public override bool Execute(Boss4Controller bossController) {
                return Time.time > bossController.LastChargeTime + bossController.AttackStats.chargeCooldown && 
                       bossController.DistanceToPlayer <= bossController.AttackStats.chargeRange && 
                       bossController.IsGrounded;
            }
        }
        #endregion

        #region Fire Spit 
        /// <summary>
        /// Represents the ink spit action performed by the boss.
        /// </summary>
        public class InkSpitAction : ActionNode {
            public InkSpitAction(Boss4Controller bossController) : base(boss => boss.GetComponent<InkSpitAction>().Execute(bossController)) { }

            public override bool Execute(Boss4Controller bossController) {
                bossController.Spitting = true;
                bossController.BossAnimator.SetTrigger("Spit");
                bossController.GetComponent<Boss4Sequences>().ExecuteSpit(bossController);
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform an ink spit attack.
        /// </summary>
        public class InkSpitCondition : ConditionNode {
            public InkSpitCondition(Boss4Controller bossController) : base(boss => boss.GetComponent<InkSpitCondition>().Execute(bossController)) { }

            public override bool Execute(Boss4Controller bossController) {
                return Time.time > bossController.LastSpitTime + bossController.AttackStats.spitCooldown &&
                       bossController.DistanceToPlayer >= bossController.AttackStats.minSpitRange &&
                       bossController.DistanceToPlayer <= bossController.AttackStats.maxSpitRange &&
                       bossController.IsGrounded;
            }
        }
        #endregion

        #region Fire Bomb
        public class BombLobAction : ActionNode {
            public BombLobAction(Boss4Controller bossController) : base(boss => boss.GetComponent<BombLobAction>().Execute(bossController)) { }

            public override bool Execute(Boss4Controller bossController) {
                // fire bomb
                bossController.BombLobbing = true;
                bossController.BossAnimator.SetTrigger("Bomb");
                bossController.GetComponent<Boss4Sequences>().ExecuteBombLob(bossController);
                return true;
            }
        }

        public class BombLobCondition : ConditionNode {
            public BombLobCondition(Boss4Controller bossController) : base(boss => boss.GetComponent<BombLobCondition>().Execute(bossController)) { }

            public override bool Execute(Boss4Controller bossController) {
                return Time.time > bossController.LastBombTime + bossController.AttackStats.bombCooldown &&
                       bossController.DistanceToPlayer >= bossController.AttackStats.minBombRange &&
                       bossController.DistanceToPlayer <= bossController.AttackStats.maxBombRange && 
                       bossController.IsGrounded;
            }
        }
        #endregion

        #region Projectile Rain
        public class ProjectileRainAction : ActionNode {
            public ProjectileRainAction(Boss4Controller bossController) : base(boss => boss.GetComponent<ProjectileRainAction>().Execute(bossController)) { }

             public override bool Execute(Boss4Controller bossController) {
                Debug.Log("Raining");
                //fly up
                bossController.Raining = true;
                bossController.GetComponent<Boss4Sequences>().AnimateRain();
                return true;
            }
        }

        public class ProjectileRainCondition : ConditionNode {
            public ProjectileRainCondition(Boss4Controller bossController) : base(boss => boss.GetComponent<ProjectileRainCondition>().Execute(bossController)) { }

            public override bool Execute(Boss4Controller bossController) {
                  return Time.time >= bossController.LastRainTime + bossController.AttackStats.rainCooldown;
            }
        }
        #endregion

        #region Summon Minions
        public class SummonningAction : ActionNode {
            public SummonningAction(Boss4Controller bossController) : base(boss => boss.GetComponent<SummonningAction>().Execute(bossController)) { }

            public override bool Execute(Boss4Controller bossController) {
                Debug.Log("Summoning Minions");
                SFXManager.instance.playSoundFXClip(bossController.GetComponent<Boss4Sequences>().summonSFX, bossController.transform.position, 1.0f);
                bossController.Summoning = true;
                bossController.GetComponent<Boss4Sequences>().ExecuteSummon(bossController);
                return true;
            }
        }


        public class SummoningCondition : ConditionNode {
            public SummoningCondition(Boss4Controller bossController) : base(boss => boss.GetComponent<SummoningCondition>().Execute(bossController)) { }

            public override bool Execute(Boss4Controller bossController) {
                return Time.time >= bossController.LastSummonTime + bossController.AttackStats.summonCooldown && bossController.IsGrounded;   //should be on ground to do summon
            }
        }
        #endregion

        #region Sky Beam
        public class SkyBeamAction : ActionNode 
        {
            public SkyBeamAction(Boss4Controller bossController) : base(boss => boss.GetComponent<SkyBeamAction>().Execute(bossController)) { }

            public override bool Execute(Boss4Controller bossController) 
            {
                Debug.Log("SkyBeaming");
                bossController.Beaming = true;
                bossController.GetComponent<Boss4Sequences>().ExecuteSkyBeam(bossController);   

                return true;            
            }
        }

        public class SkyBeamCondition : ConditionNode 
        {
            public SkyBeamCondition(Boss4Controller bossController) : base(boss => boss.GetComponent<SkyBeamCondition>().Execute(bossController)) { }

            public override bool Execute(Boss4Controller bossController) 
            {
                float horizontalPlayerDistance = Math.Abs(bossController.PlayerPosition.x - bossController.WeaponPosition.x);

                return Time.time > bossController.LastSkyBeamTime + bossController.AttackStats.skyBeamCooldown &&
                       horizontalPlayerDistance >= bossController.AttackStats.minSkyBeamRange &&
                       horizontalPlayerDistance <= bossController.AttackStats.maxSkyBeamRange && 
                       !bossController.IsGrounded && bossController.BossRB.gravityScale == 0 && 
                       bossController.TransitioningFlight == false;
            }
        }
        #endregion

        #region Takeoff
        public class TakeoffAction : ActionNode 
        {
            public TakeoffAction(Boss4Controller bossController) : base(boss => boss.GetComponent<TakeoffAction>().Execute(bossController)) { }

            public override bool Execute(Boss4Controller bossController) 
            {
                Debug.Log("Taking off");
                bossController.BossAnimator.SetTrigger("TakeOff");
                bossController.BossAnimator.SetBool("Flying", true);
                bossController.TransitioningFlight = true;
                bossController.GetComponent<Boss4Sequences>().ExecuteTakeoff(bossController);   

                return true;            
            }
        }

        public class TakeoffCondition : ConditionNode 
        {
            public TakeoffCondition(Boss4Controller bossController) : base(boss => boss.GetComponent<TakeoffCondition>().Execute(bossController)) { }

            public override bool Execute(Boss4Controller bossController) 
            {
                return !bossController.Animating && 
                        Time.time >= bossController.LastTakeoff + bossController.TakeoffCooldown && 
                        UnityEngine.Random.Range(0f, 1f) < bossController.AttackStats.takeoffChance;
            }
        }
        #endregion

        #region Pursuit
        /// <summary>
        /// Represents the pursuit action for the boss whenever an attack cannot be completed.
        /// </summary>
        public class PursuitAction : ActionNode {
            public PursuitAction(Boss4Controller bossController) : base(boss => boss.GetComponent<PursuitAction>().Execute(bossController)) { }

            /// <summary>
            /// This Execute override will move the boss in the direction of the player's relative horizontal position.
            /// </summary>
            /// <param name="bossController">Reference to the boss' controller script.</param>
            /// <returns>True if boss successfully completes its pursuit action; false otherwise.</returns>
            public override bool Execute(Boss4Controller bossController) {

                // boss 2D position + relative horizontal position of the player
                float horizontalPlayerDistance = bossController.PlayerPosition.x - bossController.WeaponPosition.x;

                //tolerance to prevent over-pursuing
                if (Mathf.Abs(horizontalPlayerDistance) > bossController.AttackStats.slashRange*0.75f) 
                {
                    if (IsGrounded(bossController) && !bossController.BossAnimator.GetCurrentAnimatorStateInfo(0).IsName("Boss4Walk")) //don't set trigger if already walking
                    {
                        bossController.BossAnimator.SetTrigger("Walk");
                    }
                    // calculates a new position for the boss and applies a vector to the RB
                    Vector2 direction = new Vector2(horizontalPlayerDistance, 0).normalized;
                    bossController.BossRB.velocity = direction * bossController.AttackStats.pursuitSpeed;

                    // if the player has moved behind the boss
                    if (direction.x != bossController.Facing) 
                    {
                        bossController.transform.localScale = new Vector2(direction.x, 1); // flips the boss to face the player
                        bossController.Facing *= -1;
                    }
                } 

                else bossController.BossRB.velocity = Vector2.zero; // won't trap player against walls

                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can pursue the player.
        /// </summary>
        public class PursuitCondition : ConditionNode {
            public PursuitCondition(Boss4Controller bossController) : base(boss => boss.GetComponent<PursuitCondition>().Execute(bossController)) { }

            /// <summary>
            /// Returns true as a fall-through case.
            /// </summary>
            /// <param name="bossController">Reference to the boss' controller script.</param>
            /// <returns></returns>
            public override bool Execute(Boss4Controller bossController) {
                return true;
            }
        }
        #endregion

        # region helpers

        // checks for grounded condition
        public static bool IsGrounded(Boss4Controller bossController) 
        {
            Vector2 rayOrigin = new Vector2(bossController.transform.position.x, bossController.GetComponent<Collider2D>().bounds.min.y);
            RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.down, bossController.BossCol.bounds.extents.y*1.1f, bossController.AttackStats.obstacleLayer);
            bossController.IsGrounded = hit.collider != null && hit.collider.tag != "Player" && hit.collider.tag != "Enemy";
            return bossController.IsGrounded;   
        }

        # endregion

        #endregion

        #region Coroutine Callers

        public void AnimateRain() { StartCoroutine(RainCone()); }
        public void ExecuteSlash(Boss4Controller bossController) { StartCoroutine(Slash(bossController)); }
        public void ExecuteCharge(Boss4Controller bossController) { StartCoroutine(Charge(bossController)); }
        public void ExecuteSpit(Boss4Controller bossController) { StartCoroutine(Spit(bossController)); }
        public void ExecuteBombLob(Boss4Controller bossController) { StartCoroutine(BombLob(bossController)); }
        public void ExecuteSkyBeam(Boss4Controller bossController) { StartCoroutine(SkyBeam(bossController)); }
        public void ExecuteTakeoff(Boss4Controller bossController) { StartCoroutine(Takeoff(bossController)); }
        public void ExecuteSummon(Boss4Controller bossController) { StartCoroutine(SummonMinions(bossController)); }

        #endregion

        #region Coroutines
        private IEnumerator StopKnockback(PlayerController pC, float flyTime) {
            yield return new WaitForSeconds(flyTime);        //wait for player to stop flying backward
            pC._isDashing = false;                     //set current dashing state to false
            GetComponent<Boss4Controller>().ControllingPlayer = false;
        }
        private IEnumerator RainCone() {
            Boss4Controller bossController = GetComponent<Boss4Controller>();
            Vector2 newPos = bossController.transform.position;

            if(bossController.IsGrounded) {
                bossController.BossAnimator.SetTrigger("Levitate");
                newPos.y += bossController.AttackStats.levitateHeight;
                bossController.BossRB.gravityScale = 0f;
                bossController.BossRB.velocity = bossController.AttackStats.levitateSpeed * Vector2.up;

                //go up to hover height
                while (bossController.transform.position.y < newPos.y)
                    yield return null;
            }

            //once reached hover height, delay for a quarter of hover time
            bossController.BossRB.velocity = Vector2.zero;
            yield return new WaitForSeconds(bossController.AttackStats.hoverTime / 4);

            //now do attack
            bossController.BossAnimator.SetTrigger("Rain");
            newPos += new Vector2(0, bossController.GetComponent<Collider2D>().bounds.extents.y); //above the boss's head

            for (int i = 0; i < bossController.AttackStats.rainCount; i++) {
                Vector2 direction = new Vector2(Mathf.Tan(bossController.AttackStats.rainSpread * ((float)(i) / bossController.AttackStats.rainCount - 0.5f)), 1);
                RainProjectileController raindrop = Instantiate(bossController.AttackStats.rainPrefab, newPos, Quaternion.identity).GetComponent<RainProjectileController>();
                raindrop.Initialize(direction, bossController.AttackStats.rainSpeed, bossController.AttackStats.rainDamage, bossController.ColorState.getColor());

            }

            //wait for second half of hover time after doing attack
            yield return new WaitForSeconds(bossController.AttackStats.hoverTime / 2);

            if (!bossController.BossAnimator.GetBool("Flying")) {
                //now move boss back down to ground if it levitated
                bossController.BossRB.gravityScale = 10f;
                newPos -= bossController.AttackStats.levitateHeight * Vector2.up; // boss's initial position
                while (bossController.transform.position.y > newPos.y) // can replace with proper grounded function later
                    yield return null;
            }


            bossController.Raining = false;

            bossController.LastRainTime = Time.time;
        }

        private IEnumerator Slash(Boss4Controller bossController) {
            //stop moving - remove all velocity
            bossController.BossRB.velocity = Vector2.zero;
            //wait 2/3 of stop time for windup
            yield return new WaitForSeconds(bossController.AttackStats.slashStopTime / 1.5f);

             RaycastHit2D hit = Physics2D.CircleCast(bossController.WeaponPosition, bossController.AttackStats.slashRange,
                                                    Vector2.right, 0f, bossController.AttackStats.playerLayer); //direction vector is irrelevant since it goes 0f distance
            SFXManager.instance.playSoundFXClip(slashSFX, bossController.AttackPosition, 1.0f);
            //if we hit the player
            if (hit.collider != null && hit.collider.tag == "Player") {
                PlayerHealth playerHealth = hit.collider.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                    playerHealth.takeDamage(bossController.AttackStats.slashDamage);
            }

            //wait remaining 1/3 stop time for recovery
            yield return new WaitForSeconds(bossController.AttackStats.slashStopTime / 3);
            
            bossController.Slashing = false;  //no longer animating
            bossController.LastSlashTime = Time.time;
        }

        private IEnumerator Charge(Boss4Controller bossController) {
            float delay = bossController.AttackStats.chargeDelay;
            bossController.BossRB.velocity = Vector2.zero;
            for (int i = 0; i < delay * 2; i++) { //flashes the boss white a few times to telegraph the charge
                foreach (SpriteRenderer s in bossController.BossSprites)
                    s.color = bossController.ColorState.VisualColor;
                yield return new WaitForSeconds(delay / 4);
                foreach (SpriteRenderer s in bossController.BossSprites)
                    s.color = Color.white;
                yield return new WaitForSeconds(delay / 4);
            }

            SFXManager.instance.playSoundFXClip(chargeSFX, bossController.AttackPosition, 1.0f);
            bossController.BossAnimator.SetTrigger("Charge");
            bossController.NewCharge = true; //can now deal damage
            bossController.BossRB.velocity = new Vector2(bossController.Facing * bossController.AttackStats.chargingPower, 0);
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
                    StartCoroutine(StopKnockback(bossController.Player.GetComponent<PlayerController>(), bossController.AttackStats.flyTime));
                }
                timeCharged += Time.deltaTime;
                yield return null;
            }

            bossController.BossAnimator.SetTrigger("EndCharge");
            bossController.BossRB.velocity = Vector2.left * bossController.Facing * 3.5f; //slight bounce back to stop player from getting pinned
            yield return new WaitForSeconds(0.3f); //yes it looks a bit awkward, but I think better than getting stuck
            bossController.BossRB.velocity = Vector2.zero;
            bossController.TR.emitting = false;

            bossController.NewCharge = false;
            bossController.Charging = false;
            bossController.LastChargeTime = Time.time;
        }

        //spit abstracted to coroutine to support movement stopping during spit
        private IEnumerator Spit(Boss4Controller bossController) {
            //stop moving - remove all momentum
            bossController.BossRB.velocity = Vector2.zero;

            //wait one third of delay time before shooting
            yield return new WaitForSeconds(bossController.AttackStats.spitStopMoveDuration / 3f);
            facePlayerDuringAttack(bossController);  //turn to face player if they moved behind during delay

            //create three vectors for inkspit targets adjusted by error margin
            Vector2[] targets = new Vector2[] {
                new Vector2(bossController.PlayerPosition.x * (1 - bossController.AttackStats.spitErrorMargin), bossController.PlayerPosition.y),
                new Vector2(bossController.PlayerPosition.x, bossController.PlayerPosition.y),
                new Vector2(bossController.PlayerPosition.x * (1 + bossController.AttackStats.spitErrorMargin), bossController.PlayerPosition.y)
            };

            //create three inkSpits at slightly diff targets
            for (int i = 0; i < 3; i++) {
                //create an inkspit object
                GameObject inkSpit = Instantiate(bossController.AttackStats.spitProjectilePrefab, bossController.WeaponPosition, Quaternion.identity);
                SpitProjectileController spitController = inkSpit.GetComponent<SpitProjectileController>();

                //run the Initialize method for the ink spit    
                if (spitController != null) {
                    spitController.Initialize(bossController.AttackStats, bossController.WeaponPosition, targets[i], bossController.ColorState.getColor());  //shoot projectile at player adjusted for error margin from targets[]
                }
                yield return new WaitForSeconds(0.1f);
            }
            bossController.LastSpitTime = Time.time;

            //stand still for remaining 2/3 delay time after shooting
            yield return new WaitForSeconds(bossController.AttackStats.spitStopMoveDuration / 1.5f);
            bossController.Spitting = false;  //spit action done --> allow movement again
        }

        private IEnumerator BombLob(Boss4Controller bossController) {
            //stop moving - remove all momentum
            bossController.BossRB.velocity = Vector2.zero;
            
            //wait one third of delay time before shooting
            yield return new WaitForSeconds(bossController.AttackStats.bombStopMoveDuration / 3f); 
            facePlayerDuringAttack(bossController); //turn to face player if they moved behind during delay 
            
            //create a inkbomb object
            GameObject inkBomb = Instantiate(bossController.AttackStats.bombPrefab, bossController.WeaponPosition, Quaternion.identity); 
            FlyingBombController bombController = inkBomb.GetComponent<FlyingBombController>();  //get the bomb controller

            //run the Initialize method for the inkBomb
            if (bombController != null) {
                bombController.InitializeLobbedBomb(bossController.AttackStats, bossController.WeaponPosition, bossController.PlayerPosition, bossController.ColorState.getColor()); //magenta bomb
                //TODO - change to pass: AttackStats(use bombFlySpeed, bombDamage, bombExplosionRadius, bombDuration), a Vector2 launchPos (bossController.WeaponPosition), BossController.PlayerPosition, ColorState
            }

            bossController.LastBombTime = Time.time;

            //stand still for remaining 2/3 delay time before shooting
            yield return new WaitForSeconds(bossController.AttackStats.bombStopMoveDuration / 1.5f);
            SFXManager.instance.playSoundFXClip(bombDrop, bossController.AttackPosition, 1.0f);
            bossController.BombLobbing = false;
        }

        //helper method for shooting attacks to make sure boss faces player
        private void facePlayerDuringAttack(Boss4Controller bossController) {
            Vector2 direction = new Vector2(bossController.PlayerPosition.x - bossController.WeaponPosition.x, 0).normalized;

            if (direction.x != bossController.Facing) { // if the player has moved behind the boss
                bossController.transform.localScale = new Vector2(direction.x, 1); // flips the boss to face the player
                bossController.Facing *= -1;
                bossController.WeaponPosition = (Vector2)bossController.transform.position + new Vector2(bossController.Facing * bossController.ColliderShift, -0.1f); //used to recalculate WeaponPosition before frame update
            }
        }

        private IEnumerator SkyBeam(Boss4Controller bossController) {
            Transform skyBeamPlaceholder = transform.Find("SkyBeamPlaceholder");
            Animator skyBeamAnimator = skyBeamPlaceholder.gameObject.GetComponent<Animator>();//get its animation controller

            skyBeamPlaceholder.gameObject.SetActive(true);
            SFXManager.instance.playSoundFXClip(beamSFX, bossController.AttackPosition, 1.0f);
            skyBeamAnimator.SetTrigger("BeamStart");  //start beam sprite animation cycle

            float elapsedTime = 0f;
            bool playerHit = false;
            bossController.BossRB.velocity = new Vector2(bossController.Facing * bossController.AttackStats.flightSpeed, 0);  
            
            // accesses player health
            PlayerHealth playerHealthManager = null;     

            while (elapsedTime < bossController.AttackStats.skyBeamDuration && !playerHit) 
            {
                RaycastHit2D hit = Physics2D.CircleCast(bossController.WeaponPosition, bossController.AttackStats.skyBeamWidth / 2, Vector2.down, 20f, bossController.AttackStats.playerLayer);
                
                if (hit.collider != null && hit.collider.CompareTag("Player")) 
                { 
                    playerHealthManager = hit.collider.GetComponent<PlayerHealth>(); 

                    // damage registered
                    playerHealthManager?.takeDamage(bossController.AttackStats.skyBeamDamage);

                    playerHit = true;
                    Debug.Log("Skybeam Hit");
                }

                // if it hits a wall, reverese direction
                if (Physics2D.Raycast(bossController.WeaponPosition, Vector2.right * bossController.Facing, 0.1f, bossController.AttackStats.obstacleLayer).collider) 
                {
                    bossController.Facing *= -1;
                    bossController.transform.localScale = new Vector2(bossController.Facing, 1);
                    bossController.BossRB.velocity = new Vector2(bossController.Facing * bossController.AttackStats.flightSpeed, 0);
                }
                yield return null;
                elapsedTime += Time.deltaTime;
            }

            yield return new WaitForSeconds(0.25f);
            //end beam animation cycle
            skyBeamAnimator.SetTrigger("BeamEnd");
            skyBeamPlaceholder.gameObject.SetActive(false);
            bossController.Beaming = false;
            bossController.LastSkyBeamTime = Time.time;
        }

        public IEnumerator Takeoff(Boss4Controller bossController) 
        {
            bossController.LastTakeoff = Time.time;
            bossController.TakeoffCooldown = UnityEngine.Random.Range(bossController.AttackStats.minTakeoffCooldown, bossController.AttackStats.maxTakeoffCooldown);
            float originalGravityScale = bossController.BossRB.gravityScale;

            Debug.Log("Going Up");
            bossController.BossRB.gravityScale = 0f;
            bossController.BossRB.velocity = bossController.AttackStats.takeoffSpeed * Vector2.up;
            bossController.IsGrounded = false;
            while (bossController.AttackPosition.y < bossController.AttackStats.maxAltitude) yield return null;

            Debug.Log("Floating");
            bossController.BossCol.direction = CapsuleDirection2D.Horizontal; //animation goes horizontal, collider must too
            bossController.BossCol.size = new Vector2(bossController.BossCol.size.y, bossController.BossCol.size.x);
            bossController.BossRB.velocity = Vector2.zero;
            bossController.TransitioningFlight = false;
            yield return new WaitForSeconds(bossController.AttackStats.flightTime);

            Debug.Log("Going Down");
            bossController.BossAnimator.SetBool("Flying", false);
            bossController.TransitioningFlight = true;
            transform.Find("SkyBeamPlaceholder").gameObject.SetActive(false);   //make sure if beaming, beam is disabled
            bossController.BossRB.velocity = bossController.AttackStats.takeoffSpeed * Vector2.down;
            bossController.BossCol.direction = CapsuleDirection2D.Vertical; //return collider to standing orientation
            bossController.BossCol.size = new Vector2(bossController.BossCol.size.y, bossController.BossCol.size.x);
            while (!IsGrounded(bossController)) yield return null;

            Debug.Log("Landed");
            bossController.IsGrounded = true;
            bossController.BossRB.gravityScale = originalGravityScale;
            bossController.TransitioningFlight = false;
        }

        private IEnumerator SummonMinions(Boss4Controller bossController) {
            bool hasSpawnedFlyingMinion = false;
            //start animation
            bossController.BossAnimator.SetTrigger("Summon");

            //wait 2/5 of delay time before beginning summon loop
            yield return new WaitForSeconds(bossController.AttackStats.summonStopMoveDuration);

            for (int i = 0; i < bossController.AttackStats.minionCount; i++) {

                int randomIndex = UnityEngine.Random.Range(0, 3);
                
                if (randomIndex == 2 && hasSpawnedFlyingMinion) randomIndex = (randomIndex + ((UnityEngine.Random.Range(0, 2) == 0) ? -1 : 1)) / 3;
                
                if (randomIndex == 2 && !hasSpawnedFlyingMinion) hasSpawnedFlyingMinion = true;

                int randY = 0; // So that melee/projectile enemies don't spawn in the air
                if (randomIndex == 2) randY = 1; // If minion is a flyer
                
                Vector2 spawnPosition = (Vector2)bossController.transform.position + new Vector2(UnityEngine.Random.Range(-2f, 2f), -1f + randY * UnityEngine.Random.Range(1f, 3f));
                GameObject minionPrefab = bossController.AttackStats.minionPrefabs[randomIndex];
                GameObject minion = GameObject.Instantiate(minionPrefab, spawnPosition, Quaternion.identity);

                IBoundSetter boundSetter = minion.GetComponent<IBoundSetter>();
                if (boundSetter != null) {
                    boundSetter.PatrolLeftBound = bossController.PatrolLeftBound;
                    boundSetter.PatrolRightBound = bossController.PatrolRightBound;
                }

                EnemyColor minionColor = minion.GetComponent<EnemyColor>();
                if (minionColor != null) minionColor.colorShift(bossController.ColorState.getColor());

                //wait 1/5 stopMoveDuration between summons
                yield return new WaitForSeconds(bossController.AttackStats.summonStopMoveDuration / 5);
            }

            bossController.LastSummonTime = Time.time;
            bossController.Summoning = false;
        }
        #endregion
    }
}   