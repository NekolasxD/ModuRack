# Master modelling tutorial

SolidWorks 2026 SP0.0. The native master contains the rack datums and 18 internal global variables and 18 driven offsets.
The equation snapshot is unlinked. Overall width (580 mm) and depth (750 mm) are provisional.
In an early trial the equation manager evaluated Rack_Height at 533.40 mm (12U), 666.75 mm (15U),
then 533.40 mm (12U restored). Plan envelope planes verified. The [core width trial](../cad/01_core/README.md) later confirmed propagation to eight packs. Clone portability remains open.

## Lesson 1: document and datums

1. Create a Part; choose MMGS document units. Save directly as
   cad/00_master/MR-0000-MASTER.SLDPRT, never in a desktop working folder.
2. Name the initial configuration REF-12U-USABLE. Add custom property DesignStatus=CONCEPT.
3. Inspect the native axis triad. Identify planes by normal, not translated display name:
   X-normal -> PL_CENTRE_X, Y-normal -> PL_FRONT, Z-normal -> PL_FLOOR.
   This preserves the agreed coordinates regardless of the initial camera orientation.
4. Create CSYS_RACK at the origin aligned to native positive X, Y, Z.
   Check positive X right, Y rear and Z up in an appropriate view.
5. Save and inspect the feature tree. This milestone needs no unapproved dimensions.

## Lesson 2: initial parameters

Use the 18 global variables in the equation snapshot as the initial parameter set. In Tools > Equations,
create global variables with explicit length units and integer inputs Required_Usable_U and Blocked_Lower_U.
Define Rack_Height from Rack_U * U_Pitch, rather than copying the calculated height.
The native master is the active source of truth. Export its equations alongside it as
MR-0000-MASTER-equations.txt for readable review; do not enable a permanent text-file link
in the initial workflow. Update the snapshot in the same commit whenever equations change.
Never edit a text snapshot and assume the model updated automatically.

## Lesson 3: envelope (pending stack and packaging review)

The vertical planes exist. Once offsets are approved, create PL_RAIL_FRONT
and PL_RAIL_REAR from the base planes. Bind each offset dimension
to a global variable/equation. Keep unknown offsets unresolved rather than inventing values.
The following construction sketches now exist: SK_PLAN, SK_FRONT and SK_SIDE.
Extend the envelope study with verified posts, intake and separate plenums.
Avoid guessed slot geometry or rail holes. Check every sketch's constraint status.

## Lesson 4: controlled propagation

For a new module, create one test consumer of the published master datums and verify rebuild propagation.
Only then expand to core and mounting modules. Insert the master at the assembly origin,
fix its placement and exclude it from the BOM. Audit External References for each consumer.
Record observed rebuild and relocation results; planned checks are not completed checks.

Reference material (2026 documentation; verify UI and behaviour in the installed version):
- [External references](https://help.solidworks.com/2026/english/SolidWorks/sldworks/c_External_References.htm)
- [Equation sharing](https://help.solidworks.com/2026/English/SolidWorks/sldworks/c_sharing_equations_among_models.htm)
- [Profile directories](https://help.solidworks.com/2026/english/solidworks/sldworks/c_weldments_file_location_custom_profiles.htm)

## Plan envelope verification

The master plane normals were checked against native XYZ and the base names corrected.
PL_LEFT and PL_RIGHT offset PL_CENTRE_X in opposite directions. Reverse the left offset.
PL_REAR offsets PL_FRONT along positive Y. Assign the three D1 equations in Tools > Equations
after naming the planes. The snapshot includes these equations and requires those features.

Measured plane origins after rebuild (mm):

| Width / depth | Left X | Right X | Rear Y |
| --- | --- | --- | --- |
| 580 / 750 | -290 | 290 | 750 |
| 600 / 760 trial | -300 | 300 | 760 |
| 580 / 750 restored | -290 | 290 | 750 |

The trial checks parameter propagation only. Installed clearances and height remain open.

## Usable capacity requirement

The master evaluates the required 12U span at 533.40 mm. Rack_U is derived for initial sizing. Physical access remains unverified.
Overlay the intake and service envelope on the rail grid from the first U
boundary. Count obstructed positions and verify access to the first free device.
Three blocked positions require at least 15U nominal, four require 16U.
Size the core once for the reference front and retain it across front options.

## Vertical study - 16U nominal

Size the core with 12 usable U plus four reserved positions. Keep Blocked_Lower_U
fixed when removing the intake. Changing this input designs a different frame.
Check real losses per assembly. Assume 40 mm beams and 50 mm floor clearance.
Rail end allowances, panels and joint clearances remain open.

Measured offsets from PL_FLOOR in mm after rebuild:

| Plane | 12 usable | 13 usable trial | 12 restored |
| --- | ---: | ---: | ---: |
| PL_CORE_BOTTOM | 50 | 50 | 50 |
| PL_U_BOTTOM | 90 | 90 | 90 |
| PL_USABLE_BOTTOM | 267.8 | 267.8 | 267.8 |
| PL_U_TOP | 801.2 | 845.65 | 801.2 |
| PL_CORE_TOP | 841.2 | 885.65 | 841.2 |

## Envelope construction sketches

The master contains three fully defined 2D construction sketches. Each endpoint
has coincident relations to two datum planes. For example, the upper left point
in SK_FRONT uses PL_LEFT and PL_CORE_TOP. Edit the global inputs to resize the
layout. Sketch coordinates may differ from project XYZ because the sketch basis
depends on its support plane.

| Sketch | Support | Construction lines | Project dimensions (mm) |
| --- | --- | ---: | --- |
| SK_FRONT | PL_FRONT | 8 | X by Z, 580 by 841.2 |
| SK_SIDE | PL_CENTRE_X | 8 | Y by Z, 750 by 841.2 |
| SK_PLAN | PL_FLOOR | 4 | X by Y, 580 by 750 |

Front and side include the core bottom, nominal U start, assumed usable U start
and nominal U end. Lines show envelope limits only. Posts, rails and plenums
still require a verified depth allocation.

SolidWorks reported fully constrained sketches at the reference size, after
changing width to 600 mm, depth to 760 mm and required usable capacity to 13U
(885.65 mm high), and after restoring the reference. All 20 segments remained
construction geometry. The master was saved at 580 by 750 by 841.2 mm.

## Depth study

Edit Core_Depth, Front_Projection and Rear_Projection. Overall_Depth is their sum.
PL_CORE_REAR offsets PL_FRONT by Front_Projection + Core_Depth. PL_CORE_FRONT
offsets PL_CORE_REAR back by Core_Depth. This keeps both driving distances positive
even when the bare core and outer boundaries coincide.

Measured Y coordinates in mm after rebuild. All three sketches remained fully defined.

| Front / core / rear | PL_CORE_FRONT | PL_CORE_REAR | PL_REAR |
| --- | ---: | ---: | ---: |
| 100 / 580 / 70 | 100 | 680 | 750 |
| 120 / 580 / 70 | 120 | 700 | 770 |
| 0 / 580 / 0 | 0 | 580 | 580 |
| 0 / 750 / 0 | 0 | 750 | 750 |
| 100 / 750 / 70 | 100 | 850 | 920 |
| 100 / 580 / 70 restored | 100 | 680 | 750 |

The 920 mm case tests modularity beyond the reference depth.
Projections describe exterior limits. Verify clear openings, rail locations,
device extraction, cable bends and wall clearance independently.

See the [core frame study](../cad/01_core/README.md).
