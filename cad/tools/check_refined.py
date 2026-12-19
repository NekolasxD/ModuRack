"""Run from repository root with the exported MR-1430 and MR-1433 STEP studies."""
from collections import Counter
import math
from pathlib import Path
import sys
from check_step import read, box, require, BRepCheck_Analyzer, vertices, GProp_GProps, BRepGProp
from print_guides import mesh, normal


def printable(s, name, write):
    path = Path('cad/exports/stl') / ('RATRACK-' + name + '.STL')
    if write:
        # mesh() applies the guide offsets. Remove them, then orient broad base down.
        def orient(p):
            y, z, x = p
            if 'GUSSET' in name:
                return round(124.2-y,6), round(z-5,6), round(40-x,6)
            return round(x-202,6), round(y-116.2,6), round(z+(1.6 if 'CUP' in name else 4.6),6)
        with path.open('w', encoding='ascii', newline='\n') as f:
            print('solid RATRACK',file=f)
            for tri in mesh(s):
                pts = list(map(orient,tri))
                n = normal(*pts)
                print('facet normal',*(v/math.hypot(*n) for v in n),file=f)
                print('outer loop',file=f)
                for p in pts:
                    print('vertex',*p,file=f)
                print('endloop','endfacet',sep='\n',file=f)
            print('endsolid RATRACK',file=f)
    pts = [tuple(map(float,l.split()[1:])) for l in path.read_text().splitlines() if l.startswith('vertex ')]
    edges = Counter()
    vol = 0
    for i in range(0,len(pts),3):
        a,b,c = pts[i:i+3]
        edges.update([(a,b),(b,c),(c,a)])
        vol += sum(v*w for v,w in zip(a,normal(a,b,c)))/6
    require(all(n==1 and edges[b,a]==1 for (a,b),n in edges.items()),name+' open')
    g = GProp_GProps()
    BRepGProp.VolumeProperties_s(s,g)
    require(abs(vol/g.Mass()-1)<.002 and abs(min(p[2] for p in pts))<.01,name+' volume or orientation')
    print(name,len(pts)//3,'triangles, closed')


def access(bounds):
    from check_frame_kit import overlap, gp_Ax2, gp_Pnt, gp_Dir, BRepPrimAPI_MakeCylinder

    def hits(origin, direction, radius, length):
        shape = BRepPrimAPI_MakeCylinder(gp_Ax2(gp_Pnt(*origin),gp_Dir(*direction)),radius,length).Shape()
        b = box(shape)
        return sum(overlap(shape,s)>1e-5 for a,s in bounds.items()
                   if all(min(a[i+3],b[i+3])>max(a[i],b[i])+1e-5 for i in range(3)))

    for x in (-280,280):
        for y,t in [(140,1),(640,-1)]:
            for dist in (35,80):
                for pt,axis in [((x,y+8*t,412.78-dist),(0,t,0)),
                                ((x,y+t*dist,404.78),(0,0,-1))]:
                    require(not hits(pt,axis,7,90),'gusset driver')
                    reverse=tuple(-i for i in axis)
                    require(not hits(pt,reverse,3,18),'M6 nominal')
                    require(hits(pt,reverse,3.5,18)>0,'oversize control')
    print('16 nominal M6 x 18 paths, 14 mm driver probes and oversize controls')


def run():
    for k,n in [('1430',162),('1433',170),('1434',162),('1435',170)]:
        solids = read(k)
        require(len(solids)==n and all(BRepCheck_Analyzer(s).IsValid() for s in solids),k)
        bounds = {box(s):s for s in solids}
        require(len(bounds)==n,'duplicate')
        require(sum(abs(a)==240.35 or abs(d)==240.35 for a,b,c,d,e,f in bounds)==12,'heads')
        require(sum(abs(a)==264.5 or abs(d)==264.5 for a,b,c,d,e,f in bounds)==12,'slot nuts')
        require(sum(abs(a)==225.55 or abs(d)==225.55 for a,b,c,d,e,f in bounds)==4,'rails')
        if k >= '1434':
            require(max(b[5] for b in bounds)==860,'frame height')
            require(sum(b[2]==97.8 and b[5]==812.2 for b in bounds)==4,'rail ends')
            for z in [166.08,432.78,743.93]:
                require(sum(abs((b[2]+b[5])/2-z)<.001 and abs(b[3]-b[0]-30)<.001 for b in bounds)==4,'bolt elevation')
        profiles=0
        for b,s in bounds.items():
            spans=[round(b[i+3]-b[i],3) for i in range(3)]
            if sorted(spans) not in ([40,40,500],[40,40,600],[40,40,730 if k>="1434" else 720]):
                continue
            profiles+=1
            u,v=[i for i in range(3) if spans[i]==40]
            section={(round(p[u]-b[u],3),round(p[v]-b[v],3)) for p in vertices(s)}
            require({(4.5,11),(35.5,29),(11,4.5),(29,35.5)}<=section,'lip mismatch')
        require(profiles==18,'profile count')
        print(k,n,'valid solids and 18 matching slot sections')
    require(sum(c==312.78 for a,b,c,d,e,f in bounds)==4,'brace count')
    access(bounds)
    write='--write' in sys.argv
    printable(read('1431')[0],'MR-1431-GUSSET',write)
    printable(bounds[202,92,-6.6,258,148,23.4],'MR-1432-CUP',write)
    printable(bounds[202,92,-9.6,258,148,-6.6],'MR-1432-TPU',write)
    # Symmetric ear centres, rounded horizontal slots 10 x 7, M6 pins.
    rows=[u*44.45+d for u in range(2) for d in (6.35,22.225,38.1)]
    pairs=[(a,b) for a in rows for b in rows if a<b]
    require(min(abs(b-a-57.2) for a,b in pairs)>1,'2U phase control')
    pitches=[round(b-a,3) for a,b in pairs if abs(a+b-88.9)<1e-6]
    require(pitches==[76.2,44.45,12.7],'2U pitch control')
    print('2U centred pitch candidates',pitches)


if __name__=='__main__':
    run()
