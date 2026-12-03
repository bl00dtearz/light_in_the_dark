# DECISIONS — Light in the Dark

What I asked the AI agent (Claude Code), what it got wrong, what I changed and why.

## Week 10 — Three enemy types (Assignment 10)

2026-11-09  Asked the agent for a plan before any code: 3 enemies, their scripts, look and logic. My rules: every state is an Animator clip, scripts stay simple, a new Level2, branch feature/enemies + PR, small commits, DECISIONS.md.
2026-11-09  Agent built Shade (Patrol/Alert/Chase/Lost), Watcher (Sleep/Aim/Shoot/Cooldown) and Rusher (Idle/WindUp/Charge/Stunned/Return) + shared EnemyVision (distance, angle, Raycast on Ground). Shade could run off its platform while chasing — chase is clamped between its two waypoints.
2026-11-10  Bugs it made: Level2 was recreated and got a new GUID, Build Settings still had the old one — fixed before the commit. Rusher looked right in the scene (it flipped only at runtime) — flipX set in the scene.
2026-11-10  Its automated play test showed the Rusher kills you on the way back if you stand in its path. Kept on purpose: touching any enemy = death, one rule for all.
2026-11-11 

## Week 12 — Sound Pass (Assignment 12)

2026-11-16  Asked the agent for a plan first: sound list for my game (13 events), mixer, two tracks, settings. I chose: sounds synthesized by code, Music + SFX sliders as the assignment says, PlayerPrefs for volumes (week 11 save system is not done yet).
2026-11-16  Agent made one AudioManager (DontDestroyOnLoad, crossfade, PlaySfx with pitch 0.92–1.08) and built the GameMix mixer by script. The win sound was cut by the scene load — ExitDoor now waits 1 s and the hero goes into the door.
2026-11-16  No sound at all in the game. The agent tested in batch mode, where Unity has no audio output, so it missed that no scene had an AudioListener (missing since week 9). I found it by playing, added Audio Listener to Main Camera in all 3 scenes.
2026-11-16  Sound slider at 0 still played button clicks in the menu: the UI group went straight to Master. Moved UI under SFX, now the Sound slider mutes clicks too.
2026-11-16  Listened on the phone speaker: the jump and the button click got annoying after many presses — too sharp and loud. Remade both: jump square 260–720 Hz → soft triangle 220–440 Hz, about 9 dB quieter; click → short quiet sine tick, about 10 dB quieter.
2026-11-23  Effects were much louder than the music. Changed it without code: AudioManager prefab — SFX source volume 1 → 0.4 (about −8 dB), UI source 1 → 0.5. Not the SFX fader in the mixer: the Sound slider sets SFXVol from the save on every launch, so a fader change would be overwritten.

## Week 11 — Data and Saves (Assignment 11, done after week 12)

2026-11-17  Asked the agent for a plan first. I chose: one Game scene that builds levels from LevelData assets (as the assignment says), Level 3 with one new simple trap, best time per level as the best score. Agent moved every balance number into ScriptableObjects (PlayerStats, Shade/Watcher/Rusher stats, GameRules) and turned Level1/Level2 into Level_01/Level_02 assets — checked they match: 8 blocks, 8 orbs, 5 spikes / 7 blocks, 7 orbs, 3 enemies.
2026-11-17  Level 3: new NearSpikes flash only when the hero is close. The agent first put timed spikes right at the Shade's edge in front of a pit — jumping over them dropped you into the pit. Moved them between the two pillars. Near spikes range 2.5 → 3 units so there is time to react.
2026-11-17  Save system: JsonUtility + save.json, missing/empty/broken file → defaults, writing through save.tmp + File.Replace. Volumes moved from PlayerPrefs into save.json, because the assignment wants settings in the save (old volumes reset to 0.8 once). Tested a broken and an empty file — the game starts with defaults.
2026-11-17  Bugs it made: a "\n" in the level labels became a real line break inside a C# string (compile error) — fixed. The RESET PROGRESS text did not fit the button — font 52 → 44.
2026-11-17  Checked the menu myself: the Settings buttons were too big and RESET PROGRESS almost touched the Sound slider. Asked to make them 520×130 → 440×110 and move them down (Reset y −185 → −235, Back −330 → −365). README still described the old Level1 scene — updated it: level select, 3 levels, Game scene, data assets, save.json.

## Week 13 — Juice Pass (Assignment 13)

2026-11-23  Asked the agent for a plan first: particles on 6 events, one Shader Graph, URP Volume, shake + hit stop, FPS counter. Rule: as little and as simple code as possible — one Juice script, effects are called like AudioManager.PlaySfx.
2026-11-23  CameraFollow sets the camera position every frame, so a shake on the camera would be erased. Made a CameraRig: the follow moves the rig, the shake moves only the camera inside it.
2026-11-23  The agent's first particles were 0.06–0.16 units — almost invisible in the dark. Made them about 2.5× bigger. The FPS text overlapped the score plate — moved under the heart.
2026-11-23  Hit stop uses WaitForSecondsRealtime and resets timeScale in OnDisable; it also checks PauseMenu.IsPaused, so pressing pause during the freeze does not unpause the game.

## Weeks 14–15 — Release Sprint (Assignment 14–15)

2026-12-03  Asked the agent for a plan first: AdMob test ads + UMP consent, privacy policy, object pools, signed AAB, kk/ru/en localization, store page. I chose: pool both particles and Watcher bolts, privacy policy on GitHub Pages of this repo, only Google test IDs (a click on a real ad from my own phone can get the AdMob account banned).
2026-12-03  Rewarded "+1 life" in a one-life game: I asked for what is best for the player. A death panel with +1 LIFE (AD) / RESTART; the hero comes back to the level start, orbs and time stay, 2 s safe and blinking, once per try. Not on the death spot: on spikes or over a pit he would die again at once. The life is given only in the reward callback, so closing the ad early gives nothing. No ad loaded (offline) → restart as before.
2026-12-03  Interstitial only after the exit door, at most once in 3 minutes and not in the first 3 minutes. Banner only in the menu and at the top: at the bottom it would cover QUIT and the Settings BACK button; moved the hero picture and the title a little down.
2026-12-03  Pages wants a lowercase /docs folder, but Windows cannot have Docs and docs side by side → the page lives alone in a gh-pages branch. Keystore is outside the project, *.keystore and *.jks are in .gitignore.
2026-12-03  Bugs it made: ObjectPool was ambiguous (UnityEngine.Pool vs UnityEngine.Rendering in Juice) — compile error, fixed. LANGUAGE and PRIVACY buttons were copied from the red RESET button and looked dangerous — remade from BACK. In Kazakh СЕКІРУ went out of the round JUMP button and УРОВЕНЬ 1 touched the button edges — margins and auto size. The two-line reset warning was not translated at first.
2026-12-03  Font: LiberationSans already has ӘҒҚҢӨҰҮҺІ, so no new font file — a separate atlas with Latin + Cyrillic + Kazakh letters as the first fallback. The Kazakh texts were written by the AI agent; they need a check by a native speaker.

