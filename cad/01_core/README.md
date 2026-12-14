# Core frame - variant B, item reference study

Open MR-1001-CORE-FRAME.SLDPRT in SolidWorks 2026. The frame derives unabsorbed
sketches from the master and uses SK_CORE_PATHS for one structural member
feature with twelve independent groups. Change layout inputs in the master,
then rebuild the frame. Never drive the master from this part.

## Active profile family - 2026-12-15

Use ModuRack / I-Type under cad/library/profiles. The frame uses MR-4040-I8
on the existing center paths. MR-2020-I5 is available for future modules.
Both are simplified, symmetric SolidWorks sketches based on item nominal
dimensions. The four slots include approximate internal arcs and transitions.

| Reference | Opening / bore / outer radius (mm) | Calculated / catalog area (mm2) |
| --- | --- | --- |
| [item 8 40x40](https://cdn.item24.com/product-assets/DOK_PROD_2603_%23SDE_%23AIN_%23V1.pdf) | 8 / 6.8 / 4 | 919.24 / 916 |
| [item 5 20x20](https://cdn.item24.com/product-assets/DOK_PROD_37003_%23SDE_%23AIN_%23V1.pdf) | 5 / 4.3 / 2 | 182.38 / 180 |

100 mm test members confirmed centered sections. After profile substitution
all twelve body sizes matched the table below and the cut list retained three
groups of four. Verify the actual stock, nut fit, lip dimensions and connectors
before machining. Do not infer joint capacity or stiffness from these models.
The stock variant remains unknown. Select hardware by series and slot contour.

## Retained square envelopes

Use cad/library/profiles as the weldment profile search root. Select ModuRack,
Envelope, then MR-4040-ENVELOPE or MR-2020-ENVELOPE. Both original square
profiles have fixed sides, a central origin and four corner vertices for
Locate Profile. Test extrusions along a 100 mm path gave +/-20 and +/-10 mm.
Keep Core_Profile at 40 mm for this frame. Changing the variable moves the
paths but does not select a different library file.

These solid envelopes omit slots, bores, hollow sections and hardware.
Do not use their mass, stiffness or section data. Measure the stock before
selecting joints, machining, ordering or cutting. No load rating is established.

## Path layout and observed body sizes

PL_PATH_L/R, F/B and LOW/HIGH offset inward by half a section. START/END
offset by a full section to terminate the side rails against the front and
rear rails. Posts run between PL_U_BOTTOM and PL_U_TOP.

| Position | Quantity | Length (mm) |
| --- | ---: | ---: |
| Front and rear | 4 | 580 |
| Sides | 4 | 500 |
| Posts | 4 | 711.2 |

The fully constrained 3D sketch drove 12 square bodies. SolidWorks grouped
them into three cut-list items of four. A 600 mm width trial changed only the
four transverse lengths. Restoring 580 mm restored all sizes. The frame
occupies X -290 to 290, Y 100 to 680 and Z 50 to 841.2 mm. Relocation to a
clean clone remains untested.
