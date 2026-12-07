# Crynxsoft

An original 2D speedster action platformer built with C# and MonoGame DesktopGL. Starting point: **Original game**.

An energy-grid failure threatens a futuristic metropolis. Cross the damaged industrial district, avoid Sentinel-01 patrols, and reach the emergency energy relay to stabilize the city's power network. The eventual suit is white with silver details and cyan accents. Current graphics and text are procedural placeholders.

## Development environment and commands

Existing flat solution: `Crynxsoft_Solution.slnx`; game: `Crynxsoft.csproj`; target `net11.0`; existing package `MonoGame.Framework.DesktopGL 3.8.6.1`. Validation uses SDK **11.0.100** on Windows. No Phase 07 package, external font, content builder or asset dependency was added.

```powershell
$crynxsoftDotnet = 'C:\Users\migue\Documents\Codex\2026-12-03\files-pasted-by-the-user-crynxsoft\work\dotnet-sdk\dotnet.exe'
Set-Location 'C:\Users\migue\RiderProjects\Crynxsoft_Solution'
& $crynxsoftDotnet restore .\Crynxsoft_Solution.slnx
& $crynxsoftDotnet build .\Crynxsoft_Solution.slnx --no-restore
& $crynxsoftDotnet run --project .\Crynxsoft.csproj --no-build
& $crynxsoftDotnet run --project .\checks\Crynxsoft.Checks.csproj
& $crynxsoftDotnet run --project .\checks\Crynxsoft.Checks.csproj -- --session-only
```

With .NET 11 installed globally, use `dotnet` instead of the local executable. In Rider, open the existing solution and select that executable under Settings > Build, Execution, Deployment > Toolset and Build. The separate framework-free checks executable is not in the solution; run it explicitly rather than treating a solution build or `dotnet test` as gameplay-test execution.

## Controls and complete gameplay loop

| Input | Action |
| --- | --- |
| A/D or Left/Right | Accelerate, brake and move |
| Space | Fresh grounded jump |
| Either Shift | Fresh eligible horizontal dash |
| R | Fresh press restarts from Playing, Victory or Defeat |
| Escape | Exit from every state |
| F3 / F4 / F5 | Player/collision bars, camera overlays, drone probes; initially off |

Reach the relay automatically; no interaction key is required. One valid drone contact or a fall beyond the world ends the attempt. There is no health, combat, countdown or time-based defeat. On a result screen, press R to try again or Escape to exit.

Opposing movement keys are neutral input with deceleration. Jump and dash require fresh presses; held Space does not repeat jumps and held Shift does not repeat or queue dashes. Neutral input retains facing. Restart synchronizes current keyboard history: held R cannot repeat, and held Space/Shift cannot become fresh actions. Held movement can resume on the next update.

## Session, outcome and restart architecture

`GameSession` owns the actual graphics-independent update gate for the level, player, drones, contacts, relay, camera and trails. `Game1` samples input, handles Escape/debug toggles, invokes the session once and renders it. Simulation is not duplicated inside result renderers.

- Initial state: Playing, no defeat reason, elapsed time zero, attempt 1.
- Playing may transition once to Victory or Defeat.
- Victory and Defeat reject further outcomes until an explicit restart.
- Restart from any state returns to Playing and increments the attempt exactly once.

**Priority:** event times are not exact enough for chronological ordering. When one update detects several outcomes, DroneContact takes priority over FallenOutOfWorld; either defeat takes priority over relay activation. The relay is not activated after defeat.

The completed active update advances the double-precision elapsed accumulator, updates final camera/effects presentation, and records the result. Subsequent terminal updates freeze player/drones, collision, dash timers, clock, camera and effects. The clock uses simulated delta time, not the wall clock; outcome precision is one update rather than exact impact time.

`GameSession.RestartLevel` is the authoritative whole-attempt reset. It reuses the same player, level, relay and drone instances; resets player position/previous position/velocity/support/facing/dash/cooldown/air allowance/trace/input history; resets drone state and contacts; clears trails/feedback; resets relay activation, camera/base/lookahead, elapsed/final time and objective hint; and returns to Playing. It creates no graphics resources. A restart consumes that update without advancing gameplay time.

The former player auto-recovery block was extracted into explicit `Player.Reset`. Falling never teleports automatically. `WasResetThisUpdate` is an explicit reset signal for component/effect checks. The old `Player.Update` spawn parameter and `FallingRecoveryY` tuning alias remain for existing fixture compatibility; they do not enable automatic recovery.

