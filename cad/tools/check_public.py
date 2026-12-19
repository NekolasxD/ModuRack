"""Public export guard. Keep owner-specific checks outside the repository."""
import re
import subprocess
from pathlib import Path

paths = subprocess.check_output(['git','ls-files','--cached','--others','--exclude-standard','-z']).decode().split('\0')
private = re.compile(rb'(?i)(?:[a-z]:[\\/]|/(?:home|Users)/|\\\\[a-z0-9_-]+\\|(?:192\.168|10\.\d{1,3}|172\.(?:1[6-9]|2\d|3[01]))\.\d{1,3}\.\d{1,3}\b)')
for name in paths:
    p = Path(name)
    if p.suffix.lower() in {'.sldprt','.sldasm','.slddrw'}:
        raise SystemExit('Native file requires private review')
    if p.suffix.lower() in {'.step','.stp'}:
        data = p.read_bytes()
        header, sep, _ = data.partition(b'ENDSEC;')
        if not sep or b'FILE_NAME' not in header or private.search(data):
            raise SystemExit('STEP metadata requires private review')
        if re.search(r'MR-14(?:1[4-9]|2[0-9]|3[0-5])-',name):
            if not re.search(rb"FILE_NAME\s*\(\s*'[^']+',\s*'[^']+',\s*\(\s*''\s*\),\s*\(\s*''\s*\)",header):
                raise SystemExit('Review STEP author and organisation privately')
