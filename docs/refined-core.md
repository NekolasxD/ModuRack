# MR-1434 and MR-1435 | Core fit trials

[Core STEP](../cad/exports/step/RATRACK-MR-1434-CORE.step) | [Options STEP](../cad/exports/step/RATRACK-MR-1435-OPTIONS.step) | [Variant BOM](../cad/preparation/MR-1434.csv) | [Earlier prototype](whole-core.md)

[Cut and drill sheets](../cad/exports/pdf/MR-1434-cut-drill.pdf) | [Printable end guides](drill-guides.md)

![SolidWorks export with four optional side gussets and adjustable feet](views/raised-options.png)

The MR-1434 metal baseline measures 600 x 580 x 810 without feet. MR-1435 adds four supplemental gussets and replaces the foot bodies. The modelled floor-to-top dimension is 869.6. Pad overhang increases floor depth to 596 on MR-1435.

Cut four 730 posts, four 600 crossbars and ten 500 members (four tapped depth members and six plain supports). Total 10,320 before kerf and trim. The 16U bank starts 49.4 above the lower frame edge. The first square-hole centre is 55.75 above that edge. The 714.4 rails start at 47.8 and end at 762.2. The 720 post versions MR-1430 and MR-1433 remain historical.

SolidWorks remains the reference. These are unloaded fit studies. MR-1423 stays available as the previous build. Its workshop fastener instructions do not apply to the revised seats or feet.

## ENG-02, ENG-03 and ENG-06

All 18 extrusions use the same nominal 40 square section with 8 throat and 4.5 lip seat. The blank bore is 6.8. The 8 bore in tapped posts and depth beams is the thread envelope. The transverse subassembly is reused at its original 4.5 seat. Changing the stock requires rebuilding and checking that joint and all its consumers. These simplified sections still omit radii and some internal walls. Match the actual section before cutting.

The [M4 x 30 flange screw](https://www.normreich.de/1x-Linsenkopfschraube-mit-Flansch-M4x30-ISO-7380-2-TX-A2) is represented by a 9.4 x 2.2 head envelope and a shank. Delete the 3 seat. The M4 slot nut moves out 0.5. At each of the 12 stations the physical stack is now six pieces instead of seven. Keep the 0.20, 0.25 and 1 shims and [14 steel sleeve](https://accu-components.com/de/zylindrische-abstandshalter/1038153-HPS-16-4-3-14-EN1A). No verified stock replacement for the exact 15.45 distance was established. Measure the actual gap before selecting shims.

- Under-head length minus 2 rail and 15.45 spacer gives 12.55 projection. The 13 deep slot leaves only 0.45 nominal at the tip. Verify screw tolerance, root shape, seating and nut thread before ordering in quantity. A 25 screw reaches only 3.05 into a nut starting at 4.5. Do not substitute without checking engagement.
- The local gap is 2 x 240.35 = 480.70. Only 0.35 per side remains around a centred 480 envelope. The 451.1 entry, 465.1 axes and 600 width remain fixed. Widening the frame alone cannot increase entry clearance. A 428 body with 10 per side retains 1.55 each at entry. The 11.6 and 13 continuous sections still fail. Check the actual insertion sequence, brackets and cage nuts.
- [2U drawing](https://www.inter-tech.de/files/images/ipc/88887334/T_88887334.pdf) omits vertical slot pitch. The assumed 57.2 differs from the nearest rack row pair by 3.125. A 7 high slot with a 6 pin allows only 1 total pitch error even if the body shifts. Centred symmetric pairs give 12.7, 44.45 or 76.2. Measure both offsets from the same bottom edge and the actual slot shape. Do not change rack pitch to rescue a projection.
- 730 posts leave 7.8 at each end. The bank and all three support levels moved up 5 and the top frame moved up 10.

## Slot nut map

Try roll-in nuts in a short offcut first. Check retention, seating on both lips, rotation and tool access with the adjacent profile present. Preload end-only hardware before closing the respective slots. Coordinates are measured from front, left and lower outside frame faces in mm.

|Location|Quantity|Before closing|
|---|---:|---|
|Bottom Q pair, downward slot|4 M8|Two each at 70 and 530 from left|
|Six S supports, inward side|12 M4|Two per S at depth 76.5 and 505.5, or 36.5 and 465.5 from S front end|
|12 support angles|12 kits|Both ends of all S at heights 116.08, 382.78 and 693.93. Upper face on levels 1 and 2, lower face on level 3. Preload the facing post slots too.|
|Rear post to Q|4 kits|Inside corners, two top and two bottom. Count nuts from selected kits.|
|Optional gussets|16 M6|Two per post facing the middle S, 35 and 80 below its underside. Four per middle S underside, 35 and 80 from each end.|

## ENG-01 and ENG-07

[MR-1431](../cad/exports/stl/RATRACK-MR-1431-GUSSET.STL) is a 100 x 100 x 40 supplemental gusset with 8 legs, 6 web and four 6.6 holes. The end bays offer only 56.08 below and 56.07 above. Four fit under the middle supports. Keep the metal angles. Nominal M6 x 18 shank and straight 14 diameter x 90 tool probes clear. Real screw heads, washers, slot nuts and angle kit hardware are not included in this collision result. Confirm printed hole fit, tool approach and nut engagement.

[MR-1432](../cad/exports/step/RATRACK-MR-1432-FOOT.step) uses an M8 x 50 rod, AF13 x 24 coupling nut envelope, [ASA cup](../cad/exports/stl/RATRACK-MR-1432-CUP.STL) with 13.4 socket and 6 base and [TPU sole](../cad/exports/stl/RATRACK-MR-1432-TPU.STL) 3 thick. MR-1435 retains the upper locknut and washer. The rod stays fixed in the slot nut. At nominal height 13.4 enters the coupling nut with 10.6 to the cup floor. Each mm of extra height costs one mm of engagement. No useful adjustment range is approved. Verify rotational lock, captive retention, sole attachment and creep. The polymer base carries load. Keep the metal feet on the baseline. The 56 pads increase floor depth to 596.

Compare the unloaded metal baseline against the gusset variant with identical support and instrument locations. Record diagonals, slip marks, lateral displacement and residual set in both axes across three repeats. Isolate foot testing on a restrained fixture. Establish safe test limits before loading. Stop on motion at a joint, loss of contact or cracking. Extended equipment, ultimate loads and thermal performance remain unverified.

## Reproduction

Compile all cad/tools C# files together in a fresh native workspace with MR-1423 available. Run stock-refine, stock-refine-check, stock-refine-gusset, stock-refine-pad, stock-refine-pad-check, stock-refine-options and stock-refine-options-check in order. Then run stock-refine-730, stock-refine-730-check, stock-refine-730-options and stock-refine-730-options-check. MR-1434 and MR-1435 reopened with 166 and 178 active instances, 16 constrained blind screws and zero reported interferences each. The five-instance foot also reopened cleanly. STEP contains 162 and 170 solids respectively. Run python cad/tools/check_refined.py from root. Use --write to regenerate the three oriented meshes.

ENG-04 depth and the Deep variant remain separate. Keep dual intake and at least 12 accessible units as later ENG-05 checks. No change to licensing or branding.
