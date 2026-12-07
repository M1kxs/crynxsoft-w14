# Crynxsoft

An original 2D speedster action platformer built with C# and MonoGame DesktopGL. Selected starting point: **Original game**.

## Story and direction

An experimental energy-grid failure threatens a futuristic metropolis. An original human speedster must cross damaged infrastructure and industrial sectors to reach an emergency relay before a complete blackout. The eventual suit is white with silver details and cyan accents. Current graphics remain rectangles and procedural effects.

## Development environment

- Windows, JetBrains Rider, C#, target framework `net11.0`.
- Existing flat solution: `Crynxsoft_Solution.slnx`; game project: `Crynxsoft.csproj`.
- .NET 11 SDK required. Validation uses local SDK **11.0.100**.
- Existing direct package: `MonoGame.Framework.DesktopGL` **3.8.6.1**.
- Native dependencies restore through NuGet; a working DesktopGL/OpenGL environment is required.
- No new packages, physics engine, artwork, shaders, particle libraries, or content-builder tools were added.

## Exact build, run, and check commands

PowerShell, using the local SDK already installed for this project:

```powershell
$crynxsoftDotnet = 'C:\Users\migue\Documents\Codex\2026-12-03\files-pasted-by-the-user-crynxsoft\work\dotnet-sdk\dotnet.exe'
Set-Location 'C:\Users\migue\RiderProjects\Crynxsoft_Solution'
& $crynxsoftDotnet --version
& $crynxsoftDotnet restore .\Crynxsoft_Solution.slnx
& $crynxsoftDotnet build .\Crynxsoft_Solution.slnx --no-restore
& $crynxsoftDotnet run --project .\Crynxsoft.csproj --no-build
& $crynxsoftDotnet run --project .\checks\Crynxsoft.Checks.csproj
```

If .NET 11 is installed globally, replace `& $crynxsoftDotnet` with `dotnet`. Older global SDKs cannot build this target. Keep the local installation until another .NET 11 SDK is available.

In Rider, open the existing solution and select the .NET 11 executable under **Settings > Build, Execution, Deployment > Toolset and Build**, restore/reload, then run Crynxsoft. No replacement solution is needed.

## Controls

| Input | Action |
| --- | --- |
| A / Left Arrow | Accelerate left |
| D / Right Arrow | Accelerate right |
| Space | Fresh grounded jump |
| Left Shift / Right Shift | Fresh dash press when eligible |
| F3 | Toggle bounds and development bars; initially off |
| F4 | Toggle camera overlays; initially off |
| Escape | Close the game |

Opposite directions are neutral input and apply deceleration. Holding Space through landing does not repeat jumps. Holding Shift does not repeat dashes or queue one during cooldown. Directional input updates facing; neutral input retains it.

## Implemented systems

- Windowed 1280 × 720 game, title Crynxsoft, visible cursor, fixed 60 updates/sec.
- Float position/velocity, progressive acceleration, release deceleration, reversal braking, and air control.
- Grounded jumping with horizontal momentum, gravity, and capped falling velocity.
- Timed horizontal dash, cooldown, one airborne dash, obstacle/boundary interruption, and recovery reset.
- 27 static solids in a connected six-section 7680 x 1440 development world.
- Smooth camera, persistent dead zones, actual-velocity lookahead, clamping, visibility safeguards and coordinate conversions.
- Support detection, stable standing, ceilings, walls, edges, gaps, and horizontal world bounds.
- Temporary falling recovery, bounded fading speed afterimages, and optional F3 indicators.
- Shared 1 × 1 white texture; manually owned texture and SpriteBatch are disposed.
- Gameplay tuning and temporary geometry centralized in `Core/Tuning.cs`.

## Architecture

