# Crynxsoft development rules

1. Always inspect existing project files before editing.
2. Use MonoGame and C#.
3. Preserve the existing solution and project names.
4. Use Crynxsoft as the official game title throughout the project.
5. Centralize gameplay constants in `Core/Tuning.cs`.
6. Use delta time for movement.
7. Keep individual gameplay systems in separate classes.
8. Prefer small, incremental implementations.
9. Do not add unnecessary dependencies.
10. Do not introduce unrelated features.
11. Build the project after every significant implementation.
12. Report errors and limitations honestly.
13. Explain every important implementation decision.
14. Add meaningful automated tests when introducing gameplay systems that can be tested independently.
15. Preserve existing functionality unless instructed otherwise.
16. Maintain chronological prompt documentation and Git commits. Record prompts under `docs/prompts/`; create commits only after required review and checks.
17. Never fabricate successful builds, test results, or commits.
18. Follow the Goal, Context, Constraints, Done, and Not now format for future development tasks.

Phase 01 establishes the window, controls, gravity, placeholders, and basic ground collision. Phase 02 adds static platforms/collision and recovery; Phase 03 adds momentum/dash/effects; Phase 04 adds a separate camera, world/UI rendering passes and an expanded development world. Preserve previous commits and records. No remote creation or pushing is authorized. Do not create a phase commit before user review and necessary verification.

## Collision development rules

- Keep collision resolution separate from rendering and graphics-device initialization.
- Maintain floating-point position precision; integer rectangles are geometry/drawing data.
- Use delta time for movement and keep gameplay constants centralized in `Core/Tuning.cs`.
- Preserve grounded-state correctness: only actual support under the feet permits jumping.
- Avoid tunnelling by checking movement paths; test nearest surfaces in both directions.
- Test actual production gameplay logic without requiring a graphics window.
- Verify existing controls and physics after changing collision code.
- Document temporary bounds debugging and falling recovery as development tools.
- Never fabricate build results, test outcomes, deliberate-failure checks, or visual verification.
- Document the tested collision limits; do not promise arbitrary future dash speeds.

## Speedster development rules

- Movement and timers remain delta-time based; speed/dash tuning belongs in Tuning.cs.
- Dash uses the existing collision solver and must not bypass solid geometry.
- Keep state transitions predictable; split time at dash expiry and interruption.
- Only genuine foot support restores airborne dash allowance.
- Effects remain separate from physics, with bounded quantities and lifetimes.
- Recovery resets movement/dash state and clears effects without fresh held-key presses.
- Test production movement logic and rerun collision checks after movement changes.
- Never fabricate builds, gameplay observations, test results, or failure demonstrations.

## Camera and world rules

- Gameplay/platform/collision/effect coordinates remain world-space and independent of the camera.
- The camera must never modify player physics or level geometry.
- Use delta time for camera smoothing and centralize camera/world tuning in Tuning.cs.
- Camera.Position is viewport top-left in world space; apply one consistent translation to world drawing.
- Render screen-space UI without the camera transformation.
- Player boundaries use world dimensions, never viewport dimensions.
- After explicit player recovery, reset camera/base/lookahead immediately before drawing.
- Preserve existing speedster mechanics and rerun production gameplay checks after camera changes.
- Test actual camera logic without a graphics device; preserve independent failure-test expectations.
- Never fabricate successful builds, gameplay observations or automated outcomes.

## Enemy development rules

- Keep enemy simulation separate from rendering and graphics initialization.
- Sentinel-01 uses simple reflex rules from current environmental percepts; no planning, player tracking or pathfinding.
- Keep movement delta-time based and enemy tuning centralized in Core/Tuning.cs.
- Patrol limits consistently constrain the left edge in world space; keep the complete body supported and inside permitted limits.
- Camera movement must never alter enemy simulation; off-screen drones keep updating.
- Preserve player and camera functionality and all earlier phase records.
- Player-contact detection must account for supported high-speed movement of both bodies; document path assumptions and limitations.
- Test actual production agents, including observable travel and both patrol reversals.
- Verify a production-value mutation produces a genuine failing patrol test; restore exact source before committing.
- Reset existing drones and contact state on recovery without duplicating objects.
- Never fabricate build/test outcomes, mutation failures, gameplay verification or AI mistakes.

## Technical audit rules

