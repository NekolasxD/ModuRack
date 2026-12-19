# Full-size 16U prototype | MR-1415

> Current prototype: [MR-1434 cut plan and fit checks](refined-core.md). Use 730 mm posts. Earlier dimensions remain revision-specific.

[Core STEP](../cad/exports/step/RATRACK-MR-1415-CORE.step) | [460 mm trial](../cad/exports/step/RATRACK-MR-1416-SLIDE.step) | [Rail STEP](../cad/exports/step/RATRACK-MR-1414-R0863.step) | [Dimensioned sheets](../cad/exports/pdf/RATRACK-MR-1415-study.pdf) | [Cut list and BOM](../cad/preparation/core.csv) | [Slide studies](slides.md)

![Bare structural core from the MR-1415 STEP export](views/bare-core.png)

**Purchase hold.** Build the full core after sample checks. The archived 580 mm wide studies and MR-0011 remain comparisons. The demonstration fixture is optional. No decorative panels carry load.

## Datums and limitations

All dimensions in mm. X is centred across the frame. Y increases towards the rear. Z90 starts U1. The native MR-1412 master drives the 600 wide reference. The frame occupies Y100 to 680 and Z50 to 841.2. Floor Z -9.6 gives 850.8 overall. Frame height is 711.2 + 80. Check foot travel. The candidate closed depth is 750 including front 100 and rear 70. Keep these projections separate from connectors and external cables.

The two 40 posts leave 520. Hold the 465.1 hole centres, 482.6 face and 44.45 pitch fixed. Confirm the applicable IEC 60297 and EIA-310 editions before freezing the interface. Use the [prior interface study](rail-packaging.md) for context only.

