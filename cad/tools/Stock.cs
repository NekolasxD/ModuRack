using System;
using System.IO;
using System.Linq;
using SolidWorks.Interop.sldworks;
partial class Rack
{
    const string P = "stock/MR-1400-";
    const string native = "assemblies/RATRACK-MR-0011-STOCK";
    static int[][] Sizes = { new[]{16,580,580}, new[]{16,600,580}, new[]{8,580,450}, new[]{12,580,580}, new[]{16,600,800} };
    static string Key(int[] v) { return P+v[0]+"U-"+v[1]+"-"+v[2]+"-"; }

    static void StockParts(int[] v)
    {
        int u=v[0], width=v[1], depth=v[2];
        double h=u*44.45;
        string key=Key(v);
        Section(true);
        End(key+"CROSS",depth-80);
        Begin();
        Rect(-5.55,0,18,h-1.2);
        for(int i=0;i<u;i++)
            foreach(double off in new[]{6.35,22.225,38.1})
                Rect(-4.75,44.45*i+off-.6-4.75,9.5,9.5);
        End(key+"FACE",2);
        Begin();
        Rect(0,0,30,h-1.2);
        foreach(double z in new[]{60.0,h/2,h-60}) O(15,z-.6,6.6);
        End(key+"RETURN",2);
        Begin();
        Rect(-width/2,100,width,depth);
        foreach(int sign in new[]{-1,1})
            foreach(int y in new[]{120,80+depth}) O(sign*(width/2-70),y,9);
        End(key+"TOP",18);
        Disk(key+"SPACER",18,6.4,width/2-287);
        Disk(key+"M6-SHANK",6,0,width/2-274);
    }

    static void Feet()
    {
        Disk(P+"D39",39,0,18);
        Disk(P+"HEX",16.17,0,11.6);
        Disk(P+"LOCK4",15.02,8.2,4);
    }

    const string R="stock/MR-1412-";
    const string target=R+"CORE.SLDASM", tm=R+"MASTER.SLDPRT", tf=R+"FRAME.SLDPRT";
    const string trial="assemblies/RATRACK-MR-1412-PENN";
    static void Redirect(string doc,string oldFile,string newFile)
    {
        string path=Path.GetFullPath(root+doc);
        var deps=(string[])sw.GetDocumentDependencies2(path,false,false,false);
        string prev=deps.First(s=>s.EndsWith(Path.GetFileName(oldFile),StringComparison.OrdinalIgnoreCase)
                                  && Path.IsPathRooted(s));
        if(!sw.ReplaceReferencedDocument(path,prev,Path.GetFullPath(root+newFile)))
            throw new Exception("Failed to redirect "+prev);
    }
    static void PennCore()
    {
        File.Copy(root+master,root+tm);
        File.Copy(root+frame,root+tf);
        File.Copy(root+core,root+target);
        Redirect(tf,master,tm);
        Redirect(target,frame,tf);
        var m=Open(tm);
        var f=Open(tf);
        var a=Open(target);
        Activate(m);
        var eq=m.GetEquationMgr();
        int i=Enumerable.Range(0,eq.GetCount()).First(j=>eq.get_Equation(j).StartsWith("\"Overall_Width\""));
        eq.set_Equation(i,eq.get_Equation(i).Split('=')[0]+"= 600mm");
        eq.EvaluateAll();
        Update(m,f,a);
        CheckCoreSize(f,a,600,580,12);
        foreach(var doc in new[]{m,f,a})
        {
            Activate(doc);
            int err=0,warn=0;
            if(!doc.Save3(1,ref err,ref warn)) throw new Exception("Save error "+err);
        }
    }

