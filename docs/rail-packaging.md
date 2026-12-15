# Rail packaging study — ENG-02 and ENG-03

2026-12-15 · Preliminary dimensional screen · IF-01, IF-02, IF-03

Keep both widths under review. The wider option buys 10 mm on each side. Neither width resolves the vertical end allowance or establishes a support path. All dimensions below are in millimetres.

## Three different clearance checks

Use the [reference frame](../cad/01_core/README.md) with full-width outer faces and the [platform nominals](PROJECT_SPEC.md). Place the rack pattern symmetrically about X = 0 for comparison. No Y position is assumed.

| Quantity | Formula | Width 580 | Width 600 |
| --- | --- | ---: | ---: |
| Inner post distance from centre | W/2 − 40 | 250 | 260 |
| Faceplate edge distance from centre | 482.6/2 | 241.30 | 241.30 |
| Hole axis distance from centre | 465.1/2 | 232.55 | 232.55 |
| Edge to post per side | W/2 − 40 − 241.30 | 8.70 | 18.70 |
| Hole axis to post per side | W/2 − 40 − 232.55 | 17.45 | 27.45 |

1. **Extraction.** At each station along the faceplate path, subtract local inward projections, alignment error and tolerance allowance from the edge margin on each side. Include hinge and latch hardware with the door open. A bracket behind the seated plate may never cross this path. Check the chassis and slides separately through the narrower rail opening.
2. **Rail attachment.** Compare the outward reach from the hole axis to the outermost rail return, nut, bolt or support against the axis margin wherever the post overlaps. A 2 mm sheet thickness does not define the bent section width. Check the inward reach against device and slide envelopes.
3. **Tool access.** Sweep the actual driver, cage-nut tool and hand clearance along their approach paths. Include adjacent devices and corner packs. Check the adjustment extremes at front and rear. The two margins share the same space and cannot be added.

For a centered faceplate, let B be the larger side's total required edge allowance, including minimum running clearance. The minimum nominal frame width for this check alone is 562.6 + 2B. At B ≤ 8.7 both widths meet this screen. Above 8.7 through 18.7 only 600 does. Above 18.7 neither does. Recalculate for any change of post envelope or facade position.

## Vertical counterexample

[Penn Elcom R0863/2MM-16](https://www.penn-elcom.com/16u-rack-strip-with-square-holes-2mm-thick-r0863-2mm-16) is a comparison sample only. The manufacturer's technical information lists a square-hole steel strip, 2 mm thick and 71.44 cm long. Confirm the length, hole phase and end offsets against a controlled drawing and sample.

The [master](SOLIDWORKS_MASTER.md) gives Z 90 to 801.2, or 16 × 44.45 = 711.2. A 714.4 strip cannot fit wholly inside that span. If centered for illustration it reaches Z 88.4 to 802.8. The actual hole pattern may distribute the 3.2 excess differently. Check beam overlap in X and Y before declaring a collision. Check the corner angle zones at Z 90–130 and 761.2–801.2 independently. Reserving bottom U for intake does not shorten a continuous rail.

## SolidWorks review record to complete

Use a separate study assembly driven by master datums. Compare a carrier on intermediate posts with a crossmember-supported adjustable carrier. Trace rear and front reactions to the core for both. Do not edit the released source of the study to force a fit.

| Evidence required for each option | 580 | 600 |
| --- | --- | --- |
| Drawing revision, measured end offsets and U alignment | Pending | Pending |
| Minimum signed rail-to-beam and corner clearances at both depth limits | Pending | Pending |
| Worst-case left and right extraction margins, limiting component and position | Pending | Pending |
| Fastener installation order, driver sweep and filter withdrawal | Pending | Pending |
| Support reactions, joint checks and review decision | Pending | Pending |

Record configuration, source commit, tool version and screenshots with measured minima. Restore the reference after trials. Keep ENG-02 and ENG-03 open until the evidence supports a reviewed decision.
