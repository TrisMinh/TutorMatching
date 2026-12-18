import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import { gatewayClient } from '../../api';
import { App } from '../../app/App';


const subject = {id:'11111111-1111-4111-8111-111111111111',code:'MATH',name:'Mathematics'};
const tutor = {id:'22222222-2222-4222-8222-222222222222',displayName:'Nguyen Minh Anh',bio:'Persisted tutor bio',experienceYears:5,subjects:[{subjectId:subject.id,proficiencyLevel:2}],availability:[]};
beforeEach(()=>{
 vi.spyOn(gatewayClient,'getStudentProfile').mockResolvedValue({id:'student',userId:'user',displayName:'Test Student',educationLevel:2,learningGoal:'Practice',timezone:'Asia/Ho_Chi_Minh',status:'Active',version:1,interests:[]});
 vi.spyOn(gatewayClient,'listSubjects').mockResolvedValue([subject,{id:'english',code:'ENGLISH',name:'English'}]);
 vi.spyOn(gatewayClient,'listBookings').mockResolvedValue([]);
 vi.spyOn(gatewayClient,'listCourses').mockResolvedValue([]);
 vi.spyOn(gatewayClient,'listMyCourses').mockResolvedValue([]);
 vi.spyOn(gatewayClient,'listPersonalSchedule').mockResolvedValue([]);
 vi.spyOn(gatewayClient,'getTutor').mockResolvedValue(tutor);
 vi.spyOn(gatewayClient,'searchTutors').mockResolvedValue({items:[tutor,{...tutor,id:'33333333-3333-4333-8333-333333333333',displayName:'Tran Thu Ha',subjects:[{subjectId:'english',proficiencyLevel:2}]}],page:1,pageSize:100,total:2});
});
afterEach(()=>vi.restoreAllMocks());

function renderAt(path: string) {
  window.sessionStorage.setItem('tutormatching.auth.session', JSON.stringify({ accessToken: 'test', refreshToken: 'test', role: 'Student' }));
  return render(
    <MemoryRouter initialEntries={[path]}>
      <App />
    </MemoryRouter>,
  );
}

