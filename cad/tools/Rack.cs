using System;
using System.IO;
using System.Linq;
using SolidWorks.Interop.sldworks;
using System.Runtime.InteropServices;

partial class Rack
{
    static SldWorks sw;
    static ModelDoc2 d;
    static string root = Path.GetFullPath("cad") + @"\";
    static string tpl = System.Environment.GetEnvironmentVariable("MR_TEMPLATES") + Path.DirectorySeparatorChar;
    static void New(bool asm = false)
    {
        d = (ModelDoc2)sw.NewDocument(tpl + (asm ? "Baugruppe.ASMDOT" : "Teil.PRTDOT"), 0, 0, 0);
        if (d == null)
            throw new Exception("new");
    }

    static void Save(string p)
    {
        if (p.StartsWith("exports/") && Path.GetFileName(p).StartsWith("MR-"))
            p = p.Substring(0, p.LastIndexOf('/') + 1) + "RATRACK-" + Path.GetFileName(p);
        p = Path.GetFullPath(root + p);
        Directory.CreateDirectory(Path.GetDirectoryName(p));
        if (File.Exists(p) && !p.EndsWith("RATRACK-MR-0001-RACK-STUDY.SLDASM") && !p.Contains("exports"))
            throw new IOException("Use a fresh study checkout. Existing output: " + p);
        int e = 0, w = 0;
        if (!d.ForceRebuild3(false)) throw new Exception("Rebuild failed " + p);
        d.ViewZoomtofit2();
        if (!d.Extension.SaveAs(p, 0, 1, null, ref e, ref w))
            throw new Exception(p + " save " + e + " " + w);
        Console.WriteLine(Path.GetFileName(p) + " " + e + " " + w);
    }

    [STAThread]
    static void Main(string[] args)
    {
        try
        {
            sw = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");
        }
        catch
        {
            sw = new SldWorks();
        }

        Console.WriteLine(sw.RevisionNumber());
        sw.Visible = true;
        if (sw.GetDocumentCount() != 0)
            throw new Exception("Start with an empty SolidWorks session.");
        if (args.Length != 1 || (args[0] != "linked-check-service" && string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("MR_TEMPLATES"))))
            throw new ArgumentException("Supply a mode and set MR_TEMPLATES.");
        Directory.CreateDirectory(root + "_scratch");
        if (args[0].StartsWith("linked-")) ExecuteLinked(args[0].Substring(7));
        else if (args[0]=="support-parts") SupportParts();
        else if (args[0]=="supports") Supports();
        else if (args[0]=="rear-parts") RearParts();
        else if (args[0]=="mounted") Mounted();
        else if (args[0]=="support-exports") SupportExports();
        else Run(args);
    }
}
