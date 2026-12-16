"""Exact swept boxes through imported STEP solids. Straight, centred service only."""
from OCP.BRepAlgoAPI import BRepAlgoAPI_Common
from OCP.BRepPrimAPI import BRepPrimAPI_MakeBox
from OCP.gp import gp_Pnt
from check_step import box, read, require, BRepGProp, GProp_GProps
from compatibility import WIDTHS, DEPTHS, PITCH


def hit(bounds, solids):
    lo, hi = bounds[:3], bounds[3:]
    tool = BRepPrimAPI_MakeBox(gp_Pnt(*lo), gp_Pnt(*hi)).Shape()
    for b, s in solids:
        if any(x >= high-1e-6 or y <= low+1e-6
               for x,y,low,high in zip(b,b[3:],lo,hi)):
            continue
        op = BRepAlgoAPI_Common(s,tool)
        require(op.IsDone(), "Boolean failed")
        props = GProp_GProps()
        BRepGProp.VolumeProperties_s(op.Shape(),props)
        if abs(props.Mass()) > 1e-6:
            return b
    return None


def obstacles(code):
    fixed = []
    removed = []
    for s in read(code):
        b=box(s)
        if (code=="2300" and (b[1]==174 or b[2]==45.175)) or (
                code=="0004" and b[1]==-322):
            removed.append(b)
        else:
            fixed.append((b,s))
    require(len(removed)==(6 if code=="2300" else 1),"Wrong fixture exclusions")
    if code == "2300":
        require(len(fixed) == 34 and (-221.2,180,45.175,221.2,400,88.175) in removed,
                "Unexpected fixture geometry")
    return fixed


def path(z,top,width,depth,solids):
    # The unperforated flange conservatively includes its screw holes.
    return (hit((-width/2,-269,z,width/2,180+depth,top),solids) or
            hit((-241.3,-271,z,241.3,180,top),solids))


if __name__=="__main__":
    fixture=obstacles("2300")
    for w in WIDTHS:
        require(not path(45.175,88.175,w,220,fixture),"Gauge blocked")
    require(path(45.175,88.175,452,220,fixture),"Oversize control passed")
    print("MR-2300 five widths clear. 452 mm blocked as expected.")
    service=obstacles("0004")
    mounted=[]
    for s in read("0006"):
        b=box(s)
        size=tuple(round(v-u,2) for u,v in zip(b,b[3:]))
        if size in {(267,4,597.2),(430,220,42),(430,380,86),(430,470,175),
                    (482.6,2,43),(12,40,28),(120,65,38)}:
            continue
        mounted.append((b,s))
    leaves=[(b,s) for b,s in service if b[1]==-268]
    require(len(leaves)==2 and len(mounted)==261,"Check MR-0006 selection")
    for label, rack in [("0004",service),("0006",mounted+leaves)]:
        blocked=[]
        for u in range(1,5):
            for start in (4,16-u):
                for depth in DEPTHS:
                    for w in WIDTHS:
                        z=90+start*PITCH
                        stop=path(z+.6,z+u*PITCH-.6,w,depth,rack)
                        if stop:
                            blocked.append((w,u,start,depth,stop))
        print(label,"OPEN-90",160-len(blocked),"clear",len(blocked),"blocked")
        require(len(blocked)==40 and all(d==540 and b[1] in (672,680,690) for w,u,k,d,b in blocked),
                str(set((d,b) for w,u,k,d,b in blocked)))