describe('student routes from Figma', () => {
  describe('releasing a held lesson', () => {
    const key = 'tutormatching.booking.hold';
    beforeEach(() => {
      sessionStorage.setItem(key, JSON.stringify({
        holdId:'hold-1', holdToken:'test-token', tutorId:tutor.id, tutorName:tutor.displayName,
        subjectName:subject.name, expiresAtUtc:new Date(Date.now()+300000).toISOString(),
        startAtUtc:'2030-01-01T02:00:00Z', endAtUtc:'2030-01-01T03:00:00Z',
      }));
    });
    afterEach(() => {
      sessionStorage.removeItem(key);
      sessionStorage.removeItem('tutormatching.booking.holds:session');
    });
    it('finds multiple holds, releases one and reviews the remaining tutor', async () => {
      const first = JSON.parse(sessionStorage.getItem(key)!);
      sessionStorage.setItem('tutormatching.booking.holds:session', JSON.stringify([
        first, {...first, holdId:'hold-2',holdToken:'second-token',tutorName:'Second Tutor'},
        {...first, holdId:'expired',expiresAtUtc:new Date(0).toISOString()},
      ]));
      const release = vi.spyOn(gatewayClient,'releaseBookingHold').mockResolvedValue(undefined);
      renderAt('/student/find-tutors');
      const trigger = await screen.findByRole('button',{name:'Held slots (2)'});
      // jsdom does not implement the native dialog methods.
      const dialog = document.querySelector<HTMLDialogElement>('dialog.held-slots')!;
      dialog.showModal = () => { dialog.open = true; };
      dialog.close = () => { dialog.open = false; };
      expect(trigger.closest('.tutor-filter-help')).toHaveTextContent('Browsing profiles only');
      expect(screen.queryByRole('dialog',{name:'Held slots'})).not.toBeInTheDocument();
      await userEvent.click(trigger);
      expect(screen.getByRole('dialog',{name:'Held slots'})).toBeVisible();
      await userEvent.click(screen.getByRole('button',{name:'Close held slots'}));
      expect(screen.queryByRole('dialog',{name:'Held slots'})).not.toBeInTheDocument();
      await userEvent.click(trigger);
      await userEvent.click(screen.getAllByRole('button',{name:'Cancel hold'})[0]);
      expect(release).toHaveBeenCalledWith({holdId:'hold-1',holdToken:'test-token'});
      expect(await screen.findByText('Held slots (1)')).toBeInTheDocument();
      await userEvent.click(screen.getByRole('button',{name:'Review booking'}));
      expect(await screen.findByText('Second Tutor')).toBeInTheDocument();
    });
    it.each([['Release slot and change tutor','Find the right tutor'], ['Cancel hold','My bookings']])('releases before navigating via %s', async (button, heading) => {
      const release = vi.spyOn(gatewayClient,'releaseBookingHold').mockResolvedValue(undefined);
      renderAt('/student/book/review');
      await userEvent.click(await screen.findByRole('button',{name:button}));
      expect(release).toHaveBeenCalledWith({holdId:'hold-1',holdToken:'test-token'});
      expect(sessionStorage.getItem(key)).toBeNull();
      expect(await screen.findByRole('heading',{name:heading})).toBeInTheDocument();
    });
    it('keeps the hold available for retry on failure', async () => {
      vi.spyOn(gatewayClient,'releaseBookingHold').mockRejectedValue(new Error('offline'));
      renderAt('/student/book/review');
      await userEvent.click(await screen.findByRole('button',{name:'Cancel hold'}));
      expect(await screen.findByText(/Could not release/)).toBeInTheDocument();
      expect(sessionStorage.getItem(key)).not.toBeNull();
      expect(screen.getByRole('button',{name:'Confirm booking'})).toBeEnabled();
    });
  });
  it.each([
    ['/student/dashboard', 'Welcome, Test Student'],
    ['/student/complete-profile', 'Your learning profile'],
    ['/student/find-tutors', 'Find the right tutor'],
    ['/student/tutors/22222222-2222-4222-8222-222222222222', 'Tutor profile'],
    ['/student/book/select-schedule', 'Book a lesson'],
    ['/student/book/review', 'Review your booking'],
    ['/student/book/confirmed', 'Booking confirmed'],
    ['/student/bookings', 'My bookings'],
    ['/student/bookings/44444444-4444-4444-8444-444444444444', 'Booking details'],
    ['/student/notifications', 'Notifications'],
    ['/student/profile', 'My profile'],
    ['/student/settings', 'Settings'],
  ])('renders %s with heading %s', async (path, heading) => {
    renderAt(path);
    expect(await screen.findByRole('heading', { name: heading }, {timeout: 3500})).toBeInTheDocument();
  });

  it('renders the composed Gateway schedule with the tutor name',async()=>{
    const start=new Date(); start.setUTCSeconds(0,0);
    vi.spyOn(gatewayClient,'listPersonalSchedule').mockResolvedValue([{
      id:'booking:44444444-4444-4444-8444-444444444444',title:'Composed mathematics lesson',tutorId:tutor.id,
      instructor:'Current tutor name',image:'/assets/figma/default-avatar.svg',category:'Booking',description:'',capacity:1,enrolled:1,
      sessions:[{id:'session',startAtUtc:start.toISOString(),endAtUtc:new Date(+start+3600000).toISOString()}]
    }]);
    renderAt('/student/dashboard');
    expect(await screen.findByRole('button',{name:/Composed mathematics lesson, Current tutor name/})).toBeInTheDocument();
    expect(gatewayClient.listPersonalSchedule).toHaveBeenCalled();
  });

  it('filters tutors from the Figma search field', async () => {
    const user = userEvent.setup();
    renderAt('/student/find-tutors');

    await screen.findByPlaceholderText('Search by subject, tutor name, or keyword');
    await user.type(screen.getByPlaceholderText('Search by subject, tutor name, or keyword'), 'English');
    await user.click(screen.getByRole('button', { name: 'Search' }));

    expect(screen.getAllByText('Tran Thu Ha').length).toBeGreaterThan(0);
    expect(screen.queryByText('Nguyen Minh Anh')).not.toBeInTheDocument();
  });

  it('uses composed availability when the approved today filter is selected', async () => {
    const user = userEvent.setup();
    const subject = { id: '11111111-1111-1111-1111-111111111111', code: 'MATH', name: 'Mathematics' };
    vi.spyOn(gatewayClient, 'listSubjects').mockResolvedValue([subject]);
    vi.spyOn(gatewayClient, 'searchTutors').mockResolvedValue({ items: [], page: 1, pageSize: 100, total: 0 });
    const available = vi.spyOn(gatewayClient, 'searchAvailableTutors').mockResolvedValue({ items: [], page: 1, pageSize: 100, total: 0, generatedAtUtc: '2026-11-14T00:00:00Z', partial: false });
    renderAt('/student/find-tutors');

    await user.click(await screen.findByRole('combobox', {name:'Subject'}));
    await user.click(await screen.findByRole('option', {name:'Mathematics'}));
    await user.click(screen.getByRole('combobox', {name:'Availability'}));
    await user.click(screen.getByRole('option', {name:'Available today'}));

    await waitFor(() => expect(available).toHaveBeenCalledWith(expect.objectContaining({
      subjectId: subject.id,
      timezone: 'Asia/Ho_Chi_Minh',
    })));
    expect(screen.getByRole('combobox', { name: 'Availability' })).toHaveTextContent('Available today');
    vi.restoreAllMocks();
  });

  it('does not offer fake time slots when no tutor has been selected', async () => {
    renderAt('/student/book/select-schedule');
    expect(await screen.findByText('Select a tutor before booking a lesson.')).toBeInTheDocument();
    expect(screen.queryByRole('button', {name: '15:30'})).not.toBeInTheDocument();
    expect(screen.queryByRole('button', {name: 'Continue'})).not.toBeInTheDocument();
  });

  it('toggles an account preference accessibly', async () => {
    const user = userEvent.setup();
    vi.spyOn(gatewayClient,'getSettings').mockResolvedValue({emailReminders:true,inAppNotifications:true,enrollmentAlerts:true,profileVisible:true,cancellationNoticeHours:12,version:0});
    renderAt('/student/settings');
    const marketing = await screen.findByRole('switch', { name: 'Email reminders' });

    await waitFor(()=>expect(marketing).toBeEnabled());
    expect(marketing).toHaveAttribute('aria-checked', 'true');
    await user.click(marketing);
    expect(marketing).toHaveAttribute('aria-checked', 'false');
    vi.restoreAllMocks();
  });
  it('loads an existing learning profile without replacing saved fields or subjects', async () => {
    vi.spyOn(gatewayClient,'getStudentProfile').mockResolvedValue({id:'student',userId:'user',displayName:'Existing learner',educationLevel:'University',learningGoal:'Keep this learning goal',timezone:'Europe/London',status:'Active',version:3,interests:[{subjectId:subject.id,priority:1}]});
    renderAt('/student/complete-profile');
    await waitFor(()=>expect(screen.getByLabelText('Display name')).toHaveValue('Existing learner'));
    expect(screen.getByLabelText('Learning goal')).toHaveValue('Keep this learning goal');
    expect(screen.getByRole('combobox',{name:'School level'})).toHaveTextContent('University');
    expect(screen.getByRole('checkbox',{name:'Mathematics'})).toBeChecked();
  });

  it('saves the registration name without requiring a level, goal or subjects', async () => {
    const user=userEvent.setup();
    vi.spyOn(gatewayClient,'getStudentProfile').mockResolvedValue({id:'student',userId:'user',displayName:'Registered learner',educationLevel:'Unspecified',learningGoal:'',timezone:'Asia/Ho_Chi_Minh',status:'Active',version:1,interests:[]});
    vi.spyOn(gatewayClient,'listSubjects').mockRejectedValue(new Error('Temporarily unavailable'));
    const save=vi.spyOn(gatewayClient,'saveStudentProfile').mockResolvedValue({id:'student',userId:'user',displayName:'Registered learner',version:2});
    const interests=vi.spyOn(gatewayClient,'saveStudentInterests');
    renderAt('/student/complete-profile');
    await waitFor(()=>expect(screen.getByLabelText('Display name')).toHaveValue('Registered learner'));
    await user.click(screen.getByRole('button',{name:'Save changes'}));
    await waitFor(()=>expect(save).toHaveBeenCalledWith({displayName:'Registered learner',educationLevel:-1,learningGoal:'',timezone:'Asia/Ho_Chi_Minh'}));
    expect(interests).not.toHaveBeenCalled();
  });

  it('prevents saving when an existing profile could not be loaded', async () => {
    vi.spyOn(gatewayClient,'getStudentProfile').mockRejectedValue({status:503});
    const save=vi.spyOn(gatewayClient,'saveStudentProfile');
    renderAt('/student/complete-profile');
    expect(await screen.findByRole('button',{name:'Retry loading profile'})).toBeInTheDocument();
    expect(screen.getByRole('button',{name:'Save changes'})).toBeDisabled();
    expect(save).not.toHaveBeenCalled();
  });

});

