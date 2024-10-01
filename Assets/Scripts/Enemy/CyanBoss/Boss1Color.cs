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

        void Start() {
            b1C = gameObject.GetComponent<Boss1Controller>(); // will allow jump attacks to override Boss1Controller gravity definitions (see player dash attack for similar functionality)
            currentColor = ColorStates.cyan; //starts as cyan (and stays there
        }

        /// <summary>
        /// Represents the bite action performed by the boss.
        /// The attack sequence is comprised by its handling and condition.
        /// </summary>
        public class BiteAction : ActionNode {
            public BiteAction(Boss1Controller bossController) : base(boss => boss.GetComponent<BiteAction>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController) {
                // Implement bite attack actions here
                return true;
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a bite attack.
        /// </summary>
        public class BiteCondition : ConditionNode {
            public BiteCondition(Boss1Controller bossController) : base(boss => boss.GetComponent<BiteCondition>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController) {
                // Implement condition for biting here
                return true; 
            }

        }

        /// <summary>
        /// Represents the claw action performed by the boss.
        /// </summary>
        public class ClawAction : ActionNode {
            public ClawAction(Boss1Controller bossController) : base(boss => boss.GetComponent<ClawAction>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController) {
                // Implement claw attack actions here
                return true; 
            }
        }

        /// <summary>
        /// Condition to check if the boss can perform a claw attack.
        /// </summary>
        public class ClawCondition : ConditionNode {
            public ClawCondition(Boss1Controller bossController) : base(boss => boss.GetComponent<ClawCondition>().Execute(bossController)) {}

            public override bool Execute(Boss1Controller bossController) {
                // Implement condition for clawing here
                return true; 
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