# MR-1419 | Frame kit study

> Current prototype: [MR-1434 cut plan and fit checks](refined-core.md). Use 730 mm posts. Earlier dimensions remain revision-specific.

Use the [Voron sourcing approach](https://docs.vorondesign.com/sourcing.html) and [assembly guidance](https://docs.vorondesign.com/build/mechanical/). Keep a count of **prepared members** separate from raw lengths. Match the exact slot and fasteners to the chosen supplier. Assemble on a flat reference and measure both diagonals before tightening. Blind joints can rotate. Retain metallic angles and check racking with all optional panels removed. Voron printer hardware dimensions and load limits do not transfer to this frame.

## Supplier selection

No complete prepared 16U kit was confirmed. Start with standard packs where they supply usable finished lengths. Do not count two 500 cuts from a 1000 bar without allowing for kerf. For the six plain supports seek finished 500 stock first. Use the same section for all members unless the joints are checked again.

|Qty|Finished member in mm|Preparation|
|---|---|---|
|6|500 support|Square ends, no tap|
|4|500 depth|M8 each end|
|4|711.2 post|M8 each end, confirm decimal length acceptance|
|4|600 transverse|No tap, four driver accesses per member|

The [Motedis I8 light](https://www.motedis.com/de/Aluprofil-40x40L-I-Typ-Nut-8) baseline offers maker packs, cutting and M8 tapping. The [H1084040L alternative](https://www.myaluprofil.de/aluminiumprofil-40x40-leicht-nut-8-i-typ.html) lists M8/M8 at EUR 4 per member (EUR 32 for eight), separate cut and tolerance options. Its drawing gives 40 square, R4, 8 opening, 15.5 internal span and 6.8 core. Confirm usable thread depth, custom cut tolerance and driver bores. Do not transfer Motedis geometry or pricing to this alternative. No purchase code for a fully predrilled set was verified.

[H208NSMS4](https://www.myaluprofil.de/Nutenstein-mit-Steg-Nut-8-M4-I-Typ.html) and [H208NSMS8](https://www.myaluprofil.de/Nutenstein-mit-Steg-Nut-8-M8-I-Typ.html) are roll-in candidates with ball retention. Both drawings give 23 length, 12.8 width, 8 key, 7.5 body height and 9.3 overall including ball. Ball-to-thread pitch is 10.5 and 10 respectively. The exact thread-to-end distance and ball compression need checking. Trial insertion after closure and preload where access is obstructed. The [H208WS40 set](https://www.myaluprofil.de/Winkelsatz-40x40-ZN-Nut-8-I-Typ.html) is listed for 40 pitch I8. Its 40 envelope and 8.5 hole alone do not qualify the screws or internal ribs. The smaller rear angle remains a separate cross-series test.

## Driver and joint checks

On each transverse member the tool axes are 20 from each end at mid-face, in two perpendicular directions. The lower and upper beams are approached from below and above, the front and rear beams from outside. Locate before fitting feet or accessories. The [DIN 7984 M8](https://www.birkhofer-shop.com/WebRoot/Sage/Shops/BirkhoferVerbindungselemente/MediaGallery/TechData/DIN_7984.pdf) 5 across-flats key needs a 5.774 rotating diameter. All 16 straight shaft paths through the 7 study holes reach the head in MR-1417. All 16 diameter 8 controls fail. This excludes handles and socket engagement. Do not drill until the supplier section is locked.

Run stock-kit and stock-kit-check in SolidWorks. MR-1419 adds 16 construction axes and 16 conservative nut reserves to MR-1417. The 46 long reserves allow a full nut length either way from the screw. They reuse the provisional 4 lip datum. Existing nut solids are placeholders. STEP geometry is unchanged.

Run `python cad/tools/check_frame_kit.py` from the root. Optionally append the private P40L_N8_I.stp path from the [supplier archive](https://www.motedis.com/shop/products_files/40x40L%20I-Type%20slot%208.zip). Keep manufacturer CAD local.

**Motedis hold.** In the 300 long manufacturer STEP the nominal 13 x 5 head centred in the slot overlaps by 14.07 mm3 at the old 4 deep seating plane. Depths 4.5, 5 and 6 clear the solid, and 6.5 clashes again. Clearance is insufficient evidence of proper bearing. Check the actual fillet and flat seat, low-head edges, insertion, thread engagement and tightening. Rectangular nut bounds intersect the curved slot. Obtain the actual relieved nut shape before approval.

The 8 throat flares to 11 at the face. A centred 12 OD sleeve has about 3.58 mm2 of flat support, versus 18.37 at 14 and 40.98 at 16. These estimates use a 0.001 deep face slice. They exclude finish, tolerances and elastic deformation. Reject the previous 12 OD assumption for purchasing pending a bearing review.

## MR-1420 | Wider rail support seat

[Study STEP](../cad/exports/step/RATRACK-MR-1420-SEAT.step) | [Apply these changes once to core.csv](../cad/preparation/seat-changes.csv)

Retain the compact rear angle trial. For each of the 12 rail joints place the 0.20 and 0.25 shims, a [1 mm DIN 988 shim](https://www.maedler.de/article/624305106) and a [14 long steel spacer with 16 OD and 4.3 bore](https://accu-components.com/de/zylindrische-abstandshalter/1038153-HPS-16-4-3-14-EN1A) between rail and profile, in that order. The broad end must contact the slot face. Total nominal length remains 15.45. Keep the 3 mm head seat on the opposite side. Confirm pack minimum, corrosion protection, shim concentricity and compression before ordering.

Run stock-wide then stock-wide-check in SolidWorks and `python cad/tools/check_wide.py` from the root. The assembly reopened with 164 instances. The STEP contains 174 valid solids including 150 unchanged fingerprints. Only the rail support seat changed from MR-1417. The blind joints, simplified slots and nut placeholders still require the checks above. No strength or ordering release.

## Joint sample before committing to a frame

Use one actual 500 support and one 600 member as reusable slot samples. Try the roll-in nuts and wide seat, check rocking and bottoming, and verify that the shim stack sits flat. Compare one matching tapped depth member and low-head bolt against the actual slot section before ordering access drilling. Check alignment with both orthogonal tools at the same corner. Have the supplier confirm the head bearing and fastening method.

If the blind seat fails, [H208GFVS](https://www.myaluprofil.de/Gewinde-Formverbindersatz-Nut-8-I-Typ.html) is a separate slot connector candidate at EUR 2.15 including 19% VAT per set on 2026-12-16. The supplier specifies T50 installation into the slot with cutting oil and excludes Eco and 30 pitch profiles. It forms a thread in the slot. Trial it on an offcut before using finished stock. Confirm quantity per joint, insertion direction and conflicts with angle nuts. Do not mix this option into the blind-joint BOM or assume the same load rating.
