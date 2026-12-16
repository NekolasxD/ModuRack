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
    static void Stock(string mode)
    {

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
