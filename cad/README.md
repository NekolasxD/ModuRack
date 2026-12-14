# CAD workspace

Status: concept. Previous CAD seed removed at the owner's request on 2026-12-14.
No native master has been recreated yet. SolidWorks 2026 is owner-reported; service pack is unknown.
Units: millimetres, kilograms, seconds. No manufacturing release or validated load rating.

| Directory | Responsibility |
| --- | --- |
| 00_master | Shared skeleton, global variables and equation snapshot |
| 01_core | Structural frame, metal joints and bracing |
| 02_mounting | Rack rails and equipment supports |
| 03_front | Facade and door |
| 04_enclosure | Removable enclosure panels |
| 05_intake | Independent front/bottom intakes, carriers and filters |
| 06_exhaust | Rear plenum and outlet adapters |
| 07_top | Cover and optional equipment platform |
| 08_control | Optional control packaging |
| 09_accessories | Feet, PDU and cable management |
| assemblies | Overall assemblies |
| drawings | Native part and assembly drawings |
| library/profiles | Verified weldment profiles |
| library/standard | Repository-owned reusable fasteners and standard parts |
| library/purchased | Supplier CAD and provenance |
| templates | Shared part, assembly and drawing templates |
| exports | Versioned STEP, STL, 3MF, DXF and PDF deliverables |

## Naming

Use unique English names: MR-0000-MASTER.SLDPRT, MR-0001-RACK.SLDASM,
MR-1000-CORE.SLDASM, MR-2000-MOUNTING.SLDASM through MR-9000-ACCESSORIES.SLDASM.
Reserve each module's thousand-number range for its parts; reserve MR-0100..MR-0999
for shared library items. A drawing shares its subject's basename.
Do not encode revisions or adjustable dimensions in native filenames.
Use REF-12U as the initial configuration and DesignStatus=CONCEPT as a custom property.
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
