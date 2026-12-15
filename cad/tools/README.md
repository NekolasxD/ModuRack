# Building the reference study

Use an isolated fresh checkout of the public review branch with LFS hydrated and an empty SolidWorks 2026 SP0.0 session. The builder writes generated study files and updates MR-0001 in place. Never run on edited study files. Set MR_TEMPLATES to a template directory with Teil.PRTDOT and Baugruppe.ASMDOT. The first part plane must map sketch coordinates to Y and Z with extrusion along +X. Set SW_INTEROP to the installed SolidWorks.Interop.sldworks.dll path. From the repository root in a Developer PowerShell with the .NET Framework C# compiler:

~~~powershell
New-Item -ItemType Directory -Force cad/_scratch
csc.exe /nologo /link:$env:SW_INTEROP /out:cad\_scratch\Rack.exe cad\tools\Rack.cs cad\tools\Study.cs cad\tools\Linked.cs cad\tools\Supports.cs
if ($LASTEXITCODE) { throw 'Compilation failed' }
foreach ($mode in 'core','mount','intake','shell','equipment','rack','options','direct','audit') {
    & .\cad\_scratch\Rack.exe $mode
    if ($LASTEXITCODE) { throw "Inspect $mode" }
}
~~~

Review the logged boxes, active instances, missing references, external paths and interference counts against the [execution record](../../docs/CAD_EXECUTION.md). The optional export and neutral modes overwrite the study exports. The cleaned source compiles. The original modes ran incrementally, including corrections. A fresh end-to-end run of this consolidated version is pending.

The generator uses the native equation manager and fixed transforms in metres. Edit the outline or extrusion feature for local experiments. Changing the master alone will not update saved consumers. Maintain the existing MR-1000 weldment as a separate live propagation baseline.

## Linked studies

Use a fresh checkout for generation. After the baseline modes, invoke Rack.exe with one argument per operation, in the order below. Use an empty SolidWorks session before each invocation. Inspect and save any work you need before closing documents. Commands create native files and update generated assemblies. The linked builder checks for existing outputs in the part creation steps.

1. linked-link, linked-screw, linked-build, linked-trial, linked-key and linked-rack generate and exercise the master-driven variant.
2. linked-clamp, linked-rails, linked-adjust, linked-fasteners and linked-brace build the rail stacks and reinforcements.
3. linked-merge, linked-exhaust, linked-guides and linked-air populate MR-0003 and test seven configurations.
4. linked-outputs exports the neutral study models. Review assembly references, suppressed instances, STL orientation and file metadata before distribution.

The trial edits equations in memory and restores them in a finally block. Use the unchanged reference master. Never save a trial state. Linked.cs consolidates the individual API operations. It compiles against the installed 2026 interop library. Fresh execution of the consolidated sequence is pending. The logged native builds used incremental calls.

Use linked-swing and linked-service after linked-air to generate the door clearance study. OPEN-45 intentionally reports two contacts. The other tested positions should clear the faceplate volume.

After linked-air, run support-parts, supports, rear-parts, mounted and support-exports in sequence, each with an empty session. These reference-size modes create the [support and rear mounting study](../preparation/MOUNTED.md). Review STEP metadata before sharing.
