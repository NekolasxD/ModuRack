---
title: ModuRack
---

# ModuRack

Start with the [platform requirements](PROJECT_SPEC.md) and [configurable reference](reference-build.md). The project is in early CAD development. Licensing and physical validation remain open.

## Architecture Freeze 0.1

Before detailed components, record review approval for each item in the [issue register](ENGINEERING_ISSUES.md).

- [ ] Verify reference extrusion geometry and select a structural system (ENG-06).
- [ ] Approve width and depth allocation (ENG-03/04).
- [ ] Review preliminary rail support and bracing concepts (ENG-02/01).
- [ ] Verify intake and equipment keep-outs and reconcile nominal and usable U (ENG-05).
- [ ] Update affected [interface definitions](INTERFACES.md) and document the validation plan with agreed limits (ENG-07).

Freeze establishes a design baseline. Full issue closure, load ratings and manufacturing release require separate evidence. Retain the master datums, parameter trials and sample workflows. Revisit member paths, cut lists, connections and mates under the [migration plan](extrusion-migration.md). Defer detailed fastener libraries, decorative parts and fabrication geometry.

After freeze, model and check the mounting, enclosure, intake, exhaust and optional top interfaces. Prototype and test before publishing drawings, BOM, exports and assembly instructions.

## Technical guides

- [Architecture](ARCHITECTURE.md) and decisions on [CAD](decisions/0001-cad-foundation.md), [front options](decisions/0002-modular-front.md) and [extrusions](decisions/0003-extrusions.md)
- [CAD inventory](../cad/README.md), [master trial log](SOLIDWORKS_MASTER.md), [core](../cad/01_core/README.md) and [corner](../cad/01_core/corner/README.md)
- [Contributing](../CONTRIBUTING.md) and [CAD workflow](CAD_WORKFLOW.md)

Proposed means under review. Accepted records a decision. Implemented means present in the model. Validated applies only to the tested scope with recorded evidence.

See the [current CAD execution record](CAD_EXECUTION.md) and [SolidWorks builder](../cad/tools/README.md).
