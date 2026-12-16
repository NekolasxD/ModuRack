"""Original vector study sheets. Run from repository root with ReportLab."""
from reportlab.pdfgen.canvas import Canvas
from reportlab.lib.colors import HexColor

ink='#202733'
red='#c1323d'
grey='#526274'
pale='#edf1f4'
c=Canvas('cad/exports/pdf/RATRACK-MR-1415-study.pdf',pagesize=(842,595),invariant=True)
c.setTitle('RATRACK | 16U prototype reconstruction')
c.setAuthor('RATRACK')
def text(x,y,s,size=10,color=ink,bold=False):
    c.setFillColor(HexColor(color))
    c.setFont('Helvetica-Bold' if bold else 'Helvetica',size)
    c.drawString(x,y,s)
def rect(x,y,w,h,fill=pale,edge=ink):
    c.setFillColor(HexColor(fill))
    c.setStrokeColor(HexColor(edge))
    c.rect(x,y,w,h,stroke=1,fill=1)
def line(x,y,a,b,col=grey):
    c.setStrokeColor(HexColor(col))
    c.line(x,y,a,b)
def dim(x,y,a,b,s):
    line(x,y,a,b,red)
    for i,j in [(x,y),(a,b)]:
        line(i-3,j-3,i+3,j+3,red)
    c.saveState()
    c.translate((x+a)/2,(y+b)/2)
    if a==x:c.rotate(90)
    text(-len(s)*2.5,4,s,9,red,True)
    c.restoreState()
def header(n,title,sub):
    rect(0,525,842,70,ink,ink)
    text(32,554,'RATRACK   /   '+title,19,'#ffffff',True)
    text(33,536,sub,10,'#cbd4df')
    line(32,38,810,38)
    text(32,20,'STUDY ONLY     /     mm     /     DO NOT SCALE     /     VERIFY BEFORE ORDERING',9,red,True)
    text(732,20,n+'    /    02',10,grey,True)
    c.setLineWidth(.65)

header('01','MR-1414     Vertical mounting rail','Penn Elcom R0863/2MM-16   |   Independent reconstruction   |   2 mm steel   |   4 required')
text(42,491,'Front flange    /    48 square apertures',12,ink,True)
x=55
dim(x,457,x+714.4,457,'714.4 overall')
rect(x,407,714.4,19)
rect(x,340,714.4,32.5)
for u in range(16):
    for off in (7.95,23.825,39.7):
        rect(x+44.45*u+off-4.75,414-4.75,9.5,9.5,'#ffffff')
    c.setFillColor(HexColor('#ffffff'))
    c.setStrokeColor(HexColor(ink))
    c.circle(x+23.83+44.45*u,356.5,2.5,fill=1)
text(55,388,'First / last centre 7.95    |    9.5 square    |    Centre sequence within U from cut end 7.95, 23.825, 39.70    |    Repeat 44.45',10)
text(55,316,'Return    /    16 holes, diameter 5    |    First 23.83    |    Last 23.82 derived    |    Repeat 44.45    |    Use holes 2, 8 and 15',10)
dim(55,295,769.4,295,'16 x 44.45 + 3.2')
text(45,253,'Section at mounting face',12,ink,True)
rect(75,73,95,10)
rect(160,83,10,152.5)
dim(75,56,170,56,'19')
dim(196,73,196,235.5,'32.5')
line(110,66,110,133,red)
dim(110,113,170,113,'12')
dim(75,142,110,142,'7')
dim(223,73,223,155.5,'16.5')
line(154,155.5,227,155.5,red)
text(273,231,'Mounting datum',13,ink,True)
for i,s in enumerate(['Hole centres 465.1 apart. Free opening 451.1 at nominal alignment.',
 'Square edge ligament 2.25 on the free side. Confirm the clip and tool envelope.',
 'Side hole height starts at Z 112.23. Rail spans Z 88.4 to 802.8.',
 'Mirroring the rounded pitch chain can shift side centres by 0.01.',
 'Sharp corner shown. Bend radius, coating and tolerances are unknown.',
 'Measure both handed orientations before finalising the spacer stack.',
 'Source: Penn Elcom rack catalogue, PDF page 43, and 16U product listing.']):
    text(273,207-i*20,s)
c.showPage()
header('02','MR-1415     Open structural core','Front and side reference views   |   MR-1416 slide trial at 460 plane spacing   |   Platform and enclosure excluded')
k=.42
base=105
top=base+791.2*k
for x,w,name in [(65,600,'Front'),(466,580,'Side')]:
    text(x,488,name,12,ink,True)
    rect(x,base,w*k,40*k)
    rect(x,top-40*k,w*k,40*k)
    for a in (x,x+(w-40)*k):rect(a,base+40*k,40*k,711.2*k)
    for a in (x+(70 if w==600 else 20)*k,x+(w-(70 if w==600 else 20))*k):
        rect(a-1.6,base-17,3.2,17)
        rect(a-8.19,base-59.6*k,16.38,18*k)
    dim(x,462,x+w*k,462,str(w))
dim(40,base,40,top,'791.2 frame')
dim(345,base-59.6*k,345,top,'850.8 with feet')
for a in [300-244.55,300+225.55]:
    rect(65+a*k,base+38.4*k,19*k,714.4*k,red,red)
for i,s in enumerate(['520 inside posts','465.1 mounting axes','451.1 opening','480 reserved bay']):
    text(129,307-i*21,s,10,ink,True)
for z in [156.68,423.38,734.53]:
    rect(466+40*k,base+(z-70)*k,500*k,40*k)
    text(717,base+(z-50)*k-3,'Z '+str(z),9,grey)
for a in [60,491.5]:
    rect(466+a*k,base+38.4*k,32.5*k,714.4*k,red,red)
dim(466+60*k,256,466+520*k,256,'460 trial')
text(63,57,'Z 50 beam underside   /   floor Z -9.6   /   4040 slot 8   /   feet on 460 x 540 centres   /   bracket details omitted',10)
c.save()
