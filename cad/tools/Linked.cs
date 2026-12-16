using System;
using System.IO;
using System.Linq;
using SolidWorks.Interop.sldworks;

partial class Rack
{
    static Feature FindFeature(ModelDoc2 d, string n)
    {
        return ((PartDoc)d).FeatureByName(n);
    }

    static void Cut(ModelDoc2 d, int axis, int dir, double pos, string label)
    {
        d.ClearSelection2(true);
        double[] basePt =
        {
            .28,
            .132,
            .058
        }, v =
        {
            0,
            0,
            0
        };
        basePt[axis] = pos - dir * .02;
        v[axis] = dir;
        if (!d.Extension.SelectByRay(basePt[0], basePt[1], basePt[2], v[0], v[1], v[2], .0001, 2, false, 0, 0))
            throw new Exception("plane");
        Sketch paths = (Sketch)FindFeature(d, "SK_CORE_PATHS-MR-0000-MASTER").GetSpecificFeature2();
        var sm = d.SketchManager;
        sm.InsertSketch(true);
        Sketch sk = sm.ActiveSketch;
        var mu = (MathUtility)sw.GetMathUtility();
        int count = 0;
        foreach (SketchPoint pt in (object[])paths.GetSketchPoints2())
        {
            double[] p =
            {
                pt.X,
                pt.Y,
                pt.Z
            };
            if (Math.Abs(p[axis] - pos - dir * .04) > .0001 || Math.Abs(Math.Abs(pt.X) - .27) > .0001)
                continue;
            var loc = (double[])((MathPoint)mu.CreatePoint(p)).MultiplyTransform(sk.ModelToSketchTransform).ArrayData;
            Console.WriteLine("Local " + string.Join(" ", loc));
            sm.AddToDB = true;
            SketchArc arc = (SketchArc)sm.CreateCircleByRadius(loc[0], loc[1], 0, .0035);
            sm.AddToDB = false;
            var c = (SketchPoint)arc.GetCenterPoint2();
            d.ClearSelection2(true);
            Console.WriteLine(c.Select4(false, null) + " " + pt.Select4(true, null));
            d.SketchAddConstraints("sgCOINCIDENT");
            count++;
        }

        if (count != 4)
            throw new Exception("centers " + count);
        d.ClearSelection2(true);
        sm.InsertSketch(true);
        var f = (Feature)d.FeatureByPositionReverse(0);
        f.Name = "SK_" + label;
        f.Select2(false, 0);
        Feature hole = d.FeatureManager.FeatureCut4(true, false, false, 0, 0, .028, 0, false, false, false, false, 0, 0, false, false, false, false, false, true, true, false, false, false, 0, 0, false, false);
        if (hole == null)
            throw new Exception("cut");
        hole.Name = label;
        Console.WriteLine(d.ForceRebuild3(false));
    }

    const string frame = "01_core/MR-1302-LINKED-FRAME.SLDPRT", bolt = "library/standard/MR-0122-LOW-HEAD.SLDPRT", core = "01_core/MR-1300-LINKED-CORE.SLDASM", master = "00_master/MR-0000-MASTER.SLDPRT";
    static void SketchAgain()
    {
        Feature f = (Feature)d.FirstFeature();
        while (f.GetTypeName2() != "RefPlane")
            f = (Feature)f.GetNextFeature();
        d.ClearSelection2(true);
        f.Select2(false, 0);
        sk = d.SketchManager;
        sk.InsertSketch(true);
        sk.AddToDB = true;
    }

    static void Seal(string n)
    {
        sk.AddToDB = false;
        sk.DisplayWhenAdded = true;
        sk.InsertSketch(true);
        var f = (Feature)d.FeatureByPositionReverse(0);
        f.Name = n;
        f.Select2(false, 0);
    }

    static void Extrude(double depth, string n)
    {
        Seal("SK_" + n);
        Feature boss = d.FeatureManager.FeatureExtrusion2(true, false, false, 0, 0, depth / 1000, 0, false, false, false, false, 0, 0, false, false, false, false, true, true, true, 0, 0, false);
        if (boss == null)
            throw new Exception(n);
        boss.Name = n;
    }

    static Component2 Insert(string path, double[] pose, bool fixedPart)
    {
        var a = (AssemblyDoc)d;
        var c = a.AddComponent5(Path.GetFullPath(root + path), 0, "", false, "", 0, 0, 0);
        if (c == null)
            throw new Exception("component " + path);
        c.Transform2 = (MathTransform)((MathUtility)sw.GetMathUtility()).CreateTransform(pose);
        if (fixedPart)
        {
            c.Select4(false, null, false);
            a.FixComponent();
            d.ClearSelection2(true);
        }

        return c;
    }

    static Entity Pick(Component2 c, int axis, double[] ctr, bool cylinder, double rad)
    {
        var part = (PartDoc)c.GetModelDoc2();
        foreach (Body2 body in (object[])part.GetBodies2(0, false))
        {
            foreach (Face2 f in (object[])body.GetFaces())
            {
                var s = (Surface)f.GetSurface();
                if (cylinder)
                {
                    if (!s.IsCylinder())
                        continue;
                    var v = (double[])s.CylinderParams;
                    if (Math.Abs(v[6] - rad) > .000001 || Math.Abs(v[axis + 3]) < .99999)
                        continue;
                    if (Enumerable.Range(0, 3).Any(k => k != axis && Math.Abs(v[k] - ctr[k]) > .000001))
                        continue;
                    var box = (double[])f.GetBox();
                    if (Math.Abs((box[axis] + box[axis + 3]) / 2 - ctr[axis]) > .045)
                        continue;
                }
                else
                {
                    if (!s.IsPlane())
                        continue;
                    var v = (double[])s.PlaneParams;
                    if (Math.Abs(v[axis]) < .99999 || Math.Abs(v[axis + 3] - ctr[axis]) > .000001)
                        continue;
                    var box = (double[])f.GetBox();
                    if (Enumerable.Range(0, 3).Any(k => k != axis && (ctr[k] < box[k] - .01 || ctr[k] > box[k + 3] + .01)))
                        continue;
                }

                return (Entity)c.GetCorrespondingEntity(f);
            }
        }

        throw new Exception("face " + c.Name2 + " " + axis + " " + cylinder + " " + string.Join(" ", ctr));
    }

