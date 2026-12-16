"""Run from repository root with cadquery-ocp 8.0.1.1.0. Offline MR-0006 regression."""
import math
from OCP.BRepCheck import BRepCheck_Analyzer
from OCP.BRepGProp import BRepGProp
from OCP.GProp import GProp_GProps
from OCP.STEPControl import STEPControl_Reader
from OCP.TopExp import TopExp_Explorer
from OCP.TopAbs import TopAbs_SOLID,TopAbs_VERTEX
from OCP.BRepBndLib import BRepBndLib
from OCP.Bnd import Bnd_Box
from OCP.BRep import BRep_Tool
from OCP.TopoDS import TopoDS
from pathlib import Path
def items(shape,typ):
    it=TopExp_Explorer(shape,typ)
    while it.More():
        yield it.Current()
        it.Next()
def box(shape):
    b=Bnd_Box()
    BRepBndLib.AddOptimal_s(shape,b,False,False)
    return tuple(round(v,4) for v in b.CornerMin().Coord()+b.CornerMax().Coord())
def read(n):
    r=STEPControl_Reader()
    from OCP.IFSelect import IFSelect_RetDone
    path, = Path("cad/exports/step").glob("*MR-"+n+"-*")
    if r.ReadFile(str(path)) != IFSelect_RetDone or not r.TransferRoots():
        raise ValueError(f"Cannot import {path}")
    return list(items(r.OneShape(),TopAbs_SOLID))
def vertices(s):
    return {tuple(round(v,5) for v in BRep_Tool.Pnt_s(TopoDS.Vertex(p)).Coord()) for p in items(s,TopAbs_VERTEX)}

def require(condition, message):
    if not condition:
        raise ValueError(message)


def verify(model="0006"):
    solids = read(model)
    require(len(solids) > 0, "No solids")
    bounds = [box(s) for s in solids]
    rails = [s for s, (x,y,z,X,Y,Z) in zip(solids,bounds)
             if round(Z-z, 3) == 714.4 and round(Y-y, 3) == 2]
    require(len(rails) == 4, "Expected four mounting faces")
    require(sorted(box(s)[1] for s in rails) == [180,180,610,610], "Mounting stations")
    for s in rails:
        require(BRepCheck_Analyzer(s).IsValid(), "Invalid rail solid")
        points = vertices(s)
        xs = sorted(set(abs(p[0]) for p in points))
        zs = sorted(set(p[2] for p in points))
        require(xs == [225.5,227.8,237.3,245], "Rail edge or pitch changed")
        expected = [90 + u*44.45 + v for u in range(16) for v in (6.35,22.225,38.1)]
        require(len(zs) == 98 and len(points) == 392, "Hole count")
        for i, center in enumerate(expected):
            lo, hi = zs[2*i+1:2*i+3]
            require(abs((lo+hi)/2-center)<1e-4 and abs(hi-lo-9.5)<1e-4, "U phase")
    for y in (180,610):
        pair = sorted(box(s) for s in rails if box(s)[1] == y)
        require(len(pair)==2 and pair[1][0]-pair[0][3]==451, "Opening")
    if model == "2202":
        return
    deck, = [b for b in bounds if b[:2] == (-250,140) and b[3:5] == (250,640)]
    require(abs(min(box(s)[2] for s in rails)-deck[5]-2.4)<1e-4,"Deck gap")
    if model != "0006":
        return
    vent, = [s for s in solids if box(s)==(-290,680,841.2,290,746,844.2)]
    props = GProp_GProps()
    BRepGProp.VolumeProperties_s(vent,props)
    area = (580*66-props.Mass()/3)/100
    require(abs(area-198.72)<.01,"Grille void area")
    print(f"Vent geometric area {area:.2f} cm2")
    for width in (430,482.6):
        require(sum(math.isclose(X-x,width) for x,y,z,X,Y,Z in bounds)==3,"Equipment count")
    for s in solids:
        require(BRepCheck_Analyzer(s).IsValid(), f"Invalid solid {box(s)}")


if __name__ == "__main__":
    face, = read("2203")
    require(box(face)==(0,-7.05,0,2,12.45,714.4), "Face envelope")
    for model in ("2202","0003","0004","0006"):
        verify(model)
        print(model,"OK")