```text
Crynxsoft_Solution/
  Crynxsoft_Solution.slnx
  Crynxsoft.csproj
  Program.cs
  Game1.cs
  Core/Tuning.cs
  Camera/Camera2D.cs
  Entities/Player.cs
  Effects/SpeedTrail.cs
  Physics/CollisionSystem.cs
  World/Platform.cs
  World/Level.cs
  checks/
    Crynxsoft.Checks.csproj
    PlayerPhysicsChecks.cs
    CollisionChecks.cs
    SpeedsterChecks.cs
    CameraChecks.cs
    WorldTraversalChecks.cs
  docs/prompts/001-phase-01.md
  docs/prompts/002-phase-02.md
  docs/prompts/003-phase-03.md
  docs/prompts/004-phase-04.md
  docs/phase-01/
  docs/phase-02/
  docs/phase-03/
  docs/phase-04/
  README.md
  AGENTS.md
  .gitignore
```

Program starts/disposes the game. Game1 coordinates input sampling, player/camera/effect updates and separate world/UI drawing. Level owns geometry/spawn. Player owns momentum, support, dash timers/counters and recovery; Camera2D only reads resolved center/velocity. CollisionSystem is unchanged from Phase 02 and has no graphics calls. SpeedTrail reads player state without modifying gameplay. There is no complex state machine: existing support plus an explicit dash flag/timers distinguish movement conditions.

## Movement and final initial tuning

| Setting | Value |
| --- | ---: |
| MaxRunSpeed | 720 px/s |
| GroundAcceleration / GroundDeceleration / DirectionChangeDeceleration | 2400 / 3000 / 4200 px/s² |
| AirAcceleration / AirDeceleration / AirDirectionChangeDeceleration | 1200 / 350 / 1800 px/s² |
| PlayerJumpSpeed / Gravity / MaxFallSpeed (unchanged) | 650 px/s / 1800 px/s² / 1000 px/s |
| DashSpeed / DashDuration / DashCooldown | 1500 px/s / 0.16 s / 0.85 s |
| DashExitSpeedMultiplier / MaxAirDashes | 1.0 / 1 |
| SpeedTrailThreshold / TrailSpawnInterval / TrailLifetime | 480 px/s / 0.025 s / 0.18 s |
| MaxTrailCount / TrailInitialOpacity | 12 / 0.35 |

Acceleration approaches its target without overshoot. Each linear horizontal velocity segment is integrated to preserve distance across update rates. Opposite input brakes toward zero before accelerating in the new direction, using any remaining time. Ground release stops faster than air release. Jumping preserves momentum without boosting jump height. The launch update uses supported movement rates; subsequent airborne updates use air rates. No double jump, coyote time, or jump buffering is added.

A fresh eligible Shift press starts a fixed-direction dash, sets vertical velocity to zero, suspends gravity, and ignores normal acceleration/braking/jump input. Dash direction comes from directional input or facing (default right). Directional input can update facing during a dash but cannot steer that dash.

At dash expiry, only the remaining active time has been spent at 1500 px/s; leftover update time uses ordinary movement. Exit velocity is 720 px/s in the dash direction. Walls/world bounds cancel at contact, leave blocked X velocity zero, and resume ordinary physics for remaining time. Cooldown starts at completion/interruption and counts down over post-dash time, never below zero. Cooldown presses are discarded, not buffered.

An air dash consumes one allowance. A grounded dash leaving a ledge also consumes it. Only genuine support under the feet restores allowance; walls and undersides cannot. Cooldown and allowance are independent restrictions.

## Camera, coordinates and rendering

The world is **7680 × 1440** while the fixed viewport remains **1280 × 720**. Camera2D is rendering-independent math; it never changes the player, platform bounds, collision data, or trail history. Position is the top-left world coordinate visible in the viewport. For example, camera (1000,200) maps world (1200,350) to screen (200,150).

A persistent base follow target changes only when player center crosses the 160 × 120 dead zone around the configured anchor. It uses its own target, not the smoothed camera position, avoiding feedback drift. Separate velocity lookahead is added afterward. Small movement inside the zone leaves the base target unchanged; lookahead can still respond to actual resolved speed.

