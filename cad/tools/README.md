# Building the reference study

> Native files stay local for metadata review. SolidWorks instructions require an independent native workspace. Public downloads are neutral models.

To inspect or edit RATRACK, [open the published assemblies](../assemblies/README.md). Generation is optional.

## Mechanical regression

From the repository root in an isolated Python 3.12 environment:

~~~sh
python -m pip install cadquery-ocp==8.0.1.1.0 vtk==9.6.2
python cad/tools/check_step.py
python cad/tools/compatibility.py
python cad/tools/sweep.py
python cad/tools/render_studies.py
~~~

The first command after installation checks the phase and aperture in four exports, solid validity in MR-0006 and geometric exhaust area. The second rewrites the [signed fit table](../preparation/fit-screen.csv). The third checks continuous nominal sweeps including the 452 negative control and known 540 depth exclusions. The optional fourth regenerates the [views](../../docs/views/) with VTK and requires a working OpenGL renderer. Selection is based on the reference bounding boxes. Review filters, camera and colours after geometry changes.

On an isolated native copy, run linked-trial to exercise five core sizes and restore the original equations in memory. Start with the unmodified reference. Run linked-adjust separately for the bank offsets. Audit failures throw exceptions. OPEN-45 expects exactly two MR-3003 to MR-2107 hits. All other audited states require zero. The reference safeguards remain active.

## Check the published service assembly

With the compiler and interop library described below, run the following from the repository root in an empty SolidWorks session. This check opens the existing files, changes poses in memory and exits without saving. It checks all three configurations for the rack and door references, correct configuration names, resolved local paths and the 243-instance baseline. It also checks the two known OPEN-45 interference pairs and requires clear 90 and 105 degree poses.

~~~powershell
New-Item -ItemType Directory -Force cad/_scratch
csc.exe /nologo /link:$env:SW_INTEROP /out:cad\_scratch\Rack.exe cad\tools\Rack.cs cad\tools\Study.cs cad\tools\Linked.cs cad\tools\Supports.cs cad\tools\Stock.cs
if ($LASTEXITCODE) { throw 'Compilation failed' }
& .\cad\_scratch\Rack.exe linked-check-service
if ($LASTEXITCODE) { throw 'Service references failed' }
~~~

## Recreate the study

Start from an LFS checkout of main. The [workspace script](New-StudyWorkspace.ps1) copies the master, source frame, profile and C# files into a new ignored folder under `cad/_scratch`. This keeps generated files separate from the published models. Run the builder from that folder in an empty SolidWorks 2026 SP0.0 session. The builder writes generated study files and updates MR-0001 in place. Never run on edited study files. Set MR_TEMPLATES to a template directory with Teil.PRTDOT and Baugruppe.ASMDOT. The first part plane must map sketch coordinates to Y and Z with extrusion along +X. Set SW_INTEROP to the installed SolidWorks.Interop.sldworks.dll path. From the repository root in a Developer PowerShell with the .NET Framework C# compiler:

~~~powershell
$workspace = & .\cad\tools\New-StudyWorkspace.ps1
if (-not $workspace) { throw 'Workspace creation failed' }
Set-Location -LiteralPath $workspace
New-Item -ItemType Directory -Force cad/_scratch
csc.exe /nologo /link:$env:SW_INTEROP /out:cad\_scratch\Rack.exe cad\tools\Rack.cs cad\tools\Study.cs cad\tools\Linked.cs cad\tools\Supports.cs cad\tools\Stock.cs
if ($LASTEXITCODE) { throw 'Compilation failed' }
foreach ($mode in 'core','mount','intake','shell','equipment','rack','options','direct','audit') {
    & .\cad\_scratch\Rack.exe $mode
    if ($LASTEXITCODE) { throw "Inspect $mode" }
}
~~~

Review the logged boxes, active instances, missing references, external paths and interference counts against the [execution record](../../docs/CAD_EXECUTION.md). The optional export and neutral modes overwrite the study exports. The cleaned source compiles. The original modes ran incrementally, including corrections. A fresh end-to-end run of this consolidated version is pending.

The generator uses the native equation manager and fixed transforms in metres. Edit the outline or extrusion feature for local experiments. Changing the master alone will not update saved consumers. Maintain the existing MR-1000 weldment as a separate live propagation baseline.

## Linked studies

Stay in the same generated workspace. After the baseline modes, invoke Rack.exe with one argument per operation, in the order below. Use an empty SolidWorks session before each invocation. Inspect and save any work you need before closing documents. Commands create native files and update generated assemblies. The linked builder checks for existing outputs in the part creation steps.

1. linked-link, linked-screw, linked-build, linked-trial, linked-key and linked-rack generate and exercise the master-driven variant.
2. linked-clamp, linked-rails, linked-adjust, linked-fasteners and linked-brace build the rail stacks and reinforcements.
3. linked-merge, linked-exhaust, linked-guides and linked-air populate MR-0003 and test seven configurations.
4. linked-outputs exports the neutral study models. Review assembly references, suppressed instances, STL orientation and file metadata before distribution.

The trial edits equations in memory and restores them in a finally block. Use the unchanged reference master. Never save a trial state. Linked.cs consolidates the individual API operations. It compiles against the installed 2026 interop library. Fresh execution of the consolidated sequence is pending. The logged native builds used incremental calls.

Use linked-swing and linked-service after linked-air to generate the door clearance study. OPEN-45 intentionally reports two contacts. The other tested positions should clear the faceplate volume.

After linked-air, run support-parts, supports, rear-parts, mounted and support-exports in sequence, each with an empty session. These reference-size modes create the [support and rear mounting study](../preparation/MOUNTED.md). Review STEP metadata before sharing.

For the 4U fixture, run linked-fixture-parts and then linked-fixture after core, linked-clamp and linked-brace. Use separate empty sessions. These two modes create MR-2301 through MR-2308 and the 48-instance MR-2300 assembly and STEP. MR-2203 is made by mount. The fixture and rail changes were exercised incrementally. A clean end-to-end generator run is still pending.

## Native stock study

Use an isolated, complete Git LFS checkout with the MR-0006 dependencies. Compile all five C# files as above. Run `stock-check` to open and audit MR-0011. Use a dedicated empty SolidWorks instance only. Optional MR_SW_PID selects that instance and closes all its documents on completion, including unsaved trial changes. Never use a shared working session.

For regeneration, start from a disposable checkout with no generated stock outputs. Keep the master, MR-1300 and MR-0006 dependencies. Set MR_TEMPLATES and run `stock-parts`, `stock-native`, then `stock-sizes` in separate empty sessions. Sizes in Stock.cs use physical U, outer width and depth in mm. The generator updates master equations in memory for the core, computes support and hardware placements and selects matching generated parts. Each size export is a snapshot. Do not save an altered master into the reference checkout. Run `python cad/tools/check_stock.py` from the root to check the native STEP and available size exports.

For the 600 mm Penn Elcom study, use the generated common parts. Run `stock-penn-core` on a fresh output directory with the source MR-1300 available, then `stock-penn-parts`, `stock-penn` and `stock-penn-check`. The first mode copies and redirects a separate master, frame and core. The last mode only checks the published files. The added placements are fixed at the trial dimensions.
