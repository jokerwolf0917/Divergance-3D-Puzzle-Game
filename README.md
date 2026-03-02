# Divergance 🦊 - 3D Puzzle Adventure Game

**👉 [Click Here to Watch the Technical & Gameplay Demo on YouTube](https://youtu.be/pgH6hxdcpQo)**

> **⚠️ Repository Note:** > This repository serves as a code portfolio containing the **Core C# Source Code** for the *Divergance* project. Due to the massive size of the original Unity project (over 6GB of high-poly models, URP lighting data, and 4K textures), the visual assets have been excluded to keep the repository clean. Please refer to the YouTube video linked above for the complete gameplay and visual showcase.

## 📖 Project Overview
*Divergance* is a 3D adventure puzzle game built with Unity3D. Set in a magically corrupted forest, the player controls a fox navigating through highly atmospheric URP-rendered environments. The game focuses on puzzle-solving, stealth mechanics, and narrative discovery through seamless scene transitions and intelligent enemy AI.

## 🛠️ Core Architecture & Scripts

Based on the extracted source code in this repository, the project demonstrates proficiency in several advanced Unity programming paradigms:

* **Finite State Machine (FSM) & NavMesh AI (`enemycontroller.cs`):** Implemented a robust FSM to control enemy behaviors (`GUARD`, `PATROL`, `CHASE`, `DEAD`). The AI utilizes Unity's NavMeshAgent to dynamically generate patrol waypoints and chase the player upon detection.
* **Generic Singleton Pattern (`Singleton.cs`, `GameManager.cs`):** Constructed a generic Singleton pattern (`Singleton<T>`) to ensure the `GameManager` persists across scenes without duplication. This manages global player states and game lifecycles efficiently.
* **Seamless Portal Transition System (`SceneControllerW.cs`, `TransitionPoint.cs`):** Developed a custom teleportation logic handling both intra-scene (same scene) and inter-scene (different scenes) transitions. Uses Coroutines (`IEnumerator`) and asynchronous loading to ensure smooth gameplay flow without freezing.
* **Data-Driven Character Attributes (`CharacterData_SO.cs`, `CharacterStats.cs`):** Utilized `ScriptableObject` to decouple character stats (Health, Defence) from behavior scripts, allowing for easier balancing and memory-efficient data management.
* **Coroutine Dialogue System (`DialogSystem.cs`):** Built an asynchronous UI framework utilizing C# Coroutines to read text files line-by-line, creating a dynamic typewriter effect for NPC interactions.

## 📂 Directory Structure

* `CharacterData_SO.cs` / `CharacterStats.cs` - ScriptableObject data containers and stat handlers.
* `enemycontroller.cs` - Core FSM and NavMesh logic for enemies.
* `GameManager.cs` / `Singleton.cs` - Global state controllers.
* `SceneTransitions/` - Contains portal triggers, fade UI effects, and destination tags logic.
* `part1/` to `part4/` - Level-specific interaction scripts and mechanics.

---
*Developed by Alyx Wang*