    static void PennParts()
    {
        Begin();
        Rect(-7,0,17,714.4);
        for(int i=0;i<16;i++)
            foreach(double off in new[]{7.95,23.825,39.7})
                Rect(-4.75,44.45*i+off-4.75,9.5,9.5);
        End(R+"FACE",2);
        Begin();
        Rect(0,0,32.5,714.4);
        for(int i=0;i<16;i++) O(16.5,23.83+44.45*i,5);
        End(R+"RETURN",2);
        Disk(R+"M4-SHANK",4,0,30);
        Disk(R+"M4-HEAD",7,0,4);
        Disk(R+"SEAT",10,4.3,3);
        Disk(R+"SPACER",15,4.5,15.45);
        Begin(); Rect(-7,-7,14,14); O(0,0,4.2); End(R+"NUT",5);
    }
    const string single="stock/MR-1414-R0863";
    static void RailPattern(bool face)
    {
        d.ClearSelection2(true);
        if(!d.Extension.SelectByRay(.1,face?-.010:.02,face?-.02:.012,0,face?0:-1,face?1:0,.0001,2,false,0,0))
            throw new Exception("Cannot find rail flange");
        sk=d.SketchManager;
        sk.InsertSketch(true);
        sk.AddToDB=true;
        var mu=(MathUtility)sw.GetMathUtility();
        var trans=sk.ActiveSketch.ModelToSketchTransform;
        for(int i=0;i<16;i++)
            foreach(double off in face?new[]{7.95,23.825,39.7}:new[]{23.83})
            {
                double[] p={(off+44.45*i)/1000,face?-.012:0,face?0:.0165};
                var q=(double[])((MathPoint)mu.CreatePoint(p)).MultiplyTransform(trans).ArrayData;
                if(face) Rect(q[0]*1000-4.75,q[1]*1000-4.75,9.5,9.5);
                else O(q[0]*1000,q[1]*1000,5);
            }
        Seal(face?"SK_CAGE":"SK_SIDE");
        var hole=d.FeatureManager.FeatureCut4(true,false,false,0,0,.003,0,false,false,false,false,0,0,false,false,false,false,false,true,true,false,false,false,0,0,false,false);
        if(hole==null) throw new Exception("Rail cut");
        hole.Name=face?"CAGE_48":"FACTORY_16";
    }
    static void CommercialRail()
    {
        Begin();
        double[] a={0,0,-2,-2,-19,-19,0},b={0,32.5,32.5,2,2,0,0};
        for(int i=1;i<a.Length;i++) L(a[i-1],b[i-1],a[i],b[i]);
        Extrude(714.4,"ANGLE");
        RailPattern(true);
        RailPattern(false);
        var eq=d.GetEquationMgr();
        foreach(string rule in new[]{"\"UnitPitch\"=44.45mm","\"RailUnits\"=16","\"EndAllowance\"=1.6mm",
            "\"RailLength\"=\"UnitPitch\"*\"RailUnits\"+2*\"EndAllowance\"","\"D1@ANGLE\"=\"RailLength\""})
            if(eq.Add2(-1,rule,true)<0) throw new Exception(rule);
        eq.EvaluateAll();
        var cp=d.Extension.get_CustomPropertyManager("");
        cp.Add3("Manufacturer",30,"Penn Elcom",1);
        cp.Add3("PartNumber",30,"R0863/2MM-16",1);
        cp.Add3("Classification",30,"Purchased steel rail - RATRACK reconstruction, bend radius unknown",1);
        if(((object[])((PartDoc)d).GetBodies2(0,false)).Length!=1) throw new Exception("Expected one solid");
        d.ShowNamedView2("",7);
        Save(single+".SLDPRT");
        Save("exports/step/RATRACK-MR-1414-R0863.step");
    }

