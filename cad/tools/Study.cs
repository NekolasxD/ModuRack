using System;
using System.IO;
using System.Linq;
using SolidWorks.Interop.sldworks;
using System.Collections.Generic;

partial class Rack
{
    static SketchManager sk;
    static void Begin()
    {
        New();
        Feature f = (Feature)d.FirstFeature();
        while (f.GetTypeName2() != "RefPlane")
            f = (Feature)f.GetNextFeature();
        f.Select2(false, 0);
        sk = d.SketchManager;
        sk.InsertSketch(true);
        sk.AddToDB = true;
        sk.DisplayWhenAdded = false;
    }

    static void Rect(double x, double y, double w, double h)
    {
        sk.CreateCornerRectangle(x / 1000, y / 1000, 0, (x + w) / 1000, (y + h) / 1000, 0);
    }

    static void O(double x, double y, double dia)
    {
        sk.CreateCircleByRadius(x / 1000, y / 1000, 0, dia / 2000);
    }

    static void L(double x, double y, double a, double b)
    {
        sk.CreateLine(x / 1000, y / 1000, 0, a / 1000, b / 1000, 0);
    }

    static void End(string name, double depth)
    {
        sk.DisplayWhenAdded = true;
        sk.AddToDB = false;
        sk.InsertSketch(true);
        Feature f = (Feature)d.FeatureByPositionReverse(0);
        f.Name = "SECTION";
        f.Select2(false, 0);
        if (depth > 0)
        {
            Feature boss = d.FeatureManager.FeatureExtrusion2(true, false, false, 0, 0, depth / 1000, 0, false, false, false, false, 0, 0, false, false, false, false, true, true, true, 0, 0, false);
            if (boss == null)
                throw new Exception(name + " extrusion");
            boss.Name = "LENGTH";
        }
        else
            f.Select2(false, 0);
        Save(name + (depth > 0 ? ".SLDPRT" : ".SLDLFP"));
        if (depth > 0)
            Console.WriteLine(string.Join(",", ((double[])((PartDoc)d).GetPartBox(true)).Select(v => Math.Round(v * 1000, 3))));
        sw.CloseDoc(d.GetTitle());
    }

    static void Section(bool large = false)
    {
        Begin();
        double[] x =
        {
            -10,
            -3,
            -3,
            -6,
            -3,
            3,
            6,
            3,
            3,
            10
        }, y =
        {
            10,
            10,
            8,
            8,
            4,
            4,
            8,
            8,
            10,
            10
        };
        if (large)
        {
            x = new double[]
            {
                -20,
                -4,
                -4,
                -9,
                -6,
                6,
                9,
                4,
                4,
                20
            };
            y = new double[]
            {
                20,
                20,
                16,
                16,
                7,
                7,
                16,
                16,
                20,
                20
            };
        }

        for (int j = 0; j < 4; j++)
        {
            for (int i = 1; i < x.Length; i++)
                L(x[i - 1], y[i - 1], x[i], y[i]);
            for (int i = 0; i < x.Length; i++)
            {
                double t = x[i];
                x[i] = y[i];
                y[i] = -t;
            }
        }

        O(0, 0, large ? 8 : 4.2);
    }

    static ModelDoc2 Open(string p)
    {
        int e = 0, w = 0;
        var m = (ModelDoc2)sw.OpenDoc6(Path.GetFullPath(root + p), p.EndsWith("ASM") ? 2 : 1, 1, "", ref e, ref w);
        if (m == null)
            throw new Exception(p + " open " + e);
        return m;
    }

