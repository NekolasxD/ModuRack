# Mechanical interface register

All interfaces are PROPOSED. Accepted architecture decisions do not freeze interface dimensions.
Every release needs an owner, coordinate datums, drawing, dimensions, tolerances,
fasteners, keep-out/service envelopes, load limits, revision and verification evidence.

| ID | Owner / consumers | Contract still to verify |
| --- | --- | --- |
| IF-01 | Core / all modules | Core attachment planes, profile slots, connectors, bracing |
| IF-02 | Mounting / equipment | [Rail study](rail-packaging.md) · X ±232.55, Y 180/610, 451 clear nominal, 450 minimum design screen. Z 90 + 44.45n + 6.35/22.225/38.1 for n = 0–15. Verify cage, slide, end and tolerance stack |
| IF-03 | Core / front and enclosure | Panel attachment grid, hinges, removal clearance |
| IF-04 | Intake / carriers and filters | Common carrier boundary, actual fan holes, seals, filter withdrawal |
| IF-05 | Intake / cold plenum | Opening, seals and bypass closure |
| IF-06 | Equipment region / exhaust | Hot-plenum boundary, rear cables, device airflow |
| IF-07 | Exhaust / outlet adapter | Flange, duct or grille, service access |
| IF-08 | Core / top | Mounting datums, supported area, load paths, permissible loads and stability |
| IF-09 | Control / low-voltage modules | Electrical definition reserved |
| IF-10 | Control / fans and sensors | Signals and fault handling reserved |
| IF-11 | Core / accessories | Slot mounting, PDU, feet, cable paths |

Publish agreed datums in the master. Interface ownership describes design responsibility;
it does not authorize CAD references between sibling modules.
Any shared-datum change requires review and rebuild of all consumers.

## Extrusion boundaries

Apply [ADR 0003](decisions/0003-extrusions.md) to IF-01, IF-02, IF-03, IF-08 and IF-11. Publish datum-relative attachment patterns, loads and tool envelopes independently of supplier part numbers. Record slot contour, nut and connector details in a per-profile compatibility table. Use adapters only where common hardware cannot meet the contract. No cross-profile pairing has passed verification.

[Implemented study interfaces and limitations](CAD_EXECUTION.md) cover MR-0001 and MR-0003. No interface is frozen.
