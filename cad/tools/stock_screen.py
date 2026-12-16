"""Run from the root. Static sensitivities only. No product rating."""
from math import isclose
from pathlib import Path
import csv
import sys

SIZES = [(8,580,450),(12,580,580),(16,580,580),(16,600,800)]
E, I, W = 69000, 92600, 4630  # N/mm^2, mm^4, mm^3, see docs/validation.md
P = 80 * 9.81 / 2


def screen(u, width, depth):
    span = depth - 80
    height = u * 44.45
    moment = P * span / 4
    sag = P * span**3 / (48 * E * I)
    post = 25 * height**3 / (3 * E * I)
    # A model parameter only, varied to show the effect of connection flexibility.
    drift = height * 0.001
    eccentric = (width/2-40-247) * P / 1000
    return (u,width,depth,span,round(moment/1000,3),round(moment/W,3),
            round(sag,4),round(post,4),round(drift,4),round(eccentric,3))


def foot(path):
    from check_step import STEPControl_Reader, items, TopAbs_SOLID, box, require
    reader = STEPControl_Reader()
    reader.ReadFile(path)
    require(reader.TransferRoots()>0,'Cannot read foot')
    dims = sorted(box(s) for s in items(reader.OneShape(),TopAbs_SOLID))
    require(len(dims)==3,'Unexpected foot version')
    pad, lock, stem = dims
    for actual, expected in [(pad[3]-pad[0],39),(pad[4]-pad[1],18),
                             (lock[4]-lock[1],4),(stem[4]-pad[1],69.6)]:
        require(isclose(actual,expected,abs_tol=0.01),'Foot envelope mismatch')
    print('Ambis 6541.0010: 39 x 18 pad, 4 locknut, 69.6 overall')


if __name__ == '__main__':
    if len(sys.argv)>1:
        foot(sys.argv[1])
    rows = [screen(*size) for size in SIZES]
    if not (rows[1][6]==rows[2][6] and rows[3][6]>rows[2][6]>rows[0][6]):
        raise ValueError('Span regression')
    with Path('cad/preparation/stock-sensitivity.csv').open('w',newline='') as f:
        writer=csv.writer(f,lineterminator='\n')
        writer.writerow(['physical_U','width_mm','depth_mm','span_mm','M_Nm',
                         'stress_MPa','sag_mm','post_mm','rotation_1mrad_mm','offset_Nm'])
        writer.writerows(rows)
