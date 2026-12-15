# RATRACK

![RATRACK logo and MR-0006 mounted rack](docs/ratrack-banner.png)

[**Full rack · STEP**](cad/exports/step/RATRACK-MR-0006-MOUNTED.step) · [**SolidWorks assemblies**](cad/assemblies/README.md) · [Parts list](cad/preparation/MOUNTED.md) · [CAD files](cad/exports/README.md) · [Documentation](docs/index.md) · [Contributing](CONTRIBUTING.md)

RATRACK is a modular 19-inch equipment rack. A common extrusion frame supports adjustable rails, interchangeable front panels, independent front and bottom air intakes, and an optional equipment platform. The design aims to keep sourcing independent of any one extrusion supplier.

> [!IMPORTANT]
> **CAD study in progress.** The MR-0006 static check found no volumetric overlaps across 309 component instances. Load capacity, cooling performance and physical fit remain unverified. Manufacturing release is pending.

## Explore the design

| Interest | Start here |
| --- | --- |
| Frame and concealed joints | [Linked core and tool clearance](cad/01_core/LINKED-CORE.md) · [Core STEP](cad/exports/step/RATRACK-MR-1300-LINKED-CORE.step) |
| Equipment fit and access | [Rail dimensions](docs/rail-packaging.md) · [Door service study](cad/exports/step/RATRACK-MR-0004-SERVICE.step) |
| Feet, top platform and rear mounts | [Support assembly](cad/exports/step/RATRACK-MR-0005-SUPPORTS.step) · [Mounting details](cad/preparation/MOUNTED.md) |
| Airflow and enclosure | [System architecture](docs/ARCHITECTURE.md) · [Configuration checks](docs/CAD_EXECUTION.md) |

## Work with the model

Open the [mounted rack STEP](cad/exports/step/RATRACK-MR-0006-MOUNTED.step) in a compatible CAD viewer to inspect the assembly. For SolidWorks 2026, [clone the repository with Git LFS](cad/assemblies/README.md), open the master (local native file) and then open MR-0006 (local native file). The native models are included. The [reference dimensions](docs/reference-build.md) describe one configuration. Some modules still use fixed dimensions.

Review the [open engineering questions](docs/ENGINEERING_ISSUES.md) before changing a shared [interface](docs/INTERFACES.md).

## Project artwork

<img src="docs/ratrack-logo.png" alt="RATRACK rat emblem" width="96" height="96">

[Logo · SVG](docs/ratrack-logo.svg) · [Logo · PNG, 512 × 512](docs/ratrack-logo.png) · [Banner · SVG](docs/ratrack.svg) · [Banner · PNG](docs/ratrack-banner.png)

## Attribution and licensing

RATRACK is independent of Voron Design. The [component register](cad/library/third_party/README.md) records upstream sources and reuse trials. Project licensing is pending. No open-source license has been granted.
