# Run only against the isolated audit stack on 5280..5285 and Mailpit 58026.
import json,time,uuid,re,urllib.request,urllib.error,urllib.parse
from pathlib import Path
from datetime import datetime,timedelta,timezone
ROOT=Path(__file__).resolve().parents[1]/'.superpowers'/'priority-regression'
ROOT.mkdir(parents=True,exist_ok=True)
BASE='http://127.0.0.1:5280'; MAIL='http://127.0.0.1:58026'; records=[]
def req(method,path,data=None,token=None,base=BASE):
 headers={'Content-Type':'application/json'}
 if token:headers['Authorization']='Bearer '+token
 request=urllib.request.Request(base+path,data=None if data is None else json.dumps(data).encode(),headers=headers,method=method)
 try:
  with urllib.request.urlopen(request,timeout=25) as r:raw=r.read();return r.status,json.loads(raw) if raw else None
 except urllib.error.HTTPError as e:
  raw=e.read()
  try:body=json.loads(raw)
  except:body=raw.decode(errors='replace')[:400]
  return e.code,body

def check(name,method,path,data=None,token=None,expected=None,base=BASE):
 status,body=req(method,path,data,token,base)
 records.append({'name':name,'status':status,'expected':expected,'matches':expected is None or status in (expected if isinstance(expected,list) else [expected])})
 print(name,':',status,flush=True)
 return status,body

def account(role,tag):
 email=f'audit-{tag}-{int(time.time())}@example.test';password='Audit-Pass-12345!'
 status,body=check('register '+tag,'POST','/api/v1/auth/register',{'email':email,'password':password,'fullName':'Audit '+tag,'role':role},expected=201)
 assert status==201,body
 status,messages=req('GET','/api/v1/messages',base=MAIL)
 mid=next(m['ID'] for m in messages['messages'] if any(x['Address']==email for x in m['To']))
 status,message=req('GET','/api/v1/message/'+mid,base=MAIL)
 code=re.search(r'verification code is: (\d{6})',message['Text'])[1]
 check('verify '+tag,'POST','/api/v1/auth/verify-email',{'email':email,'code':code},expected=200)
 status,pair=check('login '+tag,'POST','/api/v1/auth/login',{'email':email,'password':password},expected=200)
 return {'token':pair['accessToken'],'refresh':pair['refreshToken'],'email':email,'id':body['id']}

