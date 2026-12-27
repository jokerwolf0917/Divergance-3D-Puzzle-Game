# Divergance 🦊 - 3D Puzzle Adventure Game

**👉 [Click Here to Watch the Technical & Gameplay Demo on YouTube](https://youtu.be/pgH6hxdcpQo)**

> **⚠️ Repository Note:** This repository serves as a code portfolio containing the **Core C# Source Code** for the *Divergance* project. Due to the massive size of the original Unity project (over 6GB of high-poly models, URP lighting data, and 4K textures), the visual assets have been excluded to keep the repository clean. Please refer to the YouTube video linked above for the complete gameplay and visual showcase.

## Review and running the original project

This public repository is a source-code extract, not a complete Unity project. It contains C# scripts and their Unity metadata, but no `ProjectSettings/`, `Packages/`, scenes, prefabs, or bundled visual assets. There is no standalone build in the GitHub Releases section. Watch the gameplay video for the full showcase; to run the scripts as gameplay, open the original Unity project with its matching Unity version and dependencies.

## 📖 Project Overview
*Divergance* is a 3D adventure puzzle game built with Unity3D. Set in a magically corrupted forest, the player controls a fox navigating through highly atmospheric URP-rendered environments. The game focuses on puzzle-solving, stealth mechanics, and narrative discovery through seamless scene transitions and intelligent enemy AI.

## 🛠️ Core Architecture & Scripts

Based on the extracted source code in this repository, the project demonstrates proficiency in several advanced Unity programming paradigms:

* **Finite State Machine (FSM) & NavMesh AI (`enemycontroller.cs`):** Implemented a robust FSM to control enemy behaviors (`GUARD`, `PATROL`, `CHASE`, `DEAD`). The AI utilizes Unity's NavMeshAgent to dynamically generate patrol waypoints and chase the player upon detection.
* **Generic Singleton Pattern (`Singleton.cs`, `GameManager.cs`):** Constructed a generic Singleton pattern (`Singleton<T>`) to ensure the `GameManager` persists across scenes without duplication. This manages global player states and game lifecycles efficiently.
* **Seamless Portal Transition System (`SceneControllerW.cs`, `TransitionPoint.cs`):** Developed a custom teleportation logic handling both intra-scene (same scene) and inter-scene (different scenes) transitions. Uses Coroutines (`IEnumerator`) and asynchronous loading to ensure smooth gameplay flow without freezing.
* **Data-Driven Character Attributes (`CharacterData_SO.cs`, `CharacterStats.cs`):** Utilized `ScriptableObject` to decouple character stats (Health, Defence) from behavior scripts, allowing for easier balancing and memory-efficient data management.
* **Coroutine Dialogue System (original project; not part of this extract):** Built an asynchronous UI framework utilizing C# Coroutines to read text files line-by-line, creating a dynamic typewriter effect for NPC interactions.

## Stealth AI upgrade

The enemy now follows an explicit **Guard/Patrol → Chase → Investigate → Return** loop. Once line of sight is lost, it goes to the last observed player location instead of knowing the hidden player's new position. There it searches for the configured `lookAtTime`, returns to its original home, and resumes guard or patrol. Reacquisition interrupts both investigation and return. A travel timeout handles unreachable targets/home positions without leaving the state machine stuck indefinitely.

The existing `enemycontroller` component and serialized fields (`sightRadius`, `isGuard`, `lookAtTime`, `patrolRange`) remain. Add `EnemyAwareness.cs` alongside the upgraded controller when transferring these scripts into the original Unity project (keep both .meta files). In the Inspector:

- Set `fieldOfView` (e.g. 120°) for directional perception, and `eyeHeight` relative to the enemy pivot.
- Set `playerLayers` to include player colliders; set `occlusionLayers` to wall/terrain layers only, excluding the enemy and player. With the default 360°/empty occlusion mask the old proximity-detection setup still works, and investigation/return are active.
- Adjust `travelTimeout` to bound an unreachable investigation or return, and `repathInterval` to control pursuit path update frequency.
- Keep the player hierarchy tagged `Player`, a baked NavMesh, and any Animator's existing `Walk`, `Chase`, `Follow` bools. The controller selects reachable patrol points and scans once per update; normal collider scans use a reusable buffer, with a fallback when it is full.

The real state machine is engine-independent C# and has a dependency-free test executable. From the source repository root, with the .NET 8 SDK:

```sh
dotnet run --project tools/awareness-tests/Awareness.Tests.csproj
```

This exercises the same decision code the Unity component uses, but does **not** exercise physics, NavMesh, animation, or scene assets. The `tools/` test harness belongs outside the original Unity Assets folder.

Manual Play Mode checks for the original project:

1. With a wall in `occlusionLayers`, hide the player behind it while inside the radius and cone; the enemy should not acquire an unseen player.
2. Enter the sight cone, then move behind cover; the enemy should go to the last visible position, pause for `lookAtTime`, and return. Reappear during search/return to restart pursuit.
3. Repeat with a guard and a patroller; guard stops at home and patrol picks a reachable waypoint. With a blocked destination it should leave the investigation/return state after its timeout.
4. Confirm the existing Animator bools produce the intended movement/search animations. Check multiple player child colliders and a crowded detection region.
5. Verify a narrow layer mask and the default proximity-compatible setup separately. Existing health logic may call the component's explicit `MarkDead()`; this upgrade does not wire it into a new combat system.

## Manual scene-transition regression checks (original Unity project)

Use the original project to check these cases after integrating the C# changes:

1. Walk to a same-scene portal and press **E**: the registered player should move to the requested destination, with a previously disabled NavMeshAgent remaining disabled.
2. Press **E** repeatedly during a different-scene portal: only one transition should run and one player should be instantiated by the controller.
3. Configure a portal with an invalid scene name, missing prefab, or missing destination: the controller should warn rather than dereference a null destination; invalid scene names and missing prefabs should not unload the current scene.
4. For same-scene movement without a registered player, the controller should warn and remain usable for a later valid transition.
5. In a destination scene with a missing destination marker, a warning should appear instead of a null-reference exception; add the intended destination marker to make that portal playable.

These are manual Play Mode checks to perform with the complete project; this extract cannot run them independently.

## 📂 Directory Structure

* `CharacterData_SO.cs` / `CharacterStats.cs` - ScriptableObject data containers and stat handlers.
* `enemycontroller.cs` - Core FSM and NavMesh logic for enemies.
* `GameManager.cs` / `Singleton.cs` - Global state controllers.
* `SceneTransitions/` - Contains portal triggers, fade UI effects, and destination tags logic.
* `part1/` to `part4/` - Level-specific interaction scripts and mechanics.

---
*Developed by Alyx Wang*