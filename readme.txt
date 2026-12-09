#
## SPRINT_0

My program opens up a window that allows a player to move around within it.
The player has acceleration built in and is able to build velocity in 8 directions cardinals and their 45 degree angles until max speedos reached this should go from 0-100 in .2 seconds if my math is right.
Holding the leftmousebutton starts an attack animation and hitting k kills the character.
There is no current way to revive the character so the program is essentially over if k is pressed. You may hit escape to exit it. 
The character faces independently of the movement direction and is only concerned with the mouse, the sprite can only face left or right. T
hitting i will swap the terrain to ice hitting f will change it to swamp and hitting t will turn it to stone. these are for testing and will be swapped to something else when the game is finished.
rightclicking on a chest will add a random custom item to your player there are 2 currently.
these items can be activated by 1 and 2 keys one item will give a permenant speed/acceleration boost for your terrain the other lets you shoot fireballs every 3 seconds.
item effects are reset when swapping terrains.


Chatgpt was used heavily to help me debug things as well as helped  stop other animations from interrupting attack and death animations
it also slightly helped me with the movement logic (deltatime) though it only wrote one line that i later modified and expanded upon. 
I also used it to find useful monogame functions such as spriteeffects. 


## SPRINT_2

For Sprint 2, the group set out to implement a good portion of the functionality necessary for the project.
Items that were planned to be tackled as well as the group members in charge of implementing them and their
reviewer: 

Environment Items: Implemented by Connor, Reviewed by Benjamin
Inventory HUD Items: Implemented by Jackson, Reviewed by Connor
HUD Elements: Implemented by Xu, Reviewed by Erik
Enemies: Implemented by Benjamin, Reviewed by Jackson 
Sound Effects: Implemented by Erik, Reviewed by Xu 

Program controls.
Press q to revive
When item is in inventory press coressponding num key to activate it, most items have cooldowns, the item flashes blue when off cooldown
Player movement now also can be controlled by Arrow keys.


There is a known issue with the collision detection between the pushable block and the
player as well as the wall and the pushable block. There is another know bug where enemies
can be spawned in environment tiles and be trapped.

Chests can be opened using the right mouse button if you are within a certain range(300). Items 
such as the magic sword, fireballs, and shield of invulnerability are contained in the chests.

There are 4 enemy types, basic, chaser, fleeing, and erratic. currently all have the same sprite but different AIs.
Fleeing enemies can launch fireballs at player when within 950 units.


## SPRINT_3
Hold F1 for collision detection debugging
hold g when chest is in room to fill inventory with items for testing

Room creation and level loading:
The room is created to fit the game's virtual screen using 64-by-64 tiles. RoomLoader first tries to load Content/rooms/exampleRoom.txt 
(or exampleRoom.txt, depending on the working directory). The text file defines the room as a grid of characters, with each supported 
character representing a tile type. If loading fails, the game generates a fallback room with boundary walls. There is an issue where content
sometimes needs to have the room added back as a copy in order to accept it.

Sprint 3 includes room/level progression through stairs, a rupee counter and HUD, collision-debugging overlays, and an autoomatically 
adjusting window with a constant resolution.

There is now a boss enemy that exists only in swamp terrain, it has multiple moves and phases. All enemies have there own sprites now,
all of which share the same format, the boss has extra sprites added on top of this format. Boss sprite is 128-by-128 pixels while normal
enemies are 64-by-64 pixels.

There are now 6 new items in the game, the robe of invisibilty, magic armor, panacea bottle, deck of cards, boomerang, and magic attack buff.

There is a known issue in which a pushable block can be pushed into an enemy trapping them inside the block.

##SPRINT_4
press b when you have a bomb in your inventory to place a bomb.
when close to the old man npc in the spawn room press e to open the shop then the coorresponding num key to buy an item if you have enough rupees.

a menu has been added that you can access by pressing escape, or when you load into the game, there are currently no options in the settings menu however 
there is start, quit, restart, exit to main menu, and resume options depending where you access it from.

there is now a dungeon layout that has multiple rooms each with their own tiles, terrains, and enemies. some doors need keys or diamond keys to open. some you need to kill all enemies in the room. 
some are secret doors that bombs can open.

there is a shopkeeper in the starting room that sells objects for rupees.

there is a compass object that appears in the hud that you can aquire from the shopkeeper, it will point to a diamond key needed to open the door behind the boss.

when you place a bomb near the correct wall (unmarked) it will open a secret door. (at the top of the room whith the diamond key in the middle of the wall place a bomb)

HUDS have been updated to show the number of bombs and new health you have. 


#sprint 5
achievments have been added to the game, they can be accessed by the main menu.

settings have been added they can be used to adjust keybindings and volume.
a relic has been added at the endo of the game that is the final goal of the player. picking it up displays a victory screen.

menu style has been updated to be more visually appealing.

Level 2 has been added with its own boss. the compass works on this level to pinpoint the boss room.
the stone boss mimics your abilitys and can spawn statues.

a boomerng item has been added that bounces around walls and passes through enemies.

duplicate sprite items have been given a red tint to make them easier to identify.

the inventory now works more like zelda. press tab to open the inventory screen, the game is paused while it is open.
pick an item with the arrow keys/wasd, the 1-8 keys, or by clicking on it, then press tab or escape to close the screen.
press space to use the selected item, it is shown in the item box next to the sword box in the hud and flashes blue when it is ready to use again.
the number keys no longer use items, so they no longer clash with the shop and chest keys.
the inventory screen also shows if you have the map and compass, your rupees, bombs, keys, and diamond keys, and the dungeon map for the current level (buy the map from the shopkeeper to see every room).
tab and space can be changed in settings > keybindings, and changing the bomb key there now works.

major refactoring has been done.

win+R %APPDATA%\3902sprint0\achievements to find achievment file.