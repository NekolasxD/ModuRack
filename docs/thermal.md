# Dual intake and exhaust screen

![MR-0006 centre cut with blue intake and red exhaust arrows](views/air.png)

The section clips the [mounted STEP](../cad/exports/step/RATRACK-MR-0006-MOUNTED.step) at X = 0 and hides the side sheet and rail webs. Arrows are annotations showing intent. No CFD or measured flow is shown.

## Room outlet

The grille contains 46 slots measuring 8 × 54 mm. Subtracting the [STEP solid volume](../cad/tools/check_step.py) divided by 3 mm thickness from the 580 × 66 rectangle independently gives **198.72 cm² geometric free area**, 51.9% of gross. Actual effective area depends on edges, guards, screens and nearby equipment. Check the narrow outlet beside the optional top. Keep the upward discharge clear.

| Assumed operating volume | Mean slot speed | Velocity pressure | Ideal mixed rise at 700–800 W |
| --- | ---: | ---: | ---: |
| 200 m³/h | 2.80 m/s | 4.7 Pa | 10.4–11.9 K |
| 300 m³/h | 4.19 m/s | 10.6 Pa | 7.0–8.0 K |

Sensitivity with assumed air density 1.2 kg/m³ and heat capacity 1005 J/(kg K). Use Q in m³/s, v = Q/A, q = ρv²/2 and ΔT = P/(ρQcp). Grille loss is Kq with K unknown, not q alone. At 300 the illustrative K = 2 case would cost 21 Pa before filters and ducting. Higher speed raises the risk of edge noise and tonal interaction. Temperature above is a bulk balance without bypass or local hotspots.

## System and test plan

The four front 120 and six bottom 80 carriers feed parallel branches. [NF-A12x25 PWM](https://www.noctua.at/en/products/nf-a12x25-pwm/specifications) lists 102.1 m³/h free flow and 2.34 mm water shutoff. [NF-A8 PWM](https://cdn.noctua.at/media/noctua_nf_a8_pwm_infosheet_en_web.pdf) lists 55.5 and 2.37. These are separate endpoints. Neither 408 nor 333 m³/h is an installed prediction. At each shared plenum pressure subtract the loss of each branch's guard, floor approach and filter, use the actual PWM fan curves to find branch flows, then intersect summed flow with the equipment and exhaust system curve. Include equipment fans and any inline booster in the network. A stopped branch can reverse.

- Compare front only, bottom only and both at fixed RPM. Repeat with clean and representative loaded filters. Inspect flow at the 50 mm floor gap. Blank unused bays and seal cable penetrations between hot and cold zones. Check for recirculation above and below equipment.
- Compare room grille with each duct outlet. At 300 m³/h, 160/200 nominal diameters give 4.14/2.65 m/s before wall allowance. Use measured bore, length, roughness, bends, backdraft damper, outside terminal and makeup air to establish losses. Check room pressure, backflow and combustion safety with a qualified reviewer before any outside connection.
- Log calibrated inlet and discharge temperatures at bottom, middle and top, room ambient, both plenums, electrical heat input, fan tachometers and PWM. Measure differential pressure across each filter, plenum boundary and outlet. Traverse a straight section or use a calibrated hood for volume. Record background and A-weighted sound at fixed 1 m front and rear positions.
- Establish reviewed temperature, pressure, airflow and shutdown limits first. Start unheated. Under supervision use staged controlled dummy heat only after interlocks pass. Repeat stable points three times. Simulate loss of a fan, filter blockage and duct obstruction cold first. Verify alarm, heat isolation and alternate exhaust. Stop for reverse flow, lost monitoring or any limit. No fault test on live servers.

The mechanical interface and measurement results govern any redesign.
