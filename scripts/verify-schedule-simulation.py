"""Run with personal-schedule Postman simulation and local Gateway on 5199."""
import base64,hashlib,hmac,json,time,urllib.request,urllib.error
from pathlib import Path

def encode(value): return base64.urlsafe_b64encode(json.dumps(value).encode()).rstrip(b'=').decode()
def token(subject='11111111-1111-4111-8111-111111111111',role='Student'):
    data=encode({'alg':'HS256','typ':'JWT'})+'.'+encode({'sub':subject,'role':role,'iss':'schedule-tests','aud':'schedule-tests','exp':int(time.time())+300})
    signature=base64.urlsafe_b64encode(hmac.new(b'schedule-tests-only-key-at-least-32-bytes',data.encode(),hashlib.sha256).digest()).rstrip(b'=').decode()
    return data+'.'+signature
def call(auth=None,query=''):
    req=urllib.request.Request('http://127.0.0.1:5199/api/v1/schedule/me'+query,headers={'Authorization':'Bearer '+auth} if auth else {})
    try:
        with urllib.request.urlopen(req,timeout=15) as r:return r.status
    except urllib.error.HTTPError as e:return e.code
checks=[('empty owned schedule',token(),'',200),('anonymous',None,'',401),('service role',token(role='Service'),'',403),
 ('invalid subject',token(subject='invalid'),'',401),('upstream outage',token(subject='22222222-2222-4222-8222-222222222222'),'',503),
 ('malformed upstream JSON',token(subject='33333333-3333-4333-8333-333333333333'),'',503),
 ('incomplete range',token(),'?fromUtc=2026-12-10T00:00:00Z',400),
 ('reversed range',token(),'?fromUtc=2026-12-11T00:00:00Z&toUtc=2026-12-10T00:00:00Z',400)]
results=[]
for name,auth,query,expected in checks:
    status=call(auth,query);results.append({'name':name,'status':status,'expected':expected})
    print(name,status,flush=True)
    assert status==expected,(name,status,expected)
Path('.logs').mkdir(exist_ok=True)
Path('.logs/schedule-simulation.json').write_text(json.dumps(results,indent=2))
