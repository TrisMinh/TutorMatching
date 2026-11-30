"""Read-only HTTP assertions against gateway on 5189 with Postman dependency simulation.
Use the isolated test JWT config in docs/02-tra-cuu-ky-thuat/nen-tang/schedule-aware-matching.md.
"""
import base64, hashlib, hmac, json, time, urllib.request, urllib.error, urllib.parse
from datetime import datetime, timedelta, timezone

def enc(data): return base64.urlsafe_b64encode(data).rstrip(b'=').decode()
def token(role='Student', subject='11111111-1111-4111-8111-111111111111'):
    header=enc(json.dumps({'alg':'HS256','typ':'JWT'}).encode())
    payload=enc(json.dumps({'sub':subject,'role':role,'iss':'matching-tests','aud':'matching-tests','exp':int(time.time())+600}).encode())
    data=header+'.'+payload
    return data+'.'+enc(hmac.new(b'matching-tests-only-key-at-least-32-bytes',data.encode(),hashlib.sha256).digest())

def get(overrides=None, auth=True, role='Student', subject='11111111-1111-4111-8111-111111111111'):
    params={'date':(datetime.now(timezone.utc)+timedelta(days=1)).date().isoformat(),'timezone':'UTC','page':1,'pageSize':20}
    params.update(overrides or {})
    headers={'Authorization':'Bearer '+token(role,subject)} if auth else {}
    req=urllib.request.Request('http://127.0.0.1:5189/api/v1/search/available-tutors?'+urllib.parse.urlencode(params),headers=headers)
    try:
        with urllib.request.urlopen(req,timeout=30) as response:return response.status,json.load(response)
    except urllib.error.HTTPError as e:return e.code,None

status,result=get();assert status==200,(status,result)
assert result['total']==1 and len(result['items'])==1,result
assert result['items'][0]['id'].endswith('000000000101')
assert [s['startAtUtc'][11:16] for s in result['items'][0]['availableSlots']]==['11:00'],result
print('PASS: student booking + student course + tutor course removed; source page 2 found; correct total')
status,result=get({'tutorId':'00000000-0000-4000-8000-000000000101'});assert status==200 and result['total']==1
print('PASS: direct tutor lookup')
status,result=get({'page':2,'pageSize':1});assert status==200 and result['items']==[] and result['total']==1
print('PASS: pagination after availability filtering')
status,result=get(subject='22222222-2222-4222-8222-222222222222');assert status==200
assert [s['startAtUtc'][11:16] for s in result['items'][0]['availableSlots']]==['08:00','10:00','10:30','11:00']
print('PASS: current user identity forwarded; adjacent lessons allowed')
assert get({'query':'failure'})[0]==503
assert get({'timezone':'Not/AZone'})[0]==400
assert get(auth=False)[0]==401
assert get(role='Tutor')[0]==403
print('PASS: dependency outage, invalid timezone, anonymous and role checks')
status,result=get({'date':(datetime.now(timezone.utc)-timedelta(days=1)).date().isoformat()});assert status==200 and result['total']==0
print('PASS: past day has no slots')

assert get({'sort':'unsupported'})[0]==400
assert get({'query':'x'*201})[0]==400
assert get(subject='33333333-3333-4333-8333-333333333333')[0]==503
assert get(subject='44444444-4444-4444-8444-444444444444')[0]==503
print('PASS: invalid filters and incomplete/unavailable personal schedule fail closed')
status,result=get({'query':'ranking'});assert status==200
assert [t['id'][-3:] for t in result['items']]==['203','202','201'],result
status,result=get({'query':'ranking','sort':'name'});assert status==200
assert [t['id'][-3:] for t in result['items']]==['201','203','202'],result
print('PASS: earliest slot, experience tie-break and name ordering')
