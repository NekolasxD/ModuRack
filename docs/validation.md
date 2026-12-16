# v0.2 | Mechanical core validation

[Interface and insertion results](rail-packaging.md) · [Study BOM](../cad/preparation/braced-bom.csv) · [Issue register](ENGINEERING_ISSUES.md)

**Development calculations and proposed tests only.** No proof load, FEA, rating or physical test. The next purchase decision is a rail sample and a short extrusion coupon. No complete build is required to resolve the first questions.

## Prototype sourcing screen

Supplier examples checked 2026-12-16. Prices are displayed starting prices, subject to quantity and length. Confirm revisions, tax, shipping and machining by quotation. No supplier geometry is redistributed.

| Function | Candidate and gate |
| --- | --- |
| Posts, beams and crossmembers | [Motedis 40×40L I-type slot 8](https://www.motedis.com/en/Profile-40x40L-I-Type-slot-8), four 8 wide, 12 deep slots and M8-capable core. [Price reference](https://www.motedis.com/de/Aluprofile) €14.43/m net. MR-4040-T8-FIT extends to 13 depth. Section and lip fit remain open. |
| Concealed connections | [Motedis T-Matik 40 I-type 8](https://www.motedis.com/de/Artikel-fuer-Interconnections?master_id=1265) from €1.41 net as a separate joint trial. Compare to the [modeled M8×25 low-head](../cad/01_core/LINKED-CORE.md). Do not combine their drill schedules. Verify 13 head entry, bore, lip, thread and driver clearance. |
| Bracing and mounting | [Motedis 40 I8 angle](https://www.motedis.com/de/Winkel-fuer-Aluprofil) from €0.50 net, [stepped M8 I8 nut](https://www.motedis.com/de/Nutenstein-mit-Steg-I-Typ-Nut-8-M8). Verify matching screw length for each grip. Compare MR-1311 3 mm steel gussets, MR-2303 short side plates and MR-2003 full webs. M8×14 and M6×16 clamps are envelopes. Check thread protrusion, torque, edge distances and access. |
| Rails | **[61535B16 rejected for the 450 mm opening](stock-core.md#rail-purchase-hold---adam-hall-61535b16-rejected).** [Adam Hall 4U](https://www.ltt-versand.de/technik/casebau-material/rackschienen/29145/adam-hall-19-parts-61535-b-4-hd-rackschiene-schwarz-4-he) €2.73 and [16U](https://www.ltt-versand.de/technik/casebau-material/rackschienen/28787/adam-hall-19-parts-61535-b-16-hd-rackschiene-schwarz-16-he) €8.51 each incl. tax. Comparison only. Check both drawings separately. [Penn Elcom 4U](https://www.penn-elcom.com/ie/4u-rack-strip-with-square-holes-2mm-thick-r0863-2mm-04) and 16U are alternatives awaiting end and section data. Use the vendor-matched cage and M6 screws with verified grip. |
| Feet | [Motedis series 10 articulated foot parts](https://www.motedis.com/de/FuesseShop/Konfigurator) include M10×80 stems. These exceed the MR-9103 stem envelope. Select a rated short assembly with locknut or redesign the tapped plate. Verify pitch, projection, rating and pad friction before C. |
| Secondary profiles | [B-type 20×20 slot 6](https://www.motedis.com/de/B-Typ-Nut-6/Aluprofile), €3.95/m net as an optional facade trial. Check accessory fit independently of the I8 core. |

## Analytical screen

Equipment transfers through rated slides or shelves into four steel rails, clamps, webs, posts, lower transverse members, foot plates, stems and floor. The optional upper surface bears through collars into upper beams. Joint shear and rear bracing close the lateral path. Do not credit cosmetic panels, guards or printed parts.

- At 9.81 m/s², 80 kg internal and 50 kg top give 784.8 and 490.5 N. Add measured rack weight and all accessories. Equal reactions give 318.8 N/foot before self-weight. With symmetric load and one corner lifted, diagonal support alone can reach 637.7 N per loaded foot. An offset centre of gravity can tip outside the remaining triangle. Neither is a sizing limit.
- Sensitivity only, using [H1084040L](https://www.myaluprofil.de/aluminiumprofil-40x40-leicht-nut-8-i-typ.html) at I = 92,600 mm⁴, W = 4,630 mm³ and 1.775 kg/m with [6060 E = 69 GPa](https://www.hydro.com/globalassets/08-about-hydro/hydro-worldwide/germany/extrusion-germany/alloy-data-sheets/hydro-en-aw-6060-german.pdf#page=2). Confirm actual alloy. The 7.1648 m frame alone would weigh 12.72 kg with this section. Do not transfer these properties to Motedis or the simplified CAD section.
- Simply supported member, 392.4 N concentrated at midspan, M = PL/4, sag = PL³/(48EI). For 540/560 mm assumed spans, M = 53.0/54.9 Nm, stress = 11.4/11.9 MPa and sag = 0.201/0.225 mm. This isolates span sensitivity. Actual foot centres span 440, posts overhang and load entry differs. Recompute with measured reactions and holes.
- Ideal 711.2 mm cantilever post under an illustrative 25 N side load gives FL³/(3EI) = 0.47 mm. Joint rotation and slip may dominate. A 100 N horizontal disturbance at Z 850 imposes 85 Nm overturning. With 220 mm plan eccentricity it also imposes 22 Nm yaw. Torsional stiffness requires actual joint data. Measure both upper diagonals and relative yaw under a known couple.
- A centred 50 kg point load on a hypothetical simply supported 580 × 6 aluminium strip spanning 440 gives 1.21 mm using I = bh³/12. The actual four collars provide discrete support. Plate bending, concentrated printer feet and resonance need measurement. Predicted roof clearance cannot be inferred. Record printer mass, acceleration spectrum and mounting forces before dynamic tests.
- Front foot line Y 120. An illustrative 20 kg device extended to Y −300 gives 82.4 Nm forward. A centred 50 kg top load at Y 390 would add 132.4 Nm restoring, but is removable and must never be relied upon. Compute Σ mg(y−120) for every remaining item, include pull force × height and other tip edges. Require reviewed restraints before extension. Clamp friction, preload loss and bolt-bearing capacity are unknown.

## Prototype sequence

Cost screens below separate net extrusion and hardware from tax-inclusive rail samples. They are partial material estimates. Obtain quotes for cut fees, plates, threads, fasteners, restraints, gauges, feet and freight before approval. Reuse gauges and sample lengths where possible.

**Safety gate for all tests.** Begin unloaded on a rigid restrained bench or engineered fixture. A competent reviewer must specify the load case, fixture capacity, containment, limits, increments, dwell and unloading procedure in advance. Use secured inert loads, a secondary catch and an exclusion zone. Keep people clear of the fall path. Stop and isolate on slip, permanent set, fastener movement, foot lift, cracking, unexpected noise, instrument loss or any limit. Do not approach unstable equipment. Do not test with live electronics or an operating printer at this stage.

### A · Rail interface

![Short 4U fixture from the SolidWorks export with a supported test gauge](views/fixture.png)

Native fixture (local native file) · [STEP](../cad/exports/step/RATRACK-MR-2300-FIXTURE.step)

- Two 580 transverse beams, two 200 posts, four external fixture angles with matching hardware, two 4U samples, two 110 × 177.8 × 3 steel brackets, four slot sets, four rail clamps, four cages and screws, rigid supported gauges. The modeled MR-2301/04 represent one bent section per side. The beam corner fastenings and test bench are outside the 48-instance model. €22.51 net stock + €2 net angles + €5.46 incl. tax comparison rails.
- Measure sections and deburr cuts. Drill brackets from the actual return and connector pattern. Clamp square, install angles and brackets, set both hole lines and check diagonal equality. Fit cages, check tool access, then pass supported gauges before fitting the flange screws.
- Use calibrated callipers, straightedge, square, feelers and hole template. Record opening, pitch and phase at both ends and middle, coating and repeatability over three assemblies. Insert and remove each width at both limits. Record contact instead of forcing a gauge. Pass the project screen only if minimum opening ≥450, the selected hardware fits without force or damage, tolerance margins remain positive for the declared equipment and controlled interface limits are met. A 450 gauge is a boundary probe, not a required equipment claim.

### B · Corner

- One 400 beam, two 250 stubs, two same-family concealed connector sets, one comparison angle or trial gusset, compatible nuts and screws. €16.31 net for section, two T-Matik examples and angle before accessories. Use a separate coupon for the direct screw method.
- Measure slot, bore and undercut. Machine only to the selected supplier instructions. Check head loading and driver paths before closing ends. Assemble to supplier torque with calibrated tool and witness marks. Fix the base to the approved fixture.
- Record orthogonality and backlash, apply the reviewed transverse moment at a measured lever arm, unload and compare indicator readings with and without bracing. Repeat three assemblies. Require no visible slip, thread damage or permanent movement beyond instrument uncertainty and stiffness above the pre-agreed minimum. No load stage until limits exist.

### C · Bare structural core

- Four each of 580, 500 and 711.2 profiles, sixteen joint stations, four foot assemblies, four rear gussets, two full webs, 28 slot sets, twelve clamps and four qualified rails. €103.39 net extrusion, €22.56 net if using sixteen comparison connectors plus €34.04 incl. tax for four comparison rails. Connector quantity depends on supplier design. Hold procurement until A/B close.
- Verify cuts, assemble lower rectangle, posts and upper members in a jig. Fit gussets, metal foot plates, webs and rails. Level and restrain the core. Check plumb, diagonals and all fastener marks before loading.
- Log foot reactions, top and rail displacement, frame diagonals and twist with scales, inclinometers and indicators. Under approved stages compare centred and eccentric loads, restrained slide extension and support-height variation. Remove loads between cases and measure residuals. Accept only within reviewed deflection, stability and joint limits, positive intended foot reactions, no residual slip and repeatable equipment extraction. Dynamic top and enclosure tests are later gates.
