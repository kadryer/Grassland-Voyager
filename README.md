# Kara's Grassland Voyager

## Play the Game
**Unity Play Link**: [Kara's Sprite Flight](https://play.unity.com/en/games/172eff36-98a6-439d-9a1e-08eba3300f5b/karas-sprite-flight)

## Game Overview
In this game, you control a car as it moves across some rolling plains. Your car is initially weak, but you earn cash by going farther to progressively increase your car's capacity to go further.

### Controls
- W: Move Forward
- S: Move Backward
- D: Tilt Forward
- A: Tilt Backwards

### How to Play
The game starts immediately upon loading. Use the WASD keys to move forward. The distance you traverse correlates to how much money you earn per round. You will inevitably run out of fuel, in which case the round will end and the game will prompt you to go again or to buy upgrades. 

## Base Game Implementation

### Completion Status
- [x] Levels
- [x] Sprites
- [x] Prefabs
- [x] Colliders
- [x] Rigidbodies
- [x] Triggers
- [x] UI Text
- [x] Sprite Movement
- [x] Particle System
- [x] GameObject Management
- [x] Game Release

### Known Bugs
- Odd Camera Shifts at high speeds and at round start.
- Angular velocity applied to car at high speeds.

### Limitations
- I couldn't design all upgrades, so there is currently room for expanse.
- I could only design a level to go so far

## Extensions Implemented

### 1. [Advanced Features / Menu System] (2 points)
**Implementation**: Created a menu system to purchase upgrades.

### 2. [Creativity & Innovation / Original Art/Assets] (2 points)
**Implementation**: The terrain and the vehicle were hand-made.

## Credits
- [Liquid Gas Texture](https://www.123rf.com/photo_62219574_yellow-orange-digitally-rendered-fractal-seamless-texture-usable-as-surface-of-honey-oil.html)
- [Gas Can Texture](https://www.flaticon.com/free-icon/gas-can_8809297)

## Reflection
### Game Description
The objective of the game is to go as far as you can and earn as much money as possible. There is no explicit win or lose condition, though players will "lose" a round by inevitably running out of gas. The engagement of the game is found through advancing to new parts of the level, experiencing the upgrade of your vehicle, and getting to the extra gas can just in time.
### Technical Implementation
The Player object holds the objects that make up the vehicle, including the back and front wheels, which manage contact with the ground, and the body, which is responsible for movement, and holds the Cinemachine camera.
The UI object holds the individual user interfaces that the player can encounter, including the GameScreen (what is seen during the round), the RestartScreen (the end-of-round recap with buttons to restart or go to the shop), and the ShopScreen (the menu to buy upgrades from and play again).
The Fuels object manages the Gas Cans and also holds the individual gas cans, which each can be interacted with by the vehicle to refill the fuel tank. 
### Future Development Plan
The next steps of this game is to fix the odd issues as mentioned above, followed by expanding the map, and adding new maps with other themes and configurations. Furthermore, I want to redesign the Player structure such that the physics work more like an actual car (instead of a brick with a "go forward" button), to include more vehicular upgrades such as suspension. 
### Development Reflection
This project basically sums up the entire extent of my Unity knowledge and experience up to this point. It has been great practice to work with the Unity classes and have better intuition. Furthermore, this is my first experience with user interfaces, which was quite a lot to take in. In the future, I will have to make better use of decomposition, because my code is relatively high-spaghetti. 