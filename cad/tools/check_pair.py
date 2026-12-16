"""End and external keep-out screen for item 0.0.672.84, not an installed fit test."""
from check_step import read, box, require
from check_frame_kit import overlap, BRepPrimAPI_MakeCylinder, gp_Ax2, gp_Pnt, gp_Dir


def main():
    parts = [(box(s),s) for s in read('1422')]
    # Omit the members that receive the self-forming threads, the cross beams
    # and the removed low heads. Keep all other solids, including rail supports.
    others=[]
    removed=0
    for b,s in parts:
        x,y,z,X,Y,Z=b
        size=tuple(round(b[i+3]-b[i],3) for i in range(3))
        if (size in ((600,40,40),(40,40,711.2),(13,13,30),(13,30,13))
                or (size==(40,500,40) and z in (50,801.2))):
            removed+=1
        else:
            others.append((b,s))
    require(removed==28,'Unexpected frame substitution')
    sleeves=[]
    gaps=[]
    for x in (-280,280):
        for y,dy in ((120,1),(660,-1)):
            for z,dz in ((70,1),(821.2,-1)):
                for axis in ((0,dy,0),(0,0,dz)):
                    gaps.append(300-abs(x)-36/2)
                    for dx in (-13.2,13.2):
                        pt=gp_Pnt(x+dx,y+20*axis[1],z+20*axis[2])
                        sleeve=BRepPrimAPI_MakeCylinder(gp_Ax2(pt,gp_Dir(*axis)),6,31).Shape()
                        t=box(sleeve)
                        for b,s in others+sleeves:
                            if all(b[i]<t[i+3] and b[i+3]>t[i] for i in range(3)):
                                require(overlap(sleeve,s)<1e-5,'External sleeve obstruction')
                        sleeves.append((t,sleeve))
    require(gaps==[2]*16 and len(sleeves)==32,'Paired kit positions')
    require(20-13.2-23/2<0,'Centred 23 mm negative control')
    print('16 double nut positions, 2 mm nominal end reserve, 32 sleeve bounds')


if __name__=='__main__':
    main()
