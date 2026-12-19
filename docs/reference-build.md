# Configurable engineering reference

> Current prototype: [MR-1434 cut plan and fit checks](refined-core.md). Use 730 mm posts. Earlier dimensions remain revision-specific.

REF-12U-USABLE is the working configuration name. The native master drives geometry. The [unlinked snapshot](../cad/00_master/MR-0000-MASTER-equations.txt) records inputs and equations. All lengths below are millimetres. Verified here means a previously recorded CAD observation only.

| Status | Reference | Evidence and limits |
| --- | --- | --- |
| Required | At least 12U usable with complete front | 533.4 at 44.45 per U. Physical access pending |
| Implemented sizing | 12 + 4 reserved lower positions = 16U nominal, 711.2 span | Blocked_Lower_U is an assumption. Keep it fixed across front variants |
| Owner-accepted next reference target (2026-12-16) | External structural core width 600 | Implement and verify with actual rails, profiles, brackets, tool access and tolerances; not a released dimension or a claim of equipment compatibility |
| Implemented and checked in CAD (previous reference) | Width 580, front 100 + core 580 + rear 70 = closed depth 750 | [Master trials](SOLIDWORKS_MASTER.md) restored X ±290 and core Y 100–680. See the later [fixed assembly study](CAD_EXECUTION.md) for panel and equipment envelopes |
| Implemented and checked in CAD | Floor clearance 50, U datum Z 90, assumed usable start 267.8, rail end 801.2, core top 841.2 | [Core study](../cad/01_core/README.md) reports axial hardware reaching Z 40 and 851.2. Allow for feet, tools and cover separately |
| Implemented study | 40 × 40 T8 fit envelope, sixteen concealed screws in MR-1300 | Fit evidence only. Section and joints open |
| Proposed | 20 × 20 facade, tinted transparent door, matte panels | Separate T6 facade study, no facade variable in snapshot. Existing I5 sketch is an alternative |
| Proposed | Intake height 160, depth 180, front and bottom parallel carriers | Study 6 × 80, 4 × 120 or 3 × 140 fans per surface or mixed sizes. Check opening across front/core boundary and filter withdrawal |
| Proposed | Cold and hot plenums 100 each, upward rear outlet, grille or 160–200 duct with optional inline fan | Plenum depths need independent datums. Rear projection alone provides only 70. Intake depth also exceeds front projection. Resolve overlaps with rail setbacks and equipment |
| Unvalidated targets | Internal payload 80 kg plus optional top 50 kg | Include self-weight, dynamics and extraction |
| Unvalidated targets | 700–800 W heat and 200–300 m³/h operating airflow | Measure with filters and outlet installed |

The 12U and 15U equation trials in the master tutorial predate the current sizing formula. [ADR 0002](decisions/0002-modular-front.md) illustrates two or three losses at 12U nominal. Neither example measures obstruction. Four reserved positions span 177.8 mm, but intake height alone cannot establish loss without elevation, rail phase and access checks.

The earlier 600 × 760 envelope trial tested propagation only. The owner has subsequently accepted 600 mm as the next reference core width. Other dimensions and interface acceptance remain open. See [open decisions and acceptance tests](ENGINEERING_ISSUES.md) before adapting the reference.

## First physical core prototype

The owner intends to build the full-size intended structural core with four commercial metal rack rails and perform initial fitment checks with real equipment before adding the enclosure or cooling modules. A separate compact rack is not a prerequisite. Component samples and local joint tests may support sourcing and reduce risk. Final height, depth, rail adjustment range, component selection and safe loading conditions still require review. Check assembly, squareness, equipment insertion, rear support, extraction and cable clearance; do not treat fitment alone as structural qualification. Keep private equipment configurations outside the public repository.