MR-1414 is an independent reconstruction of [R0863/2MM-16](https://www.penn-elcom.com/de/16u-rackstreifen-mit-quadratischen-lochern-2-mm-dick-r0863-2-mm-16) using [catalogue PDF page 43](https://www.winstoncases.ie/wp-content/uploads/2021/04/19-Inch-Rack-Catalogue-V3-Penn-Elcom-Web.pdf#page=43). A native extruded angle and cuts represent 2 steel, 19 across the face and 32.5 deep. Measure inside radius, bend setback, coating and section tolerances before sheet-metal detailing. Only 16U is modelled. No cutting or extra rail drilling.

- Inward reach 19 - 12 = 7. Nominal opening 465.1 - 14 = **451.1**. The 450 screen allows only 0.55 per edge. A 9.5 square leaves 2.25 to the free edge. Trial the cage clip and driver. Earlier 440.2, 451 and 454 screens used different sections.
- Length 714.4 spans Z88.4 to 802.8. Both 1.6 overhangs clear the beams laterally in the model. Check future floor, roof and intake lips. Square centres from the bottom are 7.95, 23.825 and 39.70 plus 44.45 per U. Last offset 7.95.
- Return holes diameter 5 at depth 16.5, first 23.83, last 23.82 from the respective ends. Use holes 2, 8 and 15 at Z156.68, 423.38 and 734.53. Reversing the rounded chain can shift centres 0.01. Align all four faces to one U gauge.
- Rail outside X magnitude 244.55 leaves 15.45 to the slot face. Stack from the inside in this order: M4 x 30, 3 seat, 2 rail, 0.20 and 0.25 shims, 15 sleeve, slot nut. Nominal penetration beyond profile face 9.55. Confirm slot depth, head seating, bearing and bottoming before tightening. The simplified angle models omit ribs and kit fixings.

## What fits

The [width table](../cad/preparation/prototype-fit.csv) budgets 1 per side for screening only. Between the mounting faces reserve 480 with 20 per side. Twelve fastener stacks intrude at Y176.5 and 605.5 in MR-1416. Heads limit centred width there to **471.1**. The return flanges alone leave 485.1. The front opening and these local widths apply at different stations.

**Rear angle restriction.** The four 40 angles occupy Y640 to 680, Z90 to 130 and 761.2 to 801.2. They leave just **440** across U1 and U16. At front Y160 a 500 body extends 20 into that zone. Exact solid intersections confirm bare 442.4 and 445 bodies hit both sides there. Even 440 has zero nominal side margin. With 1 per side limit the body to 438 there, keep depth below 480 allowing tolerance, or move to U2 through U15. Include brackets and plugs separately. Preserve the braces pending a stiffness review. Fourteen interior positions remain candidates before front modules.

MR-1415 uses 180/610 (430). MR-1416 uses 160/620 (460). Other discrete clear frame settings are 160/560, 160/600, 150/620 and 220/620. These support a provisional 400 to 470 study range. Check each driver path before claiming continuous adjustment. At 160 a 500 body leaves 86 to a proposed rear skin at 746. A 90 service loop fails by 4. A 550 body leaves 36. With the same 60 end reserves, separation equals frame depth minus 120. A 630 frame gives 510 and an 800 enclosure. Reaching 670 would need 790 structural depth under those assumptions. Retain 580 for now.

## MR-1417 | Rear clearance alternative

[Compact rear STEP](../cad/exports/step/RATRACK-MR-1417-COMPACT.step) uses the 460 setting. Only the four rear angle bodies change. Keep the 12 support angles. Substitute four [BSO WAD-Set 3/30](https://www.bso-aluminiumprofile.de/zubehoer/winkel-und-laschen/nut-8-raster-30/winkel-set-nut-8-30x30.html) as candidates in place of four H208WS40 sets. Each listed set includes two M6 x 14 button screws, two washers, two nuts and a cap. No guest price was visible on 2026-12-16. The revised priced subtotal would be EUR 262.58 plus four new sets and the existing unpriced items.

The [drawing](https://www.bso-aluminiumprofile.de/media/pdf/16/aa/2c/winkel-nut-8-30x30.pdf) gives a 29 x 29 x 29 zinc angle. Model the entire bounding box centred on the Y660 slot without the optional cap. This deliberately fills the inside of the angle. Do not use the blocks for mass or stress. Check key geometry, fastener projections and M6 engagement separately. Raster 30 and an 8 mm slot alone do not qualify this kit for the 40 series. Require a supplier section match and joint trial before changing the baseline.

The rear width becomes 520 - 2 x 29 = **462 mm**. The limiting bare-body entry remains 451.1. At 445 plus 2 allowance the 500 deep probe clears both end positions with 4.1 total entry margin and 15 at the rear. The 450 probe still fails the adjusted entry test. Do not apply these results to protruding hardware. The 480 reserve still narrows by 9 per side at the rear corners beyond the rear plane.

SolidWorks modes stock-compact and stock-compact-check build and reopen the variant. Run `python cad/tools/check_compact.py` for the STEP comparison, 158 unchanged solid bounds and vertex sets, four changed angle bounds and 2,320 axial screens. Compare the restrained unloaded lateral deflection and residual joint movement with the original 40 angles before selection.

## Purchasing and preparation

Read the [supplier section and driver checks](frame-kit.md) before using the cut list. The original sleeve and blind joint are on hold.

See [quantities, sizes and supplier references](../cad/preparation/core.csv). Prices checked 2026-12-16 in EUR. A and B use 10.2448 m net. Proportional profile pricing gives 175.90, 16 angle sets 53.60, four rails 34.52, loose nuts 4.80 and bolts 7.16. **Priced subtotal 275.98** before pack rounding. For example buying 100 concealed bolts adds 16.77 over proportional cost. Add feet, washers, seats, sleeves, shims, any missing kit hardware, machining, waste, freight and destination tax differences. No reliable landed total or shipping quote yet. B-test covers one face only. Add matching washers. C is optional and excluded, as are enclosure, doors, cooling, platform, controls and cable accessories.

1. Ask for a section drawing and prepared stock kit first. No complete matching kit confirmed. Reuse one of the four rails, one 500 support, one angle set, one attachment stack and one [S1172](https://www.penn-elcom.com/de/m6-kafigmutter-fur-2-mm-dicke-rackschienen-s1172) cage with screw for checks. Penn lists the 2 mm family. Check retention and the small free-edge ligament. Do not buy the balance yet.
2. Match actual I8 lip, bore, alloy and thread depth across suppliers. Check roll-in or drop-in alternatives on the sample before substituting. Assume end insertion and preload nuts including reserves where access closes. Confirm two screws and two matching nuts per angle or add 32 of each after checking the set. Supplier CAD remains unverified unless indicated.
3. Request 4 x 600 transverse members with two tool axes at each end, centres 20 from ends. Confirm orientation, diameter, head path and access on a joint sample before releasing 16 bores. Tap both ends of four 500 depth members and four 711.2 posts M8 only after verifying the core. Six other 500 supports need square cuts. Prefer factory prep. The baseline uses no bespoke metal plates.
4. Confirm the final height with feet and the required body plus cable depth before cutting. Verify the proposed 580 structural depth with the selected slide and power connectors.

## Assembly and anonymous test record

Record date, revision, instrument, nominal, measured min/max, deviation, pass/hold and corrective action for each row. Use only anonymous dimensions in shared results. No equipment identifiers or unreviewed photos.

|Stage|Procedure|Measured / disposition|
|---|---|---|
|Incoming|Check section, threads, clip, hole pitch, ends, radius and sleeve stack against the sheets. Trial the slot and angled tool approach.|Pending|
|Frame|Preload nuts, assemble lower rectangle, posts and upper beams loosely. Fit rear braces and feet. Level and square both diagonals in each plane. Tighten to supplier specifications. Verify seating, floor contact and unloaded lateral movement with restraint.|Pending|
|Mounts|Fit three supports per side with metal angles. Install all four rails loosely. Set parallel planes and check 465.1, opening, pitch and depth at top, centre and bottom. Check access and repeat after tightening.|Pending|
|Fit|Use a supported empty body. Check face screws, adjacent positions, rear support, insertion, removal, cables and plugs. Start centrally. Stop before contact at the ends.|Pending|
|Optional slides|Restrain against tipping first. Check both bracket sets and chassis fixings. Cycle unloaded, verify stops and retention, then use an independently supported empty shell. Stop on binding or lift. No heavy extension test.|Pending|

## Preliminary mechanics

Loads pass from face or slide brackets through rails, offset M4 joints, six supports, angles, posts and beams to feet and floor. Confirm eccentric bending, clamping slip and pull-out individually. See [section assumptions](validation.md). For one simply supported H1084040L example with E 69000 N/mm2 and I 92600 mm4, a 392.4 N central point load over 500 gives PL/4 = 49.05 Nm, 10.59 MPa at W 4630 mm3 and PL^3/(48EI) = 0.160 mm. At 720 the deflection becomes 0.478 mm. These properties cannot be transferred to a different extrusion.

For a hypothetical uniform 20 kg, 500 long body extended 495 from Y160, centre Y -85, the moment about the front foot centreline Y120 is 40.2 Nm. A two-plane idealisation at 460 gives rear reaction 196.2 x (250 - 495)/460 = -104.5 N and front 300.7 N combined. Rear retention sees uplift. Uneven sharing can concentrate this load on one side. Verify restraint, actual centre of mass, self-weight, foot reactions, floor unevenness, joint rotation, shear stiffness and torsion before loading. A 1 mrad joint rotation alone corresponds to 0.71 mm across 16U. Dynamic platform cases are separate. No simulation, certification or physical rating supports the 80 kg internal or 50 kg platform targets.

## Reproduction

Run from the root with Python 3.12 and `pip install -r requirements.txt`. Run `python cad/tools/check_prototype.py` then `python cad/tools/core_sweep.py`. The latter tests 1,856 axial bounding sweeps including intentional failures and exact local solid intersections. Run `python cad/tools/render_studies.py` with VTK rendering support for the STEP images and `python cad/tools/prototype_drawing.py` for the schematic sheets. Review metadata before publishing. See [SolidWorks generation](../cad/tools/Stock.cs). Native references stay private. Regenerate construction sketches after dimension changes. STEP omits the slide study sketches.

Use the named TRAVEL-0, TRAVEL-217, TRAVEL-440 and TRAVEL-495 configurations in MR-1416. The default configuration is an overlay. Each named configuration reopened with 152 hardware instances and one active sketch-only reference excluded from the BOM. Run stock-slide-check after stock-slide to verify translation, rebuild, dependencies and physical intersections. The sketch cannot trigger a solid collision.

## After the physical core

1. Preserve Mesh Front, Active Filtered Front and Dual Intake Front. In the dual layout the front and underside feed the shared cold plenum independently. Check at least 12 accessible U with the intended front. Revisit rear doors and split panels, side routing, 0U power, bottom entry, brushes, seals, hinges, castors, anti-tip restraints, optional platform and extra-low-voltage controls. Resolve restraint before extension tests.
2. Before release, investigate trademarks, revision tracking, CHANGELOG and versioned releases. The [licensing review](licensing-review.md) remains open. Proposals only include CERN-OHL-W-2.0 for hardware and CAD, GPL-3.0-only for original scripts, CC BY-SA 4.0 for original documentation and renders, separate branding rules and upstream terms for third-party work. No licence is granted here.
3. After fitment, consider illustrated manuals, MkDocs Material, printable gauges, print recommendations, additional qualified rack sizes and a community modification directory.
