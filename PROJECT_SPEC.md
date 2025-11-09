```markdown
# PlinkDrop — Project Specification

Version: 0.3
Author: drafted for jake-cg-uw  
Date: 2025-11-09

## Summary
PlinkDrop is a portrait-only Android game where balls spawn from the top (1 ball/sec), fall through a peg field, and land in one of five static buckets at the bottom. Each bucket has a multiplier; the ball has a base flat value multiplied by the bucket multiplier to calculate points. Players can buy upgrades via the Upgrade button at the bottom of the screen; each upgrade multiplies the ball base value by 1.2 and costs scale by 1.2 per level. No audio, no menus, no accessibility options.

(Everything else from the previously supplied spec remains; below are the updated and new sections you requested.)

---

## Unity project structure (what's in the repo)
- Assets/
  - Scripts/
    - GameManager.cs
    - BallController.cs
    - BucketController.cs
    - UIController.cs
  - Scenes/
    - MainScene.unity (placeholder - you will open and position objects)
  - Prefabs/
    - Ball.prefab (placeholder - assign sprite/physics in editor)
    - Bucket.prefabs (5)
  - Art/ (placeholder art)
- ProjectSettings/ (Unity settings; repository should include these after initial push)
- PROJECT_SPEC.md
- README.md
- .gitignore

---

## Unity Build & Run Instructions (specific step-by-step using the repo files)
These steps assume you have Unity installed (recommended LTS version: 2021.4 / 2022.3 / 2023 LTS) and Android Build Support added to your Unity install.

1. Clone the repository
   - git clone https://github.com/jake-cg-uw/plinkdrop.git
   - cd plinkdrop

2. Open the project
   - Open Unity Hub → Add project → select the cloned project folder.
   - Open the scene: Assets/Scenes/MainScene.unity

3. Configure Project for Android (one-time)
   - File → Build Settings → Platform → Select Android → Switch Platform.
   - In Build Settings: set Scenes In Build to include MainScene.unity.
   - Player Settings (click Player Settings in Build Settings):
     - Under Resolution and Presentation → Default Orientation: Portrait. (Lock rotation to portrait.)
     - Under Other Settings:
       - Set Scripting Backend to IL2CPP or Mono (IL2CPP recommended for release).
       - Set Target API Level to the version required by Google Play (use highest installed).
       - Minimum API Level: choose API 21+ (default suggestion).
     - Under Publishing Settings:
       - Configure keystore (for release builds) or set debug keystore for internal tests.

4. Open the MainScene and check required GameObjects
   - GameManager: Drag the GameManager prefab or create an empty GameObject named "GameManager" and attach the GameManager.cs script.
     - Assign the Ball prefab to the GameManager.ballPrefab field.
     - Set spawnInterval to 1.0.
     - Set startingBaseValue (e.g., 1.0), startingUpgradeCost (e.g., 50).
   - SpawnArea: create GameObject with Transform(s) to define spawn X-range or use an empty GameObject as spawn point; assign to GameManager.spawnPoint or spawnRange.
   - Pegs: place peg prefabs (Circle Collider2D, static) in a plinko pattern between spawn and buckets.
   - Buckets: create 5 bucket GameObjects at bottom. Attach BucketController.cs to each and set multiplier values (suggest [1,2,5,2,1]).
     - Each bucket must have a Collider2D (set isTrigger = true).
     - Tag or layer is optional; BucketController is used to identify bucket collisions.
   - Ball prefab: Rigidbody2D (body type: Dynamic), CircleCollider2D, BallController.cs. Use Continuous collision detection if balls are fast.
   - UI Canvas: add ScoreText (top), UpgradeButton (bottom). Attach UIController.cs to manage UI references.

5. Run in Editor
   - Press Play in Unity Editor. Balls should spawn at one-per-second cadence and interact with pegs and buckets.
   - Use the Upgrade button in the UI to purchase upgrades if you have sufficient points.

6. Android build (AAB) for Play Store
   - File → Build Settings → Build System: Gradle (recommended).
   - Switch to Release build configuration when ready (or use Development Build for testing).
   - In Player Settings → Publishing Settings: configure keystore and key alias for signing.
   - In Build Settings → Build App Bundle (Google Play): check "Build App Bundle (Google Play)" and click Build.
   - Save the .aab file when prompted.
   - Upload the AAB to Google Play Console (internal test track first).

7. Testing on device (optional quick method)
   - Connect Android device via USB with USB debugging enabled.
   - Build & Run from Build Settings to push an APK to device (for quick tests). For Play Console testing use AAB.

---

## Notes on Editor setup & physics stability
- Open Edit → Project Settings → Time → Fixed Timestep → 0.02 (or lower e.g., 0.01 for more stable physics).
- Physics2D settings: raise velocity iterations if balls are fast and colliders thin.
- Use Rigidbody2D collision detection mode Continuous for the ball if tunneling occurs.
- For determinism across devices, avoid frame-rate dependent logic — rely on physics and fixed timestep.

---

## Persistence
- The project uses PlayerPrefs to save:
  - totalPoints (float)
  - baseValue (float)
  - upgradeLevel (int)
  - nextUpgradeCost (int)
- PlayerPrefs are read on GameManager Awake() and saved on upgrade purchase and application quit/pause.

---

## Quick defaults to get the prototype running
- spawnInterval = 1.0f
- startingBaseValue = 1.0f
- startingUpgradeCost = 50
- upgradeMultiplier = 1.2f (per purchase)
- upgradeCostScale = 1.2f (per purchase)
- bucketMultipliers = [1, 2, 5, 2, 1] (left-to-right)

---

## Open questions (for later refinement)
- Do you want a hard limit on simultaneous balls for low-end devices? (default: none)
- Confirm startingUpgradeCost (default 50).
- Confirm rounding policy for fractional scores (default: round nearest).
```