| Camera setting | Value |
| --- | ---: |
| X / Y follow sharpness | 8 / 5 per second |
| Dead zone width / height | 160 / 120 px |
| Horizontal / vertical anchor | 0.45 / 0.55 (576,396 viewport px) |
| Lookahead time / maximum | 0.30 s / ±280 px |
| Lookahead sharpness / minimum speed | 10 per second / 80 px/s |
| Visibility margins X / Y | 64 / 48 px |

Each axis uses exponential interpolation, `1 - exp(-sharpness * elapsedSeconds)`. Lookahead also smooths exponentially toward resolved X velocity times 0.30, capped at ±280. Target lookahead is 216 at running speed and capped at 280 for dash speed; a short dash need not reach that offset. Below 80 px/s it returns toward zero. Reversal and blocked dash adjust smoothly without reading pressed keys as velocity.

After smoothing, a minimum correction keeps the player's full bounds inside the safe region where world limits permit. World clamping takes precedence near edges. Normal limits are X=0..6400 and Y=0..720; smaller worlds align to their top-left, leaving remaining viewport background visible. No invalid clamp range is created.

World drawing applies exactly one matrix translation by negative camera position. Platforms, trails, player and collision outlines share this pass. If debug UI is enabled, a separate pass without that matrix draws bars and camera overlays. PointClamp and existing alpha blending are preserved. Float translation is intentional: gameplay stays precise, but fractional camera motion can still require manual pixel-art shimmer review. There is no zoom, rotation or extra gameplay rounding.

Update order is player simulation/recovery, camera update or immediate reset, then trails. On `WasRecoveredThisUpdate`, Reset clears base lag and both lookahead values, recalculates/clamps spawn-relative camera position, and shows the recovered player immediately. Trails clear through the same existing signal.

F4 toggles a yellow rectangle for the persistent base dead zone, cyan nominal-anchor crosshair, white player-center marker, and orange current-lookahead line. It is initially off and independent of F3. Overlays only read camera data. The rectangle can shift relative to the nominal anchor while lookahead/smoothing is active.

## Collision and expanded development level

The existing solver remains unchanged: full movement-path checks, X then Y, nearest crossed faces, float player edges and support tolerance 0.001 px. Player limits use Level.Width, not viewport width. Level owns one read-only collection of 27 hand-authored solids and exposes world bounds; camera motion never relocates them.

The sections cover acceleration (A), precision (B), momentum gaps (C), dash/obstacle testing (D), ascent (E), and descent/boundary testing (F). Ground gaps are 100, 240 and 360 px; ascent steps rise 80–88 px, below the unchanged approximately 112px jump rise. Long approaches allow acceleration to 720 px/s before the wider gaps. The thin 8px obstacle can be jumped over. The ascending route has ground fallback beneath it.

The full layout below is source-derived from Tuning; all coordinates are world pixels.

| Section | X | Y | Width | Height |
| --- | ---: | ---: | ---: | ---: |
| A | 0 | 1120 | 1200 | 80 |
| A | 600 | 1032 | 180 | 24 |
| A | 840 | 952 | 180 | 24 |
| B | 1200 | 1120 | 460 | 80 |
| B | 1760 | 1120 | 840 | 80 |
| B | 1260 | 1032 | 180 | 24 |
| B | 1480 | 952 | 180 | 24 |
| B | 1700 | 872 | 180 | 24 |
| B | 1920 | 872 | 180 | 24 |
| B | 2300 | 1032 | 180 | 24 |
| C | 2600 | 1120 | 600 | 80 |
| C | 3440 | 1120 | 660 | 80 |
| D | 4100 | 1120 | 520 | 80 |
| D | 4980 | 1120 | 420 | 80 |
| D | 5200 | 1024 | 8 | 96 |
| E | 5400 | 1120 | 1400 | 80 |
| E | 5480 | 1032 | 180 | 24 |
| E | 5660 | 952 | 180 | 24 |
| E | 5840 | 872 | 180 | 24 |
| E | 6020 | 792 | 180 | 24 |
| E | 6200 | 712 | 180 | 24 |
| E | 6380 | 632 | 180 | 24 |
| E | 6560 | 552 | 180 | 24 |
| F | 6800 | 1120 | 880 | 80 |
| F | 6800 | 712 | 180 | 24 |
| F | 7020 | 872 | 180 | 24 |
| F | 7240 | 1032 | 180 | 24 |

