# Master modelling tutorial

SolidWorks 2026 SP0.0. The native master contains the rack datums and five internal global variables.
The equation snapshot is unlinked. Overall width (580 mm) and depth (750 mm) are provisional.
The equation manager evaluated Rack_Height at 533.40 mm (12U), 666.75 mm (15U),
then 533.40 mm (12U restored). No envelope geometry or assembly propagation tested yet.

## Lesson 1: document and datums

1. Create a Part; choose MMGS document units. Save directly as
   cad/00_master/MR-0000-MASTER.SLDPRT, never in a desktop working folder.
2. Name the initial configuration REF-12U. Add custom property DesignStatus=CONCEPT.
3. Inspect the native axis triad. Identify planes by normal, not translated display name:
   X-normal -> PL_CENTRE_X, Y-normal -> PL_FRONT, Z-normal -> PL_FLOOR.
   This preserves the agreed coordinates regardless of the initial camera orientation.
4. Create CSYS_RACK at the origin aligned to native positive X, Y, Z.
   Check positive X right, Y rear and Z up in an appropriate view.
5. Save and inspect the feature tree. This milestone needs no unapproved dimensions.

## Lesson 2: initial parameters

Use the five entries in the equation snapshot as the initial parameter set. In Tools > Equations,
create global variables with explicit length units and a unitless integer Rack_U.
Define Rack_Height from Rack_U * U_Pitch, rather than copying the calculated height.
The native master is the active source of truth. Export its equations alongside it as
MR-0000-MASTER-equations.txt for readable review; do not enable a permanent text-file link
in the initial workflow. Update the snapshot in the same commit whenever equations change.
Never edit a text snapshot and assume the model updated automatically.

## Lesson 3: envelope (pending stack and packaging review)

Once their offsets are approved, create PL_U_BOTTOM, PL_U_TOP, PL_RAIL_FRONT,
PL_RAIL_REAR and PL_CORE_TOP from the base planes. Bind each offset dimension
to a global variable/equation. Keep unknown offsets unresolved rather than inventing values.
Create fully constrained construction sketches SK_PLAN, SK_FRONT and SK_SIDE.
Show the outer envelope, post envelopes, U volume, intake and separate plenums.
Avoid guessed slot geometry or rail holes. Check every sketch's constraint status.

## Lesson 4: controlled propagation

Create one test consumer of the published master datums and verify rebuild propagation.
Only then expand to core and mounting modules. Insert the master at the assembly origin,
fix its placement and exclude it from the BOM. Audit External References for each consumer.
Record observed rebuild and relocation results; planned checks are not completed checks.

Reference material (2026 documentation; verify UI and behaviour in the installed version):
- [External references](https://help.solidworks.com/2026/english/SolidWorks/sldworks/c_External_References.htm)
- [Equation sharing](https://help.solidworks.com/2026/English/SolidWorks/sldworks/c_sharing_equations_among_models.htm)
- [Profile directories](https://help.solidworks.com/2026/english/solidworks/sldworks/c_weldments_file_location_custom_profiles.htm)
