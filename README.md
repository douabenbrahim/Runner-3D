# 🏃 Runner 3D

**Runner 3D** is a 3D endless-runner-style game inspired by *Subway Surfers*, developed using **Unity and C#**. The game takes place on a large circular track where the player must navigate between lanes, jump over obstacles, avoid cars, and collect coins while progressing through laps.

## 🎮 Gameplay Features

- **Coin Collection:** Collect coins to earn points (+1 per coin).
- **Checkpoint System:** Reach checkpoints to earn +5 points and establish a respawn position.
- **Lap Progression:** Complete a lap to earn +10 points and slightly increase the player's running speed.
- **Obstacle Detection:** Colliding with a car or another obstacle sends the player back to the last reached checkpoint.
- **Visual & Audio Effects:** Particle effects (sparks) are triggered at checkpoints, while a sound effect plays whenever a coin is collected.
- **Score Reset:** A red button located near the starting line allows the player to reset the score to zero using the mouse.

## ⌨️ Controls

| Key | Action |
|---|---|
| ↑ Up Arrow (hold) | Run forward |
| ← Left Arrow | Move to the left lane |
| → Right Arrow | Move to the right lane |
| Space | Jump |

## 🚀 Getting Started

### Prerequisites
- Unity Hub
- A compatible Unity Editor version

### Running the Game

1. Clone or download this repository.
2. Open **Unity Hub**.
3. Select **Add > Add project from disk**.
4. Navigate to the downloaded project folder and select it.
5. Open the project using the appropriate Unity Editor version.
6. Open `Assets/Scenes/SampleScene`.
7. Press **Play** to start the game.

## 📁 Project Structure

```text
Runner-3D/
├── Assets/
│   ├── Runner/
│   │   └── Scripts/
│   │       ├── Player
│   │       ├── Camera
│   │       ├── Score Manager
│   │       ├── Track
│   │       ├── Coins
│   │       └── Obstacles
│   └── Scenes/
│       └── SampleScene
├── Packages/
└── ProjectSettings/
```

## 🛠️ Technologies

- **Game Engine:** Unity
- **Programming Language:** C#
- **Development:** 3D Game Development

---

*Developed as a Unity game development project.*
