# 🛕 Jungal Sufari – Temple Quest

<p align="center">
  <strong>A 3D Endless Runner Adventure Built with Unity</strong>
</p>

<p align="center">
  Switch lanes, dodge dangerous obstacles, collect coins, and survive as long as possible in an exciting temple-themed adventure!
</p>

<p align="center">
  
  <a href="https://shubhammaurya45.itch.io/temple-quest">
    <img src="https://img.shields.io/badge/Download-Play%20on%20itch.io-FA5C5C?logo=itchdotio&logoColor=white" alt="Play on itch.io">
  </a>
  
  <img src="https://img.shields.io/badge/Unity-6000.7.1f1-black?logo=unity" alt="Unity Version"/>
  <img src="https://img.shields.io/badge/Render%20Pipeline-URP-blue" alt="URP"/>
  <img src="https://img.shields.io/badge/Genre-3D%20Endless%20Runner-orange" alt="Genre"/>
  <img src="https://img.shields.io/badge/Status-In%20Development-yellow" alt="Development Status"/>
</p>

---

## 🎮 About the Game

**Jungal Sufari (Temple Quest)** is a 3D endless-runner game developed using **Unity 6 and C#**.

The player automatically runs forward through a procedurally generated 3D environment filled with obstacles and collectible coins. Players must react quickly and switch between lanes to avoid obstacles and survive for as long as possible.

The project focuses on implementing core game-development concepts such as player state management, procedural generation, collision detection, UI systems, audio management, and persistent game data.

## ✨ Features

- **3D Endless Running Gameplay:** Automatic forward movement with increasing difficulty.
- **Lane-Based Movement:** Switch between lanes to avoid incoming obstacles.
- **Player State Machine:** Separate states for Running, Hitting, and Death.
- **Procedural Level Generation:** Dynamically spawn and move ground segments.
- **Obstacle System:** Multiple obstacle prefabs with different collision behaviours.
- **Coin Collection:** Collect coins during gameplay and maintain a persistent coin balance.
- **Game Over System:** Displays survival time and collected coins.
- **Pause Menu:** Pause, resume, and access settings during gameplay.
- **Main Menu:** Play, Settings, and Exit functionality.
- **Complete Settings System:** Customize audio, graphics, resolution, brightness, and fullscreen.
- **Asynchronous Scene Loading:** Loading screen with progress bar and loading text.
- **Persistent Player Data:** Save game settings and total coins using PlayerPrefs.

## 🕹️ Controls

| Action | Keyboard Input |
|---|---|
| Move Left | `A` / `←` |
| Move Right | `D` / `→` |
| Pause / Resume | `Escape` |

## 🎯 Gameplay

1. Start the game from the Main Menu.
2. Navigate through the procedurally generated 3D environment.
3. Switch between lanes to avoid incoming obstacles.
4. Collect coins to increase your run score.
5. Survive as long as possible while the game gradually becomes faster.
6. Avoid deadly obstacles to keep running.
7. When the player encounters a deadly obstacle, the game transitions to the Game Over screen.
8. View your survival time and coin total.

## ⚙️ Game Systems

### 1. Player Movement and State Machine

The player uses a custom state machine to manage different gameplay states.

| State | Description |
|---|---|
| Run | Automatic forward running and lane movement |
| Hit | Plays a hit animation and returns to running |
| Death | Handles player death and game-over transition |

### 2. Procedural Generation

The game uses dedicated generators to dynamically create the endless environment.

- `LevelGenerator` – Spawns and manages ground segments.
- `ObstacleGenerator` – Generates obstacles and collectible coins.
- Game speed increases over time to make gameplay progressively challenging.



### 3. Coin and Save System

The coin system tracks both in-run coins and the player's overall coin balance.

- Collect coins during gameplay.
- Update the current run's coin counter.
- Add collected coins to the persistent balance at game over.
- Save the total coin balance using `PlayerPrefs`.
- Display the saved balance in the Main Menu.

### 4. Audio and Settings System

