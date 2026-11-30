import {chromium} from '@playwright/test';
const base=process.env.TUTORMATCHING_WEB_URL??'http://localhost:3000';
const browser=await chromium.launch({channel:'chrome',headless:true});
try {
 for(const [email,role,path] of [['student01@demo.tutormatching.test','Student','/student/dashboard'],['tutor01@demo.tutormatching.test','Tutor','/tutor/courses']]){
  const response=await fetch(base+'/api/v1/auth/login',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({email,password:'TutorDemo!2026'})});
  if(!response.ok)throw Error(role+' login '+response.status);
  const session={...await response.json(),role,email};
  const routes=role==='Student'?['/api/v1/students/me/busy-times','/api/v1/search/available-tutors?date='+new Date(Date.now()+86400000).toISOString().slice(0,10)+'&timezone=Asia%2FHo_Chi_Minh&page=1&pageSize=20']:['/api/v1/courses/mine'];
  for(const route of [...routes,'/api/v1/notifications?page=1&pageSize=20','/api/v1/conversations?page=1&pageSize=20']){
   const r=await fetch(base+route,{headers:{Authorization:'Bearer '+session.accessToken}});
   if(!r.ok)throw Error(role+' '+route+' '+r.status);
   console.log(role,route,r.status);
  }
  const page=await browser.newPage();
  await page.addInitScript(value=>localStorage.setItem('tutormatching.auth.session',JSON.stringify(value)),session);
  await page.goto(base+path);
  if(role==='Student')await page.getByRole('button',{name:'Personal busy times',exact:true}).click();
   await page.getByLabel('Busy time label',{exact:true}).waitFor();
  else{
   await page.getByRole('button',{name:'Create course',exact:true}).click();
   await page.getByLabel('Course title',{exact:true}).waitFor();
  }
  console.log(role,'new UI visible');await page.close();
 }
}finally{await browser.close();}
