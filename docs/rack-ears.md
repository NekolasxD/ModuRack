# Commercial rack ears and slides

[MR-1429 assembly STEP](../cad/exports/step/RATRACK-MR-1429-EARS.step) | [2U study](../cad/exports/step/RATRACK-MR-1427-2U-2504.step) | [4U study](../cad/exports/step/RATRACK-MR-1428-4U-4508.step) | [Baseline body tests](whole-core.md)

![Simplified mounting studies in the 600 x 580 x 800 frame](views/rack-ears.png)

No verified complete manufacturer or community 3D model with mounting details was located for the six baseline devices. The four chassis ZIPs contained JPGs only. These original studies use solid body bounds and simplified ears. They exclude internals, handles, side holes, stops and clip geometry. Do not use them to drill a chassis. Supplier drawings take priority over rounded catalogue envelopes for this comparison. The earlier MR-1424 study remains reproducible.

|Chassis|Technical drawing|Slide implications|
|---|---|---|
|[IPC 2U-20240](https://www.inter-tech.de/productdetails/2U-20240_EN.html)|[433 body, 482 front](https://www.inter-tech.de/files/images/ipc/88887103/T-2U-20240.pdf)|455 and 650 screwless options listed. The 455 requires at least 500 spacing.|
|[IPC 2U-2504](https://www.inter-tech.de/productdetails-144/2U-2504_EN.html)|[428 x 480 x 88.8](https://www.inter-tech.de/files/images/ipc/88887334/T_88887334.pdf)|20 inch listed. Confirm front slot pitch.|
|[IPC 4U-4508](https://www.inter-tech.de/productdetails/4U-4508_EN.html)|[428 x 480 x 177.6](https://www.inter-tech.de/files/images/ipc/88887336/T_88887336.pdf)|20 inch listed. First physical trial candidate.|
|[IPC 4U-4129L](https://www.inter-tech.de/productdetails/4U_4129L_EN.html)|[Dimensioned side pattern](https://www.inter-tech.de/files/images/ipc/88887007/T-4U-4129L.pdf)|[26 inch](https://www.inter-tech.de/productdetails/IPC_26TELESKOPSCHIENENSATZ_EN.html) starts at 580 mounting depth. Reserve for Deep.|

## What the fit test establishes

The two 428 bodies have 479.6 wide faces and 462.6 horizontal slot spacing. At rack axes 465.1 the screw axis lies 1.25 outward per side. The drawings do not specify every ear dimension. For sensitivity testing only, the projected slots are approximated as 10 x 7 with vertical pitch 57.2 for 2U and 101.6 for 4U. The 2 mm face thickness and rearward depth datum are provisional. Confirm actual slots, vertical phase, face offset and clip clearance before purchase.

At U6 and U9 the bodies clear the frame. On the centred 4U study, M6 cylindrical probes pass both slots per side at offsets 38.1 and 139.7. On the centred 2U projection none pass. This is a measurement request, not a conclusion that the product is incompatible. The two revised heights leave 0.1 and 0.2 respectively within their nominal pitches.

For the [IPC 20](https://www.inter-tech.de/produktdetails-5/20_TELESKOPSCHIENENSATZ.html), 460 is within the stated range. The 451.1 opening leaves 11.55 per side beside a 428 body. Constant 10 sections clear by 1.55 per side. The [drawing](https://www.inter-tech.de/files/images/ipc/88887204/T-Teleskopschienen_20_Zoll_10mm.pdf) sections 11.6 and 13 would interfere by 0.05 and 1.45 if present continuously across both planes. The vendor listing does not resolve actual bracket geometry or which parts traverse the opening. Obtain mounting offsets, thread and side hole coordinates, member release sequence and per-plane section measurements before releasing the kit.

Build stock-cases then stock-cases-check with MR-1423 present. The private assembly adds construction geometry for the 13 section. After reopening, 181 active instances had no missing references or physical body collisions. Run `python cad/tools/check_ears.py` to check the 176 STEP solids, M6 probes and conditional slide sections separately.
