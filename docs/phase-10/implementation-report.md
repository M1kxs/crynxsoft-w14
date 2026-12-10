# Phase 10 delivery verification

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
- Windows ZIP includes compiled Content, native dependencies, README and actual bundled licence notices. All ZIP entries pass CRC and extraction SHA256 comparison. The executable extracted from the final ZIP also launched and rendered correctly from an unrelated working directory without the SDK environment; its captured image was inspected.
- Video.mp4: 130.000 seconds, H.264, 1280x720, no audio. Full decode exit 0. Actual sampled frames verify falling defeat, Sentinel defeat and final victory. This is continuous normal-speed screen capture of real Game1 with scripted keys, without edited gameplay cuts, teleporting or video retiming. The complete input/timeline records are retained.
- All 21 original generated image hashes match. Twelve independent production source images are selected; speedster/platforms/rooftops each retain v01/v02/v03. Complete generation chronology was recovered from the actual visible production-chat image records, rather than inventing timestamps from alphabetic manifest order.
- Nine completed phase prompts map to their real commits; 8ffd795 documents the additional review correction. Phase 10 has no commit yet. Historical model/UI-mode gaps are disclosed.
- Required PDFs compile original prompts, actual responses, generation records, corrections and verification. The genuine app-visible production chat is included without internal reasoning or unrelated chats; unavailable/compacted material is not claimed recovered. Original long attachment texts are reproduced separately in full. PDFs have navigation bookmarks. The revised reading editions contain 24, 15, 23 and 3 pages respectively, each below the 30-page cap. Every page was rendered and checked for page-boundary clipping. Full image prompts remain visible. Long coding prompts and original message payloads are preserved as verified PDF attachments and external originals.
- Presentation guide covers the required five one-minute topics, actual screenshots/images/test/commits and the user's supplied critical reflection. Rehearsal is a user action, not an automated result.

Phase 10 correction: a documentation copy of GameplayDemoRunner.cs was initially compiled by the game project and caused CS0103 errors. Renaming that evidence copy to GameplayDemoRunner.cs.txt corrected the packaging mistake. The genuine failure log is retained, and the final build/checks pass. No production gameplay source was changed.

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


## PDF redesign requested by the user

The previous long formats were replaced with the compact editions described in Evidence/PDF_reading_editions.md. Each delivered PDF is below 30 pages. Complete original prompts remain preserved; coding pages explicitly label excerpts.

Current repository HEAD is the user-created Phase 10 commit 0afee0a. It contains README.md and the checks entry-point change. The referenced checks/GameplayDemoRunner.cs and evidence remain untracked and must be included in a reviewed commit before publication. The delivered gameplay runtime is unchanged from 8ffd795.
