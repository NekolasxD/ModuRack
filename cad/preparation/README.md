# Virtual assembly package — revision A

[Quantities](study-bom.csv) consolidate equivalent hardware and rail legs. Values are for the modeled FULL-STUDY only. Omit the platform in ROOM-EXHAUST. DIRECT-DOOR replaces the front, intake and platform with two 287 × 787.2 × 4 leaves. Bare core includes only the 1200 series and 16 screw pairs. MR-2100, MR-2107 and 8000-series volumes are excluded.

## Review sequence

1. Inspect MR-1200 and its [blind joint study](../01_core/BLIND-STUDY.md). Order of insertion, cross drilling, end preparation, cut allowance and tap details are open. Check gauge, driver and clamp access at each end.
2. Review the [web and rail stack](../02_mounting/README.md), rear bracing, extraction and feet before fitting panels. Web fasteners, rail clamps, washers, cage nuts and slide hardware remain uncounted.
3. Check the removable fan layers from outside to inside. Each filter, tile and fan shares four Ø4.5 holes on the nominal square pitch in the BOM. The 140 trial is excluded. Its bottom orientation would encroach into the beam zone. The 80 and 120 carriers are original flat interface samples specific to the rack tile pattern. Print orientation would put X normal to the bed. Check flatness, walls, screw retention, support-free slicing and thermal creep. No inserts or guards are implemented. Frames, fasteners, perimeter seals and cable routing are pending.
4. Review the door sweep, filter withdrawal, cable service and exhaust before the upper platform. Do not transfer platform loads through enclosure sheets.

## Export manifest

2026-12-15 · native snapshot 7a588cb · SolidWorks 2026 SP0.0 · millimetres · physical validation pending. Each basename maps to the native file of the same name. Generated with Save As, no upstream geometry included.

| Source under cad | Configuration | Outputs under exports | Check |
| --- | --- | --- | --- |
| assemblies/MR-0001-RACK-STUDY.SLDASM | FULL-STUDY | step/MR-0001-RACK-STUDY.step | AP203, 118 component usages including reference geometry. No mates or other configurations |
| 02_mounting/MR-2001-STRIP.SLDPRT and MR-2003-WEB.SLDPRT | Standard | step/*.step by basename | Imported sizes 2 × 24.9 × 714.4 and 3 × 580 × 711.2 |
| 05_intake/MR-5181-CARRIER.SLDPRT and MR-5221-CARRIER.SLDPRT | Standard | step/*.step and stl/*.STL by basename | Reimported 4 × 80 × 80 and 4 × 120 × 120. Binary STL 896 and 904 triangles, each edge shared twice |

Manufacturing drawings, approved machining, final print quantities and release DXFs are pending.
