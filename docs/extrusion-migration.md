# Extrusion migration assessment

Scope covers [library and module locations](../cad/README.md), the [corner sample](../cad/01_core/corner/README.md) and [full core](../cad/01_core/README.md). Preserve these baselines. All replacement work is pending ENG-06.

| Existing dependency | Replacement or redesign to investigate | Verification and downstream impact |
| --- | --- | --- |
| Envelope 2020/4040 solid squares | Retain for layout only. Add separate verified weldment sketches for selected sections | Check origins, rotation and test cuts before updating member paths and BOM |
| MR-2020-I5 simplified sketch, no facade assembly | Separate 6 mm candidate needed for comparison | Gauge lip and nut fit before IF-03 and IF-11 mounts |
| MR-4040-I8, MR-1001 and MR-1101–1103 | Alternate section may require new paths, trims and end features | Recheck center offsets, bore axes, cut groups, post gap and IF-01/02/08 |
| MR-0103 I8 M8 nut and MR-0101/0102 short bolt and plate | Replace nut if contour differs. Reselect length and bearing area | Check insertion, 4.6 mm sample seat, lip engagement and angle clamp |
| MR-0100 metal angle and MR-0104/0105 axial bolt and washer | Reassess leg spacing, bore preparation and bolt stack. Different standard metal connector may be needed | Verify thread, bearing, driver sweep, joint slip and rail, foot and cover clearance |
| MR-1100 tutorial, MR-1110/1111 handed packs and MR-1000 | Remate changed seats, fixed transforms, concentric axes and end planes. Review 20/40 offsets | Test tutorial separately. Rebuild both hands at all eight corners, repeat width trial and restore, inspect interference and access |
| Panel fasteners and accessory mounts absent | Try standard T-nuts first, adapt only incompatible mounts | Test clip capture, hinge swing, handle loads, cable guide retention and accessory removal on actual stock before publishing IF-03/11 |

## Structural comparison

The [catalog sections](decisions/0003-extrusions.md) illustrate why nominal size is insufficient. A four-bore 4040 layout would lose the single central fastening axis used in the current study.

| Candidate | Main trade to investigate |
| --- | --- |
| 2020 | Common accessory hardware and more lateral space. Check slender posts, joint bearing and long-span deflection |
| 2040 | Compare both bending axes and two bore positions. Orientation trades bracket space against stiffness |
| 4040 | Existing envelope preserves the packaging study. Compare single and multiple slot layouts, mass and corner access |
| Coupled members | Additional fasteners, tooling and assembly time. Bound slip and torsion experimentally before claiming composite action |

For each option collect comparable regional quotations from independent suppliers including cuts, machining, freight, standard metal connectors and lead times. Compare alloy, mass per metre, both second moments, bending stiffness EI and torsional stiffness GJ under common spans and loads. Test joint strength and slip with available tools and check assembly order. Regional availability, delivered cost and structural ranking remain unknown. Record results by supplier revision before selection. Repeat clone checks and regenerate affected drawings and exports only after review.
