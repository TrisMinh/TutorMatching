import {chromium} from '@playwright/test';
import fs from 'node:fs';
const context=JSON.parse(fs.readFileSync(process.env.AUDIT_CONTEXT,'utf8'));
const browser=await chromium.launch({channel:'chrome',headless:true});
const checks=[];
try {
 for(const [account,role,path] of [[context.a,'Student','/student/dashboard'],[context.ta,'Tutor','/tutor/courses']]){
  const login=await fetch('http://127.0.0.1:5280/api/v1/auth/login',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({email:account.email,password:'Audit-Pass-12345!'})});
  if(!login.ok)throw Error('Audit login failed');
  const session={...await login.json(),role,email:account.email};
  const page=await browser.newPage();
  await page.addInitScript(value=>localStorage.setItem('tutormatching.auth.session',JSON.stringify(value)),session);
  await page.goto('http://127.0.0.1:5290'+path);
  if(role==='Student'){
   await page.getByRole('button',{name:'Personal busy times',exact:true}).click();
   await page.getByLabel('Busy time label',{exact:true}).waitFor();
   await page.getByLabel('Busy time label',{exact:true}).fill('Browser verified');
   await page.getByLabel('Starts (Vietnam time)',{exact:true}).fill('2026-12-10T08:00');
   await page.getByLabel('Ends (Vietnam time)',{exact:true}).fill('2026-12-10T09:00');
   await page.getByRole('button',{name:'Save busy time',exact:true}).click();
   await page.getByRole('button',{name:'Edit Browser verified',exact:true}).waitFor();
   await page.reload();await page.getByRole('button',{name:'Edit Browser verified',exact:true}).waitFor();
   await page.getByRole('button',{name:'Delete Browser verified',exact:true}).click();
   await page.getByRole('button',{name:'Delete Browser verified',exact:true}).waitFor({state:'detached'});
   checks.push('busy create, reload persistence and delete through real UI/API');
  }else{
   await page.getByRole('button',{name:'Create course',exact:true}).click();
   await page.getByLabel('Course title',{exact:true}).fill('Browser course');
   await page.getByLabel('Session 1 start',{exact:true}).fill('2026-12-11T08:00');
   await page.getByLabel('Session 1 end',{exact:true}).fill('2026-12-11T09:00');
   await page.getByRole('button',{name:'Create course',exact:true}).last().click();
   await page.getByRole('heading',{name:'Browser course',exact:true}).waitFor();
   await page.reload();await page.getByRole('heading',{name:'Browser course',exact:true}).waitFor();
   checks.push('course create and reload persistence through real UI/API');
  }
  await page.close();
 }
 console.log(JSON.stringify(checks));
}finally{await browser.close();}
