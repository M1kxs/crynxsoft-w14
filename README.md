# Crynxsoft

An original 2D side-scrolling speedster action platformer built with C# and MonoGame DesktopGL. Selected starting point: **Original game**.

## Story

An experimental energy network fails across a futuristic metropolis. A human speedster must cross abandoned industrial sectors and damaged infrastructure to reach an emergency relay and stabilize the city before a complete blackout. The eventual protagonist wears an original white futuristic suit with silver details and cyan energy accents.

## Development environment and dependencies

- Windows, JetBrains Rider, C#, target framework `net11.0`.
- Existing solution: `Crynxsoft_Solution.slnx`; existing game project: `Crynxsoft.csproj`.
- Install a .NET 11 SDK (validation uses 11.0.100). Earlier SDKs cannot build this target.
- NuGet reference: `MonoGame.Framework.DesktopGL` 3.8.6.1. NuGet restores its required transitive dependencies and native runtime libraries.
- A working DesktopGL/OpenGL graphics environment is required to open the game.
- No physics engine, artwork downloads, global MonoGame templates, or content-builder tools are needed. All current graphics are generated in memory.

## Build and run

In PowerShell, from the existing repository:

```powershell
Set-Location 'C:\Users\migue\RiderProjects\Crynxsoft_Solution'
dotnet --version
dotnet restore .\Crynxsoft_Solution.slnx
dotnet build .\Crynxsoft_Solution.slnx --no-restore
dotnet run --project .\Crynxsoft.csproj --no-build
```

Validation used a local SDK. Until .NET 11 is installed globally, run these exact PowerShell commands:

```powershell
$crynxsoftDotnet = 'C:\Users\migue\Documents\Codex\2026-12-03\files-pasted-by-the-user-crynxsoft\work\dotnet-sdk\dotnet.exe'
Set-Location 'C:\Users\migue\RiderProjects\Crynxsoft_Solution'
& $crynxsoftDotnet build .\Crynxsoft_Solution.slnx
& $crynxsoftDotnet run --project .\Crynxsoft.csproj --no-build
& $crynxsoftDotnet run --project .\checks\Crynxsoft.Checks.csproj
```

This SDK resides outside the repository. Keep it available or install .NET 11 separately. No target framework downgrade is required.

In Rider, open the existing `.slnx`, select a .NET 11 SDK under **Settings > Build, Execution, Deployment > Toolset and Build**, reload/restore the solution, and run the `Crynxsoft` project. For a local SDK, select its `dotnet.exe` explicitly. The check runner is intentionally separate from the main solution; no solution replacement is needed.

## Controls

| Input | Action |
| --- | --- |
| A / Left Arrow | Move left |
| D / Right Arrow | Move right |
| Space | Jump on a fresh press while grounded |
| F3 | Toggle collision outlines (disabled initially) |
| Escape | Close the game |

Opposite directions cancel. Releasing movement stops horizontal motion. Holding Space through a landing does not trigger a new jump.

## Implemented systems

- Fixed 60-update game loop with movement calculated in elapsed seconds.
- Windowed 1280 × 720 presentation, title Crynxsoft, visible mouse cursor.
- Player controller, horizontal boundaries, gravity, capped fall speed, grounded jumping.
- Nine static solid rectangles: ground sections, elevated platforms, and an obstacle.
- Horizontal and vertical movement-path collision checks with nearest-surface resolution.
- Stable support detection, ceiling collision, and immediate falling when leaving an edge.
- Temporary recovery to spawn after falling below the test world.
- Optional F3 collision outlines, initially disabled.
- Shared white pixel texture and explicit disposal of graphics resources.
- Centralized gameplay configuration in `Core/Tuning.cs`.

These describe the implementation. Build and observed runtime verification are recorded separately in the implementation report.

## Architecture and project structure