- Establish and preserve an actual baseline before production changes; reproduce suspected defects.
- Prefer small approved corrections and preserve gameplay results; avoid unrelated refactoring.
- Tests exercise production code and independently meaningful outcomes. Never weaken assertions just to pass.
- Record genuine correction failures separately from intentional production-value mutations.
- Restore exact source bytes after mutations and run relevant regressions after each correction.
- Keep chronological original prompts, approvals, findings and actual results; do not fabricate historical prompts/commits.
- Contact traces only observe movement; they must never drive physics, camera, trails or reflex decisions.
- Keep contact-path storage bounded and document interpolation/timing assumptions.
- Record manual systems as Passed, Failed, Partial or Not executed; automated passes do not certify visual gameplay.
- Preserve earlier archives, user changes and existing Git history. Do not claim a phase fully accepted while required gameplay checks remain pending.

## Gameplay session rules

- Use explicit Playing, Victory and Defeat states. Terminal states freeze ordinary simulation, timers, camera and effects.
- Keep outcome conditions world-space, deterministic and separate from UI. Use the documented defeat-before-victory policy.
- Reuse resolved production geometry/contact paths for relay and drone contact; preserve their stated interpolation limits.
- GameSession owns the authoritative RestartLevel operation. Reset all player, drone, contact, relay, camera, trail and session state.
- Reuse entities and graphics resources on restart; synchronize keyboard history to preserve fresh-press rules.
- Advance gameplay time only during Playing; record the final completed-update time once.
- HUD/results remain screen-space and do not contain gameplay physics or enemy decisions.
- Adapt old recovery expectations only for the intentional change to falling defeat and explicit reset; keep unrelated regression assertions.
- Test the actual session coordinator, not a duplicate reset/update driver.
- Preserve existing agent mutation evidence; restore any new deliberate restart mutation exactly before review/commit.
- Keep procedural UI/font/relay placeholders explicit. Never claim unobserved graphical acceptance.

## Final level design rules

- Design mandatory traversal around measured production movement tuning, including real dash timing, approaches and braking room.
- Preserve an achievable route; never introduce impossible jumps or unavoidable enemy encounters.
- Keep Blackout District's single authored geometry in its level definition; do not introduce a loader/navigation framework without need.
- Preserve world-space collision and keep decorative scenery out of solid geometry.
- Preserve the existing camera, reflex-agent classification, victory, defeat and authoritative restart.
- Validate dimensions, platform geometry, supported clear spawn, complete patrol ranges and supported relay; review intentional intersections.
- Structural validation alone is not reachability proof. Exercise real production traversal and keep meaningful regression assertions.
- Keep historical technical geometry explicit in the checks fixture rather than silently testing a different default level.
- Record genuine failed attempts and corrections; never fabricate human playtime, feedback, graphical verification or AI mistakes.
- Distinguish target duration from measured human time and prescribed simulated route time.
- Keep chronological original prompts, approvals, reports and existing mutation evidence. Preserve artwork/coding prompt traceability.
- Do not mark unexecuted manual checks passed; review remaining gameplay acceptance before committing.
- Preserve collision and activation bounds when later artwork replaces procedural placeholders.

## Cinematic painterly presentation rules

- Phase09 establishes original high-resolution cinematic painterly science fiction, with white/silver/cyan character art and distinct industrial section compositions.
- Preserve readable silhouettes, physical top surfaces, enemy contrast and the established logical field of view.
- Visual state observes gameplay. Artwork, animation, lighting, particles and parallax must never drive physics or collision bounds.
- Use shared ContentManager ownership, project-relative paths and the pinned content build. Bundle font licences.
- Prepare consistent transparent frame cells with a support-aligned bottom-centre anchor. Verify flipping and sampled poses at gameplay scale.
- Preserve bounded effects, deterministic visual reset and terminal freezing. Keep visual random state separate from gameplay.
- Apply the camera exactly once for each rendering plane. Keep HUD/results screen-space and cull drawing independently of simulation.
- Preserve every original generated output and complete submitted prompt, including earlier unused/refined versions. Keep production derivatives separately traceable.
- Count independent integrated source images conservatively. Crops, atlas cells and repeated instances do not add independent generation counts.
- Record actual tools/models where disclosed, genuine artistic evaluations, real corrections and native screenshots. Distinguish concept art from actual rendering.
- Preserve original gameplay regressions and mutation evidence. Test focused presentation calculations and inspect actual rendered results.
- Treat frame-count and layered-depth limitations honestly. No artistic/FPS acceptance claim follows solely from a texture load or test count.
