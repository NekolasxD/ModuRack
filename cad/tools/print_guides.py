"""Print orientation and MR-1421 fit checks. Run from repository root."""
from collections import Counter
import math
from pathlib import Path
import sys
from OCP.BRepMesh import BRepMesh_IncrementalMesh
from OCP.TopLoc import TopLoc_Location
from OCP.TopAbs import TopAbs_REVERSED
from OCP.BRep import BRep_Tool
from check_prototype import (read, box, require, BRepCheck_Analyzer, TopoDS,
                             TopAbs_FACE, items, BRepAdaptor_Surface, GeomAbs_Cylinder)
from check_frame_kit import overlap, BRepPrimAPI_MakeCylinder, gp_Pnt, gp_Dir, gp_Ax2
from stock_core import BRepBuilderAPI_Transform, gp_Trsf


def mesh(s):
    BRepMesh_IncrementalMesh(s,.01,False,.10,True)
    for f in items(s,TopAbs_FACE):
        loc=TopLoc_Location()
        t=BRep_Tool.Triangulation_s(TopoDS.Face(f),loc)
        for i in range(1,t.NbTriangles()+1):
            ids=list(t.Triangle(i).Get())
            if f.Orientation()==TopAbs_REVERSED:
                ids.reverse()
            tri=[]
            for j in ids:
                x,y,z=t.Node(j).Transformed(loc.Transformation()).Coord()
                tri.append(tuple(round(d,6) for d in (y+24.2,z+5,x)))
            yield tri


def normal(a,b,c):
    u=[j-i for i,j in zip(a,b)]
    v=[j-i for i,j in zip(a,c)]
    return [u[i-2]*v[i-1]-u[i-1]*v[i-2] for i in range(3)]


def validate(tris,r):
    edges=Counter()
    volume=0
    for tri in tris:
        a,b,c=tri
        require(math.hypot(*normal(a,b,c))>1e-10,'Zero area')
        for pair in ((a,b),(b,c),(c,a)):
            edges[pair]+=1
        volume+=sum(x*y for x,y in zip(a,normal(a,b,c)))/6
    require(all(n==1 and edges[b,a]==1 for (a,b),n in edges.items()),'Open mesh')
    expected=48.4*60*24-40.4*55*14-math.pi*r*r*10
    require(abs(volume-expected)<1,'STL volume or winding')
    require([(min(d),max(d)) for d in zip(*(p for t in tris for p in t))]==
            [(0,48.4),(0,60),(0,24)],'Print orientation')


def tool(model,r):
    s,=read(model)
    require(BRepCheck_Analyzer(s).IsValid(),'Invalid guide')
    found=False
    for f in items(s,TopAbs_FACE):
        face=BRepAdaptor_Surface(TopoDS.Face(f))
        if face.GetType()!=GeomAbs_Cylinder:
            continue
        cyl=face.Cylinder()
        _,y,z=cyl.Location().Coord()
        require(abs(cyl.Radius()-r)<1e-6 and abs(y)+abs(z-20)<1e-6 and
                abs(cyl.Axis().Direction().X())>.9999,'Guide centre')
        found=True
    require(found,'No bore')
    beam,=[p for p in read('1421') if box(p)[3]==600]
    for sign in (-1,1):
        for side in (0,1):
            tr=gp_Trsf()
            tr.SetValues(0,1-side,side,30, 0,-side*sign,(1-side)*sign,0,
                         sign,0,0,300-300*sign)
            part=BRepBuilderAPI_Transform(beam,tr,True).Shape()
            require(overlap(s,part)<1e-5,'Guide obstruction')
            for offset in (0,1):
                pin=BRepPrimAPI_MakeCylinder(gp_Ax2(gp_Pnt(10,offset,20),gp_Dir(1,0,0)),3.45,28).Shape()
                require((overlap(pin,part)>1e-5)==bool(offset),'Access axis control')
    path=Path('cad/exports/stl')/(Path(next(Path('cad/exports/step').glob('*MR-'+model+'-*'))).stem+'.STL')
    if '--write' in sys.argv:
        tris=list(mesh(s))
        validate(tris,r)
        with path.open('w',encoding='ascii',newline='\n') as out:
            print('solid RATRACK',file=out)
            for tri in tris:
                n=normal(*tri)
                print('facet normal',*(v/math.hypot(*n) for v in n),file=out)
                print('outer loop',file=out)
                for p in tri:
                    print('vertex',*p,file=out)
                print('endloop','endfacet',sep='\n',file=out)
            print('endsolid RATRACK',file=out)
    points=[tuple(map(float,l.split()[1:])) for l in path.read_text().splitlines() if l.startswith('vertex ')]
    validate([points[i:i+3] for i in range(0,len(points),3)],r)
    print(model,len(points)//3,'triangles, closed mesh, four guide orientations')


if __name__=='__main__':
    tool('1425',1.6)
    tool('1426',5.9)
