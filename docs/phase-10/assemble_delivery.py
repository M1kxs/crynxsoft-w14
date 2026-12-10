from pathlib import Path
import hashlib, json, shutil, subprocess, zipfile

WORK=Path(__file__).parent
ROOT=Path(r'C:\Users\migue\RiderProjects\Crynxsoft_Solution')
OUT=WORK.parent.parent/'outputs'
SUB=OUT/'Vicente_Miguel_W14'
EVID=SUB/'Evidence'
RELEASE=WORK/'release/Crynxsoft_Windows_x64'
NUGET=Path.home()/'.nuget/packages'
for p in [SUB/'Build',SUB/'Presentation',EVID,RELEASE/'Licenses']:
    p.mkdir(parents=True,exist_ok=True)
readme='''CRYNXSOFT - Blackout District
Miguel Vicente / W14 / Phase 10 delivery candidate
Game runtime source: 8ffd795 (Phase 09.1). Phase 10 documentation/recording helper are pending review and commit.

RUN THE GAME
Extract the entire Crynxsoft_Windows_x64.zip. Open the extracted Crynxsoft_Windows_x64 folder and double-click Crynxsoft.exe.
Keep Content/ and all DLLs beside the executable. Do not run only the EXE from inside the ZIP.
This is a self-contained Windows x64 DesktopGL build; a separately installed .NET SDK/runtime is not needed to play.
It needs a Windows x64 machine with a working OpenGL graphics driver. Verification was on this Windows machine; other machines remain untested.

OBJECTIVE AND CONTROLS
Cross Blackout District and touch the emergency energy relay. Avoid red-sensor Sentinel drones and gaps.
A/D or Left/Right: accelerate, brake, move. Space: jump while grounded. Either Shift: eligible horizontal dash.
R: restart from gameplay or either result screen. Escape: exit.
Jump/dash/restart require a fresh key press. Release and press again; holding a key does not repeat the action.
F2: reduce atmospheric effects. F3/F4/F5: optional development overlays, off initially.
The timer is informational. Drone contact or falling ends the attempt. Relay contact wins. R resets the whole attempt.

KNOWN LIMITS / PLACEHOLDERS
Starts directly into gameplay; no title menu, save system or remappable controls. Audio is intentionally omitted (optional in W14).
The player has 14 distinct prepared poses; several run phases look similar. Drone body animation is static with sensor lighting.
Some painted scenery layers share source plates and structural art repeats. Collision and relay activation use authored rectangular bounds.
No human new-player 2-3 minute successful-run timing or cross-machine/FPS benchmark is claimed.

ASSESSMENT RECORDING
Video.mp4 is a genuine uninterrupted 130-second capture of the real Game1 renderer and gameplay at a fixed normal-speed update rate.
Inputs are scripted through the checks-only replay harness. It shows falling defeat, retry, enemy-contact defeat, retry and victory.
It is not a human playtest. No edited gameplay cuts, teleporting or retiming were used. Sound is absent.
See Evidence/recording/ for input list, transitions and actual wall-time provenance.

THIRD-PARTY COMPONENTS
See THIRD_PARTY_NOTICES.txt and Licenses/. Generated original art provenance is in Image_log.pdf and Assets_generated/.
'''
(RELEASE/'README.txt').write_text(readme,encoding='utf-8')
licenses=[('MonoGame',WORK/'MonoGame-LICENSE.txt'),('Barlow',ROOT/'Content/Fonts/OFL.txt'),
          ('NET',NUGET/'microsoft.netcore.app.runtime.win-x64/11.0.0/LICENSE.TXT'),
          ('NET-third-party',NUGET/'microsoft.netcore.app.runtime.win-x64/11.0.0/THIRD-PARTY-NOTICES.TXT'),
          ('SDL',NUGET/'monogame.library.sdl/2.32.10.2/LICENSE.txt'),
          ('OpenAL',NUGET/'monogame.library.openal/1.24.3.4/LICENSE'),
          ('NVorbis',NUGET/'nvorbis/0.10.4/LICENSE')]
