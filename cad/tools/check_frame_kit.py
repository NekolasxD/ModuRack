"""Run from root. Optional path to privately downloaded P40L_N8_I.stp."""
import sys
import math
from check_step import read, box, require, STEPControl_Reader, BRepCheck_Analyzer
from stock_core import (BRepPrimAPI_MakeCylinder, BRepPrimAPI_MakeBox, BRepAlgoAPI_Common,
                        gp_Pnt, gp_Dir, gp_Ax2, GProp_GProps, BRepGProp)


def overlap(a,b):
    op=BRepAlgoAPI_Common(a,b)
    require(op.IsDone(),'Intersection failed')
    prop=GProp_GProps()
    BRepGProp.VolumeProperties_s(op.Shape(),prop)
    return prop.Mass()


def access(model='1417',reach=61):
    parts=[(box(s),s) for s in read(model)]
    count=0
    for x in (-280,280):
        for y,dy in ((120,1),(660,-1)):
            for z,dz in ((70,1),(830 if model=='1423' else 821.2,-1)):
                for axis in ((0,dy,0),(0,0,dz)):
                    start=gp_Pnt(x,y-50*axis[1],z-50*axis[2])
                    for radius in (5/math.sqrt(3),4):
                        tool=BRepPrimAPI_MakeCylinder(gp_Ax2(start,gp_Dir(*axis)),radius,reach).Shape()
                        t=box(tool)
                        hits=[b for b,s in parts if all(b[i]<t[i+3] and b[i+3]>t[i] for i in range(3))
                              and overlap(tool,s)>1e-5]
                        require(bool(hits)==(radius==4),f'Access at {x,y,z,axis,radius}: {hits}')
                    count+=1
    print(count,'driver accesses and oversize controls')


def supplier(path):
    reader=STEPControl_Reader()
    reader.ReadFile(path)
    require(reader.TransferRoots()>0,'Missing vendor profile')
    s=reader.OneShape()
    require(box(s)==(-20,-20,-150,20,20,150) and BRepCheck_Analyzer(s).IsValid(),'Profile revision')
    # Negative X slot. Penetrate only 0.001 into the face to estimate flat contact.
    for diameter in (12,14,16):
        probe=BRepPrimAPI_MakeCylinder(gp_Ax2(gp_Pnt(-21,0,0),gp_Dir(1,0,0)),diameter/2,1.001).Shape()
        print(diameter,'OD seat area mm2',round(overlap(probe,s)/.001,2))
    for diameter in (13,14):
        head=BRepPrimAPI_MakeCylinder(gp_Ax2(gp_Pnt(-16,0,0),gp_Dir(1,0,0)),diameter/2,5).Shape()
        print(diameter,'head at 4 mm depth, overlap mm3',round(overlap(head,s),3))
    for depth in (4,4.5,5,6,6.5):
        head=BRepPrimAPI_MakeCylinder(gp_Ax2(gp_Pnt(-20+depth,0,0),gp_Dir(1,0,0)),6.5,5).Shape()
        require((overlap(head,s)>1e-6)==(depth in (4,6.5)),'Check head seating')
    # Head bearing at the lip and nominal shank passage. Axial origin is -20.
    for diameter,offset,length,expected in [(13,4.499,.001,True),(13,4.5,5,False),
                                             (8,-1,5.5,False),(8.1,-1,5.5,True)]:
        probe=BRepPrimAPI_MakeCylinder(gp_Ax2(gp_Pnt(-20+offset,0,0),gp_Dir(1,0,0)),
                                      diameter/2,length).Shape()
        volume=overlap(probe,s)
        require((volume>1e-6)==expected,'Nominal blind joint seat')
        if length==.001:
            print('Estimated head bearing mm2',round(volume/length,2))
    for length in (14,18,23):
        w=14 if length<23 else 12.8
        nut=BRepPrimAPI_MakeBox(gp_Pnt(-16,-w/2,-length/2),5 if length<23 else 7.5,w,length).Shape()
        print(length,'rectangular bound overlap mm3',round(overlap(nut,s),3))


if __name__=='__main__':
    access()
    if len(sys.argv)>1:
        supplier(sys.argv[1])
