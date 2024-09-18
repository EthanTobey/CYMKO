This Sandbox includes basic movement for the player character controlled by WAD (S currently has no functionality)
	- Jump can also be done with the spacebar instead of the w key
	- The player is capable of jumping once in the air (a double jump)

There are various platforms the player can jump onto, their colors are currently irrelevant
	- If the player falls off the main platform and does not double jump back on in time, they must restart the game or else fall forever

There is an enemy which will pursue the player while in direct line of sight
When the enemy is in contact with the player, it will periodically attack, dealing damage to the player
	- The player has a health bar visible on the screen, each time the player takes damage this bar will decrease in length
	- When the player has no health remaining, the message "The player is dead." will print to the console but no other changes will occur

The player can perform a melee attack by clicking their mouse (this currently does not deal damage to the enemy)
The player can switch their "color state/form" by selecting a number key between 1 and 3
	- All three "colors" are unlocked by default for testing, but there is no visual indication of which is active
	- Currently, only the second color has functionality, in which the player can attack with a dash by pressing Left Shift
		- The enemy currently does not process the damage from this attack, but the dash can still be used for movement
			- The dash will travel in the direction the player was last moving in (including vertically for now)

There is a functional pause menu which can be triggered by pressing the escape key
	- This menu has three buttons, Audio and Controls cannot change any settings yet, but can be interacted with
	- The return to main menu button will switch the player to the Title Screen scene