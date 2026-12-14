# ModuRack — engineering baseline

Revision 0.1 / concept phase. This document distinguishes platform requirements from the initial personal reference build.

## Platform requirements

19-inch mounting, 44.45 mm per U, nominal 465.1 mm horizontal mounting-hole spacing and 482.6 mm faceplate width. Use four depth-adjustable metal rails, rated front/rear equipment support, metal structural joints, removable enclosure panels and documented module interfaces. Printed parts are primarily non-load-bearing. Provide grounding/bonding as appropriate, safe mains distribution, stability and service access.

The structural core is independent of the facade and accessories. Start with available 4040 profiles with one central slot per face and a separate slim 2020 facade. Verify actual slot geometry, connectors and section properties. Alternatives using 2040 or coupled 2020 are separate configurations requiring validation. Do not assume full composite action for coupled profiles.

## Reference installation

580 mm width and 750 mm closed depth with all front modules installed are starting targets; maximum installed depth is 800 mm. Account for panels, facade, cables and any wall clearance. At least 12U must remain usable with the complete front installed. Nominal capacity depends on verified obstruction. No fixed height limit is specified for this installation. Derive rack height from rail capacity, frame, feet and clearances. A 4040 frame at 580 mm nominal width provides 500 mm between posts before brackets. The IBM NetBAY S2 is to be sold intact; do not reuse its parts.

Installed equipment: 1U Keystone patch panel, 1U Zyxel XGS1930-28HP, 1U Sophos SG330, separate 3U NAS and separate gaming PC (4U maximum, fit pending). Allow 6U plus the gaming PC. Rear PDU without consuming front U space. PC and NAS chassis are explicitly outside ModuRack scope. The gaming PC must remain removable and operate independently with its internal hardline cooling loop. Design for cable clearances and equipment depth rather than assuming a specific chassis.

### Reference equipment envelope

Size the removable equipment space around the largest device, the gaming PC.
Check an ATX motherboard, ATX PSU, air-cooled RTX 4080 SUPER and internal
[Corsair XH405i RGB](https://www.corsair.com/eu/en/p/custom-liquid-cooling/cx-9070016-ww/hydro-x-series-icue-link-xh405i-rgb-custom-cooling-kit-stealth-gray-cx-9070016-ww)
with a 396 x 120 x 30 mm radiator, fans, XD5 pump/reservoir and hard tubing.
Allow for a possible future GPU water block. Verify the actual card and power
connector, PSU length and cables, pump orientation, fittings and extraction path.
Limit the chassis to 4U (177.8 mm nominal pitch). Use the SilverStone RM4A
and RM49 as layout references. Reserve an optional second internal 360 mm
radiator for future GPU cooling. Check both fan stacks, ports and service space.
Study envelopes in mm: ATX board 305 x 244, GPU 322 x 136 x 62, PSU 160 x 150 x 86
before cables. Verify connector clearance and pump fit before fixing rack depth.
The [XD5 RGB Elite manual](https://www.corsair.com/us/en/explorer/diy-builder/custom-cooling/icue-link-XD5-rgb-elite-pump-reservoir/)
requires upright installation. The reported 221.4 mm height exceeds 4U.
Verify the actual unit and evaluate a compact internal pump/reservoir. The study allocates 580 mm to the core, 100 mm to the front and 70 mm to the rear. Measure chassis depth from its mounting face and budget rear connectors
and front projections separately. A device may extend beyond the rear rails.

## Enclosure and airflow

For the personal build, prioritize 120 or 80 mm bottom fans. Retain 140 mm
as a platform option subject to available depth. Check the unobstructed
underside opening across the core/front boundary before sizing the extension.

Voron-inspired visible black 2020 profiles, matte panels, tinted acrylic front door above a fixed/removable intake module. Front rails set back to form a cold-air plenum. Rear hot-air plenum exhausts upward behind optional printer. Seal bypass gaps with blanking panels and suitable seals; verify each device's airflow direction. Preliminary front/rear plenum depth 100 mm each, adjustable; intake envelope about 160 mm high and 180 mm deep, subject to packaging checks. The front intake may block lower rack positions. Record usable capacity separately from nominal rail capacity and check the 9-10U equipment list.

Two independent intake surfaces at 90 degrees: front fans draw room air horizontally; bottom fans draw room air directly from below. Both supply the same cold plenum in parallel, not series. Interchangeable carriers for 6x80, 4x120 or 3x140 mm per surface, or mixed carriers. Around 12 existing 80 mm Noctua fans are available; actual models unknown. Provide removable filters, initial 50 mm floor clearance, independent control and finger protection. Validate mounting clearance and pressure drop.

Thermal target 700–800 W rack heat, 200–300 m³/h initial operating flow target, not a measured result. Provide interchangeable room exhaust grille and window exhaust shroud, preliminary 160–200 mm duct; optional pressure-capable inline fan. Allow safe alternate exhaust if duct blocked, adequate room makeup air, weather/backflow protection and assessment of combustion appliance interactions. Do not restrict essential cooling for heat recovery. Optional separate filament preheating experiment only, not a proven dryer.

## Personal build option - printer platform

The Voron 2.4 350 is a personal use case only. Its dimensions do not drive core height or the shared IF-08 mounting geometry. Measure footprint and mass before designing the adapter. Transfer foot loads into structural beams rather than thin panels. Prevent sliding and tipping, evaluate vibration and stiffness under printing and equipment extraction. Keep printer electronics intake separate from rack exhaust. Provide accessible cable paths and rear exhaust space. Target internal payload 80 kg plus top payload 50 kg; neither rating is validated. Evaluate rack self-weight, joint slip, deflection, stability, dynamic loads and worst-case extended equipment.

## Interfaces to define before release

- IF-01 core mounting datums, coordinate system and fasteners
- IF-02 rail mounting and depth adjustment
- IF-03 facade and enclosure mounting
- IF-04 interchangeable intake carriers and filters
- IF-05 cold-plenum opening and sealing
- IF-06 hot-plenum opening and sealing
- IF-07 exhaust adapter flange
- IF-08 top platform and permissible loads
- IF-09 optional low-voltage power, connectors and protection
- IF-10 optional fan control, sensors and communications
- IF-11 accessory mounting

Publish dimensions, tolerance, keep-out envelopes, load limits and revision for each interface. These interfaces are proposals, not frozen standards.

## CAD workflow

SolidWorks is the primary authoring tool and part of the learning objective. Use a master layout with global variables, reference planes and independent module assemblies; avoid circular references. Start with the one reference configuration, then add validated alternatives. Use profile libraries, weldments, cut lists, configurations, sheet metal, interference checks and drawings. Export STEP for other CAD systems. Verify load paths, joints and stability with engineering calculations and physical tests; simulation is supplementary.

## Open decisions

Profile inventory and exact section properties; final installed dimensions and rail setback; connector and bracing design; fan carrier geometry and airflow; panel materials; exhaust routing; top platform measurements; electrical architecture; actual CAD version; license. Budget is flexible, minimize cost through available materials. No manufacturing release until validation.

## Front architecture clarification

The [optional front intake](decisions/0002-modular-front.md) mounts ahead of
the common core. The same core also accepts a direct door without the intake.
The preliminary intake height does not add to the core height.

## Development sequence

Complete the CAD layout, interfaces, interference and access reviews before
physical assembly. Keep hardware choices provisional through the CAD phase.
Physical verification of fit and loads remains a later release gate.
