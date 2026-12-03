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
| Escape | Close the game |

Opposite directions cancel. Releasing movement stops horizontal motion. Holding Space through a landing does not trigger a new jump.

## Implemented systems

- Fixed 60-update game loop with movement calculated in elapsed seconds.
- Windowed 1280 × 720 presentation, title Crynxsoft, visible mouse cursor.
- Player controller, horizontal boundaries, gravity, capped fall speed, grounded jumping.
- One static ground platform with downward crossing collision and stable standing position.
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
  checks/
    Crynxsoft.Checks.csproj
    PlayerPhysicsChecks.cs
  docs/prompts/001-phase-01.md
  README.md
  AGENTS.md
  .gitignore
```

The existing flat layout is preserved. `Program` starts and disposes the game; `Game1` coordinates initialization, content creation, updates, and drawing. `Player` owns movement/input and collision; `Platform` owns the ground rectangle. The integer drawing/collision bounds are derived from floating-point position; physics uses the precise position to avoid rounding drift. The previous feet position and downward velocity identify ground-top crossings, including a large downward step.

The test runner exercises the actual controller without creating a graphics device. Run:

```powershell
dotnet run --project .\checks\Crynxsoft.Checks.csproj
```

It checks standing stability, all movement keys, release, opposite inputs, boundaries, jump gating, held Space, landing, swept collision, fall speed, and movement at different update intervals. There is no third-party test framework.

## Planned features

Later phases may add momentum, dash, scrolling, obstacles, drones, final artwork and animations, an emergency relay, victory/defeat, and restart. The intended final vertical slice is one level lasting roughly 2–3 minutes. None of these later systems is implemented here.

## Limitations and placeholders

- All visuals are temporary: solid dark navy background, white player rectangle, dark slate grey ground rectangle, and one shared 1 × 1 white texture.
- No final suit art, sprites, animation, lighting, or scenery is included.
- Collision supports one static ground top; it is not a general platform collision engine.
- Window size is fixed; there is no scrolling camera or resize support.
- Horizontal movement has fixed speed; there is no acceleration or dash.
- The 60-update simulation uses simple semi-implicit Euler gravity. Jump arcs can vary slightly if the simulation timestep is deliberately changed.
- No content pipeline files or generated-asset directories are needed until real assets are introduced.
- Input, rendering, window title, and Escape still require manual verification if not observed during implementation.

## Manual acceptance checklist

- [x] Window opens titled Crynxsoft, with visible mouse cursor. Backbuffer is configured as 1280 × 720; Windows display scaling enlarges its on-screen presentation.
- [x] White player and dark ground are clearly visible on a navy background.
- [ ] A/D and Left/Right move in the expected directions; releasing stops movement.
- [ ] A+D, Left+Right, and mixed opposite directions produce neutral motion.
- [ ] Player stays inside both horizontal edges.
- [ ] A fresh grounded Space press jumps; gravity returns the player to the ground.
- [ ] Repeated airborne presses cannot double jump.
- [ ] Holding Space through landing does not jump again.
- [ ] Player stands without visible sinking or vibration.
- [ ] Escape closes the game.

Do not mark unobserved checks complete. Commit only after review and necessary gameplay checks.

## Phase 01 assignment records

The original prompt, final agent response, detailed implementation report, and original/current verification output are preserved under [docs/phase-01](docs/phase-01/README.txt). See [the commit review](docs/phase-01/COMMIT-REVIEW.txt) for the pending manual checklist and staging considerations. No Phase 01 commit has been created; build and controller checks have passed, while real keyboard gameplay and Escape verification remain pending.
