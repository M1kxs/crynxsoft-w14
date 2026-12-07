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
| Escape | Close the game |

Opposite directions are neutral input and apply deceleration. Holding Space through landing does not repeat jumps. Holding Shift does not repeat dashes or queue one during cooldown. Directional input updates facing; neutral input retains it.

## Implemented systems

- Windowed 1280 × 720 game, title Crynxsoft, visible cursor, fixed 60 updates/sec.
- Float position/velocity, progressive acceleration, release deceleration, reversal braking, and air control.
- Grounded jumping with horizontal momentum, gravity, and capped falling velocity.
- Timed horizontal dash, cooldown, one airborne dash, obstacle/boundary interruption, and recovery reset.
- Nine static solid rectangles with separate horizontal/vertical movement-path collision checks.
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
  docs/prompts/001-phase-01.md
  docs/prompts/002-phase-02.md
  docs/prompts/003-phase-03.md
  docs/phase-01/
  docs/phase-02/
  docs/phase-03/
  README.md
  AGENTS.md
  .gitignore
```

Program starts/disposes the game. Game1 coordinates input sampling, player/effect updates and drawing. Level owns geometry/spawn. Player owns momentum, support, dash timers/counters and recovery. CollisionSystem is unchanged from Phase 02 and has no graphics calls. SpeedTrail reads player state without modifying gameplay. There is no complex state machine: existing support plus an explicit dash flag/timers distinguish movement conditions.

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

## Collision and temporary level

The solver checks entire movement paths, resolving X then Y against the nearest crossed solid face. It cancels only the blocked velocity component. Feet must overlap a platform positively and be within the centralized 0.001-pixel contact tolerance of its top to count as supported. This tolerance does not move the player. Losing support after horizontal movement prevents a jump and starts gravity.

| Solid | X | Y | Width | Height |
| --- | ---: | ---: | ---: | ---: |
| Starting ground | 0 | 640 | 360 | 80 |
| Central ground | 460 | 640 | 380 | 80 |
| Final ground | 1080 | 640 | 200 | 80 |
| A | 170 | 552 | 150 | 24 |
| B | 360 | 480 | 150 | 24 |
| C | 550 | 400 | 150 | 24 |
| D | 740 | 320 | 150 | 24 |
| E | 950 | 480 | 180 | 24 |
| Obstacle | 780 | 544 | 40 | 96 |

Approved Phase 03 adjustments: A is 8 pixels higher so its underside is flush with the standing player's head, opening the starting runway. Final ground moves 140 pixels right and narrows to remain in the window, widening the second ground gap to 240 pixels. Other rectangles are unchanged.

The unchanged jump rises about 112 pixels at 60 updates/sec; the first ascent is now 88 pixels. The production-controller route reaches A–E and final ground continuously without penetration or teleporting. Its input driver now brakes and settles between jumps. The widened gap supports air-dash testing but is not a mandatory dash-only gate.

Accelerating to 720 takes about 0.30 seconds/108 pixels; braking from maximum takes about 86 pixels. The opened runway accommodates both. This single-window development level limits sustained speed testing; focused open fixtures provide more space without adding a camera or a second playable level. It is not the final 2–3-minute level.

There is no invisible floor in gaps. Beyond recovery Y=848, the player returns to (120,576); position/previous position, velocity, dash timers/state, air allowance, and default facing reset. Effects clear on the recovery flag. Keyboard history survives so held Space/Shift cannot reactivate automatically. This is temporary development recovery, not defeat or final restart mechanics.

## Procedural effects and F3 debugging

Above 480 px/s or during a dash, SpeedTrail periodically samples positions into a fixed 12-slot array. Samples fade over 0.18 seconds. Running samples are subtle cyan at initial opacity 0.35; dash samples are pale cyan at opacity 0.63 (multiplier 1.8). The actual player remains opaque white.

Expired samples are compacted in place; a full buffer evicts its oldest sample. At most one sample is added per update, avoiding duplicate positions after slow frames. No per-frame effect allocation, extra texture, flashing, or camera shake is introduced.

F3 retains magenta platform bounds and lime/orange grounded/airborne player outlines, and adds three unlabelled bars at upper left:

1. Horizontal speed, full at normal cap and cyan during dash.
2. Cooldown recovery, full when the cooldown is ready.
3. Air-dash allowance, orange empty outline when spent.

Bars and bounds are disabled initially and never enter physics calculations. They are temporary development graphics, not final UI. All effects are procedural placeholders and do not count toward the assignment's five required AI-generated images.

## Automated verification

The existing dependency-free runner exercises real production code without a graphics window. It reports **24 adapted regression checks**, **20 collision cases**, and **29 speedster cases** passing. Old instant-speed/stopping expectations were intentionally changed for momentum; collision and jump guarantees remain covered. Checks include 30/60/120 updates, partial dash expiry, cooldown input, air limits, thin solids, recovery, trail bounds/expiry, and effect independence.

Run one selected case using the local SDK variable above:

```powershell
& $crynxsoftDotnet run --project .\checks\Crynxsoft.Checks.csproj -- --collision-only "--filter=Falling onto platform"
& $crynxsoftDotnet run --project .\checks\Crynxsoft.Checks.csproj -- --speedster-only "--filter=Cooldown rejects immediate grounded retry"
```

The cooldown case passed, then failed for the expected reason after production DashCooldown was temporarily set to zero: an immediate second grounded dash was accepted. Exact original source bytes were restored, then the build and entire suite passed. No test expectation was changed. Actual output is under `docs/phase-03/verification/`. This is a movement-system demonstration, not the later required patrol-agent test.

## Known limitations and placeholders

- The solver assumes static axis-aligned solids and valid initial placement. It does not repair initial overlaps or provide continuous diagonal time-of-impact physics; corner behaviour follows horizontal-first resolution.
- At configured rates, running/dash move 12/25 pixels per 60 Hz update. Controller tests cover both against thin walls; prior solver tests cover specific 20,000-pixel single-axis displacements. These are not guarantees of arbitrary future speeds.
- Gravity is semi-implicit Euler; changed simulation timesteps can slightly change jump arcs and support-transition timing.
- The window is fixed; no scrolling camera, final level, moving/one-way platforms, slopes, enemies, health, combat, victory/defeat, menus, final restart, audio, animation, or final art.
- All visuals remain placeholders: navy background, white player, slate platforms, blue obstacle, cyan accents, running/dash afterimages, debug outlines/bars, and the shared white pixel.
- Startup/adjusted level rendering was observed. Brief automated F3/Shift taps were inconclusive. Real keyboard play, moving trail appearance, F3, and Escape remain pending.

## Manual acceptance checklist — pending

- [x] Observe title Crynxsoft, player, platforms, adjusted gaps, visible cursor, and initially hidden debug graphics.
- [ ] A/D and Left/Right accelerate progressively; release brakes to rest; reversal brakes before moving the other way.
- [ ] Opposite inputs behave as neutral input; facing persists when no valid direction is held.
- [ ] Jump from rest and while running; running jumps travel farther without gaining height.
- [ ] Air control is responsive with weaker release braking; no double jumps or held-Space repeat.
- [ ] Traverse A–E and final ground, braking between jumps as needed.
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

## Records and planned work

Phase 01 commit: `fb7ce5f`. Phase 02 commit: `9a4c606`; the user confirmed Phase 02 complete. Their archives retain historical pre-commit wording. Phase 03's original request, approved plan, report and verification output are under `docs/phase-03/`; the chronological record is `docs/prompts/003-phase-03.md`. No Phase 03 commit has been created; review and required checks precede a commit.

Later phases may add scrolling, drones, final artwork/animation, an emergency relay, victory/defeat and restart. Those features remain planned; momentum, dash and static obstacles are implemented.
