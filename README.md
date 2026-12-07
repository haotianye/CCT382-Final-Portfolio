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

### Gameplay Preview

![Character Controller](Previews/Milestone1.gif)

## Milestone 2 – Hero Mechanic

- Melee combat system
- ScriptableObject-based attack configuration
- Configurable attack damage, range, and cooldown
- Attack animations and sound effects
- Hit detection and visual feedback
- Attack cooldown interface

### Gameplay Preview

![Combat Mechanic](Previews/Milestone2.gif)

## Milestone 3 – Encounter AI

- Three-room tactical environment
- NavMesh-based enemy navigation
- Dynamic obstacle avoidance
- Raycast-based enemy detection
- Five-state enemy finite state machine
- Color-coded enemy behavior
- Tactical cover and spatial decision-making
- Player and enemy health systems
- Victory, defeat, and restart functionality
- Bloom and color grading

### Gameplay Preview

![Tactical Encounter](Previews/Milestone3.gif)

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

| System | Responsibility |
| --- | --- |
| Player Controller | Manages movement and player input |
| Combat System | Handles attack detection, damage, and cooldown |
| ScriptableObjects | Store configurable gameplay data |
| Enemy AI | Manages navigation, detection, and behavioral states |
| Health System | Manages player and enemy health |
| Encounter Manager | Handles victory, defeat, and restart conditions |
| UI System | Displays health, cooldown, and encounter results |

### System Architecture

```mermaid
flowchart TD
    A[Player Input] --> B[Player Controller]
    A --> C[Combat System]
    D[ScriptableObject Data] --> C
    C --> E[Enemy Health]
    F[Enemy AI] --> G[NavMesh Navigation]
    F --> H[Player Detection]
    F --> I[Player Health]
    E --> J[Encounter Manager]
    I --> J
    J --> K[User Interface]
```

### Enemy AI States

The enemy AI uses a finite state machine with five behavioral states.

| State | Behavior |
| --- | --- |
| Patrol | Moves between predefined patrol points |
| Alert | Responds to initial player detection |
| Investigate | Searches the player's last known position |
| Chase | Actively pursues the player |
| Attack | Attacks the player when within range |

```mermaid
flowchart LR
    A[Patrol] --> B[Alert]
    B --> C[Chase]
    C --> D[Attack]
    D --> C
    C --> E[Investigate]
    E --> C
    E --> A
```

The enemy uses distance checks, viewing angles, and raycasting to detect the player. Environmental obstacles can block its line of sight, encouraging players to use cover and make tactical decisions.

## How to Run

1. Clone or download this repository.
2. Open Unity Hub.
3. Add the downloaded project folder.
4. Open the project using the Unity version specified in ProjectSettings/ProjectVersion.txt.
5. Wait for Unity to import the project assets and packages.
6. Locate and open the Milestone3_Encounter scene.
7. Press Play to start the encounter.

## Project Structure

```text
CCT382-Final-Portfolio/
├── Assets/
├── Packages/
├── ProjectSettings/
├── Previews/
│   ├── Milestone1.gif
│   ├── Milestone2.gif
│   └── Milestone3.gif
├── .gitignore
└── README.md
```

- Assets: Scripts, scenes, models, animations, audio, and gameplay assets.
- Packages: Unity package dependencies.
- ProjectSettings: Unity project configuration.
- Previews: Gameplay GIFs demonstrating the three milestones.

## Design Philosophy

The project focuses on responsive controls, clear gameplay feedback, modular systems, and meaningful tactical decisions.

Rather than relying on complex graphics or a large environment, the project demonstrates how a small number of well-connected gameplay systems can create an engaging interactive experience.

The development process emphasizes experimentation, technical problem-solving, iterative design, and the relationship between game mechanics and player experience.

## Development Progress

- Milestone 1: Character Controller – Completed
- Milestone 2: Hero Mechanic – Completed
- Milestone 3: Encounter AI – Completed
- Final Portfolio Integration – Completed

## Credits

Developed by Haotian Ye for CCT382 at the University of Toronto Mississauga.

Unity and third-party assets remain subject to their respective licenses.
