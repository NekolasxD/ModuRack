"""Print the MR-1422 workshop sheets. Run from repository root."""
from reportlab.pdfgen.canvas import Canvas
from reportlab.lib.colors import HexColor
import sys

de = '--de' in sys.argv
def tr(a,b):
    return b if de else a


def fmt(n):
    return str(n).replace('.',',') if de else str(n)


c=Canvas(sys.argv[2] if de else 'cad/exports/pdf/MR-1422-cut-drill.pdf',
         pagesize=(595,842),invariant=True)
c.setTitle('RATRACK MR-1422 | '+tr('Cut and drill study','Zuschnitt- und Bohrplan'))
c.setAuthor('RATRACK')
ink='#192432'
red='#b12636'
light='#edf1f5'
gray='#4a5b70'


def text(x,y,s,size=10,b=False,col=ink,mid=False):
    font='Helvetica-Bold' if b else 'Helvetica'
    c.setFont(font,size)
    c.setFillColor(HexColor(col))
    if not mid and x+c.stringWidth(s,font,size)>574:
        raise ValueError(s)
    (c.drawCentredString if mid else c.drawString)(x,y,s)


def rect(x,y,w,h,col=light):
    c.setFillColor(HexColor(col))
    c.rect(x,y,w,h,stroke=0,fill=1)


def line(x,y,X,Y,col=gray):
    c.setStrokeColor(HexColor(col))
    c.setLineWidth(.8)
    c.line(x,y,X,Y)


def head(page,title):
    rect(0,746,595,96,ink)
    rect(0,746,7,96,red)
    text(32,808,'RATRACK    /    MR-1422     +     MR-1421                                    16U     /     600 x 580',10,True,'#ffffff')
    text(32,767,title,23,True,'#ffffff')
    line(32,51,563,51)
    text(32,32,tr('PROTOTYPE   /   mm   /   DO NOT SCALE   /   SAMPLE FIRST',
                  'PROTOTYP   /   mm   /   KEINE BOHRSCHABLONE   /   ERST MUSTER PRÜFEN'),8,True,red)
    text(525,32,str(page)+' / 2',9,True)


def rows(y,data,cols,step=30):
    for i,row in enumerate(data):
        rect(32,y-9,531,step,ink if not i else light if i%2 else '#fafafa')
        for x,s in zip(cols,row):
            text(x,y,s,9,i==0,('#ffffff' if not i else ink))
        y-=step


def block(y,title,lines):
    text(32,y,title,13,True)
    for i,s in enumerate(lines):
        text(32,y-21-i*16,s,9.5)


head(1,tr('Cut list   /   Full structural core','Zuschnitt   /   Rahmen und Schienenträger'))
text(32,716,tr('40 x 40   /   four open 8 slots   /   I-type   /   18 finished members',
               '40 x 40   /   vier offene 8er-Nuten   /   I-Typ   /   18 Fertigteile'),11,True)
rows(674,[
    tr(['Mark','Member','Qty','Length','Preparation'],['ID','Bauteil','Stk.','Länge','Bearbeitung']),
    ['Q1-Q4',tr('Transverse','Querträger'),'4','600',tr('4 key access holes each, sheet 2','Je 4 Werkzeugzugänge, Blatt 2')],
    ['P1-P4',tr('Post','Pfosten'),'4',fmt(711.2),tr('M8 both ends','M8 an beiden Stirnseiten')],
    ['D1-D4',tr('Depth beam','Tiefenträger'),'4','500',tr('M8 both ends','M8 an beiden Stirnseiten')],
    ['S1-S6',tr('Rail support','Schienenträger'),'6','500',tr('Plain, no tapping or drilling','Unbearbeitet, keine Bohrungen')]
],[41,110,239,287,352])
text(32,522,tr('Net 10,244.8 mm   /   16 threaded ends   /   16 tool accesses',
               'Netto 10.244,8 mm   /   16 Gewindeenden   /   16 Werkzeugzugänge'),11,True,red)
block(485,tr('01   Confirm before cutting','01   Vor dem Sägen prüfen'),tr([
    'Check section, slot lips, centred bore, M8 suitability and screw head fit on an offcut.',
    'Confirm the 714.4 rail fits, the 580 frame depth works and the feet clear the intended surface.',
    'Target frame height 791.2 without feet. Cut square, deburr and compare equal-length groups.',
    'Mark D and S separately before threading. Record actual lengths on the stock below.'
],[
    'Querschnitt, Nutlippen, mittiges Kernloch, M8-Eignung und Schraubenkopf am Reststück prüfen.',
    '714,4 lange Rails, 580 Rahmentiefe und Platz für die Füße vor dem endgültigen Zuschnitt prüfen.',
    'Rahmenhöhe ohne Füße 791,2. Rechtwinklig sägen, entgraten und gleiche Längen paarweise prüfen.',
    'Die zehn 500er sofort mit D oder S markieren. Nur die vier D-Profile bekommen Gewinde.'
]))
block(375,tr('02   Example only   /   six 2,000 mm bars','02   Beispiel   /   sechs Stangen à 2.000 mm'),tr([
    'Assume 3 mm kerf per part and 10 mm total trim per bar. Substitute measured values.',
    'Required stock length = finished lengths + number of cuts x kerf + end trim.'
],[
    'Annahme je Teil 3 mm Schnittfuge, je Stange 10 mm Besäumzugabe. Eigene Werte einsetzen.',
    'Mindestlänge = Summe der Fertigmaße + Anzahl Trennschnitte x Schnittfuge + Besäumzugabe.'
]))
rows(293,[
    tr(['Bar','Cut sequence','Used','Left'],['Stange','Schnittfolge','Bedarf','Rest']),
    ['1-4',tr('One P + one Q + one D per bar','Je 1 P + 1 Q + 1 D'),fmt(1830.2),fmt(169.8)],
    ['5-6',tr('Three S per bar','Je 3 S'), '1519','481']
],[41,135,407,493])
block(185,tr('03   Workshop record','03   Werkstattprotokoll'),tr([
    'Actual stock lengths ___________________________________________________________',
    'Measured kerf __________   End trim __________   Profile variant _______________________',
    'First corner checked by __________________________   Date ___________________________'
],[
    'Lagerlängen __________________________________________________________________',
    'Schnittfuge __________   Besäumung __________   Profilvariante _________________________',
    'Erste Ecke geprüft von __________________________   Datum __________________________'
]))
text(32,83,tr('HOLD   Confirm one corner before machining the other members.',
              'STOPP   Erst eine Ecke erproben, dann die übrigen Teile bearbeiten.'),10,True,red)
