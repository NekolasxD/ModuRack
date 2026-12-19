# End-stop guides for 4040 transverse beams

[Workshop sheets](../cad/exports/pdf/MR-1434-cut-drill.pdf) | [Frame](refined-core.md) | [Sample joint](blind-core.md#assembly-trial)

![Red marking guide and blue bushing carrier, as printed](views/drill-guides.png)

One guide covers both ends and both adjacent faces of all four Q beams. The axis is 20 mm from the cut end, centred across a nominal 40 mm face. Do not use on the P, D or S members.

|Tool|Print|Editable source geometry|Use|
|---|---|---|---|
|MR-1425 red|[STL](../cad/exports/stl/RATRACK-MR-1425-MARK.STL)|[STEP](../cad/exports/step/RATRACK-MR-1425-MARK.step)|3.2 mm guide for a long 3 mm marking pin. Locate the internal web through the open slot. Remove the jig before drilling.|
|MR-1426 blue|[STL](../cad/exports/stl/RATRACK-MR-1426-BUSH.STL)|[STEP](../cad/exports/step/RATRACK-MR-1426-BUSH.step)|Undersize 11.8 mm finishing allowance for a steel bushing, nominal 7 ID x 12 OD x 10 length, e.g. [DIN 179 A](https://shop.thieme-werkzeuge.de/Bohrbuchse-D179A7-0x12x10kurz-Ockert/4211701215).|

## Print and check

Print one at 100% in mm, flat face down as exported. Suggested starting point: PETG or PLA, 0.2 mm layers, five perimeters, five top and bottom layers, 40% infill and no supports. Outer dimensions 48.4 x 60 x 24. Check the printed 40.4 opening, squareness, 10 base thickness, 5 end wall and 20 centre distance. The 0.4 total clearance allows 0.2 lateral motion on a 40 section. Centre with equal shims if needed. Reject a rocking or distorted guide. Do not rescale to change the gap.

Finish the blue seat concentrically to suit the measured bushing and specified retention method. A nominal 12 bushing must not be forced into the 11.8 pilot. Verify retention, flush seating and perpendicularity. Never run a rotating tool directly against plastic or use a loose bushing. Use the marking version if a secure metal seat cannot be made.

## Trial on an offcut first

1. Deburr the end. Mark both tool faces using sheet 2. Seat the closed stop against the end and both fences against the sides. Centre, clamp and check the axis independently.
2. With the spindle stopped, verify tool reach. The profile has an open slot. The web lies below the face. The 28 mm study dimension starts at the **profile face**. Account for the 10 mm guide, drill point and actual slot section separately. Never use the guide as a depth stop.
3. Secure the work and guide with a vice or clamps, use eye protection and follow the [drill press precautions](https://www.ccohs.ca/oshanswers/safety_haz/metalworking/drillpresses.pdf). Remove the red tool after marking. Check the opposing lip remains intact. Stop if anything moves.
4. Re-seat on the adjacent marked face at 90 degrees. Repeat at the other end. Verify both 5 mm key paths and the two screw seats on a trial corner before repeating.

The SolidWorks source is in [Tooling.cs](../cad/tools/Tooling.cs), mode stock-tooling. Run `python cad/tools/print_guides.py --write` for ASCII STL export. Without the flag the check reads the shipped meshes and verifies winding, volume, dimensions, STEP bore axes and four positions on MR-1421 with offset controls. No physical print or machining test has been performed.
