import {chromium} from '@playwright/test';
import {mkdirSync,writeFileSync} from 'node:fs';
const base=process.env.UI_AUDIT_BASE_URL??'http://localhost:3000';
mkdirSync('.logs/personal-schedule',{recursive:true});
const browser=await chromium.launch({channel:'chrome',headless:true});
const results=[];
try{
 for(const role of ['Student','Tutor']){
  const response=await fetch(base+'/api/v1/auth/login',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({email:role.toLowerCase()+'01@demo.tutormatching.test',password:'TutorDemo!2026'})});
  if(!response.ok)throw Error('Demo login failed');
  const session={...await response.json(),role};
  for(const width of [1440,390]){
   const page=await browser.newPage({viewport:{width,height:1000}});const errors=[];
   page.on('pageerror',error=>errors.push(error.message));
   await page.addInitScript(s=>localStorage.setItem('tutormatching.auth.session',JSON.stringify(s)),session);
   const request=page.waitForResponse(r=>r.url().includes('/api/v1/schedule/me'));
   await page.goto(base+'/'+role.toLowerCase()+'/dashboard',{waitUntil:'networkidle'});
   const schedule=await request;
   if(schedule.status()!==200)throw Error('Schedule API: '+schedule.status());
   const items=await schedule.json();
   if(items.some(i=>i.category==='Booking'&&(!i.instructor||i.instructor==='Private lesson')))throw Error('Missing tutor name');
   const calendar=page.getByRole('region',{name:'Weekly calendar'});await calendar.waitFor();
   await calendar.scrollIntoViewIfNeeded();
   if(await page.evaluate(()=>document.documentElement.scrollWidth>innerWidth+2))throw Error('Page overflow');
   if(errors.length)throw Error(errors.join('\n'));
   await page.screenshot({path:`.logs/personal-schedule/${role}-${width}.png`});
   results.push({role,width,items:items.length,apiStatus:200,pageErrors:errors});
   await page.close();
  }
 }
}finally{await browser.close();}
writeFileSync('.logs/personal-schedule/results.json',JSON.stringify(results,null,2));
console.log(JSON.stringify(results));