## Objective and defeat geometry

The unchanged development world is **7680×1440**, with 27 static solids, viewport 1280×720 and spawn **(120,1056)**. Sections A–F cover acceleration, precision, momentum gaps, dash/obstacle testing, ascent and descent. Ground gaps are 100, 240 and 360px. Ascending steps rise 80–88px and the thin 8px wall is jumpable.

| Relay setting | Value |
| --- | --- |
| Body | (7424,960), 96×160 |
| Activation region | (7432,980), 80×120 |
| Right world-edge margin | 160px |
| Support | Existing final ground, (6800,1120,880,80) |
| Falling defeat | Player **top edge >1568**, strictly |

The 128px defeat margin preserves the previous threshold below world bottom1440. Viewport visibility never determines defeat. The relay is non-solid, clear of the final raised step and outside drone patrols. Activation requires positive-area overlap with its activation region or a crossing along the resolved contact path; exact edge/corner touch and decorative graphics are not activation. One activation wins an attempt.

Relay queries reuse `DroneContactSystem.HasContact` against a stationary path, not a second high-speed contact algorithm. A real dash crossing with separated endpoints activates; a dash clipped by a solid wall cannot activate the relay behind it under the tested fixture.

## Preserved movement, collision and camera

| Movement setting | Value |
| --- | ---: |
| Max running speed | 720px/s |
| Ground acceleration / release deceleration / reversal braking | 2400 / 3000 / 4200px/s² |
| Air acceleration / release deceleration / reversal braking | 1200 / 350 / 1800px/s² |
| Jump speed / gravity / fall cap | 650px/s / 1800px/s² / 1000px/s |
| Dash speed / duration / cooldown | 1500px/s / 0.16s / 0.85s |
| Air dash allowance | 1, restored by genuine landing |
| Trails | Threshold480px/s; interval0.025s; lifetime0.18s; maximum12 |

Float movement integrates horizontal acceleration/braking segments. Opposite input brakes before reversing. Running jumps carry momentum with the same height as stationary jumps; no double jump, coyote time or jump buffering. Dash locks direction, suspends gravity and normal movement/jump handling, splits at expiry/interruption, and uses the existing collision solver. Walls/world bounds cancel dash velocity; landing alone restores the air allowance.

The unchanged collision solver checks movement paths against nearest axis-aligned solid faces, horizontally then vertically. Support requires actual foot overlap within0.001px. It assumes valid initial placement and static solids; it is not general diagonal continuous physics.

Camera2D remains read-only with respect to gameplay: persistent160×120 dead zone, X/Y sharpness8/5, anchor0.45/0.55, lookahead0.30s capped±280, lookahead sharpness10 and threshold80px/s. It clamps to the world, handles smaller/nonzero-origin worlds and safeguards player visibility. All world drawing shares one translation; HUD/results are untransformed. Restart resets framing immediately to camera(0,692), with no lookahead.

## Sentinel-01 and contact contract

Sentinel-01 is a simple reflex agent because it selects its patrol actions from current environmental percepts using predefined condition-action rules, without planning, learning or maintaining an internal model of the environment.

Percepts are remaining patrol distance, nearest blocking solid and connected coplanar foot support. Rules constrain travel by boundary, obstacle and support; move if possible; reverse once when a limit is reached and the opposite direction is available; remain still if both directions are blocked. The closest limit wins, with boundary/obstacle/support order breaking ties.

Limits constrain the drone's **left edge**. Width/height48×40px, speed150px/s, obstacle clearance12px, edge lookahead10px, support depth4px and tolerance0.1px remain unchanged. Connected coplanar platforms allow seams; disconnected or distant lower platforms do not provide support across gaps. Unused movement time at the first limit is discarded, so reversal phase can vary by timestep.

| Drone | Spawn | Direction | Left-edge range |
| --- | --- | --- | --- |
| A | (2050,1080) | Right | 1980..2240 |
| B | (3760,1080) | Left | 3600..4000 |
| C | (5900,832) | Right | 5840..5972 |

C's effective turning positions reserve10px inside the platform edges. Off-screen drones update during Playing; camera position never enters decisions. F5 only draws bounds, ranges, local probes and direction.

