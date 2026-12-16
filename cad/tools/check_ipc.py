"""Solid intersection of conditional IPC20 section bounds with MR-1417 rails."""
from stock_core import BRepPrimAPI_MakeBox, BRepAlgoAPI_Common, gp_Pnt, GProp_GProps, BRepGProp
from check_step import read, box, require
import csv
from pathlib import Path


def run():
    rails = [p for p in read('1417') if round(box(p)[5]-box(p)[2],3)==714.4]
    require(len(rails)==4,'Four rails')
    rows = []
    for body in (425,430,434,437):
        for thickness in (10,11.6,13):
            for rail in rails:
                x,y,z,X,Y,Z = box(rail)
                left = x<0
                start = -body/2-thickness if left else body/2
                prism = BRepPrimAPI_MakeBox(gp_Pnt(start,160,334.2),thickness,500,45).Shape()
                op = BRepAlgoAPI_Common(rail,prism)
                require(op.IsDone(),'Section intersection')
                props = GProp_GProps()
                BRepGProp.VolumeProperties_s(op.Shape(),props)
                volume = round(props.Mass(),4)
                margin = round(225.55-body/2-thickness,3)
                require((volume>0)==(margin<0),'Unexpected section result')
                rows.append([body,thickness,'left' if left else 'right',
                             'front' if y==160 else 'rear',margin,volume])
    with Path('cad/preparation/slide-sections.csv').open('w',newline='') as stream:
        writer=csv.writer(stream,lineterminator='\n')
        writer.writerow(['body_mm','assumed_section_mm','side','plane','edge_margin_mm','bound_overlap_mm3'])
        writer.writerows(sorted(rows))
    print(len(rows),'conditional section tests')


if __name__=='__main__':
    run()
