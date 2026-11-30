// Local-only fixtures for the real gateway; no production data or writes.
const http = require('http');
const day = new Date(); day.setUTCDate(day.getUTCDate()+1); day.setUTCHours(0,0,0,0);
const at = h => new Date(+day+h*3600000).toISOString();
const id = n => `00000000-0000-4000-8000-${String(n).padStart(12,'0')}`;
const tutors = Array.from({length:101},(_,i)=>({id:id(i+1),displayName:`Tutor ${i+1}`,bio:'Math',experienceYears:5,avatarUrl:null,subjects:[],availability:[{startAtUtc:at(8),endAtUtc:at(12)}]}));
http.createServer(async(req,res)=>{
 const url=new URL(req.url,'http://fixture');
 let raw='';for await(const chunk of req)raw+=chunk;
 const body=raw?JSON.parse(raw):{};
 const send=(status,data)=>{res.writeHead(status,{'Content-Type':'application/json'});res.end(JSON.stringify(data));};
 if(url.pathname==='/api/v1/tutors'){
  if(url.searchParams.get('query')==='failure')return send(503,{error:'Injected dependency failure'});
  const wanted=url.searchParams.get('tutorId');let selected=wanted?tutors.filter(t=>t.id===wanted):tutors;
  if(url.searchParams.get('query')==='ranking')selected=[
   {...tutors[0],id:id(201),displayName:'Alpha',experienceYears:2,availability:[{startAtUtc:at(11),endAtUtc:at(12)}]},
   {...tutors[0],id:id(202),displayName:'Zulu',experienceYears:2,availability:[{startAtUtc:at(9),endAtUtc:at(10)}]},
   {...tutors[0],id:id(203),displayName:'Beta',experienceYears:9,availability:[{startAtUtc:at(9),endAtUtc:at(10)}]}];
  const page=Number(url.searchParams.get('page')||1),pageSize=Number(url.searchParams.get('pageSize')||100);
  return send(200,{items:selected.slice((page-1)*pageSize,page*pageSize),page,pageSize,total:selected.length});
 }
 let claims={};try{claims=JSON.parse(Buffer.from((req.headers.authorization||'').split('.')[1],'base64url'));}catch{}
 const busyStudent=claims.sub==='11111111-1111-4111-8111-111111111111';
 if(url.pathname==='/internal/v1/slots/query' && claims.sub==='33333333-3333-4333-8333-333333333333')return send(200,{bookedSlots:[]});
 if(url.pathname==='/internal/v1/course-slots/query' && claims.sub==='44444444-4444-4444-8444-444444444444')return send(503,{error:'Course dependency unavailable'});
 if(url.pathname==='/internal/v1/slots/query')return send(200,{bookedSlots:[],studentSlots:busyStudent?[{startAtUtc:at(8),endAtUtc:at(9)}]:[]});
 if(url.pathname==='/internal/v1/course-slots/query')return send(200,{
  bookedSlots:(body.tutorIds||[]).filter(value=>Number(value.slice(-12))<=101).map(tutorId=>({tutorId,startAtUtc:at(tutorId===id(101)?9:8),endAtUtc:at(tutorId===id(101)?10:12)})),
  studentSlots:busyStudent?[{startAtUtc:at(10),endAtUtc:at(11)}]:[]});
 return send(501,{error:'This route is not part of the matching simulation'});
}).listen(process.env.PORT);
