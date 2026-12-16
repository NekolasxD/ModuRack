using System;
using System.Linq;
using SolidWorks.Interop.sldworks;
partial class Rack
{
    const string footPlate=A+"MR-9101-PLATE", bossFoot=A+"MR-9102-BOSS", padFoot=A+"MR-9103-LEVELER", skirt=A+"MR-9104-SKIRT";
    const string roof5=E+"MR-4103-ROOF", table5=T+"MR-7101-TABLE", spacer5=T+"MR-7102-COLLAR", longBolt=S+"MR-0130-M8X20";
    static void SupportParts()
    {
        Begin();
        Rect(-42,-19,84,38);
        O(0,0,10);
        foreach(int x in new[]{-30,30}) O(x,0,9);
        End(footPlate,5);
        Disk(bossFoot,24,10,10);
        Begin();
        O(0,0,40);
        Extrude(12,"PAD");
        SketchAgain();
        O(0,0,10);
        Extrude(49,"M10_ENVELOPE");
        Save(padFoot+".SLDPRT");
        Disk(skirt,46,41,12);
        foreach(bool upper in new[]{false,true})
        {
            Begin();
            Rect(-290,upper?100:24,580,upper?580:656);
            foreach(int x in new[]{-220,220})
                foreach(int y in new[]{120,660}) O(x,y,upper?9:24);
            End(upper?table5:roof5,upper?6:3);
        }
        Disk(spacer5,20,9,5);
        Begin();
        O(0,0,13);
        Extrude(5,"HEAD");
        SketchAgain();
        O(0,0,8);
        Extrude(25,"M8_ENVELOPE");
        Save(longBolt+".SLDPRT");
    }
    static void VerticalNut(int x,int y,double z,int sign)
    {
        Insert(S+"MR-0127-T8-NUT.SLDPRT",new double[]{0,0,sign,0,1,0,-sign,0,0,x*.001,y*.001,z*.001,1,0,0,0},true);
    }
    static void Supports()
    {
        Open(master);
        Open(S+"MR-0127-T8-NUT.SLDPRT");
        New(true);
        Put(core);
        Put(roof5,0,0,841.2,"z");
        Put(table5,0,0,846.2,"z");
        foreach(int x in new[]{-220,220})
            foreach(int y in new[]{120,660})
            {
                Put(footPlate,x,y,45,"z");
                Put(bossFoot,x,y,35,"z");
                Put(padFoot,x,y,0,"z");
                Put(skirt,x,y,0,"z");
                foreach(int i in new[]{x-30,x+30})
                {
                    Put(S+"MR-0126-M8X14",i,y,40,"z");
                    VerticalNut(i,y,54,1);
                }
                Put(spacer5,x,y,841.2,"z");
                Put(longBolt,x,y,857.2,"down");
                VerticalNut(x,y,837.2,-1);
            }
        Audit(d, 64);
        Save("assemblies/MR-0005-SUPPORTS.SLDASM");
    }

    const string rear5=E+"MR-4102-REAR", pdu5=B+"MR-8101-PDU", ctrl5=B+"MR-8102-CONTROL";
    const string sleeve5=B+"MR-8103-SLEEVE", rearBolt=S+"MR-0131-M4X18";
    const string supports5="assemblies/MR-0005-SUPPORTS.SLDASM", rack6="assemblies/RATRACK-MR-0006-MOUNTED.SLDASM";
    static void RearParts()
    {
        Begin();
        Rect(-290,50,580,791.2);
        foreach(int x in new[]{-252,-188,188,242})
            foreach(int z in x<0?new[]{174,736}:new[]{304,416}) O(x,z,4.6);
        End(rear5,4);
        foreach(bool pdu in new[]{true,false})
        {
            int pitch=pdu?32:27, height=pdu?590:140;
            Begin();
            Rect(-pitch-8,0,2*pitch+16,height);
            foreach(int x in new[]{-pitch,pitch})
            {
                foreach(int z in new[]{14,height-14}) O(x,z,4);
                foreach(int z in new[]{36,height-36}) Rect(x-2,z-6,4,12);
            }
            End(pdu?pdu5:ctrl5,4);
        }
        Disk(sleeve5,12,4.6,10);
        Begin();
        O(0,0,8);
        Extrude(4,"HEAD");
        SketchAgain();
        O(0,0,4);
        Extrude(22,"M4_ENVELOPE");
        Save(rearBolt+".SLDPRT");
    }
    static void Mounted()
    {
        Open(master);
        var source=Open(rack3);
        if(!source.ShowConfiguration2("FULL-STUDY") && source.ConfigurationManager.ActiveConfiguration.Name!="FULL-STUDY")
            throw new Exception("Missing full configuration");
        var panels=Open(E+"MR-4000-PANELS.SLDASM");
        New(true);
        Put(supports5);
        foreach(var sourceDoc in new[]{source,panels})
            foreach(Component2 c in (object[])((AssemblyDoc)sourceDoc).GetComponents(true))
            {
                if(c.IsSuppressed()) continue;
                string id=c.Name2.Substring(0,7);
                if(new[]{"MR-1300","MR-4000","MR-4002","MR-4003","MR-9001","MR-7001","MR-8001","MR-8002"}.Contains(id)) continue;
                string path=c.GetPathName();
                if(!path.StartsWith(root,StringComparison.OrdinalIgnoreCase)) throw new Exception(path);
                var part=Insert(path.Substring(root.Length),(double[])c.Transform2.ArrayData,true);
                if(part.ReferencedConfiguration!=c.ReferencedConfiguration) part.ReferencedConfiguration=c.ReferencedConfiguration;
            }
        Put(rear5,0,750,0,"y");
        Put(pdu5,-220,736,160,"y");
        Put(ctrl5,215,736,290,"y");
        Put(B+"MR-8001-PDU-SPACE",-240,690,160);
        Put(B+"MR-8002-CONTROL-SPACE",200,672,290);
        foreach(int x in new[]{-252,-188,188,242})
            foreach(int z in x<0?new[]{174,736}:new[]{304,416})
            {
                Put(sleeve5,x,746,z,"y");
                Put(rearBolt,x,754,z,"y");
            }
        Audit(d, 309);
        d.ShowNamedView2("",7);
        Save(rack6);
    }

    static void SupportExports()
    {
        Open(master);
        foreach(string path in new[]{supports5,rack6,skirt+".SLDPRT"})
        {
            d=Open(path);
            Activate(d);
            string name=System.IO.Path.GetFileNameWithoutExtension(path);
            if(path.EndsWith("ASM"))
            {
                Audit(d);
                Save("exports/step/"+name+".step");
            }
            else Save("exports/stl/"+name+".STL");
        }
    }
}
