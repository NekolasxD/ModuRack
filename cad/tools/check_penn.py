"""Check the Penn Elcom fit and resolve the nominal gap into catalog sizes."""
from check_step import (read, items, box, require, vertices, BRepCheck_Analyzer)
from stock_core import check, move
from stock_modules import cylinder, cut, export


def inspect(parts):
    bounds = list(map(box,parts))
    require(all(BRepCheck_Analyzer(s).IsValid() for s in parts),'Solid validity')
    faces = [s for s,b in zip(parts,bounds) if b[2]==88.4 and b[5]==802.8
             and b[4]-b[1]==2]
    require(len(faces)==4,'Face count')
    for s in faces:
        p = vertices(s)
        require({abs(x) for x,y,z in p}=={225.55,227.8,237.3,242.55},'Face offsets')
        require(len(p)==392,'48 squares')
        for u in range(16):
            for off in (6.35,22.225,38.1):
                for dz in (-4.75,4.75):
                    for x in (227.8,237.3):
                        require(any(abs(a)==x and abs(z-(90+u*44.45+off+dz))<1e-4
                                    for a,y,z in p),'U phase')
    from OCP.BRepAdaptor import BRepAdaptor_Surface
    from OCP.TopAbs import TopAbs_FACE
    from OCP.TopoDS import TopoDS
    from OCP.GeomAbs import GeomAbs_Cylinder
    holes=set()
    for part,b in zip(parts,bounds):
        if b[2]!=88.4 or b[5]!=802.8 or b[4]-b[1]!=32.5:
            continue
        for face in items(part,TopAbs_FACE):
            surf=BRepAdaptor_Surface(TopoDS.Face(face))
            if surf.GetType()!=GeomAbs_Cylinder:
                continue
            c=surf.Cylinder()
            x,y,z=c.Location().Coord()
            require(abs(c.Radius()-2.5)<1e-5 and abs(c.Axis().Direction().X())>.99999,
                    'Side bore diameter or direction')
            holes.add((1 if x>0 else -1,round(y,3),round(z,3)))
    require(holes=={(s,y,round(112.23+44.45*i,3)) for s in (-1,1)
                    for y in (196.5,595.5) for i in range(16)},'Side bore array')
    for side in (-1,1):
        for cy in (196.5,595.5):
            for cz in (156.68,423.38,734.53):
                x = 239.55 if side>0 else -269.55
                require((x,cy-2,round(cz-2,4),round(x+30,4),cy+2,round(cz+2,4))
                        in bounds,'Missing shank')
    print(len(parts),'valid solids, four patterned faces and 12 joints')


def resolve(parts):
    output = []
    count = 0
    for s in parts:
        x,y,z,X,Y,Z = box(s)
        if sorted([abs(x),abs(X)]) != [244.55,260]:
            output.append(s)
            continue
        count += 1
        sign = 1 if x>0 else -1
        def radial(offset,radius,length):
            return cylinder((sign*offset,(y+Y)/2,(z+Z)/2),(sign,0,0),radius,length)
        for start,r,inner,length in [(244.55,5,2.5,.20),(244.75,5,2.5,.25),(245,6,2.15,15)]:
            output.append(cut(radial(start,r,length),radial(start-1,inner,length+2)))
    require(count==12,'Spacer count')
    return output


def travel(parts):
    front, rear, fixed = [], [], []
    for s in parts:
        x,y,z,X,Y,Z = box(s)
        if y>=180 and Y<=212.5:
            front.append(s)
        elif y>=579.5 and Y<=612:
            rear.append(s)
        else:
            fixed.append(s)
    require(len(front)==len(rear)==46,'Moving group count')
    for df,dr in ((0,0),(40,0),(40,-40),(0,-40)):
        check([move(s,df) for s in front]+[move(s,dr) for s in rear],fixed)
        print('Clear',180+df,610+dr,flush=True)


if __name__ == '__main__':
    source = read('1412')
    inspect(source)
    check(source,[])
    export('1413',resolve(source),[])
    result=read('1413')
    inspect(result)
    travel(result)
