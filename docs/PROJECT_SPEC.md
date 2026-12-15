# Platform requirements

ModuRack defines a family of configurable racks. The [engineering reference](reference-build.md) exercises one combination. Each build declares its own usable capacity, equipment envelopes, loads and service clearances. Private configurations stay outside this repository.

## Core and equipment

- Parameterize width, core depth, projections, rail capacity and floor clearance. Keep the [accepted coordinate system and dependency direction](ARCHITECTURE.md). Size a given core once across [front variants](decisions/0002-modular-front.md).
- Support removable 19-inch equipment on four depth-adjustable metal rails. Nominals are 44.45 mm/U, 465.1 mm horizontal hole spacing and 482.6 mm faceplate width. Check the applicable standard, actual rails, hole phase and tolerances before release.
- Support different equipment depths with rated front and rear supports. Verify the complete load path through metal joints and bracing to the floor, including slip, torsion, tip resistance and extended equipment. Keep printed parts out of primary load paths unless independently qualified.
- Specify modules through [published interfaces](INTERFACES.md). Prefer widely sourced extrusions and standard hardware under [ADR 0003](decisions/0003-extrusions.md). Allow independent replacement of panels, transparent doors, cable guides and rear power distribution without disturbing structural support.
- Optional equipment and 3D-printer platforms transfer loads to beams. Verify restraint, vibration, cable routing and stability separately. Equipment footprints do not set core dimensions or IF-08. PC and NAS chassis development is outside scope.

## Airflow and electrical integration

Allow a direct door or a removable intake ahead of the core. Front and underside fans draw independently in parallel into a common cold plenum. Provide interchangeable carriers, removable filters, guards and independent control. Check device airflow direction, seal bypasses with blanks and seals, and separate the rear hot plenum from equipment intakes above it.

Support a room grille or external exhaust duct adapter. Check restriction, alternate exhaust under blockage, makeup air, weather, backflow and combustion appliance interactions before use. Optional heat recovery experiments must preserve essential cooling. Filament preheating has no demonstrated drying performance.

Separate mains distribution from optional low-voltage controls. Document bonding, protection, strain relief, connector ratings, pinouts, fault handling and safe isolation. Verify maintenance, cable bend space, door sweep and extraction with adjacent modules installed.

## Release evidence

Publish versioned native sources, parameters, toleranced interfaces, sourcing alternatives, BOM, manufacturing drawings, assembly sequence and service instructions. Record compatible CAD versions and [rebuild and export checks](CAD_WORKFLOW.md). Require reproducible manufacture, documented hazard review, calculations and physical fit, structural and thermal tests for each claimed configuration. Simulation supplements testing. Resolve licensing and redistribution rights before release.

Apply the [virtual assembly and reuse principles](decisions/0004-virtual-assembly.md) across modules.
