using System;
using System.IO;
using System.Linq;
using SolidWorks.Interop.sldworks;

partial class Rack
{
    const string railBeam="stock/MR-1421-TRANSVERSE.SLDPRT";
    const string joint="assemblies/RATRACK-MR-1421-BLIND.SLDASM";
    static void DriverHoles(int axis)
    {
        d.ClearSelection2(true);
        bool vertical=axis==2;
        if(!d.Extension.SelectByRay(.100,vertical?.012:-.030,vertical?-.030:.012,
                0,vertical?0:1,vertical?1:0,.0001,2,false,0,0))
            throw new Exception("Driver plane");
        sk=d.SketchManager;
        sk.InsertSketch(true);
        sk.AddToDB=true;
        var mu=(MathUtility)sw.GetMathUtility();
        foreach(double x in new[]{.020,.580}){
            double[] p={x,vertical?0:-.020,vertical?-.020:0};
            var q=(double[])((MathPoint)mu.CreatePoint(p)).MultiplyTransform(sk.ActiveSketch.ModelToSketchTransform).ArrayData;
            O(q[0]*1000,q[1]*1000,7);
        }
        Seal("SK_KEY_"+axis);
        var cut=d.FeatureManager.FeatureCut4(true,false,false,0,0,.028,0,false,false,false,false,0,0,false,false,false,false,false,true,true,false,false,false,0,0,false,false);
        if(cut==null)throw new Exception("Driver cut");
        cut.Name="KEY_"+axis;
    }
    static void BlindBeam(string mode)
    {
        if(mode=="stock-blind"){
            Section(true,sharedLip);
            Extrude(600,"TRANSVERSE");
            DriverHoles(1);DriverHoles(2);
            Save(railBeam);
        }
        Open(railBeam);Open(bolt);
        if(mode=="stock-blind-check"){Audit(Open(joint),5);return;}
        New(true);
        var beam=Insert(railBeam,new double[]{1,0,0,0,1,0,0,0,1,0,0,0,1,0,0,0},true);
        foreach(double x in new[]{.020,.580})
            foreach(int axis in new[]{1,2})AddBolt(beam,x,0,0,axis,1,.0045);
        Audit(d,5);
        Save(joint);
        Save("exports/step/RATRACK-MR-1421-BLIND.step");
    }
    const string updated="RATRACK-MR-1422-BLIND-CORE";
    static void BlindCore(string mode)
    {
        const string post="stock/MR-1422-POST", depth="stock/MR-1422-DEPTH";
        Open(tm);var frameDoc=Open(tf);var linked=Open(target);
        CheckCoreSize(frameDoc,linked,600,580,12);
        double[] limits=(double[])((PartDoc)frameDoc).GetPartBox(true);
        double h=Math.Round((limits[5]-limits[2])*1000-80,3);
        if(mode=="stock-joints"){
            Section(true);End(post,h);
            Section(true);End(depth,Math.Round((limits[4]-limits[1])*1000-80,3));
        }
        Open(joint);
        if(mode=="stock-joints-check"){Audit(Open("assemblies/"+updated+".SLDASM"),178);return;}
        var source=Open("assemblies/RATRACK-MR-1420-SEAT.SLDASM");
        New(true);
        int n=0,feet=0;
        foreach(Component2 c in (object[])((AssemblyDoc)source).GetComponents(true)){
            if(c.IsSuppressed())continue;
            string file=c.GetPathName();
            if(!file.StartsWith(root,StringComparison.OrdinalIgnoreCase))throw new Exception("External dependency");
            string rel=file.Substring(root.Length).Replace((char)92,'/');
            if(rel==target){n++;continue;}
            if(rel==P+"M8-NUT.SLDPRT")feet++;
        }
        Console.WriteLine("Replaced "+n+" feet "+feet);
        if(n!=1||feet!=4)throw new Exception("Source hardware mismatch");
        foreach(double sy in new[]{1.0,-1.0})
            foreach(double sz in new[]{1.0,-1.0}){
                double sx=sy*sz;
                Insert(joint,new double[]{sx,0,0,0,sy,0,0,0,sz,-.3*sx,sy>0?.120:.660,sz>0?.070:.8212,1,0,0,0},true);
            }
        foreach(double x in new[]{-280.0,280.0}){
            foreach(double y in new[]{120.0,660.0})Put(post,x,y,90,"z");
            foreach(double z in new[]{70.0,821.2})Put(depth,x,640,z,"y");
        }
        foreach(Component2 c in (object[])((AssemblyDoc)source).GetComponents(true)){
            if(c.IsSuppressed())continue;
            string rel=c.GetPathName().Substring(root.Length).Replace((char)92,'/');
            if(rel==target)continue;
            var pose=(double[])c.Transform2.ArrayData;
            if(rel==P+"M8-NUT.SLDPRT")pose[11]+=.0005;
            Insert(rel,pose,true);
        }
        Audit(d,178);
        d.ShowNamedView2("",7);
        Save("assemblies/"+updated+".SLDASM");
        Save("exports/step/"+updated+".step");
    }
}
