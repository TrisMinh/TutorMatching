import {render,screen,waitFor,fireEvent} from '@testing-library/react';
import {MemoryRouter} from 'react-router-dom';
import {gatewayClient} from '../api';
import {NotificationDropdown} from './NotificationDropdown';

afterEach(()=>vi.restoreAllMocks());

it('shows the bell dot only while notifications remain unread, including older items',async()=>{
  let total=1;
  vi.spyOn(gatewayClient,'listNotifications').mockImplementation(async status=>({items:[],page:1,pageSize:100,total:status==='Unread'?total:0}));
  render(<MemoryRouter><NotificationDropdown mode="tutor"/></MemoryRouter>);
  expect(await screen.findByLabelText('1 unread notifications')).toBeInTheDocument();
  fireEvent.click(screen.getByRole('button',{name:'Notifications'}));
  expect(await screen.findByText('1 unread')).toBeInTheDocument();
  total=0;
  window.dispatchEvent(new Event('notifications-updated'));
  await waitFor(()=>expect(screen.queryByLabelText(/unread notifications/)).not.toBeInTheDocument());
  expect(screen.getByText('0 unread')).toBeInTheDocument();
  total=2;
  window.dispatchEvent(new Event('notifications-updated'));
  expect(await screen.findByLabelText('2 unread notifications')).toBeInTheDocument();
});