    const string prototype="assemblies/RATRACK-MR-1415-CORE";
    static void PhysicalCore(bool verify)
    {
        Open(tm); var f=Open(tf);var a=Open(target);
        CheckCoreSize(f,a,600,580,12);
        if(verify) { Audit(Open(prototype+".SLDASM"),152);return; }
        var source=Open(trial+".SLDASM");
        Open(single+".SLDPRT");
        New(true);
        foreach(Component2 c in (object[])((AssemblyDoc)source).GetComponents(true))
        {
            if(c.IsSuppressed())continue;
            string file=c.GetPathName();
            if(!file.StartsWith(root,StringComparison.OrdinalIgnoreCase)) throw new Exception("External file");
            var pose=(double[])c.Transform2.ArrayData;
            string name=Path.GetFileNameWithoutExtension(file);
            if(name=="MR-1412-FACE"||name=="MR-1412-RETURN"||name=="MR-1412-SPACER")continue;
            if(name.EndsWith("-TOP")||name.EndsWith("-M8-HEAD")||name.EndsWith("-M8-SHANK")||
                ((name.EndsWith("-M8-NUT")||name.EndsWith("-WASHER"))&&pose[11]>.8))continue;
            Insert(file.Substring(root.Length),pose,true);
        }
        foreach(int sign in new[]{-1,1})
            foreach(int direction in new[]{-1,1})
            {
                double hand=sign*direction;
                double y=direction==1?.18:.612;
                Insert(single+".SLDPRT",new double[]{0,0,hand,sign,0,0,0,direction,0,
                    sign*.24455,y,hand>0?.0884:.8028,1,0,0,0},true);
                double sy=direction==1?196.5:595.5;
                foreach(double z in new[]{156.68,423.38,734.53})
                {
                    Put("stock/MR-1415-SHIM20",sign>0?244.55:-244.75,sy,z);
                    Put("stock/MR-1415-SHIM25",sign>0?244.75:-245,sy,z);
                    Put("stock/MR-1415-SLEEVE",sign>0?245:-260,sy,z);
                }
            }
        Audit(d,152);
        d.ShowNamedView2("",7);
        Save(prototype+".SLDASM");
        Save("exports/step/RATRACK-MR-1415-CORE.step");
    }

    // Construction edges only. No mass, BOM item or invented bracket solids.
    static void Zone(double x,double y,double z,double w,double length,double height)
    {
        double[] a={x,y,z}, span={w,length,height};
        for(int i=0;i<8;i++)
            for(int j=0;j<3;j++)
            {
                if((i&(1<<j))!=0) continue;
                var p=(double[])a.Clone();
                for(int k=0;k<3;k++) if((i&(1<<k))!=0) p[k]+=span[k];
                var q=(double[])p.Clone();q[j]+=span[j];
                var line=(SketchSegment)sk.CreateLine(p[0]/1000,p[1]/1000,p[2]/1000,q[0]/1000,q[1]/1000,q[2]/1000);
                if(line==null) throw new Exception("Reference edge");
                line.ConstructionGeometry=true;
            }
    }
    static Feature Layout(string name, Action draw)
    {
        d.ClearSelection2(true);
        sk=d.SketchManager;
        sk.Insert3DSketch(true);
        sk.AddToDB=true;
        draw();
        sk.AddToDB=false;
        sk.Insert3DSketch(true);
        var feature=(Feature)d.FeatureByPositionReverse(0);
        feature.Name=name;
        return feature;
    }
    const string slideAsm="assemblies/RATRACK-MR-1416-SLIDE";
    static void SetTravel(ModelDoc2 doc)
    {
        foreach(int pos in new[]{0,217,440,495}){
            string label="TRAVEL-"+pos;
            doc.ShowConfiguration2(label);
            if(doc.ConfigurationManager.ActiveConfiguration.Name!=label) throw new Exception(label);
            foreach(Component2 c in (object[])((AssemblyDoc)doc).GetComponents(true)){
                if(!c.Name2.Contains("1416-REFERENCE"))continue;
                int index=int.Parse(c.Name2.Split('-').Last())-1;
                bool active=new[]{0,217,440,495}[index]==pos;
                int rc=c.SetSuppression2(active?2:0);
                Console.WriteLine(label+" "+c.Name2+" result "+rc+" "+c.GetSuppression());
                if(c.IsSuppressed()==active) throw new Exception(label+" suppression "+rc);
            }
            if(!doc.ForceRebuild3(false))throw new Exception(label);
        }
        doc.ShowConfiguration2("TRAVEL-0");
    }

