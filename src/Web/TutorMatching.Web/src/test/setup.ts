// Thiết lập môi trường DOM và các tiện ích dùng chung trước khi chạy test frontend.

import '@testing-library/jest-dom/vitest';
Element.prototype.scrollIntoView=()=>{};
// jsdom has no layout/scroll implementation; calendar scrolling is checked in browser audits.
Element.prototype.scrollTo=()=>{};
globalThis.ResizeObserver=class { observe(){} unobserve(){} disconnect(){} };
Object.defineProperty(window,'matchMedia',{writable:true,value:(query:string)=>({matches:false,media:query,onchange:null,addListener:()=>{},removeListener:()=>{},addEventListener:()=>{},removeEventListener:()=>{},dispatchEvent:()=>false})});
