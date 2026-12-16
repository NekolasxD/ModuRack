# CAD downloads

[Project](../../README.md) / [CAD workspace](../README.md) / Downloads

For editable models, follow the [SolidWorks assembly guide](../assemblies/README.md). The exports below work independently of the native file tree.

## Mounted rack

| STEP model | What to inspect |
| --- | --- |
| [MR-0006 · Full rack](step/RATRACK-MR-0006-MOUNTED.step) | Closed rack with leveling feet, upper platform, rear carriers and equipment envelopes |
| [MR-0005 · Support fixture](step/RATRACK-MR-0005-SUPPORTS.step) | Foot plates, frame, roof clearance and platform attachment |

Use the [MR-0003 base quantities](../preparation/braced-bom.csv) with the [MR-0006 changes](../preparation/MOUNTED.md). The full rack already contains the support fixture.

## Mechanical core studies

[MR-2300 · 4U gauge fixture](step/RATRACK-MR-2300-FIXTURE.step) · [MR-2203 · 16U face](step/RATRACK-MR-2203-FACE.step) · [Clearance limits](../../docs/rail-packaging.md)

MR-5302, MR-5303 and MR-5304 are [rectangular placeholders](study/), each with twelve triangles. They reserve space for sealing and guidance. They have no retention geometry and are excluded from the print set.

## Subassemblies and earlier studies

| STEP model | Scope |
| --- | --- |
| [MR-2202 · Carriers](step/RATRACK-MR-2202-CARRIERS.step) | Front and rear rail banks |
| [MR-1300 · Core](step/RATRACK-MR-1300-LINKED-CORE.step) | Frame and concealed fasteners |
| [MR-1302 · Weldment](step/RATRACK-MR-1302-LINKED-FRAME.step) | Frame members and driver access |
| [MR-0004 · Service](step/RATRACK-MR-0004-SERVICE.step) | Door and equipment removal study |
| [MR-0003 · Braced rack](step/RATRACK-MR-0003-BRACED-RACK.step) | Baseline for configuration and interference checks |
| [MR-0001 · Initial assembly](step/RATRACK-MR-0001-RACK-STUDY.step) | Early packaging comparison |

## File formats

- [STEP](step/) preserves geometry at the exported position. Use the [native assemblies](../assemblies/README.md) for equations and configurations.
- [STL](stl/) contains mesh studies, including the [loose foot skirt](stl/RATRACK-MR-9104-SKIRT.STL). Import in millimetres.
- [DXF](dxf/) includes earlier panel outlines. MR-4002, MR-4003 and MR-7001 predate the mounting holes in MR-0006.

Check the [validation record](../../docs/CAD_EXECUTION.md) before using any geometry. These files are for engineering review.

### Stock hardware studies

[MR-0011 integrated STEP](step/RATRACK-MR-0011-STOCK.step) combines the [MR-0007 core](step/RATRACK-MR-0007-STOCK.step), [rear angles](step/RATRACK-MR-0008-STOCK.step), [feet](step/RATRACK-MR-0009-STOCK.step) and [plywood platform](step/RATRACK-MR-0010-STOCK.step). Read the [fit checks and open rail assumptions](../../docs/stock-core.md) before use. These are comparison models only.
