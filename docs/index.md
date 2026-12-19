---

> Native files stay local for metadata review. SolidWorks instructions require an independent native workspace. Public downloads are neutral models.
title: RATRACK
---

# Engineering documentation

> Current prototype: [MR-1434 cut plan and fit checks](refined-core.md). Use 730 mm posts. Earlier dimensions remain revision-specific.

[Project](../README.md) / Documentation

| Topic | Guides |
| --- | --- |
| Mechanical validation | [Equipment fit](rail-packaging.md) · [Prototype plan](validation.md) · [Airflow](thermal.md) · [Licensing options](licensing-review.md) |
| Design goals | [Platform requirements](PROJECT_SPEC.md) · [Reference configuration](reference-build.md) |
| Module boundaries | [Architecture](ARCHITECTURE.md) · [Interfaces](INTERFACES.md) · [Rail packaging](rail-packaging.md) |
| Current models | [CAD downloads](../cad/exports/README.md) · [MR-0006 mounting study](../cad/preparation/MOUNTED.md) · [Earlier checks](CAD_EXECUTION.md) |
| Design decisions | [CAD foundation](decisions/0001-cad-foundation.md) · [Front options](decisions/0002-modular-front.md) · [Extrusions](decisions/0003-extrusions.md) |
| SolidWorks | [Open a model](../cad/assemblies/README.md) · [Workspace](../cad/README.md) · [Master trials](SOLIDWORKS_MASTER.md) · [Builder](../cad/tools/README.md) |
| Development | [Contribution guide](../CONTRIBUTING.md) · [CAD workflow](CAD_WORKFLOW.md) · [Open issues](ENGINEERING_ISSUES.md) |

## Architecture Freeze 0.1

Before detailed components, record review approval for each item in the [issue register](ENGINEERING_ISSUES.md).

- [ ] Verify reference extrusion geometry and select a structural system (ENG-06).
- [ ] Approve width and depth allocation (ENG-03/04).
- [ ] Review preliminary rail support and bracing concepts (ENG-02/01).
- [ ] Verify intake and equipment keep-outs and reconcile nominal and usable U (ENG-05).
- [ ] Update affected [interface definitions](INTERFACES.md) and document the validation plan with agreed limits (ENG-07).

Freeze establishes a design baseline. Full issue closure, load ratings and manufacturing release require separate evidence. Retain the master datums, parameter trials and sample workflows. Revisit member paths, cut lists, connections and mates under the [migration plan](extrusion-migration.md). Defer detailed fastener libraries, decorative parts and fabrication geometry.

After freeze, model and check the mounting, enclosure, intake, exhaust and optional top interfaces. Prototype and test before publishing drawings, BOM, exports and assembly instructions.

## Review terminology

Proposed means under review. Accepted records a decision. Implemented means present in the model. Validated applies only to the tested scope with recorded evidence.
