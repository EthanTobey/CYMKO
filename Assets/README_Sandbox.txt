How to test:
Navigate to Scenes Folder, click on TestScene.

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


Placeholder Resources Source:
https://pirg.org/edfund/resources/how-printers-keep-us-hooked-on-expensive-ink/
https://unsplash.com/photos/brown-wooden-surface-5fIoyoKlz7A