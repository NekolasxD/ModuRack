# CAD in progress · 2026-12-16

## Mechanical core regression

SolidWorks 2026 SP0.0, separate GitHub clone based on ddefd04. [IF-02 results](rail-packaging.md) · [Supplier checks and prototype sequence](validation.md) · [Flow screen](thermal.md). No physical or simulation result is implied.

- Native MR-2202 retained 22 fully constrained top-level components, 58 active instances and zero reported overlaps at Y 180/610, 220/610, 220/570 and after restore. Both mirrored faces have 7.05 mm inner reach. MR-4000 and MR-0006 place the deck at Z 83–86.
- Rebuilt MR-0001/2 in five configurations each, MR-0003 in all seven below, MR-0004 in three poses, MR-0006 with 309 active and MR-2300 with 48. No missing or outside active paths reported. Only OPEN-45 reported overlaps, both expected. The independent clean-machine relocation test remains open.
- Re-exported STEP for MR-0001, 0003, 0004, 0006, 2202, 2203 and 2300. MR-0002 has no published neutral counterpart. The deck outline is unchanged. Open CASCADE checked every MR-0006 solid, measured the grille void by volume and verified four rail faces per 0003, 0004, 0006 and 2202.
- MR-1300 in-memory tests used width/core depth/usable U of 580/580/12, 600/580/12, 580/590/12, 580/580/13 and 600/590/13 before restoring the first case. Max X changed 290 to 300, max Y 680 to 690 and max Z 841.2 to 885.65. All 17 instances resolved, all sixteen bolts stayed fully constrained and no hits were reported. The web, rail length, door, deck, skins, outlets, platform and foot placements remain reference-specific. Do not propagate these trials into a saved rack.
- The [tool notes](../cad/tools/README.md) distinguish tested operations from complete regeneration. The reference assembly is a geometry study. No physical load or temperature limits have been approved.

## MR-0006 mounted rack

The [mounted rack study](../cad/preparation/MOUNTED.md) records the static checks for MR-0005 and MR-0006. See [CAD downloads](../cad/exports/README.md) for the assemblies. The configuration matrix below applies to MR-0003.

## MR-0003 braced reference

Open the [STEP assembly](../cad/exports/step/RATRACK-MR-0003-BRACED-RACK.step), [linked core test record](../cad/01_core/LINKED-CORE.md) and [braced BOM](../cad/preparation/braced-bom.csv). The native master drives the weldment, tool passages and sixteen screw locations. The two adjustable rail banks and remaining modules still use the reference size.

At local commit 163c7dd a fresh SolidWorks process loaded the master first in a separate LFS clone and rebuilt all configurations. Each active component path resolved inside the clone. The source checkout was accessible. Full isolation remains untested. This clone trial preceded correction of tool passage depth.

| Configuration | Active instances | Missing or outside clone | Reported overlaps |
| --- | ---: | ---: | ---: |
| FULL-STUDY | 251 | 0 | 0 |
| BARE-CORE | 18 | 0 | 0 |
| ROOM-EXHAUST | 250 | 0 | 0 |
| EXTRACTION | 235 | 0 | 0 |
| DIRECT-DOOR | 191 | 0 | 0 |
| DUCT-160 | 261 | 0 | 0 |
| DUCT-200 | 261 | 0 | 0 |

IF-01/02 now include the mated frame hardware, clamped webs and four rear corner plates. IF-04/05 include segmented intake walls, baffles and slotted guards. IF-07 includes an outlet chamber above the middle of the grille with two selectable outlets. The 220 mm base reaches Y 823 and the collars reach Z 947.2. The duct configurations exceed the closed reference depth. The uncovered grille ends provide a parallel opening. No bypass flow, obstruction protection or extraction clearance is certified.

Local 7e6ab73 repeated all seven source-assembly checks after the tool correction with the same counts, successful rebuilds and zero reported intersections. No isolated retest of this revision yet.

## Door service and reuse

[MR-0004](../cad/exports/step/RATRACK-MR-0004-SERVICE.step) combines the original 267 mm leaves with the extraction volume. The two provisional pivots are at X ±269, Y 0. Reopened pose selections use distinct suppressed pairs to preserve transforms. Each configuration showed 243 active components. OPEN-45 had two collisions with the 482.6 mm faceplate path. OPEN-90 and OPEN-105 had none. At 90° the inner opening measures 530 mm with 23.7 mm per side and the doors project 268 mm forward. At 105° the outer tips reach X ±338.36. These results exclude hinges, handles and slides. Prefer 90° for the next service comparison. This result cannot be transferred to the wider alternate leaves.

The [separate local reuse study](../cad/library/third_party/README.md) checked a moving original Voron hinge and an integrated closed six-hinge front with a community cable channel. The six-hinge fixture clears the same sweep at 85°, 90° and 105° but intersects at 45° and 80°. Next operation: evaluate the upper and lower latch stacks separately before adding handle clearances. Keep the 580 mm structural width provisional. Complete post fastener insertion, roof load bypass, configuration-specific service access, fan/filter retention and thermal separation before freezing any interface.

## Original MR-0001 comparison

