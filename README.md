# Letter Recognition Mini Game

A Unity-based educational mini-game developed as part of a **Game Design & Technical Assessment**.

Designed for **children aged 3–6 years**, the game encourages early letter recognition through engaging visuals, audio feedback, and simple interactions.

---

# 🎮 Play the Game

### WebGL Build

👉 **Play Online:**  
https://play.unity.com/en/games/e21832f8-f1e6-4e80-ab24-43e8bb2895e2/new-folder
---

# 🎥 Gameplay Demo


https://github.com/user-attachments/assets/9c359d3a-8128-4518-be95-de8823eb2fc6


---

# 📸 Screenshots

## Main Menu

<img width="1920" height="966" alt="Assessment - Main Menu - Web - Unity 6 3 LTS (6000 3 11f1) _DX12_ 15-07-2026 11_03_46 AM" src="https://github.com/user-attachments/assets/2e5c88a1-5a7b-4b23-9a57-c1c847e68cc8" />

---

## Gameplay

<img width="1920" height="966" alt="Assessment - Main Menu - Web - Unity 6 3 LTS (6000 3 11f1) _DX12_ 15-07-2026 11_04_31 AM" src="https://github.com/user-attachments/assets/50a018c9-f8d6-491a-b3fe-d2670809b593" />
---

## Success Screen

<img width="1920" height="966" alt="Assessment - Main Menu - Web - Unity 6 3 LTS (6000 3 11f1) _DX12_ 15-07-2026 11_05_02 AM" src="https://github.com/user-attachments/assets/7e022353-61e7-4bd0-8d45-e01efe4fad88" />

---

# Overview

The player helps a friendly cat teacher find every occurrence of a target letter displayed on a classroom blackboard.

The game focuses on positive reinforcement through animations, sound effects, particle effects, and simple interactions suitable for preschool children.

---

# Gameplay Flow

1. Launch the game from the **Main Menu**.
2. The Cat enters its **Start/Prompt** state.
3. Letters animate onto the blackboard.
4. The player taps every target letter.
5. Correct selections:
   - Play a correct sound effect.
   - Trigger a particle effect.
   - Animate and remove the letter.
6. Incorrect selections:
   - Play an incorrect sound.
   - Shake the selected letter.
7. Once every target letter has been collected:
   - Victory music plays.
   - The Cat enters its celebration state.
   - A Success Panel appears with replay and quit options.

---

# Features

## Gameplay

- Randomized letter spawning
- Multiple target letters
- Correct and incorrect feedback
- Win condition after collecting all target letters

## UI

- Responsive Canvas
- Animated Main Menu
- Animated Success Screen
- Interactive buttons with hover and click effects

## Audio

- Gameplay background music
- Victory music
- Correct selection SFX
- Incorrect selection SFX

## Visual Effects

- DOTween spawn animations
- Floating idle animation
- Scale pop animation
- Shake animation
- Particle VFX on correct selections
- Success panel animation

## Companion Character

The Cat companion supports three gameplay states:

- Start / Prompt
- Waiting
- Celebrate

The animation controller and scripting logic have been implemented.

Due to the assessment timeframe, the final sprite animation assets were not completed, so placeholder visuals are currently used.

---

# Project Architecture

The project follows a modular architecture with each script having a single responsibility.

| Script | Responsibility |
|---------|----------------|
| GameManager | Controls game flow and win condition |
| LetterSpawner | Generates and randomizes letters |
| LetterTile | Handles letter interactions |
| CatController | Controls companion character states |
| AudioManager | Handles music and sound effects |
| UIManager | Controls success panel |
| MenuAnimation | Main menu animation |
| UIButtonEffect | Button animations |
| MainMenu | Main menu navigation |
| SuccessPanel | Replay and quit functionality |

---

# Technologies Used

- Unity 6
- C#
- DOTween
- TextMesh Pro

---

# Folder Structure

```
Assets
├── Animations
├── Audio
├── Prefabs
├── Resources
├── Scenes
│   ├── Main Menu
│   └── GameScene
├── Scripts
├── Sprites
├── VFX
└── UI

Screenshots
├── main-menu.png
├── gameplay.png
├── correct-letter.png
└── success-screen.png
```

---

# Design Decisions

### Modular Architecture

Gameplay systems are separated into dedicated scripts to improve readability and maintainability.

Examples:

- Letter generation → `LetterSpawner`
- Letter interaction → `LetterTile`
- Audio → `AudioManager`
- UI → `UIManager`
- Game flow → `GameManager`

---

### Singleton Managers

`GameManager` and `AudioManager` use the Singleton pattern so they can be accessed globally without repeatedly searching for references.

---

### DOTween

DOTween is used throughout the project to create smooth animations including:

- Letter spawn animations
- Idle floating
- Button hover effects
- Success panel animation
- Celebration effects

---

# Known Limitations

Due to the **3-day assessment timeframe**, the following planned features were not completed:

- Final animated cat sprite assets
- Voice-over or speech bubble prompts
- Multiple gameplay rounds with different target letters

The scripting and architecture supporting these features have already been implemented and can be extended by replacing the placeholder assets.

---

# How to Run

1. Open the project in **Unity 6**.
2. Open the **Main Menu** scene.
3. Press **Play**.
4. Click **Play** to begin.

---

# Repository

This repository includes:

- Assets
- Packages
- ProjectSettings

Unity-generated folders such as **Library**, **Temp**, **Logs**, and **Build** are excluded using the official Unity `.gitignore`.

---
