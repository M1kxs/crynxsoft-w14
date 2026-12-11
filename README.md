# Crynxsoft

An original 2D speedster action platformer built with C# and MonoGame DesktopGL. Starting point: **Original game**.

An energy-grid failure threatens a futuristic metropolis. Cross the damaged industrial district, avoid Sentinel-01 patrols, and reach the emergency energy relay to stabilize the city's power network. The suit is white with silver details and cyan accents. Current presentation uses cinematic painterly artwork, animated character poses, layered industrial scenery and a bundled interface font.

## Final Canvas delivery

The accepted Blackout District gameplay and artwork are preserved. Phase 10 started with the user's commit `0afee0a`; `148dc25` adds the required recording helper to the tracked source. The reviewed PDF redesign is recorded in `cf51734`.

- The final Canvas upload is one clean `Vicente_Miguel_W14.zip`: playable Windows build and 130-second video, image log, coding log, and five-minute presentation guide. The additional chat log, original generated assets and source evidence are included.
- PDF page counts: image **24**, coding **15**, chat **23**, presentation guide **3**. Full image prompts are printed; complete long coding prompts are attached verbatim and supplied separately.
- The package includes an offline Git bundle and source files for inspection. No online repository URL is configured. Canvas upload and the in-class presentation remain user actions.
- Source checks passed **178 cases** with **0 warnings/errors** before final packaging. The exact final commit, clean-clone/publish results and artifact hashes are recorded in the external `FINAL_DELIVERY.json`, generated after the final revision is made.
- The clean final clone built with .NET SDK **11.0.100-rc.3.26522.148**: **0 warnings/errors**, all **178 checks passed**. This SDK is a preview release; the verification record identifies that limitation. No gameplay code changed in the documentation commits.
- The video is continuous native Game1 capture with scripted input. It shows both defeats, retries and victory; it is not evidence of human playtime. Optional sound is omitted.

Historical milestone sections below keep their original wording. Current final delivery status supersedes their older pending/commit statements. See [the final verification record](Documentation/Phase10_Final_Verification.md).

Starting point: **original game**, developed from the [supplied Phase 01 specification](docs/phase-01/original-prompt.txt) and subsequent logged phase prompts; final level design is in [Documentation/Phase08_Level_Design.md](Documentation/Phase08_Level_Design.md). A separate original game-briefing document/link has not been supplied; the initial specification is linked without inventing one.

Declared omissions and presentation limits: no title menu, save system, remappable controls or audio; fourteen distinct prepared player poses, similar run phases, static drone body with sensor lighting, repeating structures, some combined painted scenery layers and rectangular collision/activation bounds. Sound is optional and intentionally omitted. A normal-vsync/GPU FPS benchmark, cross-machine testing and measured human new-player pacing remain unverified.

Recording-only diagnostic (not a gameplay mode or agent): `dotnet run --project checks -c Release -- --record-demo <capture-records-directory>`. This runs an opt-in fixed-timestep demonstration through the unchanged Game1. Capture the native game window separately; it generates no artificial victory or player teleport. `--capture-native` retains the faster historical screenshot replay.

## Development environment and commands

Existing flat solution: `Crynxsoft_Solution.slnx`; game: `Crynxsoft.csproj`; target `net11.0`; existing package `MonoGame.Framework.DesktopGL 3.8.6.1`. The clean-clone verification used preview SDK **11.0.100-rc.3.26522.148** on Windows and passed. Run the final production verification with the stable .NET 11 SDK when available. Phase09 adds matching pinned MonoGame.Content.Builder.Task and project-local dotnet-mgcb3.8.6.1. Barlow is bundled with its SIL Open Font License. Content.mgcb compiles project-relative textures and font assets.

