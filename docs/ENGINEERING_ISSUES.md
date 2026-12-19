# Engineering issue register

[Current SolidWorks fit trials and remaining checks](refined-core.md)

Use [GitHub Issues](https://github.com/NekolasxD/RATRACK/issues) for assignments and live status. P0 blocks design, P1 gates prototype preparation, P2 gates the reference build and P3 covers future work. This register retains engineering context and acceptance evidence. Evidence comes from the [reference configuration](reference-build.md) and [frame checks](../cad/01_core/README.md). Acceptance requires recorded review of the listed evidence.

## P0 design priority â€” Eliminate custom metal parts

See the [first sourcing and rail fit study](stock-core.md) for the preliminary cut list and alternative to the slotted webs.

Start with the [MR-0006 parts](../cad/preparation/MOUNTED.md) and [base BOM](../cad/preparation/braced-bom.csv). These are open design tasks. Cut-to-size enclosure panels remain acceptable.

- [ ] Replace the two slotted webs (MR-2003) with horizontal extrusions and adjustable catalog hardware. Select catalog 19-inch rails and check mounting width, depth adjustment and slide clearance.
- [ ] Replace rear gussets (MR-1311) with stock bracing. Verify frame stiffness without relying on printed corners or enclosure panels (ENG-01/07).
- [ ] Source stock leveling foot mounts and threaded adapters (MR-9101/9102), spacers and accessory mounts. Replace the custom metal platform (MR-7101) and verify its load path.
- [ ] **Find a ready-to-assemble stock frame kit.** Prioritize existing kits with fixed lengths and factory drilling and tapping under a catalog number. Also check individual ready-made profiles. Prefer standard lengths across all profile sizes. Allow DIY preparation or optional machining if no kit fits. Adapt the frame to available parts while preserving the rack interface. Verify dimensions, hole patterns, tolerances and connector fit. Record SKUs, links and prices. Keep DIY drilling optional.
- [ ] Audit the revised BOM for remaining custom metalwork and document verified purchase options before closing this priority.

## [ENG-01](https://github.com/NekolasxD/RATRACK/issues/4) â€” Structural bracing

Core, enclosure and top Â· IF-01, IF-03, IF-08 Â· depends on ENG-02/06 load paths.

Eight original corner packs and the later [blind study](../cad/01_core/BLIND-STUDY.md) have fit evidence only. Compare diagonal metal braces, structural shear panels, gussets, rigid connections and combinations under static payload, moving top loads and extended equipment. Exclude decorative panels unless structurally qualified. Accept when calculations and tests against agreed limits show acceptable slip, lateral drift, twist and tip margin with service panels removed.

## [ENG-02](https://github.com/NekolasxD/RATRACK/issues/5) â€” Rail support

The [rail packaging study](rail-packaging.md) identifies a possible end-clearance conflict and defines the comparison for ENG-03.

Core and mounting Â· IF-01, IF-02 Â· depends on ENG-03/04/06.

[MR-2202](../cad/01_core/LINKED-CORE.md) adds two adjustable rail banks and twelve clamp stacks to the earlier web study. Unsupported or misaligned planes could compromise extraction. Compare intermediate posts, crossmembers and adjustable brackets. Reserve connector volume, including the first and last 40 mm angle zones on inner post faces. Accept a reviewed load path from both rails to the core with tolerance, adjustment, driver access and extraction checks across the proposed range.

## [ENG-03](https://github.com/NekolasxD/RATRACK/issues/6) â€” Width

Core, mounting, front and enclosure Â· IF-01â€“03 Â· depends on carrier and profile candidates.

With two 40 mm posts, 580 and 600 leave 500 and 520 mm. Centering a 482.6 mm faceplate leaves 8.7 and 18.7 mm per side. At 465.1 mm hole spacing the respective hole centers sit 17.45 and 27.45 mm from the inner post faces. These are geometric margins before hardware. Overlay actual brackets, connectors, driver sweep, panels, facade and manufacturing tolerances. Accept a signed width decision after worst-case insertion and removal checks. The 600 trial established propagation only.

## [ENG-04](https://github.com/NekolasxD/RATRACK/issues/7) â€” Depth

Core, mounting, front, intake and exhaust Â· IF-02â€“07 Â· depends on generic device and rail envelopes.

The 100/580/70 split gives 750 closed. Rail separation and usable device depth remain unknown. Overlay shallow and deep devices from the front mounting plane, including handles, rear overhang, connectors and bends. Check door sweep, cold and hot plenums, duct and external service clearance separately. Accept dimensioned sections showing all overlaps resolved, rail adjustment and unobstructed extraction for each front option.

## [ENG-05](https://github.com/NekolasxD/RATRACK/issues/8) â€” Intake and usable capacity

Mounting, front and intake Â· IF-02â€“05 Â· depends on ENG-02/04.

Four reserved U are provisional. Earlier examples use different assumptions as detailed in the [capacity review](reference-build.md). Model both independent openings at 50 mm floor clearance and compare increased clearance for flow, height and stability. Overlay carriers, guards and filter withdrawal on the phased rail grid. Accept a measured whole-U loss and demonstrate at least 12 accessible U with the complete front, lowest-device extraction and service across front variants without resizing the core.

## [ENG-06](https://github.com/NekolasxD/RATRACK/issues/9) â€” Extrusion migration

Core, mounting, enclosure, front and accessories Â· IF-01â€“03, IF-08, IF-11 Â· depends on drawings, samples and load cases.

I8 and I5 studies risk incompatible nuts, weak joints and broken references. Execute the [migration assessment](extrusion-migration.md). Accept documented multi-source equivalents, reviewed section and connector calculations, sample fit and joint tests, rebuilt consumers and clean-clone evidence.

## [ENG-07](https://github.com/NekolasxD/RATRACK/issues/10) â€” Structural and thermal validation

All modules Â· IF-01 through IF-11 Â· depends on ENG-01â€“06 and instrumented prototypes.

Targets lack physical evidence. Define limits, instrumentation, calibration, safe stop criteria and repeat counts before testing. Measure deflection, twist, joint slip and residual set under staged loads. Check dynamic top-platform stability and extended equipment. Measure airflow, pressure loss and inlet/outlet temperatures under representative heat loads with clean and restricted filters, grille and duct, fan failure and blocked paths. Check alarm and alternate exhaust response. Accept only configurations with reviewed calculations, reproducible measurements within approved limits and documented safe fault behavior.

## Additional work

[ENG-08 Â· Licensing](https://github.com/NekolasxD/RATRACK/issues/11) Â· [ENG-09 Â· Generator reproduction](https://github.com/NekolasxD/RATRACK/issues/12)

## P3 | Deep variant

Keep the first structural core at 600 wide x 580 deep x 810 high without feet. Study a separate Deep configuration for long chassis after the first fit trial. The 635 body plus a 90 service allowance needs at least 725 behind the front plane. Check rear connections, mounting ranges including 580 minimum for the 26 inch candidate, support length, cabling, extraction and tipping. Select a depth only after these checks.
