# FlappyIrem

> **A personalized 2D infinite runner game developed with Unity & C#.**

![Unity](https://img.shields.io/badge/Unity-2021.3%2B-black?style=flat&logo=unity)
![Language](https://img.shields.io/badge/Language-C%23-blue?style=flat&logo=csharp)
![License](https://img.shields.io/badge/License-MIT-green)
![Status](https://img.shields.io/badge/Status-Prototype-orange)

## Abstract

**FlappyIrem** is a recreational software project developed to explore 2D game mechanics within the Unity Engine environment. Inspired by the mechanics of the renowned mobile game *Flappy Bird*, this project implements core gameplay loops including physics-based character movement, procedural obstacle generation, and collision detection systems.

The distinct feature of this iteration is the personalization of the player character, replacing the traditional sprite with a custom avatar representing the developer, adding a unique and humorous layer to the user experience.

## Technical Specifications

This project demonstrates the following technical concepts:

* **Engine:** Unity (2D Core)
* **Scripting Language:** C# (.NET Standard)
* **Physics System:** Unity Rigidbody2D & BoxCollider2D for gravity simulation and collision handling.
* **UI Management:** Canvas system for score tracking and "Game Over" states.
* **Asset Management:** Custom sprite integration and animation controllers.

## Gameplay Mechanics

The objective is to navigate the protagonist through a series of endless pipes without contact.

* **Gravity Control:** The player applies an upward force (velocity) to the character to counteract gravity.
* **Collision System:** Any contact with the ground or pipes triggers the `GameOver()` function.
* **Scoring:** Passing through the trigger zone between pipes increments the integer score value.

## Installation & Setup

To run this project locally for development or testing purposes:

1.  **Prerequisites:** Ensure you have Unity Hub and a compatible Unity Editor version installed.
2.  **Clone the Repository:**
    ```bash
    git clone [https://github.com/iremkalayci/FlappyIrem.git](https://github.com/iremkalayci/FlappyIrem.git)
    ```
3.  **Open in Unity:**
    * Launch Unity Hub.
    * Click `Add` and select the cloned folder.
    * Open the project.
4.  **Play:** Open the `SampleScene` (or `MainScene`) in the `Assets/Scenes` folder and press the **Play** button.

## Controls

| Input | Action |
| :--- | :--- |
| **Space Bar** | Jump / Flap |
| **Mouse Left Click** | Jump / Flap |

## Project Structure

```text
FlappyIrem/
├── Assets/
│   ├── Scenes/       # Game levels
│   ├── Scripts/      # C# Logic (PlayerController, Spawner, etc.)
│   ├── Sprites/      # Character and Environment assets
│   └── Prefabs/      # Reusable GameObjects (Pipes)
├── Packages/         # Unity Dependencies
└── ProjectSettings/  # Configuration files