"""MR-1417 versus MR-1416. All dimensions in mm."""
from check_step import box, read, require, vertices
from check_prototype import inspect, WIDTHS
from collections import Counter


def main():
    inspect('1417',160,620)
    old, new = read('1416'), read('1417')
    def signature(solids):
        return Counter((box(s),tuple(sorted(vertices(s)))) for s in solids)
    a,b = signature(old),signature(new)
    require(sum((a & b).values()) == 158, 'Unexpected hardware changes')
    expected = {(x,645.5,z,x+29,674.5,round(z+29,3))
                for x in (-260,231) for z in (90,772.2)}
    require({item[0] for item in (b-a)} == expected,'Rear bounds')
    bounds = [box(s) for s in new]
    def clear(width,y0,y1,z0,z1):
        return not any(x < width/2 and X > -width/2 and y < y1 and Y > y0
                       and z < z1 and Z > z0 for x,y,z,X,Y,Z in bounds)
    count = 0
    for units in range(1,5):
        for first in range(17-units):
            lo = 90 + 44.45*first + .5
            hi = lo + units*44.45 - 1
            require(clear(482.6,-500,160,lo,hi),'Face')
            for width in WIDTHS:
                for side in (0,10,12,12.7,13):
                    w = width + 2*side + 2
                    require(clear(w,-500,660,lo,hi)==(w<=451.1),'Axial passage')
                    count += 1
    require(clear(462,640,680,90,801.2) and not clear(462.1,640,680,90,801.2),'Corner limit')
    print(count,'axial budgets, 158 unchanged solid fingerprints')


if __name__=='__main__':
    main()
