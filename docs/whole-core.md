# MR-1423 | 16U prototype with whole-millimetre cuts

[Core STEP](../cad/exports/step/RATRACK-MR-1423-CORE.step) | [Workshop PDF](../cad/exports/pdf/MR-1423-cut-drill.pdf) | [BOM](../cad/preparation/MR-1423.csv) | [Section checks](frame-interface.md)

![MR-1423 frame from STEP](views/whole-core.png)

For 730 mm posts use [MR-1434](refined-core.md). This earlier prototype is 600 x 580 x 800 mm (W x D x H without feet). [Deep is a separate backlog item](ENGINEERING_ISSUES.md#p3--deep-variant).

[Printable end-stop guides](drill-guides.md) | [Ear and slide checks](rack-ears.md)

## Fabrication rule

Use whole millimetres for new cut lengths, layout marks and freely selectable dimensions across the project. Preserve standard pitch, actual hardware sizes, threads, fit tolerances and calculated clearances. Round only after reserving the required space. Historical studies retain their original dimensions and results. MR-1423 is retained for comparison. The previous MR-1422 cut plan is superseded.

|Mark|Count x finished length (mm)|Preparation|
|---|---|---|
|Q|4 x 600|Four driver holes each, axes 20 from each end on two adjacent faces|
|P|4 x 720|M8 both ends|
|D|4 x 500|M8 both ends|
|S|6 x 500|Plain|

Total 10,280 mm before kerf and trim. The 600 wide, 580 deep frame is now 800 high. Floor to top is 859.6 at the modelled foot setting. The two 40 beams and 720 posts replace the 791.2 frame height. A 711 post would be shorter than the 711.2 pitch span. Even 712 is shorter than the purchased 714.4 rail. Choosing 720 leaves 2.8 at each end with the rail centred. Use a centred rail or a common gauge to set the bank from its factory holes. Do not round individual hole positions.

With the previous floor datum, beam inner faces are Z90 and 810. The rails run from 92.8 to 807.2. U1 begins at 94.4. Side fasteners centre at 161.08, 427.78 and 738.93. All rail hardware moved up 4.4. The upper beams and upper rear corners moved up 8.8. The 465.1 axes, 451.1 nominal opening, 44.45 pitch, 15.45 spacer stack and 460 mounting depth are unchanged. Recheck future panels and door interfaces against the new frame. The old enclosure has not been rebuilt.

Keep the [blind joint sample checks](blind-core.md#assembly-trial) before batch cutting or drilling. The small rear angles, nut bodies and slot contact still need physical verification.

## MR-1424 | Commercial body checks

![Six catalogue body envelopes on the MR-1423 STEP, deepest case in red](views/commercial-fit.png)

Bottom to top in the image. Dimensions are width x depth x height in mm. Inter-Tech figures use the **cage** column. Rack ears and handles can extend beyond those dimensions.

|ID|Manufacturer reference|U start|Body|Rear space after 90 service|
|---|---|---|---|---|
|A|[TP-Link TL-SG1024](https://www.tp-link.com/us/business-networking/unmanaged-switch/tl-sg1024/)|1|440 x 180 x 44|316|
|B|[MikroTik CRS326-24S+2Q+RM](https://cdn.mikrotik.com/web-assets/product_files/CRS326-24Splus2QplusRM_250749.pdf#page=2)|2|443 x 200 x 44|296|
|C|[Inter-Tech IPC 2U-20240](https://www.inter-tech.de/files/images/ipc/88887103/D-IPC-20240-e.pdf#page=2)|3|433 x 400 x 89|96|
|D|[Inter-Tech IPC 2U-2504](https://www.inter-tech.de/files/images/ipc/88887334/2U-2504-e.pdf#page=2)|6|430 x 480 x 89|16|
|E|[Inter-Tech IPC 4U-4508](https://www.inter-tech.de/files/images/ipc/88887336/4U-4508-e.pdf#page=2)|9|430 x 480 x 178|16|
|F|[Inter-Tech IPC 4U-4129L](https://www.inter-tech.de/files/images/ipc/88887007/D-IPC-4129L-e.pdf#page=2)|13|430 x 635 x 178|-139|

All six centred body envelopes cleared the bare core in 16 placements including both end positions, with and without 1 mm lateral allowance per side. The tightest padded entry margin is 6.1 total. Probes at 450 and 452 confirm the opening threshold. No bracket, retention, rear support, weight, slide, faceplate or full product approval follows from a body sweep.

- Measure depth from Y160 to the proposed skin at Y746. The red 635 body projects 49 beyond the skin before cabling. At 480 depth the 90 service scenario leaves only 16. Confirm the true mounting datum and plugs.
- Published heights 89 and 178 exceed two and four pitches by 0.1 and 0.2 respectively. In the illustrated stack E and F overlap vertically by 0.2. Confirm actual body and ear heights before adjacent installation. These are catalogue bounds, not a measured collision between products.

## Reproduction

Build stock-whole and stock-whole-check after MR-1422, then stock-fit and stock-fit-check with [cases.csv](../cad/preparation/cases.csv). The new native configuration is generated from the prior assembly at build time. Rebuild the generated variant after parameter changes. MR-1424 contains six named construction sketches with no new physical parts. Its frame STEP is MR-1423. Both reopened with 178 active instances, 16 constrained bolts and no missing or outside references or detected hardware clashes.

Run `python cad/tools/check_cases.py` from the root for independent STEP geometry, driver and BOM checks plus the [insertion results](../cad/preparation/case-fit.csv). Use `python cad/tools/workshop.py` for the current cut plan and `python cad/tools/render_studies.py` to regenerate views.
