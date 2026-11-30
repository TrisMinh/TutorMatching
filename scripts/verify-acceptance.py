"""Real API/RabbitMQ/PostgreSQL/SMTP checks; only a disposable acceptance project."""
import argparse, json, re, subprocess, time, urllib.request, urllib.error, urllib.parse
from pathlib import Path
from datetime import datetime, timedelta, timezone

p=argparse.ArgumentParser()
for key in ['base','mail','project','env-file','output']: p.add_argument('--'+key,required=True)
args=p.parse_args()
assert re.fullmatch(r'tm-acceptance-[0-9a-f]{10}',args.project), 'Isolated project required'
compose=['docker','compose','--env-file',args.env_file,'-p',args.project,'-f','compose.yaml','-f','compose.acceptance.yaml']
records=[]
def dc(*cmd): return subprocess.check_output(compose+list(cmd),text=True).strip()
for service in ['identity-service','notification-service']:
    assert dc('exec','-T',service,'printenv','Email__Provider')=='mailpit', 'Mailpit is required'

def request(method,path,data=None,token=None,base=None):
    headers={'Content-Type':'application/json'}
    if token: headers['Authorization']='Bearer '+token
    req=urllib.request.Request((base or args.base)+path,headers=headers,method=method,
        data=None if data is None else json.dumps(data).encode())
    try:
        with urllib.request.urlopen(req,timeout=20) as response:
            raw=response.read();return response.status,json.loads(raw) if raw else None
    except urllib.error.HTTPError as error:
        raw=error.read()
        try: body=json.loads(raw)
        except ValueError: body=raw.decode(errors='replace')
        return error.code,body

def ok(name,condition):
    records.append({'name':name,'passed':bool(condition)})
    print(('PASS ' if condition else 'FAIL ')+name,flush=True)
    assert condition,name

def api(method,path,data=None,token=None,expected=200):
    status,body=request(method,path,data,token)
    assert status==expected,(method,path,status,body)
    return body

def account(role,index):
    email=f'{role.lower()}{index}@acceptance.test'
    api('POST','/api/v1/auth/register',{'email':email,'password':'Acceptance-12345!','fullName':f'{role} {index}','role':role},expected=201)
    code=None
    for _ in range(30):
        _,inbox=request('GET','/api/v1/messages',base=args.mail)
        for msg in inbox.get('messages',[]):
            if any(t['Address']==email for t in msg['To']):
                _,detail=request('GET','/api/v1/message/'+msg['ID'],base=args.mail)
                match=re.search(r'verification code is: (\d{6})',detail.get('Text',''))
                if match: code=match[1];break
        if code: break
        time.sleep(.2)
    assert code,'Verification email missing'
    api('POST','/api/v1/auth/verify-email',{'email':email,'code':code})
    token=api('POST','/api/v1/auth/login',{'email':email,'password':'Acceptance-12345!'})['accessToken']
    return {'email':email,'token':token}

