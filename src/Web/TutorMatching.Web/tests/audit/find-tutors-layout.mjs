import {chromium} from '@playwright/test';
import {mkdirSync} from 'node:fs';
const base=process.env.UI_AUDIT_BASE_URL??'http://127.0.0.1:5290';
const login=await fetch('http://localhost:3000/api/v1/auth/login',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({email:'student01@demo.tutormatching.test',password:'TutorDemo!2026'})});
if(!login.ok)throw Error('Login failed');const session={...await login.json(),role:'Student'};
mkdirSync('.logs/layout',{recursive:true});
const browser=await chromium.launch({channel:'chrome',headless:true});
try{for(const width of [1920,1280,768,390,320]){
 const page=await browser.newPage({viewport:{width,height:1000}});
 await page.addInitScript(s=>localStorage.setItem('tutormatching.auth.session',JSON.stringify(s)),session);
 await page.goto(base+'/student/find-tutors',{waitUntil:'networkidle'});
 const failures=await page.evaluate(()=>{
  const issues=[];if(document.documentElement.scrollWidth>innerWidth+2)issues.push('page overflow');
  for(const el of document.querySelectorAll('.tutor-search-toolbar .tm-select>span')){
   if(el.clientWidth<el.scrollWidth-1||el.clientHeight<el.scrollHeight-1)issues.push('clipped select '+el.textContent);
  }
  const help=document.querySelector('.tutor-filter-help')?.getBoundingClientRect();
  if(!help)issues.push('missing help row');
  else for(const el of document.querySelectorAll('.tutor-search-toolbar button,.tutor-search-toolbar input')){const r=el.getBoundingClientRect();if(r.bottom>help.top+1)issues.push('control overlaps help');}
  return issues;
 });
 await page.getByRole('button',{name:'Search',exact:true}).waitFor({state:'visible'});
 for(const select of await page.locator('.tutor-search-toolbar .tm-select').all()){
  await select.click();const menu=page.getByRole('listbox');await menu.waitFor();
  const r=await menu.boundingBox();if(!r||r.x<0||r.x+r.width>width+1)throw Error('Select menu outside viewport '+width);
  await select.press('Escape');
 }
 await page.screenshot({path:'.logs/layout/find-'+width+'.png',fullPage:true});
 if(failures.length)throw Error(width+': '+failures.join(', '));
 await page.goto(base+'/student/dashboard',{waitUntil:'networkidle'});
 const today=await page.getByRole('button',{name:'Today',exact:true}).boundingBox();
 if(!today||today.height<40)throw Error('Today button is squeezed');
 const zone=page.getByRole('combobox',{name:'Schedule timezone'});await zone.click();
 const menu=await page.getByRole('listbox').boundingBox();if(!menu||menu.x+menu.width>width+1)throw Error('Timezone menu overflows');await zone.press('Escape');
 if(width<1200){const calendar=await page.locator('.course-calendar-frame').evaluate(el=>({scroll:el.scrollWidth,width:el.clientWidth}));if(calendar.scroll<=calendar.width)throw Error('Week columns are squeezed');}
 console.log(width,'filters, dropdown edges, Today and calendar checked');await page.close();
}}finally{await browser.close();}
