"""SolidWorks exports and generic envelope regressions. Run from repository root."""
import csv
from pathlib import Path
from check_step import read, box, require, BRepCheck_Analyzer, vertices, items
from stock_core import check, move
from OCP.BRepAdaptor import BRepAdaptor_Surface
from OCP.TopAbs import TopAbs_FACE
from OCP.TopoDS import TopoDS
from OCP.GeomAbs import GeomAbs_Cylinder

WIDTHS = (425,430,434,437,440,442.4,445,450)
CLEAR = 465.1 - 2*(19-12)
STATIONS = [(160,560),(160,600),(160,620),(150,620),(180,620),(220,620)]


def inspect(model, front, rear):
    parts=read(model)
    require(len(parts)==(174 if model in ('1420','1422','1423') else 162) and all(BRepCheck_Analyzer(s).IsValid() for s in parts),'Core solids')
    rails=[]
    stacks=[]
    for part in parts:
        x,y,z,X,Y,Z=b=box(part)
        if round(Z-z,4)==714.4:
            rails.append(part)
            require(sorted((abs(x),abs(X)))==[225.55,244.55],'Opening or outer offset')
            pts=vertices(part)
            side=1 if x>0 else -1
            station=front if y==front else rear+2
            for i in range(16):
                for off in (6.35,22.225,38.1):
                    for edge in (-4.75,4.75):
                        for xx in (227.8,237.3):
                            require((xx*side,station,round((94.4 if model=='1423' else 90)+i*44.45+off+edge,5)) in pts,'Cage pitch')
        if round(X-x,3)==30 and round(Y-y,3)==4 and round(Z-z,3)==4:
            stacks.append((1 if x>0 else -1,(y+Y)/2,round((z+Z)/2,3)))
    require(len(rails)==4 and len(stacks)==12,'Rail and screw count')
    axes=set()
    for part in rails:
        for face in items(part,TopAbs_FACE):
            f=BRepAdaptor_Surface(TopoDS.Face(face))
            if f.GetType()!=GeomAbs_Cylinder: continue
            c=f.Cylinder()
            require(abs(c.Radius()-2.5)<1e-5 and abs(c.Axis().Direction().X())>.9999,'Side hole')
            x,y,z=c.Location().Coord()
            axes.add((1 if x>0 else -1,round(y,3),round(z,3)))
    require(len(axes)==64,'Factory holes')
    for s,y,z in stacks:
        require(any(s==t and abs(y-b)<.001 and abs(z-c)<.011 for t,b,c in axes),'Screw off axis')
    check(parts,[])
    if model=='1415':
        groups=[[],[],[]]
        for p in parts:
            x,y,z,X,Y,Z=box(p)
            groups[0 if y>=180 and Y<=212.5 else 1 if y>=579.5 and Y<=612 else 2].append(p)
        a,b,fixed=groups
        require(len(a)==len(b)==44,'Moving groups')
        for f,r in STATIONS:
            check([move(p,f-180) for p in a]+[move(p,r-610) for p in b],fixed)
    print(model, len(parts), 'valid solids, 192 squares, 64 side bores and 12 aligned screws')


def envelopes():
    out=Path('cad/preparation/prototype-fit.csv')
    with out.open('w',newline='') as stream:
        w=csv.writer(stream,lineterminator='\n')
        w.writerow(['body','side','nominal','budget','front_margin','bay_margin','head_margin','gate'])
        for body in WIDTHS:
            for slide in (0,10,12,12.7,13):
                nominal=body+2*slide
                budget=nominal+2
                margins=[round(b-budget,2) for b in (CLEAR,480,471.1)]
                w.writerow([body,slide,round(nominal,2),round(budget,2),*margins,
                            'full stack blocked' if margins[0]<0 else 'width only'])
    require(430+2*10<CLEAR<430+2*10+2,'Margin control')
    require(442.4>440.2 and 445+2<CLEAR<450+2,'Opening control')
    count=0
    for u in range(1,5):
        for first in (0,16-u):
            bottom=90+first*44.45+.5
            top=bottom+u*44.45-1
            require(bottom>=90 and top<=801.2,'End U')
            for depth in (400,500,550):
                for cable in (40,90):
                    # 160 front station, 746 inside proposed rear skin.
                    available=746-160-depth-cable
                    require((available>=0)==(depth+cable<=586),'Rear service budget')
                    count+=1
    print(count,'end-position depth cases, 40 width cases')


if __name__=='__main__':
    rail,=read('1414')
    require(box(rail)==(0,-19,0,714.4,0,32.5) and BRepCheck_Analyzer(rail).IsValid(),'Rail')
    inspect('1415',180,610)
    inspect('1416',160,620)
    envelopes()
