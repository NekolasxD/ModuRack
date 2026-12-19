using System;
using System.IO;
using SolidWorks.Interop.sldworks;

partial class Rack
{
    const string refined="stock/MR-1430-";
    const string refinedCore="RATRACK-MR-1430-CORE";
    const double sharedLip=4.5;
    static void Refine(string mode)
    {
        if(mode.StartsWith("stock-refine-730")){
            if(mode.Contains("options"))Options(mode.EndsWith("-check"),true);
            else Raised(mode);
            return;
        }
        if(mode.StartsWith("stock-refine-options")){Options(mode.EndsWith("-check"));return;}
        if(mode=="stock-refine-gusset"){Gusset();return;}
        if(mode.StartsWith("stock-refine-pad")){AdjustFoot(mode.Replace("refine-",""));return;}
        string path="assemblies/"+refinedCore+".SLDASM";
        if(mode=="stock-refine-check"){Audit(Open(path),166);return;}
        if(mode=="stock-refine"){
            Section(true,sharedLip,8);End(refined+"POST",720);
            Section(true,sharedLip,8);End(refined+"DEPTH",500);
            Section(true,sharedLip,6.8);End(refined+"SUPPORT",500);
            Disk(refined+"FLANGE",9.4,0,2.2);
        }
        foreach(string part in new[]{"POST","DEPTH","SUPPORT","FLANGE"})Open(refined+part+".SLDPRT");
        var source=Open("assemblies/"+whole+".SLDASM");
        New(true);
        foreach(Component2 c in (object[])((AssemblyDoc)source).GetComponents(true)){
            if(c.IsSuppressed())continue;
            string file=c.GetPathName();
            if(!file.StartsWith(root,StringComparison.OrdinalIgnoreCase))throw new Exception("External dependency");
            string rel=file.Substring(root.Length).Replace((char)92,'/');
            var pose=(double[])c.Transform2.ArrayData;
            int side=Math.Sign(pose[9]);
            if(rel==longPost+".SLDPRT")rel=refined+"POST.SLDPRT";
            if(rel=="stock/MR-1422-DEPTH.SLDPRT")rel=refined+"DEPTH.SLDPRT";
            if(rel.EndsWith("-CROSS.SLDPRT"))rel=refined+"SUPPORT.SLDPRT";
            if(rel==R+"SEAT.SLDPRT")continue;
            if(rel==R+"NUT.SLDPRT")pose[9]+=side*(sharedLip-4)/1000;
            if(rel==R+"M4-HEAD.SLDPRT"){
                rel=refined+"FLANGE.SLDPRT";
                pose[9]=side>0?.24035:-.24255;
            }
            if(rel==R+"M4-SHANK.SLDPRT")pose[9]+=side*.003;
            Insert(rel,pose,true);
        }
        Audit(d,166);
        d.ShowNamedView2("",7);
        Save(path);
        Save("exports/step/"+refinedCore+".step");
    }
    static double[] OnFace(double x,double y,double z)
    {
        var mu=(MathUtility)sw.GetMathUtility();
        return (double[])((MathPoint)mu.CreatePoint(new double[]{x/1000,y/1000,z/1000})).MultiplyTransform(sk.ActiveSketch.ModelToSketchTransform).ArrayData;
    }
    static void FaceSketch(double x,double y,double z,int a,int b,int c)
    {
        d.ClearSelection2(true);
        if(!d.Extension.SelectByRay(x/1000,y/1000,z/1000,a,b,c,.0001,2,false,0,0))throw new Exception("Face");
        sk=d.SketchManager;sk.InsertSketch(true);sk.AddToDB=true;
    }
    static void Gusset()
    {
        Begin();
        L(0,0,100,0);L(100,0,100,8);L(100,8,8,8);
        L(8,8,8,100);L(8,100,0,100);L(0,100,0,0);
        Extrude(34,"LEGS");
        for(int i=0;i<2;i++){
            FaceSketch(20,i==0?-5:45,i==0?45:-5,0,1-i,i);
            foreach(double s in new[]{35.0,80.0}){
                var p=OnFace(20,i==0?0:s,i==0?s:0);
                O(1000*p[0],1000*p[1],6.6);
            }
            Seal("SK_M6_"+i);
            var cut=d.FeatureManager.FeatureCut4(true,false,false,0,0,.009,0,false,false,false,false,0,0,false,false,false,false,false,true,true,false,false,false,0,0,false,false);
            if(cut==null)throw new Exception("M6");
            cut.Name="M6_"+i;
        }
        FaceSketch(50,4,50,-1,0,0);
        var a=OnFace(34,0,0);var b=OnFace(34,100,0);var c=OnFace(34,0,100);
        foreach(var pair in new[]{new[]{a,b},new[]{b,c},new[]{c,a}})
            L(1000*pair[0][0],1000*pair[0][1],1000*pair[1][0],1000*pair[1][1]);
        Extrude(6,"WEB");
        Save("stock/MR-1431-GUSSET.SLDPRT");
        Save("exports/step/RATRACK-MR-1431-GUSSET.step");
    }
    static void SixSides(double af)
    {
        double r=af/Math.Sqrt(3);
        for(int i=0;i<6;i++){
            double t=i*Math.PI/3,u=(i+1)*Math.PI/3;
            L(r*Math.Cos(t),r*Math.Sin(t),r*Math.Cos(u),r*Math.Sin(u));
        }
    }
    static void AdjustFoot(string mode)
    {
        const string prefix="stock/MR-1432-";
        const string path="assemblies/RATRACK-MR-1432-FOOT.SLDASM";
        if(mode=="stock-pad-check"){Audit(Open(path),5);return;}
        if(mode=="stock-pad"){
            Begin();O(0,0,56);SixSides(13.4);Extrude(24,"ASA_SOCKET");
            FaceSketch(34,18,0,-1,0,0);
            var center=OnFace(24,0,0);O(1000*center[0],1000*center[1],56);
            Extrude(6,"BASE");
            Save(prefix+"CUP.SLDPRT");Save("exports/step/RATRACK-MR-1432-CUP.step");
            Begin();SixSides(13);O(0,0,8);End(prefix+"COUPLER",24);
            Disk(prefix+"ROD",8,0,50);Disk(prefix+"TPU",56,0,3);
        }
        New(true);
        Put(prefix+"ROD",0,0,10,"z");
        Put(prefix+"COUPLER",0,0,-.6,"z");
        Open(prefix+"CUP.SLDPRT");Activate(d);
        Insert(prefix+"CUP.SLDPRT",new double[]{0,0,-1,-1,0,0,0,1,0,0,0,.0234,1,0,0,0},true);
        Put(prefix+"TPU",0,0,-9.6,"z");
        Put(P+"M8-NUT",0,0,54.5,"z");
        Audit(d,5);Save(path);Save("exports/step/RATRACK-MR-1432-FOOT.step");
    }
    const double postHeight=730, lift=(postHeight-720)/1000;
    const string raisedCore="RATRACK-MR-1434-CORE";
    static void Raised(string mode)
    {
        const string post="stock/MR-1434-POST";
        const string path="assemblies/"+raisedCore+".SLDASM";
        if(mode.EndsWith("-check")){Audit(Open(path),166);return;}
        if(mode=="stock-refine-730"){Section(true,sharedLip,8);End(post,postHeight);}
        Open(post+".SLDPRT");
        var source=Open("assemblies/"+refinedCore+".SLDASM");
        New(true);
        int posts=0,upper=0,middle=0;
        foreach(Component2 c in (object[])((AssemblyDoc)source).GetComponents(true)){
            if(c.IsSuppressed())continue;
            string file=c.GetPathName();
            if(!file.StartsWith(root,StringComparison.OrdinalIgnoreCase))throw new Exception("External dependency");
            string rel=file.Substring(root.Length).Replace((char)92,'/');
            var pose=(double[])c.Transform2.ArrayData;
            if(rel==refined+"POST.SLDPRT"){rel=post+".SLDPRT";posts++;}
            else if(rel==joint || rel==refined+"DEPTH.SLDPRT" || rel=="stock/MR-1417-WAD-BOUND.SLDPRT"){
                if(pose[11]>.4){pose[11]+=lift;upper++;}
            } else if(!rel.StartsWith(P) || rel.Contains("ANGLE") || rel.Contains("CROSS")){
                pose[11]+=lift/2;middle++;
            }
            Insert(rel,pose,true);
        }
        Console.WriteLine("Groups "+posts+" "+upper+" "+middle);
        if(posts!=4||upper!=6||middle!=106)throw new Exception("Placement groups");
        Audit(d,166);d.ShowNamedView2("",7);
        Save(path);Save("exports/step/"+raisedCore+".step");
    }
    static void Options(bool check,bool raised=false)
    {
        string model=raised?"RATRACK-MR-1435-OPTIONS":"RATRACK-MR-1433-OPTIONS";
        string targetPath="assemblies/"+model+".SLDASM";
        if(check){Audit(Open(targetPath),178);return;}
        const string foot="assemblies/RATRACK-MR-1432-FOOT.SLDASM";
        const string rib="stock/MR-1431-GUSSET.SLDPRT";
        Open(foot);Open(rib);
        var source=Open("assemblies/"+(raised?raisedCore:refinedCore)+".SLDASM");
        New(true);
        foreach(Component2 c in (object[])((AssemblyDoc)source).GetComponents(true)){
            if(c.IsSuppressed())continue;
            string file=c.GetPathName();
            if(!file.StartsWith(root,StringComparison.OrdinalIgnoreCase))throw new Exception("External dependency");
            string rel=file.Substring(root.Length).Replace((char)92,'/');
            if(rel==P+"M8-NUT.SLDPRT"||rel==P+"D39.SLDPRT"||rel==P+"HEX.SLDPRT"||rel==P+"STEM.SLDPRT")continue;
            Insert(rel,(double[])c.Transform2.ArrayData,true);
        }
        foreach(double x in new[]{-1.0,1.0})
            foreach(double y in new[]{-1.0,1.0}){
                Insert(foot,new double[]{1,0,0,0,1,0,0,0,1,.230*x,y>0?.120:.660,0,1,0,0,0},true);
                Insert(rib,new double[]{-y,0,0,0,y,0,0,0,-1,.280*x+.020*y,y>0?.140:.640,.40778+(raised?lift/2:0),1,0,0,0},true);
            }
        Audit(d,178);
        d.ShowNamedView2("",7);
        Save(targetPath);
        Save("exports/step/"+model+".step");
    }
}
