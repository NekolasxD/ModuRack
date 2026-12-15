# ADR 0001: CAD foundation

Date: 2026-12-14

## Accepted by owner

- Keep native CAD and project resources inside the existing Git repository; retain Git LFS.
- Use English public documentation and filenames, German teaching/conversation.
- Reset the existing CAD seed and develop the replacement step by step.
- Right-handed coordinates: X right, Y rearward, Z up; origin at floor level,
  width centreline and front outer-envelope plane.
- SolidWorks 2026 is owner-reported; service pack remains unknown.

## Initial implementation conventions, subject to review

Numbered module directories, stable unique part IDs, a one-way master dependency graph,
and native master equations with a versioned text snapshot. No permanent external equation
link until relocation behaviour is validated. These are implementation choices, not an
approved mechanical-interface release.

## Unresolved

Actual profiles and rails; vertical/depth stack; installed envelope; joint topology;
interface dimensions/tolerances; load verification; exact CAD version/service pack.
Reference dimensions remain provisional. No manufacturing dimensions are frozen here.

Subsequent evidence records SolidWorks 2026 SP0.0 in the [master log](../SOLIDWORKS_MASTER.md).
