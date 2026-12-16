"""Conditional fit screen. Ear slot shape and vertical pitch are study inputs."""
from check_frame_kit import overlap, gp_Ax2, gp_Pnt, gp_Dir, BRepPrimAPI_MakeCylinder
from check_step import read, box, require, BRepCheck_Analyzer
from stock_core import BRepPrimAPI_MakeBox, check


def run():
    parts=read('1429')
    require(len(parts)==176 and all(BRepCheck_Analyzer(s).IsValid() for s in parts),'Assembly')
    bodies=sorted((s for s in parts if box(s)[0]==-239.8),key=lambda s:box(s)[2])
    rails=[s for s in parts if round(box(s)[5]-box(s)[2],3)==714.4]
    require(len(bodies)==2 and len(rails)==4,'Reference count')
    check(parts,[])
    for s,model,u,start in zip(bodies,['1427','1428'],[2,4],[6,9]):
        part,=read(model)
        h=44.4*u
        require(BRepCheck_Analyzer(part).IsValid() and box(part)==(0,-239.8,-h/2,482,239.8,h/2),'Envelope')
        z0=94.4+(start-1)*44.45
        centre=z0+u*44.45/2
        for sign in (-1,1):
            passing=[]
            for j in range(u):
                for off in (6.35,22.225,38.1):
                    z=z0+j*44.45+off
                    pin=BRepPrimAPI_MakeCylinder(gp_Ax2(gp_Pnt(sign*232.55,157,z),gp_Dir(0,1,0)),3,6).Shape()
                    if overlap(pin,s)<1e-5 and all(overlap(pin,r)<1e-5 for r in rails):
                        passing.append(round(z-z0,3))
            require(passing==([] if u==2 else [38.1,139.7]),'Ear control')
            for side in (10,11.6,13):
                prism=BRepPrimAPI_MakeBox(gp_Pnt(214 if sign>0 else -214-side,160,centre-22.5),
                                          side,500,45).Shape()
                hits=sum(overlap(prism,r)>1e-5 for r in rails)
                require(hits==(0 if side==10 else 2),'Section control')
        print(model,'M6 candidate offsets per side',passing,'IPC20 clear only at 10 mm')


if __name__=='__main__':
    run()
