# Licensing options for owner review

No licence is granted by this proposal. No release decision has been made. Review ownership, contributor permissions and third-party material with qualified counsel before publishing terms.

## Hardware

The [CERN OHL v2 family](https://ohwr.org/cernohl/) addresses hardware source and physical products. Compare the actual texts before deciding.

| Candidate | Redistribution trade-off |
| --- | --- |
| [P](https://spdx.org/licenses/CERN-OHL-P-2.0.html) | Permissive. Preserve required notices and identify changes. Low integration friction, with no reciprocal publication of improvements. |
| [W](https://spdx.org/licenses/CERN-OHL-W-2.0.html) | Weak reciprocity. Share covered changes under the licence and satisfy applicable source duties. Qualifying external material may remain separate. Useful for independent modules. |
| [S](https://spdx.org/licenses/CERN-OHL-S-2.0.html) | Strong reciprocity. Conveying covered products can require a wider complete source package, subject to defined available components and other exceptions. More work for integrated assemblies and suppliers. |

Recommend S for independently authored mechanical designs and printable hardware if the owner prioritises reciprocal improvements across the system. Prefer W if independent accessory vendors must keep their own modules separate. Inventory editable SolidWorks files, profile sketches, control parameters, export instructions and any necessary modifications. Preserve source locations and notices. A mesh alone may be insufficient. Check supplier parts against the actual exceptions.

## Other boundaries

- Consider [GPL-3.0-only](https://www.gnu.org/licenses/gpl-3.0.en.html) for the original C# generator after checking the SolidWorks SDK and interop redistribution terms, including embedded interop types. Keep proprietary SDK files out. Decide separately whether to allow later versions. Inspect any generated output containing copied material.
- Consider [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) for original documentation and renders, with attribution, indication of changes and share-alike for adaptations. Identify excluded assets. Reserve the project name and artwork for a separate brand policy.
- [Pinned Voron and community trials](../cad/library/third_party/README.md) remain local. Inspiration and independently drawn interfaces differ from copying geometry. A source link lets readers obtain the upstream part. Do not bundle a downloaded file merely because it was unmodified. Keep the original copyright and licence notices with redistributions and verify the rights of each contributor.
- Treat split hinge meshes, translated solids and modified clips as potentially covered by the original GPL terms. Before distribution determine the preferred editable source, include the appropriate GPL text and notices, identify changes and dates, and supply corresponding source in the manner required for the distribution form. Confirm individual mod terms as well as repository defaults. Review an integrated derivative separately from mere aggregation. Do not assume compatibility or relicense upstream assets under CERN OHL. If the boundary cannot be established, distribute independent interfaces and upstream references only.

[Owner decision tracker](https://github.com/NekolasxD/RATRACK/issues/11)