Start e9bd98d. The original study snapshot was local. The [native assemblies](../cad/assemblies/README.md) were published in a0385bb. The [STEP assembly](../cad/exports/step/RATRACK-MR-0001-RACK-STUDY.step) is the neutral review copy of FULL-STUDY. It includes reference volumes. Do not fabricate, retrieve stock or order from this study.

## Current package status

| Package | Status | Evidence or next action |
| --- | --- | --- |
| P00–02 | COMPLETED | Refactored baseline, LFS check, [ADR 0004](decisions/0004-virtual-assembly.md), print conventions |
| P03 | IN PROGRESS | [Two nominal profile studies](../cad/01_core/BLIND-STUDY.md). Obtain controlled contours and tolerances |
| P04 | IN PROGRESS | [Local imports](../cad/library/third_party/README.md). Local clip, hinges and duct. No distributed dependencies |
| P05–07 | IN PROGRESS | MR-1200, [MR-2000](../cad/02_mounting/README.md). MR-1300, MR-2202 and MR-1310 add access cuts, clamp stacks and rear plates. Qualify hardware and compare 600 packaging |
| P08–11 | IN PROGRESS | Three chassis lengths, 580 study, fixed placements. No freeze. Qualify fastener stack and native parameter propagation |
| P12–14 | IN PROGRESS | Direct and extended leaves, stiles and skins. Add hinges, latches, retainers, swing and seals |
| P15–17 | IN PROGRESS | Ten parallel fan positions, filters and tiles. MR-5300 adds guards and guides. Verify common attachment, service motion and plenum partitions |
| P18–20 | IN PROGRESS | Slotted outlet, feet and top plate. MR-6100 adds two duct variants. Verify bypass and metal supports |
| P21 | IN PROGRESS | One local open cable duct, cover fit unresolved |
| P22–24 | IN PROGRESS | Electrical keep-outs and seven configurations checked. Add mounting and finish motion checks |
| P25–27 | IN PROGRESS | Interface notes, print inventory and reuse candidates. Verify fits and rights before inclusion |
| P28 | IN PROGRESS | Repeat in isolated SolidWorks with source unavailable. Review read-only saved-by metadata before native publication |
| P29–31 | IN PROGRESS | [Study BOM](../cad/preparation/study-bom.csv), neutral exports and local worksheet. Missing hardware, drawings and machining release |
| P32 | BLOCKED | Geometry, interfaces and portability incomplete |
| P33 | PHYSICAL VALIDATION PENDING | No physical work authorized |

## Historical MR-0001 SolidWorks 2026 SP0.0 observations

The generator reads the native master at build time. The new sketches are underdefined study outlines with named extrusion features and fixed assembly transforms. No live master link or assembly-driven adjustment is claimed. An isolated master copy rebuilt at 600 width, 590 core depth (760 closed) and 13 usable U (17 nominal, 755.65 span), restoring 580/750/16 after each trial. The integrated model did not participate in those trials.

The first assembly had 32 head/flank and eight rail/deck intersections. Shortening the head envelope from 8 to 6.5 and dropping the deck 2 removed these. The first suppression trial also exposed a service volume in the room configuration. Rechecking after correction gave the following results with coincident contact excluded, subassemblies expanded and ForceRebuild3(false) returning true.

| Configuration | Active instances including subassemblies | Missing | Volumetric hits |
| --- | ---: | ---: | ---: |
| FULL-STUDY | 118 | 0 | 0 |
| ROOM-EXHAUST | 117 | 0 | 0 |
| BARE-CORE | 45 | 0 | 0 |
| DIRECT-DOOR | 81 | 0 | 0 |
| EXTRACTION | 102 | 0 | 0 |

All active paths were inside the source checkout. A separate local clone of 7a588cb passed LFS fsck but resolved 10, 10, 0, 10 and 1 active instances respectively outside the clone with the source accessible. A same-title conflict prevented preloading MR-2101 from the clone. Retest in an empty session before relying on relocation.

## Interface review

- IF-01–03. The 580 core becomes 586 across external side sheets. Door leaves in the direct trial move back to Y 96–100. The extended side sheets stay in place, so this trial does not demonstrate a shortened enclosure. Rail returns are fixed at one setting. The optional plate reaches Z 850.2. It needs a metal load path bypassing the roof.
- IF-04–05. The 80 mm bottom tiles span Y 12–92 ahead of the beam. The 120 mm front row reaches Z 217. The crossbar ends at Z 238 within the fourth U. The first test face begins at 268.8. The 500 mm extraction sweep excludes the front module and checks a faceplate only. Four reserved positions remain provisional. A full 180 intake depth overlaps the core by 80. The housing has not been modeled.
- IF-06–07. Equipment starts at Y 180, rear strip at 610. A 470 deep body leaves 96 to the rear sheet at 746 before connectors, 31 at the modeled connector. A clear 100 hot plenum is unproven. The upward grille has 46 × 8 × 54 mm openings. No flow result follows from free area.
- IF-08–11. Foot, platform, PDU and low-voltage envelopes reserve space only. No ratings, wiring, vibration isolation or attachment approvals.

Historical follow-up at MR-0001: in a fresh session resolve MR-2100 and MR-2107 from an isolated clone, check all five path counts, then replace the MR-0120 envelope with a sourced head and model both driver passages.
