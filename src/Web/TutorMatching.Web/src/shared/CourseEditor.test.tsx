import {render,screen,fireEvent,waitFor} from '@testing-library/react';
import {expect,it,vi} from 'vitest';
import {CourseEditor} from './CourseEditor';
import {gatewayClient} from '../api';
vi.mock('../api',()=>({gatewayClient:{saveCourse:vi.fn()}}));
it('creates a course with GMT+7 times and retains failed edits',async()=>{
 vi.mocked(gatewayClient.saveCourse).mockRejectedValueOnce(new Error('Instructor already teaches at this time.'));
 const saved=vi.fn();render(<CourseEditor onSaved={saved} onCancel={()=>{}}/>);
 fireEvent.change(screen.getByLabelText('Course title'),{target:{value:'Algebra'}});
 fireEvent.change(screen.getByLabelText('Session 1 start'),{target:{value:'2099-01-02T10:00'}});
 fireEvent.change(screen.getByLabelText('Session 1 end'),{target:{value:'2099-01-02T11:00'}});
 fireEvent.click(screen.getByRole('button',{name:'Create course'}));
 expect(await screen.findByRole('alert')).toHaveTextContent('Instructor already teaches');
 expect(screen.getByLabelText('Course title')).toHaveValue('Algebra');
 fireEvent.click(screen.getByRole('button',{name:'Create course'}));
 await waitFor(()=>expect(saved).toHaveBeenCalled());
 expect(vi.mocked(gatewayClient.saveCourse).mock.calls[0][1].sessions[0].startAtUtc).toBe('2099-01-02T03:00:00.000Z');
});
it('locks schedule changes for enrolled courses and sends version',async()=>{
 const course={id:'math',title:'Math',image:'',description:'',category:'',instructor:'Tutor',tutorId:'t',capacity:10,enrolled:2,version:4,sessions:[{id:'s',startAtUtc:'2099-01-02T03:00:00Z',endAtUtc:'2099-01-02T04:00:00Z'}]};
 render(<CourseEditor course={course} onSaved={vi.fn()} onCancel={()=>{}}/>);
 expect(screen.getByLabelText('Session 1 start')).toBeDisabled();
 fireEvent.click(screen.getByRole('button',{name:'Save changes'}));
 await waitFor(()=>expect(gatewayClient.saveCourse).toHaveBeenCalledWith('math',expect.objectContaining({version:4})));
});
