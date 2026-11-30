import {useCallback,useEffect,useId,useState,type FormEvent} from 'react';
import {gatewayClient,type BusyTime} from '../../api';
import {Button} from '../../design-system/Button';
import './BusyScheduleEditor.css';

const blank={label:'',start:'',end:'',weeks:'1'};
const localInput=(utc:string)=>new Date(+new Date(utc)+7*3600000).toISOString().slice(0,16);
const displayDate=(utc:string)=>new Date(utc).toLocaleString('en-GB',{timeZone:'Asia/Ho_Chi_Minh',day:'numeric',month:'short',year:'numeric',hour:'2-digit',minute:'2-digit'});
// Form thêm/sửa/xóa lịch bận, kiểm tra ngày giờ và số tuần lặp trước khi gọi API.
export function BusyScheduleEditor({onChanged}:{onChanged?:()=>void}){
 const [items,setItems]=useState<BusyTime[]>([]);
 const [form,setForm]=useState(blank);
 const [editing,setEditing]=useState<string>();
 const [loading,setLoading]=useState(true);
 const [loaded,setLoaded]=useState(false);
 const [pending,setPending]=useState('');
 const [error,setError]=useState('');
 const [message,setMessage]=useState('');
 const load=useCallback(async()=>{setLoading(true);setError('');try{setItems(await gatewayClient.listBusyTimes());setLoaded(true);}catch(e){setError(e instanceof Error?e.message:'Unable to load busy times.');}finally{setLoading(false);}},[]);
 useEffect(()=>{void load();},[load]);
 function reset(){setEditing(undefined);setForm(blank);setError('');}
 async function save(event:FormEvent){
  event.preventDefault();if(pending||!loaded)return;
  setError('');setMessage('');
  const label=form.label.trim(),weeks=Number(form.weeks);
  const start=new Date(form.start+'+07:00'),end=new Date(form.end+'+07:00');
  if(!label||label.length>120){setError('Enter a label of 1–120 characters.');return;}
  if(!Number.isFinite(+start)||!Number.isFinite(+end)||[form.start,form.end].some(value=>Number(value.slice(0,4))<2000||Number(value.slice(0,4))>2098)){setError('Choose valid dates between 2000 and 2098.');return;}
  if(+end<=+start||+end-+start>7*86400000){setError('The end must be after the start and within 7 days.');return;}
  if(!Number.isInteger(weeks)||weeks<1||weeks>52){setError('Choose 1–52 weekly occurrences.');return;}
  setPending('save');
  try{const saved=await gatewayClient.saveBusyTime({label,startAtUtc:start.toISOString(),endAtUtc:end.toISOString(),repeatWeeks:weeks},editing);setItems(current=>editing?current.map(item=>item.id===editing?saved:item):[...current,saved]);reset();setMessage('Busy time saved.');onChanged?.();}catch(e){setError(e instanceof Error?e.message:'Unable to save busy time.');}finally{setPending('');}
 }
 async function remove(item:BusyTime){
  if(pending)return;setPending(item.id);setError('');setMessage('');
  try{await gatewayClient.deleteBusyTime(item.id);setItems(current=>current.filter(row=>row.id!==item.id));if(editing===item.id)reset();setMessage('Busy time deleted.');onChanged?.();}catch(e){setError(e instanceof Error?e.message:'Unable to delete busy time.');}finally{setPending('');}
 }
 return <section className="busy-schedule-editor" aria-label="My busy times" aria-busy={loading||Boolean(pending)}>
  <div className="busy-intro"><p>Keep your lesson suggestions in sync with school, work and everyday plans.</p><span>Vietnam · GMT+07</span></div>
  {loading?<p role="status">Loading busy times…</p>:null}
  {error?<p role="alert">{error}</p>:null}
  {!loading&&!loaded?<Button variant="secondary" onClick={()=>void load()}>Retry loading busy times</Button>:null}
  {message?<p role="status">{message}</p>:null}
  {loaded&&<>
   <div className="busy-compose"><form onSubmit={save} noValidate>
    <div className="busy-form-heading"><span className="busy-section-icon" aria-hidden="true">＋</span><div><h3>{editing?'Edit unavailable time':'Add unavailable time'}</h3><p>Choose when you cannot take a lesson.</p></div></div>
    <fieldset disabled={Boolean(pending)}>
     <label className="busy-schedule-wide">Busy time label<input placeholder="e.g. University classes" value={form.label} maxLength={120} required onChange={e=>setForm({...form,label:e.target.value})}/></label>
     <label>Starts (Vietnam time)<input type="datetime-local" min="2000-01-01T00:00" max="2098-12-31T23:59" required value={form.start} onChange={e=>setForm({...form,start:e.target.value})}/></label>
     <label>Ends (Vietnam time)<input type="datetime-local" min="2000-01-01T00:00" max="2098-12-31T23:59" required value={form.end} onChange={e=>setForm({...form,end:e.target.value})}/></label>
     <label className="busy-schedule-wide busy-repeat">Weekly occurrences<input type="number" min={1} max={52} step={1} required value={form.weeks} onChange={e=>setForm({...form,weeks:e.target.value})}/></label>
    </fieldset>
    <p className="busy-schedule-hint">1 = one time. Choose 2–52 to repeat on the same day each week.</p>
    <div className="busy-schedule-actions"><Button type="submit" disabled={Boolean(pending)}>{pending==='save'?'Saving…':'Save busy time'}</Button>{editing&&<Button variant="secondary" disabled={Boolean(pending)} onClick={reset}>Cancel edit</Button>}</div>
   </form>
   <aside className="busy-preview" aria-label="Busy time preview">
    <span className="busy-preview-eyebrow">ON YOUR SCHEDULE</span>
    <div className="busy-preview-event"><span className="busy-preview-dot"/><div><strong>{form.label.trim()||'Your unavailable time'}</strong><p>{form.start&&Number.isFinite(+new Date(form.start+'+07:00'))?displayDate(new Date(form.start+'+07:00').toISOString()):'Choose a start date & time'}</p><p>{form.end&&Number.isFinite(+new Date(form.end+'+07:00'))?'Until '+displayDate(new Date(form.end+'+07:00').toISOString()):'Choose when you are free again'}</p><span className="busy-repeat-badge">{Number(form.weeks)>1?`Every week · ${form.weeks} times`:'One-time commitment'}</span></div></div>
    <div className="busy-preview-explanation"><svg width="18" height="18" viewBox="0 0 24 24" fill="none" aria-hidden="true"><path d="M12 3 4 6v6c0 5 8 9 8 9s8-4 8-9V6l-8-3Z" stroke="currentColor" strokeWidth="1.5"/><path d="m8 12 3 3 5-6" stroke="currentColor" strokeWidth="1.5"/></svg><p>New lesson suggestions will avoid this time. Your existing bookings stay unchanged.</p></div>
   </aside></div>
   <div className="busy-saved-heading"><h3>Saved unavailable times</h3><span>{items.length}</span></div>
   {!items.length?<p className="busy-empty">No busy times saved.</p>:<ul className="busy-schedule-list">{items.map(item=><li key={item.id}><div><strong>{item.label}</strong><span>{displayDate(item.startAtUtc)} – {displayDate(item.endAtUtc)}</span><small>{item.repeatWeeks===1?'Once':`Weekly · ${item.repeatWeeks} occurrences`}</small></div><div className="busy-schedule-actions"><Button variant="secondary" disabled={Boolean(pending)} aria-label={`Edit ${item.label}`} onClick={()=>{setEditing(item.id);setForm({label:item.label,start:localInput(item.startAtUtc),end:localInput(item.endAtUtc),weeks:String(item.repeatWeeks)});setError('');setMessage('');}}>Edit</Button><Button variant="secondary" disabled={Boolean(pending)} aria-label={`Delete ${item.label}`} onClick={()=>void remove(item)}>{pending===item.id?'Deleting…':'Delete'}</Button></div></li>)}</ul>}

  </>}
 </section>;
}

// Tải danh sách lịch bận rồi nối editor với thao tác tải lại dữ liệu.
export function BusySchedulePanel(){
 const [open,setOpen]=useState(false);const id=useId();
 return <section className="busy-schedule-panel">
  <button className="busy-schedule-toggle" type="button" aria-label="Personal busy times" aria-expanded={open} aria-controls={id} onClick={()=>setOpen(value=>!value)}>
   <span className="busy-toggle-copy"><span className="busy-toggle-icon" aria-hidden="true"><svg width="21" height="21" viewBox="0 0 24 24" fill="none"><rect x="4" y="5" width="16" height="16" rx="3" stroke="currentColor" strokeWidth="1.6"/><path d="M8 3v4m8-4v4M4 10h16m-11 5h6" stroke="currentColor" strokeWidth="1.6" strokeLinecap="round"/></svg></span><span><strong>Personal busy times</strong><small>Plan around your everyday commitments</small></span></span>
   <svg width="18" height="18" viewBox="0 0 20 20" fill="none" aria-hidden="true"><path d={open?'m5 12 5-5 5 5':'m5 8 5 5 5-5'} stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round"/></svg>
  </button>
  <div id={id} hidden={!open}>{open&&<BusyScheduleEditor/>}</div>
 </section>;
}