describe('schedule-aware matching', () => {
 it('matches a schedule across all subjects and forwards the selected date', async () => {
  const user=userEvent.setup();
  const search=vi.spyOn(gatewayClient,'searchAvailableTutors').mockResolvedValue({items:[],total:0,page:1,pageSize:20,partial:false,generatedAtUtc:new Date().toISOString()});
  renderAt('/student/find-tutors');
  await user.click(await screen.findByRole('button',{name:'Fits my schedule'}));
  await waitFor(()=>expect(search).toHaveBeenCalledWith(expect.objectContaining({subjectId:undefined,page:1,pageSize:20,timezone:'Asia/Ho_Chi_Minh'})));
  expect(screen.getByRole('button',{name:'Fits my schedule'})).toHaveAttribute('aria-pressed','true');
  expect(screen.getByText(/Showing 60-minute slots/)).toBeInTheDocument();
  await user.click(screen.getByRole('combobox',{name:'Subject'}));
  await user.click(await screen.findByRole('option',{name:'Mathematics'}));
  await waitFor(()=>expect(search).toHaveBeenLastCalledWith(expect.objectContaining({subjectId:subject.id})));
  expect(screen.getByRole('button',{name:'Fits my schedule'})).toHaveAttribute('aria-pressed','true');
 });
 it('does not show stale directory cards when schedule verification fails', async () => {
  const user=userEvent.setup();
  vi.spyOn(gatewayClient,'searchAvailableTutors').mockRejectedValue(new Error('Dependency unavailable'));
  renderAt('/student/find-tutors');
  await screen.findAllByText('Nguyen Minh Anh');
  await user.click(screen.getByRole('button',{name:'Fits my schedule'}));
  await screen.findByText('Unable to load tutors.');
  expect(screen.queryByText('Nguyen Minh Anh')).not.toBeInTheDocument();
 });
 it('targets the selected tutor instead of searching only the first page', async () => {
  const search=vi.spyOn(gatewayClient,'searchAvailableTutors').mockResolvedValue({items:[],total:0,page:1,pageSize:100,partial:false,generatedAtUtc:new Date().toISOString()});
  renderAt('/student/book/select-schedule?tutorId='+tutor.id+'&subjectId='+subject.id);
  await waitFor(()=>expect(search).toHaveBeenCalledWith(expect.objectContaining({tutorId:tutor.id,subjectId:subject.id})));
 });
});