    static Dictionary<string, ModelDoc2> pool = new Dictionary<string, ModelDoc2>();
    // Local +X is the extrusion axis. The first template plane spans Y and Z.
    // Transform translations use metres, while the placement table uses mm.
    static void Put(string p, double x = 0, double y = 0, double z = 0, string axis = "x", bool reference = false)
    {
        if (!p.EndsWith("ASM"))
            p += ".SLDPRT";
        if (!pool.ContainsKey(p))
        {
            pool[p] = Open(p);
            int err = 0;
            sw.ActivateDoc3(d.GetTitle(), false, 0, ref err);
        }

        AssemblyDoc a = (AssemblyDoc)d;
        Component2 c = a.AddComponent5(Path.GetFullPath(root + p), 0, "", false, "", 0, 0, 0);
        if (c == null)
            throw new Exception("add " + p);
        double[] t =
        {
            1,
            0,
            0,
            0,
            1,
            0,
            0,
            0,
            1,
            x / 1000,
            y / 1000,
            z / 1000,
            1,
            0,
            0,
            0
        };
        double[] r = axis == "down" ? new double[]
        {
            0,
            0,
            -1,
            -1,
            0,
            0,
            0,
            1,
            0
        }

        : axis == "back" ? new double[]
        {
            0,
            1,
            0,
            -1,
            0,
            0,
            0,
            0,
            1
        }

        : axis == "z" ? new double[]
        {
            0,
            0,
            1,
            1,
            0,
            0,
            0,
            1,
            0
        }

        : axis == "y" ? new double[]
        {
            0,
            -1,
            0,
            1,
            0,
            0,
            0,
            0,
            1
        }

        : null;
        if (r != null)
            Array.Copy(r, t, 9);
        c.Transform2 = (MathTransform)((MathUtility)sw.GetMathUtility()).CreateTransform(t);
        c.Select4(false, null, false);
        a.FixComponent();
        d.ClearSelection2(true);
        if (reference)
            c.ExcludeFromBOM = true;
        Console.WriteLine(p + " " + string.Join(",", ((double[])c.GetBox(false, false)).Select(v => Math.Round(v * 1000, 2))));
    }

    static void Finish(string p)
    {
        d.ShowNamedView2("", 7);
        Save(p + ".SLDASM");
        sw.CloseDoc(d.GetTitle());
        foreach (var doc in pool.Values)
        {
            try
            {
                sw.CloseDoc(doc.GetTitle());
            }
            catch
            {
            }
        }

        pool.Clear();
    }

    static Dictionary<string, double> par = new Dictionary<string, double>();
    static void Master()
    {
        File.Copy(root + "00_master/MR-0000-MASTER.SLDPRT", root + "_scratch/MR-READ.SLDPRT", true);
        var m = Open("_scratch/MR-READ.SLDPRT");
        EquationMgr eq = m.GetEquationMgr();
        for (int i = 0; i < eq.GetCount(); i++)
        {
            string n = eq.get_Equation(i).Split('"')[1];
            par[n] = eq.get_Value(i);
        }

        sw.CloseDoc(m.GetTitle());
    }

    const string C = "01_core/", M = "02_mounting/", F = "03_front/", E = "04_enclosure/", I = "05_intake/", H = "06_exhaust/", T = "07_top/", A = "09_accessories/", B = "08_control/", S = "library/standard/";
    static void Box(string p, double w, double h, double l)
    {
        Begin();
        Rect(0, 0, w, h);
        End(p, l);
    }

    static void Disk(string p, double diameter, double bore, double l)
    {
        Begin();
        O(0, 0, diameter);
        if (bore > 0)
            O(0, 0, bore);
        End(p, l);
    }

