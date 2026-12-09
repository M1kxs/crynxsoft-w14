# Phase 08 — Blackout District implementation and verification

Recorded 9 December 2026, Europe/Lisbon. Implementation is ready for review; human gameplay acceptance and novice duration remain pending. No commit, staging, remote, push or history rewrite was performed.

## Baseline and authorization

Repository: `C:\Users\migue\RiderProjects\Crynxsoft_Solution`. Baseline HEAD `8699ae6` (Phase 07), clean tree. Restore and build passed with zero warnings/errors; all 161 existing checks passed before changes. Logs are in `verification/baseline-*`. Phases 01–07 were user-confirmed complete. Historical reports are preserved as historical records, including their original pre-commit wording.

The original attachment is preserved verbatim as `original-prompt.txt`. Inspection, production-controller measurements and the proposed complete geometry were completed before implementation. The proposed design is preserved in `approved-design.txt`; user approval was **“I APROVE”**. That authorizes implementation and necessary verification. It does not authorize creating a phase commit. No separate correction prompt or invented correction history was created.

Agent: Codex, GPT-6 family according to the session identity. The exact deployed model identifier and UI mode are not exposed in this environment. A written proposed plan was supplied before approval; this record does not invent a model suffix or Plan-mode UI setting.

## Final level

One continuous level: **Level 01 — Blackout District**, an abandoned industrial metropolis during an energy-grid failure. Reach the emergency energy relay while avoiding Sentinel-01 and falls. The existing timer is informational; there is no countdown or slow-play penalty.

World: **21000×1800px**. Viewport remains **1280×720**. Spawn **(120,1056)**, player **32×64**, base floor top1120. There are **27 solid rectangles, seven drones and six sections**. No solid floor fills the intended gaps. The old 7680×1440, 27-solid, three-drone technical world is frozen in `checks/Fixtures/DevelopmentLevelFixture.cs`; it is not another selectable map.

| Section | World X [start,end) | Difficulty | Purpose |
| --- | --- | --- | --- |
| Emergency Departure | 0..2400 | 1/5 | Safe acceleration, a 64px hurdle, forgiving gaps, room to experiment with dash |
| Industrial Rooftops | 2400..6000 | 2/5 | 80px rises, controlled descents, first observable patrol |
| Collapsed Infrastructure | 6000..10400 | 3/5 | Running gap, first 560px dash crossing, landing and timed drone jump |
| Restricted Security Sector | 10400..14800 | 4/5 | Three patrols combined with elevated transitions and braking |
| Energy Relay Approach | 14800..19400 | 5/5 | Second 560px dash crossing, safe landing before patrol, final elevated drone |
| Emergency Relay Station | 19400..21000 | 1/5 | Lower-intensity connected floor and clearly signposted relay |

The chosen width is within the approved 18–24k range and fits these traversal sequences. It is not evidence of 120–180 seconds of gameplay. Section difficulty is an intended design curve, not a measured player rating.

`World/BlackoutDistrict.cs` is the authoritative geometry. `LevelDefinition` clones its collections into read-only configurations; `Level` validates once and creates stable platform/drone/relay instances. `LevelSection` is lightweight metadata. There is no map loader, trigger framework, procedural level generation or runtime navigation system.

## Exact solid geometry

Coordinates are world-space `(X,Y,Width,Height)`, with positive Y downward.

| ID | Rectangle | Role |
| --- | --- | --- |
| P01 | (0,1120,800,80) | Intro floor |
| P02 | (940,1120,620,80) | First forgiving gap landing |
| P03 | (1720,1120,680,80) | Intro exit |
| P04 | (360,1056,200,64) | Hurdle on P01; touching surfaces, no solid intersection |
| P05 | (2400,1120,520,80) | Rooftop approach |
| P06 | (3080,1040,380,40) | First 80px rise |
| P07 | (3620,960,480,40) | Second 80px rise |
| P08 | (4260,960,800,40) | First patrol observation and avoidance |
| P09 | (5220,1040,360,40) | Controlled 80px descent |
| P10 | (5740,1120,260,80) | Descent to connected section exit |
| P11 | (6000,1120,700,80) | Acceleration for 300px gap |
| P12 | (7000,1120,700,80) | First dash takeoff |
| P13 | (8260,1120,900,80) | Dash landing, then D2 patrol |
| P14 | (9380,1056,420,40) | 64px rise |
| P15 | (10000,1120,400,80) | Connected sector entry |
| P16 | (10400,1120,720,80) | D3 encounter |
| P17 | (11320,1040,860,40) | D4 encounter |
| P18 | (12380,960,700,40) | Higher safe transfer |
| P19 | (13280,1040,900,40) | D5 encounter |
| P20 | (14380,1120,420,80) | Controlled section exit |
| P21 | (14800,1120,680,80) | Second dash takeoff |
| P22 | (16040,1120,900,80) | Dash landing, then D6 patrol |
| P23 | (17140,1040,600,40) | 80px rise |
| P24 | (17900,960,640,40) | Final elevated patrol D7 |
| P25 | (18700,1040,700,40) | Descent toward relay |
| P26 | (19400,1120,440,80) | Safe station entry |
| P27 | (19840,1120,1160,80) | Connected final relay floor |