a=account('Student','fixed-student'); b=account('Student','fixed-other'); ta=account('Tutor','fixed-tutor')
check('student profile','GET','/api/v1/students/me',token=a['token'],expected=200)
_,subjects=req('GET','/api/v1/subjects'); subject=subjects[0]['id']
day=(datetime.now(timezone.utc)+timedelta(days=4)).replace(hour=0,minute=0,second=0,microsecond=0)
def at(h):return (day+timedelta(hours=h)).isoformat().replace('+00:00','Z')
_,profile=check('tutor profile','PUT','/api/v1/tutors/me',{'displayName':'Fixed Tutor','bio':'Profile','experienceYears':5},ta['token'],200);ta['profile']=profile['id']
check('subjects','PUT','/api/v1/tutors/me/subjects',[{'subjectId':subject,'proficiencyLevel':2}],ta['token'],204)
check('availability','PUT','/api/v1/tutors/me/availability',[{'startAtUtc':at(10),'endAtUtc':at(20)}],ta['token'],204)
check('bio400','PUT','/api/v1/tutors/me',{'displayName':'Fixed Tutor','bio':'x'*2500,'experienceYears':5},ta['token'],400)
check('null login400','POST','/api/v1/auth/login',{'email':None,'password':'abc'},expected=400)
hold=lambda h:{'tutorId':ta['profile'],'subjectId':subject,'startAtUtc':at(h)}
check('grid400','POST','/api/v1/bookings/holds',hold(12.25),a['token'],400)
_,busy=check('busy create','POST','/api/v1/students/me/busy-times',{'label':'School','startAtUtc':at(12),'endAtUtc':at(13),'repeatWeeks':3},a['token'],201)
path='/api/v1/search/available-tutors?'+urllib.parse.urlencode({'date':day.date().isoformat(),'timezone':'UTC','page':1,'pageSize':20,'tutorId':ta['profile']})
_,result=check('search busy','GET',path,token=a['token'],expected=200)
assert all(not (datetime.fromisoformat(s['startAtUtc'])<day+timedelta(hours=13) and datetime.fromisoformat(s['endAtUtc'])>day+timedelta(hours=12)) for t in result['items'] for s in t['availableSlots'])
check('busy blocks hold','POST','/api/v1/bookings/holds',hold(12),a['token'],409)
_,h1=check('adjacent first','POST','/api/v1/bookings/holds',hold(13),a['token'],201)
_,h2=check('adjacent second','POST','/api/v1/bookings/holds',hold(14),b['token'],201)
check('release second','DELETE',f"/api/v1/bookings/holds/{h2['holdId']}?holdToken={urllib.parse.quote(h2['holdToken'])}",token=b['token'],expected=204)
check('change busy before confirm','PUT',f"/api/v1/students/me/busy-times/{busy['id']}",{'label':'School','startAtUtc':at(13),'endAtUtc':at(14),'repeatWeeks':1},a['token'],200)
check('confirm rechecks busy','POST','/api/v1/bookings',{'holdId':h1['holdId'],'holdToken':h1['holdToken']},a['token'],409)
check('delete busy','DELETE',f"/api/v1/students/me/busy-times/{busy['id']}",token=a['token'],expected=204)
_,booking=check('confirm','POST','/api/v1/bookings',{'holdId':h1['holdId'],'holdToken':h1['holdToken']},a['token'],201)
course='fixed-'+uuid.uuid4().hex
ci={'title':'Course','image':'','category':'Test','description':'Test','capacity':5,'sessions':[{'startAtUtc':at(16),'endAtUtc':at(17)}]}
check('course title400','PUT','/api/v1/courses/'+course,{**ci,'title':'x'*200},ta['token'],400)
check('course create','PUT','/api/v1/courses/'+course,ci,ta['token'],200)
_,detail=req('GET','/api/v1/courses/'+course)
check('course stale409','PUT','/api/v1/courses/'+course,{**ci,'version':0},ta['token'],409)
check('course edit','PUT','/api/v1/courses/'+course,{**ci,'title':'Edited','version':detail['version']},ta['token'],200)
_,busy=check('busy course','POST','/api/v1/students/me/busy-times',{'label':'School','startAtUtc':at(16),'endAtUtc':at(17),'repeatWeeks':1},a['token'],201)
check('busy blocks enrollment','POST','/api/v1/courses/'+course+'/enrollments',{},a['token'],409)
check('internal protected','GET','/internal/v1/students/by-user/'+a['id'],token=b['token'],base='http://127.0.0.1:5283',expected=403)
check('rename profile','PUT','/api/v1/students/me',{'displayName':'New profile name','educationLevel':2,'learningGoal':'Test','timezone':'Asia/Ho_Chi_Minh'},a['token'],200)
_,conv=check('start chat','POST','/api/v1/conversations',{'tutorId':ta['profile']},a['token'],200)
_,conversations=check('chat current name','GET','/api/v1/conversations?page=1&pageSize=20',token=ta['token'],expected=200)
assert any(c['peerName']=='New profile name' for c in conversations['items']),conversations
for attempt in range(15):
 _,notices=req('GET','/api/v1/notifications?page=1&pageSize=100',token=a['token'])
 if notices['items']:break
 time.sleep(1)
assert notices['items'] and all(n['status'] in ['Unread','Read'] for n in notices['items']),notices
records.append({'name':'notification string contract','matches':True})
(ROOT/'fixed-context.json').write_text(json.dumps({'a':a,'b':b,'ta':ta,'day':day.isoformat(),'subject':subject,'course':course}),encoding='utf-8')
(ROOT/'fixed-results.json').write_text(json.dumps(records,indent=2),encoding='utf-8')
assert all(r['matches'] for r in records),[r for r in records if not r['matches']]
print('ALL REGRESSION PROBES PASSED',len(records))