The game includes configurable audio and graphics settings.

**Audio Settings**
- Background music volume.
- Sound effects volume.
- Audio mute functionality.

**Graphics Settings**
- Quality presets: Low, Medium, High, Ultra.
- VSync control.
- Brightness adjustment.
- Resolution selection.
- Fullscreen mode.

**Available Resolutions**

- 640 × 480
- 1280 × 720
- 1920 × 1080
- 2560 × 1440

Settings and preferences are stored using `PlayerPrefs`.

### 5. Scene Management

The game includes an asynchronous scene-loading system.

**Game Flow:**

`MainMenu → Loading Screen → GameScene → Game Over`

The `SceneLoader` and `LoadingScene_Manager` scripts handle scene transitions and loading progress.

## 🛠️ Technologies Used

| Technology | Purpose |
|---|---|
| Unity 6 (6000.7.1f1) | Game Engine |
| C# | Gameplay Programming |
| Universal Render Pipeline | 3D Rendering |
| Unity Input System | Player Input Handling |
| TextMeshPro | UI Text Rendering |
| Unity UI (uGUI) | Menus and Game Interface |
| Cinemachine | Camera Management |
| PlayerPrefs | Persistent Data Storage |
| Visual Scripting | Visual Logic |
| Timeline | Animation and Sequencing |

## 📁 Project Structure

```text
Assets/
└── Endless Runner/
    ├── Audio/
    │   ├── MainMixer
    │   └── Music & SFX Clips
    │
    ├── Character/
    │   ├── Animations/
    │   └── Player Model/
    │
    ├── Input/
    │   └── PlayerInput.inputactions
    │
    ├── Prefabs/
    │   ├── Coin.prefab
    │   ├── Environment.prefab
    │   ├── Obstacle/
    │   │   ├── Obstacle_1
    │   │   ├── Obstacle_2
    │   │   └── ...
    │   ├── PlayfabManager.prefab
    │   └── Setting Menu.prefab
    │
    ├── Scenes/
    │   ├── MainMenu.unity
    │   └── GameScene.unity
    │
    ├── Scripts/
    │   ├── Data/
    │   ├── Game Manager/
    │   ├── Game Scene/
    │   └── MainMenu/
    │
    └── Imported_Assets/
        ├── Environment Assets
        ├── Terrain Textures
        ├── Low-Poly Nature
        └── Other Imported Assets
```


## 🚀 Getting Started

### Prerequisites

- Unity Hub.
- Unity 6.7 LTS (6000.7.1f1).
- Universal Render Pipeline support.
- Visual Studio or another C# IDE.
- Git and Git LFS (for cloning repositories containing large assets).

### Installation

**1. Clone the repository**

```bash
git clone <YOUR_REPOSITORY_URL>
```

**2. Open Unity Hub**

- Click `Add` or `Add Project from Disk`.
- Select the cloned project folder.
- Open the project using the compatible Unity version.

**3. Open the Main Menu scene**

Navigate to:

```text
Assets/Endless Runner/Scenes/MainMenu.unity
```

**4. Run the game**

Press the Play button in the Unity Editor.



## 🔮 Future Improvements


- [ ] Add more obstacle variations.
- [ ] Introduce additional environments and themes.
- [ ] Add new character options.
- [ ] Improve gameplay animations and visual effects.
- [ ] Add additional sound effects and background music.
- [ ] Implement mobile touch controls.
- [ ] Add a high-score and leaderboard system.
- [ ] Optimize performance for different devices.

## 👨‍💻 Developer

**Shubham Maurya**

Unity Game Developer | C# Programmer

Passionate about developing interactive gameplay experiences, building game systems, and creating engaging games using Unity.

- GitHub: [Your GitHub Profile](https://github.com/YOUR_USERNAME)
- LinkedIn: [LinkedIn Profile](https://www.linkedin.com/)

---

<p align="center">
  ⭐ If you like this project, consider giving it a star!
</p>

<p align="center">
  <strong>Made with Unity and C# ❤️</strong>
</p>
