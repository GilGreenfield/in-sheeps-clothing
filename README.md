# In Sheep's Clothing

A first-person horror game made in Unity. You are a farmer, your sheep have escaped at night, and one of the dark shapes out there is not a sheep.

**[Play it in your browser](https://giligreen.itch.io/insheepsclothing)**

![The flashlight reveals a wolf](docs/wolf.jpg)

## How to play

In the dark, sheep and wolves look the same. Shine the flashlight on a shape to find out what it is:

- **It's a sheep:** it runs away. Catch it with the rope.
- **It's a wolf:** it attacks. Shoot it, fast.

Catch every sheep and shoot every wolf to finish a level. You lose if a wolf reaches you, or if you shoot a sheep.

| Control | Action |
|---|---|
| W A S D | Move |
| Mouse | Look around |
| 1 / 2 / 3 | Flashlight / rope / rifle |
| Left click | Use the tool in your hand |

| | |
|---|---|
| ![Catching a shape with the rope](docs/rope.jpg) | ![Game over screen](docs/game-over.jpg) |
| ![Level complete screen](docs/level-complete.jpg) | |

## The code

This repository holds the game's C# scripts. The full Unity project is not included, because it contains Asset Store files that can't be shared here.

| Script | What it does |
|---|---|
| `Logic.cs` | Sets up the 6 levels, spawns animals at random points, checks for win and loss |
| `PlayerController.cs` | Movement, camera, switching tools, shooting |
| `SheepScript.cs` | Sheep behavior: notices the player, runs from the light, gets caught |
| `WolfScript.cs` | Wolf behavior: disguised as a sheep until lit or shot, then attacks |
| `FlashLight.cs`, `LightCollider.cs` | The flashlight, and detecting what its beam hits |
| `Rope.cs` | Throwing the rope and pulling animals in |
| `Bullet.cs`, `HitSelfDestruct.cs` | Bullets and hit effects |
| `WolfAttack.cs` | An attacking wolf that chases the player |
| `SoundManager.cs`, `ScenesMover.cs` | Music fades and moving between scenes |

## Known bug

From level 2 on, killing a wolf before catching all the sheep can make the level impossible to finish.

**Cause:** `Bullet.cs` adds to the wolf counter on every hit, but wolves in these levels take 3 hits to kill. After one wolf the counter is 3 instead of 1, and the win check in `Logic.cs` needs the numbers to be equal.

**Fix (not applied yet):** count the wolf once, when it dies in `WolfScript.cs`, instead of on every hit.

## Credits

Designed and developed by Gil Greenfield, 2024. Some of the code was written with AI assistance. The 3D characters and the music are from the Unity Asset Store.
