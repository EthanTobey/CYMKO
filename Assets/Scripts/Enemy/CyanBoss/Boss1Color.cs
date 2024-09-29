using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

using static BossAI.BossNode;

/// <summary>
/// Contains attack sequences for the boss.
/// </summary>
public class Boss1Color : AbstractColorState {
    [SerializeField] public ScriptableBoss1AttackStats _cyanStats; //needs: damage array for each attack, melee range, spear speed, aoe range (see player attack stats for reference)
    private Boss1Controller b1C;

    void Start() {
        b1C = gameObject.GetComponent<Boss1Controller>(); // will allow jump attacks to override Boss1Controller gravity definitions (see player dash attack for similar functionality)
        currentColor = ColorStates.cyan; //starts as cyan (and stays there
    }

    // this is the only boss not to override colorShift(ColorStates bossColor) since it only has one color state (there is no color less than cyan for a boss)


    /// <summary>
    /// Represents the bite action performed by the boss.
    /// The attack sequence is comprised by its handling and condition.
    /// </summary>
    public class BiteAction : ActionNode
    {
        public BiteAction(Boss1Controller bossController) : base(boss => boss.GetComponent<BiteAction>().Execute(bossController)) {}

        public override bool Execute(Boss1Controller bossController)
        {
            return true; // Implement bite attack actions here
        }
    }

    /// <summary>
    /// Condition to check if the boss can perform a bite attack.
    /// </summary>
    public class BiteCondition : ConditionNode
    {
        public BiteCondition(Boss1Controller bossController) : base(boss => boss.GetComponent<BiteCondition>().Execute(bossController)) {}

        public override bool Execute(Boss1Controller bossController)
        {
            return true; // Implement condition for biting here
        }

    }

    /// <summary>
    /// Represents the claw action performed by the boss.
    /// </summary>
    public class ClawAction : ActionNode
    {
        public ClawAction(Boss1Controller bossController) : base(boss => boss.GetComponent<ClawAction>().Execute(bossController)) {}

        public override bool Execute(Boss1Controller bossController)
        {
            return true; // Implement claw attack actions here
        }
    }

    /// <summary>
    /// Condition to check if the boss can perform a claw attack.
    /// </summary>
    public class ClawCondition : ConditionNode
    {
        public ClawCondition(Boss1Controller bossController) : base(boss => boss.GetComponent<ClawCondition>().Execute(bossController)) {}

        public override bool Execute(Boss1Controller bossController)
        {
            return true; // Implement condition for clawing here
        }

    }

    /// <summary>
    /// Represents the charge action performed by the boss.
    /// </summary>
    public class ChargeAction : ActionNode
    {
        public ChargeAction(Boss1Controller bossController) : base(boss => boss.GetComponent<ChargeAction>().Execute(bossController)) {}

        public override bool Execute(Boss1Controller bossController)
        {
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
            return true; // Implement condition for charging here
        }

    }

}