    static void Mate(Entity a, Entity b, bool concentric)
    {
        d.ClearSelection2(true);
        var sel = d.SelectionManager.CreateSelectData();
        sel.Mark = 1;
        if (!a.Select4(false, sel) || !b.Select4(true, sel))
            throw new Exception("selection");
        int e = 0;
        var m = ((AssemblyDoc)d).AddMate5(concentric ? 1 : 0, 2, false, 0, 0, 0, 0, 0, 0, 0, 0, false, concentric, 0, out e);
        if (m == null || e != 1)
            throw new Exception("mate " + e);
        d.ClearSelection2(true);
    }

    static void AddBolt(Component2 f, double x, double y, double z, int axis, int sign, double lipDepth = .004)
    {
        var p = new[]
        {
            x,
            y,
            z
        };
        p[axis] += sign * (.020 - lipDepth - .005);
        double[] pose = axis == 2 ? new double[]
        {
            0,
            0,
            sign,
            sign,
            0,
            0,
            0,
            1,
            0,
            x,
            p[1],
            p[2],
            1,
            0,
            0,
            0
        }

        : new double[]
        {
            0,
            sign,
            0,
            -sign,
            0,
            0,
            0,
            0,
            1,
            x,
            p[1],
            p[2],
            1,
            0,
            0,
            0
        };
        var c = Insert(bolt, pose, false);
        Mate(Pick(f, axis, p, true, .0035), Pick(c, 0, new[] { .015, 0, 0 }, true, .004), true);
        p[axis] += sign * .005;
        Mate(Pick(f, axis, p, false, 0), Pick(c, 0, new[] { .005, 0, 0 }, false, 0), false);
        Console.WriteLine(c.Name2 + " " + string.Join(" ", ((double[])c.Transform2.ArrayData).Skip(9).Take(3)));
    }

    static void Audit(ModelDoc2 a, int expected = -1)
    {
        var ass = (AssemblyDoc)a;
        if (!a.ForceRebuild3(false)) throw new Exception("Rebuild failed " + a.GetTitle());
        var all = ((object[])ass.GetComponents(false)).Cast<Component2>().Where(c => !c.IsSuppressed()).ToArray();
        Console.WriteLine(a.ConfigurationManager.ActiveConfiguration.Name + " active " + all.Length + " missing " + all.Count(c => c.GetModelDoc2() == null) + " outside " + all.Count(c => !c.GetPathName().StartsWith(root, StringComparison.OrdinalIgnoreCase)));
        if (all.Length == 0 || (expected >= 0 && all.Length != expected) ||
            all.Any(c => c.GetModelDoc2() == null ||
                !c.GetPathName().StartsWith(root, StringComparison.OrdinalIgnoreCase)))
            throw new Exception("Unexpected components or unresolved references in " + a.GetTitle());
        var screws = all.Where(c => c.Name2.Contains("0122-LOW")).ToArray();
        if (screws.Length > 0)
            Console.WriteLine("Bolts " + screws.Length + " constrained " + screws.Count(c => c.GetConstrainedStatus() == 3) + " max " + string.Join(" ", new[] { 9, 10, 11 }.Select(i => screws.Max(c => ((double[])c.Transform2.ArrayData)[i]))));
        var im = ass.InterferenceDetectionManager;
        im.TreatCoincidenceAsInterference = false;
        im.TreatSubAssembliesAsComponents = false;
        try
        {
            var hits = (object[])im.GetInterferences();
            Console.WriteLine("Hits " + im.GetInterferenceCount());
            if (hits != null)
                foreach (Interference hit in hits.Take(3))
                    Console.WriteLine("Hit " + hit.Volume * 1e9 + " " + string.Join(" ", ((object[])hit.Components).Cast<Component2>().Select(c => c.Name2)));
            bool service = a.ConfigurationManager.ActiveConfiguration.Name == "OPEN-45"
                && all.Any(c => c.Name2.Contains("MR-3010-SWING"));
            if (im.GetInterferenceCount() != (service ? 2 : 0) ||
                (service && (hits == null || hits.Length != 2 || hits.Cast<Interference>().Any(h =>
                {
                    var names = ((object[])h.Components).Cast<Component2>().Select(c => c.Name2);
                    return !names.Any(n => n.Contains("MR-3003")) || !names.Any(n => n.Contains("MR-2107"));
                }))))
                throw new Exception("Interference regression in " + a.GetTitle());
        }
        finally { im.Done(); }
    }

    static void Activate(ModelDoc2 m)
    {
        int e = 0;
        sw.ActivateDoc3(m.GetTitle(), false, 0, ref e);
        if (e != 0)
            throw new Exception("Activation error " + e);
    }

    static void CheckCoreSize(ModelDoc2 f, ModelDoc2 a, double width, double depth, int usable)
    {
        var box = (double[])((PartDoc)f).GetPartBox(true);
        var bolts = ((object[])((AssemblyDoc)a).GetComponents(false)).Cast<Component2>()
            .Where(c => !c.IsSuppressed() && c.Name2.Contains("0122-LOW")).ToArray();
        double top = 50 + 80 + (usable + 4) * 44.45;
        var bounds = new[] { -width / 2, 100, 50, width / 2, depth + 100, top };
        Console.WriteLine("Frame mm " + string.Join(" ", box.Select(x => 1000 * x)));
        if (box.Where((x, i) => Math.Abs(x * 1000 - bounds[i]) > .1).Any() ||
            bolts.Length != 16 || bolts.Any(c => c.GetConstrainedStatus() != 3))
            throw new Exception("Unexpected frame bounds or bolt constraints");
    }

    static void Update(ModelDoc2 m, ModelDoc2 f, ModelDoc2 a)
    {
        Activate(m);
        if (!m.ForceRebuild3(false)) throw new Exception("Master rebuild");
        Activate(f);
        if (!f.ForceRebuild3(false)) throw new Exception("Frame rebuild");
        Activate(a);
        Audit(a, 17);
    }

    const string rack2 = "assemblies/RATRACK-MR-0002-LINKED-RACK.SLDASM";
    const string clamp = "02_mounting/MR-2201-CLAMP.SLDASM";
    const string web = "02_mounting/MR-2003-WEB.SLDPRT", leg = "02_mounting/MR-2002-RETURN.SLDPRT";
    static double[] X(double x, double y, double z, int sign = 1)
    {
        return new double[]
        {
            sign,
            0,
            0,
            0,
            sign,
            0,
            0,
            0,
            1,
            x,
            y,
            z,
            1,
            0,
            0,
            0
        };
    }

