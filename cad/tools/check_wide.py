"""Audit MR-1420 independently of the supplier downloads."""
from collections import Counter
from check_step import box, read, require, vertices
from check_prototype import inspect


def main():
    inspect('1420',160,620)
    def signatures(n):
        return Counter((box(p),tuple(sorted(vertices(p)))) for p in read(n))
    old,new=signatures('1417'),signatures('1420')
    require(sum((old & new).values())==150,'Unexpected core change')
    added=[b for b,v in (new-old).elements()]
    for y in (176.5,605.5):
        for z in (156.68,423.38,734.53):
            for x,X,r in ((246,260,8),(-260,-246,8),(245,246,5),(-246,-245,5)):
                added.remove((x,y-r,round(z-r,4),X,y+r,round(z+r,4)))
    require(not added,'Additional solids')


if __name__=='__main__':
    main()
