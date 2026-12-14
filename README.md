# ModuRack

**An open-source modular 19-inch rack platform.**

ModuRack is a configurable DIY rack system built from readily available aluminum extrusions, standard hardware and reproducible fabricated parts. Inspired by the Voron project's approach to open hardware, it is intended as a platform for community-developed modules rather than a single fixed cabinet design. ModuRack is an independent project, not affiliated with Voron Design.

> Status: early concept / pre-alpha. No build-ready CAD or validated load ratings are available yet.

## Design principles

- Modular by design: documented interfaces and independently replaceable modules.
- Standard parts first: prioritize readily available profiles, fasteners and steel rack rails.
- Configurable: dimensions, rack capacity, enclosure and cooling can be adapted.
- Reproducible: publish editable CAD, neutral exports, BOMs and assembly instructions.
- Serviceable: accessible hardware, removable panels and replaceable components.
- Compact, cost-conscious and mechanically sound.

## Scope

The project covers the rack structure, mounting system, enclosure, ventilation, accessory interfaces and optional rack control electronics. Computers, NAS systems and their custom chassis are independent projects, not ModuRack modules. A printer platform is optional and is not required for a basic rack.

## Architecture

| Module | Function |
| --- | --- |
| Core | Load-bearing extrusion frame and bracing |
| Mounting | Four adjustable 19-inch steel rails, equipment supports |
| Front | Replaceable 2020 facade, transparent door or alternative panels |
| Enclosure | Removable side, rear and top panels |
| Intake | Independent front and bottom air intakes, interchangeable fan carriers and filters |
| Exhaust | Rear hot-air plenum, top outlet and optional window duct adapter |
| Top | Standard cover or optional equipment platform |
| Control | Optional independent fan controller and sensors |
| Accessories | PDU mounting, cable management, feet and other community modules |

## First reference configuration

| Parameter | Preliminary target |
| --- | --- |
| Capacity | At least 12U usable with all front modules installed |
| Width | 580 mm |
| Total depth | 750 mm target with all front modules installed; 800 mm maximum for the personal installation |
| Height | Derived from nominal rail capacity, frame, clearances and feet |
| Structural frame | 4040 single-slot-per-face aluminum extrusions |
| Visible modular frame | 2020 aluminum extrusions |
| Internal payload | 80 kg design target |
| Optional top payload | 50 kg design target |
| Front | Tinted acrylic, Voron-inspired appearance |
| Intake | Front and underside, independent parallel air paths |
| Fan carriers | 80, 120 or 140 mm, interchangeable |
| Exhaust | Rear plenum to top outlet; optional 160–200 mm window duct |
| Personal top equipment option | Voron 2.4 350 |

These are provisional reference targets, not platform-wide requirements or certified ratings. No parts from the existing IBM rack are required.

## Development roadmap

- [ ] Measure available profiles and define master layout
- [ ] Define mechanical interfaces and coordinate system
- [ ] Model and validate structural frame and rack rail mounts
- [ ] Develop enclosure and modular intake
- [ ] Develop exhaust and optional window adapter
- [ ] Define the optional top equipment interface
- [ ] Prototype and test load, stability, vibration and airflow
- [ ] Publish CAD, drawings, BOM and assembly guide
- [ ] Establish community contribution and release process

See [design requirements](docs/PROJECT_SPEC.md) for the detailed engineering baseline.

## CAD and contributions

Native SolidWorks files are planned alongside STEP, STL/3MF, DXF and PDF exports where appropriate. Interface documentation will allow modules to be designed with other CAD tools. Contributions should include a BOM, source CAD, compatibility information, assembly instructions and test status.

## License

Open-hardware licensing is intended but not finalized. CERN-OHL-S-2.0 is a candidate for hardware. Firmware and documentation licenses remain open. No open-source license grant is implied until a license is adopted.

CAD implementation: [directory structure](cad/README.md), [parametric architecture](docs/ARCHITECTURE.md), [interface register](docs/INTERFACES.md), [SolidWorks master build](docs/SOLIDWORKS_MASTER.md).
