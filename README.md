# CCT382 – Final Portfolio

**Developer:** Haotian Ye  
**Institution:** University of Toronto Mississauga  
**Engine:** Unity  
**Language:** C#

## Project Overview

This project is a third-person tactical combat prototype integrating three major milestones developed throughout CCT382. It combines responsive character movement, modular combat mechanics, enemy artificial intelligence, and environmental design into a complete interactive encounter.

## Milestone 1 – Character Controller

- Third-person character movement
- Walking, sprinting, jumping, and dodging
- Unity Input System
- Animator-based movement transitions
- Cinemachine third-person camera

## Milestone 2 – Hero Mechanic

- Melee combat system
- ScriptableObject-based attack configuration
- Attack damage, range, and cooldown
- Attack animations and sound effects
- Hit feedback and cooldown interface

## Milestone 3 – Encounter AI

- Three-room tactical environment
- NavMesh-based enemy navigation
- Dynamic obstacle avoidance
- Raycast-based enemy detection
- Five-state enemy finite state machine
- Color-coded enemy behavior
- Player and enemy health systems
- Victory, defeat, and restart functionality
- Bloom and color grading

## Controls

| Input | Action |
| --- | --- |
| W, A, S, D | Movement |
| Mouse | Camera control |
| Left Shift | Sprint |
| Space | Jump |
| F | Attack |
| R | Restart encounter |

## Technical Architecture

The project uses a modular architecture that separates player movement, combat, enemy behavior, and interface management.

- Player Controller: manages movement and player input.
- Combat System: handles attack detection, damage, and cooldown.
- ScriptableObjects: store configurable gameplay data.
- Enemy AI: manages navigation, detection, and behavioral states.
- Health System: manages player and enemy health.
- Encounter Manager: handles victory, defeat, and restart conditions.
- UI System: communicates health, cooldown, and encounter results.

### Enemy AI States

Patrol → Alert → Chase → Attack

When the enemy loses sight of the player, it enters the Investigate state and searches the last known position.

## How to Run

1. Clone or download this repository.
2. Open Unity Hub.
3. Add the downloaded project folder.
4. Open the project using the Unity version specified in ProjectSettings/ProjectVersion.txt.
5. Locate and open the Milestone3_Encounter scene.
6. Press Play to start the encounter.

## Project Structure

- Assets: Scripts, scenes, models, animations, audio, and gameplay assets.
- Packages: Unity package dependencies.
- ProjectSettings: Unity project configuration.

## Design Philosophy

The project focuses on responsive controls, clear gameplay feedback, modular systems, and meaningful tactical decisions. Its primary goal is to demonstrate how individual gameplay mechanics can work together to create a complete interactive experience.

## Gameplay Showcase

Gameplay previews and the final showcase demonstrate character movement, combat mechanics, enemy navigation, and tactical encounters.

## Credits

Developed by Haotian Ye for CCT382 at the University of Toronto Mississauga.

Unity and third-party assets remain subject to their respective licenses.