    static void SlideStudy()
    {
        Open(tm);Open(tf);Open(target);
        const string reference="stock/MR-1416-REFERENCE.SLDPRT";
        New();
        Layout("CHASSIS_AND_FACE_REFERENCE",delegate{
            Zone(-215,160,312.25,430,500,88);
            Zone(-241.3,158,312.25,482.6,2,88);
        });
        Save(reference);
        var source=Open(prototype+".SLDASM");
        New(true);
        int nf=0,nr=0;
        foreach(Component2 c in (object[])((AssemblyDoc)source).GetComponents(true))
        {
            if(c.IsSuppressed())continue;
            string file=c.GetPathName();
            if(!file.StartsWith(root,StringComparison.OrdinalIgnoreCase))throw new Exception("External dependency");
            double[] pose=(double[])c.Transform2.ArrayData;
            double[] b=(double[])c.GetBox(false,false);
            if(b[1]>=.17999 && b[4]<=.21251){pose[10]-=.020;nf++;}
            if(b[1]>=.57949 && b[4]<=.61201){pose[10]+=.010;nr++;}
            Insert(file.Substring(root.Length),pose,true);
        }
        if(nf!=44||nr!=44)throw new Exception("Banks "+nf+" "+nr);
        Audit(d,152);
        Layout("BAY_480_AND_SLOT_ALLOWANCES",delegate{
            Zone(-240,192.5,90,480,397,711.2);
            foreach(double x in new[]{-260,240}) Zone(x,192.5,90,20,397,711.2);
        });
        Layout("FRONT_REAR_PLANES_AND_CLEAR_OPENING",delegate{
            foreach(double y in new[]{160,620}){
                Zone(-225.55,y,90,451.1,2,711.2);
                foreach(double x in new[]{-232.55,232.55})
                    ((SketchSegment)sk.CreateLine(x/1000,y/1000,.09,x/1000,y/1000,.8012)).ConstructionGeometry=true;
            }
        });
        Layout("PROPOSED_CLOSED_BOUNDARY_AND_SERVICE",delegate{
            Zone(-300,0,50,600,750,791.2);
            Zone(-240,-335,90,480,495,711.2);
            Zone(-240,660,90,480,90,711.2);
        });
        Layout("IPC20_OUTER_13_AND_BRACKET_HEIGHT_49",delegate{
            foreach(double x in new[]{-228,215}) {
                Zone(x,160,334.2,13,500,45);
                Zone(x,160,332.2,13,500,49);
            }
        });
        var positions=new[]{0,217,440,495};
        foreach(int t in positions){
            var c=Insert(reference,new double[]{1,0,0,0,1,0,0,0,1,0,-t/1000.0,0,1,0,0,0},true);
            c.ExcludeFromBOM=true;
        }
        foreach(int t in positions) d.AddConfiguration3("TRAVEL-"+t,"","",0);
        SetTravel(d);
        d.ShowNamedView2("",7);
        Save(slideAsm+".SLDASM");
        Save("exports/step/RATRACK-MR-1416-SLIDE.step");
    }

    static void CompactRear(bool verify)
    {
        const string model="RATRACK-MR-1417-COMPACT";
        const string part="stock/MR-1417-WAD-BOUND";
        Open(tm);Open(tf);Open(target);
        if(verify){ Audit(Open("assemblies/"+model+".SLDASM"),152);return; }
        // Full external bound of the zinc angle, without optional cover or slot fixings.
        Begin(); Rect(0,0,29,29); End(part,29); Open(part+".SLDPRT");
        var source=Open(slideAsm+".SLDASM");
        source.ShowConfiguration2("TRAVEL-0");
        if(source.ConfigurationManager.ActiveConfiguration.Name!="TRAVEL-0")throw new Exception("Slide datum");
        New(true);
        int replaced=0;
        foreach(Component2 c in (object[])((AssemblyDoc)source).GetComponents(true)){
            if(c.IsSuppressed() || c.Name2.Contains("1416-REFERENCE"))continue;
            string file=c.GetPathName();
            if(!file.StartsWith(root,StringComparison.OrdinalIgnoreCase))throw new Exception("External dependency");
            double[] b=(double[])c.GetBox(false,false);
            if(file.Contains("ANGLE") && b[1]>.6399 && b[4]<.6801 && b[0]>-.2601 && b[3]<.2601){
                double x=b[0]>0?231:-260;
                double z=b[2]<.2?90:772.2;
                Insert(part+".SLDPRT", new double[]{1,0,0,0,1,0,0,0,1,x/1000,.6455,z/1000,1,0,0,0},true);
                replaced++;
            } else Insert(file.Substring(root.Length),(double[])c.Transform2.ArrayData,true);
        }
        if(replaced!=4)throw new Exception("Rear angles "+replaced);
        Audit(d,152);
        d.ShowNamedView2("",7);
        Save("assemblies/"+model+".SLDASM");
        Save("exports/step/"+model+".step");
    }

