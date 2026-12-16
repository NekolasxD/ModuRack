from check_step import *
from OCP.BRepMesh import BRepMesh_IncrementalMesh
from OCP.TopLoc import TopLoc_Location
from OCP.TopAbs import TopAbs_FACE,TopAbs_REVERSED
import vtk
import math

out=Path('docs/views')
out.mkdir(exist_ok=True)
steel='#545b65'
red='#e63946'
dark='#282c34'
silver='#a7afb9'
def mesh(s):
    BRepMesh_IncrementalMesh(s,.15,False,.23,True)
    points=vtk.vtkPoints()
    cells=vtk.vtkCellArray()
    for f in items(s,TopAbs_FACE):
        loc=TopLoc_Location()
        t=BRep_Tool.Triangulation_s(TopoDS.Face(f),loc)
        base=points.GetNumberOfPoints()-1
        tr=loc.Transformation()
        for i in range(1,t.NbNodes()+1):
            points.InsertNextPoint(t.Node(i).Transformed(tr).Coord())
        for i in range(1,t.NbTriangles()+1):
            ids=[j+base for j in t.Triangle(i).Get()]
            if f.Orientation()==TopAbs_REVERSED:
                ids.reverse()
            cells.InsertNextCell(3,ids)
    poly=vtk.vtkPolyData()
    poly.SetPoints(points)
    poly.SetPolys(cells)
    return poly

def actor(poly,col,opacity=1,offset=(0,0,0),clip=False):
    mapper=vtk.vtkPolyDataMapper()
    mapper.SetInputData(poly)
    if clip:
        plane=vtk.vtkPlane()
        plane.SetNormal(-1,0,0)
        plane.SetOrigin(0,0,0)
        mapper.AddClippingPlane(plane)
    a=vtk.vtkActor()
    a.SetMapper(mapper)
    a.SetPosition(offset)
    p=a.GetProperty()
    p.SetColor(*[int(col[i:i+2],16)/255 for i in (1,3,5)])
    p.SetOpacity(opacity)
    p.SetAmbient(.32)
    p.SetDiffuse(.72)
    p.SetSpecular(.18)
    p.SetSpecularPower(25)
    scene.AddActor(a)
    return a

def arrow(y,z,Y,Z,color):
    shape=vtk.vtkArrowSource()
    shape.SetTipLength(.23)
    shape.SetShaftRadius(.034)
    shape.SetTipRadius(.09)
    shape.Update()
    a=actor(shape.GetOutput(),color,1,(340,y,z))
    a.SetScale(math.hypot(Y-y,Z-z))
    a.RotateZ(90)
    a.RotateY(-math.degrees(math.atan2(Z-z,Y-y)))