    static void Joint(Component2 a, Component2 b, int axis, double dist, string name)
    {
        d.ClearSelection2(true);
        var s = d.SelectionManager.CreateSelectData();
        s.Mark = 1;
        int type = 16;
        if (axis < 0)
        {
            a.Select4(false, s, false);
            b.Select4(true, s, false);
        }
        else
        {
            type = dist == 0 ? 0 : 5;
            var l = new[]
            {
                .001,
                .015,
                .1
            };
            var h = new[]
            {
                .002,
                .015,
                .1
            };
            l[axis] = 0;
            h[axis] = axis == 0 ? .002 : 0;
            Pick(a, axis, l, false, 0).Select4(false, s);
            Pick(b, axis, h, false, 0).Select4(true, s);
        }

        int e = 0;
        var m = ((AssemblyDoc)d).AddMate5(type, 2, axis == 1, dist, dist, dist, 0, 0, 0, 0, 0, false, false, 0, out e);
        if (m == null || e != 1)
            throw new Exception("constraint " + axis + " " + e);
        if (name != "")
            ((Feature)m).Name = name;
        d.ClearSelection2(true);
    }

    // IF-02. Dimensions in mm except the SolidWorks transform.
    const string faceV2 = "02_mounting/MR-2203-FACE.SLDPRT";
    const double RailCentres = 465.1, Aperture = 451, ReturnX = 245;
    const double EndAllowance = 1.6, Square = 9.5, DeckGap = 2.4;

    static void RailFace(double units, double pitch, string part = M + "MR-2203-FACE")
    {
        double inward = (RailCentres - Aperture) / 2;
        if (inward <= Square / 2 || ReturnX <= (RailCentres + Square) / 2 ||
            units < 1 || units != Math.Floor(units) || Math.Abs(pitch - 44.45) > 0.001)
            throw new ArgumentException("Invalid rail section or pitch");
        Begin();
        Rect(-inward, 0, ReturnX - Aperture / 2, units * pitch + 2 * EndAllowance);
        for (int i = 0; i < units; i++)
            foreach (double q in new[] { 6.35, pitch / 2, pitch - 6.35 })
                Rect(-Square / 2, EndAllowance + i * pitch + q - Square / 2, Square, Square);
        End(part, 2);
    }

    // Prototype A, 4U fixture. All dimensions in mm until insertion.
    static void FixtureParts()
    {
        const double pitch = 44.45;
        RailFace(4, pitch, M + "MR-2301-FACE");
        Section(true);
        End(M + "MR-2302-POST", 200);
        Begin();
        Rect(0, 0, 110, 4 * pitch);
        foreach (double z in new[] { .5 * pitch, 3.5 * pitch })
        {
            O(20, z, 8.5);
            O(95, z, 6.6);
        }
        End(M + "MR-2303-BRACKET", 3);
        Begin();
        Rect(0, -EndAllowance, 30, 4 * pitch + 2 * EndAllowance);
        foreach (double z in new[] { .5 * pitch, 3.5 * pitch }) O(15, z, 6.6);
        End(M + "MR-2304-RETURN", 2);
        Box(M + "MR-2305-GAUGE", 220, 43, 442.4);
        Begin();
        Rect(-241.3, .725, 482.6, 43);
        foreach (int k in new[] { -1, 1 })
            foreach (double z in new[] { 6.35, 38.1 }) O(k * RailCentres / 2, z, 6.6);
        End(M + "MR-2306-FLANGE", 2);
        Begin();
        Rect(-7, -7, 14, 14);
        O(0, 0, 6);
        End(M + "MR-2307-CAGE", 8);
        Begin();
        O(0, 0, 12);
        Extrude(4, "HEAD");
        SketchAgain();
        O(0, 0, 6);
        Extrude(16, "M6_ENVELOPE");
        Save(M + "MR-2308-M6X12.SLDPRT");
    }

    static void Fixture()
    {
        Open(fix);
        Open(clamp);
        New(true);
        foreach (double z in new[] { -31.1, 208.9 })
            Put(C + "MR-1201-BEAM", -290, 120, z);
        foreach (int k in new[] { -1, 1 })
        {
            Put(M + "MR-2302-POST", k * 270, 120, -11.1, "z");
            Put(M + "MR-2303-BRACKET", k > 0 ? 247 : -250, 100, 0);
            Put(M + "MR-2304-RETURN", k > 0 ? 245 : -247, 180, 0);
            Put(M + "MR-2301-FACE", k * RailCentres / 2, k > 0 ? 182 : 180,
                -EndAllowance, k > 0 ? "y" : "back");
            foreach (double z in new[] { .022225, .155575 })
            {
                Insert(fix, X(k * .242, .120, z, k), true);
                Insert(clamp, X(k * .239, .195, z, k), true);
            }
            foreach (double z in new[] { 6.35, 38.1 })
            {
                Put(M + "MR-2307-CAGE", k * RailCentres / 2, 182, z + 44.45, "back");
                Put(M + "MR-2308-M6X12", k * RailCentres / 2, 174, z + 44.45, "back");
            }
        }
        Put(M + "MR-2305-GAUGE", -221.2, 180, 45.175);
        Put(M + "MR-2306-FLANGE", 0, 180, 44.45, "y");
        Audit(d, 48);
        d.ShowNamedView2("", 7);
        Save(M + "MR-2300-FIXTURE.SLDASM");
        Save("exports/step/RATRACK-MR-2300-FIXTURE.step");
    }

    static void FitFace(Component2 anchor, int hand, double station)
    {
        double[] pose = { 0, -hand, 0, hand, 0, 0, 0, 0, 1,
            hand * RailCentres / 2000, station + (hand > 0 ? .002 : 0),
            (.090 - EndAllowance / 1000), 1, 0, 0, 0 };
        Joint(anchor, Insert(faceV2, pose, false), -1, 0, "");
    }

