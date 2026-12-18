# Cubo

A 2D auto runner inspired by Geometry Dash. The player runs forward automatically, the only control is timing jumps to avoid spikes, pits, and moving hazards. Gravity portals flip the world mid-level, forcing the player to run on the ceiling. Reach the finish to complete the level.

## Gameplay
![Gameplay](images/1.png)

## Table of contents
1. [How to play](#how-to-play)
2. [Features](#features)
3. [Setup guide](#setup-guide)
4. [Code architecture](#code-architecture)
5. [Credits](#credits)

## How to play
| Input | Action |
|---|---|
| Space / Left click (hold) | Jump (holding jumps again on every landing) |

Reach the finish flag. Touching a spike or moving hazard, or falling into a pit restarts the level.

## Features
- **Autorun with jump timing**
- **Gravity portals** that flip gravity; jumping and ground detection keep working upside down
- **Moving hazards** with a simple patrol AI
- **Attempt counter** that persists across restarts
- **Progress bar** showing % of the level completed
- **Best progress saved** between sessions with `PlayerPrefs`
- **Win scene** showing how many attempts it took
- Pixel-art tiles with **Tiled draw mode** so floors repeat instead of stretching

## Level overview
![Level overview](images/2.png)

## Win scene
![Win scene](images/3.png)

## Setup guide

### Requirements
- **Unity 6** installed through Unity Hub
- Git

### Running the project
1. Clone the repo:
   ```bash
   git clone [https://github.com/nesmartinez1/Cubo]
   ```
2. In Unity Hub, click **Add → Add project from disk** and select the cloned folder. The first open takes a few minutes while Unity rebuilds the `Library` folder.
3. Open `Assets/Scenes/SampleScene` and press **Play**.

### Project settings this depends on
| Setting | Value | Why |
|---|---|---|
| Template | Universal 2D (URP) | 2D renderer, 2D lights, and post-processing |
| Player → Active Input Handling | **Both** | The scripts use the legacy `Input` class |
| Build Profiles → Scene List | `SampleScene` (0), `WinScene` (1) | Both scenes are loaded by name |
| Tags | `Hazard`, `Finish` | Used by the player to detect deaths and the finish |
| Layers | `Ground` | Used by the ground check so the player can only jump from floors |

## Code architecture

| Script | Functionality |
|---|---|
| `PlayerController` | Movement, jumping, ground check, detecting hazards and the finish |
| `GameManager` | Restarting, attempt count, progress, saving best progress, loading the win scene |
| `UIManager` | Displays attempts, best %, and the progress bar |
| `CameraFollow` | Keeps the camera on the player horizontally |
| `GravityPortal` | Flips the player's gravity on contact |
| `MovingHazard` | Patrols a hazard back and forth |
| `WinScreen` | Shows the attempt count and restarts the game |

### Design patterns
**Singleton.** `GameManager.Instance` gives the UI one well-known place to read game state. It is scene-scoped (no `DontDestroyOnLoad`), so every reload gets a fresh manager wired to that scene's objects.

**Observer (C# events).** `PlayerController` announces what happened; it doesn't know or care who listens:
```csharp
public static event Action Died;
public static event Action Finished;
```
`GameManager` subscribes when enabled and unsubscribes when disabled, because static events outlive the scene and would otherwise call a destroyed object:
```csharp
void OnEnable()
{
    PlayerController.Died += HandleDeath;
    PlayerController.Finished += HandleWin;
}

void OnDisable()
{
    PlayerController.Died -= HandleDeath;
    PlayerController.Finished -= HandleWin;
}
```

**Prefabs.** Spikes and portals are prefabs, so changing the sprite or collider once updates every copy in the level.

**Separating logic from visuals.** The portal and finish roots hold only the trigger collider and script; their visible shapes are child objects without colliders. The look can be changed freely without affecting gameplay.

### How it works: Jumping that works upside down
Instead of hard-coding "up", the jump goes against whatever direction gravity currently pulls:
```csharp
if (jumpHeld && IsGrounded())
{
    yVelocity = jumpForce * Mathf.Sign(rb.gravityScale);
}
```
The ground check does the same, casting a box toward the current "down":
```csharp
Vector2 down = rb.gravityScale > 0 ? Vector2.down : Vector2.up;
return Physics2D.BoxCast(center, boxSize, 0f, down, 0.1f, groundLayer);
```
So the gravity portal only has to flip one number:
```csharp
public void FlipGravity()
{
    rb.gravityScale = -rb.gravityScale;
}
```

### How it works: Patrol AI for moving hazards
`Mathf.PingPong` produces a smooth back-and-forth value between 0 and 1, which is used to move between the start point and an offset. The hazard uses a kinematic Rigidbody2D and `MovePosition`, so physics and triggers stay in sync:
```csharp
float t = Mathf.PingPong(Time.time * speed / travel.magnitude, 1f);
rb.MovePosition(start + travel * t);
```
The patrol path is drawn as a red gizmo in the Scene view to make placing hazards easier.

## Credits
- Tiles, character, and spike art: [Kenney](https://kenney.nl/assets/pixel-platformer)
- Forest background: [pinterest](https://www.pinterest.com/pin/302726406200437300/)