# Stock frame and adjustable rails

> Current prototype: [MR-1434 cut plan and fit checks](refined-core.md). Use 730 mm posts. Earlier dimensions remain revision-specific.

> Native files stay local for metadata review. SolidWorks instructions require an independent native workspace. Public downloads are neutral models.

Preliminary 16U comparison, 2026-12-16. The published MR-0006 still uses steel webs. Do not order or drill from these nominal dimensions.

## MR-0007 rail support study

[Download the core STEP](../cad/exports/step/RATRACK-MR-0007-STOCK.step) · [Generator](../cad/tools/stock_core.py)

![Six horizontal supports in red and translucent angle keep-outs](views/stock-core.png)

The six 500 mm members reuse the MR-0006 side section at Z 150, 445.6 and 741.2. Each of the twelve rail joints uses the existing M6 × 16 screw envelope, a nominal Ø18 × 3 spacer with a 6.4 bore and a 14 × 14 × 5 sliding nut envelope. The twelve translucent 40 mm cubes reserve space for end angles. Their fasteners and ribs are unmodelled. The exported subassembly excludes the surrounding rack and rear bracing.

Run python cad/tools/stock_core.py from the repository root with the check_step.py dependencies. The source index map is specific to the 272-solid MR-0006 STEP. Of these, 28 frame solids remain in the core, 70 rail and web components are replaced as a group, and 174 surrounding solids including rear braces are retained for collision checks only.

At front/rear Y 180/610, 180/570, 220/610 and 220/570 the 90 core solids showed no positive-volume intersections above 0.0001 mm³ internally or against the 174 surrounding solids. The default 180/610 export also passed after reimport. This is a discrete check. The new core still needs actual rail and connector models, a tool access check and structural tests. No load rating follows from the geometry.

## Rail purchase hold - Adam Hall 61535B16 rejected