    // Side-view datums only. The physical bracket offset is unknown.
    static void IpcLayout(bool verify)
    {
        const string model="assemblies/RATRACK-MR-1418-IPC20.SLDASM";
        Open(tm);Open(tf);Open(target);
        d=Open(verify?model:"assemblies/RATRACK-MR-1417-COMPACT.SLDASM");
        string[] labels={"IPC20_OUTER_SLOT_CENTRE_PATHS","IPC20_INNER_PRINTED_AXES","IPC20_SECTION_BOUND"};
        if(!verify){
            const double front=160, z=90+6*44.45;
            Layout(labels[0],delegate{
                // Centre paths between the semicircular ends of the 30 x 5 slots.
                foreach(double x in new[]{-228,228})
                    foreach(double start in new[]{18.5,58.5,98.5,138.5,255.7,295.7,335.7,378,418,458}){
                        var line=(SketchSegment)sk.CreateLine(x/1000,(front+start+2.5)/1000,z/1000,
                            x/1000,(front+start+27.5)/1000,z/1000);
                        if(line==null)throw new Exception("IPC20 slot");
                        line.ConstructionGeometry=true;
                    }
            });
            Layout(labels[1],delegate{
                foreach(double sign in new[]{-1,1})
                    foreach(double axis in new[]{80,144,175,401,465}){
                        var line=(SketchSegment)sk.CreateLine(sign*.215,(front+axis)/1000,z/1000,
                            sign*.228,(front+axis)/1000,z/1000);
                        if(line==null)throw new Exception("IPC20 axis");
                        line.ConstructionGeometry=true;
                    }
            });
            Layout(labels[2],delegate{
                foreach(double x in new[]{-228,215})Zone(x,front,z-22.5,13,500,45);
            });
            Save(model);
        }
        int[] counts={20,10,24};
        for(int i=0;i<labels.Length;i++){
            Feature f=((AssemblyDoc)d).FeatureByName(labels[i]);
            var lines=(object[])((Sketch)f.GetSpecificFeature2()).GetSketchSegments();
            if(lines.Length!=counts[i] || lines.Cast<SketchSegment>().Any(l=>!l.ConstructionGeometry))
                throw new Exception(labels[i]);
            Console.WriteLine(labels[i]+" "+lines.Length);
        }
        Audit(d,152);
    }

    static void FrameKit(bool verify)
    {
        const string model="assemblies/RATRACK-MR-1419-I8.SLDASM";
        Open(tm);Open(tf);Open(target);
        d=Open(verify?model:"assemblies/RATRACK-MR-1417-COMPACT.SLDASM");
        string[] labels={"HEX5_ACCESS_AXES","M4_ROLL_IN_RESERVE","M8_FOOT_RESERVE"};
        if(!verify){
            Layout(labels[0],delegate{
                foreach(double x in new[]{-.28,.28})
                foreach(double y in new[]{.12,.66})
                foreach(double z in new[]{.07,.8212}){
                    double sy=y<.39?1:-1, sz=z<.4?1:-1;
                    var a=(SketchSegment)sk.CreateLine(x,y,z-.05*sz,x,y,z+.011*sz);
                    var b=(SketchSegment)sk.CreateLine(x,y-.05*sy,z,x,y+.011*sy,z);
                    if(a==null||b==null)throw new Exception("Driver axis");
                    a.ConstructionGeometry=b.ConstructionGeometry=true;
                }
            });
            // Two-sided worst case for longitudinal position, not a physical nut.
            Layout(labels[1],delegate{
                foreach(double x in new[]{-271.5,264})
                foreach(double y in new[]{176.5,605.5})
                foreach(double z in new[]{156.68,423.38,734.53})
                    Zone(x,y-23,z-6.4,7.5,46,12.8);
            });
            Layout(labels[2],delegate{
                foreach(double x in new[]{-230,230})
                foreach(double y in new[]{120,660})
                    Zone(x-23,y-6.4,54,46,12.8,7.5);
            });
            Save(model);
        }
        int[] counts={16,144,48};
        for(int i=0;i<labels.Length;i++){
            Feature f=((AssemblyDoc)d).FeatureByName(labels[i]);
            var lines=(object[])((Sketch)f.GetSpecificFeature2()).GetSketchSegments();
            if(lines.Length!=counts[i] || lines.Cast<SketchSegment>().Any(l=>!l.ConstructionGeometry))
                throw new Exception(labels[i]);
            Console.WriteLine(labels[i]+" "+lines.Length);
        }
        Audit(d,152);
    }

