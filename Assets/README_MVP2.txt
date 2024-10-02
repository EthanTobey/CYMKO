Main Menu Play Button Opens the Hub Scene
- Enter the cyan portal to enter level one, the other two (higher) portals route to the existing Sandbox scene, go here to mess with experimental features

Controls: Arrow Keys or WAD for movement (jump can additionally be triggered with space button)
		- Double jump by pressing jump again in the air
	  Perform a colorless melee attack directly in front of the player with the 'Q' button
	  Perform a color attack with the 'E' button (switch colors by selecting 1,2, or 3 -- top row and numpad work)

Level One Notes: Player has no colors unlocked yet (this will also be true in the hub, but for now all colors are available there)
		 Only basic melee enemies to fight
		 Reach the final boss of the level and defeat it with melee attacks to access a portal back to the hub
			- Boss has three attacks: basic melee in front of it, a melee with knockback, and will have a charge that passes through the player and stuns the boss leaving it vulnerable to attacks
			- Given the missing charge, it is currently extremely difficult to beat this boss, but possible by standing carefully around the boss's head to deal damage to it where it cannot reach
				- While possible, please don't spend time trying too hard on this, we have given the temporary kill button 'O' for the boss in Level One





//Below for reference from Sandbox
'A' and 'D' to move character, 'W' or 'Space' to jump.
	- The player is capable of jumping once in the air (a double jump)

The play space consists of a main platform with two smaller block platforms
	- There are two blocks you can platform on, they have colors but these do not affect interactions
	- If the player falls off the main platform and does not double jump back on in time, they will fall forever and must restart the game

There is an enemy (black stick figure) which will pursue the player while in direct line of sight
	- When the enemy is in contact with the player, it will periodically attack, dealing damage to the player
	- The player has a health bar at top left of the screen, each time the player takes damage this bar will decrease in length
		- The player can also press 'P' to deal damage to themselves for testing
	- When the player has no health remaining, the message "The player is dead." will print to the console but gameplay will continue

The player can perform a melee attack by clicking their mouse (this currently does not deal damage to the enemy)
The player can switch their "color state/form" by selecting a number key between 1 and 3
	- All three "colors" are unlocked by default for testing, but there is no visual indication of which is active
	- Currently, only the second color has functionality, in which the player can attack with a dash by pressing Left Shift
		- The enemy currently does not process the damage from this attack, but the dash can still be used for movement
			- The dash will travel in the direction the player was last moving in (including vertically for now)

There is a functional pause menu which can be triggered by pressing the escape key
	- This menu has three buttons, Audio and Controls cannot change any settings yet, but can be interacted with
	- The return to main menu button will switch the player to the Title Screen scene