The [manufacturer drawing D000987](https://portal.adamhall.com/api/downloadcenter/article/download/6df7ffbd-59e6-45e9-8013-8f29f5feddcc) shows a 21 x 30 mm angle, a 12.5 mm square-hole datum and 6 x 9 mm mounting slots at a 15 mm transverse datum. The drawing takes precedence for screening over the 20 mm web listing. The slots do not match the assumed 6.6 mm round holes. There is zero nominal transverse clearance for an M6 shank in a 6 mm slot.

At 465.1 mm hole centres and the project minimum of 450 mm, a symmetric rail may extend at most 7.55 mm inward. Checking both edge interpretations gives 440.1 mm (12.5 mm inward) and 448.1 mm (8.5 mm inward). Both fail. See [reproducible check](../cad/tools/check_61535.py). Increasing frame width cannot change this result at fixed hole centres.

All MR-0011, MR-0012, MR-1410 and MR-1411 faces and side holes remain interface targets. Do not buy 61535B16 for those models. For an alternative, require a dimensioned section, slot phase relative to the first U, end allowance, cage clearance and tooling access. Recalculate the spacer and fastener stack using the actual return and repeat insertion, travel and attachment checks.

## Reference geometry for catalog comparison

All dimensions in mm. Use one compatible 40 × 40 I-type slot 8 system throughout the core. The first three rows reproduce the [base BOM](../cad/preparation/braced-bom.csv). The last row replaces both MR-2003 webs in this proposal.

| Member | Qty | Length each | End work for the current blind joints |
|---|---:|---:|---|
| Transverse beam | 4 | 580 | Two perpendicular tool axes at each end, 20 from end, centred across face |
| Depth member | 4 | 500 | M8 both ends |
| Post | 4 | 711.2 | M8 both ends |
| Sliding rail support | 6 | 500 | Square cuts only with angle sets |

Total 10.1648 m before kerf. The existing core needs 16 factory access holes and 16 tapped ends for a direct match. Confirm fractional cut lengths, squareness, usable thread depth, tool diameter and entry faces on a section sample. The [blind joint study](../cad/01_core/LINKED-CORE.md) uses 21 mm nominal engagement. Keep the inner bearing lips intact. A DIY drawing needs depth stops and face labels before release.

## Stock parts only

No matching pre-drilled frame kit verified yet. Look for an existing kit or fixed-length catalog parts supplied ready to assemble. Prefer ready-made sets for all profile sizes. Allow DIY drilling and optional supplier machining if needed. If only plain stock lengths are available, evaluate no-drill connectors and repeat the rail fit check before changing the frame. DIY drilling remains optional.

- [H208WS40 angle set](https://www.myaluprofil.de/Winkelsatz-40x40-ZN-Nut-8-I-Typ.html) connects two profiles without machining. Allow 12 sets for the six new supports, one per end. At the listed €3.35 including German VAT this is €40.20 before shipping. Compare the same set for rear reinforcement separately. Verify stiffness before removing MR-1311.

## Rail interface decision

Place three supports per side between the posts, Y 140–640. The 580 deep core loses 40 at each end. Mount the end angles on the upper or lower faces to leave the inward slots clear.

The inner profile faces sit at |X| = 580 / 2 − 40 = 250. The [MR-2203 return](rail-packaging.md) reaches 247, leaving just 3 mm per side. A conventional 40 mm angle cannot fit inside that gap. First test a side-fastened rail with a stock spacer, screw and sliding slot nut at each support (12 locations). Derive spacer thickness from the actual rail. Do not pull the rails outward to close the gap. That would increase the hole span from 465.1 to 471.1.

1. Obtain the side-hole pattern and section of [Adam Hall 61535B16](https://www.adamhall.com/shop/de/rack-rail-16-black-61535b16). Reject a direct mount if it requires drilling the rail. Select support heights from existing holes and check cage nut and driver access.
2. Check both ends of travel at front Y 180/220 and rear Y 570/610. At Y 610 only 30 mm remain to the post. Check the actual fastener centre, nut length and end hardware. The study retains the 451 mm opening and 465.1 mm hole span. Recheck both with vendor geometry.
3. Compare frame drift and twist with and without stock metal bracing before removing the webs. Exclude printed corners and enclosure panels from the baseline test.

## [MR-0008 - Rear corner joints](../cad/exports/step/RATRACK-MR-0008-STOCK.step)

Run `python cad/tools/stock_modules.py 0008` from the repository root. Replace the four MR-1311 plates and their hardware with four inside 40 mm angle envelopes, eight M8 x 16 screws and eight slot nuts. The H208WS40 is a candidate only. The model assumes 6 mm legs and omits ribs. Confirm the actual kit drawing, screw access and slip resistance. All 20 returned solids passed a static volume check against 228 surrounding solids at the default position. Do not assume equivalent stiffness. Retain the old configuration until racking tests pass.

## [MR-0009 - Direct slot feet](../cad/exports/step/RATRACK-MR-0009-STOCK.step)

Run `python cad/tools/stock_modules.py 0009`. Remove MR-9101 and MR-9102 together along with the prior levelers, skirts and plate hardware. Compare four [Ambis 6541.0010](https://shop.ambis.ch/products/6541-0010) D40 M8 x 40 feet with locknuts, four washers and four M8 slot nuts. The model interprets F as 17.5 mm pad height. Confirm against vendor CAD. At floor Z 2.5 the stem reaches Z 60, 1 mm beyond the nut. All 20 returned solids cleared 216 surrounding solids. A nominal 8 mm thread in an 8 mm slot leaves no tolerance allowance. Check passage, leveling travel, locknut seating, lip bearing, loads and stability before adopting. No adjustment range is certified.

## [MR-0010 - Plywood top](../cad/exports/step/RATRACK-MR-0010-STOCK.step)

Run `python cad/tools/stock_modules.py 0010`. Substitute a 580 x 580 x 18 mm plywood panel for MR-7101. Drill four 9 mm holes at 70 and 510 mm from the left edge and 20 and 560 mm from the front. Substitute three 16 x 8.4 x 1.6 mm flat washers at each MR-7102 location, one under each head, four M8 x 35 low-head bolts and four slot nuts. Heads and shafts are separate solids. The 29 returned solids cleared 223 others. Underside Z 846 leaves 1.8 mm above the roof. Head tops reach Z 870.6. Verify wood compression, washer seating over slots, bolt engagement, load spreading and deflection before use.

## [MR-0011 - Integrated stock hardware study](../cad/exports/step/RATRACK-MR-0011-STOCK.step)

Run `python cad/tools/stock_modules.py 0011` after 0008, 0009 and 0010. This separate STEP variant combines all three modules with the revised core, MR-0006 enclosure and accessory mounts. The native reference stays unchanged. All 248 solids were checked pairwise at Y 180/570, 220/570, 220/610 and 180/610 using the MR-0007 overlap threshold. No hits. The last pose was exported, reimported, validated and checked again.

**Historical envelope only. The 61535B16 candidate failed the drawing check above.** The [61535B16 product data](https://www.adamhall.com/shop/de/rack-rail-16-black-61535b16) give 20 x 710 x 30 mm, 2 mm material and 9.5 mm squares. Only the envelope is vendor-based. The 48 square positions per rail are interface targets. The three 6.6 mm side holes per return are required locations, not confirmed factory holes. The model omits bend radii. Do not drill or order from this file.

At outer X +/-247 the 454 mm opening leaves 0.8 mm between each inner face edge and the square holes. End ligaments are only 1 mm. Verify the actual offsets, bend, cage retention and side holes against [drawing D000987](https://portal.adamhall.com/en/customer-support/product-service/4049521103926) or a sample. If they differ, adjust support heights and spacers or reject the candidate. Keep 465.1 mm between hole axes. Neither the rail nor any structural substitution is released for service.

## Phase 1 - MR-1300 size regression

SolidWorks 2026 SP0.0, isolated main checkout, linked-trial. All three added sizes rebuilt with 17 resolved components, 16 constrained blind bolts and zero interference hits. The original 580 x 580 x 16U frame was restored in memory. Width and depth refer to the outside of the core. Height includes both 40 mm beams but excludes feet. The legacy master reserves four units, so the input is physical U minus four.

| Physical U | Master usable U | Width | Depth | Frame height | Z top |
|---:|---:|---:|---:|---:|---:|
| 8 | 4 | 580 | 450 | 435.6 | 485.6 |
| 12 | 8 | 580 | 580 | 613.4 | 663.4 |
| 16 | 12 | 600 | 800 | 791.2 | 841.2 |

This test covers the weldment and concealed fasteners only. It does not qualify engagement, tool clearances, stiffness, loads or enclosure fit.

## Stock support sensitivity and revised foot

See [the four calculations](../cad/preparation/stock-sensitivity.csv) and [input sources and fixture precautions](validation.md). Run `python cad/tools/stock_screen.py` from the root. Optionally pass a local copy of [Ambis 6541.0010 STEP](https://cdn.shopify.com/s/files/1/0924/6362/8632/files/6541.0010.stp) to repeat the dimension check.

The [Ambis product](https://shop.ambis.ch/products/6541-0010) STEP measures 69.6 mm overall with a 39 x 18 mm pad and a 4 mm locknut. This supersedes the earlier MR-0009 assumption for the native study. With the stem tip at Z 60, floor Z is -9.6. The locknut is repositioned against the washer. The nominal M8 envelope has no diametral allowance in the 8 mm slot. A sample is required before approving direct mounting.

The screen uses an isolated simply supported crossmember with an illustrative 392.4 N central point load. Span L is depth minus 80 mm. Moment is PL/4, bending stress M/W and sag PL³/(48EI). The [H1084040L section](https://www.myaluprofil.de/aluminiumprofil-40x40-leicht-nut-8-i-typ.html) and [6060 modulus](https://www.hydro.com/globalassets/08-about-hydro/hydro-worldwide/germany/extrusion-germany/alloy-data-sheets/hydro-en-aw-6060.pdf#page=2) are assumptions. At 720 mm the calculated sag is about three times the 500 mm value. Treat the 13 mm offset on the 600 mm frame separately. At the same force its local moment is 5.10 Nm versus 1.18 Nm at 3 mm.

The post column models a 25 N transverse tip force on an isolated cantilever of height H using FH³/(3EI). An independent 1 mrad joint rotation would add approximately H/1000 mm of movement. Neither term predicts the full frame. Measure connector compliance, slip, foot loads and twist on a restrained fixture. Recheck the plywood and four washer stacks independently of the earlier aluminium table. No allowable load follows from this screen.

## Native MR-0011 and MR-0012 export

SolidWorks assembly (local native file) · [Native export](../cad/exports/step/RATRACK-MR-0012-NATIVE.step)

The 580 x 580 x 16U comparison uses the linked MR-1300 frame and concealed screws with native stock extrusions, two-piece rail envelopes, revised feet and top. SolidWorks 2026 SP0.0 reported 246 active components, 16 constrained frame bolts, no missing or external active references and zero interference hits. Open CASCADE checked 252 valid solids, 192 square openings, foot and support positions and no volumetric hits. Components and solids differ because the weldment has multiple bodies and some components are assemblies.

The earlier MR-0011 STEP remains the comparison before the foot correction. MR-0012 uses 40 mm L-shaped clearance models with 6 mm legs for all 16 angles. They omit ribs, holes and hardware. Check the actual H208WS40 set and driver path. The earlier MR-0008 screw trial is separate. Thread geometry, nut retention and locking are simplified. Additional placements are fixed after generation. Neither the commercial rail hole pattern nor adjustment under load has been validated.

## 600 mm open core for first fitment

[Download the 16U, 600 x 580 STEP](../cad/exports/step/RATRACK-MR-1410-16-600-580.step)

See the later [Penn Elcom comparison](#mr-1413---catalog-spacer-stack) for the revised rail geometry.

Only the 600 mm outer structural width is the accepted target. Height 16U and depth 580 are comparison assumptions. SolidWorks reports 149 active components, all 16 blind bolts constrained, no missing or external components and zero interference hits. The reimported STEP has 159 valid solids and 192 square openings. The linked frame is paired with generated fixed-position stock parts. This file excludes the enclosure and cooling system.

The 13 mm offset and 26 mm shank are fit envelopes. Check the real fastener length, spacer stack, thread engagement, tool access and slip before ordering. Parts and dimensions here are preliminary. Do not load equipment based on the CAD result.

## 600 mm spacer and fastener comparison

[MR-1411 open-core STEP](../cad/exports/step/RATRACK-MR-1411-STOCK.step) replaces the 12 nominal 13 mm sleeves of MR-1410-16-600-580 with 12 each of the 3 and 10 mm lengths in the [AGBOX aluminium sleeve series](https://agbox.online/Distanzhuelsen/Aluminium/Distanzhuelse-15x65x10-Aluminium). Both have 15 mm outside and 6.5 mm inside diameters. Use the 10 mm sleeve on the profile side. The [M6 x 25 ISO 4762 example](https://shop.schreinersache.de/schrauben/zylinderschr-mi-6kt-iso-4762-129-m-6-x-252) replaces the nominal 26 mm shank. No strength class is released.

Nominal axial stack from the head seat is 2 mm return + 3 + 10 mm sleeves + 4 mm lip + 5 mm nut = 24 mm. This leaves 1 mm nominal projection. Check tolerances, thread runout, bearing across the slot, screw bottoming, rotation and slip under eccentric load. The [generator](../cad/tools/stock_spacers.py) checks for exactly 12 replaced stacks, 171 valid solids after reimport and no volumetric overlap. This follow-up STEP is independent of the earlier native snapshots.

## Size regression - generated open frames

| Physical U | Outer width x depth | Square holes | STEP |
|---:|---|---:|---|
| 8 | 580 x 450 | 96 | [Compact](../cad/exports/step/RATRACK-MR-1410-8-580-450.step) |
| 12 | 580 x 580 | 144 | [Standard](../cad/exports/step/RATRACK-MR-1410-12-580-580.step) |
| 16 | 580 x 580 | 192 | [Earlier width](../cad/exports/step/RATRACK-MR-1410-16-580-580.step) |
| 16 | 600 x 580 | 192 | [Target width](../cad/exports/step/RATRACK-MR-1410-16-600-580.step) |
| 16 | 600 x 800 | 192 | [Extended](../cad/exports/step/RATRACK-MR-1410-16-600-800.step) |

All five SolidWorks rebuilds returned 149 active components, 16 constrained blind bolts and zero hits. The [independent check](../cad/tools/check_stock.py) found 159 valid solids per file, verified the rail pattern, crossmembers, pads and table and found no volumetric interference. The 8U upper angles face upward to clear the middle supports. The native enclosed assembly also passed a separate reopen and audit. All rail shapes here are provisional and unsuitable for procurement.

## MR-1412 - 600 mm native Penn Elcom trial

SolidWorks assembly (local native file) · [STEP](../cad/exports/step/RATRACK-MR-1412-PENN.step). Open the independent 600 mm master (local native file) first. Do not mix it with the original 580 mm master. The new core retains its own linked weldment and the 16 constrained concealed screws. Reopening in SolidWorks 2026 SP0.0 gave 161 active components, all resolved inside the checkout and zero interference hits. The open 16U core uses 580 mm depth as a trial.

The [R0863/2MM-16 listing](https://www.penn-elcom.com/16u-rack-strip-with-square-holes-2mm-thick-r0863-2mm-16) gives 714.4 mm length and 2 mm material. See the [R0863 drawing, printed page 41](https://www.winstoncases.ie/wp-content/uploads/2021/04/19-Inch-Rack-Catalogue-V3-Penn-Elcom-Web.pdf#page=43). The study interprets the 12 mm datum from the bend side of the 19 mm face. This leaves 7 mm inward, 451.1 mm clear and 0.55 mm per side before the 450 mm project threshold. Verify the actual handed section, bends, clip clearance and tolerances on a sample. The 32.5 mm returns use 5 mm holes at 16.5 mm depth and 44.45 mm pitch. With Z 88.4 at the lower end, holes 2, 8 and 15 set support centres at 156.68, 423.38 and 734.53 mm. The model splits each bent rail into two extrusions. Order four complete rails only after verification.

The mounting study uses a 3 mm head seat, 2 mm return, 15.45 mm gap, 4 mm lip and 5 mm M4 nut. A nominal M4 x 30 projects 0.55 mm. Confirm thread engagement, actual nut shape, seating, bending and eccentric load before use. The L-shaped 40 mm angle models still exclude their fasteners and ribs. This is a geometric fit study only.

## MR-1413 - Catalog spacer stack

[Open core STEP](../cad/exports/step/RATRACK-MR-1413-STOCK.step) · Native reference with combined spacer (local native file)

![600 mm open core rendered from MR-1413](views/prototype.png)

At each of the 12 connections, the STEP replaces the 15.45 mm spacer envelope with a 15 mm aluminium sleeve (12 OD, 4.3 ID) from the [AGBOX size table](https://agbox.online/Distanzhuelsen/Aluminium/Distanzhuelse-15x65x10-Aluminium) plus 5 x 10 mm shims of 0.20 and 0.25 mm ([Maedler 624 305 102 and 624 305 103](https://smarthost.maedler.de/datenblaetter/K43_496.pdf#page=1)). Place both shims against the rail. The 3 mm head seat remains a nominal envelope. Check the [M4 nut candidate](https://www.myaluprofil.de/Nutenstein-M4-rostfrei-Nut-8-I-Typ.html) against the actual slot. Verify shim seating, available bearing width, eccentric bending, retention and repeatable positioning with a sample.

Run `python cad/tools/check_penn.py` from the root to rebuild this STEP. The independent audit checks all 192 square openings, 64 side bores and the 12 screw locations. An earlier unmirrored rear return left a 0.5 mm axis error despite zero clashes. The corrected rear axes are at Y 595.5. MR-1412 has 171 valid solids and MR-1413 has 195. The four front/rear station pairs 180/610, 220/610, 220/570 and 180/570 passed discrete volumetric checks. This does not prove continuous travel or tool access.

### Before prototype assembly

1. Measure the actual rail section, end offset, cage and slide fit. Check the 451.1 mm opening with the actual fastener stacks.
2. Fit the profile sample, angle ribs and fasteners. Confirm driver paths and M8 foot clearance before ordering all profiles.
3. Recheck squareness, slip and twist on the restrained full-size frame using the [validation plan](validation.md). No load or manufacturing release is implied.
