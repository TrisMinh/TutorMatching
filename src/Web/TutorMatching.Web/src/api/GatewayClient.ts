// Đầu mối gọi API cho Web: các kiểu dữ liệu, hàm nghiệp vụ và cơ chế HTTP/xác thực dùng chung.
// Các hàm gọi endpoint đơn giản được chú thích theo nhóm; xử lý token/retry nằm ở cuối lớp.

import type {CourseInput} from './courseEditing';
import {resilientFetch} from './resilientFetch';
export type AccountPreferences = {emailReminders:boolean;inAppNotifications:boolean;enrollmentAlerts:boolean;profileVisible:boolean;cancellationNoticeHours:number;version:number};
export type AccountRole = 'Student' | 'Tutor';

// Dữ liệu phiên lưu ở trình duyệt; access token gọi API, refresh token xin phiên mới.
export type AuthSession = {
  displayName?: string;
  accessToken: string;
  refreshToken: string;
  accessTokenExpiresAtUtc?: string;
  refreshTokenExpiresAtUtc?: string;
  tokenType?: string;
  role?: AccountRole;
  email?: string;
};

export type AuthSessionRepository = {
  load(): AuthSession | undefined;
  save(session: AuthSession, persistent?: boolean): void;
  clear(): void;
};

export type ProblemDetails = {
  title?: string;
  detail?: string;
  status?: number;
  code?: string;
  errors?: Record<string, string[]>;
  error?: string;
};

// Lỗi có HTTP status và ProblemDetails để các trang chọn thông báo/xử lý phù hợp.
export class GatewayError extends Error {
  readonly status: number;
  readonly code?: string;
  readonly errors?: Record<string, string[]>;

  constructor(status: number, problem: ProblemDetails = {}) {
    super(problem.detail || problem.error || problem.title || `Gateway request failed with status ${status}.`);
    this.name = 'GatewayError';
    this.status = status;
    this.code = problem.code;
    this.errors = problem.errors;
  }
}

export type AuthUser = {
  displayName?: string;
  userId: string;
  email: string;
  role: AccountRole;
};

export type Conversation = {id:string;peerName:string;peerRole:'Student'|'Tutor';tutorId:string;updatedAtUtc:string;lastMessage:string|null;unreadCount:number};
export type ConversationPage = {items:Conversation[];page:number;pageSize:number;total:number};
export type ChatMessage = {id:number;conversationId:string;clientMessageId:string;body:string;createdAtUtc:string;isMine:boolean};
export type MessagePage = {items:ChatMessage[];hasMore:boolean;nextBefore:number|null};

export type BusyTimeInput = {label:string;startAtUtc:string;endAtUtc:string;repeatWeeks:number};
export type BusyTime = BusyTimeInput & {id:string};
export type Subject = { id: string; code: string; name: string };
export type Course = {status?:'Open'|'Closed'|'Cancelled';version?:number;cancellationReason?:string|null;cancelledAtUtc?:string|null;id:string;title:string;tutorId:string;instructor:string;image:string;category:string;description:string;capacity:number;enrolled:number;sessions:Array<{id:string;startAtUtc:string;endAtUtc:string}>};
export type TutorSubject = { subjectId: string; proficiencyLevel: string | number };
export type AvailabilityWindow = { startAtUtc: string; endAtUtc: string };
export type TutorProfile = {
  id: string;
  displayName: string;
  bio: string;
  experienceYears: number;
  avatarUrl?: string | null;
  subjects: TutorSubject[];
  availability: AvailabilityWindow[];
};
export type TutorSearchResponse = {
  items: TutorProfile[];
  page: number;
  pageSize: number;
  total: number;
};
export type AvailableTutor = Omit<TutorProfile, 'availability'> & {
  availableSlots: AvailabilityWindow[];
};
export type AvailableTutorSearchResponse = {
  items: AvailableTutor[];
  page: number;
  pageSize: number;
  total: number;
  generatedAtUtc: string;
  partial: boolean;
};
export type StudentProfile = {
  avatarUrl?: string | null;
  id: string;
  userId: string;
  displayName: string;
  educationLevel: string | number;
  learningGoal: string;
  timezone: string;
  status: string;
  version: number;
  interests: Array<{ subjectId: string; priority: number }>;
};
export type Booking = {
  tutorName?: string;
  subjectName?: string;
  cancellationNoticeHours?:number;
  cancellationDeadlineUtc?:string;
  id: string;
  studentId: string;
  tutorId: string;
  subjectId: string;
  startAtUtc: string;
  endAtUtc: string;
  status: string;
  confirmedAtUtc?: string | null;
  cancelledAtUtc?: string | null;
};
export type BookingHold = { cancellationNoticeHours?:number; cancellationDeadlineUtc?:string; holdId: string; holdToken: string; expiresAtUtc: string };
export type NotificationItem = {
  courseId?: string;
  className?: string;
  startAtUtc?: string | null;
  actorName?: string;
  avatarUrl?: string | null;
  id: string;
  bookingId?: string | null;
  type: string;
  title: string;
  body: string;
  status: 'Unread' | 'Read' | string;
  createdAtUtc: string;
  readAtUtc?: string | null;
};
export type NotificationPage = {
  partial?: boolean;
  items: NotificationItem[];
  page: number;
  pageSize: number;
  total: number;
};

