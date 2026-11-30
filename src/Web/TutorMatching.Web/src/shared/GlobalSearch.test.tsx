import {fireEvent, render, screen} from '@testing-library/react';
import {MemoryRouter} from 'react-router-dom';
import {gatewayClient} from '../api';
import {GlobalSearch} from './GlobalSearch';

beforeEach(()=>{
 vi.spyOn(gatewayClient,'listCourses').mockResolvedValue([]);
 vi.spyOn(gatewayClient,'listSubjects').mockResolvedValue([]);
 vi.spyOn(gatewayClient,'listBookings').mockResolvedValue([]);
});
afterEach(()=>vi.restoreAllMocks());

it('finds a tutor beyond the first 100 profiles through server search',async()=>{
 const profiles=Array.from({length:101},(_,index)=>({id:String(index),displayName:index===100?'Zelda Nguyen':`Tutor ${index}`,bio:'',experienceYears:1,subjects:[],availability:[]}));
 vi.spyOn(gatewayClient,'searchTutors').mockImplementation(async(_subject,page=1,pageSize=20,query)=>{
  const matches=profiles.filter(t=>!query||t.displayName.includes(query));
  return {items:matches.slice((page-1)*pageSize,page*pageSize),page,pageSize,total:matches.length};
 });
 render(<MemoryRouter><GlobalSearch mode="student"/></MemoryRouter>);
 fireEvent.change(screen.getByRole('combobox'),{target:{value:'  Zelda  '}});
 expect(await screen.findByRole('option',{name:/Zelda Nguyen/})).toBeInTheDocument();
});

it('keeps tutor matches returned for a biography keyword',async()=>{
 const profile={id:'bio-match',displayName:'Mai Tran',bio:'Olympiad coach',experienceYears:4,subjects:[],availability:[]};
 vi.spyOn(gatewayClient,'searchTutors').mockImplementation(async(_subject,page=1,pageSize=20,query)=>({items:query==='Olympiad'?[profile]:[],page,pageSize,total:query==='Olympiad'?1:0}));
 render(<MemoryRouter><GlobalSearch mode="student"/></MemoryRouter>);
 fireEvent.change(screen.getByRole('combobox'),{target:{value:'Olympiad'}});
 expect(await screen.findByRole('option',{name:/Mai Tran/})).toBeInTheDocument();
});
