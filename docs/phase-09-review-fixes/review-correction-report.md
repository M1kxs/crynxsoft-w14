# Phase 09 presentation review corrections

## Goal

Resolve the two supplied P2 findings about running-animation reversal while braking and missing midground coverage near the end of Blackout District.

## Context

The user's message was “Here is the review of phase 09.” The attached review screenshot is preserved as review-supplied.png. Its findings name Animation/PlayerAnimationController.cs:45 and Rendering/SceneRenderer.cs:56-60. Baseline HEAD is630939b, Phase09, with a clean tracked checkout. The supplied review reports a successful176-case verification, native replay and source-hash audit. This follow-up independently reproduces the two findings before fixing them.

## Confirmed causes and changes

Running frames were selected by multiplying all elapsed clip time by the player's current speed-dependent rate. Lower speed therefore revised the phase already accumulated. A real production-controller fixture reproduced frame7→6 during neutral braking at30Hz. The animation controller now accumulates each update's frame advance and wraps it within the clip. Playback cadence slows with velocity while phase continues forward. Existing pose changes, attempt reset and terminal freezing retain their roles.

Midground drawing used only indices0..11 at620px spacing. After the half-speed camera displacement moved those groups off screen, later sections had no independent midground. The visible-group regression reproduced a missing index12 at cameraX12325. All of the old groups are off screen by cameraX14520. The renderer now derives the first and exclusive last intersecting indices from cameraX, viewport width, group width and parallax factor. Fixed world anchors keep placement stable in both travel directions. At cameraX19720, the final1280px viewport draws indices16 and17. Per-frame iteration remains bounded to the visible groups.

VisualComposition centralizes the existing spacing620, group width440 and factor(0.5,0.15), which both the index calculation and draw placement use. The renderer uses that calculation directly. No additional artwork or rendering resources were necessary.

## Regression evidence

Two checks were added to the existing presentation suite. The braking check exercises neutral release and opposite-direction input in both movement directions at30/60/120Hz. It verifies that consecutive running frames advance by zero or one frame modulo the eight-frame cycle while real production speed changes. The coverage check compares actual selected indices with an independent viewport-intersection scan at every5px camera step across the full19720px camera range, including the final relay viewport.

Before correction, the new checks failed and the prior six presentation checks passed. The original constant midground range was first extracted into the tested calculation without changing its behaviour. The first coverage check also rejected unnecessary off-screen work. Its ordering was then adjusted to expose the specific missing visible-group failure before the final draw-bound assertion. Both genuine failing logs are retained.

After correction, all eight presentation groups pass. Final full suite is178 passed,0 failed,0 filtered. Application/content build passes with0 warnings and0 errors. Logs are preserved under verification/.

## Native verification

The actual Game1 replay completed6028 recorded-input updates, produced19 captures and exited0. It covers the live route to Victory, enemy contact defeat, falling defeat and two restarts. The new section6 capture visibly retains independent architecture behind the player and platforms. Before/after section5 and6 images are preserved alongside the new capture set. The animation checks verify cycle order across the supported sampled rates; still captures alone do not establish cycle timing.

Native CPU submission timings are recorded in verification/native/native-render-review.txt with their existing uncapped-replay measurement limits. Physical-keyboard playtesting and human artistic acceptance remain pending, as stated in the supplied review.

## Files and traceability

Production corrections are in Animation/PlayerAnimationController.cs, Rendering/SceneRenderer.cs and Rendering/VisualComposition.cs. Regression additions are in checks/PresentationChecks.cs. README has a short current-status entry. A separate chronological prompt entry records this review follow-up. Original Phase09 reports, PDFs, generated artwork, manifest and verification evidence are retained as the committed baseline. This follow-up has its own source hashes and captures.

The current review message is the correction request. No separate user approval or historical correction prompt has been invented. The changes are uncommitted for review and HEAD remains630939b.

## Done

Both findings reproduced, corrected and covered by passing regression checks. Build and full native replay pass. Source differences and follow-up records are ready for review.

## Not now

Additional artwork, animation-frame production, gameplay changes and broader presentation redesign remain outside this correction scope.
