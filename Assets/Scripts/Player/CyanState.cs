using UnityEngine;

public class CyanState : AbstractColorState
{
    public CyanState()
    {
        attackColor = Color.cyan;
    }

    public override void enterState(PlayerController controller)
    {
        //fgure out logic for later, probably need to mess wiht playercontroller.cs
    }

    public override void updateState(PlayerController controller)
    {
        // Figure out update state logic
    }

    public override void exitState(PlayerController controller)
    {
        // Figure out exitState logic
    }

    public override bool canAttack(Color enemyColor)
    {
        if (enemyColor == Color.cyan)
        {
            return false; 
        }
        return true;
    }

    public override bool isInvincibleAgainst(Color enemyColor)
    {
     
        return enemyColor == Color.cyan;
    }
}
