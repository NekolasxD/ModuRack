# Rail packaging and equipment fit · IF-02

## v0.2 investigation · 2026-12-16

The review baseline was an earlier design revision. SolidWorks 2026 SP0.0 component boxes and the 196 MR-2001 sketch points were compared with an independent Open CASCADE import of MR-0006. Both show strip X 220.1–245 on the right, reflected on the left. The STEP square edges at 227.8 and 237.3 give an axis of 232.55. The first three Z centres are 96.35, 112.225 and 128.1. All three original equipment bodies span X ±215. Their 482.6 wide faceplates are simplified 1U envelopes even on taller bodies. The old 442.4 interference is real for a centred rectangular body passing those strips.

| mm | Earlier MR-2001 | MR-2203 study |
| --- | ---: | ---: |
| Clear width | 440.2 | 451 |
| Hole centre to inner edge | 12.45 | 7.05 |
| Inner ligament to 9.5 square | 7.70 | 2.30 |
| Flat face excluding 2 mm return | 24.9 | 19.5 |
| Hole spacing / U pitch | 465.1 / 44.45 | 465.1 / 44.45 |
| Rail bottom Z / deck upper Z | 88.4 / 88 | 88.4 / 86 |
| Bottom gap | 0.4 | 2.4 |

[MR-2203](../cad/exports/step/RATRACK-MR-2203-FACE.step) uses handed placements about the unchanged hole axes. The return still reaches X ±247. A 451 opening allocates 0.5 inward per rail before reaching the 450 design threshold. This is separate from the equipment fit budget below. Check edge tear-out, bend radius, stamping distortion and cage retention on steel before adopting. No modification of a purchased rail is approved. The deck moved down 2 mm. Reserve 0.5 for end cut, 0.5 for vertical setting and 1 for deck distortion, leaving 0.4 nominal residual. These are proposed budgets. Check deck retention and seals. The 714.4 rails still overrun the U span by 1.6 each end. Beam avoidance relies on Y separation.

MR-2202, MR-0003, MR-0004 and MR-0006 use the new face. MR-0001/2 retain the legacy MR-2000 rail comparison and share the lowered deck. MR-0005 has no rails. The [full STEP](../cad/exports/step/RATRACK-MR-0006-MOUNTED.step) is a study, not a supplier approval.

### Standards and procurement

