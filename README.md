# SteelWakes

**SteelWakes** is a top-down naval roguelite survival game built with Unity 6 and C#. It combines the wave-based progression of *Vampire Survivors* with naval combat inspired by *World of Warships*.

Command a warship, survive increasingly difficult enemy waves, destroy elite ships and bosses, collect experience, and choose upgrades to improve your ship throughout each run.

**Current Development Version:** V0.8  
**Engine:** Unity 6  
**Language:** C#  
**Version Control:** Git / GitHub

---

## Features

### Naval Combat
- Top-down ship movement, acceleration, deceleration, reversing, and turning
- Mouse-controlled main battery aiming
- HE and AP ammunition with shell switching
- AP armor penetration and critical hits
- Multiple gun turrets and firing groups
- Torpedo launchers with firing arcs and reload timers
- Armor-based damage reduction
- Torpedo damage protection
- Ship-to-ship ramming mechanics
- Damage numbers and combat feedback

### Playable Ships

Three playable ship classes are currently supported:

| Ship | Role | General Characteristics |
|---|---|---|
| Destroyer | Fast and maneuverable | Lower health and armor |
| Cruiser | Balanced | Moderate speed, health, and armor |
| Battleship | Heavy combat | High health and armor, slower movement |

Ship-specific abilities are configured through the ship prefabs. Supported abilities include:
- Smoke
- Repair
- Repair Party, which extinguishes fire and stops flooding

### Enemy Ships
- Frigates
- Destroyers
- Cruisers
- Battleships
- Elite enemy variants
- Enemy AI with different combat behaviors
- Enemy positioning, orbiting, and weapon-range awareness
- Enemy health bars
- Experience and pickup drops

### Wave and Boss System
- Progressively increasing enemy waves
- Configurable wave duration
- Increasing enemy spawn counts
- Decreasing spawn intervals as waves progress
- Enemy health, damage, and speed scaling
- Configurable boss waves and boss prefabs
- Elite enemy spawn chance

### Roguelite Progression
- Experience pickups
- Leveling system
- Three randomized upgrade choices per level-up
- Upgrade categories covering health, armor, speed, damage, weapons, and abilities
- Upgrade limits and stat caps
- XP multiplier upgrade, with a maximum of 2x
- Upgrade banning system:
  - Earn one ban token every three completed level-up choices
  - Store up to ten tokens
  - Spend one token to ban a displayed upgrade
  - Banned upgrades remain unavailable for the rest of the run

### Pickups
- Repair
- Temporary damage boost
- Temporary reload boost
- XP collection
- Temporary invulnerability

### Fire and Flooding
- HE shells can ignite ships
- Torpedo hits can cause flooding
- Fire and flooding deal damage over time
- Repair Party can stop both effects
- Both player and enemy ships can be affected

### User Interface
- Main menu
- Ship selection screen
- Ship preview rotation and zoom
- Health and XP bars
- Level and wave announcements
- Game timer
- Main battery ammunition and reload display
- Torpedo reload display
- Ability cooldown icons
- Fire and flooding status indicators
- Boss health bar
- Enemy health bars
- Pickup notifications
- Level-up and upgrade-ban interface
- Pause menu
- Game Over screen
- End-of-run statistics

### Run Statistics
The Game Over screen supports tracking:
- Survival time
- Highest wave
- Enemies defeated
- Elite enemies defeated
- Bosses defeated
- Damage dealt
- Damage received
- XP collected

### Settings and Audio
- Master, music, and sound-effect volume controls
- Persistent audio settings
- Resolution selection
- Display mode selection
- Frame-rate selection
- Audio and UI feedback

---

## Controls

### Gameplay

| Input | Action |
|---|---|
| W / S | Accelerate / Reverse |
| A / D | Turn left / Right |
| Mouse | Aim main battery |
| Left Mouse Button | Fire main battery |
| Right Mouse Button | Launch torpedoes |
| R | Switch between HE and AP |
| F | Activate Smoke |
| E | Activate Repair |
| C | Activate Repair Party |
| ESC | Pause / Resume |

Abilities are only usable when the selected ship has the corresponding ability and its cooldown is ready.

### Ship Selection

| Input | Action |
|---|---|
| Left Mouse Button + Drag | Rotate ship preview |
| Mouse Wheel | Zoom ship preview |

---

## Project Structure

Scripts are organized under `Assets/Scripts`.

```text
Assets/
└── Scripts/
    ├── Camera/
    │   └── CameraFollow.cs
    ├── Core/
    │   ├── CombatFeedbackManager.cs
    │   ├── ExperienceManager.cs
    │   ├── GameManager.cs
    │   ├── GameTimer.cs
    │   ├── ShipFire.cs
    │   ├── ShipFlooding.cs
    │   └── UpgradeManager.cs
    ├── Enemies/
    │   ├── EnemyRegistry.cs
    │   ├── EnemyShip.cs
    │   └── EnemySpawner.cs
    ├── Game Settings/
    │   ├── AudioSettingsManager.cs
    │   ├── ButtonClickSound.cs
    │   ├── GameAudioSFX.cs
    │   ├── GameSettings.cs
    │   └── RandomMusicPlayer.cs
    ├── PickUps/
    │   ├── PickUpEffects.cs
    │   ├── PickupItem.cs
    │   └── XPPickup.cs
    ├── Player/
    │   ├── PlayerShip.cs
    │   ├── PlayerSpawner.cs
    │   ├── RammingCollision.cs
    │   ├── ShipAbilities.cs
    │   ├── ShipMovement.cs
    │   └── ShipWake.cs
    ├── UI/
    │   ├── AbilitiesUI.cs
    │   ├── BossHealthBar.cs
    │   ├── CombatUI.cs
    │   ├── DamageNumber.cs
    │   ├── EnemyHealthBar.cs
    │   ├── HealthBarUI.cs
    │   ├── LevelUpUI.cs
    │   ├── MainMenu.cs
    │   ├── PauseMenu.cs
    │   ├── PickupNotificationUI.cs
    │   ├── ShipSelectionManager.cs
    │   ├── WaveAnnouncementUI.cs
    │   └── XPBarUI.cs
    └── Weapons/
        ├── EnemyShell.cs
        ├── EnemyTorpedo.cs
        ├── EnemyWeapon.cs
        ├── Shell.cs
        ├── Torpedo.cs
        └── Weapon.cs
```

---

## Scenes

The game scripts reference the following scene names:

| Scene | Purpose |
|---|---|
| `MainMenu` | Main menu and options |
| `ShipSelection` | Choose and preview a playable ship |
| `Main` | Main gameplay scene |

These scenes must be included in Unity's Build Profiles / scene list, and their names must match the names used by the scripts.

---

## Technology

- Unity 6
- C#
- Unity UI
- TextMeshPro
- Unity Audio Mixer
- Unity Input System / legacy input APIs

---

## Development Status

SteelWakes is an actively developed project. V0.8 includes the core naval combat, ship selection, enemy waves, bosses, upgrades, abilities, pickups, HUD, settings, and run-statistics systems.

Future development may include additional ships, enemy types, upgrades, bosses, combat improvements, and further performance and UI polish.

---

## Credits

See `audiocredit.txt` for audio asset credits and attribution.
