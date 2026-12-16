"""Run from repo root. Module coordinates match MR-0007. Dimensions in mm."""
import sys
from stock_core import (read, box, require, block, check, BRepAlgoAPI_Cut,
                        gp_Ax2, gp_Pnt, gp_Dir, BRepPrimAPI_MakeCylinder,
                        STEPControl_Writer, STEPControl_AsIs, IFSelect_RetDone,
                        BRepCheck_Analyzer)


def cylinder(p, axis, radius, length):
    return BRepPrimAPI_MakeCylinder(gp_Ax2(gp_Pnt(*p), gp_Dir(*axis)), radius, length).Shape()


def cut(s, tool):
    return BRepAlgoAPI_Cut(s, tool).Shape()


def rear():
    for side in (-1, 1):
        for up, z in ((1, 90), (-1, 801.2)):
            x = side*230
            base = z if up == 1 else z-40
            angle = block(x-20, 640, base, 40, 40, 40)
            angle = cut(angle, block(x-21 if side == 1 else x-14, 639,
                                     z+6 if up == 1 else z-41, 35, 42, 35))
            for axis, point, nut in [
                ((side, 0, 0), (side*250, 660, z+20*up),
                 block(254 if side == 1 else -259, 653, z+20*up-9, 5, 14, 18)),
                ((0, 0, -up), (x, 660, z),
                 block(x-9, 653, z-9 if up == 1 else z+4, 18, 14, 5))]:
                def tube(offset, radius, length):
                    p = [a+offset*b for a,b in zip(point, axis)]
                    return cylinder(p, axis, radius, length)
                angle = cut(angle, tube(-7, 4.5, 8))
                yield cut(nut, tube(3, 4.1, 7))
                yield bolt(tube)
            yield angle


def bolt(tube):
    from OCP.BRepAlgoAPI import BRepAlgoAPI_Fuse
    return BRepAlgoAPI_Fuse(tube(-11, 6.5, 5), tube(-6, 4, 16)).Shape()


def export(number, parts, rest):
    check(parts, rest)
    w = STEPControl_Writer()
    for part in parts:
        require(w.Transfer(part, STEPControl_AsIs) == IFSelect_RetDone, 'Transfer')
    path = f'cad/exports/step/RATRACK-MR-{number}-STOCK.step'
    require(w.Write(path) == IFSelect_RetDone, 'Write')
    result = read(number)
    require(len(result) == len(parts) and all(BRepCheck_Analyzer(s).IsValid() for s in result),
            'Roundtrip')
    check(result, rest)
    print(number, len(result), 'valid solids checked against', len(rest))


if __name__ == '__main__':
    source = read('0006')
    require(len(source) == 272 and box(source[199]) == (-290,680,50,-120,683,220),
            'Unexpected MR-0006 source')
    core = read('0007')
    shell = source[74:110] + source[156:187] + source[247:]
    if sys.argv[1] == '0008':
        export('0008', list(rear()), core + shell + source[28:74])
    if sys.argv[1] == '0009':
        # The study floor moves to Z 2.5 so the stem reaches Z 60.
        feet = []
        for x in (-220, 220):
            for y in (120, 660):
                def ring(z, r, h):
                    return cylinder((x,y,z), (0,0,1), r, h)
                bore = ring(39, 4.1, 23)
                feet.extend([ring(2.5, 20, 17.5), ring(20, 4, 40),
                             cut(ring(41.9, 7.6, 6.5), bore),
                             cut(ring(48.4, 8, 1.6), bore),
                             cut(block(x-9,y-7,54,18,14,5), bore)])
        top = [source[28], source[29]]
        for k in (38,49,60,71):
            top.extend(source[k:k+3])
        export('0009', feet, core + shell + read('0008') + top)
    if sys.argv[1] == '0010':
        # Three M8 flat washers carry each corner through the roof cutouts.
        panel = block(-290,100,846,580,580,18)
        parts = []
        for x in (-220,220):
            for y in (120,660):
                def disc(z,r,h):
                    return cylinder((x,y,z), (0,0,1), r, h)
                bore = disc(828,4.2,42)
                panel = cut(panel,disc(845,4.5,20))
                for z in (841.2,842.8,844.4,864):
                    parts.append(cut(disc(z,8,1.6),bore))
                parts.extend([cut(block(x-9,y-7,832.2,18,14,5),bore),
                              disc(830.6,4,35), disc(865.6,6.5,5)])
        export('0010', [panel]+parts, core + shell + read('0008') + read('0009') + [source[28]])
    if sys.argv[1] == '0011':
        # 61535B16 outer dimensions. The hole datums below are rack requirements.
        from stock_core import build
        from OCP.BRepAlgoAPI import BRepAlgoAPI_Fuse
        surroundings = shell + [source[28]] + read('0008') + read('0009') + read('0010')
        for front, rear_y in ((180,570),(220,570),(220,610),(180,610)):
            frame = build(source,front,rear_y)
            rails = []
            for side in (-1,1):
                for y, back in ((front,False),(rear_y,True)):
                    start = y-28 if back else y
                    # Trim the patterned face to the nominal 20 mm overall section.
                    face = frame[(34 if back else 30) + int(side<0)]
                    face = cut(face,block(-227,y-1,80,454,4,730))
                    for z in (80,800.6):
                        face = cut(face,block(-260,y-1,z,520,4,10.6))
                    flange = block(245 if side>0 else -247,start,90.6,2,30,710)
                    for z in (150,445.6,741.2):
                        flange = cut(flange,cylinder((side*244,start+15,z),(side,0,0),3.3,4))
                    rails.append(BRepAlgoAPI_Fuse(face,flange).Shape())
            parts = frame[:28] + rails + frame[36:] + surroundings
            check(parts, [])
            print(front,rear_y,'clear')
        export('0011', parts, [])