Intended forward route: P01 over P04 back to P01, then P02,P03,P05..P27. P04 is the local hurdle, not a separate progression branch. Adjacent seam transitions require no jump. The route metadata lists the other 26 surfaces in order.

Positive gaps: 140px introductory; 160px rooftop transitions; 300px P11→P12; 560px P12→P13 and P21→P22; 220px P13→P14; 200px later transfers; 160px P23→P24 and P24→P25. Upward changes are 64 or80px, below measured jump height. Descents are 64 or80px. The two 560px same-height gaps exceed the measured ordinary running-jump distance and are explicitly marked as dash links. Each starts from sufficient ground acceleration space, uses one airborne dash, and lands before the patrol observation area. There is ample travel/landing time between the two dash links to restore cooldown/air allowance; both actual full routes exercise this.

## Production tuning and capability measurements

No movement, dash, collision, camera, contact, drone decision or effects code was changed. Existing numeric tuning remains:

| Setting | Production value |
| --- | --- |
| Player hitbox | 32×64px |
| Maximum running speed | 720px/s |
| Ground acceleration / release deceleration / reversal braking | 2400 /3000 /4200px/s² |
| Air acceleration / release deceleration / reversal braking | 1200 /350 /1800px/s² |
| Jump speed / gravity / fall cap | 650px/s /1800px/s² /1000px/s |
| Dash speed / duration / cooldown | 1500px/s /0.16s /0.85s |
| Dash exit / airborne allowance | Run-speed multiplier1; one dash, restored on real support |
| Sentinel hitbox / patrol speed | 48×40px /150px/s |
| Camera lookahead / cap | 0.30s /±280px; 80px/s minimum |
| Camera dead zone / anchor | 160×120px /0.45,0.55 |

Theoretical rise:650²/(2×1800)=117.36px. Same-height airtime:2×650/1800=0.7222s. Ideal running jump:520px. Unobstructed dash:240px. Ground acceleration:0.300s/108px. Release braking:0.240s/86.4px. These estimates are not added blindly to predict a dash jump.

The unmodified production controller was measured at30/60/120Hz before layout implementation (`verification/production-capabilities.txt`). At60Hz: idle standing jump distance0/rise112px; jump with right input from rest311.667px; full-running held-input jump516px in0.7167s; released-running jump394.833px. Near-apex single dash jump736.8px in0.85s, measured with gravity suspension and real dash expiry. Running distances at30/120Hz:504/516px; dash-assisted724.8/736.8px; rises106.667/114.667px. Actual acceleration108px in0.300s; stop86.4px, zero velocity first sampled at0.250s. These depend on input and timestep.

All positive-gap links in the actual final definition were independently exercised using the real Player and all final solids at30/60/120Hz. Takeoff positions were varied by±12px; dash timing was varied by±one update at each rate. Every trial landed fully on its intended receiver, stopped on support and had at least **67.60px forward room after braking**. The baseline-center-only run had79.60px; the smaller margin is the stronger final variation set. Descending fixtures deliberately use a slower360px/s approach to the short receivers. Full speed is not safe for every descending platform.

The receiving platform's near edge/top was inside the actual camera viewport before each sampled takeoff. The far-world thin8px wall stops a1500px/s movement atX19968; final camera clamp is(19720,1080). This does not certify every possible approach, camera state or input history. The tests show practical windows, not a general level solver or universal collision proof.

## Patrol configuration and avoidance

Left-edge ranges are inclusive and use unchanged reflex rules. All bodies remain on complete coplanar support. Each drone is a distinct persistent instance; off-screen simulation continues.