Ground baseline is Y1120, spawn is (120,1056), and recovery occurs when player top passes Y1568. There is no invisible floor in gaps. Existing movement/dash/allowance/facing/input-history reset rules remain, and camera reset is immediate. This is development recovery, not final defeat/restart.

The automated continuous route uses one actual Player from spawn, crosses all three gaps (including an airborne dash), clears the obstacle, climbs Section E and descends into F without teleporting, penetration or recovery. It also checks player visibility each update. Its 2017 simulated updates and minimum camera Y=76.92 are test results, not measured frame rate or final level playtime.

The world is one development level, not the final 2–3-minute assignment level. No culling or decorative skyline is added: drawing 27 rectangles is simple, and collision always retains all solids. No procedural generation, streaming, external assets or new textures are needed.


## Procedural effects and F3 debugging

Above 480 px/s or during a dash, SpeedTrail periodically samples positions into a fixed 12-slot array. Samples fade over 0.18 seconds. Running samples are subtle cyan at initial opacity 0.35; dash samples are pale cyan at opacity 0.63 (multiplier 1.8). The actual player remains opaque white.

Expired samples are compacted in place; a full buffer evicts its oldest sample. At most one sample is added per update, avoiding duplicate positions after slow frames. No per-frame effect allocation, extra texture, flashing, or camera shake is introduced.

F3 retains magenta platform bounds and lime/orange grounded/airborne player outlines, and adds three unlabelled bars at upper left:

1. Horizontal speed, full at normal cap and cyan during dash.
2. Cooldown recovery, full when the cooldown is ready.
3. Air-dash allowance, orange empty outline when spent.

Bars and bounds are disabled initially and never enter physics calculations. They are temporary development graphics, not final UI. All effects are procedural placeholders and do not count toward the assignment's five required AI-generated images.

## Automated verification

Use the existing build/run commands above. The framework-free runner invokes actual production methods without graphics initialization or physical keyboard input.

Final result: **24 player regressions, 20 collision cases, 29 speedster cases, 25 camera cases, and 4 world cases passed**. Old one-screen regression fixtures now use explicit fixture dimensions/spawn instead of depending on the expanded playable layout. The previous narrow-platform route remains a fixture; the new full-world route is tested separately.

Camera coverage includes initialization, both dead zones, no drift/overshoot, isolated fixed-target smoothing at 30/60/120 updates, lookahead/reversal/blocked dash, all boundaries, smaller/nonzero-origin worlds, coordinate conversion/round trips, matrix consistency, visibility and immediate reset. World checks cover geometry, X>1280 movement, actual world boundaries, the continuous route and recovery of player/trails/camera.

Selected commands (substitute the local SDK variable as above):

```powershell
& $crynxsoftDotnet run --project .\checks\Crynxsoft.Checks.csproj -- --camera-only
& $crynxsoftDotnet run --project .\checks\Crynxsoft.Checks.csproj -- --world-only
& $crynxsoftDotnet run --project .\checks\Crynxsoft.Checks.csproj -- --camera-only "--filter=Right world boundary"
```

The right-boundary case passed, then failed after production maximum X was temporarily increased by 32px: expected 6400, actual 6432. Exact original source bytes were restored; the build and complete suite then passed. Expected values were not changed. Actual output and hashes are preserved in `docs/phase-04/verification/`. This is camera development evidence, not the required later patrol-agent demonstration.


