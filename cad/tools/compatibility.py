"""IF-02 signed clearance model. Run from repository root with Python 3.10+."""
import csv
from math import cos, radians, sin
from itertools import product
from pathlib import Path

PITCH = 44.45
WIDTHS = (430, 440, 442.4, 445, 450)
DEPTHS = (220, 380, 470, 540)
FRONT, REAR, BACK = 180, 610, 746
HALF_FACE = 241.3
AXIS = 232.55
SIDE_BUDGET = 1.0  # one-sided design allocation, not measured tolerances
CAGE_HALF = 7
SLIDE = 6


def door_margin(angle):
    # Right leaf, hinge (269,0), closed X 1..268, Y 0..4.
    t = radians(angle)
    return min(269 + x*cos(t) - y*sin(t) for x in (-268,-1) for y in (0,4)) - HALF_FACE


def screen(width, units, depth, high, angle):
    bottom = 90 + (16-units if high else 4)*PITCH
    top = bottom + units*PITCH
    # Centred, straight translation along Y. The union of positions of
    # each rigid rectangular envelope is its full axial swept interval.
    start = -268-depth-1
    def crosses(y, length):
        return start <= y <= FRONT+length
    rail = 451/2 - width/2
    nut = AXIS-CAGE_HALF-width/2
    # Full-length side runners pass both mounting faces in this trial.
    side = min(rail, nut)
    head_in_path = any(bottom+.6 < z+6.5 and top-.6 > z-6.5
                       for z in (150,445.6,741.2))
    face_path = min((242 if head_in_path else 247)-HALF_FACE, door_margin(angle))
    # Neighbour has the same 0.6 mm U setback. One-sided budget per device.
    adjacent = 1.2
    travel = FRONT + depth + 268 + 1
    return dict(width=width, U=units, depth=depth, low_U=int(round((bottom-90)/PITCH))+1,
                z_min=bottom+.6, z_max=top-.6, angle=angle,
                old_side=(440.2-width)/2, rail_side=rail, cage_side=nut,
                adjusted_side=side-SIDE_BUDGET, slide_side=side-SLIDE,
                slide_adjusted=side-SLIDE-SIDE_BUDGET,
                head_to_flange=HALF_FACE-AXIS-6, shaft_to_square=(9.5-6)/2,
                nut_to_clamp_Y=190-(182+8), rear_nut_to_clamp_Y=610-8-602, front_crossed=int(crosses(FRONT,depth)),
                rear_crossed=int(crosses(REAR,depth)), rear_reach=depth-(REAR-FRONT),
                rear_to_panel=BACK-FRONT-depth, cable_space=BACK-FRONT-depth-65-40,
                handle_to_leaf=FRONT-2-40-4, door_side=door_margin(angle),
                flange_sweep=face_path, flange_adjusted=face_path-SIDE_BUDGET,
                adjacent=adjacent, adjacent_adjusted=adjacent-2*.5,
                lower_transom=bottom+.6-238, upper_transom=821.2-top+.6,
                travel_to_clear_open_doors=travel)


def main():
    rows = [screen(*args) for args in product(WIDTHS,range(1,5),DEPTHS,
                                              (False,True),(45,80,85,90,105))]
    def check(ok):
        if not ok:
            raise ValueError("IF-02 regression")
    check(len(rows)==800)
    check(abs(screen(442.4,1,220,False,90)["old_side"]+1.1)<1e-6)
    check(door_margin(80)<0 and door_margin(85)>0 and door_margin(90)>23)
    check(all(r["front_crossed"] and r["rail_side"]>0 for r in rows))
    check(all((r["width"]<450)==(r["adjusted_side"]>0) for r in rows))
    check(all((r["depth"]<470)==(r["cable_space"]>0) for r in rows))
    with Path("cad/preparation/fit-screen.csv").open("w", newline="") as stream:
        writer=csv.DictWriter(stream,fieldnames=rows[0],lineterminator="\n")
        writer.writeheader()
        for row in rows:
            writer.writerow({k:round(v,3) for k,v in row.items()})
    print(len(rows), "screens, adjusted flange risk",sum(r["flange_adjusted"]<=0 for r in rows))
    print("Door margin",[(a,round(door_margin(a),2)) for a in (45,80,85,90,105)])


if __name__=="__main__":
    main()