| Drone | Spawn | Direction | Left-edge range | Support | Avoidance |
| --- | --- | --- | --- | --- | --- |
| D1 | (4790,920) | Right | 4720..4860 | P08 | Observe on wide rooftop; jump its patrol before controlled descent |
| D2 | (8960,1080) | Left | 8860..9040 | P13 | Land well before patrol; time jump and carry momentum to raised P14 |
| D3 | (10840,1080) | Right | 10720..10920 | P16 | Observe after connected entry; jump then rise to P17 |
| D4 | (11800,1000) | Left | 11700..11940 | P17 | Safe left landing/observation strip; jump before P18 transfer |
| D5 | (13960,1000) | Right | 13880..14080 | P19 | Controlled descent leaves space to observe; time jump before exit |
| D6 | (16640,1080) | Left | 16580..16780 | P22 | Dash landing before patrol; jump then climb |
| D7 | (18360,920) | Right | 18300..18440 | P24 | Final timed elevated avoidance before descending safe station approach |

A60-second production simulation checks each patrol's bounds, no solid overlap, complete support, observable travel and reversal. Reset restores original positions and preserves all seven identities. This complements the unchanged existing full-cycle speed-mutation tests and archived Phase05/06 evidence.

Sentinel-01 remains a **simple reflex agent**: current boundary/obstacle/edge percepts select movement, reversal or stationary actions. It does not observe the player, plan, chase, learn or run navigation. The test driver's rehearsal below is not enemy code and is excluded from production compilation.

## Complete production-session traversal

Two deterministic input drivers run the actual GameSession from its original spawn through all six sections to Victory on attempt1, with all seven live patrols, contacts, gravity, cooldown, trails and camera enabled. They never reposition/reset the live player, disable contact, change drone speed, freeze patrols or bypass the authoritative update gate. Every live update checks no solid penetration and player visibility. Both use27 jumps (including hurdle and seven patrol jumps), two airborne dashes, supported landings/braking and120 frozen terminal checks.

| Driver | Simulated Victory time | Patrol waiting |
| --- | ---: | ---: |
| Higher-speed / momentum | 67.400s | 1.467s |
| Cautious variant | 77.650s | 3.633s |

The cautious variant lowers early flat-gap approaches, stops between transfers and adds0.3s observation pauses. Both use full running approaches when needed. These are prescribed automated routes, not recordings of human play or representative novice strategies. Patrol timing uses bounded local rehearsal of one prescribed maneuver with real Player/PatrolDrone/contact code in isolated copies. It checks up to300 live waiting frames, then replays accepted inputs into the unchanged live session. It knows the authored layout and current drone phase. It is evidence that encounters have viable timed solutions; it does not demonstrate that a new player will discover those solutions or find them forgiving.

Section entry times (higher-speed/cautious): section2 8.083/9.133s; section3 21.467/24.417s; section4 35.200/40.600s; section5 48.950/57.117s; section6 62.717/72.350s. The final station resolves more quickly than the preceding challenges.

**Target novice successful-run time:120–180s, unverified.** No human completion time or feedback was obtained. The67–78s scripted results are below the novice target and do not establish whether the target is met. No padding, compulsory waiting, countdown or unmeasured tuning adjustment was added to force the number. Human testing should measure successful attempts and section times before changing geometry or claiming final balance.

## Objective, HUD, defeat and restart

Relay body:(20744,960),96×160, supported by P27; activation:(20752,980),80×120. No drone occupies the1600px station section. The relay is non-solid and positive activation overlap/resolved-path crossing triggers the existing Victory state. Falling defeat uses player top **strictly greater than1928**, derived from level.Height1800 plus the existing128px margin. GameSession now queries Level.DefeatThresholdY, allowing old fixture thresholds to stay1568 while the default world uses1928.

World labels identify each section, guidance announces patrols and dash sequences, and two takeoff signs read RUN - JUMP - THEN SHIFT. Eighteen dim city silhouettes are draw-only and never enter collision lists. Signs and dash rectangle lookups are cached at construction; no new per-frame LINQ queries or graphics resources are introduced. Existing bounded trails/resource disposal remain untouched. No measured frame rate is claimed.

HUD shows LEVEL01 - BLACKOUT DISTRICT. Objective panel height and introduction spacing were adjusted to fit it. HUD/results remain screen-space; world labels/scenery share the existing camera transform. Native startup confirms the added line fits the panel and controls remain separated from dash status.

