# Crynxsoft - five-minute presentation guide

Miguel Vicente / W14. Rehearsal script, based on the actual project and your supplied reflection. Read it in your own words and keep the five-minute limit. This guide is support for your explanation, not a record that you have presented or rehearsed it.

## 00:00-01:00 - The game

Show Video.mp4 from 00:00 to about 00:55, or play the game live. Explain while it runs: "Crynxsoft is an original speedster platformer. The energy grid has failed, and the objective is to cross Blackout District and touch the emergency relay. A/D moves, Space jumps and Shift dashes. Sentinel contact or falling ends the attempt; R resets the whole level. The submitted recording is a continuous scripted run of the real game, not a human playtest."

Use the actual victory screenshot in Evidence/verification/video-123.png if you need to show the ending without playing the full recording during the presentation. Keep the submitted Video.mp4 itself continuous and unchanged.

## 01:00-02:00 - One image story

Open Assets_generated/Production/speedster/v01/original.png, then v02 and v03. The exact prompts are beside each image and in Image_log.pdf, in the chronological generation entries.

"I chose a white and silver speedster with cyan accents to stay readable against the dark city. The first sheet needed more reliable spacing and cell alignment. The next prompt asked for an exact 8-by-2 arrangement, transparent padding and a shared foot baseline. The final refinement asked for clearer alternating running poses and cleaner edges. I selected v03 and prepared it for the actual controller states. It still has limits: 14 distinct poses are used and some running phases are similar. I kept earlier versions rather than hiding them."

The game uses 12 independent selected production images. Speedster, platforms and rooftops each have three preserved versions. Do not count individual crops or atlas cells as separate generated images.

## 02:00-03:00 - One code story

Open Entities/PatrolDrone.cs, Core/Tuning.cs and checks/PatrolDroneChecks.cs. Show Phase 05 commit 48171e6 and its original prompt in Vibe_coding_log.pdf.

"Sentinel-01 is a simple reflex agent. It observes patrol limits, obstacles and current support, then moves, reverses or stays still. It does not chase the player, plan a route or learn. Its production patrol speed is 150 pixels per second. The complete-cycle test drives the real drone and checks actual movement, both reversals and bounded travel. Setting the production speed to zero produced a real failure: Drone must move away from its starting position. Restoring the original source made the checks pass again. A test that checked only boundaries could miss a stationary broken drone."

Show docs/phase-05/verification/patrol-mutation-fail.txt and mutation-restoration.txt. These are historical genuine results; do not describe them as a new Phase 10 mutation. The final current suite has 178 passing cases.

## 03:00-04:00 - A genuine AI mistake and correction

Show docs/phase-09-review-fixes/review-correction-report.md and commit 8ffd795. Open Animation/PlayerAnimationController.cs.

"The running animation could move backwards while the player was braking. The frame calculation multiplied all accumulated elapsed time by the current speed. When speed decreased, it recalculated earlier progress at a slower rate, so a recorded case went from frame 7 back to frame 6. The correction accumulates each update's frame advance instead. The cadence slows during braking while phase keeps moving forwards. Regression checks reproduced the original issue and verify the corrected behavior at 30, 60 and 120 update rates."

This was a real review finding, separate from the intentionally broken patrol-speed demonstration. Another corrected finding was scenery coverage ending before the final viewport.

## 04:00-05:00 - Critical reflection

Your exact supplied reflection: "AI helped me the most on the core features of the game. It made some interpretation mistakes. And it was quite limited on the asset generation. I decided to rebuild the visual aspect of the game from scratch."

Suggested spoken version: "AI helped me most with the core features of the game. It accelerated implementation, but it sometimes interpreted the requirements incorrectly. Image generation was also limited: a promising illustration was not automatically a usable game asset. I decided to rebuild the visual aspect from scratch. That decision came from my judgment about the presentation I wanted. The process showed me that generating code or images is only one part of development; the results still need to be checked against the goal."

Close by stating the verification limits accurately: the video is scripted, a measured first-time-player completion duration is still unavailable, and 178 automated passes do not certify every manual interaction or GPU frame rate. Confirm the repository link/access before the class.

## Files to explain if asked

- Entities/Player.cs: acceleration, jump, fresh-press dash, velocity and reset.
- Physics/CollisionSystem.cs and MotionPath.cs: solid response and observed contact path; bounded interpolation is not arbitrary continuous-physics accuracy.
- Entities/PatrolDrone.cs: current percepts and reflex movement; no planning or player tracking.
- Physics/DroneContactSystem.cs: relative swept contact over actual observed movement portions.
- Core/GameSession.cs: Playing/Victory/Defeat, outcome priority, timer and authoritative RestartLevel.
- Camera/Camera2D.cs: world-to-screen follow without changing physics.
- Animation/PlayerAnimationController.cs: presentation observes resolved movement and accumulates phase.
- Rendering/SceneRenderer.cs: layered scenery, actual solid-aligned art and bounded effects.

## Final rehearsal

Have the executable, Video.mp4 and screenshots open locally. Locate the image versions, original prompts, mutation failure and commit before class. Practice with a timer; do not attempt to read every line. If you have not verified a behavior or model setting, say so plainly.
