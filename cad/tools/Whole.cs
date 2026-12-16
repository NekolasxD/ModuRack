using System;
using System.IO;
using System.Linq;
using SolidWorks.Interop.sldworks;

partial class Rack
{
    const string whole="RATRACK-MR-1423-CORE";
    const string fit="assemblies/RATRACK-MR-1424-FIT.SLDASM";
    const string longPost="stock/MR-1423-POST";
    static void WholeCore(string mode)
    {
        const double post=720;
        double rise=(post-16*44.45)/1000;
        if(mode=="stock-whole-check"){Audit(Open("assemblies/"+whole+".SLDASM"),178);return;}
        if(mode=="stock-fit" || mode=="stock-fit-check"){
            bool verify=mode=="stock-fit-check";
            d=Open(verify?fit:"assemblies/"+whole+".SLDASM");
            foreach(string row in File.ReadAllLines(root+"preparation/cases.csv").Skip(1)){
                var v=row.Split(',');
                int u=int.Parse(v[1]),w=int.Parse(v[2]),length=int.Parse(v[3]),h=int.Parse(v[4]),first=int.Parse(v[5]);
                string name="ENVELOPE_"+v[0];
                if(!verify) Layout(name,delegate{
                    Zone(-w/2.0,160,90+rise*500+(first-1+u/2.0)*44.45-h/2.0,w,length,h);
                });
                Feature f=((AssemblyDoc)d).FeatureByName(name);
                var lines=(object[])((Sketch)f.GetSpecificFeature2()).GetSketchSegments();
                if(lines.Length!=12||lines.Cast<SketchSegment>().Any(l=>!l.ConstructionGeometry))
                    throw new Exception(name);
                Console.WriteLine(name);
            }
            Audit(d,178);
            if(!verify) Save(fit);
            return;
        }
        if(mode=="stock-whole"){Section(true);End(longPost,post);}
        Open(longPost+".SLDPRT");
        var source=Open("assemblies/"+updated+".SLDASM");
        New(true);
        int posts=0,top=0;
        foreach(Component2 c in (object[])((AssemblyDoc)source).GetComponents(true)){
            if(c.IsSuppressed())continue;
            string file=c.GetPathName();
            if(!file.StartsWith(root,StringComparison.OrdinalIgnoreCase))throw new Exception("External dependency");
            string rel=file.Substring(root.Length).Replace((char)92,'/');
            var pose=(double[])c.Transform2.ArrayData;
            if(rel=="stock/MR-1422-POST.SLDPRT"){rel=longPost+".SLDPRT";posts++;}
            else if(rel==joint || rel=="stock/MR-1422-DEPTH.SLDPRT" || rel=="stock/MR-1417-WAD-BOUND.SLDPRT"){
                if(pose[11]>.4){pose[11]+=rise;top++;}
            }
            else if(!new[]{"D39","HEX","STEM","LOCK4","WASHER","M8-NUT"}.Any(k=>rel==P+k+".SLDPRT"))
                pose[11]+=rise/2;
            Insert(rel,pose,true);
        }
        if(posts!=4||top!=6)throw new Exception("Frame grouping "+posts+" "+top);
        Audit(d,178);
        d.ShowNamedView2("",7);
        Save("assemblies/"+whole+".SLDASM");
        Save("exports/step/"+whole+".step");
    }
}
