"""MR-0007 rail support fit study. Run from root with check_step dependencies."""
from check_step import read, box, require, BRepCheck_Analyzer, GProp_GProps, BRepGProp
from OCP.BRepPrimAPI import BRepPrimAPI_MakeBox, BRepPrimAPI_MakeCylinder
from OCP.BRepAlgoAPI import BRepAlgoAPI_Cut, BRepAlgoAPI_Common
from OCP.BRepBuilderAPI import BRepBuilderAPI_Transform
from OCP.gp import gp_Ax2, gp_Dir, gp_Pnt, gp_Trsf, gp_Vec
from OCP.STEPControl import STEPControl_Writer, STEPControl_AsIs
from OCP.IFSelect import IFSelect_RetDone


def move(s, dy=0, dz=0):
    t = gp_Trsf()
    t.SetTranslation(gp_Vec(0, dy, dz))
    return BRepBuilderAPI_Transform(s, t, True).Shape()


def block(x, y, z, w, d, h):
    return BRepPrimAPI_MakeBox(gp_Pnt(x,y,z), w,d,h).Shape()


def volume(s):
    p = GProp_GProps()
    BRepGProp.VolumeProperties_s(s,p)
    return p.Mass()


def build(src, front, rear):
    parts = src[:28]
    # Group order also used by the preview.
    for i in (112,113,152,153,132,133,154,155):
        parts.append(move(src[i], front-180 if i in (112,113,152,153) else rear-610))
    for z in (150,445.6,741.2):
        for side in (-1,1):
            parts.append(move(src[int(side>0)],dz=z-70))
    for z in (150,445.6,741.2):
        for side in (-1,1):
            for y in (front+15,rear-13):
                def cylinder(x,r,h):
                    axis = gp_Ax2(gp_Pnt(side*x,y,z),gp_Dir(side,0,0))
                    return BRepPrimAPI_MakeCylinder(axis,r,h).Shape()
                parts.append(move(src[114 if side>0 else 123], y-195,z-150))
                parts.append(BRepAlgoAPI_Cut(cylinder(247,9,3),cylinder(246,3.2,5)).Shape())
                nut = block(254 if side>0 else -259,y-7,z-7,5,14,14)
                parts.append(BRepAlgoAPI_Cut(nut,cylinder(253,3.1,7)).Shape())
    # Solid keep-outs for stock angles, including room for their ribs.
    for z in (150,445.6,741.2):
        for x in (-290,250):
            for y in (140,600):
                parts.append(block(x,y,z+20 if z<700 else z-60,40,40,40))
    return parts


def check(parts, surroundings):
    all_parts = parts + surroundings
    bounds = list(map(box,all_parts))
    hits = []
    for i,a in enumerate(bounds[:len(parts)]):
        for j in range(i+1,len(bounds)):
            b = bounds[j]
            if all(min(a[k+3],b[k+3])-max(a[k],b[k])>1e-5 for k in range(3)):
                common = BRepAlgoAPI_Common(all_parts[i],all_parts[j])
                require(common.IsDone(), 'Boolean failed')
                v = volume(common.Shape())
                if v>1e-4:
                    hits.append((i,j,round(v,3)))
    require(not hits,str(hits[:12]))


if __name__ == '__main__':
    src = read('0006')
    require(len(src)==272 and box(src[110])==(247,100,90,250,680,801.2)
            and box(src[114])==(239,190,145,261,200,155), 'Unexpected source order')
    retained = [s for i,s in enumerate(src) if i>=28 and not
                (110<=i<=155 or 187<=i<=198 or 217<=i<=228)]
    for f,r in [(220,570),(180,570),(220,610),(180,610)]:
        parts = build(src,f,r)
        check(parts,retained)
        print(f,r,'clear',flush=True)
    writer = STEPControl_Writer()
    for part in parts:
        require(writer.Transfer(part,STEPControl_AsIs)==IFSelect_RetDone,'Transfer')
    require(writer.Write('cad/exports/step/RATRACK-MR-0007-STOCK.step')==IFSelect_RetDone,'Write')
    result = read('0007')
    require(len(result)==90 and all(BRepCheck_Analyzer(s).IsValid() for s in result),'Roundtrip')
    check(result,retained)
    print('Verified',len(result),'solids against',len(retained),'retained bodies')
