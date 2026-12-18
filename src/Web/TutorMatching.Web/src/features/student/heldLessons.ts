import {browserSession, type BookingHold} from '../../api';

export type HeldLesson = BookingHold & {
  tutorId: string; tutorName: string; subjectId: string; subjectName: string;
  startAtUtc: string; endAtUtc: string;
};

const legacy = 'tutormatching.booking.hold';
function storageKey() {
  return 'tutormatching.booking.holds:' + (browserSession.load()?.email?.toLowerCase() ?? 'session');
}

function store(items: HeldLesson[]) {
  if (items.length) sessionStorage.setItem(storageKey(), JSON.stringify(items));
  else sessionStorage.removeItem(storageKey());
  sessionStorage.removeItem(legacy);
}

export function activeHolds(): HeldLesson[] {
  const raw = sessionStorage.getItem(storageKey()) ?? sessionStorage.getItem(legacy);
  if (!raw) return [];
  try {
    const data = JSON.parse(raw);
    const items = Array.isArray(data) ? data : [data];
    return items.filter(h => h?.holdId && h.holdToken && h.tutorId &&
      Number.isFinite(Date.parse(h.startAtUtc)) && Number.isFinite(Date.parse(h.endAtUtc)) &&
      Date.parse(h.expiresAtUtc) > Date.now());
  } catch { return []; }
}

export function rememberHold(hold: HeldLesson) {
  store([hold, ...activeHolds().filter(item => item.holdId !== hold.holdId)]);
}

export function forgetHold(id: string) {
  store(activeHolds().filter(item => item.holdId !== id));
}

export function reviewPath(id: string) {
  return '/student/book/review?holdId=' + encodeURIComponent(id);
}
