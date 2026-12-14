# Mechanical interface register

All interfaces are PROPOSED. Only the global coordinate convention is accepted.
Every release needs an owner, coordinate datums, drawing, dimensions, tolerances,
fasteners, keep-out/service envelopes, load limits, revision and verification evidence.

| ID | Owner / consumers | Contract still to verify |
| --- | --- | --- |
| IF-01 | Core / all modules | Core attachment planes, profile slots, connectors, bracing |
| IF-02 | Mounting / equipment | Rail mounting faces, spacing, vertical hole pattern and U phase, adjustment range |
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
