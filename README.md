![RATRACK wordmark, rat emblem and MR-0006 mounted rack rendered from STEP](docs/ratrack-banner.png)

[**Full rack · STEP**](cad/exports/step/RATRACK-MR-0006-MOUNTED.step) · [Assembly guide](cad/assemblies/README.md) · [4U test fixture](cad/exports/step/RATRACK-MR-2300-FIXTURE.step) · [Parts list](cad/preparation/MOUNTED.md) · [Documentation](docs/index.md)

> [!NOTE]
> **Work in Progress** — RATRACK is currently under active development. Designs may change.

[**16U blind joint prototype**](docs/refined-core.md) | [600 mm core STEP](cad/exports/step/RATRACK-MR-1434-CORE.step) | [Commercial fit checks](docs/whole-core.md#mr-1424--commercial-body-checks) | [Cut and drill plan](cad/exports/pdf/MR-1434-cut-drill.pdf) | [Frame interface](docs/frame-interface.md) | [Core BOM](cad/preparation/MR-1434.csv) | [Slide kits](docs/slides.md)

[Printable drill guides](docs/drill-guides.md) | [Chassis mounting studies](docs/rack-ears.md)

## What is RATRACK?

RATRACK is a modular 19-inch equipment rack for a homelab or workshop. The metal frame carries the equipment. Removable panels, doors and fan carriers let you change how the rack opens and breathes.

[View the full-resolution MR-0006 render](docs/views/assembled.png)

## Why RATRACK?

A deeper device can require different rail positions. A dusty room can make filter access more important than a clean front panel. RATRACK separates those decisions so builders can try a different support or intake without starting the entire enclosure again. The aim is to source standard profiles and hardware locally, with measured interfaces for replacements.

## Main features

- A parametric extrusion core with concealed metal connections and rear bracing
- Independently adjustable front and rear rail banks
- Replaceable front and underside intake carriers, guards and printable secondary parts
- Rear mounting space for cables, power distribution and controls
- A removable equipment platform supported through metal collars

## Modular design

| Service access | Inside the rack |
| --- | --- |
| ![MR-0004 service configuration with both leaves at 90 degrees, extraction gauge hidden](docs/views/open.png) | ![MR-0006 with doors, roof, top platform and exterior panels hidden](docs/views/interior.png) |
| The door study checks the path of a faceplate. Hinge hardware still needs qualification. | Remove the skins to inspect the carriers and frame. Grey blocks reserve equipment space. |

| Structural core | Concealed joint | Module separation |
| --- | --- | --- |
| ![MR-1300 bare extrusion frame](docs/views/frame.png) | ![Two perpendicular screws through a translucent lower frame corner](docs/views/joint.png) | ![MR-0006 with selected panels, intake, equipment and top moved apart](docs/views/exploded.png) |

These views use actual STEP geometry with illustrative colours. The exploded view groups components for orientation. Follow the [interface definitions](docs/INTERFACES.md) when developing accessories. PC and NAS chassis remain separate projects.

## Airflow concept

Front and bottom fans feed one cold plenum. Equipment exhaust enters a separate rear space and leaves upwards through a grille or optional duct. The [thermal review](docs/thermal.md) explains the pressure and temperature measurements still needed.

<img src="docs/views/air.png" width="600" alt="Centre section with blue intended intake paths and red intended exhaust paths. Concept only, no CFD.">

## Reference configuration

| Feature | Study value |
| --- | --- |
| Frame width / nominal enclosure depth | 580 / 750 mm before external hardware |
| Rack space | 16U nominal, lower 4U reserved, 12U usable target |
| Rail opening | 451 mm nominal in the new study |
| Intake | Four 120 mm front and six 80 mm bottom positions |

The [reference configuration](docs/reference-build.md) is one example. The core has been resized in CAD. Other modules still depend on the reference dimensions.

## Current development status

**v0.2 is in progress.** The next step is a short rail fixture. [Equipment checks](docs/rail-packaging.md) found constraints at the front fasteners, rear supports and cable exits. No physical load rating, thermal qualification or manufacturing release exists. Use the files for review and development.

## Development roadmap

| Version | Milestone | Status |
| --- | --- | --- |
| v0.1 | System architecture | Documented, interface decisions open |
| v0.2 | Mechanical core validation | In progress |
| v0.3 | Physical prototype | Planned after component review |
| v0.4 | Enclosure and cooling | Concept studies available |
| v0.5 | Documented reference build | Planned |
| v0.6 | Configurable platform | Planned |
| v1.0 | Validated public release | Pending physical evidence and licensing |

## Getting started

1. **Inspect** the [mounted STEP](cad/exports/step/RATRACK-MR-0006-MOUNTED.step) in a CAD viewer. Other [downloads](cad/exports/README.md) include individual modules.
2. **Inspect** neutral exports in your CAD system. Native documents are held locally for [privacy](PRIVACY.md).
3. **Test** with the [compatibility tools](cad/tools/README.md) or review [prototypes A–C](docs/validation.md). Start with a rail sample before committing to a frame.

The historical `MR-` identifiers stay stable after the RATRACK rename to preserve model references and parts lists.

## Engineering documentation

[Architecture](docs/ARCHITECTURE.md) · [Project requirements](docs/PROJECT_SPEC.md) · [CAD checks](docs/CAD_EXECUTION.md) · [Mechanical calculations](docs/validation.md) · [Engineering register](docs/ENGINEERING_ISSUES.md)

## Contributing

Start with an [open issue](https://github.com/NekolasxD/RATRACK/issues) and the [contribution guide](CONTRIBUTING.md). Supplier drawings, measured rail sections and reproducible fit reports are especially useful.

## Licensing and attribution

RATRACK is independent of Voron Design. The [component register](cad/library/third_party/README.md) records upstream references. [Licensing options](docs/licensing-review.md) are under review. No open-source licence has been granted.

<img src="docs/ratrack-logo.png" alt="RATRACK rat emblem" width="72" height="72">

[Logo · SVG](docs/ratrack-logo.svg) · [Logo · PNG](docs/ratrack-logo.png) · [Banner · SVG](docs/ratrack.svg) · [Banner · PNG](docs/ratrack-banner.png)