for name,p in licenses:shutil.copy2(p,RELEASE/'Licenses'/f'{name}.txt')
(RELEASE/'THIRD_PARTY_NOTICES.txt').write_text('''Crynxsoft runtime dependencies and notices
MonoGame.Framework.DesktopGL 3.8.6.1 - Microsoft Public License, with MIT portions. Licenses/MonoGame.txt.
MonoGame.Library.SDL 2.32.10.2 - bundled SDL notices in Licenses/SDL.txt.
MonoGame.Library.OpenAL 1.24.3.4 - bundled OpenAL and included third-party notices in Licenses/OpenAL.txt.
NVorbis 0.10.4 - MIT, Licenses/NVorbis.txt.
.NET runtime 11.0.0 - MIT and third-party notices, Licenses/NET.txt and Licenses/NET-third-party.txt.
Barlow Regular font - SIL Open Font License 1.1, Licenses/Barlow.txt and Content/Fonts/OFL.txt.
MonoGame licence source: https://raw.githubusercontent.com/MonoGame/MonoGame/76ed1c24f7dbe91421023c553978fa723548b22a/LICENSE.txt
Other notices were copied from the exact restored runtime packages and bundled font.
FFmpeg is a recording tool only and is not included in the game runtime ZIP. Recording tool provenance: imageio-ffmpeg 0.6.0; H.264 libx264 encoder.
Generated art is original AI output retained with its prompts. No claim is made about undisclosed image model metadata.
''',encoding='utf-8')
archive=SUB/'Build/Crynxsoft_Windows_x64.zip'
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED,compresslevel=6) as z:
    for p in sorted(RELEASE.rglob('*')):
        if p.is_file() and p.suffix.lower()!='.pdb':z.write(p,Path(RELEASE.name)/p.relative_to(RELEASE))
with zipfile.ZipFile(archive) as z:
    if z.testzip():raise RuntimeError('Release ZIP integrity failed')
    extract=WORK/'extracted-release'
    z.extractall(extract)
    for info in z.infolist():
        if hashlib.sha256(z.read(info)).digest()!=hashlib.sha256((extract/info.filename).read_bytes()).digest():
            raise RuntimeError('Extraction hash mismatch: '+info.filename)
