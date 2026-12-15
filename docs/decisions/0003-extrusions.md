# ADR 0003 — Manufacturer-independent extrusions

Accepted 2026-12-15 for sourcing and interface direction. Exact sections, tolerances, connectors and mechanical compatibility remain open.

## Context and decision

The [frame study](../../cad/01_core/README.md) demonstrates one item-style layout. Tying every module to those slots would make regional substitutions costly and force repeated redesign. Prefer readily available aluminum sections from multiple manufacturers. Prioritize Voron-style 2020 geometry for the facade, enclosure and accessories wherever practical. Select structural members separately by load, stiffness, assembly access and sourcing evidence.

Publish mounting planes, hole patterns and clearances at module boundaries. Use common hardware directly when possible. Isolate remaining slot differences in local mounts or adapters. Preserve the simplified I5 and I8 files as alternative studies. No existing model is converted by this decision.

## Evidence and limits

[Voron sourcing guidance](https://docs.vorondesign.com/sourcing.html) points to model-specific BOMs and asks builders to verify substitute sections. Its V-slot warning concerns rail alignment. Neither I-Type, B-Type, Series 5, Series 6 nor V-Slot identifies an interchangeable contour.

The [MISUMI HFS5/HFSB5 drawing, pp. 2173–74](https://sg.misumi-ec.com/pdf/fa/p2173.pdf) provides a comparison candidate. The standard 2020 section has four centered T-slots, 20 × 20 mm outside, 6 mm mouths, 12 mm internal slot width, R1 outer corners and a central Ø4.2 mm bore. The series lists M3, M4 and M5 nuts. Thread size alone cannot establish T-nut retention or end fastening. The existing I5 study has a 5 mm opening and Ø4.3 bore.

Before adoption, match the exact Voron BOM variant and current supplier revisions. Obtain limits for face size, slot location, mouth, lip thickness, undercut depth, fillets, bore position and diameter, straightness, twist and cut squareness. Do not apply a length tolerance to the cross-section. Compare worst cases with measured samples and check nut insertion, rotation, bearing, screw engagement and bottoming. No tolerance stack or accessory fit has been approved.

Follow the [migration assessment](../extrusion-migration.md) before substituting profiles. Record sources, licenses and attribution before reusing any design. Supplier geometry requires redistribution clearance.
