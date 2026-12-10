# Crynxsoft Phase 09 visual direction and implementation proposal

## Goal

Create an original cinematic painterly science-fiction presentation for Blackout District through composed illustrated scenery, readable animated characters, layered depth, controlled atmosphere and a restrained interface. This proposal is awaiting artistic-direction and implementation-scope approval under sections10 and68 of the supplied Phase09 brief.

## Context and verified baseline

The current repository is `C:\Users\migue\RiderProjects\Crynxsoft_Solution`. HEAD is `0b65743 Phase 08`, following `8699ae6 Phase 07`. The initial tracked checkout is clean. The existing net11.0 solution builds with SDK11.0.100 and MonoGame.Framework.DesktopGL3.8.6.1, with0 warnings/errors. All170 checks pass. Logs are preserved in `verification/`.

Game1 creates a shared white pixel and renders the translated world and untransformed HUD in two PointClamp SpriteBatch passes. Player.Draw is a white rectangle. Drone and relay drawings use procedural shapes. Level draws coloured solids,18 silhouettes and bitmap guidance. SpeedTrail has12 bounded afterimage samples. Camera2D provides a translation and a visible-world rectangle. Blackout District has21000×1800 world units,27 solids,7 drones,6 sections and a1280×720 logical viewport. Player collision is32×64, drone collision48×40, relay body96×160 and activation80×120.

There is no Content.mgcb, texture library, sprite sheet, external font or content-builder package. Existing PNGs are assessment references and the Phase08 startup capture. The brief's instruction to preserve an existing content pipeline therefore needs a small adaptation. The proposed implementation adds a project-relative MonoGame content build and its compatible pinned build tooling, with a reproducible texture import and alpha test before asset integration. Package/tool availability and compatibility will be verified during setup. Runtime dependencies remain centered on the current MonoGame framework.

The complete AGENTS.md was inspected. It contains gameplay/testing/history rules and procedural-placeholder statements. An explicit pixel-art restriction was not found. After approval, add the new painterly rendering and asset-evidence rules while retaining applicable technical requirements.

Three original concept images were generated for this milestone. They are at1672×941 pixels as returned by the image tool. Complete submitted prompts, output files, hashes and evaluations are preserved in `Assets_generated/`. Current counts are3 generated concepts,0 integrated production images and0 refinement generations. Image model, seed and quality settings were not disclosed. The generation tool was the built-in image_gen.imagegen.

An initial shell attempt used an unavailable carried-over working-directory binding and reached the chat's unrelated default directory. The explicit repository path resolved it. Successful baseline logs come from the verified repository. No production edits arose from that attempt.

## Proposed artistic direction

Use the shared navy, blue steel, silver, white and localized cyan palette from the brief. Crimson identifies security, amber identifies failing emergency infrastructure. Painted material detail and atmospheric perspective establish scale. Highest local contrast belongs to the player, current traversable edges, enemies and relay. Dense architecture stays behind those elements. Foreground framing stays at screen edges and below the traversal corridor.

The three concepts demonstrate a coherent industrial vocabulary with weathered metal, hanging conduits, structural arches and deep architectural layers. They also reveal production issues to address before preparing layers.

| Concept | Observed strengths | Observed limitations and proposed treatment |
| --- | --- | --- |
| Industrial Rooftops | Rain-dark city depth, clear surfaces, readable hero, localized cyan/amber accents | Character appears larger than the requested9% height. Large elevation differences exceed final level rises. Prepare hero at64px logical body height and align structural tops to actual80px steps. Bright distant city needs quieter contrast near the action. |
| Restricted Security Sector | Readable red sensor and white hero, dark suspended machinery, restrained crimson lights | Still resembles an open city hall and shares arches/platform composition with Rooftops. Develop enclosing ceilings, industrial wall masses and distinctive machinery. Large inactive humanoid machines are background decoration. The concept's legged drone silhouette needs a compact production design fitted to48×40. |
| Emergency Relay Station | Clear cyan objective, continuous safe floor, warm resolution lighting, convincing depth | Relay is considerably larger than96×160 at game scale. Protagonist has trailing cloth. Planets, waterfalls and green cliffs extend the urban-blackout setting. Use the existing relay dimensions, streamlined suit and an industrial city setting in the production version. |

All three are proposed visual references. User selection is pending. The final images' repeat arches, banners and recurring three-platform composition need more sectional variety during production. Their perspective depth should inform distant architecture while foreground walkable tops remain aligned to the side-view collision geometry. Rendering the complete illustrations as the playable foreground would bake in incompatible geometry and characters, so production assets will be generated as separate layers and objects.

The attached user images are mood references. The new concepts use original architecture and characters. General principles are environmental depth, strong silhouettes, atmosphere and expressive motion from the named inspiration games. No comparative claim of commercial-game quality is made.

## Character scale and animation proposal

The human speedster has white armour, silver plates, a dark navy undersuit, cyan channels and a streamlined helmet/visor. At the current field of view, the64px body occupies8.89% of viewport height. Proposed visible standing artwork is approximately40×64 logical pixels, with animation padding in64×80 logical frame cells. A3× production sheet gives192×240 source-pixel cells. Padding and origin metadata anchor the feet to the bottom-centre of the32×64 collision body. A64px body remains96px tall at a1920×1080 presentation scale.

