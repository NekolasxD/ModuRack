# Parametric architecture

> Current prototype: [MR-1434 cut plan and fit checks](refined-core.md). Use 730 mm posts. Earlier dimensions remain revision-specific.

## Confirmed coordinate decision

Owner accepted on 2026-12-14: right-handed X right, Y rearward, Z upward.
Origin: floor level, width centreline, front outer-envelope plane. CSYS_RACK uses
the native XYZ axes; viewing orientation must not redefine those axes.
Base datums: PL_CENTRE_X (X=0), PL_FRONT (Y=0), PL_FLOOR (Z=0).
See [decision record](decisions/0001-cad-foundation.md).

## Ownership and reference direction

Master -> module parts -> module assemblies -> overall assembly.
The master contains reference geometry only, with no manufactured solids.
It owns the overall envelope, nominal rail volume and usable equipment space and published interface datums.
Modules own local manufacturing detail. Purchased and standard parts remain independent.
Assembly mates place components; they must not drive upstream master dimensions.
No sibling-module references, assembly-context dependencies in the master, or loops.
Prefer explicit derived references to named master planes/sketches over incidental edges/faces.
Validate the exact transfer method in the installed SolidWorks version before scaling it up.

## Parameter proposal, not dimensional approval

See the [reference build](reference-build.md) for implemented values and evidence. This table includes proposed parameters absent from the master.

| Parameter | Candidate | Status / verification |
| --- | --- | --- |
| Required_Usable_U | 12 | Minimum accessible capacity with the complete front installed |
| Required_Usable_Height | 533.4 mm | Required_Usable_U * U_Pitch |
| Rack_U | 16 | 12 required + 4 reserved in the sizing study |
| U_Pitch | 44.45 mm | From specification; verify rack standard |
| Overall_Width | 580 mm | Packaging target |
| Overall_Depth | 750 mm | Derived from front + core + rear |
| Core_Profile | 40 mm | Nominal envelope; actual profile unmeasured |
| Facade_Profile | 20 mm | Nominal envelope; actual profile unmeasured |
| Rail_Hole_Span | 465.1 mm | Specification nominal; selected rails unverified |
| Faceplate_Width | 482.6 mm | Specification nominal; clearances unverified |
| Floor_Clearance | 50 mm | Preliminary specification target |
| Intake_Height / Intake_Depth | 160 / 180 mm | Preliminary packaging targets |
| Front_Plenum / Rear_Plenum | 100 / 100 mm | Preliminary; datum definition still required |
| Rack_Bottom_Z / Overall_Height | 90 / 841.2 mm | Study only, excluding mounting allowances |
| Front_Rail_Y / Rear_Rail_Y | TBD | Verify mounting faces, hardware and cable space |
| Installed_Depth | TBD | Include protrusions and necessary service clearance |

Proposed derived equation: Rack_Height = Rack_U * U_Pitch (16U -> 711.2 mm of nominal rail span).
Candidate Clear_Width = Overall_Width - 2 * Core_Profile gives 500 mm only if
the structural posts define the full outer width. The resulting 17.4 mm beyond
the nominal faceplate is total clearance, before brackets and tolerances.
Do not derive cut lengths before deciding corner-joint topology.
Do not substitute zero for unknown cable/service allowances.

## Gates

Review the implemented layout before approving the vertical and depth stacks.
Before interface freeze: verify supplier drawings, measurements, tolerances,
tool access, door sweep, equipment extraction, fan/filter fit and load paths.
Before release, verify Rack_U - Blocked_Lower_U >= Required_Usable_U with the intake installed,
check interference and reference closure, then perform a clean-clone opening test.
80 kg internal / 50 kg top are unvalidated targets, never ratings.

## Modular front

[ADR 0002](decisions/0002-modular-front.md) fixes the core size across front
options. Reserve intake space ahead of the core. The 750 mm reference includes the complete closed front. The provisional depth split is 100 mm front, 580 mm core and 70 mm rear.

## Profile independence

Under [ADR 0003](decisions/0003-extrusions.md), keep slot details in the module that mounts to the extrusion. A profile change requires checking the master envelope, path offsets, weldment selection and all dependent mounts together. Follow the [architecture milestone](index.md).
