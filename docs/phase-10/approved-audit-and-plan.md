# CRYNXSOFT — Phase 10 audit and proposed plan

Audit date: 10 December 2026, Europe/Lisbon.
Repository: C:\Users\migue\RiderProjects\Crynxsoft_Solution
Audited commit: 8ffd795 (Phase 09.1).
Status: NOT READY FOR SUBMISSION. Approval pending for implementation.

## Goal

Finish the existing Crynxsoft vertical slice and prepare a verified Windows release and honest W14 submission evidence. Preserve the accepted Phase 09 artwork and established gameplay.

## Context: verified baseline

- Actual baseline build: `dotnet build Crynxsoft_Solution.slnx --no-restore`, using the workspace .NET 11.0.100 SDK. Exit 0; zero warnings and errors.
- Actual production checks: `dotnet run --project checks --no-restore`. All 178 cases passed, none failed or filtered. This covers player, collision, speedster, camera, world, patrol, contacts, session, Blackout District and presentation.
- Nine phase prompts and implementation records exist in docs/phase-01 through docs/phase-09. Matching phase commits exist: fb7ce5f, 9a4c606, f68116c, abacf55, 48171e6, b421b8c, 8699ae6, 0b65743 and 630939b. Follow-up fixes are committed as 8ffd795.
- Current status has two untracked evidence locations: docs/phase-09-review-fixes/ and docs/prompts/010-phase-09-review.md. Preserve them. No tracked changes were reported.
- `git remote -v` returned no configured remotes. A lecturer-accessible repository URL is not verified.
- All 21 original image hashes match the manifest. Twelve selected production source images are recorded as integrated. Speedster, platforms and rooftops each retain v01/v02/v03, providing the three required refinement histories.
- Existing mutation evidence in Phases 05 and 06 records an actual production patrol-speed mutation, behavioral failure (`Drone must move away from its starting position`), exit 1, and byte-exact restoration confirmed by matching original/restored SHA256. The current test still includes Complete patrol cycle production defaults. This audit inspected the existing records; it did not perform a new mutation.
- README.md and root AGENTS.md exist. README contains stale milestone statements such as Phase 09 and its review follow-up being uncommitted; these need a current final-status section without rewriting historical records.
- Existing PDFs are explicitly Phase 09 evidence: Image_log.pdf (29 pages), Vibe_coding_log.pdf (95 pages), AI_chat_log.pdf (2 pages). They are readable by PDF extraction. They do not constitute a complete project-wide chronological coding/chat log.
- Game starts directly into gameplay. No audio assets or audio manager were found. Audio is optional in the supplied brief.
- No new critical gameplay defect was confirmed by this audit. Automated checks do not certify physical-keyboard playtesting, human completion times or frame rate.

## Constraints

- Phase 10 section 70.01 and its closing instruction require audit and plan approval before substantial changes. This stage made no production-source edits, commits, staging operations or publication.
- Keep the existing MonoGame project, mechanics, world geometry, artwork and meaningful test assertions. Correct only reproduced defects or demonstrable delivery problems.
- Preserve original prompts, reports, image originals, rejections, prior archives and user changes. Label summaries and transcriptions separately from original chat exports.
- The original W14 assignment brief was not found in the inspected project/task records. Final requirements remain subject to that authoritative source if supplied.
- Do not infer academic identification from a Windows username. Do not invent model names, personal reflection, human testing, footage, repository access or successful cross-machine testing.
- Existing native replay captures are scripted simulation/rendering evidence. They are not a two-minute continuous human gameplay recording or a normal-vsync performance benchmark.

## Submission readiness

| Requirement | Status | Evidence or remaining work |
| --- | --- | --- |
| Build and automated regression | Verified baseline | 0 warnings/errors; 178 passes. Repeat against final source and isolated release build. |
| Gameplay loop | Partial | Automated session/traversal checks and historical native replay exist. Perform fresh final native verification and physical-keyboard checks. |
| New-player 120–180 second successful run | Not executed | Needs actual new-player observation; no artificial delay or geometry redesign to force a number. |
| Five integrated generated images | Verified records | 12 selected production source images; original hashes match. Recheck final content and captures. |
| Three asset refinement histories | Verified | Speedster, platforms, rooftops each have v01/v02/v03. |
| Sentinel mutation evidence | Verified historical records | Genuine behavioral failure and exact restoration; retain full original logs. |
| Five coding prompts and commits | Partial compilation | Nine phase source prompts and commits exist; final chronological PDF and per-record provenance audit remain. |
| Genuine AI correction | Available | Phase 06 audit and Phase 09.1 presentation corrections have source/test evidence; select a clear documented story. |
| Full relevant conversation log | Partial | Available original prompts/transcribed responses and Phase 09 selections; full export completeness is unverified. |
| Windows production ZIP | Missing in inspected repository | Publish, isolate, extract and launch the actual executable outside Rider. |
| Repository URL and lecturer access | Missing/unverified | No configured remote; user must identify destination/access recipient before publication. |
| Continuous Video.mp4, at least two minutes, defeat and retry | Missing in inspected repository | Requires actual recording and duration/playability verification. |
| Five-minute presentation and personal reflection | Pending | Prepare evidence-based outline/deck; user reviews reflection and rehearses. |
| Exact academic submission directory name | Pending user information | Need the supplied surname/name convention. |
| Original assignment brief | Unavailable | User can supply its path/export for authoritative cross-check. |
| Audio | Optional, currently absent | Recommend omitting from this implementation scope. |