c.showPage()
head(2,tr('Tool access and end tapping','Werkzeugzugänge und Stirngewinde'))
text(32,715,tr('Q1-Q4    /    Two adjacent faces per beam    /    dimensions govern',
               'Q1-Q4    /    Zwei benachbarte Flächen pro Träger    /    Maße gelten'),11,True)
for y,label in [(642,'A'),(573,'B')]:
    rect(58,y,480,32)
    rect(58,y+13,480,6,'#bec9d5')
    text(35,y+11,label,12,True)
    for x in (74,522):
        c.setStrokeColor(HexColor(red))
        c.circle(x,y+16,3,stroke=1)
        line(x-9,y+16,x+9,y+16,red)
        line(x,y+6,x,y+26,red)
        text(x,y+37,'20',9,True,red,True)
    text(298,y+23,'600',8,True,ink,True)
text(32,548,tr('Both faces   /   from left end X = 20 and 580   /   across face = 20',
               'Beide Flächen   /   ab linker Stirnseite X = 20 und 580   /   quer mittig bei 20'),10,True)
rows(504,[
    tr(['ID','Position','A','B'],['ID','Einbauort','A','B']),
    ['Q1',tr('Front lower','Vorne unten'),tr('Front','Vorne'),tr('Bottom','Unten')],
    ['Q2',tr('Rear lower','Hinten unten'),tr('Rear','Hinten'),tr('Bottom','Unten')],
    ['Q3',tr('Front upper','Vorne oben'),tr('Front','Vorne'),tr('Top','Oben')],
    ['Q4',tr('Rear upper','Hinten oben'),tr('Rear','Hinten'),tr('Top','Oben')]
],[42,91,200,285],24)
rect(358,389,205,130,'#ffffff')
rect(401,422,76,76)
line(397,460,481,460,red)
line(439,418,439,502,red)
text(390,456,'A',10,True,red)
text(436,408,'B',10,True,red)
text(500,456,'90°',11,True)
text(442,390,tr('Q1 end view','Q1 Stirnansicht'),8,True,gray,True)
block(354,tr('Q    /    4 accesses per beam','Q    /    4 Zugänge je Querträger'),tr([
    'CAD study: diameter 7, cylindrical depth 28 from outer face along each axis. No through drilling.',
    'Verify the actual web, drill point and opposite seat before setting the stop. Use an offcut first.',
    'Check both paths with a 5 mm hex key. Keep the opposite lip intact. Leave Q ends untapped.'
],[
    'CAD-Prüfmaß Ø 7, zylindrisch 28 tief ab Außenfläche je Achse. Keine Durchgangsbohrung.',
    'Bohrspitze, Steg und Gegenauflage am Reststück prüfen, erst dann Tiefenanschlag festlegen.',
    'Beide Zugänge mit 5-mm-Inbus prüfen. Gegenlippe erhalten. Stirnseiten von Q ohne Gewinde.'
]))
block(264,tr('P + D    /    8 members, both ends','P + D    /    8 Profile, beidseitig'),tr([
    'Centre of each end face (20, 20). Confirm the core suits the chosen M8 x 1.25 tapping process.',
    'DIN 7984 M8 x 25, low head 13 x 5. Projection = 25 minus measured lip seating depth.',
    'At 4.5 seating depth allow more than 20.5 usable thread plus runout. Check bottoming on sample.',
    'No radial holes in P or D. No machining on S beyond cutting and deburring.'
],[
    'Stirnmitte (20, 20). Vorhandenes Kernloch auf Eignung für das gewählte M8 x 1,25-Verfahren prüfen.',
    'DIN 7984 M8 x 25, Kopf Ø 13 x 5. Einschraublänge = 25 minus gemessene Auflagetiefe der Nutlippe.',
    'Bei 4,5 Auflagetiefe mehr als 20,5 nutzbares Gewinde plus Auslauf vorsehen. Auf Blocksetzen prüfen.',
    'Keine Querbohrungen in P oder D. Bei S nur sägen und entgraten.'
]))
block(148,tr('Sample   /   Q1 + P1 + D1','Passprobe   /   Q1 + P1 + D1'),tr([
    'Start both screws, slide heads into Q1, align and tighten on a flat surface. Stop on binding.',
    'Check lip contact, tool reach, right angle and rotation. No structural rating or production release.'
],[
    'Schrauben ansetzen, Köpfe in Q1 einschieben, auf ebener Fläche ausrichten. Bei Klemmen stoppen.',
    'Auflage, Werkzeugzugang, rechten Winkel und Verdrehung prüfen. Keine Last- oder Serienfreigabe.'
]))
c.showPage()
c.save()