    static void WideSeat(bool verify)
    {
        const string model="RATRACK-MR-1420-SEAT";
        const string sleeve="stock/MR-1420-HPS16";
        const string shim="stock/MR-1420-624305106";
        Open(tm);Open(tf);Open(target);
        if(verify){ Audit(Open("assemblies/"+model+".SLDASM"),164);return; }
        Disk(sleeve,16,4.3,14);
        Disk(shim,10,5,1);
        Open(sleeve+".SLDPRT");Open(shim+".SLDPRT");
        var source=Open("assemblies/RATRACK-MR-1417-COMPACT.SLDASM");
        New(true);
        int replaced=0;
        foreach(Component2 c in (object[])((AssemblyDoc)source).GetComponents(true)){
            if(c.IsSuppressed())continue;
            string file=c.GetPathName();
            if(!file.StartsWith(root,StringComparison.OrdinalIgnoreCase))throw new Exception("External dependency");
            double[] pose=(double[])c.Transform2.ArrayData;
            if(file.EndsWith("MR-1415-SLEEVE.SLDPRT",StringComparison.OrdinalIgnoreCase)){
                bool right=pose[9]>0;
                pose[9]=right?.246:-.260;
                Insert(sleeve+".SLDPRT",pose,true);
                pose[9]=right?.245:-.246;
                Insert(shim+".SLDPRT",pose,true);
                replaced++;
            } else Insert(file.Substring(root.Length),pose,true);
        }
        if(replaced!=12)throw new Exception("Sleeves "+replaced);
        Audit(d,164);
        d.ShowNamedView2("",7);
        Save("assemblies/"+model+".SLDASM");
        Save("exports/step/"+model+".step");
    }

