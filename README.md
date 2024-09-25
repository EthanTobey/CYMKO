# CYMKO MVP1 Instructions and Notes

Opening the project:
    Open Scenes/TestScene to see MVP 1 progress
     - this scene is not a game level, just a progression 
     from the sandbox with more essential game features included


Gameplay Instructions:
    Controls: 
     - W        = Jump (twice to double jump)
     - A        = Move Left
     - D        = Move Right
     - Space    = Jump (twice to double jump)
     - LClick   = Melee Attack
     - 1        = Change Color To Cyan
     - 2        = Change Color To Yellow
     - 3        = Change Color To Magenta
     - LShift   = Use Color Ability
     - ESC      = Pause Menu


Scene Description:
     - The MVP1 sandbox scene demonstrates the current functionality
       of the game. There are few assets currently integrated.
     - The player is the blue stick figure
     - The black stick figure is a melee enemy
     - It should be noted that attack hitboxes are invisible and 
       generous for the time being
     - Two vertical red markers denote the edges of the enemy's
       patrol range. If chasing the player, it can exit this area,
       but otherwise will always stay within that zone.
     - The white floor, red box, and blue box all represent collidable
       surfaces the player can walk on.

Gameplay Description:
    The circle in the middle of the screen represents the current color.
     - If it is Black, the player is in greyscale state and can only melee attack.
     - If it is Cyan, the player is in Cyan color and can use the ranged attack by 
       pressing Left Shift. The projectile should damage the enemy.
     - If it is Yellow, the player is in Yellow color, and can use the dash in the 
       direction they are currently moving. This dash does damage to the enemy.
     - If it is Magenta, the player is in Magenta color, and can use the AOE attack 
       in a circle around them. The bounds of this attack can be seen with a red wireframe
       if gizmos are turned on. The AOE should damage the enemy.
    
    The enemy should die after taking enough damage from melee attacks or color abilities.

    The white bar on the screen is the player's health bar. It should decrease when the player 
    takes damage from the enemy attack. The enemy attack does not currenlty have a visible
    animation, but can be triggerred by standing next to the enemy.