Production starts with one approved side-view identity and pose reference. Target21 inspected frames comprise idle4, run8, rise2, fall2, dash3 and landing2. Frame count can be reduced if consistency requires it, with any shortfall reported. Frame selections follow real movement state and delta time. Facing mirrors around a stable anchor. A short landing visual follows the observed airborne-to-ground transition. Animation never drives velocity or collision. Restart resets clips and transient effects, and terminal states retain stable presentation.

Sentinel-01 receives a compact silver/steel housing and red optical sensor, approximately56×44 visible logical pixels around its48×40 body, with support-aligned bottom-centre origin. Target2–4 visual frames or restrained sensor/body animation after design review. The relay uses approximately96×160 visible logical pixels and two inactive/active appearances around its existing80×120 activation region. Large surrounding conduits belong to decorative scenery.

## Six environmental identities

| Section | Composition and light |
| --- | --- |
| Emergency Departure | Inactive loading machinery, monumental entrance, amber emergency lamps, steam and cool shadow. The hurdle and first gap receive clear structural edges. |
| Industrial Rooftops | Layered rain-dark rooftops, distant traffic infrastructure, suspended machinery, blue atmospheric depth and sparse cyan route accents. |
| Collapsed Infrastructure | Broken transport spans, severed cables, fractured structural undersides, dust and pale shafts through damaged architecture. Preserve visible gaps. |
| Restricted Security Sector | Enclosed mechanical halls, ribbed steel, automated security equipment and small crimson light pools. Drone sensors stay distinct. |
| Energy Relay Approach | Larger power conduits, increasing cyan energy activity and monumental distribution equipment. Preserve contrast around dash receivers and patrols. |
| Emergency Relay Station | Broad calm floor, focused relay illumination, slow contained energy effects and warm amber recovery accents. |

Environmental density is concentrated in back/midground clusters with quieter corridors around the hero. Under-platform detail can extend below solids but will be clipped or composed to expose gaps and receiving surfaces. Background walkways use lower contrast and atmospheric treatment. Foreground pieces are placed individually and checked against the route. Proposed512-world-unit blend zones overlap adjacent section scenery and tint in both travel directions.

## Rendering and resource proposal

Use1920×1080 as the art reference with the current1280×720 logical field of view. Begin integration at the current window size with linear filtering for illustrated textures. A1920×1080 presentation option can use a uniform1.5 transform and aspect-preserving letterboxing after verification. A separate high-resolution render target is justified only by a compositing need or observed quality improvement. A1920×1080 RGBA target costs about7.91MiB before overhead. The source art does not require a wider camera view.

`GameAssets` owns shared textures and frame metadata, loaded once and disposed once. `SceneRenderer` coordinates passes. A small visual-section configuration binds scenery, parallax anchors, decorations and tint to the existing six section ranges. `BackgroundRenderer` handles layered scenery, `PlatformRenderer` draws structural modules from actual solids, and a lightweight animation controller chooses frames. Create additional classes only where the implementation needs their responsibility.

Proposed camera displacement factors are sky0.03, distant city0.12, background architecture0.25, midground0.50, gameplay1.0 and foreground1.10. A layer's screen placement is its authored anchor minus camera position multiplied by its factor. Gameplay instead uses the existing camera matrix exactly once. Layers have separate X/Y factors where composition requires them. Unique painted scenery uses overlap placement, and only purpose-made seamless textures repeat.

Pass order is backdrops, midground, rear decoration, structures, relay/enemies, character afterimages/player, restrained particles, edge foreground, local additive light, atmosphere/debug, HUD/results. Use LinearClamp for illustrated sprites and correct premultiplied-alpha content processing. Restore blend/sampler states across passes. Debug geometry and essential UI remain crisp. Render-only culling uses visible bounds while all gameplay continues to update off screen.

Structure artwork uses separate caps, centre spans, ends and irregular undersides. Module tops anchor to exact solid tops. Platform heights range40/64/80px in the final world, so ornamental machinery is a distinct draw region below the contact surface. Inspect seams and gaps with F3. Avoid a single repeating square texture across the whole level.

Lighting starts with painted illumination, followed by restrained shared additive glow textures. Fog is translucent behind the gameplay plane. Proposed bounded pools cap atmosphere at128 particles, dash/landing sparks at48 and sprite afterimages at12. Effects use delta time and a separate visual random sequence. Reset clears transient state and terminal states freeze it consistently with the existing session. A reduced-effects toggle can lower rain/fog/sparks. Large bloom/shader passes and camera motion are optional later work after measurements.

HUD uses small top-corner panels with objective, time, attempt and dash status, plus readable controls. Refine the result typography and localized relay success light. Essential text remains rendered text. Bundle any selected redistributable font and its licence with project-relative content. Confirm font availability in a clean build. Keep the existing bitmap text available during incremental integration.

## Prioritized production inventory and milestones