try:
    students=[account('Student',i) for i in range(3)]
    tutors=[account('Tutor',i) for i in range(3)]
    subject=api('GET','/api/v1/subjects')[0]['id']
    now=datetime.now(timezone.utc)
    start=now.replace(second=0,microsecond=0,minute=0)+timedelta(minutes=30 if now.minute<25 else 60)
    # Five-minute minimum avoids the fixture becoming past during setup.
    iso=lambda dt:dt.isoformat().replace('+00:00','Z')
    for i,(student,tutor) in enumerate(zip(students,tutors)):
        api('GET','/api/v1/students/me',token=student['token'])
        profile=api('PUT','/api/v1/tutors/me',{'displayName':f'Acceptance Tutor {i}','bio':'Acceptance fixture','experienceYears':3},tutor['token'])
        tutor['profile']=profile['id']
        api('PUT','/api/v1/tutors/me/subjects',[{'subjectId':subject,'proficiencyLevel':2}],tutor['token'],204)
        api('PUT','/api/v1/tutors/me/availability',[{'startAtUtc':iso(start),'endAtUtc':iso(start+timedelta(hours=3))}],tutor['token'],204)
        settings=api('GET','/api/v1/users/me/settings',token=tutor['token'])
        api('PUT','/api/v1/users/me/settings',{**settings,'cancellationNoticeHours':0},tutor['token'])
    settings=api('GET','/api/v1/users/me/settings',token=students[2]['token'])
    api('PUT','/api/v1/users/me/settings',{**settings,'emailReminders':False},students[2]['token'])

    # Keep reminders from being sent until cancellation/settings fixtures are ready.
    dc('stop','notification-service')
    bookings=[]
    for student,tutor in zip(students,tutors):
        hold=api('POST','/api/v1/bookings/holds',{'tutorId':tutor['profile'],'subjectId':subject,'startAtUtc':iso(start)},student['token'],201)
        booking=api('POST','/api/v1/bookings',{'holdId':hold['holdId'],'holdToken':hold['holdToken']},student['token'],201)
        bookings.append(booking)
    api('DELETE','/api/v1/bookings/'+bookings[1]['id']+'?reasonCode=ScheduleChange',token=students[1]['token'],expected=204)
    course_id='acceptance-course'
    api('PUT','/api/v1/courses/'+course_id,{'title':'Acceptance course','image':'','category':'Workshop','description':'Fixture','capacity':5,
        'sessions':[{'startAtUtc':iso(start+timedelta(hours=2)),'endAtUtc':iso(start+timedelta(hours=3))}]},tutors[0]['token'])
    api('POST','/api/v1/courses/'+course_id+'/enrollments',{},students[0]['token'])
    schedule=api('GET','/api/v1/schedule/me',token=students[0]['token'])
    ok('Gateway combines owned course and booking',len(schedule)==2 and {c['id'] for c in schedule}=={course_id,'booking:'+bookings[0]['id']})
    ok('Booking includes current tutor name',next(c for c in schedule if c['id'].startswith('booking:'))['instructor']=='Acceptance Tutor 0')
    other=api('GET','/api/v1/schedule/me',token=students[1]['token'])
    ok('Cancelled booking excluded and other student cannot see owner schedule',other==[])
    teacher=api('GET','/api/v1/schedule/me',token=tutors[0]['token'])
    ok('Tutor receives own calendar',len(teacher)==2)
    query=urllib.parse.urlencode({'fromUtc':iso(start+timedelta(hours=1)),'toUtc':iso(start+timedelta(hours=2))})
    ok('Adjacent interval boundaries exclude both events',api('GET','/api/v1/schedule/me?'+query,token=students[0]['token'])==[])
    ok('Anonymous schedule blocked',request('GET','/api/v1/schedule/me')[0]==401)
    ok('Incomplete range rejected',request('GET','/api/v1/schedule/me?fromUtc='+urllib.parse.quote(iso(start)),token=students[0]['token'])[0]==400)

    dc('start','notification-service')
    reminders=[]
    deadline=time.monotonic()+90
    while time.monotonic()<deadline:
        _,inbox=request('GET','/api/v1/messages',base=args.mail)
        reminders=[m for m in inbox.get('messages',[]) if m['Subject'].startswith('Upcoming lesson:')]
        if len(reminders)>=3: break
        time.sleep(1)
    # Observe an additional worker cycle so suppression isn't just delayed delivery.
    time.sleep(18)
    _,inbox=request('GET','/api/v1/messages',base=args.mail)
    reminders=[m for m in inbox.get('messages',[]) if m['Subject'].startswith('Upcoming lesson:')]
    recipients=[to['Address'] for m in reminders for to in m['To']]
    ok('Active booking delivered to student and tutor via real SMTP',recipients.count(students[0]['email'])==1 and recipients.count(tutors[0]['email'])==1)
    ok('Cancelled booking sends no reminder',students[1]['email'] not in recipients and tutors[1]['email'] not in recipients)
    ok('Email opt-out suppresses only opted-out recipient',students[2]['email'] not in recipients and recipients.count(tutors[2]['email'])==1)
    ok('No duplicate emails observed',len(reminders)==3)
    # Confirm durable states, rather than infer suppression solely from absence of mail.
    states=dc('exec','-T','notification-db','psql','-U','notification_app','-d','notification_db','-t','-A','-c',
        "SELECT status,count(*) FROM reminder_schedules GROUP BY status ORDER BY status;")
    ok('Sent and suppressed states persisted', 'Sent|3' in states and 'Cancelled|' in states)
finally:
    Path(args.output).write_text(json.dumps({'checkedAtUtc':datetime.now(timezone.utc).isoformat(),'checks':records},indent=2),encoding='utf-8')