    static void Bank(Component2 side, bool front)
    {
        double y = front ? .18 : .61;
        double r = front ? y : y - .028;
        var right = Insert(leg, X(.245, r, .0884), false);
        Joint(side, right, 0, 0, "");
        Joint(side, right, 2, .0016, "");
        Joint(side, right, 1, r - .1, front ? "FRONT_OFFSET" : "REAR_OFFSET");
        Joint(right, Insert(leg, X(-.247, r, .0884), false), -1, 0, "");
        foreach (int k in new[]
        {
            1,
            -1
        }

        )
        {
            FitFace(right, k, y);
            foreach (double z in new[]
            {
                .15,
                .4456,
                .7412
            }

            )
                Joint(right, Insert(clamp, X(k * .239, r + .015, z, k), false), -1, 0, "");
        }

        Console.WriteLine(string.Join(" ", (double[])right.GetBox(false, false)));
    }

    const string banks = "02_mounting/MR-2202-CARRIERS.SLDASM";
    static void RailCheck(ModelDoc2 a)
    {
        Audit(a, 58);
        var comps = ((object[])((AssemblyDoc)a).GetComponents(true)).Cast<Component2>().ToList();
        Console.WriteLine("constraints " + string.Join(" ", comps.GroupBy(c => c.GetConstrainedStatus()).Select(g => g.Key + ":" + g.Count())));
        foreach (string p in new[]
        {
            "MR-2203",
            "MR-2201"
        }

        )
            Console.WriteLine(p + " " + string.Join(" ", comps.Where(c => c.Name2.StartsWith(p)).Select(c => Math.Round(1000 * ((double[])c.GetBox(false, false))[1], 3))));
    }

    const string plate = "01_core/MR-1311-GUSSET.SLDPRT", fix = "01_core/MR-1312-SLOT-SET.SLDASM", reinforce = "01_core/MR-1310-BRACING.SLDASM";
    const string rack3 = "assemblies/RATRACK-MR-0003-BRACED-RACK.SLDASM";
    static void CornerHoles()
    {
        foreach (int i in new[]
        {
            -1,
            1
        }

        )
            foreach (int j in new[]
            {
                -1,
                1
            }

            )
                O(i * 102, j * 102, 4.5);
    }

    const string swing = "03_front/MR-3010-SWING.SLDASM", rack4 = "assemblies/RATRACK-MR-0004-SERVICE.SLDASM";
    // A missing file can appear suppressed even after a successful rebuild.
    static void CheckService(ModelDoc2 model)
    {
        foreach (string pose in new[] { "OPEN-45", "OPEN-105", "OPEN-90" })
        {
            model.ShowConfiguration2(pose);
            if (model.ConfigurationManager.ActiveConfiguration.Name != pose || !model.ForceRebuild3(false))
                throw new Exception("Cannot rebuild " + pose);
            var active = ((object[])((AssemblyDoc)model).GetComponents(false))
                .Cast<Component2>().Where(c => !c.IsSuppressed()).ToArray();
            foreach (var c in active)
                if (c.GetModelDoc2() == null || !c.GetPathName().StartsWith(root, StringComparison.OrdinalIgnoreCase))
                    throw new Exception("Unresolved or external component in " + pose + " " + c.Name2);
            foreach (var required in new[] { rack3, swing })
            {
                string expected = Path.GetFullPath(root + required);
                string configuration = required == rack3 ? "EXTRACTION" : pose;
                if (!active.Any(c => c.GetPathName().Equals(expected, StringComparison.OrdinalIgnoreCase)
                    && c.ReferencedConfiguration == configuration))
                    throw new Exception("Missing " + configuration + " reference to " + required);
            }
            if (active.Length != 243)
                throw new Exception(pose + " expected 243 active components, found " + active.Length);
            Console.WriteLine(pose + " service references verified");
        }
    }

