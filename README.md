# Choo Choo Horror

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Choo-Choo-Horror/)**

A first-person horror game built in Unity, set in an abandoned hospital stalked by a spider-train monster. Explore dark wards and a morgue, solve item-based puzzles and avoid the enemy to escape.

## Gameplay / Features

- First-person exploration with mobile joystick and button controls
- Enemy AI with patrol modes, reactions, waypoints and interaction points
- Inventory system with item database, slots and drag-and-drop items
- Interactable doors, automatic doors, triggers and item spawners
- Security camera/computer system and scanline video effects
- Multiple scenes: Splash, MainMenu, GameStartScene, School_Demo and Morgue levels
- Main-menu cutscene, ambient horror audio and scene transitions
- EasyMobile integration for ads, with daily notifications

## Tech Stack

- Unity 2021.3.12f1
- C#
- TextMesh Pro, Unity UI (uGUI)
- EasyMobile and Google Mobile Ads (AdMob)

## Project Structure

- `Assets/Abandoned Hospital/HE Project/Scripts/` — enemy, player, inventory, interactables and game control
- `Assets/Abandoned Hospital/HE Project/Scenes/` — splash, menu and level scenes
- `Assets/Models/`, `Assets/Spiders/`, `Assets/Sound/`, `Assets/UI/` — monster, environment and UI content
- `Assets/EasyMobile/` — mobile services and ads
- `Packages/` and `ProjectSettings/` — Unity package and project configuration

## Getting Started

1. Open the project in Unity 2021.3.12f1 (or a compatible 2021.3 LTS version).
2. Open `Assets/Abandoned Hospital/HE Project/Scenes/Splash.unity`, the first scene in the build settings.
3. Press Play in the editor, or build for Android/iOS from Build Settings.

## Notes

- AdMob ad-unit IDs in this repository are placeholders — replace them with your own IDs before publishing.