Final-world checks verify falling threshold touch versus crossing, genuine drone contact defeat, relay Victory, R restart/attempt increment/camera reset and whole-level entity reuse. Legacy tests still cover held R/Space/Shift, all three state restarts, formal outcome priority, cooldown/air allowance, timer, frozen terminal simulation and repeated resets. Source behaviour remains DroneContact > falling > relay for simultaneous detected outcomes.

## Genuine failures and corrections

`verification/new-level-first-checks.txt`: seven final-world groups passed; both route drivers fell after the introductory hurdle. The driver accelerated too far while stepping down, then attempted to reverse over a gap. Correction: controlled-speed settling during the64px step-down. No production geometry or physics change.

`new-level-second-checks.txt`: both drivers reached section2 but their settling helper could oscillate just outside a3px completion threshold. Correction: use a6px/40px/s approach completion band, then release to exact zero. Production landing, collision and support assertions were retained.

`new-level-third-checks.txt`: both reached P11→P12, then fell. The driver recomputed “descending” while airborne, so a same-height destination became falsely classified as a descent during ascent and it reduced jump speed. Correction: fix the destination elevation classification at takeoff. No movement tuning or geometry change.

`new-level-fourth-checks.txt`: all nine final-world groups passed. Subsequent stronger timing/position variation also passed. All first failure logs are retained; they are test-driver defects, not manufactured production AI mistakes or evidence of a separate historical correction prompt. A rejected staging patch format caused no repository change and is not a gameplay defect.

No approved geometry, patrol position or movement value needed alteration. The later cache change avoids repeated rendering lookups, and validation now checks that named sections have a surface for their sign. These are within the approved implementation scope.

## Automated verification

SDK11.0.100; targetnet11.0; MonoGame.Framework.DesktopGL3.8.6.1 unchanged. Commands, run in the existing repository using the local SDK executable:

```powershell
dotnet restore Crynxsoft_Solution.slnx
dotnet build Crynxsoft_Solution.slnx --no-restore
dotnet run --project checks/Crynxsoft.Checks.csproj
dotnet run --project checks/Crynxsoft.Checks.csproj -- --blackout-only
```

Final restore/build passed, **0 warnings,0 errors**. Final checks: **170 passed,0 failed,0 filtered**: player24; collision20; speedster29; camera25; legacy world4; patrol24; drone contact17; session18; Blackout9. The checks project is an executable, so a solution build or `dotnet test` alone does not run these assertions. Logs: `verification/final-restore.txt`, `final-build.txt`, `final-checks.txt`.

Nine new groups cover default identity/safe spawn/metadata, invalid definitions, reviewed solid intersections, seven active patrols, all gap crossings with timing/position variations, far-world collision/camera, default-world outcome/reset, and the two complete live-session routes. Structural validation rejects invalid dimensions, solid dimensions/out-of-world/duplicate geometry, unsupported or obstructed spawns/patrol ranges, spawn enemy/relay overlap and invalid metadata references. Intentional solid intersections are warnings to review, not blanket errors. Reachability is separately exercised by real production traversal.

Legacy checks now explicitly request the frozen development fixture rather than silently inheriting the new default layout; their behavioural assertions and161-case count are preserved. No new framework, package, content pipeline or external service was added. Existing Phase05/06 agent mutation evidence and Phase07 restart-mutation archive remain untouched. No new mutation was necessary in this geometry-only phase; the unchanged150px/s agent and full-cycle checks pass. Protected source/history checks and the source manifest are recorded separately.

## Native observations and manual acceptance

The actual final game was launched from the built DLL. Startup showed readable title, level name, objective, timer advancing, attempt01, controls, DASH READY, cyan platform edges, the hurdle and first gap. The introduction had already expired at the first screenshot, so it was not visually accepted. Screenshot: `verification/startup.png`. The normal close control ended the game with exit0.

Brief automated Space/R/Escape presses (including a focused R retry) produced no observable state change; they are **inconclusive**, not passed native checks or confirmed application defects. Native key sampling could not be established through this short-press tool. Automated production input tests are separate evidence. No human run, feedback or native full-level completion is invented.