    static void Run(string[] args)
    {
        Master();
        double w = par["Overall_Width"], a = w / 2, b = a - 20, u = par["Rack_Height"], top = par["Overall_Height"], z = par["Rack_Bottom_Z"], y = par["Front_Projection"], back = y + par["Core_Depth"], usable = par["Usable_Bottom_Z"];
        string mode = args[0];
        if (w != 580 || Math.Abs(u - 711.2) > 0.001 || y != 100 || back != 680 || Math.Abs(top - 841.2) > 0.001)
            throw new Exception("Fixed carriers and skins require the reference master.");
        if (mode == "core")
        {
            {
                Section(true);
                End("library/profiles/RATRACK/Study/MR-4040-T8-FIT", 0);
                Section(true);
                End(C + "MR-1201-BEAM", w);
                Section(true);
                End(C + "MR-1202-SIDE", back - y - 80);
                Section(true);
                End(C + "MR-1203-POST", u);
            }

            Disk(S + "MR-0120-HEAD", 13, 0, 6.5);
            Disk(S + "MR-0121-SHANK", 8, 0, 24);
            New(true);
            foreach (double h in new[]
            {
                z - 20,
                top - 20
            }

            )
            {
                foreach (double j in new[]
                {
                    y + 20,
                    back - 20
                }

                )
                    Put(C + "MR-1201-BEAM", -a, j, h);
                foreach (double x in new[]
                {
                    -b,
                    b
                }

                )
                    Put(C + "MR-1202-SIDE", x, back - 40, h, "y");
            }

            foreach (double x in new[]
            {
                -b,
                b
            }

            )
                foreach (double j in new[]
                {
                    y + 20,
                    back - 20
                }

                )
                {
                    Put(C + "MR-1203-POST", x, j, z, "z");
                    foreach (int sign in new[]
                    {
                        1,
                        -1
                    }

                    )
                    {
                        double face = sign == 1 ? z : z + u;
                        string dir = sign == 1 ? "z" : "down";
                        Put(S + "MR-0120-HEAD", x, j, face - sign * 10.5, dir);
                        Put(S + "MR-0121-SHANK", x, j, face - sign * 4, dir);
                        double k = j < 400 ? 1 : -1;
                        dir = k == 1 ? "back" : "y";
                        Put(S + "MR-0120-HEAD", x, j + k * 9.5, face - sign * 20, dir);
                        Put(S + "MR-0121-SHANK", x, j + k * 16, face - sign * 20, dir);
                    }
                }

            Finish(C + "MR-1200-BLIND-STUDY");
        }

        if (mode == "mount")
        {
            Begin();
            Rect(0, 0, 24.9, u + 3.2);
            for (int i = 0; i < par["Rack_U"]; i++)
                foreach (double q in new[]
                {
                    6.35,
                    22.225,
                    38.1
                }

                )
                    Rect(7.7, 1.6 + i * par["U_Pitch"] + q - 4.75, 9.5, 9.5);
            End(M + "MR-2001-STRIP", 2);
            Begin();
            Rect(0, 0, 30, u + 3.2);
            foreach (double v in new[]
            {
                60,
                u / 2,
                u - 60
            }

            )
                O(15, v + 1.6, 6.6);
            End(M + "MR-2002-RETURN", 2);
            Begin();
            Rect(0, 0, back - y, u);
            foreach (double v in new[]
            {
                60,
                u / 2,
                u - 60
            }

            )
            {
                foreach (double j in new[]
                {
                    20,
                    back - y - 20
                }

                )
                    O(j, v, 8.5);
                Rect(70, v - 3.3, 110, 6.6);
                Rect(back - y - 180, v - 3.3, 110, 6.6);
            }

            Rect(120, 100, back - y - 240, u / 2 - 140);
            Rect(120, u / 2 + 40, back - y - 240, u / 2 - 140);
            End(M + "MR-2003-WEB", 3);
            New(true);
            foreach (int k in new[]
            {
                -1,
                1
            }

            )
            {
                Put(M + "MR-2003-WEB", k == 1 ? 247 : -250, y, z);
                foreach (double j in new[]
                {
                    180.0,
                    610.0
                }

                )
                {
                    Put(M + "MR-2001-STRIP", k * 232.55 - 12.45, j + 2, z - 1.6, "y");
                    Put(M + "MR-2002-RETURN", k == 1 ? 245 : -247, j == 180 ? j : j - 28, z - 1.6);
                }
            }

            Finish(M + "MR-2000-RAILS");
        }

        if (mode == "intake")
        {
            foreach (int size in new[]
            {
                80,
                120,
                140
            }

            )
            {
                double pitch = size == 80 ? 71.5 : size == 120 ? 105 : 124;
                for (int n = 0; n < 3; n++)
                {
                    Begin();
                    Rect(-size / 2, -size / 2, size, size);
                    if (n != 2)
                        O(0, 0, size - 6);
                    foreach (int j in new[]
                    {
                        -1,
                        1
                    }

                    )
                        foreach (int k in new[]
                        {
                            -1,
                            1
                        }

                        )
                            O(j * pitch / 2, k * pitch / 2, 4.5);
                    End(I + "MR-" + (5100 + size + n) + (n == 0 ? "-FAN" : n == 1 ? "-CARRIER" : "-FILTER"), n == 0 ? 25 : n == 1 ? 4 : 3);
                }
            }

            New(true);
            foreach (int size in new[]
            {
                80,
                120
            }

            )
            {
                int count = 480 / size;
                for (int i = 0; i < count; i++)
                {
                    double x = -240 + size * (i + .5);
                    for (int n = 0; n < 3; n++)
                    {
                        string p = I + "MR-" + (5100 + size + n) + (n == 0 ? "-FAN" : n == 1 ? "-CARRIER" : "-FILTER");
                        if (size == 120)
                            Put(p, x, n == 0 ? 33 : n == 1 ? 8 : 4, 157, "y");
                        else
                            Put(p, x, 52, n == 0 ? 57 : n == 1 ? 53 : 50, "z");
                    }
                }
            }

            Finish(I + "MR-5000-INTAKE");
        }

        if (mode == "shell")
        {
            double ht = top - 50;
            Section();
            End(F + "MR-3001-STILE", ht);
            Section();
            End(F + "MR-3002-TRANSOM", w - 40);
            Box(F + "MR-3003-LEAF", (w - 46) / 2, top - 244, 4);
            Box(E + "MR-4001-SIDE", 742, ht, 3);
            Box(E + "MR-4002-REAR", w, ht, 4);
            Box(E + "MR-4003-TOP", w, back - 24, 3);
            Box(E + "MR-4004-DECK", w - 80, back - y - 80, 3);
            Begin();
            Rect(0, 0, w, 66);
            for (int i = 0; i < 46; i++)
                Rect(15 + i * 12, 6, 8, 54);
            End(H + "MR-6001-VENT", 3);
            Disk(A + "MR-9001-FOOT", 40, 0, 50);
            Box(T + "MR-7001-PLATFORM", w, back - y, 6);
            Box(B + "MR-8001-PDU-SPACE", 42, 590, 40);
            Box(B + "MR-8002-CONTROL-SPACE", 60, 140, 30);
            New(true);
            foreach (int n in new[]
            {
                -1,
                1
            }

            )
            {
                Put(F + "MR-3001-STILE", n * (a - 10), 14, 50, "z");
                Put(F + "MR-3003-LEAF", n == 1 ? 1 : -a + 22, 4, 222, "y");
            }

            Put(F + "MR-3002-TRANSOM", -a + 20, 14, top - 10);
            Put(F + "MR-3002-TRANSOM", -a + 20, 43, 228);
            Finish(F + "MR-3000-FRONT");
        }

        if (mode == "shell")
        {
            New(true);
            foreach (double x in new[]
            {
                -a - 3,
                a
            }

            )
                Put(E + "MR-4001-SIDE", x, 4, 50);
            Put(E + "MR-4002-REAR", -a, 750, 50, "y");
            Put(E + "MR-4003-TOP", -a, 24, top, "z");
            Put(E + "MR-4004-DECK", -a + 40, y + 40, z - 5, "z");
            Put(H + "MR-6001-VENT", -a, back, top, "z");
            Finish(E + "MR-4000-PANELS");
        }

        string rack = "assemblies/RATRACK-MR-0001-RACK-STUDY";
        if (mode == "rack")
        {
            New(true);
            Put(C + "MR-1200-BLIND-STUDY.SLDASM");
            Put(M + "MR-2000-RAILS.SLDASM");
            Put(I + "MR-5000-INTAKE.SLDASM");
            Put(F + "MR-3000-FRONT.SLDASM");
            Put(E + "MR-4000-PANELS.SLDASM");
            foreach (double x in new[]
            {
                -b,
                b
            }

            )
                foreach (double j in new[]
                {
                    y + 20,
                    back - 20
                }

                )
                    Put(A + "MR-9001-FOOT", x, j, 0, "z");
            Put(T + "MR-7001-PLATFORM", -a, y, top + 3, "z");
            Put(B + "MR-8001-PDU-SPACE", -240, 690, 160, "x", true);
            Put(B + "MR-8002-CONTROL-SPACE", 200, 682, 290, "x", true);
            Finish(rack);
        }

        if (mode == "equipment")
        {
            Box(M + "MR-2101-SHALLOW", 220, 42, 430);
            Box(M + "MR-2102-MEDIUM", 380, 86, 430);
            Box(M + "MR-2103-DEEP", 470, 175, 430);
            Box(M + "MR-2104-FACE", 482.6, 43, 2);
            Box(M + "MR-2105-CONNECTOR", 65, 38, 120);
            Box(M + "MR-2106-HANDLE", 40, 28, 12);
            Box(M + "MR-2107-SWEEP", 500, 43, 482.6);
            New(true);
            Put(M + "MR-2101-SHALLOW", -215, 180, usable + 1, "x", true);
            Put(M + "MR-2102-MEDIUM", -215, 180, usable + 90, "x", true);
            Put(M + "MR-2103-DEEP", -215, 180, usable + 223, "x", true);
            foreach (double v in new[]
            {
                usable + 1,
                usable + 90,
                usable + 223
            }

            )
                Put(M + "MR-2104-FACE", -241.3, 180, v, "y", true);
            Put(M + "MR-2105-CONNECTOR", -60, 650, usable + 240, "x", true);
            foreach (double x in new[]
            {
                -202,
                190
            }

            )
                Put(M + "MR-2106-HANDLE", x, 138, usable + 6, "x", true);
            Finish(M + "MR-2100-EQUIPMENT");
        }

        if (mode == "options")
        {
            d = Open(rack + ".SLDASM");
            var ass = (AssemblyDoc)d;
            d.ConfigurationManager.ActiveConfiguration.Name = "FULL-STUDY";
            if (!((object[])ass.GetComponents(true)).Cast<Component2>().Any(c => c.Name2.Contains("2100")))
                Put(M + "MR-2100-EQUIPMENT.SLDASM", 0, 0, 0, "x", true);
            foreach (string opt in new[]
            {
                "BARE-CORE",
                "ROOM-EXHAUST",
                "EXTRACTION"
            }

            )
            {
                d.ShowConfiguration2("FULL-STUDY");
                d.AddConfiguration3(opt, "", "", 0);
                d.ShowConfiguration2(opt);
                Console.WriteLine(d.ConfigurationManager.ActiveConfiguration.Name);
                if (d.ConfigurationManager.ActiveConfiguration.Name != opt)
                    throw new Exception(opt);
                foreach (Component2 c in ((object[])ass.GetComponents(true)).Cast<Component2>().ToArray())
                {
                    string id = c.Name2.Substring(0, 7);
                    bool off = opt == "BARE-CORE" ? id != "MR-1200" : opt == "ROOM-EXHAUST" ? id == "MR-7001" : id == "MR-3000" || id == "MR-2100";
                    if (off)
                        c.SetSuppression2(0);
                }

                if (opt == "EXTRACTION")
                    Put(M + "MR-2107-SWEEP", -241.3, -322, usable + 1, "x", true);
                Console.WriteLine(opt + " " + d.ForceRebuild3(false));
            }

            d.ShowConfiguration2("FULL-STUDY");
            foreach (Component2 c in (object[])ass.GetComponents(true))
                if (c.Name2.Contains("2107"))
                    c.SetSuppression2(0);
            Finish(rack);
        }

        if (mode == "audit")
        {
            d = Open(rack + ".SLDASM");
            var ass = (AssemblyDoc)d;
            foreach (string name in (string[])d.GetConfigurationNames())
            {
                d.ShowConfiguration2(name);
                Console.WriteLine(name + " " + d.ForceRebuild3(false));
                var all = ((object[])ass.GetComponents(false)).Cast<Component2>().Where(c => !c.IsSuppressed()).ToArray();
                Console.WriteLine("active " + all.Length + " missing " + all.Count(c => c.GetModelDoc2() == null) + " outside " + all.Count(c => !c.GetPathName().StartsWith(root, StringComparison.OrdinalIgnoreCase)));
                Console.WriteLine(string.Join(" ", ((object[])ass.GetComponents(true)).Cast<Component2>().Where(c => !c.IsSuppressed()).Select(c => c.Name2)));
                var im = ass.InterferenceDetectionManager;
                im.TreatCoincidenceAsInterference = false;
                im.TreatSubAssembliesAsComponents = false;
                var hits = im.GetInterferences();
                Console.WriteLine("Hits " + im.GetInterferenceCount());
                im.Done();
            }

            sw.CloseDoc(d.GetTitle());
        }

        if (mode == "direct")
        {
            Box(F + "MR-3005-DIRECT", (w - 6) / 2, top - 54, 4);
            d = Open(rack + ".SLDASM");
            var ass = (AssemblyDoc)d;
            d.ShowConfiguration2("FULL-STUDY");
            d.AddConfiguration3("DIRECT-DOOR", "", "", 0);
            d.ShowConfiguration2("DIRECT-DOOR");
            foreach (double x in new[]
            {
                -a + 2,
                1.0
            }

            )
                Put(F + "MR-3005-DIRECT", x, y, 52, "y");
            foreach (string name in (string[])d.GetConfigurationNames())
            {
                d.ShowConfiguration2(name);
                foreach (Component2 c in (object[])ass.GetComponents(true))
                {
                    string id = c.Name2.Substring(0, 7);
                    if ((id == "MR-2107" && name != "EXTRACTION") || (id == "MR-3005" && name != "DIRECT-DOOR") || (name == "DIRECT-DOOR" && new[]
                    {
                        "MR-3000",
                        "MR-5000",
                        "MR-7001"
                    }.Contains(id)))
                        c.SetSuppression2(0);
                }

                d.ForceRebuild3(false);
            }

            d.ShowConfiguration2("FULL-STUDY");
            Finish(rack);
        }

        if (mode == "export")
        {
            foreach (string p in new[]
            {
                I + "MR-5181-CARRIER",
                I + "MR-5221-CARRIER",
                M + "MR-2001-STRIP",
                M + "MR-2003-WEB"
            }

            )
            {
                d = Open(p + ".SLDPRT");
                Console.WriteLine(d.ConfigurationManager.ActiveConfiguration.Name);
                string n = Path.GetFileName(p);
                Save("exports/step/" + n + ".step");
                if (p.Contains("CARRIER"))
                    Save("exports/stl/" + n + ".stl");
                sw.CloseDoc(d.GetTitle());
            }
        }

        if (mode == "neutral")
        {
            d = Open(rack + ".SLDASM");
            d.ShowConfiguration2("FULL-STUDY");
            Save("exports/step/RATRACK-MR-0001-RACK-STUDY.step");
            sw.CloseDoc(d.GetTitle());
        }
    }
}