type GatewayClientOptions = {
  baseUrl: string;
  fetcher?: typeof fetch;
  session: AuthSessionRepository;
};

export class GatewayClient {
  private readonly baseUrl: string;
  private readonly fetcher: typeof fetch;
  private readonly session: AuthSessionRepository;
  private refreshInFlight?: Promise<AuthSession | undefined>;

  constructor({ baseUrl, fetcher = globalThis.fetch.bind(globalThis), session }: GatewayClientOptions) {
    this.baseUrl = baseUrl.replace(/\/$/, '');
    this.fetcher = fetcher;
    this.session = session;
  }

  // Nhóm cập nhật nghiệp vụ: chuyển dữ liệu form thành request khóa học/lịch bận/cài đặt và tài khoản.
  saveCourse(id:string,input:CourseInput) {return this.request<{id:string}>(`/api/v1/courses/${encodeURIComponent(id)}`,{method:'PUT',body:JSON.stringify(input)});}
  listBusyTimes() {return this.request<BusyTime[]>('/api/v1/students/me/busy-times');}
  saveBusyTime(input:BusyTimeInput,id?:string) {return this.request<BusyTime>(`/api/v1/students/me/busy-times${id?'/'+encodeURIComponent(id):''}`,{method:id?'PUT':'POST',body:JSON.stringify(input)});}
  deleteBusyTime(id:string) {return this.request<void>(`/api/v1/students/me/busy-times/${encodeURIComponent(id)}`,{method:'DELETE'});}
  withdrawCourse(id:string) {return this.request<void>(`/api/v1/courses/${encodeURIComponent(id)}/enrollments/me`,{method:'DELETE'});}
  changeCourseStatus(id:string,status:'Open'|'Closed'|'Cancelled',version:number,reason?:string) {return this.request<{status:string;version:number}>(`/api/v1/courses/${encodeURIComponent(id)}/status`,{method:'PUT',body:JSON.stringify({status,version,reason})});}
  getSettings() { return this.request<AccountPreferences>('/api/v1/users/me/settings'); }
  saveSettings(settings:AccountPreferences) { return this.request<AccountPreferences>('/api/v1/users/me/settings',{method:'PUT',body:JSON.stringify(settings)}); }
  forgotPassword(email:string) { return this.request<void>('/api/v1/auth/forgot-password',{method:'POST',body:JSON.stringify({email})},false); }
  resetPassword(token:string,password:string) { return this.request<void>('/api/v1/auth/reset-password',{method:'POST',body:JSON.stringify({token,password})},false); }
  verifyEmail(email: string, code: string) {
    return this.request<{message: string; role: AccountRole}>('/api/v1/auth/verify-email', {method: 'POST', body: JSON.stringify({email, code})}, false);
  }
  resendVerification(email: string) {
    return this.request<void>('/api/v1/auth/resend-verification', {method: 'POST', body: JSON.stringify({email})}, false);
  }
  async register(input: { email: string; password: string; role: AccountRole; fullName?: string }) {
    return this.request<{ id: string; email: string; role: AccountRole; status: string }>(
      '/api/v1/auth/register',
      { method: 'POST', body: JSON.stringify(input) },
      false,
    );
  }