```text
Crynxsoft_Solution/
  Crynxsoft_Solution.slnx
  Crynxsoft.csproj
  Program.cs
  Game1.cs
  Core/Tuning.cs
  Entities/Player.cs
  World/Platform.cs
  World/Level.cs
  Physics/CollisionSystem.cs
  checks/
    Crynxsoft.Checks.csproj
    PlayerPhysicsChecks.cs
    CollisionChecks.cs
  docs/prompts/001-phase-01.md
  docs/prompts/002-phase-02.md
  docs/phase-01/
  docs/phase-02/
  README.md
  AGENTS.md
  .gitignore
```

The existing flat layout is preserved. `Program` starts and disposes the game; `Game1` coordinates initialization, updates, and drawing. `Level` owns the static platform collection and spawn. `Player` owns input, movement, grounded state, and temporary recovery. `CollisionSystem` resolves movement and detects support without calling graphics APIs. Integer platform bounds define geometry; player movement and collision edges retain floating-point precision.

Horizontal movement is resolved first. The solver checks each vertically overlapping platform's side against the entire horizontal movement path and keeps the nearest blocking surface. Vertical movement then checks horizontally overlapping platform tops or undersides in the direction of travel. A collision cancels only the blocked velocity component. This checks crossed surfaces even if the destination rectangle would be beyond them.

Support is recalculated beneath the feet after horizontal movement and again after vertical movement. Positive foot overlap and surface contact are required; side/underside contact never establishes support. The centralized contact tolerance is 0.001 pixels and does not move the player. Losing support starts falling in that update, with no coyote time or jump buffering.

The solver has a fixed number of scans over the platform list, with no displacement-dependent substep loop or per-update collision allocations. It is intentionally an axis-separated solver; diagonal corner behaviour follows horizontal-first movement. It assumes valid non-overlapping initial placement and static axis-aligned geometry. It does not repair arbitrary invalid spawn overlaps or implement continuous diagonal time-of-impact physics.

## Temporary test level

Coordinates below are pixels in the fixed 1280 × 720 world. These are development rectangles, not the final 2–3-minute level.

| Solid | X | Y | Width | Height |
| --- | ---: | ---: | ---: | ---: |
| Starting ground | 0 | 640 | 360 | 80 |
| Central ground | 460 | 640 | 380 | 80 |
| Final ground | 940 | 640 | 340 | 80 |
| A | 170 | 560 | 150 | 24 |
| B | 360 | 480 | 150 | 24 |
| C | 550 | 400 | 150 | 24 |
| D | 740 | 320 | 150 | 24 |
| E | 950 | 480 | 180 | 24 |
| Obstacle | 780 | 544 | 40 | 96 |

The proposed coordinates required no adjustment. The existing discrete 60-update jump rises about 112 pixels, allowing each 80-pixel ascending step. An automated production-controller route reaches A, B, C, D, E, then the final ground without teleporting or penetrating geometry. Real keyboard traversal remains a manual check. All rectangles are solid on every side: jump toward A from the left, rather than expecting to pass through its underside. The low underside of A also blocks simply walking under it. B above the left end of the central ground provides an accessible ceiling test.

There is no invisible floor in the gaps. If the player's top passes `FallingRecoveryY` (848), the player returns to `(120, 576)`, both velocities and previous position reset, and support is recalculated. Jump-key history is retained, preventing an automatic jump when Space is held through recovery. This is a temporary development recovery tool, not a defeat state or final restart system.

F3 outlines use magenta for platforms, lime for a grounded player, and orange for an airborne player. They reuse the existing pixel texture, do not change physics, and are off by default. No font or content dependency is needed.

## Automated verification

The test runner exercises the actual controller without creating a graphics device. Run:

```powershell
dotnet run --project .\checks\Crynxsoft.Checks.csproj
```

The runner preserves 24 Phase 01 regression checks and adds 20 collision cases. The new cases cover landing, both wall directions, ceilings, edge departure, stable standing, thin solids, gaps, nearest-surface ordering, support precision, recovery, world bounds, and the continuous test-level route. It invokes production code without initializing a graphics device. There is no third-party testing dependency.

