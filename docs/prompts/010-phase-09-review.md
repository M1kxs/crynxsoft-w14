# Phase 09 follow-up — Presentation review

## Goal

Fix running-animation phase reversal during braking and midground coverage ending before the final level.

## Context

User message “Here is the review of phase 09.” Screenshot and findings are preserved in ../phase-09-review-fixes/. Baseline630939b Phase09 was clean. The supplied review reports176 passing checks and successful native verification, with two P2 presentation findings outstanding.

## Constraints

Keep the correction scoped to presentation calculations and meaningful regression coverage. Preserve original phase records, artwork and gameplay systems. Preserve genuine before/after failures and native captures.

## Done

Animation accumulates per-update phase at the current playback rate. Midground indices follow the viewport through the end of the level. Both regressions fail before the corrections and pass afterward. Full178-case suite, build0 warnings/errors and6028-input/19-capture native replay pass. See ../phase-09-review-fixes/review-correction-report.md.

## Not now

Further art/animation production, gameplay changes and a phase commit. User artistic acceptance and physical-keyboard playtesting remain pending.