def view(name,solids):
    global scene
    scene=vtk.vtkRenderer()
    scene.SetBackground(.92,.93,.95)
    scene.SetBackground2(.995,.995,.995)
    scene.GradientBackgroundOn()
    for b,poly in solids:
        x,y,z,X,Y,Z=b
        w,l,h=[round(i,2) for i in (X-x,Y-y,Z-z)]
        col,op,off=steel,1,(0,0,0)
        side=w==3 and l==742
        rear=l==4 and w==580
        leaf=h==597.2
        top=w==580 and h<=6
        intake=Y<=100 and Z<=220
        if w==482.6 and l==500: continue
        if name=='interior' and (side or leaf or top or rear):continue
        if name in ('joint','blind-joint'):
            if x>-245 or y>170 or z>120:continue
            if max(w,l,h)>35:op=.20
        if name=='fixture' and w==442.4:col='#8897a7'
        if (w,l,h) in [(13,13,30),(13,30,13)]:col=red
        elif w==40 or h==40 or w==20 or h==20:col=dark
        elif leaf:col,op='#8193a5',.25
        elif side or rear:col='#424751'
        elif w==430:col='#69727f'
        elif w==482.6:col=silver
        elif (h==6 and w==580) or w==46 or (w==120 and l<=4) or w==170 or w==19.5 or (name=='fixture' and w==482.6):col=red
        elif h==714.4:col=silver
        elif w==120 and l==25:col=dark
        elif max(w,l,h)<40:col=silver
        if name in ('bare-core','blind-core','whole-core','commercial-fit','rack-ears') and h==714.4:col=red
        if name=='stock-core' and (w,l,h)==(40,500,40) and z>100:col=red
        if name=='stock-core' and (w,l,h)==(40,40,40):col,op=silver,.45
        if name=='prototype':
            if w==40 and l==500 and h==40 and z>100:col=red
            if w==17 and h==714.4:col=red
            if w==600 and h==18:col='#cfa679'
            if (w,l,h)==(40,40,40):col=silver
        if name=='commercial-fit' and w in (440,443,430,433):
            col=('#bf373d' if l==635 else '#32747b' if h==44 else '#768aa4' if h==89 else '#354e6b')
        if name=='exploded':
            if side:off=(320 if x>0 else -320,0,0)
            elif leaf:off=(0,-340,0)
            elif top or z>=841:off=(0,0,240)
            elif rear:off=(0,270,0)
            elif intake:off=(0,-230,0)
            elif w==430 or w==482.6 or w==12 and l==40 or w==120 and l==65:off=(0,-160,0)
        if name=='air' and (side or w==3 and l==580):continue
        if name=='drill-guides':col=red if not scene.GetActors().GetNumberOfItems() else '#405571'
        if name=='rack-ears' and w==479.6:col='#59798c'
        actor(poly,col,op,off,name=='air')
    if name=='air':
        for args in [( -35,140,130,140),(53,-36,53,102),(115,206,113,470),(113,529,317,529)]:
            arrow(*args,'#1685bf')
        for args in [(483,529,695,529),(705,563,705,762),(705,780,705,940)]:
            arrow(*args,red)
    window=vtk.vtkRenderWindow()
    window.SetOffScreenRendering(True)
    window.SetMultiSamples(4)
    window.SetSize(1440,1200)
    window.AddRenderer(scene)
    cam=scene.GetActiveCamera()
    cam.ParallelProjectionOn()
    center=(0,370,425)
    direction=(.85,-1.65,.67)
    scale=630
    if name=='drill-guides':center,direction,scale=(0,0,10),(.48,-1.5,1.55),64
    if name in ('bare-core','blind-core','whole-core','commercial-fit','rack-ears'):center,direction,scale=(0,390,420),(1.4,-1.7,.78),610
    if name=='prototype':center,direction,scale=(0,390,430),(1.4,-1.7,.85),610
    if name=='stock-core':center,direction,scale=(0,390,445.6),(1.4,-1.7,.85),575
    if name=='fixture':center,direction,scale=(0,215,95),(.7,-1.7,.83),330
    if name=='open':center,scale=(0,246,425),675
    if name=='exploded':center,scale=(0,350,510),900
    if name=='air':direction,scale=(1,0,0),570
    if name in ('joint','blind-joint'):center,direction,scale=(-270,120,87),(-1,-1,.58),58
    cam.SetFocalPoint(*center)
    cam.SetPosition(*[v+2000*u for v,u in zip(center,direction)])
    cam.SetViewUp(0,0,1)
    cam.SetParallelScale(scale)
    scene.ResetCameraClippingRange()
    scene.SetUseFXAA(True)
    window.Render()
    shot=vtk.vtkWindowToImageFilter()
    shot.SetInput(window)
    shot.Update()
    writer=vtk.vtkPNGWriter()
    writer.SetFileName(str(out/(name+'.png')))
    writer.SetInputConnection(shot.GetOutputPort())
    writer.Write()
    window.Finalize()
    print(name,flush=True)
for n,views in [('0007',['stock-core']),('0006',['assembled','interior','exploded','air']),('0004',['open']),('1300',['frame','joint']),('2300',['fixture'])]:
    solids=[(box(s),mesh(s)) for s in read(n)]
    for name in views:view(name,solids)
from check_step import STEPControl_Reader, items, TopAbs_SOLID
reader=STEPControl_Reader()
reader.ReadFile('cad/exports/step/RATRACK-MR-1413-STOCK.step')
if not reader.TransferRoots(): raise ValueError('Missing prototype export')
view('prototype',[(box(s),mesh(s)) for s in items(reader.OneShape(),TopAbs_SOLID)])
view('bare-core',[(box(x),mesh(x)) for x in read('1415')])
blind=[(box(x),mesh(x)) for x in read('1422')]
for variant in ('blind-joint','blind-core'):view(variant,blind)
from check_frame_kit import gp_Pnt, BRepPrimAPI_MakeBox
import csv
rounded=[(box(x),mesh(x)) for x in read('1423')]
view('whole-core',rounded)
with open('cad/preparation/cases.csv') as table:
    for row in csv.DictReader(table):
        u,w,d,h,first=[int(row[k]) for k in ('u','width','depth','height','first_u')]
        bottom=94.4+(first-1+u/2)*44.45-h/2
        obj=BRepPrimAPI_MakeBox(gp_Pnt(-w/2,160,bottom),w,d,h).Shape()
        rounded.append((box(obj),mesh(obj)))
view('commercial-fit',rounded)

def print_guides():
    guides=[]
    for n,dx in [('1425',-30),('1426',30)]:
        shape,=read(n)
        poly=mesh(shape)
        points=poly.GetPoints()
        for i in range(points.GetNumberOfPoints()):
            x,y,z=points.GetPoint(i)
            points.SetPoint(i,y+dx,z-25,x)
        points.Modified()
        guides.append((box(shape),poly))
    view('drill-guides',guides)
    view('rack-ears',[(box(s),mesh(s)) for s in read('1429')])


print_guides()
