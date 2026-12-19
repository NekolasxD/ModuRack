# MR-1422 | Blind joint core

> Current prototype: [MR-1434 cut plan and fit checks](refined-core.md). Use 730 mm posts. Earlier dimensions remain revision-specific.

[Full STEP](../cad/exports/step/RATRACK-MR-1422-BLIND-CORE.step) | [Transverse joint STEP](../cad/exports/step/RATRACK-MR-1421-BLIND.step) | [Frame kit and supplier checks](frame-kit.md) | [Mounting and test procedure](full-core.md)

![Front lower corner with concealed bolts highlighted in red](views/blind-joint.png)

The preferred joint uses tapped member ends and perpendicular key access, following the [Voron assembly principle](https://docs.vorondesign.com/build/mechanical/). Keep the metal angles to control rotation with the panels removed. Trial the actual slot and bolt before releasing the order.

## One repeatable transverse assembly

MR-1421 is a 600 beam with four mated DIN 7984 M8 x 25 screws. Use it four times, reversing the tool sides at the top and rear. The 600 x 580 x 791.2 frame, four 16U rails, 460 plane spacing, 451.1 nominal opening and 15.45 rail spacer stacks remain unchanged from MR-1420.

|Members|End operation|Key access|
|---|---|---|
|4 transverse, 600|Leave core plain|Two orthogonal axes 20 from each end, centred on faces|
|4 posts, 711.2|M8 both ends|None|
|4 depth beams, 500|M8 both ends|None|
|6 rail supports, 500|Plain|None|

Use the [supplier-neutral BOM](../cad/preparation/MR-1422.csv), [interface checks](frame-interface.md) and [workshop sheets](../cad/exports/pdf/MR-1422-cut-drill.pdf). Sixteen tapped ends and sixteen key accesses total. No thread-forming kits in this variant. The 7 diameter and 28 deep access cuts are study dimensions. Do not drill until the supplier section, tool, thread depth and sample fit are confirmed.

## Why the seating plane changed

The [Motedis 40x40L I8](https://www.motedis.com/de/Aluprofil-40x40L-I-Typ-Nut-8) STEP shows a 4.5 deep lip. A 13 diameter, 5 high head at 4 depth intersected the lip by 14.07 mm3. At 4.5 depth the nominal overlap is zero, with about 17.54 mm2 of bearing estimated by a 0.001 slice. Deeper placement can clear the lip but leaves a gap. A centred 8 shank clears nominally with zero lateral allowance. An 8.1 probe intersects. Check real threads, burrs, root fillet and driver engagement.

The screw projects 25 - 4.5 = 20.5 into the receiving member. Specify usable M8 thread beyond this projection with sufficient allowance for runout and tolerances. The purchased blank has a 6.8 core in the supplier model. The receiving CAD bores represent nominal thread clearance. The four foot nut placeholders move 0.5 inward, leaving 0.5 nominal stem projection. Verify nut shape, locknut seating and levelling travel.

## Assembly trial

1. Use one final transverse member, one depth beam and one post. Confirm both head seats on a matching section before tapping and drilling the full set.
2. Start the low heads in the tapped ends. Leave room for the lips. Slide into the open ends of the transverse slots before closing the frame. Check for trapped nuts and access from both outer faces.
3. Align the axes with the key openings. Check the straight 5 across-flats key reaches both sockets, then square the corner on a flat surface. Check seating and rotation at the supplier-approved tightening condition. Stop on binding, bottoming or visible lip damage.
4. Repeat for the frame. Compare diagonals before and after bracing. Fit the feet and check the remaining thread engagement before levelling. No payload qualification follows from these checks.

## Reproduction and limits

From a clean native study with MR-1420 dependencies run stock-blind, stock-blind-check, stock-joints and stock-joints-check. The generator verifies the 600 master size and derives post and depth cuts from its frame at build time. Regenerate after edits. The slot outline is simplified, the vendor STEP remains private and the 4.5 seat applies to the transverse members only.

Run `python cad/tools/check_blind.py` from the root. The reopened assembly has 178 active instances including subassemblies, all 16 screws constrained, zero missing or outside references and zero detected solid interferences. STEP contains 174 valid solids. All 16 straight shaft paths passed, all oversized controls were blocked. Tool handles, assembly motion, real threads, contact stress and capacity remain unverified.

![Full MR-1422 core rendered from STEP](views/blind-core.png)
