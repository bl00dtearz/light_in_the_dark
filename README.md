# Light in the Dark

A 2D mobile troll platformer for Android/iOS (landscape).
The level is dark: only a circle of light around the hero is visible.
Traps flash for a split second - remember them and get through.

- Engine: Unity 6.3 LTS (6000.3.24f1), URP 2D, uGUI, Input System, TextMeshPro
- Course: Game Development Fundamentals, Narxoz University
- Author: bl00dtearz
- Design document: [Docs/GDD.pdf](Docs/GDD.pdf)

## How to play
Pick a level in PLAY. Collect all light orbs of the level, then walk into the open door.
One touch of a trap or an enemy ends the run. The next level unlocks when you finish the previous one.
Phone: left/right buttons bottom-left, JUMP bottom-right, pause top-right. Editor: A/D + Space.

- Level 1: flashing spikes, a fake floor, pits.
- Level 2: three enemies — Shade (patrols and chases), Watcher (aims and shoots), Rusher (dashes).
- Level 3: near spikes that flash only when you come close, two Watchers, a faster Shade and Rusher.

## Scenes
`Assets/Scenes/MainMenu` (start here: level select, settings, reset progress) and `Assets/Scenes/Game`.
The Game scene is the same for every level: `LevelLoader` builds the chosen level from its data asset.

## Data and saves
- **Balance data** (ScriptableObjects in `Assets/Data`): `PlayerStats`, `Shade_Stats` / `Shade_Hard`,
  `Watcher_Stats`, `Rusher_Stats` / `Rusher_Hard`, `GameRules` (orb score, delays, traps). Scripts have no balance numbers.
- **Levels** (`Assets/Data/Level_01..03`, `LevelData`): blocks, orbs, traps, enemies, hero start and door.
- **Save file:** `save.json` in `Application.persistentDataPath` — unlocked levels, best time per level, music and sound volume.
  A missing or broken file falls back to defaults. The game saves after a level, when Settings close
  and when the app goes to the background. Settings → Reset progress deletes it after a confirm.

## Effects (game feel)
- **Particles** (`Assets/Prefabs/FX`, short bursts that destroy themselves): orb pickup, landing dust, death,
  fake floor crumbs, Rusher hitting a wall, door light (open and walk in).
- **Shader Graph** `Assets/Shaders/SpriteFlashDissolve`: white hit flash (`_FlashAmount`) and a noise dissolve
  (`_Dissolve`). The hero flashes and burns away on death, the Rusher flashes when it hits a wall.
- **Post-processing** (`Assets/Settings/GamePostProfile`): Bloom, Color Adjustments, Vignette.
- **Camera shake** on death, Rusher crash and falling floor; **hit stop** (0.06 s) on death.
- Pause → **EFFECTS: ON/OFF** turns all effects off (for weak phones and the before/after video). FPS is shown top-left.

## Release (ads, languages, build)
- **Ads** (`Assets/Scripts/Ads.cs`, Google Mobile Ads, **test mode only** — Google's test IDs
  `ca-app-pub-3940256099942544/...`): banner in the main menu only, interstitial between levels
  (at most once every 3 minutes), rewarded ad on the death panel: **+1 LIFE (AD)** brings the hero back
  to the level start (orbs, score and time stay, 2 s safe) — only inside the reward callback, once per try.
- **Consent:** Google UMP asks before any ad is loaded (EEA/UK). Privacy policy (Settings → PRIVACY POLICY):
  https://bl00dtearz.github.io/light_in_the_dark/ (branch `gh-pages`).
- **Object pools** (`UnityEngine.Pool.ObjectPool`): all particle effects (`Juice` + `PooledFx`) and Watcher bolts
  are reused instead of Instantiate/Destroy.
- **Languages:** English, Русский, Қазақша (Unity Localization, table `Assets/Localization/Tables/UI`).
  Settings → LANGUAGE switches it; the choice is remembered. Font `LiberationSans Kazakh SDF` has the Kazakh letters
  ӘәҒғҚқҢңӨөҰұҮүҺһІі.
- **Build:** Android, IL2CPP, ARM64, min API 25, target API 36, version 1.1 (code 3), signed AAB for the store + APK.
  The keystore is kept outside the project and is never committed (`*.keystore`, `*.jks` are in `.gitignore`).
- **Store page draft:** `Docs/Store` (texts in 3 languages, icon 512, feature graphic 1024×500, screenshots).

## Sounds and music
All sounds and both music loops were synthesized by code for this project (own work, made with the help of an AI agent; no third-party audio). License: same as the project.

| File | What | Source · license |
|---|---|---|
| `Audio/SFX/jump.wav` | hero jump | synthesized, own work |
| `Audio/SFX/orb_pickup.wav` | light orb collected | synthesized, own work |
| `Audio/SFX/death.wav` | hero hit / death | synthesized, own work |
| `Audio/SFX/lose.wav` | level restarts after a death | synthesized, own work |
| `Audio/SFX/door_open.wav` | exit door opens | synthesized, own work |
| `Audio/SFX/win.wav` | hero enters the open door | synthesized, own work |
| `Audio/SFX/floor_crack.wav` | fake floor cracks | synthesized, own work |
| `Audio/SFX/shade_alert.wav` | Shade wind-up (growl) | synthesized, own work |
| `Audio/SFX/watcher_aim.wav` | Watcher wind-up (charging hum) | synthesized, own work |
| `Audio/SFX/watcher_shoot.wav` | Watcher shot | synthesized, own work |
| `Audio/SFX/rusher_windup.wav` | Rusher wind-up (snorts) | synthesized, own work |
| `Audio/SFX/rusher_crash.wav` | Rusher hits a wall | synthesized, own work |
| `Audio/SFX/ui_click.wav` | button click | synthesized, own work |
| `Audio/Music/menu_loop.wav` | menu music, calm loop (66 bpm) | synthesized, own work |
| `Audio/Music/level_loop.wav` | level music, tense loop (112 bpm) | synthesized, own work |
