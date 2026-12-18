// Form tạo/sửa khóa học và các buổi học; chuyển dữ liệu form thành request lưu khóa.

import {useRef,useState,type FormEvent} from 'react';
import {gatewayClient,type Course} from '../api';
import {Button} from '../design-system/Button';
import './course-editor.css';
const localTime=(utc:string)=>new Date(Date.parse(utc)+7*60*60*1000).toISOString().slice(0,16);
export function CourseEditor({course,onSaved,onCancel}:{course?:Course;onSaved:(id:string)=>Promise<unknown>|void;onCancel:()=>void}) {
 const [id]=useState(()=>course?.id??crypto.randomUUID());
 const [title,setTitle]=useState(course?.title??'');
 const [category,setCategory]=useState(course?.category??'');
 const [description,setDescription]=useState(course?.description??'');
 const [image,setImage]=useState(course?.image??'');
 const [capacity,setCapacity]=useState(String(course?.capacity??10));
 const [sessions,setSessions]=useState(()=>course?.sessions.map(s=>({start:localTime(s.startAtUtc),end:localTime(s.endAtUtc)}))??[{start:'',end:''}]);
 const [saving,setSaving]=useState(false),[error,setError]=useState('');
 const errorRef=useRef<HTMLDivElement>(null);
 const locked=!!course?.enrolled;
 function changeSession(index:number,key:'start'|'end',value:string){setSessions(rows=>rows.map((s,i)=>i===index?{...s,[key]:value}:s));}
 async function submit(event:FormEvent){
  event.preventDefault();if(saving)return;setError('');
  try{
   if(!title.trim()||title.trim().length>160)throw new Error('Enter a course title of up to 160 characters.');
   if(!Number.isInteger(Number(capacity))||Number(capacity)<Math.max(1,course?.enrolled??0))throw new Error('Capacity must be a whole number and cannot be below current enrollment.');
   const times=sessions.map(s=>({startAtUtc:new Date(s.start+'+07:00').toISOString(),endAtUtc:new Date(s.end+'+07:00').toISOString()}));
   if(!times.length)throw new Error('Add at least one session.');
   for(const [index,session] of times.entries()){
    if(Date.parse(session.endAtUtc)<=Date.parse(session.startAtUtc))throw new Error(`Session ${index+1}: End time must be after start time.`);
    if(Date.parse(session.startAtUtc)<=Date.now())throw new Error(`Session ${index+1}: Start time must be in the future.`);
   }
   const ordered=[...times].sort((a,b)=>a.startAtUtc.localeCompare(b.startAtUtc));
   if(ordered.some((s,i)=>i>0&&s.startAtUtc<ordered[i-1].endAtUtc))throw new Error('Session times must not overlap.');
   setSaving(true);
   await gatewayClient.saveCourse(id,{title:title.trim(),category:category.trim(),description:description.trim(),image:image.trim(),capacity:Number(capacity),sessions:locked&&course?course.sessions.map(({startAtUtc,endAtUtc})=>({startAtUtc,endAtUtc})):times,version:course?.version});
   window.dispatchEvent(new Event('courses-changed'));
   await onSaved(id);
  }catch(reason){setError(reason instanceof RangeError?'Enter a valid start and end for every session.':reason instanceof Error?reason.message:'Unable to save the course. Please try again.');requestAnimationFrame(()=>errorRef.current?.focus());}finally{setSaving(false);}
 }
 return <section className="student-card course-editor" aria-labelledby="course-editor-title"><h2 id="course-editor-title">{course?'Edit course':'Create a course'}</h2><p>Set the details students will see and the times you will teach.</p>
 <form onSubmit={submit}>
 <fieldset disabled={saving}><legend className="sr-only">Course details</legend>
 <label>Course title<input required maxLength={160} value={title} onChange={e=>setTitle(e.target.value)}/></label>
 <div className="course-editor-row"><label>Category<input maxLength={160} value={category} onChange={e=>setCategory(e.target.value)}/></label><label>Capacity<input type="number" required min={Math.max(1,course?.enrolled??0)} step="1" value={capacity} onChange={e=>setCapacity(e.target.value)}/></label></div>
 <label>Description<textarea rows={4} value={description} onChange={e=>setDescription(e.target.value)}/></label>
 <label>Course image URL (optional)<input type="url" value={image} onChange={e=>setImage(e.target.value)}/></label>
 <h3>Session schedule</h3><p id="course-timezone">All times are in GMT+7 (Vietnam time).</p>
 {locked&&<p>Students are enrolled, so session times cannot be changed. You can still edit course details and capacity.</p>}
 {sessions.map((s,index)=><fieldset className="course-editor-session" key={index} disabled={locked}><legend>Session {index+1}</legend><div className="course-editor-row"><label>Session {index+1} start<input type="datetime-local" required aria-describedby="course-timezone" value={s.start} onChange={e=>changeSession(index,'start',e.target.value)}/></label><label>Session {index+1} end<input type="datetime-local" required aria-describedby="course-timezone" value={s.end} onChange={e=>changeSession(index,'end',e.target.value)}/></label></div>{sessions.length>1&&<Button variant="secondary" onClick={()=>setSessions(rows=>rows.filter((_,i)=>i!==index))}>Remove session {index+1}</Button>}</fieldset>)}
 {!locked&&<Button variant="secondary" onClick={()=>setSessions(rows=>[...rows,{start:'',end:''}])}>Add session</Button>}
 </fieldset><div className="course-editor-actions"><Button type="submit" disabled={saving}>{saving?'Saving…':course?'Save changes':'Create course'}</Button><Button variant="secondary" disabled={saving} onClick={onCancel}>Cancel</Button></div>
 {error&&<div ref={errorRef} tabIndex={-1} role="alert" className="course-editor-error">{error}</div>}
 </form></section>;
}