shutil.copy2(WORK/'Video.mp4',SUB/'Video.mp4')
shutil.copytree(ROOT/'Assets_generated',SUB/'Assets_generated',dirs_exist_ok=True)
shutil.copytree(WORK/'verification',EVID/'verification',dirs_exist_ok=True)
shutil.copytree(WORK/'verification/recording',EVID/'recording',dirs_exist_ok=True)
shutil.copy2(WORK/'GameplayDemoRunner.cs',EVID/'GameplayDemoRunner.cs')
shutil.copy2(WORK/'record_game.py',EVID/'record_game.py')
shutil.copy2(WORK/'original-prompt.txt',EVID/'Phase10_original_prompt.txt')
shutil.copy2(WORK/'assignment-brief.txt',EVID/'Assignment_requirements_extracted.txt')
(SUB/'Repository.txt').write_text('''REPOSITORY PUBLICATION PENDING
No remote URL is currently configured in the inspected repository. No accessible Crynxsoft repository was found through the connected GitHub search, and the user reports no known existing shared repository.
Local repository: C:\\Users\\migue\\RiderProjects\\Crynxsoft_Solution
Latest committed gameplay/runtime: 8ffd795 (Phase 09.1).
The Phase 10 documentation and recording helper require user review and a new commit.
Before submission: create/select a repository, push the reviewed history, replace this notice with its actual URL, and verify lecturer read access. Creating/publishing a remote and granting access have not been authorized or performed.
This file is intentionally not a fabricated repository link. The submission is not fully ready until the URL/access requirement is resolved.
''',encoding='utf-8')
reflection='AI helped me the most on the core features of the game. It made some interpretation mistakes. And it was quite limited on the asset generation. I decided to rebuild the visual aspect of the game from scratch.'
guide=f'''# Crynxsoft - five-minute presentation guide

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

Your exact supplied reflection: "{reflection}"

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
'''
(SUB/'Presentation/Presentation_guide.md').write_text(guide,encoding='utf-8')
(EVID/'user-reflection-original.txt').write_text(reflection+'\n',encoding='utf-8')
report='''# Phase 10 delivery verification

## Goal
Prepare the existing Crynxsoft slice for W14 using the original assignment brief, with no gameplay expansion.

## Context
User: Miguel Vicente. Runtime source: 8ffd795, Phase 09.1. Development SDK: 11.0.100; MonoGame DesktopGL/content tools: 3.8.6.1. Phase 10 plan approved; recording explicitly requested. Original assignment supplied at C:/Users/migue/Downloads/Assignment_final_project-1.pdf and checked against the six-page requirements.

## Constraints
Preserve accepted artwork, established gameplay, original records and Git history. Optional audio is omitted. No remote, push, tag or commit has been made. No human/new-player duration or cross-machine testing is inferred from automation.

## Done
- Baseline build: 0 warnings, 0 errors; 178 production checks passed.
- Isolated tracked source from 8ffd795 restored its pinned content tools and published a self-contained win-x64 Release directory. A separate checks build passed all 178 cases.
- Fresh native replay: 6028 production inputs, 19 actual screenshots, victory, both defeats, two restarts, exit 0. CPU render-submission timings are explicitly not a GPU/FPS benchmark.
- Standalone executable launched outside Rider from an unrelated working directory without DOTNET_ROOT or SDK PATH; game artwork was captured successfully. No startup/content-path defect was reproduced, so no production source change was needed.
- Windows ZIP includes compiled Content, native dependencies, README and actual bundled licence notices. All ZIP entries pass CRC and extraction SHA256 comparison. Extracted-build launch verification is recorded separately when completed.
- Video.mp4: 130.000 seconds, H.264, 1280x720, no audio. Full decode exit 0. Actual sampled frames verify falling defeat, Sentinel defeat and final victory. This is continuous normal-speed screen capture of real Game1 with scripted keys, without edited gameplay cuts, teleporting or video retiming. The complete input/timeline records are retained.
- All 21 original generated image hashes match. Twelve independent production source images are selected; speedster/platforms/rooftops each retain v01/v02/v03. Complete generation chronology was recovered from the actual visible production-chat image records, rather than inventing timestamps from alphabetic manifest order.
- Nine completed phase prompts map to their real commits; 8ffd795 documents the additional review correction. Phase 10 has no commit yet. Historical model/UI-mode gaps are disclosed.
- Required PDFs compile original prompts, actual responses, generation records, corrections and verification. The genuine app-visible production chat is included without internal reasoning or unrelated chats; unavailable/compacted material is not claimed recovered. Original long attachment texts are reproduced separately in full. PDFs have navigation bookmarks and are checked by extraction and rendered review.
- Presentation guide covers the required five one-minute topics, actual screenshots/images/test/commits and the user's supplied critical reflection. Rehearsal is a user action, not an automated result.

## Remaining user actions / limitations
- Review Phase 10 changes, make its commit and publish/select a repository with lecturer read access. Repository.txt currently states the actual missing URL; it must be replaced with a verified link before submission.
- Place the completed directory in a lecturer-readable shared folder and verify that access. No shared location was supplied or created.
- Perform/review physical-keyboard and first-time-player playtesting; no measured 120-180 second human successful run exists in these records. The scripted successful run is about 77.7 simulated seconds and is not evidence of human pacing.
- Rehearse the five-minute explanation and be prepared to explain the code. Review the suggested spoken reflection against personal experience.
- App-visible chat retrieval is not a certification of a complete platform export across compacted history. The supplied records and original attachments are retained honestly.
- Fourteen distinct player poses, similar run phases, static drone body artwork, repeated structures, combined distant painted layers, immediate startup and no sound remain declared presentation limits. Known bounded axis-separated/contact-interpolation limitations remain; no arbitrary future-speed guarantee is made.

## Not now
No new mechanics, geometry redesign, art expansion, menu framework, audio integration or repository publication without the separate authorized publication step.

Status: Conditionally ready locally, with repository publication/read access, shared-folder access, commit review and human acceptance actions pending. Do not claim fully ready for submission while the mandatory link/access requirement is unresolved.
'''
(SUB/'Submission_status.md').write_text(report,encoding='utf-8')
(WORK/'implementation-report.md').write_text(report,encoding='utf-8')
print('Release ZIP:',archive,archive.stat().st_size)
print('Submission:',SUB)