Phase06's fixed16-point `MotionPath` records dash/braking portions, resolved clips/holds, vertical stops and drone travel/holds. Contact merges both paths' time boundaries, then sweeps shared linear intervals using float gameplay dimensions. Trails and decorative graphics do not count; dash gives no immunity. Per-drone Begin/Continuing/End state remains available; contact now causes formal defeat.

**Remaining limit:** interpolation within accelerating portions and clipped arrival timing is approximate; vertical motion is overlaid on those times. This does not guarantee exact accelerated impact times, all corner/occlusion cases, arbitrary deltas or future speeds. Phase07 inherits that explicit contract for both relay and enemy contact.

## Temporary interface and text

HUD: persistent objective, MM:SS time, attempt number, basic controls and dash status. Existing F3 diagnostic bars remain available below the HUD. A five-second non-blocking introduction explains the mission and failure.

Results: final world view under a dark0.78 overlay, cyan Victory or red Defeat, reason, MM:SS.mmm final time, attempt and R/Escape instructions. The result remains stable until restart. Dash status reads existing player state; no extra scoring system.

`UI/BitmapFont` is an original5×7 uppercase alphabet/numerals/punctuation drawn with the shared white pixel. No SpriteFont asset, machine-specific font path, download, font licence dependency or content-builder package is required. UI strings and pixel glyph data ship as source and build with the game. It is intentionally a small placeholder alphabet.

Relay, text, HUD and results remain procedural placeholders and do not count toward the five required AI-generated images. No final art, animation or audio is included.

## Structure and verification

Production additions: `Core/GameState.cs`, `DefeatReason.cs`, `GameSession.cs`, `Entities/GoalRelay.cs`, `UI/BitmapFont.cs`, `GameplayHud.cs`, `ResultScreen.cs`. Existing Player, PatrolDrone, CollisionSystem, MotionPath, DroneContactSystem, Camera2D, Level, Platform and SpeedTrail retain their focused responsibilities.

Baseline at **b421b8c (Phase06)**: clean tree; restore/build passed with zero warnings/errors;143 checks passed. Phase07 final: **161 passed,0 failed,0 filtered out**: prior143 cases (four auto-recovery fixtures intentionally adapted to explicit reset), plus18 session/relay/restart/integration cases. New checks run the actual GameSession gate rather than duplicating Game1 reset calls.

A live-session route reaches the relay with contact defeat enabled, all three original drones active and no teleport/reset. It clears the gaps/wall, uses a running jump for the ground encounter and times the elevated ascent from a safe step. Earlier unsafe driver attempts genuinely lost to drones; logs preserve them. The final driver makes1792 update calls, including120 frozen terminal checks; this is a deterministic test result, not a measured novice playtime or Phase08's final2–3-minute level.

The selected restart-position test passes at spawn(120,1056), fails when the authoritative reset alone is temporarily changed to X+1, then passes after exact byte restoration. Failure: **Restart must restore exact player spawn**. The full161 cases and final build pass afterward; restoration hashes and actual logs are archived.

Sentinel-01's existing production-speed mutation evidence from Phases05/06 is preserved unchanged; the original production cycle still passes. No deliberate mutation remains. Historical archives and commits are not rewritten.

## Manual acceptance and remaining work

Actual Phase07 startup was observed with readable HUD, timer, attempt01, controls and dash status. Movement, trails and camera-relative scenery were observed during user activity. The game window was left under user control and later closed with exit0; this does not certify every key or encounter. Computer Use was subsequently stopped before the result-render fixture could be visually inspected; no result-screen visual pass is claimed.

Remaining manual checks are recorded in the phase report: objective introduction, live relay/victory presentation, both defeat screens, terminal freezing, R from every state, held R/Space/Shift, immediate reset/camera/attempt behaviour, fixed HUD during scrolling, F3/F4/F5 and Escape in every state. Automated passes do not replace these observations.

The environment remains a temporary complete-loop development level. Phase08 final level design, Phase09 final artwork, animation/audio and other excluded features are not implemented. Contact approximation and axis-separated geometry limits remain. No performance benchmark is claimed.

Records: Phase01 fb7ce5f; Phase02 9a4c606; Phase03 f68116c; Phase04 abacf55; Phase05 48171e6; Phase06 b421b8c. User confirmed Phase06 complete. Earlier reports retain historical pre-commit/manual-status wording. Phase07 original prompt, approved scope, report and verification are in `docs/phase-07/`; chronological record: `docs/prompts/007-phase-07.md`. Phase07 remains uncommitted for review; no remote or push was created.
