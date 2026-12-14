# ADR 0002 - Optional front intake on a common core

Accepted 2026-12-14. For a given rack size, the structural core retains its
width, height, depth and rail positions across front options. A door can attach
directly to the core. The intake is a separate removable module mounted ahead
of the lower front. Adding it leaves core height unchanged. Lower positions may become unavailable.
Do not add Intake_Height to the core height equation.

## Options under review

The upper door can carry a deeper surround or mount on a removable fixed
extension attached to the core. The latter could reuse a shallow door leaf
if the opening and hinge geometry allow it. Neither option is selected.
Check IF-03 mounting points and hinge sweep, IF-04 removal and filter access,
and IF-05 sealing. Demonstrate extraction of the lowest device, with the
intake removed if necessary. Keep both front and underside air paths clear.

## Proposed depth accounting

Keep PL_FRONT at the outer envelope (Y=0). Introduce PL_CORE_FRONT at
Y=Front_Projection for each assembly option. Keep module datums local to the
core. Overall_Depth = Front_Projection + Core_Depth + Rear_Projection.
Measure projections from core faces to the outermost closed surfaces.
Count overlapping door and intake projections only once. Add any remaining
cable and wall clearances separately for the 800 mm installation check.

The 750 mm reference target includes all installed front modules with the door
closed. The preliminary 180 mm intake depth does not
establish its projection. No CAD offsets or interface dimensions are released.

## Depth and capacity clarification

Size the reference core once from the 750 mm closed envelope, including the
complete front and any rear projection within that envelope. Check installed
depth separately against 800 mm including cables and clearance.

Other builds may specify core depth directly. A 750 mm bare core with an
added front grows beyond 750 mm. Changing modules on a built frame never
resizes it. Use one driving dimension per sizing mode to avoid a circular
equation. The master derives overall depth from the core and both projections.

Proposed capacity check: Usable_U = Rack_U - Blocked_Lower_U. Count whole
positions lost to the measured keep-out and service envelope. Check rail
phase and extraction access before assigning the count. At 12U nominal,
two blocked positions leave 10U and three leave 9U. Verify the actual layout.
