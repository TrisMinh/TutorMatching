import type { AuthSession, AuthSessionRepository } from './GatewayClient';

const sessionKey = 'tutormatching.auth.session';

// Đọc JSON phiên từ storage; dữ liệu hỏng hoặc thiếu token thì coi như chưa có phiên.
function parse(value: string | null): AuthSession | undefined {
  if (!value) return undefined;
  try {
    const session = JSON.parse(value) as AuthSession;
    return session.accessToken && session.refreshToken ? session : undefined;
  } catch {
    return undefined;
  }
}

// Kho lưu phiên: load đọc phiên, save chọn localStorage hoặc sessionStorage, clear xóa cả hai.
// Giữ các thao tác lưu trữ ở đây để GatewayClient không phụ thuộc trực tiếp vào browser storage.
export const browserSession: AuthSessionRepository = {
  load() {
    if (typeof window === 'undefined') return undefined;
    return parse(window.sessionStorage.getItem(sessionKey)) ?? parse(window.localStorage.getItem(sessionKey));
  },
  save(session, persistent) {
    if (typeof window === 'undefined') return;
    const shouldPersist = persistent ?? window.localStorage.getItem(sessionKey) !== null;
    const target = shouldPersist ? window.localStorage : window.sessionStorage;
    const other = shouldPersist ? window.sessionStorage : window.localStorage;
    other.removeItem(sessionKey);
    target.setItem(sessionKey, JSON.stringify(session));
  },
  clear() {
    if (typeof window === 'undefined') return;
    window.sessionStorage.removeItem('tutormatching.booking.hold');
    window.sessionStorage.removeItem('tutormatching.booking.holds:session');
    window.sessionStorage.removeItem(sessionKey);
    window.localStorage.removeItem(sessionKey);
  },
};

export const authSessionKey = sessionKey;