| Category | Target prepared pieces | Contract |
| --- | ---: | --- |
| Protagonist identity/pose/animation sheets | 4 | Transparent, consistent3× frames and origin metadata |
| Sentinel identity/animation sheets | 2 | Transparent, full body and red sensor |
| Section backgrounds | 6 | Distinct compositions, approximately2048×1152 source pixels |
| Midground architecture | 6 | Separate transparent architectural groups |
| Structural modules | 8 | Transparent caps/ends/spans/undersides at suitable2×–3× display size |
| Industrial decorations | 6 | Shared machinery, cables, conduits and emergency fittings |
| Relay inactive/active artwork | 2 | Transparent, body/activation alignment preserved |
| Foreground pieces | 4 | Dark edge framing with sparse coverage |
| Effect textures | 4 | Shared glow, mist, energy and particle textures |
| Total target | 42 | Prepared pieces may share a source sheet |

First establish one fully composed Rooftops slice containing character, enemy, detailed structural artwork, layered scenery and interface. The essential production milestone then places at least five independently generated source images in the running game, covering protagonist, Sentinel, environment, structure and relay, plus an additional environmental image. The target milestone expands to all six distinct environments, consistent animation, atmosphere and polish. Source-image counts and reused/cropped pieces are recorded independently.

The speedster, Rooftops environment and structural module are the three proposed refinement subjects. Preserve v01,v02,v03 for each, with refinements based on actual observed needs. Record strengths, limitations, complete submitted prompts, references, decisions and resulting in-game use. Preserve earlier versions including unused outputs. Selection follows quality and suitability rather than generation order.

Approximate texture planning allowance is192MiB resident RGBA artwork before overhead, subject to the actual inventory. Six2048×1152 backgrounds alone require54MiB. Reuse shared modules, trim transparent sheet padding and cull drawing. Measure allocations, texture sizes and frame times on the development machine before claiming an FPS result. If memory pressure appears, load a bounded set of adjacent visual sections without stopping off-screen gameplay.

## Proposed implementation sequence

1. Approve the direction and scope using these three concepts, their evaluations, character scale and inventory.
2. Add compatible pinned content tooling, verify one alpha texture and bundled font in a clean build, and establish shared asset ownership and layer transforms.
3. Generate and refine the speedster, Rooftops scenery and structural modules. Approve the character identity before deriving animation poses. Prepare inspected frames and anchors.
4. Build the first composed Rooftops slice and capture actual gameplay for review. Resolve genuine scale, alpha, contrast and alignment issues.
5. Produce remaining environments, Sentinel, relay and supplementary pieces. Integrate the six section compositions and bidirectional transitions.
6. Add controlled lighting, atmosphere, character trails, landing feedback and UI polish. Verify restart/terminal behaviour and effect caps.
7. Run the existing170 regressions and focused presentation tests. Inspect actual scenes from all six sections, movement states, both facing directions, both defeat conditions, relay/victory and restart. Measure available performance.
8. Preserve actual before/after screenshots, full asset log/manifest, prompts, versions, decisions and final build results. Produce Image_log.pdf, Vibe_coding_log.pdf and the available AI_chat_log.pdf from genuine available records, with unavailable historical content identified. Present review-ready changes and commit suggestions.

Expected files include Game1.cs and the project content configuration, Rendering/, Animation/, bounded visual-effect code, UI rendering, visual section data, content assets, focused checks, README.md, AGENTS.md, Documentation/Phase09_Art_Direction.md and Phase09_Visual_Integration.md, docs/prompts/009-phase-09.md and chronological phase records. Preserve the existing source boundaries between simulation and drawing.

## Verification and limits

Focused tests will exercise camera-to-layer transforms, section blending, frame selection and anchors under flipping, unchanged hitboxes/activation geometry, particle caps, reset and terminal freeze. Use actual production data and the existing framework-free checks project. Gameplay regressions include the two full Blackout routes and existing agent mutation-test cases. Earlier mutation evidence remains part of the assessment history.

Actual graphical review must check seams, alpha fringes, walkable tops, misleading scenery, enemy contrast, animation identity, all six sections and UI/result readability. Available Phase08 startup evidence is the before image. No new native Phase09 gameplay presentation exists at this planning milestone. Source art can require additional refinements and manual frame alignment. Generated concepts contain baked-in objects and are unsuitable as production layers. Full animation consistency, clean content-tool setup, visual quality at64px scale and GPU cost remain technical risks to verify during implementation.

## Done at this milestone

Read-only production audit and baseline verification completed. Three actual v01 concept outputs and complete submitted prompts are preserved. Concrete production scope, architectural adaptation, art evaluations and acceptance work are proposed. Artistic approval is pending. The supplied brief's section10 explicitly says to wait for approval of the artistic direction before the full visual overhaul.

## Not now

Production integration and extensive asset generation await the approval milestone. Gameplay expansions, new abilities, combat, additional enemy intelligence, new maps, physics rewrites and the other excluded features remain outside this phase's scope.

Approval received from the user with I approve. See the visual integration report for actual delivered scope, captures and limitations. The preceding text is the approved proposal preserved for traceability.