  // Đăng nhập lấy token, đọc thông tin người dùng rồi lưu phiên; nếu bước đọc user lỗi thì xóa phiên.
  async login(input: { email: string; password: string }, persistent = false) {
    const tokens = await this.request<AuthSession>(
      '/api/v1/auth/login',
      { method: 'POST', body: JSON.stringify(input) },
      false,
    );
    this.session.save(tokens, persistent);
    try {
      const user = await this.getCurrentUser();
      const session: AuthSession = { ...tokens, role: user.role, email: user.email, displayName: user.displayName };
      this.session.save(session, persistent);
      return { tokens: session, user };
    } catch (error) {
      this.session.clear();
      throw error;
    }
  }

  // Yêu cầu thu hồi refresh session và luôn xóa phiên local, kể cả khi backend không phản hồi.
  async logout() {
    const current = this.session.load();
    try {
      if (current?.refreshToken) {
        await this.request<void>(
          '/api/v1/auth/revoke',
          { method: 'POST', body: JSON.stringify({ refreshToken: current.refreshToken }) },
          false,
        );
      }
    } finally {
      this.session.clear();
    }
  }

  getCurrentUser() {
    return this.request<AuthUser>('/api/v1/users/me');
  }

  listSubjects() {
    return this.request<Subject[]>('/api/v1/subjects', {}, false);
  }

  // Nhóm API chat: danh sách hội thoại, đọc/gửi tin và mốc đã đọc. Các hàm cùng dùng request() ở dưới.
  listConversations(page=1) {return this.request<ConversationPage>(`/api/v1/conversations?page=${page}&pageSize=50`);}
  getConversation(id:string) {return this.request<Conversation>(`/api/v1/conversations/${encodeURIComponent(id)}`);}
  startConversation(tutorId:string) {return this.request<Conversation>('/api/v1/conversations',{method:'POST',body:JSON.stringify({tutorId})});}
  getMessages(id:string,options:{before?:number;after?:number}={}) {
    const query=new URLSearchParams();if(options.before!==undefined)query.set('before',String(options.before));if(options.after!==undefined)query.set('after',String(options.after));
    return this.request<MessagePage>(`/api/v1/conversations/${encodeURIComponent(id)}/messages?${query}`);
  }
  sendMessage(id:string,body:string,clientMessageId:string) {return this.request<ChatMessage>(`/api/v1/conversations/${encodeURIComponent(id)}/messages`,{method:'POST',body:JSON.stringify({body,clientMessageId})});}
  markMessagesRead(id:string,messageId:number) {return this.request<void>(`/api/v1/conversations/${encodeURIComponent(id)}/read`,{method:'POST',body:JSON.stringify({messageId})});}
  unreadMessages() {return this.request<{count:number}>('/api/v1/conversations/unread');}

  // Nhóm truy vấn khóa học/lịch cá nhân và thao tác đăng ký khóa học.
  listCourses() { return this.request<Course[]>('/api/v1/courses', {}, false); }
  listPersonalSchedule() { return this.request<Course[]>('/api/v1/schedule/me'); }
  listMyCourses() { return this.request<Course[]>('/api/v1/courses/mine'); }
  getCourse(id:string) { return this.request<Course>(`/api/v1/courses/${encodeURIComponent(id)}`,{},false); }
  enrollCourse(id:string) { return this.request<{enrolled:boolean}>(`/api/v1/courses/${encodeURIComponent(id)}/enrollments`,{method:'POST'}); }

  // Tìm hồ sơ gia sư theo môn/từ khóa; chưa phải phép tìm suất học khả dụng.
  searchTutors(subjectId?: string, page = 1, pageSize = 20, keyword?: string) {
    const query = new URLSearchParams({ page: String(page), pageSize: String(pageSize) });
    if (subjectId) query.set('subjectId', subjectId);
    if (keyword?.trim()) query.set('query', keyword.trim());
    return this.request<TutorSearchResponse>(`/api/v1/tutors?${query}`, {}, false);
  }