## Known limitations and placeholders

- The solver assumes static axis-aligned solids and valid initial placement. It does not repair initial overlaps or provide continuous diagonal time-of-impact physics; corner behaviour follows horizontal-first resolution.
- At configured rates, running/dash move 12/25 pixels per 60 Hz update. Controller tests cover both against thin walls; prior solver tests cover specific 20,000-pixel single-axis displacements. These are not guarantees of arbitrary future speeds.
- Gravity is semi-implicit Euler; changed simulation timesteps can slightly change jump arcs and support-transition timing.
- The window is fixed; no final level, moving/one-way platforms, slopes, enemies, health, combat, victory/defeat, menus, final restart, audio, animation, or final art.
- All visuals remain placeholders: navy background, white player, slate platforms, blue obstacle, cyan accents, running/dash afterimages, debug outlines/bars, and the shared white pixel.
- Camera-relative startup was observed. Brief automated F4 input was inconclusive; scrolling feel, trails/UI during scrolling, F3/F4 and Escape remain pending manual verification.

## Phase 04 manual acceptance checklist — pending

- [x] Observe title Crynxsoft, camera-relative player/ground/raised platforms at spawn, visible cursor, and initially hidden debug graphics.
- [ ] A/D and Left/Right accelerate progressively; release brakes to rest; reversal brakes before moving the other way.
- [ ] Opposite inputs behave as neutral input; facing persists when no valid direction is held.
- [ ] Jump from rest and while running; running jumps travel farther without gaining height.
- [ ] Air control is responsive with weaker release braking; no double jumps or held-Space repeat.
- [ ] Traverse sections A–F, including momentum/dash gaps, the obstacle bypass, ascent and descent.
- [ ] Either Shift triggers a short faster dash; neutral input uses facing; opposite input cannot steer active dash.
- [ ] Jump is ignored during dash and gravity resumes afterward.
- [ ] Held Shift never repeats; cooldown rejects immediate retry and does not queue input.
- [ ] One air dash is available until landing, including when a ground dash leaves a ledge.
- [ ] Dash into both obstacle sides and world boundaries; stop without penetration or restored exit velocity.
- [ ] Standing, ceiling impacts, platform edges, gaps and horizontal boundaries remain correct.
- [ ] Trails appear at speed, brighten during dash, fade promptly, and keep the real player readable.
- [ ] Falling recovery clears trails/dash/cooldown and resets facing; held keys do not reactivate automatically.
- [ ] F3 toggles bounds and three bars once per press, then hides them again.
- [ ] Escape closes the game; Rider runs the existing project using .NET 11.

- [ ] Travel past X1280; the camera follows without changing physics or exposing invalid world areas.
- [ ] Test low-speed dead zones, high-speed lookahead, reversal, dash interruption and stationary stability.
- [ ] Check vertical tracking on Section E/F and player visibility during running, jumps, dashes and normal falls.
- [ ] F3 bars stay fixed while collision outlines and trails stay aligned with the world; F4 overlays toggle independently.
- [ ] Fall far from spawn: player/trails reset and the camera returns immediately with no lingering lookahead.
- [ ] Review pixel-art stability during fractional scrolling and both world-edge camera clamps.

## Records and planned work

Phase 01: fb7ce5f; Phase 02: 9a4c606; Phase 03: f68116c. The user confirmed Phase 03 complete. Previous archives retain historical pre-commit statements. Phase 04's original request, approved plan, report and outputs are in docs/phase-04/; its chronological record is docs/prompts/004-phase-04.md. No Phase 04 commit has been created; review and required checks precede a commit.

Later phases may add drones, final artwork/animation, an emergency relay, victory/defeat and restart. Those remain planned; momentum, dash, camera and the expanded development world are implemented.
