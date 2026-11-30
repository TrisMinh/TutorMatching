import type {Course} from '../../api';
import {calendarWeek,calendarDay} from './CourseCalendar';

const historicalCourse:Course={id:'old',title:'Past course',tutorId:'tutor',instructor:'Tutor',image:'',category:'Workshop',description:'',capacity:1,enrolled:1,sessions:[{id:'session',startAtUtc:'2025-01-01T03:00:00Z',endAtUtc:'2025-01-01T04:00:00Z'}]};
beforeEach(()=>{vi.useFakeTimers();vi.setSystemTime(new Date('2026-11-29T18:00:00Z'));});
afterEach(()=>vi.useRealTimers());

it('opens the current local week even when enrolled courses have old sessions',()=>{
 expect(calendarWeek([historicalCourse],0).toISOString()).toBe('2026-11-29T17:00:00.000Z');
});
it('keeps the visible week stable when historical courses finish loading',()=>{
 expect(+calendarWeek([],0)).toBe(+calendarWeek([historicalCourse],0));
});
it('uses the selected timezone at the Sunday to Monday boundary',()=>{
 expect(calendarWeek([historicalCourse],0,'UTC').toISOString()).toBe('2026-11-23T00:00:00.000Z');
});
it('supports previous/next navigation and date jumps relative to the current week',()=>{
 expect(calendarWeek([historicalCourse],-1).toISOString()).toBe('2026-11-22T17:00:00.000Z');
 expect(calendarWeek([historicalCourse],1).toISOString()).toBe('2026-12-06T17:00:00.000Z');
 const offset=Math.floor((+calendarDay('2025-01-01')-+calendarWeek([historicalCourse],0))/(7*86400000));
 expect(calendarWeek([historicalCourse],offset).toISOString()).toBe('2024-12-29T17:00:00.000Z');
});
