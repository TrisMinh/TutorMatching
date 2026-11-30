// Điểm khởi chạy React: nạp CSS và gắn ứng dụng vào phần tử root của trang HTML.

import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { BrowserRouter } from 'react-router-dom';
import { App } from './app/App';
import './design-system/tokens.css';
import './design-system/base.css';
import './design-system/motion.css';

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <BrowserRouter>
      <App />
    </BrowserRouter>
  </StrictMode>,
);