[IEC 60297-3-100](https://webstore.iec.ch/en/publication/1283) covers the 482.6 series. A [published IEC 60297-3-105 drawing](https://cdn.standards.iteh.ai/samples/15292/a0bed031bab841ad8382d40d7dc88908/IEC-60297-3-105-2008.pdf#page=11) references the base aperture and illustrates 465.1 horizontal centres. [IBM's EIA-310-D installation guidance](https://www.ibm.com/docs/en/power9/9006-22C?topic=hss-rack-installation-specifications-racks-that-are-not-purchased-from) specifies 450 with a stated +0.75 allowance for its application. A 451 nominal can exceed that envelope. Do not claim IBM fit. Obtain controlled IEC and EIA editions and check datum definitions, limits, end treatment and device-specific slide requirements before freezing IF-02. The 450 screen is a project target.

- [Adam Hall 61535B16 drawing](https://www.ltt-versand.de/media/article_documents/13/b1/d2/61535B16_AH19PARTS_Technische_Zeichnung_EN_DE_FR_ES_ah.pdf) and [European listing](https://www.ltt-versand.de/technik/casebau-material/rackschienen/28787/adam-hall-19-parts-61535-b-16-hd-rackschiene-schwarz-16-he) show 21 × 30 angle, 2 steel, 9.5 squares, 12.5 axis from the bend-side outer edge, 6 × 9 side slots at 15. Inferred inward reach 21 − 12.5 = 8.5 gives **448.1** clear at 465.1. The listed 490 wood spacing is consistent with ~465 centres. At 465.1 the outside return would sit at 245.05 versus web X 247, leaving 1.95 to pack. Verify bend datum, ends and slot phase. A 6-wide slot also needs a different clearance check from the modeled 6.6 hole. Useful comparison sample, below target.
- [Penn Elcom R0863/2MM-16](https://www.penn-elcom.com/16u-rack-strip-with-square-holes-2mm-thick-r0863-2mm-16) and [S1172 M6 cage](https://www.penn-elcom.com/m6-cage-nut-for-2mm-thick-rack-rails-s1172) are a second sample pair. The 2 mm gauge and 714.4 length alone do not establish inward reach. Request a section, bend and first-hole offset. Prefer a stock section with measured reach ≤7.55 including error, retaining the square hole pattern and matching cage. Adapt the web outward before considering custom stamping.
- [Dell R250 dimensions](https://dl.dell.com/topicspdf/poweredge-r250_Owners-Manual4_en-us.pdf#page=5) give a real 434 × 42.8 body with 534.59 ear-to-PSU depth. It falls near the deep test case. Obtain the actual protrusion shape and slide kit before inferring fit.

### Signed margins and sweep

[800-case table](../cad/preparation/fit-screen.csv) · [Calculation](../cad/tools/compatibility.py) · [Solid sweep](../cad/tools/sweep.py)

| Body mm | Old side | New side | Adjusted side | With 6 slide each side, adjusted |
| --- | ---: | ---: | ---: | ---: |
| 430 | 5.1 | 10.5 | 9.5 | 3.5 |
| 440 | 0.1 | 5.5 | 4.5 | −1.5 |
| 442.4 | −1.1 | 4.3 | 3.3 | −2.7 |
| 445 | −2.4 | 3 | 2 | −4 |
| 450 | −4.9 | 0.5 | −0.5 | −6.5 |

The assumed one-sided 1 mm budget combines 0.5 rail placement, 0.25 body and 0.25 centring. Positive is residual room. Zero is contact. All widths are probes. Full-length side runners are a stress case. A different kit may attach behind the throat. Screw axis to flange edge 8.75 minus head radius 6 leaves 2.75. A 14 × 14 × 8 cage leaves 0.05 beyond the rail edge and zero longitudinal budget to a clamp head at coincident heights. Verify cage ears, screw engagement, driver access and clips under load. A 6 mm shaft through 9.5 does not validate cage fit.

- The script crosses five widths, 1–4U, four depths, low U5 and highest starts U13–16, and five angles. A neighbouring face set back 0.6 from each boundary leaves 1.2 nominal or 0.2 with two 0.5 errors. A 40 handle leaves 134 to the closed leaf. These are interval checks. Test neighbouring handles and fingers physically.
- For either direction the union of translated rectangular bodies and flanges gives a continuous straight swept volume. In MR-0004 remove only MR-2107. In MR-0006 remove the three sample devices and accessories and substitute the two OPEN-90 leaves. **Per rack, 120/160 clear and 40/160 blocked**. Depths 220/380/470 clear nominally. Every 540 case hits rear equipment space or gussets. The 430 station spacing exceeds the two shorter depths by 210/50, so they require bridging supports. A 65 connector plus 40 bend reservation to Y 746 leaves 241/81/−9/−79 respectively. Check the actual cable radius and rear outlets. No installed slide kit, flexible cables or physical fits were tested.
- At X ±269, Y 0, rotating the four leaf corners gives flange side margins −164.63/−22.78/+0.36/+23.70/+24.10 at 45/80/85/90/105 degrees. At 85 the tolerance budget fails. Aim for 90 or more pending hinge and handle geometry. SolidWorks reports two leaf hits at 45 and none at 90/105. Front fastener heads reach X ±242, leaving only 0.7 at overlapping heights. Across angles and positions 640/800 adjusted flange paths fail, including the lowest 4U and highest 2–4U even at 90. Recess or relocate those heads before release.
- The [48-instance 4U fixture](../cad/exports/step/RATRACK-MR-2300-FIXTURE.step) contains a 442.4 × 220 gauge, flange, four M6 screw and cage envelopes, two rail faces with returns and two metal brackets. After removing four screws and moving gauge and flange, all five body widths clear in the STEP sweep. The 452 negative control collides. Beam joints and external support are omitted. See [physical trials](validation.md).

### Width decision remains open

Keep 580 for comparison. At 600, outer-mounted webs move 10 per side, leaving a 10 gap to each modeled return. The extra room may accommodate cable clips, drivers and slide brackets, but demands new metal spacers or offset brackets, longer fasteners and a slip and eccentricity check. If fastener heads move outward with the posts, their margin improves from 0.7 to 10.7 before adapters. Frame width alone leaves rail opening, cage clearance and bend tolerances unchanged. Recheck entrance obstructions, 20 mm longer beam spans and tool paths in the full model. Neither configuration is released.

## Earlier packaging analysis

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