    static void Stock(string mode)
    {
        if(mode.StartsWith("stock-refine")){Refine(mode);return;}

        if(mode=="stock-compact" || mode=="stock-compact-check"){CompactRear(mode=="stock-compact-check");return;}
        if(mode=="stock-ipc" || mode=="stock-ipc-check"){IpcLayout(mode=="stock-ipc-check");return;}
        if(mode=="stock-kit" || mode=="stock-kit-check"){FrameKit(mode=="stock-kit-check");return;}
        if(mode=="stock-wide" || mode=="stock-wide-check"){WideSeat(mode=="stock-wide-check");return;}
        if(mode.StartsWith("stock-blind")){BlindBeam(mode);return;}
        if(mode.StartsWith("stock-joints")){BlindCore(mode);return;}
        if(mode.StartsWith("stock-whole")||mode.StartsWith("stock-fit")){WholeCore(mode);return;}
        if(mode=="stock-tooling"){Tooling();return;}
        if(mode.StartsWith("stock-cases")){CaseFit(mode);return;}
        if(mode=="stock-full") {
            Disk("stock/MR-1415-SHIM20",10,5,.20);
            Disk("stock/MR-1415-SHIM25",10,5,.25);
            Disk("stock/MR-1415-SLEEVE",12,4.3,15);
            PhysicalCore(false);return;
        }
        if(mode=="stock-coreonly"){PhysicalCore(false);return;}
        if(mode=="stock-reopen"){PhysicalCore(true);return;}
        if(mode=="stock-slide-check") {
            Open(tm); Open(tf); Open(target);
            var doc=Open(slideAsm+".SLDASM");
            foreach(int pos in new[]{0,217,440,495}){
                string label="TRAVEL-"+pos;
                doc.ShowConfiguration2(label);
                if(doc.ConfigurationManager.ActiveConfiguration.Name!=label || !doc.ForceRebuild3(false))
                    throw new Exception(label);
                var part=((object[])((AssemblyDoc)doc).GetComponents(true)).Cast<Component2>()
                    .Single(c=>!c.IsSuppressed() && c.Name2.Contains("1416-REFERENCE"));
                if(Math.Abs(((double[])part.Transform2.ArrayData)[10]*1000+pos)>.001 ||
                    !part.ExcludeFromBOM || ((PartDoc)part.GetModelDoc2()).GetBodies2(0,false)!=null)
                    throw new Exception(label+" reference");
                Audit(doc,153);
            }
            return;
        }
        if(mode=="stock-slide") { SlideStudy(); return; }
        if(mode=="stock-rail") { CommercialRail(); return; }
        if(mode=="stock-penn-core") { PennCore(); return; }
        if(mode=="stock-penn-parts") { PennParts(); return; }
        if(mode!="stock-parts") { BuildStock(mode); return; }
        foreach(var size in Sizes) StockParts(size);
        foreach(int sy in new[]{-1,1})
            foreach(int sz in new[]{-1,1})
            {
                Begin();
                double[] a={0,40,40,6,6,0,0}, b={0,0,6,6,40,40,0};
                for(int i=1;i<a.Length;i++) L(sy*a[i-1],sz*b[i-1],sy*a[i],sz*b[i]);
                End(P+"ANGLE"+sy+"Z"+sz,40);
            }
        Feet();
        Disk(P+"STEM",8,0,40);
        Disk(P+"WASHER",16,8.4,1.6);
        Disk(P+"M8-SHANK",8,0,35);
        Disk(P+"M8-HEAD",13,0,5);
        Disk(P+"M6-HEAD",10,0,6);
        Begin(); Rect(-7,-7,14,14); O(0,0,6.2); End(P+"M6-NUT",5);
        Begin(); Rect(-9,-7,18,14); O(0,0,8.2); End(P+"M8-NUT",5);
    }
    static void PlaceStock(int[] v, bool penn=false)
    {
        int u=v[0], width=v[1], depth=v[2];
        double h=u*44.45, top=130+h, x=width/2-40;
        string key=Key(v);
        Put(penn?target:core);
        Put(key+"TOP",0,0,top+4.8,"z");
        foreach(int sign in new[]{-1,1})
        {
            double foot=sign*(width/2-70);
            foreach(double y in new[]{120,80+depth})
            {
                Put(P+"D39",foot,y,-9.6,"z");
                Put(P+"HEX",foot,y,8.4,"z");
                Put(P+"STEM",foot,y,20,"z");
                Put(P+"LOCK4",foot,y,44.4,"z");
                Put(P+"WASHER",foot,y,48.4,"z");
                Put(P+"M8-NUT",foot,y,54,"z");
                Put(P+"M8-NUT",foot,y,top-9,"z");
                foreach(double off in new[]{0,1.6,3.2,22.8})
                    Put(P+"WASHER",foot,y,top+off,"z");
                Put(P+"M8-SHANK",foot,y,top-10.6,"z");
                Put(P+"M8-HEAD",foot,y,top+24.4,"z");
            }
            foreach(int up in new[]{-1,1})
                Put(P+"ANGLE"+(-sign)+"Z"+up,sign*x,100+depth,up==1?90:90+h,"y");
            double[] stations = penn ? new[]{156.68,423.38,734.53} : new[]{150,90+h/2,30+h};
            foreach(double z in stations)
            {
                Put(key+"CROSS",sign*(x+20),60+depth,z,"y");
                int up=z>90+h/2 && u!=8?-1:1;
                foreach(int dir in new[]{-1,1})
                    Put(P+"ANGLE"+dir+"Z"+up,sign*(x+20)-20,dir==1?140:60+depth,z+20*up);
            }
            foreach(bool front in new[]{true,false})
            {
                double y=front?180:depth+30, start=front?y:y-28;
                if(penn)
                {
                    if(sign>0) Put(R+"FACE",232.55,y+2,88.4,"y");
                    else {
                        string facePath=R+"FACE.SLDPRT";
                        if(!pool.ContainsKey(facePath)) { pool[facePath]=Open(facePath); Activate(d); }
                        Insert(facePath,new double[]{0,1,0,-1,0,0,0,0,1,-.23255,y/1000,.0884,1,0,0,0},true);
                    }
                    if(front) Put(R+"RETURN",sign>0?242.55:-244.55,y,88.4);
                    else Insert(R+"RETURN.SLDPRT",X(sign>0?.24455:-.24255,.612,.0884,-1),true);
                    double cy=front?y+16.5:y-14.5;
                    foreach(double z in stations)
                    {
                        Put(R+"M4-HEAD",sign>0?235.55:-239.55,cy,z);
                        Put(R+"M4-SHANK",sign>0?239.55:-269.55,cy,z);
                        Put(R+"SEAT",sign>0?239.55:-242.55,cy,z);
                        Put(R+"SPACER",sign>0?244.55:-260,cy,z);
                        Put(R+"NUT",sign>0?264:-269,cy,z);
                    }
                    continue;
                }
                if(sign>0) Put(key+"FACE",232.55,y+2,90.6,"y");
                else {
                    string p=key+"FACE.SLDPRT";
                    if(!pool.ContainsKey(p)) { pool[p]=Open(p); Activate(d); }
                    Insert(p,new double[]{0,1,0,-1,0,0,0,0,1,-.23255,y/1000,.0906,1,0,0,0},true);
                }
                Put(key+"RETURN",sign>0?245:-247,start,90.6);
                foreach(double z in new[]{150,90+h/2,30+h})
                {
                    Put(P+"M6-HEAD",sign>0?239:-245,start+15,z);
                    Put(key+"M6-SHANK",sign>0?245:-x-11,start+15,z);
                    Put(key+"SPACER",sign>0?247:-x,start+15,z);
                    Put(P+"M6-NUT",sign>0?x+4:-x-9,start+15,z);
                }
            }
        }
    }

