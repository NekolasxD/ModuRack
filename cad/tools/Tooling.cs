using System;
using System.IO;
using SolidWorks.Interop.sldworks;

partial class Rack
{
    // Local X is build height, Z along the beam, Y across the two fences.
    static void DrillGuide(int number,double diameter)
    {
        const double half=20.2, wall=4, stop=5, length=55;
        string id="MR-"+number+(number==1425?"-MARK":"-BUSH");
        Begin();
        Rect(-half-wall,-stop,2*(half+wall),length+stop);
        O(0,20,diameter);
        Extrude(10,"GUIDE_BASE");
        d.ClearSelection2(true);
        if(!d.Extension.SelectByRay(.020,0,.003,-1,0,0,.0001,2,false,0,0))throw new Exception("Jig face");
        sk=d.SketchManager;
        sk.InsertSketch(true);
        sk.AddToDB=true;
        var mu=(MathUtility)sw.GetMathUtility();
        var tx=sk.ActiveSketch.ModelToSketchTransform;
        double a=half+wall;
        double[,] outline={{-a,-stop},{a,-stop},{a,length},{half,length},{half,0},{-half,0},{-half,length},{-a,length},{-a,-stop}};
        double[] prev=null;
        for(int i=0;i<outline.GetLength(0);i++){
            var p=new double[]{.010,outline[i,0]/1000,outline[i,1]/1000};
            var q=(double[])((MathPoint)mu.CreatePoint(p)).MultiplyTransform(tx).ArrayData;
            if(prev!=null)L(prev[0]*1000,prev[1]*1000,q[0]*1000,q[1]*1000);
            prev=q;
        }
        Extrude(14,"END_STOP_AND_FENCES");
        Save("stock/"+id+".SLDPRT");
        Save("exports/step/RATRACK-"+id+".step");
    }

    static void Tooling(){
        DrillGuide(1425,3.2);
        DrillGuide(1426,11.8);
    }
}
