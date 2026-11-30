// Tạo GatewayClient dùng chung với địa chỉ Gateway và nơi lưu phiên trong trình duyệt; xuất API cho các trang.

import { browserSession } from './browserSession';
import { GatewayClient } from './GatewayClient';

export const gatewayClient = new GatewayClient({
  baseUrl: import.meta.env.VITE_API_BASE_URL ?? '',
  session: browserSession,
});

export * from './GatewayClient';
export { authSessionKey, browserSession } from './browserSession';