```powershell
# Install .NET SDK 11.0.100 and open a terminal in this repository.
dotnet tool restore
dotnet restore .\Crynxsoft_Solution.slnx
dotnet build .\Crynxsoft_Solution.slnx -c Release --no-restore
dotnet run --project .\checks\Crynxsoft.Checks.csproj -c Release
dotnet run --project .\Crynxsoft.csproj -c Release --no-build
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

## Blackout District: final level and objective

**Level 01 — Blackout District** is the default continuous world: **21000×1800px**, viewport1280×720, spawn **(120,1056)**, **27 solids and seven drones**. The old technical configuration is frozen under `checks/Fixtures/DevelopmentLevelFixture.cs` and is not selectable in the game. `World/BlackoutDistrict.cs` is the authoritative authored layout; `Level` validates and instantiates it once.

| Section | World X [start,end) | Intended difficulty | Gameplay |
| --- | --- | --- | --- |
| Emergency Departure | 0..2400 | 1/5 | Acceleration,64px hurdle, forgiving140/160px gaps, dash practice space |
| Industrial Rooftops | 2400..6000 | 2/5 | 80px rises, precision landings, first patrol |
| Collapsed Infrastructure | 6000..10400 | 3/5 | 300px running gap,560px dash crossing, timed patrol |
| Restricted Security Sector | 10400..14800 | 4/5 | Three patrols combined with elevated transfers |
| Energy Relay Approach | 14800..19400 | 5/5 | Second560px dash gap, later patrols and elevated challenge |
| Emergency Relay Station | 19400..21000 | 1/5 | Safe connected floor and relay resolution |

Gap receivers are visible in the tested camera approaches. World-space section signs announce patrols and movement; cyan takeoff signs explain RUN - JUMP - THEN SHIFT. Dim industrial silhouettes are decorative, never collision geometry. Movement values remain unchanged; geometry follows real controller measurements. Descending short platforms reward braking rather than holding full speed.

| Relay setting | Value |
| --- | --- |
| Body | (20744,960),96×160 |
| Activation region | (20752,980),80×120 |
| Right world-edge margin | 160px |
| Support | P27,(19840,1120,1160,80) |
| Falling defeat | Player **top edge >1928**, strictly |

The128px defeat margin is derived from each level's height; the old fixture remains1568. Viewport visibility never determines defeat. The relay is non-solid and outside patrols. Activation requires positive-area overlap or a crossing along the resolved production contact path; exact edge/corner touch and decorative graphics are not activation. One activation wins an attempt.

Relay queries reuse `DroneContactSystem.HasContact` against a stationary path. A dash crossing with separated endpoints activates; a dash clipped by a solid wall cannot activate the relay behind it under the tested fixture.

The target new-player successful-run duration is **120–180seconds, not yet human verified**. Two prescribed actual-session input drivers reach Victory at **67.400s and77.650s of simulated gameplay**. They know the route and choose patrol windows; these results establish viable routes, not novice duration or user feedback. No countdown, forced waiting or slow-play penalty was introduced.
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

| Drone | Spawn | Direction | Left-edge range | Support |
| --- | --- | --- | --- | --- |
| D1 | (4790,920) | Right | 4720..4860 | P08 |
| D2 | (8960,1080) | Left | 8860..9040 | P13 |
| D3 | (10840,1080) | Right | 10720..10920 | P16 |
| D4 | (11800,1000) | Left | 11700..11940 | P17 |
| D5 | (13960,1000) | Right | 13880..14080 | P19 |
| D6 | (16640,1080) | Left | 16580..16780 | P22 |
| D7 | (18360,920) | Right | 18300..18440 | P24 |

Off-screen drones update during Playing; camera position never enters decisions. F5 draws bounds, ranges, local probes and direction. Safe landing/observation areas precede the patrols, and real full-session routes clear all seven with enemy-contact defeat enabled.
Phase06's fixed16-point `MotionPath` records dash/braking portions, resolved clips/holds, vertical stops and drone travel/holds. Contact merges both paths' time boundaries, then sweeps shared linear intervals using float gameplay dimensions. Trails and decorative graphics do not count; dash gives no immunity. Per-drone Begin/Continuing/End state remains available; contact now causes formal defeat.

**Remaining limit:** interpolation within accelerating portions and clipped arrival timing is approximate; vertical motion is overlaid on those times. This does not guarantee exact accelerated impact times, all corner/occlusion cases, arbitrary deltas or future speeds. Phase07 inherits that explicit contract for both relay and enemy contact.

## Interface and legacy component text

HUD: persistent objective, MM:SS time, attempt number, basic controls and dash status. Existing F3 diagnostic bars remain available below the HUD. A five-second non-blocking introduction explains the mission and failure.

Results: final world view under a dark0.78 overlay, cyan Victory or red Defeat, reason, MM:SS.mmm final time, attempt and R/Escape instructions. The result remains stable until restart. Dash status reads existing player state; no extra scoring system.

`UI/BitmapFont` retains the original5×7 component alphabet for legacy drawing callers. The current Game1 interface uses the bundled Barlow SpriteFont, compiled through Content.mgcb with its project-relative source font and SIL Open Font License.

The current player, drone, relay, environments and structures use generated artwork. HUD/results use rendered font text and restrained procedural panels. Twelve independently generated production source images are integrated. Audio is outside Phase09 scope.

## Structure and verification

`World/BlackoutDistrict` holds the single final layout; immutable `LevelDefinition` and lightweight `LevelSection` separate data from construction. `LevelValidator` checks bounds, dimensions, duplicates, clear supported spawn/relay, complete patrol ranges and metadata. Intersections produce review warnings. Structural validity is not a reachability proof. `GameSession` owns the unchanged live update/reset loop; only its fall threshold now comes from its actual level. There is no navigation framework or map loader.

Baseline **8699ae6 (Phase07)**: clean tree; restore/build passed,0 warnings/errors,161 checks passed. Phase08 final: **170 passed,0 failed,0 filtered**: prior161 cases against their explicit original development fixture plus9 Blackout groups. Final build passed with0 warnings/errors. Logs are in [Phase08 verification](docs/phase-08/verification/).

Actual controller measurements at60Hz: full-running jump516px, standing jump with right input311.667px, rise112px; near-apex dash-assisted jump736.8px; acceleration108px in0.300s; release braking86.4px. All positive-gap final links land and stop at30/60/120Hz with±12px takeoff variation and±one-update dash variation; minimum remaining forward braking room67.60px. Short descending receivers use controlled360px/s approaches. The real camera sees receivers before those takeoffs, and far-coordinate collision/camera checks pass.

Two complete actual GameSession routes start from spawn and reach Victory on attempt1, with all seven drones active,27 jumps and two dashes. The live player is never teleported/reset and contact is never disabled. A bounded test-only rehearsal picks safe phases for prescribed patrol jumps using production component copies; the accepted keys are replayed into the live session. It is not production AI or a general solver. Simulated completion times67.400/77.650s are distinct from the unverified120–180s novice target. Original driver failures and corrections are archived honestly; approved geometry and gameplay tuning did not need alteration.

All original Phase05/06 agent speed-mutation evidence and Phase07 restart-mutation records remain unchanged. Current drone speed is150px/s and original full-cycle tests pass. No deliberate defect remains. No dependencies, graphics-resource churn or level/entity recreation during ordinary updates were introduced. No measured FPS is claimed.

## Manual acceptance and remaining artwork

Phase08 native startup was observed with readable level line, objective, advancing timer, attempt01, controls, DASH READY and introductory hurdle/gap. Screenshot: [actual startup](docs/phase-08/verification/startup.png). The game closed with exit0 through the normal close control. Brief automated Space/R/Escape presses were inconclusive; they are not native input passes or confirmed application defects. Production input/outcome/reset checks pass independently.

Human complete routes, first-time feedback/duration, all-section sign/HUD readability, introduction, native result screens, R from all states, held keys, F3/F4/F5 and Escape in all states remain to be verified. See the status table and procedure in [the Phase08 report](docs/phase-08/implementation-report.md). The user confirmed Phase08 complete before Phase09 began. These preceding observations record the historical Phase08 verification scope. No human feedback or completion time is fabricated.

Existing axis-separated collision and approximate bounded16-point contact interpolation limits remain. Phase08 used procedural graphics and recorded a future artwork inventory. The approved Phase09 overhaul now supplies the generated art, animation and interface described below, with the established collision and activation bounds.

Records: Phase01 fb7ce5f; Phase02 9a4c606; Phase03 f68116c; Phase04 abacf55; Phase05 48171e6; Phase06 b421b8c; Phase07 **8699ae6**. Phase08 was committed as0b65743. Phase09 implementation is awaiting user review. Original prompt, approved geometry, implementation report and genuine logs are in `docs/phase-08/`; chronological record: `docs/prompts/008-phase-08.md`; level-design copy: `Documentation/Phase08_Level_Design.md`. Prior records and commits are preserved. No staging, remote or push was performed.

## Phase09 cinematic illustrated presentation

The approved visual overhaul now runs through the normal Game1 entry point. Six original backgrounds establish the district's industrial identities, separate architectural groups provide parallax, four detailed structural types follow actual solid tops, and the white/silver speedster uses14 distinct poses. Sentinel and relay artwork, textured afterimages, bounded rain/motes, restrained fog/light and Barlow interface text replace the main prototype graphics. F2 toggles reduced effects. F3/F4/F5 retain development overlays.

There are21 actual generated outputs including3 concepts and6 refinement calls. Twelve selected production source images appear in the game. Three assets have preservedv01/v02/v03 histories. Complete prompts, evaluations, hashes and usage are in Assets_generated/Image_Generation_Log.md and Asset_Manifest.csv. Originals and prepared content are stored separately. Tools/PrepareTextures.ps1 records reproducible cropping/alignment on the current Windows authoring environment.

Logical presentation remains1280x720. Art uses linear sampling and the MonoGame content build. Four moving planes combine distant painted scenery, independent midground, world gameplay and sparse foreground. Character cells share a bottom-centre anchor and use resolved gameplay state. Animation and atmosphere reset with attempts and freeze at terminal states. No gameplay tuning or final-world geometry changed.

Final clean build has0 warnings/errors and176 checks pass. Native Game1 input replay reaches Victory, both defeat conditions and two restarts, with actual screenshots from all six sections. The captured presentation includes the corrected platform module alignment. Actual CPU submission timings and texture-memory estimates are recorded with their measurement limits. Human artistic acceptance and normal vsync/GPU benchmarking remain pending.

Animation uses14 distinct poses compared with the proposed21-frame target. Several running phases are similar. The drone has static body artwork with local sensor illumination. Some structural types repeat and sky/city details share painted plates. These are documented polish limits. Full report and captures are in docs/phase-09 and Documentation/Phase09_Visual_Integration.md. Phase09 is uncommitted for review.

```powershell
& $crynxsoftDotnet tool restore
& $crynxsoftDotnet build .\Crynxsoft_Solution.slnx
& $crynxsoftDotnet run --project .\Crynxsoft.csproj --no-build
& $crynxsoftDotnet run --project .\checks\Crynxsoft.Checks.csproj
& $crynxsoftDotnet run --project .\checks\Crynxsoft.Checks.csproj -- --presentation-only
& $crynxsoftDotnet run --project .\checks\Crynxsoft.Checks.csproj -- --capture-native 'C:\Users\migue\Documents\Codex\Crynxsoft-visual-review'
```

Native review is an opt-in development replay through the actual Game1 update/draw paths with verified fixed simulation inputs. It captures genuine rendering and exits after the sequence. Its uncapped presentation timing is distinct from normal vsync operation. Relevant sources are the [pinned content package](https://www.nuget.org/packages/MonoGame.Content.Builder.Task/3.8.6.1) and the [bundled font source](https://github.com/google/fonts/tree/main/ofl/barlow).

## Phase09 presentation review corrections

The follow-up to630939b fixes running-cycle phase reversal while braking and extends independent midground coverage through the final relay viewport. Two regression groups reproduce the original defects and verify the corrections at30/60/120Hz and across the full camera range. The current suite passes178 checks, build has0 warnings/errors, and the fresh native replay completes6028 inputs with19 captures and exit0. Correction records and before/after images are in docs/phase-09-review-fixes/. The original Phase09 records above describe the committed176-case milestone. This follow-up is uncommitted for review.
