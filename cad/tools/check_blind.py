"""MR-1421 and MR-1422. Dimensions in mm."""
from check_frame_kit import access
from check_prototype import inspect
from check_step import read, box, require, BRepCheck_Analyzer
from collections import Counter


def main():
    beam = read('1421')
    require(len(beam)==5 and all(BRepCheck_Analyzer(s).IsValid() for s in beam),'Joint assembly')
    require((0,-20,-20,600,20,20) in map(box,beam),'Transverse length')
    inspect('1422',160,620)
    extents = Counter(box(s) for s in read('1422'))
    for x in (-280,280):
        for y,dy in ((120,1),(660,-1)):
            for z,dz in ((70,1),(821.2,-1)):
                for axis,sign in ((1,dy),(2,dz)):
                    center = [x,y,z]
                    start = [v-6.5 for v in center]
                    end = [v+6.5 for v in center]
                    start[axis],end[axis] = sorted(round(center[axis]+sign*offset,4)
                                                   for offset in (10.5,40.5))
                    require(extents[tuple(start+end)]==1,'M8 position')
            foot = 230 if x>0 else -230
            require(extents[(foot-9,y-7,54.5,foot+9,y+7,59.5)]==1,'Foot nut')
    access('1422',60.5)


if __name__=='__main__':
    main()