  // Gọi API tổng hợp của Gateway với ngày/múi giờ để lấy các suất học khả dụng.
  searchAvailableTutors(input: { subjectId?: string; tutorId?: string; query?: string; sort?: string; date: string; timezone: string; page?: number; pageSize?: number }) {
    const query = new URLSearchParams({
      ...(input.subjectId ? {subjectId: input.subjectId} : {}),
      date: input.date,
      timezone: input.timezone,
      page: String(input.page ?? 1),
      pageSize: String(input.pageSize ?? 20),
    });
    if (input.tutorId) query.set('tutorId', input.tutorId);
    if (input.query?.trim()) query.set('query', input.query.trim());
    if (input.sort) query.set('sort', input.sort);
    return this.request<AvailableTutorSearchResponse>(`/api/v1/search/available-tutors?${query}`);
  }

  getTutor(id: string) {
    return this.request<TutorProfile>(`/api/v1/tutors/${id}`, {}, false);
  }
  getMyTutorProfile() { return this.request<TutorProfile>('/api/v1/tutors/me'); }

  // Nhóm API hồ sơ: gia sư đã lưu, hồ sơ Student/Tutor, môn quan tâm/môn dạy và lịch rảnh.
  getSavedTutors() {return this.request<string[]>('/api/v1/students/me/saved-tutors');}
  saveTutor(id:string,saved:boolean) {return this.request<void>('/api/v1/students/me/saved-tutors/'+encodeURIComponent(id),{method:saved?'PUT':'DELETE'});}
  getStudentProfile() {
    return this.request<StudentProfile>('/api/v1/students/me');
  }

  saveStudentProfile(input: {
    avatarUrl?: string;
    displayName: string;
    educationLevel: number;
    learningGoal: string;
    timezone: string;
  }) {
    return this.request<Pick<StudentProfile, 'id' | 'userId' | 'displayName' | 'version'>>(
      '/api/v1/students/me',
      { method: 'PUT', body: JSON.stringify(input) },
    );
  }

  saveStudentInterests(input: Array<{ subjectId: string; priority: number }>) {
    return this.request<void>('/api/v1/students/me/interests', {
      method: 'PUT',
      body: JSON.stringify(input),
    });
  }

  saveTutorProfile(input: {
    displayName: string;
    bio: string;
    experienceYears: number;
    avatarUrl?: string | null;
  }) {
    return this.request<{ id: string; userId: string; displayName: string; version: number }>(
      '/api/v1/tutors/me',
      { method: 'PUT', body: JSON.stringify(input) },
    );
  }

  saveTutorSubjects(input: Array<{ subjectId: string; proficiencyLevel: number }>) {
    return this.request<void>('/api/v1/tutors/me/subjects', {
      method: 'PUT',
      body: JSON.stringify(input),
    });
  }

  saveTutorAvailability(input: AvailabilityWindow[]) {
    return this.request<void>('/api/v1/tutors/me/availability', {
      method: 'PUT',
      body: JSON.stringify(input),
    });
  }

  // Lấy booking thật rồi bổ sung tên môn/gia sư; thiếu dữ liệu phụ vẫn giữ được danh sách booking.
  async listBookings() {
    const bookings = await this.request<Booking[]>('/api/v1/bookings');
    if (!bookings.length) return bookings;
    const subjects = await this.listSubjects().catch(() => []);
    const tutors = new Map<string, TutorProfile>();
    await Promise.all([...new Set(bookings.map(b => b.tutorId))].map(async id => {try {tutors.set(id, await this.getTutor(id));} catch { /* Keep genuine booking data readable when a profile is unavailable. */ }}));
    return bookings.map(booking => ({...booking, tutorName: tutors.get(booking.tutorId)?.displayName, subjectName: subjects.find(s => s.id === booking.subjectId)?.name}));
  }
  getBookingDetails(id:string) { return this.request<{booking:Booking;studentName:string|null;studentAvatarUrl?:string|null}>(`/api/v1/bookings/${encodeURIComponent(id)}`); }
  getBookingStudentProfile(id:string) {return this.request<{id:string;displayName:string;avatarUrl?:string|null;educationLevel?:string;learningGoal?:string;timezone:string}>(`/api/v1/bookings/${encodeURIComponent(id)}/student-profile`);}

