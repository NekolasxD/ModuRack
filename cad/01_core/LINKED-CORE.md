# MR-1300 and MR-0003 — SolidWorks 2026 SP0.0

This study retains MR-1001 and MR-1200 as separate comparisons. Use MR-0003 at the reference size only. Open the master from the same checkout first. No component is released for manufacturing.

## Skeleton and weldment

MR-1302 derives the original unabsorbed master paths. The old clearance and thread features are suppressed. The structural member feature retains its original tree name but uses MR-4040-T8-FIT. Its approximate lip, cavity and thread envelope are described in the [section notes](BLIND-STUDY.md). Four face sketches project side and post endpoints onto the outside transverse beam faces using coincident relations. In each sketch the centres track the skeleton. The radius is study geometry.

Each MR-0122 shaft is concentric with its tool passage, with rotation locked. The underhead plane seats against the inner lip. These 32 mates move 16 screws when the master changes. The [Fabory DIN 7984 M8 × 25 example](https://www.fabory.com/en_NL/hexagon-socket-low-head-cap-screw-din-7984-steel-plain-010-9-m8x25/p/07105080025) gives a 13 mm head diameter, 5 mm head height and 5 mm key. The 2.5 mm socket depth is provisional. The model allows 21 mm nominal engagement beyond the 4 mm lip. It does not represent a tap drill.

| Master width / core depth / usable U | Outer limits X / rear Y / top Z | Largest bolt origins X / Y / Z |
| --- | --- | --- |
| 580 / 580 / 12 | ±290 / 680 / 841.2 | 270 / 660 / 821.2 |
| 600 / 590 / 13 | ±300 / 690 / 885.65 | 280 / 670 / 865.65 |
| restored | ±290 / 680 / 841.2 | 270 / 660 / 821.2 |

The size trial preceded the tool-depth correction. The weldment and core rebuilt with 16 fully constrained screws and zero reported overlaps at all three stages. Rebuild the active master, frame, then core. The first attempt to edit inactive equations left width at 580. Verify evaluated dimensions before accepting a trial. The surrounding modules do not track this size change yet.

## Assembly and machining review

1. Inspect four transverse beams, four sides and four posts against the [BOM](../preparation/braced-bom.csv). Confirm usable bore, wall thickness and fastener head entry on actual sections. Each side and post needs a threaded interface at both ends. Tap depth and end treatment remain open.
2. The model places two perpendicular Ø7 access cuts 20 mm from each end of each transverse beam. The initial 20.5 mm depth blocked the key at every corner. At 28 mm a straight 80 mm AF5 hex gauge reached 2 mm into each socket in 16 separate static checks with zero reported overlaps. The two paths cross. Approach one axis at a time. No handle sweep, torque, tightening order or section strength is validated.
3. Check slot-nut loading and head insertion from open ends before closing the frame. Review the bare core before fitting the feet, enclosure, web hardware and plates. Remove obstructing modules before tool access. Exterior fittings can block the paths.
4. MR-1310 places four triangular 3 mm metal plates at the rear corners, 16 slot sets there and 12 on the side webs. The gussets use 170 mm legs with Ø8.5 holes 20 mm from the edges at stations 80 and 125. Check lip contact, tightening, backlash, shear, racking and twist. The slot fit, head geometry and stiffness are unqualified.

## Independent rail adjustment

The [v0.2 opening study](../../docs/rail-packaging.md) replaces MR-2001 on the two banks with handed MR-2203 placements.

In MR-2202 edit D1@FRONT_OFFSET and D1@REAR_OFFSET in millimetres. These distances start at the web front Y 100. The front strip starts at 100 + front offset. The rear strip starts at 128 + rear offset. The rigid locks group each bent rail approximation and six clamp stacks into one bank. They do not model clamp friction.

| Offsets | Front / rear strip Y |
| --- | --- |
| 80 / 482 | 180 / 610 |
| 120 / 482 | 220 / 610 |
| 120 / 442 | 220 / 570 |
| 80 / 482 | 180 / 610 |

All 22 top-level components remained fully constrained. No volumetric overlap was reported among 58 active instances. These are isolated carrier tests. Reset before returning to the equipment study. Neither travel stops nor slides nor a complete chassis sweep have been qualified.