| Manual check | Status | Evidence / remaining work |
| --- | --- | --- |
| Application opens, initial HUD/level line | Passed | Real game screenshot |
| Introductory geometry/readability | Partial | Spawn/hurdle/gap observed; no novice feedback |
| Timer visibly advances while Playing | Passed | Successive captures advanced00:20→01:17 |
| Native controls and Escape | Partial | Key attempts inconclusive; human verification required |
| Native restart from Playing/Victory/Defeat | Not executed successfully | Actual coordinator tests pass; visually inspect reset and attempt |
| Graphical higher-speed complete route | Not executed | Equivalent production simulation passed |
| Graphical cautious complete route | Not executed | Equivalent production simulation passed |
| Human first successful duration120–180s | Not executed | Record real time and section observations |
| Native enemy/falling defeat and result readability | Not executed | Production conditions pass; inspect both screens |
| Native relay/Victory and frozen final display | Not executed | Production route/freeze pass; inspect actual display |
| All-section HUD, signs, lookahead and F3/F4/F5 | Partial | Initial HUD seen; automated camera/crossing checks pass |
| Normal close / process exit | Passed | Close button, exit0; not an Escape pass |

Human review procedure: start a fresh attempt, read the introduction and controls, clear each section using both observation/braking and running approaches, record successful timer and failed attempts separately, note every blind landing/patrol or sign overlap, deliberately trigger both defeat conditions, restart from all states, check held keys and dash availability, reach relay, verify frozen results and Escape in each state. Do not mark the phase fully accepted until remaining required checks are reviewed.

## Phase 09 visual requirements — no artwork generated

| Order | Asset | Approximate render / contract | Transparency and placement |
| --- | --- | --- | --- |
| 1 | Original white/silver speedster, cyan energy | ~48×80 artwork, unchanged32×64 hitbox | Transparent PNG; feet anchored to player support; artwork does not alter physics |
| 2 | Sentinel-01 metallic drone, red optical sensor | ~64×56 artwork, unchanged48×40 body | Transparent PNG; reuse seven instances; feet align to support |
| 3 | Blackout industrial city background | ~2048×1024 repeatable layer for1280×720 viewport | Opaque seamless horizontal background; no collision; preserve visibility of gaps |
| 4 | Modular industrial platform surface | ~64×64 tile, cyan upper edge | Opaque surface or transparent trim; tile/stretch over exact solid rectangles; no collision edits |
| 5 | Emergency Energy Relay | ~96×160 artwork, unchanged80×120 activation | Transparent PNG; base at floor1120, clear cyan energy core |

All five are requirements only, not delivered assets or assessment images. No final art, animation, audio, atlas system or art-integration dependency was added. Existing player/drone/relay rectangles, bitmap text, platform colours, silhouettes, HUD and results remain procedural placeholders. Integrate artwork after human geometry/readability review, preserving the documented collision/activation contracts.

## Files, limitations and review handoff

Created production: `World/BlackoutDistrict.cs`, `LevelDefinition.cs`, `LevelSection.cs`, `LevelValidator.cs`. Reworked `World/Level.cs`. Small changes: `Core/Tuning.cs` (world dimensions, removal of old world/drone arrays, panel spacing), `Core/GameSession.cs` (level-specific threshold), `UI/GameplayHud.cs` (level line/spacing).

Created checks: `checks/BlackoutChecks.cs`, `BlackoutRouteChecks.cs`, `Fixtures/DevelopmentLevelFixture.cs`. Existing check files use explicit fixture references; the runner includes the new suite. Updated README and appended level rules to AGENTS. Records are under `docs/phase-08/`, `docs/prompts/008-phase-08.md` and `Documentation/Phase08_Level_Design.md`. Prior phase records remain unchanged.

Known limitations: novice pacing and all-section native readability remain unverified; scripted enemy timing knows authored geometry; only the declared input/rate samples and two whole-route timings were exercised. Existing axis-separated collision and approximate bounded16-point contact-path interpolation remain unchanged and do not guarantee arbitrary corner cases, future speeds or exact accelerated contact times. No FPS/performance measurement or human feedback is claimed. Native short-key observation was inconclusive. No confirmed new production defect remains from the executed checks; that is not a claim of exhaustive absence of bugs.

No deviation from approved geometry/tuning. Manual acceptance remains partial. Do not present this as completed human playtesting or final balanced pacing. Suggested next step: review changes and conduct/record human successful runs; use genuine findings for any further balancing proposal, then review and commit.

Suggested commit message (not executed):

`feat: design and balance Crynxsoft Blackout District level`