  // Luồng đặt lịch: tạo hold trước, dùng holdId + holdToken để xác nhận, hoặc hủy booking đã tạo.
  createBookingHold(input: { tutorId: string; subjectId: string; startAtUtc: string }) {
    return this.request<BookingHold>('/api/v1/bookings/holds', {
      method: 'POST',
      body: JSON.stringify(input),
    });
  }

  releaseBookingHold({ holdId, holdToken }: Pick<BookingHold, 'holdId' | 'holdToken'>) {
    const query = new URLSearchParams({ holdToken });
    return this.request<void>(`/api/v1/bookings/holds/${encodeURIComponent(holdId)}?${query}`, { method: 'DELETE' });
  }

  confirmBooking(input: { holdId: string; holdToken: string }) {
    return this.request<Booking>('/api/v1/bookings', {
      method: 'POST',
      body: JSON.stringify(input),
    });
  }

  cancelBooking(bookingId: string, reasonCode: string) {
    const query = new URLSearchParams({ reasonCode });
    return this.request<void>(`/api/v1/bookings/${bookingId}?${query}`, { method: 'DELETE' });
  }

  // Gộp thông báo booking/khóa học; giữ phần dữ liệu lấy được và đánh dấu partial khi một nguồn lỗi.
  async listNotifications(status?: 'Unread' | 'Read', includeDetails = true) {
    const query = new URLSearchParams({ page: '1', pageSize: '100' });
    if (status) query.set('status', status);
    const tutor=this.session.load()?.role==='Tutor';
    const sources=await Promise.allSettled([
      this.request<NotificationPage>(`/api/v1/notifications?${query}`),
      this.request<NotificationItem[]>('/api/v1/courses/lifecycle-notifications'),
      ...(tutor?[this.request<NotificationItem[]>('/api/v1/courses/enrollment-notifications')]:[])
    ]);
    if(sources.every(s=>s.status==='rejected'))throw (sources[0] as PromiseRejectedResult).reason;
    const existing=sources[0];
    const page=existing.status==='fulfilled'?existing.value as NotificationPage:{items:[],total:0,page:1,pageSize:100};
    const notices=sources.slice(1).flatMap(source=>source.status==='fulfilled'?source.value as NotificationItem[]:[]).filter(n=>!status||n.status===status);
    const combined={...page,partial:sources.some(s=>s.status==='rejected'),total:page.total+notices.length,items:[...page.items,...notices].sort((a,b)=>b.createdAtUtc.localeCompare(a.createdAtUtc)).slice(0,100)};
    return includeDetails ? this.presentNotifications(combined) : combined;
  }

  // Bổ sung tên, ảnh và giờ học cho thông báo; thiếu metadata không làm mất toàn bộ danh sách.
  private async presentNotifications(page:NotificationPage):Promise<NotificationPage>{
    if(!page.items.some(n=>n.bookingId))return page;
    const metadata=await Promise.allSettled([this.listBookings(),this.listSubjects()]);
    if(metadata[0].status==='rejected'||metadata[1].status==='rejected')return {...page,partial:true};
    const bookings=metadata[0].value;const subjects=metadata[1].value;const tutor=this.session.load()?.role==='Tutor';
    const relevant=bookings.filter(b=>page.items.some(n=>n.bookingId===b.id));
    const people=new Map<string,{name?:string;avatar?:string|null}>();
    const unique=[...new Map(relevant.map(b=>[tutor?b.studentId:b.tutorId,b])).values()];
    let partial=!!page.partial;
    for(let i=0;i<unique.length;i+=6)await Promise.all(unique.slice(i,i+6).map(async b=>{
      try{if(tutor){const detail=await this.getBookingDetails(b.id);people.set(b.studentId,{name:detail.studentName??undefined,avatar:detail.studentAvatarUrl});}
        else{const profile=await this.getTutor(b.tutorId);people.set(b.tutorId,{name:profile.displayName,avatar:profile.avatarUrl});}}
      catch{partial=true;}
    }));
    return {...page,partial,items:page.items.map(item=>{
      const booking=bookings.find(b=>b.id===item.bookingId);if(!booking)return item;
      const person=people.get(tutor?booking.studentId:booking.tutorId);
      return {...item,className:subjects.find(s=>s.id===booking.subjectId)?.name??'Private lesson',startAtUtc:booking.startAtUtc,actorName:person?.name,avatarUrl:person?.avatar};
    })};
  }

