import {fireEvent,render,screen,waitFor} from '@testing-library/react';
import {gatewayClient} from '../../api';
import {BusyScheduleEditor,BusySchedulePanel} from './BusyScheduleEditor';
const busy={id:'busy-1',label:'Work',startAtUtc:'2026-12-01T02:00:00Z',endAtUtc:'2026-12-01T03:00:00Z',repeatWeeks:3};
beforeEach(()=>{vi.spyOn(gatewayClient,'listBusyTimes').mockResolvedValue([]);});
afterEach(()=>vi.restoreAllMocks());
function fill(){fireEvent.change(screen.getByLabelText('Busy time label'),{target:{value:'Work'}});fireEvent.change(screen.getByLabelText('Starts (Vietnam time)'),{target:{value:'2026-12-01T09:00'}});fireEvent.change(screen.getByLabelText('Ends (Vietnam time)'),{target:{value:'2026-12-01T10:00'}});fireEvent.change(screen.getByLabelText('Weekly occurrences'),{target:{value:'3'}});}
it('creates Vietnam local times as UTC and shows the saved row',async()=>{
 const save=vi.spyOn(gatewayClient,'saveBusyTime').mockResolvedValue(busy);const changed=vi.fn();render(<BusyScheduleEditor onChanged={changed}/>);
 await screen.findByText('No busy times saved.');fill();fireEvent.click(screen.getByRole('button',{name:'Save busy time'}));
 await screen.findByRole('button',{name:'Edit Work'});expect(save).toHaveBeenCalledWith({label:'Work',startAtUtc:'2026-12-01T02:00:00.000Z',endAtUtc:'2026-12-01T03:00:00.000Z',repeatWeeks:3},undefined);expect(changed).toHaveBeenCalledOnce();
});
it('edits and deletes a saved busy time',async()=>{
 vi.spyOn(gatewayClient,'listBusyTimes').mockResolvedValue([busy]);const save=vi.spyOn(gatewayClient,'saveBusyTime').mockResolvedValue({...busy,label:'School'});const remove=vi.spyOn(gatewayClient,'deleteBusyTime').mockResolvedValue(undefined);render(<BusyScheduleEditor/>);
 fireEvent.click(await screen.findByRole('button',{name:'Edit Work'}));expect(screen.getByLabelText('Starts (Vietnam time)')).toHaveValue('2026-12-01T09:00');fireEvent.change(screen.getByLabelText('Busy time label'),{target:{value:'School'}});fireEvent.click(screen.getByRole('button',{name:'Save busy time'}));
 await screen.findByRole('button',{name:'Edit School'});expect(save).toHaveBeenCalledWith(expect.objectContaining({label:'School'}),'busy-1');fireEvent.click(screen.getByRole('button',{name:'Delete School'}));await screen.findByText('No busy times saved.');expect(remove).toHaveBeenCalledWith('busy-1');
});
it('rejects an end before the start without persisting',async()=>{
 const save=vi.spyOn(gatewayClient,'saveBusyTime');render(<BusyScheduleEditor/>);await screen.findByText('No busy times saved.');fill();fireEvent.change(screen.getByLabelText('Ends (Vietnam time)'),{target:{value:'2026-12-01T08:00'}});fireEvent.click(screen.getByRole('button',{name:'Save busy time'}));expect(await screen.findByRole('alert')).toHaveTextContent('after');expect(save).not.toHaveBeenCalled();
});
it('preserves the form after a save failure and allows retry',async()=>{
 vi.spyOn(gatewayClient,'saveBusyTime').mockRejectedValueOnce(new Error('Unable to save')).mockResolvedValueOnce(busy);render(<BusyScheduleEditor/>);await screen.findByText('No busy times saved.');fill();fireEvent.click(screen.getByRole('button',{name:'Save busy time'}));expect(await screen.findByRole('alert')).toHaveTextContent('Unable to save');expect(screen.getByLabelText('Busy time label')).toHaveValue('Work');await waitFor(()=>expect(screen.getByRole('button',{name:'Save busy time'})).toBeEnabled());fireEvent.click(screen.getByRole('button',{name:'Save busy time'}));await screen.findByRole('button',{name:'Edit Work'});
});

it('keeps the dashboard form collapsed until requested and allows closing it',async()=>{
 render(<BusySchedulePanel/>);
 expect(screen.queryByLabelText('Busy time label')).not.toBeInTheDocument();
 const toggle=screen.getByRole('button',{name:'Personal busy times'});
 expect(toggle).toHaveAttribute('aria-expanded','false');
 fireEvent.click(toggle);
 await screen.findByLabelText('Busy time label');
 expect(toggle).toHaveAttribute('aria-expanded','true');
 fireEvent.click(toggle);
 expect(screen.queryByLabelText('Busy time label')).not.toBeInTheDocument();
});
