"""Package current source and the teaching handbook without local runtime data/secrets."""
import argparse,hashlib,json,posixpath,re,subprocess,zipfile
from pathlib import Path

p=argparse.ArgumentParser()
p.add_argument('--handbook',type=Path,required=True)
p.add_argument('--output',type=Path,required=True)
args=p.parse_args()
repo=Path(__file__).resolve().parents[1]
handbook=args.handbook.resolve()
assert (handbook/'README.md').is_file(),'Handbook README required'
output=args.output.resolve()
output.parent.mkdir(parents=True,exist_ok=True)
assert not output.exists(),'Choose a new output path to preserve prior bundles'
raw=subprocess.check_output(['git','ls-files','--cached','--others','--exclude-standard','-z'],cwd=repo)
paths=sorted(set(raw.decode('utf-8').split('\0'))- {''})
files={}
excluded={'node_modules','bin','obj','.git','.logs','.superpowers','.worktrees','.vscode','TestResults','__pycache__','dist'}
for name in paths:
    rel=Path(name)
    if excluded.intersection(rel.parts) or rel.parts[0]=='docs':continue
    if rel.name.startswith('.env') and rel.name!='.env.example':continue
    if rel.suffix.lower() in {'.pfx','.pem','.key','.zip','.trx'}:continue
    source=repo/rel
    if source.is_file():files[name]=source
for source in handbook.rglob('*'):
    if source.is_file() and source.suffix.lower() in {'.md','.png','.jpg','.svg','.docx','.pdf'}:
        files['docs/'+source.relative_to(handbook).as_posix()]=source
# Retain runtime contracts and README screenshots referenced by the application.
for folder in ['docs/02-tra-cuu-ky-thuat/nen-tang','docs/images']:
    for source in (repo/folder).rglob('*'):
        if source.is_file():files.setdefault(source.relative_to(repo).as_posix(),source)
manifest=[]
with zipfile.ZipFile(output,'x',compression=zipfile.ZIP_DEFLATED) as archive:
    for name,source in sorted(files.items()):
        data=source.read_bytes()
        if source.suffix.lower()=='.md':
            text=data.decode('utf-8-sig')
            # Turn this machine's source links into portable links in the bundle.
            prefix=repo.as_posix()+'/'
            def rewrite(match):
                target=match.group(1)
                if target.startswith(prefix):
                    target=re.sub(r':\d+$','',target[len(prefix):])
                    return '](<'+posixpath.relpath(target,posixpath.dirname(name) or '.')+'>)'
                return match.group(0)
            text=re.sub(r'\]\(<([^>]+)>\)',rewrite,text)
            data=text.encode('utf-8')
        if name=='README.md':
            data=b'''# TutorMatching submission

Start with [the project handbook](docs/README.md) and [run/test instructions](docs/03-chay-va-demo/huong-dan-chay-va-kiem-chung.md).

From this folder on Windows with Docker Linux containers: `./scripts/start-ha.ps1`.
Web: http://localhost:3000. Initialize demo data with `seed-data.cmd` or register in the UI.

Isolated integration tests: `./scripts/test-integration.ps1` (.NET SDK and Docker).
Real API/RabbitMQ/SMTP acceptance: `./scripts/test-acceptance.ps1` (also Python).

No existing database volumes or real .env credentials are included. Source includes the current working changes; see SUBMISSION-MANIFEST.json for file hashes.
'''
        archive.writestr('TutorMatching/'+name,data)
        manifest.append({'path':name,'sha256':hashlib.sha256(data).hexdigest()})
    archive.writestr('TutorMatching/SUBMISSION-MANIFEST.json',json.dumps({'files':manifest},indent=2))
print(f'Created {output} with {len(manifest)} files; no runtime volumes or .env included.')