  // Chọn đúng endpoint đánh dấu đã đọc dựa vào tiền tố ID của từng nguồn thông báo.
  async markNotificationRead(id: string) {
    if(id.startsWith('course-lifecycle:'))await this.request<void>(`/api/v1/courses/lifecycle-notifications/${encodeURIComponent(id.slice(17))}/read`,{method:'PUT'});
    else if(id.startsWith('enrollment:'))await this.request<void>(`/api/v1/courses/enrollment-notifications/${encodeURIComponent(id.slice(11))}/read`,{method:'PUT'});
    else await this.request<void>(`/api/v1/notifications/${id}/read`, { method: 'PUT' });
    window.dispatchEvent(new Event('notifications-updated'));
  }

  // Gửi request, thử refresh một lần khi gặp 401, rồi đọc JSON hoặc chuyển lỗi thành GatewayError.
  private async request<T>(path: string, init: RequestInit = {}, authenticated = true, retry = true): Promise<T> {
    const response = await this.send(path, init, authenticated);
    if (response.status === 401 && authenticated && retry && this.session.load()?.refreshToken) {
      const refreshed = await this.refreshSession();
      if (refreshed) return this.request<T>(path, init, authenticated, false);
    }
    if (!response.ok) throw await this.toError(response);
    if (response.status === 204) return undefined as T;
    return await response.json() as T;
  }

  // Gắn token vào header và chọn chính sách retry theo loại thao tác; không tự lặp mọi POST.
  private send(path: string, init: RequestInit, authenticated: boolean) {
    const token = authenticated ? this.session.load()?.accessToken : undefined;
    const headers: Record<string, string> = {
      Accept: 'application/json',
      ...(init.body ? { 'Content-Type': 'application/json' } : {}),
      ...(init.headers as Record<string, string> | undefined),
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
    };
    const method=(init.method??'GET').toUpperCase();
    const repeatable=method==='GET'||method==='HEAD'
      ||(method==='POST'&&(path==='/api/v1/bookings'||/^\/api\/v1\/courses\/[^/]+\/enrollments$/.test(path)))
      ||(method==='DELETE'&&/^\/api\/v1\/bookings\/[^/?]+\?/.test(path))
      ||(method==='PUT'&&/\/read$/.test(path))
      ||(method==='DELETE'&&/^\/api\/v1\/courses\/[^/]+\/enrollments\/me$/.test(path));
    const waitsForEmail = method === 'POST' && ['/api/v1/auth/register', '/api/v1/auth/resend-verification', '/api/v1/auth/forgot-password'].includes(path);
    return resilientFetch(this.fetcher,`${this.baseUrl}${path}`, { ...init, headers },
      waitsForEmail ? {repeatable: false, maxAttempts: 1, attemptTimeoutMs: 25000, budgetMs: 25000} : {repeatable});
  }

  // Gộp các yêu cầu refresh đồng thời trong cùng instance client để tránh dùng lại một refresh token.
  private refreshSession() {
    this.refreshInFlight ??= this.performRefresh().finally(() => { this.refreshInFlight = undefined; });
    return this.refreshInFlight;
  }

  // Đổi refresh token lấy cặp token mới và cập nhật phiên; phản hồi thất bại thì xóa phiên local.
  private async performRefresh() {
    const current = this.session.load();
    if (!current?.refreshToken) return undefined;
    const response = await this.send('/api/v1/auth/refresh', {
      method: 'POST',
      body: JSON.stringify({ refreshToken: current.refreshToken }),
    }, false);
    if (!response.ok) {
      this.session.clear();
      return undefined;
    }
    const refreshed = await response.json() as AuthSession;
    const session = { ...refreshed, role: current.role, email: current.email };
    this.session.save(session);
    return session;
  }

  // Đọc ProblemDetails từ response lỗi; nếu không có JSON thì dùng statusText.
  private async toError(response: Response) {
    let problem: ProblemDetails = {};
    try {
      problem = await response.json() as ProblemDetails;
    } catch {
      problem = { title: response.statusText };
    }
    return new GatewayError(response.status, problem);
  }
}
