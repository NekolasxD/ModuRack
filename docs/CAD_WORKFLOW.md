# CAD change and portability workflow

> Native files stay local for metadata review. SolidWorks instructions require an independent native workspace. Public downloads are neutral models.

1. Start from a synchronized main and create a topic branch such as `cad/rail-study`.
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

## Milestone exports

At reviewed milestones, open the exact source commit in the recorded SolidWorks version, activate the named configuration, resolve references and force a rebuild. Review errors, units, cut lists and BOM quantities first.

1. Use Save As for STEP solids and assemblies for other CAD systems. Export selected printable parts or previews as STL or 3MF with recorded mesh settings.
2. Export applicable flat patterns or manufacturing profiles as DXF at checked scale. Save reviewed drawings as PDF and export the configuration BOM as CSV.
3. Store files under the matching cad/exports format directory and the BOM beside the milestone manifest. Record source path and commit, configuration ID, revision, date, tool version, units, settings, validation scope and result for each file.
4. Reopen independently. Compare dimensions, orientation, component counts, drawing revision and BOM. Check printable meshes for closure. Withhold failed outputs.

Before publication inspect custom properties, author fields, linked paths and previews in native and exported files. Remove private metadata in an authorized CAD revision and repeat reference checks. Editing the current tree leaves earlier commits and historical LFS objects intact.

## Print and integration review

Apply [ADR 0004](decisions/0004-virtual-assembly.md) before detailing custom components. Start with ASA or ABS, a 0.4 mm nozzle and replaceable, preferably support-free segments within 250 × 250 × 250 mm. Record orientation relative to load, walls, hardware, metric captive nuts or inserts and process-specific clearance parameters per part. Preserve applicable upstream recommendations. Check segment alignment, sealing, strength, tool access and removal order. Keep BOM classifications and upstream revisions with the assembly. Review all configurations before consolidating retrieval and purchasing.
