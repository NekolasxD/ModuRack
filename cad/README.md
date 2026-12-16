# CAD workspace

> Native files stay local for metadata review. SolidWorks instructions require an independent native workspace. Public downloads are neutral models.

[Project](../README.md) / CAD workspace

[**Open in SolidWorks**](assemblies/README.md) · [STEP, STL and DXF](exports/README.md) · [Mounted rack](preparation/MOUNTED.md) · [SolidWorks builder](tools/README.md) · [CAD workflow](../docs/CAD_WORKFLOW.md)

## Reference model

SolidWorks 2026 SP0.0. The native master contains the rack datums and 18 internal global variables and 18 driven offsets.
The equation snapshot is unlinked. Overall width (580 mm) and depth (750 mm) are provisional.
In an early trial the equation manager evaluated Rack_Height at 533.40 mm (12U), 666.75 mm (15U),
then 533.40 mm (12U restored). Plan envelope planes verified. The [core width trial](01_core/README.md) later confirmed propagation to eight packs. See the [assembly checks](assemblies/README.md) for the scope of the clone test.
Units: millimetres, kilograms, seconds. No manufacturing release or validated load rating.

## Directory guide

| Directory | Responsibility |
| --- | --- |
| [00_master](00_master/) | Shared skeleton, global variables and equation snapshot |
| [01_core](01_core/) | Structural frame, metal joints and bracing |
| [02_mounting](02_mounting/) | Rack rails and equipment supports |
| 03_front | Facade and door |
| 04_enclosure | Removable enclosure panels |
| 05_intake | Independent front/bottom intakes, carriers and filters |
| 06_exhaust | Rear plenum and outlet adapters |
| 07_top | Cover and optional equipment platform |
| 08_control | Control and PDU packaging |
| 09_accessories | Feet and cable management |
| [assemblies](assemblies/) | Overall assemblies |
| [drawings](drawings/) | Reserved for native drawings |
| library/profiles | Envelope and simplified study profiles |
| library/standard | Repository-owned reusable fasteners and standard parts |
| [library/purchased](library/purchased/) | Reserved for supplier CAD and provenance |
| [templates](templates/) | Reserved for shared templates |
| [exports](exports/) | Study STEP, STL and DXF files. Other export folders are placeholders |

## Naming

RATRACK exports and top-level rack assemblies carry the project prefix. Match files by their stable MR identifier. Referenced components, including the MR-0005 support subassembly, retain their original names. For weldments, select the RATRACK standard under `cad/library/profiles` after updating the checkout.

Use unique English names: MR-0000-MASTER.SLDPRT, RATRACK-MR-0006-MOUNTED.SLDASM,
MR-1000-CORE.SLDASM, MR-2202-CARRIERS.SLDASM and MR-9101-PLATE.SLDPRT.
Reserve each module's thousand-number range for its parts; reserve MR-0100..MR-0999
for shared library items. A drawing shares its subject's basename.
Do not encode revisions or adjustable dimensions in native filenames.
Use REF-12U-USABLE as the initial configuration and DesignStatus=CONCEPT as a custom property.
Record allocated part IDs before use; never reuse an ID for a different part.

## Libraries

For traditional individual-size weldment profiles use profiles/<standard>/<type>/<size>.SLDLFP.
Do not create a fabrication profile from nominal 4040/2020 dimensions alone.
Record supplier, part number, source URL, acquisition date, reuse terms, units,
measured geometry and verification status beside every library entry.
Do not depend on a workstation's Toolbox database. Store approved standard parts here.
Configure the local weldment search folder after cloning; never commit a drive-letter-specific setting.

See [architecture](../docs/ARCHITECTURE.md), [interfaces](../docs/INTERFACES.md),
[master tutorial](../docs/SOLIDWORKS_MASTER.md) and [CAD workflow](../docs/CAD_WORKFLOW.md).

See the [core frame study](01_core/README.md), [linked core](01_core/LINKED-CORE.md), [current reference](../docs/reference-build.md) and [profile migration assessment](../docs/extrusion-migration.md).
