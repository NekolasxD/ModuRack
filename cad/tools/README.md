# Building the reference study

Use an isolated fresh checkout of the public review branch with LFS hydrated and an empty SolidWorks 2026 SP0.0 session. The builder writes generated study files and updates MR-0001 in place. Never run on edited study files. Set MR_TEMPLATES to a template directory with Teil.PRTDOT and Baugruppe.ASMDOT. The first part plane must map sketch coordinates to Y and Z with extrusion along +X. Set SW_INTEROP to the installed SolidWorks.Interop.sldworks.dll path. From the repository root in a Developer PowerShell with the .NET Framework C# compiler:

~~~powershell
New-Item -ItemType Directory -Force cad/_scratch
csc.exe /nologo /link:$env:SW_INTEROP /out:cad\_scratch\Rack.exe cad\tools\Rack.cs cad\tools\Study.cs
if ($LASTEXITCODE) { throw 'Compilation failed' }
foreach ($mode in 'core','mount','intake','shell','equipment','rack','options','direct','audit') {
    & .\cad\_scratch\Rack.exe $mode
    if ($LASTEXITCODE) { throw "Inspect $mode" }
}
~~~

Review the logged boxes, active instances, missing references, external paths and interference counts against the [execution record](../../docs/CAD_EXECUTION.md). The optional export and neutral modes overwrite the study exports. The cleaned source compiles. The original modes ran incrementally, including corrections. A fresh end-to-end run of this consolidated version is pending.

The generator uses the native equation manager and fixed transforms in metres. Edit the outline or extrusion feature for local experiments. Changing the master alone will not update saved consumers. Maintain the existing MR-1000 weldment as a separate live propagation baseline.