To run one case (substitute the local SDK executable for `dotnet` when needed):

```powershell
dotnet run --project .\checks\Crynxsoft.Checks.csproj -- --collision-only "--filter=Falling onto platform"
```

The restored implementation builds with zero warnings/errors; all 24 regression checks and 20 collision cases pass. A deliberate two-pixel landing-separation defect caused the selected case to fail with expected Y 236 versus actual Y 234. Exact original source bytes were then restored and the build/full suite passed again. Actual output and details are archived under `docs/phase-02/verification/`.

## Planned features

Later phases may add momentum, dash, scrolling, obstacles, drones, final artwork and animations, an emergency relay, victory/defeat, and restart. The intended final vertical slice is one level lasting roughly 2–3 minutes. None of these later systems is implemented here.

## Limitations and placeholders

- All visuals are temporary: navy background, white player, dark slate ground sections, lighter slate elevated platforms, steel-blue obstacle, cyan surface accents, debug outlines, and one shared 1 × 1 white texture.
- No final suit art, sprites, animation, lighting, or scenery is included.
- Collision supports static solid rectangles with horizontal-first axis resolution. Moving/one-way platforms, slopes, and invalid initial overlaps are outside this phase.
- Window size is fixed; there is no scrolling camera or resize support.
- Horizontal movement has fixed speed; there is no acceleration or dash.
- The 60-update simulation uses simple semi-implicit Euler gravity. Jump arcs can vary slightly if the simulation timestep is deliberately changed.
- No content pipeline files or generated-asset directories are needed until real assets are introduced.
- Single-axis collision tests include 20,000-pixel displacements against one-pixel geometry in both horizontal directions and upward/downward. These are specific tested cases, not a guarantee of arbitrary future dash speeds or diagonal trajectories.
- Window startup and level rendering were observed. Real keyboard gameplay, F3 toggling, and Escape remain pending: brief automated key taps were inconclusive.

## Manual acceptance checklist

- [x] Window opens titled Crynxsoft, with visible mouse cursor. Backbuffer is configured as 1280 × 720; Windows display scaling enlarges its on-screen presentation.
- [x] White player, three ground sections, five elevated platforms, obstacle, gaps, and cyan accents appear on a navy background; debug bounds are initially off.
- [ ] A/D and Left/Right move in the expected directions; releasing stops movement.
- [ ] A+D, Left+Right, and mixed opposite directions produce neutral motion.
- [ ] Player stays inside both horizontal edges and cannot enter obstacle sides from either direction.
- [ ] A fresh grounded Space press jumps; gravity returns the player to the ground.
- [ ] Repeated airborne presses cannot double jump.
- [ ] Holding Space through landing does not jump again.
- [ ] Player stands without visible sinking or vibration.
- [ ] Traverse A → B → C → D → E, then walk off E to the final ground using real keyboard input.
- [ ] Jump into B's underside above the central ground: upward movement stops without restoring jump ability.
- [ ] Walk off an elevated edge without jumping: falling starts and airborne Space does not jump.
- [ ] Fall through a ground gap: return to spawn with stopped motion; held Space does not auto-jump after recovery.
- [ ] F3 toggles bounds once per press; player outline changes between grounded and airborne colours.
- [ ] Escape closes the game.

Do not mark unobserved checks complete. Commit only after review and necessary gameplay checks.

## Phase 01 assignment records

The original prompt, final agent response, detailed implementation report, and original/current verification output are preserved under [docs/phase-01](docs/phase-01/README.txt). Phase 01 was committed by the user as `fb7ce5f` (`Phase 01`). Archived pre-commit records retain their historical statements. Real keyboard gameplay checks in those records remain unconfirmed by the agent.

## Phase 02 assignment records

The original Phase 02 prompt, approved plan, implementation report, and verification outputs are preserved under `docs/phase-02/`. The chronological development record is `docs/prompts/002-phase-02.md`. No Phase 02 commit has been created; review and pending manual checks come first.
