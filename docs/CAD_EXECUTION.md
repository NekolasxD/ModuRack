# CAD IN PROGRESS — 2026-12-15

Start e9bd98d. Native study snapshot 7a588cb is local pending metadata review. The [STEP assembly](../cad/exports/step/MR-0001-RACK-STUDY.step) is the neutral review copy of FULL-STUDY. It includes reference volumes. Do not fabricate, retrieve stock or order from this study.

| Package | Status | Evidence or next action |
| --- | --- | --- |
| P00–02 | COMPLETED | Refactored baseline, LFS check, [ADR 0004](decisions/0004-virtual-assembly.md), print conventions |
| P03 | IN PROGRESS | [Two nominal profile studies](../cad/01_core/BLIND-STUDY.md). Obtain controlled contours and tolerances |
| P04 | IN PROGRESS | [Local imports](../cad/library/third_party/README.md). No upstream geometry integrated |
| P05–07 | IN PROGRESS | MR-1200, [MR-2000](../cad/02_mounting/README.md). Add access bores, real clamp hardware and transverse bracing. Model 600 alternative |
| P08–11 | IN PROGRESS | Three chassis lengths, 580 study, fixed placements. No freeze. Qualify fastener stack and native parameter propagation |
| P12–14 | IN PROGRESS | Direct and extended leaves, stiles and skins. Add hinges, latches, retainers, swing and seals |
| P15–17 | IN PROGRESS | Ten parallel fan positions, filters and tiles. Add housing, common attachment, guards, service motion and plenum partitions |
| P18–20 | IN PROGRESS | Slotted outlet, feet and top plate. Add duct transition, bypass and metal support details |
| P21 | NOT STARTED | No accessory integrated |
| P22–24 | IN PROGRESS | Electrical keep-outs and five configurations checked. Add mounting and finish motion checks |
| P25–27 | IN PROGRESS | Interface notes, print inventory and reuse candidates. Verify fits and rights before inclusion |
| P28 | BLOCKED | Repeat in isolated SolidWorks with source unavailable. Review read-only saved-by metadata before native publication |
| P29–31 | IN PROGRESS | [Study BOM](../cad/preparation/study-bom.csv), neutral exports and local worksheet. Missing hardware, drawings and machining release |
| P32 | BLOCKED | Geometry, interfaces and portability incomplete |
| P33 | PHYSICAL VALIDATION PENDING | No physical work authorized |

## SolidWorks 2026 SP0.0 observations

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

Next operation: in a fresh session resolve MR-2100 and MR-2107 from an isolated clone, check all five path counts, then replace the MR-0120 envelope with a sourced head and model both driver passages.
