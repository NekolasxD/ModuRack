using System;
using System.IO;
using System.Linq;
using SolidWorks.Interop.sldworks;
partial class Rack
{
    const string shortCase="stock/MR-1427-2U-2504.SLDPRT", tallCase="stock/MR-1428-4U-4508.SLDPRT";
    const string trialCase="assemblies/RATRACK-MR-1429-EARS.SLDASM";

    static void CaseBody(bool tall)
    {
        double h=tall?177.6:88.8;
        // Projected estimates only. Confirm with manufacturer before use.
        double pitch=tall?101.6:57.2;
        Begin();
        Rect(-239.8,-h/2,479.6,h);
        foreach(double y in new[]{-231.3,231.3})
        foreach(double z in new[]{-pitch/2,pitch/2}){
            foreach(double v in new[]{-3.5,3.5}) L(y-1.5,z+v,y+1.5,z+v);
            foreach(double sign in new[]{-1,1}){
                double a=(y+sign*1.5)/1000;
                if(sk.Create3PointArc(a,(z-3.5)/1000,0,a,(z+3.5)/1000,0,(y+sign*5)/1000,z/1000,0)==null)
                    throw new Exception("Ear slot");
            }
        }
        Extrude(2,"PROVISIONAL_FACE");
        d.ClearSelection2(true);
        if(!d.Extension.SelectByRay(.020,0,0,-1,0,0,.0001,2,false,0,0))throw new Exception("Face plane");
        sk=d.SketchManager;
        sk.InsertSketch(true);
        sk.AddToDB=true;
        var mu=(MathUtility)sw.GetMathUtility();
        var tx=sk.ActiveSketch.ModelToSketchTransform;
        var p=(double[])((MathPoint)mu.CreatePoint(new double[]{.002,.214,h/2000})).MultiplyTransform(tx).ArrayData;
        double a1=Math.Abs(p[0])*1000,a2=Math.Abs(p[1])*1000;
        Rect(-a1,-a2,2*a1,2*a2);
        Extrude(480,"BODY_BOUND");
        string file=tall?tallCase:shortCase;
        var cp=d.Extension.get_CustomPropertyManager("");
        cp.Add3("Status",30,"Independent study only. Slots and face thickness provisional. No side pattern.",1);
        Save(file);
        Save("exports/step/RATRACK-"+Path.GetFileNameWithoutExtension(file)+".step");
    }

    static void CaseFit(string mode)
    {
        if(mode=="stock-cases"){CaseBody(false);CaseBody(true);}
        if(mode=="stock-cases-check"){Audit(Open(trialCase),181);return;}
        string path="assemblies/"+whole+".SLDASM";
        Open(path);Open(shortCase);Open(tallCase);
        New(true);
        Insert(path,new double[]{1,0,0,0,1,0,0,0,1,0,0,0,1,0,0,0},true);
        foreach(bool tall in new[]{false,true}){
            double z=(94.4+(tall?10:6)*44.45)/1000;
            Insert(tall?tallCase:shortCase,new double[]{0,1,0,-1,0,0,0,0,1,0,.158,z,1,0,0,0},true);
            Layout(tall?"IPC20_4U_OUTER_BOUND":"IPC20_2U_OUTER_BOUND",delegate{
                foreach(double x in new[]{-227,214})Zone(x,160,z*1000-22.5,13,500,45);
            });
        }
        Audit(d,181);
        d.ShowNamedView2("",7);
        Save(trialCase);
        Save("exports/step/RATRACK-MR-1429-EARS.step");
    }
}