## Prioritized implementation plan — proposed for approval

1. **Resolve mandatory evidence gaps first.** Preserve Phase 09.1 follow-up records, create Phase 10 chronology and an evidence matrix, map original prompts/responses/checks to actual commits, and identify any unavailable full chat exports. Cross-check the original W14 brief if supplied. Keep unavailable material explicitly marked.
2. **Verify release feasibility and fix demonstrated blockers.** Restore/build an isolated tracked-source copy and produce a normal self-contained Windows x64 directory using Release publish. Avoid trimming, AOT and single-file packaging. Test Content, font and native dependencies from a separate extracted location and an unrelated working directory without development environment variables. `Content.RootDirectory = "Content"` is a launch-path assumption to test, not yet a confirmed defect. Make only the smallest reproduced startup/content correction if required. Include README.txt and third-party notices, then validate Crynxsoft_Windows_x64.zip.
3. **Run final QA and focused polish.** Repeat the complete suite and native gameplay route, checking victory, enemy/falling defeat, restarts, held-key behavior, HUD, controls, effects toggling, scenery coverage and asset alignment. Record actual observed results and limitations. Correct confirmed high-severity issues first; update stale current README statements. Collect physical-keyboard and new-player timing observations with the user. Reuse complete mutation evidence; repeat a controlled mutation only if the existing evidence cannot be reproduced or is incomplete, restoring exact bytes and rerunning regressions.
4. **Compile final assessment documents.** Create final Image_log.pdf, Vibe_coding_log.pdf and AI_chat_log.pdf from genuine available project-wide records, retaining full prompts, provenance, image iterations/selections, test results, commit mapping and a genuine correction. Declare any unavailable original conversation exports. Render and inspect PDFs; preserve historical Phase 09 PDFs unchanged.
5. **Prepare the recording and presentation.** Supply a practical continuous recording checklist based on the provided 3:30 reference, showing actual movement/dash, defeat, R retry and completion. Validate the real supplied/captured Video.mp4 for duration and playback. Prepare a five-minute evidence-based presentation with actual screenshots/images/test results/commits, a Sentinel explanation, one genuine AI mistake and a user-reviewed critical reflection. A scripted replay must be labeled as such and cannot replace claimed human playtesting.
6. **Assemble and verify the submission.** Build the correctly named surname_name_W14 directory with Video.mp4, Build/Crynxsoft_Windows_x64.zip, Repository.txt, the three PDFs and Assets_generated/. Verify archives, documents, filenames, actual asset provenance and consistency with the final reviewed commit. Prepare a precise final readiness report. Create/publish a remote, grant access, commit or tag only when specifically authorized; verify lecturer access or leave it explicitly pending.

Recommended audio decision: omit optional audio now and prioritize the mandatory deliverables. If audio is later requested, present a small licensed/original asset set and obtain the separate audio approval required by the brief before integration.

## Done

For this audit stage: original Phase 10 prompt preserved; baseline build/check logs saved; repository, image provenance, mutation evidence and delivery gaps inspected; prioritized plan prepared. No substantial implementation is approved or claimed complete.

For final Phase 10 completion: the mandatory submission checks must actually pass or the final report must clearly identify remaining blockers. User confirmation of earlier phases does not supply missing video, access verification, personal reflection or human timing measurements.

## Not now

No new mechanics, enemies, levels, major visual redesign, framework rewrite, menu system or optional audio expansion. No remote publication, history rewrite, commit or submission during this audit.

## User inputs needed during approved work

- Original W14 assignment brief, if available, and exact academic surname/name for the directory.
- Any complete relevant AI conversation exports not already preserved.
- Physical-keyboard playtest/new-player observations and personal reflection review.
- Actual gameplay recording participation or the existing Video.mp4 path.
- Intended repository host/destination and lecturer access details; publication approval remains a separate concrete step.

Approval requested: proceed with items 1–6 above, omitting optional audio. This approval point comes directly from Phase 10 section 70.01 and the closing instruction: "Do not proceed with substantial changes until the plan is approved."
