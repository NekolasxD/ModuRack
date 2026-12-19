# Parts lists and export checks

> Current prototype: [MR-1434 cut plan and fit checks](../../docs/refined-core.md). Use 730 mm posts. Earlier dimensions remain revision-specific.

[Project](../../README.md) / [CAD workspace](../README.md) / Preparation

For the mounted rack, apply the [MR-0006 additions and removals](MOUNTED.md) to the [base CSV](braced-bom.csv). Browse the [CAD downloads](../exports/README.md) for matching geometry.

## Braced rack study · v0.2 investigation

The [interface change](../../docs/rail-packaging.md) substitutes MR-2203 on the adjustable banks and lowers the deck. Exclude MR-5302–5304 from print batches. These rectangular volumes only reserve space.

Use the [MR-0003 material list](braced-bom.csv) for the [braced assembly](../exports/step/RATRACK-MR-0003-BRACED-RACK.step). Counts describe modeled parts only. The optional duct rows have zero base quantity. Add the common housing once and choose one lid and outlet. See the [linked core](../01_core/LINKED-CORE.md) for assembly sequence, tool access and provisional machining. The [local reuse option](../library/third_party/README.md) is separate.

### Historical export checks before v0.2

SolidWorks 2026 SP0.0, millimetres, 2026-12-15. All files are engineering studies. No physical validation. Source filenames share the MR identifier with each RATRACK export and use SLDPRT for parts or SLDASM for assemblies.

- Local 7e6ab73. STEP MR-0003 FULL-STUDY, MR-1300 and MR-2202 Standard and MR-1302 weldment. The expanded STEP trees contain 251, 17 and 58 instances respectively. The STEP assembly includes reference equipment. Configuration logic stays in SolidWorks.
- Local 1fd46af. [MR-0004 service STEP](../exports/step/RATRACK-MR-0004-SERVICE.step) is OPEN-90 with 243 instances and a reference extraction volume. The working checkout had separate local changes to MR-2100 through MR-2107. Verify those dependencies before claiming exact reproduction.
- Local clone 163c7dd. DXF selected planar faces for MR-1311, 2003, 3003, 3005, 4001–4004, 6001 and 7001. Header extents match the material list and direct leaf dimensions. The gusset has four circles and three edges, web six circles and 36 edges, grille 188 edges. A metadata field was normalized with ENTITIES unchanged. No kerf, tolerance or production release implied.
- Local 163c7dd. Thirteen additional binary STL files for MR-5301–5304, 5380, 5420, 6101, 6103, 6104, 6260–6261 and 6300–6301. Each mesh edge occurs twice. Print broad faces flat, collars on their circular ends and spacers upright. Start with ASA or ABS. Qualify 4.5 mm holes, wall adhesion, retention, sealing, temperature and guard spacing. The 8 mm outside diameter spacer and 220 mm duct chamber require process checks. No slicing or material mass estimates are available.

All four corner plates and both perforated webs are proposed metal parts. No printed load path is credited. The housing, plate attachment, actual seal compression, outlet support, fastening and fan service hardware remain incomplete. Keep orders on hold.

## Earlier virtual assembly package — revision A

[Quantities](study-bom.csv) consolidate equivalent hardware and rail legs. Values are for the modeled FULL-STUDY only. Omit the platform in ROOM-EXHAUST. DIRECT-DOOR replaces the front, intake and platform with two 287 × 787.2 × 4 leaves. Bare core includes only the 1200 series and 16 screw pairs. MR-2100, MR-2107 and 8000-series volumes are excluded.

## Review sequence

1. Inspect MR-1200 and its [blind joint study](../01_core/BLIND-STUDY.md). Order of insertion, cross drilling, end preparation, cut allowance and tap details are open. Check gauge, driver and clamp access at each end.
2. Review the [web and rail stack](../02_mounting/README.md), rear bracing, extraction and feet before fitting panels. Web fasteners, rail clamps, washers, cage nuts and slide hardware remain uncounted.
3. Check the removable fan layers from outside to inside. Each filter, tile and fan shares four Ø4.5 holes on the nominal square pitch in the BOM. The 140 trial is excluded. Its bottom orientation would encroach into the beam zone. The 80 and 120 carriers are original flat interface samples specific to the rack tile pattern. Print orientation would put X normal to the bed. Check flatness, walls, screw retention, support-free slicing and thermal creep. No inserts or guards are implemented. Frames, fasteners, perimeter seals and cable routing are pending.
4. Review the door sweep, filter withdrawal, cable service and exhaust before the upper platform. Do not transfer platform loads through enclosure sheets.

## Export manifest

2026-12-15 · native snapshot 7a588cb · SolidWorks 2026 SP0.0 · millimetres · physical validation pending. Match exports to native files by MR identifier. Generated with Save As, no upstream geometry included.

| Source under cad | Configuration | Outputs under exports | Check |
| --- | --- | --- | --- |
| assemblies/RATRACK-MR-0001-RACK-STUDY.SLDASM | FULL-STUDY | step/RATRACK-MR-0001-RACK-STUDY.step | AP203, 118 component usages including reference geometry. No mates or other configurations |
| 02_mounting/MR-2001-STRIP.SLDPRT and MR-2003-WEB.SLDPRT | Standard | step/*.step by MR identifier | Imported sizes 2 × 24.9 × 714.4 and 3 × 580 × 711.2 |
| 05_intake/MR-5181-CARRIER.SLDPRT and MR-5221-CARRIER.SLDPRT | Standard | step/*.step and stl/*.STL by MR identifier | Reimported 4 × 80 × 80 and 4 × 120 × 120. Binary STL 896 and 904 triangles, each edge shared twice |

Manufacturing drawings, approved machining, final print quantities and release DXFs are pending.
