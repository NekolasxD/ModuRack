# Core frame - variant B, envelope study

Open MR-1001-CORE-FRAME.SLDPRT in SolidWorks 2026. The frame derives unabsorbed
sketches from the master and uses SK_CORE_PATHS for one structural member
feature with twelve independent groups. Change layout inputs in the master,
then rebuild the frame. Never drive the master from this part.

## Profile library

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
clean clone and replacement with verified sections remain untested.
