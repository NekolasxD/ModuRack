"""Reproduce the MR-1424 commercial envelope study on the MR-1423 STEP."""
import csv
from pathlib import Path
from check_step import read, box, require
from check_frame_kit import overlap, gp_Pnt, BRepPrimAPI_MakeBox
from check_blind import main as frame

ROOT = Path('cad/preparation')


def run(model="1423"):
    if model=='1423': frame(model)
    shift=0 if model=='1423' else 5
    parts = [(box(s), s) for s in read(model)]
    rails = [b for b,s in parts if round(b[5]-b[2],4)==714.4]
    require(len(rails)==4 and all(b[2]==92.8+shift and b[5]==807.2+shift for b in rails),'End gaps')
    require(max(b[5] for b,s in parts)==850+2*shift,'Frame top')
    def blocked(width,depth,height,z):
        # Union of all translated body positions on a straight insertion path.
        sweep=BRepPrimAPI_MakeBox(gp_Pnt(-width/2,160-depth,z-height/2),width,depth*2,height).Shape()
        t=box(sweep)
        return any(overlap(sweep,s)>1e-5 for b,s in parts
                   if all(b[i]<t[i+3] and b[i+3]>t[i] for i in range(3)))
    require(blocked(452,400,44,450) and not blocked(450,400,44,450),'Entry controls')
    rows=[]
    with (ROOT/'cases.csv').open() as f:
        cases=list(csv.DictReader(f))
    require([r['id'] for r in cases]==list('ABCDEF'),'Case manifest')
    neighbours=[]
    for r in cases:
        u,w,d,h,first=[int(r[k]) for k in ('u','width','depth','height','first_u')]
        require(1<=first<=17-u,'U location')
        bottom=94.4+shift+(first-1+u/2)*44.45-h/2
        neighbours.append((r['id'],bottom,bottom+h))
        for pos in sorted({1,first,17-u}):
            z=94.4+shift+(pos-1+u/2)*44.45
            hit=blocked(w,d,h,z)
            budget_hit=blocked(w+2,d,h,z)
            require(not hit and not budget_hit,'Unexpected body strike '+r['id'])
            rows.append([r['id'],pos,round(z,3),round(451.1-w-2,2),round(u*44.45-h,2),
                         746-160-d,746-160-d-90,int(hit),int(budget_hit)])
    clashes=[(a,b,round(top-low,3)) for a,_,top in neighbours for b,low,_ in neighbours
             if a<b and top>low]
    require(clashes==[('E','F',.2)],'Adjacent envelope control')
    print('Adjacent nominal overlap',clashes)
    require(any(r[5]<0 for r in rows) and any(r[5]>0 for r in rows),'Depth controls')
    print(model,len(rows),'positions')
    if model!='1423': return
    with (ROOT/'case-fit.csv').open('w',newline='') as f:
        writer=csv.writer(f,lineterminator='\n')
        writer.writerow(['id','first_u','centre_z','entry_after_2','pitch_minus_height',
                         'to_skin','after_90_service','body_hit','padded_hit'])
        writer.writerows(rows)
    print(len(rows),'placements, bare and padded insertion, two entry controls')


if __name__=='__main__':
    run()
    run("1434")
    run("1435")
