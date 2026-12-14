# CAD change and portability workflow

1. Start from a synchronized main and create codex/<topic> (or a contributor topic branch).
2. Coordinate one editor per native file. Git LFS stores binaries; it does not merge CAD geometry.
3. Change the smallest coherent model set. Save all affected documents, force rebuild,
   inspect external references and close SolidWorks before reviewing repository changes.
4. Review text diffs, changed native files, equation snapshot and validation evidence together.
   Keep native files, profiles, standard parts, templates, parameters and deliberate exports tracked.
5. Commit a coherent change and push both Git history and required LFS objects.
   Review a draft PR before merging; record interface decisions and unresolved issues.
   Resolve binary conflicts by choosing a known model and reproducing the other change in CAD.

## Clone acceptance test

- Use a compatible SolidWorks version; record exact version and service pack used to save files.
- Clone to a different root path, run git lfs pull and git lfs fsck.
- Make the original source checkout inaccessible during the test so stale paths cannot mask failure.
- Configure weldment-profile lookup to this clone's cad/library/profiles.
- Open the overall assembly fully resolved; inspect every external reference and linked resource.
- Force rebuild all configurations under test and check drawings, profiles, cut lists and BOMs.
- Verify every project dependency resolves inside this clone; no Desktop, Downloads,
  original drive path, local Toolbox or supplier-file link outside the repository is allowed.
- Audit Pack and Go dependency listing as a supplementary check, not proof by itself.
- Record date, source commit, version, tested configurations, missing resources and outcome.

Portability is NOT YET TESTED. Git LFS alone does not make CAD references portable.
Store local recovery/backup paths under cad/_local; do not commit workstation settings.
Export manifests must state source commit, configuration, units and validation status.
