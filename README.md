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
| F5 | Toggle drone bounds, patrol range, probes and direction markers; initially off |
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
- Three independently patrolling Sentinel-01 drones, environment probes, swept player contact, temporary screen feedback and recovery reset.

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
  Entities/PatrolDrone.cs
  Effects/SpeedTrail.cs
  Physics/CollisionSystem.cs
  Physics/DroneContactSystem.cs
  Physics/MotionPath.cs
  World/Platform.cs
  World/Level.cs
  checks/
    Crynxsoft.Checks.csproj
    PlayerPhysicsChecks.cs
    CollisionChecks.cs
    SpeedsterChecks.cs
    CameraChecks.cs
    WorldTraversalChecks.cs
    PatrolDroneChecks.cs
    DroneContactChecks.cs
  docs/prompts/001-phase-01.md
  docs/prompts/002-phase-02.md
  docs/prompts/003-phase-03.md
  docs/prompts/004-phase-04.md
  docs/prompts/005-phase-05.md
  docs/prompts/006-phase-06.md
  docs/phase-01/
  docs/phase-02/
  docs/phase-03/
  docs/phase-04/
  docs/phase-05/
  docs/phase-06/
  README.md
  AGENTS.md
  .gitignore
```

Program starts/disposes the game. Game1 coordinates input sampling, player/drone/contact/camera/effect updates and separate world/UI drawing. Level owns geometry, spawn and drones. Player owns momentum, support, dash timers/counters and recovery; Camera2D only reads resolved center/velocity. CollisionSystem retains its existing player solver and adds reusable support-span/solid-overlap queries without graphics calls. PatrolDrone owns reflex decisions and movement; DroneContactSystem owns contact history and feedback. SpeedTrail reads player state without modifying gameplay.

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

Update order is player simulation/recovery, drone movement and contact evaluation (or reset on recovery), camera update or immediate reset, then trails. On `WasRecoveredThisUpdate`, drone objects return to configured spawn/direction, contact tracking and feedback clear, and camera Reset clears base lag and both lookahead values. Trails clear through the same existing signal. No contact sweep is evaluated across the recovery teleport.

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

Phase 06 result: **143 passed, 0 failed, 0 filtered out**: 24 player regressions, 20 collision, 29 speedster, 25 camera, 4 world, 24 patrol and 17 drone-contact cases. Phase 05's historical result was 139. Old one-screen regression fixtures use explicit fixture dimensions/spawn; the full-world route remains separate.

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
- The window is fixed; no final level, moving/one-way platforms, slopes, health, combat, victory/defeat, menus, final restart, audio, animation, or final art.
- All visuals remain placeholders: navy background, white player, slate platforms, blue obstacle, cyan accents, running/dash afterimages, debug outlines/bars, and the shared white pixel.
- Camera-relative startup was observed. Brief automated F4 input was inconclusive; scrolling feel, trails/UI during scrolling, F3/F4 and Escape remain pending manual verification.

## Existing manual acceptance checklist — retained pending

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

Phase 01: fb7ce5f; Phase 02: 9a4c606; Phase 03: f68116c; Phase 04: abacf55; Phase 05: 48171e6. Earlier archives retain their historical pre-commit statements. Phase 06's original request, approved scope, audit/report and genuine baseline/correction/mutation evidence are in docs/phase-06/; its chronological record is docs/prompts/006-phase-06.md. Phase 06 changes remain uncommitted for review. Automated verification is complete; manual gameplay acceptance remains pending.

Later phases may add final artwork/animation, an emergency relay, victory/defeat and restart. Momentum, dash, camera, expanded development world and simple reflex patrol drones are implemented.

## Sentinel-01 — Phase 05

Industrial security drones continue their patrols during the city's energy-grid malfunction. They are predictable platform-supported units with dark metallic armour, silver panels, a directional red sensor and cyan accent, drawn procedurally with the shared white texture. These are placeholders, not final artwork or any of the assignment's five AI-generated images.

Sentinel-01 is a simple reflex agent because it selects its patrol actions from current environmental percepts using predefined condition-action rules, without planning, learning or maintaining an internal model of the environment.

Each instance owns spawn, initial/current direction, float current/previous position, velocity, dimensions, speed, left-edge limits and selected action/reason. Simulation needs only platform geometry; drawing is separate and owns no resources. Player positions and contact history never enter patrol decisions. Direction is ordinary locomotion state.

Current percepts are remaining patrol distance, nearest solid obstruction in the intended path plus a 12px probe, and connected coplanar foot support with a 10px leading-edge lookahead and 4px downward probe. Condition-action rules:

1. Evaluate the current direction against patrol limits, obstacles, then support; the closest allowed distance wins, with that order breaking equal-distance ties.
2. Move through available space. On reaching a limit, reverse if the opposite direction is available.
3. If already blocked, evaluate the opposite direction before moving; reverse once if valid.
4. If both directions are blocked, remain still with stable direction and reevaluate next update.
5. Zero speed or zero range stays still.

PatrolMinX/PatrolMaxX constrain the **left edge**, never the center. Movement clamps to those limits and uses the existing horizontal path solver. Obstacle clearance stops 12px short of the nearest blocking face. Floors and ceilings with no vertical interior overlap are not walls. The support query expands only the current coplanar connected platform interval, tolerating seams up to 0.1px; lower distant surfaces and disconnected ground across gaps are excluded. It checks full-body support and bounds the leading edge before a gap, even for a displacement crossing the whole gap.

There is at most one reversal per update; unused movement time at the first limit is discarded. Free travel is time based and tested at 30/60/120 updates, but endpoint phase/travel around reversals can vary with timestep. Tested large updates include 10-second boundary clamping and 2-second gap approach; this is not an arbitrary-delta guarantee. Configuration rejects invalid/nonfinite values, nonpositive dimensions, negative speed, unordered/out-of-world limits, out-of-range spawn, initial solid overlap, floating spawn and incomplete support. Static horizontal supports are required.

| Drone tuning | Value |
| --- | ---: |
| Width / height | 48 / 40 px |
| Patrol speed | 150 px/s |
| Obstacle / edge probe | 12 / 10 px |
| Support probe depth / boundary tolerance | 4 / 0.1 px |
| Contact indicator duration | 0.20 s |

Defaults match the proposed values; existing player tuning and all 27 solids are unchanged. Visual settings and immutable spawn definitions also live in Tuning.

| Instance | Spawn (left, top) | Initial direction | Left-edge range | Actual support |
| --- | --- | --- | --- | --- |
| A — introduction | (2050,1080) | Right | 1980..2240 | B ground: (1760,1120,840,80) |
| B — momentum | (3760,1080) | Left | 3600..4000 | C ground: (3440,1120,660,80) |
| C — edge patrol | (5900,832) | Right | 5840..5972 | E step: (5840,872,180,24) |

C turns at effective left-edge X5850 and X5962 because support lookahead reserves 10px inside each platform edge. A/B have safe approaches and tested running-jump bypasses. A focused real-controller fixture jumps over C onto the next step, landing at approximately (6042.33,728). These fixtures prove local avoidance; they are not a manual no-contact run from spawn.

Level updates every drone, including off-screen units. All positions, limits, queries and bounds stay in world space; drones use the same camera matrix once when drawing. No camera data enters the AI and no simulation culling is added. Repeated recovery resets existing objects instead of duplicating them.

### Contact contract

DroneContactSystem uses float gameplay bounds and strict positive-area overlap: exact edge/corner touch is not contact. Game1 passes the real Player and the drone collection, so contact compares their recorded movement portions over shared time intervals. Relative swept AABB detects running, jumping and dash crossings with separated final rectangles. Trails and decorative graphics are excluded; dash has no immunity. Contact never blocks, damages, defeats or resets either body in this phase.

Per-drone results distinguish Began, Continuing, Ended and final IsOverlapping. A transient crossing sets Began and Ended together; sustained overlap begins only once. CrossedThisUpdate means the swept interval intersects, including continuous overlap. On recovery all history clears before further evaluation.

**Phase 06 path contract:** MotionPath is a fixed 16-point contact-only buffer per entity. Player records the existing dash and ordinary/braking portions, preserving the intermediate turning position. Resolved horizontal clipping adds arrival/hold points; vertical landing/ceiling arrival adds a breakpoint using the existing semi-implicit vertical speed. Drone records travel at its configured speed followed by a hold at its first limit. Contact merges both traces' time boundaries, then sweeps each shared linear interval. Reset clears traces; no recovery teleport is swept.

This fixes the reproduced missed braking excursion and the tested early drone-stop timing. It does not change player/drone positions, velocities, timers, collision responses, camera or effects. Within a horizontal accelerating portion, contact position is linearly interpolated and clipped arrival time uses the resolved-distance fraction of that portion. Vertical motion is overlaid on those times. This remains an approximation of simultaneous motion and does not provide exact accelerated time of impact, arbitrary corner/occlusion correctness, or arbitrary-delta physics. A focused blocking-wall dash regression passes; it is not proof of all corner configurations. The endpoint overload remains available for explicitly linear callers/fixtures; Game1 uses the trace-aware Player overload.

Contact refreshes a small static red 100×8px indicator at viewport (1164,16) for 0.20s after the last contact update. It stays fixed in the separate screen pass. It is development feedback, not health or a defeat state.

F5 adds red drone bounds, yellow range, orange immediate obstacle probe, cyan support probe and direction marker. The probe outlines show local sensing, not the entire swept query. Debugging is initially off and only reads simulation state; action and reversal reason remain available to checks without a font dependency.

### Patrol verification and genuine mutation

```powershell
& $crynxsoftDotnet run --project .\checks\Crynxsoft.Checks.csproj -- --drone-only
& $crynxsoftDotnet run --project .\checks\Crynxsoft.Checks.csproj -- --contact-only
& $crynxsoftDotnet run --project .\checks\Crynxsoft.Checks.csproj -- --drone-only "--filter=Complete patrol cycle production defaults"
```

The complete-cycle test uses the real production default speed, fixed 600 updates at 60Hz, range [100,300], independent minimum travel/departure expectations and both endpoint reversals. Original: 24 patrol cases passed; cycle travelled 1500px. Changing only production DronePatrolSpeed from 150f to 0f produced exit 1 and "Drone must move away from its starting position" (0 passed, 1 failed, 23 not executed). Original source bytes were restored in finally and SHA256 matched. Restored: 24 patrol cases passed; final full suite: 139 passed. Build: zero warnings/errors. Logs are in docs/phase-05/verification/.

For historical Phase 05 assessment, use its archived original/pass/fail/restored logs and restoration hashes. Its verification script initially named the solution incorrectly for the final build; the corrected build passed and the command error remains archived. Phase 05 reported its contact limitation honestly. Phase 06 reproduced and corrected one manifestation, with a genuine regression failure preserved separately from the intentional patrol mutation.

### Phase 06 audit and correction evidence

The clean baseline at 48171e6 restored/built with zero warnings/errors and passed all 139 prior checks. Review found a real contact miss at normal 60Hz: after a D press, the A braking update reached X120.52381 before finishing at X120.462585. A drone at X152.5 was briefly overlapped by the 32px-wide player, although both update endpoints were separated. The added reversal regression failed before the production correction and now passes.

Four focused cases cover the reversal, a wall-blocked dash, early drone stopping on the shared clock, and actual running/falling contact at 30/60/120 updates. Real dash and local avoidance fixtures now use the same trace-aware API as Game1. Running-jump assertions also require landing without recovery and equal approximately 112px apex rise at 60Hz. Existing tests and their independent expected outcomes are retained.

A separate deterministic comparison against the preserved Phase 05 assembly matched gameplay states bit for bit across 21,600 scripted updates at 30/60/120Hz, including five recoveries. It includes player/dash state, drone locomotion, camera and trail count/opacity; this does not prove all possible input sequences or visually verify rendering. State SHA256: F7C89143ED78FDD816D9924B72DF818C1FFC16B7C4B28ADB4889958AF2F78F7E.

The mandatory patrol cycle was preserved unchanged. Fresh Phase 06 evidence again shows 24 patrol passes at 150f; changing only production DronePatrolSpeed to 0f fails with "Drone must move away from its starting position"; exact source bytes are restored in finally and hash-checked; the restored patrol suite passes. Final full suite: 143 passes, no failures or filtered cases; final build: zero warnings/errors. Logs are in docs/phase-06/verification/. No optional extra mutation, dependency, commit, staging or push was added.

Test limits remain explicit: recovery fixtures call reset methods rather than Game1 itself; the full-world route does not update enemy/contact simulation; local avoidance fixtures test all three placements. The first 24 checks fail fast, so later suites must be labelled unexecuted if an earlier assertion aborts. No resource leak or critical gameplay failure was established; resource review was inspection, not profiling.

Phase 06 native startup rendered correctly and window-close exited 0. Brief D/F3/Escape taps caused no reliably observable change and are **Partial/inconclusive**, not proof of a control defect or a manual pass. Live drone feedback, scrolling, extended controls and recovery presentation still require the manual checklist below.

### Phase 05 manual gameplay checklist — pending

- [x] Actual game launched; title, white player, ground and raised platforms rendered at spawn, debug overlays hidden; window closed normally with exit 0.
- [ ] Traverse to A/B; observe independent movement and both reversals, jump past them, and review readability at running/dash speed.
- [ ] Reach C via ascent; watch several edge reversals and jump to the next step without contact.
- [ ] Cross a drone while running, jumping and dashing; check the short red indicator, with no damage, blocking or automatic reset.
- [ ] Remain overlapping, separate and reenter; feedback stays stable and renews appropriately.
- [ ] Toggle F3/F4/F5 separately; check alignment, hidden defaults, bounds/probes/ranges and sensor facing.
- [ ] Scroll horizontally/vertically; drones stay aligned with supports and contact feedback stays fixed in the viewport.
- [ ] Fall far from spawn; player/camera/trails recover together, all drones return to initial positions/directions, no stale feedback or duplicated drones.
- [ ] Confirm Escape and both movement/Shift controls in Rider; review the retained earlier manual checklist.

Startup does not expose drones because their placements are off-screen. No claim is made that their live visuals, F5 keyboard toggle, contact feedback or full traversal were manually verified. No performance benchmark was performed.
