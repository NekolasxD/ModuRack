"""Check both edge interpretations of the Adam Hall 61535B16 section."""
from decimal import Decimal as D

pitch = D('465.1')
target = D('450')
width = D('21')
datum = D('12.5')
for inward in (datum, width-datum):
    gap = pitch - 2*inward
    print('Inward',inward,'clear',gap,'margin',gap-target)
    if gap >= target:
        raise ValueError('Revisit rail decision')
print('Maximum inward reach', (pitch-target)/2)
