# Recommended Sliding Rail Kits

[Full core](full-core.md) | [Width budgets](../cad/preparation/prototype-fit.csv)

Start with the IPC 20 at 460 mounting depth for a supported empty-shell trial. All six products have **Manufacturer data reviewed** status. None has verified RATRACK bracket geometry or a physical pass. Dimensions in mm. Indicative EUR listings checked 2026-12-16, excluding delivery. Confirm destination VAT and pack size. Ratings are catalogue values only.

|Kit and source|Plane range|Closed / travel|Side requirement|Rating|Price|460 trial|
|---|---|---|---|---|---|---|
|[Inter-Tech 88887204 IPC 20](https://www.inter-tech.de/produktdetails-5/20_TELESKOPSCHIENENSATZ.html)|440-670|500 / 440-495|10 stated, check section|30 kg|[25.85](https://preisvergleich.heise.de/inter-tech-20-teleskopschienen-88887204-a1620236.html)|Candidate|
|[Inter-Tech 88887195 IPC 18](https://www.inter-tech.de/produktdetails-5/18_TELESKOPSCHIENENSATZ.html)|490-600|490 / 350-450|10 stated, section 13.5|30 kg|[25.45](https://geizhals.de/inter-tech-2he-teleskopschienen-fuer-35-45cm-einbautiefen-88887195-a1823600.html)|Too short a rack spacing|
|[Inter-Tech 88887221 2U](https://www.inter-tech.de/produktdetails-5/2U_TELESKOPSCHIENENSATZ_455MM.html)|500-800|455 / 305|12 section, gap unknown|30 kg|[26.94](https://billigxxl.de/produkt/inter-tech-teleskopschienen-fuer-50-80cm-einbautiefen-455mm-2he-88887221)|Requires deeper setting and screwless interface|
|[Hammond RSLIDE16](https://www.hammfg.com/part/RSLIDE16)|355.60-472.44|406.4 / 406.4 series|13 section, check fit|130 lb extended|[81.42](https://eu.mouser.com/de/ProductDetail/Hammond-Manufacturing/RSLIDE16?qs=NeOn4crkEusoPVxm%2F9qucQ%3D%3D)|Depth only, body too wide|
|[Hammond RSLIDE22](https://www.hammfg.com/part/RSLIDE22)|515.62-632.46|558.8 / 558.8 series|Confirm drawing|107 lb extended|[96.77](https://eu.mouser.com/en/c/industrial-automation/enclosures-racks/?m=Hammond&series=RSLIDE)|Depth and width fail|
|[FANTEC 1671 SRC-SR20](https://www.fantec.de/produkte/serverprodukte/zubehoer/produkt/details/artikel/1671_fantec_src_sr20/)|510-860|508 / full, travel unknown|12 section, gap unknown|Unconfirmed|[37.18](https://fantecshop.de/p/fantec-src-sr20)|Too short a rack spacing|

### Inter-Tech

The [20 inch drawing](https://www.inter-tech.de/files/images/ipc/88887204/T-Teleskopschienen_20_Zoll_10mm.pdf) shows staged lengths 500, 717 and 1000 and a 45 high section with 11.6 and 13 dimensions. Stage lengths do not establish usable travel. Resolve the 10 installation figure with the supplier. Allow 49 vertically with brackets for the 20 and 18 and exclude generic 1U use. Verify the K-126L exception separately. The 2U model uses a 40 high section. Confirm pair rating, orientation and permitted extension before any load trial.

MR-1416 uses construction geometry at 0, 217, 440 and 495 travel. The physical STEP represents only the core. At 430 body plus two 10 gaps, 450 nominal leaves 1.1 at entry. The 452 screening budget exceeds entry by 0.9. A 13 section each side gives 458 with allowance. If members detach, check just the moving stack at entry. Do not add free play to achieve the screening budget. Obtain bracket offsets, chassis fixing map, release sequence, stops, cage clip envelope and retention details before building a moving assembly. Check the full cable loop, adjacent ears and future door sweep. No verified 3D kit was available for these studies.

### Hammond and FANTEC

[Hammond series](https://www.hammfg.com/dci/products/accessories/rslide) limits chassis width to 16.64 inches (422.656). All eight 425-450 probes are **Not compatible** with this width limit. The [16 drawing](https://www.hammfg.com/files/parts/pdf/RSLIDE16.pdf) indicates 418 extension. Resolve the difference to the series before using the stop location. The kits are sold in pairs with four brackets. Verify load conditions for the actual pair. Follow [BUL10089](https://www.hammfg.com/files/parts/bulletins/BUL10089.pdf) for separate chassis members and rack brackets, insertion and positive stops. Confirm 10-32 fixings independently of M6 cages. Manufacturer model downloads could not be verified. For FANTEC confirm the two bracketed members, chassis pattern, release and rating on a sample. No 3D fit established.

### Body references

Check dimensions without ears. Examples include [IPC-20240](https://www.inter-tech.de/files/images/ipc/88887103/D-IPC-20240-e.pdf#page=2), [FANTEC SG-220](https://www.fantec.de/fileadmin/downloads/products/server-storagegehaeuse/SG-220/Datenbl%C3%A4tter/SG-220-Datenblatt-DE.pdf#page=2) and [SilverStone RM42-502 product sheet via distributor](https://t-support.gr/image/catalog/pdf/1b4cdb3134c83c7b0dd59de75f029974-RM42-502-ProductSheet-EN.pdf?inline=true#page=1) around 430, [Dell R640 base](https://i.dell.com/sites/csdocuments/Shared-Content_data-Sheets_Documents/en/us/PowerEdge-R640-Technical-Guide.pdf#page=37) at 434 and [Supermicro SC113MTQ-600CB](https://www.supermicro.com/en/products/chassis/1U/113/SC113MTQ-600CB) at 437. Compare the body with installed hardware separately. 425, 440, 442.4, 445 and 450 are additional geometric probes.
