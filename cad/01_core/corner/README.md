# Lower front left corner | fit study

![Inside view](corner.png)

Open MR-1100-LOWER-CORNER.SLDASM. This independent sample uses mated
components with one fixed front beam. It does not modify the full frame. X runs along
the front beam, Y along the side, Z up. The origin is below the post axis.
The 180 mm front sample, 160 mm side and 160 mm post use the I8 reference.

| Quantity | Component | Role |
| --- | --- | --- |
| 1 each | MR-0104 and MR-0105 | M8x60 axial screw and 2 mm washer below the front beam |
| 2 | MR-0100 | 40 mm angle studies connecting post to side and side to front |
| 4 each | MR-0101, MR-0102 and MR-0103 | M8x18, square washer and simplified slot nut |

The [item 0.0.411.15 set](https://cdn.item24.com/product-assets/DOK_PROD_41115_%23SDE_%23AIN_%23V1.pdf)
informs the hardware selection. Generic 6 mm angle legs, centered holes,
nut outlines and head envelopes are design assumptions. No locating tabs,
caps, drives or helical threads are modeled. The front sample has a 9 mm
clearance study. The 8 mm post cavity represents the thread major diameter
for collision testing only. Never use it as a tap drill specification.

SolidWorks reported zero volumetric interferences among 19 components
with coincident faces excluded. The axial screw projects 18 mm into the post.
Verify washer bearing across the slot, the actual thread and end preparation,
assembly order, nut insertion, driver access, foot clearance, rail clearance
and load capacity before release. Check the two adjacent angle edges against
real hardware. No production drilling or load rating is authorized by this study.

## Assembly mates

Expand Mates in the assembly tree. Only MR-1101 is fixed. The remaining
18 instances are fully constrained by 39 mates.

- Side beam: three coincident datum pairs share the sample coordinate frame.
- Post: the central bore and clearance hole are concentric with rotation
  locked. A coincident datum sets axial position. Avoid the R4 outer fillets.
- Angles: three datum distances each locate the legs on nominal 40 mm stock.
  Revisit the 20 and 40 mm offsets if the section changes.
- Fasteners: each washer, screw and nut uses a concentric mate with locked
  rotation plus an axial seat or offset. The nut starts 4.6 mm inside the
  nominal slot face. Check the offset direction when editing.

A forced rebuild confirmed all original transforms within 0.001 mm and
matching axis orientations. All mates reported zero errors. Interference
detection found no overlapping solid volumes with coincident faces excluded.
The sample uses its own datums and remains independent of the full frame.
