"""MR-1421 and MR-1422. Dimensions in mm."""
from check_frame_kit import access
from check_prototype import inspect
from check_step import read, box, require, BRepCheck_Analyzer
from collections import Counter


def main(model='1422'):
    beam = read('1421')
    require(len(beam)==5 and all(BRepCheck_Analyzer(s).IsValid() for s in beam),'Joint assembly')
    require((0,-20,-20,600,20,20) in map(box,beam),'Transverse length')
    inspect(model,160,620)
    extents = Counter(box(s) for s in read(model))
    for x in (-280,280):
        for y,dy in ((120,1),(660,-1)):
            for z,dz in ((70,1),(830 if model=='1423' else 821.2,-1)):
                for axis,sign in ((1,dy),(2,dz)):
                    center = [x,y,z]
                    start = [v-6.5 for v in center]
                    end = [v+6.5 for v in center]
                    start[axis],end[axis] = sorted(round(center[axis]+sign*offset,4)
                                                   for offset in (10.5,40.5))
                    require(extents[tuple(start+end)]==1,'M8 position')
            foot = 230 if x>0 else -230
            require(extents[(foot-9,y-7,54.5,foot+9,y+7,59.5)]==1,'Foot nut')
    access(model,60.5)
    import csv
    with open(f'cad/preparation/MR-{model}.csv',newline='') as stream:
        rows=list(csv.DictReader(stream))
    plans={r['mark']:(int(r['qty']),float(r['length_mm'] or 0)) for r in rows}
    require(len(plans)==len(rows),'Duplicate BOM mark')
    cuts={k:plans[k] for k in ('Q','P','D','S')}
    require(cuts==dict(Q=(4,600),P=(4,720 if model=='1423' else 711.2),D=(4,500),S=(6,500)),'Workshop cut list')
    sections=Counter()
    for b,n in extents.items():
        w,h,length=sorted(round(b[i+3]-b[i],3) for i in range(3))
        if w==h==40 and length>400:
            sections[length]+=n
    expected=Counter()
    for qty,length in cuts.values():
        expected[length]+=qty
    require(sections==expected,'Cut list vs STEP')
    require(plans['blind screw']==(16,25),'Fasteners')
    require(all(plans[k][0]==12 for k in ('sleeve','seat shim','thin shim','thick shim','rail nut','rail bolt')),'Rail sets')
    require(abs(sum(plans[k][1] for k in ('sleeve','seat shim','thin shim','thick shim'))-15.45)<1e-6,'Seat stack')


if __name__=='__main__':
    main()
