import {chromium} from '@playwright/test';
import {mkdirSync} from 'node:fs';
const base='http://localhost:3000';const r=await fetch(base+'/api/v1/auth/login',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({email:'student01@demo.tutormatching.test',password:'TutorDemo!2026'})});if(!r.ok)throw Error('login');const session={...await r.json(),role:'Student'};
mkdirSync('.logs/busy-panel',{recursive:true});const browser=await chromium.launch({channel:'chrome',headless:true});
try{for(const width of [1440,390]){
 const page=await browser.newPage({viewport:{width,height:1000}});await page.addInitScript(s=>localStorage.setItem('tutormatching.auth.session',JSON.stringify(s)),session);await page.goto(base+'/student/dashboard',{waitUntil:'networkidle'});
 const toggle=page.getByRole('button',{name:'Personal busy times',exact:true});await toggle.waitFor();
 if(await page.getByLabel('Busy time label',{exact:true}).count())throw Error('form initially visible');
 const calendar=await page.locator('.course-calendar-frame').boundingBox(),panel=await toggle.boundingBox();if(!calendar||!panel||panel.y<calendar.y+calendar.height)throw Error('panel interrupts calendar');
 await toggle.scrollIntoViewIfNeeded();await page.screenshot({path:'.logs/busy-panel/closed-'+width+'.png'});
 await toggle.click();await page.getByLabel('Busy time label',{exact:true}).waitFor();
 const start=page.getByLabel('Starts (Vietnam time)',{exact:true}),end=page.getByLabel('Ends (Vietnam time)',{exact:true});await start.fill('2026-12-10T09:00');await end.fill('2026-12-10T10:00');
 if(await start.inputValue()!=='2026-12-10T09:00'||await end.inputValue()!=='2026-12-10T10:00')throw Error('date input');
 await page.locator('.busy-schedule-panel').screenshot({path:'.logs/busy-panel/open-'+width+'.png'});
 if(await page.evaluate(()=>document.documentElement.scrollWidth>innerWidth+2))throw Error('overflow');
 await toggle.click();if(await page.getByLabel('Busy time label',{exact:true}).count())throw Error('form not closed');
 console.log(width,'collapsed by default, below calendar, dates editable, open/close works');await page.close();
}}finally{await browser.close();}
