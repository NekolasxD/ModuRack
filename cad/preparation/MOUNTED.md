# MR-0006 | Support and rear mounting study

Compare the [64-instance support fixture](../exports/step/RATRACK-MR-0005-SUPPORTS.step) and [309-instance full rack](../exports/step/RATRACK-MR-0006-MOUNTED.step). SolidWorks 2026 rebuilt both with zero missing components, zero paths outside the checkout and zero reported volumetric intersections. Contact is allowed. All sixteen core screws reported constrained. Other new placements are fixed at the reference size. The full rack takes the closed front and intake from MR-0003 FULL-STUDY. It does not include the local Voron door trial or its magnets.

## Changes to the [base BOM](braced-bom.csv)

Remove four MR-9001, one MR-7001, one MR-4002 and one MR-4003. Keep the two generic equipment spaces. Add these quantities once per mounted rack. MR-0005 is already included.

| ID | Qty | Study geometry in mm |
| --- | ---: | --- |
| 9101 | 4 | Metal foot plate 84 × 38 × 5, two 9 clearance holes on 60 pitch |
| 9102 | 4 | Metal threaded boss OD 24 × 10, M10 envelope |
| 9103 | 4 | Leveler, 40 × 12 pad and M10 × 37 stem |
| 9104 | 4 | Optional [loose skirt](../exports/stl/RATRACK-MR-9104-SKIRT.STL), 46 OD, 41 ID, 12 high |
| 0126 / 0127 | 8 / 12 | M8 × 14 lower screws and T8 nuts for both tiers |
| 4103 | 1 | Roof 580 × 656 × 3 with four 24 openings |
| 7101 / 7102 | 1 / 4 | Removable metal table 580 × 580 × 6 and 20 OD × 9 ID × 5 collars |
| 0130 | 4 | M8 × 20 top screws |
| 4102 | 1 | Rear panel 580 × 791.2 × 4 with eight 4.6 holes |
| 8101 / 8102 | 1 / 1 | PDU and control backplates 80 × 590 × 4 and 70 × 140 × 4 |
| 8103 / 0131 | 8 / 8 | 12 OD × 4.6 ID × 10 sleeves and M4 × 18 screws |

## Fit and service limits

Foot and table centres use X ±220 at Y 120 and 660. Install slot nuts before closing beams unless drop-in access is confirmed. The leveler ends at Z 49, leaving only 1 mm to the beam. Qualify the boss attachment, thread engagement, lock, adjustment range and loaded stability. The loose skirt rests on the floor and carries no rack load. The collars bear on metal with 2 mm radial clearance through the roof and 2 mm nominal clearance under the table. Top screw heads reach Z 857.2. Verify deflection, vibration, surface flatness and clearance for equipment feet.

The rear plates have four 4 × 12 strap slots each, with 10 mm behind for routing. The control space moves from Y 682 to 672. The PDU stays at Y 690. Rear screw heads extend to Y 754. Rear removal requires disconnecting equipment first. Confirm sheet support, plate threads, device-specific retention, cable bends and rear access. The plates do not establish device load ratings or electrical suitability.

All thread diameters denote nominal fit envelopes. No tap drills, production tolerances, material grades or load approvals are specified. The check covers a static position only.
