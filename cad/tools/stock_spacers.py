"""Derive the M6 x 25 and split-spacer trial from the 600 x 580 open frame."""
from check_step import STEPControl_Reader, items, TopAbs_SOLID, box, require
from stock_modules import cylinder, cut, export


def trial():
    r = STEPControl_Reader()
    r.ReadFile('cad/exports/step/RATRACK-MR-1410-16-600-580.step')
    require(r.TransferRoots()>0,'Missing 600 mm frame')
    parts = []
    replaced = set()
    for solid in items(r.OneShape(),TopAbs_SOLID):
        x,y,z,X,Y,Z = box(solid)
        sign = 1 if x>0 else -1
        lo,hi = sorted([abs(x),abs(X)])
        cy,cz = (y+Y)/2,round((z+Z)/2,4)
        if cy in (195,597) and cz in (150,445.6,741.2) and (lo,hi) in ((245,271),(247,260)):
            def axial(offset,radius,length):
                return cylinder((sign*offset,cy,cz),(sign,0,0),radius,length)
            replaced.add((sign,cy,cz,lo))
            if lo==245:
                parts.append(axial(245,3,25))
            else:
                bore=axial(246,3.25,15)
                for start,length in ((247,3),(250,10)):
                    parts.append(cut(axial(start,7.5,length),bore))
        else:
            parts.append(solid)
    require(len(replaced)==24 and len(parts)==171,'Unexpected source geometry')
    export('1411',parts,[])


if __name__ == '__main__':
    trial()