    static void ExecuteLinked(string mode)
    {
        if (mode == "fixture-parts") FixtureParts();
        if (mode == "fixture") Fixture();
        if (mode == "check-service")
        {
            Open(master);
            d = Open(rack4);
            Activate(d);
            CheckService(d);
            foreach (string pose in new[] { "OPEN-45", "OPEN-105", "OPEN-90" })
            {
                if (!d.ShowConfiguration2(pose) && d.ConfigurationManager.ActiveConfiguration.Name != pose)
                    throw new Exception(pose);
                Audit(d, 243);
            }
            return;
        }
        Console.WriteLine(sw.GetProcessID() + " " + sw.GetDocumentCount());
        if (mode == "link")
        {
            string path = Path.GetFullPath(root + frame);
            File.Copy(root + "01_core/MR-1001-CORE-FRAME.SLDPRT", path);
            var prev = ((string[])sw.GetDocumentDependencies2(path, false, false, false))[1];
            if (!prev.Equals(Path.GetFullPath(root + master), StringComparison.OrdinalIgnoreCase) && !sw.ReplaceReferencedDocument(path, prev, Path.GetFullPath(root + master)))
                throw new Exception("reference");
            Open(master);
            d = Open(frame);
            Activate(d);
            foreach (string n in new[]
            {
                "LOWER_CLEARANCE",
                "UPPER_CLEARANCE",
                "LOWER_M8_ENVELOPE",
                "UPPER_M8_ENVELOPE"
            }

            )
                if (!FindFeature(d, n).SetSuppression2(0, 2, null))
                    throw new Exception(n);
            Feature f = FindFeature(d, "FRAME_4040_I8_REFERENCE");
            var data = (StructuralMemberFeatureData)f.GetDefinition();
            if (!data.AccessSelections(d, null))
                throw new Exception("weldment");
            data.WeldmentProfilePath = Path.GetFullPath(root + "library/profiles/RATRACK/Study/MR-4040-T8-FIT.SLDLFP");
            if (!f.ModifyDefinition(data, d, null) || !d.ForceRebuild3(false))
                throw new Exception("section");
            Cut(d, 2, 1, .05, "ACCESS_BOTTOM");
            Cut(d, 2, -1, .8412, "ACCESS_TOP");
            Cut(d, 1, 1, .1, "ACCESS_FRONT");
            Cut(d, 1, -1, .68, "ACCESS_REAR");
            int e = 0, w = 0;
            if (!d.Save3(1, ref e, ref w))
                throw new Exception("save frame " + e);
        }

        if (mode == "screw")
        {
            Begin();
            O(0, 0, 13);
            Extrude(5, "HEAD");
            SketchAgain();
            O(0, 0, 8);
            Extrude(30, "M8_ENVELOPE");
            SketchAgain();
            double r = 5 / Math.Sqrt(3);
            for (int i = 0; i < 6; i++)
            {
                double t = i * Math.PI / 3, p = (i + 1) * Math.PI / 3;
                L(r * Math.Cos(t), r * Math.Sin(t), r * Math.Cos(p), r * Math.Sin(p));
            }

            Seal("SK_SOCKET");
            var cut = d.FeatureManager.FeatureCut4(true, false, true, 0, 0, .0025, 0, false, false, false, false, 0, 0, false, false, false, false, false, true, true, false, false, false, 0, 0, false, false);
            if (cut == null)
                throw new Exception("socket");
            cut.Name = "HEX_5";
            Save(bolt);
        }

        if (mode == "build")
        {
            Open(frame);
            Open(bolt);
            New(true);
            var f = Insert(frame, new double[] { 1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0 }, true);
            foreach (double x in new[]
            {
                -.27,
                .27
            }

            )
                foreach (double y in new[]
                {
                    .12,
                    .66
                }

                )
                    foreach (double z in new[]
                    {
                        .07,
                        .8212
                    }

                    )
                    {
                        AddBolt(f, x, y, z, 2, z < .4 ? 1 : -1);
                        AddBolt(f, x, y, z, 1, y < .4 ? 1 : -1);
                    }

            Console.WriteLine(d.ForceRebuild3(false));
            d.ShowNamedView2("", 7);
            Save(core);
        }

        if (mode == "trial")
        {
            var m = Open(master);
            var f = Open(frame);
            var a = Open(core);
            EquationMgr eq = m.GetEquationMgr();
            var ids = new[]
            {
                "Overall_Width",
                "Core_Depth",
                "Required_Usable_U"
            }.Select(n => Enumerable.Range(0, eq.GetCount()).First(i => eq.get_Equation(i).StartsWith("\"" + n + "\""))).ToArray();
            var old = ids.Select(i => eq.get_Equation(i)).ToArray();
            try
            {
                foreach (var target in new[] {
                    new[] { 580, 580, 12 }, new[] { 600, 580, 12 },
                    new[] { 580, 590, 12 }, new[] { 580, 580, 13 },
                    new[] { 600, 590, 13 }, new[] { 580, 450, 4 }, new[] { 580, 580, 8 }, new[] { 600, 800, 12 } })
                {
                    Activate(m);
                    eq = m.GetEquationMgr();
                    for (int k = 0; k < 3; k++)
                        eq.set_Equation(ids[k], old[k].Split('=')[0] + "= " + target[k] + (k < 2 ? "mm" : ""));
                    eq.EvaluateAll();
                    Update(m, f, a);
                    CheckCoreSize(f, a, target[0], target[1], target[2]);
                }
            }
            finally
            {
                Activate(m);
                eq = m.GetEquationMgr();
                for (int k = 0; k < 3; k++)
                    eq.set_Equation(ids[k], old[k]);
                eq.EvaluateAll();
                Update(m, f, a);
                CheckCoreSize(f, a, 580, 580, 12);
            }
        }

        if (mode == "rack")
        {
            var path = Path.GetFullPath(root + rack2);
            File.Copy(root + "assemblies/RATRACK-MR-0001-RACK-STUDY.SLDASM", path);
            var deps = (string[])sw.GetDocumentDependencies2(path, false, false, false);
            string prev = deps.First(s => s.EndsWith("MR-1200-BLIND-STUDY.SLDASM", StringComparison.OrdinalIgnoreCase));
            Console.WriteLine(sw.ReplaceReferencedDocument(path, prev, Path.GetFullPath(root + core)));
            var m = Open(rack2);
            Activate(m);
            Audit(m);
            int e = 0, w = 0;
            Console.WriteLine(m.Save3(1, ref e, ref w) + " " + e + " " + w);
        }

        if (mode == "clamp")
        {
            Begin();
            O(0, 0, 10);
            Extrude(6, "HEAD");
            SketchAgain();
            O(0, 0, 6);
            Extrude(22, "THREAD_ENVELOPE");
            Save(S + "MR-0123-M6X16.SLDPRT");
            Disk(S + "MR-0124-SPREADER", 18, 6.4, 1.6);
            Begin();
            double r = 10 / Math.Sqrt(3);
            for (int i = 0; i < 6; i++)
            {
                double t = i * Math.PI / 3, p = (i + 1) * Math.PI / 3;
                L(r * Math.Cos(t), r * Math.Sin(t), r * Math.Cos(p), r * Math.Sin(p));
            }

            O(0, 0, 6);
            End(S + "MR-0125-NUT", 5);
            New(true);
            Put(S + "MR-0123-M6X16");
            Put(S + "MR-0124-SPREADER", 11);
            Put(S + "MR-0125-NUT", 12.6);
            Audit(d);
            Finish("02_mounting/MR-2201-CLAMP");
        }

        if (mode == "rails")
        {
            foreach (string p in new[]
            {
                web,
                faceV2,
                leg,
                clamp
            }

            )
                Open(p);
            New(true);
            var side = Insert(web, X(.247, .1, .09), true);
            Insert(web, X(-.25, .1, .09), true);
            Bank(side, true);
            Bank(side, false);
            Audit(d, 58);
            d.ShowNamedView2("", 7);
            Save("02_mounting/MR-2202-CARRIERS.SLDASM");
        }

        if (mode == "adjust")
        {
            var a = Open(banks);
            Activate(a);
            RailCheck(a);
            var f = (Dimension)a.Parameter("D1@FRONT_OFFSET");
            var b = (Dimension)a.Parameter("D1@REAR_OFFSET");
            Console.WriteLine(f.SystemValue + " " + b.SystemValue);
            try
            {
                f.SystemValue = .12;
                RailCheck(a);
                b.SystemValue = .442;
                RailCheck(a);
            }
            finally
            {
                f.SystemValue = .08;
                b.SystemValue = .482;
                RailCheck(a);
            }
        }

        if (mode == "fasteners")
        {
            Begin();
            O(0, 0, 13);
            Extrude(5, "HEAD");
            SketchAgain();
            O(0, 0, 8);
            Extrude(19, "THREAD_ENVELOPE");
            Save(S + "MR-0126-M8X14.SLDPRT");
            Begin();
            Rect(-7, -9, 14, 18);
            O(0, 0, 8);
            End(S + "MR-0127-T8-NUT", 5);
            New(true);
            Put(S + "MR-0126-M8X14");
            Put(S + "MR-0127-T8-NUT", 12);
            Audit(d);
            Finish("01_core/MR-1312-SLOT-SET");
            Begin();
            L(0, 0, 170, 0);
            L(170, 0, 0, 170);
            L(0, 170, 0, 0);
            foreach (double q in new[]
            {
                80.0,
                125
            }

            )
            {
                O(20, q, 8.5);
                O(q, 20, 8.5);
            }

            End("01_core/MR-1311-GUSSET", 3);
        }

        if (mode == "brace")
        {
            Open(plate);
            Open(fix);
            New(true);
            foreach (int k in new[]
            {
                -1,
                1
            }

            )
            {
                foreach (double y in new[]
                {
                    .12,
                    .66
                }

                )
                    foreach (double z in new[]
                    {
                        .15,
                        .4456,
                        .7412
                    }

                    )
                        Insert(fix, X(k * .242, y, z, k), true);
                foreach (int j in new[]
                {
                    1,
                    -1
                }

                )
                {
                    double x = k * .29, z = j == 1 ? .05 : .8412;
                    int n = -k * j;
                    Insert(plate, new double[] { 0, -n, 0, -k, 0, 0, 0, 0, j, x, n == 1 ? .683 : .680, z, 1, 0, 0, 0 }, true);
                    foreach (double q in new[]
                    {
                        .080,
                        .125
                    }

                    )
                        foreach (int t in new[]
                        {
                            0,
                            1
                        }

                        )
                        {
                            double px = x - k * (t == 0 ? .02 : q), pz = z + j * (t == 0 ? q : .02);
                            Insert(fix, t == 1 ? new double[] { 0, -1, 0, 0, 0, 1, -1, 0, 0, px, .688, pz, 1, 0, 0, 0 } : new double[] { 0, -1, 0, 1, 0, 0, 0, 0, 1, px, .688, pz, 1, 0, 0, 0 }, true);
                        }
                }
            }

            Audit(d);
            d.ShowNamedView2("", 7);
            Save(reinforce);
        }

        if (mode == "merge")
        {
            Open(reinforce);
            string path = Path.GetFullPath(root + rack3);
            File.Copy(root + rack2, path);
            string prev = ((string[])sw.GetDocumentDependencies2(path, false, false, false)).First(s => s.EndsWith("MR-2000-RAILS.SLDASM", StringComparison.OrdinalIgnoreCase));
            Console.WriteLine(sw.ReplaceReferencedDocument(path, prev, Path.GetFullPath(root + banks)));
            d = Open(rack3);
            Activate(d);
            d.ShowConfiguration2("FULL-STUDY");
            var comp = Insert(reinforce, X(0, 0, 0), true);
            Audit(d);
            d.ShowConfiguration2("BARE-CORE");
            foreach (Component2 c in (object[])((AssemblyDoc)d).GetComponents(true))
                if (c.Name2.Contains("1310"))
                    c.SetSuppression2(0);
            d.ShowConfiguration2("FULL-STUDY");
            int e = 0, w = 0;
            Console.WriteLine(d.Save3(1, ref e, ref w) + " " + e + " " + w);
        }

        if (mode == "exhaust")
        {
            Begin();
            Rect(-110, -110, 220, 220);
            Rect(-104, -29, 208, 58);
            CornerHoles();
            End(H + "MR-6101-BASE", 4);
            Begin();
            Rect(-110, -33, 220, 66);
            Rect(-104, -29, 208, 58);
            End(H + "MR-6102-SEAL", 7);
            Begin();
            Rect(-110, -110, 220, 220);
            Rect(-106, -106, 212, 212);
            End(H + "MR-6103-WALL", 56);
            Disk(H + "MR-6104-BOSS", 8, 4.5, 56);
            foreach (int n in new[]
            {
                160,
                200
            }

            )
            {
                Begin();
                Rect(-110, -110, 220, 220);
                O(0, 0, n - 6);
                CornerHoles();
                End(H + "MR-" + (6100 + n) + "-LID", 4);
                Disk(H + "MR-" + (6101 + n) + "-OUTLET", n, n - 6, 32);
            }

            New(true);
            Put(H + "MR-6102-SEAL", 0, 713, 844.2, "z");
            Put(H + "MR-6101-BASE", 0, 713, 851.2, "z");
            Put(H + "MR-6103-WALL", 0, 713, 855.2, "z");
            foreach (int i in new[]
            {
                -1,
                1
            }

            )
                foreach (int j in new[]
                {
                    -1,
                    1
                }

                )
                    Put(H + "MR-6104-BOSS", i * 102, 713 + j * 102, 855.2, "z");
            foreach (int n in new[]
            {
                160,
                200
            }

            )
            {
                Put(H + "MR-" + (6100 + n) + "-LID", 0, 713, 911.2, "z");
                Put(H + "MR-" + (6101 + n) + "-OUTLET", 0, 713, 915.2, "z");
            }

            d.ConfigurationManager.ActiveConfiguration.Name = "DUCT-160";
            d.AddConfiguration3("DUCT-200", "", "", 0);
            foreach (string name in new[]
            {
                "DUCT-200",
                "DUCT-160"
            }

            )
            {
                d.ShowConfiguration2(name);
                foreach (Component2 c in (object[])((AssemblyDoc)d).GetComponents(true))
                    if (c.Name2.StartsWith(name == "DUCT-160" ? "MR-630" : "MR-626"))
                        c.SetSuppression2(0);
                Audit(d);
            }

            Finish(H + "MR-6100-EXHAUST");
        }

        if (mode == "guides")
        {
            foreach (int size in new[]
            {
                80,
                120
            }

            )
            {
                double pitch = size == 80 ? 71.5 : 105;
                Begin();
                Rect(-size / 2, -size / 2, size, size);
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
                for (double x = -size / 2 + 8; x <= size / 2 - 8; x += 8)
                {
                    double len = Math.Sqrt(Math.Pow(size / 2 - 4, 2) - Math.Pow(Math.Abs(x) + 3, 2));
                    Rect(x - 3, -len, 6, len * 2);
                }

                End(I + "MR-" + (5300 + size) + "-GUARD", 3);
            }

            Begin();
            L(0, 0, 96, 0);
            L(96, 0, 96, 41);
            L(96, 41, 172, 41);
            L(172, 41, 172, 168);
            L(172, 168, 0, 168);
            L(0, 168, 0, 0);
            End(I + "MR-5301-CHEEK", 2);
            Box(I + "MR-5302-SILL", 160, 47, 4);
            Box(I + "MR-5303-BRIDGE", 160, 8, 4);
            Box(I + "MR-5304-BAFFLE", 210, 125, 3);
            Box(I + "MR-5305-SEAL", 30, 168, 4);
            New(true);
            foreach (int size in new[]
            {
                80,
                120
            }

            )
                for (int i = 0; i < 480 / size; i++)
                {
                    double x = -240 + size * (i + .5);
                    string p = I + "MR-" + (5300 + size) + "-GUARD";
                    if (size == 120)
                        Put(p, x, 36, 157, "y");
                    else
                        Put(p, x, 52, 82, "z");
                }

            foreach (double x in new[]
            {
                -242.0,
                240
            }

            )
                Put(I + "MR-5301-CHEEK", x, 4, 50);
            foreach (double x in new[]
            {
                -240.0,
                -80,
                80
            }

            )
            {
                Put(I + "MR-5302-SILL", x, 8, 50, "y");
                Put(I + "MR-5303-BRIDGE", x, 92, 50, "z");
            }

            foreach (double x in new[]
            {
                -210.0,
                0
            }

            )
                Put(I + "MR-5304-BAFFLE", x, 179, 93, "y");
            foreach (double x in new[]
            {
                -270.0,
                240
            }

            )
                Put(I + "MR-5305-SEAL", x, 4, 50, "y");
            Audit(d);
            Finish(I + "MR-5300-GUIDES");
        }

        if (mode == "air")
        {
            Open("05_intake/MR-5300-GUIDES.SLDASM");
            Open("06_exhaust/MR-6100-EXHAUST.SLDASM");
            d = Open(rack3);
            Activate(d);
            d.ShowConfiguration2("FULL-STUDY");
            Insert("05_intake/MR-5300-GUIDES.SLDASM", X(0, 0, 0), true);
            Insert("06_exhaust/MR-6100-EXHAUST.SLDASM", X(0, 0, 0), true);
            foreach (string name in new[]
            {
                "DUCT-160",
                "DUCT-200"
            }

            )
            {
                d.ShowConfiguration2("FULL-STUDY");
                d.AddConfiguration3(name, "", "", 0);
            }

            foreach (string name in new[]
            {
                "DUCT-160",
                "DUCT-200",
                "BARE-CORE",
                "DIRECT-DOOR",
                "EXTRACTION",
                "ROOM-EXHAUST",
                "FULL-STUDY"
            }

            )
            {
                d.ShowConfiguration2(name);
                foreach (Component2 c in (object[])((AssemblyDoc)d).GetComponents(true))
                {
                    if (c.Name2.Contains("5300"))
                        c.SetSuppression2(name == "BARE-CORE" || name == "DIRECT-DOOR" ? 0 : 2);
                    if (c.Name2.Contains("6100"))
                    {
                        if (name.StartsWith("DUCT"))
                        {
                            c.SetSuppression2(2);
                            c.ReferencedConfiguration = name;
                        }
                        else
                            c.SetSuppression2(0);
                    }
                }

                Console.WriteLine(string.Join(" ", ((object[])((AssemblyDoc)d).GetComponents(false)).Cast<Component2>().Where(c => !c.IsSuppressed() && (c.Name2.Contains("LID") || c.Name2.StartsWith("MR-5300-GUIDES") && c.Name2.IndexOf('/') < 0)).Select(c => c.Name2)));
                Audit(d);
            }

            int e = 0, w = 0;
            Console.WriteLine(d.Save3(1, ref e, ref w) + " " + e + " " + w);
        }

        if (mode == "key")
        {
            Open(core);
            Begin();
            double r = 5 / Math.Sqrt(3);
            for (int i = 0; i < 6; i++)
            {
                double t = i * Math.PI / 3, p = (i + 1) * Math.PI / 3;
                L(r * Math.Cos(t), r * Math.Sin(t), r * Math.Cos(p), r * Math.Sin(p));
            }

            End("_scratch/KEY-5", 80);
            Open("_scratch/KEY-5.SLDPRT");
            New(true);
            Insert(core, X(0, 0, 0), true);
            var tool = Insert("_scratch/KEY-5.SLDPRT", X(0, 0, 0), false);
            var a = (AssemblyDoc)d;
            foreach (double x in new[]
            {
                -.27,
                .27
            }

            )
                foreach (double y in new[]
                {
                    .12,
                    .66
                }

                )
                    foreach (double z in new[]
                    {
                        .07,
                        .8212
                    }

                    )
                        foreach (int axis in new[]
                        {
                            1,
                            2
                        }

                        )
                        {
                            int sign = axis == 1 ? (y < .4 ? 1 : -1) : (z < .4 ? 1 : -1);
                            double off = -.067 * sign;
                            double[] pose = axis == 2 ? new double[]
                            {
                                0,
                                0,
                                sign,
                                sign,
                                0,
                                0,
                                0,
                                1,
                                0,
                                x,
                                y,
                                z + off,
                                1,
                                0,
                                0,
                                0
                            }

                            : new double[]
                            {
                                0,
                                sign,
                                0,
                                -sign,
                                0,
                                0,
                                0,
                                0,
                                1,
                                x,
                                y + off,
                                z,
                                1,
                                0,
                                0,
                                0
                            };
                            tool.Transform2 = (MathTransform)((MathUtility)sw.GetMathUtility()).CreateTransform(pose);
                            var im = a.InterferenceDetectionManager;
                            im.TreatCoincidenceAsInterference = false;
                            im.TreatSubAssembliesAsComponents = false;
                            var hits = im.GetInterferences();
                            Console.WriteLine(x + " " + y + " " + z + " " + axis + " " + im.GetInterferenceCount());
                            im.Done();
                        }

            Save("_scratch/KEY-FINAL.SLDASM");
        }

        if (mode == "outputs")
        {
            foreach (string p in new[]
            {
                frame,
                faceV2,
                banks,
                core,
                rack3
            }

            )
            {
                d = Open(p);
                Activate(d);
                d.ForceRebuild3(false);
                if (p == rack3)
                    d.ShowConfiguration2("FULL-STUDY");
                Save("exports/step/" + Path.GetFileNameWithoutExtension(p) + ".step");
            }

            foreach (string n in new[]
            {
                "MR-5301-CHEEK",
                "MR-5380-GUARD",
                "MR-5420-GUARD",
                "MR-5302-SILL",
                "MR-5303-BRIDGE",
                "MR-5304-BAFFLE",
                "MR-6260-LID",
                "MR-6261-OUTLET",
                "MR-6300-LID",
                "MR-6301-OUTLET",
                "MR-6101-BASE",
                "MR-6103-WALL",
                "MR-6104-BOSS"
            }

            )
            {
                d = Open((n.StartsWith("MR-5") ? I : H) + n + ".SLDPRT");
                Activate(d);
                bool placeholder = n.StartsWith("MR-5302-") || n.StartsWith("MR-5303-") || n.StartsWith("MR-5304-");
                Save((placeholder ? "exports/study/" : "exports/stl/") + n + ".STL");
            }
        }

        if (mode == "swing")
        {
            Open("03_front/MR-3003-LEAF.SLDPRT");
            File.Copy(root + "03_front/MR-3000-FRONT.SLDASM", root + swing);
            d = Open(swing);
            Activate(d);
            d.ConfigurationManager.ActiveConfiguration.Name = "CLOSED";
            foreach (string n in new[]
            {
                "OPEN-45",
                "OPEN-90",
                "OPEN-105"
            }

            )
                d.AddConfiguration3(n, "", "", 0);
            d.ShowConfiguration2("CLOSED");
            foreach (Component2 c in (object[])((AssemblyDoc)d).GetComponents(true))
                if (c.Name2.StartsWith("MR-3003"))
                {
                    int k = c.Name2.EndsWith("-1") ? -1 : 1;
                    double t = 105 * k * Math.PI / 180, cs = Math.Cos(t), sn = Math.Sin(t);
                    double pivot = k * .269, dx = (k == 1 ? .001 : -.268) - pivot;
                    double[] pose =
                    {
                        sn,
                        -cs,
                        0,
                        cs,
                        sn,
                        0,
                        0,
                        0,
                        1,
                        pivot + cs * dx - sn * .004,
                        sn * dx + cs * .004,
                        .222,
                        1,
                        0,
                        0,
                        0
                    };
                    d.ClearSelection2(true);
                    c.Select4(false, null, false);
                    ((AssemblyDoc)d).UnfixComponent();
                    c.Transform2 = (MathTransform)((MathUtility)sw.GetMathUtility()).CreateTransform(pose);
                    d.ClearSelection2(true);
                    c.Select4(false, null, false);
                    ((AssemblyDoc)d).FixComponent();
                    d.ClearSelection2(true);
                }

            foreach (int angle in new[]
            {
                0,
                45,
                90
            }

            )
                foreach (int k in new[]
                {
                    -1,
                    1
                }

                )
                {
                    double t = angle * k * Math.PI / 180, cs = Math.Cos(t), sn = Math.Sin(t);
                    double pivot = k * .269, dx = (k == 1 ? .001 : -.268) - pivot;
                    double[] pose =
                    {
                        sn,
                        -cs,
                        0,
                        cs,
                        sn,
                        0,
                        0,
                        0,
                        1,
                        pivot + cs * dx - sn * .004,
                        sn * dx + cs * .004,
                        .222,
                        1,
                        0,
                        0,
                        0
                    };
                    Console.WriteLine(Insert("03_front/MR-3003-LEAF.SLDPRT", pose, true).Name2);
                }

            foreach (string n in new[]
            {
                "OPEN-45",
                "OPEN-90",
                "OPEN-105",
                "CLOSED"
            }

            )
            {
                d.ShowConfiguration2(n);
                foreach (Component2 c in (object[])((AssemblyDoc)d).GetComponents(true))
                    if (c.Name2.StartsWith("MR-3003"))
                    {
                        int index = (int.Parse(c.Name2.Split('-').Last()) - 1) / 2;
                        c.SetSuppression2(new[] { "OPEN-105", "CLOSED", "OPEN-45", "OPEN-90" }[index] == n ? 2 : 0);
                    }
            }

            foreach (string n in new[]
            {
                "OPEN-45",
                "OPEN-90",
                "OPEN-105",
                "CLOSED"
            }

            )
            {
                d.ShowConfiguration2(n);
                Audit(d);
                foreach (Component2 c in (object[])((AssemblyDoc)d).GetComponents(true))
                    if (!c.IsSuppressed() && c.Name2.StartsWith("MR-3003"))
                        Console.WriteLine(n + " " + c.Name2 + " " + string.Join(" ", (double[])c.GetBox(false, false)));
            }

            int e = 0, w = 0;
            Console.WriteLine(d.Save3(1, ref e, ref w) + " " + e + " " + w);
        }

        if (mode == "service")
        {
            Open(master);
            Open(rack3);
            Open(swing);
            New(true);
            var rack = Insert(rack3, X(0, 0, 0), true);
            rack.ReferencedConfiguration = "EXTRACTION";
            d.EditRebuild3();
            var front = Insert(swing, X(0, 0, 0), true);
            d.ConfigurationManager.ActiveConfiguration.Name = "OPEN-90";
            foreach (string n in new[]
            {
                "OPEN-45",
                "OPEN-105"
            }

            )
                d.AddConfiguration3(n, "", "", 0);
            foreach (string n in new[]
            {
                "OPEN-45",
                "OPEN-105",
                "OPEN-90"
            }

            )
            {
                d.ShowConfiguration2(n);
                foreach (Component2 c in (object[])((AssemblyDoc)d).GetComponents(true))
                    c.ReferencedConfiguration = c.Name2.StartsWith("MR-3010") ? n : "EXTRACTION";
                d.EditRebuild3();
            }

            foreach (string n in new[]
            {
                "OPEN-45",
                "OPEN-105",
                "OPEN-90"
            }

            )
            {
                d.ShowConfiguration2(n);
                Audit(d);
                foreach (Component2 c in (object[])((AssemblyDoc)d).GetComponents(true))
                    Console.WriteLine(c.Name2 + " " + c.ReferencedConfiguration);
            }

            d.ShowNamedView2("", 7);
            CheckService(d);
            Save(rack4);
            Save("exports/step/RATRACK-MR-0004-SERVICE.step");
        }
    }
}