    static void BuildStock(string mode)
    {
        if(mode=="stock-penn" || mode=="stock-penn-check")
        {
            Open(tm);
            var pf=Open(tf);
            var pa=Open(target);
            CheckCoreSize(pf,pa,600,580,12);
            if(mode=="stock-penn-check") { Audit(Open(trial+".SLDASM"),161); return; }
            New(true);
            PlaceStock(Sizes[1],true);
            Audit(d,161);
            d.ShowNamedView2("",7);
            Save(trial+".SLDASM");
            Save("exports/step/RATRACK-MR-1412-PENN.step");
            return;
        }
        var m=Open(master);
        var f=Open(frame);
        var a=Open(core);
        if(mode=="stock-check")
        {
            var saved=Open(native+".SLDASM");
            Audit(saved,246);
            return;
        }
        if(mode=="stock-native")
        {
            var source=Open(rack6);
            New(true);
            PlaceStock(Sizes[0]);
            Put(roof5,0,0,841.2,"z");
            foreach(Component2 c in (object[])((AssemblyDoc)source).GetComponents(true))
            {
                if(c.IsSuppressed()) continue;
                string path=c.GetPathName();
                if(!path.StartsWith(root,StringComparison.OrdinalIgnoreCase)) throw new Exception(path);
                if(new[]{"MR-0005","MR-2202","MR-1310"}.Contains(c.Name2.Substring(0,7))) continue;
                var copy=Insert(path.Substring(root.Length),(double[])c.Transform2.ArrayData,true);
                if(copy.ReferencedConfiguration!=c.ReferencedConfiguration)
                    copy.ReferencedConfiguration=c.ReferencedConfiguration;
            }
            Audit(d,246);
            d.ShowNamedView2("",7);
            Save(native+".SLDASM");
            Save("exports/step/RATRACK-MR-0012-NATIVE.step");
            return;
        }
        if(mode!="stock-sizes") throw new ArgumentException(mode);
        foreach(var size in Sizes.Skip(1).Concat(Sizes.Take(1)))
        {
            Activate(m);
            var eq=m.GetEquationMgr();
            int[] targets={size[1],size[2],size[0]-4};
            int k=0;
            foreach(string n in new[]{"Overall_Width","Core_Depth","Required_Usable_U"})
            {
                int i=Enumerable.Range(0,eq.GetCount()).First(j=>eq.get_Equation(j).StartsWith("\""+n+"\""));
                eq.set_Equation(i,eq.get_Equation(i).Split('=')[0]+"= "+targets[k]+(k<2?"mm":""));
                k++;
            }
            eq.EvaluateAll();
            Update(m,f,a);
            CheckCoreSize(f,a,targets[0],targets[1],targets[2]);
            New(true);
            PlaceStock(size);
            Audit(d);
            d.ShowNamedView2("",7);
            Save("exports/step/RATRACK-MR-1410-"+string.Join("-",size)+".step");
            sw.CloseDoc(d.GetTitle());
            pool.Clear();
        }
    }
}
