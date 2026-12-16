"""Additional MR-1416 checks. Conservative axial sweeps against STEP bounds."""
from check_step import read, box, require
from check_prototype import WIDTHS
from pathlib import Path
import csv


def run():
    from stock_core import BRepPrimAPI_MakeBox, BRepAlgoAPI_Common, gp_Pnt, GProp_GProps, BRepGProp
    solids = read('1416')
    parts = [box(s) for s in solids]
    def overlap(bounds,w,y0,y1,lo,hi):
        body = BRepPrimAPI_MakeBox(gp_Pnt(-w/2,y0,lo), w,y1-y0,hi-lo).Shape()
        common = BRepAlgoAPI_Common(solids[parts.index(bounds)],body).Shape()
        props = GProp_GProps()
        BRepGProp.VolumeProperties_s(common,props)
        return props.Mass()>1e-6
    def hits(w, y0, y1, lo, hi):
        return [b for b in parts for x,y,z,X,Y,Z in [b]
                if x < w/2 and X > -w/2 and y < y1 and Y > y0 and z < hi and Z > lo]

    cases = 0
    for u in range(1,5):
        for first in range(17-u):
            lo = 90 + first*44.45 + .5
            hi = lo + u*44.45 - 1
            require(not hits(482.6,-500,160,lo,hi), 'Face sweep blocked')
            for width in WIDTHS:
                for side in (0,10,12,12.7):
                    budget = width + 2*side + 2
                    blocked = hits(budget,-500,660,lo,hi)
                    end = first in (0,16-u)
                    require(bool(blocked) == (budget > (440 if end else 451.1)), 'Unexpected sweep result')
                    cases += 1
    for bottom in (90.5,757.25):
        for width in (440,442.4,445):
            corners = [b for b in hits(width,640,660,bottom,bottom+43.45) if b[1]==640]
            require(len(corners)==(2 if width>440 else 0),'Rear angle count')
            for b in corners:
                require(overlap(b,width,640,660,bottom,bottom+43.45),'Rear angle solid')
    intrusions = [b for b in hits(480,162,620,90,801.2) if overlap(b,480,162,620,90,801.2)]
    require(len(intrusions)==36,'Head, seat and shank count')
    heads = [b for b in intrusions if round(b[3]-b[0],3)==4]
    require(len(heads)==12 and all(round(b[3]-b[0],3)==4 and
            min(abs(b[0]),abs(b[3]))==235.55 for b in heads), 'Bay intrusion changed')
    require(not any(overlap(b,471.1,162,620,90,801.2) for b in hits(471.1,162,620,90,801.2)), 'Narrowed bay')
    print(cases,'conservative sweeps, 12 head envelopes')

    with Path('cad/preparation/core.csv').open() as f:
        rows = list(csv.DictReader(f))
    require(all(None not in row and row['operation_or_hold'] for row in rows),'Malformed BOM')
    count = {row['item']:int(row['qty']) for row in rows}
    require(count['rail']==4 and count['support']==6 and count['support angle']==12,'Rail supports')
    for key in ('seat','rail bolt','rail nut','sleeve','thin shim','thick shim'):
        require(count[key]==len(heads),key)
    for length in (500,600,711.2):
        expected = sum(int(r['qty']) for r in rows if r['unit']=='m' and float(r['length_mm'])==length)
        actual = sum(sorted(round(b[i+3]-b[i],3) for i in range(3))==[40,40,length] for b in parts)
        require(expected==actual,'Cut list mismatch '+str(length))


if __name__=='__main__':
    run()
