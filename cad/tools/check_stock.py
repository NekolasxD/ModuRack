"""Validate the exported stock rail geometry from repository root with cadquery-ocp."""
from pathlib import Path
from check_step import (STEPControl_Reader, items, TopAbs_SOLID, BRepCheck_Analyzer,
                        require, box, vertices)
from stock_core import check


def verify(path, u, width, depth, full=False):
    r = STEPControl_Reader()
    r.ReadFile(str(path))
    require(r.TransferRoots()>0, str(path))
    solids = list(items(r.OneShape(), TopAbs_SOLID))
    require(all(BRepCheck_Analyzer(s).IsValid() for s in solids), 'Invalid solid')
    bounds = [box(s) for s in solids]
    h = round(u*44.45, 4)
    for sign in (-1,1):
        for y in (180, depth+30):
            face = (227 if sign>0 else -245,y,90.6,
                    245 if sign>0 else -227,y+2,round(90+h-.6,4))
            require(bounds.count(face)==1, 'Expected one face at '+str(face))
            pts = vertices(solids[bounds.index(face)])
            for j in range(u):
                for off in (6.35,22.225,38.1):
                    for x in (227.8,237.3):
                        for dz in (-4.75,4.75):
                            z = round(90+44.45*j+off+dz,5)
                            require((sign*x,y,z) in pts,'Rail hole position')
        x = sign*(width/2-70)
        for y in (120,80+depth):
            require((x-19.5,y-19.5,-9.6,x+19.5,y+19.5,8.4) in bounds,'Pad')
        x = sign*(width/2-20)
        for z in (150,90+h/2,30+h):
            require((x-20,140,round(z-20,4),x+20,60+depth,round(z+20,4)) in bounds,
                    'Crossmember')
    require((-width/2,100,round(134.8+h,4),width/2,100+depth,round(152.8+h,4))
            in bounds,'Plywood')
    if full:
        require(len(solids)==252,'Unexpected enclosed model')
    check(solids,[])
    print(path.name,len(solids),'solids',12*u,'holes OK',flush=True)


if __name__ == '__main__':
    folder = Path('cad/exports/step')
    verify(folder/'RATRACK-MR-0012-NATIVE.step',16,580,580,True)
    for path in sorted(folder.glob('RATRACK-MR-1410-*.step')):
        verify(path,*map(int,path.stem.split('-')[-3:]))
