# RATRACK assemblies

> Current prototype: [MR-1434 cut plan and fit checks](../../docs/refined-core.md). Use 730 mm posts. Earlier dimensions remain revision-specific.

[Project](../../README.md) / [CAD workspace](../README.md) / Assemblies

## Open the full rack

Use [the full rack STEP](../exports/step/RATRACK-MR-0006-MOUNTED.step) or the [600 mm structural core](../exports/step/RATRACK-MR-1413-STOCK.step). Native assembly names and previous clone tests below describe historical or private working files. The [privacy policy](../../PRIVACY.md) explains the public download boundary.

## Short fixture

Open MR-2300 (local native file) to inspect the four-unit rail gauge before the full rack. The [validation plan](../../docs/validation.md) lists its provisional parts, exclusions and supplier checks.

## Choose a study

| Native assembly | Use it to inspect | Active instances |
| --- | --- | ---: |
| MR-0006 · Mounted rack (local native file) | Complete reference, including feet, top platform and rear mounts | 309 |
| MR-0005 · Supports (local native file) | Frame and support interfaces inside MR-0006 | 64 |
| MR-0004 · Service (local native file) | Door travel and extraction fixture | 243 |
| MR-0003 · Braced rack (local native file) | Bracing, rail banks and [airflow configurations](../../docs/CAD_EXECUTION.md) | 251 |
| MR-0002 · Linked rack (local native file) | Earlier master-driven core integration | 91 |
| MR-0001 · Rack study (local native file) | Initial packaging study | 118 |

Counts depend on the active configuration. Select FULL-STUDY in MR-0003 for the 251-instance comparison. MR-0004 uses the EXTRACTION configuration of MR-0003. See the [door service checks](../../docs/CAD_EXECUTION.md) for the three poses. MR-0005 keeps its original filename because MR-0006 references it directly.

## Reference checks

A GitHub clone of `a0385bb` passed Git LFS verification for 118 files. The previous filename of MR-0003 still appeared in MR-0004 and SolidWorks silently suppressed the rack. After relinking, a second checkout of the native files loaded 243 active instances in each of OPEN-45, OPEN-90 and OPEN-105. All active paths resolved inside that checkout. The original source remained accessible during testing. The MR-0005 count comes from its [separate support test](../preparation/MOUNTED.md).

For size changes, read the [linked core limitations](../01_core/LINKED-CORE.md) first. The surrounding modules still use the reference size.

## Native stock alternative

MR-0011 SolidWorks assembly (local native file) · [MR-0012 single-file STEP](../exports/step/RATRACK-MR-0012-NATIVE.step) · [Scope and checks](../../docs/stock-core.md)

Open the master first in the same LFS checkout. This enclosed 580 mm comparison retains the existing panels. The 600 mm target is a separate open-core study. Do not change the master and assume fixed accessory placements follow it.

### Open 600 mm trial

Open MR-1412-MASTER (local native file) and then MR-1412-PENN (local native file) from the same LFS checkout. [Neutral file](../exports/step/RATRACK-MR-1412-PENN.step) · [Dimensions and limitations](../../docs/stock-core.md#mr-1412---600-mm-native-penn-elcom-trial).
