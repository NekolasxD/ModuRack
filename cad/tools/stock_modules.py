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
