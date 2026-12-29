# Chill Fishing

Arcade fishing game made in Unity: drop the hook into the deep, bring up as many fish as you can, then slice them in the air with your mouse to earn money.

Solo project made in three days in December 2024. Fish drawn by Jules Nagorniewicz.

## What I programmed

- **Hook:** it [goes down](Assets/Scripts/FishingRod/HookMovement.cs) while following the mouse, then turns back at the first catch or at the maximum depth.
- **Fish:** they [swim, hang on the hook, fly out of the water and get sliced](Assets/Scripts/Fish/Fish.cs). A [spawner](Assets/Scripts/Fish/FishSpawner.cs) mixes the species and spaces them out in depth.
- **Species as data:** each one is an [asset](Assets/Scripts/ScriptableObjects/FishData.cs) with its sprites, its price and the number of slices it needs.
- **Events:** the camera, the hook, the fish and the managers react to four [events](Assets/Scripts/Managers/EventManager.cs): caught, launched, sliced and end of the round.
- **Camera and slash effect:** the [camera](Assets/Scripts/Camera/CameraMovement.cs) follows the hook, then zooms out when the fish fly. A [trail](Assets/Scripts/FX/DynamiceSlashEffect.cs) follows the mouse and fades out.
- **Collection:** each species stays a [shadow](Assets/Scripts/Managers/CollectionManager.cs) until the player slices one.

## Controls

Mouse to steer the hook, left click to start and to slice, Escape to pause.

## Open the project

Unity 2022.3.46f1, scene `Assets/Scenes/Game`.
