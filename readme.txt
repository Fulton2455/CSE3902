# Goal of the game

Fight through the dungeon, defeat the boss, and take the stairs to the next dungeon. Dying shows a death screen where you can restart or return to the main menu.
A second level adds a stone boss that copies the abilities you are carrying and can wake four stone statues. The compass points to the boss room on that level. The relic is placed in the room beyond the stone boss. By picking it up, the player will play the celebration animation and show the victory screen.

# Controls

Keyboard bindings can be changed in Settings > Keybindings. The defaults are listed here.

Action	                                Default
Move	                           WASD or arrow keys
Swing Sword                      Left mouse button [VERIFY]
Open or close the inventory            	  Tab
Use the selected item	                 Space
Select an inventory item	Arrow keys / WASD, number keys 1-8, or click
Place a bomb	                           B 
Open a chest	            Right click within range of the chest
Open the shop and buy	   E near the shopkeeper, then the number key for the item
Pause menu	                             Escape
Cheat Codes              Codes live in the CheatCodeSequences file 

## Testing and debug keys:
Hold F1	for a collision debug overlay
G (with a chest in the room) to fill the inventory with every item
K to kill the player 

## How to play

### The dungeon is a connected set of rooms. Some doors need a key or a diamond key, some open when every enemy in the room is dead, and some are secret doors that only a bomb will open.

### Place a bomb against an unmarked wall to open a secret door. In the room with the diamond key, place one at the top wall, in the middle.

### The shopkeeper in the first room sells items for rupees, including the compass (points to the boss room) and the map (shows every room on the inventory map).

### Press Tab to pause and open the inventory screen. It shows your items, rupees, bombs, keys, diamond keys, whether you have the map and compass, and the dungeon map for the current level. Press Space to use the selected item; it is shown in the item box next to the sword box and flashes blue when it is ready again. Number keys no longer use items, so they do not clash with the shop and chest keys.

### Rooms can have ice, swamp or stone floors, which change how you accelerate and move. Item effects reset when the terrain changes.

### Taking damage knocks you back, makes you flicker and gives you a short window of invulnerability.

## Features

### Player

Eight-direction movement with acceleration, plus four-way facing.
Sword attack with a hitbox that follows the facing direction.
Hurt, knockback and flicker feedback, a "use item" pose, an item pick-up celebration and a death animation.

### Enemies

Types: basic, chaser, fleeing (fires projectiles), erratic (flies over obstacles), toad boss, boss minions, stone boss and stone statues.
Each type is defined by its stats, its movement AI and a sprite sheet that follows a shared layout (64x64 for normal enemies, 128x128 for bosses).
The toad boss has several moves and phases. The stone boss mimics the abilities you carry (swords, fire scrolls, shield, robe, armor, panacea, deck of cards), summons statues as it loses health, and calls down falling-stone strikes.

### Items

Magic swords, fire scrolls, shield of invulnerability, robe of invisibility, magic armor, panacea bottle, deck of cards, boomerang (bounces off walls and passes through enemies), bombs, compass, map, keys and diamond keys.
Duplicate-sprite items get a red tint so they are easy to tell apart.

### Dungeon and UI

Multi-room dungeons with their own tiles, terrains and enemies, loaded from text files.
HUD showing health, rupees, bombs, keys and the selected item, plus the Zelda-style inventory screen.
Menus: main menu, pause, settings, achievements, death screen and victory screen.
Achievements are saved to %APPDATA%\3902sprint0\achievements.

## Design notes

AI was used extensively in debugging the project. ChatGPT models and Anthropic's Sonnet model were used.
The sprite sheets for the player and environment blocks were generated using the Sonnet model

Development history
Sprint 0. A single-room prototype with a controllable player, acceleration, an attack animation, terrain switching, chests and two items.
Sprint 2. Environment items, inventory HUD, HUD elements, four enemy types with different AIs, and sound effects.
Sprint 3. Text-file rooms and stair progression, rupees, debug overlays, a resizable window with a fixed virtual resolution, the toad boss, per-type enemy sprites, and six new items.
Sprint 4. Menus, a multi-room dungeon with keys and secret doors, bombs, the shopkeeper and compass, and an updated HUD.
Sprint 5. Achievements, settings, the relic and victory screen, level 2 with the stone boss, the boomerang, the Zelda-style inventory screen, increased player functionality among more major refactoring.